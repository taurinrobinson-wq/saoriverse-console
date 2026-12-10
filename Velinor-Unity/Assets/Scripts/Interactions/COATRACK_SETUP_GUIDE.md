# Coat Rack Assembly System - Setup Guide

## Overview
This system allows the player (Lioren) to assemble a 3D coat rack in Tala's Room through a tabletop interface, place it in the room, and hang/wear her coat on it. The coat state persists across scene transitions.

## Component Architecture

### 1. **CoatRackAssembler** (Main Controller)
- Manages the entire assembly sequence
- Tracks parts and connections
- Controls assembly stages
- Coordinates animations

**Key Features:**
- 4 assembly stages (Bottom Base → Bottom Elbows → Top Assembly → Long Pipe)
- Part connection validation
- State progression system

### 2. **CoatRackPart** (Individual 3D Part)
- Represents each physical piece (pipes, connectors, elbows)
- Rim glow highlight system (3D equivalent to NPC highlight)
- Attachment animation (screwing/threading motion)
- Selection/highlighting states

**Highlight Colors:**
- **Selection Glow (Yellow)**: When player selects the part
- **Attachment Glow (Cyan)**: When this part is a valid connection target
- **Clear**: Default state

### 3. **CoatRackAssemblyUI** (Tabletop Interface)
- Displays 15 parts in grid layout
- Shows stage name and instructions
- "Attach" button activates when part selected
- Transitions to placement mode on completion

### 4. **CoatRackPlacer** (Placement System)
- Mouse-based positioning in 3D space
- Real-time preview as player moves mouse
- Confirm/Reposition buttons
- Saves final position

### 5. **CoatRackInteraction** (Post-Placement)
- Handles coat hanging/wearing toggle
- Manages player coat visibility states
- Persists clothing state across scenes
- Shows contextual prompts

### 6. **CoatRackAssemblyTrigger** (Entry Point)
- Proximity detector for TalasRoom right side
- Shows "Press E to Use Assembler" prompt
- Initiates assembly sequence

---

## Setup Instructions

### Step 1: Import Models and Create Hierarchy

Create this hierarchy in TalasRoom.unity:

```
CoatRackAssembler (Root GameObject)
├── CoatRackVisuals (Parent for all parts)
│   ├── Short_Pipe_1 (Model)
│   ├── Short_Pipe_2 (Model)
│   ├── Short_Pipe_3 (Model)
│   ├── Short_Pipe_4 (Model)
│   ├── Elbow_1 (Model)
│   ├── Elbow_2 (Model)
│   ├── Elbow_3 (Model)
│   ├── Elbow_4 (Model)
│   ├── Elbow_5 (Model)
│   ├── Elbow_6 (Model)
│   ├── Six_Way_Connector (Model)
│   ├── Long_Pipe (Model)
│   ├── Medium_Pipe_1 (Model)
│   ├── Medium_Pipe_2 (Model)
│   └── T_Connector (Model)
├── AssemblyUICanvas (Canvas for tabletop interface)
├── PlacementUICanvas (Canvas for placement mode)
└── CoatRackTrigger (Collider trigger)
```

### Step 2: Configure Each Part

For each CoatRackPart model:

1. Add **CoatRackPart.cs** component
2. Set **Part ID** (must match names above)
3. Assign **Renderer** (MeshRenderer)
4. Add a **Light** for rim glow:
   - Point light
   - Initial intensity: 1.0
   - Range: 5-10
   - Start disabled
5. Create a **Material with Emission**:
   - Duplicate standard material
   - Enable emission
   - Set initial emission to low value
   - Assign to part renderer

### Step 3: Setup Assembler

Create GameObject "CoatRackAssembler":

1. Add **CoatRackAssembler.cs** component
2. Drag all 15 part objects into **All Parts** array
3. Create a child empty GameObject named "CoatRackVisuals" for assembly root
4. Assign references:
   - **Assembly UI** → CoatRackAssemblyUI component
   - **Placer** → CoatRackPlacer component
   - **Coat Rack Root** → CoatRackVisuals transform

### Step 4: Create Assembly UI Canvas

Create Canvas named "AssemblyUICanvas":

```
AssemblyUICanvas (Canvas - Overlay mode)
├── TabletopBackground (Image)
├── StageNameText (TextMeshPro)
├── InstructionsText (TextMeshPro)
├── PartsGridLayout (GridLayoutGroup)
│   └── PartButtonPrefab (Button with TextMeshPro)
├── AttachButton (Button)
└── PlacementButton (Button)
```

Configure:
- Canvas Scaler: Scale with screen size
- GridLayoutGroup: 5 columns, 3 rows
- Button prefab: 100x100 size

### Step 5: Create Placement UI Canvas

Create Canvas named "PlacementUICanvas":

```
PlacementUICanvas (Canvas - Overlay mode)
├── InstructionsText (TextMeshPro - centered top)
├── HorizontalLayout
│   ├── ConfirmButton (Button)
│   └── RepositionButton (Button)
```

### Step 6: Create Assembly Trigger

Create empty GameObject on right side of TalasRoom:

1. Add **BoxCollider** (set as trigger)
2. Add **CoatRackAssemblyTrigger.cs**
3. Set proximity range: 3
4. Assign:
   - **Assembler** → CoatRackAssembler instance
   - **Notification Manager** → FindAnyObjectByType (or assign from scene)

