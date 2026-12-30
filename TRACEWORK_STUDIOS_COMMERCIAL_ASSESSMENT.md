# Script Reuse Assessment: Velinor-Unity Project-Owned C# Scripts

> **CONFIDENTIAL — TraceWork Studios owner only. Do not share with contractors. Do not place in contractor-facing folders.**

This is an internal research document. It is not a product plan, a sales document, or a commitment to commercialize anything.

**Commercialization is secondary to completing Velinor.** Every finding below is a research possibility to revisit after the game ships. No item here should displace Velinor production work.

---

## 0. Scope, Method, Evidence, and Legend

### 0.1 Scope

- **In scope:** all 274 project-owned C# scripts listed in `AUDIT_MANIFEST_UNIFIED_274.csv` (repo root). All paths are relative to `Velinor-Unity\Assets\Scripts`.
- **Out of scope:** Unity package code, third-party asset folders, shaders, scenes, prefabs, and ProjectSettings. Those appear only where a script depends on them.
- **No repository files were modified.** This document is the only artifact produced.

### 0.2 Method

- Each script was assessed against the criteria in Section 2. Reuse judgments rest on file purpose, declared types, cross-file references, and project-wide text searches.
- Coupling was measured with case-sensitive text searches across all 274 files:
  - 190 files contain the text `Velinor`.
  - 122 files declare the `Velinor` namespace.
  - 110 was the figure given in the brief. The measured counts above are reported instead.
  - `StarterAssets`, `UMA`, and `Spine` were searched case-sensitively. Spine has no runtime use. Its matches are `HumanBodyBones.Spine` and bone-name strings. `UMA` code appears in `VelinorSceneSetup.cs` and `PlayerCharacterSetup.cs`; `ThirdPersonPlayerSetup.cs` mentions UMA only in a comment. `StarterAssets` appears in the scripts listed in Section 6.1.
  - Legacy `Input.*` calls appear in about 35 files. `UnityEngine.InputSystem` appears in about 28 files. `ProjectSettings` sets `activeInputHandler=1` (New Input System only), so legacy calls throw at runtime. This is recorded as an external and migration cost, not as Velinor coupling.
- Dependency counts are approximate. They count references to named game types outside namespace declarations.
- Product families and candidate groups are name- and purpose-based groupings. They are heuristics, not verified package boundaries.
- Technical defects cite `file:line` from the session evidence (`findings_compact.txt` and the per-batch evidence files). Items marked VERIFIED, CONFIRMED, or SUSPECTED keep the status from that evidence.

### 0.3 Evidence Sources

- Repository: `AUDIT_MANIFEST_UNIFIED_274.csv` (paths, indices, and line counts), and the script sources under `Velinor-Unity\Assets\Scripts`.
- Session evidence, read-only: script purpose and dependency list (274 rows), compact inventory (274 rows), per-batch evidence files, the findings list, and the historical Editor-utility GUID cross-reference. The historical cross-reference is used only as a secondary check, since Editor utilities are generally not commercial candidates.
- Main technical audit report (cited by filename as the technical source only).

### 0.4 Demand Evidence

**Market-demand evidence is UNVERIFIED for every item.** No demand data was found in the repository or the session evidence. Nothing in this document is a demand claim, a sales estimate, a revenue projection, a price, or a market-size figure.

### 0.5 Classification Legend

| Label | Meaning |
|---|---|
| **STRONG CANDIDATE** | Self-contained, distinctive, no Velinor type dependency beyond a namespace rename, no third-party dependency found. Still subject to the licensing and ownership gate. |
| **POSSIBLE CANDIDATE** | Generic core with some Velinor, legacy-input, or external dependency, or with defects, or useful only as part of a bundle. Extraction or cleanup is required first. |
| **INTERNAL STUDIO TOOL** | Editor or diagnostic utility useful to the studio. Not a commercial candidate. |
| **VELINOR-SPECIFIC** | Tied to Velinor content, lore, characters, rooms, UI, or data. Not reusable without rewriting. |
| **NOT ELIGIBLE / RESTRICTED** | Depends on StarterAssets, UMA, Spine, an asset-pack, or a game hub, or is a scene-specific setup tool. Blocked. |
| **INSUFFICIENT EVIDENCE** | The purpose or dependencies could not be confirmed from the available evidence. |

### 0.6 Recommendation Legend

INVESTIGATE, DEFER, INTERNAL ONLY, NOT SUITABLE. Every recommendation is subject to the licensing gate in Section 6.

---

## 1. Executive Summary

### 1.1 Counts per Classification

| Classification | Count |
|---|---:|
| STRONG CANDIDATE | 5 |
| POSSIBLE CANDIDATE | 75 |
| INTERNAL STUDIO TOOL | 15 |
| VELINOR-SPECIFIC | 142 |
| NOT ELIGIBLE / RESTRICTED | 28 |
| INSUFFICIENT EVIDENCE | 9 |
| **Total** | **274** |

The total is verified in Section 7.

### 1.2 Licensing Gate (blocks all commercialization)

Before any candidate is recommended for commercialization, the following must be verified:

1. **Ownership.** Confirm authorship of every candidate script. Confirm that no code was copied from tutorials, forums, or third-party asset packs.
2. **StarterAssets** (origin and license unverified). Referenced by 26 project-owned scripts, including `Core\VelinorPlayerController.cs` and `Core\VelinorStarterAssetsInputs.cs`. Any candidate that depends on StarterAssets is excluded (Section 6.1).
3. **UMA** (license unverified; not found in this checkout). Referenced by `PlayerCharacterSetup.cs` (UMA avatar) and `VelinorSceneSetup.cs` (reflection lookups). Both are NOT ELIGIBLE (Section 6.2).
4. **Spine** (license unverified). No script calls the Spine runtime; the matches are a Mecanim enum and a bone-name check. The Spine folders must still be checked for licensing before any Spine-related packaging (Section 6.3).
5. **Third-party asset folders** in `Velinor-Unity\Assets` with unverified licences, including the asset-pack editor tools (Section 6.4).
6. **Untracked origin files** `Audit-VelinorScripts.ps1` and `SceneManager.prefab` (Section 6.5).

Until items 1 to 6 are verified, every recommendation below is INVESTIGATE or DEFER. None is a go decision.

### 1.3 Top Three Credible Candidates

| Rank | Candidate package | Scripts | Recommendation |
|---|---|---|---|
| 1 | Hybrid 2.5D shadow kit | `Core\ShadowDecal.cs`, `Utils\SimpleBlobShadow.cs`, `Utils\TableDepthOverlay.cs` (STRONG); `Utils\SpriteShadow.cs`, `Utils\CharacterSnapshotShadow.cs` (POSSIBLE) | **INVESTIGATE** (after the licensing gate and the shader rename) |
| 2 | Glow and VFX utility kit | `WireSparks.cs`, `MachinePulseGlow2D.cs` (STRONG); `MachinePulseGlow.cs`, `MachineShimmer.cs`, `MachineShimmer2D.cs`, `Utils\PulsingGlow.cs`, `CableGlow.cs`, `SpectrumCycleLight.cs`, and others (POSSIBLE) | **INVESTIGATE** (after defect fixes) |
| 3 | Character animation utility kit | `Utils\CharacterBoneController.cs`, `Utils\CharacterHeadEyeController.cs`, `Utils\HandRelaxer.cs`, `Utils\SimpleCoatFollow.cs`, `Utils\PlayerBodyCustomizer.cs`, `Utils\KeepWorldRotation.cs`, `Utils\Billboard.cs`, `WalkCycleViewer.cs` (POSSIBLE) | **INVESTIGATE** (after defect fixes; the bone-sequencer dependency is excluded) |

Dialogue, scene transitions, and inventory kits are DEFER because of heavy Velinor type dependencies. Legacy-input movement controllers are DEFER until the input migration is done.

### 1.4 Notes

- Developer demand is UNVERIFIED for all candidates.
- No project-owned tests or demo scenes were found. `Velinor-Unity\Assets\Tests` contains no files.
- No `.asmdef` or `.asmref` exists under `Scripts`. Any package would need assembly definitions.

## 2. Assessment Criteria Applied

Each script was scored against these criteria. The scores appear in the group reasons (Sections 4 and 5).

1. **Reusability outside Velinor.** Does the core logic work without game-specific types, scenes, or content?
2. **Independence.** Count of Velinor types, Velinor namespace uses (a rename only if no other coupling), StarterAssets, UMA, Spine, asset-pack, and legacy-input dependencies.
3. **Distinctiveness and developer value.** Does the script solve a specific problem that Unity does not solve out of the box?
4. **Technical maturity.** Defects found in the evidence, dead code, null safety, edit-mode behavior, and per-frame lookups.
5. **Efficiency, stability, configurability.** Per-frame allocations, `Find` calls, material leaks, and serialized configuration.
6. **Packaging effort and external dependencies.** Assembly definitions, renames (namespace, shader, menu strings), input migration, and Unity packages (for example the Input System and URP).
7. **Documentation, examples, demo scenes, tests.** None were found in project sources. Recorded as a gap for every candidate.
8. **Developer-demand evidence.** UNVERIFIED for every candidate. No evidence was found.
9. **Ownership and licensing.** The gate in Section 1.2 and Section 6 applies to every candidate. StarterAssets, UMA, Spine, and asset-pack dependencies block recommendation.

**Classification rules used in practice:**

- STRONG requires no Velinor type dependency (a namespace-only rename is tolerated), no legacy-input or third-party dependency, a distinctive purpose, and substantive logic.
- Short commodity effects (30 to 60 lines) are POSSIBLE only as members of a bundle.
- Lore-named classes (Glyph, Triglyph, Codex, Memory, Saori, Machine) are VELINOR-SPECIFIC unless the code is generic and the name is the only tie.
- A generic core with a few named game-type references is POSSIBLE, and the extraction cost is stated.
- Legacy `Input.*` controllers are POSSIBLE only with an input-migration cost stated. They are VELINOR-SPECIFIC if they are also game-coupled.

## 3. Product-Family Evaluation

Each family is a research possibility, not a predetermined product. Dependency counts are approximate and count references to named game types, excluding namespace lines. Velinor-type counts come from the coupling scan.

### 3.1 Hybrid 2.5D Character and Environment Integration

- **Scripts:** `Core\ShadowDecal.cs` (59), `Utils\SimpleBlobShadow.cs` (267), `Utils\TableDepthOverlay.cs` (270), `Utils\SpriteShadow.cs` (269), `Utils\CharacterSnapshotShadow.cs` (262), `Utils\VelinorBlink.cs` (271, VELINOR-SPECIFIC).
- **Velinor coupling:** low. `ShadowDecal`, `SimpleBlobShadow`, and `TableDepthOverlay` have no Velinor type reference. `SpriteShadow` and `SimpleBlobShadow` have namespace-only references. `CharacterSnapshotShadow` references the shader `Velinor/PlayerSnapshotShadow` at line 121. `CharacterSnapshotShadow` is also used by `PlayerController2D5` (one type reference).
- **Shaders:** `Custom/SpriteSilhouette` (generic name, found in `SpriteShadow.cs:103`). `Velinor/PlayerSnapshotShadow` must be renamed before extraction.
- **Assessment:** the most credible family. Minimal game coupling and a distinctive 2.5D purpose. Renames and defect fixes are needed.

### 3.2 Dialogue-Driven Gameplay Orchestration

- **Scripts:** `Core\DialogueManager.cs` (16), `Core\DialogueMode.cs` (17), `Core\DialogueTypes.cs` (18), `Core\BeatData.cs` (9), `UI\DialogueUIController.cs` (231), `UI\DialogueTransitionFade.cs` (230), `UI\VoiceoverManager.cs` (258), `StartDialogueOnTrigger.cs` (210, NOT ELIGIBLE), `SimpleNPC.cs` (61, INSUFFICIENT), `Dialogue\DialogueMindLogHandler.cs` (72, VELINOR-SPECIFIC), `Core\NPCDialogueDriver.cs` (45, VELINOR-SPECIFIC).
- **Velinor coupling:** high in the orchestration core. `DialogueManager` has about 70 references to game types (`DialogueUIController`, `PortraitManager`, `VoiceoverManager`, and `GameFlags` among them). `DialogueUIController` has about 12. `DialogueTransitionFade` has about 5 (including `GlyphDepthAdjusterTrigger`). `SimpleNPC` uses `DialogueManager.Instance`.
- **Assessment:** the orchestration is the core of the game's narrative system. Extracting it requires a rewrite of the data model. The UI pieces are more separable (`PortraitManager` has zero game-type references; `VoiceoverManager` has zero).

### 3.3 Persistent UI and Scene Transitions

- **Scripts:** `SceneTransitionManager.cs` (202), `SceneSpawnManager.cs` (201), `ProximityTransitionZone.cs` (193), `SpawnPoint.cs` (208), `Interactions\SceneTransitionController.cs` (150), `Management\LoadingOptimizer.cs` (169), `RitualSequence.cs` (194, also listed under puzzles), `UI\UIPersistenceManager.cs` (256), `Management\GlobalStateManager.cs` (168, VELINOR-SPECIFIC), `SceneGraph.cs` (195, INSUFFICIENT), `SceneNode.cs` (196, INSUFFICIENT).
- **Velinor coupling:** medium. `SceneSpawnManager` has about 17 game-type references, including `PlayerController2D5.Teleport` (lines 86–91). `ProximityTransitionZone` uses a static spawn write (line 187) and a legacy `Input.GetKeyDown` (line 163). `SceneTransitionManager` has no direct game-type references, but uses `GameObject.Find("FadeOverlay")` (line 62) and `FindAnyObjectByType<CanvasGroup>` (line 69).
- **Assessment:** the generic pattern (fade, transition, spawn) is reusable. The current code relies on `PlayerController2D5` and static state. Re-architecture is needed.

### 3.4 Glyph and Puzzle Systems

