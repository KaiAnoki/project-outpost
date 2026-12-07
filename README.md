# Project Outpost

A single-player, ten-wave survival shooter built in Unity and playable in a desktop browser.

[Play the browser build](https://outpost-pc-preview.onrender.com/) · [Current combat source](https://github.com/KaiAnoki/project-outpost/tree/phase1-readiness-closure) · [Build and validation details](https://github.com/KaiAnoki/project-outpost/blob/phase1-readiness-closure/docs/PHASE1_CLOSURE_RESULTS.md)

![Project Outpost combat arena, captured from the deployed Phase 1 browser build](https://raw.githubusercontent.com/KaiAnoki/project-outpost/phase1-readiness-closure/docs/evidence/phase1/render/chrome-arena-1920x1080.png)

## Gameplay

- Independent movement and mouse aim, collision, dodge, and camera follow.
- Pulse Rifle and Scatter Cannon, reload, and Overdrive.
- Three enemy types, ten waves, and a final Core Warden encounter.
- Pause, focus-loss handling, victory, defeat, restart, and return to the home screen.
- Original primitive placeholder art.

## My contribution

I developed and deployed the Unity browser game, including player controls, weapon mechanics, enemy behavior, and wave progression.

## Controls

| Input | Action |
| --- | --- |
| WASD | Move |
| Mouse | Aim |
| Left click | Fire |
| Space | Dodge |
| R | Reload |
| Q | Switch weapon |
| E | Overdrive |
| Escape | Pause |

## Get the current source

The default branch preserves the earlier foundation. **Use `phase1-readiness-closure` for the current combat implementation and build tools.** The later `phase2-browser-vertical-slice` branch contains experimental work and is not the accepted release.

```bash
git clone --branch phase1-readiness-closure https://github.com/KaiAnoki/project-outpost.git
cd project-outpost
```

Install Unity **6000.3.26f1** with Web Build Support through Unity Hub and activate an eligible license. Add the cloned folder to Hub, allow package import, and open `Assets/_Project/Scenes/Bootstrap.unity`.

The source pins URP 17.3.0, Input System 1.20.1, and Test Framework 1.6.0. Unity regenerates the local `Library` cache.

## Run checks and build

On macOS, set `UNITY_EDITOR` to your editor executable. Close the interactive editor before batch operations.

```bash
export UNITY_EDITOR=/Applications/Unity/Unity-6000.3.26f1/Unity.app/Contents/MacOS/Unity
bash BuildScripts/run-unity.sh EditMode
bash BuildScripts/run-unity.sh PlayMode
unset OUTPOST_SOURCE_COMMIT
bash BuildScripts/run-unity.sh Web
npm ci --ignore-scripts
npm test
node BuildScripts/serve-preview.mjs
```

Open `http://127.0.0.1:8080` after the Web export completes. Use HTTP rather than opening `index.html` as a file. See the [Mac setup notes](https://github.com/KaiAnoki/project-outpost/blob/phase1-readiness-closure/docs/MAC_HANDOFF.md) and [verification checklist](https://github.com/KaiAnoki/project-outpost/blob/phase1-readiness-closure/docs/PHASE1_CLOSURE_CHECKLIST.md) for platform-specific commands.

## Status and limitations

The December 1 validation record reports 24 EditMode and 20 PlayMode tests passing, plus completed ten-wave missions on the tested Mac browser build. These are dated results, not a claim that every platform is verified. Current Windows Chrome, Windows Edge, and the specified Windows desktop performance checks remain open in that record. Optional shader and WebGL warnings are documented there.

The live preview is a static Unity Web export. Mobile controls and multiplayer are outside the completed release. The screenshot above is from the existing Phase 1 evidence.

## Author

Khyri (Kai) Williams
