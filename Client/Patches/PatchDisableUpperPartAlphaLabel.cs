//====================================================================================================================//
//=================================== By NoT-Difficult! ==============================================================//
//====================================================================================================================// 
using HarmonyLib;
using SPT.Reflection.Patching;
using System.Reflection;
using BepInEx.Logging;
using EFT.UI;
using UnityEngine;
//====================================================================================================================//
namespace NoTDifficult.MiniMiyukiUIHunter.Patches
{
    internal class PatchDisableUpperPartAlphaLabel : BasePatchModule
    {
        private static new readonly ManualLogSource Logger = CreateLoggerSource(nameof(PatchDisableUpperPartAlphaLabel));
        private static GameObject _label;                                                                               // Кэш объекта, захваченного при первом применении
        protected override MethodBase GetTargetMethod()
        {
            Logger.LogInfo("Try To Find Method For Patch"); return AccessTools.Method(typeof(MenuTaskBar), nameof(MenuTaskBar.Awake));
        }
//====================================================================================================================//
        [PatchPostfix]
        public static void Postfix() { Apply(); }
        public static void ApplyNow() { Apply(); }
        private static void Apply()
        {
            if (_label == null)
                _label = FindAlphaLabel();

            if (_label != null)
                _label.SetActive(!Plugin.DisableUpperPartAlphaLabel.Value);
            else
                Logger.LogWarning("UpperPart AlphaLabel not found");
        }
//====================================================================================================================//
        private static GameObject FindAlphaLabel()
        {
            var root = GameObject.Find("/Preloader UI/Preloader UI");
            if (root == null)
            {
                Logger.LogWarning("Preloader UI root not found");
                return null;
            }

            foreach (var t in root.GetComponentsInChildren<Transform>(true))
                if (t.name == "BottomPanel")
                {
                    var label = t.Find("Content/UpperPart/AlphaLabel");
                    if (label != null)
                        return label.gameObject;

                    Logger.LogWarning("BottomPanel found, but Content/UpperPart/AlphaLabel not found");
                    return null;
                }

            Logger.LogWarning("BottomPanel not found");
            return null;
        }
    }
}
//====================================================================================================================//