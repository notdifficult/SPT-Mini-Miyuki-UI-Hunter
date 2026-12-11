//====================================================================================================================//
//=================================== By NoT-Difficult! ==============================================================//
//====================================================================================================================// 
using BepInEx.Configuration;
using BepInEx.Logging;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
//====================================================================================================================//
namespace NoTDifficult.MiniMiyukiUIHunter.Patches
{
internal static class PatchDisableRaidLoadingElements
    {
        private static readonly ManualLogSource Logger =
            BepInEx.Logging.Logger.CreateLogSource("RaidLoadingElements");

        private static Transform _anchor;
        private static readonly Dictionary<string, Graphic[]> _logoGraphics = new Dictionary<string, Graphic[]>();
        private static readonly HashSet<string> _missingLogged = new HashSet<string>();
        private static float _nextCheck;

        // Вызывается из Plugin.Update() каждый кадр — внутри троттлинг
        public static void Tick()
        {
            if (Time.realtimeSinceStartup < _nextCheck) return;
            _nextCheck = Time.realtimeSinceStartup + 0.5f;

            // Якорь уничтожен (выход из рейда, смена сцены) — ищем заново
            if (_anchor == null)
            {
                _anchor = FindAnchor();
                if (_anchor == null)
                    return; // в рейде или на главном меню — тихо ждём

                _logoGraphics.Clear();
                _missingLogged.Clear();
            }

            Apply();
        }

        // Вызывается из Plugin.cs при переключении любой галочки — на лету
        public static void ApplyNow()
        {
            if (_anchor == null)
                _anchor = FindAnchor();

            if (_anchor != null)
                Apply();
        }

        private static void Apply()
        {
            ApplyActive("Banner Panel", Plugin.DisableLoadingBannerPanel);
            ApplyActive("Location Name Panel", Plugin.DisableLoadingLocationNamePanel);
            ApplyActive("Loader", Plugin.DisableLoadingLoader);
            ApplyActive("CaptionsHolder", Plugin.DisableLoadingCaptionsHolder);

            ApplyLogo();
        }

        // Обычное скрытие объекта целиком — для панелей и надписей без детей-функций
        private static void ApplyActive(string relPath, ConfigEntry<bool> setting)
        {
            if (setting == null) return;

            var found = _anchor.Find(relPath);
            if (found == null)
            {
                if (_missingLogged.Add(relPath))
                    Logger.LogWarning($"'{relPath}' not found under Matchmaker Time Has Come");
                return;
            }

            found.gameObject.SetActive(!setting.Value);
        }

        // Логотип: гасим все Graphic-компоненты (Image, Text и т.п.) —
        // не зависим от имени дочернего объекта с картинкой, иерархия остаётся живой
        private static void ApplyLogo()
        {
            if (Plugin.DisableLoadingLogo == null) return;

            var logo = _anchor.Find("Logo");
            if (logo == null)
            {
                if (_missingLogged.Add("<Logo>"))
                    Logger.LogWarning("'Logo' not found under Matchmaker Time Has Come");
                return;
            }

            if (!_logoGraphics.TryGetValue(logo.name, out var graphics) || graphics == null)
            {
                graphics = logo.GetComponentsInChildren<Graphic>(true);
                if (graphics.Length == 0 && _missingLogged.Add("<Logo graphics>"))
                    Logger.LogWarning("Logo found, but no Graphic components in it");
                _logoGraphics[logo.name] = graphics;
            }

            bool hide = Plugin.DisableLoadingLogo.Value;
            foreach (var g in graphics)
                if (g != null)
                    g.enabled = !hide;
        }

        private static Transform FindAnchor()
        {
            var root = GameObject.Find("/Menu UI");
            if (root == null) return null; // Menu UI нет — не спамим лог

            foreach (var t in root.GetComponentsInChildren<Transform>(true))
                if (t.name == "Matchmaker Time Has Come")
                    return t;

            return null; // экран ещё не создан — тихо ждём
        }
    }
}