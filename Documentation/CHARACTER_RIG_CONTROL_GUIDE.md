# Character Rig Control System - Setup & Usage Guide

This guide covers three powerful systems for controlling Lioren's character rig without needing Blender:

1. **Head & Eye Controller** - Realistic head tracking and blinking
2. **Bone Controller** - Full skeleton manipulation with Inspector sliders
3. **Animation Sequencer** - Record and save custom animation sequences

---

## Part 1: Head & Eye Controller

The `CharacterHeadEyeController` adds realistic head and eye movement to existing animations.

### Setup

1. Select the **Player_Lioren** prefab or character in the scene
2. Add the component: **Inspector → Add Component → Velinor > Character Head Eye Controller**
3. In the Inspector, assign bones to the following fields:
   - **Head Bone**: The main head transform (usually "Armature > Head" or similar)
   - **Neck Bone**: The neck transform (optional, for two-point head control)
   - **Left Eye Bone**: Left eye transform
   - **Right Eye Bone**: Right eye transform

### Configuration

**Head Tracking Settings:**
- **Head Tracking Intensity**: How much the head follows the target (0-1)
  - 0 = No head movement
  - 1 = Full rotation
- **Max Head Rotation X/Y/Z**: Maximum angles for each axis (degrees)
  - X: Up/Down (typically 45°)
  - Y: Left/Right (typically 60°)
  - Z: Tilt (typically 30°)
- **Head Tracking Smoothing**: Higher = smoother/slower head movement (0.1-5)

**Eye Tracking Settings:**
- **Eye Tracking Intensity**: How much eyes follow target (0-1)
- **Max Eye Rotation**: Maximum eye gaze angle in any direction
- **Eye Tracking Smoothing**: Smoothness of eye movement

**Blinking Settings:**
- **Enable Blinking**: Toggle automatic blinking
- **Blink Frequency**: How often to blink per minute (~4 is natural)
- **Blink Duration**: How long each blink takes (0.1-0.3 seconds)
- **Blink Amount**: Intensity of eyelid closure (-1 = full close)

### Usage at Runtime

```csharp
CharacterHeadEyeController headController = character.GetComponent<CharacterHeadEyeController>();

// Look at a specific position
headController.SetLookTarget(targetPosition);

// Look at another character/object
headController.LookAt(otherCharacter.transform);

// Reset to default looking position
headController.ResetToDefault();
```

### Tips

- **For Dialogue**: Call `SetLookTarget()` to make Lioren look at speaking characters
- **For Idle Animations**: Place the look target slightly in front of the character for natural resting gaze
- **For Combat**: Track the enemy position for realistic head tracking during fights
- **Blinking**: Adjust blink frequency between 2-6 for natural appearance. Too high looks nervous, too low looks creepy.

---

## Part 2: Bone Controller

The `CharacterBoneController` lets you manipulate every bone in the rig with Inspector sliders.

### Setup

1. Select the **Player_Lioren** prefab or character
2. Add the component: **Inspector → Add Component → Velinor > Character Bone Controller**
3. Click **"Auto-Detect Bones"** in the Inspector
   - This will scan the rig and organize all bones into groups:
     - Hands & Fingers
     - Arms & Shoulders
     - Legs & Feet
     - Spine & Torso
     - Head & Face
     - Clothing & Armor

### How to Use

**In the Inspector:**
1. Expand any group (Head & Face, Hands & Fingers, etc.)
2. Find the bone you want to control
3. Use the **X, Y, Z sliders** to rotate the bone
   - Each axis shows a slider for rotation in degrees
   - Min/Max values prevent unnatural rotations

**Keyboard Controls (Optional - Add to your Input Manager):**
You can expand this with keyboard shortcuts via script.

**Non-Destructive Workflow:**
- The bone rotations are applied **on top of** animations
- When you turn off "Apply Rotations", the character returns to normal animation
- Perfect for testing poses without breaking animations

### Common Tasks

