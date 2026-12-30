# Project Overview
- Game Title: Velinor
- High-Level Concept: An interactive polyhedral "Memory Sphere" prototype for a story sequence.
- Players: Single player
- Target Platform: PC (StandaloneWindows64)
- Render Pipeline: URP (Ultra)
- Input System: New Input System (Local implementation)

# Game Mechanics
## Core Gameplay Loop
The player interacts with a 3D truncated icosahedron (the Memory Sphere). They can rotate the sphere to view different faces and click individual faces to select them. Some connections between faces are "blocked" (visual markers). A reset button restores the sphere's state.

## Controls and Input Methods
- **Rotation**: Click and drag (Mouse/Touch) anywhere on the sphere or empty space to rotate the `MemorySphereRoot`.
- **Selection**: Click (short press/release) on a face to select/deselect it. Only one face selected at a time.
- **Reset**: A uGUI button to reset rotation and selection.
- **Input System**: Using New Input System locally. No modifications to `VelinorInputActions`. UI input must not pass through to the sphere.

# UI
- **HUD**: A simple "Reset" button (uGUI) in the corner of the screen.
- **Visual Feedback**: Selected faces will have a "highlight" state (e.g., a material color change or an emissive border).

# Key Asset & Context
- **Scene**: `Assets/Scenes/MachinesCave/MachinesCave_01/Ravi_Nima_Story_Sequence.unity`
- **Scripts**:
    - `TruncatedIcosahedronGenerator.cs`: Mathematical generation of the 32 faces (12 pentagons, 20 hexagons, 60 vertices, 90 edges). Designed to run in Edit Mode to create persistent hierarchy.
    - `MemorySphereController.cs`: Handles rotation, selection logic (front-facing only), and input thresholds.
    - `MemorySphereFace.cs`: Per-face component for ID, adjacency, and visual state.
    - `MemorySphereConnection.cs`: Visual marker for blocked edges between two faces.
- **Materials**:
    - `FaceBaseMat`: Base URP material for faces.
    - `FaceHighlightMat`: Material for the selected state.
    - `FaceVisualMat`: Material for the `FaceVisual` child (Texture2D slot).

# Implementation Steps

## Step 1: Folder Structure & Boilerplate
- **Description**: Create `Assets/Features/RaviNimaStorySequence/` and subfolders (`Scripts`, `Prefabs`, `Materials`). Create empty script files.
- **Assigned role**: developer
- **Dependencies**: None
- **Parallelizable**: No

## Step 2: Edit-Mode Truncated Icosahedron Generation
- **Description**: Implement `TruncatedIcosahedronGenerator.cs` as an Editor tool or with a `[ContextMenu]`. 
    - Calculate 60 vertices and 32 faces.
    - Instantiate `Face_00` to `Face_31` as persistent children of `MemorySphereRoot`.
    - Each face gets a `MeshFilter`, `MeshRenderer`, `MeshCollider`, and `MemorySphereFace` component.
    - Each face gets a `FaceVisual` child with its own inset mesh and UV-mapping.
    - Ensure generated meshes are saved as assets or serialized correctly so they persist and are editable in the Hierarchy.
- **Assigned role**: developer
- **Dependencies**: Step 1
- **Parallelizable**: No

## Step 3: Rotation & Input Logic
- **Description**: Implement `MemorySphereController.cs`. 
    - Use New Input System locally (e.g., `Mouse.current`).
    - Differentiate between "Click" and "Drag".
    - Rotate `MemorySphereRoot` based on drag delta.
    - Ensure UI clicks are blocked from interacting with the sphere (e.g., `EventSystem.current.IsPointerOverGameObject()`).
- **Assigned role**: developer
- **Dependencies**: Step 2
- **Parallelizable**: Yes (with Step 4)

## Step 4: Selection & Highlighting
- **Description**: Implement face selection in `MemorySphereController.cs`.
    - Raycast from camera to sphere colliders.
    - Ensure `FaceVisual` children do not intercept raycasts (e.g., set to Ignore Raycast layer or handle in code).
    - Front-facing only: Use normals or distance to ensure back-faces aren't selected.
    - Support selecting one face at a time; clicking a new face switches selection.
- **Assigned role**: developer
- **Dependencies**: Step 2
- **Parallelizable**: Yes (with Step 3)

## Step 5: Connection Markers
- **Description**: Place four blocked-connection visual markers on valid shared edges.
    - Attach to the rotating sphere root.
    - Placeholder visual markers without narrative logic.
- **Assigned role**: developer
- **Dependencies**: Step 2
- **Parallelizable**: No

## Step 6: Scene Setup & UI
- **Description**: Create the `Ravi_Nima_Story_Sequence` scene at `Assets/Scenes/MachinesCave/MachinesCave_01/`.
    - Setup Camera and Lighting (URP).
    - Generate the sphere hierarchy.
    - Add the uGUI Canvas with a Reset button.
- **Assigned role**: developer
- **Dependencies**: Step 3, 4, 5
- **Parallelizable**: No

# Verification & Testing
- **Persistence**: Verify faces and PNG assignments remain after reopening the scene.
- **Geometry Check**: Verify 12 pentagons and 20 hexagons (total 32 faces).
- **Adjacency Check**: Ensure faces share edges correctly.
- **Input Check**: Dragging should rotate, clicking should select. Dragging should NOT trigger selection.
- **Visual Check**: Assign PNGs to `FaceVisual` child and check orientation/clipping.
- **Reset Check**: Clicking Reset restores default orientation and clears selection.
- **No Side Effects**: Ensure no changes to existing scenes or input assets.
