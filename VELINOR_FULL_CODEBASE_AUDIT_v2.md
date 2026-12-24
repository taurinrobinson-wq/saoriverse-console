# VELINOR Full Codebase Audit v2

Contractor-facing technical reference. Owner review required before sharing. Contains no commercial analysis.

## 0. Scope, Method, Confidence, and Status

**Scope.** All 274 project-owned C# scripts under `Velinor-Unity\Assets\Scripts` (44,498 physical lines in the inventory). Third-party code (StarterAssets, UMA) is out of scope except where project scripts reference it. Scene, prefab, and ProjectSettings files were read only where a script finding depends on them.

**Method.**
- Inventory and per-file counts: `inv_compact.txt` (274 rows).
- Per-script evidence: `evidence_batch_01.md` to `evidence_batch_12.md`, read with search and line ranges. Each verified defect cites its batch.
- Historical classification: `hist_guids.txt` (authoritative).
- Caller and serialized-reference data: `script_callers.csv` and `script_serialized_refs.csv`. These are name-based heuristics. A count of zero is not proof of non-use (reflection, `SendMessage` strings, and name-only matches are missed).
- Spot checks: a sample of cited findings was re-checked against the batch files before being labeled VERIFIED.

**Status of this report.**
- No Unity files were modified, moved, renamed, or deleted. This report is the only file created.
- No Unity build, Editor test, or play-mode run was performed. Runtime behaviour claims are therefore UNVERIFIED unless the label says otherwise.
- The `FULLY_REVIEWED` status in `AUDIT_MANIFEST_UNIFIED_274.csv` is superseded by the verification recorded in the evidence batch files.

**Confidence legend.**

| Label | Meaning |
|---|---|
| VERIFIED | Directly read in the cited source lines (recorded in an evidence batch). |
| HEURISTIC | Derived from name or index search (caller counts, reference counts, pattern counts). |
| SUSPECTED | Plausible from source reading; not confirmed by a trace, a build, or a run. |
| UNVERIFIED | Could not be confirmed from evidence or source. The needed check is stated. |
| PRIOR-SESSION CLAIM | Taken from an earlier root document or the prior backup. Not reproduced in this session. Runtime claims are also UNVERIFIED. |
| DEFERRED | Intentionally not addressed, by owner directive or by design. |

## 1. Executive Technical Findings

1. **Input system mismatch (VERIFIED, runtime effect UNVERIFIED).** `ProjectSettings.asset` line 792 sets `activeInputHandler: 1` (New Input System only). Several runtime scripts call legacy `Input.Get*` without a guard, for example `PlayerCharacterSetup.cs:115-116` (batch_08), `PlayerMovement.cs:47-48` (batch_08), `UI\CodexDevice.cs:44, 52, 56, 60` (batch_09), and `UI\StoryScreenInteraction.cs:56` (batch_11). Under this setting these calls are expected to throw. Raw count: 86 `Input.Get*` matches in 28 files (HEURISTIC).
2. **Dialogue system gaps (VERIFIED).** Remnant effects are computed but never applied (`Core\DialogueManager.cs:580-594`, batch_01). The `x=y` flag path does not call `GameFlags.Set` (`673-685`, batch_01). `update_dialogue_names` does not replace placeholders (`712-719`, batch_01).
3. **Per-frame exception (VERIFIED).** `MachineShimmer.cs:36` returns early and leaves `materialInstances` null, while `Update` (`79-81`) iterates it every frame (batch_07).
4. **Incomplete save restore (VERIFIED).** `Persistence\SaveCoordinator.cs:129-132` is a codex restore placeholder (batch_08). Save-file persistence is DEFERRED per owner directive. `Persistence\SettingsManager.cs:137-140` has a commented-out `SetSfxVolume` body, so SFX volume changes have no effect (batch_08).
5. **Gravity applied twice (VERIFIED).** `PlayerCharacterSetup.cs:122` and `:125` both scale by `Time.deltaTime` (batch_08).
6. **Editor-assembly code in runtime paths (VERIFIED).** `ThirdPersonPlayerSetup.cs:2, 36, 54` uses `UnityEditor` and `AssetDatabase` without guards in a runtime folder (batch_09). Editor-only MonoBehaviours are attached to scenes (`MachinescaveUISetup.cs:119, 126`, batch_05), which shows as Missing script in player builds.
7. **Editor tooling overlap and destructive operations (VERIFIED for listed sites).** Many generators overlap, several overwrite scenes or delete assets without confirmation (Section 7).
8. **Historical Editor archival (no archival approved).** Of 86 historical entries, 24 are SAFE ARCHIVAL CANDIDATE, 43 NEEDS INVESTIGATION, and 19 RETAIN. Archival requires owner approval and the regression tests in Section 11.

Totals from the inventory: 54 verified defects, 215 risk entries, 48 redundancies, 70 suspected, 55 unverified, and 15 deferred items (per-file counts; see Section 2).

## 2. Complete Project-Owned Script Inventory

**Reconciliation.**
- Manifest `AUDIT_MANIFEST_UNIFIED_274.csv`: 274 entries.
- Files on disk under `Velinor-Unity\Assets\Scripts`: 274.
- Inventory rows in `inv_compact.txt`: 274.
- Physical line total from the inventory: **44,498**.
- Manifest `LINE_COUNT` sum: 44,766. This is about +1 line on 268 files, which is an unexplained discrepancy to note. The line-count source was not reconciled further.

**Totals (inventory).** Verified defects 54 · Risk 215 · Redundancy 48 · Suspected 70 · Unverified 55 · Deferred 15.

**Per-folder counts (files / lines).** Root 50 / 6,593 · Core 60 / 10,319 · UI 36 / 8,761 · Editor 51 / 8,274 · Interactions 17 / 2,505 · Utils 13 / 2,074 · Persistence 12 / 1,056 · Inventory 8 / 1,138 · Testing 6 / 802 · Management 5 / 550 · Examples 2 / 928 · Economy 2 / 339 · Debug 2 / 100 · Scenes 4 / 403 · StarterAssets 3 / 230 · Animation 1 / 284 · Data 1 / 62 · Dialogue 1 / 80. Total 274 / 44,498.

**Column meanings.** Counts are from `inv_compact.txt`. "—" in the Historical class column means the script is not a historical archival candidate.

| # | Path | Lines | Verified defects | Risk | Redundancy | Suspected | Unverified | Deferred | Historical class |
|---|---|---|---|---|---|---|---|---|---|
| 1 | AmbientLayerController.cs | 93 | 0 | 0 | 0 | 0 | 0 | 0 | — |
| 2 | Animation\AnimationSequencer.cs | 284 | 1 | 0 | 0 | 0 | 0 | 0 | — |
| 3 | AnimationForceStart.cs | 14 | 0 | 0 | 0 | 0 | 0 | 0 | NEEDS INVESTIGATION |
| 4 | CableGlow.cs | 78 | 0 | 0 | 0 | 0 | 0 | 0 | — |
| 5 | CameraShake.cs | 80 | 0 | 0 | 0 | 0 | 0 | 0 | — |
| 6 | CaveMachineEffectsOverlay.cs | 122 | 0 | 0 | 0 | 0 | 0 | 0 | RETAIN |
| 7 | CharacterGroundMovement.cs | 119 | 0 | 1 | 0 | 0 | 0 | 0 | — |
| 8 | Core\AudioManager.cs | 944 | 0 | 0 | 0 | 0 | 0 | 0 | — |
| 9 | Core\BeatData.cs | 132 | 0 | 0 | 0 | 0 | 0 | 0 | — |
| 10 | Core\Codex\MemoryCombineSystem.cs | 346 | 0 | 2 | 0 | 0 | 0 | 0 | — |
| 11 | Core\CodexManager.cs | 63 | 0 | 0 | 0 | 0 | 0 | 0 | — |
| 12 | Core\CodexManagerInitializer.cs | 13 | 0 | 0 | 0 | 0 | 0 | 0 | — |
| 13 | Core\CodexSystem.cs | 130 | 0 | 0 | 0 | 0 | 0 | 0 | — |
| 14 | Core\Data\MemoryFragment.cs | 55 | 0 | 0 | 0 | 0 | 0 | 0 | — |
| 15 | Core\Data\ValidMemoryCombinations.cs | 64 | 0 | 1 | 0 | 0 | 0 | 0 | — |
| 16 | Core\DialogueManager.cs | 1036 | 3 | 2 | 0 | 0 | 0 | 0 | — |
| 17 | Core\DialogueMode.cs | 10 | 0 | 0 | 0 | 0 | 0 | 0 | — |
| 18 | Core\DialogueTypes.cs | 15 | 0 | 0 | 0 | 0 | 0 | 0 | — |
| 19 | Core\DiaryEntriesMapping.cs | 128 | 0 | 0 | 0 | 0 | 0 | 0 | — |
| 20 | Core\DiaryManager.cs | 104 | 0 | 0 | 0 | 0 | 0 | 0 | — |
| 21 | Core\GameFlags.cs | 60 | 0 | 0 | 0 | 0 | 0 | 0 | — |
| 22 | Core\Glyph3DGenerator.cs | 76 | 0 | 0 | 0 | 0 | 0 | 0 | — |
| 23 | Core\GlyphChamber.cs | 200 | 0 | 2 | 0 | 0 | 0 | 0 | — |
| 24 | Core\GlyphData.cs | 31 | 0 | 0 | 0 | 0 | 0 | 0 | — |
| 25 | Core\GlyphObject.cs | 79 | 0 | 0 | 0 | 0 | 0 | 0 | — |
| 26 | Core\GlyphObject2D.cs | 99 | 0 | 1 | 0 | 0 | 0 | 0 | — |
| 27 | Core\GlyphObject3D.cs | 87 | 0 | 0 | 0 | 0 | 0 | 0 | — |
| 28 | Core\GlyphPickup.cs | 150 | 1 | 1 | 0 | 0 | 0 | 0 | — |
| 29 | Core\GlyphsDatabase.cs | 93 | 0 | 1 | 0 | 0 | 0 | 0 | — |
| 30 | Core\GlyphSlot.cs | 194 | 0 | 2 | 0 | 0 | 0 | 0 | — |
| 31 | Core\GlyphTestingController.cs | 121 | 0 | 0 | 0 | 0 | 0 | 0 | NEEDS INVESTIGATION |
| 32 | Core\GlyphUI.cs | 145 | 0 | 1 | 0 | 0 | 0 | 0 | — |
| 33 | Core\GlyphVisualEffect.cs | 190 | 1 | 1 | 0 | 0 | 0 | 0 | — |
| 34 | Core\IInteractable.cs | 23 | 0 | 1 | 0 | 0 | 0 | 0 | — |
| 35 | Core\IInteractableHoverable.cs | 25 | 0 | 0 | 0 | 0 | 0 | 0 | — |
| 36 | Core\InputManager.cs | 36 | 0 | 1 | 0 | 0 | 0 | 0 | — |
| 37 | Core\Interactable.cs | 44 | 0 | 0 | 0 | 0 | 0 | 0 | — |
| 38 | Core\InteractionPromptUI.cs | 100 | 0 | 2 | 0 | 0 | 0 | 0 | — |
| 39 | Core\MarketSceneAudioSetup.cs | 119 | 0 | 2 | 0 | 0 | 0 | 0 | — |
| 40 | Core\MarketSceneSetup.cs | 265 | 0 | 2 | 0 | 0 | 0 | 0 | — |
| 41 | Core\MemorySlot.cs | 368 | 1 | 0 | 0 | 0 | 0 | 0 | — |
| 42 | Core\MindLogAsset.cs | 52 | 0 | 0 | 0 | 0 | 0 | 0 | — |
| 43 | Core\MindLogEntry.cs | 70 | 0 | 0 | 0 | 0 | 0 | 0 | — |
| 44 | Core\NPCController.cs | 270 | 0 | 3 | 0 | 0 | 0 | 0 | — |
| 45 | Core\NPCDialogueDriver.cs | 546 | 0 | 2 | 0 | 0 | 0 | 0 | — |
| 46 | Core\NPCDialogueTrigger.cs | 50 | 0 | 0 | 0 | 0 | 0 | 0 | — |
| 47 | Core\NPCInteraction.cs | 66 | 0 | 2 | 0 | 0 | 0 | 0 | — |
| 48 | Core\NPCObject.cs | 72 | 1 | 0 | 0 | 0 | 0 | 0 | — |
| 49 | Core\NPCRoaming.cs | 190 | 0 | 0 | 0 | 0 | 0 | 0 | — |
| 50 | Core\Pedestal.cs | 302 | 1 | 3 | 0 | 0 | 0 | 0 | — |
| 51 | Core\PlayerActionHandler.cs | 133 | 0 | 0 | 0 | 0 | 0 | 0 | — |
| 52 | Core\PlayerController.cs | 185 | 0 | 0 | 0 | 0 | 0 | 0 | — |
| 53 | Core\SaoriIntro.cs | 143 | 0 | 1 | 0 | 0 | 0 | 0 | — |
| 54 | Core\SaoriNPC.cs | 194 | 0 | 1 | 0 | 0 | 0 | 0 | — |
| 55 | Core\SceneAudioController.cs | 131 | 0 | 0 | 0 | 0 | 0 | 0 | — |
| 56 | Core\SceneDiaryEntry.cs | 179 | 0 | 1 | 0 | 0 | 0 | 0 | — |
| 57 | Core\SceneLayerManager.cs | 191 | 1 | 0 | 0 | 0 | 0 | 0 | RETAIN |
| 58 | Core\SFX.cs | 23 | 0 | 0 | 0 | 0 | 0 | 0 | — |
| 59 | Core\ShadowDecal.cs | 223 | 0 | 0 | 0 | 0 | 0 | 0 | — |
| 60 | Core\SimpleCharacterMovement.cs | 421 | 0 | 0 | 0 | 0 | 0 | 0 | — |
| 61 | Core\SimpleNPC.cs | 33 | 0 | 0 | 0 | 0 | 0 | 0 | — |
| 62 | Core\SimplePlayerController.cs | 80 | 0 | 0 | 0 | 0 | 0 | 0 | — |
| 63 | Core\SimplePlayerMovement.cs | 180 | 0 | 1 | 0 | 0 | 0 | 0 | — |
| 64 | Core\StatManager.cs | 351 | 0 | 1 | 0 | 0 | 0 | 0 | — |
| 65 | Core\TriglyphSlot.cs | 102 | 0 | 0 | 0 | 0 | 0 | 0 | — |
| 66 | Core\VelinorPlayerController.cs | 382 | 0 | 0 | 0 | 0 | 0 | 0 | — |
| 67 | Core\VelinorStarterAssetsInputs.cs | 205 | 0 | 0 | 0 | 0 | 0 | 0 | — |
| 68 | Data\DataLoadTest.cs | 62 | 0 | 0 | 0 | 0 | 0 | 0 | NEEDS INVESTIGATION |
| 69 | DayNightController.cs | 130 | 0 | 1 | 0 | 0 | 0 | 0 | — |
| 70 | Debug\DialogueDebugger.cs | 53 | 0 | 1 | 0 | 0 | 0 | 0 | RETAIN |
| 71 | Debug\PositionChangeDetector.cs | 47 | 0 | 1 | 0 | 0 | 0 | 0 | NEEDS INVESTIGATION |
| 72 | Dialogue\DialogueMindLogHandler.cs | 80 | 0 | 0 | 0 | 0 | 0 | 0 | — |
| 73 | DoorController.cs | 58 | 0 | 0 | 0 | 0 | 0 | 0 | — |
| 74 | Economy\CurrencySystem.cs | 188 | 0 | 0 | 0 | 0 | 0 | 0 | — |
| 75 | Economy\NPCTradeProfile.cs | 151 | 1 | 0 | 0 | 0 | 0 | 0 | — |
| 76 | Editor\AddPlayerController.cs | 63 | 0 | 0 | 0 | 0 | 0 | 0 | NEEDS INVESTIGATION |
| 77 | Editor\AddSimpleMovement.cs | 48 | 0 | 0 | 0 | 0 | 0 | 0 | SAFE ARCHIVAL CANDIDATE |
| 78 | Editor\AssetPackManager.cs | 663 | 0 | 1 | 0 | 0 | 0 | 0 | RETAIN |
| 79 | Editor\CameraDebugSetup.cs | 158 | 0 | 0 | 0 | 0 | 0 | 0 | SAFE ARCHIVAL CANDIDATE |
| 80 | Editor\CharacterBoneControllerEditor.cs | 156 | 0 | 0 | 0 | 0 | 0 | 0 | RETAIN |
| 81 | Editor\CleanupMissingScripts.cs | 58 | 1 | 0 | 0 | 0 | 0 | 0 | SAFE ARCHIVAL CANDIDATE |
| 82 | Editor\CleanupPlayerScripts.cs | 71 | 1 | 0 | 0 | 0 | 0 | 0 | SAFE ARCHIVAL CANDIDATE |
| 83 | Editor\CleanupSceneIssues.cs | 127 | 0 | 0 | 0 | 0 | 0 | 0 | SAFE ARCHIVAL CANDIDATE |
| 84 | Editor\ConsoleLogFilter.cs | 54 | 0 | 1 | 0 | 0 | 0 | 0 | NEEDS INVESTIGATION |
| 85 | Editor\CreateEnvironmentScene.cs | 166 | 0 | 1 | 0 | 0 | 0 | 0 | SAFE ARCHIVAL CANDIDATE |
| 86 | Editor\CreateMarketplaceBlockA.cs | 461 | 0 | 1 | 0 | 0 | 0 | 0 | SAFE ARCHIVAL CANDIDATE |
| 87 | Editor\CreateMinimalScene.cs | 271 | 0 | 1 | 0 | 0 | 0 | 0 | SAFE ARCHIVAL CANDIDATE |
| 88 | Editor\CreatePlayerFromScratch.cs | 136 | 0 | 0 | 0 | 0 | 0 | 0 | SAFE ARCHIVAL CANDIDATE |
| 89 | Editor\CreateSimplePlayableScene.cs | 78 | 0 | 1 | 0 | 0 | 0 | 0 | SAFE ARCHIVAL CANDIDATE |
| 90 | Editor\CreateURPCaveScenes.cs | 128 | 0 | 0 | 0 | 0 | 0 | 0 | SAFE ARCHIVAL CANDIDATE |
| 91 | Editor\DiagnosePlayerMismatch.cs | 73 | 0 | 0 | 0 | 0 | 0 | 0 | SAFE ARCHIVAL CANDIDATE |
| 92 | Editor\DiagnosticCanvas.cs | 54 | 0 | 0 | 0 | 0 | 0 | 0 | NEEDS INVESTIGATION |
| 93 | Editor\DiagnosticCanvas_v2.cs | 78 | 0 | 0 | 0 | 0 | 0 | 0 | RETAIN |

