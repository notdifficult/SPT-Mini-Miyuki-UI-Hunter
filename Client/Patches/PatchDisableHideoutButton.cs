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
    internal class PatchDisableHideoutButton : BasePatchModule
    {
        private new static readonly ManualLogSource Logger = CreateLoggerSource(nameof(PatchDisableHideoutButton));
        
        private static GameObject _button;                                                                              // Кэш кнопки, захваченный при Awake меню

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
            if (_button == null)                                                                                     // Объект-могли уничтожить при смене сцены — ищем заново
                _button = FindHideoutButton();

            if (_button != null)
                _button.SetActive(!Plugin.DisableHideoutButton.Value);
            else
                Logger.LogWarning("Hideout Button not found");
        }
//====================================================================================================================//// GameObject. Find не видит неактивные объекты, поэтому ищем от живого корня с включением выключенных
        private static GameObject FindHideoutButton()
        {
            var root = GameObject.Find("/Preloader UI/Preloader UI");
            if (root == null)
            {
                Logger.LogWarning("Preloader UI root not found");
                return null;
            }

            foreach (var t in root.GetComponentsInChildren<Transform>(true))
                if (t.name == "Hideout")
                    return t.gameObject;

            return null;
        }
    }
}
//====================================================================================================================//