- **Scripts:** `GlyphPanel.cs` (133), `GlyphVFX.cs` (134), `Core\GlyphVisualEffect.cs` (33), `MemorySequence.cs` (173), `UI\TriglyphPuzzleController.cs` (254), `ScreenSequenceController.cs` (206), `RitualSequence.cs` (194), and all `Core\Glyph*` and `Memory*` scripts.
- **Velinor coupling:** high. Glyph, Triglyph, Memory, and Codex scripts are lore-named and reference game data (`Core\GlyphsDatabase.cs`, `Core\MemorySlot.cs`, `Core\Codex\MemoryCombineSystem.cs`). `UI\TriglyphPuzzleController` uses string-based `GameObject.Find` lookups.
- **Assessment:** not a credible reuse family. The generic pieces (`UI\GlyphPulseAnimator.cs`, `UI\GlyphGridPagination.cs`) are classified as UI utilities in Section 4.

### 3.5 Inventory, Crafting, and Tool Management

- **Scripts:** `Inventory\InventoryService.cs` (153), `Inventory\ItemDatabase.cs` (155), `Inventory\ItemDefinition.cs` (156), `Inventory\ItemPickupData.cs` (157), `Inventory\SchematicDefinition.cs` (158), `Inventory\WorldItemPickup.cs` (159), `Inventory\InventoryItemEntryUI.cs` (152), `Inventory\InventoryUIPanel.cs` (154), `UI\InventoryPanelUI.cs` (237), `UI\InventoryUIBootstrap.cs` (238), `Interactions\ToolSystem.cs` (151), `UI\InventoryManagerUI.cs` (236, VELINOR-SPECIFIC), `UI\TradeUIPanel.cs` (253, VELINOR-SPECIFIC).
- **Velinor coupling:** medium to high. `InventoryUIPanel` has about 10 game-type references. `InventoryPanelUI` has about 4. `ItemDefinition`, `ItemDatabase`, `ItemPickupData`, and `SchematicDefinition` each have one to three references and are the least coupled. `InventoryService` uses `Velinor.Persistence.EffectiveState` (a namespace-level dependency on persistence). `ToolSystem` imports `Velinor.Inventory`.
- **Assessment:** the data types and the service are the most reusable part. Crafting schematics and tool logic are the most Velinor-shaped. Persistence coupling must be resolved first.

### 3.6 Unity Editor Automation and Diagnostics

- **Scripts:** `Editor\ConsoleLogFilter.cs` (84), `Editor\LayerSetup.cs` (105), `Editor\CleanupMissingScripts.cs` (81), `Editor\CleanupSceneIssues.cs` (83), `Editor\DiagnosticCanvas.cs` (92), `Editor\DiagnosticCanvas_v2.cs` (93), `Editor\VerifyUISetup.cs` (126), `Editor\ScriptDiagnostics.cs` (113), `Editor\CameraDebugSetup.cs` (79), `Editor\DiagnosePlayerMismatch.cs` (91), `Editor\CharacterBoneControllerEditor.cs` (80), `Editor\AssetPackManager.cs` (78, NOT ELIGIBLE), and `Data\DataLoadTest.cs` (68).
- **Velinor coupling:** low for generic diagnostics (`ConsoleLogFilter`, `ScriptDiagnostics`, `CleanupMissingScripts`, `LayerSetup`). Scene-setup and player-setup tools reference Velinor scene names and StarterAssets. Those are classified NOT ELIGIBLE or VELINOR-SPECIFIC.
- **Assessment:** generic diagnostics are useful internal tools. They are classified as INTERNAL STUDIO TOOL. `AssetPackManager` is blocked by the licensing gate.

### 3.7 Family Summary

| Family | Credible scripts (STRONG or POSSIBLE) | Velinor coupling | Assessment |
|---|---:|---|---|
| 2.5D shadows | 5 | Low (one shader name) | Most credible |
| Glow and VFX | about 10 | Low | Credible |
| Character animation | about 10 | Low to medium (`AnimationSequencer` depends on `CharacterBoneController`) | Credible after fixes |
| Dialogue | 7 | High | DEFER |
| Scene transitions | 7 | Medium (`PlayerController2D5`, static state) | DEFER |
| Glyph and puzzles | 0 (UI utilities only) | High | Not reusable as a family |
| Inventory | 11 | Medium to high (persistence coupling) | DEFER |
| Editor diagnostics | 0 (INTERNAL STUDIO TOOL, 15 scripts) | Low to medium | Internal only |

## 4. Credible Candidate Dossiers

Each dossier covers one candidate package. Each STRONG or POSSIBLE script appears in at least one dossier. Field numbers match the 11-field template. Line counts are from the manifest. "UNVERIFIED" marks anything not confirmed in the evidence.

### 4.1 D1: Hybrid 2.5D Shadow Kit

1. **Scripts and dependencies.**
   - STRONG: `Core\ShadowDecal.cs` (224), `Utils\SimpleBlobShadow.cs` (60), `Utils\TableDepthOverlay.cs` (68).
   - POSSIBLE: `Utils\SpriteShadow.cs` (216), `Utils\CharacterSnapshotShadow.cs` (218).
   - Chain: `SpriteShadow` and `CharacterSnapshotShadow` depend on a silhouette shader. `CharacterSnapshotShadow` is referenced by `PlayerController2D5.cs` (187, the game hub, NOT ELIGIBLE). The three STRONG scripts have no internal chain.
2. **Product function (research possibility).** A small set of Unity components for sprite or billboard characters in 3D and URP environments: blob and decal shadows, table-depth overlays, and character silhouette shadows.
3. **Intended developer audience.** Unity developers building 2.5D or sprite-based scenes in URP.
4. **Existing features and strengths.** Compact scripts. Three of five have no Velinor type reference. No legacy input. Distinctive 2.5D purpose.
5. **Velinor-specific dependencies to extract.**
   - Shader `Velinor/PlayerSnapshotShadow` at `Utils\CharacterSnapshotShadow.cs:121`. The shader file is `Assets\Shaders\PlayerSnapshotShadow.shader`. It must be renamed.
   - Namespace `Velinor.Utils` in `SpriteShadow.cs`, `SimpleBlobShadow.cs`, `TableDepthOverlay.cs`, and `CharacterSnapshotShadow.cs` (rename only).
   - `PlayerController2D5.cs` uses `CharacterSnapshotShadow` (hub coupling).
   - Shader `Custom/SpriteSilhouette` (generic name, `SpriteShadow.cs:103`) is in `Assets\Shaders\SpriteSilhouette.shader`. Its origin is UNVERIFIED.
6. **Known defects and limitations.**
   - `Utils\SimpleBlobShadow.cs:33,42,45`: with no parent, the Y offset accumulates each frame (latent). ExecuteAlways writes in edit mode (SUSPECTED).
   - `Utils\SpriteShadow.cs`: stale class comment about self-disable (from the audit findings). `Awake` and `OnDisable` are dead hooks (from the audit findings). Child `SpriteShadow_Visual` is created with `HideFlags.None` (from the audit findings) and is recorded as persisted in the TalasRoom scene. Shader is looked up by name (line 103).
   - `Utils\CharacterSnapshotShadow.cs`: `[ExecuteAlways]` renders in edit mode (from the audit findings). Shader lookup by name (line 121).
   - `Utils\TableDepthOverlay.cs`: null-safety of serialized references UNVERIFIED.
   - `Core\ShadowDecal.cs`: no defect entries in the findings list. Runtime behavior not tested.
7. **Packaging and testing requirements.** Assembly definition. Neutral namespace. Shader rename. Fix edit-mode behavior and the persisted child object. Sample scene and unit tests (none exist). A short usage guide. Target URP 17.4.0 and Unity 6000.4.11f1 (from the evidence).
8. **Ownership and licensing questions.** Confirm authorship of both shaders and the silhouette shader's origin. Confirm no copied shader code. Gate in Section 1.2 applies.
9. **Market-demand evidence.** UNVERIFIED. No evidence in repository or session.
10. **Packaging complexity.** LOW for the three STRONG scripts. MEDIUM for the two POSSIBLE scripts (shader rename and edit-mode fixes).
11. **Recommendation.** **INVESTIGATE.** Start with `ShadowDecal`, `SimpleBlobShadow`, and `TableDepthOverlay`. Defer the sprite components until the shader rename and edit-mode fixes are done.

### 4.2 D2: Glow, VFX, and Environment-Lighting Kit

1. **Scripts and dependencies.**
   - STRONG: `WireSparks.cs` (133), `MachinePulseGlow2D.cs` (83).
   - POSSIBLE: `MachinePulseGlow.cs` (70, duplicates the 2D pulse), `MachineShimmer.cs` (121), `MachineShimmer2D.cs` (274), `Utils\PulsingGlow.cs` (31), `CableGlow.cs` (79), `SpectrumCycleLight.cs` (41), `AmbientLayerController.cs` (94), `SFX.cs` (24), `CameraShake.cs` (81), `PlayerReactiveLighting.cs` (137), `DayNightController.cs` (131).
   - Chain: none that are required internally (per the purpose list). `MachineOverload.cs` and `GlowPulseController.cs` are VELINOR-SPECIFIC and are not part of this kit. `SpectrumCycleLight.cs` sits at the scripts root.
2. **Product function (research possibility).** A set of effect components: emissive pulses, shimmer, sparks, cable glow, light cycling, ambient and day-night lighting, camera shake, and reactive lighting for URP scenes.
3. **Intended developer audience.** Unity developers adding feedback effects and ambient lighting to URP scenes.
4. **Existing features and strengths.** Broad coverage of commonly needed effects. Minimal game-type coupling in the generic components. Clear, small units.
5. **Velinor-specific dependencies to extract.** No Velinor type reference in the candidate scripts. Names referencing "Machine" are lore-flavored but the code is generic. Rename the class and menu strings. `PlayerReactiveLighting` uses `GameObject.Find` lookups by name (VERIFIED) and must be made configurable.
6. **Known defects and limitations.**
   - `WireSparks.cs`: `sparkParticlePrefab` is not null-checked (about line 40). With `sparkCount` of zero or less, `activeSparks[0]` throws (line 62). `SetSparkFrequency` assigns seconds, not Hz, and has no caller.
   - `MachineShimmer.cs:36,79-81`: `materialInstances` is null after the early return, so `Update` throws each frame. `:28,68,101`: `isFlickering` latches. Material instances are never destroyed.
   - `MachineShimmer2D.cs:122`: NaN when `sparkleCount` is 0. `:245,271`: textures and sprites are never destroyed.
   - `MachinePulseGlow.cs`: `emissionMaterialInstance` is never destroyed (leak). Duplicates `MachinePulseGlow2D` (CONFIRMED).
   - `Utils\PulsingGlow.cs:28`: `.material` creates per-renderer instances each frame (VERIFIED).
   - `DayNightController.cs:14,48,78-80`: `ExecuteAlways` with no play-mode guard, so it writes `RenderSettings` in edit mode (VERIFIED).
   - `PlayerReactiveLighting.cs`: `sharedMaterials` is mutated (VERIFIED). `GameObject.Find` lookups (VERIFIED).
   - `CameraShake.cs`, `SFX.cs`, `AmbientLayerController.cs`, `CableGlow.cs`, `SpectrumCycleLight.cs`: no defect entries in the findings list. Runtime behavior not tested.
7. **Packaging and testing requirements.** Consolidate the three machine-glow scripts into one pulse and one shimmer. Fix the `Update` null path, the NaN, and the leaks. Remove `DayNightController`'s edit-mode writes. Replace `Find` lookups with serialized references. Add tests for the zero-count paths. Sample scene (none exists).
8. **Ownership and licensing questions.** Confirm whether the materials and shaders used by these scripts come from a third-party pack (UNVERIFIED). Gate applies.
9. **Market-demand evidence.** UNVERIFIED.
10. **Packaging complexity.** MEDIUM. The defect fixes span many files, and the machine-glow pair overlaps.
11. **Recommendation.** **INVESTIGATE**, after consolidating the duplicate machine-glow scripts and fixing the defects above.

### 4.3 D3: Character Animation Utility Kit

1. **Scripts and dependencies.**
   - POSSIBLE core: `Utils\CharacterBoneController.cs` (334), `Utils\CharacterHeadEyeController.cs` (359), `Utils\Billboard.cs` (32), `Utils\KeepWorldRotation.cs` (52), `Utils\HandRelaxer.cs` (87), `Utils\SimpleCoatFollow.cs` (149), `Utils\PlayerBodyCustomizer.cs` (75), `WalkCycleViewer.cs` (80).
   - POSSIBLE, dependent: `Animation\AnimationSequencer.cs` (285, depends on `Velinor.Utils.CharacterBoneController`).
   - POSSIBLE, unused: `PostureCorrection.cs` (57, 0 callers).
   - Chain: `AnimationSequencer` requires `CharacterBoneController`. Other scripts are independent.
2. **Product function (research possibility).** Runtime bone and head controllers for humanoid rigs, with look-at, blink, coat and cloth following, body-shape customization, billboards, and walk-cycle viewing.
3. **Intended developer audience.** Unity developers working with humanoid rigs in Mecanim.
4. **Existing features and strengths.** Largely game-independent. No game-type references in the core controllers. `Billboard` and `CharacterBoneController` have only namespace hits.
5. **Velinor-specific dependencies to extract.**
   - Namespace `Velinor.Utils` in most files (rename only).
   - `KeepWorldRotation.cs` class `FollowTransformFixed` does not match the file name. Prefabs reference `KeepWorldRotation` (VERIFIED). Renaming breaks those references, so migrate prefab references first.
   - `AnimationSequencer` depends on `CharacterBoneController`. Keep it out of the first release.
   - Bone lookup by name (`SimpleCoatFollow`, SUSPECTED) assumes the Velinor rig naming. Make the naming configurable.
   - `HumanBodyBones.Spine` (Unity enum) is not Spine runtime. No Spine dependency.
6. **Known defects and limitations.**
   - `Utils\CharacterHeadEyeController.cs:83,87,234`: `blinkRotationAxis` is a float, not the enum (from the audit findings). `Start` has no null guard for bones (from the audit findings).
   - `Utils\HandRelaxer.cs:39,52`: `initialRotations` is written but never read (CONFIRMED).
   - `Utils\SimpleCoatFollow.cs`: `ResetBones` duplicates the left and right loop bodies (CONFIRMED).
   - `Utils\PlayerBodyCustomizer.cs:5`: `[ExecuteInEditMode]`. `OnValidate` rewrites property blocks in edit mode (from the audit findings).
   - `WalkCycleViewer.cs:9,60`: `rotationSpeed` is overwritten through `ref` in `SmoothDampAngle`. `animator` is unguarded (lines 17, 64, 68).
   - `PostureCorrection.cs`: accumulating `Rotate` (SUSPECTED). No callers, so likely dead code.
   - `Animation\AnimationSequencer.cs:242-255`: exported clip curves are flat zero.
