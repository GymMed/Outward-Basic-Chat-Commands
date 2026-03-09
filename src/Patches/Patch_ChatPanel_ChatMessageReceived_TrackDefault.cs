using HarmonyLib;
using OutwardBasicChatCommands.Utility.Helpers;

namespace OutwardBasicChatCommands.Patches
{
    [HarmonyPatch(typeof(ChatPanel), nameof(ChatPanel.ChatMessageReceived))]
    public static class Patch_ChatPanel_ChatMessageReceived_TrackDefault
    {
        static void Prefix(ChatPanel __instance, string _senderCharUID)
        {
            bool isSystemMessage = _senderCharUID == "System";

            if (!isSystemMessage)
            {
                ChatMaxMessagesTracker.TrackCurrentValue(__instance);
            }
        }
    }
}
