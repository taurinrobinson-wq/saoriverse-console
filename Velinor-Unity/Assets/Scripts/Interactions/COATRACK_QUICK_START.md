# Coat Rack Assembly - Quick Start Guide

## What Changed?

The assembly system now uses **independent substages** instead of sequential stages. Each connection has its own completion flag, allowing assembly in any order while maintaining intelligent highlighting.

## Key Concepts

### Substages
Each connection is a **substage** with:
- Unique ID: `"1a-1"`, `"1b-2"`, `"3a"`, etc.
- Source part: The part player selects
- Target part: The part it connects to
- Completion state: Boolean flag stored in ProfileData

### Stages
Each stage contains multiple substages:
- Stage **1a**: 4 substages (short pipes)
- Stage **1b**: 4 substages (bottom elbows)
- Stage **2a**: 2 substages (top medium pipes)
- Stage **2b**: 2 substages (top elbows)
- Stage **3a**: 1 substage (long pipe to top)
- Stage **3b**: 1 substage (long pipe to bottom)

**A stage is complete when ALL its substages are complete.**

## How It Works

### 1. Start Assembly
```
CoatRackAssembler.StartAssembly()
  ↓
LoadAssemblyState() - Loads persistence flags
  ↓
Skip completed stages, start at first incomplete
  ↓
Highlight all eligible incomplete source parts
```

### 2. Select a Part
```
Player clicks a source part
  ↓
SelectPart(partId)
  ↓
  IF part already selected: Deselect (restore all eligible highlights)
  ELSE: Select part (highlight selected + target only)
```

### 3. Attach Parts
```
Player clicks Attach button
  ↓
AttachSelectedPart()
  ↓
PlayAttachmentAnimation()
  ↓
Mark substage.isComplete = true
  ↓
SaveAssemblyState() - Write to ProfileData
  ↓
CheckStageCompletion()
  ↓
  IF stage complete: Advance to next stage
  IF assembly complete: Transition to placement
  ELSE: Restore eligible highlighting
```

## Highlighting Rules

### Nothing Selected
Show all **incomplete source parts** in current stage.

```
Stage 1a, all incomplete:
  ✓ Highlight Bottom_BottomShortPipe
  ✓ Highlight Bottom_LeftSmallPipe
  ✓ Highlight Bottom_RightShortPipe
  ✓ Highlight Bottom_TopShortPipe
```

### Part Selected
Show only **selected source** + **its target**.

```
Player selects Bottom_LeftSmallPipe:
  ✓ Highlight Bottom_LeftSmallPipe (selected)
  ✓ Highlight Bottom_SixWayConnector (target)
  ✗ Unhighlight Bottom_BottomShortPipe
  ✗ Unhighlight Bottom_RightShortPipe
  ✗ Unhighlight Bottom_TopShortPipe
  ✓ Attach button ENABLED
```

### Part Deselected
Restore all eligible incomplete sources.

```
Player clicks selected part again:
  ✓ Restore Bottom_BottomShortPipe, Bottom_RightShortPipe, Bottom_TopShortPipe
  ✓ Restore Bottom_LeftSmallPipe
  ✗ Attach button DISABLED
```

### After Attachment
Continue highlighting remaining incomplete sources.

```
After Bottom_LeftSmallPipe → Bottom_SixWayConnector completes:
  ✗ Unhighlight Bottom_LeftSmallPipe (now complete)
  ✓ Highlight Bottom_BottomShortPipe (still incomplete)
  ✓ Highlight Bottom_RightShortPipe (still incomplete)
  ✓ Highlight Bottom_TopShortPipe (still incomplete)
```

## Persistence

### Saving
After each successful attachment:
```
profileData.gameFlags.Add(new FlagEntry {
    key = "coatrack_1a-2",
    value = true
});
ProfileManager.SaveActiveProfile();
```

### Loading
When assembly starts or after scene transition:
```
foreach (substage in allSubstages)
{
    var flag = profileData.gameFlags.Find(f => f.key == $"coatrack_{substage.substageId}");
    if (flag exists)
        substage.isComplete = flag.value;
}
```

## Testing Assembly States

### Test: Any Order Assembly
1. Start Stage 1a
2. Connect 1a-3 first (should work)
3. Connect 1a-1 second
4. Connect 1a-4 and 1a-2 (any order)
5. Stage 1a completes ✓

### Test: Persistence Resume
1. Complete 1a-1 and 1a-2
2. Exit assembly (save state)
3. Change scene
4. Return to room
5. Click E to use assembler again
6. Highlighting shows only 1a-3 and 1a-4 eligible ✓

### Test: Deselection
1. Select Bottom_LeftSmallPipe
2. Click the same part again
3. All 4 short pipes should become highlighted again ✓
4. Attach button should disable ✓

### Test: LongPipe Dual Connection
1. Complete Stages 1a, 1b, 2a, 2b
2. Connect 3a-1 (LongPipe → Top_T_Connector)
3. Only Bottom_SixWayConnector should highlight (3b-1 eligible)
4. Connect 3b-1 (LongPipe → Bottom_SixWayConnector)
5. Assembly complete ✓

## Troubleshooting

### "Part is not a valid selection"
- Substage not found in current stage
- Part is already complete (don't re-select completed parts)
- Current stage doesn't match the part's substage

### Attach button stays disabled
- No part selected: `selectedFromPartId == null`
- Selected part has no valid substage in current stage
- Call `CoatRackAssembler.CanAssemble()` to debug

### Highlighting doesn't update
- Check `HighlightEligibleParts()` is called after stage change
- Verify `IncompleteSubstages` returns correct list
- Ensure `partLookup` has all parts indexed

### State doesn't persist
- ProfileManager.Instance == null?
- ProfileData.gameFlags not being saved?
- Call `SaveAssemblyState()` after each attachment
- Verify flag key format: `"coatrack_{substageId}"`

## Code References

**Key Classes**
- `CoatRackAssembler` - Main controller
- `CoatRackSubstage` - Individual connection state
- `CoatRackStage` - Container of substages
- `CoatRackAssemblyUI` - UI update and button management

**Key Methods**
- `StartAssembly()` - Entry point
- `SelectPart(string partId)` - Handle selection/deselection
- `AttachSelectedPart()` - Play animation and mark complete
- `LoadAssemblyState()` - Load from persistence
- `SaveAssemblyState()` - Save to persistence
- `HighlightEligibleParts()` - Restore eligible highlighting
- `HighlightSelectedAndTarget()` - Show selected + target only

**Key Properties**
- `CoatRackStage.IsComplete` - Stage completion
- `CoatRackStage.IncompleteSubstages` - Remaining to do
- `CoatRackAssembler.CanAssemble()` - Attach button enabled?

## Files

- `CoatRackAssembler.cs` - Main system (data-driven substages)
- `CoatRackAssemblyUI.cs` - UI integration
- `CoatRackPart.cs` - Per-part highlighting and animation
- `CoatRackPlacer.cs` - Placement after assembly
- `CoatRackInteraction.cs` - Coat hanging/wearing
- `CoatRackAssemblyTrigger.cs` - Entry trigger (proximity)
- `NotificationHelper.cs` - UI notifications
- `COATRACK_SUBSTAGE_SYSTEM.md` - Complete architecture doc
- `COATRACK_QUICK_START.md` - This file
