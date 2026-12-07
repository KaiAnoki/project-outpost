# Phase 1 readiness closure, updated December 7, 2026

Finalization checks on December 7 revalidated the unchanged source, export and live assets and refreshed the delivery evidence. Unity and gameplay results below were executed December 1/2 UTC, not rerun December 7. Updated after the Mac was unlocked. Dates in raw evidence are UTC; the resumed checks finished on December 2 UTC, still December 1 in America/New_York.

## Decision and remaining approval conditions

**Ready only after specified conditions.** The available Mac and final Render checks passed. Unconditional Phase 1 approval remains blocked by current Windows Chrome, Windows Edge and performance on the specified developer Windows desktop. This task has only an arm64 Mac executor, no attached Windows machine or VM. Missing execution is not a reproduced gameplay defect. No critical gameplay defect was reproduced.

| Priority | Issue and impact | Required action | Evidence needed to close | Approval effect |
| --- | --- | --- | --- | --- |
| 1 | Windows Chrome behavior is unverified | Run the exact final deployment with check-windows.mjs on the developer desktop | Current browser/OS/hardware identity, two real-input ten-wave wins, controls/focus/diagnostics report | Blocks unconditional approval |
| 1 | Windows Edge behavior is unverified | Run the same required checks in current 64-bit Edge | Edge report and screenshots for this exact build | Blocks unconditional approval |
| 1 | Developer Windows 1080p performance is unverified | Measure actual 1920x1080 backing canvas throughout sustained play | Raw frame intervals, scoped memory, load time and hardware/display/GPU details | Blocks unconditional approval; Mac results cannot replace it |
| Closed | Fullscreen denial escaped as an unhandled exception | Native promise recovery implemented and tested | Actual live denial, continued windowed movement/fire, successful retry, zero page exceptions | Passed on tested Mac |
| Closed | Minimize-based focus probe was unreliable | Maintained actual second-tab test implemented | Active movement/fire before loss, PAUSED capture, held actions stopped after Resume, fresh input after release | Passed on final deployment |
| Closed for current evidence role | Historical ZIPs lack independent intended inventories | Use a prospective reviewed acceptance evidence list and new verified package | Checklist, gate review, independent source/export inventories and per-file hashes | Current method established; original historical intent remains unresolved |
| Later profiling | Known allocations, optional shader diagnostics and broader GPU behavior | Investigate against measurements; optimize if a target fails | Profiles/long-soak and representative GPU results | No critical Mac defect reproduced; Windows target remains required |

## Source, build and deployment

- Original Phase 1 branch/head: `phase1-combat` / `8e0ee20acecf8cf4013f76b059c55bba32bb6f3f`, preserved as the original baseline. Current phase1-combat is 9de71310049fcec6d02cd819cacb060879567024 after evidence publication updates.
- Closure source branch: `phase1-readiness-closure`. The complete source ZIP and external receipt identify its final documentation head; the compiled source is `2a93753c8eb6fbcc9edc6a3b7cf015b3fa99a898`.
- Existing unaccepted later work: `phase2-browser-vertical-slice` / `c3d964f8686fe7eeae2eb29fb8911f67df93d823`, whose parent ddda047 retains the seven development commits. Later evidence sanitization does not accept that branch. This task leaves the branch untouched.
- Unity editor: actual Apple silicon `6000.3.26f1`, revision `de8167e7440c`.
- Unity Web build: `3a334c17a2654af8b929964ca8351845`, exported `2026-12-01T22:20:32.1746550Z`.
- Deployed preview commit: `8d54bedad6cb7f0ce6b744df485acc475c1d937d`. Current web-preview branch head is `0112a9483e5e0ee52d08e2bc2303e66438c64a79`; all seven exported files remain identical.
- Existing Render Static Site: `srv-dbbtkeafngtc73a58nsg`; deployment `dep-dc7kpeu7bikc73aium00`, status live.
- Preview: https://outpost-pc-preview.onrender.com/.

Product changes are confined to the Web template and fullscreen controller. Combat C#, scenes, project settings, package pins and Phase 0 remain unchanged. All 183 tracked runtime asset/package/settings files were checked against the compiled source. Subsequent source commits contain QA tools and documentation. No new Phase 2 or mobile work was performed.

The controller owns the actual browser fullscreen promise, catches denial, shows a nonfatal accessible message, permits retry and blocks duplicate pending clicks. The maintained focus test uses an actual second tab with focus emulation disabled. It never substitutes minimize or synthetic blur. Windows tooling refuses non-Windows execution and requires both browsers, two full missions each, the expected build ID and continuously checked actual 1920x1080 render size.

## Actual Mac Unity and tool tests

Real pinned-editor EditMode: **24 passed, 0 failed, 0 skipped, 0 inconclusive**, December 1 at 22:17:33 UTC. Real pinned-editor PlayMode: **20 passed, 0 failed, 0 skipped, 0 inconclusive**, 22:17:50–55 UTC. Fresh NUnit XML and complete logs are retained. The seven foundation cases remain included. License activation worked without further user action.

