using UnityEngine;
using UnityEngine.Audio;
using System.Collections.Generic;
using System.Collections;

namespace Velinor.Core
{
    /// <summary>
    /// AudioManager - Persistent singleton managing multi-track audio playback
    /// 
    /// Responsibilities:
    /// - Manages multiple concurrent audio tracks (music, ambient layers, one-shots)
    /// - Handles scene transitions with Continue/Replace/Stop policies
    /// - Integrates with SettingsManager for persistent volume control
    /// - Provides pooled AudioSources for efficient playback
    /// - Operates gracefully without an AudioMixer (backward-compatible)
    /// 
    /// Single Authoritative Entry Point:
    /// - OnIncomingSceneConfig() called by SceneAudioController.OnEnable() ONLY
    /// - Evaluates transitions based on trackId, clip, and persist flags
    /// - Applies fades immediately (preserves sources during crossfades)
    /// </summary>
    public class AudioManager : MonoBehaviour
    {
        private static AudioManager instance;

        // EXISTING FIELDS (Preserved for backward compatibility)
        [SerializeField] private AudioSource musicSource;
        [SerializeField] private AudioClip currentTrack;
        [SerializeField] private float musicVolume = 0.7f;
        [SerializeField] private bool autoLoopMusic = true;
        [SerializeField] private float crossfadeDuration = 2f;
        [SerializeField] private bool persistAcrossScenes = true;

        // Track references
        [Header("Available Tracks")]
        [SerializeField] private AudioClip glassHorizonClip;
        [SerializeField] private AudioClip strangeSerenitySfxClip;
        [SerializeField] private AudioClip intoTheCodexClip;
        [SerializeField] private AudioClip travelingAlongClip;
        [SerializeField] private AudioClip sorrowWalksClip;
        [SerializeField] private AudioClip simpleClip;
        [SerializeField] private AudioClip ambienceClip;
        [SerializeField] private AudioClip velinorFadesSfxClip;

        // NEW: Audio Mixer (optional, can be null)
        [Header("Audio Mixer (Optional)")]
        [SerializeField] private AudioMixer audioMixer;  // Phase 2: Will integrate with mixer routing

        // NEW: Multi-track system
        [System.Serializable]
        public class AudioTrack
        {
            public string trackId;              // Stable ID for continuity (serialized from config)
            public string displayName;          // User-friendly display name
            public AudioClip audioClip;
            public float authoredVolume = 1f;   // Per-entry volume (independent of mixer)
            public float pitch = 1f;
            public bool loop;
            public bool persist;
            public float fadeInDuration = 0f;
            public float fadeOutDuration = 2f;
            public int priority = 128;
            public float stereoPan = 0f;
            public float spatialBlend = 0f;
            public AudioMixerGroup mixerGroup; // Optional, routed to category group if null
            public AudioCategory category = AudioCategory.Music;

            // Runtime state
            [System.NonSerialized] public AudioSource source;
            [System.NonSerialized] public float fadeMultiplier = 1f;
            [System.NonSerialized] public bool isActive = false;
            [System.NonSerialized] public bool isFading = false;
        }

        public enum AudioCategory { Music, Ambience, SFX }

        private List<AudioTrack> internalAudioTracks = new();  // UNIFIED: Single track list for all playback paths
        private List<AudioSource> allAudioSources = new();
        private List<AudioSource> inactiveAudioSources = new();
        private Dictionary<string, Coroutine> trackFadeCoroutines = new();  // Per-track fade tracking (no StopAllCoroutines)
        private Dictionary<string, AudioEntry> currentAudioEntriesByTrackId = new();  // O(1) volume lookup by trackId

        private void OnEnable()
        {
            // Singleton pattern: ensure only one AudioManager exists
            if (instance == null)
            {
                instance = this;
                if (persistAcrossScenes)
                {
                    DontDestroyOnLoad(gameObject);
                    Debug.Log("🎵 AudioManager: Set to persist across scenes (DontDestroyOnLoad)");
                }
            }
            else if (instance != this)
            {
                Debug.LogWarning("🎵 AudioManager: Another instance exists. Destroying this one.");
                Destroy(this);
                return;
            }

            InitializeAudioSource();
            LoadAudioClips();
        }

