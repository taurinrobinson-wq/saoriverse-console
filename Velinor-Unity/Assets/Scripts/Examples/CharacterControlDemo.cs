using UnityEngine;
using Velinor.Utils;
using Velinor.Animation;

namespace Velinor.Examples
{
    /// <summary>
    /// Example demonstrating all three character control systems:
    /// 1. Head Eye Controller for realistic looking behavior
    /// 2. Bone Controller for pose adjustment
    /// 3. Animation Sequencer for sequence recording/playback
    /// 
    /// Add this script to your character and use keyboard shortcuts to test.
    /// </summary>
    public class CharacterControlDemo : MonoBehaviour
    {
        [SerializeField]
        private CharacterHeadEyeController headEyeController;

        [SerializeField]
        private CharacterBoneController boneController;

        [SerializeField]
        private AnimationSequencer animationSequencer;

        [SerializeField]
        private Transform followTarget;

        [Header("Debug")]
        [SerializeField]
        private bool showDebugInfo = true;

        private void Start()
        {
            // Auto-find components if not assigned
            if (headEyeController == null)
                headEyeController = GetComponent<CharacterHeadEyeController>();

            if (boneController == null)
                boneController = GetComponent<CharacterBoneController>();

            if (animationSequencer == null)
                animationSequencer = GetComponent<AnimationSequencer>();

            // Create some example animations on startup
            CreateExampleAnimations();
        }

        private void Update()
        {
            HandleHeadEyeInput();
            HandleBoneControlInput();
            HandleSequencerInput();

            if (showDebugInfo)
                DrawDebugInfo();
        }

        /// <summary>
        /// Head/Eye Controller Input Handling
        /// </summary>
        private void HandleHeadEyeInput()
        {
            if (headEyeController == null)
                return;

            // Look at mouse position (3D raycast)
            if (Input.GetMouseButton(0))
            {
                Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
                Vector3 targetPos = ray.origin + ray.direction * 10f;
                headEyeController.SetLookTarget(targetPos);
            }

            // Look at a follow target if assigned
            if (Input.GetKeyDown(KeyCode.F) && followTarget != null)
            {
                headEyeController.LookAt(followTarget);
                Debug.Log("Lioren is now looking at: " + followTarget.name);
            }

            // Reset look direction
            if (Input.GetKeyDown(KeyCode.R))
            {
                headEyeController.ResetToDefault();
                Debug.Log("Lioren looking forward");
            }

            // Toggle blinking
            if (Input.GetKeyDown(KeyCode.B))
            {
                // This would require exposing the setting through a public method
                Debug.Log("Blinking toggled (see code for implementation)");
            }
        }

        /// <summary>
        /// Bone Controller Input Handling
        /// </summary>
        private void HandleBoneControlInput()
        {
            if (boneController == null)
                return;

            // Reset all bones to default pose
            if (Input.GetKeyDown(KeyCode.T))
            {
                boneController.ResetAllBones();
                Debug.Log("All bones reset to default pose");
            }

            // Create and save a pose snapshot
            if (Input.GetKeyDown(KeyCode.S))
            {
                var snapshot = boneController.CreatePoseSnapshot("SavedPose_" + System.DateTime.Now.Ticks);
                Debug.Log("Pose saved!");
                // In a real implementation, you'd save this to disk
            }

            // Test pose - smile
            if (Input.GetKeyDown(KeyCode.H))
            {
                ApplySmilePose();
            }

            // Test pose - surprised
            if (Input.GetKeyDown(KeyCode.J))
            {
                ApplySurprisedPose();
            }
        }

        /// <summary>
        /// Animation Sequencer Input Handling
        /// </summary>
        private void HandleSequencerInput()
        {
            if (animationSequencer == null)
                return;

            // Play example animations
            if (Input.GetKeyDown(KeyCode.Alpha1))
            {
                animationSequencer.PlaySequence("ExampleNod");
                Debug.Log("Playing: Nod animation");
            }

            if (Input.GetKeyDown(KeyCode.Alpha2))
            {
                animationSequencer.PlaySequence("ExampleShake");
                Debug.Log("Playing: Head shake animation");
            }

            if (Input.GetKeyDown(KeyCode.Alpha3))
            {
                animationSequencer.PlaySequence("ExampleWave");
                Debug.Log("Playing: Wave animation");
            }

            // Stop playback
            if (Input.GetKeyDown(KeyCode.Space))
            {
                animationSequencer.StopPlayback();
                Debug.Log("Animation stopped");
            }

            // Adjust playback speed
            if (Input.GetKeyDown(KeyCode.UpArrow))
            {
                animationSequencer.PlaybackSpeed += 0.1f;
                Debug.Log($"Playback speed: {animationSequencer.PlaybackSpeed}x");
            }

            if (Input.GetKeyDown(KeyCode.DownArrow))
            {
                animationSequencer.PlaybackSpeed = Mathf.Max(0.1f, animationSequencer.PlaybackSpeed - 0.1f);
                Debug.Log($"Playback speed: {animationSequencer.PlaybackSpeed}x");
            }
        }

