import {requireWindows} from './acceptance-metrics.mjs';
requireWindows(process.platform,process.env.OUTPOST_EXPECTED_BUILD_ID);
process.env.OUTPOST_BROWSER_CHANNELS='chrome,msedge';
process.env.OUTPOST_FULL_RUNS='2';
process.env.OUTPOST_REQUIRE_1080='1';
await import('./check-combat.mjs');