        private void Update()
        {
            // Continuously update volume for all active tracks
            // Uses O(1) dictionary lookup instead of List.Find() to avoid performance issues
            foreach (var track in internalAudioTracks)
            {
                if (track.source != null && track.isActive)
                {
                    // O(1) lookup: get current volume from dictionary
                    float currentVolume = track.authoredVolume;  // Default to cached value
                    if (currentAudioEntriesByTrackId.TryGetValue(track.trackId, out var entry))
                    {
                        currentVolume = entry.volume;  // Use live value if entry exists
                    }
                    
                    // Centralized volume formula: apply all three factors
                    track.source.volume = currentVolume * track.fadeMultiplier * musicVolume;
                }
            }
        }

        private void InitializeAudioSource()
        {
            if (musicSource == null)
            {
                try
                {
                    musicSource = gameObject.AddComponent<AudioSource>();
                    Debug.Log("🎵 AudioManager: Created new AudioSource");
                }
                catch (System.Exception ex)
                {
                    Debug.LogWarning($"AudioManager: Failed to create AudioSource - {ex.Message}. Retrying...");
                    musicSource = gameObject.AddComponent<AudioSource>();
                }
            }

            if (musicSource != null)
            {
                musicSource.loop = autoLoopMusic;
                musicSource.volume = musicVolume;
                musicSource.playOnAwake = false;
                
                Debug.Log($"🎵 AudioSource configured:");
                Debug.Log($"  - Volume: {musicSource.volume}");
                Debug.Log($"  - Muted: {musicSource.mute}");
                Debug.Log($"  - Loop: {musicSource.loop}");
                Debug.Log($"  - Enabled: {musicSource.enabled}");
                Debug.Log($"  - PlayOnAwake: {musicSource.playOnAwake}");
                Debug.Log($"  - OutputAudioMixerGroup: {musicSource.outputAudioMixerGroup}");
            }
            else
            {
                Debug.LogError("❌ AudioManager: Failed to create or find AudioSource!");
            }

            // Add musicSource to tracking list (if not already tracked)
            if (!allAudioSources.Contains(musicSource))
            {
                allAudioSources.Add(musicSource);
            }
        }

        private void LoadAudioClips()
        {
            // Only perform Resources.Load if the references are actually missing
            if (glassHorizonClip == null) glassHorizonClip = Resources.Load<AudioClip>("Music/Glass-Horizon");
            if (strangeSerenitySfxClip == null) strangeSerenitySfxClip = Resources.Load<AudioClip>("Music/A-strange-serenity-_fade_");
            if (intoTheCodexClip == null) intoTheCodexClip = Resources.Load<AudioClip>("Music/Into-the-codex");
            if (travelingAlongClip == null) travelingAlongClip = Resources.Load<AudioClip>("Music/Traveling-along");
            if (sorrowWalksClip == null) sorrowWalksClip = Resources.Load<AudioClip>("Music/Sorrow-walks");
            if (simpleClip == null) simpleClip = Resources.Load<AudioClip>("Music/Simple");
            if (ambienceClip == null) ambienceClip = Resources.Load<AudioClip>("Music/Some-ambience-");
            if (velinorFadesSfxClip == null) velinorFadesSfxClip = Resources.Load<AudioClip>("Music/Velinor-fades-_effect_");

            Debug.Log("🎵 AudioManager: Audio references validated.");
        }

        /// <summary>
/// Play Glass Horizon as market soundscape
        /// </summary>
        public void PlayMarketSoundscape()
        {
            PlayMusicTrack(glassHorizonClip, "Glass Horizon - Market Soundscape");
        }