Those real Unity tests cover the source used for the unchanged exported game. They were not replaced by source checks or simulated launchers. The 14 checked-in Node verification-tool tests passed independently; one additional QA routing regression passed. Neither count is called a Unity test. Unity focus-related cases cover rules and direct pause behavior; actual held movement and fire across real focus loss are established separately by browser execution.

A separate read-only whole-branch reviewer found no Critical, Important or Minor code findings. It independently checked the 14 tool tests, actual Unity XML, source/export relationship and local asset hashes. It withheld pending execution judgments at that time. The executor subsequently inspected the completed raw browser results and independent package checks.

## Final deployed acceptance

Fresh headed Chrome **158.0.8127.90** on Apple M4/macOS 26.7.1 ran the actual deployed game. Both missions used measured **1920x1080**, DPR 1, with dimensions checked at entry, throughout every input loop and in performance samples. Run 2 used the visible Replay button. No health, damage, wave, time or other gameplay state was injected.

| Run | Duration | Waves | Spawned / killed / victory cleanup | Arcs / pulses / summons | Enrage | Overdrives | Victory events | Final HP |
| --- | --- | --- | --- | --- | --- | ---: | ---: | ---: |
| 1 | 422.405 s | 1–10 | 100 / 99 / 1 | 2 / 2 / 2 | Yes | 7 | 1 | 82 |
| 2 | 406.349 s | 1–10 | 99 / 99 / 0 | 2 / 2 / 1 | Yes | 7 | 1 | 76 |

Both ended with ten cleared waves and zero living enemies. Run 1's one surviving summon was removed by legitimate victory cleanup; it was not counted as a kill or a duplicate spawn. Terminal counters and Unity unique-ID tests passed. Live observations are sampled, not an exhaustive proof across every possible seed.

Both weapons fired in each run. The same final-deployment session passed independent movement/aim, reload, switching, Home transitions, pause/resume, actual enemy-caused defeat and restart, layouts and native fullscreen. No observed soft lock or duplicate victory occurred. The completed mission report contains **0 console errors, 0 page exceptions, 0 failed requests and 0 HTTP asset errors**.

### Genuine held-input focus safety

Before an actual tab switch, held D moved 1.920 m and held left mouse fired 3 shots. Genuine document focus changed true to false to true. The returned screenshot visibly shows PAUSED. After Resume while both controls remained held, simulation advanced 1.50 s while movement changed 0.00 m and shot count changed 0. Release followed by fresh movement and fire worked. This was real tab focus loss; document.hidden remained false, so visibilitychange in isolation and physical hardware holds are not separately claimed.

### Fullscreen recovery, pickup and dodge

The live fullscreen probe measured genuine focus, fullscreen support and no transient activation. A real native request without activation was denied. It showed recovery text with no page exception, then windowed D movement advanced 2.00 m and firing produced three shots. A genuine button click retried successfully at 1920x1080. No fullscreen API stub or synthetic rejection counted as browser evidence.

The targeted live health pickup healed **93 to 100 HP** after actual enemy damage and kills. Its first attempt died because the automation walked straight into west cover and stopped firing. That complete failed attempt is retained. The trace and ArenaFactory bounds identified the blocked input route. A QA-only route around static cover was verified, and the actual rerun healed successfully. Game code and pickup behavior were not changed.

A targeted live Skitter windup was evaded with actual D/Space input. Dodge cooldown began at 3.934 s, health remained 100, and the attacker settled to Recover. The observed 7.185 m includes walking after the configured dash; it is not claimed as dash distance. Fresh Unity cases separately verify dash distance, collision, cooldown and invulnerability.

## Sustained deployed performance and memory

| Run | Raw browser frame intervals | Mean | p95 | Defined 1% low |
| --- | ---: | ---: | ---: | ---: |
| 1 | 25,339 | 16.6660 ms | 18.6 ms | 53.46 FPS |
| 2 | 24,376 | 16.6660 ms | 18.6 ms | 53.46 FPS |

The frame values are requestAnimationFrame callback intervals under automation, not GPU timings. The 1% low is 1000 divided by the mean of the slowest ceil(1% of intervals). Unity rolling frame statistics are also retained separately; they are not mislabeled as global raw percentiles.

Across **165 memory/frame samples**, peak managed heap was **2,854,912 bytes**, Chrome JS heap **80,028,039 bytes**, and WASM buffer **69,730,304 bytes**. Managed peak was the same in each run and WASM stayed fixed; JS peak rose from 78,542,963 to 80,028,039 bytes. This does not establish an unbounded leak. JS readings can be quantized; these heaps overlap and must not be summed into total resident memory. Long soak, total process RSS and broader GPU coverage remain limitations.

