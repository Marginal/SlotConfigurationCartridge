using System;
using System.Text;
using HarmonyLib;
using Assets.Scripts.Objects.Items;
using Assets.Scripts.Objects.Motherboards;
using Assets.Scripts.Objects.Pipes;

namespace SlotConfigurationCartridge
{
    [HarmonyPatch(typeof(ConfigCartridge), "ReadLogicText")]
    class Patch
    {
        /*
        static void Prefix(ConfigCartridge __instance,
            ref Device __state,
            ref Device ____lastScannedDevice)
        {
            // Record last scanned device so in Postfix we can tell if its changed
            __state = ____lastScannedDevice;
            SlotConfigurationCartridge.Log($"ReadLogicText prefix: Device {__state?.name}");
        }
        */

        public static void Postfix(ConfigCartridge __instance,
            ref string ____outputText,
            ref Device ____scannedDevice)
        {
            // Append device slot info to device info
            SlotConfigurationCartridge.Log($"ReadLogicText postfix: Device {____scannedDevice?.name}");
            if (____scannedDevice != null)
            {
                SlotConfigurationCartridge.Log($"ReadLogicText postfix: Text {____outputText}");
                lock (____outputText)
                {
                    StringBuilder stringBuilder = new StringBuilder();
                    for (int slotId = 0; slotId < ____scannedDevice.Slots.Count; slotId++)
                    {
                        stringBuilder.AppendFormat("\n\n<color=yellow>Slot {0} ... {1}</color>", slotId, ____scannedDevice.Slots[slotId].DisplayName);
                        // Iterate through all slot logic types and show those that exist on this Device
                        for (int logicSlotIndex = 0; logicSlotIndex < Logicable.LogicSlotTypes.Length; logicSlotIndex++)
                        {
                            LogicSlotType logicSlotType = Logicable.LogicSlotTypes[logicSlotIndex];
                            if (____scannedDevice.CanLogicRead(logicSlotType, slotId))
                            {
                                stringBuilder.AppendFormat("\n{0} ... {1}{2}{3}",
                                    Logicable.LogicSlotTypeStrings[logicSlotIndex],
                                    ____scannedDevice.CanLogicWrite(logicSlotType, slotId) ? "<color=grey>" : "<color=green>",
                                    Math.Round(____scannedDevice.GetLogicValue(logicSlotType, slotId), 3).ToString(),
                                    "</color>");
                            }
                        }
                    }
                    ____outputText += stringBuilder.ToString();
                    SlotConfigurationCartridge.Log($"ReadLogicText postfix: Final text {____outputText}");
                }
            }
        }
    }
}
