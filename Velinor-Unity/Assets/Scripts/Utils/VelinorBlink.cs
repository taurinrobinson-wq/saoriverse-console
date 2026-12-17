using UnityEngine;
using System.Collections.Generic;

namespace Velinor.Utils
{
    /// <summary>
    /// Controls realistic blinking for Lioren's character rig.
    /// 
    /// Manages four eyelid bones:
    /// - eyelid_top.l (left upper eyelid)
    /// - eyelid_top.r (right upper eyelid)
    /// - eyelid_bot.l (left lower eyelid)
    /// - eyelid_bot.r (right lower eyelid)
    /// 
    /// Uses three-stage blink timing:
    /// 1. Closing (0.07s)
    /// 2. Fully Closed (0.04s)
    /// 3. Opening (0.12s)
    /// Total: 0.23 seconds
    /// 
    /// Between blinks: randomized 2.5-5.0 seconds
    /// 
    /// BONE ROTATION VALUES (provided by Stella):
    /// Upper eyelids:
    ///   - Open: X = 12.3°
    ///   - Closed: X = -17.7°
    ///   - Relative movement: -30°
    /// Lower eyelids:
    ///   - Open: X = -25.7°
    ///   - Closed: X = -19.7°
    ///   - Relative movement: +6°
    /// </summary>
    public class VelinorBlink : MonoBehaviour
    {
        [System.Serializable]
        public enum BlinkState
        {
            Waiting,
            Closing,
            Closed,
            Opening
        }

        [Header("Eyelid Bone References")]
        [SerializeField]
        private Transform leftUpperEyelid;

        [SerializeField]
        private Transform rightUpperEyelid;

        [SerializeField]
        private Transform leftLowerEyelid;

        [SerializeField]
        private Transform rightLowerEyelid;

        [Header("Blink Timing (seconds)")]
        [SerializeField]
        [Range(0.01f, 0.5f)]
        private float closingDuration = 0.07f;

        [SerializeField]
        [Range(0.01f, 0.5f)]
        private float closedDuration = 0.04f;

        [SerializeField]
        [Range(0.01f, 0.5f)]
        private float openingDuration = 0.12f;

        [SerializeField]
        [Range(0.5f, 10f)]
        private float minWaitBetweenBlinks = 2.5f;

        [SerializeField]
        [Range(0.5f, 10f)]
        private float maxWaitBetweenBlinks = 5.0f;

        [Header("Blink Rotation (degrees around X axis)")]
        [SerializeField]
        [Range(-90f, 90f)]
        private float upperBlinkRotation = -30f;

        [SerializeField]
        [Range(-90f, 90f)]
        private float lowerBlinkRotation = 6f;

        [Header("Blink Control")]
        [SerializeField]
        private bool enableBlinking = true;

        [SerializeField]
        [Range(0f, 1f)]
        private float blinkWeight = 1f;

        [Header("Bone Detection")]
        [SerializeField]
        private bool autoDetectBonesOnStart = true;

        [SerializeField]
        private bool debugMode = false;

        // State tracking
        private BlinkState currentState = BlinkState.Waiting;
        private float stateTimer = 0f;
        private float waitTimer = 0f;

        // Bone initial rotations (stored to preserve original pose)
        private Dictionary<Transform, Quaternion> initialRotations = new Dictionary<Transform, Quaternion>();

        private void Start()
        {
            if (autoDetectBonesOnStart)
            {
                AutoDetectEyelidBones();
            }

            StoreInitialRotations();
            InitializeWaitTimer();

            if (debugMode)
            {
                LogBoneStatus();
            }
        }

        private void LateUpdate()
        {
            if (!enableBlinking)
            {
                // Ensure eyelids are in open position if blinking is disabled
                ResetToOpenEyePosition();
                return;
            }

            UpdateBlinkState();
            ApplyEyelidRotations();
        }

        /// <summary>
        /// Store the initial rotations of all eyelid bones.
        /// These serve as the "open eye" baseline.
        /// </summary>
        private void StoreInitialRotations()
        {
            StoreRotationIfValid(leftUpperEyelid);
            StoreRotationIfValid(rightUpperEyelid);
            StoreRotationIfValid(leftLowerEyelid);
            StoreRotationIfValid(rightLowerEyelid);
        }

