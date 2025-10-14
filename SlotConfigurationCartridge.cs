using System;
using BepInEx;
using HarmonyLib;

namespace SlotConfigurationCartridge
{
    public static class PluginInfo
    {
        public const string PLUGIN_GUID = "uk.org.marginal.stationeers.SlotConfigurationCartridge";
        public const string PLUGIN_NAME = "Slot Configuration Cartridge";
        public const string PLUGIN_VERSION = "1.1.0";
    }

    [BepInPlugin(PluginInfo.PLUGIN_GUID, PluginInfo.PLUGIN_NAME, PluginInfo.PLUGIN_VERSION)]
    public class SlotConfigurationCartridge : BaseUnityPlugin
    {
        internal static SlotConfigurationCartridge instance { get; private set; }

        private void Awake()
        {
            instance = this;
            try
            {
                LogInfo("Awake!");
                var harmony = new Harmony(PluginInfo.PLUGIN_GUID);
                harmony.PatchAll();
                LogInfo("Patched!");
            }
            catch (Exception e)
            {
                LogError($"Patching failed: {e}");
            }
        }

        internal static void LogInfo(object payload)
        {
            #if DEBUG
            instance.Logger.LogInfo(payload);
            #endif
        }

        internal static void LogError(object payload)
        {
            instance.Logger.LogError(payload);
        }
    }
}