| 94 | Editor\DisableIsometricCameraRotation.cs | 34 | 0 | 0 | 0 | 0 | 0 | 0 | SAFE ARCHIVAL CANDIDATE |
| 95 | Editor\FixBuildingPrefabIsometric.cs | 87 | 0 | 0 | 0 | 0 | 0 | 0 | SAFE ARCHIVAL CANDIDATE |
| 96 | Editor\FixBuildingPrefabPlayer.cs | 184 | 0 | 0 | 0 | 0 | 0 | 0 | SAFE ARCHIVAL CANDIDATE |
| 97 | Editor\FixBuildingPrefabScene.cs | 240 | 2 | 1 | 0 | 0 | 0 | 0 | SAFE ARCHIVAL CANDIDATE |
| 98 | Editor\FixMachinesCavePlayer.cs | 131 | 1 | 1 | 0 | 0 | 0 | 0 | SAFE ARCHIVAL CANDIDATE |
| 99 | Editor\FixMachinesCaveScene.cs | 227 | 2 | 1 | 0 | 0 | 0 | 0 | SAFE ARCHIVAL CANDIDATE |
| 100 | Editor\FixPlayerCapsuleAlignment.cs | 94 | 0 | 0 | 0 | 0 | 0 | 0 | SAFE ARCHIVAL CANDIDATE |
| 101 | Editor\FixPrefabsForInteraction.cs | 127 | 0 | 0 | 0 | 0 | 0 | 0 | SAFE ARCHIVAL CANDIDATE |
| 102 | Editor\Glyph3DSetup.cs | 28 | 0 | 0 | 0 | 0 | 0 | 0 | RETAIN |
| 103 | Editor\GlyphTextureImporter.cs | 57 | 0 | 0 | 0 | 0 | 1 | 0 | NEEDS INVESTIGATION |
| 104 | Editor\LayerSetup.cs | 91 | 0 | 0 | 1 | 0 | 0 | 0 | RETAIN |
| 105 | Editor\MachinesCaveUIWireup.cs | 19 | 0 | 0 | 1 | 0 | 0 | 0 | SAFE ARCHIVAL CANDIDATE |
| 106 | Editor\NPCDialogueDriverEditor.cs | 48 | 1 | 0 | 0 | 0 | 0 | 0 | RETAIN |
| 107 | Editor\SceneCleanup.cs | 42 | 0 | 1 | 0 | 0 | 1 | 0 | NEEDS INVESTIGATION |
| 108 | Editor\VelinorResourcesImporter.cs | 40 | 0 | 0 | 0 | 0 | 1 | 0 | NEEDS INVESTIGATION |
| 109 | Editor\ScriptDiagnostics.cs | 72 | 0 | 1 | 0 | 1 | 0 | 0 | NEEDS INVESTIGATION |
| 110 | Editor\SetupInteractionUI.cs | 75 | 0 | 1 | 0 | 0 | 0 | 0 | NEEDS INVESTIGATION |
| 111 | Editor\SceneTestSetup.cs | 102 | 0 | 1 | 0 | 0 | 0 | 0 | NEEDS INVESTIGATION |
| 112 | Editor\SetupMachinesCave00Ambient.cs | 96 | 0 | 0 | 0 | 0 | 0 | 0 | NEEDS INVESTIGATION |
| 113 | Editor\MachinescaveUISetup.cs | 150 | 0 | 2 | 0 | 1 | 0 | 0 | NEEDS INVESTIGATION |
| 114 | Editor\QuickSceneSetup.cs | 87 | 0 | 2 | 1 | 0 | 0 | 0 | NEEDS INVESTIGATION |
| 115 | Editor\SetupPlayerTestScene.cs | 99 | 2 | 0 | 0 | 0 | 0 | 0 | NEEDS INVESTIGATION |
| 116 | Editor\SetupVelinorGameplay.cs | 151 | 0 | 2 | 1 | 0 | 0 | 0 | NEEDS INVESTIGATION |
| 117 | Editor\Glyph3DPrefabCreator.cs | 222 | 0 | 3 | 0 | 0 | 1 | 0 | RETAIN |
| 118 | Editor\VelinorGameplaySetup.cs | 221 | 0 | 2 | 0 | 0 | 0 | 0 | NEEDS INVESTIGATION |
| 119 | Editor\VelinorGameplaySceneSetup.cs | 304 | 1 | 2 | 0 | 0 | 0 | 0 | NEEDS INVESTIGATION |
| 120 | Editor\PopulateMarketScene.cs | 369 | 1 | 2 | 0 | 1 | 0 | 0 | NEEDS INVESTIGATION |
| 121 | Editor\SetupMalrikElenyaTestScene.cs | 435 | 0 | 3 | 0 | 1 | 0 | 0 | NEEDS INVESTIGATION |
| 122 | Editor\SetupVelinorTestScene.cs | 395 | 0 | 1 | 2 | 1 | 1 | 0 | NEEDS INVESTIGATION |
| 123 | Editor\SimplifiedMarketScene.cs | 665 | 1 | 3 | 0 | 1 | 0 | 0 | NEEDS INVESTIGATION |
| 124 | Editor\VelinorSceneSetup.cs | 228 | 1 | 2 | 0 | 2 | 1 | 0 | NEEDS INVESTIGATION |
| 125 | Editor\VelinorScreenSetupMenu.cs | 260 | 0 | 2 | 0 | 0 | 0 | 0 | NEEDS INVESTIGATION |
| 126 | Editor\VerifyUISetup.cs | 51 | 0 | 0 | 0 | 0 | 1 | 0 | NEEDS INVESTIGATION |
| 127 | Examples\CharacterControlDemo.cs | 310 | 1 | 0 | 1 | 2 | 1 | 0 | NEEDS INVESTIGATION |
| 128 | Examples\LiorenCharacterAnimator.cs | 618 | 1 | 2 | 0 | 0 | 1 | 0 | — |
| 129 | FootstepManager.cs | 365 | 0 | 1 | 0 | 0 | 1 | 0 | — |
| 130 | GlowPulseController.cs | 59 | 0 | 1 | 0 | 0 | 1 | 0 | — |
| 131 | GlyphCombinationUI.cs | 76 | 0 | 1 | 1 | 0 | 0 | 0 | — |
| 132 | GlyphInteractionController.cs | 76 | 0 | 0 | 1 | 0 | 1 | 0 | — |
| 133 | GlyphPanel.cs | 78 | 0 | 1 | 0 | 0 | 1 | 0 | — |
| 134 | GlyphVFX.cs | 62 | 0 | 1 | 0 | 0 | 0 | 0 | — |
| 135 | Interactions\BreakableDebris.cs | 166 | 0 | 3 | 0 | 0 | 0 | 0 | — |
| 136 | Interactions\CoatRackAssembler.cs | 434 | 0 | 1 | 0 | 0 | 1 | 0 | — |
| 137 | Interactions\CoatRackAssemblyTrigger.cs | 86 | 0 | 0 | 0 | 0 | 1 | 0 | — |
| 138 | Interactions\CoatRackAssemblyUI.cs | 135 | 0 | 2 | 0 | 1 | 0 | 0 | — |
| 139 | Interactions\CoatRackInteraction.cs | 201 | 0 | 1 | 1 | 1 | 1 | 0 | — |
| 140 | Interactions\CoatRackPart.cs | 112 | 0 | 0 | 0 | 0 | 1 | 0 | — |
| 141 | Interactions\CoatRackPlacer.cs | 134 | 1 | 0 | 0 | 0 | 1 | 0 | — |
| 142 | Interactions\DialogueGatekeep.cs | 153 | 0 | 0 | 0 | 0 | 1 | 0 | — |
| 143 | Interactions\DoorAnimationController.cs | 67 | 0 | 1 | 0 | 0 | 0 | 0 | — |
| 144 | Interactions\GlyphPlacementManager.cs | 204 | 0 | 1 | 0 | 1 | 1 | 0 | — |
| 145 | Interactions\GlyphSelectable.cs | 92 | 0 | 0 | 1 | 1 | 0 | 0 | — |
| 146 | Interactions\NotificationHelper.cs | 52 | 0 | 1 | 1 | 0 | 0 | 0 | — |
| 147 | Interactions\NPCTrader.cs | 176 | 0 | 2 | 0 | 0 | 1 | 0 | — |
| 148 | Interactions\PanelInteraction.cs | 198 | 0 | 1 | 1 | 1 | 0 | 0 | — |
| 149 | Interactions\PanelProximity.cs | 36 | 0 | 0 | 0 | 0 | 0 | 0 | — |
| 150 | Interactions\SceneTransitionController.cs | 51 | 0 | 1 | 0 | 0 | 0 | 0 | — |
| 151 | Interactions\ToolSystem.cs | 208 | 0 | 0 | 0 | 1 | 2 | 0 | — |
| 152 | Inventory\InventoryItemEntryUI.cs | 205 | 0 | 1 | 0 | 0 | 0 | 0 | — |
| 153 | Inventory\InventoryService.cs | 332 | 0 | 2 | 0 | 2 | 0 | 0 | — |
| 154 | Inventory\InventoryUIPanel.cs | 204 | 0 | 3 | 0 | 0 | 0 | 0 | — |
| 155 | Inventory\ItemDatabase.cs | 89 | 0 | 0 | 0 | 1 | 1 | 0 | — |
| 156 | Inventory\ItemDefinition.cs | 107 | 0 | 0 | 0 | 0 | 1 | 0 | — |
| 157 | Inventory\ItemPickupData.cs | 57 | 0 | 1 | 0 | 0 | 0 | 0 | — |
| 158 | Inventory\SchematicDefinition.cs | 36 | 0 | 1 | 0 | 0 | 0 | 0 | — |
| 159 | Inventory\WorldItemPickup.cs | 108 | 1 | 1 | 1 | 0 | 1 | 0 | — |
| 160 | MachineNode.cs | 76 | 0 | 0 | 0 | 1 | 0 | 0 | — |
| 161 | MachineOverload.cs | 104 | 0 | 2 | 0 | 0 | 1 | 0 | — |
| 162 | MachinePulseGlow.cs | 69 | 0 | 1 | 1 | 0 | 0 | 0 | — |
| 163 | MachinePulseGlow2D.cs | 82 | 0 | 0 | 1 | 0 | 0 | 0 | — |
| 164 | MachinesCaveSceneSetup.cs | 184 | 0 | 3 | 1 | 1 | 0 | 0 | NEEDS INVESTIGATION |
| 165 | MachineShimmer.cs | 120 | 4 | 1 | 0 | 0 | 0 | 0 | — |
| 166 | MachineShimmer2D.cs | 273 | 0 | 2 | 0 | 0 | 0 | 0 | — |
| 167 | MainMenu.cs | 14 | 0 | 1 | 0 | 1 | 0 | 0 | NEEDS INVESTIGATION |
| 168 | Management\GlobalStateManager.cs | 80 | 0 | 1 | 0 | 1 | 0 | 0 | — |
| 169 | Management\LoadingOptimizer.cs | 45 | 0 | 1 | 0 | 0 | 0 | 0 | RETAIN |
| 170 | Management\MindLogManager.cs | 211 | 0 | 0 | 0 | 2 | 0 | 0 | — |
| 171 | Management\SceneStateController.cs | 119 | 0 | 1 | 0 | 0 | 1 | 0 | — |
| 172 | Management\TalasRoomLightingSetup.cs | 95 | 0 | 1 | 0 | 0 | 0 | 0 | RETAIN |
| 173 | MemorySequence.cs | 143 | 0 | 2 | 0 | 0 | 0 | 0 | — |
| 174 | Persistence\DevelopmentOverrides.cs | 96 | 0 | 0 | 1 | 0 | 0 | 1 | NEEDS INVESTIGATION |
| 175 | Persistence\Editor\TitleScreenSetupTool.cs | 71 | 0 | 1 | 1 | 0 | 0 | 0 | NEEDS INVESTIGATION |
| 176 | Persistence\EffectiveState.cs | 27 | 0 | 0 | 2 | 1 | 0 | 0 | — |
| 177 | Persistence\PersistenceData.cs | 106 | 0 | 0 | 0 | 0 | 0 | 0 | — |
| 178 | Persistence\MetaProgressManager.cs | 91 | 0 | 1 | 0 | 1 | 0 | 0 | — |
| 179 | Persistence\PersistenceBootstrap.cs | 59 | 1 | 1 | 0 | 0 | 0 | 0 | NEEDS INVESTIGATION |
| 180 | Persistence\ProfileManager.cs | 203 | 0 | 1 | 0 | 1 | 1 | 0 | — |
| 181 | Persistence\SaveCoordinator.cs | 138 | 1 | 1 | 0 | 2 | 0 | 0 | — |
| 182 | Persistence\SettingsManager.cs | 143 | 1 | 1 | 0 | 1 | 1 | 0 | — |
| 183 | Persistence\UI\ProfileManagementPanel.cs | 29 | 0 | 1 | 1 | 0 | 0 | 0 | — |