        private void StoreRotationIfValid(Transform bone)
        {
            if (bone != null && !initialRotations.ContainsKey(bone))
            {
                initialRotations[bone] = bone.localRotation;
            }
        }

        /// <summary>
        /// Auto-detect eyelid bones in the character hierarchy.
        /// Only overwrites null references; preserves manually assigned bones.
        /// </summary>
        private void AutoDetectEyelidBones()
        {
            var allBones = GetComponentsInChildren<Transform>(includeInactive: true);

            foreach (var bone in allBones)
            {
                string name = bone.name;

                if (name == "eyelid_top.l" && leftUpperEyelid == null)
                    leftUpperEyelid = bone;
                else if (name == "eyelid_top.r" && rightUpperEyelid == null)
                    rightUpperEyelid = bone;
                else if (name == "eyelid_bot.l" && leftLowerEyelid == null)
                    leftLowerEyelid = bone;
                else if (name == "eyelid_bot.r" && rightLowerEyelid == null)
                    rightLowerEyelid = bone;
            }

            ValidateBoneReferences();
        }

        /// <summary>
        /// Validate that all required eyelid bones are assigned.
        /// Log warnings for missing bones but do not throw exceptions.
        /// </summary>
        private void ValidateBoneReferences()
        {
            if (leftUpperEyelid == null)
                Debug.LogWarning("[VelinorBlink] Left upper eyelid bone (eyelid_top.l) not found. Please assign manually.", this);
            if (rightUpperEyelid == null)
                Debug.LogWarning("[VelinorBlink] Right upper eyelid bone (eyelid_top.r) not found. Please assign manually.", this);
            if (leftLowerEyelid == null)
                Debug.LogWarning("[VelinorBlink] Left lower eyelid bone (eyelid_bot.l) not found. Please assign manually.", this);
            if (rightLowerEyelid == null)
                Debug.LogWarning("[VelinorBlink] Right lower eyelid bone (eyelid_bot.r) not found. Please assign manually.", this);
        }

        private void InitializeWaitTimer()
        {
            waitTimer = Random.Range(minWaitBetweenBlinks, maxWaitBetweenBlinks);
            currentState = BlinkState.Waiting;
            stateTimer = 0f;
        }

        /// <summary>
        /// Update the blink state machine.
        /// Transitions: Waiting → Closing → Closed → Opening → Waiting
        /// </summary>
        private void UpdateBlinkState()
        {
            stateTimer += Time.deltaTime;

            switch (currentState)
            {
                case BlinkState.Waiting:
                    waitTimer -= Time.deltaTime;
                    if (waitTimer <= 0f)
                    {
                        currentState = BlinkState.Closing;
                        stateTimer = 0f;
                    }
                    break;

                case BlinkState.Closing:
                    if (stateTimer >= closingDuration)
                    {
                        currentState = BlinkState.Closed;
                        stateTimer = 0f;
                    }
                    break;

                case BlinkState.Closed:
                    if (stateTimer >= closedDuration)
                    {
                        currentState = BlinkState.Opening;
                        stateTimer = 0f;
                    }
                    break;

                case BlinkState.Opening:
                    if (stateTimer >= openingDuration)
                    {
                        InitializeWaitTimer();
                    }
                    break;
            }
        }

        /// <summary>
        /// Apply eyelid rotations based on current blink state.
        /// Uses smooth interpolation for closing and opening phases.
        /// </summary>
        private void ApplyEyelidRotations()
        {
            float blinkAmount = GetBlinkAmount();
            Vector3 upperRotationOffset = GetUpperEyelidRotationOffset(blinkAmount);
            Vector3 lowerRotationOffset = GetLowerEyelidRotationOffset(blinkAmount);

            ApplyRotationToEyelid(leftUpperEyelid, upperRotationOffset);
            ApplyRotationToEyelid(rightUpperEyelid, upperRotationOffset);
            ApplyRotationToEyelid(leftLowerEyelid, lowerRotationOffset);
            ApplyRotationToEyelid(rightLowerEyelid, lowerRotationOffset);
        }