7. **Packaging and testing requirements.** Rename namespaces. Migrate `KeepWorldRotation` prefab references. Add a configurable bone-naming map. Test on at least one humanoid rig. Add edit-mode guards. Sample scene and tests (none exist).
8. **Ownership and licensing questions.** The rigs, models, and animation clips used with these scripts are Velinor assets and are excluded. Confirm the scripts were not derived from third-party character tools. Gate applies.
9. **Market-demand evidence.** UNVERIFIED.
10. **Packaging complexity.** MEDIUM.
11. **Recommendation.** **INVESTIGATE**, for the core controllers and `Billboard` and `KeepWorldRotation` only. `AnimationSequencer` and `PostureCorrection` are DEFER.

### 4.4 D4: Scene Transition and Spawn Kit

1. **Scripts and dependencies.**
   - POSSIBLE: `SceneTransitionManager.cs` (122), `SceneSpawnManager.cs` (117), `ProximityTransitionZone.cs` (192), `SpawnPoint.cs` (26), `Interactions\SceneTransitionController.cs` (52), `Management\LoadingOptimizer.cs` (46), `RitualSequence.cs` (153, placed here by the original group; it is a sequencer and 0 callers).
   - Chain: `ProximityTransitionZone` writes the static spawn state that `SceneSpawnManager` reads. `SpawnPoint` is tied to `SceneSpawnManager`. `SceneTransitionController` calls the manager.
2. **Product function (research possibility).** Fade-based scene transitions, spawn-point placement, and proximity-triggered loading, with a loading optimizer.
3. **Intended developer audience.** Unity developers building multi-scene games with fades and spawn points.
4. **Existing features and strengths.** The transition pattern is generic. A loading optimizer exists.
5. **Velinor-specific dependencies to extract.**
   - `SceneSpawnManager` has about 17 game-type references, including `PlayerController2D5.Teleport` (lines 86 to 91). This is the main extraction cost.
   - Static `nextSpawnID` is written by `ProximityTransitionZone.cs:187` and read by `PlayerCharacterSetup.cs:187` (NOT ELIGIBLE). Cleared at line 114 even when unmatched (SUSPECTED).
   - `ProximityTransitionZone.cs:163` uses legacy `Input.GetKeyDown`.
   - `SceneTransitionManager.cs:62` uses `GameObject.Find("FadeOverlay")`. Line 69 uses `FindAnyObjectByType<CanvasGroup>`.
   - `RitualSequence.cs` has no callers in this project, so its game dependency is unclear.
6. **Known defects and limitations.**
   - `SceneTransitionManager.cs:76`: no re-entry guard at `TransitionToScene`. Fallback `FindAnyObjectByType<CanvasGroup>` (line 69) may return the wrong object. `LoadSceneAsync` null check UNVERIFIED.
   - `SceneSpawnManager.cs`: `TriggerSpawn` clears the static `nextSpawnID` at line 114 (verified). Scene-load handling runs on every load (SUSPECTED).
   - `Interactions\SceneTransitionController.cs:15`: `OnTriggerEnter` has no visible re-entry guard (UNVERIFIED beyond the line).
   - `ProximityTransitionZone.cs`: `FindWithTag("Player")` (line 141). Legacy `Input.GetKeyDown` (line 163). Static spawn write. `SceneTransitionManager.Instance.TransitionToScene` is called with no null check (line 189, verified).
   - `Management\LoadingOptimizer.cs`: `Boost` without `Restore` persists (from the audit findings).
   - `SpawnPoint.cs`: spawnID collisions UNVERIFIED.
   - `RitualSequence.cs`: when `requireSequence` is true, `steps[currentStep]` can index past the end (VERIFIED).
7. **Packaging and testing requirements.** Replace the `PlayerController2D5` dependency with a Transform or interface. Replace static spawn state with a service. Migrate legacy input. Add re-entry guards. Add tests for spawn and transition sequences. Sample scene (none exists).
8. **Ownership and licensing questions.** Confirm the fade overlay and transition UI assets are not third-party (UNVERIFIED). Gate applies.
9. **Market-demand evidence.** UNVERIFIED.
10. **Packaging complexity.** HIGH. The re-architecture is needed before extraction.
11. **Recommendation.** **DEFER.** The core pattern is reusable, but the spawn state and player-hub coupling must be redesigned after Velinor is complete.

### 4.5 D5: Dialogue-Driven Gameplay Kit

1. **Scripts and dependencies.**
   - POSSIBLE: `Core\DialogueManager.cs` (1037), `Core\DialogueMode.cs` (11), `Core\DialogueTypes.cs` (16), `Core\BeatData.cs` (133), `UI\DialogueUIController.cs` (1068), `UI\DialogueTransitionFade.cs` (154), `UI\VoiceoverManager.cs` (191).
   - Chain: `DialogueManager` depends on `DialogueUIController`, `PortraitManager`, and `VoiceoverManager`. `DialogueUIController` depends on `DialogueManager` and `DialogueTransitionFade`. `DialogueTransitionFade` references `GlyphDepthAdjusterTrigger` (VELINOR).
   - Related, excluded: `StartDialogueOnTrigger.cs` (NOT ELIGIBLE, StarterAssets). `SimpleNPC.cs` (INSUFFICIENT) uses `DialogueManager.Instance`.
2. **Product function (research possibility).** A dialogue runtime with beats, speaker mode, portraits, voiceover, and transition fades, driven by data.
3. **Intended developer audience.** Narrative-game developers in Unity who need a configurable dialogue runner.
4. **Existing features and strengths.** A wide feature set, with clear data types (`DialogueMode`, `DialogueTypes`, `BeatData`).
5. **Velinor-specific dependencies to extract.**
   - `DialogueManager` has about 70 game-type references (including `GameFlags`, which is VELINOR-SPECIFIC). This is the main extraction cost.
   - `DialogueUIController` has about 12. `DialogueTransitionFade` has about 5.
   - `UI\DialogueUIController.cs` disables the shared "Player" action map (VERIFIED). `UI\InventoryManagerUI.cs:212` does the same (VELINOR).
   - Narrative content, speaker names, and voice assets are Velinor content and are excluded.
6. **Known defects and limitations.**
   - `Core\DialogueManager.cs:49,181,236`: `dialogueUI` is cached without null checks (from the audit findings).
   - `Core\DialogueManager.cs:580-594`: remnant effects are unused (from the audit findings).
   - `Core\DialogueManager.cs:154,835,1021`: `GameObject.Find` with NPC names. `:748,860`: `GameFlags.Set` (VELINOR-SPECIFIC dependency, verified).
   - `UI\DialogueUIController.cs:58-82`: subscribe and unsubscribe mismatch (from the audit findings). `:86`: disables `playerActionMap` (verified).
   - `UI\VoiceoverManager.cs:35`: `DontDestroyOnLoad` without a singleton guard (from the audit findings).
7. **Packaging and testing requirements.** Decouple from `GameFlags` and the portrait and voiceover managers through interfaces. Fix the subscription mismatch and the map-disable behavior. Add tests for beat progression and the legacy path. Sample dialogue data and a demo scene (none exist).
8. **Ownership and licensing questions.** The evidence includes a third-party "HeneGames" Dialogue System asset in `Velinor-Unity\Assets`. Confirm that the Velinor dialogue code does not derive from it, and that it is not a copy (UNVERIFIED). Narrative text ownership is a studio question, separate from code ownership. Gate applies.
9. **Market-demand evidence.** UNVERIFIED. Dialogue tools are a crowded area, but no demand data was found and none is stated here.
10. **Packaging complexity.** HIGH.
11. **Recommendation.** **DEFER.** Resolve the third-party overlap question first. Extraction requires a data-model rewrite.

### 4.6 D6: Inventory and Item-Data Kit

1. **Scripts and dependencies.**
   - POSSIBLE: `Inventory\ItemDefinition.cs` (108), `Inventory\ItemDatabase.cs` (90), `Inventory\ItemPickupData.cs` (58), `Inventory\SchematicDefinition.cs` (37), `Inventory\InventoryService.cs` (333), `Inventory\WorldItemPickup.cs` (109), `Inventory\InventoryItemEntryUI.cs` (206), `Inventory\InventoryUIPanel.cs` (205), `UI\InventoryPanelUI.cs` (167), `UI\InventoryUIBootstrap.cs` (121), `Interactions\ToolSystem.cs` (209).
   - Chain: `InventoryService` uses `ItemDatabase`, `ItemDefinition`, and `EffectiveState` (persistence, VELINOR). `InventoryUIPanel` and `InventoryPanelUI` depend on the service. `ToolSystem` imports `Velinor.Inventory`.
   - Related, excluded: `InventoryManagerUI.cs` (236) and `TradeUIPanel.cs` (253) are VELINOR-SPECIFIC.
2. **Product function (research possibility).** Item definitions and database, an inventory service with pickups, schematics for crafting, and inventory UI panels.
3. **Intended developer audience.** Unity developers building item, inventory, and crafting systems.
4. **Existing features and strengths.** Data-first item definitions. Schematic concept for crafting. Clear split between data and service.
5. **Velinor-specific dependencies to extract.**
   - `InventoryUIPanel`: about 10 game-type references. `InventoryPanelUI`: about 4.
   - `ItemDefinition`: about 3. `ItemDatabase`, `ItemPickupData`, `SchematicDefinition`: about 1 each.
   - `InventoryService` uses `Velinor.Persistence.EffectiveState` (persistence coupling).
   - `ToolSystem` imports the `Velinor.Inventory` namespace.
   - Item names, art, and tool content are Velinor content and are excluded.
6. **Known defects and limitations.**
   - `Inventory\ItemPickupData.cs`: `pickupId` is auto-filled with no uniqueness check (from the audit findings).
   - `Inventory\WorldItemPickup.cs:31,49,76`: null `ItemDefinition` and `Instance` (from the audit findings).
   - `Inventory\InventoryUIPanel.cs:146`: `Resources.GetBuiltinResource<Font>("Arial.ttf")` (verified). This is a built-in font lookup that is fragile under URP and needs review.
   - `Interactions\ToolSystem.cs:2`: `using Velinor.Inventory` (verified). Null-handling and static `Instance` use are UNVERIFIED.
   - `Inventory\InventoryService.cs:97`: `DontDestroyOnLoad` (verified). Other null-handling UNVERIFIED.
7. **Packaging and testing requirements.** Decouple persistence through an interface. Remove the static `Instance` pattern or make it consistent. Add null guards. Add tests for ID uniqueness and schematic resolution. Sample item set (none exists).
8. **Ownership and licensing questions.** Item icons, sprites, and names are Velinor content. Confirm no third-party inventory-UI asset was used (UNVERIFIED). Gate applies.
9. **Market-demand evidence.** UNVERIFIED.
10. **Packaging complexity.** HIGH. Persistence and UI coupling must be resolved.
11. **Recommendation.** **DEFER.** The data types are the first candidates to revisit after Velinor ships.

### 4.7 D7: UI Utility Components

1. **Scripts and dependencies.**
   - POSSIBLE: `UI\GlyphPulseAnimator.cs` (149), `UI\NotificationPanelController.cs` (213), `UI\PortraitManager.cs` (202), `UI\ScrollRectViewportFixer.cs` (82), `UI\UIButtonHover.cs` (112), `UI\UIPersistenceManager.cs` (41), `UI\UIPulseEffect.cs` (47), `ScreenPanelAnimator.cs` (263, scripts root).
   - Chain: these are largely independent MonoBehaviours. `NotificationPanelController` is called from `Core\NPCDialogueDriver`. `PortraitManager` is used by `DialogueManager`.
2. **Product function (research possibility).** A small set of reusable UI behaviours: panel animation, hover and pulse effects, scroll-viewport repair, portrait fades, and a persistent UI root.
3. **Intended developer audience.** Unity UI developers who need common polish components for menus and HUDs.
4. **Existing features and strengths.** Narrow, single-purpose components. `ScreenPanelAnimator` offers several animation types. `ScrollRectViewportFixer` addresses a common ScrollRect setup problem.
5. **Velinor-specific dependencies to extract.**
   - `UI\GlyphPulseAnimator.cs`: 2 Glyph references (VELINOR).
   - `UI\NotificationPanelController.cs`: 2 references (Codex and the Input System). Its caller in `NPCDialogueDriver` is VELINOR-SPECIFIC.
   - `UI\UIPersistenceManager.cs`: 2 references to the Velinor persistence namespace.
   - `UI\PortraitManager.cs`: no direct hits, but it is called by `DialogueManager`, which is in D5.
   - `UI\ScrollRectViewportFixer.cs` and `UI\UIButtonHover.cs`: 1 Velinor reference each. `UI\UIPulseEffect.cs`: 1.
   - `ScreenPanelAnimator.cs`: no hits.
6. **Known defects and limitations.**
   - `UI\PortraitManager.cs:93-94`: `StopCoroutine` is given a new iterator instance, so the earlier fade is not stopped and fades overlap (VERIFIED). `:30-66`: `DontDestroyOnLoad` with no singleton guard (VERIFIED).
   - `UI\NotificationPanelController.cs:108-110`: `Update()` re-activates the canvas each frame, which masks the cause (VERIFIED). `NPCDialogueDriver` calls `FindAnyObjectByType<NotificationPanelController>` every frame while the player is in range (VERIFIED, Core\NPCDialogueDriver.cs Update).
   - `UI\GlyphPulseAnimator.cs`: `OnEnable` captures the pulsed scale as the new base, so values compound across toggles (VERIFIED). No callers (SUSPECTED).
   - `ScreenPanelAnimator.cs`: animation methods dereference `rectTransform` without a null check (VERIFIED). `AnimationType.Custom` is a TODO with no animation (VERIFIED, line 108).
   - `UI\UIButtonHover.cs` and `UI\UIPulseEffect.cs`: both write `localScale` every frame. Co-location is UNVERIFIED and would conflict.
   - `UI\ScrollRectViewportFixer.cs`: idempotence on an existing viewport is UNVERIFIED.
