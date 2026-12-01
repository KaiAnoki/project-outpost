# Phase 1 readiness closure, December 1, 2026

## Decision

**Unconditional approval remains pending.** Fresh Windows Chrome and Edge execution on the developer's Windows desktop is unavailable on this Mac. Current measurements must be labeled by platform. No new Phase 2 work or mobile integration was performed, and the existing unaccepted Phase 2 branch is preserved.

This document is being completed alongside fresh changed-build execution. See the final status table and evidence package for completed runs; a tool existing in source is not a passing runtime result.

## Baselines and changes

- Original Phase 1 head: `8e0ee20acecf8cf4013f76b059c55bba32bb6f3f`; exact Git tree and commit reconstructed locally from the independently verified ZIP and connected GitHub metadata because CLI credentials were unavailable.
- Closure branch: `phase1-readiness-closure`. Initial compiled source: `2a93753c8eb6fbcc9edc6a3b7cf015b3fa99a898`.
- Existing later branch: `phase2-browser-vertical-slice` at `ddda04751f85b1fe1d2f7928a1bd3c9aa2b7b8cf`; seven commits preserved, not accepted or replaced.
- New Unity Web build: `3a334c17a2654af8b929964ca8351845`, created `2026-12-01T22:20:32.1746550Z` by actual Unity `6000.3.26f1`, revision `de8167e7440c`.

Product changes are confined to the Web template and its fullscreen controller. Combat C#, scenes, settings, package pins and Phase 0 source were unchanged. The controller owns the actual native browser fullscreen promise, catches rejection, gives a nonfatal accessible message, allows retry, and prevents duplicate pending clicks. It does not suppress unrelated page exceptions. Fullscreen canvas dimensions follow the viewport and were measured in the actual export.

Maintained verification tools use a real second tab and genuine browser focus; the minimize probe is removed from combat acceptance. The scenario proves active D movement and fire, loss of focus, visible PAUSED, resumed simulation with held controls still stopped, and working fresh inputs. Windows runs refuse non-Windows hardware and require both current browsers, two runs each, the expected build ID and measured 1920x1080 backing canvas. Reports preserve raw animation callback intervals, memory samples, dimensions and platform identity.

## Fresh results so far

Actual pinned Mac Unity EditMode: **24 passed, 0 failed, 0 skipped, 0 inconclusive**, 22:17:33 UTC. Actual Mac PlayMode: **20 passed, 0 failed, 0 skipped, 0 inconclusive**, 22:17:50–55 UTC. Raw NUnit XML and complete editor logs are required evidence. These preserve the seven foundation tests. No license action was needed.

New export: **7 files, 13,816,899 bytes**. Every locally served file and the root page matched the tested export byte-for-byte over HTTP 200. Uploaded candidate Git blobs were independently checked against local Git blob hashes before any preview ref update.

The actual browser fullscreen denial and retry passed locally. A fresh Chrome document had genuine focus, fullscreen available and no transient activation. A native fullscreen request without activation was rejected, handled without an unhandled page exception, and displayed recovery text. A real click then entered fullscreen at **1920x1080**, DPR 1. Initial test-setup assertions failed twice because Playwright page.evaluate itself granted activation; those failed setup reports are retained. The final probe uses CDP userGesture:false to observe and invoke the actual API. No fullscreen API stub is counted as browser evidence.

## Required open gates

Windows Chrome, Windows Edge and performance on the developer's Windows desktop remain Unverified. The exact blocker is absence of an attached Windows test machine. `check-windows.mjs` explicitly rejects this Mac. Its refusal is not a Windows test pass.

Local and final deployment full-run results, deployment IDs, diagnostics and final archive verification will be added only after execution. Historical December 1 audit runs on the old build remain valid historical evidence and are not substituted for this export.

## Evidence policy and diagnostics

