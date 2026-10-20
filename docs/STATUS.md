# Phase 0 status

**PASS — October 20, 2026.** The actual project imports, compiles, passes 4 edit-mode and 7 play-mode tests, exports to Web, and passes 10 checks in both Chrome and Edge over local HTTP and Render HTTPS. Phase 1 has not started.

Preview: https://outpost-pc-preview.onrender.com
Private source: https://github.com/KaiAnoki/project-outpost

Unity Hub 3.22.3.65535, Unity 6000.3.26f1_de8167e7440c and Web Build Support are installed. The actual editor resolved URP 17.3.0, Input System 1.20.1 and Test Framework 1.6.0. Initial licensing exit 198 is historical and resolved. Verified Burst cache recovery is documented and rerunnable without modifying shared caches or engine files.

Repairs established through execution: wait for Unity's actual process exit; synchronize runtime-created physics before movement; preserve native primitive components during Web stripping; fit the canvas within desktop viewports; serve accurate HTTP lengths; and remove favicon request errors. Play-mode regressions cover independent movement/aim, dodge at 30/60/144 FPS, cover collision, cameras, HUD, audio listeners and input actions across scene transitions.

Build `9ff7e4636be6451f87db403722acba0b` comes from Unity source `a9fc7f2ab23c1f526da32102d2ce0774590d543b` at `2026-10-20T21:08:02.2320077Z`. Render preview revision is `49fc091fedb24f3c7096b1c78c0c3a9e9c87f893`, branch `web-preview`. Later commits add tests and evidence only. Every served export file matched the local tested file by SHA-256.

Service `srv-dbbtkeafngtc73a58nsg` is a Static Site in authorized My Workspace. Deploy `dep-dbbtkeqfngtc73a58psg` is live. Render validates and serves prebuilt output; automatic deploys are off. No paid infrastructure or unrelated service was added or modified.

**Remaining Phase 0 blockers: none.** Six nonfatal WebGL format-query warnings per browser run are retained; zero console errors, page exceptions, failed requests or HTTP asset errors occurred. Unity's licensing client logs a token-update diagnostic before resolving the active Personal entitlement successfully. The first import's automatic URP global-settings creation warning is also retained. Logs are not claimed to be warning-free.

Art remains clearly labeled primitive placeholders. Browser loading time and asset transfer are measured; sustained FPS and memory profiling remain later profiling work and are not claimed here. No combat, full mission, progression, saves, mobile or LAN acceptance is claimed. See PHASE0_ACCEPTANCE.md and VALIDATION.txt for observed evidence.