        /// <summary>
        /// Play any track with name (legacy path - routes through unified engine)
        /// </summary>
        public void PlayMusicTrack(AudioClip clip, string trackName = "")
        {
            if (clip == null)
            {
                Debug.LogWarning($"AudioManager: Clip '{trackName}' is null. Cannot play.");
                Debug.LogWarning("  Make sure audio files are in Assets/Resources/Music/");
                Debug.LogWarning("  File must end in .ogg or .mp3, Resource path does NOT include extension");
                return;
            }

            // Create AudioEntry for unified engine
            var entry = new AudioEntry
            {
                trackId = "legacy_music",
                displayName = trackName,
                audioClip = clip,
                volume = musicVolume,
                pitch = 1f,
                loop = autoLoopMusic,
                persist = false,
                fadeInDuration = 0f,
                fadeOutDuration = 0f,
                category = AudioCategory.Music,
                mixerGroup = null
            };

            // Route through unified engine
            EvaluateAndApplyEntry(entry);

            // Keep legacy musicSource updated for backward compat
            if (musicSource != null)
            {
                musicSource.clip = clip;
                currentTrack = clip;
            }

            string label = string.IsNullOrEmpty(trackName) ? clip.name : trackName;
            Debug.Log($"🎵 Now playing: {label}");
        }

        /// <summary>
        /// Crossfade between two tracks (e.g., market music → dialogue music)
        /// Uses explicit internal track role to handle base vs override without clip inference
        /// </summary>
        public void CrossfadeToTrack(AudioClip newClip, string trackName = "")
        {
            if (newClip == null) return;

            // Determine if this is an override or base track based on existing state
            // If "legacy_music" is currently playing, this is an OVERRIDE (dialogue)
            var existingTrack = internalAudioTracks.Find(t => t.trackId == "legacy_music");
            bool isDialogueOverride = (existingTrack != null && existingTrack.isActive);

            // Create entry for new clip
            var newEntry = new AudioEntry
            {
                trackId = isDialogueOverride ? "legacy_override" : "legacy_music",
                displayName = trackName,
                audioClip = newClip,
                volume = musicVolume,
                pitch = 1f,
                loop = autoLoopMusic,
                persist = false,
                fadeInDuration = crossfadeDuration,
                fadeOutDuration = crossfadeDuration,
                category = AudioCategory.Music,
                mixerGroup = null
            };

            // For dialogue override: fade out base, preserve it silently
            if (isDialogueOverride && existingTrack != null)
            {
                CancelTrackFade(existingTrack.trackId);  // Cancel any existing fade for this track
                StartCoroutine(FadeOutTrackSilently(existingTrack, crossfadeDuration));
            }

            // Apply crossfade to new clip
            EvaluateAndApplyEntry(newEntry);

            if (!string.IsNullOrEmpty(trackName))
                Debug.Log($"🎵 Crossfading to: {trackName}");
        }

        /// <summary>
        /// Stop music with optional fade
        /// </summary>
        public void StopMusic(float fadeOutDuration = 0)
        {
            if (fadeOutDuration > 0)
            {
                StartCoroutine(FadeOutAndStop(fadeOutDuration));
            }
            else
            {
                musicSource.Stop();
            }
        }

        private System.Collections.IEnumerator FadeOutAndStop(float duration)
        {
            float elapsed = 0f;
            float startVolume = musicSource.volume;

            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                musicSource.volume = Mathf.Lerp(startVolume, 0, elapsed / duration);
                yield return null;
            }

            musicSource.Stop();
            musicSource.volume = musicVolume;
        }

        /// <summary>
        /// Set user music volume. Applied to all Music category tracks via centralized formula:
        /// effectiveVolume = authoredVolume × fadeMultiplier × userMusicVolume
        /// </summary>
        public void SetMusicVolume(float volume)
        {
            musicVolume = Mathf.Clamp01(volume);
            
            // Apply to legacy musicSource (if used by existing code)
            if (musicSource != null)
            {
                musicSource.volume = musicVolume;
            }

            // Apply to ALL Music category tracks using centralized calculation
            foreach (var track in internalAudioTracks)
            {
                if (track.category == AudioCategory.Music && track.source != null)
                {
                    // Centralized: authoredVolume × fadeMultiplier × userMusicVolume
                    // Never use *= (prevents double application)
                    track.source.volume = track.authoredVolume * track.fadeMultiplier * musicVolume;
                }
            }
        }

        public float GetMusicVolume() => musicVolume;
        public bool IsPlaying() => musicSource.isPlaying;
        public AudioClip GetCurrentTrack() => currentTrack;

        /// <summary>
        /// Get the singleton instance (for cross-scene access)
        /// Returns null if not yet created; bootstrap ensures creation before first use
        /// </summary>
        public static AudioManager Instance
        {
            get
            {
                if (instance == null)
                {
                    Debug.LogWarning("🎵 AudioManager: Instance accessed before initialization. Bootstrap should create it.");
                }
                return instance;
            }
        }

