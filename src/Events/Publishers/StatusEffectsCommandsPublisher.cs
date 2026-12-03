using OutwardBasicChatCommands.Utility.Data;
using OutwardBasicChatCommands.Utility.Enums;
using OutwardBasicChatCommands.Utility.Helpers;
using System;
using System.Collections.Generic;

namespace OutwardBasicChatCommands.Events.Publishers
{
    public static class StatusEffectsCommandsPublisher
    {
        private const bool StatusEffectsShortDefault = false;

        // --- /statusEffects ---
        public static void SendAddStatusEffectsCommand()
        {
            Dictionary<string, (string, string)> parameters = new()
            {
                {
                    CommandArgumentNames.Short,
                    ("Optional. If false (default), lists every active status effect. Pass --short=true to show only counts.", "false")
                },
                {
                    CommandArgumentNames.Filter,
                    ("Optional. Case-insensitive substring matched against identifier, name and description.", null)
                }
            };

            EventBusPublisherHelpers.PublishCommand(
                "statusEffects",
                parameters,
                StatusEffectsInformation,
                "Lists status effects active on the character, optionally filtered. Lists each one at its level by default; --short=\"true\" shows only counts. Requires debug mode.",
                requiresDebugMode: true);
        }

        public static void StatusEffectsInformation(Character character, Dictionary<string, string> arguments)
        {
            if (!ChatHelpers.TryGetChatPanel(character, out ChatPanel panel)) return;

            arguments.TryGetValue(CommandArgumentNames.Short, out string shortArg);
            arguments.TryGetValue(CommandArgumentNames.Filter, out string filterArg);

            StatusEffectsPrinter.PrintActive(panel, character, ChatHelpers.ParseBoolean(shortArg, fallback: StatusEffectsShortDefault), filterArg);
        }

        // --- /statusEffectsAll ---
        public static void SendAddStatusEffectsAllCommand()
        {
            Dictionary<string, (string, string)> parameters = new()
            {
                {
                    CommandArgumentNames.Short,
                    ("Optional. If true, prints only the total count. Default lists every status effect with its levels.", "false")
                },
                {
                    CommandArgumentNames.Filter,
                    ("Optional. Case-insensitive substring matched against identifier, name and description.", null)
                }
            };

            EventBusPublisherHelpers.PublishCommand(
                "statusEffectsAll",
                parameters,
                StatusEffectsAllInformation,
                "Lists every status effect in the game (the full catalogue) with levels and a total count. --short=\"true\" prints only the count. Requires debug mode.",
                requiresDebugMode: true);
        }

        public static void StatusEffectsAllInformation(Character character, Dictionary<string, string> arguments)
        {
            if (!ChatHelpers.TryGetChatPanel(character, out ChatPanel panel)) return;

            arguments.TryGetValue(CommandArgumentNames.Short, out string shortArg);
            arguments.TryGetValue(CommandArgumentNames.Filter, out string filterArg);

            StatusEffectsPrinter.PrintCatalogue(panel, filterArg, ChatHelpers.ParseBoolean(shortArg, fallback: false));
        }

        // --- /addStatus ---
        public static void SendAddAddStatusEffectCommand()
        {
            Dictionary<string, (string, string)> parameters = new()
            {
                {
                    CommandArgumentNames.Name,
                    ($"Required unless --{CommandArgumentNames.List} is used. Identifier or name of the status effect, or '{ChatHelpers.AllSelector}' for every status effect.", null)
                },
                {
                    CommandArgumentNames.Level,
                    ($"Optional. Absolute level for level-based effects ('0' removes it). Default level for --{CommandArgumentNames.List} entries without a '|<level>' suffix. Ignored with '{ChatHelpers.AllSelector}'.", null)
                },
                {
                    CommandArgumentNames.List,
                    ($"Optional. Space-separated status effects with optional '|<level>' suffixes, e.g. \"poison bleeding|2\". Cannot be combined with '{ChatHelpers.AllSelector}'.", null)
                }
            };

            EventBusPublisherHelpers.PublishCommand(
                "addStatus",
                parameters,
                AddStatusEffect,
                "Applies status effects by identifier or name, optionally at a specific level. '*' applies every status effect; --list applies several at once. Requires debug mode.",
                requiresDebugMode: true,
                isCheatCommand: true);
        }

