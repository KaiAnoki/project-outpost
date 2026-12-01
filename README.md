# Project Outpost

Project Outpost is an original single-player, ten-wave PC browser shooter built in Unity 6000.3.26f1. It has WASD movement, mouse aim, dodge, two weapons, reload, Overdrive, three enemy types, a wave-10 Core Warden, pause, victory, defeat and replay. Original primitive art and Phase 0 are retained.

## Current readiness

The December 1 readiness closure is on `phase1-readiness-closure`, based on `phase1-combat` at 8e0ee20. The seven existing unaccepted Phase 2 commits at ddda047 on `phase2-browser-vertical-slice` are preserved. No Phase 2 or mobile features were added in this closure.

See [current results](docs/PHASE1_CLOSURE_RESULTS.md), [status](docs/STATUS.md), [Mac handoff](docs/MAC_HANDOFF.md) and [required evidence](docs/PHASE1_CLOSURE_CHECKLIST.md). Windows Chrome/Edge target-machine execution is required before unconditional approval. October results remain historical evidence.

The existing preview is [outpost-pc-preview.onrender.com](https://outpost-pc-preview.onrender.com/). Verify its build ID against the current results before testing.

## Open and test

Clone the closure branch or extract the complete source ZIP and add the folder containing Assets, Packages and ProjectSettings to Unity Hub. Install pinned Apple silicon Unity 6000.3.26f1 with Web Build Support. Start in Assets/_Project/Scenes/Bootstrap.unity and let Unity regenerate its cache.

    export UNITY_EDITOR=/Applications/Unity/Unity-6000.3.26f1/Unity.app/Contents/MacOS/Unity
    bash BuildScripts/run-unity.sh EditMode
    bash BuildScripts/run-unity.sh PlayMode
    unset OUTPOST_SOURCE_COMMIT
    bash BuildScripts/run-unity.sh Web
    npm ci
    npm test

Unity tests, verification-tool unit tests, local browser execution and final deployed acceptance are distinct results. Use the checklist commands to reproduce each gate. [Phase 0 acceptance](docs/PHASE0_ACCEPTANCE.md) and [historical Phase 1 acceptance](docs/PHASE1_ACCEPTANCE.md) retain earlier records.
