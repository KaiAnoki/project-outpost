# Phase 0 acceptance evidence

**PASS — October 20, 2026.** No Phase 0 blocker remains. Phase 1 has not started.

The actual project, local Unity Web export and deployed Render build were exercised. This report distinguishes runtime evidence from supplementary source/fixture checks. The scope is the user's Phase 0 completion request and the blueprint's Phase 0 gate, not the broader assignment quoted in the blueprint.

## Build and deployment identity

| Field | Observed value |
| --- | --- |
| Preview | https://outpost-pc-preview.onrender.com |
| Private repository | https://github.com/KaiAnoki/project-outpost |
| Unity editor | 6000.3.26f1, revision de8167e7440c |
| Unity Hub | 3.22.3.65535 |
| Resolved packages | URP 17.3.0; Input System 1.20.1; Test Framework 1.6.0 |
| Build ID | `9ff7e4636be6451f87db403722acba0b` |
| Unity source revision | `a9fc7f2ab23c1f526da32102d2ce0774590d543b` |
| Build timestamp UTC | `2026-10-20T21:08:02.2320077Z` |
| Preview branch / commit | `web-preview` / `49fc091fedb24f3c7096b1c78c0c3a9e9c87f893` |
| Render workspace | My Workspace, `tea-d9km7oajnfac739fbrl0` |
| Static Site | `srv-dbbtkeafngtc73a58nsg` |
| Live deploy | `dep-dbbtkeqfngtc73a58psg`, finished `2026-10-20T21:16:54.543454Z` |

Later source commits contain regression assertions, harness improvements and evidence. The deployed Unity gameplay, configuration, scenes and Web template remain those of the stamped build source. The export is committed on the preview branch. The source ZIP excludes generated export files; both the full source and deployment artifact remain available in the private repository.

## Acceptance results

