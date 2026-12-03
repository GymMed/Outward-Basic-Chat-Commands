#if DEBUG
using OutwardBasicChatCommands.Tests.Utilities;
using OutwardBasicChatCommands.Utility.Helpers;

namespace OutwardBasicChatCommands.Tests.Commands
{
    [Category("ChatArgumentParsing")]
    public static class ChatArgumentParsingTests
    {
        [Test]
        public static void ParseBoolean_TrueLiterals_ReturnTrue()
        {
            foreach (string value in new[] { "true", "TRUE", "True", " true ", "1", "yes", "on" })
            {
                Assert.IsTrue(ChatHelpers.ParseBoolean(value), $"'{value}' should parse as true");
            }
        }

        [Test]
        public static void ParseBoolean_FalseLiterals_ReturnFalse()
        {
            foreach (string value in new[] { "false", "FALSE", "False", " false ", "0", "no", "off" })
            {
                Assert.IsFalse(ChatHelpers.ParseBoolean(value), $"'{value}' should parse as false");
            }
        }

        [Test]
        public static void ParseBoolean_Unknown_UsesFallback()
        {
            Assert.IsTrue(ChatHelpers.ParseBoolean("banana", fallback: true), "Unknown value should use fallback true");
            Assert.IsFalse(ChatHelpers.ParseBoolean("banana", fallback: false), "Unknown value should use fallback false");
        }

        [Test]
        public static void ParseBoolean_NullOrEmpty_UsesFallback()
        {
            Assert.IsTrue(ChatHelpers.ParseBoolean(null, fallback: true), "Null should use fallback");
            Assert.IsTrue(ChatHelpers.ParseBoolean("   ", fallback: true), "Whitespace should use fallback");
            Assert.IsFalse(ChatHelpers.ParseBoolean(null), "Null should default to fallback false");
        }

        [Test]
        public static void IsAllSelector_MatchesStar()
        {
            Assert.IsTrue(ChatHelpers.IsAllSelector("*"), "Star should be recognised as all selector");
            Assert.IsTrue(ChatHelpers.IsAllSelector(" * "), "Star should be recognised after trimming");
        }

        [Test]
        public static void IsAllSelector_RejectsOtherValues()
        {
            Assert.IsFalse(ChatHelpers.IsAllSelector(null), "Null is not the all selector");
            Assert.IsFalse(ChatHelpers.IsAllSelector("all"), "'all' is a recipe-only keyword, not the wildcard");
            Assert.IsFalse(ChatHelpers.IsAllSelector("**"), "Partial wildcard should not match");
        }

        [Test]
        public static void TryParseBoundedInt_ValidValue_ReturnsTrueAndParses()
        {
            foreach (string value in new[] { "0", " 2 ", "+3", "4" })
            {
                Assert.IsTrue(
                    ChatHelpers.TryParseBoundedInt(value, -1, 0, 4, out int result),
                    $"'{value}' should parse within 0..4");
                Assert.AreEqual(int.Parse(value.Trim()), result);
            }
        }

        [Test]
        public static void TryParseBoundedInt_OutOfRange_UsesFallback()
        {
            Assert.IsFalse(ChatHelpers.TryParseBoundedInt("-1", 7, 0, 4, out int low), "Below min should fail");
            Assert.AreEqual(7, low);

            Assert.IsFalse(ChatHelpers.TryParseBoundedInt("5", 7, 0, 4, out int high), "Above max should fail");
            Assert.AreEqual(7, high);
        }

        [Test]
        public static void TryParseBoundedInt_NonNumericOrEmpty_UsesFallback()
        {
            Assert.IsFalse(ChatHelpers.TryParseBoundedInt("banana", 3, 0, 4, out int text), "Non-numeric should fail");
            Assert.AreEqual(3, text);

            Assert.IsFalse(ChatHelpers.TryParseBoundedInt(null, 3, 0, 4, out int nullValue), "Null should fail");
            Assert.AreEqual(3, nullValue);

            Assert.IsFalse(ChatHelpers.TryParseBoundedInt("   ", 3, 0, 4, out int blank), "Whitespace should fail");
            Assert.AreEqual(3, blank);

            Assert.IsFalse(ChatHelpers.TryParseBoundedInt("1.5", 3, 0, 4, out int fraction), "Non-integer should fail");
            Assert.AreEqual(3, fraction);
        }

        [Test]
        public static void TryParseBoundedInt_AllowsZeroLowerBound()
        {
            Assert.IsTrue(
                ChatHelpers.TryParseBoundedInt("0", -1, 0, int.MaxValue, out int zero),
                "Zero must be parseable as a level");
            Assert.AreEqual(0, zero);
        }

        [Test]
        public static void AllSelector_DoesNotCollideWithRealRecipeName()
        {
            var recipes = RecipeHelpers.GetAllRecipes();
            Assert.IsTrue(recipes.Count > 0, "Expected recipes > 0");

            foreach (Recipe recipe in recipes)
            {
                Assert.IsFalse(
                    ChatHelpers.IsAllSelector(recipe.Name),
                    $"Recipe '{recipe.Name}' collides with the wildcard selector");
            }
        }
    }
}
#endif