        public static void AddStatusEffect(Character character, Dictionary<string, string> arguments)
        {
            if (!ChatHelpers.TryGetChatPanel(character, out ChatPanel panel)) return;

            arguments.TryGetValue(CommandArgumentNames.Name, out string name);
            arguments.TryGetValue(CommandArgumentNames.Level, out string levelArg);
            arguments.TryGetValue(CommandArgumentNames.List, out string listArg);

            bool hasName = !string.IsNullOrWhiteSpace(name);
            bool hasList = !string.IsNullOrWhiteSpace(listArg);

            if (!hasName && !hasList)
            {
                ChatHelpers.SendChatLog(panel,
                    $"Status effect name, '{ChatHelpers.AllSelector}' or --{CommandArgumentNames.List} is required!",
                    ChatLogStatus.Error);
                return;
            }

            if (hasName && hasList)
            {
                ChatHelpers.SendChatLog(panel,
                    $"Pass either --{CommandArgumentNames.Name} or --{CommandArgumentNames.List}, not both!",
                    ChatLogStatus.Error);
                return;
            }

            if (hasList)
            {
                if (!TryParseLevel(levelArg, panel, out int? defaultLevel)) return;
                AddStatusEffectsFromList(character, panel, listArg, defaultLevel);
                return;
            }

            if (ChatHelpers.IsAllSelector(name))
            {
                if (!string.IsNullOrWhiteSpace(levelArg))
                {
                    ChatHelpers.SendChatLog(panel,
                        $"--{CommandArgumentNames.Level} is ignored when applying '{ChatHelpers.AllSelector}'.",
                        ChatLogStatus.Warning);
                }

                AddAllStatusEffects(character, panel);
                return;
            }

            if (!TryParseLevel(levelArg, panel, out int? level)) return;

            StatusEffect prefab = StatusEffectsHelpers.FindStatusEffect(name);

            if (prefab == null)
            {
                ChatHelpers.SendChatLog(panel, $"Status effect '{name}' not found!", ChatLogStatus.Error);
                return;
            }

            if (!TryApplyEntry(character, prefab, level, out StatusEffect active, out string failure, out string levelWarning))
            {
                ChatHelpers.SendChatLog(panel, failure, ChatLogStatus.Error);
                return;
            }

            ReportApplied(panel, active, level, levelWarning);
        }

        // --- /removeStatus ---
        public static void SendAddRemoveStatusEffectCommand()
        {
            Dictionary<string, (string, string)> parameters = new()
            {
                {
                    CommandArgumentNames.Name,
                    ($"Optional. Identifier or displayed name of the status effect to remove, or '{ChatHelpers.AllSelector}' for every active one. Omit to list active status effects.", null)
                },
                {
                    CommandArgumentNames.List,
                    ($"Optional. Space-separated identifiers or names, e.g. \"poison bleeding\". Cannot be combined with --{CommandArgumentNames.Name} or '{ChatHelpers.AllSelector}'. '|level' suffixes are ignored for removal.", null)
                }
            };

            EventBusPublisherHelpers.PublishCommand(
                "removeStatus",
                parameters,
                RemoveStatusEffect,
                "Removes active status effects by identifier or name; '*' removes every active one; --list removes several at once. Omit the name to list them. Requires debug mode.",
                requiresDebugMode: true,
                isCheatCommand: true);
        }

        public static void RemoveStatusEffect(Character character, Dictionary<string, string> arguments)
        {
            if (!ChatHelpers.TryGetChatPanel(character, out ChatPanel panel)) return;

            arguments.TryGetValue(CommandArgumentNames.Name, out string name);
            arguments.TryGetValue(CommandArgumentNames.List, out string listArg);

            bool hasName = !string.IsNullOrWhiteSpace(name);
            bool hasList = !string.IsNullOrWhiteSpace(listArg);

            if (hasName && hasList)
            {
                ChatHelpers.SendChatLog(panel,
                    $"Pass either --{CommandArgumentNames.Name} or --{CommandArgumentNames.List}, not both!",
                    ChatLogStatus.Error);
                return;
            }

            if (hasList)
            {
                if (character.StatusEffectMngr == null)
                {
                    ChatHelpers.SendChatLog(panel, "Status effect manager not available!", ChatLogStatus.Error);
                    return;
                }

                RemoveStatusEffectsFromList(character, panel, listArg);
                return;
            }

            if (!hasName)
            {
                ChatHelpers.SendChatLog(panel, "Active status effects:", ChatLogStatus.Info);
                StatusEffectsPrinter.PrintActive(panel, character, false);
                return;
            }

            if (character.StatusEffectMngr == null)
            {
                ChatHelpers.SendChatLog(panel, "Status effect manager not available!", ChatLogStatus.Error);
                return;
            }

            if (ChatHelpers.IsAllSelector(name))
            {
                RemoveAllActiveStatusEffects(character, panel);
                return;
            }

            StatusEffect effect = StatusEffectsHelpers.FindStatusEffect(name);

            if (effect == null)
            {
                ChatHelpers.SendChatLog(panel, $"Status effect '{name}' not found!", ChatLogStatus.Error);
                return;
            }

            if (!StatusEffectsHelpers.IsActiveStatusEffect(character, effect))
            {
                ChatHelpers.SendChatLog(panel, $"Status effect '{effect.StatusName ?? effect.IdentifierName}' is not active!", ChatLogStatus.Warning);
                return;
            }

            if (!StatusEffectRemover.Remove(character, effect))
            {
                ChatHelpers.SendChatLog(panel, $"Status effect '{effect.StatusName ?? effect.IdentifierName}' could not be removed!", ChatLogStatus.Error);
                return;
            }

            ChatHelpers.SendChatLog(panel, $"Removed status effect: {effect.StatusName ?? effect.IdentifierName}!", ChatLogStatus.Success);
        }