| Criterion | Observed result and direct evidence |
| --- | --- |
| Preserve and repair the real project | **PASS.** Initial source preserved in Git; changes repair this project. No separate demo. Source branch `main`, private origin above. |
| Pinned editor and Web support | **PASS.** Official editor and module installers had matching published MD5, valid Unity Technologies signatures and exit 0. Installed editor product version and WebGLSupport directory verified by Test-Toolchain.ps1. |
| Import, compile, package compatibility, URP and Input System | **PASS.** Actual Unity Prepare exits 0, imports packages and compiles. Committed packages-lock.json and engine-generated URP pipeline/renderer/global settings. Input System runs real keyboard/pointer actions in the exported game. [Prepare log](evidence/Unity-Prepare.log). |
| Bootstrap, Home and Arena01 deserialize and load | **PASS.** BootstrapArrivesAtHome and arena play-mode tests pass. Actual Web build boots to rendered Home, then the UI loads the rendered arena. [NUnit results](evidence/PlayMode.xml); all four browser reports below. |
| Arena rendering, placeholder art, launch and return | **PASS.** Real Unity Web renderer shows player, floor, walls, cover and HUD. Home launches Arena01, confirmed exit returns Home, then two further replay loops work. Primitive placeholder art is labeled in-game and in the page. Screenshots below. |
| WASD and normalized diagonal movement | **PASS.** Real browser inputs W/A/S/D produce visible movement. Unity test measures diagonal displacement 0.5 m in 0.1 s at 5 m/s within 0.03 m tolerance. |
| Independent mouse aim | **PASS.** Actual pointer movement drives the visible facing marker. Play-mode MovementAndAimRemainIndependent moves right while facing forward; rendered screenshots show the aiming marker. |
| Walls and cover collision | **PASS.** Unity wall and cover sweep assertions pass. Browser holds movement against arena wall for 4 s, then 0.7 s more and verifies less than 4 pixels additional displacement. |
| Dodge distance, duration, cooldown and collision | **PASS.** Pure C# checks verify exact 0.18 s window and 4 s cooldown boundaries. Play-mode measures configured 4.5 m at 30/60/144 simulated FPS within 0.03 m and stops at cover. Browser observes dodge displacement and rejects immediate repeat. |
| Pause/resume and return Home | **PASS.** Escape freezes the rendered scene even while movement is held; image-difference assertion passes. Escape/UI resume and confirmed return Home remain usable. Unity exit resets timeScale to 1. |
| Focus loss, held dodge and stuck input | **PASS.** Actual headed browser window minimizes; document.hasFocus is false; restoring shows paused overlay and requires explicit Resume. Held D+Space across resume causes normal movement, not a dodge; releasing both stops displacement within 4 pixels. Same check passes locally and remotely in both browsers. |
| Repeated scenes without duplicate player/camera/input/UI/audio | **PASS.** Three Unity cycles assert one player, camera, HUD and AudioListener in arena, four enabled Desktop actions, and no player or enabled Desktop actions at Home. Browser repeated replay flow also passes. |
| Usable 1366x768 and 1920x1080 interface | **PASS.** Actual screenshots at both viewport sizes show Home, arena and controls. Browser verifies 16:9 canvas, no page overflow at 1920x1080, and clicks the UI successfully at both sizes. |
| Standalone checks | **PASS.** 12 C# rule checks, 16-file C# syntax parse, 2 process-runner regressions, 4 toolchain checks, 5 export-validator tests, source GUID/reference check and actual export layout validation. Exact output in VALIDATION.txt. These do not substitute for runtime tests. |
| Actual Unity edit-mode and play-mode suites | **PASS.** EditMode 4/4; PlayMode 7/7. Zero failed or skipped tests. NUnit XML and logs retained. No assertions weakened or tests skipped to pass. |
| Real local Unity Web export | **PASS.** Unity build log reports Result: Success and process return code 0. Actual wasm/data/framework assets load and game renders over HTTP. [Web log](evidence/Unity-Web.log). |
| Loading progress, focus and fullscreen | **PASS.** Loading shell completes to rendered Home, controls receive keyboard input, focus/resume behavior passes, and Fullscreen button creates document.fullscreenElement. Both browsers and both origins tested. |
| Asset requests, compression and WebAssembly | **PASS.** All requests succeed. Gzip .unityweb payloads are served as binary with no incorrect Content-Encoding and decoded by Unity fallback; loader/index may receive Render's Brotli encoding. WebAssembly actually runs. All six remote files match local SHA-256. [Asset receipt](evidence/render-asset-integrity.json). |
| Truthful build metadata | **PASS.** Export build-info.json, browser reports, deployment receipt and visible page stamp identify actual editor, build ID, source revision and UTC time. Fixture files are only validator tests. |
| Authorized Git and Render deployment | **PASS.** User authorized new private repository and My Workspace. Existing services inspected before creating one Outpost Static Site. Publish path WebPreview; build command only validates local-built output. No gameplay backend or paid infrastructure. [Deployment receipt](evidence/render-deployment.json). |
| Deployed Chrome and Edge runtime checks | **PASS.** Ten checks in each actual installed browser at the HTTPS URL, matching expected build ID; zero page exceptions, console errors, failed requests or HTTP errors. Reports and screenshots retained. |
| Complete source and verified ZIP | **PASS on handoff.** Package-Source.ps1 archives complete Git-visible source/evidence, excludes caches/history/export and verifies each entry with SHA-256. Final archive receipt is delivered beside the ZIP. |

## Actual execution and regressions

