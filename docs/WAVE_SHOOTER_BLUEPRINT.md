# Project Outpost: PC-first wave shooter blueprint

**Status:** implementation-ready design draft  
**Working title:** Project Outpost. This is an internal codename, not the final game name.  
**First test platform:** desktop browser on Windows, using a Unity Web build hosted on Render  
**Final target platforms:** Android and iOS, landscape orientation  
**Development and hosting model:** solo developer; local Unity development; Render static preview; offline-first mobile release; optional LAN co-op later  
**Genre:** top-down, twin-stick, sci-fi arena survival shooter  
**Audience:** players who enjoy short, replayable arcade sessions, co-op, weapons, bosses, and character upgrades  
**Design reference:** *Gun Bros* (Glu Mobile, 2010), for its core twin-stick movement, enemy waves, over-the-top weapons, and upgrade loop. All game assets, code, characters, names, environments, sounds, enemy designs, menus, and progression must be original.

## 1. Product goal

Build an original shooter that captures the momentum of classic twin-stick arcade games. The player enters a futuristic arena, moves independently of weapon aim, fights increasingly dangerous enemy waves, picks meaningful upgrades, defeats bosses, and invests earned rewards into a persistent loadout. Build and test the game on a PC browser through Render **before** converting the controls, packaging, and performance profile for mobile. The eventual mobile game supports two-player local-network co-op without relying on a paid multiplayer platform.

**The first complete milestone is one polished, fully playable desktop-browser mission on Render, not a set of disconnected systems.** A player can launch the game, choose a loadout, clear ten waves, defeat a boss, receive rewards, save progress in the current browser, and replay. Mobile integration follows the verified browser version.

### Core design pillars

1. **Responsive combat.** Moving, aiming, shooting, dodging, and taking damage must feel immediate with keyboard and mouse first, then with touch controls.
2. **Pressure that rises in waves.** Waves introduce enemy combinations and moments to breathe. Difficulty comes from enemy behavior, not only health inflation.
3. **Visible build choices.** Weapons and temporary upgrades change how the player fights.
4. **Replayable rewards.** Each complete run grants understandable rewards without an exhausting grind.
5. **Co-op-ready boundaries.** Combat and wave decisions are separated from UI and input, so local-network co-op can be added without replacing the game loop.

### Original identity

The setting is a network of abandoned frontier research outposts. An alien-machine infestation grows through each complex. Independent salvage pilots fight into these zones to recover reactor cores. Enemies have biomechanical silhouettes, reactive armor, and distinct sound cues. The signature **Overdrive** system rewards sustained combat by briefly boosting weapons after the player builds a combat meter. Later arenas use environmental hazards and stage modifiers.

Do not recreate *Gun Bros* characters, its specific costumes, weapon art, enemy factions, UI, dialogue, level layouts, icons, or proprietary progression. Similarity should be limited to broad genre conventions.

## 2. Technology decisions

| Area | Decision | Reason |
| --- | --- | --- |
| Game engine | Unity **6.3 LTS**, latest compatible patch when project is created | Same C# gameplay project can target desktop Web builds first and native mobile later |
| Language | C# | First-class Unity integration and automated test support |
| Graphics | 3D assets with a fixed-angle orthographic camera, Universal Render Pipeline | Readable, stylized 2.5D arena without an expensive realistic graphics pipeline |
| Input | Unity Input System; keyboard and mouse first; touch on-screen controls later | One gameplay action model with replaceable input adapters |
| Physics | Unity 3D physics for collisions, with manually controlled damage checks | Consistent projectile and hit behavior in a 3D arena |
| Enemy pathing | NavMesh or a small arena-compatible steering solution | Supports obstacles and contact/ranged enemies; use the simplest reliable implementation |
| Local content | ScriptableObject definitions keyed by stable string IDs | Designer-adjustable enemies, weapons, upgrades, and waves |
| Persistence | Versioned local save abstraction; browser IndexedDB-backed storage first, native local storage later | No account or cloud database; browser progress stays in that browser profile |
| PC test distribution | Unity Web build, served through a Render Static Site | Opens from a browser link on a PC; Render only serves files and does not run the game simulation |
| Future LAN co-op | Netcode for GameObjects with Unity Transport direct IP and port connections | A player-hosted, two-person match on the same Wi-Fi network, without cloud authentication, Lobby, Relay, or billing |
| Automation | Unity Test Framework edit-mode and play-mode tests; CI build validation | Detect regressions in damage, waves, saves, and scenes |

**Alternative considered:** Godot 4.6 can build browser and mobile games at no engine license cost. Unity is the primary recommendation here because its current Web build target, Input System, URP, test tools, and direct-IP Netcode path fit this planned 3D browser-first, mobile-later game. Unreal would increase project and device requirements for the first playable milestone.

**Cost rule:** Use free or locally created assets and tools where licenses allow. Unity Personal has eligibility conditions tied to finances; verify the current terms before commercial release. Render static-site deployment is available without a monthly instance charge, but outbound bandwidth and build-minute allowances still apply. Do not add subscriptions, managed databases, Relay, matchmaking, paid server hosting, or other recurring infrastructure without a separately approved requirement.

