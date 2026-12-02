# LiorenCharacterAnimator - Complete Animation Suite

Your custom master controller that ties everything together! This script gives you quick access to all character animation systems with a focus on cinematics and gameplay variety.

## What It Does

**LiorenCharacterAnimator** is your one-stop shop for:

✨ **Gameplay Animations** - Common actions
- Idle, Walking, Running
- Sitting, Lying Down, Crouching
- Holding Codex (device inspection)
- Dismantling (focused hand work)
- Picking up objects

🎬 **Cinematic Animations** - Story moments
- Talking to NPCs (with gestures)
- Listening to NPCs (attentive pose)
- Spotting NPCs (surprise reaction)
- Approaching NPCs (walking with eye contact)

😊 **Expression System** - Emotions on demand
- Neutral, Happy, Sad, Angry, Surprised, Confused
- Customizable bone adjustments
- Instant emotional changes during scenes

📹 **Cinematic Mode** - Recording animations
- Toggle recording for camera-ready sequences
- Save and playback recorded animations
- Dialogue integration for NPCs talking

## Setup

### Step 1: Add to Player_Lioren

1. **Select Player_Lioren** in Hierarchy
2. **Inspector → Add Component → LiorenCharacterAnimator**
3. Script auto-detects other components (or assign manually)

### Step 2: Assign Components (Optional - Auto-Detected)

The script will automatically find:
- ✅ **Animator** - Your character animator
- ✅ **CharacterHeadEyeController** - Eye movement system
- ✅ **CharacterBoneController** - Bone slider control
- ✅ **AnimationSequencer** - Animation recording

If any are missing, manually drag them from the scene.

### Step 3: Setup Input Actions (If Using Input System)

The script uses the New Input System with these actions:

```
Action Map: "Character"
  - PlayIdleAnimation        [Keyboard: I]
  - PlayWalkAnimation        [Keyboard: W]
  - PlaySitAnimation         [Keyboard: S]
  - PlayCodexAnimation       [Keyboard: C]
  - PlayDismantleAnimation   [Keyboard: D]
  - PlayPickupAnimation      [Keyboard: P]
  - PlayTalkAnimation        [Keyboard: T]
  - ToggleCinematicMode      [Keyboard: M]
  - ApplyExpression          [Keyboard: E]
```

If you don't have InputActions set up yet, see **INPUT_ACTIONS_SETUP.md**.

## Gameplay Animations

### Idle
```csharp
animator.PlayIdleAnimation();
animator.PlayIdleAnimation(ExpressionType.Happy);  // With expression
```

**Use When:** Character is standing still, waiting, or thinking

**Default Expression:** Neutral

### Walking
```csharp
animator.PlayWalkAnimation();
animator.PlayWalkAnimation(speed: 0.8f);  // Slow walk
animator.PlayWalkAnimation(speed: 1.5f);  // Brisk walk
```

**Use When:** Character moves through scene normally

**Speed Range:** 0.5 (slow) to 2.0 (fast)

### Running
```csharp
animator.PlayRunAnimation();
animator.PlayRunAnimation(speed: 2.0f);
```

**Use When:** Character urgently moves or escapes

**Speed Range:** 1.0 (normal run) to 3.0 (sprint)

### Sitting
```csharp
animator.PlaySitAnimation();
animator.PlaySitAnimation(ExpressionType.Thinking);
```

**Use When:** Character rests on chair, bench, or ground

**Expressions:** Works with any expression

### Lying Down
```csharp
animator.PlayLyingAnimation();
```

**Use When:** Character sleeps, rests, or is injured

**Note:** Cannot be combined with expressions

### Crouching
```csharp
animator.PlayCrouchAnimation();
animator.PlayCrouchAnimation(ExpressionType.Determined);
```

**Use When:** Character hides, sneaks, or prepares for action

### Holding Codex
```csharp
animator.PlayHoldingCodexAnimation();
```

**What It Does:**
- Raises arms to hold device
- Eyes focus on device (not camera)
- Ready to scan/inspect

**Use When:** Examining codex before displaying UI

