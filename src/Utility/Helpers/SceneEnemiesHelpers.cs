using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine.SceneManagement;

namespace OutwardBasicChatCommands.Utility.Helpers
{
    public static class SceneEnemiesHelpers
    {
        public static string GetSceneName()
        {
            return SceneManagerHelper.ActiveSceneName;
        }

        public static List<Character> GetSceneEnemyCharacters()
        {
            Scene activeScene = SceneManager.GetActiveScene();

            return UnityEngine.Object
                .FindObjectsOfType<Character>(includeInactive: true)
                .Where(character => SceneEnemyCharacterFilter.IsSceneEnemy(character, activeScene))
                .OrderBy(character => character.Name, StringComparer.OrdinalIgnoreCase)
                .ThenBy(character => character.UID.Value, StringComparer.Ordinal)
                .ToList();
        }
    }
}