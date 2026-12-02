# LiorenCharacterAnimator - Quick Reference Cheat Sheet

## Setup Checklist

- [ ] Add `LiorenCharacterAnimator` component to Player_Lioren
- [ ] Assign or auto-detect components (Animator, HeadEyeController, BoneController, Sequencer)
- [ ] Create PlayerControls InputAction asset
- [ ] Add 9 character actions with keyboard bindings
- [ ] Assign PlayerControls to LiorenCharacterAnimator
- [ ] Test with keyboard controls (I, W, S, C, D, P, T, M, E)

## Keyboard Controls

| Key | Action | Animation |
|-----|--------|-----------|
| **I** | PlayIdleAnimation | Idle stance |
| **W** | PlayWalkAnimation | Walking |
| **S** | PlaySitAnimation | Sitting |
| **C** | PlayCodexAnimation | Holding codex device |
| **D** | PlayDismantleAnimation | Dismantling/crafting |
| **P** | PlayPickupAnimation | Picking up object |
| **T** | PlayTalkAnimation | Talking to NPC |
| **M** | ToggleCinematicMode | Enable/disable cinematic |
| **E** | ApplyExpression | Cycle expressions |

## Code Snippets

### Basic Animations

```csharp
// Get component
var animator = GetComponent<LiorenCharacterAnimator>();

// Play animations
animator.PlayIdleAnimation();
animator.PlayWalkAnimation(speed: 1.0f);
animator.PlaySitAnimation();
animator.PlayHoldingCodexAnimation();
animator.PlayDismantlingAnimation();
animator.PlayPickupAnimation();
animator.PlayLyingAnimation();
animator.PlayRunAnimation();
animator.PlayCrouchAnimation();
```

### Cinematic Animations

```csharp
// NPC interactions
animator.PlayTalkingToNPCAnimation(npc.transform);
animator.PlayListeningToNPCAnimation(npc.transform);
animator.PlaySpottingNPCAnimation(npc.transform);
animator.PlayApproachingNPCAnimation(npc.transform, speed: 1.0f);
```

### Expressions

```csharp
// Apply expressions
animator.ApplyExpression(ExpressionType.Happy);
animator.ApplyExpression(ExpressionType.Sad);
animator.ApplyExpression(ExpressionType.Angry);
animator.ApplyExpression(ExpressionType.Surprised);
animator.ApplyExpression(ExpressionType.Confused);
animator.ApplyExpression(ExpressionType.Neutral);

// Apply with animation
animator.PlayIdleAnimation(ExpressionType.Happy);
animator.PlaySitAnimation(ExpressionType.Determined);
```

### Cinematic Recording

```csharp
// Enter cinematic mode
animator.SetCinematicMode(true);

// Record sequence
animator.StartRecordingSequence("MyScene");
animator.PlayTalkingToNPCAnimation(npc.transform);
yield return new WaitForSeconds(2.0f);
animator.ApplyExpression(ExpressionType.Happy);
yield return new WaitForSeconds(1.0f);
animator.StopRecordingSequence("MyScene");

// Play back
animator.SetCinematicMode(false);
animator.PlayRecordedSequence("MyScene");
```

### State Queries

```csharp
// Check current state
AnimationState state = animator.GetCurrentState();
ExpressionType emotion = animator.GetCurrentExpression();
bool inDialogue = animator.IsInDialogue();

// Reset to default
animator.ResetToDefault();
```

## Expression Types

```csharp
ExpressionType.Neutral      // Default
ExpressionType.Happy        // Smile, raised brows
ExpressionType.Sad          // Frown, lowered brows
ExpressionType.Angry        // Furrowed brows, forward head
ExpressionType.Surprised    // Raised brows, wide eyes
ExpressionType.Confused     // Mixed brows, tilted head
ExpressionType.Thinking     // Contemplative look
ExpressionType.Exhausted    // Drooping features
ExpressionType.Determined   // Forward lean, focused
```

## Animation State Types

