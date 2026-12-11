//====================================================================================================================//
using BepInEx.Logging;
using SPT.Reflection.Patching;
using System;
using System.Reflection;
using LoggerInstance = BepInEx.Logging.Logger;
//====================================================================================================================//
namespace NoTDifficult.MiniMiyukiUIHunter.Patches
{
    internal class BasePatchModule : ModulePatch
    {
        protected override MethodBase GetTargetMethod() 
        {
            throw new NotImplementedException();
        }
//====================================================================================================================//
protected static ManualLogSource CreateLoggerSource(string sourceName)
        {
            return LoggerInstance.CreateLogSource($"{PluginInfo.Name}.{sourceName}");
        }
    }
}
//====================================================================================================================//