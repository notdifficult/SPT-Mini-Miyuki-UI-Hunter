//====================================================================================================================//
//=================================== By NoT-Difficult! ==============================================================//
//====================================================================================================================// 
using System.Collections.Generic;
using BepInEx.Logging;
using UnityEngine;
//using EFT.UI;
//using HarmonyLib;
//using SPT.Reflection.Patching;
//using System.Reflection;
using BepInEx.Configuration;
//====================================================================================================================//
namespace NoTDifficult.MiniMiyukiUIHunter.Patches
{
    internal static class PatchHideStashPanelElements                                                                   // Панель схрона в инвентаре
    {
        private static readonly ManualLogSource Logger = BepInEx.Logging.Logger.CreateLogSource("StashPanelElements");

        private static Transform _anchor;
        private static readonly HashSet<string> _missingLogged = new HashSet<string>();
        private static float _nextCheck;

        public static void Tick()
        {                                                                                                               // Все галочки выключены — выходим мгновенно, без поиска
            if (!(Plugin.DisableStashTopPanel.Value ||
                  Plugin.DisableStashBorder.Value ||
                  Plugin.DisableStashFilterPanel.Value ||
                  Plugin.DisableStashBottomLeftPanel.Value ||
                  Plugin.DisableStashMoneyCount.Value))
                return;

            if (Time.realtimeSinceStartup < _nextCheck) return;
            _nextCheck = Time.realtimeSinceStartup + 0.3f;

                                                                                                                        // Якорь уничтожен (инвентарь закрыт / смена сцены) — ищем заново
            if (_anchor == null)
            {
                _anchor = FindAnchor();
                if (_anchor == null)
                    return;                                                                                             // инвентарь не открыт — тихо ждём

                _missingLogged.Clear();
            }

            Apply();
        }
        
        public static void ApplyNow()
        {
            if (_anchor == null)
                _anchor = FindAnchor();

            if (_anchor != null)
                Apply();
        }

        private static void Apply()
        {
            ApplyActive("TopPanel", Plugin.DisableStashTopPanel, "TopPanel");
            ApplyActive("Border", Plugin.DisableStashBorder, "Border");
            ApplyActive("Filter Panel", Plugin.DisableStashFilterPanel, "Filter Panel");
            ApplyActive("BottomLeftPanel", Plugin.DisableStashBottomLeftPanel, "BottomLeftPanel");
            ApplyActive("MoneyCount", Plugin.DisableStashMoneyCount, "MoneyCount");
        }

        private static void ApplyActive(string relPath, ConfigEntry<bool> setting, string label)
        {
            if (setting == null) return;

            var found = _anchor.Find(relPath);
            if (found == null)
            {
                if (_missingLogged.Add(relPath))
                    Logger.LogWarning($"'{relPath}' not found under Stash Panel");
                return;
            }

            found.gameObject.SetActive(!setting.Value);
        }

        private static Transform FindAnchor()
        {
            var root = GameObject.Find("/Common UI/Common UI");
            if (root == null) return null;                                                                           // Common UI нет — не спамим лог

            foreach (var t in root.GetComponentsInChildren<Transform>(true))
                if (t.name == "Stash Panel")
                    return t;

            return null;                                                                                                // экран ещё не создан — тихо ждём
        }
    }
}