| 184 | Persistence\UI\ProfileSlotUI.cs | 51 | 0 | 2 | 0 | 0 | 0 | 0 | — |
| 185 | Persistence\UI\SettingsPanelUI.cs | 42 | 0 | 1 | 1 | 1 | 0 | 0 | — |
| 186 | PlayerCharacterSetup.cs | 269 | 2 | 0 | 0 | 1 | 0 | 0 | — |
| 187 | PlayerController2D5.cs | 430 | 0 | 0 | 1 | 0 | 0 | 1 | — |
| 188 | PlayerMovement.cs | 64 | 0 | 1 | 0 | 0 | 0 | 0 | — |
| 189 | PlayerReactiveLighting.cs | 136 | 0 | 3 | 0 | 0 | 0 | 0 | — |
| 190 | PostureCorrection.cs | 56 | 0 | 0 | 0 | 2 | 0 | 0 | — |
| 191 | ProjectorEffectController.cs | 161 | 0 | 1 | 0 | 1 | 0 | 1 | RETAIN |
| 192 | ProjectorInteractionController.cs | 478 | 1 | 0 | 0 | 1 | 0 | 1 | — |
| 193 | ProximityTransitionZone.cs | 191 | 0 | 3 | 0 | 0 | 0 | 0 | RETAIN |
| 194 | RitualSequence.cs | 152 | 1 | 0 | 1 | 0 | 0 | 0 | — |
| 195 | SceneGraph.cs | 62 | 0 | 1 | 0 | 0 | 0 | 0 | — |
| 196 | SceneNode.cs | 43 | 0 | 0 | 0 | 0 | 0 | 0 | — |
| 197 | Scenes\CaveDoorSequencer.cs | 22 | 0 | 0 | 1 | 0 | 0 | 0 | — |
| 198 | Scenes\GlyphDepthAdjuster.cs | 153 | 0 | 1 | 1 | 0 | 0 | 1 | — |
| 199 | Scenes\GlyphDepthAdjusterTrigger.cs | 125 | 0 | 1 | 1 | 2 | 0 | 0 | — |
| 200 | Scenes\MachinesCaveIntroController.cs | 103 | 0 | 0 | 0 | 0 | 0 | 0 | — |
| 201 | SceneSpawnManager.cs | 116 | 0 | 1 | 0 | 2 | 0 | 0 | — |
| 202 | SceneTransitionManager.cs | 121 | 0 | 2 | 0 | 0 | 1 | 0 | — |
| 203 | ScreenHotspot.cs | 123 | 0 | 1 | 1 | 1 | 0 | 0 | — |
| 204 | ScreenInteractionController.cs | 167 | 0 | 1 | 1 | 2 | 0 | 0 | — |
| 205 | ScreenPanelAnimator.cs | 262 | 0 | 2 | 0 | 1 | 0 | 0 | — |
| 206 | ScreenSequenceController.cs | 346 | 1 | 0 | 1 | 2 | 0 | 0 | — |
| 207 | SimpleMachinesCaveSetup.cs | 94 | 0 | 0 | 0 | 3 | 0 | 0 | NEEDS INVESTIGATION |
| 208 | SpawnPoint.cs | 25 | 0 | 0 | 0 | 0 | 1 | 0 | — |
| 209 | SpectrumCycleLight.cs | 40 | 0 | 0 | 1 | 0 | 0 | 0 | — |
| 210 | StartDialogueOnTrigger.cs | 136 | 1 | 1 | 0 | 0 | 0 | 0 | — |
| 211 | StarterAssets\InteractableObject.cs | 79 | 0 | 0 | 0 | 0 | 1 | 0 | — |
| 212 | StarterAssets\InteractionZone.cs | 82 | 0 | 0 | 1 | 0 | 0 | 0 | — |
| 213 | StarterAssets\VelinorRespawnPlayer.cs | 69 | 0 | 0 | 0 | 1 | 0 | 0 | — |
| 214 | SurfaceType.cs | 40 | 0 | 0 | 0 | 0 | 0 | 1 | — |
| 215 | Testing\ManualMemoryTestInitializer.cs | 150 | 0 | 0 | 1 | 0 | 1 | 0 | SAFE ARCHIVAL CANDIDATE |
| 216 | Testing\MemoryFragmentTestSetup.cs | 133 | 0 | 0 | 1 | 0 | 1 | 0 | NEEDS INVESTIGATION |
| 217 | Testing\MemoryGridController.cs | 247 | 0 | 1 | 0 | 1 | 0 | 0 | RETAIN |
| 218 | Testing\MindLogInitializer.cs | 135 | 0 | 1 | 0 | 0 | 0 | 0 | SAFE ARCHIVAL CANDIDATE |
| 219 | Testing\SaoriMemorySetup.cs | 71 | 0 | 0 | 1 | 0 | 0 | 1 | NEEDS INVESTIGATION |
| 220 | Testing\SimpleTestLoader.cs | 66 | 0 | 0 | 1 | 0 | 0 | 0 | SAFE ARCHIVAL CANDIDATE |
| 221 | ThirdPersonPlayerSetup.cs | 127 | 1 | 0 | 0 | 0 | 1 | 0 | RETAIN |
| 222 | TriglyphMonsterProjector.cs | 88 | 0 | 1 | 0 | 0 | 0 | 0 | — |
| 223 | UI\BitsDisplayUI.cs | 78 | 0 | 0 | 1 | 1 | 0 | 0 | — |
| 224 | UI\Codex\MemoryExpandedUI.cs | 272 | 0 | 1 | 0 | 0 | 0 | 0 | — |
| 225 | UI\Codex\MemoryGridUI.cs | 482 | 0 | 1 | 0 | 1 | 0 | 0 | — |
| 226 | UI\CodexController.cs | 954 | 1 | 0 | 0 | 0 | 2 | 0 | — |
| 227 | UI\CodexDevice.cs | 225 | 1 | 0 | 1 | 1 | 0 | 1 | — |
| 228 | UI\CodexViewController.cs | 569 | 0 | 2 | 1 | 1 | 0 | 0 | RETAIN |
| 229 | UI\DestructionTracker.cs | 20 | 0 | 0 | 0 | 1 | 0 | 0 | NEEDS INVESTIGATION |
| 230 | UI\DialogueTransitionFade.cs | 153 | 1 | 1 | 1 | 0 | 0 | 0 | — |
| 231 | UI\DialogueUIController.cs | 1067 | 1 | 5 | 0 | 0 | 0 | 0 | — |
| 232 | UI\GlyphGridPagination.cs | 137 | 0 | 0 | 0 | 1 | 1 | 0 | — |
| 233 | UI\GlyphPulseAnimator.cs | 148 | 1 | 0 | 0 | 1 | 0 | 0 | — |
| 234 | UI\InteractionPrompt.cs | 50 | 0 | 0 | 0 | 1 | 0 | 0 | NEEDS INVESTIGATION |
| 235 | UI\InteractionUI.cs | 63 | 0 | 1 | 0 | 1 | 1 | 0 | — |
| 236 | UI\InventoryManagerUI.cs | 583 | 0 | 2 | 1 | 0 | 1 | 0 | RETAIN |
| 237 | UI\InventoryPanelUI.cs | 166 | 0 | 2 | 0 | 1 | 0 | 0 | — |
| 238 | UI\InventoryUIBootstrap.cs | 120 | 0 | 1 | 1 | 0 | 0 | 0 | — |
| 239 | UI\MemoryReconstruction\MemoryReconstructionCandidate.cs | 142 | 0 | 3 | 0 | 0 | 1 | 0 | — |
| 240 | UI\MemoryReconstruction\MemoryReconstructionController.cs | 355 | 1 | 2 | 0 | 1 | 1 | 0 | — |
| 241 | UI\MemoryReconstruction\MemoryReconstructionSlot.cs | 44 | 0 | 0 | 0 | 0 | 0 | 0 | — |
| 242 | UI\MindLogPersistence.cs | 261 | 0 | 0 | 0 | 1 | 1 | 0 | — |
| 243 | UI\NotificationPanelController.cs | 212 | 0 | 1 | 0 | 0 | 0 | 0 | — |
| 244 | UI\OverworldMapUI.cs | 327 | 0 | 1 | 0 | 0 | 0 | 1 | — |
| 245 | UI\PortraitManager.cs | 201 | 1 | 1 | 0 | 0 | 0 | 1 | — |
| 246 | UI\ProximityTrackerUI.cs | 137 | 0 | 3 | 0 | 0 | 0 | 0 | — |
| 247 | UI\RectTransformTracker.cs | 91 | 0 | 0 | 0 | 0 | 0 | 1 | NEEDS INVESTIGATION |
| 248 | UI\ScrollRectViewportFixer.cs | 81 | 0 | 0 | 0 | 0 | 1 | 0 | NEEDS INVESTIGATION |
| 249 | UI\StatDisplayUI.cs | 73 | 0 | 2 | 0 | 0 | 0 | 0 | NEEDS INVESTIGATION |
| 250 | UI\StoryScreenInteraction.cs | 247 | 1 | 1 | 0 | 0 | 0 | 1 | — |
| 251 | UI\TitleScreenManager.cs | 324 | 0 | 3 | 1 | 0 | 0 | 0 | — |
| 252 | UI\TradeItemEntryUI.cs | 47 | 0 | 1 | 0 | 0 | 0 | 0 | — |
| 253 | UI\TradeUIPanel.cs | 188 | 0 | 3 | 0 | 0 | 0 | 0 | — |
| 254 | UI\TriglyphPuzzleController.cs | 556 | 0 | 3 | 1 | 0 | 0 | 0 | — |
| 255 | UI\UIButtonHover.cs | 112 | 0 | 0 | 0 | 0 | 1 | 0 | — |
| 256 | UI\UIPersistenceManager.cs | 40 | 0 | 0 | 0 | 0 | 0 | 0 | — |
| 257 | UI\UIPulseEffect.cs | 46 | 0 | 0 | 0 | 0 | 1 | 0 | — |
| 258 | UI\VoiceoverManager.cs | 190 | 0 | 1 | 0 | 0 | 0 | 0 | — |
| 259 | Utils\Billboard.cs | 31 | 0 | 0 | 0 | 0 | 0 | 0 | — |
| 260 | Utils\CharacterBoneController.cs | 333 | 0 | 0 | 0 | 1 | 0 | 0 | — |
| 261 | Utils\CharacterHeadEyeController.cs | 358 | 0 | 2 | 0 | 0 | 0 | 1 | — |
| 262 | Utils\HandRelaxer.cs | 86 | 0 | 0 | 1 | 0 | 1 | 0 | — |
| 263 | Utils\KeepWorldRotation.cs | 51 | 1 | 0 | 0 | 0 | 0 | 0 | — |
| 264 | Utils\CharacterSnapshotShadow.cs | 217 | 0 | 1 | 0 | 0 | 0 | 1 | — |
| 265 | VelinorSceneSetup.cs | 180 | 0 | 4 | 0 | 1 | 1 | 0 | NEEDS INVESTIGATION |
| 266 | Utils\SimpleBlobShadow.cs | 59 | 1 | 0 | 0 | 1 | 0 | 0 | — |
| 267 | Utils\PulsingGlow.cs | 30 | 0 | 1 | 0 | 0 | 0 | 0 | — |
| 268 | Utils\SimpleCoatFollow.cs | 148 | 0 | 0 | 1 | 1 | 1 | 0 | — |
| 269 | Utils\SpriteShadow.cs | 215 | 0 | 3 | 1 | 1 | 0 | 0 | — |
| 270 | Utils\TableDepthOverlay.cs | 67 | 0 | 0 | 0 | 0 | 1 | 1 | — |
| 271 | Utils\VelinorBlink.cs | 405 | 0 | 0 | 0 | 0 | 2 | 0 | — |
| 272 | WalkCycleViewer.cs | 79 | 1 | 1 | 0 | 0 | 0 | 0 | NEEDS INVESTIGATION |
| 273 | WireSparks.cs | 132 | 0 | 3 | 0 | 1 | 0 | 0 | — |
| 274 | Utils\PlayerBodyCustomizer.cs | 74 | 0 | 1 | 0 | 0 | 2 | 0 | RETAIN |

## 3. System Ownership and Dependency Map

Ownership is by folder, with dependencies taken from the DEP notes in `script_purpose_list.txt` (source-reading notes from the batch reads, not a full call graph). Dependency hubs are the project types most often named as dependencies in those notes.

**Dependency hubs (count of DEP-note mentions, HEURISTIC).**

| Type | Mentions | Defined in | Depended on by (per DEP notes) |
|---|---|---|---|
| `GameFlags` | 10 | `Core\GameFlags.cs` | Read or set in `Core\StatManager.cs`, `Inventory\WorldItemPickup.cs`, `Management\GlobalStateManager.cs`, `Management\SceneStateController.cs`, `Interactions\DialogueGatekeep.cs`, `UI\CodexController.cs`, `UI\MindLogPersistence.cs`, `GlowPulseController.cs`, `Debug\DialogueDebugger.cs`. Delegates `Get` to `Persistence\EffectiveState.cs`. |
| `MindLogManager` | 8 | `Management\MindLogManager.cs` | `Dialogue\DialogueMindLogHandler.cs:36`, `ProjectorInteractionController.cs:405`, `ScreenSequenceController.cs:288`, `Scenes\MachinesCaveIntroController.cs`, and Testing (`MemoryGridController.cs:58`, `MindLogInitializer.cs`, `SaoriMemorySetup.cs:31`). |
| `DialogueManager` | 8 | `Core\DialogueManager.cs` | `Core\NPCDialogueDriver.cs` (LoadDialogue, StartDialogue), `Core\NPCController.cs`, `Core\NPCInteraction.cs`, `Core\SaoriNPC.cs`, `Core\SimpleNPC.cs`, `StartDialogueOnTrigger.cs`. |
| `CodexController` | 8 | `UI\CodexController.cs` | Found via `FindAnyObjectByType` in `Core\GlyphObject2D.cs:74-79`, `GlyphObject3D.cs:63`, `GlyphPickup.cs`, `GlyphUI.cs:130`, `GlyphTestingController.cs:29`. |
| `CodexManager` | 3 | `Core\CodexManager.cs` | `Core\Pedestal.cs:265-266`, `CodexManagerInitializer.cs`. Holds `CodexState` (`Core\CodexSystem.cs`). |
| `InventoryService` | 8 | `Inventory\InventoryService.cs` | Inventory UI and pickups (`Inventory\WorldItemPickup.cs`, `Inventory\InventoryUIPanel.cs`, `Inventory\InventoryItemEntryUI.cs`). |
| `ItemDefinition` | 4 | `Inventory\ItemDefinition.cs` | `Inventory\ItemDatabase.cs`, `Inventory\ItemPickupData.cs`, `Inventory\InventoryService.cs`. |
| `NotificationPanelController` | 4 | `UI\NotificationPanelController.cs` | `Core\DiaryManager.cs` (line 48), `Core\SaoriNPC.cs` (FindAnyObjectByType, line 12). |
| `IInteractable` | 4 | `Core\IInteractable.cs` | `Core\InteractionPromptUI.cs:57`, `Core\IInteractableHoverable.cs`, `Core\Interactable.cs` (uses `Input.GetKeyDown`, line 32). |
| `PlayerController2D5` | 4 | `PlayerController2D5.cs` | `Core\PlayerActionHandler.cs:19` (FindAnyObjectByType). |
| `DevelopmentOverrides`, `SaveCoordinator`, `AudioManager`, `CharacterBoneController`, `CurrencySystem`, `MemoryGridUI`, `CodexViewController` | 3 each | Persistence, Persistence, Core, Utils, Economy, UI, UI | `Core\SaoriIntro.cs:59-61` calls `SaveCoordinator.Instance.CreateFirstValidCheckpoint`. `Core\MarketSceneAudioSetup.cs:18` and `Core\SceneAudioController.cs` use `AudioManager`. `Animation\AnimationSequencer.cs:42` uses `CharacterBoneController`. |

**Ownership by folder.** Counts are files / physical lines from the inventory.

| Folder | Files / lines | Role and key dependencies (per DEP notes) |
|---|---|---|
| Root (`Assets\Scripts\*.cs`) | 50 / 6,593 | Mixed runtime and legacy. Player controllers (`PlayerController2D5.cs`, `PlayerMovement.cs`, `PlayerCharacterSetup.cs`; `Core\PlayerController.cs` is in Core), `SceneSpawnManager.cs`, `SceneTransitionManager.cs`, `ProximityTransitionZone.cs`, `SceneGraph.cs`, `StartDialogueOnTrigger.cs`, `RitualSequence.cs`, `ScreenSequenceController.cs`, `GlyphInteractionController.cs`. Several use legacy `Input.Get*` (Section 6). |
| Core | 60 / 10,319 | Largest runtime folder. Dialogue (`DialogueManager.cs`, 1,036 lines, depends on `DialogueUIController`, `PortraitManager`, `VoiceoverManager`), codex (`CodexManager.cs`, `CodexSystem.cs`), progression (`GameFlags.cs`), glyphs (`GlyphPickup.cs`, `GlyphVisualEffect.cs`, `Pedestal.cs`), NPCs (`NPCController.cs`, `NPCDialogueDriver.cs`, `NPCObject.cs`, `SaoriNPC.cs`), audio (`AudioManager.cs`, `SceneAudioController.cs`), memory (`MemorySlot.cs`, `MindLogAsset.cs`, `MindLogEntry.cs`), and `Core\Codex\MemoryCombineSystem.cs` (depends on `MemoryGridUI`, `CodexViewController`). |
| UI | 36 / 8,761 | `CodexController.cs` (954 lines), `DialogueUIController.cs` (1,067 lines), `MindLogPersistence.cs`, `NotificationPanelController.cs`, `TriglyphPuzzleController.cs` (556 lines), `InteractionPrompt.cs`, `InteractionUI.cs`, `PortraitManager.cs`, `DialogueTransitionFade.cs`, `ProximityTrackerUI.cs`. Three overlapping prompt components (Section 7). |
| Persistence | 12 / 1,056 | `GameFlags` backing (`EffectiveState.cs`), `SaveCoordinator.cs`, `SettingsManager.cs`, `ProfileManager.cs`, `MetaProgressManager.cs`, `DevelopmentOverrides.cs` (null in builds by design, DEFERRED), `PersistenceBootstrap.cs` (compiled under `UNITY_EDITOR` lines 31-33), `Editor\TitleScreenSetupTool.cs`, and `UI\` panels. |
| Inventory | 8 / 1,138 | `InventoryService.cs` (332 lines) with `ItemDatabase.cs`, `ItemDefinition.cs`, `ItemPickupData.cs`, `SchematicDefinition.cs`, `WorldItemPickup.cs` (pickup sets a collection flag, `Inventory\WorldItemPickup.cs:49` null dereference), and inventory UI. |
| Interactions | 17 / 2,505 | Coat rack system (`CoatRackAssembler.cs`, `CoatRackInteraction.cs`, `CoatRackPlacer.cs`, `CoatRackPart.cs`), `DialogueGatekeep.cs`, `GlyphPlacementManager.cs`, `GlyphSelectable.cs`, `NPCTrader.cs` (depends on `InventoryService` and `CurrencySystem`, defining files UNVERIFIED), `PanelInteraction.cs`, `PanelProximity.cs`, `SceneTransitionController.cs`, `ToolSystem.cs`, `NotificationHelper.cs`. |
| Management | 5 / 550 | `MindLogManager.cs` (singleton store), `GlobalStateManager.cs` (keeps singletons alive and resets flags), `SceneStateController.cs` (applies GameFlag-driven scene toggles), `LoadingOptimizer.cs`, `TalasRoomLightingSetup.cs`. |
| Scenes | 4 / 403 | `CaveDoorSequencer.cs`, `GlyphDepthAdjuster.cs`, `GlyphDepthAdjusterTrigger.cs`, `MachinesCaveIntroController.cs` (MachinesCave_01 intro, triggers a mind log). |
| Editor | 51 / 8,274 | Editor-only tooling: scene generators, cleanup and fix utilities, prefab fixers, custom inspectors, importers, `AssetPackManager.cs`, `LayerSetup.cs`, `ConsoleLogFilter.cs` (InitializeOnLoad). Section 7 and Section 8. |
| StarterAssets | 3 / 230 | Project-side glue for third-party StarterAssets: `InteractableObject.cs`, `InteractionZone.cs`, `VelinorRespawnPlayer.cs`. Third-party code excluded (Section 12). |
| Utils | 13 / 2,074 | `CharacterBoneController.cs` (used by `AnimationSequencer.cs`), `KeepWorldRotation.cs` (class-name mismatch with prefabs, Section 6), `PlayerBodyCustomizer.cs`, `SpriteShadow.cs`, `TableDepthOverlay.cs`, `VelinorBlink.cs`, `WalkCycleViewer.cs`, `WireSparks.cs`. |
| Testing | 6 / 802 | Test harnesses and test-only initializers: `MindLogInitializer.cs` (conditional Start auto-run, Section 8), `MemoryGridController.cs` (depends on `MindLogManager` and `MemoryGridUI`), `ManualMemoryTestInitializer.cs`, `MemoryFragmentTestSetup.cs`, `SaoriMemorySetup.cs`, `SimpleTestLoader.cs`. |
| Examples | 2 / 928 | `CharacterControlDemo.cs` and `LiorenCharacterAnimator.cs` (Section 6 defects). Example code kept in the project; not classed as gameplay. |
| Diary | No `Scripts\Diary` folder. 3 files, all in Core | `Core\DiaryManager.cs` (purpose notes state Save and Load exist but persistence is commented out; not re-read in this session), `Core\DiaryEntriesMapping.cs`, `Core\SceneDiaryEntry.cs` (depends on `DiaryManager.Instance`, `Core\SceneDiaryEntry.cs:119-134`, UNVERIFIED defect). Diary vs Mind Log overlap is a PRIOR-SESSION CLAIM (Section 7). |
| Dialogue | 1 / 80 | `Dialogue\DialogueMindLogHandler.cs`: loads MindLog assets from `Resources` by path and adds them to `MindLogManager` after dialogue unlocks. |
| Economy | 2 / 339 | `CurrencySystem.cs` (hub, 3 mentions), `NPCTradeProfile.cs` (defect at `84-101`, Section 6). |
| Animation | 1 / 284 | `AnimationSequencer.cs` (depends on `CharacterBoneController`, flat-zero export defect at `242-255`). |
| Data | 1 / 62 | `Data\DataLoadTest.cs` (test-style loader). |
| Debug | 2 / 100 | `Debug\DialogueDebugger.cs` (Editor-side, syncs dialogue flags into `GameFlags`, RETAIN), `Debug\PositionChangeDetector.cs`. |

**Folder-level dependency notes.**
- `GameFlags` is the cross-system progression store. Changing its contract affects Core, Scenes, Interactions, UI, and Persistence.
- `MindLogManager` is read by Testing, Dialogue, UI, and Projector code. Any change to the entry model needs regression on every reader.
- The codex is reached by `FindAnyObjectByType` from several Glyph scripts. Those lookups are the main hidden coupling (Section 9).
- Editor scripts depend on runtime types (for example `CodexDevice` via string reflection in `SetupVelinorGameplay.cs:133-139`, `VelinorGameplaySetup.cs:158-166`). Renaming those types breaks Editor tools silently.

**Not established.** A full call graph was not built. Caller counts come from name-based search (HEURISTIC). Cross-folder dependencies not named in the DEP notes are UNVERIFIED.

## 4. Initialization, Lifecycle, and Static-State Findings

**Basis.** The counts below are raw pattern counts from the source tree, from the earlier index pass (HEURISTIC). They are not per-script review. A match can be a comment, a `List.Find` call, or a string, so each count is a starting point for review, not a defect count. Where a finding is listed as VERIFIED, it was read in source and cited in Section 6.

| Pattern | Raw count | Files | Notes |
|---|---|---|---|
| `DontDestroyOnLoad` | 41 | 28 | Singleton lifetime. Duplicate-instance handling varies by script (for example `Core\PlayerActionHandler.cs` self-destroys a duplicate, purpose notes). |
| `[ExecuteAlways]` / `[ExecuteInEditMode]` | 7 | 7 | `DayNightController.cs:14`, `ProjectorEffectController.cs:12` (VERIFIED RISK, edit-mode material write at `:109`, batch_08), `Core\ShadowDecal.cs:8`, `Utils\CharacterSnapshotShadow.cs:10`, `Utils\SimpleBlobShadow.cs:9`, `Utils\PlayerBodyCustomizer.cs:5`, `Utils\SpriteShadow.cs:12`. These run in the Editor and must be guarded where they touch scene or material state. |
| Static non-const fields | 15 | 10 | Regex count, UNVERIFIED. `SceneSpawnManager.cs:23` (static `nextSpawnID`) and `ProximityTransitionZone.cs:187, 189` (static spawn ID) are VERIFIED (batch_08). Static state persists across scene loads; domain-reload settings were not checked. |
| `GameObject.Find` / `Find*` / `FindAnyObjectByType` / `FindObjectsByType` | 197 | 96 | Includes `List.Find` and `Transform.Find` (not scene lookups). The prior backup reports 121 `FindAnyObjectByType` calls; this session's count was not reconciled with that figure. Treat the 197 total as an upper bound (HEURISTIC). |
| `Resources.Load` / `Resources.LoadAll` | 38 | 20 | Runtime loads of dialogue, MindLog, glyph and sprite assets (for example `Dialogue\DialogueMindLogHandler.cs:60`, `Core\GlyphsDatabase.cs:43`, `Core\NPCController.cs:251`, `ProjectorInteractionController.cs` per-call load at `405`, batch_08). Caching status not verified. |
| Legacy `Input.Get*` | 86 | 28 | `ProjectSettings.asset` line 792 sets `activeInputHandler: 1` (New Input System only). Under that setting legacy `Input.Get*` calls are expected to throw at runtime (UNVERIFIED, no play run). Counts include `#if ENABLE_INPUT_SYSTEM` and `#else` branches, so not every match is live. |
| `SendMessage` / `BroadcastMessage` (string) | 5 | 3 | Includes `Core\Codex\MemoryCombineSystem.cs:212` (`SendMessage("OnMemoryDeductionCreated", ...)`). Missing receivers are silently ignored with `DontRequireReceiver`. |
| `StartCoroutine` | 102 | 38 | Coroutine lifetime is tied to the owning object. Stop and restart semantics are a known risk area (Section 6, `PortraitManager.cs:93-94`, `NPCController.cs:164-170`). |
| `void Update()` | 67 | 67 | Files with `Update`. Per-frame cost not measured (Section 9). |
| `AddListener` | 33 | 16 | Event wiring. Lambda `+=` and `-=` pairs must match (`UI\CodexController.cs:84, 118` and `UI\DialogueUIController.cs:58-82`, Section 6). |
| `UnityEditor` or `#if UNITY_EDITOR` outside Editor folders | 78 | 53 | Editor code in runtime paths. Guards must cover every `UnityEditor` and `AssetDatabase` use. `ThirdPersonPlayerSetup.cs:2, 36, 54` is unguarded (VERIFIED, batch_09). |

