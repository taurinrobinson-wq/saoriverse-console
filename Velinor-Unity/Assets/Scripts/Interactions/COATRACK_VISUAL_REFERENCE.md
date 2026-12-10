# Coat Rack Assembly - Visual Reference

## Assembly Stages Overview

### STAGE 1: BOTTOM ASSEMBLY
```
    ┌─────────────────┐
    │  Six-Way        │
    │  Connector      │
    └────┬────┬────┬──┘
         │    │    │
      ┌──┘    │    │
      │       │    │
   Pipe1   Pipe2 Pipe3  Pipe4

Target: All 4 short pipes connected to central hub
```

### STAGE 2: BOTTOM ELBOWS
```
    ┌─────────────────┐
    │  Six-Way        │
    │  Connector      │
    └────┬────┬────┬──┘
         │    │    │
      ┌──┘    │    │  └───┐
      │       │    │      │
   Pipe1   Pipe2 Pipe3  Pipe4
      │       │    │      │
    Elbow1 Elbow2 Elbow3 Elbow4

Target: Elbows at ends of each leg for base support
```

### STAGE 3: TOP ASSEMBLY
```
  Elbow5─Pipe1─T─Pipe2─Elbow6
              │
            (center)

(Built separately, then connected to vertical support)
```

### STAGE 4: COMPLETE
```
        ┌──────┐
      Elbow5─Pipe1─T─Pipe2─Elbow6
              │
           LongPipe  ← Connects here
              │
         ┌────┴────┐
       Elbow1  Elbow2
         │      │
      Pipe1   Pipe2  Pipe3─Pipe4
         │      │      │      │
         └──────┴──────┴──────┘
              Connector
         Elbow3   Elbow4
```

---

## UI State Machine

```
START
  │
  ├─→ PROXIMITY CHECK ───→ Show "Press E" Prompt
  │       ↑                    │
  │       └────────────────────┘ (Player moves away)
  │
  └─→ [E pressed] ───→ ASSEMBLY UI OPENS
                           │
                           ├─→ STAGE 1 (Pipes to Hub)
                           │      │
                           │      ├─ Select Part (Yellow Glow)
                           │      ├─ Target Highlights (Cyan Glow)
                           │      ├─ Click Attach
                           │      └─ Animation Plays
                           │      (Repeat 4x)
                           │
                           ├─→ STAGE 2 (Elbows to Pipes)
                           │      │
                           │      └─ [Same flow as Stage 1]
                           │      (Repeat 4x)
                           │
                           ├─→ STAGE 3 (Top Assembly)
                           │      │
                           │      └─ [Same flow, 5 parts]
                           │
                           ├─→ STAGE 4 (Long Pipe)
                           │      │
                           │      └─ [Final connection]
                           │
                           └─→ ASSEMBLY COMPLETE
                                  │
                                  └─→ PLACEMENT MODE
                                      │
                                      ├─ Move Mouse → Real-time Preview
                                      ├─ Left Click → Show Confirm Buttons
                                      ├─ Confirm → Lock in Place
                                      │
                                      └─→ PLACEMENT COMPLETE
                                          └─→ Coat Rack Interactive
                                              │
                                              └─→ "Press E to Hang Coat"
```

---

## Highlighting System

### Selection State (Yellow Glow)
```
When player selects a part:
  ✓ Part material: Bright yellow emission
  ✓ Rim light: Activated with yellow color
  ✓ Light intensity: 1.0 (normalized)
  ✓ Duration: Until new selection or attachment
```

### Attachment Target State (Cyan Glow)
```
When part is a valid connection target:
  ✓ Part material: Bright cyan emission
  ✓ Rim light: Activated with cyan color
  ✓ Light intensity: 1.5 (more prominent)
  ✓ Duration: Until attachment complete or new selection
```

### Default State (Off)
```
When part is not interacting:
  ✓ Part material: Original emission (minimal/off)
  ✓ Rim light: Deactivated
  ✓ Light intensity: 0.0
```

---

## Persistence Flow

```
SESSION 1:
  Player enters TalasRoom
    ↓
  Assembles coat rack
    ↓
  Places coat rack in room
    ↓
  Hangs coat (playerCoat disabled, coatOnRack enabled)
    ↓
  ProfileData: { player_coat_hung: true }
    ↓
  Player travels to Market
    ↓
  Market scene loads
    └─→ Check ProfileData
        └─→ player_coat_hung = true
            └─→ Keep coat hidden on player

SESSION 2 (Load Game):
  Load save file
    ↓
  ProfileData restored: { player_coat_hung: true }
    ↓
  Player enters any scene
    ↓
  Scene loads
    └─→ Check ProfileData
        └─→ player_coat_hung = true
            └─→ Keep coat state consistent

WEAR COAT:
  Player near TalasRoom rack
    ↓
  "Press E to wear coat"
    ↓
  Player presses E
    ↓
  profileData: { player_coat_hung: false }
    ↓
  playerCoat enabled, coatOnRack disabled
    ↓
  Player travels → Coat visible everywhere
```

---

## Part ID Naming Convention

