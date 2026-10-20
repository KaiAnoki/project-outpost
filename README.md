# Project Outpost

Initiated from the supplied wave shooter blueprint on October 20, 2026.

This is a **Phase 0 Unity source foundation**, not a built or verified game. It includes serialized Bootstrap, Home, and Arena01 scene entries; original primitive arena geometry; keyboard movement, mouse facing, dodge, collision, camera follow, pause and focus handling; tests; a Web template; and export tooling. Combat, enemies, weapons, ten waves, boss, results, and persistent progression are pending.

## Open the project

1. Install Unity Hub and **Unity 6000.3.26f1** with **Web Build Support**. Activate the appropriate Unity license in Hub.
2. In Hub, choose Add project from disk and select this folder, which contains `Assets`, `Packages`, and `ProjectSettings`.
3. Let Unity import packages and compile scripts. The editor setup generates the URP renderer, pipeline, and shader palette on first import. Use **Outpost > Prepare Foundation** to retry it if needed.
4. Open `Assets/_Project/Scenes/Bootstrap.unity` and enter Play mode.
5. Choose **Enter foundation arena**. Use WASD to move, the mouse to face, Space to dodge while moving, and Escape to pause. Cover and walls are collision test geometry.

Unity Hub, the pinned editor, and Web Build Support are now installed on this computer. The actual editor launch fails at license activation with exit 198, before package resolution or project import. All Unity-dependent project behavior still needs verification. Do not interpret the supplied scene files as editor-tested scenes.

Update: licensing has since resolved, Unity Prepare exits 0, and the actual edit-mode and play-mode suites pass 4/4 and 7/7. Web and deployment verification are in progress. Current evidence takes precedence over the historical initiation notes below.

If this editor reports the observed Burst `zlib: incorrect data check` during import, close Unity and run `./BuildScripts/Recover-BurstCache.ps1`, then retry Prepare. The recovery script verifies the bundled official archive's SHA-1 and extracts only into this project's generated cache. It does not alter the engine or shared caches.

## Checks that run without Unity

From this project directory in PowerShell, with Node.js and PowerShell 7 installed:

```powershell
./BuildScripts/Test-Core.ps1
./BuildScripts/Test-SourceSyntax.ps1
./BuildScripts/Test-ProcessRunner.ps1
./BuildScripts/Test-Toolchain.ps1
node --test BuildScripts/export-validation.test.mjs
node BuildScripts/check-source.mjs
```

The first command compiles and tests the actual pure C# dodge clock using PowerShell's .NET runtime. The syntax check parses C# using PowerShell's bundled Roslyn compiler. The Node commands test the export validator using temporary fixture files, then check source metadata, scene references, and JSON. None proves that the Unity game compiles or runs.

`node BuildScripts/finalize-source.mjs` recreates missing foundation files and metadata without overwriting existing files. It is intended for source repair, not for rebuilding scenes edited in Unity.

## Unity checks and Web export

Close the editor before running batch commands against the same project:

```powershell
./BuildScripts/Invoke-Unity.ps1 -Action Prepare
./BuildScripts/Invoke-Unity.ps1 -Action EditMode
./BuildScripts/Invoke-Unity.ps1 -Action PlayMode
./BuildScripts/Invoke-Unity.ps1 -Action Web
node BuildScripts/serve-preview.mjs
```

Use `-UnityPath 'D:/your/editor/Unity.exe'` on each Unity command if installed elsewhere. Logs and NUnit XML go to `TestResults`. The Web command requires the Web module and emits `WebPreview/index.html`, `Build`, and `build-info.json`. The local server listens only at `http://127.0.0.1:8080`; stop it with Ctrl+C. Never open the export using `file://`.

Once the source is in Git, set `$env:OUTPOST_SOURCE_COMMIT = git rev-parse HEAD` before export. An export without that value is visibly stamped `unversioned-local-source`. The build ID and UTC time are generated only after Unity reports a successful export.

The Web template has a loading bar, load-error display, fullscreen control, desktop controls hint, and build stamp. Gzip with Unity decompression fallback is configured. `.unityweb` files must be served as ordinary binary files without an incorrect `Content-Encoding` header. Browser load, console, focus, and graphics checks remain required.

## Render handoff

The private repository is [KaiAnoki/project-outpost](https://github.com/KaiAnoki/project-outpost). The user authorized Render's My Workspace, and existing services were inspected. No Outpost service or public deployment has been created because no real Web export exists yet.

`render.yaml` is a static-site deployment template. It validates prebuilt output and does not compile Unity. After the real export passes local browser testing, put this source and `WebPreview` on the intended preview branch. `WebPreview` is ignored in the source tree, so explicitly include it on that branch. Match the intended existing service rather than duplicating it. Automatic deploys are off in the template.

Run `node BuildScripts/validate-export.mjs` before publishing. It deliberately fails when no export exists. Its checks establish file layout only, not the validity of WebAssembly or a passing game run.

## Current gate

The installed editor requires the user to sign in to Unity Hub and activate an eligible license. The actual Prepare command exits 198 for that reason. Unity project import, edit-mode tests, play-mode tests, a local Web run, Render deployment, and browser performance measurements have **not run**. Phase 0 has not passed. Phase 1 begins after that foundation works; Phase 2 precedes mobile and LAN work.

See `docs/STATUS.md`, `docs/PHASE0_ACCEPTANCE.md`, and `docs/VALIDATION.txt` for current evidence. The original contract remains in `docs/WAVE_SHOOTER_BLUEPRINT.md`.

To create a source ZIP, run `./BuildScripts/Package-Source.ps1 -OutputPath 'C:/your/output/ProjectOutpost-source.zip'` with a new output filename. It excludes Git history, ignored caches, and raw local logs, then verifies every archived source file against its SHA-256 hash.
