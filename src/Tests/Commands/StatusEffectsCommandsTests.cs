#if DEBUG
using System.Linq;
using OutwardBasicChatCommands.Tests.Utilities;
using OutwardBasicChatCommands.Utility.Helpers;

namespace OutwardBasicChatCommands.Tests.Commands
{
    [Category("StatusEffectsCommands")]
    public static class StatusEffectsCommandsTests
    {
        [Test]
        public static void GetAllStatusEffects_ReturnsNonNull()
        {
            var data = StatusEffectsHelpers.GetAllStatusEffects();
            Assert.IsNotNull(data.StatusEffects, "GetAllStatusEffects should not return null");
        }

        [Test]
        public static void GetAllStatusEffects_ReturnsNonEmpty()
        {
            var data = StatusEffectsHelpers.GetAllStatusEffects();
            Assert.IsTrue(data.TotalCount > 0, $"Expected status effects > 0, got {data.TotalCount}");
        }

        [Test]
        public static void GetAllStatusEffects_HasIdentifiers()
        {
            var data = StatusEffectsHelpers.GetAllStatusEffects();
            int withIdentifier = 0;
            foreach (var effect in data.StatusEffects)
            {
                if (!string.IsNullOrEmpty(effect.IdentifierName))
                    withIdentifier++;
            }
            Assert.IsTrue(withIdentifier > 0, "At least some effects should have identifiers");
        }

        [Test]
        public static void GetActiveStatusEffects_NullCharacter_ReturnsEmpty()
        {
            var active = StatusEffectsHelpers.GetActiveStatusEffects(null);
            Assert.IsNotNull(active);
            Assert.AreEqual(0, active.Count);
        }

        [Test]
        public static void FindStatusEffect_ByIdentifier_IsCaseInsensitive()
        {
            var data = StatusEffectsHelpers.GetAllStatusEffects();
            Assert.IsTrue(data.TotalCount > 0, "Need at least one status effect");

            foreach (var effect in data.StatusEffects)
            {
                if (string.IsNullOrEmpty(effect.IdentifierName))
                    continue;

                var found = StatusEffectsHelpers.FindStatusEffect(effect.IdentifierName.ToUpperInvariant());
                Assert.IsNotNull(found, $"Should resolve identifier '{effect.IdentifierName}' case-insensitively");
                Assert.AreEqual(effect.IdentifierName, found.IdentifierName);
                return;
            }
        }

        [Test]
        public static void FindStatusEffect_ByStatusName_Works()
        {
            var data = StatusEffectsHelpers.GetAllStatusEffects();
            Assert.IsTrue(data.TotalCount > 0, "Need at least one status effect");

            foreach (var effect in data.StatusEffects)
            {
                if (string.IsNullOrEmpty(effect.StatusName))
                    continue;

                var found = StatusEffectsHelpers.FindStatusEffect(effect.StatusName);
                Assert.IsNotNull(found, $"Should resolve status name '{effect.StatusName}'");
                return;
            }
        }

        [Test]
        public static void FindStatusEffect_Unknown_ReturnsNull()
        {
            Assert.IsNull(
                StatusEffectsHelpers.FindStatusEffect("NonExistentStatus_12345678"),
                "Should return null for unknown status effect");
        }

        [Test]
        public static void FindStatusEffect_NullOrEmpty_ReturnsNull()
        {
            Assert.IsNull(StatusEffectsHelpers.FindStatusEffect(null), "Should return null for null input");
            Assert.IsNull(StatusEffectsHelpers.FindStatusEffect("   "), "Should return null for whitespace input");
        }

        [Test]
        public static void Filter_NullOrBlank_ReturnsEverything()
        {
            var data = StatusEffectsHelpers.GetAllStatusEffects();

            var all = StatusEffectsPrinter.Filter(data.StatusEffects, null);
            var blank = StatusEffectsPrinter.Filter(data.StatusEffects, "   ");

            Assert.AreEqual(data.TotalCount, all.Count, "Null filter should keep every effect");
            Assert.AreEqual(data.TotalCount, blank.Count, "Whitespace filter should keep every effect");
        }