```
BOTTOM ASSEMBLY
├─ Short_Pipe_1    (front-left leg)
├─ Short_Pipe_2    (front-right leg)
├─ Short_Pipe_3    (back-right leg)
├─ Short_Pipe_4    (back-left leg)
├─ Elbow_1         (bottom of Pipe_1)
├─ Elbow_2         (bottom of Pipe_2)
├─ Elbow_3         (bottom of Pipe_3)
├─ Elbow_4         (bottom of Pipe_4)
└─ Six_Way_Connector (central hub)

TOP ASSEMBLY
├─ Medium_Pipe_1   (left side of T)
├─ Medium_Pipe_2   (right side of T)
├─ T_Connector     (top center hub)
├─ Elbow_5         (top-left corner)
└─ Elbow_6         (top-right corner)

VERTICAL
└─ Long_Pipe       (main support spine)
```

---

## Animation Timeline

### Attachment Animation (1.5s)

```
Time: 0.0s ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ 1.5s
      │                                           │
      Start Position                           End Position
      
      ├─ Position: Linear interpolation
      │  ├─ 0.0s: Part at starting position
      │  ├─ 0.75s: Part halfway to target
      │  └─ 1.5s: Part at target position
      │
      ├─ Rotation: Screwing motion
      │  ├─ 0.0s: Original rotation (0°)
      │  ├─ 0.5s: 180° rotation (1.5 full turns)
      │  ├─ 1.0s: 360° rotation (3 full turns)
      │  └─ 1.5s: Final rotation aligned
      │
      └─ Easing: EaseInOut curve
         ├─ 0-0.5s: Accelerating (ease-in)
         └─ 0.5-1.5s: Decelerating (ease-out)
```

---

## Proximity Detection

```
Player Position vs Trigger Zone:

      ZONE (3m radius)
      
      ┌─────────────────┐
      │                 │
      │    Assembly     │  ← Detection happens
      │    Trigger      │     when distance < 3m
      │                 │
      └─────────────────┘
            ↓ 3m away
            Player

Prompt appears when: distance < 3m
Prompt disappears when: distance > 3m
```

---

## UI Layout Reference

### Assembly Tabletop (Grid 5×3)
```
┌─────────────────────────────────────┐
│          ASSEMBLY INTERFACE         │
├─────────────────────────────────────┤
│ Stage: Bottom Assembly              │
│ Instructions: Connect 4 pipes       │
│                                     │
│  ┌────┐ ┌────┐ ┌────┐ ┌────┐ ┌────┐│
│  │Pipe│ │Pipe│ │Six-│ │Elb.│ │Elb.││
│  │  1 │ │  2 │ │Way │ │  1 │ │  2 ││
│  └────┘ └────┘ └────┘ └────┘ └────┘│
│  ┌────┐ ┌────┐ ┌────┐ ┌────┐ ┌────┐│
│  │Pipe│ │Pipe│ │T-C │ │Elb.│ │Elb.││
│  │  3 │ │  4 │ │Con │ │  3 │ │  4 ││
│  └────┘ └────┘ └────┘ └────┘ └────┘│
│  ┌────┐ ┌────┐ ┌────┐ ┌────┐ ┌────┐│
│  │Med.│ │Med.│ │Long│ │Elb.│ │Elb.││
│  │Pipe│ │Pipe│ │Pipe│ │  5 │ │  6 ││
│  └────┘ └────┘ └────┘ └────┘ └────┘│
│                                     │
│  Selected: Short_Pipe_1             │
│                     ┌───────────┐   │
│                     │  ATTACH   │   │
│                     └───────────┘   │
└─────────────────────────────────────┘
```

### Placement Mode
```
┌──────────────────────────────────────────┐
│                                          │
│        3D Scene (Player's View)          │
│                                          │
│        ★ (Coat Rack Position Preview)   │
│                                          │
│                                          │
│    Move mouse to position coat rack.     │
│    Left-click to confirm placement       │
│                                          │
│        ┌──────────┐    ┌──────────┐     │
│        │ CONFIRM  │    │REPOSITION│     │
│        └──────────┘    └──────────┘     │
│                                          │
└──────────────────────────────────────────┘
```

---

## Connection Validation Logic

```
When player selects a part:

1. Get current assembly stage
2. Find all connections for this part
3. Filter connections by: fromPartId == selectedPart AND !isConnected
4. If connections found:
   - Highlight target part(s) with cyan glow
   - Enable Attach button
5. If no connections:
   - Show warning or disable button
   
When Attach button clicked:

1. Get first unconnected connection for selected part
2. Validate both part objects exist
3. Play attachment animation
4. Mark connection as: isConnected = true
5. Clear highlights
6. Check if stage complete (all connections connected)
7. If stage complete:
   - Move to next stage
   - Update UI with new part list
8. If all stages complete:
   - Transition to placement mode
```

---

## Save File Structure (ProfileData)

```json
{
  "gameFlags": [
    {
      "key": "player_coat_hung",
      "value": true  // or false
    },
    {
      "key": "coat_rack_placed",
      "value": true
    },
    {
      "key": "coat_rack_assembly_complete",
      "value": true
    }
  ]
}
```

```plaintext
PlayerPrefs Storage:

CoatRackPosition = "{\"x\": 2.5, \"y\": 0.1, \"z\": -3.0}"
CoatState_IsHung = "1"  // or "0"
CoatState_LastScene = "TalasRoom"
```
