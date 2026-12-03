using System;
using UnityEngine;

namespace OutwardBasicChatCommands.Utility.Helpers
{
    public static class ClipboardHelpers
    {
        public static bool TrySetText(string text)
        {
            if (string.IsNullOrEmpty(text))
            {
                return false;
            }

            try
            {
                GUIUtility.systemCopyBuffer = text;
                return string.Equals(GUIUtility.systemCopyBuffer, text, StringComparison.Ordinal);
            }
            catch (Exception ex)
            {
                OBCC.LogMessage($"ClipboardHelpers@TrySetText failed: {ex.Message}");
                return false;
            }
        }
    }
}
