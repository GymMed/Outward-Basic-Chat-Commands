#if DEBUG
using OutwardBasicChatCommands.Managers;
using OutwardBasicChatCommands.Tests.Utilities;
using OutwardBasicChatCommands.Utility.Data;
using OutwardBasicChatCommands.Utility.Enums;
using System.Collections.Generic;

namespace OutwardBasicChatCommands.Tests.Commands
{
    [Category("SceneEnemies")]
    public static class SceneEnemiesTests
    {
        private static string IdentificatorOf(string id, string gameLocation)
        {
            var enemy = new EnemyIdentificationData("X", "x", "x", id, "", gameLocation);
            return SceneEnemiesBossRegistry.GetIdentificatorFromEnemyIdentification(enemy);
        }

        [Test]
        public static void FixAreaNameForCode_ReplacesSpaces()
        {
            Assert.AreEqual("Scarlet_Sanctuary",
                SceneEnemiesBossRegistry.FixAreaNameForCode("Scarlet Sanctuary"));
        }

        [Test]
        public static void FixAreaNameForCode_TrimsOuterWhitespace()
        {
            Assert.AreEqual("Scarlet_Sanctuary",
                SceneEnemiesBossRegistry.FixAreaNameForCode("  Scarlet Sanctuary  "));
        }

        [Test]
        public static void Identificator_CombinesIdAndFixedArea()
        {
            Assert.AreEqual("4eeggsSn2Eyah4IjjqvpYQ_Scarlet_Sanctuary",
                IdentificatorOf("4eeggsSn2Eyah4IjjqvpYQ", "Scarlet Sanctuary"));
        }

        [Test]
        public static void StoryBoss_IsRegistered()
        {
            BossCategories? category = SceneEnemiesBossRegistry.GetCategory(
                IdentificatorOf("4eeggsSn2Eyah4IjjqvpYQ", "Scarlet Sanctuary"));

            Assert.IsTrue(category == BossCategories.Story, "Burning Man in Scarlet Sanctuary should be a Story boss");
        }

        [Test]
        public static void ArenaBoss_IsRegistered()
        {
            BossCategories? category = SceneEnemiesBossRegistry.GetCategory(
                IdentificatorOf("eCz766tEIEOWfK81om19wg", "Unknown Arena"));

            Assert.IsTrue(category == BossCategories.Arena, "Cyrene in Levant Arena should be an Arena boss");
        }

        [Test]
        public static void PawnBoss_IsRegistered()
        {
            BossCategories? category = SceneEnemiesBossRegistry.GetCategory(
                IdentificatorOf("AbvgKMnPLUiffB6LzjaguQ", "Unknown Arena"));

            Assert.IsTrue(category == BossCategories.Pawn, "Balira in Tower of Regrets Arena should be a Pawn boss");
        }

        [Test]
        public static void UnknownKey_IsNotRegistered()
        {
            BossCategories? category = SceneEnemiesBossRegistry.GetCategory(
                IdentificatorOf("NoSuchUid", "Some Area"));

            Assert.IsFalse(category.HasValue, "A UID outside the boss tables must not resolve to a category");
        }

        [Test]
        public static void KnownEnemyGroupData_IsPopulated()
        {
            Assert.AreEqual(5, StoryBossesHelper.Enemies.Count, "StoryBosses should hold 5 entries");
            Assert.AreEqual(24, UniqueArenaBossesHelper.Enemies.Count, "UniqueArenaBosses should hold 24 entries");
            Assert.AreEqual(3, BossPawnsHelper.Enemies.Count, "BossPawns should hold 3 entries");
        }
    }
}
#endif