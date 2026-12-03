using OutwardBasicChatCommands.Utility.Data;
using OutwardBasicChatCommands.Utility.Enums;
using System;
using System.Collections.Generic;

namespace OutwardBasicChatCommands.Managers
{
    public static class SceneEnemiesBossRegistry
    {
        private static readonly Dictionary<string, BossCategories> _bossLookup =
            new(StringComparer.Ordinal);

        static SceneEnemiesBossRegistry()
        {
            RegisterEnum(StoryBossesHelper.Enemies, BossCategories.Story);
            RegisterEnum(UniqueArenaBossesHelper.Enemies, BossCategories.Arena);
            RegisterEnum(BossPawnsHelper.Enemies, BossCategories.Pawn);
        }

        private static void RegisterEnum<T>(
            Dictionary<T, EnemyIdentificationGroupData> mapping,
            BossCategories category)
            where T : Enum
        {
            foreach (KeyValuePair<T, EnemyIdentificationGroupData> kvp in mapping)
            {
                foreach (EnemyIdentificationData enemy in kvp.Value.Enemies)
                {
                    if (!string.IsNullOrWhiteSpace(enemy.ID))
                    {
                        _bossLookup[GetIdentificatorFromEnemyIdentification(enemy)] = category;
                    }
                }
            }
        }

        public static BossCategories? GetCategory(Character character)
        {
            if (character == null)
            {
                return null;
            }

            return GetCategory(GetEnemyBossIdentificator(character));
        }

        public static BossCategories? GetCategory(string identificator)
        {
            if (string.IsNullOrWhiteSpace(identificator))
            {
                return null;
            }

            return _bossLookup.TryGetValue(identificator, out BossCategories category)
                ? category
                : null;
        }

        public static string GetEnemyBossIdentificator(Character character)
        {
            string location = AreaManager.Instance?.CurrentArea?.GetName();

            if (string.IsNullOrEmpty(location))
            {
                return character.UID.Value;
            }

            return $"{character.UID.Value}_{FixAreaNameForCode(location)}";
        }

        public static string GetIdentificatorFromEnemyIdentification(EnemyIdentificationData enemy)
        {
            return $"{enemy.ID}_{FixAreaNameForCode(enemy.GameLocation)}";
        }

        public static string FixAreaNameForCode(string name)
        {
            return name.Trim().Replace(' ', '_');
        }
    }
}