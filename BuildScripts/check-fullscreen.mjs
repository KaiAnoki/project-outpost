import assert from 'node:assert/strict';
import {mkdirSync,writeFileSync} from 'node:fs';
import {resolve,join} from 'node:path';
import {createRequire} from 'node:module';
import {renderDimensions} from './acceptance-metrics.mjs';
const require=createRequire(import.meta.url);
const {chromium}=require('playwright');const {PNG}=require('pngjs');
const url=process.argv[2]||'http://127.0.0.1:8080';
const output=resolve(process.env.OUTPOST_BROWSER_EVIDENCE||'TestResults/fullscreen');mkdirSync(output,{recursive:true});
const report={url,platform:process.platform,startedUtc:new Date().toISOString(),pageErrors:[],console:[],failedRequests:[]};
const browser=await chromium.launch({channel:process.env.OUTPOST_BROWSER_CHANNELS||'chrome',headless:false});
const context=await browser.newContext({viewport:{width:1920,height:1080},deviceScaleFactor:1});
const page=await context.newPage();report.browserVersion=browser.version();
page.on('pageerror',e=>report.pageErrors.push(e.message));page.on('console',m=>report.console.push({level:m.type(),text:m.text()}));page.on('requestfailed',r=>report.failedRequests.push({url:r.url(),error:r.failure()?.errorText}));
try {
 await page.goto(url,{waitUntil:'domcontentloaded'});
 await page.waitForFunction(()=>document.querySelector('#loading')?.style.display==='none',null,{timeout:180000});
 report.build=await(await context.request.get(new URL('build-info.json',url).href)).json();
 if(process.env.OUTPOST_EXPECTED_BUILD_ID)assert.equal(report.build.buildId,process.env.OUTPOST_EXPECTED_BUILD_ID);
 const cdp=await context.newCDPSession(page);await cdp.send('Emulation.setFocusEmulationEnabled',{enabled:false});await page.bringToFront();
 await page.waitForFunction(()=>document.hasFocus());
 await page.waitForFunction(()=>!navigator.userActivation.isActive,null,{timeout:15000});
 // No input activation has occurred in this fresh document. The real browser rejects
 // the native API request; no requestFullscreen stub or synthetic event is used.
 const activationState=await cdp.send('Runtime.evaluate',{expression:'JSON.stringify({focused:document.hasFocus(),fullscreenEnabled:document.fullscreenEnabled,activation:navigator.userActivation.isActive})',returnByValue:true,userGesture:false});
 report.rejectionBefore=JSON.parse(activationState.result.value);
 assert.equal(report.rejectionBefore.activation,false);
 await cdp.send('Runtime.evaluate',{expression:"document.getElementById('fullscreen').onclick()",awaitPromise:true,userGesture:false});
 await page.waitForFunction(()=>document.getElementById('fullscreen-status').textContent.includes('keep playing'));
 assert.equal(await page.evaluate(()=>!!document.fullscreenElement),false);
 assert.equal(await page.getByRole('button',{name:'Fullscreen',exact:true}).isEnabled(),true);
 report.rejectionMessage=await page.locator('#fullscreen-status').textContent();
 await page.screenshot({path:join(output,'fullscreen-denied.png')});
 let home=false;
 for(let i=0;i<150;i++){
  const png=PNG.sync.read(await page.locator('canvas').screenshot());let cyan=0;
  for(let y=Math.floor(png.height*.16);y<png.height*.25;y++)for(let x=Math.floor(png.width*.07);x<png.width*.9;x++){
   const j=(y*png.width+x)*4,[r,g,b]=png.data.subarray(j,j+3);if(r<155&&g>140&&b>170&&g>r*1.8)cyan++;
  }
  if(cyan>20){home=true;break;}await page.waitForTimeout(200);
 }
 assert.ok(home,'Windowed Home did not render after fullscreen rejection');
 const box=await page.locator('canvas').boundingBox();
 const click=(x,y)=>page.mouse.click(box.x+x*box.width/1280,box.y+y*box.height/720);
 await click(320,441);await page.waitForFunction(()=>window.outpostSnapshot?.scene==='Arena01');
 await click(900,500);await page.waitForTimeout(200);
 if(await page.evaluate(()=>window.outpostSnapshot.paused))await page.keyboard.press('Escape');
 report.windowedBefore=await page.evaluate(()=>window.outpostSnapshot);
 await page.keyboard.down('d');await page.mouse.down();await page.waitForTimeout(400);await page.keyboard.up('d');await page.mouse.up();await page.waitForTimeout(150);
 report.windowedAfter=await page.evaluate(()=>window.outpostSnapshot);
 assert.ok(report.windowedAfter.px>report.windowedBefore.px+.5,'Windowed movement failed after rejection');
 assert.ok(report.windowedAfter.shots>report.windowedBefore.shots,'Windowed fire failed after rejection');
 await page.screenshot({path:join(output,'fullscreen-denied-windowed-play.png')});

 await page.getByRole('button',{name:'Fullscreen',exact:true}).click();
 await page.waitForFunction(()=>!!document.fullscreenElement,null,{timeout:5000});await page.waitForTimeout(700);
 report.successDimensions=await renderDimensions(page);assert.equal(await page.locator('#fullscreen-status').textContent(),'');
 await page.screenshot({path:join(output,'fullscreen-success.png')});
 await page.evaluate(()=>document.exitFullscreen());await page.waitForFunction(()=>!document.fullscreenElement);
 assert.equal(await page.evaluate(()=>document.querySelector('#loading').style.display),'none');
 assert.equal(report.pageErrors.length,0,JSON.stringify(report.pageErrors));assert.equal(report.failedRequests.length,0);
 report.result='Passed';
} catch(error){report.result='Failed';report.failure=error.stack;process.exitCode=1;}
finally {report.finishedUtc=new Date().toISOString();writeFileSync(join(output,'fullscreen-report.json'),JSON.stringify(report,null,2));await browser.close();console.log(JSON.stringify({result:report.result,dimensions:report.successDimensions,failure:report.failure},null,2));}
