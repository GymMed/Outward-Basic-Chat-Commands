using OutwardBasicChatCommands.Utility.Enums;
using System.Linq;

namespace OutwardBasicChatCommands.Utility.Helpers
{
    public static class SeasonsFormatter
    {
        private const string Header = "Nr. | Season | Months | Status";

        public static string GetName(int index)
        {
            return GetName(SeasonsHelpers.Get(index), index);
        }

        private static string GetName(Season season, int index)
        {
            return season == null || string.IsNullOrWhiteSpace(season.name)
                ? $"Season {index}"
                : season.name;
        }

        public static string FormatRow(int index)
        {
            Season season = SeasonsHelpers.Get(index);
            string months = season == null ? "?" : $"{season.StartMonth}-{season.EndMonth}";
            string status = EnvironmentConditions.Instance?.CurrentSeasonIndex == index ? "current" : "";
            return $"{index} | {GetName(season, index)} | {months} | {status}";
        }

        public static void Print(ChatPanel panel)
        {
            if (panel == null)
            {
                return;
            }

            if (SeasonsHelpers.Count() == 0)
            {
                ChatHelpers.SendChatLog(panel, "No seasons available.", ChatLogStatus.Warning);
                return;
            }

            ChatHelpers.PrintList(panel, false,
                () => Enumerable.Range(0, SeasonsHelpers.Count()).Select(FormatRow),
                $"Total {SeasonsHelpers.Count()} seasons!",
                Header);
        }
    }
}
