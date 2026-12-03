using OutwardBasicChatCommands.Utility.Data;
using OutwardBasicChatCommands.Utility.Enums;
using OutwardBasicChatCommands.Utility.Helpers;
using System;
using System.Collections;
using System.Collections.Generic;

namespace OutwardBasicChatCommands.Events.Publishers
{
    public static class SkillCommandsPublisher
    {
        private static int _operationId;

        // --- /skills ---

        public static void SendAddSkillsCommand()
        {
            Dictionary<string, (string, string)> parameters = new()
            {
                {
                    CommandArgumentNames.Type,
                    ("Optional. Can be provided as int. types: 0 - general data | 1 - active | 2 - passive | 3 - cosmetic", "0")
                },
                {
                    CommandArgumentNames.Short,
                    ("Optional. If true (default), shows only counts. Pass --short=false to list every skill.", "true")
                },
            };

            EventBusPublisherHelpers.PublishCommand(
                "skills",
                parameters,
                ShowSkillsData,
                "Shows skills information. Defaults to counts only; use --short=false for the full list.");
        }

        public static void ShowSkillsData(Character character, Dictionary<string, string> arguments)
        {
            if (!ChatHelpers.TryGetChatPanel(character, out ChatPanel panel)) return;

            SkillTypes type = SkillTypes.All;

            if (arguments.TryGetValue(CommandArgumentNames.Type, out string typeArg)
                && !string.IsNullOrWhiteSpace(typeArg))
            {
                if (!int.TryParse(typeArg, out int typeIndex)
                    || !Enum.IsDefined(typeof(SkillTypes), typeIndex))
                {
                    ChatHelpers.SendChatLog(panel, $"Unknown skill type '{typeArg}'!", ChatLogStatus.Error);
                    return;
                }

                type = (SkillTypes)typeIndex;
            }

            arguments.TryGetValue(CommandArgumentNames.Short, out string shortArg);
            bool isShort = ChatHelpers.ParseBoolean(shortArg, fallback: true);

            SkillsHelpers.LogSkillsData(panel, type, character, isShort);
        }

        // --- /learnSkill ---

        public static void SendAddLearnSkillCommand()
        {
            Dictionary<string, (string, string)> parameters = new()
            {
                {
                    CommandArgumentNames.Name,
                    ($"Required. Skill name or ItemID to learn, or '{SkillsHelpers.AllSkillsSelector}' for every skill.", null)
                }
            };

            EventBusPublisherHelpers.PublishCommand(
                "learnSkill",
                parameters,
                LearnSkill,
                "Learns a specific skill by name or ItemID, or every skill with '*'. Session only. Requires debug mode.",
                requiresDebugMode: true);
        }

        public static void LearnSkill(Character character, Dictionary<string, string> arguments)
        {
            if (!ChatHelpers.TryGetChatPanel(character, out ChatPanel panel)) return;

            arguments.TryGetValue(CommandArgumentNames.Name, out string nameOrId);

            if (string.IsNullOrWhiteSpace(nameOrId))
            {
                ChatHelpers.SendChatLog(panel, $"Skill name, ItemID or '{SkillsHelpers.AllSkillsSelector}' is required!", ChatLogStatus.Error);
                return;
            }

            if (IsAllSkillsSelector(nameOrId))
            {
                StartBulk(character, panel, LearnAllCommand);
                return;
            }

            Skill skill = SkillsHelpers.FindSkill(nameOrId);

            if (skill == null)
            {
                ChatHelpers.SendChatLog(panel, $"Skill '{nameOrId}' not found!", ChatLogStatus.Error);
                return;
            }

            if (SkillsHelpers.IsLearned(character, skill))
            {
                ChatHelpers.SendChatLog(panel, $"Skill '{skill.Name}' is already learned!", ChatLogStatus.Warning);
                return;
            }

            if (SkillsHelpers.LearnSkill(character, skill) == null)
            {
                ChatHelpers.SendChatLog(panel, $"Could not learn '{skill.Name}'!", ChatLogStatus.Error);
                return;
            }

            ChatHelpers.SendChatLog(panel, $"Learned skill: {skill.Name}!", ChatLogStatus.Success);
        }

        // --- /forgetSkill ---

        public static void SendAddForgetSkillCommand()
        {
            Dictionary<string, (string, string)> parameters = new()
            {
                {
                    CommandArgumentNames.Name,
                    ($"Required. Skill name or ItemID to forget, or '{SkillsHelpers.AllSkillsSelector}' for every learned skill.", null)
                }
            };

            EventBusPublisherHelpers.PublishCommand(
                "forgetSkill",
                parameters,
                ForgetSkill,
                "Forgets a specific skill by name or ItemID, or every learned skill with '*'. Session only. Requires debug mode.",
                requiresDebugMode: true);
        }