**Lifecycle observations (VERIFIED from source reads unless marked).**
- Start-time mutation of serialized fields overwrites the Inspector value: `Interactions\CoatRackPlacer.cs:19, 33` (batch_06) and `WalkCycleViewer.cs:9, 60` (batch_12).
- A null-state path leaves a per-frame consumer broken: `MachineShimmer.cs:36` returns before initializing `materialInstances`, and `Update` (`79-81`) iterates it every frame (batch_07).
- Coroutine stop is applied to the wrong handle: `UI\PortraitManager.cs:93-94` passes a new iterator to `StopCoroutine` (batch_11).
- Initialization order between singletons was not established. The prior-session claims of a duplicate `AudioManager` creation and an init race are in Section 6 (PRIOR-SESSION CLAIM, not reproduced).

**Not established.** No play-mode run or Profiler capture was made. Whether a given `Find` or `Resources.Load` runs per frame, per interaction, or once at startup is UNVERIFIED for most sites.

## 5. Current Gameplay and UI Architecture

This section describes what the code does, as read from purpose notes and the cited source. Runtime behaviour was not observed (no play-mode run).

**Player controllers.**
- `PlayerController2D5.cs` (430 lines, root) is the main 2D-style controller. It uses the New Input System, handles movement, interaction detection (per-interaction `OverlapSphere` and per-press logging, Section 9), and footstep and animation hooks.
- `PlayerMovement.cs` (root) is a Rigidbody 2D or 3D controller with a fixed-step physics update.
- `PlayerCharacterSetup.cs` (root) positions the player at scene start and runs a CharacterController movement loop with gravity. It uses legacy `Input.GetAxis` (`:115-116`) and scales gravity by `Time.deltaTime` twice (`:122, :125`) (VERIFIED, batch_08).
- `Core\PlayerController.cs` is a Rigidbody2D controller that uses legacy `Input` (batch_02 scope).
- `Core\VelinorPlayerController.cs` (382 lines) is a first-person controller derived from StarterAssets, using the Input System. Editor tools set its `LookSensitivity` to 0 for the isometric view (`Editor\DisableIsometricCameraRotation.cs`, `Editor\FixPrefabsForInteraction.cs`).
- `Core\PlayerActionHandler.cs` is a static-`Instance` singleton that finds `PlayerController2D5` (`:19`) and dispatches actions. A duplicate instance destroys itself.

**Dialogue.**
- `Core\DialogueManager.cs` (1,036 lines) is the central dialogue controller. It loads beat-based or passage-based JSON, runs flow and choices, applies tone and remnant effects (not applied, Section 6), and handles flags and names. It depends on `DialogueUIController`, `PortraitManager`, and `VoiceoverManager`.
- `UI\DialogueUIController.cs` (1,067 lines) is the runtime dialogue UI. It wires input, displays NPC text, handles stage transitions and fade/FX (`DialogueTransitionFade.cs`).
- `Core\NPCDialogueDriver.cs` (546 lines) loads voiceover and dialogue JSON, shows a prompt, triggers dialogue and secondary dialogue, and moves or turns the NPC. The prompt text says "Press G" (`Core\NPCObject.cs` shows the same mismatch, Section 6).
- `StartDialogueOnTrigger.cs` (root) starts dialogue from a trigger volume, optionally gated by a GameFlag, and locks player movement while it runs.
- `Interactions\DialogueGatekeep.cs` gates dialogue behind a condition.
- `Dialogue\DialogueMindLogHandler.cs` loads MindLog assets from `Resources` and adds them to `MindLogManager` after dialogue unlocks.
- `Debug\DialogueDebugger.cs` is Editor-side and syncs dialogue flags into `GameFlags` (RETAIN).

**Codex and Mind Log.**
- `Core\CodexManager.cs` is a singleton wrapper around a serialized `CodexState` (`Core\CodexSystem.cs`) that persists across scenes.
- `UI\CodexController.cs` (954 lines) controls open and close, input toggling, page navigation, and unlock state. It uses `GameFlags` and an `InputActionMap`.
- `UI\CodexViewController.cs` and `UI\CodexDevice.cs` are the view and device layers. `CodexDevice` private fields are set by string-named reflection in Editor setup scripts (Section 7).
- `Management\MindLogManager.cs` (211 lines) is a singleton store of mind-log entries with add, combine, remove, and lookup.
- `UI\MindLogPersistence.cs` keeps the primary and secondary containers visible when unlocked, and stores lock state through `GameFlags`.
- `Core\MemorySlot.cs` detects single and double click with `Invoke` and a 0.25 s window. `Core\Codex\MemoryCombineSystem.cs` combines memories.

**Inventory.**
- `Inventory\InventoryService.cs` (332 lines) holds items. `ItemDatabase.cs`, `ItemDefinition.cs`, `ItemPickupData.cs`, and `SchematicDefinition.cs` define data.
- `Inventory\WorldItemPickup.cs` adds an item (`InventoryService.Instance.Add`, `:76`), reads and sets a collection flag (`GameFlags`, `:63` and `:81`), and has an unguarded null dereference at `:49` (VERIFIED, batch_07).
- `Inventory\InventoryUIPanel.cs` and `InventoryItemEntryUI.cs` render the list.

**Persistence and title flow.**
- `Persistence\PersistenceBootstrap.cs` initializes global state, diary, and currency, and is compiled only under `UNITY_EDITOR` at lines 31-33 (batch_07).
- `Persistence\ProfileManager.cs` (203 lines) and `Persistence\UI\ProfileManagementPanel.cs` and `ProfileSlotUI.cs` manage profiles.
- `Persistence\SaveCoordinator.cs` coordinates checkpoints. Its codex restore is a placeholder (`:129-132`, VERIFIED, batch_08). Save-file persistence is DEFERRED (Section 12).
- `Persistence\SettingsManager.cs` and `UI\SettingsPanelUI` (Persistence\UI) manage settings. `SetSfxVolume` has a commented-out body (`:137-140`, VERIFIED, batch_08).
- `Persistence\DevelopmentOverrides.cs` is null in builds by design (dev-only, DEFERRED).
- `Persistence\EffectiveState.cs` is the backing store that `GameFlags.Get` delegates to.
- The title and main menu flow (`MainMenu` and the title scene) is NEEDS INVESTIGATION in Section 8. The title setup Editor tool is `Persistence\Editor\TitleScreenSetupTool.cs`.

**Scene transitions and spawn.**
- `SceneTransitionManager.cs` (root, 121 lines) runs fade-and-load transitions with `LoadSceneAsync`, and persists across loads.
- `Interactions\SceneTransitionController.cs` starts a fade-and-load when the player enters a trigger. This overlaps with `SceneTransitionManager` and `ProximityTransitionZone` (Section 7, observed overlap, not yet verified per script).
- `ProximityTransitionZone.cs` (root, 191 lines) starts a transition on enter and sets the static spawn ID for the destination (`:187, :189`). Its per-frame `FindWithTag` at `:141` is listed in Section 9.
- `SceneSpawnManager.cs` places the player at the matching `SpawnPoint` after a load, using the static spawn ID (`:23`).
- `SceneGraph.cs` is a registry of scene nodes and connections that survives loads (`:46`, batch_08).
- `Management\GlobalStateManager.cs` keeps global singletons alive and resets flags. `Management\SceneStateController.cs` applies GameFlag-driven scene toggles (`GameObject.Find` at `:62`).
- `Management\LoadingOptimizer.cs` is RETAIN (Section 8).

**Glyph, pedestal, triglyph, and projector puzzles.**
- `Core\GlyphPickup.cs` collects a glyph, sets a collection flag, updates the codex, and triggers a secondary Sorrow dialogue. It finds the NPC driver with `FindAnyObjectByType` (`:123-124`, VERIFIED, batch_02).
- `Core\GlyphObject2D.cs`, `GlyphObject3D.cs`, `GlyphSelectable.cs`, `GlyphSlot.cs`, `GlyphUI.cs` and `Interactions\GlyphPlacementManager.cs` handle glyph objects, selection, and placement, and reach the codex through `FindAnyObjectByType`.
- `Core\Pedestal.cs` has states (Inactive, Flickering, Active) based on codex state and player proximity. It calls `CodexManager.Instance.ResolveGlyph` (`:265`).
- `Scenes\GlyphDepthAdjuster.cs` and `GlyphDepthAdjusterTrigger.cs` move a glyph between interaction and background depth after a delay.
- `UI\TriglyphPuzzleController.cs` (556 lines) runs the glyph-placement puzzle and door-opening sequence. Its `#if !ENABLE_INPUT_SYSTEM` fallback is compiled out under the current setting (`:98`, batch_11).
- `ProjectorInteractionController.cs` (478 lines) handles triglyph projector stages, glyph collection, mind-log addition (`MindLogManager.GetOrCreate` via `AddMindLog`, `:405`), and New Input System bindings. `CollectGlyph` only logs (`:449-455`, VERIFIED, batch_08).
- `ProjectorEffectController.cs` is `[ExecuteAlways]` and writes a material in edit mode (`:109`, VERIFIED RISK, batch_08).
- `ScreenSequenceController.cs` (346 lines) runs the screen interaction sequence. `CompleteSequence` has no call site (`:240, :245`, batch_08).
- `RitualSequence.cs` runs ordered steps. Index past end when `requireSequence` is true (`:57, :69, :72`, batch_08; reachability UNVERIFIED).

**Interaction prompts and notifications.**
- Three prompt components overlap: `UI\InteractionPrompt.cs`, `UI\InteractionUI.cs` (singleton), and `Core\InteractionPromptUI.cs`. A fourth, `Interactions\PanelProximity.cs`, shows a prompt on trigger enter (Section 7).
- `UI\NotificationPanelController.cs` shows timed text and interrupts a current notification. `Interactions\NotificationHelper.cs` is a static helper.

**Coat rack and economy.**
- `Interactions\CoatRackAssembler.cs`, `CoatRackAssemblyTrigger.cs`, `CoatRackAssemblyUI.cs`, `CoatRackInteraction.cs`, `CoatRackPart.cs`, and `CoatRackPlacer.cs` implement assembly and placement. `CoatRackPlacer.cs:19, 33` overwrites a serialized plane in Start (VERIFIED, batch_06).
- `Economy\CurrencySystem.cs` (188 lines) holds currency. `Economy\NPCTradeProfile.cs` and `Interactions\NPCTrader.cs` implement trade; `UI\TradeUIPanel.cs` is the caller.

## 6. Verified Defects and Unresolved Hypotheses

Each item below was checked against the cited source lines and the evidence batch named in brackets. "Runtime effect" is UNVERIFIED for every item because no build or play-mode run was performed.

### 6.1 VERIFIED defects

| ID | Location | Defect (as read in source) | Evidence |
|---|---|---|---|
| D-01 | `Animation\AnimationSequencer.cs:242-255` | Exported clip curves are flat zero. | batch_01 |
| D-02 | `Core\DialogueManager.cs:580-594` | Remnant effects are computed but never applied. | batch_01 |
| D-03 | `Core\DialogueManager.cs:673-685` | The `x=y` flag path does not call `GameFlags.Set`. | batch_01 |
| D-04 | `Core\DialogueManager.cs:712-719` | `update_dialogue_names` does not replace placeholders. | batch_01 |
| D-05 | `CharacterGroundMovement.cs:69, 74` | Gravity is scaled by `Time.deltaTime` and then the result is multiplied by `Time.deltaTime` again in `Move`. | batch_01 |
| D-06 | `Core\GlyphPickup.cs:123-124` | `FindAnyObjectByType<NPCDialogueDriver>` picks an arbitrary driver when more than one exists. | batch_02 |
| D-07 | `Core\GlyphVisualEffect.cs:31, 179-182` | The `coreRenderer` field is never assigned. | batch_02 |
| D-08 | `Core\NPCObject.cs:30, 39` | The prompt text says "Press G" but the code reads `KeyCode.E`. | batch_02 |
| D-09 | `Core\Pedestal.cs:27, 49-57` | `distanceToPlayer` defaults to 0, so proximity logic runs on an unset value until updated. | batch_02 |
| D-10 | `Economy\NPCTradeProfile.cs:84-101` | The tag-multiplier loop runs only when `multiplier == defaultMultiplier`. The gate at `:93` tests the value, not the match. | batch_03 |
| D-11 | `Editor\CleanupPlayerScripts.cs:25-26` | References StarterAssets types that are not found in project sources. Compile status UNVERIFIED (no build run). | batch_04 |
| D-12 | `Editor\FixBuildingPrefabScene.cs:57-70` | Same StarterAssets reference issue as D-11. | batch_04 |
| D-13 | `Editor\FixMachinesCavePlayer.cs:53-56` | Same StarterAssets reference issue as D-11. | batch_04 |
| D-14 | `Editor\FixMachinesCaveScene.cs:173-176` | Same StarterAssets reference issue as D-11. | batch_04 |
| D-15 | `Editor\SetupPlayerTestScene.cs:18-19` | Opens a scene path (`MachinesCave_01.unity`) that does not exist in the project. Non-existence not re-checked on disk this session. | batch_05 |
| D-16 | `Editor\VelinorSceneSetup.cs:224-225` | Log coordinates do not match the values the code computes. | batch_05 |
| D-17 | `Editor\PopulateMarketScene.cs:351-353` | Cleanup searches for names that do not match the objects it creates. | batch_05 |
| D-18 | `Editor\SimplifiedMarketScene.cs:32-33` | `EMBERS_WALL_PATH` and `EMBERS_ROOF_PATH` literals point to an asset folder whose presence was not re-checked this session. | batch_05 |
| D-19 | `Examples\LiorenCharacterAnimator.cs:151-152, 581, 584` | Expression initialization overwrites the lists it reads. | batch_06 |
| D-20 | `Examples\CharacterControlDemo.cs:93` | The blink toggle does not change state. | batch_06 |
| D-21 | `Interactions\CoatRackPlacer.cs:19, 33` | Serialized `placementPlane` is overwritten in `Start`. | batch_06 |
| D-22 | `Inventory\WorldItemPickup.cs:49` | Unguarded null dereference. | batch_07 |
| D-23 | `MachineShimmer.cs:36, 79-81` | The early return at `:36` leaves `materialInstances` null. `Update` (`:79-81`) iterates it every frame, which throws each frame. | batch_07 |
| D-24 | `Persistence\SaveCoordinator.cs:129-132` | Codex restore is a placeholder. Save-file persistence is DEFERRED (Section 12). | batch_08 |
| D-25 | `Persistence\SettingsManager.cs:137-140` | The `SetSfxVolume` body is commented out, so SFX volume changes have no effect. | batch_08 |
| D-26 | `PlayerCharacterSetup.cs:115-116, 122, 125` | Legacy `Input.GetAxis` calls (`:115-116`). Gravity is scaled by `Time.deltaTime` twice (`:122` and `:125`). | batch_08 |
| D-27 | `UI\CodexDevice.cs:44, 52, 56, 60` | Legacy `Input` calls. | batch_09 |
| D-28 | `UI\StoryScreenInteraction.cs:56` | Legacy `Input` call. | batch_11 |
| D-29 | `UI\CodexController.cs:84, 118` | Lambda `+=` / `-=` mismatch, so the handler removed is not the handler added. | batch_09 |
| D-30 | `UI\DialogueUIController.cs:58, 62, 78, 82` | Lambda `+=` / `-=` mismatch (same pattern as D-29). | batch_10 |
| D-31 | `UI\PortraitManager.cs:93-94` | `StopCoroutine` is given a new iterator, which does not stop the running coroutine. | batch_11 |
| D-32 | `Utils\KeepWorldRotation.cs:10` | The file declares `FollowTransformFixed`. Prefabs `Player 1.prefab:716, 718` and `PlayerDuskLightingSetup.prefab:46, 48` reference the name `KeepWorldRotation`, a class-name mismatch. | batch_11 |
| D-33 | `ThirdPersonPlayerSetup.cs:2, 36, 54` | Unguarded `UnityEditor` and `AssetDatabase` use in a runtime folder. This is a player-build compile risk (not compiled in this session). | batch_09 |
| D-34 | `WalkCycleViewer.cs:9, 60` | Serialized `rotationSpeed` is passed by `ref` to `SmoothDampAngle` and is overwritten on each frame. | batch_12 |
| D-35 | `RitualSequence.cs:57, 69, 72` | Index can pass the end of the sequence when `requireSequence` is true. Reachability UNVERIFIED. | batch_08 |
| D-36 | `ScreenSequenceController.cs:240, 245` | `CompleteSequence` has no call site. | batch_08 |
| D-37 | `UI\TriglyphPuzzleController.cs:98-103` | The `#if !ENABLE_INPUT_SYSTEM` fallback is compiled out under the current input setting (see Section 4). | batch_11 |

