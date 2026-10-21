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
