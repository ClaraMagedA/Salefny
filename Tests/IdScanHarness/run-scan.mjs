// Runs the ID page's own scanning code over the synthetic cards in fixtures/ inside
// headless Chrome and prints what was read against what the card actually says.
//
//   node render-cards.mjs          # (re)draw the cards
//   node run-scan.mjs              # the current page code
//   node run-scan.mjs --baseline   # the code as it shipped before the fix
//
// Needs a Chrome binary: CHROME_PATH, or /usr/bin/google-chrome.
import fs from 'fs';
import http from 'http';
import path from 'path';
import puppeteer from 'puppeteer-core';

const here = path.dirname(new URL(import.meta.url).pathname);
const repo = path.resolve(here, '../..');
const fixtures = path.join(here, 'fixtures');
const langdata = path.join(here, '.langdata');
const baseline = process.argv.includes('--baseline');
const only = process.argv.find(a => a.startsWith('--only='))?.slice('--only='.length);

if (!fs.existsSync(path.join(fixtures, 'manifest.json'))) {
  console.error('No fixtures yet. Run: node render-cards.mjs');
  process.exit(1);
}

// tesseract.js fetches <langPath>/<lang>.traineddata.gz, so both packs go in one folder.
fs.mkdirSync(langdata, { recursive: true });
for (const lang of ['ara', 'eng']) {
  const from = path.join(here, 'node_modules/@tesseract.js-data', lang, '4.0.0_best_int', `${lang}.traineddata.gz`);
  const to = path.join(langdata, `${lang}.traineddata.gz`);
  if (!fs.existsSync(to)) fs.copyFileSync(from, to);
}

const types = { '.html': 'text/html', '.js': 'text/javascript', '.wasm': 'application/wasm', '.gz': 'application/gzip' };
const server = http.createServer((req, res) => {
  const url = decodeURIComponent(req.url.split('?')[0]);
  const file = url.startsWith('/langdata/')
    ? path.join(langdata, url.slice('/langdata/'.length))
    : url.startsWith('/node_modules/')
      ? path.join(here, url.slice(1))
      : path.join(repo, url);
  const allowed = [repo, langdata, path.join(here, 'node_modules')];
  if (!allowed.some(root => file.startsWith(root))) { res.writeHead(403).end(); return; }
  fs.readFile(file, (err, data) => {
    if (err) { res.writeHead(404).end(String(err)); return; }
    res.writeHead(200, { 'Content-Type': types[path.extname(file)] || 'application/octet-stream' });
    res.end(data);
  });
});
await new Promise(r => server.listen(0, '127.0.0.1', r));
const base = `http://127.0.0.1:${server.address().port}`;

const browser = await puppeteer.launch({
  executablePath: process.env.CHROME_PATH || '/usr/bin/google-chrome',
  headless: 'new',
  args: ['--no-sandbox', '--disable-dev-shm-usage']
});
const page = await browser.newPage();
page.on('console', m => { if (m.type() === 'error') console.error('[page]', m.text()); });
page.on('pageerror', e => console.error('[page error]', e.message));
await page.goto(`${base}/Tests/IdScanHarness/harness.html`, { waitUntil: 'load' });
await page.waitForFunction('window.__ready === true');
if (baseline && !(await page.evaluate('!!window.BaselineScan'))) {
  console.error('BaselineScan did not load'); process.exit(1);
}
if (!baseline && !(await page.evaluate('!!window.IdScan'))) {
  console.error('IdScan did not load from /wwwroot/js/id-scan.js'); process.exit(1);
}

const manifest = JSON.parse(fs.readFileSync(path.join(fixtures, 'manifest.json'), 'utf8'));
const rows = [];
for (const item of manifest) {
  if (only && !item.file.includes(only)) continue;
  const dataUrl = 'data:image/' + (item.file.endsWith('.png') ? 'png' : 'jpeg') + ';base64,'
    + fs.readFileSync(path.join(fixtures, item.file)).toString('base64');
  const started = Date.now();
  const got = await page.evaluate(async (url, useBaseline, profile) => {
    const blob = await window.__blob(url);
    if (useBaseline) {
      const r = await window.BaselineScan.readCard(blob, { expectedName: '' });
      return { number: (r.number && r.number.value) || '', numberConfident: !!(r.number && r.number.confident), expiry: r.expiry || '', name: (r.name && r.name.value) || '', gate: r.gate || null };
    }
    const r = await window.IdScan.readDocument(blob, { expectedName: profile, profileName: profile });
    return { number: r.number.value, numberConfident: r.number.confident, expiry: r.expiry, name: r.name.value, gate: r.gate || null, scriptMismatch: !!r.scriptMismatch };
  }, dataUrl, baseline, item.profile || '');
  const seconds = ((Date.now() - started) / 1000).toFixed(1);

  const checks = [];
  if (item.expect.number) checks.push(got.number === item.expect.number);
  if (item.expect.expiry) checks.push(got.expiry === item.expect.expiry);
  if (item.expect.name) checks.push(got.name.includes(item.expect.name.split(' ')[0]));
  // a Latin profile name against an Arabic card must be accepted and flagged, not rejected
  // only a side that carries the name can be flagged for review
  const carriesName = item.note === 'front' || item.note === 'photoFront' || item.note === 'combined';
  if (item.expect.name === null && item.profile && /[a-z]/i.test(item.profile) && carriesName) {
    checks.push(got.scriptMismatch === true);
  }
  const pass = checks.length ? checks.every(Boolean) : null;
  rows.push({ file: item.file, expect: item.expect, got, seconds: Number(seconds), pass });
  console.log([
    (pass === null ? ' -' : pass ? 'PASS' : 'FAIL').padEnd(4),
    item.file.padEnd(26),
    `${seconds}s`.padStart(6),
    'num=' + (got.number || '-').padEnd(14),
    'exp=' + (got.expiry || '-').padEnd(10),
    'name=' + (got.name || '-'),
    got.scriptMismatch ? 'review' : ''
  ].join(' '));
}

const passed = rows.filter(r => r.pass === true).length;
const graded = rows.filter(r => r.pass !== null).length;
console.log(`\n${passed}/${graded} scenarios read correctly` + (baseline ? ' (BASELINE, old code)' : ''));
fs.writeFileSync(path.join(here, baseline ? 'results-baseline.json' : 'results.json'), JSON.stringify(rows, null, 2));

await browser.close();
server.close();
process.exitCode = passed === graded ? 0 : 1;
