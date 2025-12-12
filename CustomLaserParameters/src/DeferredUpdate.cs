using System.Collections;
using System.Collections.Generic;
using System;
using UnityEngine;

namespace owd.CustomLaserParameters.Events
{
    internal static class DeferredUpdateManager
    {
        private static readonly Queue<Action> queuedActions = new Queue<Action>();
        private static readonly object queueLock = new object();
        private static bool updateScheduled = false;

        // Limit how many actions to process each frame
        private const int ActionsPerFrame = 5;

        public static void Enqueue(Action action)
        {
            if (action == null)
                return;

            lock (queueLock)
            {
                queuedActions.Enqueue(action);
            }

            ScheduleDeferredUpdate();
        }

        private static void ScheduleDeferredUpdate()
        {
            if (updateScheduled)
                return;

            updateScheduled = true;

            try
            {
                CustomLaserParameters.Instance.StartCoroutine(DeferredUpdate());
            }
            catch (Exception ex)
            {
                PluginLogger.LogError($"[ScheduleDeferredUpdate] StartCoroutine threw: {ex}");
                updateScheduled = false;
            }
        }

        private static IEnumerator DeferredUpdate()
        {
            // Initial delay to ensure deferred behavior
            yield return new WaitForFixedUpdate();
            yield return null;

            while (true)
            {
                int executed = 0;

                // Execute a limited number of actions per frame
                while (executed < ActionsPerFrame)
                {
                    Action action = null;

                    lock (queueLock)
                    {
                        if (queuedActions.Count > 0)
                            action = queuedActions.Dequeue();
                        else
                            break;
                    }

                    if (action != null)
                    {
                        try
                        {
                            action.Invoke();
                        }
                        catch (Exception ex)
                        {
                            PluginLogger.LogError($"[DeferredUpdate] Action threw: {ex}");
                        }

                        executed++;
                    }
                }

                bool hasMore;
                lock (queueLock)
                {
                    hasMore = queuedActions.Count > 0;
                }

                // If no more actions, stop coroutine
                if (!hasMore)
                    break;

                // Wait a frame before continuing — note: outside try/catch ✅
                yield return null;
            }

            // Mark as done and possibly reschedule if new actions were added
            updateScheduled = false;

            lock (queueLock)
            {
                if (queuedActions.Count > 0)
                    ScheduleDeferredUpdate();
            }
        }
    }
}