### 6.2 VERIFIED risks

These were read directly in source, but the effect is conditional or depends on the runtime path.

| ID | Location | Risk | Evidence |
|---|---|---|---|
| R-01 | `Core\NPCController.cs:164-170` | `LookAt` calls `StopAllCoroutines()`, which also stops any `MoveTo` coroutine, and does not reset the animator speed. | batch_02 |
| R-02 | `Debug\DialogueDebugger.cs:21` | `OnValidate` writes `GameFlags` at edit time. | batch_03 |
| R-03 | `Core\ProjectorEffectController.cs:109` (`ExecuteAlways`, `:12`) | Edit-mode material write. | batch_08 |
| R-04 | Interaction interface contracts | `IInteractable.Interact(GameObject)` and `Interactable.Interact()` have different signatures. `InteractionPromptUI.cs:57` detects only `IInteractable`, so a component implementing only `Interactable` is not detected by the prompt. | batch_02 |
| R-05 | `Editor\SceneCleanup.cs:26-32` | `DestroyImmediate` on scene roots without confirmation. | batch_05 |
| R-06 | `Editor\ConsoleLogFilter.cs:17-20` (`InitializeOnLoad`, `:11`) | Replaces `Debug.unityLogger.logHandler` at editor load. | batch_04 |
| R-07 | `Editor\SetupInteractionUI.cs:16`, `Editor\MachinescaveUISetup.cs:18` | `FindAnyObjectByType<Canvas>` picks an arbitrary canvas. | batch_05 |
| R-08 | `Editor\QuickSceneSetup.cs:78`, `CreateEnvironmentScene.cs:154`, `CreateMinimalScene.cs:265`, `CreateSimplePlayableScene.cs:71` | Overwrite `GamplayScene.unity` without a prompt. | batch_04, batch_05 |
| R-09 | `Editor\SetupMalrikElenyaTestScene.cs:23, 36` | Overwrites an existing scene. | batch_05 |
| R-10 | `Editor\VelinorScreenSetupMenu.cs:243-256, 171, 175` | Destructive scene and object operations. | batch_05 |
| R-11 | `Editor\VelinorGameplaySceneSetup.cs:288-299` | Runtime `BobbingAnimation` is attached from an Editor setup class (`Start:294`, `Update:299`). | batch_05 |
| R-12 | `Editor\SetupVelinorGameplay.cs:133-139`, `Editor\VelinorGameplaySetup.cs:158-166` | String-named reflection on `CodexDevice` private fields. A rename breaks these silently. | batch_05 |
| R-13 | `Editor\SceneTestSetup.cs:94` and about 10 other Editor generators | `Shader.Find("Standard")` on a URP project (URP 17.4.0). Documented Unity behavior; not reproduced. | batch_05 |

### 6.3 Confirmed redundancies

These are recorded here as found. Section 7 lists the full set and the superseded systems.

| ID | Location | Note | Evidence |
|---|---|---|---|
| RD-01 | `Editor\LayerSetup.cs:64-65` | `ApplyModifiedProperties` and `ApplyModifiedPropertiesWithoutUndo` are called back to back. | batch_05 |
| RD-02 | `Interactions\GlyphSelectable.cs:73-79` | `Deselect` has no callers. Other `Deselect` methods (`Core\GlyphUI.cs:105`, `UI\CodexController.cs`, `UI\TriglyphPuzzleController.cs`) are different and are not affected. | batch_06 |
| RD-03 | `UI\TriglyphPuzzleController.cs:98-103` | Fallback input path that is compiled out (see D-37). | batch_11 |
| RD-04 | `PlayerController2D5.cs:325, 326-340, 407-429` | Overlapping interaction and logging logic. Listed in Section 9 as a hot path. | batch_08 |

### 6.4 SUSPECTED issues

Plausible from source reading. Not confirmed by trace, build, or run.

| ID | Location | Observation | Evidence |
|---|---|---|---|
| S-01 | `Core\SceneLayerManager.cs:110` | Suspected layer-handling issue. | batch_03 |
| S-02 | `Editor\CleanupMissingScripts.cs:44-47` | `DestroyImmediate` may be called on a null reference. | batch_04 |
| S-03 | `Editor\FixMachinesCaveScene.cs:87` | Same `DestroyImmediate`-on-null pattern as S-02. | batch_04 |
| S-04 | `Editor\FixBuildingPrefabScene.cs:228-234` | Suspected scene-cleanup issue. | batch_04 |
| S-05 | `Core\MemorySlot.cs:190-208` | Suspected logic issue in memory slot handling. | batch_02 |
| S-06 | `Core\GlyphVisualEffect.cs:44, 46` | Suspected handling of the unassigned renderer (see D-07). | batch_02 |
| S-07 | `Core\DialogueManager.cs:328, 396-398` | Suspected dialogue-state issue. | batch_01 |
| S-08 | `Core\Codex\MemoryCombineSystem.cs:212` | `SendMessage` with no receiver found. | batch_01 |
| S-09 | `UI\CodexDevice.cs:170-179` | Suspected handling in the device code. | batch_09 |
| S-10 | `Editor\VelinorSceneSetup.cs:92-94` | Suspected setup-order issue. | batch_05 |
| S-11 | `Editor\AssetPackManager.cs:452-485` | Suspected asset-pack handling issue. Single caller `SimplifiedMarketScene`. | batch_04 |
| S-12 | `Editor\ScriptDiagnostics.cs:26` | `Type.GetType` with a string name. | batch_03, batch_05 |

### 6.5 UNVERIFIED items

Could not be confirmed from evidence or source. The check needed is stated.

| ID | Location | Question | Check needed |
|---|---|---|---|
| U-01 | `Core\SaoriIntro.cs:59-61` | Behaviour at this location. | Read source and trace the caller. |
| U-02 | `Core\SceneDiaryEntry.cs:119-134` | Behaviour at this location. | Read source; confirm the diary path is live. |
| U-03 | `Core\StatManager.cs:131, 267` | Behaviour at these lines. | Read source and check callers. |
| U-04 | `Inventory\WorldItemPickup.cs:63` | Behaviour at this line. Separate from D-22. | Read source. |
| U-05 | `ThirdPersonPlayerSetup.cs:85` | Behaviour at this line. | Read source. |
| U-06 | `UI\CodexController.cs:642` | `Resources.Load("GlyphUI")`. No `GlyphUI` asset was found under `Assets\Resources`. | Search the full project, including non-Assets folders. |
| U-07 | `RitualSequence.cs` (D-35) | Whether the index overrun is reachable. | Play-mode or trace with `requireSequence` true. |
| U-08 | StarterAssets types (D-11 to D-14) | Whether the referenced types exist and whether the Editor scripts compile. | Build the project (not run in this session). |
| U-09 | `Editor\GlyphTextureImporter.cs:16-20` | Archived texture path. | Check the path on disk. |
| U-10 | `Editor\VelinorResourcesImporter.cs:27-28` | `Resources.Load` target. | Check the target on disk. |
| U-11 | `Editor\VerifyUISetup.cs:6` | Whether a guard prevents runtime execution. | Read the full file; check for `#if UNITY_EDITOR`. |
| U-12 | `UI\ScrollRectViewportFixer.cs:42, 68, 75` | Behaviour at these lines. | Read source and run in the Editor. |
| U-13 | `Persistence\SettingsManager.cs:117, 127` | Behaviour at these lines. | Read source; confirm settings path. |
| U-14 | `Interactions\NPCTrader.cs:69, 76-79` | Behaviour at these lines. | Read source and trace trade. |
| U-15 | `Interactions\CoatRackPlacer.cs:55` | Behaviour at this line. | Read source. |
| U-16 | `Editor\VelinorSceneSetup.cs:201, 213-217` | Behaviour at these lines. | Read source. |
| U-17 | `Editor\VelinorSceneSetup.cs` log coordinates (D-16) | Whether the logs are wrong or the code is. | Run the Editor tool on a scratch scene (not run here). |
| U-18 | InventoryManagerUI `OnEnable` delay (prior hypothesis) | Prior session reported a delay. | Profile `OnEnable` timing. |
| U-19 | `FindObjectsByType` cost (prior hypothesis) | Prior session reported high cost. | Profile per-frame and per-load call cost. |
| U-20 | `Resources.Load` not cached (prior hypothesis) | Prior session reported repeated loads. | Confirm call frequency and cache use. |

### 6.6 PRIOR-SESSION CLAIMS

These come from root documents (`VELINOR_ARCHITECTURE_AUDIT.md`, `RUNTIME_AUDIT_FINDINGS.md`, `UI_CANVAS_PREFAB_ANALYSIS.md`, `STARTUP_EFFICIENCY_ANALYSIS.md`) or the prior backup. Runtime behaviour is UNVERIFIED for all of them. Where a static check was possible, the result is stated.

| ID | Claim | Static check this session | Status |
|---|---|---|---|
| P-01 | `UI_Canvas` has a duplicate Codex Controller component (fileID 8162642960924858934). | fileID 8162642960924858934 is **not** present in `Assets\Prefabs\UI\UI_Canvas.prefab`. The claim does not match the file. | PRIOR-SESSION CLAIM, contradicted by file content. Needs owner review. |
| P-02 | `UI_Canvas` has a duplicate Dialogue Controller (fileID 7608024318407421233). | fileID 7608024318407421233 is present as a GameObject at `UI_Canvas.prefab:11690`. Whether it holds a `DialogueUIController` is UNVERIFIED. | PRIOR-SESSION CLAIM, partly consistent. |
| P-03 | AudioManager duplicate creation and an init race. | `Core\AudioManager.cs:99` contains `Destroy(this)`, consistent with duplicate handling. The race is UNVERIFIED. | PRIOR-SESSION CLAIM, UNVERIFIED runtime. |
| P-04 | MindLogManager persistence fails when it is a child of `UI_Canvas`. | `Management\MindLogManager.cs:33-41` has a root-only `DontDestroyOnLoad` guard with a warning at `:41`. The claim that it is a child of `UI_Canvas` is UNVERIFIED. | PRIOR-SESSION CLAIM, UNVERIFIED runtime. |
| P-05 | `DialogueUIController` and `NotificationPanelController` call `DontDestroyOnLoad` from child context and fail. | `UI\DialogueUIController.cs:129-137` and `UI\NotificationPanelController.cs:36-44` use the same root-only guard. The source does not support the claim. | PRIOR-SESSION CLAIM, contradicted by source guards. |
| P-06 | Inventory removal during init. | `Inventory\InventoryService.cs:160` logs "Cannot remove". The runtime cause is UNVERIFIED. | PRIOR-SESSION CLAIM, UNVERIFIED runtime. |
| P-07 | `RefreshAll` cascade in InventoryManagerUI. | `UI\InventoryManagerUI.cs:106-109` (calls `PopulateInitialTestItems`, `:149`), `:297` (`RefreshAll`), subscriptions at `:109, :183, :185`. The prior session said the cascade is not a loop. Cost UNMEASURED. | PRIOR-SESSION CLAIM, UNVERIFIED runtime. |
| P-08 | Diary and Mind Log overlap. | There is no `Scripts\Diary` folder. The three diary files are all in `Core`. Overlap is at the level of purpose notes only. | PRIOR-SESSION CLAIM, partly unverified. |

### 6.7 DEFERRED work

Recorded here and repeated in Section 12. Nothing in this group is to be fixed without owner direction.

| ID | Item | Reason |
|---|---|---|
| F-01 | Save-file persistence (`Persistence\SaveCoordinator.cs:129-132`). | Owner directive. |
| F-02 | `DevelopmentOverrides` is null in builds. | Dev-only by design. |
| F-03 | `OverworldMapUI` placeholder `FadeIn` and `FadeOut`. | Placeholder (batch_11). |
| F-04 | `UI\StoryScreenInteraction` TODO stubs. | Placeholder. |

## 7. Architectural Redundancy and Superseded Systems

### 7.1 Confirmed redundancies (source-level)

| ID | Location | Note |
|---|---|---|
| RD-01 | `Editor\LayerSetup.cs:64-65` | `ApplyModifiedProperties` and `ApplyModifiedPropertiesWithoutUndo` back to back. |
| RD-02 | `Interactions\GlyphSelectable.cs:73-79` | `Deselect` has no callers in the repo. Other `Deselect` methods are separate. |
| RD-03 | `UI\TriglyphPuzzleController.cs:98-103` | Compiled-out input fallback (D-37). |
| RD-04 | `PlayerController2D5.cs:325-340, 407-429` | Overlapping interaction and logging paths. |
| RD-05 | `Editor\SetupVelinorTestScene.cs:37, 387` | Redundant scene-building steps (confirmed in batch_05). |

### 7.2 Overlapping implementations (observed; each member needs per-script verification)

These groups were identified from names and purpose notes. Overlap is confirmed only where a RD or D item above is cited.

| Group | Members (Editor folder unless noted) | Status |
|---|---|---|
| Missing-script cleanup | `CleanupMissingScripts`, `CleanupSceneIssues`, `FixMachinesCaveScene` | Observed overlap. `CleanupSceneIssues.cs:59-74` recurses `GetComponentsInChildren` (VERIFIED NOTE, batch_04). `CleanupMissingScripts.cs:44-47` is SUSPECTED (S-02). |
| Player fix | `FixBuildingPrefabPlayer`, `FixMachinesCavePlayer`, `CleanupPlayerScripts`, `AddPlayerController` | Observed overlap. Shared StarterAssets issue (D-11 to D-14). `AddPlayerController` uses `GameObject.Find` by name (batch_04). |
| Isometric camera | `FixBuildingPrefabIsometric`, `DisableIsometricCameraRotation`, `FixPrefabsForInteraction` | Observed overlap. |
| VelinorSceneSetup | Root `Scripts\VelinorSceneSetup.cs` and `Editor\VelinorSceneSetup.cs` | Two classes share the type name `VelinorSceneSetup` (Editor version `:14` uses `NewScene` Single mode, VERIFIED RISK). Name collision risk. |
| Diagnostic canvas | `Editor\DiagnosticCanvas.cs` and `Editor\DiagnosticCanvas_v2.cs` | Two versions. `DiagnosticCanvas_v2` is added to scenes by `MachinescaveUISetup.cs:119`. |
| Scene generators | `CreateEnvironmentScene`, `CreateMinimalScene`, `CreateSimplePlayableScene`, `QuickSceneSetup`, `SetupVelinorGameplay`, `VelinorGameplaySetup`, `VelinorGameplaySceneSetup` | Several target `GamplayScene.unity` (D and R items). Overwrite behaviour is listed in 7.4. |
| Interaction prompts | `Core\InteractionPromptUI.cs`, `UI\InteractionPrompt.cs`, `UI\InteractionUI.cs` (singleton), `Interactions\PanelProximity.cs` | Observed overlap. `InteractionPromptUI.cs:57` detects only `IInteractable` (R-04). `NPCObject.cs:30` reads `InteractionUI.Instance?.ShowPrompt`, a null-propagation pattern on a Unity object (batch_02, F-02). |
| Scene transitions | `SceneTransitionManager.cs` (root), `Interactions\SceneTransitionController.cs`, `ProximityTransitionZone.cs` (root) | Observed overlap. Each starts or runs a fade-and-load. Per-script verification needed before any change. |
| Mind log and diary | `Management\MindLogManager.cs` and the three diary files in `Core` | Prior-session claim (P-08). Owner to confirm whether both are live. |
| MachinesCave UI wiring | `Editor\MachinesCaveUIWireup.cs` | Self-described deprecated. Performs no wiring (`:5-7, :13-17`, batch_05). Candidate for retirement after owner approval (Section 8). |

### 7.3 Editor-assembly components on scene objects

Some Editor-folder MonoBehaviours are added to scene objects. Their code is not part of the player build, so these objects show as Missing script in player builds (VERIFIED for the attachment sites below; build behaviour UNVERIFIED).

