using OutwardBasicChatCommands.Utility.Data;
using System;
using System.Collections.Generic;

namespace OutwardBasicChatCommands.Utility.Helpers
{
    public static class StatusEffectListParser
    {
        private static readonly char[] Separators = { ' ', '\t', ',' };

        public static bool TryParse(string raw, out List<StatusEffectListEntry> entries, out string error)
        {
            entries = new List<StatusEffectListEntry>();
            error = null;

            if (string.IsNullOrWhiteSpace(raw))
            {
                error = "List of status effects is required!";
                return false;
            }

            foreach (string token in raw.Split(Separators, StringSplitOptions.RemoveEmptyEntries))
            {
                if (!TryParseEntry(token, out StatusEffectListEntry entry, out error))
                {
                    entries = new List<StatusEffectListEntry>();
                    return false;
                }

                entries.Add(entry);
            }

            if (entries.Count == 0)
            {
                error = "List of status effects is required!";
                return false;
            }

            return true;
        }

        private static bool TryParseEntry(string token, out StatusEffectListEntry entry, out string error)
        {
            entry = default;
            error = null;

            int separator = token.IndexOf('|');
            string name = separator < 0 ? token : token.Substring(0, separator);

            if (string.IsNullOrWhiteSpace(name))
            {
                error = $"Entry '{token}' has no status effect name!";
                return false;
            }

            if (ChatHelpers.IsAllSelector(name))
            {
                error = $"'{ChatHelpers.AllSelector}' is not allowed inside a list.";
                return false;
            }

            if (separator < 0)
            {
                entry = new StatusEffectListEntry(name, null);
                return true;
            }

            string levelText = token.Substring(separator + 1);

            if (!ChatHelpers.TryParseBoundedInt(levelText, 0, 0, int.MaxValue, out int level))
            {
                error = $"Invalid level '{levelText}' in entry '{token}'!";
                return false;
            }

            entry = new StatusEffectListEntry(name, level);
            return true;
        }
    }
}