**Integration:**
```csharp
// Open codex UI
animator.PlayHoldingCodexAnimation();
yield return new WaitForSeconds(0.5f);  // Animation startup
codexUI.SetActive(true);  // Show UI
```

### Dismantling
```csharp
animator.PlayDismantlingAnimation();
```

**What It Does:**
- Hands busy with detailed work
- Eyes look down at work
- Focused pose

**Use When:** Taking apart machines, crafting, assembling

### Picking Up Objects
```csharp
animator.PlayPickupAnimation();
```

**Use When:** Taking item from ground or surface

## Cinematic Animations

These are designed for story moments and trigger-based scenes.

### Talking to NPC
```csharp
// Gesture while talking
animator.PlayTalkingToNPCAnimation(npc.transform);

// Just play gesture without specific NPC
animator.PlayTalkingToNPCAnimation();
```

**What It Does:**
- Gesture animation (hands/arms)
- Looks at NPC
- If in Cinematic + Dialogue mode, marks as "speaking"

**Use When:**
- Player is narrating a moment
- Reading dialogue aloud
- Recording cinematic dialogue

### Listening to NPC
```csharp
animator.PlayListeningToNPCAnimation(npcTransform);
```

**What It Does:**
- Attentive pose (listening posture)
- Looks at NPC
- If in Cinematic + Dialogue mode, marks as "listening"

**Use When:**
- NPC is speaking their lines
- Recording dialogue responses

### Spotting NPC
```csharp
animator.PlaySpottingNPCAnimation(npcTransform);
```

**What It Does:**
- Surprise reaction animation
- Applies "Surprised" expression automatically
- Eyes snap to look at NPC

**Use When:**
- Player discovers NPC unexpectedly
- Dramatic first encounter
- Trigger-based reactions

**Example:**
```csharp
// In a trigger zone
void OnTriggerEnter(Collider other)
{
    if (other.CompareTag("ImportantNPC"))
    {
        animator.PlaySpottingNPCAnimation(other.transform);
        // Then transition to dialogue/approach
    }
}
```

### Approaching NPC
```csharp
animator.PlayApproachingNPCAnimation(npcTransform);
animator.PlayApproachingNPCAnimation(npcTransform, speed: 1.5f);  // Faster approach
```

**What It Does:**
- Walking animation toward NPC
- Eyes maintain contact with NPC
- Body language shows intention

**Use When:**
- Cinematic approach during dialogue
- Meeting point for NPCs
- Story progression animations

**Complete Cinematic Sequence Example:**
```csharp
// Spot NPC from distance
animator.PlaySpottingNPCAnimation(npc.transform);
yield return new WaitForSeconds(1.0f);  // Reaction time

// Approach NPC
animator.PlayApproachingNPCAnimation(npc.transform);
// (Move character toward NPC simultaneously)
yield return new WaitForSeconds(2.0f);  // Approach duration

// Stop and talk
animator.PlayTalkingToNPCAnimation(npc.transform);
yield return new WaitForSeconds(0.5f);

// Start dialogue
dialogueManager.StartDialogue(npc);
```

## Expression System

Apply facial expressions instantly to any animation.

### Available Expressions

| Expression | Animation | Use When |
|-----------|-----------|----------|
| **Neutral** | Relaxed face | Default, thinking |
| **Happy** | Raised eyebrows | Content, amused, positive |
| **Sad** | Lowered eyebrows | Upset, disappointed, mourning |
| **Angry** | Furrowed brows | Determined, confrontational, frustrated |
| **Surprised** | Raised brows, wide eyes | Shocked, discovered something |
| **Confused** | Mixed brows | Puzzled, uncertain, lost |

### Applying Expressions

```csharp
// Apply to current animation
animator.ApplyExpression(ExpressionType.Happy);

// Apply with specific animation
animator.PlayIdleAnimation(ExpressionType.Determined);
animator.PlaySitAnimation(ExpressionType.Thinking);

// Cycle through expressions (keyboard E by default)
// Calls next expression each time
```

### Customize Expressions

Edit in Inspector under **Expression Presets**:

