#if DEBUG
using System.Collections.Generic;
using OutwardBasicChatCommands.Tests.Utilities;
using OutwardBasicChatCommands.Utility.Helpers;

namespace OutwardBasicChatCommands.Tests.Commands
{
    [Category("RecipeCommands")]
    public static class RecipeCommandsTests
    {
        [Test]
        public static void GetAllRecipes_ReturnsNonNull()
        {
            var recipes = RecipeHelpers.GetAllRecipes();
            Assert.IsNotNull(recipes, "GetAllRecipes should not return null");
        }

        [Test]
        public static void GetAllRecipes_ReturnsNonEmpty()
        {
            var recipes = RecipeHelpers.GetAllRecipes();
            Assert.IsTrue(recipes.Count > 0, $"Expected recipes > 0, got {recipes.Count}");
        }

        [Test]
        public static void FindRecipeByName_ReturnsCorrectRecipe()
        {
            var recipes = RecipeHelpers.GetAllRecipes();
            Assert.IsTrue(recipes.Count > 0, "Need at least one recipe");
            Recipe first = recipes[0];
            Recipe found = RecipeHelpers.FindRecipe(first.Name);
            Assert.IsNotNull(found, $"Should find recipe by name '{first.Name}'");
            Assert.AreEqual(first.RecipeID, found.RecipeID);
        }

        [Test]
        public static void FindRecipeById_ReturnsCorrectRecipe()
        {
            var recipes = RecipeHelpers.GetAllRecipes();
            Assert.IsTrue(recipes.Count > 0, "Need at least one recipe");
            Recipe first = recipes[0];
            Recipe found = RecipeHelpers.FindRecipe(first.RecipeID.ToString());
            Assert.IsNotNull(found, $"Should find recipe by ID {first.RecipeID}");
            Assert.AreEqual(first.RecipeID, found.RecipeID);
        }

        [Test]
        public static void FindRecipe_NotFound_ReturnsNull()
        {
            Recipe found = RecipeHelpers.FindRecipe("NonExistentRecipe_12345678");
            Assert.IsNull(found, "Should return null for non-existent recipe");
        }

        [Test]
        public static void FindRecipe_NullOrEmpty_ReturnsNull()
        {
            Recipe found = RecipeHelpers.FindRecipe(null);
            Assert.IsNull(found, "Should return null for null input");
        }

        [Test]
        public static void Tracker_TrackAndClear_Works()
        {
            RecipeTracker.Clear();
            RecipeTracker.Track("test_uid_1");
            RecipeTracker.Track("test_uid_2");
            Assert.AreEqual(2, RecipeTracker.Count);
            RecipeTracker.Clear();
            Assert.AreEqual(0, RecipeTracker.Count);
        }

        [Test]
        public static void Tracker_IsCommandLearned_ReturnsCorrectly()
        {
            RecipeTracker.Clear();
            Assert.IsFalse(RecipeTracker.IsCommandLearned("test_uid_1"));
            RecipeTracker.Track("test_uid_1");
            Assert.IsTrue(RecipeTracker.IsCommandLearned("test_uid_1"));
            RecipeTracker.Untrack("test_uid_1");
            Assert.IsFalse(RecipeTracker.IsCommandLearned("test_uid_1"));
            RecipeTracker.Clear();
        }

        [Test]
        public static void GetRecipesByType_ReturnsLists()
        {
            var alchemy = RecipeHelpers.GetRecipesByType(Recipe.CraftingType.Alchemy);
            var cooking = RecipeHelpers.GetRecipesByType(Recipe.CraftingType.Cooking);
            var survival = RecipeHelpers.GetRecipesByType(Recipe.CraftingType.Survival);
            var forge = RecipeHelpers.GetRecipesByType(Recipe.CraftingType.Forge);

            Assert.IsNotNull(alchemy);
            Assert.IsNotNull(cooking);
            Assert.IsNotNull(survival);
            Assert.IsNotNull(forge);
        }
    }
}
#endif
