# Coat Rack Assembly System - Substage Architecture

## Overview

The coat rack assembly system now uses a **data-driven, persistent substage tracking system**. Each individual connection has a unique substage ID with independent completion state. This allows:

- ✅ Assembly in any order (no sequential requirements)
- ✅ Proper state reconstruction from persistence
- ✅ Intelligent highlighting that adapts to current state
- ✅ Resume assembly after scene transitions

## Substage IDs

All substages are defined with fixed IDs that identify only that connection. The ID does NOT dictate order of completion.

### Stage 1: Bottom Assembly

#### 1a – Short Pipes (4 substages)
- **1a-1**: Bottom_BottomShortPipe → Bottom_SixWayConnector
- **1a-2**: Bottom_LeftSmallPipe → Bottom_SixWayConnector
- **1a-3**: Bottom_RightShortPipe → Bottom_SixWayConnector
- **1a-4**: Bottom_TopShortPipe → Bottom_SixWayConnector

**Completion**: Stage 1a complete when all four substages are complete.

#### 1b – Bottom Elbows (4 substages)
- **1b-1**: Bottom_LeftElbow → Bottom_LeftSmallPipe
- **1b-2**: Bottom_RightElbowJoint → Bottom_RightShortPipe
- **1b-3**: Bottom_TopElbowJoint → Bottom_TopShortPipe
- **1b-4**: Bottom_BottomElbowJoint → Bottom_BottomShortPipe

**Completion**: Stage 1b complete when all four substages are complete.

### Stage 2: Top Assembly

#### 2a – Medium Pipes (2 substages)
- **2a-1**: Top_LeftMediumPipe → Top_T_Connector
- **2a-2**: Top_RightMediumPipe → Top_T_Connector

**Completion**: Stage 2a complete when both substages are complete.

#### 2b – Top Elbows (2 substages)
- **2b-1**: Top_LeftElbowJoint → Top_LeftMediumPipe
- **2b-2**: Top_RightElbowJoint → Top_RightMediumPipe

**Completion**: Stage 2b complete when both substages are complete.

### Stage 3: Long Pipe Assembly

#### 3a – Long Pipe to Top (1 substage)
- **3a-1**: LongPipe → Top_T_Connector

#### 3b – Long Pipe to Bottom (1 substage)
- **3b-1**: LongPipe → Bottom_SixWayConnector

**Completion**: Assembly complete only when BOTH 3a-1 AND 3b-1 are complete.

## State Management

### Persistence

Each substage completion state is stored as a game flag:
```
coatrack_{substageId} = {true|false}
```

Example flags:
```
coatrack_1a-1 = true
coatrack_1a-2 = false
coatrack_1b-1 = true
coatrack_2a-1 = false
...
```

### Loading State

When assembly starts:
1. Load all flags from ProfileData.gameFlags
2. Reconstruct substage completion state
3. Skip completed stages
4. Resume at first incomplete stage
5. Display only incomplete source parts as eligible

### Saving State

After each successful attachment:
1. Mark the substage as complete
2. Save all substage flags to ProfileData
3. Call ProfileManager.SaveActiveProfile()

## Highlighting Logic

### Initial State (Nothing Selected)

Highlight all **incomplete source parts** in the current stage:

```
Current Stage 1a (all incomplete):
  - Highlight: Bottom_BottomShortPipe
  - Highlight: Bottom_LeftSmallPipe
  - Highlight: Bottom_RightShortPipe
  - Highlight: Bottom_TopShortPipe
```

### Selection (Part Clicked)

When player selects one source part:

1. **Stop** highlighting all other eligible sources
2. **Highlight only**: Selected source + its target
3. **Enable** Attach button

```
Player selects Bottom_LeftSmallPipe:
  - Unhighlight: Bottom_BottomShortPipe, Bottom_RightShortPipe, Bottom_TopShortPipe
  - Highlight: Bottom_LeftSmallPipe (selected source)
  - Highlight: Bottom_SixWayConnector (target)
  - Attach button enabled
```

### Deselection (Selected Part Clicked Again)

When player clicks the already-selected part:

1. Clear selection
2. **Restore** highlighting to all currently eligible incomplete sources
3. **Disable** Attach button

```
Player clicks Bottom_LeftSmallPipe again:
  - Selection cleared
  - Restore: Bottom_BottomShortPipe, Bottom_RightShortPipe, Bottom_TopShortPipe
  - Restore: Bottom_LeftSmallPipe
  - Attach button disabled
```

### Attachment Complete

After animation finishes and substage is marked complete:

1. Clear all highlights
2. Update stage state (check if complete)
3. If stage not complete, **restore highlighting to remaining eligible sources**
4. If stage complete, **advance to next stage** and repeat

