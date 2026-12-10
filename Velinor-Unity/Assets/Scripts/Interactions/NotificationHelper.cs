using UnityEngine;

namespace Velinor.Interactions
{
    /// <summary>
    /// Helper to show notifications during coat rack assembly.
    /// Works with the existing NotificationPanelController.
    /// </summary>
    public static class NotificationHelper
    {
        /// <summary>
        /// Shows a notification that fades after duration.
        /// </summary>
        public static void ShowNotification(string message, float duration = 3f)
        {
            var controller = Object.FindAnyObjectByType<NotificationPanelController>();
            if (controller != null)
            {
                controller.ShowNotification(message, duration);
            }
            else
            {
                Debug.LogWarning("[CoatRack] NotificationPanelController not found in scene");
            }
        }

        /// <summary>
        /// Shows an assembly-related notification.
        /// </summary>
        public static void ShowAssemblyStatus(string message, float duration = 3f)
        {
            ShowNotification($"[Coat Rack] {message}", duration);
        }

        /// <summary>
        /// Shows a placement-related prompt (longer duration).
        /// </summary>
        public static void ShowPlacementPrompt(string message)
        {
            ShowNotification(message, 5f);
        }

        /// <summary>
        /// Shows an interaction prompt like "Press E to...".
        /// </summary>
        public static void ShowInteractionPrompt(string message)
        {
            ShowNotification(message, 10f); // Longer for interaction prompts
        }
    }
}

