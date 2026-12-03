// Uses the installed Chrome and built-in Node APIs; run against a local development server.
import { spawn } from 'node:child_process';
import { mkdir, writeFile } from 'node:fs/promises';
import path from 'node:path';

const base = process.env.RANKING_CHECK_URL || 'http://127.0.0.1:5157';
const page = '/rankings/government/governor-races-2026-by-state';
const date = '2026-10-10';
const output = path.resolve('artifacts/ranking-history-checks');
await mkdir(output, { recursive: true });
let checks = 0;
function check(ok, message) {
  if (!ok) throw new Error(message);
  checks++;
}

for (const suffix of ['', `?date=${date}`, '']) {
  const response = await fetch(base + page + suffix);
  const html = await response.text();
  check(response.ok, 'Ranking responds: ' + suffix);
  check(html.includes('id="ranking-date"'), 'Date selector renders');
  check(html.includes(suffix ? 'Viewing the saved version' : 'Governor Elections by State 2026'), 'Correct version after cache round trip');
  if (suffix) {
    check(html.includes(`.csv?date=${date}`), 'CSV preserves selection');
    check(html.includes(`name="date" value="${date}"`), 'PDF preserves selection');
    check(response.headers.get('x-robots-tag')?.includes('noindex'), 'Archive is not indexed as fresh data');
  }
}
for (const kind of ['download', 'table', 'map']) {
  const route = kind === 'download'
    ? '/download/rankings/government/governor-races-2026-by-state.csv'
    : `/embed/rankings/government/governor-races-2026-by-state/${kind}`;
  const latest = await fetch(base + route);
  const archived = await fetch(base + route + `?date=${date}`);
  const latestText = await latest.text();
  const archivedText = await archived.text();
  check(latest.ok && archived.ok, kind + ' both versions respond');
  check(latestText !== archivedText, kind + ' is version-specific');
  if (kind === 'download') {
    check(latestText.includes('Reported Winner') && !archivedText.includes('Reported Winner'), 'CSV historical columns');
    check(archived.headers.get('content-disposition')?.includes(date), 'Dated CSV filename');
  } else check(archivedText.includes(`?date=${date}`), 'Embed attribution retains date');
  check((await fetch(base + route + '?date=1900-01-01')).status === 404, kind + ' rejects missing snapshot');
}
check((await fetch(base + page + '?date=1900-01-01')).status === 404, 'Missing page snapshot returns 404');

// Verify the existing PDF flow uses the selected snapshot, including antiforgery protection.
const pdfPage = await fetch(base + page + `?date=${date}`);
const pdfHtml = await pdfPage.text();
const token = /name="__RequestVerificationToken"[^>]*value="([^"]+)"/.exec(pdfHtml)?.[1];
check(!!token, 'PDF antiforgery token renders');
const cookie = pdfPage.headers.getSetCookie().map(c => c.split(';')[0]).join('; ');
const pdf = await fetch(base + '/print/download', {
  method: 'POST', headers: { Cookie: cookie },
  body: new URLSearchParams({ slug: 'governor-races-2026-by-state', source: 'rankings', category: 'government', date, __RequestVerificationToken: token })
});
check(pdf.ok && pdf.headers.get('content-type')?.includes('application/pdf'), 'Historical PDF generates');
check(pdf.headers.get('content-disposition')?.includes(date), 'Dated PDF filename');
check(Buffer.from(await pdf.arrayBuffer()).subarray(0, 4).toString() === '%PDF', 'Valid PDF signature');

