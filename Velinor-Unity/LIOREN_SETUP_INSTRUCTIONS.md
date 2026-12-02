# Lioren Character Setup Instructions for AI Implementation

## Objective
Create a plug-and-play prefab named "Lioren" that works with the existing 2.5D controller system (PlayerController2D5).

## Final Result
- **Prefab Location**: `Assets/Prefabs/Player_Lioren.prefab`
- **Can be dragged into any scene and immediately works with PlayerController2D5**
- **All components pre-configured and ready to use**

---

## STEP 1: Import FBX and Configure Avatar

### 1.1 Import FBX File
- Source file: `Assets/Graphics/Characters/Player_Lioren/VelinorRIG.fbx`
- **Action**: Import FBX into the same folder (it will auto-create .meta files)

### 1.2 Configure FBX Import Settings
Select the imported VelinorRIG.fbx in Unity and configure:

**Model Tab:**
- Scale Factor: 1.0
- Mesh Compression: Off

**Rig Tab:**
- Animation Type: **Humanoid**
- Avatar Definition: **Create From This Model**
- Optimize Game Objects: **FALSE** (need bone access)

**Configure Avatar:**
- After setting to Humanoid, click "Configure"
- Map Blender bones to Unity Humanoid bones:
  - Hips → Root bone
  - Spine → Spine
  - Chest → Chest
  - Neck → Neck
  - Head → Head
  - LeftArm → Left Upper Arm
  - LeftForeArm → Left Lower Arm
  - LeftHand → Left Hand
  - RightArm → Right Upper Arm
  - RightForeArm → Right Lower Arm
  - RightHand → Right Hand
  - LeftUpLeg → Left Upper Leg
  - LeftLeg → Left Lower Leg
  - LeftFoot → Left Foot
  - RightUpLeg → Right Upper Leg
  - RightLeg → Right Lower Leg
  - RightFoot → Right Foot
- Click "Done"

**Animation Tab:**
- Import Animation: **FALSE**
- Import AnimatedCustomProperties: FALSE

**Materials Tab:**
- Import Materials: **TRUE**
- Naming: By Texture
- Material Search: Local (Textures)

**Apply settings**

---

## STEP 2: Set Up Animator Controller

### 2.1 Create Animator Controller
- **Path**: `Assets/Animators/Lioren_Controller.controller`
- **Name**: `Lioren_Controller`

### 2.2 Add Animation Parameters
In the Animator Controller, create these **exact** parameters:
- `Speed` (Float) - Default: 0
- `Grounded` (Bool) - Default: true
- `MotionSpeed` (Float) - Default: 1.0

### 2.3 Create States and Transitions
Create three states in the Animator:

**State 1: Idle**
- Animation: Use StarterAssets Idle animation (or Lioren idle if available)
- Motion: Select the idle animation
- Transitions: 
  - To: Walk (Condition: `Speed` > 0.5)

**State 2: Walk**
- Animation: Use StarterAssets Walk animation
- Motion: Select walk animation
- Speed: 1.0
- Transitions:
  - To: Idle (Condition: `Speed` < 0.5)
  - To: Run (Condition: `Speed` > 4.0)

**State 3: Run**
- Animation: Use StarterAssets Run animation
- Motion: Select run animation
- Speed: 1.0
- Transitions:
  - To: Walk (Condition: `Speed` < 2.0)

### 2.4 Apply MotionSpeed Multiplier
- Select all states (Idle, Walk, Run)
- In each state, enable "Motion Time" multiplier
- Set multiplier source to `MotionSpeed` parameter

---

## STEP 3: Create Lioren Prefab with Components

### 3.1 Instantiate the Model in Scene
- Create a new empty scene or use existing test scene
- Drag VelinorRIG.fbx into the scene
- Create an empty GameObject named "Player_Lioren"
- Make the VelinorRIG mesh instance a child of Player_Lioren
- Adjust mesh position/rotation so it's centered and facing forward (Z-axis)

### 3.2 Add Required Components to Player_Lioren

**Add Component: Animator**
- Controller: Assign `Lioren_Controller`
- Avatar: Assign the Avatar generated from VelinorRIG import
- Apply Root Motion: **FALSE**
- Update Method: Normal
- Culling Mode: Always Animate

**Add Component: Capsule Collider**
- Radius: 0.4
- Height: 1.8
- Direction: Y-Axis
- Center: (0, 0.9, 0)
- Material: Default

**Add Component: Rigidbody**
- Mass: 1
- Drag: 0
- Angular Drag: 0.05
- Use Gravity: **FALSE**
- Is Kinematic: **TRUE**
- Gravity Scale: 1
- Collision Detection: Discrete