### What "local host" means for this game

1. **Development:** build and test locally on the developer's Windows PC; use local Git and Unity editor tests. The Web export is uploaded to Render for PC browser testing. A cloud development environment is optional, not required.
2. **Single-player:** the browser preview runs the simulation in the player's browser. Render serves the Web build files but does not operate a game server. In the later native mobile version, simulation and saves live on the phone without an internet requirement.
3. **LAN co-op, later:** one phone starts a listen-server match. A second phone on the same Wi-Fi joins by the host's private LAN IP and port. The developer's PC can act as a host for testing if a compatible build exists.
4. **Internet co-op:** deferred. A phone using `localhost` can only reach services on that same phone. A separate phone must connect to the host's reachable LAN address. Direct connections across different home networks are not guaranteed because of router, firewall, and carrier NAT behavior. A later private test could use a headless game host on the developer's own PC, but only after checking network reachability, authentication, transport security, uptime, and the risk of exposing a home-network port. Do not treat self-hosting as automatically accessible or free of operational responsibility.

For LAN play, use a configurable UDP port with a documented default, host connection status, explicit join failure messages, and a clean disconnect path. Begin with manual IP entry. Add local discovery or QR joining only if ordinary LAN joining proves stable. On iOS, test local-network permission and declare the required usage description. Never silently open internet-facing ports on a user's router.

### First testing workflow: Unity Web build on Render

1. Develop and debug in the Unity Editor using keyboard and mouse.
2. Export the same game as a **Unity Web** build, including `index.html`, its `Build` directory, and required template assets. Build using Unity locally or a properly licensed compatible CI runner. Do not assume that Render's Static Site environment includes the Unity Editor.
3. Test the Web build through a local HTTP server or Unity's Build and Run flow. Do not open `index.html` as a `file://` URL.
4. Publish the tested Web export from a dedicated preview branch or artifact directory in a Git repository connected to a **Render Static Site**. Configure Render's publish path to the directory that actually contains `index.html`. Do not create a Render Web Service for this single-player build.
5. Verify Web build compression. Either serve Unity's compressed files with correct `Content-Encoding` and MIME headers or enable Unity's Decompression Fallback if Render headers cannot support the chosen files. Confirm all `.wasm`, `.data`, `.js`, and related files load successfully in the browser's Network panel.
6. Open the public Render preview URL in a Windows desktop browser. Exercise the full game loop there, check browser console errors, track frame rate and memory, verify saves across reloads, and fix deployment defects before declaring the PC milestone complete.
7. Only after **Phase 2** of the PC browser build passes at the Render URL do mobile-specific controls, native build profiles, and phone performance testing become the focus.

A suitable Render Blueprint for a repository branch that already contains the generated Web export at `WebPreview/` is:

```yaml
services:
  - type: web
    runtime: static
    name: outpost-pc-preview
    buildCommand: echo "Serving prebuilt Unity Web export"
    staticPublishPath: WebPreview
```

The build step above **does not compile Unity**. Sol must first generate and validate `WebPreview/index.html` and its companion files on an environment with the matching Unity Editor. If an existing Render static service is already intended for the project, update that service safely instead of creating a duplicate. Do not hard-code an example service name over a real existing service. Track the Unity source commit and export version for each preview deploy.

Render is a **distribution and browser-testing host**, not the gameplay server. Do not run Unity gameplay as a Render backend. Browser progress is local to the browser profile and may disappear if site data is cleared or the preview URL's storage origin changes. The Web version is for PC testing; do not assume that Web builds expose direct UDP transport for future mobile LAN co-op.

## 3. Gameplay loop

```text
Launch game -> Home -> Loadout -> Start mission
    -> Wave intro -> Fight -> Wave clear -> Upgrade or recovery choice
    -> Next wave -> Wave 10 boss -> Results and rewards
    -> Save progress -> Home / Replay
```

At every combat frame:

1. Read movement and aim actions.
2. Move the character and orient the gun independently.
3. On PC, fire when the left mouse button is held. On mobile later, fire when the right aim stick is beyond its dead zone, with an accessibility auto-fire toggle.
4. Spawn enemy attacks and resolve collisions, damage, knockback, deaths, and pickups.
5. Update HUD, wave state, score, and Overdrive meter.

The player loses the mission when health reaches zero and no revival is available. For the offline first milestone, there is no mid-wave revival. The result screen shows the last completed wave and any rewards already earned. Completing wave 10 counts as victory.

### Session format

| Property | First milestone |
| --- | --- |
| Mission | 1 arena, 10 consecutive waves |
| Session length | Target 10-15 minutes for an average successful run; adjust after playtests |
| Camera | Fixed tilt at about 55 degrees from horizontal, orthographic, smooth follow bounded to arena |
| Arena | Approximately 34 m by 34 m playable area; walls, cover, 4-6 peripheral spawn lanes |
| Wave rhythm | 30-70 seconds of fighting, then 7 seconds of recovery; upgrade choices arrive in Phase 2 |
| Difficulty | Gradual escalation through spawn mixes, attack patterns, elite encounters, and boss |
| Pause | Full offline pause. Losing browser focus pauses controls and simulation safely |
| Connectivity | PC Render preview needs internet to load the assets, but no game API or account after loading |

