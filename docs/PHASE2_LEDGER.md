# Project Outpost — Phase 2 execution ledger

Updated November 9, 2026. This document describes *work actually committed*, not full gameplay acceptance.

## Source identity and isolation
- Original protected baseline: `phase1-combat` @ `8e0ee20acecf8cf4013f76b059c55bba32bb6f3f`.
- New development branch: `phase2-browser-vertical-slice`.
- Unity editor required for acceptance: `6000.3.26f1`.
- Existing Render static preview: `https://outpost-pc-preview.onrender.com/`. **Not overwritten.**
- Source modifications are confined to the development branch.

## Checkpoint A — progression and browser-local storage (implemented; Unity gate blocked)
- Added `PlayerProfile`, `RewardService`, `SaveService`, `ISaveBackend`, and `ProfileStore`.
- Persisted fields include credits, XP, level, owned/equipped weapons, pilot color, settings, and immutable run reward receipts.
- Mission rewards use blueprint score and credits formulas and a documented XP formula: `20 × clearedWaves + 2 × basicKills + 5 × heavyKills + (100 if bossDefeated)`.
- Profile changes copy/validate before committing. Award receipts reject repeated run IDs; write failure does not change in-memory state.
- Web template enables `autoSyncPersistentDataPath: true` for Unity Web persistent-path writes. **Actual IndexedDB sync and reload durability remain untested**; a successful file write is not treated as proof of persistent storage.
- Added isolated unit cases for fresh profiles, rewards, duplicates, write failure, corruption recovery, and transactions.

## Checkpoint B — loadouts and upgrades (implemented; Unity gate blocked)
- Added configurable Burst Carbine definition and asset (three-round bursts, 14 damage each, 0.75-second trigger interval, 24-round magazine, 1.6-second reload).
- Loadout selection maps exactly two owned weapons into the existing `WeaponController`.
- Integrated upgrade selection after waves 3, 6 and 9 into authoritative `WaveProgression`; `WaveDirector` still owns spawns.
- Added six data-driven temporary upgrades with deterministic seeded offers, stat multipliers, and health bonus.
- Added tests for burst magazine behavior, deterministic upgrade offers, modifier stacking/reset, and countdown suspension.
- Preserved the Phase 1 boss test helper by selecting upgrades at the mandatory wave gates.

## Checkpoint C — interfaces and presentation (partially implemented; Unity gate blocked)
- Home now contains mission, loadout, settings, and tutorial screens; HUD contains upgrades, results breakdown, and help.
- Local settings include audio levels, HUD font scaling, aim response, reduced effects, high contrast, and shake suppression.
- Updated simple synthesized combat audio, damage camera feedback, pilot colors, and visual palette control.
- Existing procedural arena meshes and placeholder enemies remain. Professional-quality art, broad audio coverage, comprehensive accessibility testing, and balancing are **not yet accepted**.

## Checkpoint D — Web build and Render acceptance (blocked)
- Unity `6000.3.26f1`, Web Build Support, and Windows Chrome/Edge are not available in this execution environment.
- No fresh Unity Web export was produced and no new files were deployed to Render.
- No Phase 2 runtime, PlayMode, 10-wave, persistence, performance, or browser acceptance test is claimed passing.
- The accepted Phase 1 Render deployment remains the rollback reference. It must not be treated as Phase 2 evidence.

## Test and static-analysis record
- Compared the Phase 2 development branch to accepted Phase 1.
- A lexical delimiter review identified an unmatched namespace brace in `WeaponController.cs`; it was repaired.
- Static checks do not prove Unity compilation, package compatibility, or gameplay behavior.
- A new EditMode test suite contains 10 assertions/groups; all are **unexecuted** pending Unity.
- Historical Phase 1 24/24 EditMode and 20/20 PlayMode pass counts must not be reported as Phase 2 test results.

## Known risks and follow-up gates
- Verify `JsonUtility` long/list serialization, save file synchronization, backup recovery, and browser-origin persistence.
- Verify actual burst cadence and no late/duplicate shots across pause, switching, and reload.
- Test UI scaling and input focus, boss combat, Replay, and reward accounting with real gameplay.
- Verify render size, compression, WebGPU/WebGL compatibility, audio policy, 1080p FPS, and storage behavior in Windows Chrome and Edge.
- Carry forward the Mac focus harness, local gzip request aborts, optional URP diagnostics, and evidence-manifest findings from Phase 1.
- No mobile or LAN implementation is authorized in Phase 2.

**Current overall status: PARTIAL IMPLEMENTATION / NOT ACCEPTED.** The source branch can be reviewed; compilation and deployment are blocked.
