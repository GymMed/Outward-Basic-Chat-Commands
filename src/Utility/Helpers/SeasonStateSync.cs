using BepInEx.Bootstrap;
using System;
using System.Reflection;

namespace OutwardBasicChatCommands.Utility.Helpers
{
    public static class SeasonStateSync
    {
        private const string GameSettingsGuid = "gymmed.outward_game_settings";
        private const string ManagerTypeName = "OutwardGameSettings.Managers.SeasonsManager";
        private const BindingFlags PublicInstance = BindingFlags.Instance | BindingFlags.Public;

        public static void CaptureAndSave()
        {
            try
            {
                object manager = GetManager();
                if (manager == null)
                {
                    return;
                }

                Invoke(manager, "LoadCurrentSeasonStateIfNeeded");
                Invoke(manager, "CaptureCurrentSeasonState");
                Invoke(manager, "SaveCurrentSeasonState");
            }
            catch (Exception ex)
            {
                OBCC.LogSL($"SeasonStateSync@CaptureAndSave failed: {ex.Message}");
            }
        }

        private static object GetManager()
        {
            if (!Chainloader.PluginInfos.TryGetValue(GameSettingsGuid, out var plugin) || plugin.Instance == null)
            {
                return null;
            }

            Type type = plugin.Instance.GetType().Assembly.GetType(ManagerTypeName);
            PropertyInfo property = type?.GetProperty("Instance", BindingFlags.Static | BindingFlags.Public);
            return property?.GetValue(null);
        }

        private static void Invoke(object manager, string methodName)
        {
            MethodInfo method = manager.GetType().GetMethod(methodName, PublicInstance);
            method?.Invoke(manager, null);
        }
    }
}
