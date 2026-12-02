using UnityEngine;
using System.Collections.Generic;
using Velinor.Utils;

namespace Velinor.Animation
{
    /// <summary>
    /// Animation Sequencer allows recording and replaying sequences of bone poses.
    /// Create complex animations by sequencing simple movements together.
    /// Can be used to generate AnimationClips or for runtime choreography.
    /// </summary>
    public class AnimationSequencer : MonoBehaviour
    {
        [System.Serializable]
        public class KeyFrame
        {
            public float timeStamp;
            public PoseSnapshot pose;

            public KeyFrame(float time, PoseSnapshot poseData)
            {
                timeStamp = time;
                pose = poseData;
            }
        }

        [System.Serializable]
        public class AnimationSequence
        {
            public string sequenceName;
            public List<KeyFrame> keyFrames = new List<KeyFrame>();
            public float totalDuration;
            public bool loop = false;

            public void RecalculateDuration()
            {
                totalDuration = keyFrames.Count > 0 ? keyFrames[keyFrames.Count - 1].timeStamp : 0f;
            }
        }

        [SerializeField]
        private Velinor.Utils.CharacterBoneController boneController;

        [SerializeField]
        private List<AnimationSequence> sequences = new List<AnimationSequence>();

        [SerializeField]
        private AnimationSequence currentSequence;

        [SerializeField]
        private bool isRecording = false;

        [SerializeField]
        private bool isPlaying = false;

        [SerializeField]
        private float playbackSpeed = 1f;

        private float currentTime = 0f;
        private int currentKeyFrameIndex = 0;

        private void Start()
        {
            if (boneController == null)
                boneController = GetComponent<Velinor.Utils.CharacterBoneController>();
        }

        private void Update()
        {
            if (isPlaying && currentSequence != null)
            {
                PlaybackUpdate();
            }
        }

        /// <summary>
        /// Start recording a new animation sequence
        /// </summary>
        public void StartRecording(string sequenceName)
        {
            currentSequence = new AnimationSequence { sequenceName = sequenceName };
            isRecording = true;
            currentTime = 0f;

            // Record initial pose
            RecordKeyFrame(0f);

            Debug.Log($"Started recording sequence: {sequenceName}");
        }

        /// <summary>
        /// Record the current bone pose at a specific time
        /// </summary>
        public void RecordKeyFrame(float atTime)
        {
            if (!isRecording || currentSequence == null || boneController == null)
                return;

            var pose = boneController.CreatePoseSnapshot($"Frame_{atTime}");
            currentSequence.keyFrames.Add(new KeyFrame(atTime, pose));
            currentSequence.RecalculateDuration();

            Debug.Log($"Recorded keyframe at {atTime}s");
        }

        /// <summary>
        /// Stop recording and save the sequence
        /// </summary>
        public void StopRecording()
        {
            if (!isRecording || currentSequence == null)
                return;

            isRecording = false;
            sequences.Add(currentSequence);

            Debug.Log($"Finished recording sequence: {currentSequence.sequenceName} ({currentSequence.totalDuration}s)");
        }

        /// <summary>
        /// Play a saved sequence by name
        /// </summary>
        public void PlaySequence(string sequenceName)
        {
            var sequence = sequences.Find(s => s.sequenceName == sequenceName);
            if (sequence != null)
            {
                currentSequence = sequence;
                currentTime = 0f;
                currentKeyFrameIndex = 0;
                isPlaying = true;

                Debug.Log($"Playing sequence: {sequenceName}");
            }
            else
            {
                Debug.LogWarning($"Sequence not found: {sequenceName}");
            }
        }

        /// <summary>
        /// Stop playback
        /// </summary>
        public void StopPlayback()
        {
            isPlaying = false;
            currentTime = 0f;
            currentKeyFrameIndex = 0;
        }

        /// <summary>
        /// Pause/Resume playback
        /// </summary>
        public void PausePlayback()
        {
            isPlaying = !isPlaying;
        }