| Component | Added by | Evidence |
|---|---|---|
| `DiagnosticCanvas_v2` | `Editor\MachinescaveUISetup.cs:119` | batch_05 |
| `VerifyUISetup` | `Editor\MachinescaveUISetup.cs:126` | batch_05 |
| `BobbingAnimation` (runtime class declared in Editor folder) | `Editor\VelinorGameplaySceneSetup.cs:222` | batch_05 |

### 7.4 Destructive operations without confirmation

| Operation | Location | Evidence |
|---|---|---|
| Overwrites `GamplayScene.unity` without a prompt | `Editor\QuickSceneSetup.cs:78`; `Editor\CreateEnvironmentScene.cs:154`; `Editor\CreateMinimalScene.cs:265`; `Editor\CreateSimplePlayableScene.cs:71` | batch_04, batch_05 |
| Overwrites an existing scene | `Editor\SetupMalrikElenyaTestScene.cs:23, 36` | batch_05 |
| Overwrites a marketplace block | `Editor\CreateMarketplaceBlockA.cs:53` | batch_04 |
| `DestroyImmediate` on scene roots | `Editor\SceneCleanup.cs:26-32` | batch_05 |
| `AssetDatabase.DeleteAsset` on old scenes | `Editor\ScriptDiagnostics.cs:62-65` | batch_05 |
| Recursive folder delete for glyph prefabs | `Editor\Glyph3DPrefabCreator.cs:194-216` | batch_05 |

### 7.5 Reflection and shader notes

- String-named reflection on `CodexDevice` private fields: `Editor\SetupVelinorGameplay.cs:133-139` and `Editor\VelinorGameplaySetup.cs:158-166` (R-12). A rename breaks these silently.
- `Shader.Find("Standard")` appears in about 10 Editor generators in a URP project (URP 17.4.0). Examples: `Editor\SceneTestSetup.cs:94`, `Editor\VelinorGameplaySceneSetup.cs:85, 210, 239`. Documented Unity behaviour; not reproduced in this session.

### 7.6 Superseded or deprecated

- `Editor\MachinesCaveUIWireup.cs` is self-described as deprecated and performs no wiring (batch_05). Owner approval is required before any archival (Section 8).
- No other script was found in this session that is described as superseded in its own source.

## 8. Historical Editor utility archival candidates

Scope: the 86 entries in `hist_guids.txt` (SAFE ARCHIVAL CANDIDATE 24, NEEDS INVESTIGATION 43, RETAIN 19). GUIDs are the `.meta` GUIDs from that file. Callers (C) and serialized references (S) are heuristic index counts (see section 2 caveats); they are not proof of non-use. Automatic-execution findings come from the evidence batch named in brackets (for example [b05] = `evidence_batch_05.md`). Inventory counts are defect / risk / redundancy / suspected / unverified (d/r/rd/s/u).

Archival status: nothing in this section is archived, moved, or deleted. Every archival decision requires explicit owner approval. A SAFE class in `hist_guids.txt` is a candidate label only. Entry 73 (`Testing\MindLogInitializer.cs`) is labelled SAFE but has a `Start` auto-run and is held (see its row). No third-party scripts were seen in this list.

Test sets used in the Regression tests column:
- T-ED: Compile the Editor code. Search the class name and GUID across `Assets` (`.cs`, `.unity`, `.prefab`, `.asset`) and `ProjectSettings`. Run any menu item only on a scratch copy of the project.
- T-PB: The player build compiles, and no runtime code references the script.
- T-PL: Play-mode smoke test of the affected feature in each scene that uses it.
- T-AR: Load the scene with the component enabled and confirm the automatic behaviour is intended.

| # | Path (under Assets\Scripts) | .meta GUID | Class | Original purpose | Auto-run / attributes | C / S | Inv. d/r/rd/s/u [batch] | Regression tests | Recommended action |
|---|---|---|---|---|---|---|---|---|---|
| 1 | AnimationForceStart.cs | 96dda11d4871a1a4e9a6351f0854a6dc | NEED | Forces the Animator to the "Locomotion" state for a test or reference scene | Start (line 5), if attached [b01] | C0 / S1 | 0/0/0/0/0 [b01] | T-AR, T-PL | Investigate; no archival |
| 2 | CaveMachineEffectsOverlay.cs | 01f869980f6be624fb70c1443101dcfa | RETAIN | Adds pulse and shimmer components to two cave machines | ContextMenu "Setup Effect Overlays" (line 39) only [b01] | C0 / S31 | 0/0/0/0/0 [b01] | T-PL (MachinesCave scenes) | Retain |
| 3 | Core\GlyphTestingController.cs | ea7b92abe25e2204e960a7caf47e6af6 | NEED | Test harness that adds and removes hardcoded glyphs on CodexController | No automatic-execution line recorded in evidence [b02]; UNVERIFIED | C0 / S0 | 0/0/0/0/0 [b02] | T-AR, T-PL | Investigate; no archival |
| 4 | Core\SceneLayerManager.cs | 963f96c1bde26b7408696692d253eee1 | RETAIN | Organizes objects into depth layers; Velinor scene-setup menus | MenuItems at lines 133-164, user-invoked only [b03] | C1 / S0 | 1/0/0/0/0 [b03] | T-ED, T-PL | Retain |
| 5 | Data\DataLoadTest.cs | 9f088f0dc8663264bb9e7acb4e4d4855 | NEED | Checks that data folders and files can be found and lists them at startup | Start (line 6) when enabled in a scene [b03] | C0 / S0 | 0/0/0/0/0 [b03] | T-AR | Investigate; no archival |
| 6 | Debug\DialogueDebugger.cs | 395ee4853b0b88b49b54d1a7e17aa18e | RETAIN | Shows dialogue flags and syncs them into GameFlags | OnEnable (line 15); OnValidate (line 21) calls SyncFlagsToGameFlags [b03] | C0 / S20 | 0/1/0/0/0 [b03] | T-PL (dialogue scenes) | Retain |
| 7 | Debug\PositionChangeDetector.cs | 9277f403a0845c54da455644de77b5ea | NEED | Logs a stack trace when the object's position changes | Start (line 13) and Update (line 21) [b03] | C0 / S0 | 0/1/0/0/0 [b03] | T-AR | Investigate; no archival |
| 8 | Editor\AddPlayerController.cs | 5d988fa89dfd96b41b311f95c7befbe4 | NEED | Adds a player controller to the open scene and wires the camera | MenuItem (line 7), user-invoked only [b03] | C0 / S0 | 0/0/0/0/0 [b03] | T-ED | Investigate; no archival |
| 9 | Editor\AddSimpleMovement.cs | 579e1cac2877adf42a442edb0d1b6acb | SAFE | Adds a CharacterController and movement to the "Player" object | MenuItem (line 6), user-invoked only [b04] | C0 / S0 | 0/0/0/0/0 [b04] | T-ED | Candidate; owner approval and T-ED required; not archived |
| 10 | Editor\AssetPackManager.cs | 78fc423070e02be42bb29046a7cdcdb2 | RETAIN | Catalogs and places marketplace asset-pack items | None (static class called from other code) [b04] | C1 / S0 | 0/1/0/0/0 [b04] | T-ED, T-PL | Retain |
| 11 | Editor\CameraDebugSetup.cs | 944ffef22b6fa204b9907bf55ddc9376 | SAFE | Debug menu items for camera configuration and scene info | MenuItems at lines 15, 55, 103 [b04] | C0 / S0 | 0/0/0/0/0 [b04] | T-ED | Candidate; owner approval and T-ED required; not archived |
| 12 | Editor\CharacterBoneControllerEditor.cs | cb3768ee3a4b51c49b56988a657f40dc | RETAIN | Custom Inspector for CharacterBoneController | CustomEditor (line 8) binds automatically to the component inspector [b04] | C0 / S0 | 0/0/0/0/0 [b04] | T-ED (Inspector opens) | Retain |
| 13 | Editor\CleanupMissingScripts.cs | c77b3e0e4f5a51a43b60515590e4a161 | SAFE | Removes missing-script components from the active scene | MenuItem (line 12), user-invoked; public static RemoveMissingScripts (line 13) [b04] | C1 / S0 | 1/0/0/0/0 [b04] | T-ED; check the one caller file (heuristic) first | Candidate; owner approval and T-ED required; not archived |
| 14 | Editor\CleanupPlayerScripts.cs | 52e65a5c9cd54564ebad101feb3a7d18 | SAFE | Removes old StarterAssets scripts from the Player object | MenuItem (line 10), user-invoked only [b04] | C0 / S0 | 1/0/0/0/0 [b04] | T-ED | Candidate; owner approval and T-ED required; not archived |
| 15 | Editor\CleanupSceneIssues.cs | 9dc16d5b881f430428fd920ee21c2b04 | SAFE | Removes missing-script components and duplicate AudioListeners | MenuItem (line 10), user-invoked only [b04] | C0 / S0 | 0/0/0/0/0 [b04] | T-ED | Candidate; owner approval and T-ED required; not archived |
| 16 | Editor\ConsoleLogFilter.cs | 18d86c5c904770a4dade64ed378b77b8 | NEED | Replaces the global log handler to drop specific AssetManager warnings | InitializeOnLoad (line 11); static constructor runs on every editor load and domain reload [b04] | C0 / S0 | 0/1/0/0/0 [b04] | T-ED (editor load), confirm the filter is still wanted | Investigate; no archival |
| 17 | Editor\CreateEnvironmentScene.cs | 821d3ce18393f9d4fbb984b9a4bbf42a | SAFE | Creates a fresh environment scene | MenuItem (line 9), user-invoked only [b04] | C0 / S0 | 0/1/0/0/0 [b04] | T-ED; scene output check | Candidate; owner approval and T-ED required; not archived |
| 18 | Editor\CreateMarketplaceBlockA.cs | 93c9642695626ee418321fe23d9a03bd | SAFE | Creates a new marketplace scene (Block A) | MenuItem (line 10), user-invoked only [b04] | C0 / S0 | 0/1/0/0/0 [b04] | T-ED; scene output check | Candidate; owner approval and T-ED required; not archived |
| 19 | Editor\CreateMinimalScene.cs | de2506d3965ce284fb5a5c06ccb0f1ca | SAFE | Creates a minimal test scene | MenuItem (line 11), user-invoked only [b04] | C0 / S0 | 0/1/0/0/0 [b04] | T-ED | Candidate; owner approval and T-ED required; not archived |
| 20 | Editor\CreatePlayerFromScratch.cs | 894016818f652fd49acb2ac4751ca8fb | SAFE | Destroys any existing "Player" and builds a clean player | MenuItem (line 15), user-invoked only [b04] | C0 / S0 | 0/0/0/0/0 [b04] | T-ED | Candidate; owner approval and T-ED required; not archived |
| 21 | Editor\CreateSimplePlayableScene.cs | 03aed9cd9be40d74993cb9d61b0945a2 | SAFE | Creates a basic playable test scene | MenuItem (line 8), user-invoked only [b04] | C0 / S0 | 0/1/0/0/0 [b04] | T-ED | Candidate; owner approval and T-ED required; not archived |
| 22 | Editor\CreateURPCaveScenes.cs | 1eed790b48fb80d49965b920e887b56a | SAFE | Creates three MachinesCave scenes and saves them | MenuItem (line 21), user-invoked only [b04] | C0 / S0 | 0/0/0/0/0 [b04] | T-ED; check saved scene paths | Candidate; owner approval and T-ED required; not archived |
| 23 | Editor\DiagnosePlayerMismatch.cs | ee9184f928e06124595e3a2e5ce9003b | SAFE | Prints Player hierarchy and CharacterController values | MenuItem (line 10), user-invoked only [b04] | C0 / S0 | 0/0/0/0/0 [b04] | T-ED | Candidate; owner approval and T-ED required; not archived |
| 24 | Editor\DiagnosticCanvas.cs | 957e4fe279525df47bffff94833b3f77 | NEED | MonoBehaviour that logs Canvas and child panel state | Start (line 6) if attached; no attributes [b04] | C0 / S0 | 0/0/0/0/0 [b04] | T-AR; check the Editor-assembly component is not attached to any scene | Investigate; no archival |
| 25 | Editor\DiagnosticCanvas_v2.cs | f7da4e6c28b35f3449e419f119af6797 | RETAIN | Extended Canvas diagnostic MonoBehaviour | Awake (line 6) and Start (line 11) log if attached [b04] | C1 / S0 | 0/0/0/0/0 [b04] | T-PB (Editor-assembly component in a scene shows Missing script; see section 7) | Retain for now; the classification conflicts with the Editor-folder placement (section 7) |
| 26 | Editor\DisableIsometricCameraRotation.cs | 2431ac9ecaba71a428017303057027bf | SAFE | Sets the Player's LookSensitivity to 0 | MenuItem (line 10), user-invoked only [b04] | C0 / S0 | 0/0/0/0/0 [b04] | T-ED | Candidate; owner approval and T-ED required; not archived |
| 27 | Editor\FixBuildingPrefabIsometric.cs | 4d0d5019596a1a34bbed94d3504977e1 | SAFE | Sets the Main Camera to orthographic isometric | MenuItem (line 10), user-invoked only [b04] | C0 / S0 | 0/0/0/0/0 [b04] | T-ED | Candidate; owner approval and T-ED required; not archived |
| 28 | Editor\FixBuildingPrefabPlayer.cs | 7673cff14b1b91f4ab65f351a0f52b41 | SAFE | Re-enables and configures Player components | MenuItem (line 19), user-invoked only [b04] | C0 / S0 | 0/0/0/0/0 [b04] | T-ED | Candidate; owner approval and T-ED required; not archived |
| 29 | Editor\FixBuildingPrefabScene.cs | ea744c847017be845b7a13b6c99e8b31 | SAFE | Repairs the BuildingPrefab scene (removes StarterAssets scripts) | MenuItem (line 16), user-invoked only [b04] | C0 / S0 | 2/1/0/0/0 [b04] | T-ED; section 6 verified defects D-11 to D-14 (StarterAssets references) | Candidate; owner approval and T-ED required; not archived |

