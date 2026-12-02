using UnityEngine;
using System.Collections.Generic;

namespace Velinor.Utils
{
    /// <summary>
    /// Controls realistic head and eye movements for characters.
    /// Integrates with animator to add procedural head tracking, blinking, and eye focus.
    /// Works alongside animations without interfering with the base animation poses.
    /// </summary>
    public class CharacterHeadEyeController : MonoBehaviour
    {
        [System.Serializable]
        public class HeadBoneSetup
        {
            public Transform headBone;
            public Transform neckBone;
            public Transform leftEyeBone;
            public Transform rightEyeBone;
        }

        [System.Serializable]
        public class HeadMovementSettings
        {
            [Header("Head Tracking")]
            [Range(0f, 1f)]
            public float headTrackingIntensity = 0.5f;
            [Range(0f, 90f)]
            public float maxHeadRotationX = 45f;
            [Range(0f, 90f)]
            public float maxHeadRotationY = 60f;
            [Range(0f, 90f)]
            public float maxHeadRotationZ = 30f;
            [Range(0.1f, 5f)]
            public float headTrackingSmoothing = 2f;

            [Header("Eye Movement")]
            [Range(0f, 1f)]
            public float eyeTrackingIntensity = 0.7f;
            [Range(0f, 90f)]
            public float maxEyeRotation = 45f;
            [Range(0.1f, 5f)]
            public float eyeTrackingSmoothing = 3f;

            [Header("Blinking")]
            public bool enableBlinking = true;
            [Range(1f, 10f)]
            public float blinkFrequency = 4f;
            [Range(0.05f, 0.3f)]
            public float blinkDuration = 0.15f;
            [Range(-1f, 1f)]
            public float blinkAmount = -0.8f; // Y-axis rotation for eyelids
        }

        [SerializeField]
        private HeadBoneSetup bones;

        [SerializeField]
        private HeadMovementSettings settings = new HeadMovementSettings();

        [Header("Debug")]
        [SerializeField]
        private Vector3 lookTargetPosition = Vector3.zero;
        [SerializeField]
        private bool debugDraw = false;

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
            
            // Store initial rotations
            if (bones.headBone != null)
                initialRotations[bones.headBone] = bones.headBone.localRotation;
            if (bones.neckBone != null)
                initialRotations[bones.neckBone] = bones.neckBone.localRotation;
            if (bones.leftEyeBone != null)
                initialRotations[bones.leftEyeBone] = bones.leftEyeBone.localRotation;
            if (bones.rightEyeBone != null)
                initialRotations[bones.rightEyeBone] = bones.rightEyeBone.localRotation;

            blinkTimer = Random.Range(1f / settings.blinkFrequency, 3f / settings.blinkFrequency);
        }

        private void LateUpdate()
        {
            UpdateHeadMovement();
            UpdateEyeMovement();
            UpdateBlinking();
        }

        private void UpdateHeadMovement()
        {
            if (bones.headBone == null && bones.neckBone == null)
                return;

            // Calculate direction to look target
            Vector3 directionToTarget = (lookTargetPosition - transform.position).normalized;
            
            // Convert world direction to local direction relative to character
            Vector3 localDirection = transform.parent != null 
                ? transform.parent.worldToLocalMatrix.MultiplyVector(directionToTarget)
                : directionToTarget;

            // Convert to Euler angles clamped to max rotation
            targetHeadRotation = new Vector3(
                Mathf.Clamp(Mathf.Atan2(localDirection.y, new Vector2(localDirection.x, localDirection.z).magnitude) * Mathf.Rad2Deg, -settings.maxHeadRotationX, settings.maxHeadRotationX),
                Mathf.Clamp(Mathf.Atan2(localDirection.x, localDirection.z) * Mathf.Rad2Deg, -settings.maxHeadRotationY, settings.maxHeadRotationY),
                0f
            ) * settings.headTrackingIntensity;

            // Smoothly interpolate to target rotation
            currentHeadRotation = Vector3.Lerp(currentHeadRotation, targetHeadRotation, Time.deltaTime * settings.headTrackingSmoothing);

            // Apply rotation as offset to animated pose
            if (bones.headBone != null)
            {
                Quaternion headRotOffset = Quaternion.Euler(currentHeadRotation);
                bones.headBone.localRotation = initialRotations[bones.headBone] * headRotOffset;
            }
        }

        private void UpdateEyeMovement()
        {
            if (bones.leftEyeBone == null && bones.rightEyeBone == null)
                return;

            // Calculate direction to look target
            Vector3 directionToTarget = (lookTargetPosition - transform.position).normalized;

            Vector3 localDirection = transform.parent != null
                ? transform.parent.worldToLocalMatrix.MultiplyVector(directionToTarget)
                : directionToTarget;

            // Eyes look independently - more variation
            targetEyeRotation = new Vector3(
                Mathf.Clamp(Mathf.Atan2(localDirection.y, new Vector2(localDirection.x, localDirection.z).magnitude) * Mathf.Rad2Deg, -settings.maxEyeRotation, settings.maxEyeRotation),
                Mathf.Clamp(Mathf.Atan2(localDirection.x, localDirection.z) * Mathf.Rad2Deg, -settings.maxEyeRotation, settings.maxEyeRotation),
                0f
            ) * settings.eyeTrackingIntensity;

            currentEyeRotation = Vector3.Lerp(currentEyeRotation, targetEyeRotation, Time.deltaTime * settings.eyeTrackingSmoothing);

            if (bones.leftEyeBone != null)
            {
                Quaternion eyeRotOffset = Quaternion.Euler(currentEyeRotation);
                bones.leftEyeBone.localRotation = initialRotations[bones.leftEyeBone] * eyeRotOffset;
            }

            if (bones.rightEyeBone != null)
            {
                Quaternion eyeRotOffset = Quaternion.Euler(currentEyeRotation);
                bones.rightEyeBone.localRotation = initialRotations[bones.rightEyeBone] * eyeRotOffset;
            }
        }

        private void UpdateBlinking()
        {
            if (!settings.enableBlinking || (bones.leftEyeBone == null && bones.rightEyeBone == null))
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
                    // Smooth blink curve (ease in-out)
                    float blinkCurve = Mathf.Sin(blinkPhase * Mathf.PI);
                    float blinkRotation = settings.blinkAmount * blinkCurve;

                    if (bones.leftEyeBone != null)
                    {
                        Quaternion blinkRot = Quaternion.Euler(blinkRotation, 0, 0);
                        bones.leftEyeBone.localRotation = initialRotations[bones.leftEyeBone] * blinkRot;
                    }

                    if (bones.rightEyeBone != null)
                    {
                        Quaternion blinkRot = Quaternion.Euler(blinkRotation, 0, 0);
                        bones.rightEyeBone.localRotation = initialRotations[bones.rightEyeBone] * blinkRot;
                    }
                }
            }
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

        private void OnDrawGizmos()
        {
            if (!debugDraw)
                return;

            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(lookTargetPosition, 0.2f);
            if (transform != null)
                Gizmos.DrawLine(transform.position + Vector3.up * 1.5f, lookTargetPosition);
        }
    }
}
