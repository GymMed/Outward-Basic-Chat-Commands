using OutwardBasicChatCommands.Utility.Data;
using OutwardBasicChatCommands.Utility.Enums;
using OutwardBasicChatCommands.Utility.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace OutwardBasicChatCommands.Events.Publishers
{
    public static class RecipeCommandsPublisher
    {
        // GetLearnedItemUIDs() returns a reference to the same List<string> as m_learnedItemUIDs.
        // We modify through this reference. After modification, we invoke "IncreaseVersion"
        // via MonoBehaviour.Invoke to trigger CharacterKnowledge.UpdateVersion internally.

        // --- /recipes ---
        public static void SendAddRecipesCommand()
        {
            Dictionary<string, (string, string)> parameters = new()
            {
                {
                    CommandArgumentNames.Type,
                    ("Optional. Crafting type filter: 0 - all | 1 - alchemy | 2 - cooking | 3 - survival | 4 - forge", "0")
                },
                {
                    CommandArgumentNames.Short,
                    ("Optional. If true (default), shows only count of recipes. Pass --short=false to list every recipe.", "true")
                }
            };

            EventBusPublisherHelpers.PublishCommand(
                "recipes",
                parameters,
                RecipesInformation,
                "Provides information about all crafting recipes. Requires debug mode.",
                requiresDebugMode: true);
        }

        public static void RecipesInformation(Character character, Dictionary<string, string> arguments)
        {
            if (!ChatHelpers.TryGetChatPanel(character, out ChatPanel panel)) return;

            arguments.TryGetValue(CommandArgumentNames.Type, out string typeArg);
            arguments.TryGetValue(CommandArgumentNames.Short, out string shortArg);

            CraftingTypes category = CraftingTypes.All;

            if (!string.IsNullOrWhiteSpace(typeArg))
            {
                if (!ChatHelpers.TryParseBoundedInt(typeArg, 0, 0, 4, out int typeIndex)
                    || !Enum.IsDefined(typeof(CraftingTypes), typeIndex))
                {
                    ChatHelpers.SendChatLog(panel, $"Unknown crafting type '{typeArg}'!", ChatLogStatus.Error);
                    return;
                }

                category = (CraftingTypes)typeIndex;
            }

            bool isShort = ChatHelpers.ParseBoolean(shortArg, fallback: true);

            RecipeHelpers.PrintRecipes(panel, RecipeHelpers.GetRecipeData(), category, isShort);
        }

        // --- /learnRecipe ---
        public static void SendAddLearnRecipeCommand()
        {
            Dictionary<string, (string, string)> parameters = new()
            {
                {
                    CommandArgumentNames.Name,
                    ($"Required. Recipe name or RecipeID to learn, or '{ChatHelpers.AllSelector}' for every recipe.", null)
                }
            };

            EventBusPublisherHelpers.PublishCommand(
                "learnRecipe",
                parameters,
                LearnRecipe,
                "Learns a specific recipe by name or ID, or every recipe with '*'. Shows character notification. Requires debug mode.",
                requiresDebugMode: true);
        }

        public static void LearnRecipe(Character character, Dictionary<string, string> arguments)
        {
            if (!ChatHelpers.TryGetChatPanel(character, out ChatPanel panel)) return;

            arguments.TryGetValue(CommandArgumentNames.Name, out string nameOrId);

            if (string.IsNullOrWhiteSpace(nameOrId))
            {
                ChatHelpers.SendChatLog(panel, $"Recipe name, ID or '{ChatHelpers.AllSelector}' is required!", ChatLogStatus.Error);
                return;
            }

            if (ChatHelpers.IsAllSelector(nameOrId))
            {
                LearnAllRecipes(character, panel);
                return;
            }

            Recipe recipe = RecipeHelpers.FindRecipe(nameOrId);

            if (recipe == null)
            {
                ChatHelpers.SendChatLog(panel, $"Recipe '{nameOrId}' not found!", ChatLogStatus.Error);
                return;
            }

            CharacterRecipeKnowledge knowledge = character.Inventory?.RecipeKnowledge;

            if (knowledge == null)
            {
                ChatHelpers.SendChatLog(panel, "Recipe knowledge not available!", ChatLogStatus.Error);
                return;
            }

            if (knowledge.IsRecipeLearned(recipe.UID))
            {
                ChatHelpers.SendChatLog(panel, $"Recipe '{recipe.Name}' is already learned!", ChatLogStatus.Warning);
                return;
            }

            knowledge.LearnRecipe(recipe);
            RecipeTracker.Track(recipe.UID);
            ChatHelpers.SendChatLog(panel, $"Learned recipe: {recipe.Name}!", ChatLogStatus.Success);
        }

        private static void LearnAllRecipes(Character character, ChatPanel panel)
        {
            CharacterRecipeKnowledge knowledge = character.Inventory?.RecipeKnowledge;

            if (knowledge == null)
            {
                ChatHelpers.SendChatLog(panel, "Recipe knowledge not available!", ChatLogStatus.Error);
                return;
            }

            List<Recipe> allRecipes = RecipeHelpers.GetAllRecipes();
            int learned = 0;

            foreach (Recipe recipe in allRecipes)
            {
                if (!knowledge.IsRecipeLearned(recipe.UID))
                {
                    knowledge.LearnRecipe(recipe);
                    RecipeTracker.Track(recipe.UID);
                    learned++;
                }
            }

            ChatHelpers.SendChatLog(panel,
                $"Learned {learned} new recipes! ({allRecipes.Count} total)",
                ChatLogStatus.Success);
        }

        // --- /forgetRecipe ---
        public static void SendAddForgetRecipeCommand()
        {
            Dictionary<string, (string, string)> parameters = new()
            {
                {
                    CommandArgumentNames.Name,
                    ("Required. Recipe name/ID, 'all' for command-learned only, or 'absoluteAll' for everything.", null)
                }
            };

            EventBusPublisherHelpers.PublishCommand(
                "forgetRecipe",
                parameters,
                ForgetRecipe,
                "Forgets recipes: specific by name/ID, 'all' for command-learned only, 'absoluteAll' for all learned. Shows notifications. Requires debug mode.",
                requiresDebugMode: true);
        }

        public static void ForgetRecipe(Character character, Dictionary<string, string> arguments)
        {
            if (!ChatHelpers.TryGetChatPanel(character, out ChatPanel panel)) return;

            arguments.TryGetValue(CommandArgumentNames.Name, out string nameOrId);

            if (string.IsNullOrWhiteSpace(nameOrId))
            {
                ChatHelpers.SendChatLog(panel, "Recipe name, ID, 'all', or 'absoluteAll' is required!", ChatLogStatus.Error);
                return;
            }

            CharacterRecipeKnowledge knowledge = character.Inventory?.RecipeKnowledge;

            if (knowledge == null)
            {
                ChatHelpers.SendChatLog(panel, "Recipe knowledge not available!", ChatLogStatus.Error);
                return;
            }

            if (string.Equals(nameOrId, "all", StringComparison.OrdinalIgnoreCase))
            {
                ForgetCommandLearned(character, knowledge, panel);
            }
            else if (string.Equals(nameOrId, "absoluteAll", StringComparison.OrdinalIgnoreCase))
            {
                AbsoluteForgetAll(character, knowledge, panel);
            }
            else
            {
                ForgetSingle(character, knowledge, nameOrId, panel);
            }
        }

        // --- Private forget helpers ---

        private static void ForgetSingle(Character character, CharacterRecipeKnowledge knowledge, string nameOrId, ChatPanel panel)
        {
            Recipe recipe = RecipeHelpers.FindRecipe(nameOrId);

            if (recipe == null)
            {
                ChatHelpers.SendChatLog(panel, $"Recipe '{nameOrId}' not found!", ChatLogStatus.Error);
                return;
            }

            if (!knowledge.IsRecipeLearned(recipe.UID))
            {
                ChatHelpers.SendChatLog(panel, $"Recipe '{recipe.Name}' is not learned!", ChatLogStatus.Warning);
                return;
            }

            RemoveRecipeUID(knowledge, recipe.UID);
            RecipeTracker.Untrack(recipe.UID);
            ShowNotification(character, $"Recipe forgotten: {recipe.Name}");
            ChatHelpers.SendChatLog(panel, $"Forgot recipe: {recipe.Name}!", ChatLogStatus.Success);
        }

        private static void ForgetCommandLearned(Character character, CharacterRecipeKnowledge knowledge, ChatPanel panel)
        {
            IEnumerable<string> trackedUIDs = RecipeTracker.GetAll();
            List<string> removedNames = new();

            foreach (string uid in trackedUIDs)
            {
                if (knowledge.IsRecipeLearned(uid))
                {
                    Recipe recipe = FindRecipeByUID(uid);
                    string displayName = recipe?.Name ?? uid;
                    RemoveRecipeUID(knowledge, uid);
                    removedNames.Add(displayName);
                }
            }

            RecipeTracker.Clear();
            ShowNotification(character, $"Forgot {removedNames.Count} command-learned recipes");
            ChatHelpers.SendChatLog(panel, $"Forgot {removedNames.Count} command-learned recipes!", ChatLogStatus.Success);
        }

        private static void AbsoluteForgetAll(Character character, CharacterRecipeKnowledge knowledge, ChatPanel panel)
        {
            IList<string> uids = knowledge.GetLearnedItemUIDs();
            List<string> snapshot = new(uids);
            int count = snapshot.Count;

            foreach (string uid in snapshot)
            {
                uids.Remove(uid);
            }

            TriggerVersionUpdate(character.Inventory?.RecipeKnowledge);
            RecipeTracker.Clear();
            ShowNotification(character, $"Forgot all {count} recipes");
            ChatHelpers.SendChatLog(panel, $"Forgot all {count} recipes!", ChatLogStatus.Success);
        }

        // --- Helpers ---

        private static void RemoveRecipeUID(CharacterKnowledge knowledge, string recipeUID)
        {
            IList<string> uids = knowledge.GetLearnedItemUIDs();
            uids.Remove(recipeUID);
            TriggerVersionUpdate(knowledge);
        }

        private static void TriggerVersionUpdate(CharacterKnowledge knowledge)
        {
            if (knowledge != null)
            {
                ((MonoBehaviour)knowledge).Invoke("IncreaseVersion", 0.1f);
            }
        }

        private static Recipe FindRecipeByUID(string uid)
        {
            foreach (Recipe recipe in RecipeManager.Instance.m_recipes.Values)
            {
                if (recipe.UID == uid)
                {
                    return recipe;
                }
            }

            return null;
        }

        private static void ShowNotification(Character character, string message)
        {
            character?.CharacterUI?.ShowInfoNotification(message, ItemManager.Instance.RecipeLearntIcon, true);
        }

        }
}
