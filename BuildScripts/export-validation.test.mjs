import test from 'node:test';
import assert from 'node:assert/strict';
import { mkdtempSync, mkdirSync, rmSync, writeFileSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { join } from 'node:path';
import { validateExport } from './validate-export.mjs';

function fixture(t) {
  const root = mkdtempSync(join(tmpdir(), 'outpost-validator-'));
  t.after(() => rmSync(root, { recursive: true, force: true }));
  mkdirSync(join(root, 'Build'));
  writeFileSync(join(root, 'index.html'), '<html>validator fixture, not a game</html>');
  writeFileSync(join(root, 'build-info.json'), JSON.stringify({buildId:'fixture',unityVersion:'6000.3.26f1',sourceCommit:'fixture',timestampUtc:'2026-10-20T00:00:00Z',milestone:'validator fixture'}));
  for (const name of ['outpost.loader.js','outpost.framework.js.unityweb','outpost.wasm.unityweb','outpost.data.unityweb']) writeFileSync(join(root, 'Build', name), 'fixture');
  return root;
}
test('rejects an absent Unity export', t => {
  const root = fixture(t);
  rmSync(join(root, 'index.html'));
  assert.throws(() => validateExport(root), /index.html/);
});
test('rejects missing WebAssembly', t => {
  const root = fixture(t);
  rmSync(join(root, 'Build/outpost.wasm.unityweb'));
  assert.throws(() => validateExport(root), /required asset/);
});
test('rejects a copied unexpanded template', t => {
  const root = fixture(t);
  writeFileSync(join(root, 'index.html'), '{{{ DATA_FILENAME }}}');
  assert.throws(() => validateExport(root), /Unexpanded/);
});
test('rejects an empty data asset', t => {
  const root = fixture(t);
  writeFileSync(join(root, 'Build/outpost.data.unityweb'), '');
  assert.throws(() => validateExport(root), /empty/);
});
test('accepts file layout without claiming browser verification', t => {
  assert.equal(validateExport(fixture(t)).buildId, 'fixture');
});
test('rejects an export missing the fullscreen controller referenced by its page',t=>{
 const root=fixture(t);writeFileSync(join(root,'index.html'),'<script src="fullscreen.js"></script>');
 assert.throws(()=>validateExport(root),/fullscreen.js/);
});
