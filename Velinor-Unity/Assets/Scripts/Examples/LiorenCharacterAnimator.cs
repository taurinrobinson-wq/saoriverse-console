using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;
using Velinor.Animation;
using Velinor.Utils;

/// <summary>
/// Comprehensive character animation controller for Lioren.
/// Provides a suite of preset animations for common gameplay scenarios
/// and cinematic sequences with optional dialogue integration.
/// 
/// Combines:
/// - CharacterHeadEyeController for realistic eye/head movement
/// - CharacterBoneController for manual bone manipulation
/// - AnimationSequencer for recording/playback of custom animations
/// - Expression presets for quick emotion setup
/// 
/// Usage:
/// 1. Attach to Player_Lioren GameObject
/// 2. Configure in Inspector
/// 3. Use InputActions for direct control, or call methods from code
/// 4. Use Cinematic Mode for recording camera-ready animations
/// </summary>
public class LiorenCharacterAnimator : MonoBehaviour
{
    [System.Serializable]
    public enum AnimationState
    {
        Idle,
        Walking,
        Running,
        Sitting,
        Lying,
        Crouching,
        HoldingCodex,
        Dismantling,
        PickingUp,
        TalkingToNPC,
        ListeningToNPC,
        SpottingNPC,
        ApproachingNPC,
        Custom
    }

    [System.Serializable]
    public enum ExpressionType
    {
        Neutral,
        Happy,
        Sad,
        Angry,
        Surprised,
        Confused,
        Thinking,
        Exhausted,
        Determined,
        Custom
    }

    [Header("Component References")]
    [SerializeField] private Animator characterAnimator;
    [SerializeField] private CharacterHeadEyeController headEyeController;
    [SerializeField] private CharacterBoneController boneController;
    [SerializeField] private AnimationSequencer sequencer;

    [Header("Input System")]
    [SerializeField] private InputActionAsset inputActionAsset;
    private InputActionMap actionMap;

    [Header("Cinematic Mode")]
    [SerializeField] private bool cinematicMode = false;
    [SerializeField] private bool enableDialogue = false;

    [Header("Expression Presets")]
    [SerializeField] private List<BoneAdjustment> neutralExpression = new();
    [SerializeField] private List<BoneAdjustment> happyExpression = new();
    [SerializeField] private List<BoneAdjustment> sadExpression = new();
    [SerializeField] private List<BoneAdjustment> angryExpression = new();
    [SerializeField] private List<BoneAdjustment> surprisedExpression = new();
    [SerializeField] private List<BoneAdjustment> confusedExpression = new();

    // Animation state tracking
    private AnimationState currentState = AnimationState.Idle;
    private ExpressionType currentExpression = ExpressionType.Neutral;
    private bool isTransitioning = false;
    private float transitionTimer = 0f;
    private float transitionDuration = 0.3f;

    // Dialogue/cinematic state
    private bool isInDialogue = false;
    private bool isSpeaking = false;
    private float dialogueTimer = 0f;

    [System.Serializable]
    public struct BoneAdjustment
    {
        public string boneName;
        public Vector3 rotationOffset;
    }

