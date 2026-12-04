# Project Overview
- Game Title: Velinor (Inferred from Velhara/Velinor-Unity)
- High-Level Concept: The user is experimenting with a cutout background and a 3D object of "Old Velhara" in the scene, and wants to add a realistic sky with moving clouds.
- Players: Single player (Inferred)
- Inspiration / Reference Games: Not specified, but "Old Velhara" suggests a fantasy or historical setting.
- Tone / Art Direction: Realistic (Requested "realistic sky").
- Target Platform: PC (StandaloneWindows64)
- Render Pipeline: URP (Universal Render Pipeline 17.4.0)

# Game Mechanics
## Core Gameplay Loop
- Exploration of the market scene and viewing the background scenery.
## Controls and Input Methods
- Standard movement (Inferred from URP project).

# UI
- Not applicable for this task.

# Key Asset & Context
- **InsideMarket_00_01.unity**: The scene where the sky will be added.
- **Skybox Shader Graph**: A new shader to be created in `Assets/Shaders/Skybox_MovingClouds.shadergraph`.
- **Skybox Material**: A new material in `Assets/Materials/Skybox_RealisticClouds.mat`.

# Implementation Steps
1. **Create Skybox Shader Graph**:
   - Create a new Shader Graph with the **Skybox** target.
   - Implement a Gradient for the sky (Top/Bottom colors).
   - Implement Procedural Clouds using two layers of **Simple Noise** or **Voronoi Noise**.
   - Use a **Time** node multiplied by a `CloudSpeed` property to offset the UVs of the noise.
   - Use a `CloudDensity` property to threshold the noise (using a **Step** or **Smoothstep** node).
   - Blend the clouds over the sky gradient.
   - Role: developer
   - Dependencies: None
2. **Configure Material**:
   - Create `Skybox_RealisticClouds.mat` using the new shader.
   - Set colors to realistic values (Sky Blue, Horizon White, Cloud White/Grey).
   - Adjust speed and density for a natural feel.
   - Role: developer
   - Dependencies: Step 1
3. **Apply Skybox to Scene**:
   - Open `InsideMarket_00_01.unity`.
   - Assign the new material to the scene's **Skybox Material** in the Lighting window.
   - Role: developer
   - Dependencies: Step 2
4. **Verification**:
   - Play the scene and ensure clouds are moving.
   - Check that the "Old Velhara" 3D object looks correct against the new sky.
   - Role: developer
   - Dependencies: Step 3

# Verification & Testing
- **Visual Check**: Open the scene in the Editor and verify the sky gradient and cloud layers.
- **Animation Check**: Enter Play Mode to ensure clouds scroll at the desired speed.
- **Lighting Check**: Ensure the skybox contributes to the scene lighting (if Ambient Mode is set to Skybox).
