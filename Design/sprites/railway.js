// Railway ground and props for Otsukai at 32 px per tile, Otsukai palette (Gemini reference: Design/art/in/railway_ref.png).
// Tiles repeat seamlessly (every hash wraps at the tile edge). The train itself is pixelized from the reference:
//   node Design/art/pixelize.js Design/art/in/train_v1.png 528x84
// Run: node Design/sprites/railway.js          -> preview_railway.png (tiles + a mock of rail, crossing, poles, train)
const path = require("path");
const P = require(path.join(__dirname, "../../.claude/skills/codixel/core/pixel.js"));
const pal = require(path.join(__dirname, "../art/palette.json")).ramps;
const rgb = (h) => [parseInt(h.slice(0, 2), 16), parseInt(h.slice(2, 4), 16), parseInt(h.slice(4, 6), 16)];
const C = {}; for (const r of pal) C[r.name] = r.colors.map(rgb);
const INK = C["Ink / stone"], WOOD = C["Wood"], EARTH = C["Earth"], CREAM = C["Cream"];
const R = (b, x, y, w, h, c) => b.rect(x, y, x + w, y + h, c);
const T = 32;
const hash = (x, y, s) => { let h = (x * 374761393 + y * 668265263 + s * 2147483647) | 0; h = (h ^ (h >>> 13)) * 1274126177; return ((h ^ (h >>> 16)) >>> 0) / 4294967296; };
const wrap = (b, x, y, c) => b.pset(((x % T) + T) % T, ((y % T) + T) % T, c);

// Ballast: dark earth base, rounded stones (3x2 with a light top and dark bottom), wrapping at the edges
function gravel(seed = 1) {
  const b = new P.Buf(T, T);
  R(b, 0, 0, T, T, EARTH[0]);
  const tones = [[INK[3], INK[4], INK[2]], [EARTH[1], EARTH[2], EARTH[0]], [INK[4], INK[5], INK[3]], [EARTH[1], C["Cream"][0], EARTH[0]]];
  for (let gy = 0; gy < 8; gy++) for (let gx = 0; gx < 8; gx++) {
    const x = gx * 4 + Math.floor(hash(gx, gy, seed) * 3), y = gy * 4 + Math.floor(hash(gx, gy, seed + 9) * 3);
    const [mid, top, dark] = tones[Math.floor(hash(gx, gy, seed + 3) * tones.length)];
    const w = 2 + Math.floor(hash(gx, gy, seed + 5) * 2);                          // 2 or 3 wide: rounded pebbles, not bricks
    for (let i = 0; i < w; i++) { wrap(b, x + i, y + 1, mid); wrap(b, x + i, y + 2, dark); }
    for (let i = 1; i < w; i++) wrap(b, x + i, y, top);
    wrap(b, x, y + 1, top);
  }
  return b;
}

// Two rails left-right: shadow, steel side, light top
function rails(b, x0 = 0, x1 = T) {
  for (const y of [9, 21]) {
    R(b, x0, y + 3, x1 - x0, 1, INK[0]);
    R(b, x0, y + 1, x1 - x0, 2, INK[2]);
    R(b, x0, y, x1 - x0, 1, INK[6]);
  }
}

// Track: ballast, two wooden sleepers per tile (with bolt plates), rails on top
function track() {
  const b = gravel(2);
  for (const x of [3, 19]) {
    R(b, x, 5, 10, 22, WOOD[2]);
    R(b, x, 5, 10, 1, WOOD[3]);
    R(b, x + 9, 6, 1, 21, WOOD[1]);
    R(b, x, 27, 10, 1, WOOD[0]);
    for (const y of [15, 16]) R(b, x + 2 + (y - 15) * 4, y, 2, 1, WOOD[1]);     // grain
    for (const y of [8, 20]) R(b, x + 2, y, 6, 6, INK[1]);                      // tie plates under the rails
  }
  rails(b);
  return b;
}