## 4. Player and controls

### PC browser controls, implement first

- WASD movement; mouse aim in arena space; hold left mouse button to fire; Space dodge; Q weapon switch; E Overdrive; Escape pause.
- Lock and restore pointer behavior only when needed. Clicking outside the canvas, changing tabs, or losing window focus must stop firing and avoid stuck movement.
- The Render preview has a desktop-first responsive canvas, loading indicator, fullscreen control, and usable browser keyboard focus.
- All actions flow through the same underlying `PlayerCommand` or Input System abstraction that mobile will later use.

### Mobile touch controls, implement after the Render PC milestone

- **Left virtual stick:** move in eight or more directions, with analog magnitude and configurable sensitivity.
- **Right virtual stick:** aim in any direction and auto-fire while held outside its dead zone. Retain last facing direction when released.
- **Dodge button:** short directional dash with a visible cooldown ring.
- **Overdrive button:** activates once its meter reaches 100.
- **Weapon switch button:** toggles two equipped weapons, without opening a menu.
- **Pause button:** pauses offline play and opens resume, settings, and exit.
- **Controller option:** map left stick to movement, right stick to aim, shoulder buttons to shoot and dodge, face buttons to weapon switch and Overdrive.

Place virtual sticks away from the extreme screen edge. Provide a settings toggle for fixed or floating sticks. Preserve clear sight lines around the character and keep buttons inside device safe areas. A left-handed layout option can follow initial mobile integration. Do not let unfinished touch UI block the first Render PC build.

### Initial character tuning

| Parameter | Initial value | Notes |
| --- | ---: | --- |
| Max health | 100 | No automatic health regeneration during combat |
| Movement speed | 5 m/s | Tune against the actual camera scale |
| Dodge distance | 4.5 m | Stop at obstacles and arena walls |
| Dodge cooldown | 4 s | HUD shows remaining time |
| Dodge invulnerability | 0.18 s | Only during the core dash window |
| Weapon slots | 2 | Swap instantly, with a brief visual transition |
| Overdrive meter | 0-100 | Enemy kills add meter; persist only within a run |
| Overdrive duration | 6 s | Fire rate x1.25; movement speed x1.10 |

These are tuning defaults, not proven balance numbers. Store them in one `PlayerConfig` asset, not scattered across components.

## 5. Combat system

### Weapons

| Weapon | Role | Prototype stats | Feedback |
| --- | --- | --- | --- |
| Pulse rifle | Accurate all-rounder | 13 damage per hit; 6 rounds/s; 30-round magazine; 1.4 s reload | Blue muzzle flash, modest recoil, short tracer |
| Scatter cannon | Close-range control | 8 pellets x 6 damage; 1 shot/0.9 s; 6 shells; 1.8 s reload | Cone blast, heavy sound, short knockback |
| Burst carbine | Mid-range precision unlock | 3 rounds x 14 damage per burst; 0.75 s between bursts; 24-round magazine; 1.6 s reload | Triple pulse trail, distinct cadence |

**First milestone:** implement the rifle and scatter cannon fully. Include the burst carbine definition for later unlock but do not block the first playable build on its balance.

Weapon parameters include stable ID, name, damage, fire interval, magazine, reload duration, projectiles per shot, spread, projectile speed, lifetime, hit effect, sound ID, and optional knockback. Keep the damage calculation and firing cooldown deterministic enough to test.

### Hit rules

- Projectiles use collision layers to distinguish player, enemy, walls, and pickups.
- A projectile damages a specific target once. A shotgun pellet is an independent hit source.
- Enemies and the player have one `Health` component or one shared damage interface.
- A hit event records source, target, base damage, resolved damage, location, and time.
- Health cannot drop below zero or exceed max health. Death fires once, even with concurrent hits.
- Enemies telegraph strong attacks. The player has brief, visible hit feedback and no unfair offscreen damage.
- Use object pools for bullets, hit effects, damage indicators, and most enemy instances.

### Pickups

- Health pack restores 25 health without exceeding maximum.
- Temporary ammo cache refills the currently equipped weapon.
- Credits and XP are granted through the mission reward ledger, not by creating fragile physics pickups for every kill.
- A pickup expires after 15 seconds. Pickup collision is player-only.

### Overdrive

- Basic enemy kill: +7 meter; heavy enemy kill: +14; boss defeat ends the mission and does not charge meter.
- The meter caps at 100; pressing the ability button consumes all 100.
- Activation lasts 6 seconds with weapon fire rate x1.25 and movement x1.10; it does not grant invulnerability.
- The meter and effect end when the run ends.
- HUD and VFX make its remaining duration obvious.

## 6. Enemy roster and AI

| Enemy | Health | Speed | Threat cost | Behavior |
| --- | ---: | ---: | ---: | --- |
| Skitter | 35 | 3.2 m/s | 1 | Rushes toward the player and deals 7 contact damage with a 1 s cooldown |
| Spitter | 55 | 2.6 m/s | 2 | Keeps distance, telegraphs ranged projectiles, deals 6 damage per shot |
| Bulwark | 190 | 1.8 m/s | 4 | Slow approach, frontal guard, telegraphed 17-damage slam |
| Elite variants | Later milestone | | 6+ | Improved move sets rather than simple HP multiplication |

