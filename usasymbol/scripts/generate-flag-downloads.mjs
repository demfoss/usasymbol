// Builds the download files shown on state flag pages (Views/Symbol/Flag.cshtml):
//   wwwroot/images/flags/downloads/{slug}-state-flag.svg
//   wwwroot/images/flags/downloads/{slug}-state-flag-{600|1200|2400|3600}.png
//   wwwroot/images/flags/downloads/{slug}-state-flag-coloring-page.png
// Source: wwwroot/images/flags/svg-flags/{abbr}.svg. Needs sharp (node_modules) and ImageMagick (`magick`).
// Usage (from usasymbol/): node scripts/generate-flag-downloads.mjs [abbr ...]
// After running, upload with --sync-bunny-images (wwwroot/images is not in git).
import { execFileSync } from 'node:child_process';
import { copyFileSync, existsSync, mkdirSync } from 'node:fs';
import path from 'node:path';
import sharp from 'sharp';

export const FLAG_PNG_WIDTHS = [600, 1200, 2400, 3600];

const STATES = {
    al: 'alabama', ak: 'alaska', az: 'arizona', ar: 'arkansas', ca: 'california', co: 'colorado',
    ct: 'connecticut', de: 'delaware', dc: 'district-of-columbia', fl: 'florida', ga: 'georgia',
    hi: 'hawaii', id: 'idaho', il: 'illinois', in: 'indiana', ia: 'iowa', ks: 'kansas', ky: 'kentucky',
    la: 'louisiana', me: 'maine', md: 'maryland', ma: 'massachusetts', mi: 'michigan', mn: 'minnesota',
    ms: 'mississippi', mo: 'missouri', mt: 'montana', ne: 'nebraska', nv: 'nevada', nh: 'new-hampshire',
    nj: 'new-jersey', nm: 'new-mexico', ny: 'new-york', nc: 'north-carolina', nd: 'north-dakota',
    oh: 'ohio', ok: 'oklahoma', or: 'oregon', pa: 'pennsylvania', ri: 'rhode-island', sc: 'south-carolina',
    sd: 'south-dakota', tn: 'tennessee', tx: 'texas', ut: 'utah', vt: 'vermont', va: 'virginia',
    wa: 'washington', wv: 'west-virginia', wi: 'wisconsin', wy: 'wyoming',
};

const root = path.resolve('wwwroot/images/flags');
const srcDir = path.join(root, 'svg-flags');
const outDir = path.join(root, 'downloads');
mkdirSync(outDir, { recursive: true });

const only = process.argv.slice(2).map((a) => a.toLowerCase());
const entries = Object.entries(STATES).filter(([abbr]) => !only.length || only.includes(abbr));

for (const [abbr, slug] of entries) {
    const src = path.join(srcDir, `${abbr}.svg`);
    if (!existsSync(src)) {
        console.warn(`skip ${abbr}: no ${src}`);
        continue;
    }
    const base = path.join(outDir, `${slug}-state-flag`);
    copyFileSync(src, `${base}.svg`);

    // Rasterize just above the largest output width (a fixed high density overflows sharp's pixel limit on big viewBoxes).
    const { width: nativeWidth = 1000 } = await sharp(src).metadata();
    const density = Math.min(2400, Math.max(72, Math.ceil((72 * Math.max(...FLAG_PNG_WIDTHS) * 1.05) / nativeWidth)));
    for (const width of FLAG_PNG_WIDTHS) {
        await sharp(src, { density, limitInputPixels: false })
            .resize({ width })
            .flatten({ background: '#ffffff' })
            .png({ compressionLevel: 9 })
            .toFile(`${base}-${width}.png`);
    }

    // Coloring page: edge-detected line art of the 2400px render, framed, on a white printable margin.
    execFileSync('magick', [
        `${base}-2400.png`,
        '-colorspace', 'gray', '-blur', '0x1', '-canny', '0x1+10%+30%', '-negate',
        '-morphology', 'Erode', 'Disk:1.5',
        '-bordercolor', 'black', '-border', '5',
        '-bordercolor', 'white', '-border', '120',
        '-threshold', '50%', '-type', 'Bilevel',
        `${base}-coloring-page.png`,
    ]);
    console.log(`ok ${slug}`);
}
