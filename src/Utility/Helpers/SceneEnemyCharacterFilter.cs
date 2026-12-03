using UnityEngine.SceneManagement;

namespace OutwardBasicChatCommands.Utility.Helpers
{
    public static class SceneEnemyCharacterFilter
    {
        public static bool IsSceneEnemy(Character character, Scene activeScene)
        {
            if (character == null || character.Stats == null)
            {
                return false;
            }

            if (!character.IsAI)
            {
                return false;
            }

            return BelongsToActiveArea(character, activeScene);
        }

        private static bool BelongsToActiveArea(Character character, Scene activeScene)
        {
            if (character.InstantiationType == CharacterManager.CharacterInstantiationTypes.Temporary)
            {
                return true;
            }

            return character.gameObject.scene.handle == activeScene.handle;
        }
    }
}