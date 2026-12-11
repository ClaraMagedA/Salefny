// Drives the two-capture verification page (its markup, its own id-scan.js) the way a
// person would: pick a front photo, then a back photo, and read what the form ends up with.
import fs from 'fs'; import http from 'http'; import path from 'path';
import puppeteer from 'puppeteer-core';
const here = path.dirname(new URL(import.meta.url).pathname);
const repo = path.resolve(here, '../..');
const langdata = path.join(here, '.langdata');
const types = { '.html': 'text/html', '.js': 'text/javascript', '.wasm': 'application/wasm', '.gz': 'application/gzip', '.css': 'text/css' };
const server = http.createServer((req, res) => {
  const url = decodeURIComponent(req.url.split('?')[0]);
  const file = url.startsWith('/langdata/') ? path.join(langdata, url.slice(10))
    : url.startsWith('/node_modules/') ? path.join(here, url.slice(1))
    : path.join(repo, url);
  fs.readFile(file, (e, d) => { if (e) { res.writeHead(404).end(String(e)); return; } res.writeHead(200, { 'Content-Type': types[path.extname(file)] || 'application/octet-stream' }); res.end(d); });
});
await new Promise(r => server.listen(0, '127.0.0.1', r));
const base = `http://127.0.0.1:${server.address().port}`;
const browser = await puppeteer.launch({ executablePath: process.env.CHROME_PATH || '/usr/bin/google-chrome', headless: 'new', args: ['--no-sandbox', '--disable-dev-shm-usage'] });
const page = await browser.newPage();
page.on('pageerror', e => console.error('[page error]', e.message));
await page.goto(`${base}/Tests/IdScanHarness/page-harness.html`, { waitUntil: 'load' });
await page.waitForFunction('window.__ready === true');

const pick = async (capture, file) => {
  const dataUrl = 'data:image/' + (file.endsWith('.png') ? 'png' : 'jpeg') + ';base64,' + fs.readFileSync(path.join(here, 'fixtures', file)).toString('base64');
  await page.evaluate(async (capture, url, name) => {
    const blob = await (await fetch(url)).blob();
    const dt = new DataTransfer();
    dt.items.add(new File([blob], name, { type: blob.type }));
    const input = document.querySelector(`[data-capture="${capture}"] [data-role="input"]`);
    input.files = dt.files;
    input.dispatchEvent(new Event('change', { bubbles: true }));
  }, capture, dataUrl, file);
};
const state = () => page.evaluate(() => {
  const read = id => { const el = document.getElementById(id); return el ? { value: el.value, readOnly: el.readOnly } : null; };
  const preview = c => { const el = document.querySelector(`[data-capture="${c}"] [data-role="preview"]`); return el ? !el.classList.contains('d-none') : null; };
  const sideStatus = c => { const el = document.querySelector(`[data-capture="${c}"] [data-role="status"]`); return el ? el.textContent.trim() : null; };
  return {
    number: read('scanNumber'), expiry: read('scanExpiry'), name: read('scanName'),
    submitDisabled: document.getElementById('submitVerify').disabled,
    editLabel: document.getElementById('editScan').textContent.trim(),
    frontPreview: preview('front'), backPreview: preview('back'),
    frontStatus: sideStatus('front'), backStatus: sideStatus('back'),
    status: document.getElementById('cameraStatus').textContent.trim(),
    note: document.getElementById('scanNameNote').textContent.trim(),
    noteVisible: !document.getElementById('scanNameNote').classList.contains('d-none')
  };
});

console.log('before any photo:', JSON.stringify(await state()));
if (process.argv.includes('--back-only')) {
  // the number is printed on the front, so a back on its own must leave the form unsendable
  await pick('back', 'back_p1_ar.png');
  await new Promise(r => setTimeout(r, 12000));
  console.log('back only:', JSON.stringify(await state()));
  await browser.close(); server.close(); process.exit(0);
}
await pick('front', 'front_p1_ar.png');
await page.waitForFunction("document.getElementById('scanNumber').value.length > 0", { timeout: 40000 });
await new Promise(r => setTimeout(r, 1500));
console.log('after front:', JSON.stringify(await state()));
await pick('back', 'back_p1_ar.png');
await page.waitForFunction("document.getElementById('scanExpiry').value.length > 0", { timeout: 40000 });
await new Promise(r => setTimeout(r, 1500));
console.log('after back:', JSON.stringify(await state()));
await page.click('#editScan');
await new Promise(r => setTimeout(r, 300));
console.log('after manual edit:', JSON.stringify(await state()));
await browser.close(); server.close();
