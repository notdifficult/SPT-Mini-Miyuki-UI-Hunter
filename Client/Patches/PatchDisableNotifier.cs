//====================================================================================================================//
//=================================== By NoT-Difficult! ==============================================================//
//====================================================================================================================// 
using BepInEx.Logging;
using UnityEngine;
using EFT.UI;
using HarmonyLib;
using SPT.Reflection.Patching;
using System.Reflection;
//====================================================================================================================//
namespace NoTDifficult.MiniMiyukiUIHunter.Patches
{
    internal class PatchDisableNotifier : BasePatchModule                                                               // Скрывает контейнер уведомлений (Notifier) в верхней части нижней панели.SetActive на самом объекте — уведомления перестают отображаться целиком.
    {
        private static new readonly ManualLogSource Logger =
            CreateLoggerSource(nameof(PatchDisableNotifier));
        
        private static GameObject _notifier;
        private static float _nextRetry;

        protected override MethodBase GetTargetMethod()
        {
            Logger.LogInfo("Try To Find Method For Patch");
            return AccessTools.Method(typeof(MenuTaskBar), nameof(MenuTaskBar.Awake));
        }

        [PatchPostfix]
        public static void Postfix() { Apply(); }
        public static void ApplyNow() { Apply(); }
        public static void Tick()
        {
            if (_notifier != null && !Plugin.DisableNotifier.Value) return;
            if (Time.realtimeSinceStartup < _nextRetry) return;
            _nextRetry = Time.realtimeSinceStartup + 0.5f;

            Apply();
        }

        private static void Apply()
        {
            if (_notifier == null)
            {
                _notifier = FindNotifier();
                if (_notifier == null) return;
            }

            bool hide = Plugin.DisableNotifier.Value;
            _notifier.SetActive(!hide);
        }
        
        private static GameObject FindNotifier()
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
                    var notifier = t.Find("Content/UpperPart/Notifier");
                    if (notifier == null)
                        Logger.LogWarning("BottomPanel found, but Content/UpperPart/Notifier not found");

                    return notifier != null ? notifier.gameObject : null;
                }
            Logger.LogWarning("BottomPanel not found");
            return null;
        }
    }
}