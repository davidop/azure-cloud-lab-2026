import { readFileSync, existsSync } from 'node:fs';
import { resolve, dirname } from 'node:path';
import { fileURLToPath } from 'node:url';
import { spawn } from 'node:child_process';
import { createRequire } from 'node:module';
const root = resolve(dirname(fileURLToPath(import.meta.url)), '..');
const configs = {
  gsd: ['workspaces/david-gsd', 'vite', 'vite', ['--host','127.0.0.1','--port','5174','--strictPort']],
  speckit: ['workspaces/jorge-speckit', 'vite', 'vite', ['--host','127.0.0.1','--port','5175','--strictPort']],
  slides: ['presentation/azure-cloud-lab', 'vite', 'vite', ['preview','--host','127.0.0.1','--port','3030','--strictPort','--base','/','--outDir','dist-local']]
};
const cfg = configs[process.argv[2]];
if (!cfg) throw new Error('Unknown resource');
const [dir,pkg,bin,args] = cfg;
const cwd = resolve(root,dir);
const isSlides = process.argv[2] === 'slides';
if (isSlides && !existsSync(resolve(cwd,'dist-local','index.html'))) throw new Error('Local slides not built. Run npm run demo:install or npm run build:local --prefix presentation/azure-cloud-lab.');
// Resolve the exact Vite dependency used by Slidev, including nested installs.
const requireFromApp = createRequire(isSlides ? resolve(cwd,'node_modules','@slidev','cli','package.json') : resolve(cwd,'package.json'));
const pkgDir = dirname(requireFromApp.resolve(pkg+'/package.json'));
const manifest = JSON.parse(readFileSync(resolve(pkgDir,'package.json'),'utf8'));
const entry = typeof manifest.bin === 'string' ? manifest.bin : manifest.bin[bin];
if (!entry) throw new Error('Missing package CLI. Run npm run demo:install first.');
const child = spawn(process.execPath,[resolve(pkgDir,entry),...args],{cwd,stdio:'inherit',env:{...process.env,NO_PROXY:'localhost,127.0.0.1'}});
for (const signal of ['SIGINT','SIGTERM']) process.on(signal,()=>child.kill(signal));
child.on('error',()=>process.exit(1)); child.on('exit',code=>process.exit(code??1));
