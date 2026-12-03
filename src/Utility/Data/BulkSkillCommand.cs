using System;
using System.Collections.Generic;

namespace OutwardBasicChatCommands.Utility.Data
{
    public sealed class BulkSkillCommand
    {
        public string Name { get; }

        public string ProgressLabel { get; }

        public string CompletionVerb { get; }

        public string EmptyMessage { get; }

        public Func<Character, IList<Skill>> SkillsSource { get; }

        public Func<Character, Skill, Skill> Operation { get; }

        public BulkSkillCommand(
            string name,
            string progressLabel,
            string completionVerb,
            string emptyMessage,
            Func<Character, IList<Skill>> skillsSource,
            Func<Character, Skill, Skill> operation)
        {
            Name = name;
            ProgressLabel = progressLabel;
            CompletionVerb = completionVerb;
            EmptyMessage = emptyMessage;
            SkillsSource = skillsSource;
            Operation = operation;
        }
    }
}