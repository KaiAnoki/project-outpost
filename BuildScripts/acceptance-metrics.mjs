import assert from 'node:assert/strict';
export function assertRenderTarget(dimensions,width,height){
 assert.equal(dimensions.renderWidth,width,`Actual render target width must be ${width}; viewport size is insufficient`);
 assert.equal(dimensions.renderHeight,height,`Actual render target height must be ${height}; viewport size is insufficient`);
}
export function requireWindows(platform,buildId){
 assert.equal(platform,'win32','Current Windows hardware is required; do not count a Mac run as Windows evidence');
 assert.ok(buildId,'Set OUTPOST_EXPECTED_BUILD_ID to the final tested build ID');
}
export function assertTerminalCounters(s){
 assert.ok(s.spawned>=s.kills,'Observed kills exceed total spawns');
 assert.equal(s.alive,0);assert.equal(s.cleared,10);
 assert.equal(s.victoryEvents,1);assert.equal(s.defeatEvents,0);
}
export function summarizeFrames(frames){
 const sorted=frames.filter(x=>Number.isFinite(x)&&x>0).sort((a,b)=>a-b);
 if(!sorted.length)return {count:0};
 const mean=a=>a.reduce((s,x)=>s+x,0)/a.length;
 const slowest=sorted.slice(-Math.max(1,Math.ceil(sorted.length*.01)));
 return {count:sorted.length,meanMs:mean(sorted),p95Ms:sorted[Math.ceil(sorted.length*.95)-1],p99Ms:sorted[Math.ceil(sorted.length*.99)-1],maxMs:sorted.at(-1),onePercentLowFps:1000/mean(slowest),method:'Browser requestAnimationFrame intervals; 1% low = 1000 / mean of slowest ceil(1% of intervals). Not GPU timing or total process memory.'};
}
export async function renderDimensions(page){
 return page.locator('canvas').evaluate(c=>({renderWidth:c.width,renderHeight:c.height,cssWidth:c.clientWidth,cssHeight:c.clientHeight,dpr:devicePixelRatio,viewportWidth:innerWidth,viewportHeight:innerHeight,fullscreen:!!document.fullscreenElement}));
}
