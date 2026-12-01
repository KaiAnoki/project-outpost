# Phase 1 readiness closure implementation

Spec: docs/superpowers/specs/2026-12-01-phase1-closure.md
Baseline: 8e0ee20acecf8cf4013f76b059c55bba32bb6f3f; isolated branch phase1-closure.
Global constraints: preserve Phase 2 branch; keep historical results historical; no invented gates; no Phase 2/mobile work.

### Task 1: Recover fullscreen rejection
Interfaces: Web template loads a small fullscreen controller; controller owns the browser promise and a nonfatal status region.
1. Add behavioral tests for asynchronous rejection, success, retry, pending duplicate clicks, unsupported API and synchronous failure. Run and observe failure before implementation.
Expected: missing controller fails the new tests.
2. Implement native fullscreen request with handled rejection, reset pending state, accessible recovery message. Wire template and maintain fullscreen canvas dimensions.
3. Run Node test suite.
Expected: all tests pass; tests explicitly identify themselves as controller tests, not Unity execution.

### Task 2: Maintain focus and platform evidence
Interfaces: focus helper is shared by combat harness and standalone probe; reports include dimensions, raw animation frame observations, platform and browser identity.
1. Promote successful actual-focus audit into maintained shared scenario; remove minimize block. Keep screenshot and pre/post-input assertions.
2. Make fullscreen transition asynchronous, record render dimensions, enforce optional target requirement, record raw rAF intervals and memory without calling them total process memory.
3. Add Windows runner requiring real win32, both browsers, two full runs, expected build ID and exact 1920x1080 backing canvas. Record unavailable hardware as blocker.
4. Define reviewed acceptance evidence inventory and reproducible archive verifier.
5. Run maintained tools locally and review generated evidence.
Expected: real local focus success or explicit failure; Windows runner refuses Mac; target mismatch fails rather than passing viewport alone.

### Task 3: Rebuild, verify, package
Interfaces: build stamp uses committed source; manifest enumerates exact export; source archive equals tracked Git tree.
1. Commit closure source locally; run actual Mac EditMode and PlayMode, read fresh XML counts; export with pinned Unity editor.
2. Run local input-driven acceptance, genuine focus, actual fullscreen success and browser-policy rejection; capture diagnostics and performance. Repeat deployment acceptance if publishing is authorized.
3. Update status with every completed/open gate and exact IDs. Package source, preview and evidence with verified inventories. Preserve original archives.
Expected: no unconditional readiness claim while Windows/1080/deployment gate is open.

## Review Focus
Check promise rejection consumption, fullscreen sizing and retry; ensure genuine focus loss and live held inputs precede pause assertions; detect false 1080p/Windows claims; verify source/build/ZIP identities; check no Phase 2 work overwritten and no stale results relabeled as changed-build passes.