        public static void ForgetSkill(Character character, Dictionary<string, string> arguments)
        {
            if (!ChatHelpers.TryGetChatPanel(character, out ChatPanel panel)) return;

            arguments.TryGetValue(CommandArgumentNames.Name, out string nameOrId);

            if (string.IsNullOrWhiteSpace(nameOrId))
            {
                ChatHelpers.SendChatLog(panel, $"Skill name, ItemID or '{SkillsHelpers.AllSkillsSelector}' is required!", ChatLogStatus.Error);
                return;
            }

            if (IsAllSkillsSelector(nameOrId))
            {
                StartBulk(character, panel, ForgetAllCommand);
                return;
            }

            Skill skill = SkillsHelpers.FindSkill(nameOrId);

            if (skill == null)
            {
                ChatHelpers.SendChatLog(panel, $"Skill '{nameOrId}' not found!", ChatLogStatus.Error);
                return;
            }

            if (!SkillsHelpers.IsLearned(character, skill))
            {
                ChatHelpers.SendChatLog(panel, $"Skill '{skill.Name}' is not learned!", ChatLogStatus.Warning);
                return;
            }

            if (SkillsHelpers.ForgetSkill(character, skill) == null)
            {
                ChatHelpers.SendChatLog(panel, $"Could not forget '{skill.Name}'!", ChatLogStatus.Error);
                return;
            }

            ChatHelpers.SendChatLog(panel, $"Forgot skill: {skill.Name}!", ChatLogStatus.Success);
        }

        // --- /useSkill ---

        public static void SendAddUseSkillCommand()
        {
            Dictionary<string, (string, string)> parameters = new()
            {
                {
                    CommandArgumentNames.Name,
                    ("Required. Learned skill name or ItemID to use.", null)
                }
            };

            EventBusPublisherHelpers.PublishCommand(
                "useSkill",
                parameters,
                UseSkill,
                "Uses a learned skill by name or ItemID. Requires debug mode.",
                requiresDebugMode: true);
        }

        public static void UseSkill(Character character, Dictionary<string, string> arguments)
        {
            if (!ChatHelpers.TryGetChatPanel(character, out ChatPanel panel)) return;

            arguments.TryGetValue(CommandArgumentNames.Name, out string nameOrId);

            if (string.IsNullOrWhiteSpace(nameOrId))
            {
                ChatHelpers.SendChatLog(panel, "Skill name or ItemID is required!", ChatLogStatus.Error);
                return;
            }

            if (IsAllSkillsSelector(nameOrId))
            {
                ChatHelpers.SendChatLog(panel, $"'{SkillsHelpers.AllSkillsSelector}' is only valid for /learnSkill and /forgetSkill!", ChatLogStatus.Error);
                return;
            }

            Skill skill = SkillsHelpers.FindSkill(nameOrId);

            if (skill == null)
            {
                ChatHelpers.SendChatLog(panel, $"Skill '{nameOrId}' not found!", ChatLogStatus.Error);
                return;
            }

            if (!SkillsHelpers.TryUseSkill(character, skill, out string failure))
            {
                ChatHelpers.SendChatLog(panel, failure, ChatLogStatus.Warning);
                return;
            }

            ChatHelpers.SendChatLog(panel, $"Used skill: {skill.Name}!", ChatLogStatus.Success);
        }

        // --- Bulk operations ---

        private static readonly BulkSkillCommand LearnAllCommand = new BulkSkillCommand(
            "LearnSkill",
            "Learning",
            "Learned",
            "All skills are already learned!",
            SkillsHelpers.GetNotLearnedSkills,
            SkillsHelpers.LearnSkill);

        private static readonly BulkSkillCommand ForgetAllCommand = new BulkSkillCommand(
            "ForgetSkill",
            "Forgetting",
            "Forgot",
            "No skills are learned!",
            SkillsHelpers.GetLearnedSkills,
            SkillsHelpers.ForgetSkill);

        private static void StartBulk(Character character, ChatPanel panel, BulkSkillCommand command)
        {
            IList<Skill> skills = command.SkillsSource(character);

            if (skills.Count == 0)
            {
                ChatHelpers.SendChatLog(panel, command.EmptyMessage, ChatLogStatus.Info);
                return;
            }

            int operationId = BeginOperation(command.Name);
            BulkOperationProgress progress = new BulkOperationProgress(panel, command.ProgressLabel, skills.Count);

            CoroutineRunner.Instance.Run(RunBulk(character, skills, progress, operationId, command));
        }

        private static IEnumerator RunBulk(
            Character character,
            IList<Skill> skills,
            BulkOperationProgress progress,
            int operationId,
            BulkSkillCommand command)
        {
            SkillOperationResult result = new SkillOperationResult();

            yield return SkillsHelpers.RunSkills(
                character,
                skills,
                result,
                (processed, total) => progress.Report(processed),
                () => IsOperationCurrent(operationId, character),
                command.Operation);

            FinishOperation(progress.Panel, command.CompletionVerb, result);
        }

        private static int BeginOperation(string name)
        {
            int operationId = ++_operationId;
            OBCC.LogMessage($"{name} bulk operation {operationId} started.");
            return operationId;
        }

        private static void FinishOperation(ChatPanel panel, string verb, SkillOperationResult result)
        {
            if (panel == null)
            {
                OBCC.LogStatusMessage($"{verb} {result.Succeeded} of {result.Requested} skills (no chat panel).");
                return;
            }

            ChatLogStatus status = result.Cancelled
                ? ChatLogStatus.Warning
                : result.Succeeded > 0 ? ChatLogStatus.Success : ChatLogStatus.Warning;

            ChatHelpers.SendChatLog(panel, result.Describe(verb), status);
        }

        private static bool IsOperationCurrent(int operationId, Character character)
        {
            return _operationId == operationId
                && character != null
                && character.Inventory?.SkillKnowledge != null;
        }

        private static bool IsAllSkillsSelector(string value)
        {
            return ChatHelpers.IsAllSelector(value);
        }
    }
}