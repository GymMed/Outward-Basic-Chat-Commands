#if DEBUG
using HarmonyLib;
using OutwardBasicChatCommands.Tests;
using System;

namespace OutwardBasicChatCommands.Patches
{
    [HarmonyPatch(typeof(CharacterManager), nameof(CharacterManager.OnAllPlayersDoneLoading))]
    public static class Patch_CharacterManager_OnAllPlayersLoadingDone_TestRunner
    {
        private static bool _hasPatched = false;

        static void Postfix()
        {
            if (_hasPatched) return;
            _hasPatched = true;

            try
            {
                Tests.TestRunner.RunAll();
            }
            catch (Exception ex)
            {
                OBCC.LogMessage($"[Tests] Error running tests: {ex.Message}");
            }
        }
    }
}
#endif
