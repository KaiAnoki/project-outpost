import { createServer } from 'node:http';
import { createReadStream, realpathSync, statSync } from 'node:fs';
import { dirname, extname, relative, resolve, sep } from 'node:path';
import { fileURLToPath } from 'node:url';
import { validateExport } from './validate-export.mjs';

const root = realpathSync(resolve(dirname(fileURLToPath(import.meta.url)), '../WebPreview'));
validateExport(root);
const types = {'.html':'text/html; charset=utf-8','.js':'application/javascript','.wasm':'application/wasm','.json':'application/json','.css':'text/css','.png':'image/png','.unityweb':'application/octet-stream','.data':'application/octet-stream'};
const port = Number(process.env.OUTPOST_PREVIEW_PORT || 8080);
createServer((request, response) => {
  if (!['GET','HEAD'].includes(request.method)) { response.writeHead(405); response.end(); return; }
  let path;
  try {
    const pathname = decodeURIComponent(new URL(request.url, 'http://127.0.0.1').pathname);
    path = realpathSync(resolve(root, '.' + (pathname === '/' ? '/index.html' : pathname)));
    const rel = relative(root, path);
    if (rel === '..' || rel.startsWith('..' + sep) || !statSync(path).isFile()) throw new Error('Not a file inside preview');
  } catch { response.writeHead(404); response.end('Not found'); return; }
  response.writeHead(200, {'Content-Type':types[extname(path)] || 'application/octet-stream','Content-Length':statSync(path).size,'Cache-Control':'no-store'});
  if (request.method === 'HEAD') response.end();
  else createReadStream(path).pipe(response);
}).listen(port, '127.0.0.1', () => console.log(`Unity preview: http://127.0.0.1:${port}. Stop with Ctrl+C.`));
