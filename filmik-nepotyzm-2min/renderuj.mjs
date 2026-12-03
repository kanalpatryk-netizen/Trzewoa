// Renderuje scena.html klatka po klatce do build/obraz.mp4 (30 kl./s, 1920×1080).
//   node renderuj.mjs                -> cały film
//   node renderuj.mjs podglad 3 9.5  -> pojedyncze klatki PNG w build/podglad/
// Czasy zdań i słów bierze z lektor/os_czasu.json (robi go glos.py).
import { createRequire } from 'node:module';
const { chromium } = createRequire(import.meta.url)('playwright');
import { spawn } from 'node:child_process';
import fs from 'node:fs';
import path from 'node:path';
import { fileURLToPath } from 'node:url';

const TU = path.dirname(fileURLToPath(import.meta.url));
const BUILD = path.join(TU, 'build');
const FPS = 30;
const osCzasu = JSON.parse(fs.readFileSync(path.join(TU, 'lektor', 'os_czasu.json'), 'utf8'));
fs.mkdirSync(BUILD, { recursive: true });

const browser = await chromium.launch();
const page = await browser.newPage({ viewport: { width: 1920, height: 1080 }, deviceScaleFactor: 1 });
const bledy = [];
page.on('pageerror', e => bledy.push(e.message));
await page.addInitScript(`window.OS_CZASU = ${JSON.stringify(osCzasu)};`);
await page.goto('file://' + path.join(TU, 'scena.html'));
await page.evaluate(() => document.fonts.ready);
await page.waitForTimeout(300);
if (bledy.length) { console.error('Błędy strony:', bledy); process.exit(1); }

const [tryb, ...reszta] = process.argv.slice(2);
if (tryb === 'podglad') {
  const dir = path.join(BUILD, 'podglad');
  fs.mkdirSync(dir, { recursive: true });
  for (const s of reszta) {
    const t = parseFloat(s);
    await page.evaluate(t => window.seek(t), t);
    await page.screenshot({ path: path.join(dir, `t${t.toFixed(2).padStart(6, '0')}.png`) });
  }
  if (bledy.length) console.error('Błędy strony:', bledy);
  console.log('podgląd zapisany w', dir);
} else {
  fs.writeFileSync(path.join(BUILD, 'efekty.json'), JSON.stringify(await page.evaluate(() => window.EFEKTY), null, 1));
  const klatki = Math.round(osCzasu.dlugosc * FPS);
  const ff = spawn('ffmpeg', ['-y', '-v', 'error', '-f', 'image2pipe', '-framerate', String(FPS), '-c:v', 'mjpeg', '-i', '-',
    '-c:v', 'libx264', '-preset', 'medium', '-crf', '18', '-pix_fmt', 'yuv420p', '-r', String(FPS), path.join(BUILD, 'obraz.mp4')],
    { stdio: ['pipe', 'inherit', 'inherit'] });
  const start = Date.now();
  for (let f = 0; f < klatki; f++) {
    await page.evaluate(t => window.seek(t), f / FPS);
    const buf = await page.screenshot({ type: 'jpeg', quality: 95 });
    if (!ff.stdin.write(buf)) await new Promise(r => ff.stdin.once('drain', r));
    if (f % 300 === 0) console.log(`klatka ${f}/${klatki} (${((Date.now() - start) / 1000).toFixed(0)} s)`);
  }
  ff.stdin.end();
  await new Promise(r => ff.on('close', r));
  if (bledy.length) { console.error('Błędy strony:', bledy); process.exit(1); }
  console.log('obraz gotowy');
}
await browser.close();
