//====================================================================================================================//
//=================================== By NoT-Difficult! ==============================================================//
//====================================================================================================================// 
using BepInEx.Configuration;
using BepInEx.Logging;
//using HarmonyLib;
//using SPT.Reflection.Patching;
//using System.Collections.Generic;
//using System.Reflection;
using UnityEngine;
//using EFT.UI;
//====================================================================================================================//
namespace NoTDifficult.MiniMiyukiUIHunter.Patches
{
    internal static class PatchHideQuickUsePanel
    {
        private static readonly ManualLogSource Logger = BepInEx.Logging.Logger.CreateLogSource("QuickUsePanel");
        
        private const string RootPath = "/Common UI/Common UI";
        private static Transform _screen;
        private static float _nextCheck;

        public static void Tick()
        {
            // Все галочки выключены — выходим мгновенно
            if (!(Plugin.DisableQuickUsePanel.Value ||
                  Plugin.DisableQuickUseHeader.Value ||
                  Plugin.DisableFastAccessSlots.Value ||
                  Plugin.DisableNumericalSlots.Value))
                return;

            if (Time.realtimeSinceStartup < _nextCheck) return;
            _nextCheck = Time.realtimeSinceStartup + 0.3f;

            // Unity-ноль корректно срабатывает после уничтожения экрана
            if (_screen == null)
            {
                var root = GameObject.Find(RootPath);
                if (root == null) return; // не в меню/инвентаре — тихо ждём

                foreach (var t in root.GetComponentsInChildren<Transform>(true))
                    if (t.name == "InventoryScreen")
                    {
                        _screen = t;
                        break;
                    }

                if (_screen == null) return; // инвентарь не открыт — тихо ждём
            }
            ApplyActive("Items Panel/Quick Use Panel", Plugin.DisableQuickUsePanel);
            ApplyActive("Items Panel/Quick Use Panel/Header", Plugin.DisableQuickUseHeader);
            ApplyActive("Items Panel/Quick Use Panel/Quick Slots/Fast Access Slots", Plugin.DisableFastAccessSlots);
            ApplyActive("Items Panel/Quick Use Panel/Quick Slots/Numerical Slots", Plugin.DisableNumericalSlots);
        }
        
        public static void ApplyNow()
        {
            _nextCheck = 0f;
        }

        private static void ApplyActive(string relPath, ConfigEntry<bool> setting)
        {
            if (setting == null) return;

            var target = _screen.Find(relPath);
            if (target == null)
            {
                Logger.LogWarning($"'{relPath}' not found");
                return;
            }

            target.gameObject.SetActive(!setting.Value);
        }
    }
}