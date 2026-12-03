using OutwardBasicChatCommands.Utility.Enums;
using OutwardBasicChatCommands.Utility.Helpers;
using System;

namespace OutwardBasicChatCommands.Utility.Data
{
    public class BulkOperationProgress
    {
        private const int ReportStep = 25;

        private readonly string _label;
        private readonly int _total;
        private int _lastReportedStep;

        public ChatPanel Panel { get; }

        public BulkOperationProgress(ChatPanel panel, string label, int total)
        {
            Panel = panel;
            _label = label;
            _total = Math.Max(total, 1);
        }

        public void Report(int processed)
        {
            if (Panel == null)
            {
                return;
            }

            int step = processed * 100 / _total / ReportStep;

            if (processed < _total && step <= _lastReportedStep)
            {
                return;
            }

            _lastReportedStep = step;
            ChatHelpers.SendChatLog(Panel, $"{_label}: {processed}/{_total}...", ChatLogStatus.Info);
        }
    }
}