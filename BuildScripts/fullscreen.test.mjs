import test from 'node:test';
import assert from 'node:assert/strict';
import {readFileSync} from 'node:fs';
import vm from 'node:vm';

function fixture(requestFullscreen) {
 const source=readFileSync(new URL('../Assets/WebGLTemplates/Outpost/fullscreen.js',import.meta.url),'utf8');
 const context=vm.createContext({});vm.runInContext(source,context);
 const canvas={requestFullscreen,focus(){this.focused=true;}};
 const button={disabled:false};const status={textContent:''};const document={fullscreenEnabled:true};
 context.OutpostFullscreen.bind({canvas,button,status,document});
 return {canvas,button,status,document};
}
test('fullscreen controller consumes asynchronous denial, explains recovery, and allows retry',async()=>{
 let calls=0;const f=fixture(()=>{calls++;return calls===1?Promise.reject(new Error('not granted')):Promise.resolve();});
 await f.button.onclick();assert.match(f.status.textContent,/keep playing in this window/i);assert.equal(f.button.disabled,false);
 await f.button.onclick();assert.equal(calls,2);assert.equal(f.status.textContent,'');assert.ok(f.canvas.focused);
});
test('fullscreen controller awaits success and rejects duplicate pending clicks',async()=>{
 let done,calls=0;const f=fixture(()=>{calls++;return new Promise(r=>done=r);});
 const pending=f.button.onclick();assert.equal(f.button.disabled,true);await f.button.onclick();assert.equal(calls,1);
 done();await pending;assert.equal(f.button.disabled,false);assert.equal(f.status.textContent,'');
});
test('fullscreen controller handles unsupported browsers and synchronous failure',async()=>{
 for(const request of [undefined,()=>{throw new Error('denied synchronously');}]){
  const f=fixture(request);await f.button.onclick();assert.equal(f.button.disabled,false);assert.match(f.status.textContent,/keep playing in this window/i);
 }
});
test('fullscreen controller respects browser policy before requesting',async()=>{
 let called=false;const f=fixture(()=>{called=true;return Promise.resolve();});f.document.fullscreenEnabled=false;
 await f.button.onclick();assert.equal(called,false);assert.match(f.status.textContent,/keep playing in this window/i);
});