const browser = spawn(process.env.RANKING_CHECK_BROWSER || 'C:/Program Files/Google/Chrome/Application/chrome.exe', [
  '--headless=new', '--disable-gpu', '--no-first-run', '--no-default-browser-check', '--disable-background-networking',
  '--no-sandbox', '--remote-debugging-pipe', `--user-data-dir=${path.join(output, 'browser-profile-' + process.pid)}`, 'about:blank'
], { windowsHide: true, stdio: ['ignore', 'ignore', 'ignore', 'pipe', 'pipe'] });
let id = 0, buffer = '';
const pending = new Map();
browser.stdio[4].on('data', chunk => {
  buffer += chunk.toString();
  let end;
  while ((end = buffer.indexOf('\0')) >= 0) {
    const raw = buffer.slice(0, end); buffer = buffer.slice(end + 1);
    if (!raw) continue;
    const message = JSON.parse(raw);
    const callback = pending.get(message.id);
    if (callback) { pending.delete(message.id); message.error ? callback.reject(message.error) : callback.resolve(message.result); }
  }
});
function send(method, params = {}, sessionId) {
  return new Promise((resolve, reject) => {
    const request = ++id;
    const timeout = setTimeout(() => { pending.delete(request); reject(new Error('Timed out: ' + method)); }, 20000);
    pending.set(request, { resolve: x => { clearTimeout(timeout); resolve(x); }, reject: x => { clearTimeout(timeout); reject(x); } });
    browser.stdio[3].write(JSON.stringify({ id: request, method, params, sessionId }) + '\0');
  });
}
try {
  const { targetId } = await send('Target.createTarget', { url: 'about:blank' });
  const { sessionId } = await send('Target.attachToTarget', { targetId, flatten: true });
  const client = (method, params) => send(method, params, sessionId);
  const evaluate = async expression => {
    const r = await client('Runtime.evaluate', { expression, returnByValue: true, awaitPromise: true });
    if (r.exceptionDetails) throw new Error(JSON.stringify(r.exceptionDetails));
    return r.result.value;
  };
  // Poll a concrete page state with a bounded deadline; external images do not delay the check.
  async function ready(archived) {
    const deadline = Date.now() + 20000;
    while (Date.now() < deadline) {
      if (await evaluate(`document.readyState !== 'loading' && document.getElementById('ranking-date')?.value === '${archived ? date : ''}' && document.body.innerText.includes('${archived ? 'Viewing the saved version' : 'Governor Elections by State 2026'}')`)) return;
      await new Promise(resolve => setTimeout(resolve, 100));
    }
    throw new Error('Date navigation did not complete');
  }
  for (const width of [1280, 375]) {
    await client('Emulation.setDeviceMetricsOverride', { width, height: 1000, deviceScaleFactor: 1, mobile: width < 500 });
    await client('Page.navigate', { url: base + page });
    await ready(false);
    check(await evaluate("document.querySelectorAll('#ranking-date').length === 1"), 'Single selector');
    await evaluate(`document.getElementById('ranking-date').value='${date}'; document.getElementById('ranking-date').dispatchEvent(new Event('change', {bubbles:true}));`);
    await ready(true);
    check(await evaluate("location.search.includes('date=') && document.body.innerText.includes('Viewing the saved version')"), 'Selection navigates to saved data');
    check(await evaluate("(() => { const r=document.querySelector('.ranking-history').getBoundingClientRect(); return r.left >= 0 && r.right <= innerWidth; })()"), 'Selector fits viewport ' + width);
    await evaluate("document.querySelector('.ranking-history').scrollIntoView({block:'center',behavior:'instant'})");
    await evaluate("new Promise(resolve => requestAnimationFrame(() => requestAnimationFrame(resolve)))");
    const screenshot = await client('Page.captureScreenshot', { format: 'png' });
    await writeFile(path.join(output, `history-${width}.png`), Buffer.from(screenshot.data, 'base64'));
    await evaluate("document.querySelector('.ranking-history a').click()");
    await ready(false);
    check(await evaluate("!location.search && document.body.innerText.includes('Governor Elections by State 2026')"), 'Return to latest');
  }
} finally {
  await send('Browser.close').catch(() => {});
  for (const stream of browser.stdio) stream?.destroy();
  browser.kill();
}
console.log(`PASS: ${checks} HTTP, export and browser history checks.`);
