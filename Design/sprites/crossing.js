// NOTE: the game now uses the Gemini art G62 (Design/art/in/g62_*.png, pixelized); "export" here would overwrite it.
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
  // direction indicator: black box with a red arrow each way (shows which way the train comes)
  R(b, 7, 41, 19, 12, INK[0]); R(b, 8, 42, 17, 10, INK[1]);
  R(b, 10, 44, 10, 1, RED[3]); R(b, 19, 43, 1, 3, RED[3]); R(b, 20, 44, 1, 1, RED[3]);   // ->
  R(b, 13, 49, 10, 1, RED[3]); R(b, 13, 48, 1, 3, RED[3]); R(b, 12, 49, 1, 1, RED[3]);   // <-
  // control box on the post
  R(b, 11, 58, 11, 12, INK[3]); R(b, 12, 59, 9, 10, INK[5]); R(b, 12, 59, 9, 1, INK[6]); R(b, 19, 63, 1, 3, INK[2]);
  // speaker horn on top (the bell)
  R(b, 15, 0, 3, 4, INK[2]); R(b, 18, 0, 6, 4, INK[4]); R(b, 23, 0, 2, 5, INK[5]); R(b, 18, 3, 6, 1, INK[3]);
  return b;
}

function glow() {
  const b = new P.Buf(12, 12);
  disc(b, 6, 6, 5, RED[2]); disc(b, 6, 6, 4, RED[3]); disc(b, 6, 6, 3, C["Cream"][4].map(v => v)); disc(b, 5, 5, 1, Y[4]);
  return b;
}

// Barrier gearbox beside the pole: the arm turns on its top (pivot = GEAR_PIVOT from the top left). 1 x 1.5 tiles
const GEAR_PIVOT = [16, 12];
function gearbox() {
  const b = new P.Buf(32, 48);
  R(b, 6, 40, 21, 8, INK[5]); R(b, 6, 40, 21, 2, INK[6]); R(b, 6, 47, 21, 1, INK[3]);           // concrete foot
  for (let y = 18; y < 41; y++) R(b, 9, y, 15, 1, Math.floor((y - 18) / 5) % 2 ? INK[0] : Y[2]); // striped body
  R(b, 9, 18, 1, 23, INK[0]); R(b, 23, 18, 1, 23, INK[0]);
  R(b, 7, 4, 19, 15, INK[0]); R(b, 8, 5, 17, 13, INK[3]); R(b, 8, 5, 17, 2, INK[5]);              // motor housing
  for (const [x, y] of [[16, 12]]) { disc(b, x, y, 4, INK[1]); disc(b, x, y, 2, INK[4]); }       // gear cap = pivot
  return b;
}

// Barrier arm for a road `tiles` wide: counterweight at the pole end (left), yellow/black stripes, red tip lamp
function arm(tiles) {
  const L = 2 * Math.round((tiles + 0.6) * 16), b = new P.Buf(L, 16);   // even sizes: centre pivot on whole pixels
  R(b, 0, 0, L, 8, INK[0]);
  for (let x = 1; x < L - 1; x++) for (let y = 2; y < 6; y++) b.pset(x, y, Math.floor((x + y) / 8) % 2 ? INK[0] : Y[2]);
  R(b, 1, 2, L - 2, 1, Y[3]);                                // lit top edge
  R(b, 0, 0, 12, 8, INK[3]); R(b, 1, 1, 10, 2, INK[5]);      // counterweight at the pivot
  R(b, L - 5, 2, 4, 4, RED[3]);                              // tip reflector
  const tx = Math.round(L * 0.55); R(b, tx, 7, 12, 7, INK[0]); R(b, tx + 1, 8, 10, 5, RED[2]); R(b, tx + 3, 10, 6, 1, INK[7]); // hanging tag
  return b;
}