Create a clear AI state machine: `Spawn -> Approach -> AttackWindup -> Attack -> Recover -> Dead`. The Spitter adds `Reposition`, and the Bulwark adds `Guard`. Enemy behavior must stop after death. Use distance checks, line of sight, attack cooldowns, and minimum time between state transitions to prevent rapid animation/state flicker.

### Boss: the Core Warden

The wave-10 boss is a giant original machine-organic sentinel with three readable moves:

1. **Shock arc:** telegraphed frontal fan, with a safe dodge lane.
2. **Ground pulse:** expanding ring that players evade by moving through an opening or dodging.
3. **Summon:** creates a limited group of Skitters; capped by the current enemy limit.

The boss's second combat phase activates below 40% health. Attack rhythm speeds up, but dodge openings remain. Show a boss health bar, windup indicators, and clear defeat feedback. Boss death ends wave 10 exactly once.

## 7. Wave director

The wave director owns the run state. Enemies never advance the wave directly. The director uses explicit states:

```text
Idle -> Preparing -> Spawning -> Fighting -> Clearing -> Intermission
  ^                                                   |
  |___________________ next wave _____________________|

Any active state -> Defeat
Wave 10 cleared -> Victory
```

### Spawn algorithm

- For waves 1-9, use `threatBudget = 8 + 3 * (waveNumber - 1)`.
- Select enemy types from each wave's allowed roster using a seeded random generator and their threat cost.
- Spawn at designated arena-edge points, at least 8 m from the player, with a 0.8 s visible warning marker where practical.
- Never spawn into blocked geometry, inside the player, or outside the arena.
- Cap living non-boss enemies at 28 and active enemy projectiles at a measured safe limit; wait before spawning more.
- A wave is complete only when the entire budget has spawned, every spawned enemy is dead, and all completion-related events settle.
- Wave 1 starts with Skitters. Add Spitters on wave 3 and Bulwarks on wave 5. Increase mixed formations later.
- Wave 5 provides a guaranteed health recovery opportunity. In Phase 2, the upgrade-selection system adds choices after waves 3, 6, and 9.
- Wave 10 is a separate boss definition. Do not generate a normal threat-budget wave and accidentally spawn a second boss.
- Configure spawn pacing, enemy weights, cooldown, cap, and special wave rules as data, not hard-coded branches.
- Seed the run so QA can reproduce a specific wave sequence.

### Wave rewards and upgrades

Starting in implementation Phase 2, pause the next wave countdown after waves 3, 6, and 9 and let the player pick exactly one of three temporary upgrades. In Phase 1, use an ordinary seven-second intermission and do not show a nonfunctional upgrade screen.

| Upgrade | Effect |
| --- | --- |
| Hot barrel | +12% weapon damage for this run |
| Quick hands | -15% reload time for this run |
| Light boots | +10% movement speed for this run |
| Reinforced suit | +20 maximum health and heal 20 |
| Focused burst | -10% weapon spread |
| Fast charge | +25% Overdrive meter gain |

Use a seeded, no-duplicate offer drawn from upgrades compatible with the player's build. Apply modifiers through one stat calculation path. Show before/after numbers. Upgrades expire at the end of the mission. Upgrades are not purchased with money.

## 8. Progression and replay

### Persistent progression

- Complete a mission to earn credits and account XP based on the highest cleared wave and boss victory.
- Unlock the burst carbine later with earned credits; do not use premium currency in the first milestone.
- Store selected weapons, unlocked items, character color, basic account level, total wins, and highest completed wave.
- Make weapon unlocks transparent. No randomized paid loot boxes, forced ads, or pay-to-win boosts.
- The result screen breaks down rewards by wave completion, enemies defeated, and boss victory.

### Result scoring defaults

Use separate score and currency quantities. For an initial starting point:

`score = (10 * basicKills) + (25 * heavyKills) + (100 * clearedWaves) + (500 if bossDefeated)`

`credits = 10 * clearedWaves + (50 if bossDefeated)`

These are economy placeholders to test. They must be stored in a balance configuration so designers can rebalance without changing save data structures. If the player fails on wave 6, award rewards for waves 1-5 only.

### Future content, not first milestone

- More arena themes, arena hazard modifiers, character silhouettes, armor pieces, skins, weapons, and enemy families.
- Endless mode after clearing the ten-wave mission.
- Challenges, unlock paths, optional cosmetics, and achievements.
- Two-player same-network co-op with an ally revive mechanic and co-op-specific enemy scaling.

## 9. Screens and HUD

### App screens

1. **Boot:** load assets, validate save schema, enter Home or display a recoverable error.
2. **Home:** Play, Loadout, Settings, Quit/Back. A strong central character render and active arena preview make the menu visually substantial.
3. **Loadout:** two weapon slots, locked/unlocked weapons, detailed stats, selected pilot visual, equipped color.
4. **Mission select:** one playable mission in first milestone; future missions visible only if clearly marked locked.
5. **Combat HUD:** wave label, health, ammo and reload, Overdrive meter, dodge cooldown, boss bar, and pause.
6. **Intermission:** wave results, a visible countdown, and optional upgrade selection. Countdown does not continue behind a choice panel.
7. **Pause:** Resume, Controls, Audio, Exit mission, with confirmation for lost run progress.
8. **Results:** Victory/Defeat, wave reached, kills, score, credits, account XP, Replay, Home.
9. **PC preview shell:** Web loading progress, clear Play area, fullscreen button, keyboard and mouse controls hint, and visible build/version stamp outside the combat canvas.

