using UnityEngine;

namespace OutwardBasicChatCommands.Utility.Helpers
{
    public static class SeasonsApplier
    {
        public static bool TrySet(int index, out string error)
        {
            error = null;
            EnvironmentConditions conditions = EnvironmentConditions.Instance;

            if (conditions == null)
            {
                error = "Environment conditions are unavailable.";
                return false;
            }

            Season season = SeasonsHelpers.Get(index);
            if (season == null)
            {
                error = $"Season {index} is unavailable.";
                return false;
            }

            conditions.CurrentSeasonIndex = index;
            conditions.SeasonLerp = 0f;
            conditions.NextSeasonTime = new Vector2(
                EnvironmentConditions.GameTimeF,
                EnvironmentConditions.GameTimeF + Random.Range(season.NextSeason.x, season.NextSeason.y));
            conditions.OnSeasonChange?.Invoke();

            SeasonStateSync.CaptureAndSave();
            return true;
        }
    }
}