The prospective [closure checklist](PHASE1_CLOSURE_CHECKLIST.md) defines required acceptance evidence independently of existing ZIP entries. The current reviewed gate list and new itemized manifest supersede the two historical evidence ZIPs for the current readiness decision. Their old hashes still authenticate their bytes; their intended original completeness remains unverified.

Six earlier WebGL INVALID_ENUM warnings and unsupported optional URP shader messages were noncritical on the previously tested Mac. Classify this export's actual logs independently. Browser page exceptions, critical console errors, request failures and HTTP asset errors must not be hidden by warning filters. Expected browser diagnostics from a deliberately denied fullscreen request are labeled as test-induced denial diagnostics.

Telemetry/indicator allocations remain a profiling follow-up. Managed, JS and WASM heaps overlap and are not total resident memory. Bounded memory in two missions is not a proof against all leaks. Raw rAF intervals describe browser callbacks under automation, not GPU execution. Historical custom gzip-server aborts were avoided by testing the actual gzip-fallback export through a plain static server; their original root cause remains unproven. Render must independently show no failed requests on this build.

Shared template and QA fixes belong on this Phase 1 closure branch. After closure, carry only reviewed shared changes into the existing Phase 2 branch and audit its features separately. Do not reset that branch from this source ZIP.

## Completed local acceptance

Chrome 158.0.8127.90 on Apple M4 completed two actual input-driven missions on the new export, at measured 1920x1080 DPR 1 throughout. Run 1 lasted 425.607 s, ended at 58 HP with 99 spawned/99 killed; run 2 through Replay lasted 431.856 s, ended at 28 HP with 99 spawned/99 killed. Both cleared waves 1–10, encountered all enemy types, used both weapons, saw every boss attack and enrage, used Overdrive seven times and recorded one victory with zero living enemies. Real defeat/restart, Home, manual reload, pause/resume, focus safety, dodge activation and layouts passed. The genuine focus scenario's returned screenshot visibly shows PAUSED. Raw reports contain zero console errors, page exceptions, failed requests and HTTP errors, six WebGL format warnings and the same three optional URP shader log pairs.

Local raw rAF data: 25,529 intervals with mean 16.6662 ms, p95 18.6 ms and defined 1% low 53.45 FPS in run 1; 25,905 intervals with mean 16.6662 ms, p95 18.6 ms and 1% low 53.46 FPS in run 2. The 170 memory/frame samples peaked at managed 2,867,200 bytes, JS 80,015,232 bytes and WASM 69,730,304 bytes. Every sampled render size was 1920x1080; the harness also checked dimensions each input loop. These are current Mac measurements, not Windows target-machine proof or total resident memory.

The Mac then locked during the strengthened windowed-after-denial probe, which timed out waiting for genuine focus before the denial step. The native UI tool independently confirmed the locked Mac and requested manual unlock. This is an execution blocker, not a reproduced game defect. The earlier actual denial/retry probe passed, and the full local combat report passed. The additional windowed recovery, targeted pickup/evasion probes and final deployment browser acceptance await unlock. Windows hardware remains separately unavailable.

## Current deployment and gate table

Preview commit `8d54bedad6cb7f0ce6b744df485acc475c1d937d` publishes the same tested Unity export. Render Static Site `srv-dbbtkeafngtc73a58nsg` deployment `dep-dc7kpeu7bikc73aium00` reached **live** at 22:40:04 UTC. Automatic deployment remains off; no infrastructure, cost plan or service type was changed. All seven live files and the root page return HTTP 200 and match the tested export byte-for-byte, totaling 13,816,899 asset bytes. Preview Git blob hashes and inventory independently match the export. The previous preview commit/deployment remain recorded for rollback.

