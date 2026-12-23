using UnityEngine;
using System.Collections;
using Velinor.Core;
using Velinor.Management;

namespace Velinor.Scenes
{
    public class MachinesCaveIntroController : MonoBehaviour
    {
        [Header("Audio")]
        [SerializeField] private AudioClip openClip;
        [SerializeField] private AudioClip closeClip;
        [SerializeField] private float closeDelay = 1.2f;
        [SerializeField] private float audioVolume = 1.0f;

        [Header("Mind Log")]
        [SerializeField] private MindLogAsset logToTrigger;
        [SerializeField] private float logTriggerDelay = 0.5f;
        [SerializeField] private bool unlockCodexOnTrigger = true;

        [Header("Visuals")]
        [SerializeField] private DayNightController dayNightController;
        [SerializeField] private GameObject effectsManager;
        [SerializeField] private float transitionDuration = 3.0f;

        private AudioSource audioSource;

        private void Start()
        {
            Debug.Log("[Intro] Start called in " + gameObject.scene.name);

            // Initial state
            if (dayNightController != null) dayNightController.timeOfDay = 1f;
            if (effectsManager != null) effectsManager.SetActive(false);

            // Ensure we have a clean AudioSource
            audioSource = GetComponent<AudioSource>();
            if (audioSource == null) audioSource = gameObject.AddComponent<AudioSource>();
            
            audioSource.playOnAwake = false;
            audioSource.spatialBlend = 0f; // 2D
            audioSource.volume = audioVolume;
            audioSource.mute = false;

            StartCoroutine(IntroSequence());
        }

        private IEnumerator IntroSequence()
        {
            // 1. Play Open Sound
            if (openClip != null)
            {
                audioSource.PlayOneShot(openClip);
                Debug.Log($"[Intro] Playing Open sound: {openClip.name}");
            }
            else
            {
                Debug.LogWarning("[Intro] Open clip is missing!");
            }

            // 2. Delay before closing sound and transition
            yield return new WaitForSecondsRealtime(closeDelay);

            // 3. Play Close Sound
            if (closeClip != null)
            {
                audioSource.PlayOneShot(closeClip);
                Debug.Log($"[Intro] Playing Close sound: {closeClip.name}");
            }
            else
            {
                Debug.LogWarning("[Intro] Close clip is missing!");
            }

            // 4. Trigger Mind Log (slightly after close)
            StartCoroutine(TriggerMindLog());

            // 5. Visual Transition (1 to 0)
            yield return StartCoroutine(VisualTransition());
        }

        private IEnumerator TriggerMindLog()
        {
            yield return new WaitForSecondsRealtime(logTriggerDelay);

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