7. **Packaging and testing requirements.** Rename `Velinor` branding. Fix the coroutine, guard, and null-handling issues above. Replace the `FindAnyObjectByType` polling with events. Confirm the `localScale` conflict and the `ScrollRect` behavior in a scene. Add PlayMode tests for the animators and EditMode tests for the fixer. Sample scene (none exists).
8. **Ownership and licensing questions.** No third-party UI asset was identified in these files. Confirm the `ScreenPanelAnimator` and `UIButtonHover` code is original and not copied from a tutorial or asset pack (UNVERIFIED). Gate applies.
9. **Market-demand evidence.** UNVERIFIED. Small UI utilities are a common category, but no demand data exists in the repo.
10. **Packaging complexity.** LOW to MEDIUM for `ScreenPanelAnimator`, `ScrollRectViewportFixer`, and `UIButtonHover`. MEDIUM for the others, because of the Velinor coupling.
11. **Recommendation.** **DEFER.** `ScreenPanelAnimator` and `ScrollRectViewportFixer` are the strongest individual candidates, but both need defect fixes and a sample scene. This does not outrank the STRONG candidates in section 1.3.

### 4.8 D8: Audio and Surface-Footstep Utilities

1. **Scripts and dependencies.**
   - POSSIBLE: `Core\AudioManager.cs` (945), `Core\SceneAudioController.cs` (132), `FootstepManager.cs` (366), `SurfaceType.cs` (41, scripts root).
   - `Core\SFX.cs` (24) and `AmbientLayerController.cs` (94) are covered in D2.
   - Chain: `FootstepManager` reads `SurfaceType` tags. `SceneAudioController` and `AudioManager` are separate. `FootstepManager` does not reference `AudioManager` (grep-verified). `FootstepManager` finds `SurfaceType` through `GetComponent` and `GetComponentInParent` (lines 302-308).
2. **Product function (research possibility).** A scene audio manager with crossfades and ambient control, plus surface-tagged footstep sounds.
3. **Intended developer audience.** Unity developers who need scene music, ambience, and footstep variation.
4. **Existing features and strengths.** Surface tagging via `SurfaceType` is a simple and reusable pattern. `FootstepManager` has a surface-to-clip mapping.
5. **Velinor-specific dependencies to extract.**
   - `Core\AudioManager.cs`: 6 hits in total. Velinor 2, Codex 3, Persistence 1 (VELINOR-SPECIFIC).
   - `Core\SceneAudioController.cs`: 2 Velinor hits.
   - `FootstepManager.cs`: 0 hits.
   - `SurfaceType.cs`: 0 hits.
   - Velinor surface names, footstep clips, and scene audio mappings are content and are excluded.
6. **Known defects and limitations.**
   - `FootstepManager.cs:136`: a duplicate surface key silently overwrites the earlier entry (VERIFIED). Lookup at `:187` uses `TryGetValue`.
   - `FootstepManager.cs:137`: the `surfaceLayer` LayerMask value is UNVERIFIED because the scene or prefab value is unknown.
   - `SurfaceType.cs` Reset method (finding 320): forces `isTrigger = true` on every component reset (recorded as intended behavior, DEFERRED).
   - `Core\AudioManager.cs` and `Core\SceneAudioController.cs`: no recorded findings in `findings_compact.txt`. Their behaviour was not verified at runtime.
7. **Packaging and testing requirements.** Decouple `AudioManager` from the Codex and persistence references. Make the surface mapping a `ScriptableObject` with a duplicate check. Add EditMode tests for the duplicate-key check and PlayMode tests for crossfades. Sample clips and a demo scene (none exist).
8. **Ownership and licensing questions.** Footstep and ambient audio files are Velinor content and are not part of this package. Confirm that no audio asset pack supplied the code or clips (UNVERIFIED). Gate applies.
9. **Market-demand evidence.** UNVERIFIED.
10. **Packaging complexity.** MEDIUM. The footstep and surface logic is small and separable. `AudioManager` has the heavier coupling.
11. **Recommendation.** **DEFER.** `FootstepManager` with `SurfaceType` is the most extractable part. It can be revisited together with D1 and D2 if the owner chooses a 2.5D or environment-audio package.

### 4.9 D9: Interaction Contracts and NPC Entry

1. **Scripts and dependencies.**
   - POSSIBLE: `Core\IInteractable.cs` (24), `Core\IInteractableHoverable.cs` (26), `Core\Interactable.cs` (45), `UI\InteractionPrompt.cs` (51), `UI\InteractionUI.cs` (64), `Interactions\PanelProximity.cs` (37), `Core\NPCDialogueDriver.cs` (547).
   - Chain: `NPCDialogueDriver` depends on `DialogueManager` (D5), `NotificationPanelController` (D7), and `GameFlags` (VELINOR). `Interactable` and `IInteractable` are two incompatible contracts (finding 22). `InteractionPromptUI.cs` (NOT ELIGIBLE, StarterAssets) detects only `IInteractable` (finding 24).
2. **Product function (research possibility).** A shared interaction contract, hoverable targets, a prompt UI, and a proximity-based NPC dialogue entry point.
3. **Intended developer audience.** Unity developers building point-and-interact gameplay, such as adventure or RPG NPC interaction.
4. **Existing features and strengths.** Hoverable and non-hoverable interface split. `PanelProximity` and `InteractionUI` are small, with no Velinor references.
5. **Velinor-specific dependencies to extract.**
   - `Core\NPCDialogueDriver.cs`: 29 coupling hits. Of these, 17 are `DialogueManager`, 4 are `GameFlags`, and 4 are Saori-related (VELINOR-SPECIFIC). This is the largest extraction cost in this group.
   - `Core\IInteractable.cs`: 4 hits. `Core\IInteractableHoverable.cs`: 7 hits. `Core\Interactable.cs`: 3 hits.
   - `UI\InteractionPrompt.cs`, `UI\InteractionUI.cs`, and `Interactions\PanelProximity.cs`: 0 hits.
   - Prompt text such as "Press G" is content and must be parameterised.
6. **Known defects and limitations.**
   - `Core\IInteractable.cs` and `Core\Interactable.cs`: two incompatible contracts (`Interact(GameObject)` against `Interact()`) (VERIFIED, finding 22). Subclasses such as `GlyphObject` and `NPCObject` are invisible to `GetComponent<IInteractable>` (VERIFIED).
   - `UI\InteractionUI.cs:55-56`: `promptText` and `canvasGroup` are dereferenced without null checks. `promptText` is set only in `Start` (`:26`), so an early `ShowPrompt` throws (VERIFIED, finding 365).
   - `UI\InteractionUI.cs`: static `Instance` is never cleared (SUSPECTED, finding 366).
   - `UI\InteractionPrompt.cs`, `UI\InteractionUI.cs`, and `InteractionPromptUI.cs`: three components cover the same prompt role. Behaviour equivalence is UNVERIFIED (finding 364).
   - `Core\NPCDialogueDriver.cs` `Update`: `FindAnyObjectByType<NotificationPanelController>` runs every frame in range (VERIFIED, finding 34). `:441`: `DialogueManager.Instance` is dereferenced without a null check (SUSPECTED, finding 35).
   - Key mismatch: the NPC object reads `KeyCode.E` while the prompt says "G" (recorded in the audit findings).
7. **Packaging and testing requirements.** Choose one interaction contract and retire the other. Consolidate the three prompt components into one. Replace per-frame polling with events. Parameterise the key binding through the Input System. Add PlayMode tests for the contract and prompt visibility. Sample scene (none exists).
8. **Ownership and licensing questions.** Prompt art and NPC content are Velinor content. Confirm the contract code has no third-party origin (UNVERIFIED). Gate applies.
9. **Market-demand evidence.** UNVERIFIED.
10. **Packaging complexity.** HIGH. The NPC driver depends on the dialogue core, and the contracts disagree.
11. **Recommendation.** **DEFER.** Revisit `IInteractable` and `PanelProximity` only after the contract is unified. `NPCDialogueDriver` is excluded from any package until D5 is resolved.

### 4.10 D10: Legacy-Input Movement Controllers

1. **Scripts and dependencies.**
   - POSSIBLE: `CharacterGroundMovement.cs` (120), `Core\PlayerController.cs` (186), `Core\SimpleCharacterMovement.cs` (422), `Core\SimplePlayerController.cs` (81), `Core\SimplePlayerMovement.cs` (181), `PlayerMovement.cs` (65).
   - Chain: these are six overlapping controllers. Several are alternative implementations of the same role. `PlayerController2D5.cs` (NOT ELIGIBLE) is the game's active controller and is separate.
2. **Product function (research possibility).** A basic character controller, with ground checks and gravity, for 2D or 3D movement.
3. **Intended developer audience.** Unity developers who need a simple, configurable player controller for a prototype.
4. **Existing features and strengths.** Ground-based movement with gravity and simple input handling.
5. **Velinor-specific dependencies to extract.**
   - Coupling terms counted: `CharacterGroundMovement` 3, `Core\PlayerController` 10, `Core\SimpleCharacterMovement` 10 (including one `UnityEngine.InputSystem` reference), `Core\SimplePlayerController` 6, `Core\SimplePlayerMovement` 11 (including `GameObject.Find`), `PlayerMovement` 2.
   - All six use legacy `Input.Get*` calls. This is an input-system dependency, not a Velinor one, but it must be replaced before packaging.
6. **Known defects and limitations.**
   - `CharacterGroundMovement.cs:69,74`: gravity is multiplied by `Time.deltaTime` twice, once at `:69` and again in `Move` at `:74` (VERIFIED).
   - `Core\SimplePlayerMovement.cs:134`: `GameObject.Find("DialoguePanel")` runs every `Update` (VERIFIED).
   - `PlayerMovement.cs` (finding 264): `Input.GetAxisRaw` is unguarded. The project uses the new Input System only (`ProjectSettings.asset:792`), so this throws at runtime (VERIFIED). `FixedUpdate` guards `rb` at `:61`.
   - Legacy `Input.*` calls throw at runtime under `activeInputHandler=1` (`ProjectSettings.asset:792`). This applies to all six files.
   - `Core\SimplePlayerMovement.cs` and `Core\SimpleCharacterMovement.cs`: overlapping responsibility. Which one is active is UNVERIFIED for each scene.
7. **Packaging and testing requirements.** Choose one controller, and retire the rest. Port input to the Input System. Remove `GameObject.Find`. Fix the gravity double-scaling. Add PlayMode tests for ground detection and gravity. Demo scene (none exists).
8. **Ownership and licensing questions.** Confirm these controllers are not derived from a Unity sample, asset-store kit, or tutorial (UNVERIFIED). Gate applies.
9. **Market-demand evidence.** UNVERIFIED. Character controllers are a well-served category, and the repo contains no demand data.
10. **Packaging complexity.** MEDIUM for a single controller. HIGH for the bundle, because of six overlapping implementations.
11. **Recommendation.** **NOT SUITABLE** as a bundle. Re-evaluate one controller only if a generic, unified version is written from scratch and the owner decides it is worth doing. This is not a recommendation to extract the existing code.

### 4.11 D11: Settings Manager and Settings Panel

1. **Scripts and dependencies.**
   - POSSIBLE: `Persistence\SettingsManager.cs` (144), `Persistence\UI\SettingsPanelUI.cs` (43).
   - Chain: `SettingsPanelUI` reads `SettingsManager.Instance`. It is part of the Velinor `Persistence` folder, and its wider save system (`ProfileManager`, `SaveCoordinator`) is VELINOR-SPECIFIC and excluded.
2. **Product function (research possibility).** A settings store with preview and revert, plus a panel for music, SFX, and resolution options.
3. **Intended developer audience.** Unity developers who need a settings menu with preview and revert.
4. **Existing features and strengths.** Preview and revert is a useful pattern. The panel is small.
5. **Velinor-specific dependencies to extract.**
   - `Persistence\SettingsManager.cs`: 3 coupling hits (VELINOR, Persistence namespace).
   - `Persistence\UI\SettingsPanelUI.cs`: 2 coupling hits.
   - The settings keys and any save-slot interaction must be decoupled from `ProfileManager`.
6. **Known defects and limitations.**
   - `Persistence\SettingsManager.cs:140`: the SFX volume apply is commented out, so SFX changes have no effect (VERIFIED, finding 248). Consistent with a runtime check (SUSPECTED, finding 249).
   - `Persistence\SettingsManager.cs`: `prePreviewSettings` is overwritten on every preview, so a second preview before revert loses the original snapshot (VERIFIED, finding 250).
   - `Persistence\SettingsManager.cs:110-130`: null handling is present, but its effect on the enclosing method is UNVERIFIED (finding 251).
   - `Persistence\UI\SettingsPanelUI.cs:27-39`: `SettingsManager.Instance` is dereferenced without a null check in `OnMusicChanged` and at `:34` and `:39` (VERIFIED, finding 258).
   - `Persistence\UI\SettingsPanelUI.cs`: `resolutionDropdown` is never used in this file (CONFIRMED, finding 257). The `sfxSlider` wiring may exist as a scene `UnityEvent` but is UNVERIFIED (finding 256).
7. **Packaging and testing requirements.** Apply the SFX volume. Snapshot settings correctly on preview. Replace the singleton with an injected service. Add EditMode tests for preview and revert. Sample scene (none exists).
8. **Ownership and licensing questions.** No third-party settings asset was identified. Confirm there is no copied settings-menu code (UNVERIFIED). Gate applies.
9. **Market-demand evidence.** UNVERIFIED.
10. **Packaging complexity.** MEDIUM. The defects are small, but the save-system coupling must be removed.
11. **Recommendation.** **DEFER.** The preview-and-revert pattern could be reused after the defects are fixed.

### 4.12 D12: Editor Diagnostics and Scene Cleanup Tools

