# Unity Material _MainTex Compatibility Fix

## Problem
The Unity AI Assistant Editor extension (v2.23.0-pre.1) attempts to access the `material.mainTexture` property during scene processing. This property requires the shader to declare a `_MainTex` texture property. When materials use custom shaders that don't declare `_MainTex` (particularly procedural, Shader Graph-based, or asset-store shaders), the AI Assistant generates warnings:

```
Material '<name>' with Shader '<shader>' doesn't have a texture property '_MainTex'
UnityEngine.Material:get_mainTexture()
```

These warnings are **harmless** but clutter the console and can interfere with editor workflows.

## Solution Applied
Added a stub `_MainTex` property to custom shaders that were missing it. The property is declared but unused—the shaders continue to function exactly as before.

### Shaders Fixed
1. **Assets/Shaders/Skybox_MovingClouds.shader**
   - New procedural cloud shader using Perlin noise
   - Added: `_MainTex ("Main Texture (Unused)", 2D) = "white" {}`

2. **Assets/Shaders/PlayerCustomBody.shader**
   - Custom player body shader with height-based color blending
   - Added: `_MainTex ("Main Texture (Unused)", 2D) = "white" {}`

3. **Assets/Shaders/VolumetricConeBeam.shader**
   - Procedural volumetric beam shader
   - Added: `_MainTex ("Main Texture (Unused)", 2D) = "white" {}`

4. **Assets/Shaders/SpriteSilhouette.shader**
   - Shadow projection shader
   - Added: `_MainTex ("Main Texture (Unused)", 2D) = "white" {}`

### Shaders Already Compatible
The following custom shaders already declared `_MainTex` and required no changes:
- BreathingUI.shader
- GlyphResonance.shader
- PlayerSnapshotShadow.shader
- Sprite3DLit.shader
- SpriteRimGlow.shader
- TableOverlay.shader
- UI_RoundedCorners.shader

## Verification
The fix is **non-intrusive**—it only adds a property declaration that the shaders ignore. No shader logic was modified.

After this fix, TalasRoom scene should load without the "doesn't have a texture property '_MainTex'" warnings from the AI Assistant tool.

## If Issues Persist
If you still see warnings from asset-store packages (e.g., Stylized Skybox, Holistic effects), those are outside your control. Options:
1. Contact the asset authors to add `_MainTex` to their shaders
2. Use Console filters (Window → General → Console, then add filter for the warning message)
3. Disable the AI Assistant entirely (see `disable_ai_assistant.ps1`)

## Editor Helper
An editor script has been added to help diagnose these issues in the future:
- **Menu**: Tools → Velinor → AI Assistant → Check Materials Missing _MainTex
- Scans the active scene for materials without `_MainTex`
- Shows all problematic materials and their shaders
