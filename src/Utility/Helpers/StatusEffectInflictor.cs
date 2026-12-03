namespace OutwardBasicChatCommands.Utility.Helpers
{
    public static class StatusEffectInflictor
    {
        public static bool IsLevelBased(StatusEffect effect)
        {
            return effect is LevelStatusEffect;
        }

        public static bool TryInflict(Character character, StatusEffect prefab, out StatusEffect active, out string failure)
        {
            active = null;
            failure = null;

            if (character?.StatusEffectMngr == null)
            {
                failure = "Status effect manager not available!";
                return false;
            }

            if (prefab == null)
            {
                failure = "Unknown status effect!";
                return false;
            }

            active = character.StatusEffectMngr.AddStatusEffect(prefab, character);

            if (active == null)
            {
                failure = DescribeRejection(character, prefab);
                return false;
            }

            return true;
        }

        public static int GetMaxLevel(StatusEffect active)
        {
            return IsLevelBased(active) ? ((LevelStatusEffect)active).m_maxLevel : 1;
        }

        public static bool TrySetLevel(StatusEffect active, int targetLevel, out string rejection)
        {
            rejection = null;

            if (!IsLevelBased(active))
            {
                rejection = "not a level-based effect";
                return false;
            }

            LevelStatusEffect levelEffect = (LevelStatusEffect)active;
            int maxLevel = levelEffect.m_maxLevel;

            if (targetLevel > maxLevel)
            {
                rejection = $"max level is {maxLevel}";
                return false;
            }

            int delta = targetLevel - levelEffect.CurrentLevel;

            if (delta != 0)
            {
                levelEffect.IncreaseLevel(delta);
            }

            return true;
        }

        private static string DescribeRejection(Character character, StatusEffect prefab)
        {
            if (!character.IsPhotonPlayerLocal)
            {
                return "Only the local character can be affected!";
            }

            if ((!character.Alive || character.IsUndyingDead) && prefab.Purgeable)
            {
                return "Character is dead and this effect is purgeable!";
            }

            return "Rejected by the game (immunity, or already at max stack).";
        }
    }
}