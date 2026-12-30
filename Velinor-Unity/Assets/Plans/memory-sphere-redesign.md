# Project Overview
- Game Title: Velinor
- High-Level Concept: A story-driven adventure featuring a "Memory Sphere" puzzle/narrative device.
- Players: Single player.
- Inspiration / Reference Games: Myst, The Witness.
- Tone / Art Direction: Sci-fi, mechanical, intricate.
- Target Platform: PC.
- Screen Orientation / Resolution: Landscape.
- Render Pipeline: URP (Ultra).

# Game Mechanics
## Core Gameplay Loop
The player interacts with a truncated icosahedron (32-face sphere) by rotating it and manipulating individual face mechanisms (dodecahedrons and hexagonal pyramids) to solve puzzles or unlock story fragments.

## Controls and Input Methods
- Left-click drag on the background/sphere: Rotate the entire sphere.
- Left-click on a face: Select the face.
- Left-click drag on a selected face's mechanism: Manipulate the mechanism (tumble or rotate).

# UI
- A simple HUD for resetting the sphere or navigating.
- Selection highlighting on faces.

# Key Asset & Context
- `MemorySphereRoot`: The parent object in the scene.
- `Face_00`: Test pentagon face.
- `Face_12`: Test hexagon face (neighbor to Face_00).
- `DodecahedronMechanism`: Script for pentagonal tumble behavior.
- `HexagonalPyramidMechanism`: Script for hexagonal rotation behavior.
- `MemorySphereController`: Main input handler.

# Implementation Steps
1. **Backup & Cleanup**
   - **Description**: Verify the backup scene exists and remove any visible "red blocked-connection markers" (BlockedConnection_A_B) from the active scene hierarchy.
   - **Assigned role**: developer
   - **Dependencies**: None
   - **Parallelizable**: No

2. **Procedural Mesh Generation**
   - **Description**: Create a utility script to generate and save `Dodecahedron.asset`, `HexagonalPyramid.asset`, and `Socket.asset` meshes in `Assets/Features/RaviNimaStorySequence/Meshes`.
   - **Assigned role**: developer
   - **Dependencies**: None
   - **Parallelizable**: Yes

3. **Mechanism Script Refinement**
   - **Description**: Update `MemorySphereMechanism.cs` to ensure `DodecahedronMechanism` and `HexagonalPyramidMechanism` work correctly in local space (relative to the rotating sphere). Implement the snapping logic with correct face/angle alignment.
   - **Assigned role**: developer
   - **Dependencies**: None
   - **Parallelizable**: Yes

4. **Input Handler Update**
   - **Description**: Update `MemorySphereController.cs` to handle dragging mechanisms. If a face is selected and the drag starts on its mechanism, call `mechanism.OnDrag()`. Otherwise, rotate the sphere.
   - **Assigned role**: developer
   - **Dependencies**: Step 3
   - **Parallelizable**: No

5. **Scene Integration (Pentagon)**
   - **Description**: 
     - Select `Face_00`.
     - Disable/Remove its `FaceVisual` child.
     - Add a "Socket" child (using Socket mesh).
     - Add a "MechanismRoot" child with the `DodecahedronMechanism` script and the Dodecahedron mesh.
     - Ensure the dodecahedron is centered in the socket.
   - **Assigned role**: developer
   - **Dependencies**: Step 2, Step 3
   - **Parallelizable**: No

6. **Scene Integration (Hexagon)**
   - **Description**: 
     - Select `Face_12` (or another neighbor of Face_00).
     - Disable/Remove its `FaceVisual` child.
     - Add a "Socket" child.
     - Add a "MechanismRoot" child with the `HexagonalPyramidMechanism` script and the Hexagonal Pyramid mesh.
   - **Assigned role**: developer
   - **Dependencies**: Step 2, Step 3
   - **Parallelizable**: No

7. **Clearance & Spacing**
   - **Description**: 
     - Adjust the local position of the test mechanisms to be slightly outward-facing.
     - Implement a "Neighbor Separation" effect in `MemorySphereFace` or `MemorySphereController` that offsets adjacent faces slightly when a face is selected to avoid clipping during tumbling.
   - **Assigned role**: developer
   - **Dependencies**: Step 5, Step 6
   - **Parallelizable**: No

# Verification & Testing
- **Visual Check**: Open `Ravi_Nima_Story_Sequence` and ensure the sphere looks correct.
- **Rotation**: Rotate the sphere; mechanisms must stay anchored.
- **Tumbling**: Select the pentagon and drag; the dodecahedron should tumble and snap with a face outward.
- **Rotation (Hex)**: Select the hexagon and drag; the pyramid should rotate in 60° steps and snap.
- **Collision/Clipping**: Ensure the dodecahedron doesn't clip into neighbors during the tumble.
- **Persistence**: Save scene, close, and reopen to verify geometry.
