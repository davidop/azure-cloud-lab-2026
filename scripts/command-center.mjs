import { createServer } from 'node:http';
import { readFileSync } from 'node:fs';
import { compare } from './compare-sdd.mjs';
const port=5090;
const page=readFileSync(new URL('../dashboard/command-center.html',import.meta.url));
const loopback=(raw)=>{try{const u=new URL(raw);return ['127.0.0.1','localhost','[::1]'].includes(u.hostname)&&u.protocol==='http:'&&!u.username&&!u.password?u.origin:null;}catch{return null;}};
const links={gsd:'http://127.0.0.1:5174',speckit:'http://127.0.0.1:5175',slides:'http://127.0.0.1:3030',api:loopback(process.env.TASKFORGE_API_URL),protocols:loopback(process.env.TASKFORGE_PROTOCOLS_URL),omniroute:'http://localhost:20128',ollama:'http://localhost:11434'};
let state={status:'idle',results:[]};
async function probe(url,path='/'){
 if(!url)return 'not-configured';
 try{const res=await fetch(url+path,{redirect:'manual',signal:AbortSignal.timeout(2500)});await res.body?.cancel();return res.ok?'reachable':'http-'+res.status;}catch{return 'unreachable';}
}
const server=createServer(async(req,res)=>{
 res.setHeader('Cache-Control','no-store');res.setHeader('X-Content-Type-Options','nosniff');res.setHeader('Referrer-Policy','no-referrer');res.setHeader('X-Frame-Options','DENY');
 const json=(code,value)=>{res.writeHead(code,{'Content-Type':'application/json'});res.end(JSON.stringify(value));};
 if(!['127.0.0.1:'+port,'localhost:'+port].includes(req.headers.host))return json(403,{error:'Localhost only'});
 if(req.method==='GET'&&req.url==='/'){res.writeHead(200,{'Content-Type':'text/html; charset=utf-8','Content-Security-Policy':"default-src 'none'; script-src 'unsafe-inline'; style-src 'unsafe-inline'; connect-src 'self'; base-uri 'none'; form-action 'none'"});return res.end(page);}
 if(req.method==='GET'&&req.url==='/health')return json(200,{status:'ok'});
 if(req.method==='GET'&&req.url==='/api/resources'){
   const paths={api:'/health',protocols:'/health',ollama:'/api/tags'};
   const statuses=await Promise.all(Object.entries(links).map(async([name,url])=>({name,url,status:await probe(url,paths[name]||'/')})));
   return json(200,{resources:statuses});
 }
 if(req.method==='GET'&&req.url==='/api/comparison')return json(200,state);
 if(req.method==='POST'&&req.url==='/api/comparison'){
   if(!['http://127.0.0.1:'+port,'http://localhost:'+port].includes(req.headers.origin)||req.headers['x-acl-demo']!=='compare')return json(403,{error:'Local same-origin request required'});
   if(state.status==='running')return json(409,{error:'Comparison already running'});
   state={status:'running',results:[]};json(202,state);
   try{const result=await compare();state={status:'finished',...result};console.log('SDD comparison complete: '+JSON.stringify(result));}catch{state={status:'error',results:[]};}return;
 }
 return json(404,{error:'Not found'});
});
server.listen(port,'127.0.0.1',()=>console.log('Command Center listening on http://127.0.0.1:'+port));
