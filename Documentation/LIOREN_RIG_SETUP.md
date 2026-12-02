# Lioren Rig Setup Guide - CharacterHeadEyeController

Your rig has an incredibly sophisticated bone structure. Here's how to set up the head/eye controller for it.

## Your Rig Structure (from the hierarchy you showed)

```
Lioren (Root)
├── c_eye_offset_l
│   └── c_eye_l              ← Use this for LEFT EYE
│       ├── c_eyelid_corner_01_l
│       ├── c_eyelid_corner_02_l
│       └── c_eyelid_bot_l   ← Use this for LEFT EYELID BOT
│           ├── c_eyelid_bot_01_l
│           ├── c_eyelid_bot_02_l
│           └── c_eyelid_bot_03_l
├── c_eye_offset_r
│   └── c_eye_r              ← Use this for RIGHT EYE
│       └── c_eyelid_bot_r   ← Use this for RIGHT EYELID BOT
├── c_eyelid_top_l           ← Use this for LEFT EYELID TOP
│   ├── c_eyelid_top_01_l
│   ├── c_eyelid_top_02_l
│   └── c_eyelid_top_03_l
├── c_eyelid_top_r           ← Use this for RIGHT EYELID TOP
│   ├── c_eyelid_top_01_r
│   ├── c_eyelid_top_02_r
│   └── c_eyelid_top_03_r
├── c_eyebrow_full_l         ← Optional: for eyebrow expressions
│   ├── c_eyebrow_01_l
│   └── c_eyebrow_01_end_l
└── c_eyebrow_full_r         ← Optional: for eyebrow expressions
    ├── c_eyebrow_01_r
    └── c_eyebrow_01_end_r
```

## Setup Steps

### Method 1: Auto-Detect (RECOMMENDED)

1. **Select Player_Lioren** in the scene
2. **Inspector → CharacterHeadEyeController**
3. **Click: "Auto-Detect Bones" button**
   - The script will automatically find all bones with the correct naming

✅ This should find everything correctly!

### Method 2: Manual Assignment (if auto-detect misses something)

1. Expand **CharacterHeadEyeController** in the Inspector
2. Assign the following bones:

**Main Head Bones:**
- **Head Bone**: Find "Head" or leave empty
- **Neck Bone**: Find "Neck" or leave empty

**Eye Direction Bones (for looking):**
- **Left Eye Bone**: `c_eye_l`
- **Right Eye Bone**: `c_eye_r`

**Eyelid Bones (for blinking):**
- **Left Eyelid Top**: `c_eyelid_top_l`
- **Left Eyelid Bottom**: `c_eyelid_bot_l`
- **Right Eyelid Top**: `c_eyelid_top_r`
- **Right Eyelid Bottom**: `c_eyelid_bot_r`

**Optional - Eyebrows:**
- **Left Eyebrow**: `c_eyebrow_full_l`
- **Right Eyebrow**: `c_eyebrow_full_r`

## Configuration

### Key Settings

**Head Tracking** (usually keep this OFF for animations)
```
Head Tracking Intensity: 0.0 ← Keep at 0 to let animations control head
```

**Eye Movement** (this is the good stuff)
```
Eye Tracking Intensity: 0.6  ← How much eyes follow target (0-1)
Max Eye Rotation: 35°        ← Clamp rotation to prevent weird angles
Eye Tracking Smoothing: 3.0  ← Smooth motion (3.0 = slow, 0.5 = snappy)
```

**Blinking** (this makes her alive!)
```
Enable Blinking: ON
Blink Frequency: 4           ← Times per minute (natural is 3-5)
Blink Duration: 0.15 sec     ← How long each blink takes
Blink Rotation Axis: -60     ← Closing angle (try -60 to -90)
Eyelid Rotation Axis: X      ← Which axis eyelids rotate on
```

## Recommended Settings (Starting Point)

Copy these exact values to get good results immediately:

