# Project Outpost — Phase 2 acceptance matrix

Review date: November 9, 2026. The **implemented** column reflects code inspection, not executed gameplay.

| Gate | Implementation | Acceptance status | Evidence / limitation |
| --- | --- | --- | --- |
| Phase 0/1 retained | Existing baseline preserved on separate branch | BLOCKED | Must rerun Unity regression suites |
| Profile and rewards | Added models and reward ledger | BLOCKED | New tests written, not executed |
| Browser-local save and recovery | Added file backend, backup, Web auto-sync option | BLOCKED | No IndexedDB reload/browser tests |
| Burst Carbine | Added weapon asset, burst rounds, ammo/interval rules | BLOCKED | Not compiled or playtested |
| Weapon purchase and loadout | Added Home Loadout and store transactions | BLOCKED | No live UI execution |
| Upgrade selection after 3/6/9 | Added WaveProgression selection and modifier state | BLOCKED | No actual wave playthrough |
| UI, settings and tutorial | Added functional code paths | BLOCKED | Layout and accessibility unverified |
| Audio and effects | Added procedural audio/settings and camera feedback | BLOCKED | Browser audio unverified; placeholder art remains |
| EditMode tests | 10 new Phase 2 tests | BLOCKED | Unity not available; zero new executions |
| PlayMode regression | Phase 1 tests isolated from profile writes | BLOCKED | Unity not available |
| Unity Web export | No new export | BLOCKED | Unity editor/Web module unavailable |
| Render deployment | Accepted Phase 1 preview left untouched | BLOCKED | No verified Phase 2 build to publish |
| Two input-driven 10-wave sessions | Not performed | BLOCKED | Requires deployed new build |
| Windows Chrome/Edge and 1080p profiling | Not performed | BLOCKED | Requires Windows browsers and runtime |
| ZIP checksum and all-project manifest | GitHub branch archive downloadable from authenticated GitHub | BLOCKED | Generated archive not locally hashed/audited |

## Acceptance ruling
**PHASE 2 NOT ACCEPTED.** No unavailable test has been marked PASS. Do not initiate Phase 3 or replace the Phase 1 preview on these results.

## Source and rollback
- Development branch: `phase2-browser-vertical-slice`.
- Rollback baseline: `phase1-combat` @ `8e0ee20acecf8cf4013f76b059c55bba32bb6f3f`.
- Render Static Site: `https://outpost-pc-preview.onrender.com/` (existing Phase 1 content).
