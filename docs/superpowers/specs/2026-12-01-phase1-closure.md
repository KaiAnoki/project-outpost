# Phase 1 readiness closure

Approved by the user's instruction to implement the December 1 closure review.
Preserve the exact Phase 1 baseline 8e0ee20 and all seven unaccepted Phase 2 commits at ddda047. Implement only fullscreen error recovery and maintained verification/evidence tools. No combat redesign, mobile integration, or Phase 2 features.

Fullscreen success must enter actual browser fullscreen. A denied, unavailable, or synchronously throwing API must leave windowed play available, explain recovery, allow retry, and create no unhandled rejection. Pending clicks must not duplicate requests.

Focus verification must use actual tab focus change, prove held movement and fire before switching, capture PAUSED after return, prove simulation resumes while held actions remain stopped, and prove fresh input after release.

Fresh actual pinned Unity tests and a new Web export must identify the exact committed source. Changed-build browser checks and final deployed acceptance are separate gates. Preserve old audit evidence. Windows Chrome and Edge and actual 1920x1080 render profiling cannot pass without execution on appropriate hardware. Historical evidence completeness is replaced for approval by an explicit reviewed gate/evidence list, never inferred from ZIP contents.
