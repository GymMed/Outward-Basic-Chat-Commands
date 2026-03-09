using System.Collections.Generic;

namespace OutwardBasicChatCommands.Utility.Helpers
{
    public static class ChatMaxMessagesTracker
    {
        private static int _trackedDefaultMax = 30;
        private static bool _hasTrackedValue = false;

        public static int GetTrackedDefaultMax()
        {
            return _trackedDefaultMax;
        }

        public static void TrackCurrentValue(ChatPanel panel)
        {
            if (panel == null)
                return;

            if (!_hasTrackedValue || panel.MaxMessageCount != int.MaxValue)
            {
                _trackedDefaultMax = panel.MaxMessageCount;
                _hasTrackedValue = true;
            }
        }

        public static void Reset()
        {
            _trackedDefaultMax = 30;
            _hasTrackedValue = false;
        }
    }
}
