#if DEBUG
using System.Linq;
using OutwardBasicChatCommands.Tests.Utilities;
using OutwardBasicChatCommands.Utility.Helpers;

namespace OutwardBasicChatCommands.Tests.Commands
{
    [Category("StatusEffectListParser")]
    public static class StatusEffectListParserTests
    {
        [Test]
        public static void TryParse_Empty_IsRejected()
        {
            Assert.IsFalse(StatusEffectListParser.TryParse("", out var entries, out string error), "Empty list should be rejected");
            Assert.IsNotNull(error, "Error message should be provided");
            Assert.AreEqual(0, entries.Count);
        }

        [Test]
        public static void TryParse_WhitespaceOnly_IsRejected()
        {
            Assert.IsFalse(StatusEffectListParser.TryParse("   ", out _, out _), "Whitespace-only list should be rejected");
        }

        [Test]
        public static void TryParse_Null_IsRejected()
        {
            Assert.IsFalse(StatusEffectListParser.TryParse(null, out _, out _), "Null list should be rejected");
        }

        [Test]
        public static void TryParse_SingleName_IsAccepted()
        {
            Assert.IsTrue(StatusEffectListParser.TryParse("poison", out var entries, out _), "Single name should parse");
            Assert.AreEqual(1, entries.Count);
            Assert.AreEqual("poison", entries[0].Name);
            Assert.AreEqual(-1, entries[0].Level ?? -1, "No suffix means no level");
        }

        [Test]
        public static void TryParse_NamesAndLevels_AreSeparated()
        {
            StatusEffectListParser.TryParse("poison bleeding|2", out var entries, out _);

            Assert.AreEqual(2, entries.Count);
            Assert.AreEqual("poison", entries[0].Name);
            Assert.AreEqual(-1, entries[0].Level ?? -1);
            Assert.AreEqual("bleeding", entries[1].Name);
            Assert.AreEqual(2, entries[1].Level ?? -1);
        }

        [Test]
        public static void TryParse_CommaAndSpaceSeparators_AreAccepted()
        {
            StatusEffectListParser.TryParse("a|1,b c|3", out var entries, out _);

            Assert.AreEqual(3, entries.Count, "Comma and whitespace should both split entries");
            Assert.AreEqual("b", entries[1].Name);
            Assert.AreEqual(3, entries[2].Level ?? -1);
        }

        [Test]
        public static void TryParse_LevelZero_IsAccepted()
        {
            StatusEffectListParser.TryParse("poison|0", out var entries, out _);

            Assert.AreEqual(1, entries.Count);
            Assert.AreEqual(0, entries[0].Level ?? -1, "Level 0 is a valid request");
        }

        [Test]
        public static void TryParse_NegativeLevel_IsRejected()
        {
            Assert.IsFalse(StatusEffectListParser.TryParse("poison|-1", out _, out string error), "Negative level should be rejected");
            Assert.IsNotNull(error, "Error message should be provided");
        }

        [Test]
        public static void TryParse_NonNumericLevel_IsRejected()
        {
            Assert.IsFalse(StatusEffectListParser.TryParse("poison|abc", out _, out _), "Non-numeric level should be rejected");
        }

        [Test]
        public static void TryParse_EmptyName_IsRejected()
        {
            Assert.IsFalse(StatusEffectListParser.TryParse("|2", out _, out string error), "Empty name should be rejected");
            Assert.IsNotNull(error, "Error message should be provided");
        }

        [Test]
        public static void TryParse_AllSelector_IsRejected()
        {
            Assert.IsFalse(StatusEffectListParser.TryParse("*", out _, out string error), "'*' should be rejected inside a list");
            Assert.IsNotNull(error, "Error message should be provided");
        }

        [Test]
        public static void TryParse_TrimsEntryNames()
        {
            Assert.IsTrue(StatusEffectListParser.TryParse("  poison  ", out var entries, out _), "Padding should be trimmed");
            Assert.AreEqual("poison", entries[0].Name);
        }
    }
}
#endif