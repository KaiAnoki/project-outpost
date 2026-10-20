import assert from 'node:assert/strict';
import { existsSync, readdirSync, readFileSync } from 'node:fs';
import { dirname, join, relative, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';

const root = resolve(dirname(fileURLToPath(import.meta.url)), '..');
const allFiles = [];
const metadata = new Map();
function walk(path) {
  for (const entry of readdirSync(path, {withFileTypes:true})) {
    const full = join(path, entry.name);
    if (entry.isDirectory()) walk(full);
    else allFiles.push(full);
    if (!entry.name.endsWith('.meta')) assert.ok(existsSync(full + '.meta'), `Missing metadata: ${full}`);
  }
}
walk(join(root, 'Assets'));
for (const path of allFiles.filter(path => path.endsWith('.meta'))) {
  const match = readFileSync(path, 'utf8').match(/^guid: ([a-f0-9]{32})$/m);
  assert.ok(match, `Invalid metadata GUID: ${path}`);
  assert.ok(!metadata.has(match[1]), `Duplicate GUID: ${path}`);
  metadata.set(match[1], path.slice(0, -5));
}
for (const path of allFiles.filter(path => /\.(unity|asset)$/.test(path))) {
  for (const match of readFileSync(path, 'utf8').matchAll(/guid: ([a-f0-9]{32})/g)) {
    assert.ok(metadata.has(match[1]), `Unresolved local asset reference in ${relative(root, path)}: ${match[1]}`);
  }
}
for (const path of allFiles.filter(path => path.endsWith('.asmdef'))) JSON.parse(readFileSync(path, 'utf8'));
const manifest = JSON.parse(readFileSync(join(root, 'Packages/manifest.json'), 'utf8'));
assert.equal(manifest.dependencies['com.unity.inputsystem'], '1.20.1');
assert.equal(manifest.dependencies['com.unity.render-pipelines.universal'], '17.3.0');
const settings = readFileSync(join(root, 'ProjectSettings/EditorBuildSettings.asset'), 'utf8');
for (const name of ['Bootstrap','Home','Arena01']) {
  assert.ok(settings.includes(`Assets/_Project/Scenes/${name}.unity`));
  assert.ok(existsSync(join(root, `Assets/_Project/Scenes/${name}.unity`)));
}
assert.ok(existsSync(join(root, 'Assets/_Project/Config/Resources/PlayerConfig.asset')));
console.log(`Source integrity passed: ${metadata.size} unique asset GUIDs, 3 scene entries and package JSON. Unity compilation and execution were not checked.`);
