# Phase 1 execution ledger

Plan: docs/superpowers/plans/2026-10-20-phase1-combat.md
Baseline source: 4dcd85cab567772c79c50b9c97ea344f4abe1583; working tree initially clean.
Execution branch: phase1-combat in the real project, retaining the existing imported Unity cache.
Authorization: user requests full implementation, testing, deployment and ZIP now. Existing private Git destination and My Workspace authorization remain in force.
Task 1: baseline test execution running; no product source changed yet.

Task 1: baseline Unity EditMode 4/4 and PlayMode 7/7 passed. Pure rules gained data-defined roster/unlocks/costs/weights after task review; 19 standalone NUnit cases pass. Actual Unity EditMode 23/23 passes.
Task 2/3: GameSession, weapon/damage/projectile adapters, enemy pool/navigation/state machine, boss attacks, recovery pickup and HUD implemented. Actual Unity PlayMode 17/17 passes, including seven retained foundation tests and ten combat integrations.
Ruling: manual reload uses R in addition to automatic empty-magazine reload. This makes the requested reload behavior directly accessible and testable.

Task review fixed two runtime defects with observed RED/GREEN Unity tests: projectile initial overlaps and navigation to a legal pilot position inside the inflated navigation clearance. Sweeps now start at the pilot center and check initial overlaps; blocked grid destinations resolve to the nearest walkable cell. PlayMode 19/19 passed, EditMode 23/23 passed, no skipped tests.
Task 4: preparing first actual Phase 1 Web export; local and deployed runtime acceptance remain pending.

Task 4: actual Unity Web export b88087a8456c455baa95ae6435a4148b succeeded from f2923d417a02e0fbd720e99bfeac1b9270969f9c. Chrome155.0.8059.85 and Edge155.0.4283.62 each passed11 local checks, including genuine enemy-caused defeat/restart and held-fire focus safety. No final failed requests or console/page errors.
A recurring Edge fallback-compression request abort was reproduced with CDP, then eliminated by correct native gzip/MIME HTTP headers for the same bytes. Diagnostic records are retained. The local server now verifies gzip magic and supplies correct Content-Encoding and the underlying wasm/js MIME type. Unity fallback remains enabled for compatible static hosts.
Task 5: publishing verified export to the existing authorized static service; remote full mission checks remain pending.

Deployment integrity caught Git EOL conversion in exported index.html. Added a scoped .gitattributes rule to preserve all WebPreview bytes. Restart remote browser acceptance after republishing the identical Unity build. No game source or runtime assertion changed.

October 21, 2026: user requested moving development to a 2025 MacBook Air. Prepared complete source handoff, native Mac launcher and continuation instructions. Pending Phase 1 work is recorded in MAC_HANDOFF.md; no complete deployed playthrough or Mac runtime verification is claimed.

## October 22, 2026: final Mac execution and closeout

Recovered the full tracked phase1-combat source on this Mac from the private GitHub repository. The official Apple silicon Unity 6000.3.26f1 editor, Web Build Support and Unity Personal license are working; Unity regenerated the local package cache. Phase 0 source and tests stayed in place.

A real native Chrome tab switch on an earlier export exposed a focus bug: the arena continued and the pilot took damage while the tab was hidden. Added the Web template blur/visibility callbacks and SceneEntry.PauseFromBrowser, with a PlayMode regression. Source commit 949ede2da1f6a9d16aa1ab09e496f774c0fd5926 first fixed the pause. A further review found that DesktopInput.Suspend gated held fire and dodge but not a stale held movement vector. A new EditMode test reproduced that failure; MovementReleaseGate fixed it in final game-source commit 3b59328cd4c4663adad0c519119bc11420d62795. The test went red, then green. No Phase 2 or mobile code was added.

Fresh actual Mac Unity results after the final change: EditMode 24 passed, 0 failed, 0 skipped, 0 inconclusive; PlayMode 20 passed, 0 failed, 0 skipped, 0 inconclusive. Ran Prepare, EditMode, PlayMode and Web through BuildScripts/run-unity.sh with UNITY_EDITOR set to /Applications/Unity/Unity-6000.3.26f1/Unity.app/Contents/MacOS/Unity and OUTPOST_SOURCE_COMMIT set to the final game-source commit. The final Web export passed BuildScripts/validate-export.mjs. Build ID c76a2eedb02c4f4b9cc78e967f7671d4; timestamp 2026-10-21T18:38:46.7948800Z.

