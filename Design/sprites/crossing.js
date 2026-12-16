// Level crossing (fumikiri) art for Otsukai, drawn in code at 32 px per tile, Otsukai palette (67 colours).
// Pole 1x3 tiles (crossbuck, two lamps, striped post), lamp glow 12x12, barrier arm per road width (pivot at the pole end).
// Run: node Design/sprites/crossing.js          -> Design/sprites/preview_crossing.png (raised | lowered, lamps on)
//      node Design/sprites/crossing.js export   -> Assets/Art/Railway/*.png (only after Oput approves the preview)
const fs = require("fs");
const path = require("path");
const P = require(path.join(__dirname, "../../.claude/skills/codixel/core/pixel.js"));
const pal = require(path.join(__dirname, "../art/palette.json")).ramps;
const rgb = (h) => [parseInt(h.slice(0, 2), 16), parseInt(h.slice(2, 4), 16), parseInt(h.slice(4, 6), 16)];
const C = {}; for (const r of pal) C[r.name] = r.colors.map(rgb);
const INK = C["Ink / stone"], Y = C["Warm light"], RED = C["Roof red"], WOOD = C["Wood"], EARTH = C["Earth"];
const R = (b, x, y, w, h, c) => b.rect(x, y, x + w, y + h, c);
const disc = (b, cx, cy, r, c) => { for (let y = -r; y <= r; y++) for (let x = -r; x <= r; x++) if (x * x + y * y <= r * r + r * 0.6) b.pset(cx + x, cy + y, c); };

// Lamp centres in the pole sprite (x, y from the top left); the placer puts the glow sprites there
const LAMPS = [[8, 34], [24, 34]];

function pole() {
  const b = new P.Buf(32, 96);
  // striped post
  for (let y = 24; y < 90; y++) R(b, 14, y, 5, 1, Math.floor((y - 24) / 6) % 2 ? INK[0] : Y[2]);
  R(b, 14, 24, 1, 66, INK[0]); R(b, 18, 24, 1, 66, INK[1]);
  R(b, 15, 24, 1, 66, INK[4].map((v, i) => v)); // thin lit edge, repainted by stripes below
  for (let y = 24; y < 90; y++) b.pset(15, y, Math.floor((y - 24) / 6) % 2 ? INK[2] : Y[3]);
  // concrete foot
  R(b, 9, 89, 15, 7, INK[5]); R(b, 9, 89, 15, 2, INK[6]); R(b, 9, 95, 15, 1, INK[3]); R(b, 22, 91, 2, 4, INK[4]);
  // crossbuck: two yellow boards with black stripes, an X above the lamps (boards 6 px thick, black edge)
  for (const s of [1, -1])
    for (let i = 0; i <= 26; i++) {
      const x = s > 0 ? 3 + i : 28 - i, y = 1 + Math.round(i * 0.78);
      for (let t = -3; t <= 3; t++) b.pset(x, y + t, Math.abs(t) === 3 ? INK[0] : (((i + 2) % 7) < 2 ? INK[0] : (t < 0 ? Y[3] : Y[2])));
    }
  R(b, 14, 11, 5, 5, Y[2]); R(b, 15, 12, 3, 3, INK[0]);   // centre bolt
  // lamp bar with two lamps (hood, black ring, dark red lens)
  R(b, 2, 26, 28, 3, INK[0]); R(b, 2, 26, 28, 1, INK[2]);
  for (const [cx, cy] of LAMPS) {
    disc(b, cx, cy, 6, INK[0]); disc(b, cx, cy, 4, RED[0]); disc(b, cx - 1, cy - 1, 2, RED[1]);
    R(b, cx - 6, cy - 7, 13, 2, INK[1]);   // hood
  }
  // direction plate (which way the train comes) and a small bell box
  R(b, 10, 44, 13, 7, INK[0]); R(b, 12, 46, 3, 3, INK[7]); R(b, 18, 46, 3, 3, INK[7]);
  R(b, 13, 20, 7, 5, INK[1]); R(b, 14, 21, 5, 1, INK[4]);
  return b;
}

function glow() {
  const b = new P.Buf(12, 12);
  disc(b, 6, 6, 5, RED[3]); disc(b, 6, 6, 3, C["Cream"][4].map(v => v)); disc(b, 5, 5, 1, Y[4]);
  return b;
}

