# Input Actions Configuration Fix

## Problem
Multiple UI controllers are showing warnings at runtime:
- `[Codex] InputActionAsset not assigned. Codex toggle will not work.`
- `[UI] InputActionAsset not assigned. Dialogue continue will not work.`
- `[InventoryManagerUI] InputActionAsset not assigned. Inventory toggle will not work.`

The InventoryUIBootstrap is working around this by calling `module.AssignDefaultActions()` at runtime, which is inefficient.

## Root Cause
The VelinorInputActions.inputactions file exists, but the UI_Canvas prefab hasn't been configured to assign it to the UI controllers that need it.

## Solution
Assign `VelinorInputActions.inputactions` to the following fields in the **UI_Canvas** prefab:

### 1. CodexController
- Component: **CodexController**
- Field: **Input → inputActionAsset**
- Value: `VelinorInputActions` (drag from Assets folder)

### 2. DialogueUIController
- Component: **DialogueUIController** (child of UI_Canvas)
- Field: **Input → inputActionAsset**
- Value: `VelinorInputActions` (drag from Assets folder)

### 3. InventoryManagerUI
- Component: **InventoryManagerUI** (child of UI_Canvas)
- Field: **Input → inputActionAsset**
- Value: `VelinorInputActions` (drag from Assets folder)

## Steps
1. Open `Velinor-Unity/Assets/Prefabs/UI/UI_Canvas.prefab`
2. Expand the prefab to see all child components
3. For each of the three controllers listed above:
   - Select the component in the hierarchy
   - Find the Input section in the Inspector
   - Drag VelinorInputActions.inputactions into the **inputActionAsset** field
4. Save the prefab
5. Test in Play Mode - warnings should disappear

## Related Files
- Input Actions Definition: `Assets/VelinorInputActions.inputactions`
- UI Canvas Prefab: `Assets/Prefabs/UI/UI_Canvas.prefab`
- Controllers to Update:
  - `Assets/Scripts/UI/CodexController.cs`
  - `Assets/Scripts/UI/DialogueUIController.cs`
  - `Assets/Scripts/UI/InventoryManagerUI.cs`

## Why This Matters
- **Performance**: Eliminates runtime assembly/module creation overhead
- **Reliability**: Input binding is configured ahead of time, not at runtime
- **Maintainability**: Clear serialized dependencies in prefab
- **Editor Workflow**: Settings are visible and editable in the Inspector

## Verification
After making these changes:
1. No "InputActionAsset not assigned" warnings in console
2. No "AssignDefaultActions" calls happening at runtime
3. Codex, Dialogue, and Inventory input still works as expected
