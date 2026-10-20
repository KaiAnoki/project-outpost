# Phase 1 combat implementation plan

> Use subagent-driven-development for the isolated pure-rule task and review; execute tightly coupled runtime integration in this checkout.

Goal: finish and verify the ten-wave PC browser combat mission described by docs/PHASE1_REQUEST.md.
Architecture: deterministic C# rule models, Unity runtime adapters, bounded pools and existing scene/input/camera foundations.
Tech: Unity 6000.3.26f1, URP 17.3.0, Input System 1.20.1, Test Framework 1.6.0, existing Render Static Site.
Spec: docs/superpowers/specs/2026-10-20-phase1-combat-design.md.

Constraints: preserve Phase 0; keep statistics in data; no paid/backend/mobile/Phase 2 work. User explicitly requests immediate implementation, build and deployment, so no additional design approval is required.

Review focus: held input across focus; pooled stale identities; cover navigation; simultaneous boss/player death; replay subscriptions and object leaks. Pin these in unit/integration/browser checks.

- [ ] Task 1: record baseline Unity suites and source state. Implement and test pure HealthModel, WeaponCycle, OverdriveState, WavePlan and WaveProgression with exact spec values, unique IDs, caps and terminal-event boundaries. Run failing checks first, then full rule/EditMode suite.
- [ ] Task 2: create data definitions and Unity combat adapters. Extend PlayerCommand/DesktopInput safely; reuse movement, scene and camera. Add damage, projectile/enemy pools, obstacle navigation and telegraphed attacks. Integration tests must exercise real collisions, navigation, dying enemies and replay cleanup.
- [ ] Task 3: integrate WaveDirector/GameSession, boss attacks, recovery pickup, HUD/results, pause, defeat and replay. Test ten waves, one boss and one victory, defeat boundaries and paused projectiles. Keep every button functional.
- [ ] Task 4: run all Unity suites, inspect logs and fix regressions. Commit actual source, export Unity Web and verify controls/loading locally. Add readonly telemetry and input-driven end-to-end browser tests with frame-time/memory capture.
- [ ] Task 5: publish to existing private repo/Render site. Run at least two complete deployed mission playthroughs, weapon/reload/Overdrive/boss/defeat/replay/focus checks, and inspect errors/resources/performance. Repair and redeploy as needed.
- [ ] Task 6: review final changes, document per-criterion observations and limitations, commit/push complete source, produce source ZIP and verify each archived file SHA-256.