| 30 | Editor\FixMachinesCavePlayer.cs | 501f17fabdad6da479dc11118c80d928 | SAFE | Verifies and creates Player components for the MachinesCave scene | ContextMenu "Fix Player GameObject" (line 10) only [b04] | C0 / S0 | 1/1/0/0/0 [b04] | T-ED; section 6 StarterAssets reference finding (FixMachinesCavePlayer.cs:53-56) | Candidate; owner approval and T-ED required; not archived |
| 31 | Editor\FixMachinesCaveScene.cs | 5e65dcd95df536442806c25e58f5b826 | SAFE | Repairs the MachinesCave scene in four steps (removes stale objects and missing scripts) | MenuItem (line 12), user-invoked only [b04] | C0 / S0 | 2/1/0/0/0 [b04] | T-ED; destructive steps must be reviewed before any run (section 6) | Candidate; owner approval and T-ED required; not archived |
| 32 | Editor\FixPlayerCapsuleAlignment.cs | 3246fdeb6da73784aae899eb3360b8a7 | SAFE | Resets Player CharacterController center and child transforms | MenuItem (line 10), user-invoked only [b04] | C0 / S0 | 0/0/0/0/0 [b04] | T-ED | Candidate; owner approval and T-ED required; not archived |
| 33 | Editor\FixPrefabsForInteraction.cs | af8d6245da847d74c92feeefe1752baa | SAFE | Edits the Player and SaoriNPC prefabs (camera look and interaction setup) | MenuItem (line 14), user-invoked only [b04] | C0 / S0 | 0/0/0/0/0 [b04] | T-ED; check prefab diffs on a scratch copy | Candidate; owner approval and T-ED required; not archived |
| 34 | Editor\Glyph3DSetup.cs | 6eeb99a8ef7d42147b88e0be44e7d1e1 | RETAIN | Wrapper that runs the 2D glyph sprite prefab creation | MenuItem "Window/Velinor/Setup 2D Glyphs (Complete)" (line 11), user-invoked only [b05] | C0 / S0 | 0/0/0/0/0 [b05] | T-ED; glyph prefab output check | Retain |
| 35 | Editor\GlyphTextureImporter.cs | bd40cd3cdb7fcf54eb61745bf42017c5 | NEED | Applies import settings to five glyph PNGs by path | MenuItem (line 11), user-invoked only [b05] | C0 / S0 | 0/0/0/0/1 [b05] | T-ED; texture references UNVERIFIED (section 6, U-series) | Investigate; no archival |
| 36 | Editor\LayerSetup.cs | add5719780497904a94889dcfcf6d52c | RETAIN | Creates the Background, Midground, Foreground, and Effects layers in TagManager | MenuItem (line 19); EditorApplication.delayCall to VerifyLayers (line 69) runs after the action [b05] | C0 / S0 | 0/0/1/0/0 [b05] | T-ED; confirm layer indices unchanged in TagManager | Retain; redundant back-to-back ApplyModifiedProperties (section 7) |
| 37 | Editor\MachinesCaveUIWireup.cs | 9b64b726e3ea0754daefdb3706a4f586 | SAFE | Logs that MachinesCave UI controllers auto-wire themselves; performs no wiring | MenuItem (line 10), user-invoked only [b05] | C0 / S0 | 0/0/1/0/0 [b05] | T-ED; check no tooling depends on its menu path | Candidate; owner approval and T-ED required; not archived |
| 38 | Editor\NPCDialogueDriverEditor.cs | c5e4a1aaf0ca9c140889f10e676a21a6 | RETAIN | Custom Inspector for NPCDialogueDriver, including a debug button | CustomEditor (line 7), applied when the Inspector displays the component [b05] | C0 / S0 | 1/0/0/0/0 [b05] | T-ED (Inspector opens on an NPC) | Retain |
| 39 | Editor\SceneCleanup.cs | e5f28fd55cf14cb48933af4521d40683 | NEED | Destroys every root GameObject in the active Marketplace scene | MenuItem "Velinor/Scene Setup/Clear Everything" (line 13), user-invoked only [b05] | C0 / S0 | 0/1/0/0/1 [b05] | T-ED; destructive, test only on a scratch copy | Investigate; no archival; add confirmation before any use |
| 40 | Editor\VelinorResourcesImporter.cs | 162869e8d711f334491b4a6c5cdf06ac | NEED | Forces reimport of Assets/Resources/Dialogue and Data | MenuItems at lines 6 and 22 [b05] | C0 / S0 | 0/0/0/0/1 [b05] | T-ED; check Resources load after reimport | Investigate; no archival |
| 41 | Editor\ScriptDiagnostics.cs | cecd8cd3ab5665145b7e10f5a693d80a | NEED | Diagnostic menus that check type names, force recompile, and delete old scene files | MenuItems at lines 9, 41, 49 [b05] | C0 / S0 | 0/1/0/1/0 [b05] | T-ED; deletion path (AssetDatabase.DeleteAsset) must not run without review | Investigate; no archival |
| 42 | Editor\SetupInteractionUI.cs | f3a522a21188e714c968d98752cd3ab0 | NEED | Adds an InteractionPromptUI text element under the scene's first Canvas | MenuItem (line 10), user-invoked only [b05] | C0 / S0 | 0/1/0/0/0 [b05] | T-ED; overlap with other prompt implementations (section 7) | Investigate; no archival |
| 43 | Editor\SceneTestSetup.cs | 3a34c87e124980d4e9b31d5828854da7 | NEED | Adds visual debugging test objects to the active scene | MenuItem (line 19), user-invoked only [b05] | C0 / S0 | 0/1/0/0/0 [b05] | T-ED | Investigate; no archival |
| 44 | Editor\SetupMachinesCave00Ambient.cs | c5d52452b0ad8b54b9100fa8e5c53624 | NEED | Creates an AmbientManager object with AudioSources for MachinesCave_00 | MenuItem (line 10), user-invoked only [b05] | C0 / S0 | 0/0/0/0/0 [b05] | T-ED; audio check in MachinesCave_00 | Investigate; no archival |
| 45 | Editor\MachinescaveUISetup.cs | 241e880e3dcb3c948a39e08dd900490c | NEED | Creates Codex, Diary, and Notification UI objects and attaches controllers | MenuItem "Tools/Setup MachinesCave UI" (line 12), user-invoked only [b05] | C0 / S0 | 0/2/0/1/0 [b05] | T-ED; adds DiagnosticCanvas_v2 and VerifyUISetup (Editor-assembly components, section 7) | Investigate; no archival |
| 46 | Editor\QuickSceneSetup.cs | 374db513b708dca438c6ed17285b43c5 | NEED | Creates a player, ground, NPC, and camera scene saved as GamplayScene.unity | MenuItem "Velinor/Quick Test Scene" (line 8), user-invoked only [b05] | C0 / S0 | 0/2/1/0/0 [b05] | T-ED; overwrites GamplayScene.unity without prompt (section 7) | Investigate; no archival |
| 47 | Editor\SetupPlayerTestScene.cs | e8be6dc0efdaf274cbb3841e919b7a16 | NEED | Opens MachinesCave_01 and PlayerTest, saves PlayerTest, closes MachinesCave_01 | MenuItem (line 14), user-invoked only [b05] | C0 / S0 | 2/0/0/0/0 [b05] | T-ED; section 6 defect (opens nonexistent paths, SetupPlayerTestScene.cs:18-19) | Investigate; no archival |
| 48 | Editor\SetupVelinorGameplay.cs | 5bc3e405cc53119418e1056037fc25ed | NEED | "CLEAN SETUP" that creates a new gameplay scene with a third-person player | MenuItem (line 12), user-invoked only [b05] | C0 / S0 | 0/2/1/0/0 [b05] | T-ED; reflection on CodexDevice private fields (section 7) | Investigate; no archival |
| 49 | Editor\Glyph3DPrefabCreator.cs | db21a6a79d54ae84db2d595958218b40 | RETAIN | Creates 2D glyph sprite prefabs and data assets from textures | MenuItems at lines 29 (create) and 194 (clear), user-invoked only [b05] | C1 / S0 | 0/3/0/0/1 [b05] | T-ED, T-PL (glyph prefabs); clear action has no confirmation (section 7) | Retain |
| 50 | Editor\VelinorGameplaySetup.cs | b26425c57f3a8bd4084a2680dbd45a4f | NEED | Builds a third-person gameplay scene and a Title scene | MenuItems at lines 12 and 213, user-invoked only [b05] | C0 / S0 | 0/2/0/0/0 [b05] | T-ED | Investigate; no archival |
| 51 | Editor\VelinorGameplaySceneSetup.cs | eb89e251616de3041af04d7da12ab0b2 | NEED | Rebuilds the gameplay scene (NPC_Tala, pedestal, ground, prompt canvas) | MenuItem (line 10); runtime BobbingAnimation Start (line 294) and Update (line 299) [b05] | C0 / S0 | 1/2/0/0/0 [b05] | T-ED, T-PL (bobbing objects) | Investigate; no archival |
| 52 | Editor\PopulateMarketScene.cs | 763f91a5203b19c4d8937abe59788261 | NEED | Populates the Marketplace scene with models and a player character | MenuItems at lines 20 and 345, user-invoked only [b05] | C0 / S0 | 1/2/0/1/0 [b05] | T-ED; cleanup names do not match created objects (section 6) | Investigate; no archival |
| 53 | Editor\SetupMalrikElenyaTestScene.cs | 453118ca2bf286245adf5950bd5a9275 | NEED | Creates a test scene with Malrik and Elenya NPCs | MenuItem (line 10), user-invoked only [b05] | C0 / S0 | 0/3/0/1/0 [b05] | T-ED; saves over MalrikElenyaTestScene.unity without prompt | Investigate; no archival |
| 54 | Editor\SetupVelinorTestScene.cs | 36f0f40c8b29d8b4f92e07660290bdfc | NEED | Creates a simple test scene with one NPC and saves VelinorTestScene.unity | MenuItem (line 10), user-invoked only [b05] | C0 / S0 | 0/1/2/1/1 [b05] | T-ED | Investigate; no archival |
| 55 | Editor\SimplifiedMarketScene.cs | d7d2cde2eb3241b43a8800f9735d1faa | NEED | Populates the Marketplace scene with a spatial grid of stalls and props | MenuItems at lines 35, 41, and 188 (Validate All Assets) [b05] | C0 / S0 | 1/3/0/1/0 [b05] | T-ED; section 6 finding D-18 (SimplifiedMarketScene.cs:32-33), asset existence not checked | Investigate; no archival |
| 56 | Editor\VelinorSceneSetup.cs | 42f225cf194362540a15357249bde0ff | NEED | Creates a quick-start test scene with an NPC, pedestal, and CodexManager placeholder | MenuItem "Velinor/Setup Quick Start Scene" (line 10), user-invoked only [b05] | C1 / S0 | 1/2/0/2/1 [b05] | T-ED; log coordinates do not match code (section 6); overlaps root VelinorSceneSetup (section 7) | Investigate; no archival |
| 57 | Editor\VelinorScreenSetupMenu.cs | e1e99a9ea7914934595bb01fa083ab36 | NEED | Creates or configures screen-sequence and projector-interaction objects | MenuItems at lines 13, 165, 218, 226, user-invoked only [b06] | C0 / S0 | 0/2/0/0/0 [b06] | T-ED, T-PL (screen sequence) | Investigate; no archival |
| 58 | Editor\VerifyUISetup.cs | 467b7aa46b692eb45ba27eba6d6917a9 | NEED | Counts or verifies Canvas objects for UI setup | Start (line 6) runs when a component of this type is active in a scene; no Editor-only guard seen in the reviewed lines [b06] | C1 / S0 | 0/0/0/0/1 [b06] | T-AR (is any scene holding this component?); T-PB | Investigate; no archival; Start auto-run must be confirmed |

| 59 | Examples\CharacterControlDemo.cs | f6855f87c130b504ab96f4314f073a01 | NEED | Demo character controller with legacy input handling and an on-screen debug overlay | Start (line 33) and Update (line 49) when attached [b06] | C0 / S0 | 1/0/1/2/1 [b06] | T-PL; legacy Input calls (section 4); blink toggle does not change state (section 6) | Investigate; no archival |
| 60 | MachinesCaveSceneSetup.cs | a75fa1e0b87860146916505467dd0739 | NEED | Runtime scene setup for the machines cave: lighting, background, machine layout, and wires | Start (lines 33-35) when attached [b07] | C0 / S0 | 0/3/1/1/0 [b07] | T-AR, T-PL (MachinesCave scenes) | Investigate; no archival |
| 61 | MainMenu.cs | f1f35449dcc392c4eb8c4cac1eb65f33 | NEED | Main menu button handler that loads the next scene (SceneManager.LoadScene) | Button callback only [b07] | C0 / S1 | 0/1/0/1/0 [b07] | T-PL (title flow) | Investigate; no archival |
| 62 | Management\LoadingOptimizer.cs | 7ecba2a8551c2a2468301f9cc551b5e0 | RETAIN | Static helper that raises loading priority and upload budgets during scene transitions | Called from scene transition code, no auto-run [b07] | C1 / S0 | 0/1/0/0/0 [b07] | T-PL (scene transitions) | Retain |
| 63 | Management\TalasRoomLightingSetup.cs | 9218b41f9a3429e41b3c0aa9fd6c8d12 | RETAIN | Runtime lighting and glow-sprite setup for the Talas room | Start (lines 23-27) when attached [b07] | C0 / S1 | 0/1/0/0/0 [b07] | T-PL (Talas room) | Retain |
| 64 | Persistence\DevelopmentOverrides.cs | b9ea7d6695efe4244803b552d119a7f6 | NEED | ScriptableObject of development-only flags that bypass profile requirements and grant items or flags | None; read by three runtime callers [b07] | C4 / S1 | 0/0/1/0/0 [b07] | T-PB (null in builds is dev-only by design, section 12); DEFERRED-related | Investigate; do NOT archive (active callers) |
| 65 | Persistence\Editor\TitleScreenSetupTool.cs | 2dc41b3ebee2b954b853020fdc85266c | NEED | Editor menu tool that creates title-screen overlay and manager objects in the open scene | MenuItem (line 10), user-invoked only [b07] | C0 / S0 | 0/1/1/0/0 [b07] | T-ED | Investigate; no archival |
| 66 | Persistence\PersistenceBootstrap.cs | 5e3299787a8d9a640ac04341fd16ed9a | NEED | Editor-only bootstrap that ensures persistence managers exist in the open scene | Initialize at startup, UNITY_EDITOR only [b07] | C0 / S0 | 1/1/0/0/0 [b07] | T-ED, T-PB (confirm no player-build dependency) | Investigate; no archival |
| 67 | ProjectorEffectController.cs | cc5d82307e3440e4985aabc44ad2f1a5 | RETAIN | Drives the visual effect of the triglyph projector (beam material colour and timing) | ExecuteAlways (line 12); Awake (44), OnEnable (49), Update (77) [b08] | C1 / S3 | 0/1/0/1/0 [b08] | T-PL (triglyph projector) | Retain |
| 68 | ProximityTransitionZone.cs | c897a89189b2ccf40baf609d38b23c6f | RETAIN | Trigger zone that starts a scene transition on player entry and sets the static spawn ID | Editor OnValidate; Awake (40); Update (137) [b08] | C1 / S33 | 0/3/0/0/0 [b08] | T-PL (every transition); FindWithTag per frame at line 141 (section 9) | Retain |
| 69 | SimpleMachinesCaveSetup.cs | bb22fa90079c9784ca2f4ada92bd61e7 | NEED | Setup helper that builds a machines-cave layout at runtime (main light, background quad) | Start (line 17) when setupOnStart is true (default) [b09] | C0 / S0 | 0/0/0/3/0 [b09] | T-AR, T-PB; Shader.Find at line 89 | Investigate; no archival |
| 70 | Testing\ManualMemoryTestInitializer.cs | f3d2e0f31398bf147885d0e576f0f34a | SAFE | Manual test loader that populates test memory fragments into a MemoryGridUI | No automatic execution found [b09] | C0 / S0 | 0/0/1/0/1 [b09] | T-PB, T-ED | Candidate; owner approval and T-ED required; not archived |
| 71 | Testing\MemoryFragmentTestSetup.cs | 0c73861ae32a3e64aab60ceea86b48c7 | NEED | Test setup that initializes memory fragments for the codex test UI | One caller; automatic execution UNVERIFIED [b09] | C1 / S0 | 0/0/1/0/1 [b09] | T-AR, T-PB | Investigate; no archival |
| 72 | Testing\MemoryGridController.cs | b8fb19e32302d2f46a8a78344728c288 | RETAIN | Test controller that populates the MemoryGridUI from MindLogManager and manages grid state | OnEnable (25), Start (31), editor OnDestroy (37-54) [b09] | C4 / S1 | 0/1/0/1/0 [b09] | T-PL (Codex / Mind Log view) | Retain |
| 73 | Testing\MindLogInitializer.cs | 8373cee57af87794eaf6c8aa4f439055 | SAFE (HELD) | Loads assigned MemoryFragments into MindLogManager on scene start | Start (line 17) auto-run, conditional, default true (lines 15, 17, 33, 42) [b09] | C0 / S0 | 0/1/0/0/0 [b09] | T-AR (mandatory before any action); T-PL | HELD: the file is labelled SAFE but has an automatic Start run. Not a candidate until the owner confirms the auto-run is intended |
| 74 | Testing\SaoriMemorySetup.cs | 4ddb93d31ea7bdc4686ede1e28edd8a2 | NEED | Creates a "Saori" memory log entry at scene start for testing | Start (line 17) when autoCreateOnStart is true (default) [b09] | C0 / S0 | 0/0/1/0/0 [b09] | T-AR, T-PL | Investigate; no archival |
| 75 | Testing\SimpleTestLoader.cs | 582519c74dbda7d4db7914b4fb38c9c0 | SAFE | Test loader for memory fragments with hardcoded test data | No automatic execution found [b09] | C0 / S0 | 0/0/1/0/0 [b09] | T-PB, T-ED | Candidate; owner approval and T-ED required; not archived |
| 76 | ThirdPersonPlayerSetup.cs | 8451f0a966d7f3741ae93ae3b40d128a | RETAIN | Editor-style setup that builds a third-person player and camera with a ground plane | ContextMenu (line 30), user-invoked only [b09] | C0 / S11 | 1/0/0/0/1 [b09] | T-PB (unguarded UnityEditor and AssetDatabase at lines 2, 36, 54, section 6); T-PL | Retain; player-build compile risk (section 6) |
| 77 | UI\CodexViewController.cs | a257635e52dc61d48b8a25751d615c22 | RETAIN | Controller for the Codex / Mind Log view: memory grid, expanded view, test setup, MindLogPersistence container | Bootstrap at lines 88-98 (AddComponent at 93-94) [b10] | C10 / S1 | 0/2/1/1/0 [b10] | T-PL (Codex view); T-AR for bootstrap | Retain |
| 78 | UI\DestructionTracker.cs | f467c6afda8710241a204321a8872d05 | NEED | Diagnostic that warns when a GameObject is destroyed while its scene is loaded during play | OnDestroy (lines 11-17) [b10] | C0 / S0 | 0/0/0/1/0 [b10] | T-PL; diagnostic only | Investigate; no archival |
| 79 | UI\InteractionPrompt.cs | 88755958b32a8424580e61cfa3b77050 | NEED | Prompt text plus CanvasGroup show/hide for an interaction hint | Start (lines 12-29) [b10] | C4 / S0 | 0/0/0/1/0 [b10] | T-PL; overlap with other prompt implementations (section 7) | Investigate; no archival |
| 80 | UI\InventoryManagerUI.cs | 69b811d184a70674eaa9f1ef15cbddaa | RETAIN | Inventory panel controller: toggle input, open and close, item list refresh, test items | Setup at lines 88-109 [b10] | C0 / S1 | 0/2/1/0/1 [b10] | T-PL (inventory); legacy Input (section 4) | Retain |
| 81 | UI\RectTransformTracker.cs | cef767be869e95749b22136c9b718cd6 | NEED | Diagnostic that watches a RectTransform and logs the stack trace of the first few changes | LateUpdate logging [b11] | C0 / S0 | 0/0/0/0/0 [b11] | T-PL (diagnostic only) | Investigate; no archival |
| 82 | UI\ScrollRectViewportFixer.cs | 9d9f8a7006c49334b9a49cb64c835c16 | NEED | Adds a Viewport child to a ScrollRect and reparents its content | Awake (lines 12-78) [b11] | C0 / S0 | 0/0/0/0/1 [b11] | T-PL (scroll views); T-AR | Investigate; no archival |
| 83 | UI\StatDisplayUI.cs | a48de55824fdec94b93c15c34a20aa7c | NEED | Debug overlay that displays stats text on a runtime-created canvas | Start (line 9), Update (line 43) [b11] | C2 / S2 | 0/2/0/0/0 [b11] | T-PL | Investigate; no archival |
| 84 | VelinorSceneSetup.cs (root) | 917b890847f940047bb91fc30e934aa8 | NEED | Editor-style helper exposed as ContextMenu actions that create a Player object with CharacterController, PlayerCharacterSetup, and UMA child | ContextMenu only [b12] | C1 / S0 | 0/4/0/1/1 [b12] | T-ED; overlaps Editor\VelinorSceneSetup.cs (section 7) | Investigate; no archival |
| 85 | WalkCycleViewer.cs | d002c7d6464886e41be284c1ceca0363 | NEED | WASD walk controller that rotates toward input, moves a CharacterController, sets the Animator "Speed" parameter | Awake (lines 15-27), Update (lines 30-33) [b12] | C0 / S1 | 1/1/0/0/0 [b12] | T-PL; rotationSpeed overwrite (section 6, WalkCycleViewer.cs:9, 60) | Investigate; no archival |
| 86 | Utils\PlayerBodyCustomizer.cs | 8f08a4ecb868d9548a2e03617921485d | RETAIN | Applies skin and cloth colours and head-height thresholds to SkinnedMeshRenderer material slots via MaterialPropertyBlocks | ExecuteInEditMode (line 5), OnEnable, OnValidate [b12] | C0 / S1 | 0/1/0/0/2 [b12] | T-PL (character appearance); T-ED (edit-mode behaviour) | Retain |

### 8.1 Counts

| Historical class | Count | Notes |
|---|---|---|
| SAFE ARCHIVAL CANDIDATE (label in `hist_guids.txt`) | 24 | 23 candidates plus row 73 (held). |
| NEEDS INVESTIGATION | 43 | Not archival-eligible. |
| RETAIN | 19 | Required for current gameplay, development, maintenance, or Editor functionality. |
| Total | 86 | Matches `hist_guids.txt`. |