```
After 1a-1 completes:
  - Unhighlight: Bottom_BottomShortPipe (now complete)
  - Highlight: Bottom_LeftSmallPipe, Bottom_RightShortPipe, Bottom_TopShortPipe (remaining)
```

## Completed Parts

Completed parts (from finished substages) **never become selectable again**. Example:

```
Stage 1a – after 1a-1 and 1a-3 are complete:
  Eligible to select: Bottom_LeftSmallPipe, Bottom_TopShortPipe
  NOT eligible: Bottom_BottomShortPipe (complete), Bottom_RightShortPipe (complete)
```

## Code Structure

### CoatRackSubstage
Represents one connection with persistent state:
```csharp
public class CoatRackSubstage
{
    public string substageId;      // e.g., "1a-1"
    public string fromPartId;      // selectable part
    public string toPartId;        // target part
    public bool isComplete;        // persistent state
}
```

### CoatRackStage
Container for all substages in one stage:
```csharp
public class CoatRackStage
{
    public string stageId;         // e.g., "1a"
    public List<CoatRackSubstage> substages;
    
    public bool IsComplete => substages.All(s => s.isComplete);
    public List<CoatRackSubstage> IncompleteSubstages 
        => substages.Where(s => !s.isComplete).ToList();
}
```

### Key Methods in CoatRackAssembler

**SelectPart(string partId)**
- Validates part is eligible in current stage
- Clicking selected part again deselects it
- Updates highlighting accordingly

**AttachSelectedPart()**
- Only available when valid pair is selected
- Plays animation and marks substage complete
- Advances stage or restores highlighting

**LoadAssemblyState()**
- Called at StartAssembly()
- Loads all substage completion flags
- Reconstructs system state from persistence

**SaveAssemblyState()**
- Called after each attachment
- Saves all substage flags to ProfileData
- Persists to disk via ProfileManager

## Example Flow: Stage 1a Assembly

```
START: All 1a substages incomplete
  Visible/eligible: 1a-1, 1a-2, 1a-3, 1a-4
  Highlighted: All four source parts

PLAYER: Clicks Bottom_LeftSmallPipe (1a-2 source)
  Selected: 1a-2
  Highlighted: Bottom_LeftSmallPipe + Bottom_SixWayConnector only
  Attach button: ENABLED

PLAYER: Clicks Attach
  Animation plays
  1a-2 marked complete
  Save state: coatrack_1a-2 = true
  
AFTER ATTACH:
  Incomplete: 1a-1, 1a-3, 1a-4
  Highlighted: Bottom_BottomShortPipe, Bottom_RightShortPipe, Bottom_TopShortPipe
  Selection cleared
  Attach button: DISABLED

PLAYER: Clicks Bottom_TopShortPipe (1a-4 source)
  Selected: 1a-4
  Highlighted: Bottom_TopShortPipe + Bottom_SixWayConnector only
  Attach button: ENABLED

PLAYER: Clicks Attach
  Animation plays
  1a-4 marked complete
  
REPEAT until 1a-1, 1a-3 complete

STAGE 1a COMPLETE (all four substages complete)
  Advance to Stage 1b
  Highlight first incomplete 1b source parts
```

## Integration Checklist

- [x] CoatRackSubstage class implemented
- [x] CoatRackStage class with IsComplete property
- [x] InitializeAssemblyStages() with all 6 stages
- [x] LoadAssemblyState() from ProfileData
- [x] SaveAssemblyState() to ProfileData
- [x] SelectPart() with deselection logic
- [x] HighlightEligibleParts() showing only incomplete sources
- [x] HighlightSelectedAndTarget() showing only selected + target
- [x] ClearAllHighlights() helper
- [x] GetCurrentStage() helper
- [x] CanAssemble() property for UI button state
- [x] CoatRackAssemblyUI.Update() polling CanAssemble()
- [x] AttachSelectedPart() with stage completion check
- [x] CompleteAssembly() advancing to next stage or finishing
- [ ] Test with actual imported Rack2.fbx parts
- [ ] Verify highlighting transitions work smoothly
- [ ] Verify persistence works across scene transitions
- [ ] Verify animation for LongPipe "both ends" scenario

## Known Considerations

**LongPipe Special Case (Stages 3a & 3b)**

After the first LongPipe connection (either 3a-1 or 3b-1):
- LongPipe is now partially attached
- Second connection must account for partial attachment state
- Animation should show correct orientation regardless of which end connected first
- Both ends must be completed before assembly is fully done

This is handled by tracking both 3a-1 and 3b-1 completion separately. The CoatRackPart animation will need to check if LongPipe already has one connection and position accordingly.