        /// <summary>
        /// Create example animations on startup
        /// </summary>
        private void CreateExampleAnimations()
        {
            if (animationSequencer == null || boneController == null)
                return;

            // Example 1: Head Nod
            animationSequencer.StartRecording("ExampleNod");
            boneController.SetBoneRotation("Head", new Vector3(0, 0, 0));
            animationSequencer.RecordKeyFrame(0f);
            boneController.SetBoneRotation("Head", new Vector3(-15, 0, 0));
            animationSequencer.RecordKeyFrame(0.3f);
            boneController.SetBoneRotation("Head", new Vector3(0, 0, 0));
            animationSequencer.RecordKeyFrame(0.6f);
            animationSequencer.StopRecording();

            // Example 2: Head Shake
            animationSequencer.StartRecording("ExampleShake");
            boneController.SetBoneRotation("Head", new Vector3(0, 0, 0));
            animationSequencer.RecordKeyFrame(0f);
            boneController.SetBoneRotation("Head", new Vector3(0, 15, 0));
            animationSequencer.RecordKeyFrame(0.2f);
            boneController.SetBoneRotation("Head", new Vector3(0, -15, 0));
            animationSequencer.RecordKeyFrame(0.4f);
            boneController.SetBoneRotation("Head", new Vector3(0, 15, 0));
            animationSequencer.RecordKeyFrame(0.6f);
            boneController.SetBoneRotation("Head", new Vector3(0, 0, 0));
            animationSequencer.RecordKeyFrame(0.8f);
            animationSequencer.StopRecording();

            // Example 3: Wave (simplified - requires finding arm bones)
            animationSequencer.StartRecording("ExampleWave");
            boneController.SetBoneRotation("UpArm.R", new Vector3(0, 0, -15));
            animationSequencer.RecordKeyFrame(0f);
            boneController.SetBoneRotation("UpArm.R", new Vector3(45, 0, -15));
            animationSequencer.RecordKeyFrame(0.3f);
            boneController.SetBoneRotation("UpArm.R", new Vector3(45, 0, -15));
            animationSequencer.RecordKeyFrame(0.6f);
            boneController.SetBoneRotation("UpArm.R", new Vector3(0, 0, -15));
            animationSequencer.RecordKeyFrame(0.9f);
            animationSequencer.StopRecording();

            Debug.Log("Example animations created. Press 1, 2, 3 to play them.");
        }

        /// <summary>
        /// Apply a smile pose to the character's face
        /// </summary>
        private void ApplySmilePose()
        {
            if (boneController == null)
                return;

            // These bone names are examples - adjust to match your rig
            // Look for bones named like "Mouth", "Cheek", "Eye", etc.

            // Raise cheeks (smile lines)
            boneController.SetBoneRotation("Cheek.L", new Vector3(10, 0, 0));
            boneController.SetBoneRotation("Cheek.R", new Vector3(10, 0, 0));

            // Lift corners of mouth
            boneController.SetBoneRotation("Mouth", new Vector3(0, 0, 10));

            // Crinkle eyes
            boneController.SetBoneRotation("Eye.L", new Vector3(5, 0, 0));
            boneController.SetBoneRotation("Eye.R", new Vector3(5, 0, 0));

            Debug.Log("Smiling pose applied");
        }

        /// <summary>
        /// Apply a surprised pose to the character's face
        /// </summary>
        private void ApplySurprisedPose()
        {
            if (boneController == null)
                return;

            // Wide eyes
            boneController.SetBoneRotation("Eye.L", new Vector3(-10, 0, 0));
            boneController.SetBoneRotation("Eye.R", new Vector3(-10, 0, 0));

            // Open mouth
            boneController.SetBoneRotation("Jaw", new Vector3(-20, 0, 0));

            // Raise eyebrows
            boneController.SetBoneRotation("Eyebrow.L", new Vector3(15, 0, 0));
            boneController.SetBoneRotation("Eyebrow.R", new Vector3(15, 0, 0));

            Debug.Log("Surprised pose applied");
        }

        /// <summary>
        /// Display debug information
        /// </summary>
        private void DrawDebugInfo()
        {
            GUILayout.BeginArea(new Rect(10, 10, 300, 400));
            GUILayout.Box("Character Control Demo");

            GUILayout.Label("=== HEAD & EYES ===");
            GUILayout.Label("Left Click: Look at mouse");
            GUILayout.Label("F: Look at target");
            GUILayout.Label("R: Reset look direction");

            GUILayout.Label("\n=== BONE CONTROL ===");
            GUILayout.Label("H: Apply smile");
            GUILayout.Label("J: Apply surprised");
            GUILayout.Label("T: Reset all bones");
            GUILayout.Label("S: Save pose");

            GUILayout.Label("\n=== ANIMATIONS ===");
            GUILayout.Label("1: Play nod");
            GUILayout.Label("2: Play head shake");
            GUILayout.Label("3: Play wave");
            GUILayout.Label("Space: Stop animation");
            GUILayout.Label("↑/↓: Speed up/down");

            if (animationSequencer != null)
            {
                GUILayout.Label($"\nPlayback: {(animationSequencer.IsPlaying ? "Playing" : "Stopped")}");
                GUILayout.Label($"Speed: {animationSequencer.PlaybackSpeed}x");
            }

            GUILayout.EndArea();
        }
    }
}