Published the exact tested export to the existing Render Static Site through web-preview commit 14cb025a751bb16ff6d390cac239db090b3663b7. Live deploy dep-dbcgdonavr4c73cik5u0, service srv-dbbtkeafngtc73a58nsg. All six served files and the root index match the local Unity export. The final deployed Chrome run passed 12 checks, including two input-driven complete ten-wave missions (446.935 and 432.928 seconds), all enemy types, Core Warden arcs/pulses/summons/enrage, Overdrive, victory once each, replay, enemy-caused defeat/restart, both weapons, reload, dodge and pause. No gameplay soft lock, duplicate victory, browser console error, page exception, failed request or HTTP asset error occurred.

Native Chrome focus was checked separately because the automated minimize probe kept document.hasFocus true on this Mac. A real tab click while CUA held D for 1200 ms paused the final deployed game. On return, Resume advanced wave spawning and enemy damage while the pilot stayed in place and ammo remained 30/30; held movement did not resume. No synthetic blur was counted.

Across 175 final deployed samples, mean reported frame time was 16.667 ms; p95 of sampled frame-time p95 values was 19 ms. Peak Unity managed heap 2.734 MiB, Chrome JS heap 75.311 MiB, WebAssembly heap 66.5 MiB. Six Chrome WebGL INVALID_ENUM warnings and three optional URP shader log messages remained nonfatal and are disclosed in PHASE1_ACCEPTANCE.md. A custom local gzip server caused request aborts; a plain static local server passed 10 checks on the identical export, and Render had zero request failures.

Phase 1 PC combat acceptance passed. The final report, native focus captures, test XML/logs, asset manifest and verified source ZIP are included in the handoff deliverables.

## December 1 readiness closure

Current branch phase1-readiness-closure, based on exact Phase 1 head 8e0ee20. Existing unaccepted Phase 2 head ddda047 preserved. Native fullscreen rejection recovery implemented; maintained real-tab held-input test replaces the unreliable minimize probe. Actual fresh Mac Unity: EditMode 24/0/0/0 and PlayMode 20/0/0/0 passed/failed/skipped/inconclusive. New build 3a334c17a2654af8b929964ca8351845 from 2a93753. All seven local HTTP assets and root match export. Two local real-input 1920x1080 missions passed, 425.607/431.856 seconds, each 99 spawns/99 kills, seven Overdrives and one victory. Fresh focus passed. Independent read-only code review found no blocking code findings. Subsequent work is QA tooling and documentation, not game logic. Current gate details and blockers are in PHASE1_CLOSURE_RESULTS.md. No unconditional completion claim while Windows or final deployment checks remain unverified.

User unlocked the Mac and final deployed checks resumed. Strengthened native fullscreen denial/windowed movement+fire/retry passed at 1920x1080. Actual pickup healed 93 to 100 after correcting only the QA input route around cover; initial defeat attempt retained. Actual dodge evaded nearby Skitter windup at full health. Two deployed missions passed: 422.405/406.349 seconds, 100/99 then 99/99 spawns/kills, one legitimate surviving-summon cleanup in run 1, seven Overdrives and one victory each, every boss attack/enrage. Real tab focus held-input safety passed; zero console errors/page exceptions/failed requests/HTTP errors. Post-run asset/root verification matched export again. Only three Windows execution/performance gates remain open. Product source/export unchanged; final evidence update is documentation-only.

## December 7 delivery finalization

Resumed from remote closure head 83cf377. Preserved the duplicate local documentation commit on closure-local-history-20261207 before aligning this checkout with the authoritative remote branch. Existing Phase 2 c3d964 and preview 0112a9 remain untouched. The live deployment remains the tested 8d54bed preview. All 183 tracked runtime Assets/Packages/ProjectSettings files still match compiled source 2a93753; no game code or template changed, so no new Unity export or gameplay rerun is required. Fresh HTTP comparison covers all seven export files and root. The 14 Node tool tests, one scratch route regression and two Python privacy tests passed separately from retained Unity 24/20 results. No Windows executor or VM is available; three required Windows gates remain Unverified. Finalization refreshes the stale pre-unlock report and packages, includes completed live mission/focus/fullscreen/pickup/dodge evidence and failed input-route attempt, sanitizes publication copies with provenance, and verifies archives against the final Git tree/export/reviewed inventory. Exact final package identities are recorded in the external receipt and verification report. No Phase 1 approval, Phase 2 acceptance or mobile work is claimed.
