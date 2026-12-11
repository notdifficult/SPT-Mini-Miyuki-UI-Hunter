//====================================================================================================================//
//=================================== By NoT-Difficult! ==============================================================//
//====================================================================================================================//
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;
using Logger = BepInEx.Logging.Logger;
//====================================================================================================================//
namespace NoTDifficult.MiniMiyukiUIHunter.Patches
{
    internal static class LogSpamSuppressor
    {
        private static ManualLogSource _log;
        private static readonly HashSet<string> _shown = new HashSet<string>();
        private static bool _enabled = true;

        // Один паттерн = одна строка. Логика once: первое совпадение ПРОПУСКАЕТСЯ в консоль (вы его видите), все последующие — глушатся до перезапуска игры. Добавляйте сюда узнаваемые куски: имя класса из стека или фразу из ошибки.
        private static readonly string[] Patterns =
        {
            "ItemPositionSyncer",                                                                                       // Fika: рассинхрон лута
            "SkillsExtended",                                                                                           // SkillsExtended: короутины скиллов
            "EnvironmentUISceneFactory",                                                                                // MenuOverhaul: warning при загрузке
            "does not have any of these BaseBrains",                                                                    // SAIN: бот без разрешённого мозга
            "Init SAIN ERROR",
            "Http response status code",                                                                                // 404 от HTTP-клиента
            "Head_BOSS_Birdeye_hair",                                                                                   // Материалы: все 8 строк содержат имя материала — один паттерн глушит весь их набор
            "CameraLightSwitcher",                                                                                      // NullReference в CameraLightSwitcher (ловится по стек-трейсу)
            "RenderTexture.Create failed",                                                                              // RenderTexture нулевого размера
            "RainCondensator",                                                                                          // мод на снег Ошибка сыплется из RainController.Update() — то есть каждый кадр. Внутри мод ищет объект-«конденсатор» (RainCondensator), а тот в какой-то момент уничтожен или ещё не создан
            "BeltSlot"                                                                                                  // мод с UI-ошибкой
        };
//====================================================================================================================//
        public static void Enable(Harmony harmony)
        {
            if (_log != null) return;
            _log = Logger.CreateLogSource("LogSpamSuppressor");

            // все публичные перегрузки Debug.Log*/LogWarning*/LogError*/LogFormat*/LogException. Перебираем по имени — не зависим от набора перегрузок в конкретной сборке Unity.
            foreach (string name in new[] { "Log", "LogWarning", "LogError", "LogFormat", "LogException" })
            foreach (var m in AccessTools.GetDeclaredMethods(typeof(Debug))
                         .Where(m => m.IsStatic && m.IsPublic && m.Name == name))
                SafePatch(harmony, m);

            // внутренний DebugLogHandler (рефлексия, тип internal). Через него Unity пишет необработанные исключения короутин.
            var handlerType = AccessTools.TypeByName("UnityEngine.DebugLogHandler");
            if (handlerType != null)
            {
                foreach (var m in AccessTools.GetDeclaredMethods(handlerType)
                             .Where(m => m.Name == "Log" || m.Name == "LogFormat" || m.Name == "LogException"))
                    SafePatch(harmony, m);
            }
            else
                _log.LogWarning("LogSpamSuppressor: DebugLogHandler не найден — слой 1.5 не активен");

            // логи плагинов через BepInEx — строки вида [Error: SAIN], [Warning: Мод].
            foreach (var m in AccessTools.GetDeclaredMethods(typeof(ManualLogSource))
                         .Where(m => m.Name == "Log" && !m.IsStatic))
                SafePatch(harmony, m);

            _log.LogInfo($"LogSpamSuppressor включён, паттернов: {Patterns.Length} (режим once)");
        }
//====================================================================================================================//// Патчим безопасно: одна неудача не должна ломать инициализацию всего плагина.
        private static void SafePatch(Harmony harmony, MethodBase target)
        {
            try
            {
                harmony.Patch(target, prefix: Prefix(nameof(Universal_Prefix)));
            }
            catch (Exception e)
            {
                _log.LogWarning($"LogSpamSuppressor: не удалось пропатчить {target.DeclaringType?.Name}.{target.Name}: {e.Message}");
            }
        }
//====================================================================================================================//
        private static HarmonyMethod Prefix(string name) => new HarmonyMethod(typeof(LogSpamSuppressor).GetMethod(name, BindingFlags.NonPublic | BindingFlags.Static));
//====================================================================================================================//       
        public static void SetEnabled(bool value)
        {
            _enabled = value;
            if (!value) _shown.Clear();                                                                                 // выключили → сбросили память once,
            _log?.LogInfo($"LogSpamSuppressor: {(value ? "ВКЛЮЧЁН" : "ВЫКЛЮЧЕН")}");                                    // чтобы при включении всё снова показалось по разу
        }
//====================================================================================================================//// ===== Ядро фильтра =====
        private static bool Sup(string text)
        {
            if (!_enabled) return false;                                                                                // выключен → всё проходит насквозь
            if (string.IsNullOrEmpty(text)) return false;
            foreach (string p in Patterns)
            {
                if (text.IndexOf(p, StringComparison.Ordinal) >= 0)
                    return !_shown.Add(p);                                                                              // первый раз → показать, дальше → глушить
            }
            return false;
        }
//====================================================================================================================// __args — встроенная переменная Harmony: все аргументы оригинального вызова одним массивом. Имена и число параметров больше не важны.
        private static bool Universal_Prefix(object[] __args)
        {
            if (__args == null) return true;
            for (int i = 0; i < __args.Length; i++)
            {
                if (__args[i] is Exception ex && (Sup(ex.Message) || Sup(ex.StackTrace)))
                    return false;
                if (Sup(__args[i]?.ToString()))
                    return false;
            }

            return true;
        }
//====================================================================================================================// 
        public static string GetPatternsDescription()
        {
            return "Глушить спам ошибок. Работает сразу, без перезапуска.\n" +
                   "Паттерны (первое появление видно, дальше глушится):\n" +
                   string.Join("\n", Patterns.Select(p => "• " + p));
        }
    }
}
//====================================================================================================================//