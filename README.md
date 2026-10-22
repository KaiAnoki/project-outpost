# Project Outpost

Project Outpost is an original single-player, ten-wave PC browser shooter built in Unity 6000.3.26f1. Phase 1 combat passed on October 22, 2026. Play the verified build at https://outpost-pc-preview.onrender.com/.

The game has independent WASD movement and mouse aim, dodge, a Pulse Rifle and Scatter Cannon, reload, Overdrive, three enemy types, a wave-10 Core Warden, pause, victory, defeat and replay. It uses original primitive placeholder art. Phase 0 remains preserved. Phase 2 and mobile integration have not started.

## Open and test

The complete tracked Unity source is on the private KaiAnoki/project-outpost repository's phase1-combat branch. Install the pinned Apple silicon Unity editor with Web Build Support, activate a Unity license, and open this folder in Unity Hub. Start in Assets/_Project/Scenes/Bootstrap.unity. Let Unity regenerate Library on each machine.

    export UNITY_EDITOR=/Applications/Unity/Unity-6000.3.26f1/Unity.app/Contents/MacOS/Unity
    bash BuildScripts/run-unity.sh Prepare
    bash BuildScripts/run-unity.sh EditMode
    bash BuildScripts/run-unity.sh PlayMode
    export OUTPOST_SOURCE_COMMIT=3b59328cd4c4663adad0c519119bc11420d62795
    bash BuildScripts/run-unity.sh Web

The final Mac Unity suites passed **24/24 EditMode** and **20/20 PlayMode**, with no failed or skipped tests. The final exported Web build c76a2eedb02c4f4b9cc78e967f7671d4 comes from game source commit 3b59328cd4c4663adad0c519119bc11420d62795. The deployed preview commit is 14cb025a751bb16ff6d390cac239db090b3663b7, Render deploy dep-dbcgdonavr4c73cik5u0. All six deployed assets match the tested export. Two input-driven complete ten-wave playthroughs passed on that deployment.

See [Phase 1 acceptance](docs/PHASE1_ACCEPTANCE.md) for commands, focus handling, performance, warnings and evidence. [Mac handoff](docs/MAC_HANDOFF.md) gives the project setup path. [Phase 0 acceptance](docs/PHASE0_ACCEPTANCE.md) remains the historical foundation record.