        /// <summary>
        /// Check if audio is still playing from previous scene
        /// </summary>
        public bool IsMusicContinuing() => IsPlaying() && currentTrack != null;

        /// <summary>
        /// Resume music if paused (useful for scene transitions)
        /// </summary>
        public void ResumeMusic()
        {
            if (musicSource != null && !musicSource.isPlaying && currentTrack != null)
            {
                musicSource.Play();
                Debug.Log($"🎵 Resumed: {currentTrack.name}");
            }
        }

        // ========== UNIFIED PLAYBACK ENGINE ==========

        /// <summary>
        /// AUTHORITATIVE ENTRY POINT: Called by SceneAudioController.OnEnable() ONLY
        /// Evaluates transition policies (Continue/Replace/Stop) using unified engine
        /// </summary>
        public void OnIncomingSceneConfig(List<AudioEntry> newEntries, List<OneShotEntry> oneShotEntries)
        {
            Debug.Log($"🎵 AudioManager: Processing incoming scene config with {newEntries.Count} entries");

            // Build O(1) lookup dictionary for real-time volume access
            currentAudioEntriesByTrackId.Clear();
            foreach (var entry in newEntries)
            {
                currentAudioEntriesByTrackId[entry.trackId] = entry;
            }

            // Validate incoming config
            ValidateTrackIds(newEntries);

            // Evaluate transitions for each currently active track
            var transitions = EvaluateTransitions(newEntries);

            // Apply transitions (fades preserve sources during crossfades)
            foreach (var transition in transitions)
            {
                ApplyTransition(transition);
            }

            // Trigger one-shots
            foreach (var oneShotEntry in oneShotEntries)
            {
                if (oneShotEntry.triggerOnStart && oneShotEntry.audioClip != null)
                {
                    PlayOneShot(oneShotEntry.audioClip, oneShotEntry.volume, oneShotEntry.mixerGroup);
                }
            }
        }

        /// <summary>
        /// Helper: Apply single AudioEntry through unified engine
        /// Used by legacy PlayMusicTrack() and CrossfadeToTrack() paths
        /// </summary>
        private void EvaluateAndApplyEntry(AudioEntry entry)
        {
            if (entry.audioClip == null) return;

            // Check if track exists
            var existingTrack = internalAudioTracks.Find(t => t.trackId == entry.trackId);

            if (existingTrack != null && existingTrack.audioClip == entry.audioClip && existingTrack.persist)
            {
                // Same track, same clip: CONTINUE
                return;
            }
            else if (existingTrack != null)
            {
                // Different clip or persist=false: REPLACE
                CancelTrackFade(entry.trackId);
                StartCoroutine(CrossfadeTrackUnified(existingTrack, entry));
            }
            else
            {
                // New track: FADE IN
                StartCoroutine(FadeInTrackUnified(entry));
            }
        }

        /// <summary>
        /// Fade out base track silently during dialogue override
        /// Base source is preserved, not recycled
        /// </summary>
        private IEnumerator FadeOutTrackSilently(AudioTrack track, float fadeDuration)
        {
            CancelTrackFade(track.trackId);  // Cancel any existing fade
            trackFadeCoroutines[track.trackId] = StartCoroutine(FadeOutTrackSilently_Internal(track, fadeDuration));
            yield return null;
        }

        private IEnumerator FadeOutTrackSilently_Internal(AudioTrack track, float fadeDuration)
        {
            float elapsed = 0f;
            float startVolume = track.authoredVolume;

            while (elapsed < fadeDuration)
            {
                elapsed += Time.deltaTime;
                float progress = elapsed / fadeDuration;
                track.fadeMultiplier = Mathf.Lerp(1f, 0f, progress);
                // Apply centralized volume calculation
                track.source.volume = track.authoredVolume * track.fadeMultiplier * musicVolume;
                yield return null;
            }

            track.source.volume = 0f;  // Ensure silent
            track.isFading = false;
            trackFadeCoroutines.Remove(track.trackId);
        }