| Setting | Value |
|---------|-------|
| Head Tracking Intensity | 0.0 |
| Eye Tracking Intensity | 0.6 |
| Max Eye Rotation | 35° |
| Eye Tracking Smoothing | 3.0 |
| Enable Blinking | ✓ |
| Blink Frequency | 4 |
| Blink Duration | 0.15 |
| Blink Rotation Axis | -60 |
| Eyelid Rotation Axis | X |
| Debug Mode | OFF |

## Testing

### Test 1: Eyes Follow Target
```
1. Play the scene
2. In Hierarchy, select any object
3. Script should make Lioren look at it automatically
```

### Test 2: Blinking
```
1. Play the scene
2. Watch Lioren's eyes
3. She should blink naturally every 10-15 seconds
4. Adjust Blink Frequency if too often/rare
```

### Test 3: Smooth Eye Movement
```
1. Play the scene
2. Move camera around
3. Eyes should follow smoothly (not jerky)
4. If jerky, increase Eye Tracking Smoothing
```

## Troubleshooting

### "Eyes are toggling on/off (flashing)"
**Solution**: Make sure you're using the EYELID bones for blinking, not the main eye bones
- ✅ Correct: c_eyelid_top_l, c_eyelid_bot_l
- ❌ Wrong: c_eye_l (this caused your issue)

### "Eyes look in wrong direction"
**Solution**: Check if eye bones are oriented differently
- Try changing Eye Tracking Intensity to 0.3 (less extreme)
- Or switch which bones are left/right

### "Blinking doesn't work"
**Solution**: 
- Make sure Eyelid bones are assigned
- Try changing Eyelid Rotation Axis from X to Y or Z
- Increase Blink Rotation Axis to -90 or decrease to -30

### "Blinking is too fast/slow"
**Solution**: Adjust Blink Frequency
- 2-3 = Relaxed (blinks rarely)
- 4-5 = Natural
- 6-8 = Alert/nervous

### "Eyes move too much/too little"
**Solution**: Adjust Eye Tracking Intensity
- 0.3 = Subtle eye movement
- 0.6 = Moderate (recommended)
- 1.0 = Extreme eye movement

### "Movement is too jerky"
**Solution**: Increase Eye Tracking Smoothing
- 1.0 = Very snappy (follows quickly)
- 3.0 = Smooth and natural
- 5.0 = Very slow and deliberate

## Runtime Control

You can control eye behavior from code:

```csharp
CharacterHeadEyeController headController = character.GetComponent<CharacterHeadEyeController>();

// Make Lioren look at something
headController.SetLookTarget(targetPosition);
headController.LookAt(npcTransform);

// Reset to look forward
headController.ResetToDefault();

// Enable/disable blinking
// (requires small code addition to expose the setting)
```

## Advanced: Why Your Rig Has This Structure

Your artist created a production-quality rig with:

✨ **Eye Offset Bones** (`c_eye_offset_l/r`)
- Allows precise eye position control
- Used for separate eye movement from head

✨ **Main Eye Bones** (`c_eye_l/r`)
- Controls where eyes are looking
- Rotates to change gaze direction

✨ **Dedicated Eyelid Bones** (top + bottom, subdivided)
- Professional approach for realistic blinking
- Each eyelid has multiple bones for subtle deformation
- Separated into top and bottom for natural motion
- Subdivisions allow complex closing animations

✨ **Eyebrow Bones** (multiple control points)
- Allows facial expressions
- Can express emotion independently of eyes

This is exactly what high-end game characters use!

## Next Steps

1. ✅ Click "Auto-Detect Bones"
2. ✅ Adjust Eye Tracking Intensity to taste (start at 0.6)
3. ✅ Play and watch her blink naturally
4. ✅ Adjust Blink Frequency if needed
5. ✅ Integrate `SetLookTarget()` into dialogue system

---

**You now have realistic, beautiful eye movement with proper blinking!** 🎉

The rig your artist gave you is incredible - this controller gets it working at its full potential.
