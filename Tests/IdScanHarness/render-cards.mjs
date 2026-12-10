// Renders the synthetic Egyptian ID cards used by run-scan.mjs.
// Cards are drawn in headless Chrome so the Arabic text is shaped by a real font stack.
import fs from 'fs';
import path from 'path';
import puppeteer from 'puppeteer-core';

const here = path.dirname(new URL(import.meta.url).pathname);
const out = path.join(here, 'fixtures');
const chrome = process.env.CHROME_PATH || '/usr/bin/google-chrome';

const PEOPLE = [
  {
    id: 'p1',
    number: '30501150201244',
    name: 'نورهان رمضان حسن محمد',
    address: '١٢ شارع الجلاء - القاهرة',
    birth: '2005/01/15',
    place: 'القاهرة',
    cardNumber: '123456789012',
    // her real case: the profile name is Latin and the card is Arabic
    profile: 'bella',
    expiry: '2031/04/18',
    religion: 'مسلمة', marital: 'عزباء', job: 'طالبة', issuer: 'مديرية أمن القاهرة'
  },
  {
    id: 'p2',
    number: '29408150101238',
    name: 'مريم عبد الرحمن سيد إبراهيم',
    address: '٧ شارع الهرم - الجيزة',
    birth: '1994/08/15',
    place: 'الجيزة',
    cardNumber: '998877665544',
    profile: 'مريم عبد الرحمن سيد',
    expiry: '2029/11/02',
    religion: 'مسيحية', marital: 'متزوجة', job: 'محاسبة', issuer: 'مديرية أمن الجيزة'
  }
];

// A profile name in Latin letters cannot be compared with an Arabic card, so those cards are
// graded on the number, the expiry and the review flag rather than on the name text.
const nameExpect = (person) => (person.profile && /[a-z]/i.test(person.profile) ? null : person.name);
const scenarios = [];
for (const person of PEOPLE) {
  for (const arabic of [true, false]) {
    const tag = arabic ? 'ar' : 'lat';
    scenarios.push({
      file: `front_${person.id}_${tag}.png`, kind: 'front', person, arabic,
      expect: { number: person.number, expiry: null, name: nameExpect(person) }
    });
    scenarios.push({
      file: `back_${person.id}_${tag}.png`, kind: 'back', person, arabic,
      expect: { number: null, expiry: person.expiry.replace(/\//g, '-'), name: null }
    });
  }
  // phone photo of a card lying on a desk
  scenarios.push({
    file: `photo_front_${person.id}.jpg`, kind: 'photoFront', person, arabic: true,
    expect: { number: person.number, expiry: null, name: nameExpect(person) }
  });
  scenarios.push({
    file: `photo_back_${person.id}.jpg`, kind: 'photoBack', person, arabic: true,
    expect: { number: null, expiry: person.expiry.replace(/\//g, '-'), name: null }
  });
}
scenarios.push({
  file: 'photo_combined_p1.jpg', kind: 'combined', person: PEOPLE[0], arabic: true,
  expect: { number: PEOPLE[0].number, expiry: PEOPLE[0].expiry.replace(/\//g, '-'), name: nameExpect(PEOPLE[0]) }
});

const browser = await puppeteer.launch({ executablePath: chrome, headless: 'new', args: ['--no-sandbox'] });
const page = await browser.newPage();
await page.goto('file://' + path.join(here, 'render.html'), { waitUntil: 'load' });
await page.evaluate(() => document.fonts.ready);
fs.mkdirSync(out, { recursive: true });

const png = {};
for (const person of PEOPLE) {
  for (const arabic of [true, false]) {
    const opts = { ...person, arabic };
    png[`front_${person.id}_${arabic ? 'ar' : 'lat'}`] = await page.evaluate(
      (kind, o) => window.renderCard(kind, o), 'front', opts);
    png[`back_${person.id}_${arabic ? 'ar' : 'lat'}`] = await page.evaluate(
      (kind, o) => window.renderCard(kind, o), 'back', opts);
  }
}

const manifest = [];
const write = (file, dataUrl) => {
  fs.writeFileSync(path.join(out, file), Buffer.from(dataUrl.split(',')[1], 'base64'));
};
for (const s of scenarios) {
  if (s.kind === 'front' || s.kind === 'back') {
    write(s.file, png[`${s.kind}_${s.person.id}_${s.arabic ? 'ar' : 'lat'}`]);
  } else if (s.kind === 'photoFront' || s.kind === 'photoBack') {
    const source = s.kind === 'photoFront' ? png[`front_${s.person.id}_ar`] : png[`back_${s.person.id}_ar`];
    write(s.file, await page.evaluate((d) => window.renderPhoto(d, 1500, 0.82), source));
  } else if (s.kind === 'combined') {
    write(s.file, await page.evaluate(
      (a, b) => window.stackTwo(a, b, 1400),
      png[`front_${s.person.id}_ar`], png[`back_${s.person.id}_ar`]));
  }
  manifest.push({
    file: s.file,
    expect: s.expect,
    profile: s.person.profile || '',
    note: s.kind
  });
}
fs.writeFileSync(path.join(out, 'manifest.json'), JSON.stringify(manifest, null, 2));
await browser.close();
console.log(`rendered ${manifest.length} cards into ${out}`);