### Layout rules

- The first Web build uses a resizable landscape canvas on PC. Verify common desktop viewport sizes, including 1366x768 and 1920x1080. Do not stretch the render target out of its intended aspect ratio.
- During the later native mobile pass, support common 16:9 and 20:9 screens, tablets, and notched phones. Keep persistent combat UI in safe areas with no overlap with sticks or buttons.
- HUD uses high contrast, distinct silhouettes, restrained motion, and large numbers that can be read during combat.
- At initial launch, use a non-empty visual style: steel-blue structures, warm orange danger highlights, luminous cyan friendly feedback, and green health. Do not communicate health and enemy attack type using color alone.
- Use original low-poly or stylized 3D assets and deliberate lighting. Placeholder primitives are permitted during programming but must be visibly marked as placeholders in the milestone report.

## 10. Audio, feedback, and accessibility

- Every weapon needs distinct shot, hit, reload, and empty-magazine feedback.
- Enemies cue attacks through audio and animation before the hit frame.
- The boss has a distinct warning tone and music transition.
- Use small camera shake and short hit-stop sparingly. Offer an option to disable camera shake.
- Include separate music, effects, and UI volume sliders; subtitles for any speech; screen-safe UI and scalable HUD text.
- Offer aiming sensitivity, auto-fire toggle, aim assist strength (Off/Low/Medium), and vibration toggle.
- No sustained full-screen flashes. The game should remain understandable with reduced effects.

## 11. Code architecture

Prefer small components with a single job. Use explicit events for notifications and direct function calls for commands. Avoid a global `GameManager` that owns everything.

```text
Assets/_Project/
  Art/                 original meshes, materials, textures, VFX
  Audio/               music and sound assets
  Config/              ScriptableObject assets for balance and content
  Prefabs/             Player, Enemy, Weapon, Projectile, HUD, Arena
  Scenes/              Bootstrap, Home, Arena01
  Scripts/
    Core/              boot, scene flow, run state, event contracts
    Input/             InputReader, PlayerCommand, desktop/touch adapters
    Player/            movement, dodge, character stats, Overdrive
    Combat/            damage, health, weapons, projectiles, pools
    Enemies/           enemy state machines and archetype actions
    Waves/             WaveDirector, spawn points, wave definitions
    Progression/       rewards, inventory, unlocks, stat modifiers
    Persistence/       save schema, migrations, browser/native backends
    Platform/          Web and native platform adapters
    UI/                screens, HUD presenters, view components
    Audio/             sound cue playback
    Networking/        future interfaces, no live service dependency in MVP
  Tests/
    EditMode/          pure rules and serialization tests
    PlayMode/          gameplay integration and scene tests
BuildScripts/          reproducible Unity Web export automation
WebPreview/            generated static Web export for Render preview only
```

### Required ownership and interfaces

| Component | Owns | Does not own |
| --- | --- | --- |
| `GameSession` | run seed, mission life cycle, victory/defeat and immutable run result | input or enemy behavior |
| `WaveDirector` | wave states, budgets, spawn scheduling, wave completion | HUD text or XP storage |
| `PlayerController` | input-driven movement, facing, dodge | weapon balance values |
| `WeaponController` | equip, fire timing, reload, ammunition | enemy spawn logic |
| `DamageResolver` | validation and application of damage once | currency or score display |
| `EnemyController` | local AI state and movement | wave advancement |
| `OverdriveController` | meter and active buff | persistent upgrades |
| `UpgradeService` | temporary run modifiers, offer validation | UI rendering |
| `RewardService` | final rewards and idempotent award transaction | animations |
| `SaveService` | versioned reads, migrations, atomic writes | combat logic |
| `HudPresenter` | formatted view state from events | authoritative game decisions |

Use data IDs rather than scene-object names in saves. Use `ScriptableObject` assets for authored content and serializable plain C# structures for saves and run results. Implement health, damage, weapon math, wave completion, and reward calculations as testable logic where possible. Keep player and enemy views separate from gameplay data. Use `IInputSource` and `ISaveBackend` boundaries so moving from PC Web to native mobile changes adapters rather than gameplay rules. Keep the generated `WebPreview` export separate from authoritative game source; use a dedicated preview branch or artifact repository when practical.

### Save behavior