        /// <summary>
        /// Serializable audio entry compatible with SceneAudioController
        /// </summary>
        [System.Serializable]
        public class AudioEntry
        {
            [Header("Identity")]
            public string trackId;
            public string displayName;

            [Header("Audio")]
            public AudioClip audioClip;
            [Range(0f, 1f)] public float volume = 1f;
            [Range(-3f, 3f)] public float pitch = 1f;
            public bool loop;
            [Range(0, 256)] public int priority = 128;
            [Range(-1f, 1f)] public float stereoPan = 0f;
            [Range(0f, 1f)] public float spatialBlend = 0f;

            [Header("Routing")]
            public AudioCategory category = AudioCategory.Music;
            public AudioMixerGroup mixerGroup;

            [Header("Persistence")]
            public bool persist;
            [Range(0f, 10f)] public float fadeInDuration = 0f;
            [Range(0f, 10f)] public float fadeOutDuration = 2f;
        }

        [System.Serializable]
        public class OneShotEntry
        {
            public string displayName;
            public AudioClip audioClip;
            [Range(0f, 1f)] public float volume = 1f;
            [Range(0, 256)] public int priority = 128;
            public bool triggerOnStart;
            public AudioMixerGroup mixerGroup;
        }

        /// <summary>
        /// Validates that trackIds within a scene don't have duplicates
        /// Warns if duplicate trackIds detected
        /// </summary>
        private void ValidateTrackIds(List<AudioEntry> entries)
        {
            var seenIds = new HashSet<string>();
            foreach (var entry in entries)
            {
                if (string.IsNullOrEmpty(entry.trackId))
                {
                    Debug.LogWarning($"🎵 AudioManager: Empty trackId detected in scene config (displayName: {entry.displayName})");
                    continue;
                }

                if (seenIds.Contains(entry.trackId))
                {
                    Debug.LogWarning($"🎵 AudioManager: Duplicate trackId '{entry.trackId}' in scene config");
                }
                seenIds.Add(entry.trackId);
            }
        }

        /// <summary>
        /// Evaluates which tracks should Continue, Replace, or Stop
        /// Returns list of transition actions using unified track list
        /// </summary>
        private List<TransitionAction> EvaluateTransitions(List<AudioEntry> newEntries)
        {
            var transitions = new List<TransitionAction>();

            // Map new entries by trackId for quick lookup
            var newTrackMap = new Dictionary<string, AudioEntry>();
            foreach (var entry in newEntries)
            {
                if (!string.IsNullOrEmpty(entry.trackId))
                {
                    newTrackMap[entry.trackId] = entry;
                }
            }

            // Evaluate each currently active track in unified list
            foreach (var oldTrack in internalAudioTracks)
            {
                if (newTrackMap.TryGetValue(oldTrack.trackId, out var newEntry))
                {
                    // Track ID exists in new config
                    if (oldTrack.audioClip == newEntry.audioClip && oldTrack.persist)
                    {
                        // Same clip + persist: CONTINUE
                        transitions.Add(new TransitionAction { trackId = oldTrack.trackId, action = TransitionPolicy.Continue });
                    }
                    else if (oldTrack.audioClip != newEntry.audioClip || !oldTrack.persist)
                    {
                        // Different clip OR persist=false: REPLACE (crossfade)
                        transitions.Add(new TransitionAction { trackId = oldTrack.trackId, action = TransitionPolicy.Replace, newEntry = newEntry });
                    }
                }
                else
                {
                    // Track not in new config: STOP
                    transitions.Add(new TransitionAction { trackId = oldTrack.trackId, action = TransitionPolicy.Stop });
                }
            }

            // Add NEW tracks from incoming config
            foreach (var newEntry in newEntries)
            {
                bool trackExists = internalAudioTracks.Exists(t => t.trackId == newEntry.trackId);
                if (!trackExists && !string.IsNullOrEmpty(newEntry.trackId) && newEntry.audioClip != null)
                {
                    transitions.Add(new TransitionAction { trackId = newEntry.trackId, action = TransitionPolicy.New, newEntry = newEntry });
                }
            }

            return transitions;
        }

        private enum TransitionPolicy { Continue, Replace, Stop, New }

        private class TransitionAction
        {
            public string trackId;
            public TransitionPolicy action;
            public AudioEntry newEntry;
        }

