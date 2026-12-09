// Blockout ground tiles for Otsukai (16 px, seamless): water (river, canal), rail gravel, rail track (horizontal).
// Run: node Design/sprites/terrain.js          -> preview_terrain.png (tiles 4x + a mock of river, rail and a crossing)
//      node Design/sprites/terrain.js export   -> Assets/Art/Terrain/Terrain_<Name>.png
// Otsukai > Town > Paint Ground And Roads uses them: water for river rows, gravel for the rail rows and the track
// on the middle row of the railway.
const fs = require("fs");
const path = require("path");
const P = require(path.join(__dirname, "../../.claude/skills/codixel/core/pixel.js"));

const T = 16;   // drawing grid; saved at 32 px per tile (2x2 per drawn pixel, sprite import PPU 32)
const OUT = 2;
const ramp = (n, hue, sat, light, shift = 20) => P.hueRamp(n, { hue, sat, shift, light });
const hash = (x, y, s) => { let h = (x * 374761393 + y * 668265263 + s * 2147483647) | 0; h = (h ^ (h >>> 13)) * 1274126177; return ((h ^ (h >>> 16)) >>> 0) / 4294967296; };

// Water: two blues in soft horizontal bands, short light ripple dashes (all within the tile, so it repeats cleanly)
function water() {
  const b = new P.Buf(T, T), c = ramp(4, 205, 0.5, [0.38, 0.72], 15);
  for (let y = 0; y < T; y++) for (let x = 0; x < T; x++) b.pset(x, y, Math.floor(y / 4) % 2 ? c[1] : c[2]);
  for (const [x, y, w] of [[2, 2, 4], [10, 6, 3], [5, 10, 4], [12, 13, 3]]) {
    b.rect(x, y, x + w, y + 1, c[3]);
    b.rect(x + 1, y + 1, x + w + 1, y + 2, c[0]);
  }
  return b;
}

// Gravel (ballast): grey speckle
function gravel() {
  const b = new P.Buf(T, T), c = ramp(4, 30, 0.06, [0.38, 0.64], 8);
  for (let y = 0; y < T; y++) for (let x = 0; x < T; x++) {
    const r = hash(x, y, 7);
    b.pset(x, y, r < 0.15 ? c[0] : r < 0.55 ? c[1] : r < 0.9 ? c[2] : c[3]);
  }
  return b;
}

// Track: gravel with two wooden sleepers per tile and two steel rails running left-right
function track() {
  const b = gravel(), wood = ramp(3, 25, 0.4, [0.2, 0.4], 20), steel = ramp(3, 215, 0.08, [0.3, 0.82], 10);
  for (const x of [2, 10]) {
    b.rect(x, 1, x + 4, T - 1, wood[1]);
    b.rect(x, 1, x + 4, 2, wood[2]);
    b.rect(x + 3, 2, x + 4, T - 1, wood[0]);
  }
  for (const y of [4, 11]) {
    b.rect(0, y, T, y + 1, steel[2]);
    b.rect(0, y + 1, T, y + 2, steel[0]);
  }
  return b;
}

// ---- v4 ground kinds (town layout v4: no plain grass lots)
const speckle = (c, seed, weights) => {
  const b = new P.Buf(T, T);
  for (let y = 0; y < T; y++) for (let x = 0; x < T; x++) {
    const r = hash(x, y, seed); let i = 0, acc = weights[0];
    while (r > acc && i < c.length - 1) acc += weights[++i];
    b.pset(x, y, c[i]);
  }
  return b;
};

// Yard: trimmed lawn of a house garden, lighter than the town grass, fine mowing stripes
function yard() {
  const c = ramp(3, 95, 0.4, [0.55, 0.72], 15), b = speckle(c, 11, [0.15, 0.7, 0.15]);
  for (let y = 0; y < T; y += 4) for (let x = 0; x < T; x++) if (hash(x, y, 12) < 0.5) b.pset(x, y, c[2]);
  return b;
}

// Paved: light concrete slabs (2 per tile) with joints, in front of shops and offices
function paved() {
  const c = ramp(3, 40, 0.06, [0.68, 0.82], 6), b = speckle(c, 21, [0.15, 0.7, 0.15]);
  b.rect(0, 0, T, 1, c[0]); b.rect(0, 0, 1, T, c[0]); b.rect(8, 0, 9, T, c[0]);
  return b;
}

