# Current Mac handoff, December 7, 2026

Continue Phase 1 closure from `phase1-readiness-closure`, based on `phase1-combat` at 8e0ee20acecf8cf4013f76b059c55bba32bb6f3f. The later `phase2-browser-vertical-slice` branch at c3d964f8686fe7eeae2eb29fb8911f67df93d823 preserves ddda047 and remains unaccepted. See [delivery handoff](PHASE1_DELIVERY_HANDOFF.md) for current refs and package verification. No new Phase 2 or mobile work belongs in this closure branch.

Read [current closure results](PHASE1_CLOSURE_RESULTS.md), [status](STATUS.md), and the [evidence checklist](PHASE1_CLOSURE_CHECKLIST.md) first. October completion statements below describe the historical build. They do not approve a changed build or current Windows performance.

The pinned editor is `/Applications/Unity/Unity-6000.3.26f1/Unity.app/Contents/MacOS/Unity`. Set UNITY_EDITOR to that path. If game code or the Web template changes, run the EditMode and PlayMode actions separately, then the Web action using the exact committed source. The unchanged tested binary retains its December 1/2 results; packaging and documentation updates do not require a rebuild. `run-unity.sh Web` derives HEAD when OUTPOST_SOURCE_COMMIT is unset. Do not leave the old hard-coded source stamp in your environment. Let each machine regenerate Library/PackageCache; source archives exclude generated caches.

Run `npm ci`, `npm test`, `check-fullscreen.mjs`, and the maintained combat tools described in the checklist. The real focus scenario uses another tab, not minimize. Windows checks require the actual Windows desktop; Mac results cannot close that gate.

## Historical October handoff

# Project Outpost: Mac handoff and reproducibility

Updated October 22, 2026. This is the same Unity project and retains completed Phase 0. Phase 1 PC browser combat passed; Phase 2 and mobile integration have not started.

## Mac setup completed

The official Apple silicon **Unity 6000.3.26f1** editor is installed at /Applications/Unity/Unity-6000.3.26f1/Unity.app/Contents/MacOS/Unity, with Web Build Support. Unity Personal activation is working. The project imported successfully on this Mac and regenerated Library/PackageCache. Do not transfer a Windows Library directory or include generated caches in the source ZIP.

The complete tracked project is in the private KaiAnoki/project-outpost repository on phase1-combat and in the verified ProjectOutpost-phase1-source.zip deliverable. To continue elsewhere, clone the branch or extract the ZIP, then add its project folder in Unity Hub. Assets, Packages and ProjectSettings identify the project root.

    git clone --branch phase1-combat https://github.com/KaiAnoki/project-outpost.git ProjectOutpost
    cd ProjectOutpost
    export UNITY_EDITOR=/Applications/Unity/Unity-6000.3.26f1/Unity.app/Contents/MacOS/Unity
    bash BuildScripts/run-unity.sh Prepare
    bash BuildScripts/run-unity.sh EditMode
    bash BuildScripts/run-unity.sh PlayMode
    export OUTPOST_SOURCE_COMMIT=3b59328cd4c4663adad0c519119bc11420d62795
    bash BuildScripts/run-unity.sh Web

Close the interactive editor before batch commands against the same project. The Mac runs passed EditMode 24/24 and PlayMode 20/20 with zero failed, skipped or inconclusive cases. The final Web export build ID is c76a2eedb02c4f4b9cc78e967f7671d4. Build logs and NUnit XML are in the Phase 1 evidence package.

Open Assets/_Project/Scenes/Bootstrap.unity to play in Unity. Controls: WASD move, mouse aim, left click fire, Space dodge, R reload, Q switch weapons, E Overdrive, Escape pause. The deployed PC build is https://outpost-pc-preview.onrender.com/ on the existing Render Static Site srv-dbbtkeafngtc73a58nsg. Its live deployment is dep-dbcgdonavr4c73cik5u0; auto-deploy remains off. The server hosts static Unity files only.

For the exact acceptance record, see [Phase 1 acceptance](PHASE1_ACCEPTANCE.md). Six deployed files match the tested export byte-for-byte. Two final-build input-driven ten-wave missions passed. A real native Chrome tab switch, including a held movement key during the tab click, paused safely without stuck movement after Resume. The Mac minimize-based focus probe is unreliable and is not counted.
