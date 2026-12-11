//====================================================================================================================//
//=================================== By NoT-Difficult! ==============================================================//
//====================================================================================================================// 
using BepInEx.Logging;
using EFT.UI;
using HarmonyLib;
using SPT.Reflection.Patching;
using System.Reflection;
using UnityEngine;
//====================================================================================================================//
namespace NoTDifficult.MiniMiyukiUIHunter.Patches
{
    internal class PatchDisableToggleGameModeGlow : BasePatchModule
    {
        private static new readonly ManualLogSource Logger = CreateLoggerSource(nameof(PatchDisableToggleGameModeGlow));
        
        private static GameObject _glow;                                                                                // Кэш объекта, захваченного при первом применении

        protected override MethodBase GetTargetMethod()
        {
            Logger.LogInfo("Try To Find Method For Patch");
            return AccessTools.Method(typeof(MenuTaskBar), nameof(MenuTaskBar.Awake));
        }
//====================================================================================================================//
        [PatchPostfix]
        public static void Postfix() { Apply(); }
        public static void ApplyNow() { Apply(); }
        private static void Apply()
        {
            if (_glow == null)
                _glow = FindGlowBackground();

            if (_glow != null)
                _glow.SetActive(!Plugin.DisableToggleGameModeGlow.Value);
            else
                Logger.LogWarning("GlowBackground not found");
        }
//====================================================================================================================//
        private static GameObject FindGlowBackground()
        {
            var root = GameObject.Find("/Common UI/Common UI");
            if (root == null)
            {
                Logger.LogWarning("Common UI root not found");
                return null;
            }

            Transform button = null;
            foreach (var t in root.GetComponentsInChildren<Transform>(true))
                if (t.name == "ToggleGameModeButton")
                {
                    button = t;
                    break;
                }

            if (button == null)
            {
                Logger.LogWarning("ToggleGameModeButton not found");
                return null;
            }

            var glow = button.Find("Available/GlowBackground");
            if (glow == null)
            {
                Logger.LogWarning("ToggleGameModeButton found, but Available/GlowBackground not found");
                return null;
            }

            return glow.gameObject;
        }
    }
}
//====================================================================================================================//