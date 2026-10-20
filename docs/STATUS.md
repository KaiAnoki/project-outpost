# Phase 0 status

Updated October 20, 2026. Phase 0 verification is in progress. Phase 1 has not started.

Unity Hub 3.22.3.65535, Unity 6000.3.26f1_de8167e7440c and Web Build Support are installed from signed, hash-verified vendor installers. The editor and module installers exited 0.

The initial licensing failure, exit 198, is historical and resolved. Unity now resolves entitlements and imports the real project. The first package import failed inside UPM's Burst extraction. Both the bundled and fresh registry archives matched SHA-1 2f3d916873ea867ff077372df3fe42447ba7d4c6 and passed Python gzip and Node zlib checks. Extracting that verified archive to this project's generated package cache allowed import to succeed. No engine files or shared package cache were changed.

URP 17.3.0, Input System 1.20.1 and Test Framework 1.6.0 have now resolved in the actual editor. Packages/packages-lock.json records the resolved dependency graph.

Unity Prepare exits 0. The real edit-mode suite passes 4/4, and play-mode passes 7/7. Play-mode initially exposed a first-movement collision failure; synchronizing runtime-authored physics transforms in ArenaFactory fixed it. New tests cover movement/aim independence, frame-rate-independent dodge distance, cover collision and repeated transitions. The PowerShell process runner also now waits for the actual Unity process exit, verified with real child-process checks.

The authorized private repository is https://github.com/KaiAnoki/project-outpost. Render workspace My Workspace, tea-d9km7oajnfac739fbrl0, is authorized. Existing services were inspected and no Outpost service exists yet. No unrelated or paid resource was created.

Next: export Unity Web, exercise the real local HTTP build in Chrome and Edge, publish that verified export to Render, and repeat checks at the HTTPS URL. There is no public preview or measured browser result yet. PHASE0_ACCEPTANCE.md will be updated from actual runtime evidence before declaring completion.
