using OutwardBasicChatCommands.Utility.Data;
using OutwardBasicChatCommands.Utility.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OutwardBasicChatCommands.Utility.Helpers
{
    public static class StatusEffectsHelpers
    {
        public static StatusEffect FindStatusEffect(string nameOrIdentifier)
        {
            if (string.IsNullOrWhiteSpace(nameOrIdentifier))
            {
                return null;
            }

            string query = nameOrIdentifier.Trim();

            foreach (KeyValuePair<string, StatusEffect> prefab in ResourcesPrefabManager.STATUSEFFECT_PREFABS)
            {
                StatusEffect effect = prefab.Value;

                if (effect == null)
                {
                    continue;
                }

                if (string.Equals(effect.IdentifierName, query, StringComparison.OrdinalIgnoreCase)
                    || string.Equals(effect.StatusName, query, StringComparison.OrdinalIgnoreCase))
                {
                    return effect;
                }
            }

            return null;
        }

        public static bool IsActiveStatusEffect(Character character, StatusEffect effect)
        {
            if (character?.StatusEffectMngr == null || effect == null)
            {
                return false;
            }

            return character.StatusEffectMngr.HasStatusEffect(effect.IdentifierName);
        }

        public static StatusEffectsData GetAllStatusEffects()
        {
            List<StatusEffect> effects = new();

            foreach (KeyValuePair<string, StatusEffect> prefab in ResourcesPrefabManager.STATUSEFFECT_PREFABS)
            {
                effects.Add(prefab.Value);
            }

            return new StatusEffectsData(effects, effects.Count);
        }

        public static List<StatusEffect> GetActiveStatusEffects(Character character)
        {
            if (character?.StatusEffectMngr == null)
            {
                return new List<StatusEffect>();
            }

            return new List<StatusEffect>(character.StatusEffectMngr.Statuses);
        }
    }
}
