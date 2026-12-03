using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace OutwardBasicChatCommands.Utility.Helpers
{
    public static class BatchProcessor
    {
        public const int DefaultItemsPerFrame = 4;

        public static IEnumerator ForEachPerFrame<T>(
            IList<T> items,
            Action<T> action,
            int itemsPerFrame = DefaultItemsPerFrame,
            Action<int, int> onProgress = null,
            Func<bool> shouldContinue = null)
        {
            if (items == null || action == null)
            {
                yield break;
            }

            int batchSize = Math.Max(itemsPerFrame, 1);
            int total = items.Count;
            int processed = 0;

            while (processed < total)
            {
                if (shouldContinue != null && !shouldContinue())
                {
                    yield break;
                }

                int batchEnd = Mathf.Min(processed + batchSize, total);

                while (processed < batchEnd)
                {
                    action(items[processed]);
                    processed++;
                    onProgress?.Invoke(processed, total);
                }

                yield return null;
            }
        }
    }
}