1. **Scripts and dependencies.**
   - INTERNAL STUDIO TOOL (in section 5, not a candidate): `Editor\ConsoleLogFilter.cs` (55), `Editor\ScriptDiagnostics.cs` (73), `Editor\DiagnosticCanvas.cs` (55), `Editor\DiagnosticCanvas_v2.cs` (79), `Editor\VerifyUISetup.cs` (52), `Editor\LayerSetup.cs` (92), `Editor\CleanupMissingScripts.cs` (59), `Editor\CleanupSceneIssues.cs` (128), `Editor\CameraDebugSetup.cs` (159), `Editor\CharacterBoneControllerEditor.cs` (157), `Editor\DiagnosePlayerMismatch.cs` (74), `UI\DestructionTracker.cs` (21), `UI\RectTransformTracker.cs` (92), `Debug\PositionChangeDetector.cs` (48), `Data\DataLoadTest.cs` (63).
   - Chain: `Editor\MachinescaveUISetup.cs` adds `DiagnosticCanvas_v2` and `VerifyUISetup` to scenes (VELINOR, finding 81). Runtime-attached editor components break player builds.
2. **Product function (research possibility).** Editor-only diagnostics, log filtering, layer setup, and scene cleanup utilities. Any package would be developer-facing and not commercial in the first instance.
3. **Intended developer audience.** Internal Velinor developers. Editor tools are not a commercial candidate.
4. **Existing features and strengths.** Practical, single-purpose editor tools. Many use `Undo` and asset-database operations.
5. **Velinor-specific dependencies.**
   - `Editor\CharacterBoneControllerEditor.cs`: 2 Velinor references and 55 `Editor` namespace references (namespace hits are not dependencies).
   - `Editor\CameraDebugSetup.cs`: 6 Velinor references.
   - `Editor\ScriptDiagnostics.cs`: 4 Velinor references and 1 Glyph reference.
   - `Editor\VerifyUISetup.cs`: 3 Codex references.
   - `Editor\LayerSetup.cs`: 3 Velinor references.
   - `Editor\CleanupMissingScripts.cs`: 2 Velinor references. `Editor\CleanupSceneIssues.cs`: 1 Velinor reference.
   - `Editor\ConsoleLogFilter.cs`: 1 Velinor reference.
   - `Data\DataLoadTest.cs`: 1 Velinor and 2 Glyph references.
   - `Editor\DiagnosePlayerMismatch.cs`: 1 Velinor reference and 1 `GameObject.Find`.
   - `Editor\DiagnosticCanvas.cs`, `Editor\DiagnosticCanvas_v2.cs`, `UI\DestructionTracker.cs`, `Debug\PositionChangeDetector.cs`: 0 hits.
   - `UI\RectTransformTracker.cs`: 1 Velinor and 1 Codex reference.
6. **Known defects and limitations.**
   - `Editor\ConsoleLogFilter.cs:17-20`: the static constructor replaces `Debug.unityLogger.logHandler` on every editor load and domain reload, with no opt-out (VERIFIED, finding 56).
   - `Editor\ScriptDiagnostics.cs:33`: `Type.GetType` with a non-assembly-qualified name searches only the calling assembly (SUSPECTED, finding 76). `CleanOldScenes` calls `AssetDatabase.DeleteAsset` with no confirmation and permanent deletion (VERIFIED, finding 77).
   - `Editor\CleanupMissingScripts.cs:44-47`: `Object.DestroyImmediate(null, true)` is a no-op for a missing script, so the component is not removed (SUSPECTED, finding 54). The same pattern appears in `Editor\FixMachinesCaveScene.cs:87` (SUSPECTED, finding 67, NOT ELIGIBLE group).
   - `Editor\LayerSetup.cs`: `ApplyModifiedProperties` and `ApplyModifiedPropertiesWithoutUndo` are called back to back, so the second call does nothing (CONFIRMED, finding 70).
   - `Editor\VerifyUISetup.cs`: `Start` runs a Canvas scan whenever the component is active. Whether any scene attaches it is UNVERIFIED (finding 126).
   - `Editor\DiagnosticCanvas_v2.cs` and `Editor\VerifyUISetup.cs`: declared in the Editor folder, so they appear as "Missing script" in player builds if attached to a scene (VERIFIED, finding 81).
   - `Debug\PositionChangeDetector.cs:32,43`: each change allocates and logs a full stack trace (VERIFIED, finding 51).
   - `UI\DestructionTracker.cs`: no callers and no attachments (SUSPECTED, finding 350).
   - `UI\RectTransformTracker.cs`: diagnostic stack-trace logging is DEFERRED (finding 397).
7. **Packaging and testing requirements.** Not applicable as a commercial package. If the owner later wants a developer utility, move every tool into an `.asmdef`-scoped Editor folder, guard runtime components, and add confirmation dialogs to destructive operations.
8. **Ownership and licensing questions.** Internal tools are Velinor-authored. Confirm no third-party code was copied (UNVERIFIED). The gate in section 1.2 still applies to any external distribution.
9. **Market-demand evidence.** UNVERIFIED. No demand evidence exists, and this group is not a commercial candidate.
10. **Packaging complexity.** Not assessed for commercial use. For internal use only, LOW.
11. **Recommendation.** **INTERNAL ONLY.** Keep in the studio repo. Do not package.

## 5. Full 274-Script Classification

Each row is one project-owned script. Paths are relative to `Velinor-Unity\Assets\Scripts` and match the manifest `RELATIVE_PATH`. Lines are the manifest `LINE_COUNT`. Rows follow manifest order within each group. Reasons are one-line summaries. Section 4 holds the detail. Demand is UNVERIFIED for every row, and the licensing gate in Section 1.2 applies to every row.

### 5.1 STRONG CANDIDATE (5)

| Path | Lines | Classification | Reason |
|---|---:|---|---|
| `Core\ShadowDecal.cs` | 224 | STRONG CANDIDATE | Generic decal shadow projector that finds the main light itself; no Velinor coupling found. Needs a namespace and defect check (D1). |
| `MachinePulseGlow2D.cs` | 83 | STRONG CANDIDATE | Generic 2D light pulse with smooth sine and fluorescent flicker modes; no Velinor coupling found (D2). |
| `Utils\SimpleBlobShadow.cs` | 60 | STRONG CANDIDATE | Generic flat blob shadow with a fixed Y offset; no Velinor coupling found. Y offset accumulates without a parent (lines 33, 42, 45) (D1). |
| `Utils\TableDepthOverlay.cs` | 68 | STRONG CANDIDATE | Swaps material and sorting order by depth; no Velinor coupling found (D1). |
| `WireSparks.cs` | 133 | STRONG CANDIDATE | Generic spark bursts along a LineRenderer; no Velinor coupling found (D2). |

### 5.2 POSSIBLE CANDIDATE (75)

| Path | Lines | Classification | Reason |
|---|---:|---|---|
| `AmbientLayerController.cs` | 94 | POSSIBLE CANDIDATE | Generic four-layer ambient AudioSource controller; no Velinor coupling recorded. Needs an audio-package review (D8). |
| `Animation\AnimationSequencer.cs` | 285 | POSSIBLE CANDIDATE | Keyframed bone sequencer built on CharacterBoneController; clip export writes flat zero curves (lines 242-255) (D3). |
| `CableGlow.cs` | 79 | POSSIBLE CANDIDATE | Generic SpriteRenderer colour pulse; small and low-coupling; overlaps PulsingGlow.cs (D2). |
| `CameraShake.cs` | 81 | POSSIBLE CANDIDATE | Generic singleton camera shake with duration and magnitude; low coupling (D7). |
| `CharacterGroundMovement.cs` | 120 | POSSIBLE CANDIDATE | Ground-plane movement with depth scaling; legacy Input.GetAxis; gravity multiplied by deltaTime twice (lines 69, 74) (D10). |
| `Core\AudioManager.cs` | 945 | POSSIBLE CANDIDATE | Large persistent audio manager; 6 coupling hits (Velinor 2, Codex 3, Persistence 1) (D8). |
| `Core\BeatData.cs` | 133 | POSSIBLE CANDIDATE | Dialogue beat data model; generic shape but tied to the Velinor dialogue JSON schema (D5). |
| `Core\DialogueManager.cs` | 1037 | POSSIBLE CANDIDATE | Central dialogue engine with about 70 game-type references; DEFER (D5). |
| `Core\DialogueMode.cs` | 11 | POSSIBLE CANDIDATE | Beat interaction-type enum; part of the dialogue data contract (D5). |
| `Core\DialogueTypes.cs` | 16 | POSSIBLE CANDIDATE | BeatType enum and DialogueChoice class for dialogue data (D5). |
| `Core\IInteractable.cs` | 24 | POSSIBLE CANDIDATE | Interaction contract that conflicts with Core\Interactable.cs (incompatible contracts) (D9). |
| `Core\IInteractableHoverable.cs` | 26 | POSSIBLE CANDIDATE | Hover extension of the interaction contract (D9). |
| `Core\Interactable.cs` | 45 | POSSIBLE CANDIDATE | Base interactable MonoBehaviour; overlaps the IInteractable contract (D9). |
| `Core\NPCDialogueDriver.cs` | 547 | POSSIBLE CANDIDATE | NPC dialogue driver with 29 coupling hits (DialogueManager 17, GameFlags 4, Saori 4) (D5). |
| `Core\PlayerController.cs` | 186 | POSSIBLE CANDIDATE | 2.5D top-down controller on legacy Input Manager axes; fails under the New Input System only (D10). |
| `Core\SceneAudioController.cs` | 132 | POSSIBLE CANDIDATE | Per-scene audio config pushed to AudioManager; 2 coupling hits (D8). |
| `Core\SFX.cs` | 24 | POSSIBLE CANDIDATE | Small looping SFX helper (LoopingSFX); low coupling (D8). |
| `Core\SimpleCharacterMovement.cs` | 422 | POSSIBLE CANDIDATE | Rigidbody movement in namespace Velinor.Core that mixes Input System and legacy input; overlaps other movement scripts (D10). |
| `Core\SimplePlayerController.cs` | 81 | POSSIBLE CANDIDATE | CharacterController movement on legacy input with a camera child (D10). |
| `Core\SimplePlayerMovement.cs` | 181 | POSSIBLE CANDIDATE | Movement with cursor lock tied to dialogue panel state; GameObject.Find every Update (line 134) (D10). |
| `DayNightController.cs` | 131 | POSSIBLE CANDIDATE | Day-night light, ambient, and skybox driver; ExecuteAlways writes RenderSettings in edit mode (lines 14, 48, 78-80) (D2). |
| `FootstepManager.cs` | 366 | POSSIBLE CANDIDATE | Surface-driven footstep audio; no Velinor type hits; duplicate surface key overwrites (line 136) (D8). |
| `Interactions\PanelProximity.cs` | 37 | POSSIBLE CANDIDATE | Shows an interaction prompt on trigger entry; generic in shape (D9). |
| `Interactions\SceneTransitionController.cs` | 52 | POSSIBLE CANDIDATE | Fade-and-load trigger that depends on SceneTransitionManager (D4). |
| `Interactions\ToolSystem.cs` | 209 | POSSIBLE CANDIDATE | Tool ownership and equip tracking tied to Velinor items (uses Velinor.Inventory) (D6). |
| `Inventory\InventoryItemEntryUI.cs` | 206 | POSSIBLE CANDIDATE | Inventory row renderer bound to InventoryService (D6). |
| `Inventory\InventoryService.cs` | 333 | POSSIBLE CANDIDATE | Inventory state service bound to item data and profile flags; DontDestroyOnLoad (line 97) (D6). |
| `Inventory\InventoryUIPanel.cs` | 205 | POSSIBLE CANDIDATE | Inventory panel renderer; built-in Arial lookup at line 146 is fragile under URP (D6). |
| `Inventory\ItemDatabase.cs` | 90 | POSSIBLE CANDIDATE | Item definition store with id lookup (D6). |
| `Inventory\ItemDefinition.cs` | 108 | POSSIBLE CANDIDATE | ScriptableObject item data (id, name, tags, icon); generic shape (D6). |
| `Inventory\ItemPickupData.cs` | 58 | POSSIBLE CANDIDATE | Pickup identity ScriptableObject; OnValidate auto-names ids with no uniqueness check (finding 193) (D6). |
| `Inventory\SchematicDefinition.cs` | 37 | POSSIBLE CANDIDATE | ScriptableObject listing crafting ingredients (D6). |
| `Inventory\WorldItemPickup.cs` | 109 | POSSIBLE CANDIDATE | World pickup; null ItemDefinition and Instance can throw (lines 31, 49, 76) (D6). |
| `MachinePulseGlow.cs` | 70 | POSSIBLE CANDIDATE | Sine light pulse on a per-instance emissive material; duplicates MachinePulseGlow2D.cs (D2). |
| `MachineShimmer.cs` | 121 | POSSIBLE CANDIDATE | Material shimmer; materialInstances is null after the early return, so Update throws (lines 36, 79-81) (D2). |
| `MachineShimmer2D.cs` | 274 | POSSIBLE CANDIDATE | 2D sparkle shimmer; NaN when sparkleCount is 0 (line 122); textures never destroyed (D2). |
| `Management\LoadingOptimizer.cs` | 46 | POSSIBLE CANDIDATE | Static loading-priority helper; Boost is never restored (D4). |
| `Persistence\SettingsManager.cs` | 144 | POSSIBLE CANDIDATE | Audio and display settings with preview snapshot; SFX apply is commented out (line 140) (D11). |
| `Persistence\UI\SettingsPanelUI.cs` | 43 | POSSIBLE CANDIDATE | Settings panel; SettingsManager.Instance dereferenced without null checks (lines 27-39); resolutionDropdown unused (finding 257) (D11). |
| `PlayerMovement.cs` | 65 | POSSIBLE CANDIDATE | Rigidbody 2D or 3D movement; unguarded Input.GetAxisRaw (finding 264) (D10). |
| `PlayerReactiveLighting.cs` | 137 | POSSIBLE CANDIDATE | Emission or light response from nearby room lighting; no Velinor type hits recorded (D2). |
| `PostureCorrection.cs` | 57 | POSSIBLE CANDIDATE | LateUpdate bone-rotation correction; overlaps CharacterBoneController (D3). |
| `ProximityTransitionZone.cs` | 192 | POSSIBLE CANDIDATE | Trigger zone that starts a transition and sets the static spawn ID; legacy Input.GetKeyDown (line 163) (D4). |
| `RitualSequence.cs` | 153 | POSSIBLE CANDIDATE | Ordered step runner with an index-past-end defect and zero callers in the project (section 3.4). |
| `SceneSpawnManager.cs` | 117 | POSSIBLE CANDIDATE | Places the player at a SpawnPoint after load using a static spawn ID; OnSceneLoaded behaviour SUSPECTED (D4). |
| `SceneTransitionManager.cs` | 122 | POSSIBLE CANDIDATE | Fade-and-load transitions via LoadSceneAsync; GameObject.Find and no re-entry guard (lines 62, 69, 76) (D4). |
| `ScreenPanelAnimator.cs` | 263 | POSSIBLE CANDIDATE | Slide, fade, and custom panel animations; Custom is a TODO (line 108); null rectTransform (line 303) (D7). |
| `SpawnPoint.cs` | 26 | POSSIBLE CANDIDATE | Marker component with a spawn ID (D4). |
| `SpectrumCycleLight.cs` | 41 | POSSIBLE CANDIDATE | Light colour cycle; generic; overlaps the glow family (D2). |
| `SurfaceType.cs` | 41 | POSSIBLE CANDIDATE | Surface tag component for 2D colliders; 0 coupling hits (D8). |
| `UI\DialogueTransitionFade.cs` | 154 | POSSIBLE CANDIDATE | Full-screen fade overlay for dialogue and scene changes; generic (D5). |
| `UI\DialogueUIController.cs` | 1068 | POSSIBLE CANDIDATE | Dialogue UI controller; disables the shared Player action map (line 86); subscribe mismatch (lines 58-82) (D5). |
| `UI\GlyphPulseAnimator.cs` | 149 | POSSIBLE CANDIDATE | Pulses glyph icon scale and brightness; scale and colour compound across toggles (section 3.4). |
| `UI\InteractionPrompt.cs` | 51 | POSSIBLE CANDIDATE | Prompt text with CanvasGroup show and hide; generic (D7). |
| `UI\InteractionUI.cs` | 64 | POSSIBLE CANDIDATE | Singleton-style prompt UI; null dereference (lines 55-56) (D7). |
| `UI\InventoryPanelUI.cs` | 167 | POSSIBLE CANDIDATE | Inventory panel with empty state and auto-hide via CanvasGroup (D6). |
| `UI\InventoryUIBootstrap.cs` | 121 | POSSIBLE CANDIDATE | Ensures an EventSystem exists and loads input actions; keeps the root alive (D6). |
| `UI\NotificationPanelController.cs` | 213 | POSSIBLE CANDIDATE | Timed notification text; forced re-activation in Update (lines 108-110) (D7). |
| `UI\PortraitManager.cs` | 202 | POSSIBLE CANDIDATE | Portrait sprites with fades; StopCoroutine misuse (lines 93-94); no singleton guard (D7). |
| `UI\ScrollRectViewportFixer.cs` | 82 | POSSIBLE CANDIDATE | Adds a Viewport child to a ScrollRect; generic (D7). |
| `UI\UIButtonHover.cs` | 112 | POSSIBLE CANDIDATE | Hover scale on a UI element; generic (D7). |
| `UI\UIPersistenceManager.cs` | 41 | POSSIBLE CANDIDATE | Singleton that keeps UI state across scene loads (D4). |
| `UI\UIPulseEffect.cs` | 47 | POSSIBLE CANDIDATE | UI scale pulse; generic (D7). |
| `UI\VoiceoverManager.cs` | 191 | POSSIBLE CANDIDATE | Voiceover clip playback with fades; DontDestroyOnLoad without a singleton guard (line 35) (D8). |
| `Utils\Billboard.cs` | 32 | POSSIBLE CANDIDATE | Rotates an object to face the camera; generic (D3). |
| `Utils\CharacterBoneController.cs` | 334 | POSSIBLE CANDIDATE | Bone-offset overlay on an Animator pose; core of the character kit (D3). |
| `Utils\CharacterHeadEyeController.cs` | 359 | POSSIBLE CANDIDATE | Head tracking and blink overlay; blinkRotationAxis is a float (lines 83, 87, 234) (D3). |
| `Utils\CharacterSnapshotShadow.cs` | 218 | POSSIBLE CANDIDATE | Silhouette shadow from a snapshot camera; shader Velinor/PlayerSnapshotShadow must be renamed (line 121) (D1). |
| `Utils\HandRelaxer.cs` | 87 | POSSIBLE CANDIDATE | Relaxed-hand finger offsets; initialRotations written but never read (lines 39, 52) (D3). |
| `Utils\KeepWorldRotation.cs` | 52 | POSSIBLE CANDIDATE | Follows a target position with fixed world rotation; class name does not match the file name (D3). |
| `Utils\PlayerBodyCustomizer.cs` | 75 | POSSIBLE CANDIDATE | Skin and cloth colour on material slots 0-2; ExecuteInEditMode with OnValidate writes (line 5) (D3). |
| `Utils\PulsingGlow.cs` | 31 | POSSIBLE CANDIDATE | Emission pulse; .material creates renderer instances each frame (line 28) (D2). |
| `Utils\SimpleCoatFollow.cs` | 149 | POSSIBLE CANDIDATE | Kilt bone lift and flare away from a pusher with Slerp smoothing (D3). |
| `Utils\SpriteShadow.cs` | 216 | POSSIBLE CANDIDATE | Child silhouette sprite that follows a SpriteRenderer; shader Custom/SpriteSilhouette has unverified origin (line 103) (D1). |
| `WalkCycleViewer.cs` | 80 | POSSIBLE CANDIDATE | WASD walk controller; rotationSpeed overwritten through ref (lines 9, 60); unguarded animator (D3). |