1. **Select Player_Lioren**
2. **Inspector → LiorenCharacterAnimator**
3. Expand **Happy Expression** (or any expression)
4. Add bones and rotation offsets:

```
Happy Expression
  Element 0
    Bone Name: c_eyebrow_full_l
    Rotation: X=-15, Y=0, Z=0
  Element 1
    Bone Name: c_eyebrow_full_r
    Rotation: X=-15, Y=0, Z=0
```

**Common Bones for Expressions:**
- `c_eyebrow_full_l` / `c_eyebrow_full_r` - Main expression
- `c_eyelid_top_l` / `c_eyelid_top_r` - Eye opening
- Head bones - Head tilt
- Mouth bones (if available) - Smile/frown

## Cinematic Mode

Record camera-ready animations for in-game cinematics.

### Toggle Cinematic Mode

```csharp
// From code
animator.SetCinematicMode(true);

// From Input (default: M key)
// Press M to toggle
```

**What Changes:**
- ✅ Head/eye controller disabled (no auto-movement)
- ✅ Bone controller disabled (no slider interference)
- ✅ Manual pose control enabled
- ✅ Ready for recording sequences

### Recording a Cinematic Sequence

```csharp
// 1. Enter cinematic mode
animator.SetCinematicMode(true);

// 2. Position character and camera

// 3. Start recording
animator.StartRecordingSequence("MyAnimationName");

// 4. Play animations and adjust over time
yield return new WaitForSeconds(1.0f);
animator.PlayTalkingToNPCAnimation(npc.transform);

yield return new WaitForSeconds(2.0f);
animator.ApplyExpression(ExpressionType.Happy);

yield return new WaitForSeconds(1.0f);

// 5. Stop recording and save
animator.StopRecordingSequence("MyAnimationName");
```

### Playback Recorded Sequences

```csharp
// Play anytime in gameplay
animator.PlayRecordedSequence("MyAnimationName");

// Or use in dialogue/triggers
StartDialogueEvent += () => animator.PlayRecordedSequence("DialogueApproach");
```

### Dialogue Mode

Enable character voice/dialogue during recording:

```csharp
animator.SetDialogueMode(true);  // Enable dialogue playback
```

**Use For:**
- Recording cinematic dialogue
- Pre-recorded character voice lines
- NPCs speaking with animations

## State Tracking

Query animation state at any time:

```csharp
// Get current state
AnimationState current = animator.GetCurrentState();
if (current == AnimationState.TalkingToNPC)
{
    // Handle dialogue interruption, etc.
}

// Get current expression
ExpressionType emotion = animator.GetCurrentExpression();

// Check if in dialogue
if (animator.IsInDialogue())
{
    // Skip input, show dialogue UI, etc.
}
```

## Reset Character

Return to default state:

```csharp
animator.ResetToDefault();
// - Plays idle animation
// - Applies neutral expression
// - Resets head/eye controller
// - Clears dialogue state
```

## Common Usage Patterns

### Pattern 1: Simple Gameplay Loop

```csharp
// Player exploration
animator.PlayIdleAnimation();
animator.PlayWalkAnimation(speed);

// See NPC
animator.PlaySpottingNPCAnimation(npc.transform);

// Approach and talk
animator.PlayApproachingNPCAnimation(npc.transform);
yield return MoveCharacterToNPC(npc);

animator.PlayTalkingToNPCAnimation(npc.transform);
dialogueManager.StartDialogue(npc);
```

### Pattern 2: Interactive Cinematic

```csharp
// Record a memorable moment
animator.SetCinematicMode(true);
cameraController.PlayCinematicCamera();

animator.StartRecordingSequence("FirstMeeting");

animator.PlaySpottingNPCAnimation(stranger.transform);
yield return new WaitForSeconds(1.0f);

animator.PlayApproachingNPCAnimation(stranger.transform);
yield return new WaitForSeconds(2.0f);

animator.PlayTalkingToNPCAnimation(stranger.transform);
animator.ApplyExpression(ExpressionType.Happy);
yield return new WaitForSeconds(1.0f);

animator.StopRecordingSequence("FirstMeeting");

animator.SetCinematicMode(false);  // Resume normal play
```

