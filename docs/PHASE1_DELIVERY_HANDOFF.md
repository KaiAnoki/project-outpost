# Phase 1 delivery handoff, December 7, 2026

## Decision

**Phase 1 blocked.** Three required gates remain Unverified: current Windows Chrome, current Windows Edge, and sustained 1920x1080 rendering/performance on the developer's Windows desktop. No Windows executor or VM is attached to this arm64 Mac. Missing execution is not a proven gameplay bug.

The retained December 1/2 UTC results passed 24 EditMode and 20 PlayMode tests, two local and two final deployed ten-wave missions, focus safety with held movement/fire, fullscreen denial/recovery, pickup, dodge, replay and enemy-caused defeat/restart. No critical gameplay defect was reproduced. December 7 performs integrity, tool-test and delivery verification, not new Unity or browser missions.

## Package contract

The outputs directory contains:

- ProjectOutpost-phase1-closure-source.zip: complete tracked source at the final closure branch head. Open the ProjectOutpost folder in Unity Hub. Library, package cache, node_modules and generated builds are excluded. Regenerate dependencies locally.
- ProjectOutpost-phase1-closure-web-preview.zip: all seven files from the tested Unity export. Serve over HTTP; do not open index.html through file://.
- ProjectOutpost-phase1-closure-evidence.zip: retained complete acceptance reports, screenshots and logs, including successful post-unlock checks and the failed pickup input strategy, plus current integrity checks and the reviewed gate list.
- ProjectOutpost-phase1-closure-receipt.json: final source commit, compiled source/build ID, archive counts, sizes and SHA-256 hashes.
- ProjectOutpost-phase1-closure-manifest.json and ProjectOutpost-phase1-closure-verification.json: source/export inventories and independent comparison results.
- ProjectOutpost-Phase1-Closure-2026-12-07.md: current closure report. The older December 1 report path is replaced by the same current report to prevent use of its stale pre-unlock status.

Verify source entry names and Git blob hashes against the recorded remote tree, preview files against the tested export and evidence against EVIDENCE-INTENDED.json and its manifest. The retained verify-delivery.py script repeats the checks with the outputs directory and authoritative checkout supplied as arguments. Whole-archive SHA-256 hashes are external to the archives to avoid self-reference. Packaging verification cannot turn an Unverified gameplay gate into Passed.

Publication copies use the checked-in sanitizer. SANITIZATION-PROVENANCE.json records original and sanitized SHA-256 values. Raw private originals remain in local TestResults; sanitized copies retain run dates, outcomes and build IDs. Original historical source/audit/evidence archives remain preserved. Historical evidence ZIPs still have no independent original intended inventory; their authenticated bytes do not prove original completeness. The prospective reviewed acceptance list governs current readiness.

## Final identity

The external receipt gives the final documentation/source-package head on phase1-readiness-closure. The compiled game source is 2a93753c8eb6fbcc9edc6a3b7cf015b3fa99a898 and build ID is 3a334c17a2654af8b929964ca8351845. They differ because later commits update QA, publication tooling and documentation, without changing the 183 runtime files.

The deployed preview is 8d54bedad6cb7f0ce6b744df485acc475c1d937d, Render deployment dep-dc7kpeu7bikc73aium00, service srv-dbbtkeafngtc73a58nsg. Current web-preview head 0112a9483e5e0ee52d08e2bc2303e66438c64a79 adds evidence publication changes outside WebPreview. Every exported file is unchanged. The existing Phase 2 branch c3d964f8686fe7eeae2eb29fb8911f67df93d823 remains preserved and unaccepted.

## Run the remaining Windows checks

Use the developer's actual Windows desktop. Install current Chrome and Edge and Node, extract the complete source ZIP, and open PowerShell in ProjectOutpost. Keep the desktop unlocked and browser foreground; set the physical display to 1920x1080 and 100% scaling if needed. The test measures canvas dimensions and fails mismatches.

```powershell
npm ci
if ($LASTEXITCODE -ne 0) { throw 'Dependency installation failed' }
$env:OUTPOST_EXPECTED_BUILD_ID = '3a334c17a2654af8b929964ca8351845'
$env:OUTPOST_BROWSER_EVIDENCE = 'TestResults/windows-final'
node BuildScripts/check-windows.mjs https://outpost-pc-preview.onrender.com/
if ($LASTEXITCODE -ne 0) { throw 'Windows combat acceptance failed; retain all evidence' }
foreach ($channel in @('chrome','msedge')) {
    $env:OUTPOST_BROWSER_CHANNELS = $channel
    $env:OUTPOST_BROWSER_EVIDENCE = "TestResults/windows-fullscreen-$channel"
    node BuildScripts/check-fullscreen.mjs https://outpost-pc-preview.onrender.com/
    if ($LASTEXITCODE -ne 0) { throw "Fullscreen acceptance failed for $channel" }
}
```

The combat runner uses real keyboard/mouse input, two complete missions per browser, actual tab focus loss, replay, enemy-caused defeat/restart and exact render dimensions. The separate fullscreen runs prove native rejection, continued windowed movement/fire, and successful retry in each browser. A command finishing is not acceptance until reports are reviewed.

Supplement both browsers with a recorded real-input health pickup after enemy damage and a visible dodge through or away from an enemy windup. Record health before/after, cooldown, attacker behavior, screenshots and build identity. The combat runner does not independently prove these targeted scenarios. Do not relabel Mac targeted results as Windows execution. Preserve console/network observations for supplements as well.

Save the entire Windows evidence directories, Windows/browser versions, CPU, GPU/driver, physical display settings, RAM and tester/time. Retain raw frame intervals and memory samples. Compare to the blueprint's target of 60 FPS at actual 1080p. Do not invent a percentile threshold. Report mean, p95/p99/worst, 1% low calculation, stalls and heap behavior. Browser rAF intervals are not GPU timing; managed/JS/WASM readings overlap and are not total resident memory. Collect process memory separately if claiming it. Virtual/cloud GPU results cannot close the specified desktop performance gate.

Return the evidence for review. Only after all three Windows gates pass may the acceptance review, docs and packages be refreshed to approve Phase 1. If a genuine runtime/template defect needs a fix, run actual pinned Unity suites, build a new export from committed source, verify locally, publish to the existing service, verify every live byte, and repeat final acceptance on the changed build. Audit the preserved Phase 2 work separately after Phase 1 closes.
