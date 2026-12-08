// Turns a reference image (e.g. from Gemini) into a game sprite: exact size, Otsukai palette only, clean edge,
// two-colour outline lit from the top left. The subject sits bottom-centre (root at the feet / door).
// Run: node Design/art/pixelize.js <input.png> <W>x<H> [--no-outline] [--keep-bg] [--tol N] [--pre N] [--clean N] [--colors N]
//   W x H in pixels at 32 px per tile, e.g. 32x64 character, 160x160 house, 128x160 shotengai shop, 64x96 tree.
//   Writes Design/art/out/<name>_<W>x<H>.png (the sprite) and <name>_preview.png (input | result x4), then
//   reports how many colours are used and whether any is outside the palette. Only plain PNG input (convert others).
// Game files go to Assets/Art only after Oput approves the preview.
const fs = require("fs");
const path = require("path");
const P = require(path.join(__dirname, "../../.claude/skills/codixel/core/pixel.js"));
const { RAMPS, ALL } = require("./palette.js");

const args = process.argv.slice(2);
const flag = (f) => args.includes(f);
const opt = (f, d) => { const i = args.indexOf(f); return i >= 0 ? Number(args[i + 1]) : d; };
const [input, size] = args.filter((a, i) => !a.startsWith("--") && !(i > 0 && ["--tol", "--pre", "--clean", "--colors"].includes(args[i - 1])));
const m = /^(\d+)x(\d+)$/.exec(size || "");
if (!input || !m) {
  console.error("usage: node Design/art/pixelize.js <input.png> <W>x<H> [--no-outline] [--keep-bg] [--tol N]");
  process.exit(1);
}
const W = +m[1], H = +m[2], outline = !flag("--no-outline");
const INK = RAMPS[0][1];   // outline: darkest ink on the shaded side, next one on the lit side

let src = P.load(input);
if (!flag("--keep-bg")) src = P.removeBg(src, { tol: opt("--tol", 48), erode: 1 });
src = P.trim(src);
if (src.w < 2 || src.h < 2) { console.error("NOT ASSESSED: nothing left after removing the background (try --keep-bg or a lower --tol)"); process.exit(2); }

// Average down to --pre times the final size first (removes JPEG noise and fine texture), map that to the palette,
// then shrink by majority vote, so small details (eyes, windows) keep their colour instead of turning grey.
const room = outline ? 2 : 0, k = Math.min((W - room) / src.w, (H - room) / src.h);
const w = Math.max(1, Math.round(src.w * k)), h = Math.max(1, Math.round(src.h * k));
const pre = Math.max(1, opt("--pre", 2));
const mid = pre > 1 && src.w > w * pre ? P.resize(src, w * pre, h * pre, { alpha: 0.5 }) : src;
// --colors N: first reduce the picture to its own N main colours (merges fine texture like roof tiles), then map
// those to the palette. 0 = map straight to the palette.
const nCol = opt("--colors", 16);
const reduced = nCol > 0 ? P.quantize(mid, nCol).buf : mid;
const full = P.quantize(reduced, ALL.length, { palette: ALL }).buf;
let small = P.resize(full, w, h, { mode: true });
const clean = opt("--clean", 45);   // merge lone pixels into neighbours closer than this (RGB distance); 0 = off
for (let i = 0; clean > 0 && i < 2; i++) small = P.cleanup(small, { tol: clean });
small = P.smoothEdge(small);
if (outline) small = P.selout(small, INK[1], INK[0]);

const sprite = new P.Buf(W, H);
sprite.sprite(small, Math.floor((W - small.w) / 2), H - small.h);   // bottom-centre

const name = path.basename(input).replace(/\.[^.]+$/, "");
const outDir = path.join(__dirname, "out");
fs.mkdirSync(outDir, { recursive: true });
const outFile = path.join(outDir, `${name}_${W}x${H}.png`);
P.save(sprite, outFile);
P.save(P.sheet([{ buf: src, label: "input" }, { buf: sprite, label: `${W}x${H}`, scale: Math.max(2, Math.floor(192 / H)) }],
  { fit: 192, gap: 8 }), path.join(outDir, `${name}_preview.png`));

const key = (c) => (typeof c === "number" ? P.unpack(c) : c).slice(0, 3).join(",");
const inPal = new Set(ALL.map(key));
const used = P.colorCount(sprite);
const off = used.filter((u) => !inPal.has(key(u.col)));
console.log(`${outFile}\n  colours used: ${used.length}, outside the palette: ${off.length}` +
  (off.length ? "  <- CHECK (outline/cleanup should only use palette colours)" : ""));