### Pattern 3: Puzzle/Interaction

```csharp
void InteractWithMachine()
{
    animator.PlayCrouchAnimation(ExpressionType.Determined);
    yield return new WaitForSeconds(0.5f);
    
    animator.PlayDismantlingAnimation();
    
    // Show puzzle UI
    puzzleUI.SetActive(true);
    
    // Wait for puzzle completion
    yield return new WaitUntil(() => puzzleUI.IsComplete);
    
    // Reset
    animator.ResetToDefault();
}
```

### Pattern 4: Emotion Reactions

```csharp
void ReactToNews(bool isGood)
{
    var emotion = isGood ? ExpressionType.Happy : ExpressionType.Sad;
    
    if (isGood)
    {
        animator.PlayIdleAnimation(emotion);
        audioManager.PlayVoiceLine("excited_reaction");
    }
    else
    {
        animator.PlaySitAnimation(emotion);
        audioManager.PlayVoiceLine("sad_reaction");
    }
}
```

## Tips & Tricks

💡 **Smooth Transitions:** Animations auto-transition over 0.3 seconds for smooth feel

💡 **Expression Timing:** Apply expressions right before playing animations for instant effect

💡 **Cinematic Power:** Use Cinematic Mode + AnimationSequencer for pre-recorded cutscenes

💡 **NPC Interaction:** Always pass NPC transform to cinematic animations for proper eye contact

💡 **Testing:** Use Inspector to trigger animations without code - great for previewing

💡 **Customization:** Edit expression presets in Inspector for unique emotions

## Troubleshooting

### "Animation doesn't play"
**Check:**
- Is Animator component attached?
- Do animation states exist in Animator Controller?
- Are parameters named correctly? (Idle, Walk, Sit, etc.)

### "Eyes are wrong in cinematic"
**Solution:**
- Use `PlayTalkingToNPCAnimation(npcTransform)` to ensure eye contact
- Manually adjust with CharacterHeadEyeController if needed

### "Expression doesn't show"
**Check:**
- Are eyebrow/face bones assigned in presets?
- Are bone rotations too small? Try larger values
- Verify bone names match your rig

### "Cinematic recording not working"
**Check:**
- Is Cinematic Mode enabled?
- Do you have AnimationSequencer component?
- Are you calling `StopRecordingSequence()` after `StartRecordingSequence()`?

## Advanced: Creating Custom Animations

Want to add more animations? Easy!

### Add New Animation Type

1. **Edit LiorenCharacterAnimator.cs**
2. Add to `AnimationState` enum:
```csharp
public enum AnimationState
{
    // ... existing states ...
    Dancing,
    Celebrating,
    Custom
}
```

3. Add method:
```csharp
public void PlayDancingAnimation()
{
    TransitionToState(AnimationState.Dancing);
    if (characterAnimator != null)
        characterAnimator.SetTrigger("Dance");
}
```

4. Add Input binding (optional)
5. Done! Call `animator.PlayDancingAnimation()` anytime

### Add New Expression Type

1. Add to `ExpressionType` enum:
```csharp
public enum ExpressionType
{
    // ... existing types ...
    Exhausted,
    Custom
}
```

2. Add preset in `InitializeDefaultExpressions()`:
```csharp
// Exhausted: drooping features
exhaustedExpression = new List<BoneAdjustment>
{
    new BoneAdjustment { boneName = "c_eyebrow_full_l", rotationOffset = new Vector3(5, 0, 0) },
    new BoneAdjustment { boneName = "c_eyebrow_full_r", rotationOffset = new Vector3(5, 0, 0) }
};
```

3. Add to ApplyExpression switch:
```csharp
ExpressionType.Exhausted => exhaustedExpression,
```

4. Done! Apply with `animator.ApplyExpression(ExpressionType.Exhausted)`

---

**You now have a complete animation suite for all your character needs!** 🎉

Next: Set up Input Actions for keyboard/gamepad control → See **INPUT_ACTIONS_SETUP.md**
