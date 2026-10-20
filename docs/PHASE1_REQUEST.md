# Project Outpost: Initiate Phase 1, First Playable PC Combat

Act as a principal Unity gameplay engineer, senior C# developer, AI programmer, Unity Web build engineer, and software quality engineer.

**Your assignment is to begin implementing Phase 1 immediately.**

Phase 0 has been reported complete. Use `WAVE_SHOOTER_BLUEPRINT.md` as the source of truth and preserve all working Phase 0 functionality.

The game is an original sci-fi, wave-based, twin-stick shooter inspired by the gameplay of *Gun Bros*. Do not copy its characters, assets, names, or visual identity.

## 1. Project requirements

- Engine: Unity 6.3 LTS
- Language: C#
- Graphics: Stylized 3D using URP
- Initial platform: PC browser
- Deployment: Render Static Site using a Unity Web build
- Controls: Keyboard and mouse
- Game mode: Single-player survival
- Initial content: 10 waves, three enemy types, two weapons, and one boss

The game must run its simulation locally in the browser. Render is only responsible for hosting the static game files.

Do not introduce a cloud database, authentication service, paid hosting, multiplayer server, or unrelated features.

**Do not begin mobile integration until the PC browser version has passed Phases 1 and 2.**

## 2. Inspect the completed Phase 0 work

Before editing any code:

1. Inspect the repository, project architecture, and existing documentation.
2. Read `WAVE_SHOOTER_BLUEPRINT.md`.
3. Inspect the existing Unity scenes, scripts, components, and project settings.
4. Verify the installed Unity version and package compatibility.
5. Inspect the implemented player movement, camera, input, and scene transitions.
6. Review available automated tests.
7. Check the current Unity Web export and Render deployment configuration.
8. Record existing changes and preserve unrelated work.

Run available Phase 0 tests to establish a baseline.

Do not rebuild working systems unnecessarily. Fix only issues that interfere with Phase 1.

## 3. Implement player combat

Create fully functional player combat using:

- WASD for movement.
- Mouse movement for aiming.
- Left-click to fire.
- Space to dodge.
- Q to switch weapons.
- E to activate Overdrive.
- Escape to pause.

Initial player configuration:

| Property | Value |
|---|---|
| Maximum health | 100 |
| Movement speed | 5 m/s |
| Dodge distance | 4.5 m |
| Dodge cooldown | 4 seconds |
| Dodge invulnerability | 0.18 seconds |
| Equipped weapons | 2 |
| Overdrive duration | 6 seconds |

Ensure that movement and aiming work independently.

Prevent movement and firing from remaining active when the player pauses, dies, changes browser tabs, or loses window focus.

## 4. Implement the weapon system

Create two operational weapons.

### Pulse Rifle

- Damage: 13 per hit
- Fire rate: 6 rounds per second
- Magazine: 30 rounds
- Reload: 1.4 seconds

### Scatter Cannon

- Damage: 8 pellets dealing 6 damage each
- Fire interval: 0.9 seconds
- Magazine: 6 shells
- Reload: 1.8 seconds

Implement:

- Projectile collision.
- Ammunition management.
- Reloading.
- Weapon switching.
- Damage calculation.
- Enemy health reduction.
- Hit detection.
- Basic recoil and weapon feedback.
- Object pooling.

A projectile must not damage the same enemy more than once per valid hit.

Weapon parameters must remain configurable through the project's established data definitions.

## 5. Implement enemy AI

Create three original enemy types.

| Enemy | Health | Movement | Behavior |
|---|---:|---:|---|
| Skitter | 35 | 3.2 m/s | Rushes and attacks the player |
| Spitter | 55 | 2.6 m/s | Maintains distance and fires projectiles |
| Bulwark | 190 | 1.8 m/s | Armored enemy with a powerful close-range attack |

Each enemy needs:

- A functional AI state machine.
- Target acquisition.
- Movement and navigation.
- Attack cooldowns.
- Attack animations or readable placeholder feedback.
- Damage and death handling.
- Collision detection.
- Proper cleanup after death.

Enemies must navigate around obstacles and must not attack after dying.

## 6. Implement ten increasingly difficult waves

Build a deterministic wave-management system.

The initial threat budget for waves 1 through 9 is:

`8 + 3 × (wave number - 1)`

Requirements:

- Wave 1 begins with Skitters.
- Spitters become available on wave 3.
- Bulwarks become available on wave 5.
- Enemy combinations become more difficult as waves progress.
- Maximum 28 active non-boss enemies.
- Spawns occur at valid arena-edge positions.
- Enemies must not spawn inside the player or blocked geometry.
- Each wave has a seven-second intermission.
- The next wave begins only after the previous wave is genuinely complete.
- The player can lose at any wave.
- No duplicate enemy spawns, wave completions, or victory events.