- Schema starts at version 1. Save a profile with `schemaVersion`, `profileId`, currency, XP, unlocked content IDs, equipped IDs, and simple settings.
- On Web, use the supported browser-backed persistent data path and verify that data survives reloads. Preserve a recovery copy where practical and handle browser storage limits and denied storage without losing an active run.
- On native mobile, write to a temporary file and replace the previous save only after serialization succeeds. Keep one recovery backup.
- On missing save, create a valid default profile. On malformed save, preserve the corrupt file for diagnostics and offer a clean profile; never silently overwrite it.
- Reject negative balances, invalid item IDs, and duplicate reward grants.
- Commit run rewards once, using a unique run ID. Restarting or reopening Results must not award rewards again.
- Save offline progress on completing a run or modifying a loadout, not every frame. The Web profile stays in that browser's storage; do not advertise cross-browser synchronization or cloud recovery.

### Future LAN co-op contract

Do not start networking services in the offline first milestone. However, design gameplay actions and session state so they can later be host-authoritative:

- Host runs enemy AI, spawns, wave state, hit validation, boss health, and rewards.
- Each client sends bounded, validated movement, aim, fire, dodge, and ability commands.
- Replicate player transform, enemy state, projectiles or shot outcomes, health, wave state, and upgrade choices.
- Limit each LAN match to 2 players. The host listens on a documented local interface and UDP port; the second device connects to the host's private LAN IP and port. Do not imply that an arbitrary session code can locate a host without a discovery service.
- Provide Host Local Game and Join Local Game actions with connection timeout, network-not-reachable, host-full, mismatched-version, host disconnect, and permission-denied error states.
- Require the same gameplay protocol version on both devices. Keep the host's IP out of public logs and external telemetry.
- A downed player can be revived by their ally after a timed interaction; add this with multiplayer, not to solo.
- An abandoned match must not duplicate rewards. If host migration is not implemented, display a clear disconnect result.
- Do not trust a client's claim of damage, currency, upgrades, or boss defeat.
- Keep the transport endpoint configurable so a future self-hosted PC server can replace the phone host without changing enemy AI, wave rules, or damage logic. Do not implement a public internet listener in the LAN milestone.

## 12. Performance and platform rules

| Budget | Target and verification |
| --- | --- |
| PC browser frame rate | Target 60 FPS at 1080p on the developer's Windows desktop; measure actual frame times in a deployed build |
| Mobile frame rate, later | Target stable 60 FPS on selected mid-range devices; offer 30 FPS fallback |
| Resolution | Dynamic resolution or scalable quality settings if profiling shows need |
| Simultaneous AI | Initial cap 28 non-boss enemies, tuned on device |
| Projectiles and effects | Pool objects; cap visible projectiles and prevent per-shot instantiate/destroy churn |
| Memory | Profile browser memory first, then device-specific memory usage and leaks; no unbounded pools or retained dead entities |
| Frame pacing | Avoid synchronous save, content loading, or large GC allocations in combat |
| Browser lifecycle | Stop input and pause safely on tab blur, minimize, and resume; prevent stuck fire and duplicate audio |
| Battery and thermal, later | Run a sustained 20-minute mobile device session and watch frame time, heat, battery drain |
| App lifecycle, later | Pause safely on phone focus loss, handle resume without unintentional firing or duplicate audio |

PC validation means running the **deployed Render URL in a desktop browser**, not just running the Unity Editor. Test startup size, WebAssembly loading, asset decompression, browser storage, input focus, graphics compatibility, frame time, and reload behavior. Profile on actual Android hardware later before claiming mobile performance. Test an iPhone build when a compatible Mac, Xcode, and device or TestFlight environment are available. Do not claim iOS verification based on editor or Web simulation.

## 13. Milestones and gates

### Phase 0: PC Web foundation

**Scope:** create Unity 6.3 LTS URP project; repository structure; Bootstrap, Home, and Arena01 scenes; baseline automated tests; keyboard/mouse actions; character capsule and camera; a reproducible Unity Web export; Render Static Site preview configuration.

**Pass gate:** project opens without console errors; Home launches Arena01; desktop player moves and faces aim direction; a Web export opens locally over HTTP; Render serves that build over HTTPS; the preview's asset requests and browser console contain no unresolved deployment errors.

### Phase 1: first playable PC browser combat

**Scope:** keyboard and mouse movement and aim; player health and dodge; rifle and scatter cannon; damage and projectile pooling; Skitter, Spitter, Bulwark; wave director; wave 1-10 progression; boss; health pickup; Overdrive; HUD, pause, and results. Deploy each verified slice to the Render PC preview.

**Pass gate:** player can finish all ten waves, lose without soft-locking, and replay **at the Render URL** with keyboard and mouse. Boss death, results, pause/focus behavior, load errors, and browser console are verified. No mobile build or touch controls are required at this gate.

### Phase 2: complete PC browser vertical slice

**Scope:** loadout menu; browser-local currency, unlocks, XP, and settings; upgrades on waves 3, 6, and 9; audio, VFX, polished arena art, tutorial overlay, accessibility, save recovery, balancing, and browser profiling.

**Pass gate:** the complete mission runs repeatedly at the Render URL; progress persists across browser reloads in the same browser profile; rewards do not duplicate; PC performance is measured; the build stays playable with no required backend. This gate must pass **before** mobile integration begins.

### Phase 3: native Android and iOS integration

**Scope:** create native Android and iOS build profiles from the same Unity project; add touch joysticks, on-screen fire behavior, safe-area layouts, pause/background handling, native save backend, device-quality tiers, battery and thermal profiling, and controller options. Do not rewrite wave rules, enemy AI, damage, or progression for mobile.

