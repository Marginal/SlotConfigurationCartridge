using BepInEx;
using HarmonyLib;

namespace SlotConfigurationCartridge
{
    [BepInPlugin(PluginInfo.PLUGIN_GUID, PluginInfo.PLUGIN_NAME, PluginInfo.PLUGIN_VERSION)]
    public class SlotConfigurationCartridge : BaseUnityPlugin
    {
        internal static SlotConfigurationCartridge instance { get; private set; }

        private void Awake()
        {
            instance = this;
            Log("Awake!");
            var harmony = new Harmony(PluginInfo.PLUGIN_GUID);
            harmony.PatchAll();
            Log("Patched!");
        }

        internal static void Log(object payload)
        {
            #if DEBUG
            instance.Logger.LogInfo(payload);
            #endif
        }
    }
}
