using OutwardBasicChatCommands.Utility.Enums;
using System.Collections.Generic;
using System.Linq;

namespace OutwardBasicChatCommands.Utility.Helpers
{
    public static class SceneEnemiesPrinter
    {
        public static void PrintSceneEnemies(ChatPanel panel, bool isShort)
        {
            if (panel == null)
            {
                return;
            }

            string sceneName = SceneEnemiesHelpers.GetSceneName();
            List<Character> enemies = SceneEnemiesHelpers.GetSceneEnemyCharacters();

            if (enemies.Count == 0)
            {
                ChatHelpers.SendChatLog(panel, SceneEnemiesFormatter.NoEnemiesMessage, ChatLogStatus.Warning);
                return;
            }

            if (!isShort && !string.IsNullOrWhiteSpace(sceneName))
            {
                ChatHelpers.SendChatLog(panel, $"Scene: {sceneName}");
            }

            ChatHelpers.PrintList(panel, isShort,
                () => enemies.Select((enemy, index) => SceneEnemiesFormatter.FormatRow(index + 1, enemy)),
                SceneEnemiesFormatter.BuildSummary(enemies.Count, sceneName),
                SceneEnemiesFormatter.Header);

            if (!isShort)
            {
                ChatHelpers.SendChatLog(panel, SceneEnemiesFormatter.SelectionHint);
            }
        }
    }
}
