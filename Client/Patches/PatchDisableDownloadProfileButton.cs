//====================================================================================================================//
//=================================== By NoT-Difficult! ==============================================================//
//====================================================================================================================// 
using HarmonyLib;
using SPT.Reflection.Patching;
using System.Reflection;
using BepInEx.Logging;
using EFT.UI;
using System.Collections.Generic;
using UnityEngine;
//====================================================================================================================//
namespace NoTDifficult.MiniMiyukiUIHunter.Patches
{
    // All patches must inherit ModulePatch from SPT.Reflection. Enable this patch in Plugin.cs with: new Patches.ExamplePatch().Enable();
    internal class PatchDisableDownloadProfileButton : BasePatchModule                                                  //ModulePatch
    {
        private static new readonly ManualLogSource Logger = CreateLoggerSource(nameof(PatchDisableDownloadProfileButton));
        
        private static GameObject _button;                                                                              // Кэш кнопки, захваченный при Awake меню
        
        protected override MethodBase GetTargetMethod()
        {
            Logger.LogInfo("Try To Find Method For Patch");                                                             // Target the method you want to patch.  This example patches Player.Jump() as a demonstration.
            return AccessTools.Method(typeof(MenuTaskBar), nameof(MenuTaskBar.Awake));
        }
//====================================================================================================================// 
        [PatchPostfix]
        //public static void Postfix(Dictionary<EMenuType, AnimatedToggle> ____toggleButtons, Dictionary<EMenuType, HoverTooltipArea> ____hoverTooltipAreas, ref GameObject[] ____newInformation)
        //{
        //     var DownloadProfileButton = GameObject.Find("/Preloader UI/Preloader UI/BottomPanel/Content/TaskBar/Tabs/DownloadProfile/");
        //
        //     if (Plugin.DisableDownloadProfileButton.Value)
        //     {
        //         DownloadProfileButton.SetActive(false);
        //     }
        //      else
        //      {
        //          DownloadProfileButton.SetActive(true);
        //      }  
        //}
        public static void Postfix() { Apply(); }
        public static void ApplyNow() { Apply(); }                                                                      // Вызывается из Plugin.cs при переключении галочки — на лету
        private static void Apply()
        {
            if (!Plugin.FikaInstalled) return;                                                                          // Нет Fika — кнопки не существует в принципе, тихий выход

            // Объект могли уничтожить при смене сцены — ищем заново
            if (_button == null)
                _button = FindDownloadProfileButton();

            if (_button != null)
                _button.SetActive(!Plugin.DisableDownloadProfileButton.Value);
            else
                Logger.LogWarning("DownloadProfile button not found");
        }
        
        private static GameObject FindDownloadProfileButton()                                                           // GameObject.Find не видит неактивные объекты, поэтому ищем от живого корня с включением выключенных
        {
            var root = GameObject.Find("/Preloader UI/Preloader UI");
            if (root == null)
            {
                Logger.LogWarning("Preloader UI root not found");
                return null;
            }

            foreach (var t in root.GetComponentsInChildren<Transform>(true))
                if (t.name == "DownloadProfile")
                    return t.gameObject;

            return null;
        }
        
        
        public static void Postfix(Dictionary<EMenuType, AnimatedToggle> ____toggleButtons, Dictionary<EMenuType, HoverTooltipArea> ____hoverTooltipAreas, ref GameObject[] ____newInformation)
        {
            if (_button == null) _button = FindDownloadProfileButton(); Apply();
            if (!Plugin.FikaInstalled) return;                                                                          // нет Fika — кнопки не существует, выходим

            var button = FindDownloadProfileButton();
            if (button != null)
                button.SetActive(!Plugin.DisableDownloadProfileButton.Value);
            else
                Logger.LogWarning("DownloadProfile button not found");
        }
    } 
}
//====================================================================================================================//