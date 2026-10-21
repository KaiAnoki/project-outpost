# Project Outpost

Current development is on branch phase1-combat. For the MacBook Air transfer, start with [MAC_HANDOFF.md](docs/MAC_HANDOFF.md). Phase 1 implementation is present; its full deployed acceptance is still pending. The Phase 0 notes below describe the last completed milestone.

**Phase 0 passed on October 20, 2026.** Play the verified foundation at [outpost-pc-preview.onrender.com](https://outpost-pc-preview.onrender.com). Source is in the private [KaiAnoki/project-outpost](https://github.com/KaiAnoki/project-outpost) repository.

The real Unity project boots through Bootstrap and Home into Arena01. It provides WASD movement, independent mouse aim, collision, dodge, camera follow, pause, focus handling and return Home. All art is original primitive placeholder geometry. Combat, enemies, waves, progression, mobile controls and LAN play are pending. Phase 1 has not started.

The actual Unity suites passed **4 edit-mode and 7 play-mode tests**. The exported game passed **10 browser checks in each of Chrome and Edge, both locally and on Render: 40 checks total**. Six files downloaded from Render matched the tested export's SHA-256 hashes. See [acceptance evidence](docs/PHASE0_ACCEPTANCE.md), [validation output](docs/VALIDATION.txt), and [status](docs/STATUS.md).

## Open and play

1. Install Unity Hub and **Unity 6000.3.26f1 with Web Build Support**. An eligible active Unity license is required. These are installed and working on the development PC.
2. Add this folder in Hub and allow import. Package pins and the resolved dependency graph are committed in `Packages`.
3. Open `Assets/_Project/Scenes/Bootstrap.unity` and enter Play mode.
4. Choose **Enter foundation arena**. WASD moves, mouse aims, Space while moving dodges, and Escape pauses. Exit arena asks for confirmation before returning Home.

Actual resolved versions: URP **17.3.0**, Input System **1.20.1**, Test Framework **1.6.0**. If import reproduces the observed Burst `zlib: incorrect data check`, close Unity, run `./BuildScripts/Recover-BurstCache.ps1`, and retry. It verifies the official bundled archive hash and extracts only into this project's generated cache.

## Reproduce checks and build

Run from this folder in PowerShell 7 with Node.js. Close the editor before batch operations against this project.

```powershell
./BuildScripts/Test-Core.ps1
./BuildScripts/Test-SourceSyntax.ps1
./BuildScripts/Test-ProcessRunner.ps1
./BuildScripts/Test-Toolchain.ps1
node --test BuildScripts/export-validation.test.mjs
node BuildScripts/check-source.mjs
./BuildScripts/Invoke-Unity.ps1 -Action Prepare
./BuildScripts/Invoke-Unity.ps1 -Action EditMode
./BuildScripts/Invoke-Unity.ps1 -Action PlayMode
$env:OUTPOST_SOURCE_COMMIT = git rev-parse HEAD
./BuildScripts/Invoke-Unity.ps1 -Action Web
node BuildScripts/serve-preview.mjs
```

Use `-UnityPath` if the pinned editor is installed elsewhere. Logs and NUnit XML go to `TestResults`; reviewed copies are under `docs/evidence`. Web output goes to ignored `WebPreview`, served at `http://127.0.0.1:8080`. Stop the server with Ctrl+C. Use HTTP, not a file URL.

In another terminal, install harness dependencies with `npm ci --ignore-scripts` if needed, then run:

```powershell
$env:OUTPOST_EXPECTED_BUILD_ID = (Get-Content WebPreview/build-info.json -Raw | ConvertFrom-Json).buildId
$env:OUTPOST_BROWSER_EVIDENCE = 'TestResults/browser-local'
node BuildScripts/check-browser.mjs http://127.0.0.1:8080
$env:OUTPOST_BROWSER_EVIDENCE = 'TestResults/browser-render'
node BuildScripts/check-browser.mjs https://outpost-pc-preview.onrender.com
```

The harness launches installed Chrome and Edge with real windows. It measures the rendered pilot and minimizes/restores the actual window for focus testing. Keep the test windows available. Source-syntax and fixture-validator checks supplement actual Unity and browser execution.

## Publish and package

Existing Render Static Site `outpost-pc-preview` in authorized **My Workspace** serves branch `web-preview`, path `WebPreview`. Its build command only validates prebuilt output: `node BuildScripts/validate-export.mjs`. Automatic deploys are off. No gameplay backend, database or paid service was added.

After committing source and passing local checks, `./BuildScripts/Publish-Preview.ps1` pushes a preview snapshot using an isolated Git index. It refuses to publish changed game source against an older tested binary. Deploy to the existing service, then rerun remote checks. `render.yaml` documents configuration; suggested cache headers there are not proof of applied service headers. Actual observed headers are in the evidence receipts.

Current build: `9ff7e4636be6451f87db403722acba0b`; Unity source: `a9fc7f2ab23c1f526da32102d2ce0774590d543b`; UTC timestamp: `2026-10-20T21:08:02.2320077Z`. Later commits add tests and evidence without changing deployed game source. The prebuilt export is on `web-preview`; `main` holds source and evidence.

Package complete source and evidence using a new filename:

```powershell
./BuildScripts/Package-Source.ps1 -OutputPath 'C:/your/output/ProjectOutpost-phase0-source.zip'
```

The packager excludes Git history, caches and the Web export, then verifies every archived file using SHA-256. The original [blueprint](docs/WAVE_SHOOTER_BLUEPRINT.md) is preserved; the current user request limits this delivery to Phase 0 despite the broader assignment quoted inside it.
