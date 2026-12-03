using OutwardModsCommunicator.EventBus;
using OutwardBasicChatCommands.Utility.Enums;
using System;
using System.Collections.Generic;
using OutwardBasicChatCommands.Events;

namespace OutwardBasicChatCommands.Utility.Helpers
{
    public static class EventBusPublisherHelpers
    {
        public static void PublishCommand(
            string commandName,
            Dictionary<string, (string, string)> parameters,
Action<Character, Dictionary<string, string>> handler,
            string description,
            bool requiresDebugMode = false,
            bool isCheatCommand = false)
        {
            var payload = new EventPayload
            {
                [ChatCommandsManagerParamsHelper.Get(ChatCommandsManagerParams.CommandName).key] = commandName,
                [ChatCommandsManagerParamsHelper.Get(ChatCommandsManagerParams.CommandParameters).key] = parameters,
                [ChatCommandsManagerParamsHelper.Get(ChatCommandsManagerParams.CommandAction).key] = handler,
                [ChatCommandsManagerParamsHelper.Get(ChatCommandsManagerParams.CommandDescription).key] = description,
            };

if (requiresDebugMode)
            {
                payload[ChatCommandsManagerParamsHelper.Get(ChatCommandsManagerParams.CommandRequiresDebugMode).key] = true;
            }

            if (isCheatCommand)
            {
                payload[ChatCommandsManagerParamsHelper.Get(ChatCommandsManagerParams.IsCheatCommand).key] = true;
            }

            EventBus.Publish(
                EventBusPublisher.ChatCommands_Listener,
                EventBusPublisher.Event_AddCommand,
                payload);
        }
    }
}
