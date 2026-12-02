using UnityEngine;
using System.Collections.Generic;

namespace Velinor.Utils
{
    /// <summary>
    /// Controls realistic head and eye movements for complex character rigs.
    /// Properly handles sophisticated rigs with separate eye, eyelid, and eyebrow bones.
    /// Works alongside animations without interfering with base animation poses.
    /// 
    /// BONE NAMING CONVENTIONS:
    /// Head/Neck: "Head", "c_head", "Neck", "c_neck"
    /// Eyes: "c_eye_l", "c_eye_r" (for looking direction)
    /// Eyelids: "c_eyelid_top_l", "c_eyelid_bot_l", etc. (for blinking)
    /// Eyebrows: "c_eyebrow_full_l", "c_eyebrow_full_r"
    /// </summary>
    public class CharacterHeadEyeController : MonoBehaviour
    {
        [System.Serializable]
        public class HeadBoneSetup
        {
            [Header("Main Head Bones")]
            public Transform headBone;
            public Transform neckBone;

            [Header("Eye Direction Bones (for looking)")]
            public Transform leftEyeBone;
            public Transform rightEyeBone;

            [Header("Eyelid Bones (for blinking)")]
            [Tooltip("Top eyelid bone for left eye")]
            public Transform leftEyelidTop;
            [Tooltip("Bottom eyelid bone for left eye")]
            public Transform leftEyelidBottom;
            [Tooltip("Top eyelid bone for right eye")]
            public Transform rightEyelidTop;
            [Tooltip("Bottom eyelid bone for right eye")]
            public Transform rightEyelidBottom;

            [Header("Optional: Eyebrow Bones")]
            public Transform leftEyebrow;
            public Transform rightEyebrow;
        }

        [System.Serializable]
        public class HeadMovementSettings
        {
            [Header("Head Tracking")]
            [Range(0f, 1f)]
            [Tooltip("How much the head follows the target (0=none, 1=full)")]
            public float headTrackingIntensity = 0f; // Default to 0 since this rig doesn't like it
            [Range(0f, 90f)]
            public float maxHeadRotationX = 30f;
            [Range(0f, 90f)]
            public float maxHeadRotationY = 45f;
            [Range(0f, 90f)]
            public float maxHeadRotationZ = 20f;
            [Range(0.1f, 5f)]
            public float headTrackingSmoothing = 2f;

            [Header("Eye Movement")]
            [Range(0f, 1f)]
            [Tooltip("How much the eyes follow the target")]
            public float eyeTrackingIntensity = 0.6f;
            [Range(0f, 90f)]
            public float maxEyeRotation = 35f;
            [Range(0.1f, 5f)]
            public float eyeTrackingSmoothing = 3f;

            [Header("Blinking")]
            public bool enableBlinking = true;
            [Range(1f, 10f)]
            [Tooltip("How many times per minute to blink")]
            public float blinkFrequency = 4f;
            [Range(0.05f, 0.3f)]
            [Tooltip("Duration of each blink in seconds")]
            public float blinkDuration = 0.15f;
            [Range(0f, 90f)]
            [Tooltip("Maximum rotation angle for eyelids during blink")]
            public float maxBlinkRotation = 60f;
            [Range(-90f, 90f)]
            [Tooltip("Axis for eyelid rotation (typically X: -60 for closing)")]
            public float blinkRotationAxis = -60f;

            [Header("Eyelid Animation")]
            [Tooltip("Which axis the eyelids rotate on (X, Y, or Z)")]
            public BlinkAxis eyelidRotationAxis = BlinkAxis.X;

            [Header("Advanced")]
            [Tooltip("Enable debug visualization")]
            public bool debugMode = false;
        }

        public enum BlinkAxis { X, Y, Z }

        [SerializeField]
        private HeadBoneSetup bones;

        [SerializeField]
        private HeadMovementSettings settings = new HeadMovementSettings();

        [SerializeField]
        private Vector3 lookTargetPosition = Vector3.zero;

        private Dictionary<Transform, Quaternion> initialRotations = new Dictionary<Transform, Quaternion>();
        private Vector3 targetHeadRotation;
        private Vector3 currentHeadRotation;
        private Vector3 targetEyeRotation;
        private Vector3 currentEyeRotation;

        private float blinkTimer;
        private float blinkPhase;
        private bool isBlinking;

        private Animator animator;

        private void Start()
        {
            animator = GetComponent<Animator>();
            
            // Store initial rotations for all bones
            StoreInitialRotation(bones.headBone);
            StoreInitialRotation(bones.neckBone);
            StoreInitialRotation(bones.leftEyeBone);
            StoreInitialRotation(bones.rightEyeBone);
            StoreInitialRotation(bones.leftEyelidTop);
            StoreInitialRotation(bones.leftEyelidBottom);
            StoreInitialRotation(bones.rightEyelidTop);
            StoreInitialRotation(bones.rightEyelidBottom);
            StoreInitialRotation(bones.leftEyebrow);
            StoreInitialRotation(bones.rightEyebrow);

            blinkTimer = Random.Range(1f / settings.blinkFrequency, 3f / settings.blinkFrequency);
        }