if (require.main === module) {
  const out = path.join(__dirname, "../../Assets/Art/Railway");
  const parts = { Crossing_Pole: pole(), Crossing_Glow: glow(), Crossing_Gearbox: gearbox(), Crossing_Arm_3: arm(3), Crossing_Arm_4: arm(4) };
  if (process.argv[2] === "export") {
    fs.mkdirSync(out, { recursive: true });
    for (const [n, b] of Object.entries(parts)) P.save(b, path.join(out, n + ".png"));
    console.log("exported", Object.keys(parts).length, "sprites to", out);
  } else {
    // mock crossing: a 4-tile road over a 3-tile track, raised | lowered with lamps on
    const scene = (down) => {
      const W = 8 * 32, H = 9 * 32, b = new P.Buf(W, H);
      R(b, 0, 0, W, H, C["Leaf"][3]);
      R(b, 64, 0, 128, H, INK[3]);                                       // road, white edge lines, stop lines (keep left)
      R(b, 68, 0, 2, H, INK[6]); R(b, 186, 0, 2, H, INK[6]);
      R(b, 128, 76, 56, 4, INK[7]); R(b, 72, 212, 56, 4, INK[7]);
      R(b, 0, 96, W, 96, EARTH[1]);                                      // ballast with grit
      for (let i = 0; i < 900; i++) { const x = (i * 37) % W, y = 96 + (i * 53) % 96; b.pset(x, y, i % 3 ? EARTH[0] : EARTH[2]); }
      for (const ty of [108, 156]) {                                     // two tracks: sleepers + rails
        for (let x = 0; x < W; x += 12) R(b, x, ty - 4, 8, 28, WOOD[2]);
        R(b, 0, ty, W, 3, INK[4]); R(b, 0, ty + 17, W, 3, INK[4]);
      }
      R(b, 64, 96, 128, 96, INK[3]);                                     // road over the track: concrete crossing plates
      for (const ty of [102, 150]) { R(b, 64, ty, 128, 32, INK[5]); for (let x = 64; x < 192; x += 32) R(b, x, ty, 1, 32, INK[4]); R(b, 64, ty + 6, 128, 3, INK[4]); R(b, 64, ty + 23, 128, 3, INK[4]); }
      const p = pole(), g = glow(), gb = gearbox(), a = arm(4);
      const put = (src, x, y) => { for (let j = 0; j < src.h; j++) for (let i = 0; i < src.w; i++) { const c = src.get(i, j); if (c >>> 24) b.pset(x + i, y + j, c); } };
      // north: pole + gearbox west of the road, arm to the east; south: mirrored on the east side
      const sides = [{ poleX: 0, gearX: 32, y: 0, s: 1 }, { poleX: 224, gearX: 192, y: 192, s: -1 }];
      for (const { poleX, gearX, y, s } of sides) {
        const gy = y + 48, px = gearX + GEAR_PIVOT[0], py = gy + GEAR_PIVOT[1];
        put(gb, gearX, gy);
        if (down) put(s > 0 ? a : flip(a), s > 0 ? px - 6 : px - a.w + 6, py - 4);
        else put(rot(a), px - 4, py - a.w + 6);
        put(p, poleX, y);
        if (down) for (const [lx, ly] of LAMPS) put(g, poleX + lx - 6, y + ly - 6);
      }
      return b;
    };
    const flip = (a) => { const o = new P.Buf(a.w, a.h); for (let y = 0; y < a.h; y++) for (let x = 0; x < a.w; x++) o.px[y * a.w + x] = a.px[y * a.w + (a.w - 1 - x)]; return o; };
    const rot = (a) => { const o = new P.Buf(a.h, a.w); for (let y = 0; y < a.h; y++) for (let x = 0; x < a.w; x++) o.px[(a.w - 1 - x) * a.h + y] = a.px[y * a.w + x]; return o; };
    P.save(P.sheet([
      { buf: scene(false), label: "open", scale: 2 }, { buf: scene(true), label: "closed (lamps on)", scale: 2 },
      { buf: parts.Crossing_Pole, label: "pole 1x3", scale: 3 }, { buf: parts.Crossing_Gearbox, label: "gearbox", scale: 3 },
      { buf: parts.Crossing_Arm_4, label: "arm 4", scale: 2 },
    ], { cols: 4, gap: 12 }), path.join(__dirname, "preview_crossing.png"));
    console.log("preview written");
  }
}
module.exports = { pole, glow, gearbox, arm, LAMPS, GEAR_PIVOT };
