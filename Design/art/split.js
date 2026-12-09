// Cuts a Gemini group sheet (several objects on a flat #D0D0D0 background) into one picture per object, in reading
// order (rows top to bottom, left to right), then optionally runs pixelize.js on each and writes one review sheet.
// Run: node Design/art/split.js <sheet.png> [<W>x<H> | <W>x<H>,<W>x<H>,...] [--min N] [--gap N] [--tol N]
//   Pieces:  Design/art/in/<sheet>_<n>.png (n = 1, 2, ... in reading order)
//   With sizes (one for all, or one per piece in order): Design/art/out/<sheet>_<n>_<W>x<H>.png via pixelize.js,
//   plus Design/art/out/<sheet>_group_preview.png (every sprite at 2x) for Oput's approval.
//   --min: smallest object in pixels of the input (default 2000 px area), --gap: merge parts closer than N px
//   (default 12, so a bike next to a shop stays with it), --tol: background tolerance (default 48).
// node Design/art/split.js --selftest   checks the cutting on a made-up sheet.
const fs = require("fs");
const path = require("path");
const { execFileSync } = require("child_process");
const P = require(path.join(__dirname, "../../.claude/skills/codixel/core/pixel.js"));

const args = process.argv.slice(2);
const opt = (f, d) => { const i = args.indexOf(f); return i >= 0 ? Number(args[i + 1]) : d; };

// Bounding boxes of the objects: background removed from the edges, then parts closer than `gap` merged.
function findObjects(src, { tol = 48, gap = 12, min = 2000 } = {}) {
  const fg = P.removeBg(src, { tol, erode: 0 });
  const W = src.w, H = src.h, c = Math.max(1, Math.round(gap / 2));   // coarse grid cell; neighbours = gap px
  const gw = Math.ceil(W / c), gh = Math.ceil(H / c), cell = new Uint8Array(gw * gh);
  for (let y = 0; y < H; y++) for (let x = 0; x < W; x++) if (fg.px[y * W + x] >>> 24) cell[((y / c) | 0) * gw + ((x / c) | 0)] = 1;
  const label = new Int32Array(gw * gh), boxes = [];
  for (let s = 0; s < gw * gh; s++) {
    if (!cell[s] || label[s]) continue;
    const b = { x0: Infinity, y0: Infinity, x1: -1, y1: -1, n: 0 }, stack = [s];
    label[s] = boxes.length + 1;
    while (stack.length) {
      const i = stack.pop(), gx = i % gw, gy = (i / gw) | 0;
      b.x0 = Math.min(b.x0, gx); b.y0 = Math.min(b.y0, gy); b.x1 = Math.max(b.x1, gx); b.y1 = Math.max(b.y1, gy); b.n++;
      for (let dy = -1; dy <= 1; dy++) for (let dx = -1; dx <= 1; dx++) {
        const nx = gx + dx, ny = gy + dy, j = ny * gw + nx;
        if (nx >= 0 && ny >= 0 && nx < gw && ny < gh && cell[j] && !label[j]) { label[j] = boxes.length + 1; stack.push(j); }
      }
    }
    boxes.push(b);
  }
  const found = boxes.map((b) => ({ x: b.x0 * c, y: b.y0 * c, w: Math.min(W, (b.x1 + 1) * c) - b.x0 * c, h: Math.min(H, (b.y1 + 1) * c) - b.y0 * c, area: b.n * c * c }))
    .filter((b) => b.area >= min);
  // Reading order: an object starts a new row when its top is below the middle of the row's first object.
  found.sort((a, b) => a.y - b.y);
  const rows = [];
  for (const b of found) {
    const row = rows.find((r) => b.y < r[0].y + r[0].h / 2);
    row ? row.push(b) : rows.push([b]);
  }
  return rows.flatMap((r) => r.sort((a, b) => a.x - b.x));
}

if (args[0] === "--selftest") {
  const s = new P.Buf(300, 200); s.clear([208, 208, 208]);
  s.rect(200, 20, 260, 90, [200, 40, 40]); s.rect(20, 30, 80, 80, [40, 40, 200]);   // row 1: right one is taller
  s.rect(85, 60, 90, 70, [40, 40, 200]);                                            // 5 px away: same object as the blue one
  s.rect(110, 120, 170, 180, [40, 160, 40]);                                        // row 2
  s.rect(10, 190, 12, 192, [0, 0, 0]);                                              // speck: ignored
  const o = findObjects(s, { min: 500 });
  const got = o.map((b) => `${b.x},${b.y}`).join(" ");
  if (o.length !== 3 || o[0].x > 30 || o[1].x < 190 || o[2].y < 110 || o[0].w < 70) { console.error("FAIL", got); process.exit(1); }
  console.log("selftest ok:", got);
  process.exit(0);
}

const input = args[0];
if (!input || !fs.existsSync(input)) { console.error("usage: node Design/art/split.js <sheet.png> [WxH | WxH,WxH,...]"); process.exit(1); }
const sizes = (args[1] && !args[1].startsWith("--") ? args[1] : "").split(",").filter(Boolean);
if (sizes.some((s) => !/^\d+x\d+$/.test(s))) { console.error("sizes must look like 128x160 or 128x160,160x160"); process.exit(1); }

const src = P.load(input), name = path.basename(input).replace(/\.[^.]+$/, "");
const objs = findObjects(src, { tol: opt("--tol", 48), gap: opt("--gap", 12), min: opt("--min", 2000) });
if (!objs.length) { console.error("NOT ASSESSED: no objects found (background not flat? try --tol 64)"); process.exit(2); }
if (sizes.length > 1 && sizes.length !== objs.length)
  console.warn(`WARNING: ${objs.length} objects found but ${sizes.length} sizes given; check the pieces before trusting the sizes`);

const inDir = path.join(__dirname, "in"), outDir = path.join(__dirname, "out"), sprites = [];
objs.forEach((b, i) => {
  const pad = 8, piece = P.crop(src, b.x - pad, b.y - pad, b.w + 2 * pad, b.h + 2 * pad);
  // crop fills outside the picture with transparency; paint it background-grey so pixelize sees one flat background
  const bg = src.px[0];
  for (let k = 0; k < piece.px.length; k++) if (!(piece.px[k] >>> 24)) piece.px[k] = bg;
  const file = path.join(inDir, `${name}_${i + 1}.png`);
  P.save(piece, file);
  console.log(`${i + 1}: ${b.w}x${b.h} at ${b.x},${b.y} -> ${path.relative(process.cwd(), file)}`);
  const size = sizes.length === 1 ? sizes[0] : sizes[i];
  if (size) {
    execFileSync("node", [path.join(__dirname, "pixelize.js"), file, size], { stdio: "inherit" });
    sprites.push({ buf: P.load(path.join(outDir, `${name}_${i + 1}_${size}.png`)), label: `${i + 1}`, scale: 2 });
  }
});
if (sprites.length) {
  const sheet = path.join(outDir, `${name}_group_preview.png`);
  P.save(P.sheet(sprites, { cols: Math.min(6, sprites.length), gap: 10 }), sheet);
  console.log("group preview:", path.relative(process.cwd(), sheet));
}