### Step 7: Modify Player Character Setup

In PlayerCharacterSetup or player prefab, ensure coat is properly organized:

```
Player
├── Mesh
│   ├── Body
│   ├── Head
│   └── Coat (SkinnedMeshRenderer - this will be toggled)
```

The script looks for:
- `transform.Find("Mesh/Coat")` 
- Fallback: `transform.Find("CoatMesh")`

---

## Assembly Flow

### Stage 1: Bottom Assembly
- Select Short_Pipe 1 → Six_Way_Connector highlights
- Click Attach → Animation plays
- Repeat for Short_Pipe 2, 3, 4
- Once all 4 connected, stage complete

### Stage 2: Bottom Elbows
- Select Elbow_1 → Short_Pipe_1 highlights
- Click Attach → Animation plays
- Repeat for Elbow 2, 3, 4
- Once all connected, stage complete

### Stage 3: Top Assembly
- Select Medium_Pipe_1 → T_Connector highlights
- Attach, repeat for Pipe 2, then both Elbows
- All 5 parts must be connected

### Stage 4: Long Pipe
- Select Long_Pipe → T_Connector highlights
- Attach → Animation plays
- Assembly complete, transition to placement

---

## Placement Mode

1. Canvas shows "Click 'Place' to position coat rack"
2. User moves mouse to position
3. Left-click to show Confirm/Reposition buttons
4. Confirm locks position, makes it interactable
5. Reposition allows repositioning before confirming

**Position saved to:**
- PlayerPrefs: "CoatRackPosition"
- Profile data: game flags

---

## Coat Persistence System

### States
- **Worn**: Coat visible on player, removed from rack
- **Hung**: Coat on rack, removed from player

### Persistence Method
1. **Short-term**: PlayerPrefs (same session)
   - `CoatState_IsHung`: 0 or 1
   - `CoatState_LastScene`: Scene name

2. **Long-term**: ProfileData (save game)
   - Custom flag: `player_coat_hung`
   - Loaded on scene transition

### Cross-Scene Behavior
- When entering new scene: Check ProfileData
- If `player_coat_hung` is true:
  - Player coat disabled
  - Coat on rack enabled (if rack exists in scene)
- If false:
  - Player coat enabled
  - Coat on rack disabled

---

## Animation System

### Attachment Animation
- **Duration**: 1.5 seconds (configurable)
- **Motion**: 
  - Linear movement to connection point
  - 3x full rotation (threading effect)
  - EaseInOut easing curve
- **Part**: Moves into place, disappears into target

### Visual Feedback During Assembly
- Selected part: Yellow rim glow
- Target part: Cyan rim glow, light activated
- Finished part: Glow fades, part locked in position

---

## UI Text Strings

### Assembly Mode
- "Select a part to attach"
- "Selected: [PartName]. Click 'Attach' to connect"
- "Attaching..."
- "Connect the short pipes to the six-way connector"
- "Connect elbow joints to complete the base legs"
- "Build the top assembly with medium pipes and T-connector"
- "Connect the long pipe to complete the coat rack"

### Placement Mode
- "Move mouse to position coat rack. Left-click to confirm placement"
- "Confirm or reposition the coat rack"

### Interaction Prompts
- "Press E to use Assembler for Coat Rack" (trigger zone)
- "Press E to hang up coat" (when wearing)
- "Press E to wear coat" (when hung)
- "Coat hung up" (notification)
- "Coat equipped" (notification)

---

## Troubleshooting

**Issue**: Parts not highlighting correctly
- Check that CoatRackPart has correct Renderer assigned
- Verify glow material has _EmissionColor property
- Ensure Light component is on each part

**Issue**: Animations not playing smoothly
- Verify attachment animation duration (1.5s default)
- Check easing curve is properly configured
- Ensure parts have colliders disabled during animation

**Issue**: Coat state not persisting
- Verify ProfileManager exists and is accessible
- Check that FlagEntry is properly saved to ProfileData
- Ensure scene transition doesn't clear PlayerPrefs

**Issue**: UI buttons not responding
- Verify Canvas has GraphicRaycaster component
- Check Event System exists in scene
- Ensure buttons are not marked as "disabled"

---

## Customization Points

### Part Attachment Speeds
In CoatRackPart.cs:
```csharp
[SerializeField] private float attachmentAnimationDuration = 1.5f;
```

### Glow Intensity
In CoatRackPart.cs:
```csharp
[SerializeField] private float glowIntensity = 2.0f;
```

### Proximity Range
In CoatRackAssemblyTrigger.cs:
```csharp
[SerializeField] private float proximityRange = 3f;
```

### Stage Definitions
Modify `InitializeAssemblyStages()` in CoatRackAssembler.cs to add/remove stages or connections.

---

## Performance Considerations

- Parts use material instances to avoid affecting other objects
- Glow lights are disabled until highlight activated
- UI only creates buttons for current stage (memory efficient)
- Coat state uses lightweight flag system in ProfileData

---

## Integration Notes

- Requires NotificationManager in scene (for prompts)
- Requires ProfileManager for persistent saves
- Requires PlayerController2D5 for player reference
- Uses existing rim glow pattern from MachinePulseGlow.cs
- Integrates with existing PersistenceData system
