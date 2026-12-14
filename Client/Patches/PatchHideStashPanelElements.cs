//====================================================================================================================//
//=================================== By NoT-Difficult! ==============================================================//
//====================================================================================================================// 
//using System.Collections.Generic;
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
    internal static class PatchHideStashPanelElements
    {
        private static readonly ManualLogSource Logger = BepInEx.Logging.Logger.CreateLogSource("StashPanelElements");

        private const string RootPath = "/Common UI/Common UI";
        private static Transform _screen;
        private static float _nextCheck;

        public static void Tick()
        {
            if (!(Plugin.DisableStashTopPanel.Value ||
                  Plugin.DisableStashBorder.Value ||
                  Plugin.DisableStashFilterPanel.Value ||
                  Plugin.DisableStashMoneyCount.Value))
                return;

            if (Time.realtimeSinceStartup < _nextCheck) return;
            _nextCheck = Time.realtimeSinceStartup + 0.3f;

            if (_screen == null)
            {
                var root = GameObject.Find(RootPath);
                if (root == null) return;

                foreach (var t in root.GetComponentsInChildren<Transform>(true))
                    if (t.name == "InventoryScreen")
                    {
                        _screen = t;
                        break;
                    }

                if (_screen == null) return;
            }

            ApplyActive("Items Panel/Stash Panel/Simple Panel/TopPanel", Plugin.DisableStashTopPanel);
            ApplyActive("Items Panel/Stash Panel/Simple Panel/Border", Plugin.DisableStashBorder);
            ApplyActive("Items Panel/Stash Panel/Simple Panel/Filter Panel", Plugin.DisableStashFilterPanel);
            ApplyActive("Items Panel/Stash Panel/Simple Panel/MoneyCount", Plugin.DisableStashMoneyCount);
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