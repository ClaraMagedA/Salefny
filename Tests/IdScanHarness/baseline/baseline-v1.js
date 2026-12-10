/* Verbatim port of the ID page's script as it shipped on 2026-12-05 (branch nourhan,
   commit 658d046). The OCR half of scanDocument() is here without the DOM writes so the
   harness can run the OLD code over the same synthetic cards and print a before/after.
   Nothing in the app loads this file. */
window.BaselineScan = (function () {
  'use strict';

  function normalizeDigits(value) {
    return (value || '')
      .replace(/[\u0660-\u0669]/g, c => String.fromCharCode(48 + (c.charCodeAt(0) - 0x0660)))
      .replace(/[\u06F0-\u06F9]/g, c => String.fromCharCode(48 + (c.charCodeAt(0) - 0x06F0)));
  }

  function normalizeName(value) {
    return normalizeDigits(value || '')
      .replace(/[\u0640]/g, '')
      .replace(/[\u0622\u0623\u0625]/g, '\u0627')
      .replace(/\u0629/g, '\u0647')
      .replace(/\s+/g, ' ')
      .trim();
  }

  function pad(value) { return String(value).padStart(2, '0'); }

  const MIN_LONG_SIDE = 500;
  const MIN_SHARPNESS = 20;

  function grayscaleOf(ctx, w, h) {
    const img = ctx.getImageData(0, 0, w, h);
    const d = img.data;
    const gray = new Uint8ClampedArray(w * h);
    for (let i = 0, p = 0; i < d.length; i += 4, p++) {
      gray[p] = 0.299 * d[i] + 0.587 * d[i + 1] + 0.114 * d[i + 2];
    }
    return gray;
  }

  function sharpnessOf(gray, w, h) {
    let sum = 0, sumSq = 0, n = 0;
    for (let y = 1; y < h - 1; y++) {
      for (let x = 1; x < w - 1; x++) {
        const i = y * w + x;
        const v = 4 * gray[i] - gray[i - 1] - gray[i + 1] - gray[i - w] - gray[i + w];
        sum += v; sumSq += v * v; n++;
      }
    }
    if (!n) return 0;
    const mean = sum / n;
    return sumSq / n - mean * mean;
  }

  function percentileStretch(gray) {
    const hist = new Uint32Array(256);
    for (let i = 0; i < gray.length; i++) hist[gray[i]]++;
    const lowCut = gray.length * 0.02, highCut = gray.length * 0.98;
    let acc = 0, lo = 0, hi = 255;
    for (let v = 0; v < 256; v++) { acc += hist[v]; if (acc >= lowCut) { lo = v; break; } }
    acc = 0;
    for (let v = 0; v < 256; v++) { acc += hist[v]; if (acc >= highCut) { hi = v; break; } }
    if (hi - lo < 20) { lo = Math.max(0, lo - 10); hi = Math.min(255, hi + 10); }
    const scale = 255 / Math.max(1, hi - lo);
    const out = new Uint8ClampedArray(gray.length);
    for (let i = 0; i < gray.length; i++) out[i] = Math.max(0, Math.min(255, (gray[i] - lo) * scale));
    return out;
  }

  function otsuThreshold(gray) {
    const hist = new Uint32Array(256);
    for (let i = 0; i < gray.length; i++) hist[gray[i]]++;
    const total = gray.length;
    let sumAll = 0;
    for (let v = 0; v < 256; v++) sumAll += v * hist[v];
    let sumB = 0, wB = 0, best = 0, threshold = 128;
    for (let v = 0; v < 256; v++) {
      wB += hist[v];
      if (!wB) continue;
      const wF = total - wB;
      if (!wF) break;
      sumB += v * hist[v];
      const mB = sumB / wB, mF = (sumAll - sumB) / wF;
      const between = wB * wF * (mB - mF) * (mB - mF);
      if (between > best) { best = between; threshold = v; }
    }
    return threshold;
  }

  function canvasFromGray(gray, w, h, binarize) {
    const c = document.createElement('canvas');
    c.width = w; c.height = h;
    const ctx = c.getContext('2d');
    const img = ctx.createImageData(w, h);
    const t = binarize ? otsuThreshold(gray) : 0;
    for (let i = 0, p = 0; p < gray.length; i += 4, p++) {
      const g = binarize ? (gray[p] > t ? 255 : 0) : gray[p];
      img.data[i] = img.data[i + 1] = img.data[i + 2] = g;
      img.data[i + 3] = 255;
    }
    ctx.putImageData(img, 0, 0);
    return c;
  }

  const toBlob = canvas => new Promise(r => canvas.toBlob(r, 'image/png'));

  async function preprocessImage(source) {
    const bitmap = await createImageBitmap(source);
    const longSide = Math.max(bitmap.width, bitmap.height);
    let scale = 1;
    if (longSide < 1800) scale = Math.min(3, 1800 / longSide);
    else if (longSide > 3200) scale = 3200 / longSide;

    const w = Math.round(bitmap.width * scale), h = Math.round(bitmap.height * scale);
    const c = document.createElement('canvas');
    c.width = w; c.height = h;
    const ctx = c.getContext('2d');
    ctx.imageSmoothingQuality = 'high';
    ctx.drawImage(bitmap, 0, 0, w, h);

    const sw = Math.min(640, bitmap.width), sh = Math.round(bitmap.height * sw / bitmap.width);
    const sc = document.createElement('canvas');
    sc.width = sw; sc.height = sh;
    const sctx = sc.getContext('2d');
    sctx.drawImage(bitmap, 0, 0, sw, sh);
    const sharpness = sharpnessOf(grayscaleOf(sctx, sw, sh), sw, sh);

    const stretched = percentileStretch(grayscaleOf(ctx, w, h));
    return {
      longSide: longSide,
      sharpness: sharpness,
      gray: await toBlob(canvasFromGray(stretched, w, h, false)),
      binary: () => toBlob(canvasFromGray(stretched, w, h, true))
    };
  }

  const GOVERNORATES = [1, 2, 3, 4, 11, 12, 13, 14, 15, 16, 17, 18, 19, 21, 22, 23, 24, 25, 26, 27, 28, 29, 31, 32, 33, 34, 35, 88];

  function isPlausibleNationalId(id) {
    if (!/^[23]\d{13}$/.test(id)) return false;
    const year = (id[0] === '2' ? 1900 : 2000) + parseInt(id.substr(1, 2), 10);
    const month = parseInt(id.substr(3, 2), 10), day = parseInt(id.substr(5, 2), 10);
    const born = new Date(year, month - 1, day);
    if (born.getFullYear() !== year || born.getMonth() !== month - 1 || born.getDate() !== day) return false;
    if (born > new Date()) return false;
    return GOVERNORATES.indexOf(parseInt(id.substr(7, 2), 10)) >= 0;
  }

  function findNationalId(text) {
    const found = [];
    (text || '').split(/\r?\n/).concat([(text || '').replace(/\r?\n/g, ' ')]).forEach(line => {
      const compact = normalizeDigits(line)
        .replace(/[Oo]/g, '0').replace(/[Il|]/g, '1').replace(/S/g, '5').replace(/B/g, '8').replace(/[Zz]/g, '2')
        .replace(/[\s\-.,:]/g, '');
      for (let i = 0; i + 14 <= compact.length; i++) {
        const candidate = compact.substr(i, 14);
        if (/^[23]\d{13}$/.test(candidate)) found.push(candidate);
      }
    });
    const good = found.find(isPlausibleNationalId);
    if (good) return { value: good, confident: true };
    return { value: found[0] || '', confident: false };
  }

  function parseExpiry(text) {
    const normalized = normalizeDigits(text);
    const dates = [];
    const push = (y, m, d) => {
      y = parseInt(y, 10); m = parseInt(m, 10); d = parseInt(d, 10);
      if (y >= 2000 && y <= 2100 && m >= 1 && m <= 12 && d >= 1 && d <= 31) dates.push(y + '-' + pad(m) + '-' + pad(d));
    };
    let m;
    const dmy = /(\d{1,2})\s*[\/\-.]\s*(\d{1,2})\s*[\/\-.]\s*(\d{4})/g;
    while ((m = dmy.exec(normalized)) !== null) {
      const a = parseInt(m[1], 10), b = parseInt(m[2], 10);
      if (a > 12 && b <= 12) push(m[3], b, a);
      else if (b > 12 && a <= 12) push(m[3], a, b);
      else push(m[3], b, a);
    }
    const ymd = /(\d{4})\s*[\/\-.]\s*(\d{1,2})\s*[\/\-.]\s*(\d{1,2})/g;
    while ((m = ymd.exec(normalized)) !== null) push(m[1], m[2], m[3]);
    dates.sort();
    return dates.length ? dates[dates.length - 1] : '';
  }

  const CARD_WORDS = ['جمهوريه', 'مصر', 'العربيه', 'بطاقه', 'تحقيق', 'الشخصيه', 'وزاره', 'الداخليه',
    'الرقم', 'القومي', 'تاريخ', 'الميلاد', 'الانتهاء', 'انتهاء', 'الاصدار', 'الديانه', 'مسلم', 'مسيحي',
    'الجنسيه', 'الوظيفه', 'الحاله', 'الاجتماعيه', 'محافظه', 'قسم', 'مركز', 'شارع', 'ذكر', 'انثي', 'انثى'];

  function nameTokens(value) {
    return normalizeName(value).replace(/[^\u0600-\u06FF\s]/g, ' ')
      .replace(/[\u064B-\u065F\u0670]/g, '')
      .replace(/[\u0649]/g, '\u064A')
      .split(/\s+/).filter(t => t.length >= 2);
  }

  function editDistance(a, b) {
    const dp = [];
    for (let i = 0; i <= a.length; i++) { dp[i] = [i]; }
    for (let j = 1; j <= b.length; j++) dp[0][j] = j;
    for (let i = 1; i <= a.length; i++)
      for (let j = 1; j <= b.length; j++)
        dp[i][j] = Math.min(dp[i - 1][j] + 1, dp[i][j - 1] + 1, dp[i - 1][j - 1] + (a[i - 1] === b[j - 1] ? 0 : 1));
    return dp[a.length][b.length];
  }

  function isHeaderToken(token) {
    return CARD_WORDS.some(w => token === w || (w.length >= 5 && token.length >= 5 && editDistance(token, w) <= 1));
  }

  function snapToken(token, expectedTokens) {
    for (const e of expectedTokens) {
      if (token === e) return e;
      if (e.length >= 4 && token.length >= 4 && editDistance(token, e) <= 1) return e;
    }
    return token;
  }

  function guessName(text, expectedName) {
    const expectedTokens = nameTokens(expectedName);
    const lines = (text || '').split(/\r?\n/).map(l => nameTokens(l)).filter(t => t.length);
    const read = [];
    let matched = 0;
    const seen = new Set();
    lines.forEach(tokens => {
      const clean = tokens.filter(t => !isHeaderToken(t));
      if (!clean.length) return;
      const snapped = clean.map(t => snapToken(t, expectedTokens));
      const hits = snapped.filter(t => expectedTokens.indexOf(t) >= 0);
      if (hits.length) {
        hits.forEach(t => { if (!seen.has(t)) { seen.add(t); matched++; } });
        read.push(snapped.join(' '));
      }
    });
    if (read.length) return { value: read.join(' '), matched: matched };
    const fallback = lines.map(t => t.filter(x => !isHeaderToken(x))).filter(t => t.length >= 2).slice(0, 2);
    return { value: fallback.map(t => t.join(' ')).join(' '), matched: 0 };
  }

  function wordConfidence(data, test) {
    const words = (data && data.words) || [];
    const scores = words.filter(w => test(w.text || '')).map(w => w.confidence).filter(c => typeof c === 'number');
    if (!scores.length) return null;
    return scores.reduce((a, b) => a + b, 0) / scores.length;
  }

  const delay = ms => new Promise(r => setTimeout(r, ms));

  async function readCard(image, opts) {
    opts = opts || {};
    const expectedName = opts.expectedName || '';
    const prepared = await preprocessImage(image);
    if (prepared.longSide < MIN_LONG_SIDE) return { gate: 'too-small', number: { value: '', confident: false }, expiry: '', name: { value: '', matched: 0 } };
    if (prepared.sharpness < MIN_SHARPNESS) return { gate: 'blurry', number: { value: '', confident: false }, expiry: '', name: { value: '', matched: 0 } };

    const worker = await Tesseract.createWorker(opts.langs || ['eng', 'ara'], 1, opts.tesseractOptions || {});
    const result = { number: { value: '', confident: false }, expiry: '', name: { value: '', matched: 0 }, numberConf: null, passes: [] };
    let pooledText = '';
    try {
      await worker.setParameters({ user_defined_dpi: '300' });
      const passes = [
        { label: 'gray-p11', psm: '11', binary: false },
        { label: 'gray-p6', psm: '6', binary: false },
        { label: 'bin-p11', psm: '11', binary: true },
        { label: 'bin-p6', psm: '6', binary: true }
      ];
      let binaryImage = null;
      for (let i = 0; i < passes.length; i++) {
        const complete = result.number.confident && result.expiry && result.name.matched >= 2;
        if (complete) break;
        const pass = passes[i];
        let img = prepared.gray;
        if (pass.binary) { if (!binaryImage) binaryImage = await prepared.binary(); img = binaryImage; }
        await worker.setParameters({ tessedit_pageseg_mode: pass.psm });
        const out = await worker.recognize(img);
        const text = (out && out.data && out.data.text) || '';
        pooledText += '\n' + text;
        result.passes.push({ pass: pass.label, text: text });

        const num = findNationalId(text);
        if (num.value && (!result.number.value || (num.confident && !result.number.confident))) {
          result.number = num;
          result.numberConf = wordConfidence(out.data, t => /[0-9\u0660-\u0669]{6,}/.test(t));
        }
        const exp = parseExpiry(text);
        if (exp && (!result.expiry || exp > result.expiry)) result.expiry = exp;
        const nm = guessName(text, expectedName);
        if (nm.value && (nm.matched > result.name.matched || !result.name.value)) result.name = nm;
        await delay(0);
      }
      if (!result.number.confident) {
        const n2 = findNationalId(pooledText);
        if (n2.value && (n2.confident || !result.number.value)) result.number = n2;
      }
      if (!result.expiry) result.expiry = parseExpiry(pooledText);
      result.pooledText = pooledText;
    } finally {
      try { await worker.terminate(); } catch (e) { }
    }
    return result;
  }

  return { readCard, findNationalId, parseExpiry, guessName, preprocessImage };
})();
