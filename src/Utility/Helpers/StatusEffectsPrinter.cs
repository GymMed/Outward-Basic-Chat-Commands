using OutwardBasicChatCommands.Utility.Data;
using OutwardBasicChatCommands.Utility.Enums;
using System;
using System.Collections.Generic;
using System.Linq;

namespace OutwardBasicChatCommands.Utility.Helpers
{
    public static class StatusEffectsPrinter
    {
        private const int CatalogOverflowThreshold = 100;
        private const string ActiveHeader = "Name | Identifier | Negative | Level/Stacks";
        private const string CatalogueHeader = "Identifier | Name | Negative | Family | Level/Stack type | Purgeable";

        public static void PrintActive(ChatPanel panel, Character character, bool isShort, string filter = null)
        {
            if (panel == null)
            {
                return;
            }

            bool filtered = !string.IsNullOrWhiteSpace(filter);
            List<StatusEffect> active = StatusEffectsHelpers.GetActiveStatusEffects(character);
            List<StatusEffect> matches = Filter(active, filter);

            if (matches.Count == 0)
            {
                ChatHelpers.SendChatLog(panel,
                    filtered ? "No active status effects matched." : "No active status effects.",
                    ChatLogStatus.Warning);
                return;
            }

            ChatHelpers.PrintList(panel, isShort, () => matches.Select(FormatRow),
                BuildSummary(matches.Count, active.Count, "active status effects", filter),
                ActiveHeader);
        }

        public static void PrintCatalogue(ChatPanel panel, string filter, bool isShort)
        {
            if (panel == null)
            {
                return;
            }

            StatusEffectsData data = StatusEffectsHelpers.GetAllStatusEffects();
            List<StatusEffect> matches = Filter(data.StatusEffects, filter);

            if (matches.Count == 0)
            {
                ChatHelpers.SendChatLog(panel, "No status effects matched.", ChatLogStatus.Warning);
                return;
            }

            ChatHelpers.PrintList(panel, isShort, () => matches.Select(FormatCatalogueRow),
                BuildSummary(matches.Count, data.TotalCount, "status effects", filter),
                CatalogueHeader);

            if (!isShort && matches.Count > CatalogOverflowThreshold)
            {
                ChatHelpers.SendChatLog(panel,
                    $"Narrow with --{CommandArgumentNames.Filter}=\"<text>\", or raise the buffer with /maxChatMessages.",
                    ChatLogStatus.Info);
            }
        }

        public static List<StatusEffect> Filter(IEnumerable<StatusEffect> effects, string filter)
        {
            if (string.IsNullOrWhiteSpace(filter))
            {
                return new List<StatusEffect>(effects);
            }

            string query = filter.Trim();

            return new List<StatusEffect>(effects.Where(effect =>
                Contains(effect.IdentifierName, query)
                || Contains(effect.StatusName, query)
                || Contains(effect.Description, query)));
        }

        private static bool Contains(string haystack, string query)
        {
            return !string.IsNullOrEmpty(haystack)
                && haystack.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0;
        }

        public static string FormatRow(StatusEffect effect)
        {
            string name = effect.StatusName ?? effect.IdentifierName;
            string level = StatusEffectInflictor.IsLevelBased(effect)
                ? $"{effect.CurrentLevel}/{StatusEffectInflictor.GetMaxLevel(effect)}"
                : effect.StackCount.ToString();

            return $"{name} | {effect.IdentifierName} | {(effect.IsMalusEffect ? "Yes" : "No")} | {level}";
        }

        public static string FormatCatalogueRow(StatusEffect effect)
        {
            string name = effect.StatusName ?? effect.IdentifierName;
            string family = effect.EffectFamily != null ? effect.EffectFamily.Name : "none";
            string levels = StatusEffectInflictor.IsLevelBased(effect)
                ? $"lvl {StatusEffectInflictor.GetMaxLevel(effect)}"
                : $"stack {effect.EffectFamily?.MaxStackCount ?? -1}";

            return $"{effect.IdentifierName} | {name} | {(effect.IsMalusEffect ? "Yes" : "No")} | {family} | {levels} | {(effect.Purgeable ? "Yes" : "No")}";
        }

        private static string BuildSummary(int matched, int total, string label, string filter)
        {
            if (string.IsNullOrWhiteSpace(filter))
            {
                return $"Total {total} {label}!";
            }

            return $"Total {matched} of {total} {label} matched!";
        }
    }
}