    private void OnEnable()
    {
        // Auto-reference components if not assigned
        if (characterAnimator == null)
            characterAnimator = GetComponent<Animator>();
        if (headEyeController == null)
            headEyeController = GetComponent<CharacterHeadEyeController>();
        if (boneController == null)
            boneController = GetComponent<CharacterBoneController>();
        if (sequencer == null)
            sequencer = GetComponent<AnimationSequencer>();

        // Setup input actions
        if (inputActionAsset != null)
        {
            actionMap = inputActionAsset.FindActionMap("Character");
            if (actionMap != null)
            {
                var idleAction = actionMap.FindAction("PlayIdleAnimation");
                if (idleAction != null) idleAction.performed += OnPlayIdle;
                
                var walkAction = actionMap.FindAction("PlayWalkAnimation");
                if (walkAction != null) walkAction.performed += OnPlayWalk;
                
                var sitAction = actionMap.FindAction("PlaySitAnimation");
                if (sitAction != null) sitAction.performed += OnPlaySit;
                
                var codexAction = actionMap.FindAction("PlayCodexAnimation");
                if (codexAction != null) codexAction.performed += OnPlayCodex;
                
                var dismantleAction = actionMap.FindAction("PlayDismantleAnimation");
                if (dismantleAction != null) dismantleAction.performed += OnPlayDismantle;
                
                var pickupAction = actionMap.FindAction("PlayPickupAnimation");
                if (pickupAction != null) pickupAction.performed += OnPlayPickup;
                
                var talkAction = actionMap.FindAction("PlayTalkAnimation");
                if (talkAction != null) talkAction.performed += OnPlayTalkToNPC;
                
                var cinematicAction = actionMap.FindAction("ToggleCinematicMode");
                if (cinematicAction != null) cinematicAction.performed += OnToggleCinematicMode;
                
                var expressionAction = actionMap.FindAction("ApplyExpression");
                if (expressionAction != null) expressionAction.performed += OnApplyExpression;
                
                actionMap.Enable();
            }
        }

        // Initialize default expressions if empty
        if (neutralExpression.Count == 0)
            InitializeDefaultExpressions();
    }

    private void OnDisable()
    {
        if (actionMap != null)
        {
            var idleAction = actionMap.FindAction("PlayIdleAnimation");
            if (idleAction != null) idleAction.performed -= OnPlayIdle;
            
            var walkAction = actionMap.FindAction("PlayWalkAnimation");
            if (walkAction != null) walkAction.performed -= OnPlayWalk;
            
            var sitAction = actionMap.FindAction("PlaySitAnimation");
            if (sitAction != null) sitAction.performed -= OnPlaySit;
            
            var codexAction = actionMap.FindAction("PlayCodexAnimation");
            if (codexAction != null) codexAction.performed -= OnPlayCodex;
            
            var dismantleAction = actionMap.FindAction("PlayDismantleAnimation");
            if (dismantleAction != null) dismantleAction.performed -= OnPlayDismantle;
            
            var pickupAction = actionMap.FindAction("PlayPickupAnimation");
            if (pickupAction != null) pickupAction.performed -= OnPlayPickup;
            
            var talkAction = actionMap.FindAction("PlayTalkAnimation");
            if (talkAction != null) talkAction.performed -= OnPlayTalkToNPC;
            
            var cinematicAction = actionMap.FindAction("ToggleCinematicMode");
            if (cinematicAction != null) cinematicAction.performed -= OnToggleCinematicMode;
            
            var expressionAction = actionMap.FindAction("ApplyExpression");
            if (expressionAction != null) expressionAction.performed -= OnApplyExpression;
            
            actionMap.Disable();
        }
    }

    private void LateUpdate()
    {
        // Update transition
        if (isTransitioning)
        {
            transitionTimer += Time.deltaTime;
            if (transitionTimer >= transitionDuration)
            {
                isTransitioning = false;
                transitionTimer = 0f;
            }
        }

        // Update dialogue timer
        if (isInDialogue && isSpeaking)
        {
            dialogueTimer += Time.deltaTime;
        }
    }

    // ============ GAMEPLAY ANIMATIONS ============

    /// <summary>Play idle animation with optional expression</summary>
    public void PlayIdleAnimation(ExpressionType expression = ExpressionType.Neutral)
    {
        TransitionToState(AnimationState.Idle);
        if (characterAnimator != null)
            characterAnimator.SetTrigger("Idle");
        ApplyExpression(expression);
    }

    /// <summary>Play walk animation</summary>
    public void PlayWalkAnimation(float speed = 1f)
    {
        TransitionToState(AnimationState.Walking);
        if (characterAnimator != null)
        {
            characterAnimator.SetTrigger("Walk");
            characterAnimator.SetFloat("WalkSpeed", speed);
        }
    }

    /// <summary>Play running animation</summary>
    public void PlayRunAnimation(float speed = 1.5f)
    {
        TransitionToState(AnimationState.Running);
        if (characterAnimator != null)
        {
            characterAnimator.SetTrigger("Run");
            characterAnimator.SetFloat("RunSpeed", speed);
        }
    }

