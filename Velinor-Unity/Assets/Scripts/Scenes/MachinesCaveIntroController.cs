using UnityEngine;
using System.Collections;
using Velinor.Core;
using Velinor.Management;

namespace Velinor.Scenes
{
    public class MachinesCaveIntroController : MonoBehaviour
    {
        [Header("Mind Log")]
        [SerializeField] private MindLogAsset logToTrigger;
        [SerializeField] private float logTriggerDelay = 2.7f;
        [SerializeField] private bool unlockCodexOnTrigger = true;

        [Header("Visuals")]
        [SerializeField] private DayNightController dayNightController;
        [SerializeField] private GameObject effectsManager;
        [SerializeField] private float transitionDuration = 3.0f;

        private void Start()
        {
            Debug.Log("[Intro] Start called in " + gameObject.scene.name);

            // Initial state
            if (dayNightController != null) dayNightController.timeOfDay = 1f;
            if (effectsManager != null) effectsManager.SetActive(false);

            StartCoroutine(IntroSequence());
        }

        private IEnumerator IntroSequence()
        {
            // Audio (cave door open/close) is now handled by SceneAudioController
            // This controller focuses on Mind Log triggers and visual transitions
            
            // Wait for door sound to finish playing (~2.7s for cave door open + close)
            yield return new WaitForSecondsRealtime(logTriggerDelay);

            // Trigger Mind Log
            yield return StartCoroutine(TriggerMindLog());

            // Visual Transition (1 to 0)
            yield return StartCoroutine(VisualTransition());
        }

        private IEnumerator TriggerMindLog()
        {
            if (logToTrigger != null && logToTrigger.IsValid())
            {
                // Ensure Codex is unlocked so the entry is visible
                if (unlockCodexOnTrigger)
                {
                    MindLogPersistence.UnlockCodex();
                }

                MindLogManager manager = MindLogManager.GetOrCreate();
                manager.AddLog(logToTrigger.ToEntry());
                
                NotificationPanelController notification = FindAnyObjectByType<NotificationPanelController>();
                if (notification != null)
                {
                    notification.ShowNotification("Mind Log updated. Press C to view", 4f);
                }
                Debug.Log($"[Intro] Mind Log triggered: {logToTrigger.logID}");
            }
            else
            {
                Debug.LogWarning("[Intro] Mind Log asset missing or invalid!");
            }
            yield return null;
        }

        private IEnumerator VisualTransition()
        {
            Debug.Log("[Intro] Starting visual transition...");
            
            // Enable effects immediately
            if (effectsManager != null) 
            {
                effectsManager.SetActive(true);
                Debug.Log("[Intro] EffectsManager enabled");
            }

            float elapsed = 0f;
            while (elapsed < transitionDuration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / transitionDuration;
                
                // Shift from 1.0 (Night/Dark) down to 0.0 (Day/Bright)
                if (dayNightController != null)
                {
                    dayNightController.timeOfDay = 1f - t;
                }
                
                yield return null;
            }

            if (dayNightController != null) dayNightController.timeOfDay = 0f;
            Debug.Log("[Intro] Visual transition complete (TimeOfDay: 0)");
        }
    }
}