| Gate | Result | Raw evidence in current evidence folder |
| --- | --- | --- |
| Correct source baseline and preserved Phase 2 branch | Passed | refs-before-publication.json, runtime-source-integrity.json, final refs |
| Actual Mac Unity EditMode and PlayMode | Passed | EditMode.xml/log, PlayMode.xml/log, unity-results.json; 24/0/0/0 and 20/0/0/0 |
| Verification-tool unit tests | Passed | node-tests.log; 14 passed, distinct from Unity tests |
| New Unity Web export | Passed | Web.log, build-info.json in preview archive, asset-verification.json |
| Two complete local input missions at actual 1080p | Passed | combat-local/chrome-report.json and wave/victory screenshots |
| Real held movement/fire focus safety on changed export | Passed locally | combat-local/chrome-focus-paused.png and focus section of Chrome report; D moved 1.915 m and fired 3 shots before focus loss, zero movement/shots after Resume while still held, fresh input works |
| Native fullscreen rejection/retry | Passed locally | fullscreen-local-final/fullscreen-report.json; zero page errors, retry at 1920x1080 |
| Additional windowed-after-denial and targeted pickup/evasion probes | Unverified | fullscreen-local-windowed failure was setup waiting for focus; native-focus-blocker.json confirms locked Mac. Previous-build targeted results are historical, not fresh passes |
| Actual current Windows Chrome and Edge | Unverified | windows-environment-blocker.json and runner refusal; no attached Windows hardware/executor |
| Developer Windows desktop 1080p performance | Unverified | Mac raw frame/memory data is available; it cannot close the Windows target gate |
| Live deployment status and exact assets/root | Passed | render-deployment.json, publication.json, assets-live/asset-verification.json, candidate-preview-tree.json |
| Final live input missions, fullscreen and focus | Unverified | Mac locked before execution; requires fresh acceptance on build 3a334c17a2654af8b929964ca8351845 |
| Archive integrity and current intended evidence | Verified during packaging | Source against Git tree, preview against export, evidence against reviewed gate list and itemized manifest. Final receipt is outside the ZIP to avoid self-hashing |

## Remaining work in order

1. Unlock the Mac. Rerun the strengthened fullscreen probe, then the prepared targeted pickup and attack-evasion probes on this build. Complete two input-driven missions plus focus/controls checks at the actual Render URL, with exact build ID and 1080p requirement. Save all diagnostics, screenshots and raw frames.
2. Run the final deployment on the developer's Windows desktop in current Chrome and Edge using check-windows.mjs. Include actual render dimensions, sustained frames, memory observations and hardware details. Unavailable hardware is a blocker, not a game failure.
3. Review every required evidence row, update status with fresh raw results, and regenerate verified archives and receipt. No unconditional approval until every required row passes.
4. After acceptance, apply reviewed shared template/QA changes to the preserved Phase 2 branch and audit its existing seven commits separately before accepting its features.

No additional Unity rebuild is needed for documentation or QA-only changes. Any product/controller/template change requires new regression verification, real Unity tests, a new Unity export and source/build stamp, byte verification, local acceptance, publication and repeated final deployment acceptance. Do not reuse these two local missions as passes for a different binary.

## Diagnostics decision on this export

The full local combat report contains only the six WebGL format warnings and optional URP shader logs described above, with both rendered victories and no critical errors. The isolated initial fullscreen probe additionally recorded one WebGL drawArrays/no-buffer warning during startup and a deliberate no-user-gesture warning. Neither was an unhandled exception; the native retry and rendered combat passed. Keep that isolated graphics warning in GPU follow-up and recheck it on Windows. Do not silently reduce its count to the six ordinary combat warnings.

The new build log also records AtomicSafetyHandle type-database resolution diagnostics in Unity Collections while regenerating build data after copying the Mac cache. The actual build succeeded and all actual Unity tests passed. Preserve the complete log; investigate package/cache regeneration if this recurs or a runtime regression appears. No current evidence establishes a combat defect from these diagnostics.

The fresh reviewed prospective evidence list resolves how current approval evidence is specified. It does not resolve or retroactively prove the intended original contents of the two historical evidence ZIPs. Those archives and the December 1 independent audit are preserved unchanged.
