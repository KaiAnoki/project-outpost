import test from 'node:test';
import assert from 'node:assert/strict';
import {assertRenderTarget,summarizeFrames,requireWindows} from './acceptance-metrics.mjs';
test('1080p gate rejects a 1080p viewport with a smaller backing canvas',()=>{
 assert.throws(()=>assertRenderTarget({renderWidth:1280,renderHeight:720,viewportWidth:1920,viewportHeight:1080},1920,1080),/render target/);
 assert.doesNotThrow(()=>assertRenderTarget({renderWidth:1920,renderHeight:1080},1920,1080));
});
test('raw frame summary includes slow tail rather than averaging rolling averages',()=>{
 const f=summarizeFrames([...Array(99).fill(10),100]);assert.equal(f.count,100);assert.equal(f.meanMs,10.9);assert.equal(f.onePercentLowFps,10);assert.equal(f.maxMs,100);
});
test('Windows platform gate refuses Mac or an absent build identity',()=>{
 assert.throws(()=>requireWindows('darwin','abc'),/Windows hardware/);assert.throws(()=>requireWindows('win32',''),/build ID/);assert.doesNotThrow(()=>requireWindows('win32','abc'));
});
test('terminal counters allow victory cleanup of surviving summons',async()=>{
 const {assertTerminalCounters}=await import('./acceptance-metrics.mjs');
 assert.doesNotThrow(()=>assertTerminalCounters({spawned:101,kills:100,alive:0,cleared:10,victoryEvents:1,defeatEvents:0}));
 assert.throws(()=>assertTerminalCounters({spawned:99,kills:100,alive:0,cleared:10,victoryEvents:1,defeatEvents:0}),/kills exceed/);
});
