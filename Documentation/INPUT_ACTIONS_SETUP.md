# Input Actions Setup for LiorenCharacterAnimator

This guide walks you through setting up the New Input System for controlling character animations.

## What You Need

- ✅ **Unity 2021.3+** (should have Input System package)
- ✅ **Input System Package** (installed via Package Manager)
- ✅ **LiorenCharacterAnimator** component on Player_Lioren

## Quick Setup (5 minutes)

### Step 1: Create Input Actions Asset

1. **Right-click** in Assets folder
2. **Create → Input Actions**
3. Name it: **PlayerControls**
4. Double-click to open editor

### Step 2: Create Character Action Map

1. **Click: "New Action Map"**
2. Name: **Character**
3. Click ✓

### Step 3: Add Actions

Right-click under "Character" and add these actions:

| Action Name | Binding | Type |
|-------------|---------|------|
| PlayIdleAnimation | I | Key |
| PlayWalkAnimation | W | Key |
| PlaySitAnimation | S | Key |
| PlayCodexAnimation | C | Key |
| PlayDismantleAnimation | D | Key |
| PlayPickupAnimation | P | Key |
| PlayTalkAnimation | T | Key |
| ToggleCinematicMode | M | Key |
| ApplyExpression | E | Key |

### Step 4: Save Input Actions

1. **Close the Input Actions window**
2. Select **PlayerControls** in Project
3. **Inspector → Generate C# Class** (optional)

### Step 5: Assign to LiorenCharacterAnimator

1. **Select Player_Lioren** in Hierarchy
2. **Inspector → LiorenCharacterAnimator**
3. Drag **PlayerControls** asset into **Input Action Asset** field
4. Done! ✅

## Detailed Setup Instructions

### Creating the Input Actions Asset

**Method 1: Right-Click (Easiest)**
```
Right-click in Assets/
  → Create
    → Input Actions
```

**Method 2: Menu**
```
Assets Menu
  → Create
    → Input Actions
```

Name it **PlayerControls** (or your preference).

### Opening Input Actions Editor

**Double-click** the PlayerControls asset to open the editor.

You'll see a window with:
- Left side: Action Maps
- Middle: Actions in selected map
- Right side: Bindings for selected action

### Creating Action Map

**Left side → "New Action Map"** button

This creates a new action map (like a folder for related actions).

**Name:** Character
**Save**

### Adding Actions One by One

**Character action map → Right-click**

**Add Action**

Repeat for each action in the table above.

For each action:
1. Enter name (e.g., "PlayIdleAnimation")
2. Click ✓
3. Expand the action
4. Right-click **"<No Binding>"**
5. Add Binding → Path: Keyboard/i (for PlayIdleAnimation)
6. Repeat for all 9 actions

### Quick Binding Reference

Each action needs a keyboard key:

```
PlayIdleAnimation     → Keyboard/i
PlayWalkAnimation     → Keyboard/w
PlaySitAnimation      → Keyboard/s
PlayCodexAnimation    → Keyboard/c
PlayDismantleAnimation → Keyboard/d
PlayPickupAnimation   → Keyboard/p
PlayTalkAnimation     → Keyboard/t
ToggleCinematicMode   → Keyboard/m
ApplyExpression       → Keyboard/e
```

**To add binding:**
1. Right-click **<No Binding>**
2. Select **Add Binding**
3. Choose **Keyboard**
4. Click **Path** dropdown
5. Select letter key

### Save & Close

1. **Close the Input Actions window**
2. **Save PlayerControls** (Ctrl+S)
3. Done!

### Assign to Character

1. **Select Player_Lioren** in Hierarchy
2. **Find LiorenCharacterAnimator component**
3. **Scroll to Input System section**
4. **Input Action Asset field** ← Drag PlayerControls here
5. Done! ✅

## Testing

### Run the Game

1. **Press Play**
2. Try keyboard controls:
   - **I** = Idle animation
   - **W** = Walk animation
   - **S** = Sit animation
   - etc.

**If nothing happens:**
- Check Input Action Asset is assigned
- Verify action names match exactly
- Check Animator has animation states for each trigger
- Open Console for error messages

## Advanced Setup (Optional)

### Add Gamepad Support

Want controller support? Easy!

1. **Open PlayerControls** (double-click)
2. Find first action
3. Right-click binding → **Duplicate Binding**
4. Click **Path** dropdown
5. Select **Gamepad** control

**Examples:**
- PlayIdleAnimation → Gamepad/dpad/up
- PlayWalkAnimation → Gamepad/dpad/down
- PlaySitAnimation → Gamepad/dpad/left
- PlayCodexAnimation → Gamepad/dpad/right