        private void StoreInitialRotation(Transform bone)
        {
            if (bone != null && !initialRotations.ContainsKey(bone))
                initialRotations[bone] = bone.localRotation;
        }

        private void LateUpdate()
        {
            UpdateHeadMovement();
            UpdateEyeMovement();
            UpdateBlinking();
        }

        private void UpdateHeadMovement()
        {
            if ((bones.headBone == null && bones.neckBone == null) || settings.headTrackingIntensity <= 0)
                return;

            Vector3 directionToTarget = (lookTargetPosition - transform.position).normalized;
            
            Vector3 localDirection = transform.parent != null 
                ? transform.parent.worldToLocalMatrix.MultiplyVector(directionToTarget)
                : directionToTarget;

            targetHeadRotation = new Vector3(
                Mathf.Clamp(Mathf.Atan2(localDirection.y, new Vector2(localDirection.x, localDirection.z).magnitude) * Mathf.Rad2Deg, -settings.maxHeadRotationX, settings.maxHeadRotationX),
                Mathf.Clamp(Mathf.Atan2(localDirection.x, localDirection.z) * Mathf.Rad2Deg, -settings.maxHeadRotationY, settings.maxHeadRotationY),
                0f
            ) * settings.headTrackingIntensity;

            currentHeadRotation = Vector3.Lerp(currentHeadRotation, targetHeadRotation, Time.deltaTime * settings.headTrackingSmoothing);

            if (bones.headBone != null && initialRotations.ContainsKey(bones.headBone))
            {
                Quaternion headRotOffset = Quaternion.Euler(currentHeadRotation);
                bones.headBone.localRotation = initialRotations[bones.headBone] * headRotOffset;
            }
        }

        private void UpdateEyeMovement()
        {
            if ((bones.leftEyeBone == null && bones.rightEyeBone == null) || settings.eyeTrackingIntensity <= 0)
                return;

            Vector3 directionToTarget = (lookTargetPosition - transform.position).normalized;

            Vector3 localDirection = transform.parent != null
                ? transform.parent.worldToLocalMatrix.MultiplyVector(directionToTarget)
                : directionToTarget;

            targetEyeRotation = new Vector3(
                Mathf.Clamp(Mathf.Atan2(localDirection.y, new Vector2(localDirection.x, localDirection.z).magnitude) * Mathf.Rad2Deg, -settings.maxEyeRotation, settings.maxEyeRotation),
                Mathf.Clamp(Mathf.Atan2(localDirection.x, localDirection.z) * Mathf.Rad2Deg, -settings.maxEyeRotation, settings.maxEyeRotation),
                0f
            ) * settings.eyeTrackingIntensity;

            currentEyeRotation = Vector3.Lerp(currentEyeRotation, targetEyeRotation, Time.deltaTime * settings.eyeTrackingSmoothing);

            if (bones.leftEyeBone != null && initialRotations.ContainsKey(bones.leftEyeBone))
            {
                Quaternion eyeRotOffset = Quaternion.Euler(currentEyeRotation);
                bones.leftEyeBone.localRotation = initialRotations[bones.leftEyeBone] * eyeRotOffset;
            }

            if (bones.rightEyeBone != null && initialRotations.ContainsKey(bones.rightEyeBone))
            {
                Quaternion eyeRotOffset = Quaternion.Euler(currentEyeRotation);
                bones.rightEyeBone.localRotation = initialRotations[bones.rightEyeBone] * eyeRotOffset;
            }
        }

        private void UpdateBlinking()
        {
            if (!settings.enableBlinking)
                return;

            blinkTimer -= Time.deltaTime;

            if (blinkTimer <= 0f)
            {
                isBlinking = true;
                blinkPhase = 0f;
                blinkTimer = Random.Range(1f / settings.blinkFrequency, 3f / settings.blinkFrequency);
            }

            if (isBlinking)
            {
                blinkPhase += Time.deltaTime / settings.blinkDuration;

                if (blinkPhase >= 1f)
                {
                    isBlinking = false;
                    blinkPhase = 0f;
                }
                else
                {
                    // Smooth blink curve (ease in-out) - closes and opens
                    float blinkCurve = Mathf.Sin(blinkPhase * Mathf.PI);
                    Vector3 blinkRotation = GetBlinkRotation(blinkCurve * settings.blinkRotationAxis);

                    ApplyBlinkToEyelid(bones.leftEyelidTop, blinkRotation);
                    ApplyBlinkToEyelid(bones.leftEyelidBottom, blinkRotation);
                    ApplyBlinkToEyelid(bones.rightEyelidTop, blinkRotation);
                    ApplyBlinkToEyelid(bones.rightEyelidBottom, blinkRotation);
                }
            }
        }

