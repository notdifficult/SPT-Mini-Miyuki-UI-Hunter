//====================================================================================================================//
//=================================== By NoT-Difficult! ==============================================================//
//====================================================================================================================//
using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using HarmonyLib;
using NoTDifficult.MiniMiyukiUIHunter.Patches;
//====================================================================================================================//
namespace NoTDifficult.MiniMiyukiUIHunter
{
    [BepInPlugin(PluginInfo.PluginID, PluginInfo.Name, PluginInfo.PluginVersion)]
    public class Plugin : BaseUnityPlugin
    {
        public static ManualLogSource LogSource;
//====================================================================================================================//
        public static ConfigEntry<bool> DisableDownloadProfileButton { get; set; }
        public static ConfigEntry<bool> LogSpamSuppressorEnabled;
        private Harmony _harmony;
//====================================================================================================================//   
        private void Awake()
        {
            LogSource = Logger;
            LogSource.LogInfo("[SPT-Mini-Miyuki-UI-Hunter] - loaded!");                                                 // Enable your patches here. Each patch class inherits ModulePatch.// Uncomment the line below to enable the example patch:// new Patches.ExamplePatch().Enable();
            // BepIn Configuration Init
            InitialConfiguration();
            // BepIn Plugin Init
            new PatchDisableDownloadProfileButton().Enable();
            //new LogSpamSuppressor().Enable(); //LogSpamSuppressor.Enable(new Harmony("NoTDifficult.MiniMiykiUIHunter"));
            _harmony = new Harmony("NoTDifficult.MiniMiyukiUIHunter");
            LogSpamSuppressorEnabled.SettingChanged += (s, e) =>
                LogSpamSuppressor.SetEnabled(LogSpamSuppressorEnabled.Value);
            LogSpamSuppressor.Enable(_harmony);
            LogSpamSuppressor.SetEnabled(LogSpamSuppressorEnabled.Value);
        }
//====================================================================================================================//        
        public void InitialConfiguration()
        {
            DisableDownloadProfileButton = Config.Bind(
                "1. Settings",
                "Disable Download Profile Button (Require-Restart)",
                true
            );
            
            LogSpamSuppressorEnabled = Config.Bind(
                "1. Settings",
                "Enable Log Suppressor (Instant)",
                true,
                //"Глушить спам ошибок. Работает сразу, без перезапуска."
                LogSpamSuppressor.GetPatternsDescription()
            );
        }
    }
}
//====================================================================================================================//