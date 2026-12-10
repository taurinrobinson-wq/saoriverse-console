# Coat Rack Assembly System - Major Revision Summary

## What's New?

The coat rack assembly system has been completely redesigned to use a **data-driven substage architecture** with **persistent, independent connection tracking**. This replaces the previous sequential stage system.

## Key Improvements

### ✅ Assembly in Any Order
**Before**: Parts had to be connected in strict sequential order  
**After**: Each connection can be completed in any order within its stage

### ✅ Intelligent Highlighting
**Before**: Highlighting logic was scattered across multiple methods  
**After**: Centralized highlighting system that adapts to current state
- Shows only eligible incomplete source parts
- Hides other sources when one is selected
- Restores all eligible after selection is cleared
- Never highlights completed parts

### ✅ Proper Persistence
**Before**: Only checked if connection was complete (single boolean)  
**After**: Each connection has its own flag with unique substage ID
- Example: `coatrack_1a-1`, `coatrack_1b-2`, `coatrack_3a`, etc.
- Flags persist in ProfileData.gameFlags
- System can resume from any point in assembly
- State survives scene transitions

### ✅ Deselection Support
**Before**: No way to deselect a part  
**After**: Click selected part again to deselect
- Restores all eligible highlighting
- Disables attach button
- Clear user mental model

### ✅ Flexible Stage Progression
**Before**: Stages advanced when all connections were complete  
**After**: Stages advance only when ALL substages in that stage are complete
- Substages 1a-1, 1a-2, 1a-3, 1a-4 → ALL must be complete for Stage 1a to finish
- Then automatically advance to Stage 1b
- Same pattern for all 6 stages

## Architecture Changes

### Old System (Removed)

```csharp
// Old PartConnection class
public class PartConnection
{
    public string fromPartId;
    public string toPartId;
    public string connectionPointId;
    public bool isConnected;  // ← Only tracks if connected
}

// Old AssemblyStage class
public class AssemblyStage
{
    public string stageName;
    public List<string> partIds;
    public List<PartConnection> connections;
    public bool isComplete;
}

// Old InitializeAssemblyStages()
// - Hard-coded 4 stages
// - No substage IDs
// - No persistence mechanism
```

### New System (Implemented)

```csharp
// New CoatRackSubstage class
[Serializable]
public class CoatRackSubstage
{
    public string substageId;      // e.g., "1a-1", "1b-2", "3a"
    public string fromPartId;      // selectable source part
    public string toPartId;        // target connection point
    public bool isComplete;        // persistent completion state
}

// New CoatRackStage class
[Serializable]
public class CoatRackStage
{
    public string stageId;         // e.g., "1a", "1b", "2a", "2b", "3a", "3b"
    public List<CoatRackSubstage> substages;
    
    // Computed properties
    public bool IsComplete => substages.All(s => s.isComplete);
    public List<CoatRackSubstage> IncompleteSubstages 
        => substages.Where(s => !s.isComplete).ToList();
}

// New InitializeAssemblyStages()
// - Defines 6 stages (1a, 1b, 2a, 2b, 3a, 3b)
// - Each connection has unique substage ID
// - Full persistence mechanism with LoadAssemblyState/SaveAssemblyState
```

## Workflow Changes

### Old SelectPart() Flow
```
SelectPart(partId)
  ↓
Highlight selected part
  ↓
Highlight all target connections
  ↓
(No deselection support)
```

### New SelectPart() Flow
```
SelectPart(partId)
  ↓
  IF part is already selected
    → DeselectPart(): Clear selection, restore all eligible highlighting
  ELSE
    → Validate part is eligible in current stage
    → Set selectedFromPartId and selectedToPartId
    → ClearAllHighlights()
    → HighlightSelectedAndTarget() - show ONLY selected + target
    → OnPartSelected event
```

### Old AttachSelectedPart() Flow
```
AttachSelectedPart()
  ↓
Get connection from current stage
  ↓
PlayAttachmentAnimation()
  ↓
connection.isConnected = true
  ↓
ClearHighlights()
  ↓
CheckStageCompletion()
  ↓
IF stage complete: Advance to next stage
```

### New AttachSelectedPart() Flow
```
AttachSelectedPart()
  ↓
Validate selection (selectedFromPartId and selectedToPartId must exist)
  ↓
Find matching incomplete substage in current stage
  ↓
PlayAttachmentAnimation()
  ↓
substage.isComplete = true ← Mark individual connection complete
  ↓
SaveAssemblyState() ← PERSIST to ProfileData
  ↓
ClearAllHighlights()
  ↓
CheckStageCompletion()
  ↓
  IF current stage complete
    → currentStageIndex++
    → Load next stage or complete assembly
  ELSE
    → HighlightEligibleParts() - restore remaining incomplete sources
```