        [Test]
        public static void Filter_MatchesIdentifierAndName_CaseInsensitive()
        {
            var data = StatusEffectsHelpers.GetAllStatusEffects();

            foreach (var effect in data.StatusEffects)
            {
                if (string.IsNullOrEmpty(effect.IdentifierName))
                    continue;

                var byUpper = StatusEffectsPrinter.Filter(data.StatusEffects, effect.IdentifierName.ToUpperInvariant());
                Assert.IsTrue(
                    byUpper.Any(e => e.IdentifierName == effect.IdentifierName),
                    $"Uppercase identifier '{effect.IdentifierName}' should still match");
                return;
            }
        }

        [Test]
        public static void Filter_UnknownSubstring_ReturnsEmpty()
        {
            var data = StatusEffectsHelpers.GetAllStatusEffects();
            var matches = StatusEffectsPrinter.Filter(data.StatusEffects, "zzzznotarealfilterzzzz");
            Assert.AreEqual(0, matches.Count, "Nonsense filter should match nothing");
        }

        [Test]
        public static void Filter_DoesNotReturnNull()
        {
            var data = StatusEffectsHelpers.GetAllStatusEffects();
            Assert.IsNotNull(StatusEffectsPrinter.Filter(data.StatusEffects, "fire"));
        }

        [Test]
        public static void IsLevelBased_MatchesLevelStatusEffectType()
        {
            var data = StatusEffectsHelpers.GetAllStatusEffects();

            foreach (var effect in data.StatusEffects)
            {
                Assert.AreEqual(
                    effect is LevelStatusEffect ? 1 : 0,
                    StatusEffectInflictor.IsLevelBased(effect) ? 1 : 0,
                    $"Level-based detection wrong for {effect.IdentifierName}");
            }
        }

        [Test]
        public static void GetMaxLevel_NonLevelEffect_IsOne()
        {
            var data = StatusEffectsHelpers.GetAllStatusEffects();

            foreach (var effect in data.StatusEffects)
            {
                if (StatusEffectInflictor.IsLevelBased(effect))
                    continue;

                Assert.AreEqual(1, StatusEffectInflictor.GetMaxLevel(effect), "Non-level effects report max 1");
                return;
            }
        }

        [Test]
        public static void TrySetLevel_NonLevelEffect_IsRejected()
        {
            var data = StatusEffectsHelpers.GetAllStatusEffects();

            foreach (var effect in data.StatusEffects)
            {
                if (StatusEffectInflictor.IsLevelBased(effect))
                    continue;

                Assert.IsFalse(
                    StatusEffectInflictor.TrySetLevel(effect, 1, out string rejection),
                    "Setting a level on a non-level effect should be rejected");
                Assert.IsNotNull(rejection, "Rejection reason should be provided");
                return;
            }
        }

        [Test]
        public static void TrySetLevel_NullEffect_IsRejected()
        {
            Assert.IsFalse(
                StatusEffectInflictor.TrySetLevel(null, 1, out _),
                "Null effect should be rejected");
        }

        [Test]
        public static void TryInflict_NullCharacter_IsRejected()
        {
            var data = StatusEffectsHelpers.GetAllStatusEffects();
            Assert.IsTrue(data.TotalCount > 0, "Need at least one status effect");

            foreach (var effect in data.StatusEffects)
            {
                Assert.IsFalse(
                    StatusEffectInflictor.TryInflict(null, effect, out _, out string failure),
                    "Null character should be rejected");
                Assert.IsNotNull(failure, "Failure reason should be provided");
                return;
            }
        }

        [Test]
        public static void TryInflict_NullPrefab_IsRejected()
        {
            var character = CharacterManager.Instance?.GetFirstLocalCharacter();
            if (character == null)
                return;

            Assert.IsFalse(
                StatusEffectInflictor.TryInflict(character, null, out _, out string failure),
                "Null prefab should be rejected");
            Assert.IsNotNull(failure, "Failure reason should be provided");
        }

        [Test]
        public static void IsActiveStatusEffect_NullCharacter_ReturnsFalse()
        {
            var data = StatusEffectsHelpers.GetAllStatusEffects();
            foreach (var effect in data.StatusEffects)
            {
                Assert.IsFalse(
                    StatusEffectsHelpers.IsActiveStatusEffect(null, effect),
                    "Null character should never report an active status effect");
                return;
            }
        }
    }
}
#endif