**Pass gate:** a native Android build completes all ten waves on a physical phone with two-thumb controls and correct local saves. Verify iOS separately when the Apple build toolchain and device are available. PC Web remains a supported internal preview and regression target.

### Phase 4: two-player LAN co-op

**Scope:** Netcode for GameObjects and Unity Transport direct IP connections, on-device host and join screens, configurable port, authoritative state, revive, co-op balance, connection timeouts, disconnection UX, and local multiplayer soak tests. No cloud login, Relay, matchmaking, or external game server.

**Pass gate:** two physical devices on the same Wi-Fi network complete a full mission together. Both see consistent waves, enemy deaths, health, rewards, and disconnect states. Disabling internet access does not break LAN play. The single-player game remains fully playable in airplane mode. No paid service or managed account is required.

### Phase 5: content and release work

**Scope:** additional arenas, enemy families, weapon and armor customization, endless mode, localization, store assets, privacy and platform policies, analytics only with consent, crash reporting, release QA.

**Pass gate:** store submission readiness is evaluated separately from gameplay completion.

## 14. Required tests

### Edit-mode tests

- Weapon fire intervals, reload rules, ammo limits, spread parameters, and no negative ammo.
- Damage applied once, clamps to zero, and fires one death event.
- Upgrade modifiers combine correctly and reset on run end.
- Threat budget selection never exceeds allowed archetypes and terminates on exhausted budget.
- A wave cannot complete while pending spawns or living enemies remain.
- Wave 10 requests exactly one boss encounter and a single victory event.
- Reward calculations exclude incomplete waves and cannot pay twice for the same run ID.
- New save, load, migration, corrupt save recovery, and platform-appropriate consistent writes work.

### Play-mode tests

- Start menu to arena, complete one wave, pause/resume, lose, and replay.
- Move and aim in different directions while firing.
- Dodge respects cooldown and collision boundaries.
- Enemy spawn points avoid walls and overlap with player.
- Boss uses each attack, visibly telegraphs it, and ends the mission on death.
- No duplicate enemies, waves, HUD overlays, subscriptions, or sound sources after replaying multiple runs.
- Every button is functional at supported landscape aspect ratios.

### Deployed PC browser checks, required first

- Open the actual Render URL in current 64-bit Chrome and Edge on Windows. Log browser, OS, display resolution, commit or build ID, and build timestamp.
- Verify WebAssembly, scripts, data files, CSS, and textures load with valid status and headers. Check browser console for errors and rejected network requests.
- Launch, move, aim, fire, dodge, swap weapons, activate Overdrive, pause, lose, replay, and win a ten-wave mission using keyboard and mouse.
- Test two consecutive full runs, a reload during Home, a reload after saving rewards, and a browser restart. Confirm browser-local progress and no duplicate rewards.
- Test tab switching and window focus loss: no stuck keys, endless firing, runaway audio, or simulation continuing during intended pause.
- Record initial download size, load time, average FPS, 1% low, peak memory, and console errors for a ten-wave run. These are measured observations, not estimated benchmarks.
- Test a clean browser profile to confirm startup works with no pre-existing storage.

### Manual mobile checks, required in Phase 3

- Run a 10-wave session on Android. Record device model, OS, mean FPS, 1% low, memory high-water mark, and thermal observations.
- Run touch controls with two thumbs. Check safe areas, joystick dead zones, aim accuracy, accidental presses, and readable HUD.
- Receive a phone interruption, background and foreground the game, rotate or lock orientation, and resume safely.
- Verify persistent unlocks after killing the app and relaunching.
- Test a complete LAN co-op session on two devices only in Phase 4. Test host and join flows with internet disconnected and both devices on the same reachable local network.

**Reporting rule:** each claim must say whether it was unit-tested, Unity play-mode tested, locally Web-tested, actually tested at the Render URL, built for Android, run on a physical device, or only inspected. Never label an unpublished, unexecuted, or simulated test as passing.

## 15. Scope restrictions for Sol 6.1

1. Do not add a login, online-only architecture, cloud database, ads, in-app purchases, social feed, battle pass, or analytics dashboard to the offline milestone.
2. Do not build an entire multiplayer backend before the offline run loop is functional and tested. LAN co-op must not require Unity Gaming Services or an externally hosted API.
3. Do not copy *Gun Bros* assets or use art from another commercial game without documented permission.
4. Do not insert fake visual or gameplay functionality to imply a feature works.
5. Do not scatter balance numbers across source files. Keep content editable in config assets.
6. Do not hide blocked build or device tests behind a green summary.
7. Do not refactor unrelated code if this blueprint is implemented within an existing repository.
8. Do not overwrite user changes. Inspect repository status, versions, and existing files before editing.
9. Stop at the next milestone gate if a critical architecture decision depends on unavailable hardware, service credentials, or a paid provider.
10. Ship working slices. Keep the last running build functional between milestones.
11. Use Render **Static Site** solely to distribute the Unity Web build for PC testing. Do not create a Render game-server Web Service, database, or extra paid resource.
12. Do not claim that the game works on PC because Unity Editor Play Mode runs. Test the actual deployed browser build and its keyboard/mouse inputs before proceeding to mobile integration.
13. Keep Web-specific rendering, storage, and input adaptations outside core combat logic. Maintain one Unity gameplay project rather than independent PC and mobile game implementations.

