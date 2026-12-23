using Velinor.Core;
using UnityEngine;
using System.Collections.Generic;

namespace Velinor.Scenes
{
    /// <summary>
    /// SceneAudioController - Flexible, list-based audio configuration per scene
    /// 
    /// Single Authoritative Entry Point:
    /// - OnEnable() calls AudioManager.OnIncomingSceneConfig() when scene loads
    /// - AudioManager evaluates transitions (Continue/Replace/Stop) based on trackId, clip, persist flags
    /// - No competing fade operations from OnDisable or other lifecycle events
    /// 
    /// Features:
    /// - Flexible List<AudioEntry> for music, ambience, and environmental sounds
    /// - Flexible List<OneShotEntry> for scene-specific audio cues
    /// - Stable trackIds for continuity across scenes
    /// - Per-entry volume, pitch, loop, persist, fade duration, and routing controls
    /// - Support for AudioMixer groups (optional)
    /// 
    /// Backward Compatibility:
    /// - CaveDoorSequencer and other event-driven systems unchanged
    /// - Existing SettingsManager.SetMusicVolume() calls preserved
    /// </summary>
    public class SceneAudioController : MonoBehaviour
    {
        [Header("Scene Audio Configuration")]
        [SerializeField] private List<AudioManager.AudioEntry> audioEntries = new();
        [SerializeField] private List<AudioManager.OneShotEntry> oneShotEntries = new();

        [SerializeField] private string sceneName = "";

        // Legacy fields (for backward compatibility with CaveDoorSequencer pattern)
        [Header("Legacy Fallback")]
        [SerializeField] private AudioSource sfxAudioSource;

        private void OnEnable()
        {
            // Single authoritative entry point: notify AudioManager of incoming config
            if (AudioManager.Instance != null)
            {
                if (string.IsNullOrEmpty(sceneName))
                    sceneName = gameObject.scene.name;

                Debug.Log($"🎵 [{sceneName}] SceneAudioController.OnEnable() → Sending config to AudioManager");
                AudioManager.Instance.OnIncomingSceneConfig(audioEntries, oneShotEntries);
            }
            else
            {
                Debug.LogError($"🎵 [{sceneName}] AudioManager.Instance is null!");
            }
        }

        /// <summary>
        /// Play a one-shot SFX using AudioManager's pooled sources
        /// Used by event-driven systems (e.g., CaveDoorSequencer)
        /// </summary>
        public void PlayOneShotSFX(AudioClip clip, float volume = 1f)
        {
            if (clip == null)
            {
                Debug.LogWarning($"🎵 [{sceneName}] Cannot play null audio clip");
                return;
            }

            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.PlayOneShot(clip, volume);
                Debug.Log($"🎵 [{sceneName}] Playing one-shot SFX: {clip.name}");
            }
            else
            {
                // Fallback: use legacy sfxAudioSource if available
                if (sfxAudioSource == null)
                    sfxAudioSource = GetComponent<AudioSource>();

                if (sfxAudioSource != null)
                {
                    sfxAudioSource.PlayOneShot(clip, volume);
                    Debug.Log($"🎵 [{sceneName}] Playing one-shot (fallback): {clip.name}");
                }
                else
                {
                    Debug.LogWarning($"🎵 [{sceneName}] No fallback AudioSource available for one-shot playback");
                }
            }
        }

        /// <summary>
        /// Legacy public methods for backward compatibility
        /// These methods wrap the new system while maintaining old API signatures
        /// </summary>

        public void ChangeSceneMusic(AudioClip newClip, string trackName = "")
        {
            if (newClip == null)
            {
                Debug.LogWarning("Cannot change to null audio clip");
                return;
            }

            // Create a temporary entry and push to AudioManager
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.CrossfadeToTrack(newClip, trackName);
            }
        }

        public void FadeOutMusic(float duration = 1.5f)
        {
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.StopMusic(duration);
            }
        }

        public void StopMusic()
        {
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.StopMusic(0);
            }
        }

        public bool IsBackgroundMusicPlaying()
        {
            return AudioManager.Instance != null && AudioManager.Instance.IsMusicContinuing();
        }
    }
}
