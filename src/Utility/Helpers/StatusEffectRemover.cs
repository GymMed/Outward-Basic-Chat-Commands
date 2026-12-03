namespace OutwardBasicChatCommands.Utility.Helpers
{
    public static class StatusEffectRemover
    {
        public static bool Remove(Character character, StatusEffect effect)
        {
            if (character?.StatusEffectMngr == null || effect == null)
            {
                return false;
            }

            character.StatusEffectMngr.RemoveStatusWithIdentifierName(effect.IdentifierName);
            return !character.StatusEffectMngr.HasStatusEffect(effect.IdentifierName);
        }

        public static int RemoveAllActive(Character character)
        {
            if (character?.StatusEffectMngr == null)
            {
                return 0;
            }

            int removed = 0;

            foreach (StatusEffect effect in StatusEffectsHelpers.GetActiveStatusEffects(character))
            {
                if (Remove(character, effect))
                {
                    removed++;
                }
            }

            return removed;
        }
    }
}
