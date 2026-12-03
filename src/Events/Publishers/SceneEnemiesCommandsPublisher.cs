using OutwardBasicChatCommands.Utility.Enums;
using OutwardBasicChatCommands.Utility.Helpers;
using System.Collections.Generic;

namespace OutwardBasicChatCommands.Events.Publishers
{
    public static class SceneEnemiesCommandsPublisher
    {
        public static void SendAddSceneEnemiesCommand()
        {
            Dictionary<string, (string, string)> parameters = new()
            {
                {
                    CommandArgumentNames.Short,
                    ("Optional. If true, prints only the total enemy count. Default lists every enemy.", "false")
                },
                {
                    CommandArgumentNames.Select,
                    ("Optional. Copies the numbered row to the clipboard, e.g. --select=2", "")
                }
            };

            EventBusPublisherHelpers.PublishCommand(
                "sceneEnemies",
                parameters,
                SceneEnemies,
                "Lists every AI-controlled enemy in the current area with its health and boss category (Story/Arena/Pawn). --short=\"true\" prints only the total count. --select=<Nr.> copies that row to the clipboard.");
        }

        public static void SceneEnemies(Character character, Dictionary<string, string> arguments)
        {
            if (!ChatHelpers.TryGetChatPanel(character, out ChatPanel panel)) return;

            arguments.TryGetValue(CommandArgumentNames.Select, out string selectArg);

            if (!string.IsNullOrWhiteSpace(selectArg))
            {
                SceneEnemiesSelector.SelectSceneEnemy(panel, selectArg);
                return;
            }

            arguments.TryGetValue(CommandArgumentNames.Short, out string shortArg);

            SceneEnemiesPrinter.PrintSceneEnemies(panel, ChatHelpers.ParseBoolean(shortArg, fallback: false));
        }
    }
}
