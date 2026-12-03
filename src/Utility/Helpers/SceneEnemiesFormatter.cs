using OutwardBasicChatCommands.Managers;

namespace OutwardBasicChatCommands.Utility.Helpers
{
    public static class SceneEnemiesFormatter
    {
        public const string Header = "Nr. | UID | Name | Health | IsBoss";
        public const string SelectionHint = "Tip: copy a row to the clipboard with --select=<Nr.>, e.g. /sceneEnemies --select=2";
        public const string NoEnemiesMessage = "No enemies in this scene.";

        public static string FormatRow(int number, Character enemy)
        {
            if (enemy == null)
            {
                return $"{number} | null";
            }

            string category = SceneEnemiesBossRegistry.GetCategory(enemy)?.ToString() ?? "No";

            return $"{number} | {enemy.UID.Value} | {enemy.Name} | {enemy.Health}/{enemy.ActiveMaxHealth} | {category}";
        }

        public static string BuildSummary(int count, string sceneName)
        {
            if (string.IsNullOrWhiteSpace(sceneName))
            {
                return $"Total {count} enemies!";
            }

            return $"Total {count} enemies in '{sceneName}'!";
        }
    }
}
