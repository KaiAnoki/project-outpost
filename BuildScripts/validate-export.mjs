import { existsSync, readdirSync, readFileSync, statSync } from 'node:fs';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';

export function validateExport(root) {
  const requireFile = name => {
    const path = join(root, name);
    if (!existsSync(path) || !statSync(path).isFile() || statSync(path).size === 0) throw new Error(`Missing or empty Unity export file: ${name}`);
  };
  requireFile('index.html');
  requireFile('build-info.json');
  const build = join(root, 'Build');
  if (!existsSync(build) || !statSync(build).isDirectory()) throw new Error('Missing Unity Build directory. Render cannot compile the source project.');
  const files = readdirSync(build);
  for (const pattern of [/\.loader\.js$/, /\.framework\.js(?:\.unityweb)?$/, /\.wasm(?:\.unityweb)?$/, /\.data(?:\.unityweb)?$/]) {
    const matching = files.filter(name => pattern.test(name));
    if (!matching.length) throw new Error(`Unity export is missing a required asset: ${pattern}`);
    matching.forEach(name => requireFile('Build/' + name));
  }
  const stamp = JSON.parse(readFileSync(join(root, 'build-info.json'), 'utf8'));
  for (const key of ['buildId', 'unityVersion', 'sourceCommit', 'timestampUtc', 'milestone']) {
    if (typeof stamp[key] !== 'string' || !stamp[key].trim()) throw new Error(`Build stamp lacks ${key}`);
  }
  const page = readFileSync(join(root, 'index.html'), 'utf8');
  if (page.includes('{{{')) throw new Error('Unexpanded Unity template found instead of a built export.');
  if (page.includes('src="fullscreen.js"')) requireFile('fullscreen.js');
  return stamp;
}
if (process.argv[1] && resolve(process.argv[1]) === fileURLToPath(import.meta.url)) {
  const root = resolve(process.argv[2] || join(dirname(fileURLToPath(import.meta.url)), '../WebPreview'));
  try {
    const stamp = validateExport(root);
    console.log(`Export file integrity passed: ${stamp.buildId}. Browser execution remains a separate required check.`);
  } catch (error) {
    console.error(error.message);
    process.exitCode = 1;
  }
}
