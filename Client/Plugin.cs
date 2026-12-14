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
//====================================================================================================================//
        // MODS CONFIG
        public static ConfigEntry<bool> DisableDownloadProfileButton;                                                   
        public static ConfigEntry<bool> DisableFikaGroupBorder;
        public static ConfigEntry<bool> DisablePveMainText;
        public static ConfigEntry<bool> DisableFikaDescription;
        // TASKBAR
        public static ConfigEntry<bool> DisableMainMenuButton;
        public static ConfigEntry<bool> DisableHideoutButton;
        public static ConfigEntry<bool> DisableCharacterButton;
        public static ConfigEntry<bool> DisableMerchantsButton;
        public static ConfigEntry<bool> DisableFleaMarketButton;
        public static ConfigEntry<bool> DisableEditBuildButton;
        public static ConfigEntry<bool> DisableHandbookButton;
        public static ConfigEntry<bool> DisableChatButton;
        public static ConfigEntry<bool> DisableSettingsButton;
        // QuickTab
        public static ConfigEntry<bool> DisableQuickUsePanel;
        public static ConfigEntry<bool> DisableQuickUseHeader;
        public static ConfigEntry<bool> DisableFastAccessSlots;
        public static ConfigEntry<bool> DisableNumericalSlots;
        // Other Config
        public static ConfigEntry<bool> DisableBottomPanelBackground;
        public static ConfigEntry<bool> DisableToggleGameModeGlow;
        public static ConfigEntry<bool> DisableUpperPartAlphaLabel;
        public static ConfigEntry<bool> DisableNotifier;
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
        // stash
        public static ConfigEntry<bool> DisableStashTopPanel;
        public static ConfigEntry<bool> DisableStashBorder;
        public static ConfigEntry<bool> DisableStashFilterPanel;
        public static ConfigEntry<bool> DisableStashBottomLeftPanel;
        public static ConfigEntry<bool> DisableStashMoneyCount;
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
            // TASKBAR
            DisableMainMenuButton.SettingChanged += (s, e) => PatchDisableMainMenuButton.ApplyNow(); 
            DisableHideoutButton.SettingChanged += (s, e) => PatchDisableHideoutButton.ApplyNow(); 
            DisableCharacterButton.SettingChanged += (s, e) => PatchDisableCharacterButton.ApplyNow();
            DisableMerchantsButton.SettingChanged += (s, e) => PatchDisableMerchantsButton.ApplyNow();
            DisableFleaMarketButton.SettingChanged += (s, e) => PatchDisableFleaMarketButton.ApplyNow();
            DisableEditBuildButton.SettingChanged += (s, e) => PatchDisableEditBuildButton.ApplyNow();
            DisableHandbookButton.SettingChanged += (s, e) => PatchDisableHandbookButton.ApplyNow();
            DisableChatButton.SettingChanged += (s, e) => PatchDisableChatButton.ApplyNow();
            DisableSettingsButton.SettingChanged += (s, e) => PatchDisableSettingsButton.ApplyNow();
            // Quick tab
            DisableQuickUsePanel.SettingChanged += (_, _) => PatchHideQuickUsePanel.ApplyNow();
            DisableQuickUseHeader.SettingChanged += (_, _) => PatchHideQuickUsePanel.ApplyNow();
            DisableFastAccessSlots.SettingChanged += (_, _) => PatchHideQuickUsePanel.ApplyNow();
            DisableNumericalSlots.SettingChanged += (_, _) => PatchHideQuickUsePanel.ApplyNow();
            // OTHER
            DisableBottomPanelBackground.SettingChanged += (s, e) => PatchDisableBottomPanelBackground.ApplyNow();
            DisableToggleGameModeGlow.SettingChanged += (s, e) => PatchDisableToggleGameModeGlow.ApplyNow();
            DisableUpperPartAlphaLabel.SettingChanged += (s, e) => PatchDisableUpperPartAlphaLabel.ApplyNow();
            DisableNotifier.SettingChanged += (_, _) => PatchDisableNotifier.ApplyNow();
            // Matchmaker
            DisableLocationDescription.SettingChanged += (_, _) => PatchHideMatchmakerElements.ApplyNow();
            DisableIconsPanel.SettingChanged += (_, _) => PatchHideMatchmakerElements.ApplyNow();
            DisableMainCaption.SettingChanged += (_, _) => PatchHideMatchmakerElements.ApplyNow();
            DisableSubCaption.SettingChanged += (_, _) => PatchHideMatchmakerElements.ApplyNow();
            DisableLocationTemplate.SettingChanged += (_, _) => PatchHideMatchmakerElements.ApplyNow();
            // Matchmaker LOADING
            DisableLoadingLogo.SettingChanged += (_, _) => PatchDisableRaidLoadingElements.ApplyNow();
            DisableLoadingBannerPanel.SettingChanged += (_, _) => PatchDisableRaidLoadingElements.ApplyNow();
            DisableLoadingLocationNamePanel.SettingChanged += (_, _) => PatchDisableRaidLoadingElements.ApplyNow();
            DisableLoadingLoader.SettingChanged += (_, _) => PatchDisableRaidLoadingElements.ApplyNow();
            DisableLoadingCaptionsHolder.SettingChanged += (_, _) => PatchDisableRaidLoadingElements.ApplyNow();
            // stash
            DisableStashTopPanel.SettingChanged += (_, _) => PatchHideStashPanelElements.ApplyNow();
            DisableStashBorder.SettingChanged += (_, _) => PatchHideStashPanelElements.ApplyNow();
            DisableStashFilterPanel.SettingChanged += (_, _) => PatchHideStashPanelElements.ApplyNow();
            DisableStashBottomLeftPanel.SettingChanged += (_, _) => PatchHideStashPanelElements.ApplyNow();
            DisableStashMoneyCount.SettingChanged += (_, _) => PatchHideStashPanelElements.ApplyNow();

            // Addons M.M.U.H.
            LogSpamSuppressorEnabled.SettingChanged += (s, e) => LogSpamSuppressor.SetEnabled(LogSpamSuppressorEnabled.Value); //new LogSpamSuppressor().Enable(); //LogSpamSuppressor.Enable(new Harmony("NoTDifficult.MiniMiykiUIHunter"));
            
            // --- Включение глушителя логов ---
            LogSpamSuppressor.Enable(_harmony);
            LogSpamSuppressor.SetEnabled(LogSpamSuppressorEnabled.Value);
            
            //==========================================================================================================// --- Включение патчей кнопки ---
            // TASKBAR
            new Patches.PatchDisableMainMenuButton().Enable();
            new Patches.PatchDisableHideoutButton().Enable();
            new Patches.PatchDisableCharacterButton().Enable();
            new Patches.PatchDisableFleaMarketButton().Enable();
            new Patches.PatchDisableMerchantsButton().Enable();
            new Patches.PatchDisableEditBuildButton().Enable();
            new Patches.PatchDisableHandbookButton().Enable();
            new Patches.PatchDisableChatButton().Enable();
            new Patches.PatchDisableSettingsButton().Enable();
            // OTHER
            new Patches.PatchDisableBottomPanelBackground().Enable();
            new Patches.PatchDisableToggleGameModeGlow().Enable();
            new Patches.PatchDisableUpperPartAlphaLabel().Enable();
            new Patches.PatchDisableNotifier().Enable();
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
            
            // TASKBAR
            DisableMainMenuButton = Config.Bind(
                "2. TaskBar Settings",
                "Hide - MainMenu Button",
                false,
                "Скрывает кнопку MainMenu в таскбаре. (главное меню)"
            );
            
            DisableHideoutButton = Config.Bind(
                "2. TaskBar Settings",
                "Hide - Hideout Button",
                false,
                "Скрывает кнопку Hideout в таскбаре. (убежище)"
            );
            
            DisableCharacterButton = Config.Bind(
                "2. TaskBar Settings",
                "Hide - Character Button",
                false,
                "Скрывает кнопку Character в таскбаре. (персонаж)"
            );
            
            DisableMerchantsButton = Config.Bind(
                "2. TaskBar Settings",
                "Hide - Merchants Button",
                false,
                "Скрывает кнопку Merchants в таскбаре. (трейдеры)"
            );
            
            DisableFleaMarketButton = Config.Bind(
                "2. TaskBar Settings",
                "Hide - FleaMarket Button",
                false,
                "Скрывает кнопку FleaMarket в таскбаре. (барахолка)"
            );
            
            DisableEditBuildButton = Config.Bind(
                "2. TaskBar Settings",
                "Hide - EditBuild Button",
                false,
                "Скрывает кнопку EditBuild в таскбаре. (сборки)"
            );
            
            DisableHandbookButton = Config.Bind(
                "2. TaskBar Settings",
                "Hide - Handbook Button",
                false,
                "Скрывает кнопку Handbook в таскбаре. (справочник)"
            );
            
            DisableChatButton = Config.Bind(
                "2. TaskBar Settings",
                "Hide - Chat Button",
                false,
                "Скрывает кнопку Chat в таскбаре. (сообщения)"
            );
            
            DisableSettingsButton = Config.Bind(
                "2. TaskBar Settings",
                "Hide - Settings Button",
                false,
                "Скрывает кнопку Settings в таскбаре. (настройки игры)"
            );
            
            // QUICKTAB
            DisableQuickUsePanel = Config.Bind(
                "3. QuickTab Settings", "Hide - Quick Use Panel", false,
                "Скрывает панель быстрого доступа в инвентаре."
            );

            DisableQuickUseHeader = Config.Bind(
                "3. QuickTab Settings", "Hide - Quick Use Header", false,
                "Скрывает заголовок панели быстрого доступа."
            );

            DisableFastAccessSlots = Config.Bind(
                "3. QuickTab Settings", "Hide - Fast Access Slots", false,
                "Скрывает слоты быстрого доступа."
            );

            DisableNumericalSlots = Config.Bind(
                "3. QuickTab Settings", "Hide - Numerical Slots", false,
                "Скрывает нумерованные слоты."
            );

            // OTHER
            DisableBottomPanelBackground = Config.Bind(
                "4. Other Settings",
                "Hide - T.B. Background",
                false,
                "Скрывает Background в таскбаре. (черная полоска)"
            );
            
            DisableToggleGameModeGlow = Config.Bind(
                "4. Other Settings",
                "Hide - GameMode Glow",
                false,
                "Скрывает GameMode Glow справа внизу. (PVE синее свечение)"
            );
            
            DisableUpperPartAlphaLabel = Config.Bind(
                "4. Other Settings",
                "Hide - Alpha Label",
                false,
                "Скрывает Alpha Label внизу слева. (версия игры, FIKA, SPT)"
            );
            
            DisableNotifier = Config.Bind(
                "4. Other Settings",
                "Hide - Notifier",
                false,
                "Скрывает контейнер уведомлений в нижней панели меню."
            );
            
            // Matchmaker
            DisableLocationDescription = Config.Bind(
                "5. Matchmaker settings", "Hide - Location Description", false,
                "Скрывает описание локации на экране выбора карты."
            );

            DisableIconsPanel = Config.Bind(
                "5. Matchmaker settings", "Hide - Icons Panel", false,
                "Скрывает панель иконок в описании локации."
            );

            DisableMainCaption = Config.Bind(
                "5. Matchmaker settings", "Hide - Main Cation", false,
                "Скрывает главный заголовок экрана выбора локации."
            );

            DisableSubCaption = Config.Bind(
                "5. Matchmaker settings", "Hide - Sub Cation", false,
                "Скрывает подзаголовок экрана выбора локации."
            );

            DisableLocationTemplate = Config.Bind(
                "5. Matchmaker settings", "Hide - Location Terminal (test)", false,
                "Скрывает терминал на карте.(карта которой нет в игре)"
            );
            
            // Matchmaker Loading settings - Matchmaker Time Has Come
            DisableLoadingLogo = Config.Bind(
                "6. Matchmaker Loading settings", "Hide - Raid Loading Logo", false,
                "Скрывает графику логотипа на экране загрузки рейда."
            );

            DisableLoadingBannerPanel = Config.Bind(
                "6. Matchmaker Loading settings", "Hide - Raid Loading Banner Panel", false,
                "Скрывает баннер на экране загрузки рейда."
            );

            DisableLoadingLocationNamePanel = Config.Bind(
                "6. Matchmaker Loading settings", "Hide - Raid Loading Location Name Panel", false,
                "Скрывает панель названия локации на экране загрузки рейда."
            );

            DisableLoadingLoader = Config.Bind(
                "6. Matchmaker Loading settings", "Hide - Raid Loading Loader", false,
                "Скрывает индикатор загрузки на экране загрузки рейда."
            );

            DisableLoadingCaptionsHolder = Config.Bind(
                "6. Matchmaker Loading settings", "Hide - Raid Loading Captions Holder", false,
                "Скрывает подписи на экране загрузки рейда."
            );
            
            // Stash
            DisableStashTopPanel = Config.Bind(
                "7. Stash Settings", "Hide - Stash Top Panel", false,
                "Скрывает верхнюю панель схрона в инвентаре."
            );

            DisableStashBorder = Config.Bind(
                "7. Stash Settings", "Hide - Stash Border", false,
                "Скрывает рамку панели схрона."
            );

            DisableStashFilterPanel = Config.Bind(
                "7. Stash Settings", "Hide - Stash Filter Panel", false,
                "Скрывает панель фильтров схрона."
            );

            DisableStashBottomLeftPanel = Config.Bind(
                "7. Stash Settings", "Hide - Stash Bottom Left Panel", false,
                "Скрывает нижнюю левую панель схрона."
            );

            DisableStashMoneyCount = Config.Bind(
                "7. Stash Settings", "Hide - Stash Money Count", false,
                "Скрывает счётчик денег в панели схрона."
            );

            
            
            
            
            
            // Mods
            DisableDownloadProfileButton = Config.Bind(
                "FIKA Mod Settings",
                "Hide - Download Profile Button",                                                                   //old (Require-Restart)
                FikaInstalled,                                                                                          // без Fika смысла нет — по умолчанию выключено
                FikaInstalled
                        ? "HIDE - Download Profile Button"
                        : "NO FIKA MOD — BUTTON NOT AVAILABLE"
            );
            
            DisableFikaGroupBorder = Config.Bind(
                "FIKA Mod Settings",
                "Hide - Group Menu Border",
                FikaInstalled,                                                                                          // без Fika смысла нет — по умолчанию выключено
                FikaInstalled
                        ? "Делает прозрачным фон окна группы в меню."
                        : "NO FIKA MOD — BUTTON NOT AVAILABLE"
            );
            
            DisablePveMainText = Config.Bind(
                "FIKA Mod Settings",
                "Hide - PVE Main Text",
                FikaInstalled,
                FikaInstalled
                    ? "Скрывает надпись PVE в углу"
                    : "NO FIKA MOD — BUTTON NOT AVAILABLE"
            );

            DisableFikaDescription = Config.Bind(
                "FIKA Mod Settings",
                "Hide - FIKA Description Text",
                FikaInstalled,
                FikaInstalled
                    ? "Скрывает надпись FIKA PVE в углу"
                    : "NO FIKA MOD — BUTTON NOT AVAILABLE"
            );
            
        }
        
        
        
        private void Update()
        {
            Patches.PatchHideMatchmakerElements.Tick();
            Patches.PatchDisableFikaGroupBorder.Tick();
            Patches.PatchDisableRaidLoadingElements.Tick();
            Patches.PatchDisableNotifier.Tick();
            Patches.PatchHideQuickUsePanel.Tick();
            Patches.PatchHideStashPanelElements.Tick();
        }
    }
}
//====================================================================================================================//