## 16. Exact first assignment for Sol 6.1

> You are a senior Unity game engineer, C# gameplay programmer, game systems designer, Web build specialist, Render deployment engineer, and quality engineer. Implement **Phase 0 and Phase 1** of `WAVE_SHOOTER_BLUEPRINT.md` in the current project, treating the blueprint as the gameplay contract. The game is an original 3D top-down sci-fi twin-stick wave shooter that will eventually ship on Android and iOS, inspired by the broad arcade loop of *Gun Bros* but with fully original content. Do not clone protected characters, visuals, or assets. This is a solo-developer, local-first project. **Build for PC browser testing on Render first, and do not begin mobile integration until the full PC browser vertical slice in Phase 2 is verified.**
>
> First inspect the repository, Unity version and Web build module, available tools, Render access, existing scripts and scenes, git status, and current tests. If this is an empty directory, create a Unity 6.3 LTS URP project with the folder structure in the blueprint. Pin exact package versions supported by the installed editor. Configure a Web build profile and a reproducible local Web export. Do not assume that Render can compile Unity itself.
>
> Work in verified vertical slices: (1) boot, home, arena, camera, and Web export; (2) desktop keyboard/mouse input, movement, aim and dodge; (3) weapons, health, damage and pooling; (4) three enemies and AI; (5) seeded waves and the wave-10 boss; (6) Overdrive, HUD, pause and results; (7) deployment, real browser tests, and performance checks. Keep gameplay playable after every slice. Use original primitive placeholder art if production assets are unavailable, but label it plainly.
>
> Write edit-mode and play-mode tests for core rules. Run them if Unity is installed. Build the Unity Web target, verify it locally through HTTP, and publish its static output to a Render Static Site using the existing authorized Render and Git workflow. Verify the actual Render URL in a desktop browser, including loading, keyboard/mouse controls, a full ten-wave run, pause, replay, and browser console errors. Do not add a backend. If Render access, the Unity Web module, or another required tool is unavailable, record the exact blocker. Do not claim a successful deployment or passing browser run without executing it.
>
> After Phase 1 passes at the Render URL, implement Phase 2 PC browser progression and polish. Keep Phase 3 native mobile integration and Phase 4 LAN networking out of scope until the preceding gates pass. Do not provision or depend on Relay, cloud authentication, matchmaking, a hosted database, or paid infrastructure. Preserve existing work and avoid unrelated changes. Report files changed, scenes created, the Render preview URL if actually deployed, tests run, results, performance measurements, and remaining blockers. If you modify code, provide the complete project source and a ZIP of those changes.

## 17. Source notes

These links support the choice of engine and tools, not the proposed game-balance numbers:

- Unity 6.3 LTS release and support: <https://unity.com/releases/unity-6/support>
- Unity 6.3 URP improvements: <https://docs.unity.com/en-us/engine/6000.6/manual/whats-new/unity63>
- Unity 6.3 Web build profiles: <https://docs.unity.com/en-us/engine/6000.3/manual/platform-specific/webgl/building-distribution/web-build-settings>
- Unity 6.3 Web hosting and local HTTP test flow: <https://docs.unity.com/en-us/engine/6000.3/manual/platform-specific/webgl/intro/gettingstarted>
- Unity Web decompression fallback: <https://docs.unity.com/en-us/engine/6000.3/manual/platform-specific/webgl/develop/class-player-settings-web-gl>
- Unity Web browser-local saved data: <https://docs.unity.com/en-us/engine/6000.0/script-reference/unityengine/application/persistentdatapath>
- Render Static Sites and usage limits: <https://render.com/docs/static-sites>
- Render Static Site response headers: <https://render.com/docs/static-site-headers>
- Unity on-screen mobile controls: <https://learn.unity.com/tutorial/mobile-controls-and-touch-input>
- Unity Netcode for GameObjects and direct-IP `UnityTransport` setup: <https://docs-multiplayer.unity3d.com/netcode/2.2.0/components/networkmanager/>
- Apple's local-network privacy requirements: <https://developer.apple.com/documentation/technotes/tn3179-understanding-local-network-privacy>
- Unity Personal license eligibility: <https://unity.com/products/pricing-updates>
- Contemporary description of *Gun Bros* gameplay: <https://www.pocketgamer.com/gun-bros/hands-on-with-glus-freemium-twin-stick-iphone-shooter-gun-bros/>

### Design assumptions to revisit after the first playtest

- Unity and stylized 3D are the preferred direction; a switch to Godot would require rewriting the technology section and Sol assignment.
- The first publicly reachable game build is a PC-browser preview on Render. PC browser verification precedes all mobile-specific integration.
- Two-player same-network co-op matters, but an offline ten-wave mission comes first. Remote internet multiplayer is not part of the committed plan.
- Landscape is required for dual sticks; portrait is not a target.
- All combat balance values are initial numbers awaiting measurement.
- The eventual public name remains undecided.
