# Phase 0 acceptance evidence

Updated October 20, 2026. Overall result: **BLOCKED**. Phase 1 has not started.

- **Pinned editor and Web module installed: PASS.** Unity 6000.3.26f1_de8167e7440c and WebGLSupport were verified. Both signed, hash-verified vendor installers exited 0.
- **Core package version checks: PASS.** URP 17.3.0 and Test Framework 1.6.0 match the installed editor. This is a file check, not editor package resolution.
- **Project opens without console errors: BLOCKED.** The actual Prepare launch exits 198 for a missing active Unity license before importing the project.
- **Bootstrap, Home, Arena01, launch and return flow: NOT RUN.** Serialized scene sources exist, but Unity has not loaded them.
- **Movement, diagonal normalization, independent aim, walls and cover: NOT RUN in Unity.** Test sources are supplied but unexecuted.
- **Dodge distance, duration, cooldown and collision: PARTIAL.** Twelve pure C# rule checks pass. CharacterController integration and the 30/60/144 FPS and cover tests have not run.
- **Pause, focus loss, resume and no stuck commands: NOT RUN.** Requires running the actual game.
- **Repeated transitions without duplicate objects or handlers: NOT RUN.** A play-mode regression test is supplied but unexecuted.
- **1366x768 and 1920x1080 usability: NOT RUN.** No rendered-game viewport checks exist.
- **Unity edit-mode and play-mode suites: BLOCKED.** No passing Unity NUnit result files exist.
- **Reproducible Unity Web export: BLOCKED.** Build scripts exist; no real export has been generated.
- **Local Web export opens over HTTP: NOT RUN.** No game build exists to serve.
- **Loading, fullscreen, focus, compression, assets and console: NOT RUN in a browser.** Fixture tests establish validator behavior only.
- **Same build served over Render HTTPS: NOT RUN.** Authorized workspace inspected; no Outpost service provisioned without a real export.
- **Chrome and Edge deployment checks: NOT RUN.** There is no deployed preview URL.
- **Build ID and timestamp: NO BUILD YET.** Source is versioned in the private repository, but no successful export exists to stamp.
- **Performance and running-game screenshots: NOT AVAILABLE.** Runtime execution has not passed licensing.

Every blocked or not-run runtime item must be executed and its observed result recorded before this phase can pass. Source, syntax and fixture checks are not substitutes.
