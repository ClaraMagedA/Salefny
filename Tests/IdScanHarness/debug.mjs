import fs from 'fs'; import http from 'http'; import path from 'path';
import puppeteer from 'puppeteer-core';
const here = path.dirname(new URL(import.meta.url).pathname);
const repo = path.resolve(here, '../..');
const langdata = path.join(here, '.langdata');
const types = { '.html':'text/html','.js':'text/javascript','.wasm':'application/wasm','.gz':'application/gzip' };
const server = http.createServer((req,res)=>{
  const url=decodeURIComponent(req.url.split('?')[0]);
  const file = url.startsWith('/langdata/')?path.join(langdata,url.slice(10)):url.startsWith('/node_modules/')?path.join(here,url.slice(1)):path.join(repo,url);
  fs.readFile(file,(e,d)=>{if(e){res.writeHead(404).end(String(e));return;}res.writeHead(200,{'Content-Type':types[path.extname(file)]||'application/octet-stream'});res.end(d);});
});
await new Promise(r=>server.listen(0,'127.0.0.1',r));
const base=`http://127.0.0.1:${server.address().port}`;
const browser=await puppeteer.launch({executablePath:'/usr/bin/google-chrome',headless:'new',args:['--no-sandbox']});
const page=await browser.newPage();
page.on('pageerror',e=>console.error('[err]',e.message));
await page.goto(`${base}/Tests/IdScanHarness/harness.html`,{waitUntil:'load'});
await page.waitForFunction('window.__ready===true');
const file=process.argv[2];
const dataUrl='data:image/'+(file.endsWith('.png')?'png':'jpeg')+';base64,'+fs.readFileSync(path.join(here,'fixtures',file)).toString('base64');
const out = await page.evaluate(async (url) => {
  const blob = await window.__blob(url);
  const prepared = await IdScan.prepare(blob);
  const bands = IdScan.readBands(prepared);
  return {
    size: [prepared.width, prepared.height],
    bandCount: bands.length,
    bands: bands.map(b=>({
      y: Math.round(b.y), x0: b.x0, x1: b.x1, quality: +b.quality.toFixed(2),
      nTokens: b.tokens.length,
      value: b.digits.map(t=>t.digit).join(''),
      scores: b.tokens.map(t=>(t.kind==='separator'?'|':t.digit+':'+(t.score||0).toFixed(2))+'(x'+t.x+'..'+(t.x+t.width)+' h'+t.height+')').join(' ')
    }))
  };
}, dataUrl);
console.log('size',out.size,'bands',out.bandCount);
for (const b of out.bands) console.log('y='+b.y,'q='+b.quality,'n='+b.nTokens,'value='+b.value,'\n   ',b.scores);
await browser.close(); server.close();