        /// <summary>
        /// Applies a single transition action (Continue/Replace/Stop/New)
        /// Uses unified engine and per-track fade tracking (no StopAllCoroutines)
        /// </summary>
        private void ApplyTransition(TransitionAction transition)
        {
            switch (transition.action)
            {
                case TransitionPolicy.Continue:
                    Debug.Log($"🎵 AudioManager: Continuing track '{transition.trackId}'");
                    break;

                case TransitionPolicy.Replace:
                    var oldTrack = internalAudioTracks.Find(t => t.trackId == transition.trackId);
                    if (oldTrack != null && transition.newEntry != null)
                    {
                        Debug.Log($"🎵 AudioManager: Replacing track '{transition.trackId}' (crossfade)");
                        CancelTrackFade(transition.trackId);  // Cancel any existing fade for this track
                        StartCoroutine(CrossfadeTrackUnified(oldTrack, transition.newEntry));
                    }
                    break;

                case TransitionPolicy.Stop:
                    var stopTrack = internalAudioTracks.Find(t => t.trackId == transition.trackId);
                    if (stopTrack != null)
                    {
                        Debug.Log($"🎵 AudioManager: Stopping track '{transition.trackId}'");
                        CancelTrackFade(transition.trackId);  // Cancel any existing fade
                        StartCoroutine(FadeOutTrackUnified(stopTrack));
                    }
                    break;

                case TransitionPolicy.New:
                    if (transition.newEntry != null)
                    {
                        Debug.Log($"🎵 AudioManager: Starting new track '{transition.trackId}'");
                        StartCoroutine(FadeInTrackUnified(transition.newEntry));
                    }
                    break;
            }
        }

        /// <summary>
        /// Cancel any in-progress fade coroutine for a specific track
        /// </summary>
        private void CancelTrackFade(string trackId)
        {
            if (trackFadeCoroutines.TryGetValue(trackId, out var coroutine))
            {
                if (coroutine != null)
                {
                    StopCoroutine(coroutine);
                }
                trackFadeCoroutines.Remove(trackId);
            }
        }

        /// <summary>
        /// Crossfade from old track to new track (both concurrent fades)
        /// Preserves both sources until fades complete
        /// Uses centralized volume calculation
        /// </summary>
        private IEnumerator CrossfadeTrackUnified(AudioTrack oldTrack, AudioEntry newEntry)
        {
            // Create new track from entry
            var newTrack = new AudioTrack
            {
                trackId = newEntry.trackId,
                displayName = newEntry.displayName,
                audioClip = newEntry.audioClip,
                authoredVolume = newEntry.volume,
                pitch = newEntry.pitch,
                loop = newEntry.loop,
                persist = newEntry.persist,
                fadeInDuration = newEntry.fadeInDuration,
                fadeOutDuration = newEntry.fadeOutDuration,
                priority = newEntry.priority,
                stereoPan = newEntry.stereoPan,
                spatialBlend = newEntry.spatialBlend,
                mixerGroup = newEntry.mixerGroup,
                category = newEntry.category,
                isActive = true,
                fadeMultiplier = 0f
            };

            // Allocate or reuse source for new track
            newTrack.source = GetOrCreateAudioSource();
            newTrack.source.clip = newTrack.audioClip;
            newTrack.source.loop = newTrack.loop;
            newTrack.source.pitch = newTrack.pitch;
            newTrack.source.priority = newTrack.priority;
            newTrack.source.panStereo = newTrack.stereoPan;
            newTrack.source.spatialBlend = newTrack.spatialBlend;
            newTrack.source.outputAudioMixerGroup = newTrack.mixerGroup;
            newTrack.source.volume = 0f;  // Start silent
            newTrack.source.Play();

            internalAudioTracks.Add(newTrack);

            // Concurrent fades
            float fadeOutDuration = oldTrack.fadeOutDuration > 0 ? oldTrack.fadeOutDuration : crossfadeDuration;
            float fadeInDuration = newTrack.fadeInDuration > 0 ? newTrack.fadeInDuration : crossfadeDuration;
            float maxDuration = Mathf.Max(fadeOutDuration, fadeInDuration);

            trackFadeCoroutines[oldTrack.trackId] = StartCoroutine(CrossfadeTrackUnified_Fade(oldTrack, newTrack, fadeOutDuration, fadeInDuration, maxDuration));
            yield return null;
        }

