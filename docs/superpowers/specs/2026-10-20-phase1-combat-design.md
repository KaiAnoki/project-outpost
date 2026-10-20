# Phase 1 combat design

Implement the supplied PHASE1_REQUEST.md completely in the existing Unity 6000.3.26f1 URP project. Preserve Phase 0 behavior and its historical evidence. No Phase 2 progression or upgrades, mobile, networking, backend or paid service.

GameSession replaces the foundation-only orchestration, reusing ArenaFactory, PlayerController, ArenaCamera, DesktopInput and the existing three scenes. Pure C# HealthModel, WeaponCycle, OverdriveState and WaveProgression own deterministic rules. Unity adapters own physics, visuals, input and UI. All content statistics live in Resources ScriptableObject definitions with stable IDs. A CombatConfig references two WeaponDefinition assets, three EnemyDefinition assets and a boss definition. It owns spawn pacing, caps, telegraphs, seed and recovery rules.

PlayerCommand gains fire, reload, weapon switch and Overdrive actions. Suspension requires release before new fire/dodge edges and clears commands on focus loss. Pause freezes the simulation clock. PlayerController retains normalized collision-swept motion and exposes dodge invulnerability, with a movement multiplier supplied by Overdrive.

WeaponController owns two independent WeaponCycle instances and emits pooled projectiles. Swept collision chooses the first hit, stops against cover/walls, applies DamageResolver exactly once and returns the projectile to its pool. EnemyController owns an explicit windup/attack/recovery/dead state machine. A reusable arena grid routes enemies around static cover; physics controllers resolve final movement. Materials and enemy/projectile/feedback objects are pooled and bounded.

WaveProgression owns seeded budget composition, unique spawn identities, seven-second intermissions, completion and terminal states. Wave 10 has exactly one Core Warden. Spawn markers warn for 0.8 seconds and spawn only at valid edge positions at least 8 m from the player. Normal active cap is 28. Wave 5 provides a guaranteed health pack. The boss telegraphs a frontal arc, expanding ring with a safe opening, and bounded summons; below 40% health it attacks faster. Boss death triggers victory once and cleans remaining threats.

CombatHud presents health, weapons/ammo/reload, waves, enemies, dodge, Overdrive, boss health and functional pause/results/replay controls. Home starts the mission. Placeholder geometry remains clearly labeled. Read-only Web telemetry records actual state, positions and frame times for browser verification, with no test cheats, damage multipliers, skipped waves or gameplay mutation API.

Alternatives considered: a single manager would mix rule and rendering state and make duplicate-event tests difficult. Adding NavMesh tooling would create an unnecessary dependency for one static arena. The chosen rule/adaptor split and cached grid reuse the established project and keep navigation testable.

Verification includes baseline Phase 0 suites, failing-then-passing combat rules, Unity integration tests, actual local Web controls, Render HTTPS checks, at least two full input-driven mission wins, defeat/restart, focus/pause/replay and actual frame-time/memory observations. Only observed passes count. Complete source and a SHA-256-verified ZIP are required.
