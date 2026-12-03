using OutwardBasicChatCommands.Utility.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OutwardBasicChatCommands.Utility.Helpers
{
    public static class ChatHelpers
    {
        public const string AllSelector = "*";

        public static bool IsAllSelector(string value)
        {
            return string.Equals(value?.Trim(), AllSelector, StringComparison.Ordinal);
        }

        public static bool ParseBoolean(string value, bool fallback = false)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return fallback;
            }

            switch (value.Trim().ToLowerInvariant())
            {
                case "true":
                case "1":
                case "yes":
                case "on":
                    return true;
                case "false":
                case "0":
                case "no":
                case "off":
                    return false;
                default:
                    return fallback;
            }
        }

        public static bool TryParseBoundedInt(string value, int fallback, int min, int max, out int result)
        {
            result = fallback;

            if (string.IsNullOrWhiteSpace(value))
            {
                return false;
            }

            if (!int.TryParse(value.Trim(), out int parsed) || parsed < min || parsed > max)
            {
                return false;
            }

            result = parsed;
            return true;
        }

        public static void PrintList(ChatPanel panel, bool isShort, Func<IEnumerable<string>> rowFactory, string summary, string header = null)
        {
            if (panel == null)
            {
                return;
            }

            if (!isShort && rowFactory != null)
            {
                if (!string.IsNullOrEmpty(header))
                {
                    SendChatLog(panel, header);
                }

                foreach (string row in rowFactory())
                {
                    SendChatLog(panel, row);
                }
            }

            if (!string.IsNullOrEmpty(summary))
            {
                SendChatLog(panel, summary, ChatLogStatus.Success);
            }
        }

        public static void SendChatLog(ChatPanel panel, string message, ChatLogStatus status = ChatLogStatus.Info)
        {
            panel.ChatMessageReceived("System", ChatLogStatusHelper.GetChatLogText(message, status));
        }

        public static bool TryGetChatPanel(Character character, out ChatPanel panel)
        {
            panel = character?.CharacterUI?.ChatPanel;

            if (panel == null)
            {
                OBCC.LogMessage("ChatHelpers@TryGetChatPanel provided character with missing chatPanel!");
                return false;
            }

            return true;
        }

        public static void SendChatLog(Character character, string message, ChatLogStatus status = ChatLogStatus.Info)
        {
            if(!TryGetChatPanel(character, out ChatPanel panel))
            {
                return;
            }

            SendChatLog(panel, message, status);
        }

        public static void SendChatOrLog(Character character, string message, ChatLogStatus status = ChatLogStatus.Info)
        {
            if(character.CharacterUI?.ChatPanel == null)
            {
                OBCC.LogStatusMessage(message, status);
                return;
            }

            SendChatLog(character.CharacterUI.ChatPanel, message, status);
        }
    }
}
