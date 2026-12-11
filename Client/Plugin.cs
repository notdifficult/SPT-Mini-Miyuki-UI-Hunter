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
        public static ConfigEntry<bool> DisableFikaGroupBorder;
        public static ConfigEntry<bool> DisablePveMainText;
        public static ConfigEntry<bool> DisableFikaDescription;
        // UI
        public static ConfigEntry<bool> DisableMainMenuButton;
        public static ConfigEntry<bool> DisableHideoutButton;
        public static ConfigEntry<bool> DisableCharacterButton;
        public static ConfigEntry<bool> DisableMerchantsButton;
        public static ConfigEntry<bool> DisableFleaMarketButton;
        public static ConfigEntry<bool> DisableEditBuildButton;
        public static ConfigEntry<bool> DisableHandbookButton;
        public static ConfigEntry<bool> DisableChatButton;
        public static ConfigEntry<bool> DisableSettingsButton;
        // UI Other
        public static ConfigEntry<bool> DisableBottomPanelBackground;
        public static ConfigEntry<bool> DisableToggleGameModeGlow;
        public static ConfigEntry<bool> DisableUpperPartAlphaLabel;
        // UI Matchmaker
        public static ConfigEntry<bool> DisableLocationDescription;
        public static ConfigEntry<bool> DisableIconsPanel;
        public static ConfigEntry<bool> DisableMainCaption;
        public static ConfigEntry<bool> DisableSubCaption;
        public static ConfigEntry<bool> DisableLocationTemplate;
        // UI Matchmaker Loading
        public static ConfigEntry<bool> DisableLoadingLogo;
        public static ConfigEntry<bool> DisableLoadingBannerPanel;
        public static ConfigEntry<bool> DisableLoadingLocationNamePanel;
        public static ConfigEntry<bool> DisableLoadingLoader;
        public static ConfigEntry<bool> DisableLoadingCaptionsHolder;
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
            DisableFikaGroupBorder.SettingChanged += (_, _) => PatchDisableFikaGroupBorder.ApplyNow();
            DisablePveMainText.SettingChanged += (_, _) => PatchDisableFikaGroupBorder.ApplyNow();
            DisableFikaDescription.SettingChanged += (_, _) => PatchDisableFikaGroupBorder.ApplyNow();
            // SPT MAIN MENU UI
            DisableMainMenuButton.SettingChanged += (s, e) => PatchDisableMainMenuButton.ApplyNow(); 
            DisableHideoutButton.SettingChanged += (s, e) => PatchDisableHideoutButton.ApplyNow(); 
            DisableCharacterButton.SettingChanged += (s, e) => PatchDisableCharacterButton.ApplyNow();
            DisableMerchantsButton.SettingChanged += (s, e) => PatchDisableMerchantsButton.ApplyNow();
            DisableFleaMarketButton.SettingChanged += (s, e) => PatchDisableFleaMarketButton.ApplyNow();
            DisableEditBuildButton.SettingChanged += (s, e) => PatchDisableEditBuildButton.ApplyNow();
            DisableHandbookButton.SettingChanged += (s, e) => PatchDisableHandbookButton.ApplyNow();
            DisableChatButton.SettingChanged += (s, e) => PatchDisableChatButton.ApplyNow();
            DisableSettingsButton.SettingChanged += (s, e) => PatchDisableSettingsButton.ApplyNow();
            // SPT MAIN MENU OTHER
            DisableBottomPanelBackground.SettingChanged += (s, e) => PatchDisableBottomPanelBackground.ApplyNow();
            DisableToggleGameModeGlow.SettingChanged += (s, e) => PatchDisableToggleGameModeGlow.ApplyNow();
            DisableUpperPartAlphaLabel.SettingChanged += (s, e) => PatchDisableUpperPartAlphaLabel.ApplyNow();
            // SPT UI Matchmaker
            DisableLocationDescription.SettingChanged += (_, _) => PatchHideMatchmakerElements.ApplyNow();
            DisableIconsPanel.SettingChanged += (_, _) => PatchHideMatchmakerElements.ApplyNow();
            DisableMainCaption.SettingChanged += (_, _) => PatchHideMatchmakerElements.ApplyNow();
            DisableSubCaption.SettingChanged += (_, _) => PatchHideMatchmakerElements.ApplyNow();
            DisableLocationTemplate.SettingChanged += (_, _) => PatchHideMatchmakerElements.ApplyNow();
            // SPT UI Matchmaker LOADING
            DisableLoadingLogo.SettingChanged += (_, _) => PatchDisableRaidLoadingElements.ApplyNow();
            DisableLoadingBannerPanel.SettingChanged += (_, _) => PatchDisableRaidLoadingElements.ApplyNow();
            DisableLoadingLocationNamePanel.SettingChanged += (_, _) => PatchDisableRaidLoadingElements.ApplyNow();
            DisableLoadingLoader.SettingChanged += (_, _) => PatchDisableRaidLoadingElements.ApplyNow();
            DisableLoadingCaptionsHolder.SettingChanged += (_, _) => PatchDisableRaidLoadingElements.ApplyNow();

            // Addons M.M.U.H.
            LogSpamSuppressorEnabled.SettingChanged += (s, e) => LogSpamSuppressor.SetEnabled(LogSpamSuppressorEnabled.Value); //new LogSpamSuppressor().Enable(); //LogSpamSuppressor.Enable(new Harmony("NoTDifficult.MiniMiykiUIHunter"));
            
            // --- Включение глушителя логов ---
            LogSpamSuppressor.Enable(_harmony);
            LogSpamSuppressor.SetEnabled(LogSpamSuppressorEnabled.Value);
            
            //==========================================================================================================// --- Включение патчей кнопки ---
            // SPT MAIN MENU UI
            new Patches.PatchDisableMainMenuButton().Enable();
            new Patches.PatchDisableHideoutButton().Enable();
            new Patches.PatchDisableCharacterButton().Enable();
            new Patches.PatchDisableFleaMarketButton().Enable();
            new Patches.PatchDisableMerchantsButton().Enable();
            new Patches.PatchDisableEditBuildButton().Enable();
            new Patches.PatchDisableHandbookButton().Enable();
            new Patches.PatchDisableChatButton().Enable();
            new Patches.PatchDisableSettingsButton().Enable();
            // SPT MAIN MENU UI OTHER
            new Patches.PatchDisableBottomPanelBackground().Enable();
            new Patches.PatchDisableToggleGameModeGlow().Enable();
            new Patches.PatchDisableUpperPartAlphaLabel().Enable();
            // SPT UI Matchmaker
            new Patches.PatchHideMatchmakerElements().Enable();
            // MODS
            new Patches.PatchDisableDownloadProfileButton().Enable(); Logger.LogInfo($"Plugin loaded. Fika installed: {FikaInstalled}");
            new Patches.PatchDisableFikaGroupBorder().Enable();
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
            
            // SPT MAIN MENU UI
            DisableMainMenuButton = Config.Bind(
                "2. Settings",
                "Hide - MainMenu Button",
                false,
                "Скрывает кнопку MainMenu в таскбаре. (главное меню)"
            );
            
            DisableHideoutButton = Config.Bind(
                "2. Settings",
                "Hide - Hideout Button",
                false,
                "Скрывает кнопку Hideout в таскбаре. (убежище)"
            );
            
            DisableCharacterButton = Config.Bind(
                "2. Settings",
                "Hide - Character Button",
                false,
                "Скрывает кнопку Character в таскбаре. (персонаж)"
            );
            
            DisableMerchantsButton = Config.Bind(
                "2. Settings",
                "Hide - Merchants Button",
                false,
                "Скрывает кнопку Merchants в таскбаре. (трейдеры)"
            );
            
            DisableFleaMarketButton = Config.Bind(
                "2. Settings",
                "Hide - FleaMarket Button",
                false,
                "Скрывает кнопку FleaMarket в таскбаре. (барахолка)"
            );
            
            DisableEditBuildButton = Config.Bind(
                "2. Settings",
                "Hide - EditBuild Button",
                false,
                "Скрывает кнопку EditBuild в таскбаре. (сборки)"
            );
            
            DisableHandbookButton = Config.Bind(
                "2. Settings",
                "Hide - Handbook Button",
                false,
                "Скрывает кнопку Handbook в таскбаре. (справочник)"
            );
            
            DisableChatButton = Config.Bind(
                "2. Settings",
                "Hide - Chat Button",
                false,
                "Скрывает кнопку Chat в таскбаре. (сообщения)"
            );
            
            DisableSettingsButton = Config.Bind(
                "2. Settings",
                "Hide - Settings Button",
                false,
                "Скрывает кнопку Settings в таскбаре. (настройки игры)"
            );
            
            // SPT MAIN MENU UI OTHER
            DisableBottomPanelBackground = Config.Bind(
                "3. Other Settings",
                "Hide - T.B. Background",
                false,
                "Скрывает Background в таскбаре. (черная полоска)"
            );
            
            DisableToggleGameModeGlow = Config.Bind(
                "3. Other Settings",
                "Hide - GameMode Glow",
                false,
                "Скрывает GameMode Glow справа внизу. (PVE синее свечение)"
            );
            
            DisableUpperPartAlphaLabel = Config.Bind(
                "3. Other Settings",
                "Hide - Alpha Label",
                false,
                "Скрывает Alpha Label внизу слева. (версия игры, FIKA, SPT)"
            );
            
            // SPT UI Matchmaker
            DisableLocationDescription = Config.Bind(
                "4. Matchmaker settings", "Hide - Location Description", false,
                "Скрывает описание локации на экране выбора карты."
            );

            DisableIconsPanel = Config.Bind(
                "4. Matchmaker settings", "Hide - Icons Panel", false,
                "Скрывает панель иконок в описании локации."
            );

            DisableMainCaption = Config.Bind(
                "4. Matchmaker settings", "Hide - Main Cation", false,
                "Скрывает главный заголовок экрана выбора локации."
            );

            DisableSubCaption = Config.Bind(
                "4. Matchmaker settings", "Hide - Sub Cation", false,
                "Скрывает подзаголовок экрана выбора локации."
            );

            DisableLocationTemplate = Config.Bind(
                "4. Matchmaker settings", "Hide - Location Terminal (test)", false,
                "Скрывает терминал на карте.(карта которой нет в игре)"
            );
            
            // Matchmaker Loading settings - Matchmaker Time Has Come
            DisableLoadingLogo = Config.Bind(
                "5. Matchmaker Loading settings", "Hide - Raid Loading Logo", false,
                "Скрывает графику логотипа на экране загрузки рейда."
            );

            DisableLoadingBannerPanel = Config.Bind(
                "5. Matchmaker Loading settings", "Hide - Raid Loading Banner Panel", false,
                "Скрывает баннер на экране загрузки рейда."
            );

            DisableLoadingLocationNamePanel = Config.Bind(
                "5. Matchmaker Loading settings", "Hide - Raid Loading Location Name Panel", false,
                "Скрывает панель названия локации на экране загрузки рейда."
            );

            DisableLoadingLoader = Config.Bind(
                "5. Matchmaker Loading settings", "Hide - Raid Loading Loader", false,
                "Скрывает индикатор загрузки на экране загрузки рейда."
            );

            DisableLoadingCaptionsHolder = Config.Bind(
                "5. Matchmaker Loading settings", "Hide - Raid Loading Captions Holder", false,
                "Скрывает подписи на экране загрузки рейда."
            );
            
            
            // Mods
            DisableDownloadProfileButton = Config.Bind(
                "6. Mod Settings",
                "Hide - Download Profile Button",                                                                   //old (Require-Restart)
                FikaInstalled,                                                                                          // без Fika смысла нет — по умолчанию выключено
                FikaInstalled
                        ? "HIDE - Download Profile Button"
                        : "NO FIKA MOD — BUTTON NOT AVAILABLE"
            );
            
            DisableFikaGroupBorder = Config.Bind(
                "6. Mod Settings",
                "Hide - Group Menu Border",
                FikaInstalled,                                                                                          // без Fika смысла нет — по умолчанию выключено
                FikaInstalled
                        ? "Делает прозрачным фон окна группы в меню."
                        : "NO FIKA MOD — BUTTON NOT AVAILABLE"
            );
            
            DisablePveMainText = Config.Bind(
                "6. Mod Settings",
                "Hide - PVE Main Text",
                FikaInstalled,
                FikaInstalled
                    ? "Скрывает надпись PVE в углу"
                    : "NO FIKA MOD — BUTTON NOT AVAILABLE"
            );

            DisableFikaDescription = Config.Bind(
                "6. Mod Settings",
                "Hide - FIKA Description Text",
                FikaInstalled,
                FikaInstalled
                    ? "Скрывает надпись FIKA PVE в углу"
                    : "NO FIKA MOD — BUTTON NOT AVAILABLE"
            );
            
        }
        
        
        
        private void Update()
        {
        //    Patches.PatchHideMatchmakerElements.Tick();
            Patches.PatchDisableFikaGroupBorder.Tick();
            Patches.PatchDisableRaidLoadingElements.Tick();
        }
    }
}
//====================================================================================================================//