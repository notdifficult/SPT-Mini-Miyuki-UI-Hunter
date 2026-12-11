//====================================================================================================================//
//=================================== By NoT-Difficult! ==============================================================//
//====================================================================================================================// 
using BepInEx.Configuration;
using BepInEx.Logging;
using HarmonyLib;
using SPT.Reflection.Patching;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using EFT.UI;
//====================================================================================================================//
namespace NoTDifficult.MiniMiyukiUIHunter.Patches
{
    internal class PatchHideMatchmakerElements : BasePatchModule
    {
        private static new readonly ManualLogSource Logger = CreateLoggerSource(nameof(PatchHideMatchmakerElements));
        private static Transform _anchor;     
        private static readonly Dictionary<string, GameObject> _cache = new Dictionary<string, GameObject>();

        protected override MethodBase GetTargetMethod()
        {
            Logger.LogInfo("Try To Find Method For Patch");
            
            var type = AccessTools.TypeByName("EFT.UI.Matchmaker.MatchmakerLocationSelectionScreen") ?? AccessTools.TypeByName("MatchmakerLocationSelectionScreen"); // Ищем тип экрана выбора локации через рефлексию — без прямой ссылки на него

            if (type != null)
            {
                var awake = AccessTools.Method(type, "Awake");
                if (awake != null)
                {
                    Logger.LogInfo($"Target found: {type.FullName}.Awake");
                    return awake;
                }
                
                var show = AccessTools.Method(type, "Show");                                           // Тип есть, но своего Awake нет — пробуем метод показа экрана
                if (show != null)
                {
                    Logger.LogInfo($"Target found: {type.FullName}.Show (Awake отсутствует)");
                    return show;
                }
            }
            Logger.LogWarning("Matchmaker screen type not found, falling back to MenuTaskBar.Awake");
            return AccessTools.Method(typeof(MenuTaskBar), nameof(MenuTaskBar.Awake));
        }
//====================================================================================================================//
        [PatchPostfix]
        public static void Postfix() { Apply(); }
        public static void ApplyNow() { Apply(); }
        private static void Apply()
        {
            ApplyEntry(Plugin.DisableLocationDescription,
                () => FindUnderAnchor("Content/Location Info Panel/DescriptionPanel/Location Description"),
                "Location Description");

            ApplyEntry(Plugin.DisableIconsPanel,
                () => FindUnderAnchor("Content/Location Info Panel/DescriptionPanel/Bottom Panel/IconsPanel"),
                "IconsPanel");

            ApplyEntry(Plugin.DisableMainCaption,
                () => FindUnderAnchor("CaptionsHolder/MainCaption"),
                "MainCaption");

            ApplyEntry(Plugin.DisableSubCaption,
                () => FindUnderAnchor("CaptionsHolder/SubCation"),
                "SubCation");

            ApplyEntry(Plugin.DisableLocationTemplate,
                FindLocationTemplate,
                "Location Template(Clone) [child 20]");
        }
//====================================================================================================================//
        private static void ApplyEntry(ConfigEntry<bool> setting, System.Func<GameObject> finder, string label)
        {
            if (setting == null) return;                                                                                // конфиг ещё не привязан — ничего не делаем

            if (!_cache.TryGetValue(label, out var target) || target == null)
            {
                target = finder();
                if (target == null)
                {
                    Logger.LogWarning($"{label} not found");
                    return;
                }
                _cache[label] = target;
            }

            bool hide = setting.Value;
            target.SetActive(!hide);
            Logger.LogDebug($"{label} -> {(hide ? "hidden" : "visible")}");
        }
//====================================================================================================================//
        private static GameObject FindUnderAnchor(string relPath)                                                       
        {
            if (_anchor == null)
            {
                var root = GameObject.Find("/Menu UI");
                if (root == null)
                {
                    Logger.LogWarning("Menu UI root not found");
                    return null;
                }

                foreach (var t in root.GetComponentsInChildren<Transform>(true))
                    if (t.name == "Matchmaker Location Selection")
                    {
                        _anchor = t;
                        break;
                    }

                if (_anchor == null)
                {
                    Logger.LogWarning("Matchmaker Location Selection not found");
                    return null;
                }
            }

            var found = _anchor.Find(relPath);
            if (found == null)
            {
                Logger.LogWarning($"'{relPath}' not found");

                // Диагностика: если не нашлась подпись — вывести всех детей CaptionsHolder
                if (relPath.Contains("Caption"))
                {
                    var holder = _anchor.Find("CaptionsHolder");
                    if (holder != null)
                        foreach (Transform child in holder)
                            Logger.LogWarning($"  CaptionsHolder child: '{child.name}'");
                }
                return null;
            }
            return found.gameObject;
        }
//====================================================================================================================//
        private static GameObject FindLocationTemplate()
        {
            var container = FindUnderAnchor("Content/Map/Image/Paths Container");
            if (container == null) return null;

            if (container.transform.childCount <= 20)
            {
                Logger.LogWarning($"Paths Container has only {container.transform.childCount} children, no child 20");
                return null;
            }

            var child = container.transform.GetChild(20);
            Logger.LogInfo($"Paths Container child 20 = '{child.name}'");
            return child.gameObject;
        }
    }
}
//====================================================================================================================//