    /// <summary>Play sitting animation</summary>
    public void PlaySitAnimation(ExpressionType expression = ExpressionType.Neutral)
    {
        TransitionToState(AnimationState.Sitting);
        if (characterAnimator != null)
            characterAnimator.SetTrigger("Sit");
        ApplyExpression(expression);
    }

    /// <summary>Play lying down animation</summary>
    public void PlayLyingAnimation()
    {
        TransitionToState(AnimationState.Lying);
        if (characterAnimator != null)
            characterAnimator.SetTrigger("Lie");
    }

    /// <summary>Play crouching animation</summary>
    public void PlayCrouchAnimation(ExpressionType expression = ExpressionType.Neutral)
    {
        TransitionToState(AnimationState.Crouching);
        if (characterAnimator != null)
            characterAnimator.SetTrigger("Crouch");
        ApplyExpression(expression);
    }

    /// <summary>Play holding codex device animation - arms up, looking at device</summary>
    public void PlayHoldingCodexAnimation()
    {
        TransitionToState(AnimationState.HoldingCodex);
        if (characterAnimator != null)
            characterAnimator.SetTrigger("HoldCodex");
        
        // Adjust head/eye position to look at device
        if (headEyeController != null)
        {
            headEyeController.SetLookTarget(transform.position + transform.forward * 0.3f + transform.up * 0.2f);
        }
    }

    /// <summary>Play dismantling animation - hands busy, focused look</summary>
    public void PlayDismantlingAnimation()
    {
        TransitionToState(AnimationState.Dismantling);
        if (characterAnimator != null)
            characterAnimator.SetTrigger("Dismantle");
        
        // Look down at hands for focus
        if (headEyeController != null)
        {
            headEyeController.SetLookTarget(transform.position + transform.forward * 0.3f - transform.up * 0.3f);
        }
    }

    /// <summary>Play picking up object animation</summary>
    public void PlayPickupAnimation()
    {
        TransitionToState(AnimationState.PickingUp);
        if (characterAnimator != null)
            characterAnimator.SetTrigger("Pickup");
    }

    // ============ CINEMATIC ANIMATIONS ============

    /// <summary>Play talking to NPC animation - gesture and head movement</summary>
    public void PlayTalkingToNPCAnimation(Transform npcTransform = null)
    {
        TransitionToState(AnimationState.TalkingToNPC);
        if (characterAnimator != null)
            characterAnimator.SetTrigger("TalkNPC");
        
        if (npcTransform != null && headEyeController != null)
        {
            headEyeController.LookAt(npcTransform);
        }

        if (cinematicMode && enableDialogue)
        {
            isInDialogue = true;
            isSpeaking = true;
            dialogueTimer = 0f;
        }
    }

    /// <summary>Play listening to NPC animation - attentive pose</summary>
    public void PlayListeningToNPCAnimation(Transform npcTransform = null)
    {
        TransitionToState(AnimationState.ListeningToNPC);
        if (characterAnimator != null)
            characterAnimator.SetTrigger("ListenNPC");
        
        if (npcTransform != null && headEyeController != null)
        {
            headEyeController.LookAt(npcTransform);
        }

        if (cinematicMode && enableDialogue)
        {
            isInDialogue = true;
            isSpeaking = false;
        }
    }

    /// <summary>Play spotting NPC animation - surprise, look toward them</summary>
    public void PlaySpottingNPCAnimation(Transform npcTransform)
    {
        TransitionToState(AnimationState.SpottingNPC);
        if (characterAnimator != null)
            characterAnimator.SetTrigger("SpotNPC");
        
        // Surprised expression
        ApplyExpression(ExpressionType.Surprised);
        
        // Look directly at NPC
        if (headEyeController != null)
            headEyeController.LookAt(npcTransform);
    }

