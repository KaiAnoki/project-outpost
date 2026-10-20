# Project Outpost initiation plan

Goal: prepare the first Unity PC Web foundation from the supplied blueprint, without substituting another engine or claiming an unbuilt game is playable.

Contract: `docs/WAVE_SHOOTER_BLUEPRINT.md`. The user's instruction is to initiate that blueprint. Its first executable gate is Phase 0. Phase 1 implementation follows a running foundation.

Architecture: Bootstrap loads Home; Home opens Arena01. Each scene has a small scene entry component. Arena construction, desktop input, player motion, camera follow, and pause UI have separate owners. All movement and dodge values live in one PlayerConfig asset. Pure dodge timing rules can be exercised without the Unity runtime.

Stack: Unity 6000.3.26f1, URP 17.3.0, Input System 1.20.1, Test Framework 1.4.6. These are proposed exact pins; editor resolution and compilation remain unverified until Unity is installed. The editor release was checked against Unity's release API on 2026-10-20.

## Tasks

- [x] Write and execute pure C# dodge timing checks, then implement the timing rule.
- [x] Create Unity project structure, stable asset metadata, Bootstrap/Home/Arena01 scene files, and PlayerConfig.
- [x] Add desktop input, collision-aware movement, aim, dodge, bounded camera, home, pause, focus handling, and clearly marked primitive art. Runtime verification pending.
- [x] Add Unity edit-mode and play-mode test sources. Execution blocked by missing editor.
- [x] Add reproducible editor setup, Web export, local HTTP server, export validation, and a Render static-site configuration that refuses to publish an absent export. Unity execution pending.
- [x] Validate source integrity and the real pure C# rules, record blockers, and prepare the full source handoff.

## Review focus

- Focus loss must clear commands and leave the simulation paused until explicit resume.
- Holding a movement or dodge key while resuming must not trigger an unexpected dash.
- Diagonal movement must be normalized, and dodge must stop at geometry.
- Returning to Home must restore time scale and dispose input actions and generated resources.
- A missing or failed Unity export must fail deployment validation rather than publish a placeholder page.

## Gate and deferred work

Phase 0 cannot pass without Unity import, editor tests, Web export, local HTTP execution, and an actual Render browser test. Unity Hub, the editor, and Web Build Support are absent on this computer. Render workspace discovery succeeds, but no workspace is selected or modified and no service is provisioned. This handoff stops at that gate. Combat, waves, boss, progression, mobile, and networking are pending.