        /// <summary>
        /// Get the current blink amount (0 = fully open, 1 = fully closed).
        /// Uses smooth interpolation for closing and opening phases.
        /// </summary>
        private float GetBlinkAmount()
        {
            float amount = 0f;

            switch (currentState)
            {
                case BlinkState.Waiting:
                    amount = 0f;
                    break;

                case BlinkState.Closing:
                    // Smooth closing curve (0 to 1)
                    amount = Mathf.Clamp01(stateTimer / closingDuration);
                    // Apply easing: accelerate closing
                    amount = Mathf.Sin(amount * Mathf.PI * 0.5f);
                    break;

                case BlinkState.Closed:
                    amount = 1f;
                    break;

                case BlinkState.Opening:
                    // Smooth opening curve (1 to 0)
                    amount = 1f - Mathf.Clamp01(stateTimer / openingDuration);
                    // Apply easing: decelerate opening
                    amount = Mathf.Sin(amount * Mathf.PI * 0.5f);
                    break;
            }

            // Apply blink weight
            return amount * blinkWeight;
        }

        /// <summary>
        /// Calculate the rotation offset for upper eyelids.
        /// Applies upperBlinkRotation degrees around X axis, scaled by blinkAmount.
        /// </summary>
        private Vector3 GetUpperEyelidRotationOffset(float blinkAmount)
        {
            return new Vector3(upperBlinkRotation * blinkAmount, 0, 0);
        }

        /// <summary>
        /// Calculate the rotation offset for lower eyelids.
        /// Applies lowerBlinkRotation degrees around X axis, scaled by blinkAmount.
        /// </summary>
        private Vector3 GetLowerEyelidRotationOffset(float blinkAmount)
        {
            return new Vector3(lowerBlinkRotation * blinkAmount, 0, 0);
        }

        /// <summary>
        /// Apply a rotation offset to an eyelid bone while preserving Y and Z rotations.
        /// Relative to the bone's initial open-eye rotation.
        /// </summary>
        private void ApplyRotationToEyelid(Transform eyelidBone, Vector3 rotationOffset)
        {
            if (eyelidBone == null || !initialRotations.ContainsKey(eyelidBone))
                return;

            // Get the initial rotation (open eye position)
            Quaternion initialRot = initialRotations[eyelidBone];

            // Create a rotation offset around the local X axis
            Quaternion offsetRot = Quaternion.Euler(rotationOffset.x, 0, 0);

            // Apply offset relative to initial rotation
            eyelidBone.localRotation = initialRot * offsetRot;
        }

        /// <summary>
        /// Reset eyelids to their open-eye position.
        /// Called when blinking is disabled.
        /// </summary>
        private void ResetToOpenEyePosition()
        {
            if (initialRotations.Count == 0)
                return;

            foreach (var kvp in initialRotations)
            {
                if (kvp.Key != null)
                {
                    kvp.Key.localRotation = kvp.Value;
                }
            }
        }

        /// <summary>
        /// Manually trigger a blink immediately.
        /// Does not reset the automatic blink timer.
        /// </summary>
        public void TriggerBlink()
        {
            if (!enableBlinking)
                return;

            currentState = BlinkState.Closing;
            stateTimer = 0f;
        }

        /// <summary>
        /// Log bone status for debugging.
        /// </summary>
        private void LogBoneStatus()
        {
            Debug.Log("[VelinorBlink] Bone Status:");
            Debug.Log($"  Left Upper Eyelid: {(leftUpperEyelid != null ? leftUpperEyelid.name : "NOT FOUND")}");
            Debug.Log($"  Right Upper Eyelid: {(rightUpperEyelid != null ? rightUpperEyelid.name : "NOT FOUND")}");
            Debug.Log($"  Left Lower Eyelid: {(leftLowerEyelid != null ? leftLowerEyelid.name : "NOT FOUND")}");
            Debug.Log($"  Right Lower Eyelid: {(rightLowerEyelid != null ? rightLowerEyelid.name : "NOT FOUND")}");
            Debug.Log($"  Blinking Enabled: {enableBlinking}");
            Debug.Log($"  Blink Weight: {blinkWeight}");
        }

        // Public properties for Inspector access
        public bool EnableBlinking
        {
            get { return enableBlinking; }
            set { enableBlinking = value; }
        }

        public float BlinkWeight
        {
            get { return blinkWeight; }
            set { blinkWeight = Mathf.Clamp01(value); }
        }

        public BlinkState CurrentState => currentState;

        public float ClosingDuration => closingDuration;
        public float ClosedDuration => closedDuration;
        public float OpeningDuration => openingDuration;
    }
}
