using OutwardBasicChatCommands.Utility.Enums;
using OutwardBasicChatCommands.Utility.Helpers;
using System.Collections.Generic;

namespace OutwardBasicChatCommands.Events.Publishers
{
    public static class SeasonsCommandsPublisher
    {
        public static void SendAddSeasonsCommand()
        {
            EventBusPublisherHelpers.PublishCommand(
                "seasons",
                new Dictionary<string, (string, string)>(),
                SeasonsCommand,
                "Lists all available seasons. Requires debug mode.",
                requiresDebugMode: true);
        }

        public static void SendAddSetSeasonCommand()
        {
            Dictionary<string, (string, string)> parameters = new()
            {
                {
                    CommandArgumentNames.Season,
                    ("Zero-based index or season name shown by /seasons, e.g. 2.", null)
                }
            };

            EventBusPublisherHelpers.PublishCommand(
                "setSeason",
                parameters,
                SetSeasonCommand,
                "Sets the current season. Requires debug mode.",
                requiresDebugMode: true);
        }

        public static void SeasonsCommand(Character character, Dictionary<string, string> arguments)
        {
            if (!ChatHelpers.TryGetChatPanel(character, out ChatPanel panel))
            {
                return;
            }

            SeasonsFormatter.Print(panel);
        }

        public static void SetSeasonCommand(Character character, Dictionary<string, string> arguments)
        {
            if (!ChatHelpers.TryGetChatPanel(character, out ChatPanel panel))
            {
                return;
            }

            arguments.TryGetValue(CommandArgumentNames.Season, out string seasonArgument);

            if (!SeasonsHelpers.TryResolve(seasonArgument, out int index, out string error)
                || !SeasonsApplier.TrySet(index, out error))
            {
                ChatHelpers.SendChatLog(panel, error, ChatLogStatus.Error);
                return;
            }

            ChatHelpers.SendChatLog(panel,
                $"Current season set to {SeasonsFormatter.GetName(index)} ({index}).",
                ChatLogStatus.Success);
        }
    }
}
