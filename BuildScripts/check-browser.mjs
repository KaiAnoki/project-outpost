import assert from 'node:assert/strict';
import { mkdirSync, writeFileSync } from 'node:fs';
import { resolve, join } from 'node:path';
import { createRequire } from 'node:module';
const require = createRequire(import.meta.url);
const { chromium } = require('playwright');
const { PNG } = require('pngjs');

const url = process.argv[2] || 'http://127.0.0.1:8080';
const channels = (process.env.OUTPOST_BROWSER_CHANNELS || 'chrome,msedge').split(',');
const output = resolve(process.env.OUTPOST_BROWSER_EVIDENCE || 'TestResults/browser');
mkdirSync(output, { recursive: true });
const results = [];
function cyanPosition(buffer) {
  const png = PNG.sync.read(buffer);
  let xSum = 0, ySum = 0, count = 0;
  for (let y = Math.floor(png.height * 0.3); y < png.height * 0.82; y++) {
    for (let x = Math.floor(png.width * 0.025); x < png.width * 0.975; x++) {
      const i = (y * png.width + x) * 4;
      const [r,g,b] = png.data.subarray(i, i + 3);
      if (r < 155 && g > 140 && b > 170 && g > r * 1.8) { xSum += x; ySum += y; count++; }
    }
  }
  assert.ok(count > 30, `No rendered cyan pilot found, matching pixels: ${count}`);
  return {x:xSum/count,y:ySum/count,pixels:count};
}
function changedFraction(first, second) {
  const a = PNG.sync.read(first), b = PNG.sync.read(second);
  assert.equal(a.width, b.width); assert.equal(a.height, b.height);
  let changed = 0;
  for (let i = 0; i < a.data.length; i += 4) {
    if (Math.abs(a.data[i]-b.data[i])+Math.abs(a.data[i+1]-b.data[i+1])+Math.abs(a.data[i+2]-b.data[i+2]) > 18) changed++;
  }
  return changed/(a.width*a.height);
}
function homeIsRendered(buffer) {
  const png = PNG.sync.read(buffer);
  let count=0;
  for(let y=Math.floor(png.height*0.16);y<png.height*0.25;y++) {
    for(let x=Math.floor(png.width*0.07);x<png.width*0.9;x++) {
      const i=(y*png.width+x)*4, r=png.data[i],g=png.data[i+1],b=png.data[i+2];
      if(r<155&&g>140&&b>170&&g>r*1.8) count++;
    }
  }
  return count>20;
}
for (const channel of channels) {
  const report = {channel,url,headless:false,startedUtc:new Date().toISOString(),checks:[],console:[],pageErrors:[],failedRequests:[],responses:[]};
  const browser = await chromium.launch({channel,headless:false});
  report.browserVersion = browser.version();
  const context = await browser.newContext({viewport:{width:1366,height:768},deviceScaleFactor:1});
  const page = await context.newPage();
  const cdp = await context.newCDPSession(page);
  await cdp.send('Emulation.setFocusEmulationEnabled',{enabled:false});
  page.on('console', message => {
    if (['warning','error'].includes(message.type())) report.console.push({level:message.type(),text:message.text()});
    if(message.type()==='error'&&report.console.filter(entry=>entry.level==='error').length<=3) console.error(`${channel}: console error ${message.text()}`);
  });
  page.on('pageerror', error => report.pageErrors.push(error.message));
  page.on('requestfailed', request => report.failedRequests.push({url:request.url(),error:request.failure()?.errorText}));
  page.on('response', response => {
    if (response.url().startsWith(new URL(url).origin)) report.responses.push({url:response.url(),status:response.status(),type:response.headers()['content-type'],encoding:response.headers()['content-encoding'] || null});
  });
  const canvas = page.locator('#unity-canvas');
  const check = name => { report.checks.push(name); console.log(`${channel}: PASS ${name}`); };
  const shot = async name => { await page.screenshot({path:join(output,`${channel}-${name}.png`),fullPage:true}); return canvas.screenshot(); };
  async function clickCanvas(x,y) {
    const box = await canvas.boundingBox();
    await page.mouse.click(box.x + box.width*x/1280,box.y + box.height*y/720);
    await page.waitForTimeout(300);
  }
  async function aim() {
    const box = await canvas.boundingBox();
    await page.mouse.move(box.x+box.width*0.73,box.y+box.height*0.35);
    await page.waitForTimeout(100);
  }
  async function waitForHome() {
    const deadline=Date.now()+30000;
    while(Date.now()<deadline) {
      if(homeIsRendered(await canvas.screenshot())) return;
      await page.waitForTimeout(200);
    }
    throw new Error('Home did not render after the Unity splash screen');
  }
  async function enterArena() { await clickCanvas(320,441); await page.waitForTimeout(400); await aim(); }
  async function returnHome() {
    await page.keyboard.press('Escape'); await page.waitForTimeout(150);
    await clickCanvas(640,462); await clickCanvas(640,462);
  }
  try {
    const start = Date.now();
    await page.goto(url,{waitUntil:'domcontentloaded'});
    await page.waitForFunction(() => document.querySelector('#loading')?.style.display === 'none' || document.querySelector('#status')?.textContent.startsWith('Unable to load'),null,{timeout:180000});
    const loadStatus=await page.locator('#status').textContent();
    assert.ok(!loadStatus.startsWith('Unable to load'),loadStatus);
    await waitForHome();
    report.loadMilliseconds = Date.now()-start;
    report.build = await (await context.request.get(new URL('build-info.json',url.endsWith('/')?url:url+'/').href)).json();
    if (process.env.OUTPOST_EXPECTED_BUILD_ID) assert.equal(report.build.buildId,process.env.OUTPOST_EXPECTED_BUILD_ID);
    await shot('home-1366x768'); check('Unity Web loads and Home renders at 1366x768');
    await enterArena();
    const initial = cyanPosition(await shot('arena-1366x768'));
    await page.keyboard.down('d'); await page.waitForTimeout(500); await page.keyboard.up('d');
    const moved = cyanPosition(await canvas.screenshot());
    report.rightMovementPixels = moved.x-initial.x;
    assert.ok(moved.x-initial.x > 20,'Holding D did not visibly move the pilot');
    check('Home launches Arena01 and held keyboard input moves the rendered pilot');

    await page.keyboard.press('Escape'); await page.waitForTimeout(200);
    const paused = await shot('paused');
    await page.keyboard.down('d'); await page.waitForTimeout(500); await page.keyboard.up('d');
    assert.ok(changedFraction(paused,await canvas.screenshot()) < 0.001,'Paused image changed while movement was held');
    check('Escape pauses and movement does not advance the paused simulation');
    await page.keyboard.press('Escape'); await page.waitForTimeout(200);
    // Playwright reapplies focus emulation when navigation swaps the renderer.
    // Disable it after the game has loaded so this is a real OS-window focus test.
    await cdp.send('Emulation.setFocusEmulationEnabled',{enabled:false});
    const {windowId} = await cdp.send('Browser.getWindowForTarget');
    await cdp.send('Browser.setWindowBounds',{windowId,bounds:{windowState:'minimized'}});
    await page.waitForTimeout(300);
    report.focusWhileMinimized=await page.evaluate(()=>document.hasFocus());
    assert.equal(report.focusWhileMinimized,false,'Browser did not actually lose focus');
    await cdp.send('Browser.setWindowBounds',{windowId,bounds:{windowState:'normal'}});
    await page.bringToFront(); await page.waitForTimeout(200);
    const focusPaused = await shot('focus-paused');
    assert.ok(changedFraction(paused,focusPaused) < 0.003,'Focus loss did not reproduce the observed paused view');
    const resumeStart = moved;
    await page.keyboard.down('d'); await page.keyboard.down('Space');
    await clickCanvas(640,387); await aim();
    await page.keyboard.up('d'); await page.keyboard.up('Space');
    const resumed = cyanPosition(await canvas.screenshot());
    const resumeMovement = Math.hypot(resumed.x-resumeStart.x,resumed.y-resumeStart.y);
    assert.ok(resumeMovement < 60,'Held Space caused an unintended dodge on resume');
    await page.waitForTimeout(500);
    const released = cyanPosition(await canvas.screenshot());
    assert.ok(Math.hypot(released.x-resumed.x,released.y-resumed.y)<4,'Released input remained stuck after resume');
    report.resumeMovementPixels = resumeMovement;
    check('Real focus loss pauses; explicit resume suppresses held dodge and released input stops');

    const dashStart = cyanPosition(await canvas.screenshot());
    await page.keyboard.down('d'); await page.keyboard.press('Space'); await page.waitForTimeout(200); await page.keyboard.up('d');
    const dashEnd = cyanPosition(await shot('dodge'));
    report.dodgeMovementPixels = dashEnd.x-dashStart.x;
    assert.ok(dashEnd.x-dashStart.x > 60,'Dodge did not visibly displace the pilot');
    await page.keyboard.down('d'); await page.keyboard.press('Space'); await page.waitForTimeout(150); await page.keyboard.up('d');
    const cooldownEnd = cyanPosition(await canvas.screenshot());
    assert.ok(cooldownEnd.x-dashEnd.x < 60,'Dodge cooldown allowed immediate reuse');
    check('Dodge moves the pilot and cannot immediately repeat');

    await page.keyboard.down('d'); await page.waitForTimeout(4000); await page.keyboard.up('d');
    const wall = cyanPosition(await shot('wall-collision'));
    await page.keyboard.down('d'); await page.waitForTimeout(700); await page.keyboard.up('d');
    assert.ok(Math.abs(cyanPosition(await canvas.screenshot()).x-wall.x) < 4,'Pilot continued through the wall');
    check('Arena wall stops sustained movement');
    await returnHome(); await shot('home-after-return');
    for(let run=0;run<2;run++) { await enterArena(); cyanPosition(await canvas.screenshot()); await returnHome(); }
    check('Return Home and two additional arena/replay transitions remain functional');

    await page.setViewportSize({width:1920,height:1080});
    await page.waitForTimeout(300); await shot('home-1920x1080'); await enterArena();
    await shot('arena-1920x1080');
    for (const key of ['w','s','a','d']) {
      const before = cyanPosition(await canvas.screenshot());
      await page.keyboard.down(key); await page.waitForTimeout(300);
      const after = cyanPosition(await canvas.screenshot()); await page.keyboard.up(key);
      assert.ok(Math.hypot(after.x-before.x,after.y-before.y)>3,`${key.toUpperCase()} produced no visible motion`);
    }
    const layout = await page.evaluate(() => ({width:innerWidth,height:innerHeight,scroll:document.documentElement.scrollWidth,scrollHeight:document.documentElement.scrollHeight,rect:(() => { const r=document.querySelector('canvas').getBoundingClientRect();return {width:r.width,height:r.height};})()}));
    assert.ok(layout.scroll<=layout.width,'Page overflows horizontally');
    assert.ok(layout.scrollHeight<=layout.height,'Page overflows vertically');
    assert.ok(Math.abs(layout.rect.width/layout.rect.height-16/9)<0.02,'Game canvas is stretched');
    check('WASD works and layout remains landscape and usable at 1920x1080');

    await page.getByRole('button',{name:'Fullscreen',exact:true}).click();
    await page.waitForTimeout(250);
    assert.ok(await page.evaluate(() => Boolean(document.fullscreenElement)),'Fullscreen did not activate');
    await page.keyboard.press('Escape'); await page.waitForTimeout(150);
    check('Fullscreen control activates the browser Fullscreen API');

    report.resourceTiming = await page.evaluate(() => performance.getEntriesByType('resource').map(entry => ({name:entry.name,duration:entry.duration,encodedBodySize:entry.encodedBodySize,transferSize:entry.transferSize})));
    assert.equal(report.pageErrors.length,0,JSON.stringify(report.pageErrors));
    assert.equal(report.failedRequests.length,0,JSON.stringify(report.failedRequests));
    assert.equal(report.responses.filter(response=>response.status>=400).length,0,'Unresolved HTTP asset errors');
    assert.equal(report.console.filter(entry=>entry.level==='error').length,0,JSON.stringify(report.console));
    check('No page exceptions, failed requests, HTTP asset errors or console errors');
    report.result='Passed';
  } catch(error) {
    report.result='Failed'; report.failure=error.stack;
    await page.screenshot({path:join(output,`${channel}-failure.png`),fullPage:true}).catch(()=>{});
    console.error(`${channel}: FAIL ${error.message}`); process.exitCode=1;
  } finally {
    report.finishedUtc=new Date().toISOString();
    writeFileSync(join(output,`${channel}-report.json`),JSON.stringify(report,null,2));
    results.push({channel,result:report.result,checks:report.checks.length,version:report.browserVersion,buildId:report.build?.buildId});
    await context.close(); await browser.close();
  }
}
console.log(JSON.stringify(results,null,2));
