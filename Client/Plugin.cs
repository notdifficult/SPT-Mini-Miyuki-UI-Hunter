//====================================================================================================================//
//=================================== By NoT-Difficult! ==============================================================//
//====================================================================================================================//
using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using HarmonyLib;
using NoTDifficult.MiniMiyukiUIHunter.Patches;
using System;
using System.Linq;
//using UnityEngine;
//====================================================================================================================//
namespace NoTDifficult.MiniMiyukiUIHunter
{
    [BepInPlugin(PluginInfo.PluginID, PluginInfo.Name, PluginInfo.PluginVersion)]
    public class Plugin : BaseUnityPlugin
    {
        public static ManualLogSource LogSource;
        private Harmony _harmony;
//====================================================================================================================//// ===== Настройки =====
        // MODS
        public static ConfigEntry<bool> DisableDownloadProfileButton;                                                   //old public static ConfigEntry<bool> DisableDownloadProfileButton { get; set; }
        // EFT UI
        public static ConfigEntry<bool> DisableMainMenuButton;
        public static ConfigEntry<bool> DisableHideoutButton;
        public static ConfigEntry<bool> DisableCharacterButton;
        public static ConfigEntry<bool> DisableMerchantsButton;
        public static ConfigEntry<bool> DisableFleaMarketButton;
        public static ConfigEntry<bool> DisableEditBuildButton;
        public static ConfigEntry<bool> DisableChatButton;
        public static ConfigEntry<bool> DisableSettingsButton;
        // EFT UI Other
        public static ConfigEntry<bool> DisableBottomPanelBackground;
        public static ConfigEntry<bool> DisableToggleGameModeGlow;
        public static ConfigEntry<bool> DisableUpperPartAlphaLabel;
        // Addons M.M.U.H.
        public static ConfigEntry<bool> LogSpamSuppressorEnabled;
//====================================================================================================================//// ===== Проверка наличия Fika =====
        private static bool? _fikaInstalled;
        public static bool FikaInstalled =>
            _fikaInstalled ??= AppDomain.CurrentDomain.GetAssemblies()
                .Any(a => a.GetName().Name == "Fika.Core");
//====================================================================================================================//   
        private void Awake()
        {
            LogSource = Logger;
            LogSource.LogInfo("[SPT-Mini-Miyuki-UI-Hunter] - loaded!");                                                 // Enable your patches here. Each patch class inherits ModulePatch.// Uncomment the line below to enable the example patch:// new Patches.ExamplePatch().Enable();
            // BepIn Configuration Init
            InitialConfiguration();
            // BepIn Plugin Init
            _harmony = new Harmony("NoTDifficult.MiniMiyukiUIHunter");
            
            //==========================================================================================================// --- Подписки на изменения настроек (до включения патчей) ---
            // MODS
            DisableDownloadProfileButton.SettingChanged += (s, e) => PatchDisableDownloadProfileButton.ApplyNow();  //new PatchDisableDownloadProfileButton().Enable();
            // EFT UI
            DisableMainMenuButton.SettingChanged += (s, e) => PatchDisableMainMenuButton.ApplyNow(); 
            DisableHideoutButton.SettingChanged += (s, e) => PatchDisableHideoutButton.ApplyNow(); 
            DisableCharacterButton.SettingChanged += (s, e) => PatchDisableCharacterButton.ApplyNow();
            DisableMerchantsButton.SettingChanged += (s, e) => PatchDisableMerchantsButton.ApplyNow();
            DisableFleaMarketButton.SettingChanged += (s, e) => PatchDisableFleaMarketButton.ApplyNow();
            DisableEditBuildButton.SettingChanged += (s, e) => PatchDisableEditBuildButton.ApplyNow();
            DisableChatButton.SettingChanged += (s, e) => PatchDisableChatButton.ApplyNow();
            DisableSettingsButton.SettingChanged += (s, e) => PatchDisableSettingsButton.ApplyNow();
            // EFT UI Other
            DisableBottomPanelBackground.SettingChanged += (s, e) => PatchDisableBottomPanelBackground.ApplyNow();
            DisableToggleGameModeGlow.SettingChanged += (s, e) => PatchDisableToggleGameModeGlow.ApplyNow();
            DisableUpperPartAlphaLabel.SettingChanged += (s, e) => PatchDisableUpperPartAlphaLabel.ApplyNow();
            // Addons M.M.U.H.
            LogSpamSuppressorEnabled.SettingChanged += (s, e) => LogSpamSuppressor.SetEnabled(LogSpamSuppressorEnabled.Value); //new LogSpamSuppressor().Enable(); //LogSpamSuppressor.Enable(new Harmony("NoTDifficult.MiniMiykiUIHunter"));
            
            // --- Включение глушителя логов ---
            LogSpamSuppressor.Enable(_harmony);
            LogSpamSuppressor.SetEnabled(LogSpamSuppressorEnabled.Value);
            
            //==========================================================================================================// --- Включение патчей кнопки ---
            // EFT UI
            new Patches.PatchDisableMainMenuButton().Enable();
            new Patches.PatchDisableHideoutButton().Enable();
            new Patches.PatchDisableCharacterButton().Enable();
            new Patches.PatchDisableFleaMarketButton().Enable();
            new Patches.PatchDisableMerchantsButton().Enable();
            new Patches.PatchDisableEditBuildButton().Enable();
            new Patches.PatchDisableChatButton().Enable();
            new Patches.PatchDisableSettingsButton().Enable();
            // EFT UI Other
            new Patches.PatchDisableBottomPanelBackground().Enable();
            new Patches.PatchDisableToggleGameModeGlow().Enable();
            new Patches.PatchDisableUpperPartAlphaLabel().Enable();
            // MODS
            new Patches.PatchDisableDownloadProfileButton().Enable(); Logger.LogInfo($"Plugin loaded. Fika installed: {FikaInstalled}");
        }
//====================================================================================================================//        
        public void InitialConfiguration()
        {
            // Addons M.M.U.H.
            LogSpamSuppressorEnabled = Config.Bind(
                "1. Addons settings",
                "Enable Log Suppressor",
                true,
                LogSpamSuppressor.GetPatternsDescription()                                                              // Глушить спам ошибок.
            );
            
            // EFT UI
            DisableHideoutButton = Config.Bind(
                "2. EFT UI Settings",
                "Hide - Hideout Button",
                false,
                "Скрывает кнопку Hideout в таскбаре. (убежище)"
            );
            
            DisableMainMenuButton = Config.Bind(
                "2. EFT UI Settings",
                "Hide - MainMenu Button",
                false,
                "Скрывает кнопку MainMenu в таскбаре. (главное меню)"
            );
            
            DisableCharacterButton = Config.Bind(
                "2. EFT UI Settings",
                "Hide - Character Button",
                false,
                "Скрывает кнопку Character в таскбаре. (персонаж)"
            );
            
            DisableMerchantsButton = Config.Bind(
                "2. EFT UI Settings",
                "Hide - Merchants Button",
                false,
                "Скрывает кнопку Merchants в таскбаре. (трейдеры)"
            );
            
            DisableFleaMarketButton = Config.Bind(
                "2. EFT UI Settings",
                "Hide - FleaMarket Button",
                false,
                "Скрывает кнопку FleaMarket в таскбаре. (барахолка)"
            );
            
            DisableEditBuildButton = Config.Bind(
                "2. EFT UI Settings",
                "Hide - EditBuild Button",
                false,
                "Скрывает кнопку EditBuild в таскбаре. (сборки)"
            );
            
            DisableChatButton = Config.Bind(
                "2. EFT UI Settings",
                "Hide - Chat Button",
                false,
                "Скрывает кнопку Chat в таскбаре. (сообщения)"
            );
            
            DisableSettingsButton = Config.Bind(
                "2. EFT UI Settings",
                "Hide - Settings Button",
                false,
                "Скрывает кнопку Settings в таскбаре. (настройки игры)"
            );
            
            // EFT UI Other
            DisableBottomPanelBackground = Config.Bind(
                "3. EFT UI Other Settings",
                "Hide - T.B. Background",
                false,
                "Скрывает Background в таскбаре. (черная полоска)"
            );
            
            DisableToggleGameModeGlow = Config.Bind(
                "3. EFT UI Other Settings",
                "Hide - GameMode Glow",
                false,
                "Скрывает GameMode Glow справа внизу. (PVE синее свечение)"
            );
            
            DisableUpperPartAlphaLabel = Config.Bind(
                "3. EFT UI Other Settings",
                "Hide - Alpha Label",
                false,
                "Скрывает Alpha Label внизу слева. (версия игры, FIKA, SPT)"
            );
            
            // Mods
            DisableDownloadProfileButton = Config.Bind(
                "4. Mod UI Settings",
                "Hide - Download Profile Button",                                                                   //old (Require-Restart)
                FikaInstalled,                                                                                          // без Fika смысла нет — по умолчанию выключено
                FikaInstalled
                        ? "HIDE - Download Profile Button"
                        : "NO FIKA MOD — BUTTON NOT AVAILABLE"
            );
        }
    }
}
//====================================================================================================================//