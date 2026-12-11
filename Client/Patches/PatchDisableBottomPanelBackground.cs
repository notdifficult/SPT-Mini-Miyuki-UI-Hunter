//====================================================================================================================//
//=================================== By NoT-Difficult! ==============================================================//
//====================================================================================================================// 
using HarmonyLib;
using SPT.Reflection.Patching;
using System.Reflection;
using BepInEx.Logging;
using EFT.UI;
//using System.Collections.Generic;
using UnityEngine;
//====================================================================================================================//
namespace NoTDifficult.MiniMiyukiUIHunter.Patches
{
    internal class PatchDisableBottomPanelBackground : BasePatchModule
    {
        private new static readonly ManualLogSource Logger = CreateLoggerSource(nameof(PatchDisableBottomPanelBackground));
        
        private static GameObject _background;                                                                          // Кэш фона, захваченный при Awake меню

        protected override MethodBase GetTargetMethod()
        {
            Logger.LogInfo("Try To Find Method For Patch");
            return AccessTools.Method(typeof(MenuTaskBar), nameof(MenuTaskBar.Awake));
        }
//====================================================================================================================//
        [PatchPostfix]
        public static void Postfix() { Apply(); }
        public static void ApplyNow() { Apply(); }                                                                      // Вызывается из Plugin.cs при переключении галочки — на лету
        private static void Apply()
        {
            if (_background == null)
                _background = FindBottomPanelBackground();

            if (_background != null)
                _background.SetActive(!Plugin.DisableBottomPanelBackground.Value);
            else
                Logger.LogWarning("BottomPanel Background not found");
        }
//====================================================================================================================//// GameObject. Find не видит неактивные объекты, поэтому ищем от живого корня с включением выключенных
        private static GameObject FindBottomPanelBackground()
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
                    var bg = t.Find("Background");
                    if (bg != null)
                        return bg.gameObject;

                    Logger.LogWarning("BottomPanel found, but no Background child");
                    return null;
                }

            Logger.LogWarning("BottomPanel not found");
            return null;
        }
    }
}
//====================================================================================================================//