        private IEnumerator CrossfadeTrackUnified_Fade(AudioTrack oldTrack, AudioTrack newTrack, float fadeOutDuration, float fadeInDuration, float maxDuration)
        {
            float elapsed = 0f;

            while (elapsed < maxDuration)
            {
                elapsed += Time.deltaTime;

                // Fade out old track: source.volume = authoredVolume × fadeMultiplier × userVolume
                if (fadeOutDuration > 0 && elapsed <= fadeOutDuration)
                {
                    float oldProgress = elapsed / fadeOutDuration;
                    oldTrack.fadeMultiplier = Mathf.Lerp(1f, 0f, oldProgress);
                    oldTrack.source.volume = oldTrack.authoredVolume * oldTrack.fadeMultiplier * musicVolume;
                }
                else if (elapsed > fadeOutDuration)
                {
                    oldTrack.source.volume = 0f;
                }

                // Fade in new track: source.volume = authoredVolume × fadeMultiplier × userVolume
                if (fadeInDuration > 0 && elapsed <= fadeInDuration)
                {
                    float newProgress = elapsed / fadeInDuration;
                    newTrack.fadeMultiplier = Mathf.Lerp(0f, 1f, newProgress);
                    newTrack.source.volume = newTrack.authoredVolume * newTrack.fadeMultiplier * musicVolume;
                }
                else if (elapsed > fadeInDuration)
                {
                    newTrack.source.volume = newTrack.authoredVolume * musicVolume;
                }

                yield return null;
            }

            // Cleanup old track
            oldTrack.isActive = false;
            oldTrack.source.Stop();
            oldTrack.fadeMultiplier = 0f;
            internalAudioTracks.Remove(oldTrack);
            if (!inactiveAudioSources.Contains(oldTrack.source))
            {
                inactiveAudioSources.Add(oldTrack.source);
            }

            newTrack.fadeMultiplier = 1f;
            newTrack.source.volume = newTrack.authoredVolume * musicVolume;
            newTrack.isFading = false;
            trackFadeCoroutines.Remove(newTrack.trackId);
        }

        /// <summary>
        /// Fade out and stop a track
        /// Removes from unified list and recycles source
        /// </summary>
        private IEnumerator FadeOutTrackUnified(AudioTrack track)
        {
            float fadeOutDuration = track.fadeOutDuration > 0 ? track.fadeOutDuration : crossfadeDuration;

            trackFadeCoroutines[track.trackId] = StartCoroutine(FadeOutTrackUnified_Internal(track, fadeOutDuration));
            yield return null;
        }

        private IEnumerator FadeOutTrackUnified_Internal(AudioTrack track, float fadeOutDuration)
        {
            float elapsed = 0f;

            while (elapsed < fadeOutDuration)
            {
                elapsed += Time.deltaTime;
                float progress = elapsed / fadeOutDuration;
                track.fadeMultiplier = Mathf.Lerp(1f, 0f, progress);
                // Centralized calculation
                track.source.volume = track.authoredVolume * track.fadeMultiplier * musicVolume;
                yield return null;
            }

            track.isActive = false;
            track.source.Stop();
            track.fadeMultiplier = 0f;
            internalAudioTracks.Remove(track);
            if (!inactiveAudioSources.Contains(track.source))
            {
                inactiveAudioSources.Add(track.source);
            }
            trackFadeCoroutines.Remove(track.trackId);
        }