## Persistence Changes

### Old System
- No persistence for assembly state
- Had to restart assembly if interrupted
- No cross-scene state preservation

### New System
- **LoadAssemblyState()** called at StartAssembly():
  ```csharp
  foreach (stage in allStages)
  {
      foreach (substage in stage.substages)
      {
          var flag = profileData.gameFlags
              .Find(f => f.key == $"coatrack_{substage.substageId}");
          if (flag exists)
              substage.isComplete = flag.value;
      }
  }
  ```

- **SaveAssemblyState()** called after each attachment:
  ```csharp
  profileData.gameFlags.RemoveAll(f => f.key.StartsWith("coatrack_"));
  
  foreach (stage in allStages)
  {
      foreach (substage in stage.substages)
      {
          profileData.gameFlags.Add(new FlagEntry {
              key = $"coatrack_{substage.substageId}",
              value = substage.isComplete
          });
      }
  }
  
  ProfileManager.SaveActiveProfile();
  ```

## Highlighting System Overhaul

### Old System
```csharp
private void SelectPart(string partId)
{
    selectedPartId = partId;
    var part = partLookup[partId];
    part.HighlightForSelection();
    
    var currentStage = assemblyStages[currentStageIndex];
    if (currentStage.partIds.Contains(partId))
    {
        HighlightTargetConnections(partId);
    }
}

private void HighlightTargetConnections(string selectedPartId)
{
    var currentStage = assemblyStages[currentStageIndex];
    var relevantConnections = currentStage.connections
        .Where(c => c.fromPartId == selectedPartId && !c.isConnected)
        .ToList();

    foreach (var connection in relevantConnections)
    {
        if (partLookup.TryGetValue(connection.toPartId, out var targetPart))
        {
            targetPart.HighlightForAttachment();
        }
    }
}
```

### New System
```csharp
public void SelectPart(string partId)
{
    CoatRackStage currentStage = GetCurrentStage();
    var validSubstages = currentStage.IncompleteSubstages
        .Where(s => s.fromPartId == partId)
        .ToList();

    if (validSubstages.Count == 0) return;

    if (selectedFromPartId == partId)
    {
        DeselectPart();  // ← NEW: Deselection support
        return;
    }

    selectedFromPartId = partId;
    selectedToPartId = validSubstages[0].toPartId;

    ClearAllHighlights();
    HighlightSelectedAndTarget();  // ← NEW: Only selected + target
}

private void HighlightEligibleParts()
{
    // ← NEW: Show only incomplete sources in current stage
    var currentStage = GetCurrentStage();
    foreach (var substage in currentStage.IncompleteSubstages)
    {
        if (partLookup.TryGetValue(substage.fromPartId, out var part))
        {
            part.HighlightForSelection();
        }
    }
}

private void HighlightSelectedAndTarget()
{
    // ← NEW: Show only selected source + its target
    if (partLookup.TryGetValue(selectedFromPartId, out var sourcePart))
        sourcePart.HighlightForSelection();
    
    if (partLookup.TryGetValue(selectedToPartId, out var targetPart))
        targetPart.HighlightForAttachment();
}
```

## UI Integration Changes

### CoatRackAssemblyUI

**Old**: 
- DisplayStage() received stageName + partIds
- Had to manually track completion
- No real-time button state updates

**New**:
```csharp
public void DisplayStage(string stageId, List<string> eligiblePartIds)
{
    // Show only eligible (incomplete) parts
    // Create buttons dynamically for each eligible part
}

private void Update()
{
    // Poll assembler.CanAssemble() every frame
    // Update attach button interactability in real-time
}

private void UpdateAttachButtonState()
{
    attachButton.interactable = assembler.CanAssemble();
}
```

## 6-Stage System (New)

**Before**: 4 generic stages (Bottom Assembly, Bottom Elbows, Top Assembly, Long Pipe)

**After**: 6 specific stages with explicit substage IDs

