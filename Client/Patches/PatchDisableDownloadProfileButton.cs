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
        protected override MethodBase GetTargetMethod()
        {
            Logger.LogInfo("Try To Find Method For Patch");                                                             // Target the method you want to patch.  This example patches Player.Jump() as a demonstration.
            return AccessTools.Method(typeof(MenuTaskBar), nameof(MenuTaskBar.Awake));
        }
//====================================================================================================================// 
        [PatchPostfix]
        public static void Postfix(Dictionary<EMenuType, AnimatedToggle> ____toggleButtons, Dictionary<EMenuType, HoverTooltipArea> ____hoverTooltipAreas, ref GameObject[] ____newInformation)
        {
            var DownloadProfileButton = GameObject.Find("/Preloader UI/Preloader UI/BottomPanel/Content/TaskBar/Tabs/DownloadProfile/");

            if (Plugin.DisableDownloadProfileButton.Value)
            {
                DownloadProfileButton.SetActive(false);
            }
            else
            {
                DownloadProfileButton.SetActive(true);
            }  
        }
    } 
}
//====================================================================================================================//