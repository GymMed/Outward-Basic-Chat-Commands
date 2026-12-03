using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OutwardBasicChatCommands.Utility.Data
{
    public struct RecipeData
    {
        public IEnumerable<Recipe> AlchemyRecipes;
        public IEnumerable<Recipe> CookingRecipes;
        public IEnumerable<Recipe> SurvivalRecipes;
        public IEnumerable<Recipe> ForgeRecipes;

        public RecipeData(
            IEnumerable<Recipe> alchemyRecipes,
            IEnumerable<Recipe> cookingRecipes,
            IEnumerable<Recipe> survivalRecipes,
            IEnumerable<Recipe> forgeRecipes)
        {
            AlchemyRecipes = alchemyRecipes;
            CookingRecipes = cookingRecipes;
            SurvivalRecipes = survivalRecipes;
            ForgeRecipes = forgeRecipes;
        }
    }
}