### 8.2 Held and excluded entries

- **Row 73, `Testing\MindLogInitializer.cs`** (labelled SAFE): HELD. It has a conditional `Start` auto-run (lines 15, 17, 33, 42 per the evidence). It must be re-checked for intended runtime behaviour before any archival approval.
- **Row 64, `DevelopmentOverrides`** (4 callers): must not be archived. It is referenced by current code.
- Filename-based or date-based reasoning was not used for any row.

### 8.3 Archival status

No archival has been recommended for any NEEDS INVESTIGATION item. The 23 SAFE candidates (excluding held row 73) are rows 9, 11, 13, 14, 15, 17-23, 26-33, 37, 70, and 75. Each requires explicit owner approval and T-ED. Rows 70 and 75 also require T-PB.

### 8.4 Recommended archival order (only if the owner approves)

1. **Phase 1, Editor-only candidates (21 rows):** rows 9, 11, 13, 14, 15, 17-23, 26-33, 37. Apply T-ED to each row before any archival. Archive in small batches, one commit per batch, with a rollback path. Re-run T-ED after each batch.
2. **Phase 2, Testing runtime loaders (2 rows):** rows 70 and 75. Apply T-ED and T-PB. These are the only SAFE rows with a runtime location, so they follow Phase 1.
3. **Held:** row 73 (MindLogInitializer). Do not archive until the owner confirms that the `Start` auto-run is intended or removes it from the scene.
4. **Not recommended now:** all 43 NEEDS INVESTIGATION rows. Investigate each row's callers and serialized references first, using T-AR where a component is attached to a scene.

No file has been moved, renamed, or deleted. All of the above is a proposal.

## 9. Performance Concerns and Required Measurements

No performance measurements were taken. Every item below is a source-level observation. Frequency and cost are UNVERIFIED until a Unity Profiler capture is made (see 9.2). Line references were re-checked against source this session unless marked otherwise.

### 9.1 Hot-path patterns

| # | Location | Pattern | Observed frequency | Source and status |
|---|---|---|---|---|
| P-01 | `ProximityTransitionZone.cs:141` | `GameObject.FindWithTag("Player")` inside `Update()` | Every frame while the player is inside the zone (`if (!playerInside \|\| transitionTriggered) return;` at :130). | VERIFIED in source this session. Also batch_08 `VERIFIED RISK`. Caching the reference would remove the per-frame search. |
| P-02 | `PlayerController2D5.cs:316-340` | `Input.GetKeyDown(KeyCode.G)` then `Physics.OverlapSphere(transform.position, 3.0f)`, followed by a `Debug.Log` for each collider found and each `IInteractable` check | Per press of G. The per-collider log lines (:330, :334, :340) run once for each collider in range. | VERIFIED in source this session. Batch_08 F-19 DEFERRED. Impact not measured. |
| P-03 | `PlayerController2D5.cs:222, 256` | `Physics.OverlapSphere` (3D), using `colRadius` | Per interaction check. The enclosing function and its call rate were not re-read this session. | VERIFIED call sites. Frequency UNVERIFIED. Batch_08 F-19 DEFERRED. |
| P-04 | `Core\VelinorPlayerController.cs:338` | `Physics.OverlapSphere` with radius 3.0 | Not re-read this session. | Heuristic index. UNVERIFIED frequency. |
| P-05 | `ProjectorInteractionController.cs:418` | `Resources.Load<MindLogAsset>(assetPath)` inside `AddMindLog` (declared near :405) | Once per Mind Log addition. Not per frame. | VERIFIED in source this session. Batch_08 (line 181 and F-31) cites the same line. Batch_08 F-31 DEFERRED. Caching not verified. |
| P-06 | `ProjectorInteractionController.cs:114, 118` | `Input.GetKeyDown(KeyCode.E)` inside `Update()` | Every frame. | VERIFIED in source this session. Legacy Input API (see section 4 and D-series in section 6). |
| P-07 | `Core\NPCDialogueDriver.cs:221, 242, 253` | `Resources.Load` | Dialogue-driven. Frequency UNVERIFIED. | Heuristic index with line match. Caching not verified. |
| P-08 | `Core\NPCDialogueDriver.cs:312` | `Physics.OverlapSphere` | Not re-read this session. | Heuristic index. UNVERIFIED frequency. |
| P-09 | `UI\CodexController.cs:149, 176, 212, 218, 301` | `GameObject.Find` | Codex open or refresh paths. Frequency UNVERIFIED. | Heuristic index with line match. |
| P-10 | `UI\CodexController.cs:642` | `Resources.Load("GlyphUI")` | Not re-read this session. | Heuristic index. See U-06 (no `GlyphUI` asset found under `Assets\Resources`). |
| P-11 | `Core\AudioManager.cs:173-180` | `Resources.Load`, guarded by null checks | Frequency UNVERIFIED. | Heuristic index. The null guards reduce repeated loads only if the result is kept. |
| P-12 | `Core\DialogueManager.cs:154, 835, 1021` | `GameObject.Find` | Frequency UNVERIFIED. | Heuristic index with line match. |
| P-13 | `Core\DialogueManager.cs:992` | `Resources.Load` | Frequency UNVERIFIED. | Heuristic index. |
| P-14 | `Core\GlyphPickup.cs:123` | `FindAnyObjectByType<NPCDialogueDriver>()` | Per pickup. Also a correctness risk (D-series, section 6). | VERIFIED defect in section 6. Performance UNVERIFIED. |
| P-15 | `UI\MindLogPersistence.cs:55, 133, 159` | `GameObject.Find("UI_Canvas/CodexPanel")` | Frequency UNVERIFIED. | Heuristic index with line match. |
| P-16 | `Core\PlayerActionHandler.cs:19` | `FindAnyObjectByType<PlayerController2D5>()` | Once in setup, if called from `Awake` or `Start`. | VERIFIED in `evidence_batch_03.md` (F-01) and the purpose list. The enclosing function was not re-read this session. |

### 9.2 Measurements required before any performance change

Run each measurement in a development build and in the Editor play mode, on the target hardware, with Deep Profile enabled for the first measurement set only.

1. **CPU Timeline for P-01:** stand in a `ProximityTransitionZone` and capture 60 seconds. Record the `GameObject.FindWithTag` sample time and its call count per frame.
2. **CPU Timeline for P-02 and P-03:** press G (and the movement and interaction path) in a crowded scene. Record `Physics.OverlapSphere` self-time, `Debug.Log` self-time, and GC allocations per press. Count log lines per press.
3. **CPU Timeline and Memory Profiler for P-05 and P-07 to P-13:** trigger the Mind Log addition, dialogue, and codex flows. Record each `Resources.Load` call count, self-time, and GC allocation. Check whether the loaded assets stay resident after the call.
4. **Find-family census:** capture a Deep Profile of one 60-second session. Count `GameObject.Find`, `FindWithTag`, and `FindAnyObjectByType` calls per frame and per scene load. Compare against the raw pattern counts in section 4.
5. **Input path check (P-06):** confirm that the legacy `Input.GetKeyDown` calls throw in a player build, as section 4 expects. Record any exception and its frame.
6. **Scene load time:** measure `SceneTransitionManager` load time for the scenes entered through the transition zones. Record the time from the transition start to the first rendered frame.

Results must be attached to the ticket with the build number, scene, hardware, and Unity version (6000.4.11f1).

## 10. Prioritized Minimal-Change Recommendations

Principles: keep Velinor's custom architecture (for example MachineShimmer, MachineOverload, and CharacterSnapshotShadow, per the prior-session restrictions). Do not rewrite systems to conventional Unity patterns. Make the smallest change that fixes a verified defect. Measure before any performance change (section 9.2). Each item needs an owner ticket before work starts.

| Priority | Item | Scope | Change type | Owner decision needed? |
|---|---|---|---|---|
| 1 | Input API mismatch. Legacy `Input.Get*` calls are reached while `activeInputHandler` is 1 (New Input System only, `ProjectSettings.asset:792`). Affected sites include `ProjectorInteractionController.cs:114, 118`, `PlayerController2D5.cs:316`, `PlayerCharacterSetup.cs:115-116, 122, 125`, `UI\CodexDevice.cs:44, 52, 56, 60`, and `UI\StoryScreenInteraction.cs:56`. | Input | Replace each call with the New Input System equivalent already used by neighbouring code, or record the owner's choice to keep legacy input and change the setting. | Yes: choose one input path. |
| 2 | Runtime exceptions that repeat each frame or on every call: `MachineShimmer.cs` (early return leaves `materialInstances` null, `Update` throws each frame); `Inventory\WorldItemPickup.cs:49` (unguarded dereference); `RitualSequence.cs:57, 69, 72` (index past end when `requireSequence` is true). | Null and bounds guards | Add the missing guard at the site listed in section 6. | No. |
| 3 | Dialogue correctness: `Core\DialogueManager.cs:580-594` (remnant effects computed and not applied), `:673-685` (`x=y` path does not call `GameFlags.Set`), `:712-719` (placeholder names not replaced). | Dialogue | Apply the computed effect; call `GameFlags.Set` on the `x=y` path; replace placeholders. Dialogue progression is a core behaviour, so test each path first. | Yes: confirm the intended behaviour of the remnant effects. |
| 4 | Event subscription pairs: `UI\CodexController.cs:84, 118` and `UI\DialogueUIController.cs:58-82` (lambda `+=`/`-=` mismatch, so the `-=` does not remove the handler). `UI\PortraitManager.cs:93-94` (`StopCoroutine` called with a new iterator). | UI | Store each delegate or coroutine handle in a field, then use the same reference for `+=`/`-=` and `StopCoroutine`. | No. |
| 5 | Editor code in the runtime folder: `ThirdPersonPlayerSetup.cs:2, 36, 54` (unguarded `UnityEditor` and `AssetDatabase`). Player-build compile risk, UNVERIFIED because no build was run. | Build | Wrap the editor-only code in `#if UNITY_EDITOR` or move it to an Editor folder. | No. |
| 6 | Persistent-scene wiring: `Core\GlyphPickup.cs:123-124` (`FindAnyObjectByType<NPCDialogueDriver>` picks an arbitrary driver); `Core\NPCObject.cs:30, 39` (prompt says G, code reads E). | Interaction | Use the intended driver reference and align the prompt text with the key read. | Yes: confirm the key. |
| 7 | Scene and Editor tooling overlap (section 7). Start with the confirmed redundancy RD items, such as `Editor\LayerSetup.cs`. Remove or archive only with owner approval and tests (section 8). | Editor | Consolidate one tool per task, after the owner names the surviving tool. | Yes. |
| 8 | Hot-path cost (section 9). `ProximityTransitionZone.cs:141` `FindWithTag` every frame while inside the zone. | Performance | Measure first (section 9.2). If confirmed, cache the reference. | No, after measurement. |
| 9 | Deferred persistence (section 12.2). | Save | No change until the owner lifts the deferral. | Yes. |

Items not recommended: generic rewrites of custom effects, replacing `CharacterSnapshotShadow` or `MachineShimmer` with standard approaches, and changing dialogue or narrative progression outside a ticket.

## 11. Regression and Acceptance Tests

Each test is run in the Editor play mode and in a development build. Record the Console output and the scene, Unity version (6000.4.11f1), and commit. Acceptance means no new exceptions and the stated behaviour holds. No test in this report has been run.

| Defect class (section 6) | Test | Acceptance criterion |
|---|---|---|
| Input API mismatch (priority 1) | Press each bound key in every affected scene with the chosen input path. | Each action fires once. No `InvalidOperationException` in the Console. |
| Null and bounds guards (priority 2) | Force the null or out-of-range condition: remove the target object, or set `requireSequence` true with an empty list. | No exception. The guarded branch logs or returns. |
| Dialogue correctness (priority 3) | Run each affected dialogue path: remnant effect, `x=y` flag, and a line with a name placeholder. Check `GameFlags` after each. | Flag values match the dialogue file. Placeholders are replaced. Dialogue progression is unchanged in the scene-level smoke test. |
| Event pairs (priority 4) | Open and close the Codex and dialogue panels 20 times. Count the callbacks per action. | Each action fires once per open. No duplicate or stale callbacks. The portrait coroutine stops on request. |
| Editor code in runtime (priority 5) | Build the player target with the Editor folder excluded from the build. | The build compiles. No `UnityEditor` reference is found in runtime assemblies. |
| Persistent-scene wiring (priority 6) | Enter the affected interaction, check the prompt text against the key read. | Prompt text and key match. The correct driver responds. |
| Scene and Editor overlap (priority 7) | After any consolidation, run T-ED for each removed or merged tool, and T-PL for each affected scene. | Compile succeeds. Each affected scene loads and its gameplay smoke test passes. |
| Hot-path change (priority 8) | Repeat the section 9.2 measurements before and after the change. | Measured reduction in the captured metric. No change in behaviour (T-PL). |

### 11.1 Archival candidates (section 8)

| Test set | Applies to | Pass criterion |
|---|---|---|
| T-ED | Every SAFE and NEEDS INVESTIGATION row before any action | The Editor code compiles. A search for the class name and GUID across `Assets` (`.cs`, `.unity`, `.prefab`, `.asset`) and `ProjectSettings` finds no reference except the file itself. Any menu item is run only on a scratch copy. |
| T-PB | Rows 70 and 75 (Testing runtime loaders) | The player build compiles and no runtime code references the script. |
| T-PL | Any row that has a scene or prefab attachment | The affected scene loads and its smoke test passes after the change. |
| T-AR | Any row with an automatic run (row 73, and NEEDS INVESTIGATION rows with `Start` or `Update`) | The owner confirms the automatic behaviour is intended, from a scene load with the component enabled. |

Archival of any row requires all of its listed test sets to pass and written owner approval.

## 12. Contractor Handoff Guidance

### 12.1 Read first

1. Section 0 (scope and confidence legend) and section 1 (executive findings).
2. Section 6 (verified defects, risks, and hypotheses). Check each item against its evidence batch before you rely on it.
3. Section 2 (inventory) for the file you will touch, then section 3 (dependencies) and section 5 (gameplay and UI architecture).
4. Section 7 (redundancies) and section 8 (archival candidates). Do not act on section 8 without owner approval.
5. Section 9 (performance). Measure first.

The evidence batch files (`evidence_batch_01.md` to `evidence_batch_12.md`) and the manifest are working files held outside this report. Ask the owner for access before you start. This report does not reproduce them in full.

### 12.2 Deferred work (not to be started without a ticket)

| ID | Item | Owner status |
|---|---|---|
| F-01 | Save-file persistence. `Persistence\SaveCoordinator.cs:129-132` is a codex restore placeholder. | Deferred per owner directive. Save functionality is intentionally deferred. Mind Log and Diary persistent storage is a design decision, not a technical requirement. |
| F-02 | `Persistence\DevelopmentOverrides.cs` is null in builds. | Dev-only by design. Do not treat the null as a defect. |
| F-03 | `OverworldMapUI` `FadeIn` and `FadeOut` are placeholders. | Deferred. |
| F-04 | `UI\StoryScreenInteraction.cs` TODO stubs. | Deferred. |

### 12.3 Restrictions

1. Do not modify any file without a ticket. This report is read-only guidance.
2. Do not archive, move, rename, or delete any script without explicit owner approval and the tests in section 11.1.
3. Do not rewrite custom functional systems to conform to conventional Unity architecture. Refactor only with measured or clearly functional benefit.
4. Do not delete a legacy script until its dependencies and replacement are verified. Provide the evidence.
5. Do not propose performance changes from estimates. Use the Profiler (section 9.2) and report before and after values.
6. Preserve core gameplay: dialogue progression and gating, scene transitions and player spawning, UI responsiveness, and custom animation and effect systems.
7. Stay within your assignment. A scene-transition change does not authorise changes to dialogue. A save change does not authorise changes to narrative progression. An interaction-UI change does not authorise changes to interaction gating.
8. Do not make permanent save implementation mandatory. Implement it only if the owner approves design.

### 12.4 Prior-session handoff issues (PRIOR-SESSION CLAIM, not re-verified)

These come from the prior backup report. Each needs confirmation against current source before work starts.

| Issue | Prior claim | Status in this report |
|---|---|---|
| #1 Scene transition redundancy | `SceneTransitionController` should migrate into `SceneTransitionManager` before deletion. | Observed overlap (section 7). Not verified as a migration. |
| #2 Interaction prompt dual implementations | `InteractionUI` and related prompt classes overlap. | Observed overlap (section 7). Verify each class. |
| #3 Diary vs Mind Log consolidation | The two systems overlap. A design decision is needed before architecture changes. | Prior-session claim. Design decision for the owner. |
| #4 Mind Log persistence | Mind Log persistence depends on the issue #3 decision. | Deferred (F-01). |
| #5 Save Coordinator incomplete restoration | Restore is incomplete. | Verified placeholder at `SaveCoordinator.cs:129-132`. Persistence work is deferred (F-01). |
| #6 `FindAnyObjectByType` runtime cost | Runtime object discovery is a cost. | Source sites are listed in section 9. Cost not measured. |

### 12.5 Open questions for the owner

1. Origin of the untracked file `Velinor-Unity\Audit-VelinorScripts.ps1`. Is it required, and should it be committed or removed?
2. Origin of the untracked file `Velinor-Unity\Assets\Prefabs\UI\SceneManager.prefab`. Is it required?
3. Is the `Testing\MindLogInitializer.cs` automatic `Start` run intended? This controls row 73.
4. Which input path is the project standard: the New Input System only (current `activeInputHandler` 1), or legacy input? This decides priority 1 in section 10.
5. Which of the remnant dialogue effects are intended (priority 3)?
6. The manifest line total (44,766) does not match the inventory physical line total (44,498). Which total is authoritative?
7. The `FullyReviewed` status in `AUDIT_MANIFEST_UNIFIED_274.csv` is superseded by the verification in the evidence files. Should the manifest be updated, and by whom?
8. Diary vs Mind Log decision (prior issue #3).
9. Unverified runtime claims (section 6.6): can a play-mode or build run confirm or reject them on the target machine?

### 12.6 Out of scope

StarterAssets and UMA licensing is not covered by this report. Third-party code was not reviewed for licence terms. Confirm licensing with the owner separately.





