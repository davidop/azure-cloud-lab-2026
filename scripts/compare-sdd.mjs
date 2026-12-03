import { execFile } from 'node:child_process';
import { promisify } from 'node:util';
import { mkdtemp, rm, writeFile } from 'node:fs/promises';
import { tmpdir } from 'node:os';
import { resolve, dirname } from 'node:path';
import { fileURLToPath } from 'node:url';
const root=resolve(dirname(fileURLToPath(import.meta.url)),'..');
const exec=promisify(execFile);
const configs=[['GSD Core','workspaces/david-gsd','http://127.0.0.1:5174'],['GitHub Spec Kit','workspaces/jorge-speckit','http://127.0.0.1:5175']];
export async function compare() {
  const results=[];
  for(const [name,workspace,url] of configs){
    const out=await mkdtemp(resolve(tmpdir(),'acl-tests-'));
    const started=Date.now(); let stdout='',stderr='',exit=0,executionError='';
    // Allow only OS/browser variables; no gateway keys or prompts in child environment.
    const env=Object.fromEntries(Object.entries(process.env).filter(([k])=>/^(PATH|HOME|USERPROFILE|SYSTEMROOT|WINDIR|TEMP|TMP|TMPDIR|LOCALAPPDATA|APPDATA|PLAYWRIGHT_BROWSERS_PATH|DISPLAY|XDG_RUNTIME_DIR|LD_LIBRARY_PATH|CI)$/i.test(k)));
    Object.assign(env,{TASKFORGE_WORKSPACE:workspace,TASKFORGE_MANAGED_URL:url});
    try{
      const response=await exec(process.execPath,[resolve(root,'evaluation/node_modules/@playwright/test/cli.js'),'test','--reporter=json','--output',resolve(out,'test-results')],{cwd:resolve(root,'evaluation'),env,timeout:180000,maxBuffer:4*1024*1024});
      stdout=response.stdout;stderr=response.stderr;
    } catch(e){stdout=e.stdout||'';stderr=e.stderr||'';executionError=e.message;exit=1;}
    let result;
    try{
      const report=JSON.parse(stdout);const stats=report.stats;
      if(!stats) throw new Error('No stats');
      const passed=stats.expected??0, failed=stats.unexpected??0, flaky=stats.flaky??0, skipped=stats.skipped??0;
      result={name,passed,failed,flaky,skipped,durationMs:Math.round(stats.duration??(Date.now()-started)),status:exit===0&&failed===0&&flaky===0&&passed>=9?'passed':'failed'};
    }catch{result={name,status:'error',durationMs:Date.now()-started};}
    if(result.status==='passed') await rm(out,{recursive:true,force:true});
    else{
      await Promise.all([
        writeFile(resolve(out,'report.json'),stdout),
        writeFile(resolve(out,'stderr.txt'),stderr),
        writeFile(resolve(out,'execution-error.txt'),executionError),
      ]);
      result.diagnostics=out;
    }
    results.push(result);
  }
  return {timestamp:new Date().toISOString(),results};
}
if(process.argv[1] && resolve(process.argv[1])===fileURLToPath(import.meta.url)){
  const result=await compare();console.log(JSON.stringify(result,null,2));if(result.results.some(x=>x.status!=='passed')) process.exitCode=1;
}