### 5.3 INTERNAL STUDIO TOOL (15)

| Path | Lines | Classification | Reason |
|---|---:|---|---|
| `Data\DataLoadTest.cs` | 63 | INTERNAL STUDIO TOOL | Editor-side data load check; useful only to the studio. |
| `Debug\PositionChangeDetector.cs` | 48 | INTERNAL STUDIO TOOL | Position-change debug logger; defects at lines 32 and 43 (D12). |
| `Editor\CameraDebugSetup.cs` | 159 | INTERNAL STUDIO TOOL | Camera debug menu for studio scene work (D12). |
| `Editor\CharacterBoneControllerEditor.cs` | 157 | INTERNAL STUDIO TOOL | Custom inspector for CharacterBoneController; 55 Editor-namespace hits, 2 Velinor hits (D12). |
| `Editor\CleanupMissingScripts.cs` | 59 | INTERNAL STUDIO TOOL | Removes missing-script components; a studio housekeeping tool (D12). |
| `Editor\CleanupSceneIssues.cs` | 128 | INTERNAL STUDIO TOOL | Scene-issue cleanup menu; studio housekeeping (D12). |
| `Editor\ConsoleLogFilter.cs` | 55 | INTERNAL STUDIO TOOL | Console filter that reads a hardcoded log filter; defects at lines 17-20 (D12). |
| `Editor\DiagnosePlayerMismatch.cs` | 74 | INTERNAL STUDIO TOOL | Diagnostic for player-object mismatches in the Velinor scene; studio-only (D12). |
| `Editor\DiagnosticCanvas.cs` | 55 | INTERNAL STUDIO TOOL | Diagnostic canvas builder for studio debugging (D12). |
| `Editor\DiagnosticCanvas_v2.cs` | 79 | INTERNAL STUDIO TOOL | Second-generation diagnostic canvas builder; overlaps DiagnosticCanvas.cs (D12). |
| `Editor\LayerSetup.cs` | 92 | INTERNAL STUDIO TOOL | Project layer setup helper; studio-only (D12). |
| `Editor\ScriptDiagnostics.cs` | 73 | INTERNAL STUDIO TOOL | Script diagnostic report; defects at line 33 and findings 76 and 77 (D12). |
| `Editor\VerifyUISetup.cs` | 52 | INTERNAL STUDIO TOOL | UI setup verification; studio-only (D12). |
| `UI\DestructionTracker.cs` | 21 | INTERNAL STUDIO TOOL | Destruction logger for debugging; studio-only (D12). |
| `UI\RectTransformTracker.cs` | 92 | INTERNAL STUDIO TOOL | RectTransform change tracker for debugging; studio-only (D12). |

### 5.4 VELINOR-SPECIFIC (142)

