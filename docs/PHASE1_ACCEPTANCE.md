# Phase 1 acceptance evidence

Status: implementation and Unity verification complete; browser/deployment verification in progress. Do not treat this as a Phase 1 completion claim.

Source baseline 4dcd85cab567772c79c50b9c97ea344f4abe1583 passed Unity EditMode 4/4 and PlayMode 7/7 again before implementation.

Implemented systems: data-defined rifle/scatter and enemies, health/damage/dodge invulnerability, Overdrive, swept and overlap-tested pooled projectiles, pooled obstacle-aware enemies, deterministic data-defined waves, boss attacks/enrage, recovery pickup, combat HUD, victory/defeat/replay and focus-safe input.

Observed Unity results: EditMode 23 passed, 0 failed, 0 skipped. PlayMode 19 passed, 0 failed, 0 skipped. New regressions reproduced and fixed projectile initial overlaps and navigation toward a pilot hugging cover. Red and green artifacts are under evidence/phase1.

First actual Web export: build b88087a8456c455baa95ae6435a4148b, source f2923d417a02e0fbd720e99bfeac1b9270969f9c, timestamp 2026-10-20T22:26:57.9822321Z. Unity build process exited 0. Browser harness corrections do not change the Unity game source.

Observed since the first export: Windows local Chrome and Edge each passed 11 combat checks with zero failed requests or console/page errors. The export is live on Render; all six remote files matched local SHA-256 after publication was repaired to preserve exact bytes. Current preview commit 565ad6f2bb19653ccd32c5a890f37ae9f38d6d60, deploy dep-dbbuqh5pkucs73bo7pdg. Pending: two complete deployed input-driven playthroughs, final remote browser acceptance and sustained frame-time/memory observations. The user requested transfer to a 2025 MacBook Air; see MAC_HANDOFF.md. No Mac runtime check is claimed. Phase 2 has not started.
