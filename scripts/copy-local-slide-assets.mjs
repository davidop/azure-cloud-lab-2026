import { copyFileSync, mkdirSync, existsSync } from 'node:fs';
import { fileURLToPath } from 'node:url';
import { resolve } from 'node:path';
const deck=fileURLToPath(new URL('../presentation/azure-cloud-lab/',import.meta.url));
const dest=resolve(deck,'dist-local','sessionize');
if(!existsSync(resolve(deck,'dist-local','index.html')))throw Error('Missing local Slidev build');
mkdirSync(dest,{recursive:true});
for(const asset of ['banner.jpeg','feedback-code.png','repository-qr.png','david.webp','jorge.webp','mvp.webp','linkedin.webp','knowmad.webp','devoteam.webp','jorge-linkedin-qr.svg','david-linkedin-qr.svg'])copyFileSync(resolve(deck,'public','sessionize',asset),resolve(dest,asset));
console.log('Copied original Sessionize assets into local Slidev build.');
