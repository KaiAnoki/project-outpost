import assert from 'node:assert/strict';
import {join} from 'node:path';

// Real browser focus, held inputs and read-only Unity telemetry. No synthetic blur.
export async function verifyFocusSafety({page,context,output,prefix='focus'}) {
 const report={};const snap=()=>page.evaluate(()=>window.outpostSnapshot);
 const pause=ms=>page.waitForTimeout(ms);
 const other=await context.newPage();
 try {
  const cdp = await context.newCDPSession(page);
  await cdp.send('Emulation.setFocusEmulationEnabled', {enabled:false});
  await page.bringToFront();
  await pause(200);
  report.beforeFocus = await page.evaluate(() => ({hidden: document.hidden, focused: document.hasFocus()}));
  assert.equal(report.beforeFocus.focused,true,'Game did not have genuine focus before holding inputs');
  if((await snap()).paused){await page.keyboard.press('Escape');await pause(200);}
  if((await snap()).weapon!=='pulse-rifle'){await page.keyboard.press('q');await pause(1000);}
  report.before=await snap();
  assert.equal(report.before.paused,false,'Game was paused before holding inputs');
  report.renderDimensions=await page.locator('canvas').evaluate(c=>({renderWidth:c.width,renderHeight:c.height,cssWidth:c.clientWidth,cssHeight:c.clientHeight,dpr:devicePixelRatio,viewportWidth:innerWidth,viewportHeight:innerHeight}));
  await page.keyboard.down('d');
  await page.mouse.down();
  await pause(400);
  report.heldBeforeSwitch = await snap();
  assert.ok(report.heldBeforeSwitch.px>report.before.px+.5,'Held movement was not active before switch');
  assert.ok(report.heldBeforeSwitch.shots>report.before.shots,'Held fire was not active before switch');
  await other.goto('about:blank');
  await other.bringToFront();
  await pause(400);
  report.hiddenFocus = await page.evaluate(() => ({hidden: document.hidden, focused: document.hasFocus()}));
  report.hiddenSnapshot = await snap();
  await page.bringToFront();
  await pause(300);
  report.returnFocus = await page.evaluate(() => ({hidden:document.hidden, focused:document.hasFocus(), active:document.activeElement?.tagName}));
  report.returnSnapshot = await snap();
  await page.screenshot({path: join(output,`${prefix}-paused.png`)});
  assert.ok(report.hiddenFocus.hidden || !report.hiddenFocus.focused, 'Game retained browser focus after actual tab change');
  assert.equal(report.returnSnapshot.paused, true, 'Game did not pause after actual tab switch');
  await page.keyboard.press('Escape');
  await pause(200);
  report.resumedFocus = await page.evaluate(() => ({hidden:document.hidden, focused:document.hasFocus(), active:document.activeElement?.tagName}));
  assert.equal(report.resumedFocus.active,'CANVAS','No canvas keyboard focus on Resume');
  assert.equal(report.resumedFocus.focused,true,'Browser did not regain real focus');
  report.resumedStart = await snap();
  await pause(1500);
  report.resumedEnd = await snap();
  await page.screenshot({path: join(output,`${prefix}-resumed.png`)});
  assert.ok(report.resumedEnd.time > report.resumedStart.time + 1, 'Simulation did not resume');
  assert.ok(Math.hypot(report.resumedEnd.px-report.resumedStart.px, report.resumedEnd.pz-report.resumedStart.pz) < .12, 'Movement resumed without release');
  assert.equal(report.resumedEnd.shots, report.resumedStart.shots, 'Firing resumed without release');
  await page.keyboard.up('d');
  await page.mouse.up();
  await pause(200);
  await page.locator('canvas').click({position:{x:600,y:400}});
  await pause(200);
  const released = await snap();
  await page.keyboard.down('d');
  await pause(300);
  await page.keyboard.up('d');
  report.afterFreshPress = await snap();
  assert.ok(report.afterFreshPress.px > released.px + .5, 'Fresh movement did not work after release');
  await page.mouse.down();
  await pause(350);
  await page.mouse.up();
  report.afterFreshFire = await snap();
  assert.ok(report.afterFreshFire.shots > report.afterFreshPress.shots, 'Fresh fire did not work after release');
  await page.keyboard.down('d');
  await page.keyboard.press('Space');
  await pause(100);
  await page.keyboard.up('d');
  report.afterDodge = await snap();
  assert.ok(report.afterDodge.dodge > 3, 'Live dodge did not start its cooldown');

  report.result='Passed';return report;
 } finally {
  await page.keyboard.up('d');await page.mouse.up();await other.close();
 }
}