Export payload totals **7 files / 13,816,899 bytes**. The fresh harness reported 4201 ms from navigation through Home/arena readiness, including UI interaction. It is not a download-only timing. Post-mission HTTP verification again compared every asset and root page byte-for-byte with the tested Unity export. All returned HTTP 200. Preview Git blob inventory also matches exactly.

These are actual Mac 1080p results. The blueprint's developer Windows desktop performance target remains unverified.

## Diagnostics assessment

The complete deployed combat report retains **six WebGL INVALID_ENUM format warnings** and three unsupported optional URP shader log pairs for CoreCopy, StencilDitherMaskSeed and HDRDebugView. The shader messages include ERROR text in console.log; they were not silently filtered or counted as console.error. Rendered gameplay and both victories passed. These are noncritical observations on this Mac, with Windows GPU behavior still required.

The deliberate fullscreen denial emits the expected no-user-gesture warning, with no unhandled page exception. One earlier isolated local startup/fullscreen probe also emitted a drawArrays/no-buffer warning; it is preserved as GPU follow-up, not silently erased or generalized into the final combat count.

Unity's build log retains AtomicSafetyHandle type-database resolution diagnostics during cache/build-data regeneration. Actual tests and export succeeded. Investigate recurring cache/package diagnostics or any runtime regression; no current combat defect is established from them.

Telemetry and indicator allocations remain profiling follow-up. Optimize if target measurements justify it, then rebuild and repeat acceptance if product code changes. Historical custom gzip-server aborts remain unexplained; this export passed plain local serving and final Render loading with zero failed requests. They do not establish a current deployed asset fault.

## Gate review

| Required gate | Result | Raw evidence in current evidence folder |
| --- | --- | --- |
| Correct baseline and preserved later work | Passed | Final refs, source commit/tree metadata, runtime-source-integrity.json |
| Actual pinned Mac Unity suites | Passed | EditMode.xml/log, PlayMode.xml/log, unity-results.json |
| New Unity Web export | Passed | Web.log, build-info.json, asset verification |
| Two local changed-export missions | Passed | combat-local/chrome-report.json, both victory captures |
| Fullscreen denial, windowed recovery and retry | Passed | fullscreen-live/fullscreen-report.json and three captures |
| Genuine held-input focus safety | Passed | combat-live/chrome-report.json focus section, PAUSED/resumed captures |
| Current Windows Chrome | Unverified | No attached Windows executor; windows-environment-blocker.json |
| Current Windows Edge | Unverified | Same hardware blocker; no Mac substitution |
| Specified Windows 1080p performance | Unverified | Actual Mac data available, required Windows desktop unavailable |
| Live deployment status and every asset/root | Passed | Render status, preview tree, assets-live-final/asset-verification.json |
| Two final live missions and full interaction coverage | Passed | combat-live/chrome-report.json and complete wave/victory captures |
| Complete source, preview and current evidence archives | Verified at packaging | Independent Git/export inventories, reviewed checklist, SHA-256 manifests and external receipt |
| Diagnostics assessment | Passed for observed Mac scope | Complete browser/Unity logs, explicit platform and profiling limits |

The current reviewed evidence list has **10 Passed, 0 Failed and 3 Unverified gates** after archive verification. Historical setup failures and the failed pickup input strategy remain explicit raw records; they are not hidden or counted as Unity failures.

## Evidence completeness and next actions

The prospective PHASE1_CLOSURE_CHECKLIST.md and ACCEPTANCE-REVIEW.json define the intended current acceptance evidence independently of archive contents. Source is checked against the full current remote Git tree; preview is checked against the Unity export; evidence is checked against its reviewed list and per-file manifest. Original source, preview, historical evidence and December 1 independent audit archives are preserved unchanged.

The two historical evidence ZIPs still lack independent original intended inventories. Their byte integrity is established; their original completeness is not retroactively proven by generating new manifests. The reviewed current evidence replaces their role in deciding readiness.

1. Run the supplied exact-build Windows commands on the developer's Windows desktop in current Chrome and Edge. Keep real 1920x1080 rendering throughout, preserve raw reports/screenshots and hardware details.
2. Review those results, close the three remaining rows only if they pass, then refresh status and verified evidence/source packages.
3. If product code or the Web template changes, rerun affected regression checks, actual Unity suites, create a new Unity export/source/build stamp, verify all assets, and repeat local and final deployed acceptance. Documentation-only changes do not require another Unity build.
4. After Phase 1 approval, carry only reviewed shared fixes into the preserved Phase 2 branch and audit its existing features separately. This closure does not accept those features.

**Verdict: Phase 1 blocked until the specified Windows conditions pass.**

See PHASE1_DELIVERY_HANDOFF.md for the final package contract and Windows operator steps. The external receipt records the exact final source commit, SHA-256 hashes and archive counts. December 7 publication checks cover sanitized evidence copies; retained raw test timestamps and outcomes are unchanged.