**Add Component: PlayerController2D5**
- Move Speed: 3
- Vertical Move Speed Multiplier: 0.6
- Min X: -10
- Max X: 10
- Min Y: -5
- Max Y: 5
- Min Scale: 0.5
- Max Scale: 1.5
- Scale Smoothing: 10
- Sprite Renderer: (Leave empty - this is for 3D now)

### 3.3 Configure Child Mesh
- Select the VelinorRIG mesh child
- Remove any SpriteRenderer components
- Ensure it has SkinnedMeshRenderer (should auto-exist from FBX import)
- Position: (0, 0, 0)
- Rotation: (0, 0, 0)
- Scale: (1, 1, 1)

### 3.4 Add Tag and Layer
- Select Player_Lioren GameObject
- Tag: Set to "Player"
- Layer: Set to "Default" (or your character layer)

---

## STEP 4: Configure Materials and Textures

### 4.1 Link Textures
- In the imported materials from VelinorRIG import, assign textures from:
  - `Assets/Graphics/Characters/Player_Lioren/textures/`
- Typical texture mappings:
  - Albedo/BaseColor → Character body texture
  - Normal Map → Normal texture (if exists)
  - Roughness/Metallic → As needed

### 4.2 Verify Materials on Mesh
- Select the SkinnedMeshRenderer on Player_Lioren
- Ensure all material slots are filled with proper materials
- No missing materials (pink debug material = issue)

---

## STEP 5: Create Prefab Asset

### 5.1 Save as Prefab
- With Player_Lioren selected in Hierarchy
- **Drag to**: `Assets/Prefabs/`
- Name the prefab: `Player_Lioren`
- This creates `Assets/Prefabs/Player_Lioren.prefab`

### 5.2 Verify Prefab
- Open the prefab in prefab editing mode
- Confirm all components are present and configured
- Run Test:
  - Create a new scene
  - Add a simple ground plane (Plane scaled 10x10)
  - Drag Player_Lioren prefab into scene
  - Press Play
  - **Expected**: WASD moves character, character scales based on Y position, 8-way facing works

---

## STEP 6: Test & Validate

### Test Checklist:
- [ ] Character imports without errors
- [ ] Animator plays idle animation in scene
- [ ] WASD movement works (PlayerController2D5 drives it)
- [ ] Character rotates to face direction correctly
- [ ] Character scales larger when moving down (lower Y), smaller when moving up (higher Y)
- [ ] MotionSpeed parameter varies animation speed correctly
- [ ] No missing materials (no pink)
- [ ] Collider allows collision with environment
- [ ] Prefab can be instantiated fresh from Project folder without issues

### Expected Behavior Match:
- Movement speed: 3 units/sec by default
- Depth scaling: 0.5x to 1.5x based on Y position (minY to maxY)
- Animation transitions: Smooth blend tree between Idle/Walk/Run
- Rotation: Face direction of movement

---

## Final Structure

```
Assets/
├── Graphics/Characters/Player_Lioren/
│   ├── VelinorRIG.fbx
│   ├── VelinorRIG.controller (auto-created)
│   ├── textures/
│   │   ├── [texture files]
│   └── 261127-Velinor.blend
├── Animators/
│   └── Lioren_Controller.controller
├── Prefabs/
│   └── Player_Lioren.prefab  ← DRAG THIS INTO SCENES
└── Scripts/
    └── [existing controllers unchanged]
```

---

## Troubleshooting

**Issue: Character doesn't move**
- Verify PlayerController2D5 is attached
- Check that Animator is assigned
- Ensure Input System is enabled (ENABLE_INPUT_SYSTEM define)

**Issue: Character doesn't animate**
- Verify Lioren_Controller is assigned to Animator
- Check animation states exist in controller
- Ensure transitions are properly configured

**Issue: Character won't scale with Y position**
- Verify PlayerController2D5 UpdateDepthScaling() is running
- Check minScale/maxScale values aren't equal
- Ensure currentPosition is updating correctly

**Issue: Materials look wrong/pink**
- Verify textures are in Assets/Graphics/Characters/Player_Lioren/textures/
- Check material import settings in FBX
- Manually assign textures to material slots

---

## Notes
- This setup mirrors the existing StarterAssets character system
- All animation parameters are compatible with PlayerController2D5
- Facial rig/hand rig bones are preserved but not actively driven (can be extended later)
- Coat rigging is maintained in the skeleton hierarchy