// Barrier arm for a road `tiles` wide: counterweight at the pole end (left), yellow/black stripes, red tip lamp
function arm(tiles) {
  const L = Math.round((tiles + 0.4) * 32), b = new P.Buf(L, 8);
  R(b, 0, 0, L, 8, INK[0]);
  for (let x = 1; x < L - 1; x++) for (let y = 2; y < 6; y++) b.pset(x, y, Math.floor((x + y) / 8) % 2 ? INK[0] : Y[2]);
  R(b, 1, 2, L - 2, 1, Y[3]);                                // lit top edge
  R(b, 0, 0, 12, 8, INK[3]); R(b, 1, 1, 10, 2, INK[5]);      // counterweight at the pivot
  R(b, L - 5, 2, 4, 4, RED[3]);                              // tip reflector
  return b;
}

if (require.main === module) {
  const out = path.join(__dirname, "../../Assets/Art/Railway");
  const parts = { Crossing_Pole: pole(), Crossing_Glow: glow(), Crossing_Arm_3: arm(3), Crossing_Arm_4: arm(4) };
  if (process.argv[2] === "export") {
    fs.mkdirSync(out, { recursive: true });
    for (const [n, b] of Object.entries(parts)) P.save(b, path.join(out, n + ".png"));
    console.log("exported", Object.keys(parts).length, "sprites to", out);
  } else {
    // mock crossing: a 4-tile road over a 3-tile track, raised | lowered with lamps on
    const scene = (down) => {
      const W = 8 * 32, H = 9 * 32, b = new P.Buf(W, H);
      R(b, 0, 0, W, H, C["Leaf"][3]);
      R(b, 64, 0, 128, H, INK[3]);                                       // road
      R(b, 0, 96, W, 96, EARTH[1]);                                      // ballast
      for (const ty of [108, 156]) {                                     // two tracks: sleepers + rails
        for (let x = 0; x < W; x += 12) R(b, x, ty - 4, 8, 28, WOOD[2]);
        R(b, 0, ty, W, 3, INK[4]); R(b, 0, ty + 17, W, 3, INK[4]);
      }
      R(b, 64, 96, 128, 96, INK[2]); for (const ty of [108, 156]) { R(b, 64, ty, 128, 3, INK[5]); R(b, 64, ty + 17, 128, 3, INK[5]); }
      const p = pole(), g = glow(), a = arm(4);
      const put = (src, x, y) => { for (let j = 0; j < src.h; j++) for (let i = 0; i < src.w; i++) { const c = src.get(i, j); if (c >>> 24) b.pset(x + i, y + j, c); } };
      // north barrier: pole west of the road, arm across; south barrier: pole east, arm to the left
      const poles = [[32, 0, 1], [192, 192, -1]];
      for (const [px, py, s] of poles) {
        const pivotX = px + 16, pivotY = py + 80;
        if (down) { const ax = s > 0 ? pivotX - 6 : pivotX - a.w + 6; const flipped = s > 0 ? a : flip(a); put(flipped, ax, pivotY - 4); }
        else put(rot(a), pivotX - 4, pivotY - a.w + 6);
        put(p, px, py);
        if (down) for (const [lx, ly] of LAMPS) put(g, px + lx - 6, py + ly - 6);
      }
      return b;
    };
    const flip = (a) => { const o = new P.Buf(a.w, a.h); for (let y = 0; y < a.h; y++) for (let x = 0; x < a.w; x++) o.px[y * a.w + x] = a.px[y * a.w + (a.w - 1 - x)]; return o; };
    const rot = (a) => { const o = new P.Buf(a.h, a.w); for (let y = 0; y < a.h; y++) for (let x = 0; x < a.w; x++) o.px[(a.w - 1 - x) * a.h + y] = a.px[y * a.w + x]; return o; };
    P.save(P.sheet([
      { buf: scene(false), label: "open", scale: 2 }, { buf: scene(true), label: "closed (lamps on)", scale: 2 },
      { buf: parts.Crossing_Pole, label: "pole 1x3", scale: 4 }, { buf: parts.Crossing_Arm_4, label: "arm 4", scale: 2 },
    ], { cols: 4, gap: 12 }), path.join(__dirname, "preview_crossing.png"));
    console.log("preview written");
  }
}
module.exports = { pole, glow, arm, LAMPS };