Commands ran from the project folder in PowerShell 7:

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
$env:OUTPOST_SOURCE_COMMIT = 'a9fc7f2ab23c1f526da32102d2ce0774590d543b'
./BuildScripts/Invoke-Unity.ps1 -Action Web
node BuildScripts/validate-export.mjs
node BuildScripts/serve-preview.mjs
```

Editor executable: `C:/Program Files/Unity/Hub/Editor/6000.3.26f1/Editor/Unity.exe`. Invoke-Unity.ps1 records full arguments in each Unity log, waits for actual process exit and checks fresh NUnit results. [EditMode XML](evidence/EditMode.xml), [EditMode log](evidence/Unity-EditMode.log), [PlayMode XML](evidence/PlayMode.xml), [PlayMode log](evidence/Unity-PlayMode.log).

Browser commands used the bundled dependency directory through NODE_PATH (equivalent dependencies are pinned in package-lock.json):

```powershell
$env:NODE_PATH = 'C:/Users/mwpup/.cache/codex-runtimes/codex-primary-runtime/dependencies/node/node_modules'
$env:OUTPOST_EXPECTED_BUILD_ID = '9ff7e4636be6451f87db403722acba0b'
$env:OUTPOST_BROWSER_EVIDENCE = (Resolve-Path docs/evidence).Path + '/local'
node BuildScripts/check-browser.mjs http://127.0.0.1:8080
$env:OUTPOST_BROWSER_EVIDENCE = (Resolve-Path docs/evidence).Path + '/render'
node BuildScripts/check-browser.mjs https://outpost-pc-preview.onrender.com
./BuildScripts/Test-Phase0Evidence.ps1
```

The final evidence consistency command reads recorded artifacts; it does not rerun the game. Local and deployed runs use the same harness and build. All browsers run headed, not headless.

| Actual browser | Local result / Home loading | Render result / Home loading |
| --- | --- | --- |
| Chrome 155.0.8059.85 | 10/10; 3341 ms | 10/10; 4029 ms |
| Edge 155.0.4283.62 | 10/10; 3338 ms | 10/10; 3834 ms |

Each deployed run records 13,710,433 encoded resource-body bytes, approximately 13.1 MiB. Loading time measures navigation through the Unity splash to rendered Home in a fresh browser context, not FPS. Resource timing entries and exact run timestamps are in [local Chrome](evidence/local/chrome-report.json), [local Edge](evidence/local/msedge-report.json), [Render Chrome](evidence/render/chrome-report.json), and [Render Edge](evidence/render/msedge-report.json).

Defects found and repaired through execution:

- PowerShell returned before Unity exited: replaced GUI-process invocation with explicit Process.WaitForExit; actual child exit/argument regressions pass.
- UPM failed Burst extraction despite authentic valid archives: hash-verified official archive extracted into project-generated cache; recovery script retained.
- First movement could miss runtime-created cover: synchronize physics transforms before returning the arena player; original failing integration checks now pass.
- Web stripping removed dynamically requested CapsuleCollider: preserve required native primitive components in link.xml; rebuilt actual export and retested it.
- Canvas overflow, favicon request and missing HTTP length diagnostics: repaired shell and local server; both browsers now complete the suite without errors.
- Harness focus emulation initially prevented real focus loss: disable emulation after renderer navigation, minimize real OS window, assert actual focus state.
- Stricter resume check initially searched under the pause overlay: compare with measured pre-pause position. No game behavior assertion was weakened.

## Direct screenshots

These are captures of the actual deployed Unity game, not source previews:

![Render Chrome arena at 1920x1080](evidence/render/chrome-arena-1920x1080.png)

![Render Edge Home at 1366x768](evidence/render/msedge-home-1366x768.png)

![Render Chrome paused after real focus loss](evidence/render/chrome-focus-paused.png)

Additional screenshots in each evidence folder cover pause, dodge, wall collision, Home after return and both viewport sizes.

## Remaining limitations and historical diagnostics

There are **no remaining Phase 0 blockers**. Every final browser report retains six nonfatal `WebGL: INVALID_ENUM: getInternalformatParameter: invalid internalformat` format-query warnings. Zero console errors or unresolved deployment errors remain. Unity startup logs retain a licensing-client signature/token-update diagnostic followed by successful Personal entitlement resolution, and the first import records automatic URP global-settings creation. These messages are disclosed rather than filtered into an artificial warning-free result. Sanitized logs omit session/correlation/machine identifiers only.

The earlier exit-198 licensing log and diagnostic screenshots are historical, clearly labeled in evidence/history. Subsequent real runs supersede them. Sustained 60 FPS and memory benchmarks have not been measured and are not claimed; complete browser profiling belongs to later work in the blueprint. Combat, weapons, enemies, saves, a ten-wave mission, mobile and LAN are outside Phase 0 and remain unimplemented.
