# Coat Rack Assembly - Implementation Checklist

## Pre-Implementation
- [ ] Review all documentation files:
  - [ ] COATRACK_IMPLEMENTATION_SUMMARY.md
  - [ ] COATRACK_SETUP_GUIDE.md
  - [ ] COATRACK_VISUAL_REFERENCE.md
- [ ] Coordinate with 3D artist on model specifications
- [ ] Identify NotificationManager implementation in your project
- [ ] Review existing ProfileManager for save system integration

## 3D Model Preparation
- [ ] Receive 15 coat rack parts from 3D artist
- [ ] Import all models into Unity
- [ ] Verify correct naming conventions:
  - [ ] Short_Pipe_1, 2, 3, 4
  - [ ] Elbow_1, 2, 3, 4, 5, 6
  - [ ] Six_Way_Connector
  - [ ] Long_Pipe
  - [ ] Medium_Pipe_1, 2
  - [ ] T_Connector
- [ ] Verify model scale (appropriate for TalasRoom)
- [ ] Check pivot points (should be at base/connection points)
- [ ] Test that models have proper geometry for colliders

## Material and Lighting Setup
- [ ] Duplicate standard material for each part
- [ ] Enable Emission on all materials
- [ ] Set initial emission color to black or low value
- [ ] Verify _EmissionColor property exists on all materials
- [ ] Create Point Lights (one per part) with settings:
  - [ ] Light type: Point
  - [ ] Range: 5-10 (adjust to suit models)
  - [ ] Initial intensity: 1.0
  - [ ] Start disabled (unchecked)
- [ ] Test that lights can be enabled/disabled via script

## Scene Hierarchy Setup
- [ ] Open TalasRoom.unity
- [ ] Create GameObject: "CoatRackAssembler" (empty)
- [ ] Create child: "CoatRackVisuals" (will hold assembled rack)
- [ ] Create child: "AssemblyUICanvas" (Canvas)
- [ ] Create child: "PlacementUICanvas" (Canvas)
- [ ] Create GameObject: "CoatRackTrigger" (positioned on right side)

## Component Assignment - CoatRackPart
For EACH of the 15 parts:
- [ ] Add CoatRackPart.cs component
- [ ] Set Part ID (must match part name exactly):
  - [ ] Short_Pipe_1 through 4
  - [ ] Elbow_1 through 6
  - [ ] Six_Way_Connector
  - [ ] Long_Pipe
  - [ ] Medium_Pipe_1, 2
  - [ ] T_Connector
- [ ] Assign Renderer (should auto-detect MeshRenderer)
- [ ] Assign Rim Glow Light
- [ ] Assign Glow Material (emission material created above)
- [ ] Keep default animation duration: 1.5s
- [ ] Keep default glow colors: Yellow (selection), Cyan (target)
- [ ] Keep default glow intensity: 2.0

## Assembly UI Canvas Setup
In "AssemblyUICanvas":
- [ ] Set Canvas as Overlay
- [ ] Add Canvas Scaler (Scale with Screen Size)
- [ ] Create Image background named "TabletopBackground"
- [ ] Create TextMeshPro text: "StageNameText"
- [ ] Create TextMeshPro text: "InstructionsText"
- [ ] Create GridLayoutGroup: "PartsGrid"
  - [ ] Child Force Expand: Height OFF, Width OFF
  - [ ] Spacing: 10x10
  - [ ] Child Size: 100x100
  - [ ] Columns: 5, Rows: 3
- [ ] Create Button: "AttachButton"
  - [ ] Text: "ATTACH"
  - [ ] Size: 200x60
- [ ] Create Button: "PlacementButton"
  - [ ] Text: "PLACE"
  - [ ] Size: 200x60
  - [ ] Start disabled
- [ ] Add CoatRackAssemblyUI.cs component
- [ ] Assign UI references in inspector

## Placement UI Canvas Setup
In "PlacementUICanvas":
- [ ] Set Canvas as Overlay
- [ ] Create TextMeshPro text: "InstructionsText"
  - [ ] Anchor: Top Center
  - [ ] Text: "Move mouse to position coat rack..."
- [ ] Create HorizontalLayoutGroup
- [ ] Create Button: "ConfirmButton"
  - [ ] Text: "CONFIRM"
  - [ ] Size: 150x50