        /// <summary>
        /// Fade in a new track
        /// Uses unified list and centralized volume calculation
        /// </summary>
        private IEnumerator FadeInTrackUnified(AudioEntry entry)
        {
            var track = new AudioTrack
            {
                trackId = entry.trackId,
                displayName = entry.displayName,
                audioClip = entry.audioClip,
                authoredVolume = entry.volume,
                pitch = entry.pitch,
                loop = entry.loop,
                persist = entry.persist,
                fadeInDuration = entry.fadeInDuration,
                fadeOutDuration = entry.fadeOutDuration,
                priority = entry.priority,
                stereoPan = entry.stereoPan,
                spatialBlend = entry.spatialBlend,
                mixerGroup = entry.mixerGroup,
                category = entry.category,
                isActive = true,
                fadeMultiplier = 0f
            };

            track.source = GetOrCreateAudioSource();
            track.source.clip = track.audioClip;
            track.source.loop = track.loop;
            track.source.pitch = track.pitch;
            track.source.priority = track.priority;
            track.source.panStereo = track.stereoPan;
            track.source.spatialBlend = track.spatialBlend;
            track.source.outputAudioMixerGroup = track.mixerGroup;
            track.source.volume = 0f;
            track.source.Play();

            internalAudioTracks.Add(track);

            float fadeInDuration = track.fadeInDuration > 0 ? track.fadeInDuration : crossfadeDuration;
            trackFadeCoroutines[track.trackId] = StartCoroutine(FadeInTrackUnified_Internal(track, fadeInDuration));
            yield return null;
        }

        private IEnumerator FadeInTrackUnified_Internal(AudioTrack track, float fadeInDuration)
        {
            float elapsed = 0f;

            while (elapsed < fadeInDuration)
            {
                elapsed += Time.deltaTime;
                float progress = elapsed / fadeInDuration;
                track.fadeMultiplier = Mathf.Lerp(0f, 1f, progress);
                // Centralized calculation
                track.source.volume = track.authoredVolume * track.fadeMultiplier * musicVolume;
                yield return null;
            }

            track.fadeMultiplier = 1f;
            track.source.volume = track.authoredVolume * musicVolume;
            track.isFading = false;
            trackFadeCoroutines.Remove(track.trackId);
        }

        /// <summary>
        /// Play a one-shot sound effect using pooled sources
        /// </summary>
        public void PlayOneShot(AudioClip clip, float volume = 1f, AudioMixerGroup mixerGroup = null)
        {
            if (clip == null) return;

            var source = GetOrCreateAudioSource();
            source.clip = clip;
            source.volume = volume;
            source.loop = false;
            source.outputAudioMixerGroup = mixerGroup;
            source.pitch = 1f;
            source.PlayOneShot(clip, volume);

            Debug.Log($"🎵 AudioManager: Playing one-shot '{clip.name}'");

            // Coroutine to recycle source after clip finishes
            StartCoroutine(RecycleSourceAfterPlayback(source, clip.length));
        }

        /// <summary>
        /// Recycle a source back to inactive pool after clip finishes playing
        /// </summary>
        private IEnumerator RecycleSourceAfterPlayback(AudioSource source, float clipLength)
        {
            yield return new WaitForSeconds(clipLength + 0.1f);
            if (source != null && !internalAudioTracks.Exists(t => t.source == source))
            {
                source.Stop();
                source.clip = null;
                if (!inactiveAudioSources.Contains(source))
                {
                    inactiveAudioSources.Add(source);
                }
            }
        }

        /// <summary>
        /// Get an AudioSource from the pool, or create a new one if needed
        /// </summary>
        private AudioSource GetOrCreateAudioSource()
        {
            AudioSource source = null;

            // Try to get from inactive pool
            if (inactiveAudioSources.Count > 0)
            {
                source = inactiveAudioSources[0];
                inactiveAudioSources.RemoveAt(0);
            }

            // Create new if pool is empty
            if (source == null)
            {
                source = gameObject.AddComponent<AudioSource>();
                source.playOnAwake = false;
                Debug.Log($"🎵 AudioManager: Created new pooled AudioSource (total: {allAudioSources.Count + 1})");
            }

            allAudioSources.Add(source);
            return source;
        }

        /// <summary>
        /// Linear to decibel conversion for mixer (Mathf.Linear2dB doesn't exist in Unity 6.4)
        /// </summary>
        private static float LinearToDecibels(float linear)
        {
            if (linear <= 0f) return -80f;
            return 20f * Mathf.Log10(linear);
        }

        /// <summary>
        /// Apply volume to mixer group (deferred to Start to avoid race conditions)
        /// </summary>
        private IEnumerator ApplyMixerVolumeDeferred(string parameterName, float volume)
        {
            yield return null;  // Wait one frame
            if (audioMixer != null)
            {
                audioMixer.SetFloat(parameterName, LinearToDecibels(volume));
            }
        }
    }
}