**Task: Make Lioren look happy**
1. Expand "Head & Face" group
2. Find bones like "Eye.L" and "Eye.R"
3. Rotate them to make her eyes crinkle
4. Adjust "Mouth" or "Jaw" bones if available

**Task: Adjust hand position in an animation**
1. Expand "Hands & Fingers" group
2. Play the animation you want to adjust
3. Use sliders to fine-tune finger curl and hand positioning
4. Bones like "Finger1.L", "Finger2.L", etc. control individual fingers

**Task: Fix T-Pose or unnatural standing pose**
1. Click "Reset All" to start fresh
2. Adjust "Spine.001" or "Chest" for torso angle
3. Adjust "Shoulder.L" and "Shoulder.R" for arm positioning
4. Fine-tune legs with "UpLeg.L" and "UpLeg.R"

### Reset Options

- **Reset All**: Returns all bones to their initial pose
- **Reset Group**: Clears rotations for one category of bones
- **Reset Bone**: Clears rotation for a single bone

### Exporting Your Pose

After creating a perfect pose:

```csharp
CharacterBoneController controller = character.GetComponent<CharacterBoneController>();

// Save the current pose
var poseSnapshot = controller.CreatePoseSnapshot("HappyPose");

// Load a saved pose later
controller.LoadPoseSnapshot(poseSnapshot);
```

---

## Part 3: Animation Sequencer

The `AnimationSequencer` lets you record complex animation sequences by combining bone movements over time.

### Setup

1. Select the **Player_Lioren** prefab or character
2. Add the component: **Inspector → Add Component → Velinor > Animation Sequencer**
3. The sequencer automatically finds the `CharacterBoneController` on the same GameObject

### How to Create an Animation

**Step 1: Start Recording**
```csharp
AnimationSequencer sequencer = character.GetComponent<AnimationSequencer>();
sequencer.StartRecording("WaveAnimation");
```

**Step 2: Move Bones to Create Keyframes**
- Use the Bone Controller sliders to adjust bones
- Call `RecordKeyFrame()` at specific times

```csharp
// Set bone positions at time 0 (starting pose)
sequencer.RecordKeyFrame(0f);

// Wait 0.5 seconds, adjust bones
// (modify bone positions here)
sequencer.RecordKeyFrame(0.5f);

// Wait 1 second, adjust bones for the peak of the wave
// (modify bone positions here)
sequencer.RecordKeyFrame(1.0f);

// Return to rest position
// (modify bone positions here)
sequencer.RecordKeyFrame(1.5f);
```

**Step 3: Save the Sequence**
```csharp
sequencer.StopRecording();
```

### Workflow Example: Creating a "Wave" Animation

```csharp
var sequencer = character.GetComponent<AnimationSequencer>();
var controller = character.GetComponent<CharacterBoneController>();

// Start recording
sequencer.StartRecording("Wave");

// Frame 1: Rest position
controller.SetBoneRotation("UpArm.R", new Vector3(0, 0, -15));
controller.SetBoneRotation("Forearm.R", new Vector3(0, 0, -30));
sequencer.RecordKeyFrame(0f);

// Frame 2: Arm up
controller.SetBoneRotation("UpArm.R", new Vector3(45, 0, -15));
controller.SetBoneRotation("Forearm.R", new Vector3(0, 0, -30));
sequencer.RecordKeyFrame(0.3f);

// Frame 3: Wave motion
controller.SetBoneRotation("UpArm.R", new Vector3(45, 0, -15));
controller.SetBoneRotation("Forearm.R", new Vector3(-30, 0, -30));
sequencer.RecordKeyFrame(0.6f);

// Frame 4: Back to rest
controller.SetBoneRotation("UpArm.R", new Vector3(0, 0, -15));
controller.SetBoneRotation("Forearm.R", new Vector3(0, 0, -30));
sequencer.RecordKeyFrame(0.9f);

// Save the sequence
sequencer.StopRecording();
```

### Playing Sequences