    /// <summary>Play approaching NPC animation - walking toward them while maintaining eye contact</summary>
    public void PlayApproachingNPCAnimation(Transform npcTransform, float speed = 1f)
    {
        TransitionToState(AnimationState.ApproachingNPC);
        if (characterAnimator != null)
        {
            characterAnimator.SetTrigger("ApproachNPC");
            characterAnimator.SetFloat("ApproachSpeed", speed);
        }
        
        if (headEyeController != null)
            headEyeController.LookAt(npcTransform);
    }

    // ============ EXPRESSION SYSTEM ============

    /// <summary>Apply a preset expression to the character</summary>
    public void ApplyExpression(ExpressionType expression)
    {
        currentExpression = expression;
        
        List<BoneAdjustment> adjustments = expression switch
        {
            ExpressionType.Happy => happyExpression,
            ExpressionType.Sad => sadExpression,
            ExpressionType.Angry => angryExpression,
            ExpressionType.Surprised => surprisedExpression,
            ExpressionType.Confused => confusedExpression,
            _ => neutralExpression,
        };

        if (boneController != null)
        {
            foreach (var adjustment in adjustments)
            {
                // Find bone and apply rotation offset
                // This would need CharacterBoneController to expose a method for this
                ApplyBoneAdjustment(adjustment);
            }
        }
    }

    private void ApplyBoneAdjustment(BoneAdjustment adjustment)
    {
        if (boneController != null)
        {
            // Apply through bone controller if available
            // Otherwise apply directly to bone transform
            Transform bone = transform.Find(adjustment.boneName);
            if (bone != null)
            {
                bone.localRotation = Quaternion.Euler(adjustment.rotationOffset);
            }
        }
    }

    // ============ CINEMATIC MODE ============

    /// <summary>Toggle cinematic mode for recording camera-ready animations</summary>
    public void SetCinematicMode(bool enabled)
    {
        cinematicMode = enabled;
        
        if (enabled)
        {
            // In cinematic mode, disable automatic behaviors
            if (headEyeController != null)
                headEyeController.enabled = false;
            
            if (boneController != null)
                boneController.enabled = false;
            
            Debug.Log("🎬 Cinematic Mode ENABLED - Manual control active");
        }
        else
        {
            // Resume automatic behaviors
            if (headEyeController != null)
                headEyeController.enabled = true;
            
            if (boneController != null)
                boneController.enabled = true;
            
            Debug.Log("🎬 Cinematic Mode DISABLED - Automatic behaviors resumed");
        }
    }

    /// <summary>Toggle dialogue during cinematics</summary>
    public void SetDialogueMode(bool enabled)
    {
        enableDialogue = enabled;
        if (enabled)
            Debug.Log("💬 Dialogue Mode ENABLED");
        else
            Debug.Log("💬 Dialogue Mode DISABLED");
    }

    /// <summary>Start playing back a recorded animation sequence</summary>
    public void PlayRecordedSequence(string sequenceName)
    {
        if (sequencer != null)
        {
            sequencer.PlaySequence(sequenceName);
            Debug.Log($"▶️ Playing sequence: {sequenceName}");
        }
    }

    /// <summary>Record a new animation sequence (requires cinematic mode)</summary>
    public void StartRecordingSequence(string sequenceName)
    {
        if (!cinematicMode)
        {
            Debug.LogWarning("Must be in Cinematic Mode to record sequences");
            return;
        }

        if (sequencer != null)
        {
            sequencer.StartRecording(sequenceName);
            Debug.Log($"⏺️ Recording sequence: {sequenceName}");
        }
    }

    /// <summary>Stop recording animation sequence</summary>
    public void StopRecordingSequence(string sequenceName)
    {
        if (sequencer != null)
        {
            sequencer.StopRecording();
            Debug.Log($"✅ Saved sequence: {sequenceName}");
        }
    }

    // ============ INPUT HANDLERS ============

    private void OnPlayIdle(InputAction.CallbackContext context)
    {
        PlayIdleAnimation();
    }

    private void OnPlayWalk(InputAction.CallbackContext context)
    {
        PlayWalkAnimation();
    }

