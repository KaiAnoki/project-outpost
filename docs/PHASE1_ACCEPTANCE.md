# Current acceptance notice, December 7, 2026

The following October record is historical evidence. Current readiness is governed by [closure results](PHASE1_CLOSURE_RESULTS.md) and the [closure checklist](PHASE1_CLOSURE_CHECKLIST.md). Required Windows target-machine checks remain open until actually executed. No unconditional Phase 1 approval or acceptance of the existing Phase 2 branch is implied.

December 7 finalization retains the completed post-unlock Mac/live results and rechecks source/export/deployment integrity. Read [delivery handoff](PHASE1_DELIVERY_HANDOFF.md) before using any older ZIP. The final receipt, reviewed evidence and archive verification identify the current packages. No new Unity test or complete gameplay run is claimed for December 7.

## Historical October acceptance record

# Phase 1 acceptance evidence

**Status: Phase 1 PC combat passed on October 22, 2026 (America/New_York).** Phase 0 remains intact. Phase 2 and mobile integration have not started.

## Exact build and deployment

| Item | Verified value |
| --- | --- |
| Unity editor | 6000.3.26f1, Apple silicon, with Web Build Support |
| Tested game-source commit | 3b59328cd4c4663adad0c519119bc11420d62795 on phase1-combat |
| Unity Web build ID | c76a2eedb02c4f4b9cc78e967f7671d4 |
| Build timestamp | 2026-10-21T18:38:46.7948800Z |
| Tested preview commit | 14cb025a751bb16ff6d390cac239db090b3663b7 on web-preview |
| Render service / live deployment | srv-dbbtkeafngtc73a58nsg / dep-dbcgdonavr4c73cik5u0 |
| Live URL | https://outpost-pc-preview.onrender.com/ |

The published index.html, build-info.json, loader, data, framework and WebAssembly files all returned HTTP 200 and matched the tested Unity export byte-for-byte by SHA-256. The six files total 13,815,846 bytes. The root URL serves the same index.html. See render-asset-integrity-final.json in the Phase 1 evidence package.

## Actual Mac Unity execution

The official pinned editor and Web Build Support module were installed. Unity Personal was activated on this Mac. The project imported and regenerated its macOS Library/PackageCache (about 1.3 GB). From the project root, with Unity closed before each batch run:

    export UNITY_EDITOR=/Applications/Unity/Unity-6000.3.26f1/Unity.app/Contents/MacOS/Unity
    bash BuildScripts/run-unity.sh Prepare
    bash BuildScripts/run-unity.sh EditMode
    bash BuildScripts/run-unity.sh PlayMode
    export OUTPOST_SOURCE_COMMIT=3b59328cd4c4663adad0c519119bc11420d62795
    bash BuildScripts/run-unity.sh Web

Fresh NUnit XML from **actual Mac Unity** reports EditMode **24 passed, 0 failed, 0 skipped, 0 inconclusive** and PlayMode **20 passed, 0 failed, 0 skipped, 0 inconclusive**. The XML and logs are copied into the evidence package. The final Web build completed and BuildScripts/validate-export.mjs passed. Earlier Windows 23/23 and 19/19 results are historical evidence, not substitutes for these Mac runs.

The focus repair was tested red then green: an EditMode regression first failed because a held movement vector resumed after pause; MovementReleaseGate made it pass. A PlayMode test confirms the Web browser focus callback pauses the arena. Final 24/24 and 20/20 counts were rerun after the last game-code change and before the final build.

## Final deployed browser acceptance

Headed Chrome on the Mac ran the real Render URL with keyboard and mouse input. The Mac scratch copy of BuildScripts/check-combat.mjs omitted only its unreliable minimize-focus check; combat assertions and input-driven runs were unchanged. The final report is final-build-deployed/chrome-report.json in the evidence package. Equivalent command:

    OUTPOST_FULL_RUNS=2 OUTPOST_BROWSER_CHANNELS=chrome \
    OUTPOST_EXPECTED_BUILD_ID=c76a2eedb02c4f4b9cc78e967f7671d4 \
    OUTPOST_BROWSER_EVIDENCE=TestResults/final-build-deployed \
    node BuildScripts/check-combat.mjs https://outpost-pc-preview.onrender.com/

The final deployment passed **12 browser checks**: load, Home-to-arena, independent movement and mouse aim, both weapons, manual reload, switch, pause, layout, fullscreen, return Home and fresh mission, enemy-caused defeat and restart, two complete missions, and console/network checks. A separate final-deployment input check observed Space dodge cooldown beginning at 3.95 seconds after a real key press.

| Complete run | Duration | Waves | Enemy types seen | Boss attacks | Overdrive | Result |
| --- | ---: | --- | --- | --- | ---: | --- |
| 1 | 446.935 s | 1–10 | Skitter, Spitter, Bulwark, Core Warden | 2 arcs, 2 pulses, 1 summon; enraged | 7 | Victory once, 10 cleared, 0 alive |
| 2 | 432.928 s | 1–10 | Skitter, Spitter, Bulwark, Core Warden | 2 arcs, 2 pulses, 2 summons; enraged | 7 | Victory once, 10 cleared, 0 alive |

Both runs used gameplay input, not health or wave mutation. Run 2 started through replay after run 1 victory. Run 1 ended with 99 spawned and 99 kills; run 2 ended with 101 spawned, 100 kills and 0 alive because victory cleanup removed one surviving summon. Neither run had a duplicate victory event, duplicate boss, soft lock, page exception, failed request, HTTP error or browser console.error.

## Real focus-loss check

The final build was opened in native Chrome, without a simulated blur event. A genuine click to another browser tab displayed **PAUSED** on return. For the held-input edge case, native computer input held D across the actual tab click (the CUA click key option with durationMs 1200), released it on the other tab, then returned and clicked Resume. The paused capture shows full health and 30/30 ammo. After Resume, wave 1 advanced from preparing to five enemies spawned and the pilot took 7 damage, while the pilot stayed at the same arena position and ammo remained 30/30. Held movement did not resume unexpectedly while simulation continued. The cyan pilot's screen centroid moved only 0.065 pixel between resumed captures 2.1 seconds apart. Captures: focus-held-real2-paused.jpg, focus-held-real2-resume-t0.jpg and focus-held-real2-resume-t2.jpg; hashes and measurement are in focus-held-real-final.json. The Mac minimize automation was excluded because Chrome falsely reported document.hasFocus() as true; no focus pass relies on that automation or synthetic events.

## Sustained performance and diagnostics

Chrome yielded 175 samples across the two complete runs. Mean reported frame time was **16.667 ms**; the 95th percentile of sampled frame-time p95 values was **19 ms**. Peak Unity managed heap was **2.734 MiB**, peak Chrome JavaScript heap **75.311 MiB**, and WebAssembly heap stayed at **66.5 MiB**. These are observations from this Mac/browser, not a minimum-device guarantee.

There were six nonfatal Chrome WebGL INVALID_ENUM warnings. Unity also logged three unsupported optional URP shader names (CoreCopy, StencilDitherMaskSeed, HDRDebugView) as console log text. The rendered game, combat checks and both victories worked. Browser console errors, page exceptions, failed requests and HTTP errors were zero. A custom local gzip server produced ERR_ABORTED for some .unityweb requests; retesting the identical export through a plain static server passed 10 local checks without request errors. The Render deployment had no such failures. These diagnostics are retained in the evidence package.
