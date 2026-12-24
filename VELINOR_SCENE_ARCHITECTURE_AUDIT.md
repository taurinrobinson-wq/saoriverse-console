# VELINOR-UNITY — Scene Architecture Audit

**Audience:** Contractor-facing technical report. Suitable for selective handoff after owner review.
**Companion document:** `VELINOR_FULL_CODEBASE_AUDIT_v2.md` (C# codebase audit). Cross-references are given in Section 13.
**Scope:** 20 scenes specified by the owner (listed in Section 1). `Marketplace.unity` is build-enabled but is outside the owner-specified scope and was not reviewed.

---

## 0. Method and evidence limits (read first)

- **Static analysis only.** Every finding comes from parsing Unity YAML (`.unity`, `.prefab`, `.meta`, `ProjectSettings/EditorBuildSettings.asset`) with a read-only parser. No scene was opened in the Unity Editor. No Play Mode run was performed.
- **Nothing is runtime-tested.** A "CONFIGURATION VERIFIED" result means only that the serialized configuration showed no defect within static evidence. Every finding requires Unity Editor validation before a fix is made.
- **Read-only.** No scene, prefab, script, asset, package, or project setting was modified. Git status for `Velinor-Unity` shows the same 19 pre-existing entries as before this audit.
- **Not inspected:** camera rigs, audio sources and clips beyond component presence, animation controllers, light objects beyond counts, and full GameObject hierarchy paths. Those cells are marked UNVERIFIED.
- **Parser caveats:** string values are capped (160 characters for overrides, 700 for field dumps). Stripped-transform path resolution is approximate. Built-in Unity resource GUIDs (`0000000000000000f000000000000000`, `...e000...`) show as unresolved in the parser. They are normal and are not defects.
- **Unresolved-GUID checks:** the unresolved GUIDs in Section 7 were searched in `Assets`, `Packages`, `Library\PackageCache`, and `Library` metadata. None were found.

---

## 1. Complete scene inventory

All 20 scenes below are in scope. Build status comes from `ProjectSettings/EditorBuildSettings.asset`.

| # | Scene (asset path) | Scene GUID | Build Settings | Family | Apparent role |
|---|---|---|---|---|---|
| 1 | `Assets/Scenes/TalasRoom.unity` | `9474ed64d6af73740907076117508d4e` | Enabled | Standalone | Gameplay (cave-style room with glyph/diary systems) |
| 2 | `Assets/Scenes/TitleScene.unity` | `701d8f17e793cd4458b4e9a14130de25` | Enabled | Standalone | Title / menu |
| 3 | `Assets/Scenes/Desert_Saori_Meeting.unity` | `a6ae80d59e39c464dad8283c585c74f5` | Enabled | Desert | Dialogue/meeting scene |
| 4 | `Assets/Scenes/DesertToMarketTrek_00.unity` | `b1b0c1cad848b2649a1528bad0b583e6` | Enabled | Desert | Gameplay traversal |
| 5 | `Assets/Scenes/DesertToMarketTrek_01.unity` | `4fc14e23bfe90ab4c86b398de6fb1f10` | Enabled | Desert | Gameplay traversal |
| 6 | `Assets/Scenes/InsideMarket_00_01.unity` | `3003fc9ab3398b043a462db46fb1b7f3` | Enabled | InsideMarket G1 | Gameplay (market interior) |
| 7 | `Assets/Scenes/InsideMarket_00_02.unity` | `da36891b6615fb645898bddc436506dc` | Enabled | InsideMarket G1 | Gameplay (market interior) |
| 8 | `Assets/Scenes/InsideMarket_00_03.unity` | `64303fcab08f75444a0a3eceb186b81a` | Enabled | InsideMarket G1 | Gameplay (market interior) |
| 9 | `Assets/Scenes/InsideMarket_01_01.unity` | `4a45b889f2bb0854781f6c4253a87715` | Enabled | InsideMarket G2 | Gameplay (market interior) |
| 10 | `Assets/Scenes/InsideMarket_01_02.unity` | `17c7c7d7fdd57cf4a825063b8fa19af5` | Enabled | InsideMarket G2 | Gameplay (market interior) |
| 11 | `Assets/Scenes/InsideMarket_02.unity` | `34818071c367c5a4d8216635be20d219` | Enabled | InsideMarket G2 | Gameplay (glyph area; has `GlyphPickup_Temp`) |
| 12 | `Assets/Scenes/InsideMarket_RF_LeftFork_00.unity` | `866b10f604d0c9a468080851e76932fe` | Enabled | RF | Gameplay (left-fork bridge) |
| 13 | `Assets/Scenes/InsideMarket_RF_LeftFork_01_OVGate.unity` | `a5ad3c1cd7c82e046920786eb5c1160f` | Enabled | RF | Gameplay (left-fork bridge) |
| 14 | `Assets/Scenes/Marketplace_LeftFork_01a.unity` | `eb5ffc63adf15d940a6d035661aba009` | **Not enabled** | Marketplace | Unknown; see Section 8 |
| 15 | `Assets/Scenes/Marketplace_LeftFork_01b.unity` | `acd43b46bde0daa438b890557514ce63` | Enabled | Marketplace | Gameplay |
| 16 | `Assets/Scenes/Marketplace_LeftFork_01b-01.unity` | `e8a2ae1996f896349ae73fd9d8f0fb1a` | Enabled | Marketplace | Gameplay (link to TalasRoom) |
| 17 | `Assets/Scenes/MachinesCave/MachinesCave_00/MachinesCave_00_URP.unity` | `9e14c9c8f9015aa45bd97333414c857d` | Enabled | MachinesCave | Gameplay (URP cave entry) |
| 18 | `Assets/Scenes/MachinesCave/MachinesCave_01/MachinesCave_01.unity` | `5f5bd95c9366ef14bae51330ec4a5fa7` | Enabled | MachinesCave | Gameplay (intro controller present) |
| 19 | `Assets/Scenes/MachinesCave/MachinesCave_01/MachinesCave_01_01.unity` | `c198c16c26269aa4896074ddeff9c59e` | **Not enabled** | MachinesCave | Unknown; possible variant of 18 |
| 20 | `Assets/Scenes/MachinesCave/MachinesCave_02/MachinesCave_02.unity` | `5bf9a8aceb247994d8cddb66e9669e17` | Enabled | MachinesCave | Memory/projector puzzle scene |

**Referenced but outside scope (not reviewed):**
- `Assets/Scenes/MachinesCave/Archive/MachinesCave_02.unity` (GUID `eba0beb40fc3b0d4fb49ec0764ac2efd`). Not build-enabled. Referenced by an asset field in `MachinesCave_01` and `MachinesCave_01_01`.
- `Assets/Scenes/Marketplace.unity`. Build-enabled, outside the owner-specified scope. Noted only as a Build Settings observation.
- `Assets/Scenes/MachinesCave/MachinesCave_00/MachinesCave_00.unity` (not in scope).

**Build Settings order (for enabled scenes):** the owner-specified scenes are enabled in the list except for `Marketplace_LeftFork_01a` and `MachinesCave_01_01`. `MainMenu.cs:9` advances progression by `buildIndex + 1`, so index order is a runtime dependency. Build index values were not extracted in this pass; ordering is UNVERIFIED.

---

## 2. Scene-review status

| Scene | Review status (static) | Runtime-tested | Readiness classification (Section 9) |
|---|---|---|---|
| TalasRoom | Fully parsed; references resolved | No | CONFIGURATION VERIFIED (static) |
| TitleScene | Fully parsed; references resolved; start target UNVERIFIED | No | CONFIGURATION VERIFIED (static) |
| Desert_Saori_Meeting | Fully parsed; 1 unresolved profile reference | No | POTENTIAL CONFIGURATION ISSUE |
| DesertToMarketTrek_00 | Fully parsed; 1 unresolved profile reference | No | POTENTIAL CONFIGURATION ISSUE |
| DesertToMarketTrek_01 | Fully parsed; broken exit target | No | FUNCTIONALLY INCOMPLETE |
| InsideMarket_00_01 | Fully parsed; no active exit found | No | POTENTIAL CONFIGURATION ISSUE |
| InsideMarket_00_02 | Fully parsed; unresolved prefab and broken exit target | No | FUNCTIONALLY INCOMPLETE |
| InsideMarket_00_03 | Fully parsed; unresolved prefab and profile | No | FUNCTIONALLY INCOMPLETE |
| InsideMarket_01_01 | Fully parsed; 1 unresolved profile reference | No | POTENTIAL CONFIGURATION ISSUE |
| InsideMarket_01_02 | Fully parsed; 1 unresolved profile reference | No | POTENTIAL CONFIGURATION ISSUE |
| InsideMarket_02 | Fully parsed; unresolved profile; dead trigger | No | POTENTIAL CONFIGURATION ISSUE |
| InsideMarket_RF_LeftFork_00 | Fully parsed; 1 unresolved profile reference | No | POTENTIAL CONFIGURATION ISSUE |
| InsideMarket_RF_LeftFork_01_OVGate | Fully parsed; 1 unresolved profile reference | No | POTENTIAL CONFIGURATION ISSUE |
| Marketplace_LeftFork_01a | Fully parsed; not in build; no active inbound path | No | POTENTIAL CONFIGURATION ISSUE |
| Marketplace_LeftFork_01b | Fully parsed; references resolved | No | CONFIGURATION VERIFIED (static) |
| Marketplace_LeftFork_01b-01 | Fully parsed; references resolved | No | CONFIGURATION VERIFIED (static) |
| MachinesCave_00_URP | Fully parsed; 1 unresolved profile; exit is inert | No | POTENTIAL CONFIGURATION ISSUE |
| MachinesCave_01 | Fully parsed; archive asset/name mismatch | No | POTENTIAL CONFIGURATION ISSUE |
| MachinesCave_01_01 | Fully parsed; not in build; sole inbound target is broken | No | POTENTIAL CONFIGURATION ISSUE |
| MachinesCave_02 | Fully parsed; exit targets a non-build scene | No | FUNCTIONALLY INCOMPLETE |

**Status totals:** 20 scenes discovered. 20 fully parsed (static). 0 runtime-tested. 20 require Editor-level verification before any finding is treated as confirmed at runtime.

---

## 3. Scene families and reference scenes

| Family | Scenes | Reference scene |
|---|---|---|
| Standalone | TalasRoom, TitleScene | NONE |
| Desert | DesertToMarketTrek_00, DesertToMarketTrek_01, Desert_Saori_Meeting | NONE |
| InsideMarket G1 | InsideMarket_00_01, InsideMarket_00_02, InsideMarket_00_03 | NONE |
| InsideMarket G2 | InsideMarket_01_01, InsideMarket_01_02, InsideMarket_02 | NONE |
| RF (LeftFork) | InsideMarket_RF_LeftFork_00, InsideMarket_RF_LeftFork_01_OVGate | NONE |
| Marketplace | Marketplace_LeftFork_01a, Marketplace_LeftFork_01b, Marketplace_LeftFork_01b-01 | NONE |
| MachinesCave | MachinesCave_00_URP, MachinesCave_01, MachinesCave_01_01, MachinesCave_02 | NONE |

No reference scene is selected. No file in the repository establishes a baseline for any family. Several families use different player and ambient prefab variants (Section 5), and there is no evidence of which variant is intended.

**Grouping note:** the InsideMarket scenes are split into G1 and G2 to keep tables readable. The RF scenes are a separate family because their connectivity (Section 6) differs from G1 and G2.

---

## 4. Scene-serialized, runtime-created, and persistent objects

Findings in this report are based on scene-serialized objects only, except where noted.

- **Scene-serialized:** all GameObjects, components, and prefab instances that appear in the `.unity` YAML.
- **Runtime-created or persistent (not verified):**
  - `SceneTransitionManager` in `TalasRoom` and `TitleScene` may be created as a `DontDestroyOnLoad` object. Its lifetime and whether it creates a second instance in other scenes is UNVERIFIED.
  - `SceneSpawnManager` (in `TalasRoom`) holds a static spawn ID (`SceneSpawnManager.cs:23`). Spawn selection across scenes depends on static state and is UNVERIFIED for scenes that do not contain it.
  - `GlyphChamber.cs:63-77` loads chamber scenes additively. Chamber scenes are not in the 20-scene scope.
  - `InventoryService` (in `InsideMarket_02`) may be persistent. Its lifetime is UNVERIFIED.
- Any "missing manager" conclusion in this report is marked UNVERIFIED unless the creating code was located.

---

## 5. Cross-scene comparison tables

Assessment values follow the owner template: MATCH, INTENTIONAL DIFFERENCE, CONFIGURATION DRIFT, CONFIRMED DEFECT, MISSING DEPENDENCY, NOT APPLICABLE, UNVERIFIED.
Recommended action values: PRESERVE, INVESTIGATE, REPAIR CANDIDATE, STANDARDIZE CANDIDATE, NO ACTION.

Player prefab names below are the asset file names: `Player_Lioren.prefab`, `Prefabs/Player 1.prefab` (note the space), `Characters/Lioren/Player_Lioren_Clean.prefab`.

### 5.1 Marketplace family

**SCENE FAMILY:** Marketplace (LeftFork)
**REFERENCE SCENE:** NONE
**INTENDED DIFFERENCES:** UNVERIFIED. No owner statement of intent in repository evidence.

| Component / System | Reference Scene | Variant A: Marketplace_LeftFork_01a | Variant B: Marketplace_LeftFork_01b | Variant C: Marketplace_LeftFork_01b-01 | Assessment | Recommended Action |
|---|---|---|---|---|---|---|
| Player / Spawn | NONE | `Prefabs/Player 1.prefab` ACTIVE; `Player_Lioren_Clean.prefab` instance root `m_IsActive` override = 0; SpawnPoint×4 | Same as A (`Player 1` ACTIVE; `Player_Lioren_Clean` root inactive); SpawnPoint×4 | `Player 1.prefab` only; SpawnPoint×6 | CONFIGURATION DRIFT (inactive second player copy in A/B only; spawn count 4 vs 6) | INVESTIGATE |
| Camera | NONE | UNVERIFIED | UNVERIFIED | UNVERIFIED | UNVERIFIED | INVESTIGATE |
| Lighting | NONE | Fog ON; ambient mode 0; Volume profile resolved | Same as A | Same as A | MATCH (render settings only) | NO ACTION |
| Audio | NONE | UNVERIFIED | UNVERIFIED | UNVERIFIED | UNVERIFIED | INVESTIGATE |
| Environment | NONE | ShadowDecal + SpriteShadow; 47 MonoBehaviours total | ShadowDecal + SpriteShadow | SpriteShadow only (no ShadowDecal) | UNVERIFIED (content difference, purpose unknown) | INVESTIGATE |
| Prefab Instances | NONE | 8 | 8 | 5 | UNVERIFIED | INVESTIGATE |
| Script Components | NONE | NPCDialogueDriver×2; ProximityTransitionZone×3; SceneStateController | NPCDialogueDriver×2; ProximityTransitionZone×3; SceneStateController | NPCDialogueDriver×1; ProximityTransitionZone×2; SceneStateController | CONFIGURATION DRIFT (A/B vs C) | INVESTIGATE |
| Serialized Fields | NONE | UNVERIFIED (only prefab overrides sampled) | UNVERIFIED | UNVERIFIED | UNVERIFIED | INVESTIGATE |
| Interaction Zones | NONE | Bottom ACTIVE; Right and Left GameObjects INACTIVE | Bottom ACTIVE; Right and Left INACTIVE | Bottom ACTIVE; SceneCollider ACTIVE | UNVERIFIED (side zones inert in A/B, absent in C) | INVESTIGATE |
| Dialogue Triggers | NONE | NPCDialogueDriver×2 | NPCDialogueDriver×2 | NPCDialogueDriver×1 | CONFIGURATION DRIFT (A/B vs C) | INVESTIGATE |
| Progression Flags | NONE | UNVERIFIED | UNVERIFIED | UNVERIFIED | UNVERIFIED | INVESTIGATE |
| Cinematic Triggers | NONE | UNVERIFIED | UNVERIFIED | UNVERIFIED | UNVERIFIED | INVESTIGATE |
| UI / EventSystem | NONE | UI_Canvas, GlyphUI; EventSystem | UI_Canvas, GlyphUI; EventSystem | UI_Canvas, GlyphUI; EventSystem | MATCH | NO ACTION |
| Persistent Managers | NONE | AmbientManager 1 prefab | AmbientManager 1 prefab | AmbientManager 1 prefab | MATCH | NO ACTION |
| Scene Transitions | NONE | Bottom → DesertToMarketTrek_01 (ACTIVE). Scene itself is not in Build Settings, so this exit is unreachable (Section 8) | Bottom → InsideMarket_00_01 (ACTIVE) | Bottom → Marketplace_LeftFork_01b (ACTIVE); SceneCollider → TalasRoom (ACTIVE) | MATCH for A/B/C active exits; A is unreachable from build (Section 8) | INVESTIGATE |

**Evidence for rows marked CONFIGURATION DRIFT:**
- **Player / Spawn:** in `Marketplace_LeftFork_01a.unity` and `Marketplace_LeftFork_01b.unity`, the PrefabInstance for `Characters/Lioren/Player_Lioren_Clean.prefab` (guid `2fc0dea09470315468c50f471202b64a`, root `Player_Lioren_Live`) has a root `m_IsActive` override of 0. The `Prefabs/Player 1.prefab` instance (guid `eca64849edfbf0345aad539a14c2ab34`, root `Player`) has `m_IsActive` = 1. The second player copy is therefore inactive. It is not a duplicate active player. Its presence is still drift relative to C, which has only `Player 1`. Scene 01b-01 has `SpawnPoint` count 6 while A and B have 4.
- **Script Components:** A and B each have 2 `NPCDialogueDriver` components. C has 1. No purpose is recorded for the difference.
- **Interaction Zones:** the zone-level inert status is in Section 6. Side zones in A and B are inert and do not appear in C.

### 5.2 Standalone scenes (TalasRoom and TitleScene)

**SCENE FAMILY:** Standalone (not a family)
**REFERENCE SCENE:** NONE
**INTENDED DIFFERENCES:** Not comparable. Included only for completeness.

| Component / System | Reference Scene | Variant A: TalasRoom | Variant B: TitleScene | Assessment | Recommended Action |
|---|---|---|---|---|---|
| Player / Spawn | NONE | `Player_Lioren.prefab`; SpawnPoint×5 | No player prefab; no SpawnPoint | NOT APPLICABLE (TitleScene) | NO ACTION |
| Camera | NONE | UNVERIFIED | UNVERIFIED | UNVERIFIED | INVESTIGATE |
| Lighting | NONE | Fog ON; ambient mode 3; `DayNightSystem` skybox = built-in ID | Fog OFF; ambient mode 0 | INTENTIONAL DIFFERENCE is plausible but UNVERIFIED | INVESTIGATE |
| Audio | NONE | UNVERIFIED | `AmbientLayerController` present | UNVERIFIED | INVESTIGATE |
| Environment | NONE | RoomColliders, RoomAtmosphere, DayNightSystem, InteractionRimGlow | None (no environment prefabs) | NOT APPLICABLE (TitleScene) | NO ACTION |
| Prefab Instances | NONE | 9 (includes `Player_Lioren`, `DayNightSystem`, `UI_Canvas`, `GlyphUI`, `AmbientManager 1`) | 0 | NOT APPLICABLE (TitleScene) | NO ACTION |
| Script Components | NONE | SceneTransitionController, SceneTransitionManager, SceneSpawnManager, SceneStateController, ProximityTransitionZone, DialogueManager, CodexManagerInitializer, GlyphsDatabase, GlyphPlacementManager, NPCDialogueDriver, CaveMachineEffectsOverlay, DiaryManager | SaveCoordinator, SettingsManager, ProfileManager, TitleScreenManager, AmbientLayerController, SceneTransitionManager | MATCH (no defect within static evidence); overlapping transition components noted (Section 13) | PRESERVE |
| Serialized Fields | NONE | UNVERIFIED | UNVERIFIED | UNVERIFIED | INVESTIGATE |
| Interaction Zones | NONE | SceneCollider_Left ACTIVE → Marketplace_LeftFork_01b-01 | None | NOT APPLICABLE (TitleScene) | NO ACTION |
| Dialogue Triggers | NONE | NPCDialogueDriver present; DialogueManager present | None | UNVERIFIED | INVESTIGATE |
| Progression Flags | NONE | UNVERIFIED | UNVERIFIED | UNVERIFIED | INVESTIGATE |
| Cinematic Triggers | NONE | UNVERIFIED | UNVERIFIED | UNVERIFIED | INVESTIGATE |
| UI / EventSystem | NONE | UI_Canvas, GlyphUI | TitleScreenManager (UI owner UNVERIFIED) | UNVERIFIED | INVESTIGATE |
| Persistent Managers | NONE | SceneTransitionManager, SceneSpawnManager, SceneStateController, DialogueManager (instances not confirmed as DontDestroyOnLoad) | SaveCoordinator, SettingsManager, ProfileManager, SceneTransitionManager | UNVERIFIED (persistence not confirmed); see Section 4 | INVESTIGATE |
| Scene Transitions | NONE | SceneCollider_Left ACTIVE → Marketplace_LeftFork_01b-01 | Start target not extracted | UNVERIFIED (TitleScene start target) | INVESTIGATE |

**Evidence:** TitleScene has no `ProximityTransitionZone` and no `SpawnPoint`. Its start target is not in the parsed output, which is why it is UNVERIFIED.

### 5.3 InsideMarket G1 (InsideMarket_00_01, InsideMarket_00_02, InsideMarket_00_03)

**SCENE FAMILY:** InsideMarket G1
**REFERENCE SCENE:** NONE
**INTENDED DIFFERENCES:** UNVERIFIED. 00_01 is the only G1 scene with `DayNightSystem`, `PlayerReactiveLighting`, `RoomColliders`, and `RoomAtmosphere`. Those may be intentional, but no intent is recorded.

| Component / System | Reference Scene | Variant A: 00_01 | Variant B: 00_02 | Variant C: 00_03 | Assessment | Recommended Action |
|---|---|---|---|---|---|---|
| Player / Spawn | NONE | `Player_Lioren.prefab`; SpawnPoint×4 | `Prefabs/Player 1.prefab`; SpawnPoint×4 | `Prefabs/Player 1.prefab`; SpawnPoint×4 | CONFIGURATION DRIFT (player variant differs between A and B/C) | INVESTIGATE |
| Camera | NONE | UNVERIFIED | UNVERIFIED | UNVERIFIED | UNVERIFIED | INVESTIGATE |
| Lighting | NONE | Fog ON; ambient mode 3; skybox `Assets/Materials/Skybox_RealisticClouds.mat`; Volume profile resolved | Fog ON; ambient mode 0; skybox built-in ID; Volume profile UNRESOLVED (`27f5130a…`) | Same as B | CONFIGURATION DRIFT (A vs B/C), and MISSING DEPENDENCY (B, C) | INVESTIGATE; REPAIR CANDIDATE (B, C) |
| Audio | NONE | UNVERIFIED | UNVERIFIED | UNVERIFIED | UNVERIFIED | INVESTIGATE |
| Environment | NONE | InteractionRimGlow×3; RoomColliders; RoomAtmosphere; DayNightSystem; PlayerReactiveLighting×3 | InteractionRimGlow×3; no DayNightSystem | InteractionRimGlow×3; no DayNightSystem | CONFIGURATION DRIFT (A richer environment than B/C) | INVESTIGATE |
| Prefab Instances | NONE | 10 | 7 | 7 | UNVERIFIED (purpose of extra A instances unknown) | INVESTIGATE |
| Script Components | NONE | NPCDialogueDriver×3; PlayerReactiveLighting×3; SceneStateController | NPCDialogueDriver×2; AmbientLayerController; SceneStateController | Same as B | CONFIGURATION DRIFT | INVESTIGATE |
| Serialized Fields | NONE | UNVERIFIED | UNVERIFIED | UNVERIFIED | UNVERIFIED | INVESTIGATE |
| Interaction Zones | NONE | SceneCollider_Bottom GameObject INACTIVE (→ DesertToMarketTrek_01); RightSceneCollider and LeftSceneCollider colliders DISABLED. **No active exit zone found.** | SceneCollider_Bottom ACTIVE → DesertToMarketTrek_01; SceneCollider ACTIVE → targetScene `InsideMarket_01` (**no such scene**; asset `InsideMarket_01_01`) | SceneCollider_Bottom ACTIVE → DesertToMarketTrek_01; SceneCollider ACTIVE → InsideMarket_01_01 | CONFIRMED DEFECT (B exit name); MISSING DEPENDENCY (A has no active exit) | REPAIR CANDIDATE |
| Dialogue Triggers | NONE | NPCDialogueDriver×3 | NPCDialogueDriver×2 | NPCDialogueDriver×2 | CONFIGURATION DRIFT (A vs B/C) | INVESTIGATE |
| Progression Flags | NONE | UNVERIFIED | UNVERIFIED | UNVERIFIED | UNVERIFIED | INVESTIGATE |
| Cinematic Triggers | NONE | UNVERIFIED | UNVERIFIED | UNVERIFIED | UNVERIFIED | INVESTIGATE |
| UI / EventSystem | NONE | UI_Canvas, GlyphUI | UI_Canvas **UNRESOLVED** (`2cea79e3…`, PI fileID 326939419); GlyphUI | Same as B | MISSING DEPENDENCY (B, C) | REPAIR CANDIDATE |
| Persistent Managers | NONE | AmbientManager 1 | None (AmbientLayerController present instead) | Same as B | CONFIGURATION DRIFT (A vs B/C) | INVESTIGATE |
| Scene Transitions | NONE | Inbound from Marketplace_LeftFork_01b Bottom (ACTIVE), RF_LeftFork_01_OVGate Bottom (ACTIVE). Outbound: none active | Inbound from Desert_01/RF/01_02 variants as listed; Outbound: Bottom → 01 (ACTIVE); SceneCollider → `InsideMarket_01` broken | Outbound Bottom → 01 (ACTIVE); SceneCollider → 01_01 (ACTIVE) | CONFIRMED DEFECT (B); MISSING DEPENDENCY (A exit) | REPAIR CANDIDATE |

**Evidence for rows marked CONFIRMED DEFECT or MISSING DEPENDENCY:**
- **Broken exit name (00_02):** `InsideMarket_00_02.unity` SceneCollider (ProximityTransitionZone, MB enabled, collider enabled, GameObject active). `targetScene` = `InsideMarket_01`. `targetSceneAsset` = `InsideMarket_01_01.unity`. The runtime path uses the name (`ProximityTransitionZone.cs:176-189` → `SceneTransitionManager.cs:74-85`). No scene named `InsideMarket_01` exists under `Assets`. Expected runtime behavior: the load fails. This is static reasoning and must be confirmed in the Editor.
- **Missing UI_Canvas (00_02 and 00_03):** PrefabInstance `UI_Canvas` with source GUID `2cea79e3f2ef1c040b327aee9b816917`. This GUID is absent from every `.meta` under `Assets` and `Packages`, and from `Library\PackageCache`. The current `Prefabs/UI/UI_Canvas.prefab.meta` GUID is `323b337dcda54144eb4c6d0b71de20c4`. Whether `UI_Canvas.prefab` is the intended replacement is UNVERIFIED.
- **No active exit (00_01):** all three ProximityTransitionZones have either an inactive GameObject or a disabled collider. Exit mechanisms other than ProximityTransitionZone were not found in the parse; they are UNVERIFIED.

### 5.4 InsideMarket G2 (InsideMarket_01_01, InsideMarket_01_02, InsideMarket_02)

**SCENE FAMILY:** InsideMarket G2
**REFERENCE SCENE:** NONE
**INTENDED DIFFERENCES:** UNVERIFIED. `InsideMarket_02` contains `InventoryService`, `GlyphPickup_Temp`, two `NPCController`s, and `Ravi`. Those appear to belong to a glyph-progression variant, but no intent is recorded.

| Component / System | Reference Scene | Variant A: 01_01 | Variant B: 01_02 | Variant C: 02 | Assessment | Recommended Action |
|---|---|---|---|---|---|---|
| Player / Spawn | NONE | `Prefabs/Player 1.prefab`; SpawnPoint×4 | `Prefabs/Player 1.prefab`; SpawnPoint×4 | `Prefabs/Player 1.prefab`; SpawnPoint×5 | MATCH for player prefab; SpawnPoint count differs (C) | INVESTIGATE |
| Camera | NONE | UNVERIFIED | UNVERIFIED | UNVERIFIED | UNVERIFIED | INVESTIGATE |
| Lighting | NONE | Fog ON; ambient mode 0; profile UNRESOLVED (`27f5130a…`) | Same as A (profile UNRESOLVED) | Same as A (profile UNRESOLVED) | MISSING DEPENDENCY (all three) | REPAIR CANDIDATE |
| Audio | NONE | UNVERIFIED | UNVERIFIED | UNVERIFIED | UNVERIFIED | INVESTIGATE |
| Environment | NONE | RoomColliders not present; no DayNightSystem | No DayNightSystem | No DayNightSystem | MATCH (no environment systems) | NO ACTION |
| Prefab Instances | NONE | 4 | 3 | 7 (includes `AmbientManager 1`, `Ravi`, `UI_Canvas`, `Player 1`) | UNVERIFIED | INVESTIGATE |
| Script Components | NONE | SceneStateController | NPCDialogueDriver×1; AmbientLayerController; SceneStateController | InventoryService; NPCController×2; GlyphPickup_Temp; no AmbientLayerController | CONFIGURATION DRIFT (C) | INVESTIGATE |
| Serialized Fields | NONE | UNVERIFIED | UNVERIFIED | UNVERIFIED | UNVERIFIED | INVESTIGATE |
| Interaction Zones | NONE | Bottom ACTIVE → InsideMarket_00_01 (name matches asset); SceneCollider ACTIVE → InsideMarket_01_02 | Bottom ACTIVE → 01_01; Top ACTIVE → RF_LeftFork_00; RIght ACTIVE → InsideMarket_02 (name typo `RIght`, cosmetic) | Bottom ACTIVE → 01_01; SceneCollider ACTIVE → MachinesCave_01 (build, ACTIVE); SceneCollider_Right: collider ACTIVE, ProximityTransitionZone MB DISABLED, target empty; Bottom_PostGlyph GameObject INACTIVE → 01_02 | CONFIGURATION DRIFT (C: dead right trigger and inactive post-glyph exit) | INVESTIGATE |
| Dialogue Triggers | NONE | None | NPCDialogueDriver×1 | NPCController×2 (not a dialogue driver) | UNVERIFIED | INVESTIGATE |
| Progression Flags | NONE | UNVERIFIED | UNVERIFIED | UNVERIFIED | UNVERIFIED | INVESTIGATE |
| Cinematic Triggers | NONE | UNVERIFIED | UNVERIFIED | UNVERIFIED | UNVERIFIED | INVESTIGATE |
| UI / EventSystem | NONE | UI_Canvas, GlyphUI | UI_Canvas, GlyphUI | UI_Canvas, GlyphUI, Ravi | MATCH | NO ACTION |
| Persistent Managers | NONE | AmbientManager 1 | AmbientLayerController (no AmbientManager prefab) | AmbientManager 1 prefab; InventoryService | CONFIGURATION DRIFT (ambient implementation differs across A/B/C) | INVESTIGATE |
| Scene Transitions | NONE | Inbound from 00_01 Bottom (see G1), 00_03 SceneCollider, 02 Bottom | Inbound from 01_01 SceneCollider, RF_00 Bottom, and 02 Bottom_PostGlyph (inactive) | Inbound from 01_02 RIght; RF_OVGate Top; Marketplace 01a/01b Right (inactive) | MATCH for active links; see Section 6 | INVESTIGATE |

**Evidence for CONFIGURATION DRIFT rows:**
- **InsideMarket_02 `SceneCollider_Right`:** an active BoxCollider with no active `ProximityTransitionZone` (component MB disabled) and an empty target. It has no effect in the scene as serialized. Whether it is intentionally dead is UNVERIFIED.
- **InsideMarket_02 `SceneCollider_Bottom_PostGlyph`:** GameObject INACTIVE. Targets `InsideMarket_01_02`. Its name suggests a state-dependent exit that is activated at runtime, but no activating code was located. Activation status is UNVERIFIED.
- **Ambient implementation:** 01_01 and 02 use `AmbientManager 1` (prefab). 01_02 uses the `AmbientLayerController` component and has no AmbientManager prefab. 02 has no `AmbientLayerController`. Purpose is UNVERIFIED.

### 5.5 RF (LeftFork) family

**SCENE FAMILY:** RF (LeftFork)
**REFERENCE SCENE:** NONE
**INTENDED DIFFERENCES:** UNVERIFIED. The two scenes are a vertical link pair (see Section 6).

| Component / System | Reference Scene | Variant A: InsideMarket_RF_LeftFork_00 | Variant B: InsideMarket_RF_LeftFork_01_OVGate | Assessment | Recommended Action |
|---|---|---|---|---|---|
| Player / Spawn | NONE | `Prefabs/Player 1.prefab`; SpawnPoint×4 | Same as A | MATCH | NO ACTION |
| Camera | NONE | UNVERIFIED | UNVERIFIED | UNVERIFIED | INVESTIGATE |
| Lighting | NONE | Fog ON; ambient mode 0; Volume profile UNRESOLVED (`27f5130a…`) | Same as A (profile UNRESOLVED) | MISSING DEPENDENCY (both) | REPAIR CANDIDATE |
| Audio | NONE | UNVERIFIED | UNVERIFIED | UNVERIFIED | INVESTIGATE |
| Environment | NONE | No environment prefabs beyond UI/GlyphUI | Same | MATCH | NO ACTION |
| Prefab Instances | NONE | 3 (UI_Canvas, GlyphUI, Player 1) | 3 | MATCH | NO ACTION |
| Script Components | NONE | NPCDialogueDriver×1; AmbientLayerController; SceneStateController | Same | MATCH | NO ACTION |
| Serialized Fields | NONE | UNVERIFIED | UNVERIFIED | UNVERIFIED | INVESTIGATE |
| Interaction Zones | NONE | Bottom ACTIVE → InsideMarket_01_02; Top ACTIVE → RF_LeftFork_01_OVGate | Bottom ACTIVE → InsideMarket_00_01; Top ACTIVE → InsideMarket_02 | MATCH (bidirectional links resolve) | NO ACTION |
| Dialogue Triggers | NONE | NPCDialogueDriver×1 | NPCDialogueDriver×1 | MATCH | NO ACTION |
| Progression Flags | NONE | UNVERIFIED | UNVERIFIED | UNVERIFIED | INVESTIGATE |
| Cinematic Triggers | NONE | UNVERIFIED | UNVERIFIED | UNVERIFIED | INVESTIGATE |
| UI / EventSystem | NONE | UI_Canvas, GlyphUI | UI_Canvas, GlyphUI | MATCH | NO ACTION |
| Persistent Managers | NONE | AmbientLayerController; SceneStateController | Same | MATCH | NO ACTION |
| Scene Transitions | NONE | Both exits ACTIVE and resolve | Both exits ACTIVE and resolve | MATCH | NO ACTION |

**Evidence for MISSING DEPENDENCY:** Volume profile GUID `27f5130a95ce256408de83cfb6b5f0c9` is unresolved in both scenes. See Section 7.

### 5.6 Desert family

**SCENE FAMILY:** Desert
**REFERENCE SCENE:** NONE
**INTENDED DIFFERENCES:** `Desert_Saori_Meeting` is a dialogue scene and is expected to differ from traversal scenes. Other differences are UNVERIFIED.

| Component / System | Reference Scene | Variant A: DesertToMarketTrek_00 | Variant B: DesertToMarketTrek_01 | Variant C: Desert_Saori_Meeting | Assessment | Recommended Action |
|---|---|---|---|---|---|---|
| Player / Spawn | NONE | `Prefabs/Player 1.prefab`; SpawnPoint×4 | `Prefabs/Player 1.prefab`; SpawnPoint×4 | `Player_Lioren.prefab`; SpawnPoint×3 | CONFIGURATION DRIFT (C uses a different player variant) | INVESTIGATE |
| Camera | NONE | UNVERIFIED | UNVERIFIED | UNVERIFIED | UNVERIFIED | INVESTIGATE |
| Lighting | NONE | Fog ON; ambient mode 0; Volume profile UNRESOLVED | Same as A (profile UNRESOLVED) | Fog ON; ambient mode 0; Volume profile UNRESOLVED | MISSING DEPENDENCY (all three) | REPAIR CANDIDATE |
| Audio | NONE | `AmbientLayerController` | `AmbientLayerController` | `AmbientManager` prefab | CONFIGURATION DRIFT (implementation differs) | INVESTIGATE |
| Environment | NONE | Built-in skybox | Built-in skybox | Two `SM_Medium_02_Sample` instances from PolishedSurfaces (third-party) | INTENTIONAL DIFFERENCE is plausible but UNVERIFIED | INVESTIGATE |
| Prefab Instances | NONE | 4 (UI_Canvas, SaoriNPC, GlyphUI, Player 1) | 4 (SaoriNPC, UI_Canvas, GlyphUI, Player 1) | 7 (UI_Canvas, NPCController, Player_Lioren, GlyphUI, AmbientManager, SM_Medium_02_Sample ×2) | UNVERIFIED | INVESTIGATE |
| Script Components | NONE | ProximityTransitionZone×3; SpawnPoint×4; SaoriNPC; AmbientLayerController | ProximityTransitionZone×2; SpawnPoint×4; SaoriNPC; AmbientLayerController | ProximityTransitionZone×1; SpawnPoint×3; NPCController | MATCH for NPC role; zone count differs by design | NO ACTION |
| Serialized Fields | NONE | UNVERIFIED | UNVERIFIED | UNVERIFIED | UNVERIFIED | INVESTIGATE |
| Interaction Zones | NONE | SceneCollider → DesertToMarketTrek_01 (ACTIVE); ToLeft → MachinesCave_00_URP (ACTIVE); ToMarket_Bottom → Desert_Saori_Meeting (ACTIVE) | SceneCollider → targetScene `InsideMarket_00` (**no such scene**; asset `InsideMarket_00_01`) ACTIVE; ToMarket_Bottom → DesertToMarketTrek_00 (ACTIVE) | SceneCollider → DesertToMarketTrek_00 (ACTIVE) | CONFIRMED DEFECT (B exit name) | REPAIR CANDIDATE |
| Dialogue Triggers | NONE | SaoriNPC present | SaoriNPC present | NPCController present | UNVERIFIED (dialogue wiring not extracted) | INVESTIGATE |
| Progression Flags | NONE | UNVERIFIED | UNVERIFIED | UNVERIFIED | UNVERIFIED | INVESTIGATE |
| Cinematic Triggers | NONE | UNVERIFIED | UNVERIFIED | UNVERIFIED | UNVERIFIED | INVESTIGATE |
| UI / EventSystem | NONE | UI_Canvas, GlyphUI | UI_Canvas, GlyphUI | UI_Canvas, GlyphUI | MATCH (UI_Canvas resolves) | NO ACTION |
| Persistent Managers | NONE | AmbientLayerController | AmbientLayerController | AmbientManager prefab | CONFIGURATION DRIFT (see Audio) | INVESTIGATE |
| Scene Transitions | NONE | Three ACTIVE exits, all resolve | One exit name broken; one resolves | One ACTIVE exit, resolves | CONFIRMED DEFECT (B); see Section 6 | REPAIR CANDIDATE |

**Evidence for rows marked CONFIRMED DEFECT:**
- **DesertToMarketTrek_01 `SceneCollider`:** ProximityTransitionZone, GameObject ACTIVE, collider ENABLED, MB ENABLED. `targetScene` = `InsideMarket_00`, which does not exist. `targetSceneAsset` = `InsideMarket_00_01.unity`. The name-based runtime path would fail to load.

### 5.7 MachinesCave family

**SCENE FAMILY:** MachinesCave
**REFERENCE SCENE:** NONE
**INTENDED DIFFERENCES:** Projector/memory progression (`MachinesCave_02`) is intentionally different from the entry and intro variants. Other differences are UNVERIFIED. The archive copy (`MachinesCave/Archive/MachinesCave_02.unity`) is referenced by asset in `MachinesCave_01` and `MachinesCave_01_01` and is not build-enabled.

| Component / System | Reference Scene | Variant A: MachinesCave_00_URP | Variant B: MachinesCave_01 | Variant C: MachinesCave_01_01 | Variant D: MachinesCave_02 | Assessment | Recommended Action |
|---|---|---|---|---|---|---|---|
| Player / Spawn | NONE | `Player_Lioren.prefab`; SpawnPoint×3 | `Player_Lioren.prefab`; SpawnPoint×3 | `Player_Lioren.prefab`; SpawnPoint×3 | `Player_Lioren.prefab`; SpawnPoint×2 | MATCH (player); spawn count differs in D | INVESTIGATE |
| Camera | NONE | UNVERIFIED | UNVERIFIED | UNVERIFIED | UNVERIFIED | UNVERIFIED | INVESTIGATE |
| Lighting | NONE | Fog ON; ambient mode 0; Volume profile UNRESOLVED | Fog OFF; ambient mode 3; `UniversalAdditionalLightData`×9 | Fog OFF; ambient mode 3; `UniversalAdditionalLightData`×9 | Fog OFF; ambient mode 3 | CONFIGURATION DRIFT (A fog/ambient vs B/C/D); MISSING DEPENDENCY (A profile) | INVESTIGATE; REPAIR CANDIDATE (A profile) |
| Audio | NONE | UNVERIFIED | UNVERIFIED | `SFX` component present | UNVERIFIED | UNVERIFIED | INVESTIGATE |
| Environment | NONE | GlyphPickup_Temp×3 | `DayNightSystem` prefab | `MachinePulseGlow2D`×3; `MachineShimmer2D`×3 | `Triglyph_Projector` prefab; ScreenHotspot×3; ScreenPanelAnimator×3 | INTENTIONAL DIFFERENCE is plausible (progression); not verified | INVESTIGATE |
| Prefab Instances | NONE | 7 | 5 | 3 | 4 | UNVERIFIED | INVESTIGATE |
| Script Components | NONE | CodexController; DoorAnimationController; DialogueUIController; TriglyphSlot×3; PanelProximity; PanelInteraction; GlyphPlacementManager; AmbientLayerController | MachinesCaveIntroController; ThirdPersonPlayerSetup | ThirdPersonPlayerSetup; SFX | ScreenSequenceController; ProjectorInteractionController; MemoryReconstructionController; MemoryReconstructionSlot×2; MemoryReconstructionCandidate×2; ScreenHotspot×3; ScreenPanelAnimator×3; ThirdPersonPlayerSetup | CONFIGURATION DRIFT (script sets differ, expected for progression) | INVESTIGATE |
| Serialized Fields | NONE | UNVERIFIED | UNVERIFIED | UNVERIFIED | ScreenSequenceController: `codexController` NULL, `screenAccessCollider` NULL, `teleportSceneName` NULL | CONFIRMED DEFECT candidate for `teleportSceneName`? Not confirmed; see Section 9 | INVESTIGATE |
| Interaction Zones | NONE | SceneCollider ACTIVE GameObject, collider DISABLED → MachinesCave_01 (inert) | Bottom_SceneCollider GameObject INACTIVE, collider DISABLED → MachinesCave_00_URP (inert); SceneCollider ACTIVE → asset `Archive/MachinesCave_02` (name `MachinesCave_02`) | SceneCollider ACTIVE → name `MachinesCave_02`, asset `Archive/MachinesCave_02` | SceneCollider ACTIVE → targetScene `MachinesCave_01_01` (**not in Build Settings**); asset `MachinesCave_01_01.unity` | CONFIRMED DEFECT (D exit); CONFIGURATION DRIFT (B/C name vs asset) | REPAIR CANDIDATE |
| Dialogue Triggers | NONE | SaoriNPC; DialogueUIController | MachinesCaveIntroController | None | UNVERIFIED | INVESTIGATE |
| Progression Flags | NONE | UNVERIFIED | UNVERIFIED | UNVERIFIED | UNVERIFIED | INVESTIGATE |
| Cinematic Triggers | NONE | UNVERIFIED | MachinesCaveIntroController (intro sequence; behavior UNVERIFIED) | UNVERIFIED | UNVERIFIED | INVESTIGATE |
| UI / EventSystem | NONE | UI_Canvas, GlyphUI | UI_Canvas | UI_Canvas | UI_Canvas | MATCH | NO ACTION |
| Persistent Managers | NONE | AmbientLayerController; no AmbientManager prefab | AmbientManager 1 prefab; `Prefabs/UI/SceneManager.prefab` | AmbientManager prefab (not "1"); no SceneManager prefab | `Prefabs/UI/SceneManager.prefab`; no AmbientManager prefab | CONFIGURATION DRIFT (ambient and SceneManager presence) | INVESTIGATE |
| Scene Transitions | NONE | Inbound from DesertToMarketTrek_00 ToLeft (ACTIVE). Outbound inert | Inbound from 02 (ACTIVE) and 00_URP inert. Outbound to 00_URP inert; to Archive/02 active | Inbound from 02 (ACTIVE; target not in build). Outbound to Archive/02 active | Inbound from InsideMarket_02 SceneCollider (ACTIVE). Outbound to 01_01 (not in build) | CONFIRMED DEFECT (D); MISSING DEPENDENCY (C not in build) | REPAIR CANDIDATE |

**Evidence for rows marked CONFIRMED DEFECT and CONFIGURATION DRIFT:**
- **MachinesCave_02 SceneCollider:** ACTIVE, collider enabled, MB enabled. `targetScene` = `MachinesCave_01_01`. `MachinesCave_01_01` is not in `EditorBuildSettings`. Name-based loading fails. Static evidence only.
- **MachinesCave_01 and MachinesCave_01_01 SceneCollider:** `targetScene` = `MachinesCave_02` (a build-enabled name), but `targetSceneAsset` = `Assets/Scenes/MachinesCave/Archive/MachinesCave_02.unity`. The name and the asset point at different copies. The runtime loads the build copy, so the Archive asset is a serialized reference that does nothing at runtime. Whether the two copies differ is UNVERIFIED.
- **MachinesCave_00_URP SceneCollider:** collider disabled. The return trigger from 01 is also inert. The 00_URP → 01 path is one-way in static evidence. The 00 ↔ 01 transition may depend on another mechanism, which is UNVERIFIED.
- **Fog and ambient:** `MachinesCave_00_URP` has fog enabled (`m_Fog: 1`, raw YAML line 17). Scenes 01, 01_01, and 02 have fog disabled. Scene 01 is also ambient mode 3. Whether 00_URP is intended to differ is UNVERIFIED.
- **ScreenSequenceController (scene 02):** `codexController`, `screenAccessCollider`, and `teleportSceneName` are NULL. `ScreenSequenceController.cs:35` documents `teleportSceneName` with the value "MachinesCave_01_Stage01", which is not a scene in the project. Whether a null teleport name is a defect depends on code paths that were not verified. Its role is also covered by the C# audit (D-36: `CompleteSequence` at `ScreenSequenceController.cs:240, 245` has no call site).

---

## 6. Scene transitions and progression risk

### 6.1 Transition graph (active zones with an enabled collider)

Each entry is `source → destination`, with the ProximityTransitionZone GameObject in parentheses. Entries marked [BROKEN] fail in static analysis.

**Standalone and Marketplace**
- TalasRoom (SceneCollider_Left) → Marketplace_LeftFork_01b-01
- Marketplace_LeftFork_01b-01 (SceneCollider_Bottom) → Marketplace_LeftFork_01b
- Marketplace_LeftFork_01b-01 (SceneCollider) → TalasRoom
- Marketplace_LeftFork_01b (SceneCollider_Bottom) → InsideMarket_00_01
- Marketplace_LeftFork_01a (SceneCollider_Bottom) → DesertToMarketTrek_01 (ACTIVE and enabled. The source scene `Marketplace_LeftFork_01a` is not in Build Settings, so this exit cannot be reached by name-based loading; see 8)

**Desert**
- Desert_Saori_Meeting (SceneCollider) → DesertToMarketTrek_00
- DesertToMarketTrek_00 (SceneCollider) → DesertToMarketTrek_01
- DesertToMarketTrek_00 (SceneCollider_ToLeft) → MachinesCave_00_URP
- DesertToMarketTrek_00 (SceneCollider_ToMarket_Bottom) → Desert_Saori_Meeting
- DesertToMarketTrek_01 (SceneCollider) → `InsideMarket_00` [BROKEN]
- DesertToMarketTrek_01 (SceneCollider_ToMarket_Bottom) → DesertToMarketTrek_00

**InsideMarket G1**
- InsideMarket_00_02 (SceneCollider_Bottom) → DesertToMarketTrek_01
- InsideMarket_00_02 (SceneCollider) → `InsideMarket_01` [BROKEN]
- InsideMarket_00_03 (SceneCollider_Bottom) → DesertToMarketTrek_01
- InsideMarket_00_03 (SceneCollider) → InsideMarket_01_01

**InsideMarket G2**
- InsideMarket_01_01 (SceneCollider_Bottom) → InsideMarket_00_01
- InsideMarket_01_01 (SceneCollider) → InsideMarket_01_02
- InsideMarket_01_02 (SceneCollider_Bottom) → InsideMarket_01_01
- InsideMarket_01_02 (SceneCollider_Top) → InsideMarket_RF_LeftFork_00
- InsideMarket_01_02 (SceneCollider_RIght) → InsideMarket_02
- InsideMarket_02 (SceneCollider_Bottom) → InsideMarket_01_01
- InsideMarket_02 (SceneCollider) → MachinesCave_01
- InsideMarket_02 (SceneCollider_Right) — ProximityTransitionZone component disabled, target empty (no effect)

**RF**
- InsideMarket_RF_LeftFork_00 (SceneCollider_Bottom) → InsideMarket_01_02
- InsideMarket_RF_LeftFork_00 (SceneCollider_Top) → InsideMarket_RF_LeftFork_01_OVGate
- InsideMarket_RF_LeftFork_01_OVGate (SceneCollider_Bottom) → InsideMarket_00_01
- InsideMarket_RF_LeftFork_01_OVGate (SceneCollider_Top) → InsideMarket_02

**MachinesCave**
- MachinesCave_01 (SceneCollider) → Archive/MachinesCave_02 asset (name `MachinesCave_02`)
- MachinesCave_01_01 (SceneCollider) → Archive/MachinesCave_02 asset (name `MachinesCave_02`)
- MachinesCave_02 (SceneCollider) → `MachinesCave_01_01` [not in Build Settings; BROKEN]

### 6.2 Inert triggers (no runtime effect as serialized)

There are 40 ProximityTransitionZone components across the 20 scenes. 29 have an enabled collider and an active GameObject. 11 are inert:

| Scene | Zone | Why inert | Target |
|---|---|---|---|
| InsideMarket_00_01 | SceneCollider_Bottom | GameObject INACTIVE | DesertToMarketTrek_01 |
| InsideMarket_00_01 | RightSceneCollider | Collider DISABLED | InsideMarket_01_01 |
| InsideMarket_00_01 | LeftSceneCollider | Collider DISABLED | Marketplace_LeftFork_01a |
| InsideMarket_02 | SceneCollider_Right | ProximityTransitionZone DISABLED, empty target | (none) |
| InsideMarket_02 | SceneCollider_Bottom_PostGlyph | GameObject INACTIVE | InsideMarket_01_02 |
| Marketplace_LeftFork_01a | RightSceneCollider | GameObject INACTIVE | InsideMarket_02 |
| Marketplace_LeftFork_01a | LeftSceneCollider | GameObject INACTIVE | InsideMarket_01_01 |
| Marketplace_LeftFork_01b | RightSceneCollider | GameObject INACTIVE | InsideMarket_02 |
| Marketplace_LeftFork_01b | LeftSceneCollider | GameObject INACTIVE | InsideMarket_01_01 |
| MachinesCave_00_URP | SceneCollider | Collider DISABLED | MachinesCave_01 |
| MachinesCave_01 | Bottom_SceneCollider | GameObject INACTIVE; collider DISABLED | MachinesCave_00_URP |

Inert triggers are preserved, not deleted. Some are likely deliberate (for example, the post-glyph exit). Others need owner input (Section 10).

### 6.3 Progression and reachability risks

- **InsideMarket_00_02 and InsideMarket_00_03 have no active inbound zone from in-scope scenes.** No active, enabled ProximityTransitionZone in the 20 scenes targets either scene. Entry mechanisms are UNVERIFIED. (`DesertToMarketTrek_01`'s SceneCollider targets `InsideMarket_00`, which does not exist, with asset `InsideMarket_00_01`. It does not point to 00_02 or 00_03.)
- **InsideMarket_00_01 has no active exit.** Its inbound path from the desert (`DesertToMarketTrek_01` SceneCollider) is broken by name (`InsideMarket_00`). It is reachable from `Marketplace_LeftFork_01b`, `InsideMarket_RF_LeftFork_01_OVGate`, and `InsideMarket_01_01`. Once there, no active ProximityTransitionZone exit was found. Exit mechanisms outside ProximityTransitionZone (for example, dialogue or glyph-driven transitions) were not extracted and are UNVERIFIED.
- **Marketplace_LeftFork_01a is not reachable in static evidence.** It is not in Build Settings. Its only inbound link (`InsideMarket_00_01` LeftSceneCollider, BoxCollider disabled) is inert (see 6.2). Its outbound Bottom zone to `DesertToMarketTrek_01` is active, but it can only fire if 01a is loaded. Its intended role is UNVERIFIED.
- **MachinesCave_00_URP → MachinesCave_01 has no active trigger.** Players can enter 00_URP from the desert, but no active collider in 00_URP leads to 01. Whether another mechanism performs the transition is UNVERIFIED.
- **MachinesCave_02 → MachinesCave_01_01 is broken in two ways.** The target is not in Build Settings, and the scene is not in the build index. Any play-through that reaches MachinesCave_02's exit will fail at that transition in static evidence.
- **Name and asset disagreement (MachinesCave_01, MachinesCave_01_01).** Runtime uses the name. The Archive asset reference has no runtime effect. The two copies of `MachinesCave_02` may differ. Whether they differ is UNVERIFIED.
- **Repeated playthrough.** Progression-flag, glyph, and dialogue state are not verified in this pass. Any claim about repeated-playthrough consistency is UNVERIFIED.

---

## 7. Prefab, asset, and missing-reference findings

### 7.1 Unresolved references

| Reference | Source GUID | Scenes affected | Classification | Evidence |
|---|---|---|---|---|
| UI_Canvas prefab (PrefabInstance fileID 326939419) | `2cea79e3f2ef1c040b327aee9b816917` | InsideMarket_00_02, InsideMarket_00_03 | MISSING DEPENDENCY | GUID absent from all `.meta` under `Assets` and `Packages`, and from `Library\PackageCache`. Current `Prefabs/UI/UI_Canvas.prefab.meta` GUID is `323b337dcda54144eb4c6d0b71de20c4`. Whether this is the intended replacement is UNVERIFIED. |
| Global Volume profile | `27f5130a95ce256408de83cfb6b5f0c9` | DesertToMarketTrek_00, DesertToMarketTrek_01, Desert_Saori_Meeting, InsideMarket_00_02, InsideMarket_00_03, InsideMarket_01_01, InsideMarket_01_02, InsideMarket_02, InsideMarket_RF_LeftFork_00, InsideMarket_RF_LeftFork_01_OVGate, MachinesCave_00_URP (11 scenes) | MISSING DEPENDENCY | Absent from all `.meta` under `Assets` and `Packages`, and from `Library\PackageCache` and `Library` metadata. The effect on rendering is UNVERIFIED. Unity may render a default volume. |
| Built-in Unity resources (`0000000000000000f000000000000000`, `...e000...`) | Built-in | Many scenes | NOT A DEFECT | Built-in IDs appear as unresolved in the parser and are normal. |

### 7.2 Prefab variant map

| Prefab | Scenes |
|---|---|
| `Player_Lioren.prefab` | TalasRoom, InsideMarket_00_01, MachinesCave_00_URP, MachinesCave_01_01, MachinesCave_01, MachinesCave_02, Desert_Saori_Meeting |
| `Prefabs/Player 1.prefab` | DesertToMarketTrek_00, DesertToMarketTrek_01, InsideMarket_00_02, InsideMarket_00_03, InsideMarket_01_01, InsideMarket_01_02, InsideMarket_02, InsideMarket_RF_LeftFork_00, InsideMarket_RF_LeftFork_01_OVGate, Marketplace_LeftFork_01a, Marketplace_LeftFork_01b, Marketplace_LeftFork_01b-01 |
| `Characters/Lioren/Player_Lioren_Clean.prefab` | Marketplace_LeftFork_01a, Marketplace_LeftFork_01b (instance inactive) |
| `AmbientManager.prefab` | Desert_Saori_Meeting, MachinesCave_01_01 |
| `AmbientManager 1.prefab` | TalasRoom, InsideMarket_00_01, InsideMarket_01_01, InsideMarket_02, Marketplace_LeftFork_01a, Marketplace_LeftFork_01b, Marketplace_LeftFork_01b-01, MachinesCave_01 |
| `Prefabs/UI/SceneManager.prefab` | MachinesCave_01, MachinesCave_02 |
| `Prefabs/Ravi.prefab` | InsideMarket_00_02, InsideMarket_00_03, InsideMarket_02, Marketplace_LeftFork_01a, Marketplace_LeftFork_01b |
| `Prefabs/UI/UI_Canvas.prefab` | Most scenes (see per-scene counts); unresolved in 00_02 and 00_03 |

Notes:
- `AmbientManager.prefab` vs `AmbientManager 1.prefab` is a naming and version pair. Both exist in the project. Which is current is UNVERIFIED.
- `Prefabs/UI/SceneManager.prefab` and its origin are UNVERIFIED. `Assets/Prefabs/UI/SceneManager.prefab` is listed as an untracked file in git status.
- `Player 1.prefab` has a space in its name. Scripts that load it by name would need to match exactly. No such load was found in this pass.

### 7.3 Serialized and script-level findings

- `ThirdPersonPlayerSetup.cs:2, 36, 54` uses `UnityEditor` without a guard (C# audit D-33). It is attached to MachinesCave_01, MachinesCave_01_01, and MachinesCave_02. Runtime impact is UNVERIFIED in a standalone build.
- `ScreenSequenceController.cs:240, 245` (`CompleteSequence`) has no call site (C# audit D-36). Scene 02 uses this component.
- Static spawn ID (`SceneSpawnManager.cs:23`, `ProximityTransitionZone.cs:187, 189`) is shared across all scenes. Its effect on spawn placement is UNVERIFIED for each transition.

### 7.4 Editor-only scene-writing scripts (do not run as part of this audit)

These scripts create or overwrite scene content when executed from the Editor menu. They must not be run during audit validation:

- `CreateURPCaveScenes.cs:38`
- `CreateEnvironmentScene.cs:154`
- `CreateMinimalScene.cs:265`
- `CreateSimplePlayableScene.cs:71`
- `CreateMarketplaceBlockA.cs:53`
- `CameraDebugSetup.cs:149`
- `CleanupSceneIssues.cs`
- `CleanupMissingScripts.cs`

---

## 8. Build Settings and reachability

| Scene | Build Settings | Inbound active path | Assessment |
|---|---|---|---|
| Marketplace_LeftFork_01a | **Not enabled** | None (only inert links) | POTENTIAL CONFIGURATION ISSUE; intent UNVERIFIED |
| MachinesCave_01_01 | **Not enabled** | From MachinesCave_02 (active, but broken by name) | POTENTIAL CONFIGURATION ISSUE; intent UNVERIFIED |
| All other 15 enabled in-scope scenes | Enabled | At least one active, enabled inbound zone from an in-scope scene (see 6.1) | No reachability issue in static evidence |
| InsideMarket_00_02 | Enabled | None found (no active, enabled ProximityTransitionZone targets it from the 20 in-scope scenes) | FUNCTIONALLY INCOMPLETE (Section 9); entry mechanism UNVERIFIED |
| InsideMarket_00_03 | Enabled | None found (same as 00_02) | FUNCTIONALLY INCOMPLETE (Section 9); entry mechanism UNVERIFIED |
| TitleScene | Enabled | Not applicable (expected entry scene; no inbound zone needed) | Entry role UNVERIFIED (build index not extracted) |

**Also noted:** `Assets/Scenes/Marketplace.unity` is build-enabled but outside the owner-specified scope. It was not reviewed.

---

## 9. Scene readiness classifications

Definitions: CONFIGURATION VERIFIED (static) = no identified defect within static evidence (not runtime-tested). FUNCTIONALLY INCOMPLETE = specific required element missing, supported by evidence. POTENTIAL CONFIGURATION ISSUE = possible problem needing further validation. INTENTIONAL DEVELOPMENT STATE = incomplete by design (none established). INSUFFICIENT EVIDENCE = cannot determine reliably.

| Scene | Classification | Basis |
|---|---|---|
| TalasRoom | CONFIGURATION VERIFIED (static) | References resolve; overlapping transition components noted |
| TitleScene | CONFIGURATION VERIFIED (static) | References resolve; start target UNVERIFIED |
| Marketplace_LeftFork_01b | CONFIGURATION VERIFIED (static) | References resolve; inactive second player copy noted |
| Marketplace_LeftFork_01b-01 | CONFIGURATION VERIFIED (static) | References resolve |
| Desert_Saori_Meeting | POTENTIAL CONFIGURATION ISSUE | Volume profile unresolved |
| DesertToMarketTrek_00 | POTENTIAL CONFIGURATION ISSUE | Volume profile unresolved |
| DesertToMarketTrek_01 | FUNCTIONALLY INCOMPLETE | Exit target `InsideMarket_00` missing; Volume profile unresolved |
| InsideMarket_00_01 | POTENTIAL CONFIGURATION ISSUE | No active exit found; desert entry broken by name |
| InsideMarket_00_02 | FUNCTIONALLY INCOMPLETE | UI_Canvas unresolved; exit target `InsideMarket_01` missing; Volume profile unresolved |
| InsideMarket_00_03 | FUNCTIONALLY INCOMPLETE | UI_Canvas unresolved; Volume profile unresolved |
| InsideMarket_01_01 | POTENTIAL CONFIGURATION ISSUE | Volume profile unresolved |
| InsideMarket_01_02 | POTENTIAL CONFIGURATION ISSUE | Volume profile unresolved |
| InsideMarket_02 | POTENTIAL CONFIGURATION ISSUE | Volume profile unresolved; dead trigger; inactive post-glyph exit |
| InsideMarket_RF_LeftFork_00 | POTENTIAL CONFIGURATION ISSUE | Volume profile unresolved |
| InsideMarket_RF_LeftFork_01_OVGate | POTENTIAL CONFIGURATION ISSUE | Volume profile unresolved |
| Marketplace_LeftFork_01a | POTENTIAL CONFIGURATION ISSUE | Not in build; no active inbound |
| MachinesCave_00_URP | POTENTIAL CONFIGURATION ISSUE | Volume profile unresolved; exit inert |
| MachinesCave_01 | POTENTIAL CONFIGURATION ISSUE | Name/asset mismatch for exit to MachinesCave_02 |
| MachinesCave_01_01 | POTENTIAL CONFIGURATION ISSUE | Not in build; sole inbound target is broken |
| MachinesCave_02 | FUNCTIONALLY INCOMPLETE | Exit target `MachinesCave_01_01` not in build |

**Totals:** CONFIGURATION VERIFIED (static): 4. FUNCTIONALLY INCOMPLETE: 4. POTENTIAL CONFIGURATION ISSUE: 12. INTENTIONAL DEVELOPMENT STATE: 0 established. INSUFFICIENT EVIDENCE: 0 (TitleScene start target is recorded as UNVERIFIED, not as a separate classification).

---

## 10. Confirmed defects, potential inconsistencies, and unverified hypotheses

### 10.1 Confirmed defects (static evidence; require Editor validation)

| ID | Scene | Object | Field | Problem | Evidence |
|---|---|---|---|---|---|
| SC-01 | InsideMarket_00_02 | SceneCollider (ProximityTransitionZone) | targetScene | Name `InsideMarket_01` does not exist. Asset points to `InsideMarket_01_01`. | Section 5.3 |
| SC-02 | DesertToMarketTrek_01 | SceneCollider (ProximityTransitionZone) | targetScene | Name `InsideMarket_00` does not exist. Asset points to `InsideMarket_00_01`. | Section 5.6 |
| SC-03 | MachinesCave_02 | SceneCollider (ProximityTransitionZone) | targetScene | Name `MachinesCave_01_01` is not in Build Settings. | Section 5.7 |
| SC-04 | InsideMarket_00_02 and InsideMarket_00_03 | UI_Canvas PrefabInstance | source prefab | GUID `2cea79e3…` is absent from the project. | Section 7.1 |

### 10.2 Missing dependencies (static)

| ID | Scenes | Reference | Notes |
|---|---|---|---|
| MD-01 | 11 scenes (see 7.1) | Global Volume profile `27f5130a…` | Absent from the project. Effect on rendering UNVERIFIED. |

### 10.3 Potential configuration drift (requires owner decision)

| ID | Scenes | Finding |
|---|---|---|
| CD-01 | MachinesCave_01, MachinesCave_01_01 | Name/asset mismatch: the exit targets `MachinesCave_02` by name and the Archive asset by reference. |
| CD-02 | Marketplace 01a, 01b | Inactive second player copy `Player_Lioren_Clean` alongside `Player 1` (not a duplicate active player). |
| CD-03 | Marketplace 01a, 01b, 01b-01 | Different NPCDialogueDriver counts, spawn counts, and environment prefabs. |
| CD-04 | InsideMarket G1 | Player prefab differs (00_01 uses `Player_Lioren`; 00_02 and 00_03 use `Player 1`). 00_01 also has a richer environment setup. |
| CD-05 | InsideMarket G2 | Ambient implementation differs across scenes (AmbientManager 1, AmbientLayerController, none). |
| CD-06 | InsideMarket_02 | Dead trigger SceneCollider_Right; inactive post-glyph exit. |
| CD-07 | Desert family | Desert_Saori_Meeting uses `Player_Lioren` and AmbientManager; other desert scenes use `Player 1` and AmbientLayerController. |
| CD-08 | MachinesCave family | Fog and ambient mode differ (00_URP fog on; 01, 01_01, 02 fog off; 01 and 01_01 ambient 3, 00_URP ambient 0). |
| CD-09 | MachinesCave family | `SceneManager.prefab` present only in 01 and 02. `AmbientManager` vs `AmbientManager 1` split between 01 and 01_01. |
| CD-10 | TalasRoom | DayNightSystem skybox override is a built-in ID; InsideMarket_00_01 uses `Skybox_RealisticClouds.mat`. Intent UNVERIFIED. |

### 10.4 Unverified hypotheses (require Editor or code validation)

- H-01: `InsideMarket_00_01` has an exit mechanism outside ProximityTransitionZone (dialogue, glyph, or other). Not found in static evidence.
- H-02: `MachinesCave_00_URP → MachinesCave_01` is triggered by a mechanism other than its inert collider.
- H-03: `Marketplace_LeftFork_01a` is intentionally unbuilt and unreachable.
- H-04: `MachinesCave_01_01` is an experimental variant superseded by `MachinesCave_01`.
- H-05: The Archive copy of `MachinesCave_02` differs from the build copy.
- H-06: `ScreenSequenceController` null fields (`codexController`, `screenAccessCollider`, `teleportSceneName`) are intentional, or are filled at runtime.
- H-07: The UI_Canvas GUID `2cea79e3…` belonged to a deleted or moved prefab. The current `UI_Canvas.prefab` (`323b337d…`) is the intended replacement.
- H-08: The Volume profile `27f5130a…` belonged to a deleted or moved asset, and the missing profile has no runtime effect beyond default rendering.
- H-09: Spawn-point selection through the static spawn ID (`SceneSpawnManager.cs:23`) can place the player incorrectly when transitions cross scenes.
- H-10: `TitleScene` start target loads a scene that exists in Build Settings.

---

## 11. Prioritized minimal-change recommendations

All changes require explicit owner approval. Nothing in this section was implemented.

**Priority 1: correct broken transitions (confirmed static defects, low scope)**
1. SC-01: correct `targetScene` in `InsideMarket_00_02` SceneCollider to the intended destination name (candidates: `InsideMarket_01_01`). Owner decision required.
2. SC-02: correct `targetScene` in `DesertToMarketTrek_01` SceneCollider to the intended destination name (candidate: `InsideMarket_00_01`). Owner decision required.
3. SC-03: decide whether `MachinesCave_01_01` should be in Build Settings or whether the `MachinesCave_02` exit should target `MachinesCave_01`. Owner decision required.

Dependencies affected: ProximityTransitionZone runtime load, SceneTransitionManager, Build Settings order, MainMenu progression.

**Priority 2: restore missing prefab and asset references**
4. SC-04: confirm the intended UI_Canvas prefab for `InsideMarket_00_02` and `InsideMarket_00_03`. Candidate: `Prefabs/UI/UI_Canvas.prefab` (GUID `323b337d…`). Verify in the Editor before reassigning. Do not copy it from another scene without confirming the intent.
5. MD-01: locate the Volume profile `27f5130a…` or confirm the intended profile for 11 scenes. Check version history before choosing a replacement.

**Priority 3: resolve reachability and drift questions**
6. Decide whether `Marketplace_LeftFork_01a` should be built and reachable.
7. Confirm the MachinesCave_00_URP ↔ 01 transition mechanism (H-02). Confirm whether the inert collider is intentional.
8. Confirm the `InsideMarket_00_01` exit path (H-01).
9. Confirm the Archive vs build copy of `MachinesCave_02` (CD-01, H-05). Standardize only after comparison.

**Priority 4: standardization candidates (no action without owner intent)**
10. Player prefab variant (`Player_Lioren` vs `Player 1`) per family (CD-04, CD-07).
11. Ambient implementation (`AmbientManager` vs `AmbientManager 1` vs `AmbientLayerController`) per family (CD-05, CD-09).
12. Fog and ambient settings in MachinesCave (CD-08).

**Preserve:** inert triggers (Section 6.2), intentional progression differences (MachinesCave_02 projector/memory content; InsideMarket_02 glyph content; the post-glyph exit), and the disabled Lioren_Clean copies until their purpose is confirmed.

---

## 12. Proposed regression and acceptance tests

These require Unity Editor or Play Mode validation. None were run in this audit.

1. **Transition load test.** For each active ProximityTransitionZone (29 total), load the destination in the Editor and confirm the scene loads by name. Repeat after each correction in Section 11.
2. **Build Settings coverage.** Confirm every `targetScene` name referenced by an active zone exists in Build Settings or is loaded additively.
3. **Spawn test.** For each active transition, confirm the player appears at the expected SpawnPoint (static spawn ID per `SceneSpawnManager.cs:23`).
4. **Volume profile load.** For each scene in MD-01, confirm the Global Volume renders the intended profile.
5. **UI_Canvas test.** For InsideMarket_00_02 and 00_03, confirm UI_Canvas loads and GlyphUI and dialogue elements display.
6. **MachinesCave_02 exit test.** After SC-03 is resolved, confirm the exit to the chosen destination works and restores player control.
7. **Player prefab test.** In Marketplace 01a and 01b, confirm only one player instance is active at runtime.
8. **Inert trigger test.** Confirm inert triggers stay inert after load (no unintended transitions).
9. **Build order test.** Confirm `MainMenu.cs:9` progression (`buildIndex + 1`) reaches the intended scenes after any Build Settings change.
10. **Repeated playthrough.** Play from TitleScene through a full route and back. Confirm no transition breaks and no duplicate persistent managers appear.

---

## 13. Cross-references to the C# codebase audit

Reference: `VELINOR_FULL_CODEBASE_AUDIT_v2.md`. The C# report was not re-verified in this pass. The following items were matched to scene evidence:

| C# audit item | Scene evidence |
|---|---|
| D-33: `ThirdPersonPlayerSetup.cs:2, 36, 54` unguarded `UnityEditor` | Attached in MachinesCave_01, MachinesCave_01_01, MachinesCave_02 (Section 7.3) |
| D-36: `ScreenSequenceController.cs:240, 245` (`CompleteSequence`) has no call site | Attached in MachinesCave_02 (Section 5.7) |
| Static spawn ID (`SceneSpawnManager.cs:23`, `ProximityTransitionZone.cs:187, 189`) | Applies to all transitions (Section 7.3, H-09) |
| Transition-system overlap (`SceneTransitionManager.cs`, `SceneTransitionController.cs`, `ProximityTransitionZone.cs`) | TalasRoom has `SceneTransitionController`, `SceneTransitionManager`, and `ProximityTransitionZone` together. TitleScene has `SceneTransitionManager`. Other scenes use only ProximityTransitionZone and SceneStateController. |
| `ProximityTransitionZone` runtime path | Confirmed in Section 6 (name-based load) |
| `MainMenu.cs:9` (buildIndex + 1 progression) | Build order dependency (Section 1, Section 11) |
| `GlyphChamber.cs:63-77` (additive chamber loading) | Not in scope; no chamber scene reviewed |

---

## 14. Summary of counts

- Total scenes discovered (in owner scope): **20**
- Scenes fully parsed (static): **20**
- Scenes requiring further verification: **20** (all require Editor or runtime validation; 12 are POTENTIAL CONFIGURATION ISSUE and 4 are FUNCTIONALLY INCOMPLETE on static evidence)
- Confirmed configuration defects (static): **4** (SC-01 to SC-04)
- Missing dependencies (static): **1 GUID group affecting 2 scenes** (SC-04) plus **1 Volume profile affecting 11 scenes** (MD-01)
- Potential configuration inconsistencies: **10** (CD-01 to CD-10)
- Potentially incomplete production scenes: **4** functionally incomplete (DesertToMarketTrek_01, InsideMarket_00_02, InsideMarket_00_03, MachinesCave_02) and **2** potentially unreachable or unbuilt (Marketplace_LeftFork_01a, MachinesCave_01_01)
- Inert trigger components: **11** of 40

---

*End of report.*