    private void OnPlaySit(InputAction.CallbackContext context)
    {
        PlaySitAnimation();
    }

    private void OnPlayCodex(InputAction.CallbackContext context)
    {
        PlayHoldingCodexAnimation();
    }

    private void OnPlayDismantle(InputAction.CallbackContext context)
    {
        PlayDismantlingAnimation();
    }

    private void OnPlayPickup(InputAction.CallbackContext context)
    {
        PlayPickupAnimation();
    }

    private void OnPlayTalkToNPC(InputAction.CallbackContext context)
    {
        PlayTalkingToNPCAnimation();
    }

    private void OnToggleCinematicMode(InputAction.CallbackContext context)
    {
        SetCinematicMode(!cinematicMode);
    }

    private void OnApplyExpression(InputAction.CallbackContext context)
    {
        // Cycle through expressions
        int nextExpression = ((int)currentExpression + 1) % System.Enum.GetNames(typeof(ExpressionType)).Length;
        ApplyExpression((ExpressionType)nextExpression);
        Debug.Log($"😊 Expression: {(ExpressionType)nextExpression}");
    }

    // ============ UTILITY ============

    private void TransitionToState(AnimationState newState)
    {
        if (currentState != newState)
        {
            isTransitioning = true;
            transitionTimer = 0f;
            currentState = newState;
        }
    }

    /// <summary>Reset character to default state and idle animation</summary>
    public void ResetToDefault()
    {
        PlayIdleAnimation(ExpressionType.Neutral);
        isInDialogue = false;
        isSpeaking = false;
        if (headEyeController != null)
            headEyeController.ResetToDefault();
    }

    /// <summary>Get the current animation state</summary>
    public AnimationState GetCurrentState() => currentState;

    /// <summary>Get the current expression</summary>
    public ExpressionType GetCurrentExpression() => currentExpression;

    /// <summary>Check if character is in dialogue</summary>
    public bool IsInDialogue() => isInDialogue;

    private void InitializeDefaultExpressions()
    {
        // These are placeholder values - customize based on your rig
        // You can adjust these in the Inspector for fine-tuning

        // Neutral: baseline expression
        neutralExpression = new List<BoneAdjustment>();

        // Happy: raise eyebrows, slight head tilt
        happyExpression = new List<BoneAdjustment>
        {
            new BoneAdjustment { boneName = "c_eyebrow_full_l", rotationOffset = new Vector3(-15, 0, 0) },
            new BoneAdjustment { boneName = "c_eyebrow_full_r", rotationOffset = new Vector3(-15, 0, 0) }
        };

        // Sad: lower eyebrows, head down
        sadExpression = new List<BoneAdjustment>
        {
            new BoneAdjustment { boneName = "c_eyebrow_full_l", rotationOffset = new Vector3(10, 0, 0) },
            new BoneAdjustment { boneName = "c_eyebrow_full_r", rotationOffset = new Vector3(10, 0, 0) }
        };

        // Angry: furrowed brows, forward head
        angryExpression = new List<BoneAdjustment>
        {
            new BoneAdjustment { boneName = "c_eyebrow_full_l", rotationOffset = new Vector3(20, 0, 5) },
            new BoneAdjustment { boneName = "c_eyebrow_full_r", rotationOffset = new Vector3(20, 0, -5) }
        };

        // Surprised: raised brows, eyes wide
        surprisedExpression = new List<BoneAdjustment>
        {
            new BoneAdjustment { boneName = "c_eyebrow_full_l", rotationOffset = new Vector3(-25, 0, 0) },
            new BoneAdjustment { boneName = "c_eyebrow_full_r", rotationOffset = new Vector3(-25, 0, 0) }
        };

        // Confused: one brow up, one down
        confusedExpression = new List<BoneAdjustment>
        {
            new BoneAdjustment { boneName = "c_eyebrow_full_l", rotationOffset = new Vector3(-15, 0, 0) },
            new BoneAdjustment { boneName = "c_eyebrow_full_r", rotationOffset = new Vector3(10, 0, 0) }
        };
    }
}
