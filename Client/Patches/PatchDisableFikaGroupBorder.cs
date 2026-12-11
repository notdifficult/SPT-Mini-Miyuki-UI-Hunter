//====================================================================================================================//
//=================================== By NoT-Difficult! ==============================================================//
//====================================================================================================================// 
using BepInEx.Configuration;
using BepInEx.Logging;
using HarmonyLib;
using SPT.Reflection.Patching;
using System.Reflection;
using UnityEngine;
using EFT.UI;
using UnityEngine.UI;
//====================================================================================================================//
namespace NoTDifficult.MiniMiyukiUIHunter.Patches
{
    // Убирает фон окошка группы (Border) в главном меню: не SetActive,
    // а отключение компонента Image — объект жив, только подложка прозрачна
    internal class PatchDisableFikaGroupBorder : BasePatchModule
    {
        private static new readonly ManualLogSource Logger = CreateLoggerSource(nameof(PatchDisableFikaGroupBorder));

        private static Image _border;
        private static GameObject _mainText;
        private static GameObject _description;
        
        private static float _nextRetry;

        protected override MethodBase GetTargetMethod()
        {
            Logger.LogInfo("Try To Find Method For Patch");
            return AccessTools.Method(typeof(MenuTaskBar), nameof(MenuTaskBar.Awake));
        }

        [PatchPostfix]
        public static void Postfix() { Apply(); } 
        public static void ApplyNow() { Apply(); }
        public static void Tick()
        {
            if (_border != null) return; // уже найден и управляется событиями
            if (Time.realtimeSinceStartup < _nextRetry) return;
            _nextRetry = Time.realtimeSinceStartup + 0.5f;

            Apply();
        }

        private static void Apply()
        {
            if (!Plugin.FikaInstalled) return;

            ApplyBorder();
            ApplyLabel(ref _mainText, Plugin.DisablePveMainText, "Available/MainText", "MainText");
            ApplyLabel(ref _description, Plugin.DisableFikaDescription, "Available/Description", "Description");
        }
        private static void ApplyBorder()
        {
            if (_border == null)
            {
                _border = FindBorderImage();
                if (_border == null) return;
            }

            _border.enabled = !Plugin.DisableFikaGroupBorder.Value;
        }
        private static void ApplyLabel(ref GameObject cached, BepInEx.Configuration.ConfigEntry<bool> setting,
            string relPath, string label)
        {
            if (setting == null) return; // конфиг ещё не привязан — ничего не делаем

            if (cached == null)
            {
                cached = FindUnderButton(relPath, label);
                if (cached == null) return;
            }

            cached.SetActive(!setting.Value);
        }
       private static GameObject FindUnderButton(string relPath, string label)
        {
            var root = GameObject.Find("/Common UI/Common UI");
            if (root == null) return null; // меню ещё не создано — тихо ждём

            Transform button = null;
            foreach (var t in root.GetComponentsInChildren<Transform>(true))
                if (t.name == "ToggleGameModeButton")
                {
                    button = t;
                    break;
                }

            if (button == null) return null; // тихо ждём

            var found = button.Find(relPath);
            if (found == null)
            {
                Logger.LogWarning($"{label} not found under ToggleGameModeButton");
                return null;
            }

            return found.gameObject;
        }

        private static Image FindBorderImage()
        {
            var root = GameObject.Find("/Common UI/Common UI/MenuScreen");
            if (root == null) return null; // меню ещё не создано — тихо ждём

            // MainMenuUI(Clone) — клон, ищем по подстроке, чтобы не зависеть от суффикса
            Transform menuUi = null;
            foreach (var t in root.GetComponentsInChildren<Transform>(true))
                if (t.name.StartsWith("MainMenuUI"))
                {
                    menuUi = t;
                    break;
                }

            if (menuUi == null) return null; // ещё не создан — тихо ждём

            var border = menuUi.Find("Canvas/Border");
            if (border == null)
            {
                // Диагностика один раз за вызов: реальные имена детей Canvas
                var canvas = menuUi.Find("Canvas");
                if (canvas != null)
                    foreach (Transform child in canvas)
                        Logger.LogWarning($"  Canvas child: '{child.name}'");
                return null;
            }

            var image = border.GetComponent<Image>();
            if (image == null)
                Logger.LogWarning("Border found, but no Image component on it");

            return image;
        }
    }
}