        // --- /cleanse ---
        public static void SendAddCleanseStatusCommand()
        {
            Dictionary<string, (string, string)> parameters = new()
            {
                {
                    CommandArgumentNames.Type,
                    ("Optional. 'negative' for negative only (default), 'all' for all purgeable.", "negative")
                }
            };

            EventBusPublisherHelpers.PublishCommand(
                "cleanse",
                parameters,
                CleanseStatusEffects,
                "Cleanses negative or all purgeable status effects from character. Requires debug mode.",
                requiresDebugMode: true,
                isCheatCommand: true);
        }

        public static void CleanseStatusEffects(Character character, Dictionary<string, string> arguments)
        {
            if (!ChatHelpers.TryGetChatPanel(character, out ChatPanel panel)) return;

            if (character.StatusEffectMngr == null)
            {
                ChatHelpers.SendChatLog(panel, "Status effect manager not available!", ChatLogStatus.Error);
                return;
            }

            arguments.TryGetValue(CommandArgumentNames.Type, out string type);
            int beforeCount = character.StatusEffectMngr.Statuses.Count;

            if (string.Equals(type, "all", StringComparison.OrdinalIgnoreCase))
            {
                character.StatusEffectMngr.Purge();
                ChatHelpers.SendChatLog(panel, $"Cleansed all purgeable status effects! ({beforeCount} active)", ChatLogStatus.Success);
            }
            else
            {
                character.StatusEffectMngr.CleanseNegativeStatusEffects();
                int afterCount = character.StatusEffectMngr.Statuses.Count;
                int removed = beforeCount - afterCount;
                ChatHelpers.SendChatLog(panel, $"Cleansed {removed} negative status effects!", ChatLogStatus.Success);
            }
        }

        // --- Private helpers ---

        private static bool TryParseLevel(string levelArg, ChatPanel panel, out int? level)
        {
            level = null;

            if (string.IsNullOrWhiteSpace(levelArg))
            {
                return true;
            }

            if (!ChatHelpers.TryParseBoundedInt(levelArg, 1, 0, int.MaxValue, out int parsed))
            {
                ChatHelpers.SendChatLog(panel, $"Invalid --{CommandArgumentNames.Level} '{levelArg}'!", ChatLogStatus.Error);
                return false;
            }

            level = parsed;
            return true;
        }

        private static bool TryApplyEntry(Character character, StatusEffect prefab, int? level, out StatusEffect active, out string failure, out string levelWarning)
        {
            active = null;
            failure = null;
            levelWarning = null;

            if (!StatusEffectInflictor.TryInflict(character, prefab, out active, out failure))
            {
                return false;
            }

            if (!level.HasValue)
            {
                return true;
            }

            if (!StatusEffectInflictor.TrySetLevel(active, level.Value, out string rejection))
            {
                levelWarning = $"{active.StatusName ?? active.IdentifierName}: level ignored ({rejection})";
                return true;
            }

            if (level.Value == 0)
            {
                active = null;
                failure = $"{prefab.StatusName ?? prefab.IdentifierName} was levelled to 0 and has ended.";
                return false;
            }

            return true;
        }

        private static void ReportApplied(ChatPanel panel, StatusEffect active, int? level, string levelWarning)
        {
            if (!string.IsNullOrWhiteSpace(levelWarning))
            {
                ChatHelpers.SendChatLog(panel, levelWarning, ChatLogStatus.Warning);
            }

            string display = active.StatusName ?? active.IdentifierName;

            if (!level.HasValue)
            {
                ChatHelpers.SendChatLog(panel,
                    StatusEffectInflictor.IsLevelBased(active)
                        ? $"Applied '{display}' at level {active.CurrentLevel}/{StatusEffectInflictor.GetMaxLevel(active)}!"
                        : $"Applied '{display}' (stacks {active.StackCount})!",
                    ChatLogStatus.Success);
                return;
            }

            ChatHelpers.SendChatLog(panel, $"'{display}' levelled to {active.CurrentLevel}/{StatusEffectInflictor.GetMaxLevel(active)}!", ChatLogStatus.Success);
        }

