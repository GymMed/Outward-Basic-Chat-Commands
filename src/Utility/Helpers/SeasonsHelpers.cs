using System;
using System.Collections.Generic;
using System.Linq;

namespace OutwardBasicChatCommands.Utility.Helpers
{
    public static class SeasonsHelpers
    {
        public static bool TryResolve(string value, out int index, out string error)
        {
            index = -1;
            error = null;

            if (string.IsNullOrWhiteSpace(value))
            {
                error = "Pass an index or season name shown by /seasons.";
                return false;
            }

            string trimmed = value.Trim();
            int seasonCount = Count();

            if (seasonCount == 0)
            {
                error = "No seasons available.";
                return false;
            }

            if (int.TryParse(trimmed, out int parsed))
            {
                if (IsValidIndex(parsed))
                {
                    index = parsed;
                    return true;
                }

                error = $"Season index must be between 0 and {seasonCount - 1}.";
                return false;
            }

            List<Season> seasons = EnvironmentConditions.Instance?.Seasons;
            for (int i = 0; i < seasons.Count; i++)
            {
                Season season = seasons[i];
                if (season != null && string.Equals(season.name, trimmed, StringComparison.OrdinalIgnoreCase))
                {
                    index = i;
                    return true;
                }
            }

            error = $"Unknown season '{value}'. Use 0-{seasonCount - 1} or one of: {GetAvailableNames()}.";
            return false;
        }

        public static int Count()
        {
            return EnvironmentConditions.Instance?.Seasons?.Count ?? 0;
        }

        public static bool IsValidIndex(int index)
        {
            List<Season> seasons = EnvironmentConditions.Instance?.Seasons;
            return seasons != null && index >= 0 && index < seasons.Count;
        }

        public static Season Get(int index)
        {
            return IsValidIndex(index) ? EnvironmentConditions.Instance.Seasons[index] : null;
        }

        private static string GetAvailableNames()
        {
            List<Season> seasons = EnvironmentConditions.Instance?.Seasons;
            if (seasons == null)
            {
                return "";
            }

            return string.Join(", ", seasons
                .Where(season => season != null && !string.IsNullOrWhiteSpace(season.name))
                .Select(season => season.name));
        }
    }
}