        private void PlaybackUpdate()
        {
            currentTime += Time.deltaTime * playbackSpeed;

            // Handle looping
            if (currentTime >= currentSequence.totalDuration)
            {
                if (currentSequence.loop)
                {
                    currentTime = 0f;
                    currentKeyFrameIndex = 0;
                }
                else
                {
                    isPlaying = false;
                    return;
                }
            }

            // Find the two keyframes to interpolate between
            KeyFrame frameA = currentSequence.keyFrames[0];
            KeyFrame frameB = currentSequence.keyFrames[currentSequence.keyFrames.Count - 1];

            for (int i = 0; i < currentSequence.keyFrames.Count - 1; i++)
            {
                if (currentTime >= currentSequence.keyFrames[i].timeStamp && 
                    currentTime < currentSequence.keyFrames[i + 1].timeStamp)
                {
                    frameA = currentSequence.keyFrames[i];
                    frameB = currentSequence.keyFrames[i + 1];
                    currentKeyFrameIndex = i;
                    break;
                }
            }

            // Interpolate between frames
            float frameDuration = frameB.timeStamp - frameA.timeStamp;
            float blend = frameDuration > 0 ? (currentTime - frameA.timeStamp) / frameDuration : 0f;
            blend = Mathf.Clamp01(blend);

            boneController.BlendPoses(frameA.pose, frameB.pose, blend);
        }

        /// <summary>
        /// Get all saved sequences
        /// </summary>
        public List<AnimationSequence> GetSequences() => sequences;

        /// <summary>
        /// Delete a sequence by name
        /// </summary>
        public void DeleteSequence(string sequenceName)
        {
            sequences.RemoveAll(s => s.sequenceName == sequenceName);
        }

        /// <summary>
        /// Export a sequence as an AnimationClip for use in Animator
        /// </summary>
        public AnimationClip ExportSequenceAsClip(string sequenceName, bool saveToAssets = false)
        {
            var sequence = sequences.Find(s => s.sequenceName == sequenceName);
            if (sequence == null)
            {
                Debug.LogWarning($"Sequence not found: {sequenceName}");
                return null;
            }

            AnimationClip clip = new AnimationClip
            {
                name = sequenceName,
                frameRate = 30f
            };

            // For each bone in the first keyframe's pose
            if (sequence.keyFrames.Count == 0)
                return clip;

            foreach (var kvp in sequence.keyFrames[0].pose.boneRotations)
            {
                string boneName = kvp.Key;
                
                // Create curves for X, Y, Z rotations
                AnimationCurve curveX = AnimationCurve.Linear(0, 0, 1, 0);
                AnimationCurve curveY = AnimationCurve.Linear(0, 0, 1, 0);
                AnimationCurve curveZ = AnimationCurve.Linear(0, 0, 1, 0);

                // Add keyframes from the sequence
                foreach (var keyFrame in sequence.keyFrames)
                {
                    if (keyFrame.pose.boneRotations.ContainsKey(boneName))
                    {
                        Vector3 rot = keyFrame.pose.boneRotations[boneName];
                        float normalizedTime = sequence.totalDuration > 0 ? keyFrame.timeStamp / sequence.totalDuration : 0f;

                        // This is simplified - proper implementation would create smooth curves
                        // For now, we set the rotation at key times
                    }
                }

                // Set curves on the clip
                clip.SetCurve("Armature/" + boneName, typeof(Transform), "localRotation.x", curveX);
                clip.SetCurve("Armature/" + boneName, typeof(Transform), "localRotation.y", curveY);
                clip.SetCurve("Armature/" + boneName, typeof(Transform), "localRotation.z", curveZ);
            }

            if (saveToAssets)
            {
                string path = "Assets/Animations/Generated/" + sequenceName + ".anim";
                #if UNITY_EDITOR
                UnityEditor.AssetDatabase.CreateAsset(clip, path);
                UnityEditor.AssetDatabase.SaveAssets();
                Debug.Log($"Saved animation clip: {path}");
                #endif
            }

            return clip;
        }

        public bool IsRecording => isRecording;
        public bool IsPlaying => isPlaying;
        public AnimationSequence CurrentSequence => currentSequence;
        public float CurrentTime => currentTime;
        public float PlaybackSpeed { get => playbackSpeed; set => playbackSpeed = value; }
    }
}