Provide a recovery opportunity on wave 5.

Keep Phase 2 upgrade-selection functionality out of scope.

## 7. Implement the wave-10 boss

Create the **Core Warden**, an original machine-organic boss.

Required attacks:

1. Shock Arc: A telegraphed frontal attack.
2. Ground Pulse: An expanding area attack.
3. Summon: Creates a limited number of Skitters.

Below 40% health, the boss enters a more aggressive second combat phase.

Include:

- Boss health bar.
- Attack warning indicators.
- Damage and collision handling.
- Clearly avoidable attacks.
- Boss death animation or equivalent feedback.
- Victory transition.

The boss must spawn once and trigger victory exactly once.

## 8. Implement Overdrive and combat UI

Overdrive rules:

- Basic enemy kill adds 7 charge.
- Heavy enemy kill adds 14 charge.
- Maximum charge is 100.
- Activation requires a full meter.
- Duration is 6 seconds.
- Fire rate increases by 25%.
- Movement speed increases by 10%.
- Overdrive does not grant invulnerability.

The combat HUD must display:

- Current health.
- Current weapon.
- Ammunition and reload status.
- Current wave.
- Remaining enemies or threats.
- Dodge cooldown.
- Overdrive charge and duration.
- Boss health when appropriate.
- Pause button.

Implement functional victory, defeat, and replay screens.

Do not leave buttons or menu actions nonfunctional.

## 9. Maintain clean architecture

Separate the responsibilities of:

- GameSession
- PlayerController
- WeaponController
- DamageResolver
- EnemyController
- WaveDirector
- OverdriveController
- HUD presentation

Reuse existing implementations where suitable.

Avoid oversized manager scripts, duplicated logic, unnecessary dependencies, and hard-coded gameplay statistics scattered across source files.

Keep the systems compatible with future mobile controls without implementing mobile-specific features now.

## 10. Testing requirements

Write and execute automated tests for:

- Weapon firing intervals.
- Magazine and reload behavior.
- Damage applied exactly once.
- Health and death handling.
- Dodge cooldown.
- Enemy AI state transitions.
- Enemy spawning.
- Wave progression.
- Wave completion.
- Boss spawning and defeat.
- Victory and defeat transitions.
- Pause and replay behavior.

Run Unity edit-mode and play-mode tests.

Repair genuine defects and rerun affected tests.

Do not report skipped or unexecuted tests as passing.

## 11. Build and deploy to Render

After the game runs in Unity:

1. Produce a Unity Web build.
2. Test that build through a local HTTP server.
3. Confirm that all required build files load.
4. Deploy the validated static build to the intended Render Static Site.
5. Verify that the deployed game opens in a desktop browser.
6. Test keyboard and mouse interaction.
7. Inspect browser console and network errors.
8. Measure frame rate and memory behavior.
9. Fix deployment and runtime defects.
10. Redeploy and repeat verification.

Do not create a Render Web Service or paid infrastructure for this single-player build.

Do not assume that a successful Unity Editor test proves the deployed version works.

## 12. Required end-to-end verification

Before reporting Phase 1 complete, successfully perform the following on the actual Render deployment:

- Launch the game.
- Enter the arena.
- Move and aim independently.
- Fire both weapons.
- Reload and switch weapons.
- Dodge enemy attacks.
- Defeat all three enemy types.
- Activate Overdrive.
- Progress through all ten waves.
- Defeat the Core Warden.
- Reach the victory screen.
- Replay a mission.
- Trigger a defeat and restart.
- Pause and resume.
- Change browser tabs without stuck movement or firing.

Complete at least two full playthroughs.

Verify that the application does not develop duplicate enemies, wave events, or other gameplay faults after replay.

## 13. Completion criteria

Phase 1 is complete only when:

- All required combat mechanics work.
- All three enemy types behave correctly.
- All ten waves function.
- The wave-10 boss works.
- Victory, defeat, pause, and replay function.
- Eligible automated tests pass.
- The Unity Web build loads successfully.
- The actual Render deployment is playable.
- No unresolved critical console errors or gameplay soft-locks remain.

If a required tool, credential, hardware capability, or deployment permission is unavailable, report the exact blocker. Never invent verification results.

## 14. Final deliverables

Provide:

1. A summary of implemented systems.
2. A list of changed source files and Unity scenes.
3. Automated test results, including pass, fail, and skipped counts.
4. Browser testing results.
5. The verified Render deployment URL, if deployment succeeds.
6. The deployed source commit.
7. Performance observations.
8. Remaining defects and blockers.
9. The complete modified project source.
10. A ZIP containing the code changes.

**Begin implementation now. Do not stop after producing another development plan.**

Complete and verify Phase 1 before starting Phase 2.