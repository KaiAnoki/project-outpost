# Phase 1 closure evidence checklist

This prospective acceptance list replaces the two historical evidence archives' role in deciding current readiness. It does not prove their original contents were complete. Keep their verified hashes and the December 1 audit unchanged.

Review one final build throughout. Every required row needs a result, tester/platform, UTC time, build ID, source commit, commands, and raw evidence path. A missing or failed row prevents unconditional approval. Record the reviewer and decision for the completed list. A machine-produced inventory alone cannot approve gameplay.

| Required gate | Required evidence |
| --- | --- |
| Source baseline and preserved later work | Remote refs before/after, exact parent Git SHA, clean source tree, Phase 2 unchanged at ddda047 or separately reviewed newer head |
| Actual pinned Mac Unity | Fresh EditMode.xml and PlayMode.xml plus complete logs and editor revision; passed/failed/skipped/inconclusive counts |
| Final export identity | Unity Web build log, build-info.json, source commit, SHA-256 inventory of every exported file |
| Local changed-build acceptance | Local browser report, both full ten-wave input missions, all attacks/enrage, Overdrive, defeat/restart, replay, weapons, reload, dodge, pickups, console/network records and screenshots |
| Fullscreen recovery | check-fullscreen report: actual browser denial without activation, no page exception, retry succeeds, windowed play usable |
| Genuine focus safety | focus report and PAUSED screenshot, active movement and fire before actual tab switch, measured focus loss, resumed simulation with neither held action repeating, release and fresh inputs work |
| Current Windows Chrome | check-windows Chrome report, real Windows OS/CPU/browser data, two full runs, all interactions and diagnostics |
| Current Windows Edge | check-windows Edge report with the same requirements |
| Verified 1080p performance | Actual backing canvas 1920x1080 throughout each target run, raw rAF intervals and defined 1% low, Unity frame samples, managed/JS/WASM peaks, load time and bytes; distinguish them from total resident memory |
| Existing Render deployment | Preview commit, live deployment ID/status, root and every asset identical to tested export, all HTTP statuses and SHA-256 values |
| Final live acceptance | Repeat the complete browser, focus, fullscreen and two-mission checks on the final published build; local results alone do not close this row |
| Complete deliverables | Tracked source ZIP independently matches Git tree; preview ZIP independently matches export inventory; evidence ZIP matches this reviewed list and its itemized manifest; no unsafe/duplicate archive entries |
| Diagnostics decision | Classify WebGL warnings, optional URP shader logs, allocations and local server aborts with current evidence and platform limits |

## Running checks

Install pinned Node dependencies with `npm ci`. Run `npm test` for verification-tool unit tests. These are not Unity tests.

Mac: set UNITY_EDITOR to the actual 6000.3.26f1 binary, then run `bash BuildScripts/run-unity.sh EditMode`, `PlayMode`, and `Web` separately. OUTPOST_SOURCE_COMMIT must identify the committed source used for export.

Browser: set OUTPOST_EXPECTED_BUILD_ID, OUTPOST_BROWSER_EVIDENCE and OUTPOST_BROWSER_CHANNELS=chrome. Run `node BuildScripts/check-fullscreen.mjs URL`, then `OUTPOST_FULL_RUNS=2 OUTPOST_REQUIRE_1080=1 node BuildScripts/check-combat.mjs URL`. Input is real keyboard/mouse; telemetry is read-only.

On the developer's Windows desktop, install current 64-bit Chrome and Edge and run `node BuildScripts/check-windows.mjs https://outpost-pc-preview.onrender.com/` with OUTPOST_EXPECTED_BUILD_ID and OUTPOST_BROWSER_EVIDENCE set. The runner refuses a Mac. Fullscreen uses the actual browser API; canvas dimensions are checked before and throughout each mission. A mismatch fails. Set the display to 1920x1080 and 100% scaling if the browser's backing canvas does not match. Save monitor/GPU/hardware details with the report. Do not substitute a 1080p browser window.

The frame report measures browser animation callbacks plus Unity telemetry under the input automation load. It is not GPU timing. Managed, JS and WASM readings overlap and must not be added into total memory. Capture Task Manager/Chrome Task Manager peak resident memory separately when that metric is needed. Long soak and broader GPUs remain later profiling unless a current target fails.

The original historical evidence ZIPs remain authenticated byte snapshots with unresolved intended inventories. This current checklist and fresh evidence replace them for acceptance, subject to explicit review of each row.

## Windows operator commands for this exact deployed build

Use the complete closure source ZIP on the developer's Windows desktop. Open PowerShell in the ProjectOutpost folder containing package.json. Install Node and current 64-bit Chrome/Edge if they are not already available, then run:

```powershell
npm ci
$env:OUTPOST_EXPECTED_BUILD_ID = '3a334c17a2654af8b929964ca8351845'
$env:OUTPOST_BROWSER_EVIDENCE = 'TestResults/windows-final'
node BuildScripts/check-windows.mjs https://outpost-pc-preview.onrender.com/
```

Keep the browser foreground and the desktop unlocked throughout. The runner performs two complete missions in each browser and checks the actual backing canvas at 1920x1080 throughout. It fails if those requirements are unmet. Save the entire windows-final evidence folder, plus physical display resolution, Windows version, GPU/driver and hardware details. Its report includes OS kernel, CPU, RAM, browser version, build identity, actual render dimensions, raw frame intervals and scoped memory values. Broader GPU compatibility and total process resident memory require separately identified measurements.

Return both browser reports and screenshots for review; do not treat executing the command or installing dependencies as a pass. If Windows or either browser is unavailable, retain the exact blocker. Do not substitute Mac results or a cloud/virtual GPU benchmark for the specified developer desktop performance gate.

## December 7 delivery clarification

Use PHASE1_DELIVERY_HANDOFF.md for the complete Windows sequence, including separate native fullscreen rejection/retry in Chrome and Edge and recorded targeted health-pickup/dodge scenarios. The combat runner alone does not prove every targeted scenario. The final receipt identifies the packaged head; the deployed preview commit can differ from the current web-preview branch head when later changes are outside WebPreview. Current retained Mac/live results are December 1/2 UTC; December 7 checks do not claim new Unity execution or missions.
