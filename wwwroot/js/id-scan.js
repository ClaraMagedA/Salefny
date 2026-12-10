/* Reading an Egyptian national ID (or a passport) from a photo, in the browser.
 *
 * Used by Views/Verification/Verify.cshtml and by Tests/IdScanHarness, so the tests run
 * exactly the code the page runs.
 *
 * Why it does not just hand the photo to Tesseract: an Egyptian card prints its numbers
 * in Arabic-Indic digits (٠-٩), and Tesseract's Arabic model misreads those badly (it
 * returns a run of ٠ and ١ for almost any number). So the digits are read separately:
 * the photo is thresholded, split into connected shapes, each shape is matched against
 * digit shapes drawn by the browser's own fonts, and the result is accepted only when it
 * is a structurally valid national ID. Tesseract still reads the Arabic text (the name,
 * the labels, and dates printed in Latin digits).
 */
(function (global) {
  'use strict';

  // ---------------------------------------------------------------- settings
  var settings = {
    tesseract: {
      workerPath: 'https://cdn.jsdelivr.net/npm/tesseract.js@5.1.1/dist/worker.min.js',
      corePath: 'https://cdn.jsdelivr.net/npm/tesseract.js-core@5.1.1',
      langPath: 'https://tessdata.projectnaptha.com/4.0.0_best',
      langs: ['ara', 'eng']
    },
    longSide: 1600,
    minLongSide: 500,
    minSharpness: 18
  };

  function configure(options) {
    if (!options) return settings;
    if (options.tesseract) Object.assign(settings.tesseract, options.tesseract);
    ['longSide', 'minLongSide', 'minSharpness'].forEach(function (key) {
      if (typeof options[key] === 'number') settings[key] = options[key];
    });
    return settings;
  }
  // ---------------------------------------------------------------- digits and text
  var ARABIC_INDIC = /[\u0660-\u0669\u06F0-\u06F9]/;
  var ARABIC_LETTERS = /[\u0621-\u064A]/;
  var LATIN_LETTERS = /[A-Za-z]/;

  function normalizeDigits(value) {
    return String(value == null ? '' : value)
      .replace(/[\u0660-\u0669]/g, function (c) { return String.fromCharCode(48 + c.charCodeAt(0) - 0x0660); })
      .replace(/[\u06F0-\u06F9]/g, function (c) { return String.fromCharCode(48 + c.charCodeAt(0) - 0x06F0); });
  }

  // Letters and marks that OCR confuses with digits, mapped so a digit run survives.
  function digitsOf(value) {
    return normalizeDigits(value)
      .replace(/[OoQ]/g, '0')
      .replace(/[Il|!\[\]]/g, '1')
      .replace(/[Zz]/g, '2')
      .replace(/[Ss]/g, '5')
      .replace(/[Bb]/g, '8')
      .replace(/[Gg]/g, '6')
      .replace(/[Tt]/g, '7')
      .replace(/[^0-9]/g, '');
  }

  function normalizeName(value) {
    return normalizeDigits(value || '')
      .replace(/[\u0640]/g, '')
      .replace(/[\u064B-\u065F\u0670]/g, '')
      .replace(/[\u0622\u0623\u0625]/g, '\u0627')
      .replace(/\u0629/g, '\u0647')
      .replace(/\u0649/g, '\u064A')
      .replace(/[^\u0600-\u06FFA-Za-z\s]/g, ' ')
      .replace(/\s+/g, ' ')
      .trim();
  }

  function pad(value) { return String(value).padStart(2, '0'); }

  function scriptOf(value) {
    var text = String(value || '');
    var arabic = ARABIC_LETTERS.test(text);
    var latin = LATIN_LETTERS.test(text);
    if (arabic && !latin) return 'arabic';
    if (latin && !arabic) return 'latin';
    if (arabic && latin) return 'mixed';
    return 'none';
  }

  // ---------------------------------------------------------------- national ID structure
  var GOVERNORATES = [1, 2, 3, 4, 11, 12, 13, 14, 15, 16, 17, 18, 19, 21, 22, 23, 24, 25, 26, 27, 28, 29, 31, 32, 33, 34, 35, 88];

  // Graded score instead of a yes/no: a candidate with the right century digit but a
  // misread month should lose to one that is fully plausible, not disappear.
  function idScore(id) {
    if (!/^[23]\d{13}$/.test(id || '')) return -1000;
    var score = 8;
    var year = (id[0] === '2' ? 1900 : 2000) + parseInt(id.substr(1, 2), 10);
    var month = parseInt(id.substr(3, 2), 10);
    var day = parseInt(id.substr(5, 2), 10);
    var daysInMonth = month >= 1 && month <= 12 ? new Date(year, month, 0).getDate() : 0;
    if (month >= 1 && month <= 12 && day >= 1 && day <= daysInMonth) score += 8; else score -= 8;
    var governorate = parseInt(id.substr(7, 2), 10);
    if (GOVERNORATES.indexOf(governorate) >= 0) score += 8; else score -= 6;
    return score;
  }

  function isPlausibleNationalId(id) { return idScore(id) >= 20; }

  // Every 14-digit window in a piece of text, plus one-digit repairs of 13/15 digit
  // runs when exactly one repair is structurally valid.
  function numberCandidates(text, weight) {
    var out = [];
    var lines = String(text || '').split(/\r?\n/);
    lines.forEach(function (line) {
      var runs = [];
      // split the line into digit runs, keeping the Arabic-Indic and Latin digits
      var normalized = normalizeDigits(line);
      var buffer = '';
      for (var i = 0; i < normalized.length; i++) {
        var ch = normalized[i];
        if (/[0-9]/.test(ch)) { buffer += ch; continue; }
        if (buffer.length) { runs.push(buffer); buffer = ''; }
        // a stray letter between digits is very often a misread digit
        var mapped = digitsOf(ch);
        if (mapped && /[OoQIl|!\[\]ZzSsBbGgTt]/.test(ch)) buffer += mapped;
      }
      if (buffer.length) runs.push(buffer);

      runs.forEach(function (run) {
        if (run.length >= 14) {
          for (var i = 0; i + 14 <= run.length; i++) {
            var window = run.substr(i, 14);
            var score = idScore(window);
            if (score > -1000) out.push({ value: window, score: score + (weight || 0), repair: null });
          }
        } else if (run.length === 13 || run.length === 15) {
          var repairs = [];
          if (run.length === 15) {
            for (var i = 0; i < 15; i++) {
              var cut = run.slice(0, i) + run.slice(i + 1);
              if (isPlausibleNationalId(cut)) repairs.push(cut);
            }
          } else {
            for (var pos = 0; pos <= 13; pos++) {
              for (var d = 0; d <= 9; d++) {
                var grown = run.slice(0, pos) + d + run.slice(pos);
                if (isPlausibleNationalId(grown)) repairs.push(grown);
              }
            }
          }
          var unique = repairs.filter(function (v, i) { return repairs.indexOf(v) === i; });
          if (unique.length === 1) out.push({ value: unique[0], score: idScore(unique[0]) - 6 + (weight || 0), repair: run });
        }
      });
    });
    return out;
  }

  function pickNumber(candidates) {
    if (!candidates.length) return { value: '', confident: false };
    var sorted = candidates.slice().sort(function (a, b) { return b.score - a.score; });
    var best = sorted[0];
    var plausible = idScore(best.value) >= 20;
    return { value: best.value, confident: plausible, score: best.score, confidence: best.confidence || 0 };
  }

  // ---------------------------------------------------------------- dates
  var MONTHS = { 'يناير': 1, 'فبراير': 2, 'مارس': 3, 'ابريل': 4, 'أبريل': 4, 'مايو': 5, 'يونيو': 6, 'يوليو': 7, 'اغسطس': 8, 'أغسطس': 8, 'سبتمبر': 9, 'اكتوبر': 10, 'أكتوبر': 10, 'نوفمبر': 11, 'ديسمبر': 12 };

  function dateCandidates(text) {
    var normalized = normalizeDigits(text);
    var out = [];
    var push = function (y, m, d) {
      y = parseInt(y, 10); m = parseInt(m, 10); d = parseInt(d == null ? 1 : d, 10);
      if (!(y >= 1990 && y <= 2100) || !(m >= 1 && m <= 12) || !(d >= 1 && d <= 31)) return;
      out.push(y + '-' + pad(m) + '-' + pad(d));
    };
    var m;
    var ymd = /(\d{4})\s*[\/\-.]\s*(\d{1,2})\s*[\/\-.]\s*(\d{1,2})/g;
    while ((m = ymd.exec(normalized)) !== null) push(m[1], m[2], m[3]);
    var dmy = /(\d{1,2})\s*[\/\-.]\s*(\d{1,2})\s*[\/\-.]\s*(\d{4})/g;
    while ((m = dmy.exec(normalized)) !== null) {
      var a = parseInt(m[1], 10), b = parseInt(m[2], 10);
      if (a > 12 && b <= 12) push(m[3], b, a);
      else if (b > 12 && a <= 12) push(m[3], a, b);
      else push(m[3], b, a);
    }
    // month/year only, as some cards print the expiry
    var my = /(?<!\d)(\d{1,2})\s*[\/\-.]\s*(\d{4})(?!\d)/g;
    while ((m = my.exec(normalized)) !== null) {
      var month = parseInt(m[1], 10);
      if (month >= 1 && month <= 12) push(m[2], month, 1);
    }
    return out.filter(function (v, i) { return out.indexOf(v) === i; });
  }

  // The expiry is the date that sits on the line labelled "تاريخ الانتهاء" (or the line
  // after it), and it is in the future. Fall back to the latest date on the card.
  function pickExpiry(text, today) {
    var lines = String(text || '').split(/\r?\n/).map(function (l) { return normalizeDigits(l); });
    var labelled = [];
    lines.forEach(function (line, index) {
      var near = /(الانتهاء|انتهاء|انتهـاء|Expiry|Expiration)/i.test(line);
      if (!near) return;
      dateCandidates(line).forEach(function (d) { labelled.push(d); });
      if (lines[index + 1]) dateCandidates(lines[index + 1]).forEach(function (d) { labelled.push(d); });
      if (lines[index - 1]) dateCandidates(lines[index - 1]).forEach(function (d) { labelled.push(d); });
    });
    var iso = today || new Date().toISOString().slice(0, 10);
    var future = function (list) {
      return list.filter(function (d) { return d > iso; }).sort();
    };
    var fromLabel = future(labelled);
    if (fromLabel.length) return fromLabel[fromLabel.length - 1];
    var all = future(dateCandidates(text).sort());
    if (all.length) return all[all.length - 1];
    return '';
  }

  // ---------------------------------------------------------------- names
  var HEADER_WORDS = ['جمهوريه', 'مصر', 'العربيه', 'بطاقه', 'تحقيق', 'الشخصيه', 'وزاره', 'الداخليه',
    'الرقم', 'القومي', 'تاريخ', 'الميلاد', 'الانتهاء', 'انتهاء', 'الاصدار', 'الديانه', 'مسلم', 'مسلمه',
    'مسيحي', 'مسيحيه', 'الجنسيه', 'الوظيفه', 'الحاله', 'الاجتماعيه', 'محافظه', 'قسم', 'مركز', 'شارع',
    'ذكر', 'انثي', 'انثى', 'عزباء', 'متزوجه', 'طالب', 'طالبه', 'بطاقة', 'الجمهورية', 'العربية',
    'العنوان', 'محل', 'الاصدار', 'المهنه', 'اسم', 'الاب', 'الام'];

  var ADDRESS_WORDS = ['شارع', 'ش', 'عماره', 'عمارة', 'شقه', 'شقة', 'دور', 'ميدان', 'حي', 'القاهره',
    'الجيزه', 'الاسكندريه', 'مديريه', 'امن', 'طريق', 'كورنيش', 'بجوار'];

  function nameTokens(value) {
    return normalizeName(value)
      .replace(/[0-9]/g, ' ')
      .split(/\s+/)
      .filter(function (t) { return t.length >= 2; });
  }

  function editDistance(a, b) {
    var previous = [];
    for (var j = 0; j <= b.length; j++) previous[j] = j;
    for (var i = 1; i <= a.length; i++) {
      var current = [i];
      for (var k = 1; k <= b.length; k++) {
        current[k] = Math.min(previous[k] + 1, current[k - 1] + 1, previous[k - 1] + (a[i - 1] === b[k - 1] ? 0 : 1));
      }
      previous = current;
    }
    return previous[b.length];
  }

  function isHeaderToken(token) {
    return HEADER_WORDS.some(function (word) {
      return token === word || (word.length >= 4 && token.length >= 4 && editDistance(token, word) <= 1);
    });
  }

  function isAddressToken(token) {
    return ADDRESS_WORDS.some(function (word) { return token === word || (word.length >= 4 && editDistance(token, word) <= 1); });
  }

  function snapToken(token, expected) {
    for (var i = 0; i < expected.length; i++) {
      if (token === expected[i]) return expected[i];
      if (expected[i].length >= 4 && token.length >= 4 && editDistance(token, expected[i]) <= 1) return expected[i];
    }
    return token;
  }

  // Scores every line as a possible holder name. The label "الاسم" on the card and the
  // profile name (when it is in Arabic) both push a line up.
  function guessName(text, expectedName) {
    var expected = scriptOf(expectedName) === 'arabic' ? nameTokens(expectedName) : [];
    var lines = String(text || '').split(/\r?\n/);
    var best = { value: '', score: -Infinity, matched: 0 };
    var afterNameLabel = 0;

    lines.forEach(function (line) {
      var normalized = normalizeName(line);
      var hasLabel = /(^|\s)الاسم(\s|$)/.test(normalized);
      if (hasLabel) afterNameLabel = 2;
      // a line with digits or separators is an address, a date or a number, never a name
      if (/[0-9]/.test(normalizeDigits(line))) { afterNameLabel = Math.max(0, afterNameLabel - 1); return; }
      var tokens = nameTokens(line);
      var scored = tokens.map(function (token) {
        if (isHeaderToken(token)) return { token: token, weight: -4 };
        if (isAddressToken(token)) return { token: token, weight: -3 };
        if (expected.length) {
          var hit = expected.some(function (e) { return e === token || (e.length >= 4 && editDistance(token, e) <= 1); });
          return { token: token, weight: hit ? 4 : 0 };
        }
        return { token: token, weight: 1 };
      });
      var keep = scored.filter(function (t) { return t.weight >= 0; });
      if (keep.length < 2 || keep.length > 5) { afterNameLabel = Math.max(0, afterNameLabel - 1); return; }

      var score = keep.reduce(function (sum, t) { return sum + t.weight; }, 0);
      if (afterNameLabel > 0) score += 3;
      if (hasLabel) score += 6;
      if (keep.length === 3 || keep.length === 4) score += 1;
      var matched = keep.filter(function (t) { return t.weight === 4; }).length;
      if (score > best.score) {
        best = {
          value: keep.map(function (t) { return snapToken(t.token, expected); }).join(' '),
          score: score,
          matched: matched
        };
      }
      afterNameLabel = Math.max(0, afterNameLabel - 1);
    });

    return best.value ? best : { value: '', score: 0, matched: 0 };
  }


  // ---------------------------------------------------------------- image work
  function makeCanvas(width, height) {
    var canvas = document.createElement('canvas');
    canvas.width = Math.max(1, Math.round(width));
    canvas.height = Math.max(1, Math.round(height));
    return canvas;
  }

  function grayOf(canvas) {
    var ctx = canvas.getContext('2d', { willReadFrequently: true });
    var data = ctx.getImageData(0, 0, canvas.width, canvas.height).data;
    var gray = new Uint8ClampedArray(canvas.width * canvas.height);
    for (var i = 0, p = 0; i < data.length; i += 4, p++) {
      gray[p] = 0.299 * data[i] + 0.587 * data[i + 1] + 0.114 * data[i + 2];
    }
    return gray;
  }

  function canvasOf(gray, width, height) {
    var canvas = makeCanvas(width, height);
    var ctx = canvas.getContext('2d');
    var image = ctx.createImageData(width, height);
    for (var i = 0, p = 0; p < gray.length; i += 4, p++) {
      image.data[i] = image.data[i + 1] = image.data[i + 2] = gray[p];
      image.data[i + 3] = 255;
    }
    ctx.putImageData(image, 0, 0);
    return canvas;
  }

  function stretch(gray) {
    var histogram = new Uint32Array(256);
    for (var i = 0; i < gray.length; i++) histogram[gray[i]]++;
    var lowCut = gray.length * 0.02, highCut = gray.length * 0.98;
    var acc = 0, lo = 0, hi = 255;
    for (var v = 0; v < 256; v++) { acc += histogram[v]; if (acc >= lowCut) { lo = v; break; } }
    acc = 0;
    for (v = 0; v < 256; v++) { acc += histogram[v]; if (acc >= highCut) { hi = v; break; } }
    if (hi - lo < 25) { lo = Math.max(0, lo - 12); hi = Math.min(255, hi + 12); }
    var scale = 255 / Math.max(1, hi - lo);
    var out = new Uint8ClampedArray(gray.length);
    for (i = 0; i < gray.length; i++) out[i] = Math.max(0, Math.min(255, (gray[i] - lo) * scale));
    return out;
  }

  function otsu(gray) {
    var histogram = new Uint32Array(256);
    for (var i = 0; i < gray.length; i++) histogram[gray[i]]++;
    var total = gray.length, sumAll = 0;
    for (var v = 0; v < 256; v++) sumAll += v * histogram[v];
    var sumBack = 0, weightBack = 0, best = 0, threshold = 128;
    for (v = 0; v < 256; v++) {
      weightBack += histogram[v];
      if (!weightBack) continue;
      var weightFore = total - weightBack;
      if (!weightFore) break;
      sumBack += v * histogram[v];
      var meanBack = sumBack / weightBack, meanFore = (sumAll - sumBack) / weightFore;
      var between = weightBack * weightFore * (meanBack - meanFore) * (meanBack - meanFore);
      if (between > best) { best = between; threshold = v; }
    }
    var out = new Uint8ClampedArray(gray.length);
    for (i = 0; i < gray.length; i++) out[i] = gray[i] > threshold ? 255 : 0;
    return out;
  }

  // Each pixel against the average of its neighbourhood: keeps print readable under the
  // uneven light of a phone photo. Returns 1 for ink, 0 for paper.
  function inkMask(gray, width, height, window, offset) {
    var integral = new Float64Array((width + 1) * (height + 1));
    for (var y = 0; y < height; y++) {
      var rowSum = 0;
      for (var x = 0; x < width; x++) {
        rowSum += gray[y * width + x];
        integral[(y + 1) * (width + 1) + (x + 1)] = integral[y * (width + 1) + (x + 1)] + rowSum;
      }
    }
    var half = Math.max(3, Math.floor(window / 2));
    var mask = new Uint8Array(width * height);
    for (y = 0; y < height; y++) {
      var y0 = Math.max(0, y - half), y1 = Math.min(height - 1, y + half);
      for (x = 0; x < width; x++) {
        var x0 = Math.max(0, x - half), x1 = Math.min(width - 1, x + half);
        var area = (x1 - x0 + 1) * (y1 - y0 + 1);
        var sum = integral[(y1 + 1) * (width + 1) + (x1 + 1)] - integral[y0 * (width + 1) + (x1 + 1)]
          - integral[(y1 + 1) * (width + 1) + x0] + integral[y0 * (width + 1) + x0];
        mask[y * width + x] = gray[y * width + x] < sum / area - offset ? 1 : 0;
      }
    }
    return mask;
  }

  function maskToCanvas(mask, width, height) {
    var canvas = makeCanvas(width, height);
    var ctx = canvas.getContext('2d');
    var image = ctx.createImageData(width, height);
    for (var i = 0, p = 0; p < mask.length; i += 4, p++) {
      var value = mask[p] ? 0 : 255;
      image.data[i] = image.data[i + 1] = image.data[i + 2] = value;
      image.data[i + 3] = 255;
    }
    ctx.putImageData(image, 0, 0);
    return canvas;
  }

  function sharpnessOf(gray, width, height) {
    var sum = 0, sumSq = 0, n = 0;
    for (var y = 1; y < height - 1; y++) {
      for (var x = 1; x < width - 1; x++) {
        var i = y * width + x;
        var v = 4 * gray[i] - gray[i - 1] - gray[i + 1] - gray[i - width] - gray[i + width];
        sum += v; sumSq += v * v; n++;
      }
    }
    if (!n) return 0;
    var mean = sum / n;
    return sumSq / n - mean * mean;
  }

  async function loadBitmap(source) {
    if (source && source.width && source.height && source.getContext) return source;
    if (global.createImageBitmap) return await createImageBitmap(source);
    return await new Promise(function (resolve, reject) {
      var image = new Image();
      image.onload = function () { resolve(image); };
      image.onerror = reject;
      image.src = URL.createObjectURL(source);
    });
  }

  async function prepare(source, longSide) {
    var bitmap = await loadBitmap(source);
    var originalLongSide = Math.max(bitmap.width, bitmap.height);
    var target = longSide || settings.longSide;
    var scale = target / originalLongSide;
    if (originalLongSide < 700) scale = Math.min(3, scale);
    if (scale > 3) scale = 3;

    var canvas = makeCanvas(bitmap.width * scale, bitmap.height * scale);
    var ctx = canvas.getContext('2d');
    ctx.imageSmoothingQuality = 'high';
    ctx.drawImage(bitmap, 0, 0, canvas.width, canvas.height);
    var width = canvas.width, height = canvas.height;

    var stretched = stretch(grayOf(canvas));
    var window = Math.max(9, Math.round(width / 50) | 1);
    var mask = inkMask(stretched, width, height, window, 12);

    var sampleWidth = Math.min(640, bitmap.width);
    var sampleHeight = Math.round(bitmap.height * sampleWidth / bitmap.width);
    var sample = makeCanvas(sampleWidth, sampleHeight);
    sample.getContext('2d').drawImage(bitmap, 0, 0, sampleWidth, sampleHeight);

    return {
      originalLongSide: originalLongSide,
      longSide: Math.max(width, height),
      sharpness: sharpnessOf(grayOf(sample), sampleWidth, sampleHeight),
      width: width,
      height: height,
      mask: mask,
      gray: canvasOf(stretched, width, height),
      ink: maskToCanvas(mask, width, height),
      otsu: canvasOf(otsu(stretched), width, height)
    };
  }

  // ---------------------------------------------------------------- digit shapes
  // Arabic-Indic digits are matched against digit shapes drawn by the browser itself,
  // which is what makes ٤ and ٥ readable when Tesseract's Arabic model is not.
  var GLYPH_SIZE = 16;
  var ARABIC_DIGIT_CHARS = '\u0660\u0661\u0662\u0663\u0664\u0665\u0666\u0667\u0668\u0669';
  var LATIN_DIGIT_CHARS = '0123456789';
  var TEMPLATE_FAMILIES = ['Noto Naskh Arabic', 'Noto Sans Arabic', 'Tahoma', 'Arial', 'DejaVu Sans', 'Segoe UI', 'serif', 'sans-serif'];
  var templateCache = null;

  function normalizeGlyph(getPixel, box, size) {
    var bitmap = new Float32Array(size * size);
    var width = box.width, height = box.height;
    if (!width || !height) return bitmap;
    var scale = Math.max(width, height) / (size * 0.84);
    var offsetX = (size - width / scale) / 2;
    var offsetY = (size - height / scale) / 2;
    for (var gy = 0; gy < size; gy++) {
      for (var gx = 0; gx < size; gx++) {
        var sx = Math.round((gx + 0.5 - offsetX) * scale);
        var sy = Math.round((gy + 0.5 - offsetY) * scale);
        if (sx < 0 || sy < 0 || sx >= width || sy >= height) continue;
        bitmap[gy * size + gx] = getPixel(sx, sy) ? 1 : 0;
      }
    }
    return bitmap;
  }

  function coverageOf(bitmap) {
    var ink = 0;
    for (var i = 0; i < bitmap.length; i++) if (bitmap[i]) ink++;
    return ink / bitmap.length;
  }

  function overlapOf(a, b) {
    var shared = 0, total = 0;
    for (var i = 0; i < a.length; i++) {
      var p = a[i] > 0.5, q = b[i] > 0.5;
      if (p && q) shared++;
      if (p || q) total++;
    }
    return total ? shared / total : 0;
  }

  function buildTemplates() {
    if (templateCache) return templateCache;
    var canvas = makeCanvas(96, 96);
    var ctx = canvas.getContext('2d', { willReadFrequently: true });
    var templates = [];
    TEMPLATE_FAMILIES.forEach(function (family) {
      for (var digit = 0; digit < 10; digit++) {
        [ARABIC_DIGIT_CHARS[digit], LATIN_DIGIT_CHARS[digit]].forEach(function (character) {
          ctx.fillStyle = '#fff';
          ctx.fillRect(0, 0, 96, 96);
          ctx.fillStyle = '#000';
          ctx.font = 'bold 68px "' + family + '", serif';
          ctx.textAlign = 'center';
          ctx.textBaseline = 'middle';
          ctx.fillText(character, 48, 50);
          var data = ctx.getImageData(0, 0, 96, 96).data;
          var x0 = 96, y0 = 96, x1 = -1, y1 = -1;
          for (var y = 0; y < 96; y++) {
            for (var x = 0; x < 96; x++) {
              if (data[(y * 96 + x) * 4] < 128) {
                if (x < x0) x0 = x;
                if (x > x1) x1 = x;
                if (y < y0) y0 = y;
                if (y > y1) y1 = y;
              }
            }
          }
          if (x1 < 0) return;
          var bitmap = normalizeGlyph(function (x, y) { return data[((y + y0) * 96 + (x + x0)) * 4] < 128; },
            { x0: x0, y0: y0, width: x1 - x0 + 1, height: y1 - y0 + 1 }, GLYPH_SIZE);
          var coverage = coverageOf(bitmap);
          // a font that is missing draws a box or nothing at all; skip those shapes
          if (coverage < 0.04 || coverage > 0.85) return;
          templates.push({ digit: digit, family: family, bitmap: bitmap });
        });
      }
    });
    templateCache = templates;
    return templates;
  }

  function classifyGlyph(bitmap, templates) {
    var best = {};
    for (var i = 0; i < templates.length; i++) {
      var score = overlapOf(bitmap, templates[i].bitmap);
      var digit = templates[i].digit;
      if (!best[digit] || score > best[digit].score) best[digit] = { digit: digit, score: score, family: templates[i].family };
    }
    return Object.keys(best).map(function (key) { return best[key]; })
      .sort(function (a, b) { return b.score - a.score; });
  }

  // ---------------------------------------------------------------- connected shapes
  function components(mask, width, height, minArea) {
    var labels = new Int32Array(width * height);
    labels.fill(-1);
    var stack = new Int32Array(width * height);
    var out = [];
    for (var start = 0; start < mask.length; start++) {
      if (!mask[start] || labels[start] >= 0) continue;
      var id = out.length;
      var box = { x0: start % width, x1: start % width, y0: (start / width) | 0, y1: (start / width) | 0, area: 0 };
      var top = 0;
      stack[top++] = start;
      labels[start] = id;
      while (top > 0) {
        var index = stack[--top];
        var x = index % width, y = (index / width) | 0;
        box.area++;
        if (x < box.x0) box.x0 = x;
        if (x > box.x1) box.x1 = x;
        if (y < box.y0) box.y0 = y;
        if (y > box.y1) box.y1 = y;
        for (var dy = -1; dy <= 1; dy++) {
          for (var dx = -1; dx <= 1; dx++) {
            var nx = x + dx, ny = y + dy;
            if (nx < 0 || ny < 0 || nx >= width || ny >= height) continue;
            var neighbour = ny * width + nx;
            if (mask[neighbour] && labels[neighbour] < 0) {
              labels[neighbour] = id;
              stack[top++] = neighbour;
            }
          }
        }
      }
      if (box.area >= minArea) out.push(box);
    }
    return out;
  }

  // Shapes that are far wider or taller than a glyph are card borders, the photo frame
  // or the guilloche; they would swallow every digit if kept.
  function glyphShapes(prepared) {
    var shapes = components(prepared.mask, prepared.width, prepared.height, 12);
    return shapes.filter(function (shape) {
      var width = shape.x1 - shape.x0 + 1, height = shape.y1 - shape.y0 + 1;
      return width < prepared.width * 0.35 && height < prepared.height * 0.3;
    });
  }

  function groupRows(shapes) {
    var sorted = shapes.slice().sort(function (a, b) { return a.y0 - b.y0; });
    var rows = [];
    var heights = shapes.map(function (s) { return s.y1 - s.y0 + 1; }).sort(function (a, b) { return a - b; });
    var tallest = heights[heights.length - 1] || 10;
    var tall = heights.filter(function (h) { return h >= tallest * 0.6; });
    var median = tall.length ? tall[Math.floor(tall.length / 2)] : heights[Math.floor(heights.length / 2)] || 10;
    var tolerance = Math.max(4, median * 0.45);
    sorted.forEach(function (shape) {
      var centre = (shape.y0 + shape.y1) / 2;
      var row = rows.length ? rows[rows.length - 1] : null;
      // the anchor is the first shape of the row and never moves, so a row cannot drift
      // into the text line above or below it
      if (row && Math.abs(centre - row.anchor) <= tolerance) {
        row.shapes.push(shape);
      } else {
        rows.push({ anchor: centre, shapes: [shape] });
      }
    });
    rows.forEach(function (row) {
      row.shapes.sort(function (a, b) { return a.x0 - b.x0; });
      row.centre = row.shapes.reduce(function (sum, shape) { return sum + (shape.y0 + shape.y1) / 2; }, 0) / row.shapes.length;
    });
    return rows;
  }

  // Turns one row of shapes into digits, with the shape geometry deciding the awkward
  // ones: a lone dot is an Arabic-Indic zero, and a thin tall shape is a date separator.
  function peakCount(shape, mask, imageWidth) {
    var width = shape.x1 - shape.x0 + 1, height = shape.y1 - shape.y0 + 1;
    var profile = [];
    for (var x = 0; x < width; x++) {
      var top = -1;
      for (var y = 0; y < height; y++) {
        if (mask[(shape.y0 + y) * imageWidth + (shape.x0 + x)]) { top = y; break; }
      }
      profile.push(top < 0 ? height : top);
    }
    var smooth = profile.map(function (value, index) {
      var left = profile[Math.max(0, index - 1)], right = profile[Math.min(width - 1, index + 1)];
      return (left + value + right) / 3;
    });
    var peaks = 0;
    for (var i = 1; i < width - 1; i++) {
      if (smooth[i] < smooth[i - 1] && smooth[i] <= smooth[i + 1] && smooth[i] < height * 0.6) peaks++;
    }
    return peaks;
  }

  // 2 and 3 are mirror shapes and the templates disagree about them; the number of teeth
  // along the top edge settles it.
  function breakTwoThreeTie(token) {
    if (!token.ranked || token.ranked.length < 2) return;
    var pair = [token.ranked[0].digit, token.ranked[1].digit].sort().join(',');
    if (pair !== '2,3') return;
    if (token.peaks >= 3) token.digit = 3;
    else if (token.peaks === 2) token.digit = 2;
  }

  // A glyph can come out as two ink shapes when the card's pattern crosses it: the pieces sit
  // one inside the other in x, the smaller one shorter than the taller. Real neighbouring
  // digits overlap in x by at most a fifth of their width, so a shape almost entirely inside
  // a taller neighbour's x-range is a piece of that glyph and is dropped.
  function dropFragments(shapes) {
    return shapes.filter(function (shape) {
      var width = shape.x1 - shape.x0 + 1, height = shape.y1 - shape.y0 + 1;
      return !shapes.some(function (other) {
        if (other === shape) return false;
        var otherHeight = other.y1 - other.y0 + 1;
        if (otherHeight < height * 1.15) return false;
        var overlap = Math.min(other.x1, shape.x1) - Math.max(other.x0, shape.x0) + 1;
        return overlap >= width * 0.9;
      });
    });
  }

  function readRow(row, prepared, templates) {
    row.shapes = dropFragments(row.shapes);
    var heights = row.shapes.map(function (s) { return s.y1 - s.y0 + 1; }).sort(function (a, b) { return a - b; });
    var median = heights[Math.floor(heights.length * 0.75)] || 10;
    var mask = prepared.mask, width = prepared.width;
    var tokens = [];
    row.shapes.forEach(function (shape) {
      var shapeWidth = shape.x1 - shape.x0 + 1, shapeHeight = shape.y1 - shape.y0 + 1;
      if (shapeHeight > median * 1.5) return;
      if (shapeWidth > median * 3) return; // frame line, not a glyph
      var bitmap = normalizeGlyph(function (x, y) {
        return mask[(shape.y0 + y) * width + (shape.x0 + x)];
      }, { x0: 0, y0: 0, width: shapeWidth, height: shapeHeight }, GLYPH_SIZE);
      var ranked = classifyGlyph(bitmap, templates);
      var token = {
        x: shape.x0,
        y: shape.y0,
        width: shapeWidth,
        height: shapeHeight,
        bitmap: bitmap,
        peaks: peakCount(shape, mask, width),
        ranked: ranked,
        digit: ranked.length ? ranked[0].digit : -1,
        score: ranked.length ? ranked[0].score : 0
      };
      var aspect = shapeWidth / shapeHeight;
      var isDash = shapeHeight < median * 0.45 && aspect > 1.4;
      var isDot = shapeHeight < median * 0.45 && aspect <= 1.4 && shapeWidth < median * 0.7;
      // a slash is thin *and* reads poorly as a digit; an Arabic-Indic 1 is thin but matches
      // its digit shape well, so it stays a digit
      var isSlash = !isDot && !isDash && aspect < 0.7 && shapeHeight > median * 0.5 && token.score < 0.5;
      token.kind = (isDash || isSlash) ? 'separator' : 'digit';
      breakTwoThreeTie(token);
      if (isDot && token.score < 0.4) {
        // a lone dot between digits is an Arabic-Indic zero
        token.digit = 0;
        token.score = Math.max(token.score, 0.55);
      }
      tokens.push(token);
    });
    return { tokens: tokens, median: median };
  }

  // A card line usually holds a label and its value ("الرقم القومي" then the digits), so a
  // row is cut into runs wherever there is a wide gap. The run holding the digits is the band.
  function splitRuns(tokens, median) {
    var runs = [];
    var current = [];
    var widths = tokens.map(function (token) { return token.width; }).sort(function (a, b) { return a - b; });
    var medianWidth = widths[Math.floor(widths.length / 2)] || 10;
    var maxGap = Math.max(medianWidth * 2.2, median * 1.1);
    tokens.forEach(function (token) {
      if (current.length) {
        var previous = current[current.length - 1];
        if (token.x - (previous.x + previous.width) > maxGap) {
          runs.push(current);
          current = [];
        }
      }
      current.push(token);
    });
    if (current.length) runs.push(current);
    return runs;
  }

  // Picks the font family that explains the whole run best, then re-reads every shape
  // against that family. ٢ and ٣ are mirror shapes and different fonts disagree about them,
  // so agreeing on one family for the line removes most of that confusion.
  function agreeOnFamily(run, templates) {
    var families = {};
    templates.forEach(function (template) { families[template.family] = true; });
    var best = null;
    Object.keys(families).forEach(function (family) {
      var total = 0, counted = 0;
      run.forEach(function (token) {
        if (!token.bitmap) return;
        var scores = templates.filter(function (template) { return template.family === family; })
          .map(function (template) { return overlapOf(token.bitmap, template.bitmap); });
        if (!scores.length) return;
        total += Math.max.apply(null, scores);
        counted++;
      });
      if (!counted) return;
      var average = total / counted;
      if (!best || average > best.average) best = { family: family, average: average };
    });
    if (!best) return;
    run.forEach(function (token) {
      if (!token.bitmap) return;
      var ranked = templates.filter(function (template) { return template.family === best.family; })
        .map(function (template) { return { digit: template.digit, score: overlapOf(token.bitmap, template.bitmap) }; })
        .sort(function (a, b) { return b.score - a.score; });
      var unique = [];
      ranked.forEach(function (entry) {
        if (!unique.some(function (seen) { return seen.digit === entry.digit; })) unique.push(entry);
      });
      if (unique.length && unique[0].score > 0.2) {
        token.ranked = unique;
        token.digit = unique[0].digit;
        token.score = unique[0].score;
        breakTwoThreeTie(token);
      }
    });
  }

  function readBands(prepared) {
    var templates = buildTemplates();
    var rows = groupRows(glyphShapes(prepared));
    var bands = [];
    rows.forEach(function (row) {
      if (row.shapes.length < 4) return;
      var reading = readRow(row, prepared, templates);
      splitRuns(reading.tokens, reading.median).forEach(function (run) {
        agreeOnFamily(run, templates);
        var digits = run.filter(function (token) { return token.kind === 'digit' && token.digit >= 0; });
        if (digits.length < 4) return;
        var heights = digits.map(function (token) { return token.height; }).sort(function (a, b) { return a - b; });
        if (heights[Math.floor(heights.length / 2)] < 8) return; // too small to trust
        var average = digits.reduce(function (sum, token) { return sum + token.score; }, 0) / digits.length;
        bands.push({
          tokens: run,
          digits: digits,
          y: row.centre,
          x0: digits[0].x,
          x1: digits[digits.length - 1].x + digits[digits.length - 1].width,
          quality: average
        });
      });
    });
    return bands;
  }

  function bandValue(band) {
    return band.digits.map(function (token) { return String(token.digit); }).join('');
  }

  // The national ID is the run of fourteen digits. A label printed on the same line is
  // left in the run as low-scoring shapes, so every fourteen-shape window is scored by the
  // strength of its digit matches and by whether the result is a structurally valid ID.
  function numberFromBands(bands, words) {
    var candidates = [];
    bands.forEach(function (band) {
      var digits = band.digits;
      if (digits.length < 14) {
        // a run that lost a shape to a bad threshold can still be repaired by the caller
        var short = digits.map(function (token) { return String(token.digit); }).join('');
        numberCandidates(short, Math.round(band.quality * 6)).forEach(function (candidate) {
          candidates.push(candidate);
        });
        return;
      }
      var bonus = bandNearLabel(band, words, /(القومي|الرقم|قومي)/) ? 5 : 0;
      var push = function (list, dropped) {
        for (var i = 0; i + 14 <= list.length; i++) {
          var window = list.slice(i, i + 14);
          var value = window.map(function (token) { return String(token.digit); }).join('');
          var structure = idScore(value);
          if (structure <= -1000) continue;
          var confidence = window.reduce(function (sum, token) { return sum + token.score; }, 0) / 14;
          candidates.push({
            value: value,
            score: structure + confidence * 12 + bonus - dropped * 1.5,
            confidence: confidence
          });
        }
      };
      push(digits, 0);
    });
    // the number is printed twice on the front (the field and the box), so both readings
    // vote per position and a single misread digit loses that vote
    var valid = candidates.filter(function (candidate) { return idScore(candidate.value) >= 20; });
    if (valid.length > 1) {
      var votes = [];
      for (var position = 0; position < 14; position++) votes.push({});
      valid.forEach(function (candidate) {
        for (var index = 0; index < 14; index++) {
          var digit = candidate.value[index];
          votes[index][digit] = (votes[index][digit] || 0) + (candidate.score || 0);
        }
      });
      var voted = votes.map(function (tally) {
        return Object.keys(tally).sort(function (a, b) { return tally[b] - tally[a]; })[0];
      }).join('');
      if (idScore(voted) >= 20) {
        var supporting = valid.filter(function (candidate) { return candidate.value === voted; }).length;
        candidates.push({ value: voted, score: idScore(voted) + supporting * 4 + 3, confidence: supporting / valid.length });
      }
    }

    var best = pickNumber(candidates);
    if (best.value) {
      // how many separate lines of the card produced this exact value
      var agreeing = {};
      bands.forEach(function (band) {
        if (band.digits.length < 14) return;
        var value = band.digits.map(function (token) { return String(token.digit); }).join('');
        if (value.indexOf(best.value) >= 0) agreeing[band.y] = true;
      });
      best.support = Object.keys(agreeing).length;
      best.confidence = candidates.filter(function (candidate) { return candidate.value === best.value; })
        .reduce(function (max, candidate) { return Math.max(max, candidate.confidence || 0); }, 0);
      // a single reading has to be very strong before it is trusted on its own
      best.confident = !!best.confident && (best.support >= 2 || best.confidence >= 0.72);
    }
    return best;
  }

  // Drops the shapes that matched a digit worst, for a run that came out a shape or two
  // longer than the fourteen of the printed number.
  function trimWeakest(digits, count) {
    var order = digits.map(function (token, index) { return { index: index, score: token.score }; })
      .sort(function (a, b) { return a.score - b.score; });
    var drop = {};
    for (var k = 0; k < count && k < order.length; k++) {
      if (order[k].score >= 0.72) break;
      drop[order[k].index] = true;
    }
    return digits.filter(function (token, index) { return !drop[index]; });
  }

  function bandNearLabel(band, words, pattern) {
    return (words || []).some(function (word) {
      if (!pattern.test(normalizeName(word.text))) return false;
      var box = word.bbox || {};
      var top = box.y0 || 0, bottom = box.y1 || 0;
      return band.y > top - 40 && band.y < bottom + 40;
    });
  }

  function isRealDate(value) {
    var parts = String(value).split('-');
    if (parts.length !== 3) return false;
    var year = parseInt(parts[0], 10), month = parseInt(parts[1], 10), day = parseInt(parts[2], 10);
    if (!(year >= 2000 && year <= 2100) || !(month >= 1 && month <= 12) || !(day >= 1 && day <= 31)) return false;
    var date = new Date(year, month - 1, day);
    return date.getFullYear() === year && date.getMonth() === month - 1 && date.getDate() === day;
  }

  function dateFromGroups(groups) {
    var sizes = groups.map(function (group) { return group.length; });
    var join = function (group) { return group.join(''); };
    if (sizes[0] === 4 && sizes[1] === 2 && sizes[2] === 2) return join(groups[0]) + '-' + join(groups[1]) + '-' + join(groups[2]);
    if (sizes[0] === 2 && sizes[1] === 2 && sizes[2] === 4) return join(groups[2]) + '-' + join(groups[1]) + '-' + join(groups[0]);
    if (sizes[0] === 2 && sizes[1] === 2 && sizes[2] === 2) return '20' + join(groups[2]) + '-' + join(groups[1]) + '-' + join(groups[0]);
    if (sizes[0] === 4 && sizes[1] === 2) return join(groups[0]) + '-' + join(groups[1]) + '-01';
    if (sizes[0] === 2 && sizes[1] === 4) return join(groups[1]) + '-' + join(groups[0]) + '-01';
    return '';
  }

  // The expiry sits on the line labelled "تاريخ الانتهاء" and reads like ٢٠٣١/٠٤/١٨.
  // The row becomes a pattern of digits and separators, and a date is matched in it, so
  // extra shapes on the same line do not matter.
  function expiryFromBands(bands, words, today) {
    var options = [];
    bands.forEach(function (band) {
      var pattern = band.tokens.map(function (token) {
        if (token.kind === 'separator') return '|';
        return token.digit >= 0 ? String(token.digit) : '.';
      }).join('');
      var near = bandNearLabel(band, words, /(الانتهاء|انتهاء)/) ? 3 : 0;
      var found = [];
      // The separators are often lost in a phone photo, so a date is also read from eight
      // digits in a row. A date whose day cannot be read is left empty rather than filled
      // with a made-up day: a wrong expiry on the form is worse than a blank one.
      var patterns = [
        /(\d{4})\|(\d{2})\|(\d{2})/g,
        /(\d{2})\|(\d{2})\|(\d{4})/g,
        /(\d{4})\|(\d{4})/g,
        /(\d{4})(\d{2})(\d{2})/g
      ];
      patterns.forEach(function (regex) {
        var match;
        while ((match = regex.exec(pattern)) !== null) {
          var value;
          if (match.length === 4) {
            value = match[1].length === 4
              ? match[1] + '-' + match[2] + '-' + match[3]
              : match[3] + '-' + match[2] + '-' + match[1];
          } else {
            value = match[1] + '-' + match[2].slice(0, 2) + '-' + match[2].slice(2);
          }
          found.push(value);
        }
      });
      found.forEach(function (value) {
        if (!isRealDate(value)) return;
        if (!(value > today)) return;
        if (value > (parseInt(today.slice(0, 4), 10) + 30) + today.slice(4)) return;
        options.push({ value: value, score: near + band.quality });
      });
    });
    options.sort(function (a, b) { return b.score - a.score; });
    return options.length ? options[0].value : '';
  }

  // ---------------------------------------------------------------- OCR (the text on the card)
  var DIGIT_WHITELIST = '0123456789\u0660\u0661\u0662\u0663\u0664\u0665\u0666\u0667\u0668\u0669';

  async function runPass(worker, image, psm, whitelist) {
    await worker.setParameters({
      tessedit_pageseg_mode: String(psm),
      tessedit_char_whitelist: whitelist || '',
      preserve_interword_spaces: '1',
      user_defined_dpi: '300'
    });
    var result = await worker.recognize(image);
    var data = (result && result.data) || {};
    return { text: data.text || '', words: wordsOf(data) };
  }

  function wordsOf(data) {
    if (data.words && data.words.length) return data.words;
    var words = [];
    (data.lines || []).forEach(function (line) {
      (line.words || []).forEach(function (word) { words.push(word); });
    });
    if (!words.length && data.blocks) {
      data.blocks.forEach(function (block) {
        (block.paragraphs || []).forEach(function (paragraph) {
          (paragraph.lines || []).forEach(function (line) {
            (line.words || []).forEach(function (word) { words.push(word); });
          });
        });
      });
    }
    return words.filter(function (word) { return word && word.text; });
  }

  async function createWorker() {
    if (!global.Tesseract || !Tesseract.createWorker) throw new Error('tesseract.js is not loaded');
    var config = settings.tesseract;
    return await Tesseract.createWorker(config.langs, 1, {
      workerPath: config.workerPath,
      corePath: config.corePath,
      langPath: config.langPath
    });
  }

  // ---------------------------------------------------------------- reading one side
  async function readSide(source, worker, options) {
    var prepared = await prepare(source, options.longSide);
    var gate = null;
    if (prepared.originalLongSide < settings.minLongSide) gate = 'too-small';
    else if (prepared.sharpness < settings.minSharpness) gate = 'blurry';

    var texts = [];
    var words = [];
    if (!gate) {
      var first = await runPass(worker, prepared.ink, 6, '');
      texts.push(first.text);
      words = first.words;
      if (!guessName(first.text, options.expectedName).value || !pickExpiry(first.text, options.today)) {
        var second = await runPass(worker, prepared.gray, 11, '');
        texts.push(second.text);
        words = words.concat(second.words);
      }
    }

    var text = texts.join('\n');
    var bands = gate ? [] : readBands(prepared);

    // A card photographed at arm's length has the digits only a few pixels tall. When the
    // best line is small, its shapes are read again from a larger copy of the photo.
    var tallest = bands.reduce(function (max, band) {
      return band.digits.length >= 10 ? Math.max(max, band.digits[0].height) : max;
    }, 0);
    if (!gate && tallest && tallest < 26) {
      var bigger = await prepare(source, Math.min(3200, Math.round(prepared.longSide * 1.6)));
      var retry = readBands(bigger);
      var before = numberFromBands(bands, words);
      var after = numberFromBands(retry, words);
      if (after.value && (!before.value || (after.confident && !before.confident))) bands = retry;
    }

    var pool = numberCandidates(text, 0);
    var fromText = pickNumber(pool);
    var fromBands = numberFromBands(bands, words);
    var number = fromText.confident ? fromText : pickNumber(pool.concat(fromBands.value
      ? [{ value: fromBands.value, score: (fromBands.score || 0) + 6, confidence: fromBands.confidence }]
      : []));

    // a card printed in Latin digits puts a readable date in the text; one printed in
    // Arabic-Indic digits needs the date read from the shapes
    var expiry = pickExpiry(text, options.today) || expiryFromBands(bands, words, options.today);

    return {
      number: number,
      expiry: expiry,
      name: guessName(text, options.expectedName),
      text: text,
      gate: gate,
      longSide: prepared.longSide,
      sharpness: prepared.sharpness
    };
  }

  // A single photo holding the front above the back is split on the emptiest band of rows
  // between them, so both sides are still read.
  async function splitSides(source) {
    var bitmap = await loadBitmap(source);
    if (bitmap.height / bitmap.width < 1.15) return [source];

    var canvas = makeCanvas(bitmap.width, bitmap.height);
    canvas.getContext('2d').drawImage(bitmap, 0, 0);
    var gray = grayOf(canvas);
    var rows = [];
    for (var y = 0; y < canvas.height; y++) {
      var ink = 0;
      for (var x = 0; x < canvas.width; x += 4) if (gray[y * canvas.width + x] < 120) ink++;
      rows.push(ink);
    }
    var from = Math.floor(rows.length * 0.3), to = Math.floor(rows.length * 0.7);
    var bestRow = -1, bestScore = Infinity;
    for (var r = from; r < to; r++) {
      var band = 0;
      for (var k = -6; k <= 6; k++) band += rows[Math.min(rows.length - 1, Math.max(0, r + k))];
      if (band < bestScore) { bestScore = band; bestRow = r; }
    }
    if (bestRow < 0) return [source];

    var cut = function (top, height) {
      var part = makeCanvas(canvas.width, height);
      part.getContext('2d').drawImage(canvas, 0, top, canvas.width, height, 0, 0, canvas.width, height);
      return part;
    };
    return [cut(0, bestRow), cut(bestRow, canvas.height - bestRow)];
  }

  async function readDocument(source, options) {
    options = options || {};
    var run = {
      expectedName: options.expectedName || options.profileName || '',
      today: options.today || new Date().toISOString().slice(0, 10),
      longSide: options.longSide || settings.longSide
    };
    var sides = await splitSides(source);
    var worker = options.worker || await createWorker();
    var ownWorker = !options.worker;
    var readings = [];

    try {
      for (var i = 0; i < sides.length; i++) readings.push(await readSide(sides[i], worker, run));
    } finally {
      if (ownWorker) { try { await worker.terminate(); } catch (error) { } }
    }

    var number = { value: '', confident: false, score: -Infinity };
    var expiry = '';
    var name = { value: '', score: -Infinity, matched: 0 };
    var gate = null;
    readings.forEach(function (reading) {
      if (!gate) gate = reading.gate;
      if (reading.number.value && (!number.value
        || (reading.number.confident && !number.confident)
        || (reading.number.confident === number.confident && (reading.number.score || 0) > (number.score || 0)))) {
        number = reading.number;
      }
      if (reading.expiry && (!expiry || reading.expiry > expiry)) expiry = reading.expiry;
      if (reading.name.value && reading.name.score > (name.score || -Infinity)) name = reading.name;
    });

    var profileName = options.profileName || '';
    var profileScript = scriptOf(profileName);
    var readScript = scriptOf(name.value);

    return {
      number: { value: number.value, confident: !!number.confident },
      expiry: expiry,
      name: { value: name.value, matched: name.matched || 0 },
      sides: sides.length,
      gate: gate,
      scriptMismatch: !!(profileName && readScript !== 'none' && profileScript !== 'none' && profileScript !== readScript),
      texts: readings.map(function (reading) { return reading.text; })
    };
  }

  // ---------------------------------------------------------------- page wiring
  // The view marks each capture area with data-capture="front" / "back" and gives its
  // parts data-role attributes; everything else is driven from here.
  function attachForm(options) {
    options = options || {};
    var fields = {
      number: document.getElementById(options.numberId || 'scanNumber'),
      expiry: document.getElementById(options.expiryId || 'scanExpiry'),
      name: document.getElementById(options.nameId || 'scanName')
    };
    var submit = document.getElementById(options.submitId || 'submitVerify');
    var edit = document.getElementById(options.editId || 'editScan');
    var statusBox = document.getElementById(options.statusId || 'cameraStatus');
    var noteBox = document.getElementById(options.noteId || 'scanNameNote');
    var profileName = options.profileName || '';
    var workerPromise = null;
    var scanToken = 0;
    var watchdog = null;

    function setStatus(message, type) {
      if (!statusBox) return;
      statusBox.className = 'alert small py-2 px-3 mt-3 mb-0 alert-' + (type || 'info');
      statusBox.textContent = message;
    }

    function setSideStatus(box, message, type) {
      if (!box.status) return;
      box.status.className = 'small mt-2 mb-0 text-' + (type === 'error' ? 'danger' : type === 'success' ? 'success' : 'muted');
      box.status.textContent = message || '';
    }

    function getWorker() {
      if (!workerPromise) workerPromise = createWorker();
      return workerPromise;
    }

    function markField(input, level, text) {
      if (!input) return;
      input.classList.remove('is-invalid', 'border-warning');
      var note = input.parentElement.querySelector('.scan-note');
      if (!level) { if (note) note.remove(); return; }
      if (level === 'error') input.classList.add('is-invalid'); else input.classList.add('border-warning');
      if (!note) {
        note = document.createElement('div');
        note.className = 'scan-note small mt-1';
        input.insertAdjacentElement('afterend', note);
      }
      note.className = 'scan-note small mt-1 ' + (level === 'error' ? 'text-danger' : 'text-warning');
      note.textContent = text;
    }

    function updateSubmit() {
      if (!submit) return;
      var front = document.querySelector('[data-capture="front"] [data-role="input"]');
      var hasFile = !!(front && front.files && front.files.length);
      submit.disabled = !(hasFile && fields.number.value.trim() && fields.expiry.value && fields.name.value.trim());
    }

    function enableManualEdit(message) {
      [fields.number, fields.expiry, fields.name].forEach(function (input) {
        if (input) input.readOnly = false;
      });
      if (edit) {
        edit.textContent = 'التعديل اليدوي مفعّل';
        edit.classList.remove('btn-warning');
        edit.classList.add('btn-outline-secondary');
      }
      if (message) setStatus(message, 'warning');
    }

    function startWatchdog() {
      clearTimeout(watchdog);
      watchdog = setTimeout(function () {
        enableManualEdit('القراءة الآلية بتاخد وقت. تقدر تدخل البيانات يدوياً دلوقتي، أو تستنى القراءة تخلص.');
      }, 25000);
    }

    function showNameNote(result) {
      if (!noteBox) return;
      if (result.scriptMismatch) {
        noteBox.className = 'alert alert-info small py-2 px-3 mt-2 mb-0';
        noteBox.textContent = 'اسم ملفك الشخصي مكتوب بحروف إنجليزية والبطاقة بالعربية، فمش هنقارن الاسمين آلياً. هنرفع الطلب لمراجعة الإدارة مع صورة البطاقة.';
        noteBox.classList.remove('d-none');
      } else if (result.name.matched >= 2) {
        noteBox.className = 'alert alert-success small py-2 px-3 mt-2 mb-0';
        noteBox.textContent = 'الاسم المقروء يطابق اسم ملفك الشخصي.';
        noteBox.classList.remove('d-none');
      } else {
        noteBox.classList.add('d-none');
      }
    }

    async function scan(box, file) {
      var token = ++scanToken;
      // a new capture of one side replaces what that side filled before
      if (box.side === 'front') {
        fields.number.value = '';
        fields.name.value = '';
      }
      setSideStatus(box, 'جاري قراءة ' + box.label + '...', 'muted');
      setStatus('جاري قراءة بيانات البطاقة...', 'info');
      startWatchdog();
      try {
        var worker = await getWorker();
        if (token !== scanToken) return;
        var result = await readDocument(file, {
          worker: worker,
          profileName: profileName,
          expectedName: profileName,
          today: new Date().toISOString().slice(0, 10)
        });
        clearTimeout(watchdog);

        if (result.gate === 'too-small') {
          setSideStatus(box, 'الصورة صغيرة جداً لقراءة البطاقة. قرّب الكاميرا وأعد التصوير.', 'error');
          enableManualEdit('الصورة صغيرة جداً. صوّر البطاقة من مسافة أقرب.');
          return;
        }
        if (result.gate === 'blurry') {
          setSideStatus(box, 'الصورة غير واضحة (مهزوزة أو خارج التركيز). ثبّت الكاميرا وأعد التصوير.', 'error');
          enableManualEdit('الصورة غير واضحة. ثبّت الكاميرا وصوّر تاني.');
          return;
        }

        // The number and the name are printed on the front of the card and the expiry on the
        // back, so a capture only fills the fields for its own side, only when they are still
        // empty, and never overwrites what a previous side or the person already put there.
        if (box.side === 'front') {
          if (result.number.value && !fields.number.value.trim()) fields.number.value = result.number.value;
          if (result.name.value && !fields.name.value.trim()) fields.name.value = result.name.value;
        }
        if (result.expiry && !fields.expiry.value) fields.expiry.value = result.expiry;

        var problems = [];
        if (!fields.number.value.trim()) {
          markField(fields.number, 'error', 'لم نتمكن من قراءة الرقم القومي. صوّر الوجه الأمامي بوضوح أو اكتبه من البطاقة.');
          problems.push('الرقم القومي');
        } else if (!result.number.confident) {
          markField(fields.number, 'warn', 'القراءة غير مؤكدة. راجع الرقم مع البطاقة.');
        }
        if (!fields.expiry.value) {
          markField(fields.expiry, 'error', 'تاريخ الانتهاء مطبوع على ظهر البطاقة. صوّر ظهر البطاقة.');
          problems.push('تاريخ الانتهاء');
        }
        if (!fields.name.value.trim()) {
          markField(fields.name, 'error', 'لم نتمكن من قراءة الاسم. صوّر الوجه الأمامي بوضوح.');
          problems.push('الاسم');
        }

        showNameNote(result);
        updateSubmit();
        if (problems.length) {
          setSideStatus(box, 'قرأنا جزءاً من البيانات. محتاجين: ' + problems.join('، ') + '.', 'warn');
          enableManualEdit('الحقول المطلوب مراجعتها: ' + problems.join('، ') + '.');
        } else {
          setSideStatus(box, 'تمت القراءة.', 'success');
          setStatus('تمت قراءة البيانات من الصورة. راجع الحقول ثم أرسل رمز التحقق.', 'success');
          // the other side's note may be out of date now that this one filled the gap
          boxes.forEach(function (other) {
            if (other !== box && other.status && other.status.textContent.indexOf('محتاجين') >= 0) {
              setSideStatus(other, 'تمت القراءة.', 'success');
            }
          });
        }
      } catch (error) {
        clearTimeout(watchdog);
        setSideStatus(box, 'تعذرت قراءة الصورة آلياً.', 'error');
        enableManualEdit('تعذرت قراءة الصورة آلياً. أدخل الحقول يدوياً أو أعد التصوير.');
      }
    }

    function setupSide(side) {
      var root = document.querySelector('[data-capture="' + side + '"]');
      if (!root) return null;
      var box = {
        side: side,
        label: side === 'front' ? 'الوجه الأمامي' : 'الوجه الخلفي',
        root: root,
        video: root.querySelector('[data-role="video"]'),
        canvas: root.querySelector('[data-role="canvas"]'),
        preview: root.querySelector('[data-role="preview"]'),
        input: root.querySelector('[data-role="input"]'),
        start: root.querySelector('[data-role="start"]'),
        capture: root.querySelector('[data-role="capture"]'),
        retake: root.querySelector('[data-role="retake"]'),
        status: root.querySelector('[data-role="status"]'),
        stream: null,
        previewUrl: null
      };

      function stopCamera() {
        if (box.stream) {
          box.stream.getTracks().forEach(function (track) { track.stop(); });
          box.stream = null;
        }
        if (box.video) {
          box.video.srcObject = null;
          box.video.classList.add('d-none');
        }
        if (box.capture) box.capture.disabled = true;
        if (box.start) box.start.disabled = false;
      }

      if (box.start) {
        box.start.addEventListener('click', async function () {
          if (!navigator.mediaDevices || !navigator.mediaDevices.getUserMedia) {
            setSideStatus(box, 'الكاميرا غير متاحة في هذا المتصفح. اختر صورة من الجهاز.', 'error');
            return;
          }
          try {
            stopCamera();
            box.stream = await navigator.mediaDevices.getUserMedia({ video: { facingMode: { ideal: 'environment' } }, audio: false });
            box.video.srcObject = box.stream;
            box.video.classList.remove('d-none');
            await box.video.play();
            box.capture.disabled = false;
            box.start.disabled = true;
            setSideStatus(box, 'صوّر ' + box.label + ' كامل جوه الإطار ثم اضغط «التقاط».', 'muted');
          } catch (error) {
            setSideStatus(box, 'تعذر فتح الكاميرا. اختر صورة من الجهاز.', 'error');
          }
        });
      }

      if (box.capture) {
        box.capture.addEventListener('click', async function () {
          if (!box.video.videoWidth) return;
          box.canvas.width = box.video.videoWidth;
          box.canvas.height = box.video.videoHeight;
          box.canvas.getContext('2d').drawImage(box.video, 0, 0);
          var blob = await new Promise(function (resolve) { box.canvas.toBlob(resolve, 'image/jpeg', 0.92); });
          if (!blob) return;
          var file = new File([blob], side + '.jpg', { type: 'image/jpeg' });
          var transfer = new DataTransfer();
          transfer.items.add(file);
          box.input.files = transfer.files;
          if (box.previewUrl) URL.revokeObjectURL(box.previewUrl);
          box.previewUrl = URL.createObjectURL(blob);
          box.preview.src = box.previewUrl;
          box.preview.classList.remove('d-none');
          stopCamera();
          if (box.retake) box.retake.classList.remove('d-none');
          updateSubmit();
          await scan(box, blob);
        });
      }

      if (box.retake) {
        box.retake.addEventListener('click', function () {
          stopCamera();
          box.input.value = '';
          if (box.previewUrl) URL.revokeObjectURL(box.previewUrl);
          box.previewUrl = null;
          box.preview.src = '';
          box.preview.classList.add('d-none');
          box.retake.classList.add('d-none');
          setSideStatus(box, '', 'muted');
          updateSubmit();
        });
      }

      if (box.input) {
        box.input.addEventListener('change', async function () {
          if (!box.input.files || !box.input.files.length) { updateSubmit(); return; }
          var file = box.input.files[0];
          if (box.previewUrl) URL.revokeObjectURL(box.previewUrl);
          box.previewUrl = URL.createObjectURL(file);
          box.preview.src = box.previewUrl;
          box.preview.classList.remove('d-none');
          if (box.retake) box.retake.classList.remove('d-none');
          updateSubmit();
          await scan(box, file);
        });
      }

      return box;
    }

    var boxes = [setupSide('front'), setupSide('back')].filter(Boolean);

    if (edit) {
      edit.addEventListener('click', function () {
        [fields.number, fields.expiry, fields.name].forEach(function (input) { if (input) input.readOnly = false; });
        edit.textContent = 'التعديل اليدوي مفعّل';
        edit.classList.remove('btn-warning');
        edit.classList.add('btn-outline-secondary');
      });
    }

    [fields.number, fields.expiry, fields.name].forEach(function (input) {
      if (!input) return;
      input.addEventListener('input', function () {
        markField(input, null);
        updateSubmit();
      });
      input.addEventListener('change', updateSubmit);
    });

    if (global.addEventListener) {
      global.addEventListener('pagehide', function () {
        if (workerPromise) workerPromise.then(function (worker) { try { worker.terminate(); } catch (error) { } });
      });
    }

    updateSubmit();
    return { boxes: boxes, updateSubmit: updateSubmit };
  }

  global.IdScan = {
    configure: configure,
    readDocument: readDocument,
    readBands: readBands,
    prepare: prepare,
    createWorker: createWorker,
    attachForm: attachForm,
    // exposed so the harness and the unit-level checks can drive the same helpers
    _internals: {
      normalizeDigits: normalizeDigits,
      numberCandidates: numberCandidates,
      pickNumber: pickNumber,
      dateCandidates: dateCandidates,
      pickExpiry: pickExpiry,
      guessName: guessName,
      scriptOf: scriptOf,
      idScore: idScore,
      buildTemplates: buildTemplates
    }
  };
})(typeof window !== 'undefined' ? window : this);