- [ ] Create Button: "RepositionButton"
  - [ ] Text: "REPOSITION"
  - [ ] Size: 150x50
- [ ] Add CoatRackPlacer.cs component
- [ ] Assign UI references

## CoatRackAssembler Configuration
In "CoatRackAssembler" GameObject:
- [ ] Add CoatRackAssembler.cs component
- [ ] Drag all 15 parts into "All Parts" array (order doesn't matter)
- [ ] Verify all 15 parts are assigned
- [ ] Assign "Assembly UI" → CoatRackAssemblyUI component
- [ ] Assign "Placer" → CoatRackPlacer component
- [ ] Assign "Coat Rack Root" → CoatRackVisuals transform

## Assembly Trigger Setup
In "CoatRackTrigger" GameObject:
- [ ] Position on right side of TalasRoom (use Gizmos for 3m radius visualization)
- [ ] Add BoxCollider
- [ ] Check "Is Trigger"
- [ ] Size appropriately (should encompass 3m radius)
- [ ] Add CoatRackAssemblyTrigger.cs component
- [ ] Set Proximity Range: 3 (meters)
- [ ] Assign "Assembler" → CoatRackAssembler instance
- [ ] Leave Notification Manager as null (will auto-find)

## Player Coat Setup
In Player Character (or player prefab):
- [ ] Verify coat mesh exists in hierarchy
- [ ] Ensure coat mesh is under: Mesh/Coat OR CoatMesh
- [ ] Coat should be a separate SkinnedMeshRenderer
- [ ] Verify coat can be enabled/disabled via SetActive()
- [ ] Add collider to coat for hanging detection

## Post-Placement Interaction Setup
- [ ] Create area trigger near coat rack hook
- [ ] Or use existing collider, add script trigger:
  - [ ] Collider marked as trigger
  - [ ] Add CoatRackInteraction.cs
  - [ ] Don't manually call SetupAfterPlacement() (called by placer)

## Testing - Assembly Flow
In editor:
- [ ] Enter TalasRoom
- [ ] Approach trigger zone
  - [ ] ✓ "Press E to use Assembler" appears
  - [ ] ✓ Prompt disappears when moving away
- [ ] Press E at trigger
  - [ ] ✓ Assembly UI opens
  - [ ] ✓ Stage name displays
  - [ ] ✓ Instructions display
  - [ ] ✓ Part grid shows (should use prefab button layout)
- [ ] Click first part (Short_Pipe_1)
  - [ ] ✓ Part highlights with yellow glow
  - [ ] ✓ Six_Way_Connector highlights with cyan glow
  - [ ] ✓ ATTACH button becomes enabled
- [ ] Click ATTACH
  - [ ] ✓ Animation plays (1.5s screwing motion)
  - [ ] ✓ Part moves to target position
  - [ ] ✓ Part rotates ~3 times
  - [ ] ✓ Highlights clear after animation
- [ ] Repeat for all 4 short pipes
- [ ] After all 4 connected:
  - [ ] ✓ Stage 1 completes automatically
  - [ ] ✓ UI updates to show Stage 2
  - [ ] ✓ New instructions for elbows
  - [ ] ✓ Part grid shows elbows

**Repeat testing for stages 2, 3, 4...**

## Testing - Placement Mode
- [ ] After assembly complete:
  - [ ] ✓ Assembly UI shows "Assembly Complete!"
  - [ ] ✓ ATTACH button hidden
  - [ ] ✓ PLACE button appears
- [ ] Click PLACE
  - [ ] ✓ 3D scene becomes interactive
  - [ ] ✓ Movement instructions display
  - [ ] ✓ Coat rack moves with mouse (preview mode)
- [ ] Move mouse around room
  - [ ] ✓ Coat rack follows mouse position
  - [ ] ✓ Position updates in real-time
  - [ ] ✓ Rack stays at ground level
- [ ] Left-click to place
  - [ ] ✓ Confirm/Reposition buttons appear
  - [ ] ✓ Rack stays in clicked position (doesn't move with mouse)
- [ ] Click REPOSITION
  - [ ] ✓ Buttons disappear
  - [ ] ✓ Mouse mode active again
- [ ] Click CONFIRM
  - [ ] ✓ UI disappears
  - [ ] ✓ Coat rack becomes solid/interactable
  - [ ] ✓ Position saved to PlayerPrefs

## Testing - Coat Interaction
- [ ] Approach placed coat rack
  - [ ] ✓ "Press E to hang up coat" prompt appears
  - [ ] ✓ No prompt when far away
- [ ] Press E
  - [ ] ✓ Player's coat disappears (SetActive(false))
  - [ ] ✓ Coat appears on rack (at hook position)
  - [ ] ✓ Notification: "Coat hung up"
- [ ] Move away and come back
  - [ ] ✓ "Press E to wear coat" prompt now shows
- [ ] Press E again
  - [ ] ✓ Player's coat reappears
  - [ ] ✓ Coat on rack disappears
  - [ ] ✓ Notification: "Coat equipped"

## Testing - Persistence
- [ ] Hang coat on rack
- [ ] Travel to different scene (Market, etc.)
  - [ ] ✓ Player's coat remains hidden
  - [ ] ✓ Coat state persists across scenes
- [ ] Return to TalasRoom
  - [ ] ✓ Coat still hung on rack
  - [ ] ✓ Can press E to wear it again
- [ ] Wear coat, travel to different scene
  - [ ] ✓ Coat visible on player in other scene
  - [ ] ✓ Coat state persists
- [ ] Save game with coat hung
  - [ ] ✓ No errors in save process
  - [ ] ✓ ProfileData saved with flag
- [ ] Load game
  - [ ] ✓ Coat state loaded correctly
  - [ ] ✓ Coat remains in hung state (or worn state)

## Customization & Tweaks
- [ ] Test animation speeds (default 1.5s)
  - [ ] Adjust if too fast/slow in CoatRackPart.cs
- [ ] Test glow intensity (default 2.0)
  - [ ] Adjust if too bright/dim
- [ ] Test glow colors (yellow/cyan)
  - [ ] Adjust RGB values if needed
- [ ] Test proximity range (default 3m)
  - [ ] Increase/decrease based on player experience
- [ ] Fine-tune placement height (default 0.1f)
  - [ ] Adjust if rack sinks into floor or floats

## Performance Check
- [ ] Enter assembly mode with all 15 parts loaded
  - [ ] ✓ No frame rate drops
  - [ ] ✓ Animations play smoothly
- [ ] Play placement animation all 4 short pipes
  - [ ] ✓ No stuttering or lag
- [ ] Check memory usage
  - [ ] ✓ No memory leaks during assembly
- [ ] Check persistent references
  - [ ] ✓ No duplicate objects created

## Final Integration
- [ ] Verify TalasRoom.unity saves without errors
- [ ] Run full scene build test
- [ ] Test with other scenes to verify persistence works
- [ ] Verify player can interact with coat in multiple scenes
- [ ] Check that save/load works with coat states
- [ ] Verify UI doesn't block other interactions

## Documentation & Handoff
- [ ] All scripts have XML documentation comments
- [ ] NotificationManager integration documented
- [ ] Part naming convention verified with team
- [ ] Animation timings documented
- [ ] Persistence flow explained to programmer maintaining save system
- [ ] Customization points documented for future tweaks

## Known Issues / Notes
- [ ] (Add any issues encountered during setup)
- [ ] (Add any customizations made)
- [ ] (Add any performance notes)

---

## Support Files Checklist

Generated documentation:
- [x] COATRACK_IMPLEMENTATION_SUMMARY.md
- [x] COATRACK_SETUP_GUIDE.md
- [x] COATRACK_VISUAL_REFERENCE.md
- [x] CoatRackAssemblyReference.json

Generated scripts:
- [x] CoatRackAssembler.cs
- [x] CoatRackPart.cs
- [x] CoatRackAssemblyUI.cs
- [x] CoatRackPlacer.cs
- [x] CoatRackInteraction.cs
- [x] CoatRackAssemblyTrigger.cs
- [x] NotificationHelper.cs

---

## Completion Status

**Setup Phase**: [ ] Complete
**Testing Phase**: [ ] Complete
**Customization Phase**: [ ] Complete
**Integration Phase**: [ ] Complete

**Overall Status**: [ ] Ready for Release
