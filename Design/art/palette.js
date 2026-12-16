// Otsukai master palette: every final sprite uses only these colours (67, was 43 until 2026-12-16), so art from different sources matches.
// Warm, soft Japanese-town look, light from the top left; ramps shift toward blue in the shadows, yellow in the light.
// Run: node Design/art/palette.js -> palette.png (swatches), otsukai.hex (Lospec / Aseprite), otsukai.gpl (GIMP,
//      Aseprite, Krita), palette.json (used by pixelize.js). Change a ramp here, run again, re-pixelize.
const fs = require("fs");
const path = require("path");
const P = require(path.join(__dirname, "../../.claude/skills/codixel/core/pixel.js"));

const ramp = (n, hue, sat, light, shift = 25) => P.hueRamp(n, { hue, sat, light, shift });

// name, colours (dark -> light)
const RAMPS = [
  ["Ink / stone",   ramp(8, 225, 0.12, [0.08, 0.95], 15)],  // outlines, asphalt, concrete, paper white
  ["Skin",          ramp(5, 22, 0.5, [0.4, 0.82], 10)],
  ["Wood",          ramp(6, 25, 0.45, [0.14, 0.62], 12)],  // doors, poles, furniture, hair brown
  ["Roof red",      ramp(6, 5, 0.55, [0.2, 0.7], 25)],  // tiles, postbox, torii, signs
  ["Warm light",    ramp(5, 42, 0.75, [0.42, 0.88], 20)],  // lamps, windows at night, yellow hats
  ["Leaf",          ramp(6, 115, 0.42, [0.14, 0.68], 40)],  // trees, hedges, grass
  ["Roof blue",     ramp(6, 210, 0.38, [0.18, 0.7], 25)],  // roofs, uniforms, shop curtains (noren)
  ["Water / glass", ramp(4, 195, 0.45, [0.4, 0.85], 15)],
  ["Sakura",        ramp(4, 340, 0.5, [0.5, 0.88], 15)],  // shotengai, flowers, Mom's apron
  ["Earth",         ramp(4, 35, 0.3, [0.32, 0.76], 15)],  // paths, field, tatami
  ["Paint green",   ramp(4, 145, 0.28, [0.22, 0.68], 15)],  // painted metal, awnings, noren, vests
  ["Cream",         ramp(5, 35, 0.45, [0.58, 0.92], 10)],  // plaster walls, paper, beige clothes
  ["Soft glass",    ramp(4, 205, 0.28, [0.36, 0.8], 12)],  // shop windows, glass doors, pale blue cloth
  ["Asphalt",       [[60, 61, 64], [80, 82, 86], [101, 104, 109], [124, 127, 132]]],  // roads in neutral grey (Ink leans blue)
  ["Stone",         [[150, 150, 146], [176, 175, 170], [202, 201, 195]]],  // paved stairs, curbs, stone in neutral grey
];

const ALL = RAMPS.flatMap(([, cols]) => cols);
const rgb = (c) => (typeof c === "number" ? P.unpack(c) : c).slice(0, 3);
const hex = (c) => rgb(c).map((v) => v.toString(16).padStart(2, "0")).join("");

if (require.main === module) {
  // swatch sheet: one row per ramp
  const S = 14, N = Math.max(...RAMPS.map(([, c]) => c.length)), W = N * S + 70, H = RAMPS.length * (S + 4) + 4, b = new P.Buf(W, H);
  b.rect(0, 0, W, H, [30, 30, 36]);
  RAMPS.forEach(([name, cols], r) => {
    const y = 4 + r * (S + 4);
    cols.forEach((c, i) => b.rect(4 + i * S, y, 4 + i * S + S - 1, y + S, c));
    P.text(b, N * S + 8, y + 4, name.toUpperCase(), [220, 220, 220]);
  });
  P.save(b.scaled(3), path.join(__dirname, "palette.png"));
  fs.writeFileSync(path.join(__dirname, "otsukai.hex"), ALL.map(hex).join("\n") + "\n");
  fs.writeFileSync(path.join(__dirname, "otsukai.gpl"),
    "GIMP Palette\nName: Otsukai\nColumns: 6\n#\n" +
    RAMPS.flatMap(([name, cols]) => cols.map((c, i) => `${rgb(c).join(" ")}\t${name} ${i + 1}`)).join("\n") + "\n");
  fs.writeFileSync(path.join(__dirname, "palette.json"),
    JSON.stringify({ ramps: RAMPS.map(([name, cols]) => ({ name, colors: cols.map(hex) })) }, null, 1) + "\n");
  console.log("palette:", ALL.length, "colours");
}

module.exports = { RAMPS, ALL };