// Garden: darker grass with stepping stones and a few flowers (temples, shrine, castle, home garden)
function garden() {
  const c = ramp(3, 110, 0.4, [0.32, 0.5], 20), b = speckle(c, 31, [0.2, 0.6, 0.2]), stone = ramp(2, 40, 0.05, [0.55, 0.7], 5);
  b.rect(3, 4, 7, 7, stone[1]); b.rect(3, 6, 7, 7, stone[0]); b.rect(10, 10, 14, 13, stone[1]); b.rect(10, 12, 14, 13, stone[0]);
  b.pset(12, 3, [235, 120, 150]); b.pset(4, 12, [245, 220, 90]); b.pset(13, 6, [235, 235, 240]);
  return b;
}

// Field: packed light-brown dirt with small pebbles (school field, baseball infield)
function field() {
  const dirt = ramp(3, 32, 0.38, [0.55, 0.72], 12);
  const b = speckle(dirt, 57, [0.05, 0.9, 0.05]);
  for (const [x, y] of [[3, 4], [11, 9], [6, 13]]) { b.pset(x, y, [150, 140, 125]); b.pset(x + 1, y, [190, 180, 165]); }
  return b;
}

// Farm: brown soil with two rows of green sprouts
function farm() {
  const soil = ramp(3, 28, 0.45, [0.3, 0.5], 15), leaf = ramp(2, 105, 0.55, [0.38, 0.55], 15), b = speckle(soil, 41, [0.2, 0.6, 0.2]);
  for (const y of [3, 11]) {
    b.rect(0, y + 2, T, y + 3, soil[0]);
    for (let x = 1; x < T; x += 4) { b.rect(x, y, x + 2, y + 2, leaf[1]); b.pset(x, y, leaf[0]); }
  }
  return b;
}

// Paddy: shallow water with rows of rice shoots
function paddy() {
  const w = ramp(3, 170, 0.35, [0.5, 0.68], 10), leaf = ramp(2, 100, 0.55, [0.42, 0.6], 15), b = speckle(w, 51, [0.2, 0.6, 0.2]);
  for (let y = 2; y < T; y += 5) for (let x = 1; x < T; x += 4) { b.rect(x, y, x + 1, y + 3, leaf[1]); b.pset(x + 1, y + 1, leaf[0]); }
  return b;
}

// Bamboo: dense green stalks with joints, dark gaps (solid)
function bamboo() {
  const c = ramp(4, 95, 0.5, [0.22, 0.6], 20), b = new P.Buf(T, T);
  b.rect(0, 0, T, T, c[0]);
  for (const [x, w] of [[1, 2], [5, 3], [10, 2], [13, 2]]) {
    b.rect(x, 0, x + w, T, c[2]); b.rect(x, 0, x + 1, T, c[3]);
    for (let y = (x * 3) % 6; y < T; y += 6) b.rect(x, y, x + w, y + 1, c[1]);
  }
  return b;
}

// Hedge: dense bush along the railway (solid)
function hedge() {
  const c = ramp(4, 115, 0.45, [0.2, 0.46], 20), b = speckle(c, 61, [0.2, 0.35, 0.3, 0.15]);
  for (let x = 0; x < T; x += 4) b.rect(x, T - 2, x + 3, T - 1, c[0]);
  return b;
}

// Grave: temple graveyard gravel with small upright stones
function grave() {
  const g = ramp(3, 40, 0.05, [0.6, 0.78], 6), b = speckle(g, 71, [0.2, 0.6, 0.2]), st = ramp(3, 210, 0.05, [0.35, 0.6], 6);
  for (const x of [2, 10]) { b.rect(x, 3, x + 4, 11, st[1]); b.rect(x, 3, x + 4, 4, st[2]); b.rect(x + 3, 4, x + 4, 11, st[0]); b.rect(x - 1, 11, x + 5, 13, st[0]); }
  return b;
}

const TILES = { Water: water, Gravel: gravel, Track: track,
                Yard: yard, Paved: paved, Field: field, Garden: garden, Farm: farm, Paddy: paddy, Bamboo: bamboo, Hedge: hedge, Grave: grave };
module.exports = { TILES };