        private static void AddStatusEffectsFromList(Character character, ChatPanel panel, string rawList, int? defaultLevel)
        {
            if (!StatusEffectListParser.TryParse(rawList, out List<StatusEffectListEntry> entries, out string parseError))
            {
                ChatHelpers.SendChatLog(panel, parseError, ChatLogStatus.Error);
                return;
            }

            int applied = 0;
            int failed = 0;
            List<string> failures = new();
            List<string> warnings = new();

            foreach (StatusEffectListEntry entry in entries)
            {
                StatusEffect prefab = StatusEffectsHelpers.FindStatusEffect(entry.Name);

                if (prefab == null)
                {
                    failed++;
                    failures.Add($"'{entry.Name}' not found");
                    continue;
                }

                int? level = entry.Level ?? defaultLevel;

                if (!TryApplyEntry(character, prefab, level, out StatusEffect active, out string failure, out string levelWarning))
                {
                    failed++;
                    failures.Add($"'{entry.Name}': {failure}");
                    continue;
                }

                applied++;

                if (!string.IsNullOrWhiteSpace(levelWarning))
                {
                    warnings.Add(levelWarning);
                }
            }

            foreach (string warning in warnings)
            {
                ChatHelpers.SendChatLog(panel, warning, ChatLogStatus.Warning);
            }

            if (failed > 0)
            {
                ChatHelpers.SendChatLog(panel, $"Failed {failed}: {string.Join("; ", failures)}!", ChatLogStatus.Error);
            }

            ChatHelpers.SendChatLog(panel,
                applied > 0
                    ? $"Applied {applied} of {entries.Count} status effects!"
                    : $"No status effects applied!",
                applied > 0 ? ChatLogStatus.Success : ChatLogStatus.Warning);
        }

        private static void AddAllStatusEffects(Character character, ChatPanel panel)
        {
            StatusEffectsData data = StatusEffectsHelpers.GetAllStatusEffects();
            int applied = 0;
            int skipped = 0;

            foreach (StatusEffect prefab in data.StatusEffects)
            {
                if (StatusEffectInflictor.TryInflict(character, prefab, out _, out _))
                {
                    applied++;
                }
                else
                {
                    skipped++;
                }
            }

            ChatHelpers.SendChatLog(panel,
                $"Applied {applied} status effects ({skipped} rejected)!",
                ChatLogStatus.Success);
        }

        private static void RemoveAllActiveStatusEffects(Character character, ChatPanel panel)
        {
            int removed = StatusEffectRemover.RemoveAllActive(character);

            ChatHelpers.SendChatLog(panel,
                removed > 0
                    ? $"Removed {removed} active status effects!"
                    : "No active status effects to remove!",
                removed > 0 ? ChatLogStatus.Success : ChatLogStatus.Warning);
        }

        private static void RemoveStatusEffectsFromList(Character character, ChatPanel panel, string rawList)
        {
            if (!StatusEffectListParser.TryParse(rawList, out List<StatusEffectListEntry> entries, out string parseError))
            {
                ChatHelpers.SendChatLog(panel, parseError, ChatLogStatus.Error);
                return;
            }

            int removed = 0;
            int failed = 0;
            List<string> failures = new();

            foreach (StatusEffectListEntry entry in entries)
            {
                StatusEffect prefab = StatusEffectsHelpers.FindStatusEffect(entry.Name);

                if (prefab == null)
                {
                    failed++;
                    failures.Add($"'{entry.Name}' not found");
                    continue;
                }

                string display = prefab.StatusName ?? prefab.IdentifierName;

                if (!StatusEffectsHelpers.IsActiveStatusEffect(character, prefab))
                {
                    failed++;
                    failures.Add($"'{display}' is not active");
                    continue;
                }

                if (!StatusEffectRemover.Remove(character, prefab))
                {
                    failed++;
                    failures.Add($"'{display}' could not be removed");
                    continue;
                }

                removed++;
            }

            if (failed > 0)
            {
                ChatHelpers.SendChatLog(panel, $"Failed {failed}: {string.Join("; ", failures)}!", ChatLogStatus.Error);
            }

            ChatHelpers.SendChatLog(panel,
                removed > 0
                    ? $"Removed {removed} of {entries.Count} status effects!"
                    : "No status effects removed!",
                removed > 0 ? ChatLogStatus.Success : ChatLogStatus.Warning);
        }
    }
}