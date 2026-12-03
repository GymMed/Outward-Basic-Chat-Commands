using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OutwardBasicChatCommands.Utility.Helpers
{
    public static class RecipeTracker
    {
        private static readonly HashSet<string> _commandLearnedUIDs = new();

        public static void Track(string recipeUID)
        {
            _commandLearnedUIDs.Add(recipeUID);
        }

        public static void TrackRange(IEnumerable<string> recipeUIDs)
        {
            foreach (string uid in recipeUIDs)
            {
                _commandLearnedUIDs.Add(uid);
            }
        }

        public static void Untrack(string recipeUID)
        {
            _commandLearnedUIDs.Remove(recipeUID);
        }

        public static bool IsCommandLearned(string recipeUID)
        {
            return _commandLearnedUIDs.Contains(recipeUID);
        }

        public static IEnumerable<string> GetAll()
        {
            return new HashSet<string>(_commandLearnedUIDs);
        }

        public static int Count => _commandLearnedUIDs.Count;

        public static void Clear()
        {
            _commandLearnedUIDs.Clear();
        }
    }
}
