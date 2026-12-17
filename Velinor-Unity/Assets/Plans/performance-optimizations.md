# Project Overview
- **Game Title**: Velinor
- **High-Level Concept**: A narrative-driven exploration game with interactive comic-strip sequences and a "Mind Log" discovery system.
- **Players**: Single player
- **Render Pipeline**: URP (Ultra settings)
- **Target Platform**: PC (StandaloneWindows64)

# Performance Audit Summary
- **Shadows**: 7 shadow-casting Point Lights in the room generate 42 shadow maps (6 faces each). The 4096 shadow atlas is too small to fit these at full resolution, causing URP to downscale them and log warnings.
- **Loading Settings**: 
    - **Splash Screen**: Enabled (adds ~2s startup delay).
    - **Scripting Backend**: Mono (slower runtime and loading compared to IL2CPP).
    - **Resources**: 651 assets in `Resources/` (increases build size and slows startup).
    - **Sync APIs**: Frequent use of `Resources.Load` and `SceneManager.LoadScene`.

# Implementation Plan

## Phase 1: Resolve Shadow Atlas Warnings
- **Goal**: Eliminate "Reduced additional punctual light shadows resolution" warnings and improve shadow quality.
- **Action**: Increase the `Additional Lights Shadowmap Resolution` to **8192** in the `Ultra_PipelineAsset.asset`.
- **Reasoning**: This provides enough space for the 42 shadow maps required by the 7 shadow-casting point lights in the scene without resolution downscaling.

## Phase 2: Loading & Efficiency Optimizations
- **Goal**: Reduce startup time and eliminate frame hitches during gameplay.
- **Step 1: Project Settings**
    - Disable the Unity Splash Screen in Player Settings.
    - Switch Scripting Backend to **IL2CPP** for better performance and faster asset loading.
- **Step 2: Turbo-Load Pattern**
    - Implement a `LoadingOptimizer` script to boost `backgroundLoadingPriority` and `asyncUploadTimeSlice` during scene transitions.
- **Step 3: Replace Synchronous Calls**
    - Replace `SceneManager.LoadScene` with `LoadSceneAsync` in `ScreenSequenceController.cs`.
    - (Recommendation) Start a migration path from `Resources.Load` to **Addressables** for `MindLogImages`.

# Key Assets & Context
- **URP Asset**: `Assets/Starter Assets/Runtime/Settings/Ultra_PipelineAsset.asset` (to be modified)
- **Scripts to Modify**: 
    - `Assets/Scripts/ScreenSequenceController.cs` (Convert `LoadScene` to async)
- **New Scripts**:
    - `Assets/Scripts/Management/LoadingOptimizer.cs` (Global optimization during loads)

# Implementation Steps

1. **Modify URP Shadow Settings**
    - **Description**: Open `Ultra_PipelineAsset.asset` and set `m_AdditionalLightsShadowmapResolution` to 8192.
    - **Assigned role**: developer
    - **Dependencies**: None
    - **Parallelizable**: Yes

2. **Optimize Project Settings**
    - **Description**: Set `PlayerSettings.SplashScreen.show = false` and `PlayerSettings.SetScriptingBackend` to IL2CPP.
    - **Assigned role**: developer
    - **Dependencies**: None
    - **Parallelizable**: Yes

3. **Implement LoadingOptimizer**
    - **Description**: Create a script that boosts Unity's loading threads when a loading screen is active.
    - **Assigned role**: developer
    - **Dependencies**: None
    - **Parallelizable**: Yes

4. **Refactor ScreenSequenceController**
    - **Description**: Change `SceneManager.LoadScene` to `LoadSceneAsync` in `TeleportAfterDelay` coroutine.
    - **Assigned role**: developer
    - **Dependencies**: None
    - **Parallelizable**: Yes

# Verification & Testing
- **Shadows**: Verify the console no longer logs "Reduced additional punctual light shadows resolution" when entering `TalasRoom`.
- **Startup**: Measure the time from launch to the Title Screen (should be ~2s faster).
- **Loading**: Verify `ScreenSequenceController` teleports successfully and smoothly using the async API.
- **Stability**: Ensure IL2CPP build completes and runs without errors.
