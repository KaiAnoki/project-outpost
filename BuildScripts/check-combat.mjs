import assert from 'node:assert/strict';
import os from 'node:os';
import {verifyFocusSafety} from './focus-safety.mjs';
import {renderDimensions,assertRenderTarget,summarizeFrames,assertTerminalCounters} from './acceptance-metrics.mjs';
import {mkdirSync,writeFileSync} from 'node:fs';
import {resolve,join} from 'node:path';
import {createRequire} from 'node:module';
const require=createRequire(import.meta.url);
const {chromium}=require('playwright');
const {PNG}=require('pngjs');
const url=process.argv[2]||'http://127.0.0.1:8080';
const output=resolve(process.env.OUTPOST_BROWSER_EVIDENCE||'TestResults/combat-browser');
const channels=(process.env.OUTPOST_BROWSER_CHANNELS||'chrome,msedge').split(',');
const fullRuns=Number(process.env.OUTPOST_FULL_RUNS||0);
mkdirSync(output,{recursive:true});
for(const channel of channels){
 const report={platform:process.platform,osRelease:os.release(),cpu:os.cpus()[0]?.model,totalMemoryBytes:os.totalmem(),channel,url,startedUtc:new Date().toISOString(),checks:[],console:[],pageErrors:[],failedRequests:[],responses:[],playthroughs:[],performance:[]};
 const browser=await chromium.launch({channel,headless:false});report.browserVersion=browser.version();
 const context=await browser.newContext({viewport:{width:1366,height:768},deviceScaleFactor:1});
 const page=await context.newPage();const cdp=await context.newCDPSession(page);
 page.on('console',m=>{report.console.push({level:m.type(),text:m.text()});});
 page.on('pageerror',e=>report.pageErrors.push(e.message));
 page.on('requestfailed',r=>report.failedRequests.push({url:r.url(),error:r.failure()?.errorText}));
 page.on('response',r=>{if(r.url().startsWith(new URL(url).origin))report.responses.push({url:r.url(),status:r.status(),type:r.headers()['content-type'],encoding:r.headers()['content-encoding']||null});});
 const snapshot=()=>page.evaluate(()=>window.outpostSnapshot||null);
 const wait=ms=>page.waitForTimeout(ms);
 const check=name=>{report.checks.push(name);console.log(`${channel}: PASS ${name}`);};
 const shot=name=>page.screenshot({path:join(output,`${channel}-${name}.png`),fullPage:true});
 async function waitHome(){
  const deadline=Date.now()+30000;
  while(Date.now()<deadline){
   const png=PNG.sync.read(await page.locator('canvas').screenshot());let cyan=0;
   for(let y=Math.floor(png.height*.16);y<png.height*.25;y++)for(let x=Math.floor(png.width*.07);x<png.width*.9;x++){
    const i=(y*png.width+x)*4;const [r,g,b]=png.data.subarray(i,i+3);if(r<155&&g>140&&b>170&&g>r*1.8)cyan++;
   }
   if(cyan>20)return;await wait(200);
  }
  throw new Error('Home did not render after Unity splash');
 }
 async function click(x,y){const b=await page.locator('canvas').boundingBox();await page.mouse.click(b.x+x*b.width/1280,b.y+y*b.height/720);await wait(250);}
 async function arena(){await page.waitForFunction(()=>window.outpostSnapshot?.scene==='Arena01'&&window.outpostSnapshot?.health>0);await click(900,500);const s=await snapshot();if(s.paused){await page.keyboard.press('Escape');await wait(150);}}
 async function release(){for(const key of ['w','a','s','d','Space'])await page.keyboard.up(key);await page.mouse.up();}
 try{
  const start=Date.now();await page.goto(url,{waitUntil:'domcontentloaded'});
  await page.waitForFunction(()=>document.querySelector('#loading').style.display==='none',null,{timeout:180000});await waitHome();
  report.build=await(await context.request.get(new URL('build-info.json',url).href)).json();
  if(process.env.OUTPOST_EXPECTED_BUILD_ID)assert.equal(report.build.buildId,process.env.OUTPOST_EXPECTED_BUILD_ID);
  assert.match(report.build.milestone,/Phase 1/);await shot('home-1366x768');check('Real Phase 1 Unity Web build loads at 1366x768');
  await click(320,441);await arena();report.loadMilliseconds=Date.now()-start;
  assert.equal((await snapshot()).weapon,'pulse-rifle');check('Home launches live arena with health, wave and weapon HUD');
  let b=await page.locator('canvas').boundingBox();await page.mouse.move(b.x+b.width*.8,b.y+b.height*.4);
  const first=await snapshot();await page.keyboard.down('a');await wait(400);await page.keyboard.up('a');await wait(150);
  let s=await snapshot();assert.ok(s.px<first.px-.5);assert.ok(s.fx>.5);check('WASD movement remains independent of actual mouse aim');
  await page.mouse.down();await wait(500);await page.mouse.up();await page.keyboard.press('r');await wait(150);
  s=await snapshot();assert.ok(s.shots>0);assert.ok(s.reloading);await wait(1500);assert.equal((await snapshot()).ammo,30);
  await page.keyboard.press('q');await wait(150);await page.mouse.down();await wait(350);await page.mouse.up();await wait(100);
  s=await snapshot();assert.equal(s.weapon,'scatter-cannon');assert.ok(s.ammo<6);check('Both weapons fire, manual reload completes and Q switches weapons');
  await page.keyboard.press('Escape');await wait(200);const paused=await snapshot();
  await page.keyboard.down('d');await page.mouse.down();await wait(500);s=await snapshot();
  assert.equal(s.time,paused.time);assert.equal(s.shots,paused.shots);await release();check('Pause freezes movement, firing and simulation');
  await page.keyboard.press('Escape');await wait(200);
  report.focus=await verifyFocusSafety({page,context,output,prefix:`${channel}-focus`});
  check('Real tab change pauses active held movement/fire; Resume blocks both until release, fresh inputs work');
  await page.setViewportSize({width:1920,height:1080});await wait(200);await shot('arena-1920x1080');
  const layout=await page.evaluate(()=>({w:innerWidth,h:innerHeight,sw:document.documentElement.scrollWidth,sh:document.documentElement.scrollHeight}));assert.ok(layout.sw<=layout.w&&layout.sh<=layout.h);
  check('HUD and page fit 1920x1080 without overflow');
  await page.bringToFront();
  await page.getByRole('button',{name:'Fullscreen',exact:true}).click();
  await page.waitForFunction(()=>!!document.fullscreenElement,null,{timeout:5000});
  await wait(500);report.fullscreenDimensions=await renderDimensions(page);
  await page.evaluate(()=>document.exitFullscreen());await wait(400);check('Fullscreen control enters and exits real browser fullscreen');
  s=await snapshot();if(!s.paused){await page.keyboard.press('Escape');await wait(150);}await click(640,462);await click(640,462);
  await page.waitForFunction(()=>window.outpostSnapshot?.scene==='Home');await shot('home-return');
  await click(320,441);await arena();check('Confirmed return Home and fresh mission transition work');
  // Actual defeat: no health mutation, no test damage API. Stop firing/moving and let enemies attack.
  await release();const defeatStart=Date.now();
  while((s=await snapshot()).state!=='Defeat'){
   assert.ok(Date.now()-defeatStart<120000,'Enemies did not produce a real defeat');
   if(s.paused){await page.bringToFront();await page.keyboard.press('Escape');}
   await wait(250);
  }
  assert.equal(s.defeatEvents,1);assert.equal(s.health,0);await shot('defeat');report.defeat=s;
  await click(640,419);await arena();s=await snapshot();assert.equal(s.kills,0);assert.equal(s.health,100);assert.equal(s.wave,1);check('Enemy attacks produce defeat once and Restart resets mission state');
  for(let run=0;run<fullRuns;run++){
   if(run>0){await click(640,419);await arena();}
   if(process.env.OUTPOST_REQUIRE_1080==='1'){
    await page.bringToFront();await page.getByRole('button',{name:'Fullscreen',exact:true}).click();
    await page.waitForFunction(()=>!!document.fullscreenElement,null,{timeout:5000});await wait(700);
    await click(900,500);if((await snapshot()).paused){await page.keyboard.press('Escape');await wait(200);}
   }
   const runDimensions=await renderDimensions(page);
   if(process.env.OUTPOST_REQUIRE_1080==='1')assertRenderTarget(runDimensions,1920,1080);
   await page.evaluate(()=>{window.outpostAuditFrames=[];window.outpostAuditFramesActive=true;let last=performance.now();const sample=now=>{if(!window.outpostAuditFramesActive)return;window.outpostAuditFrames.push(now-last);last=now;requestAnimationFrame(sample);};requestAnimationFrame(sample);});
   const started=Date.now(),states=[],seen=new Set(),weapons=new Set(),known=new Map(),killed={};
   const dimensions=await page.locator('canvas').evaluate(canvas=>({width:canvas.width,height:canvas.height}));
   let lastWave=0,lastLog=0,lastPerf=0,lastSwitch=0,pressed=new Set(),previous=null,mouseHeld=false;
   const play={renderDimensions:runDimensions,run:run+1,startedUtc:new Date().toISOString(),waves:[],seenKinds:[],weaponShots:{},maxBossArcs:0,maxBossPulses:0,maxBossSummons:0,sawEnraged:false};
   while(true){
    s=await snapshot();assert.ok(Date.now()-started<900000,'Full mission exceeded 15 minutes');
    if(s.state==='Victory'||s.state==='Defeat')break;
    if(s.paused){await release();pressed=new Set();mouseHeld=false;await page.bringToFront();await page.keyboard.press('Escape');await wait(200);continue;}
    if(s.wave!==lastWave){lastWave=s.wave;play.waves.push(lastWave);await shot(`run${run+1}-wave${lastWave}`);console.log(`${channel}: run ${run+1} wave ${s.wave}, HP ${s.health}, kills ${s.kills}`);}
    for(const enemy of s.enemies){seen.add(enemy.kind);known.set(enemy.id,enemy.kind);}
    const active=new Set(s.enemies.map(e=>e.id));if(previous&&s.kills>previous.kills){for(const e of previous.enemies)if(!active.has(e.id))killed[e.kind]=(killed[e.kind]||0)+1;}
    if(previous&&s.shots>previous.shots)play.weaponShots[s.weapon]=(play.weaponShots[s.weapon]||0)+(s.shots-previous.shots);
    play.maxBossArcs=Math.max(play.maxBossArcs,s.bossArcs);play.maxBossPulses=Math.max(play.maxBossPulses,s.bossPulses);play.maxBossSummons=Math.max(play.maxBossSummons,s.bossSummons);play.sawEnraged ||=s.bossEnraged;
    if(s.charge>=100&&!s.overdriveActive)await page.keyboard.press('e');
    const radius=Math.hypot(s.px,s.pz),angle=Math.atan2(s.pz,s.px);
    let mx=-Math.sin(angle)+(13-radius)*Math.cos(angle)*.7,mz=Math.cos(angle)+(13-radius)*Math.sin(angle)*.7;
    if(radius<2){mx=1;mz=.25;}
    const keys=new Set();if(mx>.25)keys.add('d');if(mx<-.25)keys.add('a');if(mz>.25)keys.add('w');if(mz<-.25)keys.add('s');
    for(const key of pressed)if(!keys.has(key))await page.keyboard.up(key);for(const key of keys)if(!pressed.has(key))await page.keyboard.down(key);pressed=keys;
    const targets=s.enemies.filter(e=>e.sx>20&&e.sx<dimensions.width-20&&e.sy>25&&e.sy<dimensions.height-25).sort((a,b)=>Math.hypot(a.x-s.px,a.z-s.pz)-Math.hypot(b.x-s.px,b.z-s.pz));
    const target=targets[0];
    if(target){
     b=await page.locator('canvas').boundingBox();
     if(!mouseHeld){await page.mouse.move(b.x+b.width*.5,b.y+b.height*.5);await page.mouse.down();mouseHeld=true;}
     const prior=previous?.enemies.find(enemy=>enemy.id===target.id),dt=previous?s.time-previous.time:0;
     const vx=prior&&dt>0?(target.x-prior.x)/dt:0,vz=prior&&dt>0?(target.z-prior.z)/dt:0;
     const distance=Math.hypot(target.x-s.px,target.z-s.pz),lead=distance/42+.05;
     const aimX=target.sx+vx*lead*dimensions.height/22;
     const aimY=target.sy-vz*lead*dimensions.height/22*Math.sin(55*Math.PI/180);
     await page.mouse.move(b.x+b.width*Math.max(1,Math.min(dimensions.width-1,aimX))/dimensions.width,b.y+b.height*Math.max(1,Math.min(dimensions.height-1,aimY))/dimensions.height);
     const desired=distance<5.5?'scatter-cannon':'pulse-rifle';
     if(s.weapon!==desired&&s.time-lastSwitch>1.2){await page.keyboard.press('q');lastSwitch=s.time;}
     if(distance<2.5&&s.dodge<=0)await page.keyboard.press('Space');
    }else if(mouseHeld){await page.mouse.up();mouseHeld=false;}
    if(Date.now()-lastPerf>5000){lastPerf=Date.now();report.performance.push({run:run+1,elapsedSeconds:(Date.now()-started)/1000,wave:s.wave,health:s.health,meanFrameMs:s.meanFrameMs,p95FrameMs:s.p95FrameMs,managedBytes:s.managedBytes,projectiles:s.projectiles,alive:s.alive,...await page.evaluate(()=>({jsHeap:performance.memory?.usedJSHeapSize??null,wasmHeap:window.outpostRuntimeHeapBytes?.()??null,renderWidth:document.querySelector('canvas').width,renderHeight:document.querySelector('canvas').height}))});}
    if(Date.now()-lastLog>15000){lastLog=Date.now();console.log(`${channel}: run ${run+1} ${((Date.now()-started)/1000).toFixed(0)}s wave${s.wave} hp${s.health} alive${s.alive} shots${s.shots}`);}
    if(process.env.OUTPOST_REQUIRE_1080==='1')assertRenderTarget(await renderDimensions(page),1920,1080);
    previous=s;await wait(120);
   }
   play.rawFrameIntervalsMs=await page.evaluate(()=>{window.outpostAuditFramesActive=false;return window.outpostAuditFrames;});play.frameSummary=summarizeFrames(play.rawFrameIntervalsMs);
   await release();assert.equal(s.state,'Victory',`Real playthrough lost at wave ${s.wave}, health ${s.health}`);
   assert.equal(s.cleared,10);assert.equal(s.victoryEvents,1);assert.equal(s.alive,0);assert.ok(s.overdrives>0);
   for(const kind of ['Skitter','Spitter','Bulwark','CoreWarden'])assert.ok(seen.has(kind),`Never encountered ${kind}`);
   assert.ok(play.maxBossArcs>0&&play.maxBossPulses>0&&play.maxBossSummons>0&&play.sawEnraged,'Missing required boss attack or enrage');
   for(const weapon of ['pulse-rifle','scatter-cannon'])assert.ok(play.weaponShots[weapon]>0,`No actual shots for ${weapon}`);
   assertTerminalCounters(s);play.survivorsRemovedAtVictory=s.spawned-s.kills;
   play.seenKinds=[...seen];play.killsByObservedKind=killed;play.final=s;play.durationSeconds=(Date.now()-started)/1000;play.finishedUtc=new Date().toISOString();play.result='Passed';
   report.playthroughs.push(play);await shot(`run${run+1}-victory`);check(`Full input-driven mission ${run+1}: all ten waves, boss, Overdrive and victory`);
   if(await page.evaluate(()=>!!document.fullscreenElement)){await page.evaluate(()=>document.exitFullscreen());await wait(400);}
  }
  assert.equal(report.pageErrors.length,0,JSON.stringify(report.pageErrors));assert.equal(report.failedRequests.length,0,JSON.stringify(report.failedRequests));
  assert.equal(report.responses.filter(r=>r.status>=400).length,0);assert.equal(report.console.filter(m=>m.level==='error').length,0,JSON.stringify(report.console));
  check('No console errors, page exceptions, failed requests or HTTP asset errors');report.result='Passed';
 }catch(error){report.result='Failed';report.failure=error.stack;report.lastSnapshot=await snapshot().catch(()=>null);await shot('failure').catch(()=>{});console.error(`${channel}: FAIL ${error.message}`);process.exitCode=1;}
 finally{report.finishedUtc=new Date().toISOString();writeFileSync(join(output,`${channel}-report.json`),JSON.stringify(report,null,2));await context.close();await browser.close();}
}