```
Stage 1a: Short Pipes (4 substages)
  ├─ 1a-1: Bottom_BottomShortPipe → Bottom_SixWayConnector
  ├─ 1a-2: Bottom_LeftSmallPipe → Bottom_SixWayConnector
  ├─ 1a-3: Bottom_RightShortPipe → Bottom_SixWayConnector
  └─ 1a-4: Bottom_TopShortPipe → Bottom_SixWayConnector

Stage 1b: Bottom Elbows (4 substages)
  ├─ 1b-1: Bottom_LeftElbow → Bottom_LeftSmallPipe
  ├─ 1b-2: Bottom_RightElbowJoint → Bottom_RightShortPipe
  ├─ 1b-3: Bottom_TopElbowJoint → Bottom_TopShortPipe
  └─ 1b-4: Bottom_BottomElbowJoint → Bottom_BottomShortPipe

Stage 2a: Top Medium Pipes (2 substages)
  ├─ 2a-1: Top_LeftMediumPipe → Top_T_Connector
  └─ 2a-2: Top_RightMediumPipe → Top_T_Connector

Stage 2b: Top Elbows (2 substages)
  ├─ 2b-1: Top_LeftElbowJoint → Top_LeftMediumPipe
  └─ 2b-2: Top_RightElbowJoint → Top_RightMediumPipe

Stage 3a: Long Pipe to Top (1 substage)
  └─ 3a-1: LongPipe → Top_T_Connector

Stage 3b: Long Pipe to Bottom (1 substage)
  └─ 3b-1: LongPipe → Bottom_SixWayConnector
```

## Migration Checklist

- [x] Removed old PartConnection class
- [x] Removed old AssemblyStage class with stageName
- [x] Created CoatRackSubstage with substageId
- [x] Created CoatRackStage with computed properties
- [x] Implemented LoadAssemblyState() with ProfileData integration
- [x] Implemented SaveAssemblyState() with ProfileData integration
- [x] Rewrote SelectPart() with deselection support
- [x] Implemented DeselectPart()
- [x] Rewrote HighlightTargetConnections() → HighlightEligibleParts()
- [x] Implemented HighlightSelectedAndTarget()
- [x] Updated AttachSelectedPart() to mark individual substages
- [x] Updated CheckStageCompletion() for new stage structure
- [x] Added GetCurrentStage() helper
- [x] Added CanAssemble() property
- [x] Updated CoatRackAssemblyUI.Update() to poll CanAssemble()
- [x] Updated CoatRackAssemblyUI.DisplayStage() signature
- [x] Verified ProfileManager API (EffectiveProfile, SaveActiveProfile)
- [x] Created comprehensive documentation

## Breaking Changes

**These changes are incompatible with the old system:**

1. **SelectPart() can now deselect** - clicking selected part toggles
2. **Stage IDs changed** - "1a", "1b", "2a", "2b", "3a", "3b" instead of full names
3. **Persistence format changed** - flags use substage IDs instead of generic completion
4. **UI DisplayStage() signature changed** - takes stageId + eligiblePartIds instead of stageName + partIds
5. **No "stageName" anymore** - using "stageId" for shorter labels
6. **Part selection doesn't auto-highlight all targets** - only highlights the target of the first valid substage

**Migration Path**:
- Old assembly save state is incompatible
- If upgrading existing save game, need to clear `coatrack_*` flags and restart assembly
- New saves will work with full persistence going forward

## Files Modified

- ✅ `CoatRackAssembler.cs` - Complete rewrite (data-driven substages)
- ✅ `CoatRackAssemblyUI.cs` - Updated for new system + real-time button state
- ✅ `CoatRackPart.cs` - No changes needed
- ✅ `CoatRackPlacer.cs` - No changes needed
- ✅ `CoatRackInteraction.cs` - No changes needed
- ✅ `CoatRackAssemblyTrigger.cs` - No changes needed
- ✅ `NotificationHelper.cs` - No changes needed

## Files Created

- ✅ `COATRACK_SUBSTAGE_SYSTEM.md` - Complete architecture documentation
- ✅ `COATRACK_QUICK_START.md` - Quick reference and testing guide
- ✅ `COATRACK_REVISION_SUMMARY.md` - This file

## Testing Recommendations

1. **Basic Assembly** - Complete all 6 stages in order
2. **Any Order Assembly** - Randomly complete substages within each stage
3. **Deselection** - Select then deselect parts multiple times
4. **Persistence** - Complete half assembly, exit, return, verify state restored
5. **LongPipe Scenario** - Connect 3b-1 before 3a-1, verify animation is correct
6. **Mixed Order** - Complete 1a-3, 1a-1, 1a-4, 1a-2, verify stage 1a completes
7. **UI State** - Verify attach button disables/enables correctly

---

**System Status**: ✅ Ready for integration testing with actual 3D models