### Composite Bindings

For movement, you might want WASD to work together:

```
1. Remove individual W/A/S/D actions
2. Create new action: "Movement"
3. Right-click → Add Binding
4. Select "2D Vector Composite"
5. Add four bindings:
   - Up: Keyboard/w
   - Down: Keyboard/s
   - Left: Keyboard/a
   - Right: Keyboard/d
```

Then in code:
```csharp
Vector2 input = actionMap.FindAction("Movement").ReadValue<Vector2>();
animator.PlayWalkAnimation(input.magnitude);  // Speed based on input
```

### UI Action Map (Bonus)

For menu interactions:

1. **Create new Action Map: UI**
2. Add actions:
   - OpenInventory → I
   - OpenMap → M
   - Pause → Escape

Then:
```csharp
// Switch maps when entering UI
uiActionMap.Enable();
characterActionMap.Disable();

// Switch back when exiting
uiActionMap.Disable();
characterActionMap.Enable();
```

## Troubleshooting

### "Input actions not responding"

**Check:**
1. Is Input Action Asset assigned in Inspector?
2. Is action map enabled? (should auto-enable in OnEnable)
3. Run game and check Console for errors
4. Verify binding paths are correct (Keyboard/i not Keyboard/I)

**Solution:**
```csharp
// In LiorenCharacterAnimator.OnEnable()
Debug.Log($"ActionMap: {actionMap}");
Debug.Log($"Enabled: {actionMap.enabled}");
```

### "Actions work in Play but not after restart"

**Check:**
- Is Input Action Asset saved?
- Did you assign it to the component?
- Try reimporting the asset (right-click → Reimport)

### "Some keys don't work"

**Possible Issues:**
- Key is used by Unity/OS (like Alt+Tab, Windows+key)
- Key is in conflict with other actions
- Keyboard layout doesn't have that key

**Solution:**
- Choose different key
- Check Edit → Project Settings → Input System for conflicts

### "Gamepad not working"

**Check:**
- Is gamepad plugged in?
- Does OS recognize it?
- Try testing with built-in Input test (Edit → Project Settings → Input)
- Add multiple gamepad bindings (some buttons work better than others)

## Generate C# Class (Optional)

For type-safe code (advanced):

1. **Select PlayerControls**
2. **Inspector → Generate C# Class**
3. This creates PlayerControls.cs with strongly-typed actions

**Use in code:**
```csharp
private PlayerControls controls;

void OnEnable()
{
    controls = new PlayerControls();
    controls.Character.PlayIdleAnimation.performed += OnPlayIdle;
    controls.Enable();
}

void OnDisable()
{
    controls.Character.PlayIdleAnimation.performed -= OnPlayIdle;
    controls.Disable();
}
```

## Complete Example

**Full Setup from Scratch:**

```
1. ✅ Open Assets folder
2. ✅ Right-click → Create → Input Actions
3. ✅ Name: PlayerControls
4. ✅ Double-click to open editor
5. ✅ Click: New Action Map → Name: Character
6. ✅ Add 9 actions (see table above)
7. ✅ Add keyboard bindings for each
8. ✅ Save and close editor
9. ✅ Select Player_Lioren
10. ✅ Drag PlayerControls into LiorenCharacterAnimator.InputActionAsset field
11. ✅ Play and test!
```

## Default Action Map Reference

Here's the complete setup with all bindings:

```
PlayerControls.inputmap
├── Character
│   ├── PlayIdleAnimation
│   │   └── Keyboard → i
│   ├── PlayWalkAnimation
│   │   └── Keyboard → w
│   ├── PlaySitAnimation
│   │   └── Keyboard → s
│   ├── PlayCodexAnimation
│   │   └── Keyboard → c
│   ├── PlayDismantleAnimation
│   │   └── Keyboard → d
│   ├── PlayPickupAnimation
│   │   └── Keyboard → p
│   ├── PlayTalkAnimation
│   │   └── Keyboard → t
│   ├── ToggleCinematicMode
│   │   └── Keyboard → m
│   └── ApplyExpression
│       └── Keyboard → e
```

## Next Steps

✅ Input Actions are ready!

Now:
1. Test keyboard controls
2. Customize bindings to your preference
3. Add gamepad support if desired
4. Create additional action maps for UI/menus

---

**You're all set to control Lioren with keyboard!** 🎮

For animation details: See **LIOREN_CHARACTER_ANIMATOR.md**