        private Vector3 GetBlinkRotation(float blinkAmount)
        {
            return settings.eyelidRotationAxis switch
            {
                BlinkAxis.X => new Vector3(blinkAmount, 0, 0),
                BlinkAxis.Y => new Vector3(0, blinkAmount, 0),
                BlinkAxis.Z => new Vector3(0, 0, blinkAmount),
                _ => new Vector3(blinkAmount, 0, 0)
            };
        }

        private void ApplyBlinkToEyelid(Transform eyelidBone, Vector3 blinkRotation)
        {
            if (eyelidBone == null || !initialRotations.ContainsKey(eyelidBone))
                return;

            Quaternion blinkRot = Quaternion.Euler(blinkRotation);
            eyelidBone.localRotation = initialRotations[eyelidBone] * blinkRot;
        }

        /// <summary>
        /// Set the target position for the head and eyes to look at
        /// </summary>
        public void SetLookTarget(Vector3 worldPosition)
        {
            lookTargetPosition = worldPosition;
        }

        /// <summary>
        /// Look at another transform
        /// </summary>
        public void LookAt(Transform target)
        {
            if (target != null)
                SetLookTarget(target.position);
        }

        /// <summary>
        /// Reset head and eyes to default position
        /// </summary>
        public void ResetToDefault()
        {
            lookTargetPosition = transform.position + transform.forward * 2f;
            currentHeadRotation = Vector3.zero;
            currentEyeRotation = Vector3.zero;
            targetHeadRotation = Vector3.zero;
            targetEyeRotation = Vector3.zero;
        }

        /// <summary>
        /// Auto-detect eye and eyelid bones from the rig
        /// </summary>
        public void AutoDetectBones()
        {
            var allBones = GetComponentsInChildren<Transform>();

            foreach (var bone in allBones)
            {
                string name = bone.name.ToLower();

                // Head and neck
                if (name.Contains("head") && !name.Contains("eyelid") && !name.Contains("eyebrow"))
                    bones.headBone = bone;
                else if (name.Contains("neck"))
                    bones.neckBone = bone;

                // Eyes
                else if (name.Contains("c_eye") && name.Contains("_l") && !name.Contains("eyelid") && !name.Contains("offset"))
                    bones.leftEyeBone = bone;
                else if (name.Contains("c_eye") && name.Contains("_r") && !name.Contains("eyelid") && !name.Contains("offset"))
                    bones.rightEyeBone = bone;

                // Eyelids
                else if (name.Contains("eyelid") && name.Contains("top") && name.Contains("_l"))
                    bones.leftEyelidTop = bone;
                else if (name.Contains("eyelid") && name.Contains("bot") && name.Contains("_l"))
                    bones.leftEyelidBottom = bone;
                else if (name.Contains("eyelid") && name.Contains("top") && name.Contains("_r"))
                    bones.rightEyelidTop = bone;
                else if (name.Contains("eyelid") && name.Contains("bot") && name.Contains("_r"))
                    bones.rightEyelidBottom = bone;

                // Eyebrows
                else if (name.Contains("eyebrow") && !name.Contains("end") && name.Contains("full") && name.Contains("_l"))
                    bones.leftEyebrow = bone;
                else if (name.Contains("eyebrow") && !name.Contains("end") && name.Contains("full") && name.Contains("_r"))
                    bones.rightEyebrow = bone;
            }

            if (settings.debugMode)
            {
                Debug.Log($"Auto-detected bones:");
                Debug.Log($"  Head: {(bones.headBone != null ? bones.headBone.name : "NOT FOUND")}");
                Debug.Log($"  Neck: {(bones.neckBone != null ? bones.neckBone.name : "NOT FOUND")}");
                Debug.Log($"  Left Eye: {(bones.leftEyeBone != null ? bones.leftEyeBone.name : "NOT FOUND")}");
                Debug.Log($"  Right Eye: {(bones.rightEyeBone != null ? bones.rightEyeBone.name : "NOT FOUND")}");
                Debug.Log($"  Left Eyelid Top: {(bones.leftEyelidTop != null ? bones.leftEyelidTop.name : "NOT FOUND")}");
                Debug.Log($"  Left Eyelid Bot: {(bones.leftEyelidBottom != null ? bones.leftEyelidBottom.name : "NOT FOUND")}");
                Debug.Log($"  Right Eyelid Top: {(bones.rightEyelidTop != null ? bones.rightEyelidTop.name : "NOT FOUND")}");
                Debug.Log($"  Right Eyelid Bot: {(bones.rightEyelidBottom != null ? bones.rightEyelidBottom.name : "NOT FOUND")}");
            }
        }

        private void OnDrawGizmos()
        {
            if (!settings.debugMode)
                return;

            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(lookTargetPosition, 0.2f);
            if (transform != null)
                Gizmos.DrawLine(transform.position + Vector3.up * 1.5f, lookTargetPosition);
        }
    }
}
