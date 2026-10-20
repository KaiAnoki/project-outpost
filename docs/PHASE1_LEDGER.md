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
