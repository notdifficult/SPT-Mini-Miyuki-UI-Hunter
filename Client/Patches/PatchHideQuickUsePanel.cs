//====================================================================================================================//
//=================================== By NoT-Difficult! ==============================================================//
//====================================================================================================================// 
using BepInEx.Configuration;
using BepInEx.Logging;
//using HarmonyLib;
//using SPT.Reflection.Patching;
using System.Collections.Generic;
//using System.Reflection;
using UnityEngine;
//using EFT.UI;
//====================================================================================================================//
namespace NoTDifficult.MiniMiyukiUIHunter.Patches
{
    internal static class PatchHideQuickUsePanel
    {
        private static readonly ManualLogSource Logger =
            BepInEx.Logging.Logger.CreateLogSource("QuickUsePanel");

        private static Transform _anchor;
        private static readonly HashSet<string> _missingLogged = new HashSet<string>();
        private static float _nextCheck;

        public static void Tick()
        {
            // Все галочки выключены — выходим мгновенно, без поиска
            if (!(Plugin.DisableQuickUsePanel.Value ||
                  Plugin.DisableQuickUseHeader.Value ||
                  Plugin.DisableFastAccessSlots.Value ||
                  Plugin.DisableNumericalSlots.Value))
                return;

            if (Time.realtimeSinceStartup < _nextCheck) return;
            _nextCheck = Time.realtimeSinceStartup + 0.3f;

            // Якорь уничтожен (инвентарь закрыт / смена сцены) — ищем заново
            if (_anchor == null)
            {
                _anchor = FindAnchor();
                if (_anchor == null)
                    return; // инвентарь не открыт — тихо ждём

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
            ApplyActive("Quick Use Panel", Plugin.DisableQuickUsePanel, "Quick Use Panel");
            ApplyActive("Quick Use Panel/Header", Plugin.DisableQuickUseHeader, "Header");
            ApplyActive("Quick Use Panel/Fast Access Slots", Plugin.DisableFastAccessSlots, "Fast Access Slots");
            ApplyActive("Quick Use Panel/Numerical Slots", Plugin.DisableNumericalSlots, "Numerical Slots");
        }

        private static void ApplyActive(string relPath, ConfigEntry<bool> setting, string label)
        {
            if (setting == null) return;

            var found = _anchor.Find(relPath);
            if (found == null)
            {
                if (_missingLogged.Add(relPath))
                    Logger.LogWarning($"'{relPath}' not found under InventoryScreen");
                return;
            }

            found.gameObject.SetActive(!setting.Value);
        }

        private static Transform FindAnchor()
        {
            var root = GameObject.Find("/Common UI/Common UI");
            if (root == null) return null; // Common UI нет — не спамим лог

            foreach (var t in root.GetComponentsInChildren<Transform>(true))
                if (t.name == "InventoryScreen")
                    return t;

            return null; // экран ещё не создан — тихо ждём
        }
    }
}