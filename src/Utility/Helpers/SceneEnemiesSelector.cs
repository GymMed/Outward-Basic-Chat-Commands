using OutwardBasicChatCommands.Utility.Enums;
using System.Collections.Generic;

namespace OutwardBasicChatCommands.Utility.Helpers
{
    public static class SceneEnemiesSelector
    {
        public static void SelectSceneEnemy(ChatPanel panel, string selection)
        {
            if (panel == null)
            {
                return;
            }

            if (!int.TryParse(selection?.Trim(), out int number))
            {
                ChatHelpers.SendChatLog(panel, $"Invalid selection '{selection}'. Provide a number, e.g. /sceneEnemies --select=2", ChatLogStatus.Error);
                return;
            }

            List<Character> enemies = SceneEnemiesHelpers.GetSceneEnemyCharacters();

            if (enemies.Count == 0)
            {
                ChatHelpers.SendChatLog(panel, SceneEnemiesFormatter.NoEnemiesMessage, ChatLogStatus.Warning);
                return;
            }

            if (number < 1 || number > enemies.Count)
            {
                ChatHelpers.SendChatLog(panel, $"Selection {number} is out of range (1-{enemies.Count}).", ChatLogStatus.Error);
                return;
            }

            string row = SceneEnemiesFormatter.FormatRow(number, enemies[number - 1]);

            if (ClipboardHelpers.TrySetText(row))
            {
                ChatHelpers.SendChatLog(panel, $"Copied entry {number} to clipboard.", ChatLogStatus.Success);
                return;
            }

            ChatHelpers.SendChatLog(panel, $"Clipboard unavailable. Entry {number}: {row}", ChatLogStatus.Warning);
        }
    }
}
