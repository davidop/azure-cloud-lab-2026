import { createRequire } from 'node:module';
import { fileURLToPath } from 'node:url';
const require = createRequire(new URL('../evaluation/package.json',import.meta.url));
const { chromium } = require('@playwright/test');
const browser=await chromium.launch({headless:true});
try {
 const page=await browser.newPage();
 await page.route('**/*',route=>{
   const u=new URL(route.request().url());
   return ['127.0.0.1','localhost','[::1]'].includes(u.hostname)||['data:','blob:'].includes(u.protocol)?route.continue():route.abort();
 });
 await page.goto('http://127.0.0.1:3030/',{waitUntil:'domcontentloaded'});
 await page.getByText('AI-native by design',{exact:true}).first().waitFor({timeout:30000});
 await page.evaluate(async () => {
   for(const name of ['banner.jpeg','feedback-code.png','repository-qr.png','david.webp','jorge.webp','mvp.webp','linkedin.webp','knowmad.webp','devoteam.webp','jorge-linkedin-qr.svg','david-linkedin-qr.svg']){
     const image=new Image();image.src='/sessionize/'+name;await image.decode();
     if(!image.naturalWidth||!image.naturalHeight)throw Error('Image did not decode: '+name);
   }
 });
 await page.goto('http://127.0.0.1:3030/2',{waitUntil:'domcontentloaded'});
 await page.getByRole('heading',{name:'¿Quiénes somos?',exact:true}).waitFor({timeout:30000});
 for(const name of ['Jorge Fernández Sánchez','David Oliva Paredes']){
   await page.getByRole('link',{name:'LinkedIn de '+name}).waitFor();
   await page.getByAltText('QR de LinkedIn de '+name).waitFor();
 }
 for(const [index,title] of [[11,'TaskForge: mismo contrato, dos implementaciones'],[14,'Arquitectura distribuida de TaskForge AI'],[22,'Aspire y OpenTelemetry'],[28,'Materiales y feedback'],[37,'Reproducir la aplicación offline'],[38,'Configuración live: precondiciones'],[39,'¡Gracias!']]){
   await page.goto('http://127.0.0.1:3030/'+index,{waitUntil:'domcontentloaded'});
   await page.getByRole('heading',{name:title,exact:true}).first().waitFor({timeout:30000});
 }
 await page.goto('http://127.0.0.1:5090/',{waitUntil:'domcontentloaded'});
 await page.getByRole('heading',{name:'SDD Comparison Lab'}).waitFor();
 await page.getByRole('row').filter({hasText:'GSD Core'}).filter({hasText:'passed'}).waitFor({timeout:15000});
 await page.getByRole('row').filter({hasText:'GitHub Spec Kit'}).filter({hasText:'passed'}).waitFor({timeout:15000});
 console.log('Chromium rendered local Slidev and both measured comparison results in Command Center.');
} finally { await browser.close(); }