| Path | Lines | Classification | Reason |
|---|---:|---|---|
| `AnimationForceStart.cs` | 15 | VELINOR-SPECIFIC | Forces the Velinor "Locomotion" state; the state name is game-specific. |
| `CaveMachineEffectsOverlay.cs` | 123 | VELINOR-SPECIFIC | Adds glow and shimmer to the cave machines; scene-specific wiring. |
| `Core\Codex\MemoryCombineSystem.cs` | 347 | VELINOR-SPECIFIC | Memory-fragment deduction system; uses Velinor memory data and rules. |
| `Core\CodexManager.cs` | 64 | VELINOR-SPECIFIC | Singleton for the Velinor codex state. |
| `Core\CodexManagerInitializer.cs` | 13 | VELINOR-SPECIFIC | Adds CodexManager to scenes; depends on the Velinor codex. |
| `Core\CodexSystem.cs` | 130 | VELINOR-SPECIFIC | Codex state (tags, glyphs, resonance) for Velinor. |
| `Core\Data\MemoryFragment.cs` | 56 | VELINOR-SPECIFIC | Velinor memory-fragment data asset. |
| `Core\Data\ValidMemoryCombinations.cs` | 65 | VELINOR-SPECIFIC | Velinor memory-combination rule data. |
| `Core\DiaryEntriesMapping.cs` | 129 | VELINOR-SPECIFIC | Hardcoded Velinor diary narrative strings. |
| `Core\DiaryManager.cs` | 105 | VELINOR-SPECIFIC | Velinor session diary and save data. |
| `Core\GameFlags.cs` | 61 | VELINOR-SPECIFIC | Velinor progression flag store; referenced by many systems. |
| `Core\Glyph3DGenerator.cs` | 77 | VELINOR-SPECIFIC | Builds the Velinor glyph sphere mesh; glyph-specific. |
| `Core\GlyphChamber.cs` | 201 | VELINOR-SPECIFIC | Glyph chamber puzzle; no purpose recorded. Name and coupling place it in the Velinor glyph system. |
| `Core\GlyphData.cs` | 32 | VELINOR-SPECIFIC | Glyph data type; no purpose recorded. Name places it in the Velinor glyph system. |
| `Core\GlyphObject.cs` | 80 | VELINOR-SPECIFIC | Glyph object base; no purpose recorded. Name places it in the Velinor glyph system. |
| `Core\GlyphObject2D.cs` | 100 | VELINOR-SPECIFIC | 2D glyph object; no purpose recorded. Name places it in the Velinor glyph system. |
| `Core\GlyphObject3D.cs` | 88 | VELINOR-SPECIFIC | 3D glyph object; no purpose recorded. Name places it in the Velinor glyph system. |
| `Core\GlyphPickup.cs` | 150 | VELINOR-SPECIFIC | Glyph pickup; no purpose recorded. Name places it in the Velinor glyph system. |
| `Core\GlyphsDatabase.cs` | 94 | VELINOR-SPECIFIC | Glyph database; no purpose recorded. Name places it in the Velinor glyph data. |
| `Core\GlyphSlot.cs` | 195 | VELINOR-SPECIFIC | Glyph slot; no purpose recorded. Name places it in the Velinor glyph system. |
| `Core\GlyphTestingController.cs` | 122 | VELINOR-SPECIFIC | Glyph test controller; no purpose recorded. Name places it in the Velinor glyph system. |
| `Core\GlyphUI.cs` | 146 | VELINOR-SPECIFIC | Glyph UI; no purpose recorded. Name places it in the Velinor glyph UI. |
| `Core\GlyphVisualEffect.cs` | 191 | VELINOR-SPECIFIC | Glyph visual effect; coreRenderer never assigned (lines 31, 179-182). |
| `Core\InputManager.cs` | 37 | VELINOR-SPECIFIC | Input routing for the Velinor game; no purpose recorded. Input is a dependency, not a reuse target. |
| `Core\MarketSceneAudioSetup.cs` | 120 | VELINOR-SPECIFIC | Audio setup for the Velinor market scene. |
| `Core\MarketSceneSetup.cs` | 266 | VELINOR-SPECIFIC | Market scene setup for Velinor. |
| `Core\MemorySlot.cs` | 369 | VELINOR-SPECIFIC | Memory slot for the Velinor memory puzzle. |
| `Core\MindLogAsset.cs` | 53 | VELINOR-SPECIFIC | Velinor MindLog data asset. |
| `Core\MindLogEntry.cs` | 71 | VELINOR-SPECIFIC | Velinor MindLog entry type. |
| `Core\NPCController.cs` | 271 | VELINOR-SPECIFIC | Velinor NPC controller; LookAt stops the MoveTo coroutine (lines 164-170). |
| `Core\NPCDialogueTrigger.cs` | 51 | VELINOR-SPECIFIC | Velinor NPC dialogue trigger. |
| `Core\NPCInteraction.cs` | 67 | VELINOR-SPECIFIC | Velinor NPC interaction. |
| `Core\NPCObject.cs` | 73 | VELINOR-SPECIFIC | Velinor NPC object. |
| `Core\NPCRoaming.cs` | 191 | VELINOR-SPECIFIC | Velinor NPC roaming behaviour. |
| `Core\Pedestal.cs` | 303 | VELINOR-SPECIFIC | Velinor pedestal puzzle object; defects at lines 27 and 49-57. |
| `Core\PlayerActionHandler.cs` | 134 | VELINOR-SPECIFIC | Singleton that drives PlayerController2D5 (a game hub). |
| `Core\SaoriIntro.cs` | 144 | VELINOR-SPECIFIC | Velinor character intro sequence (Saori). |
| `Core\SaoriNPC.cs` | 195 | VELINOR-SPECIFIC | Velinor character NPC (Saori) using DialogueManager. |
| `Core\SceneDiaryEntry.cs` | 180 | VELINOR-SPECIFIC | Velinor scene-linked diary writer. |
| `Core\SceneLayerManager.cs` | 192 | VELINOR-SPECIFIC | Depth-layer organizer for Velinor scenes; scene-specific layer names. |
| `Core\StatManager.cs` | 352 | VELINOR-SPECIFIC | Velinor TONE and REMNANTS state manager. |
| `Core\TriglyphSlot.cs` | 103 | VELINOR-SPECIFIC | Triglyph UI slot for the Velinor puzzle. |
| `Debug\DialogueDebugger.cs` | 54 | VELINOR-SPECIFIC | Debugger that syncs Velinor dialogue flags into GameFlags. |
| `Dialogue\DialogueMindLogHandler.cs` | 81 | VELINOR-SPECIFIC | Loads Velinor MindLog assets from Resources. |
| `Economy\CurrencySystem.cs` | 189 | VELINOR-SPECIFIC | Bits currency singleton tied to the Velinor save system. |
| `Economy\NPCTradeProfile.cs` | 152 | VELINOR-SPECIFIC | Velinor NPC trade preferences; defect at lines 84-101. |
| `Editor\AddSimpleMovement.cs` | 49 | VELINOR-SPECIFIC | Menu command that adds movement to the Velinor "Player" object. |
| `Editor\CreateEnvironmentScene.cs` | 167 | VELINOR-SPECIFIC | Creates a Velinor environment scene with its own content. |
| `Editor\CreateMarketplaceBlockA.cs` | 462 | VELINOR-SPECIFIC | Creates the Velinor marketplace Block A scene. |
| `Editor\CreateMinimalScene.cs` | 272 | VELINOR-SPECIFIC | Creates a Velinor test scene; scene-specific content. |
| `Editor\CreateSimplePlayableScene.cs` | 79 | VELINOR-SPECIFIC | Creates a Velinor playable test scene. |
| `Editor\CreateURPCaveScenes.cs` | 129 | VELINOR-SPECIFIC | Creates the three MachinesCave scenes. |
| `Editor\FixBuildingPrefabIsometric.cs` | 88 | VELINOR-SPECIFIC | Sets the Velinor camera to isometric; scene-specific fix. |
| `Editor\FixPlayerCapsuleAlignment.cs` | 95 | VELINOR-SPECIFIC | Resets the Velinor Player capsule; scene-specific fix. |
| `Editor\Glyph3DPrefabCreator.cs` | 223 | VELINOR-SPECIFIC | Creates Velinor glyph prefabs and data assets. |
| `Editor\Glyph3DSetup.cs` | 29 | VELINOR-SPECIFIC | Menu wrapper for glyph prefab creation. |
| `Editor\GlyphTextureImporter.cs` | 58 | VELINOR-SPECIFIC | Imports five named Velinor glyph textures; hardcoded paths. |
| `Editor\MachinescaveUISetup.cs` | 151 | VELINOR-SPECIFIC | Creates the Velinor MachinesCave UI. |
| `Editor\MachinesCaveUIWireup.cs` | 19 | VELINOR-SPECIFIC | Log-only stub for the MachinesCave UI; no functional content. |
| `Editor\NPCDialogueDriverEditor.cs` | 48 | VELINOR-SPECIFIC | Inspector for NPCDialogueDriver; depends on that driver's Velinor coupling. |
| `Editor\QuickSceneSetup.cs` | 88 | VELINOR-SPECIFIC | Creates a Velinor scene with Velinor NPC content. |
| `Editor\SceneCleanup.cs` | 43 | VELINOR-SPECIFIC | Clears the Velinor Marketplace scene. |
| `Editor\SceneTestSetup.cs` | 103 | VELINOR-SPECIFIC | Adds Velinor test objects (stall, mountain) to a scene. |
| `Editor\SetupMachinesCave00Ambient.cs` | 97 | VELINOR-SPECIFIC | Ambient audio setup for MachinesCave_00. |
| `Editor\SetupMalrikElenyaTestScene.cs` | 436 | VELINOR-SPECIFIC | Test scene for Velinor characters Malrik and Elenya; overwrites a scene file. |
| `Editor\SetupPlayerTestScene.cs` | 100 | VELINOR-SPECIFIC | Opens and saves Velinor PlayerTest scenes. |
| `Editor\SetupVelinorTestScene.cs` | 396 | VELINOR-SPECIFIC | Creates the Velinor test scene with NPC Ravi. |
| `Editor\VelinorResourcesImporter.cs` | 41 | VELINOR-SPECIFIC | Reimports the Velinor Resources folders. |
| `Editor\VelinorScreenSetupMenu.cs` | 261 | VELINOR-SPECIFIC | Velinor screen-sequence and projector setup menu. |
| `Examples\LiorenCharacterAnimator.cs` | 619 | VELINOR-SPECIFIC | Drives the Lioren character's expressions; character-specific. |
| `GlowPulseController.cs` | 60 | VELINOR-SPECIFIC | Glow pulse driven by a Velinor game flag. |
| `GlyphInteractionController.cs` | 77 | VELINOR-SPECIFIC | Glyph interaction input that sets a Velinor success flag. |
| `GlyphPanel.cs` | 79 | VELINOR-SPECIFIC | Velinor glyph trigger panel; E-key activation. |
| `GlyphVFX.cs` | 63 | VELINOR-SPECIFIC | Glyph activation burst for Velinor glyphs. |
| `Interactions\BreakableDebris.cs` | 167 | VELINOR-SPECIFIC | Breakable debris that grants items through Velinor InventoryService. |
| `Interactions\CoatRackAssembler.cs` | 435 | VELINOR-SPECIFIC | Staged coat-rack assembly with Velinor save progress. |
| `Interactions\CoatRackAssemblyTrigger.cs` | 87 | VELINOR-SPECIFIC | Starts the Velinor coat-rack assembly flow. |
| `Interactions\CoatRackAssemblyUI.cs` | 136 | VELINOR-SPECIFIC | UI for the Velinor coat-rack assembly stages. |
| `Interactions\CoatRackInteraction.cs` | 202 | VELINOR-SPECIFIC | Interactable Velinor coat rack with saved hung state. |
| `Interactions\CoatRackPart.cs` | 113 | VELINOR-SPECIFIC | One Velinor coat-rack part with attachment animation. |
| `Interactions\CoatRackPlacer.cs` | 135 | VELINOR-SPECIFIC | Places the Velinor coat rack in the scene. |
| `Interactions\DialogueGatekeep.cs` | 154 | VELINOR-SPECIFIC | Gates Velinor dialogue behind game conditions. |
| `Interactions\GlyphPlacementManager.cs` | 205 | VELINOR-SPECIFIC | Glyph placement state and triglyph slot handling. |
| `Interactions\GlyphSelectable.cs` | 93 | VELINOR-SPECIFIC | Selectable Velinor glyph state. |
| `Interactions\NotificationHelper.cs` | 53 | VELINOR-SPECIFIC | Static notification helper tied to Velinor prompts and flows. |
| `Interactions\NPCTrader.cs` | 177 | VELINOR-SPECIFIC | Velinor NPC trade; removes items and awards bits. |
| `Interactions\PanelInteraction.cs` | 199 | VELINOR-SPECIFIC | Keyboard open and close for Velinor UI panels, including the codex. |
| `MachineNode.cs` | 77 | VELINOR-SPECIFIC | Power-network node for Velinor machines. |
| `MachineOverload.cs` | 105 | VELINOR-SPECIFIC | Overload cascade for Velinor machines. |
| `MachinesCaveSceneSetup.cs` | 185 | VELINOR-SPECIFIC | Runtime layout for the Velinor machines cave. |
| `Management\GlobalStateManager.cs` | 81 | VELINOR-SPECIFIC | Global singleton that resets Velinor game flags. |
| `Management\MindLogManager.cs` | 212 | VELINOR-SPECIFIC | Velinor MindLog entry store. |
| `Management\SceneStateController.cs` | 120 | VELINOR-SPECIFIC | Applies Velinor game-flag scene states. |
| `Management\TalasRoomLightingSetup.cs` | 96 | VELINOR-SPECIFIC | Lighting and glow setup for the Velinor Talas room. |
| `MemorySequence.cs` | 144 | VELINOR-SPECIFIC | Memory-scene coroutine that disables Velinor player movement. |
| `Persistence\DevelopmentOverrides.cs` | 97 | VELINOR-SPECIFIC | Development flags tied to Velinor profile and inventory rules. |
| `Persistence\Editor\TitleScreenSetupTool.cs` | 72 | VELINOR-SPECIFIC | Creates Velinor title-screen objects in the open scene. |
| `Persistence\EffectiveState.cs` | 28 | VELINOR-SPECIFIC | Resolves Velinor production and override state. |
| `Persistence\MetaProgressManager.cs` | 92 | VELINOR-SPECIFIC | Velinor meta-progress save state. |
| `Persistence\PersistenceBootstrap.cs` | 60 | VELINOR-SPECIFIC | Ensures Velinor persistence managers exist. |
| `Persistence\PersistenceData.cs` | 107 | VELINOR-SPECIFIC | Velinor save data classes. |
| `Persistence\ProfileManager.cs` | 204 | VELINOR-SPECIFIC | Velinor profile load, save, and migration. |
| `Persistence\SaveCoordinator.cs` | 139 | VELINOR-SPECIFIC | Gathers Velinor game state for save and restore. |
| `Persistence\UI\ProfileManagementPanel.cs` | 30 | VELINOR-SPECIFIC | Velinor title-screen profile panel. |
| `Persistence\UI\ProfileSlotUI.cs` | 52 | VELINOR-SPECIFIC | Velinor profile-slot UI. |
| `ProjectorEffectController.cs` | 162 | VELINOR-SPECIFIC | Triglyph projector beam effect for Velinor. |
| `ProjectorInteractionController.cs` | 479 | VELINOR-SPECIFIC | Velinor triglyph projector interaction and glyph collection. |
| `Scenes\GlyphDepthAdjuster.cs` | 154 | VELINOR-SPECIFIC | Moves Velinor glyphs between depth layers after a transition. |
| `Scenes\GlyphDepthAdjusterTrigger.cs` | 126 | VELINOR-SPECIFIC | Trigger that sets up the Velinor glyph depth adjusters. |
| `Scenes\MachinesCaveIntroController.cs` | 104 | VELINOR-SPECIFIC | Intro sequence for MachinesCave_01. |
| `ScreenHotspot.cs` | 124 | VELINOR-SPECIFIC | Clickable Velinor screen hotspot that reports clicks to the screen sequence. |
| `ScreenInteractionController.cs` | 168 | VELINOR-SPECIFIC | Opens the Velinor codex or screen access on E. |
| `ScreenSequenceController.cs` | 347 | VELINOR-SPECIFIC | Velinor screen-interaction sequence and completion logic. |
| `SimpleMachinesCaveSetup.cs` | 95 | VELINOR-SPECIFIC | Builds the machines-cave layout at runtime. |
| `Testing\ManualMemoryTestInitializer.cs` | 151 | VELINOR-SPECIFIC | Test loader for Velinor memory fragments. |
| `Testing\MemoryFragmentTestSetup.cs` | 134 | VELINOR-SPECIFIC | Test setup for Velinor memory fragments in the codex. |
| `Testing\MemoryGridController.cs` | 248 | VELINOR-SPECIFIC | Test controller for the Velinor memory grid. |
| `Testing\MindLogInitializer.cs` | 136 | VELINOR-SPECIFIC | Loads Velinor memory fragments into MindLogManager. |
| `Testing\SaoriMemorySetup.cs` | 72 | VELINOR-SPECIFIC | Creates a Saori memory entry for testing. |
| `Testing\SimpleTestLoader.cs` | 67 | VELINOR-SPECIFIC | Test loader with hardcoded Velinor memory data. |
| `TriglyphMonsterProjector.cs` | 89 | VELINOR-SPECIFIC | Floats and projects a Velinor Triglyph monster. |
| `UI\BitsDisplayUI.cs` | 79 | VELINOR-SPECIFIC | Velinor bits (currency) display. |
| `UI\Codex\MemoryExpandedUI.cs` | 273 | VELINOR-SPECIFIC | Expanded Velinor memory view in the codex. |
| `UI\Codex\MemoryGridUI.cs` | 483 | VELINOR-SPECIFIC | Velinor codex memory grid. |
| `UI\CodexController.cs` | 955 | VELINOR-SPECIFIC | Velinor codex controller; subscribe mismatch (lines 84, 118). |
| `UI\CodexDevice.cs` | 226 | VELINOR-SPECIFIC | Velinor codex device with glyph pages. |
| `UI\CodexViewController.cs` | 570 | VELINOR-SPECIFIC | Velinor Mind Log view controller. |
| `UI\GlyphGridPagination.cs` | 138 | VELINOR-SPECIFIC | Velinor glyph grid pagination. |
| `UI\InventoryManagerUI.cs` | 584 | VELINOR-SPECIFIC | Velinor inventory panel controller. |
| `UI\MemoryReconstruction\MemoryReconstructionCandidate.cs` | 143 | VELINOR-SPECIFIC | Draggable Velinor memory candidate for the reconstruction puzzle. |
| `UI\MemoryReconstruction\MemoryReconstructionController.cs` | 356 | VELINOR-SPECIFIC | Velinor memory-reconstruction puzzle controller. |
| `UI\MemoryReconstruction\MemoryReconstructionSlot.cs` | 45 | VELINOR-SPECIFIC | Slot for the Velinor memory-reconstruction puzzle. |
| `UI\MindLogPersistence.cs` | 262 | VELINOR-SPECIFIC | Keeps Velinor Mind Log containers visible when unlocked. |
| `UI\OverworldMapUI.cs` | 328 | VELINOR-SPECIFIC | Velinor overworld map and region switching. |
| `UI\ProximityTrackerUI.cs` | 138 | VELINOR-SPECIFIC | Velinor glyph proximity tracker light. |
| `UI\StatDisplayUI.cs` | 74 | VELINOR-SPECIFIC | Debug overlay for Velinor stats. |
| `UI\StoryScreenInteraction.cs` | 248 | VELINOR-SPECIFIC | Velinor story-screen trigger on E. |
| `UI\TitleScreenManager.cs` | 325 | VELINOR-SPECIFIC | Velinor title screen with New Game and Continue flow. |
| `UI\TradeItemEntryUI.cs` | 48 | VELINOR-SPECIFIC | Velinor trade-panel item row. |
| `UI\TradeUIPanel.cs` | 189 | VELINOR-SPECIFIC | Velinor NPC trade panel. |
| `UI\TriglyphPuzzleController.cs` | 557 | VELINOR-SPECIFIC | Velinor triglyph puzzle and door sequence. |
| `Utils\VelinorBlink.cs` | 406 | VELINOR-SPECIFIC | Velinor blink state machine; a character-specific overlay. |


