using OutwardBasicChatCommands.Utility.Data;
using OutwardBasicChatCommands.Utility.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OutwardBasicChatCommands.Utility.Helpers
{
    public static class RecipeHelpers
    {
        public static RecipeData GetRecipeData()
        {
            return new RecipeData(
                GetRecipesByType(Recipe.CraftingType.Alchemy),
                GetRecipesByType(Recipe.CraftingType.Cooking),
                GetRecipesByType(Recipe.CraftingType.Survival),
                GetRecipesByType(Recipe.CraftingType.Forge));
        }

        public static List<Recipe> GetRecipesByType(Recipe.CraftingType craftingType)
        {
            List<Recipe> recipes = new();

            foreach (Recipe recipe in RecipeManager.Instance.m_recipes.Values)
            {
                if (recipe.CraftingStationType == craftingType)
                {
                    recipes.Add(recipe);
                }
            }

            return recipes;
        }

        public static List<Recipe> GetAllRecipes()
        {
            return RecipeManager.Instance.m_recipes.Values.ToList();
        }

        public static Recipe FindRecipe(string nameOrId)
        {
            if (string.IsNullOrWhiteSpace(nameOrId))
            {
                return null;
            }

            if (int.TryParse(nameOrId, out int recipeId))
            {
                foreach (Recipe recipe in RecipeManager.Instance.m_recipes.Values)
                {
                    if (recipe.RecipeID == recipeId)
                    {
                        return recipe;
                    }
                }
            }

            foreach (Recipe recipe in RecipeManager.Instance.m_recipes.Values)
            {
                if (string.Equals(recipe.Name, nameOrId, StringComparison.OrdinalIgnoreCase))
                {
                    return recipe;
                }
            }

            return null;
        }

        public static void PrintRecipes(ChatPanel panel, IEnumerable<Recipe> recipes)
        {
            if (panel == null) return;

            ChatHelpers.SendChatLog(panel, "Name | RecipeID | CraftingType!");

            foreach (Recipe recipe in recipes)
            {
                ChatHelpers.SendChatLog(panel,
                    $"{recipe.Name} | {recipe.RecipeID} | {recipe.CraftingStationType}!");
            }
        }

        public static void PrintRecipes(ChatPanel panel, RecipeData data, CraftingTypes category, bool isShort)
        {
            if (panel == null) return;

            List<Recipe> recipes = SelectRecipes(data, category);

            ChatHelpers.PrintList(
                panel,
                isShort,
                () => recipes.Select(recipe => $"{recipe.Name} | {recipe.RecipeID} | {recipe.CraftingStationType}!"),
                BuildSummary(data, category));
        }

        private static List<Recipe> SelectRecipes(RecipeData data, CraftingTypes category)
        {
            switch (category)
            {
                case CraftingTypes.Alchemy:
                    return new List<Recipe>(data.AlchemyRecipes);
                case CraftingTypes.Cooking:
                    return new List<Recipe>(data.CookingRecipes);
                case CraftingTypes.Survival:
                    return new List<Recipe>(data.SurvivalRecipes);
                case CraftingTypes.Forge:
                    return new List<Recipe>(data.ForgeRecipes);
                case CraftingTypes.All:
                default:
                    List<Recipe> all = new();
                    all.AddRange(data.AlchemyRecipes);
                    all.AddRange(data.CookingRecipes);
                    all.AddRange(data.SurvivalRecipes);
                    all.AddRange(data.ForgeRecipes);
                    return all;
            }
        }

        private static string BuildSummary(RecipeData data, CraftingTypes category)
        {
            if (category != CraftingTypes.All)
            {
                return $"Total {SelectRecipes(data, category).Count} {category} recipes!";
            }

            return $"Total {data.AlchemyRecipes.Count()} Alchemy, {data.CookingRecipes.Count()} Cooking, "
                 + $"{data.SurvivalRecipes.Count()} Survival, {data.ForgeRecipes.Count()} Forge, "
                 + $"{data.AlchemyRecipes.Count() + data.CookingRecipes.Count() + data.SurvivalRecipes.Count() + data.ForgeRecipes.Count()} recipes!";
        }
    }
}
