using OutwardBasicChatCommands.Utility.Data;
using OutwardBasicChatCommands.Utility.Enums;
using OutwardBasicChatCommands.Utility.Helpers;
using System;
using System.Collections.Generic;

namespace OutwardBasicChatCommands.Events.Publishers
{
    public static class CheatCommandsPublisher
    {
        private const string OnMode = "on";
        private const string OffMode = "off";

        public static void SendAddNoClipCommand()
        {
            Dictionary<string, (string, string)> parameters = new()
            {
                {
                    CommandArgumentNames.Mode,
                    ($"'{OnMode}' forces noclip on, '{OffMode}' forces it off. Leave empty to toggle.", null)
                }
            };

            EventBusPublisherHelpers.PublishCommand(
                "noclip",
                parameters,
                NoClip,
                $"Fly freely through the world using the game's own camera. Without --{CommandArgumentNames.Mode} it toggles; '{OffMode}' teleports the character to the camera position. Requires debug mode.",
                requiresDebugMode: true,
                isCheatCommand: true);
        }

        public static void NoClip(Character character, Dictionary<string, string> arguments)
        {
            if (!ChatHelpers.TryGetChatPanel(character, out ChatPanel panel)) return;

            arguments.TryGetValue(CommandArgumentNames.Mode, out string mode);

            if (string.IsNullOrWhiteSpace(mode))
            {
                if (NoClipSession.IsActive)
                {
                    ReportDisableResult(panel);
                }
                else
                {
                    ReportEnableResult(panel);
                }

                return;
            }

            if (string.Equals(mode, OnMode, StringComparison.OrdinalIgnoreCase))
            {
                ReportEnableResult(panel);
                return;
            }

            if (string.Equals(mode, OffMode, StringComparison.OrdinalIgnoreCase))
            {
                ReportDisableResult(panel);
                return;
            }

            ChatHelpers.SendChatLog(panel,
                $"Unknown mode '{mode}'. Use '{OnMode}', '{OffMode}' or leave --{CommandArgumentNames.Mode} empty to toggle.",
                ChatLogStatus.Error);
        }

        private static void ReportEnableResult(ChatPanel panel)
        {
            if (NoClipSession.Enable(NoClipSettings.Default))
            {
                ChatHelpers.SendChatLog(panel,
                    "Noclip enabled. WASD to move, E/Q for vertical, Shift to boost.",
                    ChatLogStatus.Success);
                return;
            }

            ChatHelpers.SendChatLog(panel, NoClipSession.LastError, ChatLogStatus.Error);
        }

        private static void ReportDisableResult(ChatPanel panel)
        {
            if (NoClipSession.Disable())
            {
                ChatHelpers.SendChatLog(panel,
                    "Noclip disabled. Character restored to the camera position.",
                    ChatLogStatus.Success);
                return;
            }

            ChatHelpers.SendChatLog(panel, NoClipSession.LastError, ChatLogStatus.Error);
        }

#if DEBUG
        // cameraDiag command disabled by request: no longer registrable or callable.
        // Registration (EventBusPublisher.SendCommands) and the in-game handler are commented
        // out so /cameraDiag does not exist and noclip never auto-spawns a CameraTraceListener.
        // If debugging is ever needed again, re-enable SendAddCameraDiagCommand and call it from
        // EventBusPublisher.SendCommands(), then optionally re-enable the NoClipSession auto-start.

        //public static void SendAddCameraDiagCommand()
        //{
        //    Dictionary<string, (string, string)> parameters = new()
        //    {
        //        {
        //            CommandArgumentNames.Duration,
        //            ("How many seconds to trace the camera for (default 10).", "10")
        //        }
        //    };
        //
        //    EventBusPublisherHelpers.PublishCommand(
        //        "cameraDiag",
        //        parameters,
        //        CameraDiag,
        //        "Traces the game camera rig to the log so leftover camera locks can be diagnosed. Requires debug mode.",
        //        requiresDebugMode: true,
        //        isCheatCommand: false);
        //}
        //
        //public static void CameraDiag(Character character, Dictionary<string, string> arguments)
        //{
        //    if (!ChatHelpers.TryGetChatPanel(character, out ChatPanel panel)) return;
        //
        //    CharacterCamera camera = character?.CharacterCamera;
        //
        //    if (camera == null)
        //    {
        //        ChatHelpers.SendChatLog(panel, "Character camera not available!", ChatLogStatus.Error);
        //        return;
        //    }
        //
        //    float duration = 10f;
        //
        //    if (arguments.TryGetValue(CommandArgumentNames.Duration, out string raw)
        //        && ChatHelpers.TryParseBoundedInt(raw, 10, 1, 120, out int seconds))
        //    {
        //        duration = seconds;
        //    }
        //
        //    CameraTraceListener[] listeners = CoroutineRunner.Instance.gameObject.GetComponents<CameraTraceListener>();
        //
        //    foreach (CameraTraceListener listener in listeners)
        //    {
        //        UnityEngine.Object.Destroy(listener);
        //    }
        //
        //    CoroutineRunner.Instance.gameObject.AddComponent<CameraTraceListener>().Configure(character, duration);
        //
        //    ChatHelpers.SendChatLog(panel,
        //        $"Camera trace started for {duration:0} seconds. Watch the log for [camDiag] lines.",
        //        ChatLogStatus.Success);
        //}
#endif
    }
}