### 5.5 NOT ELIGIBLE / RESTRICTED (28)

Each row here depends on StarterAssets, UMA, third-party asset packs, or Velinor-specific player and scene code. Recommendation is blocked until the licensing gate in Section 6 is cleared.

| Path | Lines | Classification | Reason |
|---|---:|---|---|
| `Core\InteractionPromptUI.cs` | 101 | NOT ELIGIBLE / RESTRICTED | Ties interaction prompts to StarterAssets interaction types. |
| `Core\VelinorPlayerController.cs` | 383 | NOT ELIGIBLE / RESTRICTED | Player controller on StarterAssets ThirdPersonController and Velinor player code. |
| `Core\VelinorStarterAssetsInputs.cs` | 206 | NOT ELIGIBLE / RESTRICTED | Input adapter for StarterAssets, namespace-bound to StarterAssets. |
| `Editor\AddPlayerController.cs` | 64 | NOT ELIGIBLE / RESTRICTED | Adds the Velinor player controller that uses StarterAssets. |
| `Editor\CleanupPlayerScripts.cs` | 72 | NOT ELIGIBLE / RESTRICTED | Edits Velinor player scripts on a StarterAssets-based player. |
| `Editor\CreatePlayerFromScratch.cs` | 137 | NOT ELIGIBLE / RESTRICTED | Builds the Velinor player from StarterAssets components. |
| `Editor\DisableIsometricCameraRotation.cs` | 35 | NOT ELIGIBLE / RESTRICTED | Edits the Velinor player camera setup that uses StarterAssets. |
| `Editor\FixBuildingPrefabPlayer.cs` | 185 | NOT ELIGIBLE / RESTRICTED | Repairs the Velinor player prefab, which uses StarterAssets. |
| `Editor\FixBuildingPrefabScene.cs` | 241 | NOT ELIGIBLE / RESTRICTED | Scene repair for the Velinor building that depends on StarterAssets. |
| `Editor\FixMachinesCavePlayer.cs` | 132 | NOT ELIGIBLE / RESTRICTED | Repairs the Velinor player in the machines cave; StarterAssets. |
| `Editor\FixMachinesCaveScene.cs` | 228 | NOT ELIGIBLE / RESTRICTED | Scene repair for the machines cave that depends on StarterAssets. |
| `Editor\FixPrefabsForInteraction.cs` | 128 | NOT ELIGIBLE / RESTRICTED | Adds StarterAssets-based interaction components to Velinor prefabs. |
| `Editor\PopulateMarketScene.cs` | 370 | NOT ELIGIBLE / RESTRICTED | Loads its player from a StarterAssets prefab path and places third-party market-kit prefabs (Mediterranean Ruins Kit); licences unverified. |
| `Editor\SetupInteractionUI.cs` | 76 | NOT ELIGIBLE / RESTRICTED | Sets up interaction UI that depends on StarterAssets. |
| `Editor\SetupVelinorGameplay.cs` | 152 | NOT ELIGIBLE / RESTRICTED | Gameplay setup that depends on StarterAssets. |
| `Editor\SimplifiedMarketScene.cs` | 666 | NOT ELIGIBLE / RESTRICTED | Market scene generator that uses third-party asset-pack content (AssetPackManager). |
| `Editor\VelinorGameplaySceneSetup.cs` | 305 | NOT ELIGIBLE / RESTRICTED | Gameplay scene setup that uses StarterAssets. |
| `Editor\VelinorGameplaySetup.cs` | 222 | NOT ELIGIBLE / RESTRICTED | Gameplay setup that uses StarterAssets. |
| `Editor\VelinorSceneSetup.cs` | 229 | NOT ELIGIBLE / RESTRICTED | Uses the StarterAssets namespace and adds VelinorStarterAssetsInputs and VelinorPlayerController to the player. |
| `Editor\AssetPackManager.cs` | 664 | NOT ELIGIBLE / RESTRICTED | Manages third-party asset-pack imports; licence and redistribution unverified. |
| `PlayerCharacterSetup.cs` | 270 | NOT ELIGIBLE / RESTRICTED | UMA avatar setup; UMA licence unverified. |
| `PlayerController2D5.cs` | 431 | NOT ELIGIBLE / RESTRICTED | Main 2D-style player controller (new Input System, movement, interaction, footsteps, animation); its StarterAssets animation conventions and Velinor wiring are unverified. |
| `StartDialogueOnTrigger.cs` | 137 | NOT ELIGIBLE / RESTRICTED | Trigger volume that starts a DialogueManager dialogue, gated by a GameFlag; uses the StarterAssets namespace. |
| `StarterAssets\InteractableObject.cs` | 80 | NOT ELIGIBLE / RESTRICTED | StarterAssets-namespace interactable; StarterAssets licence unverified. |
| `StarterAssets\InteractionZone.cs` | 83 | NOT ELIGIBLE / RESTRICTED | StarterAssets-namespace interaction zone; StarterAssets licence unverified. |
| `StarterAssets\VelinorRespawnPlayer.cs` | 70 | NOT ELIGIBLE / RESTRICTED | Respawn for the Velinor player in the StarterAssets namespace. |
| `ThirdPersonPlayerSetup.cs` | 128 | NOT ELIGIBLE / RESTRICTED | Editor-style builder for a third-person player that loads StarterAssets ThirdPersonController prefabs from Assets/StarterAssets (it states it uses StarterAssets instead of UMA); unguarded UnityEditor use in the runtime folder. |
| `VelinorSceneSetup.cs` | 181 | NOT ELIGIBLE / RESTRICTED | Context-menu tool that creates UMA character and generator objects and looks up UMA.CharacterSystem types by reflection (lines 127, 143); no UMA folder or package found in this pass. |

### 5.6 INSUFFICIENT EVIDENCE (9)

These files have no usable purpose text, or only a thin purpose. Coupling was checked. The label is a provisional name-level judgement, not a finding that the file is reusable.

| Path | Lines | Classification | Reason |
|---|---:|---|---|
| `Core\SimpleNPC.cs` | 34 | INSUFFICIENT EVIDENCE | Five DialogueManager and Velinor hits; too small to judge reuse. |
| `DoorController.cs` | 59 | INSUFFICIENT EVIDENCE | One coupling hit; purpose recorded only in outline. |
| `Examples\CharacterControlDemo.cs` | 311 | INSUFFICIENT EVIDENCE | Example file with 17 hits (legacy Input.Get*, Velinor.Utils, Velinor.Animation); may be third-party sample code. Provenance unverified. |
| `GlyphCombinationUI.cs` | 77 | INSUFFICIENT EVIDENCE | Zero coupling hits; purpose unclear from name. |
| `Interactions\DoorAnimationController.cs` | 68 | INSUFFICIENT EVIDENCE | Zero coupling hits; door animation purpose unclear. |
| `MainMenu.cs` | 15 | INSUFFICIENT EVIDENCE | Only 15 lines; contents beyond the purpose list not reviewed. |
| `SceneGraph.cs` | 63 | INSUFFICIENT EVIDENCE | Zero coupling hits; scene graph purpose thin and generic. |
| `SceneNode.cs` | 44 | INSUFFICIENT EVIDENCE | Zero coupling hits; scene node purpose thin and generic. |
| `Scenes\CaveDoorSequencer.cs` | 23 | INSUFFICIENT EVIDENCE | One coupling hit; too small to judge. |

## 6. Ownership, licensing, and open questions

No candidate may be commercialised until every item below is closed. Each item is a gate, not a finding of infringement.

### 6.1 StarterAssets (gate: licence unverified)

- Asset folders: `Velinor-Unity\Assets\StarterAssets` (ThirdPersonController, Environment, Mobile, InputSystem) and `Velinor-Unity\Assets\Starter Assets` (FirstPersonController, Runtime, Editor URP wizard).
- Script coupling: 26 project-owned `.cs` files reference StarterAssets (17 under `Editor\`, 3 under `StarterAssets\`, 3 at the Scripts root, and `Core\InteractionPromptUI.cs`, `Core\VelinorPlayerController.cs`, `Core\VelinorStarterAssetsInputs.cs`).
- Runtime-ready prefabs and input assets (`PlayerArmature.prefab`, `InputSystem_Actions.inputactions`) are loaded by path from `Assets/StarterAssets/...` in `ThirdPersonPlayerSetup.cs` and `Editor\VelinorGameplaySetup.cs`.
- Effect: every candidate that touches these files is blocked. Velinor's own player code (`Core\VelinorPlayerController.cs`, `Core\VelinorStarterAssetsInputs.cs`) depends on StarterAssets types, so it is not extractable until the licence is confirmed or the dependency is removed.

### 6.2 UMA (gate: referenced, not found)

- Script references: `PlayerCharacterSetup.cs` (UMA avatar, lines 5, 12, 24, 61), `VelinorSceneSetup.cs` (context menus and reflection lookups of `UMA.CharacterSystem.UMAGenerator` and `UMAContext` at lines 127 and 143), and comment-only mentions in `ThirdPersonPlayerSetup.cs:7` (which says it does not use UMA) and `CharacterGroundMovement.cs:36`.
- No UMA folder exists under `Velinor-Unity\Assets`, and `Packages\manifest.json` declares no UMA package. The reflection lookups in `VelinorSceneSetup.cs` therefore have no target in this checkout. Whether UMA is installed elsewhere is an open question.
- Effect: `PlayerCharacterSetup.cs` and `VelinorSceneSetup.cs` are blocked until the UMA status and licence are established.

### 6.3 Spine (gate: licence unverified; correction to earlier note)

- Correction: the earlier note that there were no Spine hits was slightly wrong. The four matching files do not use the Spine SDK. They are a Mecanim enum (`HumanBodyBones.Spine`, `PostureCorrection.cs:22-23`) and a bone-name check (`Utils\CharacterBoneController.cs:111-112`). No script calls the Spine runtime.
- Asset folders present: `Velinor-Unity\Assets\Spine` (includes `Runtime\spine-unity` and `Runtime\spine-csharp`, with asmdefs and an Editor importer) and `Velinor-Unity\Assets\Spine Examples` (sample skeletons with per-skeleton `license.txt` files and example scenes).
- Effect: no script is blocked by Spine code, but the Spine folders are third-party runtime assets. Their licence must be checked before any package that might bundle or reference them. Remove or exclude them from any package.

### 6.4 Third-party asset packs (gate: licence unverified)

- Third-party folders present under `Velinor-Unity\Assets` (confirmed by directory listing): `3 English Oak Set`, `AnythingWorldExamples`, `Blackant Master Studio`, `CrackedTree`, `DreamTree2`, `EmbersStorm – Mediterranean Ruins Building Kit`, `FreeTestCharacterAsuna`, `GreenBugGames`, `HeneGames`, `Kevin Iglesias`, `Medieval Props Pack 01`, `Modern_Bench Pack`, `Modular Sci-Fi Generator Kit`, `Modular_SciFi_Pack (146 Objects, LowPoly)`, `MoCapCentral`, `NatureManufacture Assets`, `Polyeler`, `PolyPeople_MedievalEurope_Peasants_Free`, `Rocks and Vegetation Pack`, `Tree_Packs`, and `TerrainDemoScene_URP`. Presence is confirmed; no licence has been reviewed for any of them.
- `Editor\AssetPackManager.cs` (664 lines) indexes prop and tree assets from named packs (DreamTree2, EnglishOakSet, DryTrees, KylesRockPack, TheShed, MedievalProps). `Editor\SimplifiedMarketScene.cs` and `Editor\PopulateMarketScene.cs` place those assets.
- Effect: `AssetPackManager.cs`, `SimplifiedMarketScene.cs`, and `PopulateMarketScene.cs` are blocked. Asset-pack content must not be packaged, and the packaging of any tool that calls these packs is blocked.

### 6.5 Untracked files and open questions

- `Velinor-Unity\Audit-VelinorScripts.ps1` is untracked in git. Its author and purpose are not recorded in the repo. It is not a project script and is excluded from the 274-script count.
- `Velinor-Unity\Assets\Prefabs\UI\SceneManager.prefab` is untracked in git. Its origin and whether it is Velinor-authored is unknown.
- Open questions for the owner: (a) the StarterAssets licence and whether it permits a derivative tool; (b) whether UMA is installed or was removed; (c) the Spine licence for the `Spine` and `Spine Examples` folders; (d) the licence of each asset pack named in 6.4; (e) who wrote `Examples\CharacterControlDemo.cs` and whether it is third-party sample code.
- Demand evidence: none found in the repository. Demand is UNVERIFIED for every candidate.

## 7. Validation

### 7.1 Counts per classification (section 5 tables)

| Classification | Rows in section 5 |
|---|---|
| STRONG CANDIDATE | 5 |
| POSSIBLE CANDIDATE | 75 |
| INTERNAL STUDIO TOOL | 15 |
| VELINOR-SPECIFIC | 142 |
| NOT ELIGIBLE / RESTRICTED | 28 |
| INSUFFICIENT EVIDENCE | 9 |
| **Total** | **274** |

### 7.2 Manifest coverage

- Method: a read-only PowerShell check compared every `RELATIVE_PATH` in `AUDIT_MANIFEST_UNIFIED_274.csv` (274 rows) with the backticked path in each section 5 table row.
- Result: all 274 manifest paths appear in section 5. No path appears more than once. The document contains no path that is absent from the manifest.
- Each row's line count matches the manifest `LINE_COUNT`, and each row carries one of the six labels exactly.
- Caveat: the check covers path, line count, and label format. It does not re-verify each one-line reason against its source file.