```csharp
AnimationState.Idle              // Standing still
AnimationState.Walking           // Normal movement
AnimationState.Running           // Fast movement
AnimationState.Sitting           // Seated pose
AnimationState.Lying             // Lying down
AnimationState.Crouching         // Crouched position
AnimationState.HoldingCodex      // Device inspection
AnimationState.Dismantling       // Hands-on work
AnimationState.PickingUp         // Taking object
AnimationState.TalkingToNPC      // Speaking gesture
AnimationState.ListeningToNPC    // Listening pose
AnimationState.SpottingNPC       // Surprised reaction
AnimationState.ApproachingNPC    // Walking toward NPC
AnimationState.Custom            // Custom animation
```

## Common Patterns

### NPC Greeting (Gameplay)
```csharp
animator.PlaySpottingNPCAnimation(npc.transform);
yield return new WaitForSeconds(1.0f);
animator.PlayApproachingNPCAnimation(npc.transform);
yield return new WaitForSeconds(2.0f);
animator.PlayTalkingToNPCAnimation(npc.transform);
```

### Cinematic Dialogue (Recording)
```csharp
animator.SetCinematicMode(true);
animator.SetDialogueMode(true);

animator.PlayListeningToNPCAnimation(npc.transform);
yield return new WaitForSeconds(3.0f);  // NPC speaks

animator.PlayTalkingToNPCAnimation(npc.transform);
animator.ApplyExpression(ExpressionType.Happy);
yield return new WaitForSeconds(2.0f);  // Player responds

animator.SetCinematicMode(false);
```

### Puzzle Interaction
```csharp
animator.PlayCrouchAnimation(ExpressionType.Determined);
yield return new WaitForSeconds(0.5f);

animator.PlayDismantlingAnimation();
puzzleUI.SetActive(true);

yield return new WaitUntil(() => puzzleUI.IsComplete);
animator.ResetToDefault();
```

### Device Inspection
```csharp
animator.PlayHoldingCodexAnimation();
yield return new WaitForSeconds(0.5f);

codexUI.SetActive(true);
yield return new WaitUntil(() => input.GetKeyDown(KeyCode.Escape));

codexUI.SetActive(false);
animator.ResetToDefault();
```

## Performance Tips

✅ **Reuse component reference**
```csharp
private LiorenCharacterAnimator animator;
void Start() { animator = GetComponent<LiorenCharacterAnimator>(); }
```

✅ **Cache NPC transforms**
```csharp
Transform npcTransform = npc.transform;
animator.PlayTalkingToNPCAnimation(npcTransform);
```

✅ **Use state queries for logic**
```csharp
if (animator.GetCurrentState() == AnimationState.Sitting)
{
    // Skip movement input
}
```

## Customization

### Edit Expression Presets (Inspector)

1. Select Player_Lioren
2. Inspector → LiorenCharacterAnimator
3. Expand any ExpressionType section
4. Add bones and rotation offsets
5. Example: Happy → c_eyebrow_full_l (rotation: -15, 0, 0)

### Add New Animation

1. Edit AnimationState enum
2. Add public method `PlayMyAnimation()`
3. Add to ApplyExpression switch (if needed)
4. Add InputAction binding (optional)
5. Done!

## Documentation Files

📄 **LIOREN_CHARACTER_ANIMATOR.md** - Complete guide with all animations and patterns

📄 **INPUT_ACTIONS_SETUP.md** - Input system configuration walkthrough

📄 **LIOREN_RIG_SETUP.md** - Rig-specific setup and troubleshooting

📄 **CHARACTER_CONTROL_QUICKSTART.md** - Original 5-minute setup guide

## Troubleshooting

| Issue | Solution |
|-------|----------|
| No animation plays | Check Animator component and states exist |
| Input not working | Verify InputActionAsset assigned and action names match |
| Eyes wrong in cinematic | Use `PlayTalkingToNPCAnimation(npcTransform)` |
| Expression doesn't show | Check bone names in presets and rotation values |
| Cinematic recording fails | Ensure Cinematic Mode enabled before recording |

## Need Help?

**For detailed info:**
- Animations: See LIOREN_CHARACTER_ANIMATOR.md
- Input Setup: See INPUT_ACTIONS_SETUP.md
- Rig Issues: See LIOREN_RIG_SETUP.md

**For code examples:**
- Scroll to "Common Patterns" section above
- Check script comments in LiorenCharacterAnimator.cs

---

**Save this page as your go-to reference!** 📌