if (require.main === module) {
  if (process.argv[2] === "export") {
    const out = path.join(__dirname, "../../Assets/Art/Terrain");
    fs.mkdirSync(out, { recursive: true });
    for (const [name, make] of Object.entries(TILES)) P.save(make().scaled(OUT), path.join(out, "Terrain_" + name + ".png"));
    console.log("exported", Object.keys(TILES).length, "tiles to", out);
  } else if (process.argv[2] === "field") {
    const ph = path.join(__dirname, "../../Assets/Art/Placeholders/Placeholders/");
    const grass = P.load(ph + "Tile_Grass_1x1.png"), road = P.load(ph + "Tile_Road_1x1.png");
    const mock = new P.Buf(14 * T, 8 * T);
    const put = (t, tx, ty) => { for (let y = 0; y < T; y++) for (let x = 0; x < T; x++) mock.pset(tx * T + x, ty * T + y, t.px[y * T + x]); };
    for (let ty = 0; ty < 8; ty++) for (let tx = 0; tx < 14; tx++) put(ty === 0 ? road : (tx >= 4 && tx < 11 && ty >= 2 && ty < 7) ? field() : grass, tx, ty);
    P.save(P.sheet([{ buf: field(), label: "Field", scale: 8 }, { buf: mock, label: "mock: infield (dirt) in the outfield grass, road above", scale: 3 }], { cols: 2, gap: 10 }),
           path.join(__dirname, "preview_terrain_field.png"));
    console.log("field preview written");
  } else if (process.argv[2] === "v4") {
    // Mock: each new kind as a 4x3 patch beside a road, the town grass for comparison
    const ph = path.join(__dirname, "../../Assets/Art/Placeholders/Placeholders/");
    const grass = P.load(ph + "Tile_Grass_1x1.png"), road = P.load(ph + "Tile_Road_1x1.png");
    const kinds = ["Yard", "Paved", "Garden", "Farm", "Paddy", "Bamboo", "Hedge", "Grave"];
    const mock = new P.Buf(4 * 5 * T, 2 * 4 * T);
    const put = (t, tx, ty) => { for (let y = 0; y < T; y++) for (let x = 0; x < T; x++) mock.pset(tx * T + x, ty * T + y, t.px[y * T + x]); };
    for (let ty = 0; ty < 8; ty++) for (let tx = 0; tx < 20; tx++) put(ty === 3 || ty === 7 ? road : grass, tx, ty);
    kinds.forEach((k, i) => { const t = TILES[k](); for (let y = 0; y < 3; y++) for (let x = 0; x < 4; x++) put(t, (i % 4) * 5 + x, Math.floor(i / 4) * 4 + y); });
    const items = kinds.map(k => ({ buf: TILES[k](), label: k, scale: 6 }));
    items.push({ buf: mock, label: "mock: " + kinds.join(", ") + " (3x4 tiles each, grass + road around)", scale: 2 });
    P.save(P.sheet(items, { cols: 4, gap: 10 }), path.join(__dirname, "preview_terrain_v4.png"));
    console.log("v4 preview written");
  } else {
    // Mock 20x12 tiles: grass, a road down the middle (crossing), railway rows 3-5, river rows 9-11 with a bridge
    const ph = path.join(__dirname, "../../Assets/Art/Placeholders/Placeholders/");
    const grass = P.load(ph + "Tile_Grass_1x1.png"), road = P.load(ph + "Tile_Road_1x1.png");
    const tiles = { g: grass, r: road, w: water(), v: gravel(), t: track() };
    const rows = [];
    for (let y = 0; y < 12; y++) {
      let row = "";
      for (let x = 0; x < 20; x++) {
        const street = x >= 9 && x <= 11;
        if (y >= 3 && y <= 5) row += street ? "r" : y === 4 ? "t" : "v";
        else if (y >= 9) row += street ? "r" : "w";
        else row += street || y === 7 ? "r" : "g";
      }
      rows.push(row);
    }
    const mock = new P.Buf(20 * T, 12 * T);
    rows.forEach((row, ty) => [...row].forEach((k, tx) => {
      const t = tiles[k];
      for (let y = 0; y < T; y++) for (let x = 0; x < T; x++) { const c = t.px[y * T + x]; if (c >>> 24) mock.pset(tx * T + x, ty * T + y, c); }
    }));
    const items = Object.entries(TILES).map(([name, make]) => ({ buf: make(), label: name, scale: 6 }));
    items.push({ buf: mock, label: "mock: railway + crossing, river + bridge", scale: 2 });
    P.save(P.sheet(items, { cols: 4, gap: 10 }), path.join(__dirname, "preview_terrain.png"));
    console.log("preview written");
  }
}
