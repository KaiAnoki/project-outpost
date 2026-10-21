# Project Outpost: MacBook Air handoff

Prepared October 21, 2026 for a 2025 MacBook Air with an Apple M4 chip. This transfers development of the same Unity project; it does not begin iOS/mobile integration.

## Get the project onto your Mac

Recommended: clone the private Git repository so source history and future pushes remain available. Sign in to GitHub as an account that can access KaiAnoki/project-outpost. In Terminal:

```bash
mkdir -p ~/Developer
cd ~/Developer
git clone --branch phase1-combat https://github.com/KaiAnoki/project-outpost.git ProjectOutpost
cd ProjectOutpost
```

If Terminal asks to install Apple's command line developer tools, accept that installation and rerun the commands. GitHub Desktop can also clone the repository; select the phase1-combat branch afterward. The main branch still contains the completed Phase 0 source. The current Phase 1 work is on phase1-combat.

Alternatively, transfer ProjectOutpost-mac-handoff.zip to the Mac using a USB drive, cloud storage or another file-transfer method. Double-click the ZIP and move the extracted ProjectOutpost folder to ~/Developer. This ZIP contains complete source, Unity metadata, package pins, settings, documentation and evidence. It excludes Git history, Windows-generated Library/Temp caches and the generated Web export. A Git clone is preferable for continuing development.

## Install and open Unity

1. Install [Unity Hub for macOS](https://unity.com/download).
2. Sign in and activate an eligible Unity license in Hub on this Mac. A Windows license/cache is not transferred in the ZIP.
3. Install **Unity 6000.3.26f1, Apple silicon**, with **Web Build Support**. Use the [exact release page](https://unity.com/releases/editor/whats-new/6000.3.26f1) if Hub's regular list does not show it. Keep the pinned version.
4. Install Rosetta 2 if prompted. Unity's [6.3 system requirements](https://docs.unity3d.com/6000.3/Documentation/Manual/system-requirements.html) list it as required on Apple silicon, including the native editor.
5. In Hub, add the local ProjectOutpost folder containing Assets, Packages and ProjectSettings, then open it. Let Unity import and regenerate Library for macOS. Do not copy the Windows Library directory.
6. Open Assets/_Project/Scenes/Bootstrap.unity, enter Play mode and choose Start mission.

Controls: WASD move, mouse aim, left click fire, Space dodge, R reload, Q switch weapon, E Overdrive, Escape pause. macOS Unity/editor/browser compatibility has not been executed from the Windows machine; rerun the tests on the Mac.

## Native Mac terminal commands

Install Node.js if you want to build/serve/test Web output. Close Unity before batch commands against the same project. From ProjectOutpost:

```bash
bash BuildScripts/run-unity.sh Prepare
bash BuildScripts/run-unity.sh EditMode
bash BuildScripts/run-unity.sh PlayMode
bash BuildScripts/run-unity.sh Web
node BuildScripts/serve-preview.mjs
```

The launcher defaults to /Applications/Unity/Hub/Editor/6000.3.26f1/Unity.app/Contents/MacOS/Unity. Override UNITY_EDITOR if your Hub install directory differs. It waits for the editor, checks its exit code, and requires fresh passing NUnit XML for tests. Its shell dispatch is checked on Windows using Git Bash; an actual Mac Unity run is still required.

For browser checks, install desktop Chrome and Edge and then:

```bash
npm ci --ignore-scripts
OUTPOST_BROWSER_EVIDENCE=TestResults/mac-local node BuildScripts/check-combat.mjs http://127.0.0.1:8080
```

The existing .ps1 launchers are the Windows workflow. Use run-unity.sh on the Mac rather than their Windows editor defaults.

## Exact continuation state

- Completed Phase 0 is preserved in Git and docs/PHASE0_ACCEPTANCE.md.
- Phase 1 combat code is implemented and Windows Unity suites pass: EditMode 23/23 and PlayMode 19/19, zero failed/skipped.
- Windows local Chrome and Edge each passed 11 combat checks, including actual enemy-caused defeat/restart, reload/switch, pause, focus and fullscreen. Source-syntax/standalone checks are supplementary.
- Phase 1 Web build b88087a8456c455baa95ae6435a4148b comes from Unity source f2923d417a02e0fbd720e99bfeac1b9270969f9c, timestamp 2026-10-20T22:26:57.9822321Z.
- Latest deployment is https://outpost-pc-preview.onrender.com, Render Static Site srv-dbbtkeafngtc73a58nsg in My Workspace, branch web-preview. It serves prebuilt Unity files only. Auto-deploy is off.
- Exact deployed preview commit: 565ad6f2bb19653ccd32c5a890f37ae9f38d6d60. Live deploy: dep-dbbuqh5pkucs73bo7pdg, finished 2026-10-20T22:38:04.036214Z.
- All six deployed files match local SHA-256, recorded in docs/evidence/phase1/render-asset-integrity.json. Git attributes now preserve export bytes during publishing.
- Local native gzip/MIME headers fixed an Edge fallback request abort. Edge's actual Render request completed successfully through Unity fallback; diagnostic evidence is retained.
- Two complete deployed playthroughs, final remote browser acceptance and full frame-time/memory observations are **pending**. The first partial run was deliberately stopped to correct export byte preservation. No completed ten-wave playthrough is claimed.
- The browser bot was improved to lead moving targets using observed positions. That latest automation change is preserved, but full-run behavior is not yet proven.
- Phase 2 has not started. No backend, paid infrastructure, networking or mobile work was added.

To resume in Codex on the Mac, open this local folder and paste:

> Continue Project Outpost Phase 1 from docs/MAC_HANDOFF.md and docs/PHASE1_LEDGER.md. Read docs/PHASE1_REQUEST.md and the blueprint. Preserve existing work. Verify the pinned Apple silicon Unity editor and run the actual Mac tests. Complete the pending browser acceptance, at least two full input-driven ten-wave playthroughs on the existing Render URL, boss victory, replay, defeat/restart, focus, performance and artifact integrity checks. Fix actual defects, rebuild/redeploy if needed, update evidence and deliver a verified source ZIP. Do not claim Phase 1 complete until its acceptance gate passes, and do not start Phase 2.

The development project must be opened from the Mac's local folder. This chat has no direct access to your MacBook, so copying/cloning and the first Mac import require action on that machine.