```csharp
// Play a saved sequence
sequencer.PlaySequence("Wave");

// Pause/Resume
sequencer.PausePlayback();

// Stop completely
sequencer.StopPlayback();

// Adjust playback speed
sequencer.PlaybackSpeed = 1.5f; // 1.5x speed
```

### Advanced: Blending Poses

```csharp
var poseA = controller.CreatePoseSnapshot("RestPose");
var poseB = controller.CreatePoseSnapshot("AttackPose");

// Blend 50% between poses
controller.BlendPoses(poseA, poseB, 0.5f);
```

### Exporting to AnimationClips

Once you've created a sequence, export it as a Unity AnimationClip:

```csharp
AnimationClip clip = sequencer.ExportSequenceAsClip("Wave", saveToAssets: true);

// Now you can:
// 1. Use it in the Animator state machine
// 2. Play it with animator.SetTrigger()
// 3. Add it to animation transitions
```

The exported clip will be saved to `Assets/Animations/Generated/Wave.anim`

---

## Integration with Dialogue & Interactions

### Making Lioren Respond to NPCs

```csharp
public class DialogueController : MonoBehaviour
{
    private CharacterHeadEyeController headController;
    private CharacterBoneController boneController;
    private AnimationSequencer sequencer;

    private void Start()
    {
        headController = GetComponent<CharacterHeadEyeController>();
        boneController = GetComponent<CharacterBoneController>();
        sequencer = GetComponent<AnimationSequencer>();
    }

    public void RespondToNPC(Transform npcTransform, string responseType)
    {
        // Look at the NPC
        headController.LookAt(npcTransform);

        // Play appropriate response animation
        switch(responseType)
        {
            case "happy":
                sequencer.PlaySequence("HappyReaction");
                break;
            case "confused":
                sequencer.PlaySequence("ConfusedReaction");
                break;
            case "agreement":
                sequencer.PlaySequence("NodHeadAnimation");
                break;
        }
    }
}
```

### Combining Head & Eyes with Animations

The Head Eye Controller works **alongside** existing animations. It:
- Tracks eye movement independently
- Adds realistic blinking
- Applies head rotation as a procedural overlay

This means:
- Full-body animations keep playing normally
- Eyes + head track the target
- Blinking happens automatically
- All three systems (Head Eye + Bone Controller + Animation Sequencer) can work together

---

## Performance Considerations

- **Head Eye Controller**: Very lightweight (1 LateUpdate call + simple math)
- **Bone Controller**: O(bone count) each frame but efficient for 50-100 bones
- **Animation Sequencer**: Only active during playback, interpolates between poses

Disable unused components in Play mode if performance is a concern:
```csharp
headController.enabled = false;
boneController.enabled = false;
```

---

## Troubleshooting

**Issue: Bones not found**
- Ensure bones are children of the character (they're in the rig hierarchy)
- Check bone names match exactly (case-sensitive)
- Use Auto-Detect Bones to find the correct hierarchy

**Issue: Head moves too much/too little**
- Adjust "Head Tracking Intensity" (0-1 scale)
- Adjust "Max Head Rotation X/Y/Z" to limit movement

**Issue: Eyes look in wrong direction**
- Check if eye bones are oriented correctly in Blender
- Try inverting the rotation: `controller.SetBoneRotation("Eye", -currentRotation)`

**Issue: Animation Sequencer not interpolating smoothly**
- Ensure keyframes have enough time between them (at least 0.1 seconds)
- Use more keyframes for complex animations (every 0.2-0.3 seconds)

**Issue: Rotations feel jerky**
- Increase the "Smoothing" value in settings
- Reduce playback speed for more controlled motion

---

## Next Steps

1. **Start Simple**: Add the Head Eye Controller to test realistic head tracking
2. **Experiment**: Use Bone Controller sliders to create custom poses
3. **Animate**: Use Animation Sequencer to create short 1-2 second movements
4. **Integrate**: Wire sequences into your dialogue and interaction systems
5. **Polish**: Fine-tune timing and add more sequences as needed

For questions or issues, check the script comments for additional API documentation.