// Crossing plates (where a street crosses): concrete slabs between and beside the rails, dark flangeway gaps
function plates() {
  const b = new P.Buf(T, T);
  R(b, 0, 0, T, T, INK[5]);
  for (let y = 0; y < T; y += 8) R(b, 0, y, T, 1, INK[4]);                        // slab joints across the track
  for (let i = 0; i < 40; i++) wrap(b, Math.floor(hash(i, 1, 5) * T), Math.floor(hash(i, 2, 5) * T), hash(i, 3, 5) < 0.5 ? INK[4] : INK[6]);
  rails(b);
  for (const y of [8, 20]) R(b, 0, y, T, 1, INK[1]);                              // flangeway above each rail
  return b;
}

// Catenary pole (1x4 tiles): concrete pole, cantilever arm reaching over the track, insulators, contact wire hanger
function pole() {
  const b = new P.Buf(T, 4 * T);
  R(b, 13, 8, 6, 120, INK[4]); R(b, 13, 8, 2, 120, INK[5]); R(b, 18, 8, 1, 120, INK[2]);
  R(b, 12, 124, 8, 4, INK[2]);                                                    // footing
  R(b, 12, 18, 8, 3, INK[2]); R(b, 12, 32, 8, 3, INK[2]);                         // bands
  R(b, 0, 19, 13, 1, INK[1]); R(b, 0, 33, 13, 1, INK[1]);                         // upper and lower arm (to the track, -x)
  for (let i = 0; i < 12; i++) b.pset(12 - i, 20 + i, INK[2]);                    // diagonal brace
  for (const x of [9, 4]) { R(b, x, 17, 2, 2, C["Cream"][3]); R(b, x, 34, 2, 2, C["Cream"][3]); }   // insulators
  R(b, 1, 34, 1, 6, INK[1]);                                                      // hanger
  return b;
}

module.exports = { gravel, track, plates, pole };

if (require.main === module) {
  const W = 26, H = 6, mock = new P.Buf(W * T, H * T);
  const grass = C["Leaf"], road = INK;
  const put = (t, tx, ty) => { for (let y = 0; y < t.h; y++) for (let x = 0; x < t.w; x++) { const c = t.px[y * t.w + x]; if (c >>> 24) mock.pset(tx + x, ty + y, c); } };
  const tiles = { g: gravel(), t: track(), p: plates() };
  for (let ty = 0; ty < H; ty++) for (let tx = 0; tx < W; tx++) {
    const street = tx >= 12 && tx <= 14, rail = ty >= 2 && ty <= 4;
    if (rail) put(street && ty === 3 ? tiles.p : street ? (() => { const s = new P.Buf(T, T); R(s, 0, 0, T, T, INK[5]); return s; })() : ty === 3 ? tiles.t : tiles.g, tx * T, ty * T);
    else { const s = new P.Buf(T, T); R(s, 0, 0, T, T, street ? road[3] : grass[2]); put(s, tx * T, ty * T); }
  }
  for (const x of [3, 9, 18, 24]) put(pole(), x * T, 2 * T - 4 * T + 28);       // poles on the north edge of the rail
  const train = P.load(path.join(__dirname, "../art/out/train_v1_528x84.png"));
  put(train, 1 * T, 4 * T - train.h + 2);                                       // wheels on the track row
  const items = [["Gravel", tiles.g], ["Track", tiles.t], ["Crossing plates", tiles.p]].map(([l, b]) => ({ buf: b, label: l, scale: 6 }));
  items.push({ buf: pole(), label: "Catenary pole", scale: 2 });
  items.push({ buf: train, label: "Train (pixelized from the reference)", scale: 2 });
  items.push({ buf: mock, label: "mock: rail 3 tiles, street crossing, poles, train", scale: 2 });
  P.save(P.sheet(items, { cols: 3, gap: 12 }), path.join(__dirname, "preview_railway.png"));
  console.log("preview written");
}
