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
        public static void Postfix(ConfigCartridge __instance,
            ref string ____outputText,
            ref Device ____scannedDevice)
        {
            // Append device slot info to device info
            SlotConfigurationCartridge.LogInfo($"ReadLogicText postfix: Device {____scannedDevice?.name}");
            if (____scannedDevice != null)
            {
                SlotConfigurationCartridge.LogInfo($"ReadLogicText postfix: Text {____outputText}");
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

                    if (____scannedDevice is IProxySlot)
                    {
                        var slot = ____scannedDevice.GetSlot(255);
                        if (slot != null)
                        {
                            stringBuilder.AppendFormat("\n\n<color=yellow>Proxy slot 255 ... {0}</color>", slot.DisplayName);
                            stringBuilder.Append("\n\n<color=grey>For more information check the targeted proxy device.</color>");
                        }
                    }

                    ____outputText += stringBuilder.ToString();
                    SlotConfigurationCartridge.LogInfo($"ReadLogicText postfix: Final text {____outputText}");
                }
            }
        }
    }
}
