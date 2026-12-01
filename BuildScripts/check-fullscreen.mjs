import assert from 'node:assert/strict';
import {mkdirSync,writeFileSync} from 'node:fs';
import {resolve,join} from 'node:path';
import {createRequire} from 'node:module';
import {renderDimensions} from './acceptance-metrics.mjs';
const {chromium}=createRequire(import.meta.url)('playwright');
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
 // No input activation has occurred in this fresh document. The real browser rejects
 // the native API request; no requestFullscreen stub or synthetic event is used.
 report.rejectionBefore=await page.evaluate(()=>({focused:document.hasFocus(),fullscreenEnabled:document.fullscreenEnabled,activation:navigator.userActivation.isActive}));
 assert.equal(report.rejectionBefore.activation,false);
 await cdp.send('Runtime.evaluate',{expression:"document.getElementById('fullscreen').onclick()",awaitPromise:true,userGesture:false});
 await page.waitForFunction(()=>document.getElementById('fullscreen-status').textContent.includes('keep playing'));
 assert.equal(await page.evaluate(()=>!!document.fullscreenElement),false);
 assert.equal(await page.getByRole('button',{name:'Fullscreen',exact:true}).isEnabled(),true);
 report.rejectionMessage=await page.locator('#fullscreen-status').textContent();
 await page.screenshot({path:join(output,'fullscreen-denied.png')});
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
