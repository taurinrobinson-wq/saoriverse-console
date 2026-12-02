# Character Rig Control - Quick Start (5 Minutes)

## Get Lioren Looking at Things (Immediately)

### Step 1: Add Head Eye Controller
1. Select **Player_Lioren** in your scene or prefab
2. Inspector → **Add Component** → Type: "CharacterHeadEyeController"
3. Assign bones in the Inspector:
   - **Head Bone**: Find "Head" or "Head.001" in your rig
   - **Neck Bone**: Find "Neck" or leave empty
   - **Left Eye Bone**: Find "Eye.L" or "EyeBone.L"
   - **Right Eye Bone**: Find "Eye.R" or "EyeBone.R"

### Step 2: Test It
Add this script to test:
```csharp
public class TestHeadController : MonoBehaviour {
    void Update() {
        CharacterHeadEyeController head = GetComponent<CharacterHeadEyeController>();
        
        // Make Lioren look at mouse position (3D space)
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        Vector3 targetPos = ray.origin + ray.direction * 10f;
        head.SetLookTarget(targetPos);
        
        // Or look at another character
        if (Input.GetKeyDown(KeyCode.T)) {
            head.LookAt(otherNPC.transform);
        }
    }
}
```

**Result:** Lioren's head and eyes follow your mouse!

---

## Adjust Poses Without Blender (5 More Minutes)

### Step 1: Add Bone Controller
1. Same character, add **CharacterBoneController** component
2. Click **"Auto-Detect Bones"** button
3. Expand the **Inspector panel** (you should see bone groups)

### Step 2: Try Rotating Bones
1. Expand **"Head & Face"** group
2. Find a bone like **"Eye.L"** or **"Mouth"**
3. Use the sliders to rotate X, Y, Z
4. **Watch in real-time** as the character's face changes!

### Step 3: Save a Pose
```csharp
CharacterBoneController controller = GetComponent<CharacterBoneController>();

// Create a snapshot of the current pose
var happyPose = controller.CreatePoseSnapshot("HappyExpression");

// Later, load it back
controller.LoadPoseSnapshot(happyPose);
```

**Result:** You can now adjust any bone position visually!

---

## Animate Without Animation Tools (Bonus)

### Quick Animation
```csharp
AnimationSequencer sequencer = GetComponent<AnimationSequencer>();
CharacterBoneController controller = GetComponent<CharacterBoneController>();

// Start recording
sequencer.StartRecording("SimpleNod");

// Frame 1: Look straight (0 seconds)
controller.SetBoneRotation("Head", new Vector3(0, 0, 0));
sequencer.RecordKeyFrame(0f);

// Frame 2: Look down (0.3 seconds)
controller.SetBoneRotation("Head", new Vector3(-15, 0, 0));
sequencer.RecordKeyFrame(0.3f);

// Frame 3: Back to straight (0.6 seconds)
controller.SetBoneRotation("Head", new Vector3(0, 0, 0));
sequencer.RecordKeyFrame(0.6f);

// Save it
sequencer.StopRecording();

// Play it anytime
sequencer.PlaySequence("SimpleNod");
```

**Result:** Lioren nods!

---

## In 5 More Minutes You Now Have:

✅ Realistic looking behavior (head follows characters)  
✅ Ability to adjust poses in Inspector  
✅ Custom animations without animation software  

---

## Common Inspector Settings

### Head Eye Controller - Start Here
- **Head Tracking Intensity**: Set to `0.5` for natural movement
- **Max Head Rotation Y**: `60` (left/right limit)
- **Enable Blinking**: `true` (adds life to character)

### Bone Controller
- Just adjust sliders! No magic settings needed
- Each bone shows X, Y, Z rotation sliders

### Animation Sequencer
- Record keyframes at **0.0s, 0.3s, 0.6s, 0.9s** for 1-second animations
- More keyframes = smoother motion

---

## Troubleshooting (2 Minutes)

**"Bones not found"**
→ Click Auto-Detect Bones again, make sure they're child of character

**"Head moves weird"**
→ Lower Head Tracking Intensity (try 0.3)

**"Eyes look in wrong direction"**
→ Make sure you assigned Left/Right Eye Bones (not swapped)

**"Animation stutters"**
→ Add more keyframes between poses (every 0.2 seconds instead of 0.5)

---

## Next: Read Full Guide

Once you're comfortable, see **CHARACTER_RIG_CONTROL_GUIDE.md** for:
- Full configuration options
- Advanced blending
- Exporting to AnimationClips
- Integration with dialogue systems
- Performance tips

---

**You're now ready to animate without leaving Unity!** 🎬
