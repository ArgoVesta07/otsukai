// Otsukai master palette: every final sprite uses only these colours (43), so art from different sources matches.
// Warm, soft Japanese-town look, light from the top left; ramps shift toward blue in the shadows, yellow in the light.
// Run: node Design/art/palette.js -> palette.png (swatches), otsukai.hex (Lospec / Aseprite), otsukai.gpl (GIMP,
//      Aseprite, Krita), palette.json (used by pixelize.js). Change a ramp here, run again, re-pixelize.
const fs = require("fs");
const path = require("path");
const P = require(path.join(__dirname, "../../.claude/skills/codixel/core/pixel.js"));

const ramp = (n, hue, sat, light, shift = 25) => P.hueRamp(n, { hue, sat, light, shift });

// name, colours (dark -> light)
const RAMPS = [
  ["Ink / stone",   ramp(6, 225, 0.12, [0.1, 0.92], 15)],  // outlines, asphalt, concrete, paper white
  ["Skin",          ramp(3, 22, 0.5, [0.5, 0.76], 10)],
  ["Wood",          ramp(4, 25, 0.45, [0.18, 0.55], 12)],  // doors, poles, furniture, hair brown
  ["Roof red",      ramp(4, 5, 0.55, [0.25, 0.62], 25)],   // tiles, postbox, torii, signs
  ["Warm light",    ramp(3, 42, 0.75, [0.5, 0.82], 20)],   // lamps, windows at night, yellow hats
  ["Leaf",          ramp(4, 115, 0.42, [0.18, 0.6], 40)],  // trees, hedges, grass
  ["Roof blue",     ramp(4, 210, 0.38, [0.22, 0.62], 25)], // roofs, uniforms, shop curtains (noren)
  ["Water / glass", ramp(2, 195, 0.45, [0.55, 0.78], 15)],
  ["Sakura",        ramp(2, 340, 0.5, [0.6, 0.82], 15)],   // shotengai, flowers, Mom's apron
  ["Earth",         ramp(2, 35, 0.3, [0.45, 0.68], 15)],   // paths, field, tatami
  ["Paint green",   ramp(3, 145, 0.28, [0.25, 0.62], 15)], // painted metal, awnings, noren, vests
  ["Cream",         ramp(3, 35, 0.45, [0.68, 0.88], 10)],  // plaster walls, paper, beige clothes
  ["Soft glass",    ramp(3, 205, 0.28, [0.42, 0.74], 12)], // shop windows, glass doors, pale blue cloth
];

const ALL = RAMPS.flatMap(([, cols]) => cols);
const rgb = (c) => (typeof c === "number" ? P.unpack(c) : c).slice(0, 3);
const hex = (c) => rgb(c).map((v) => v.toString(16).padStart(2, "0")).join("");

if (require.main === module) {
  // swatch sheet: one row per ramp
  const S = 14, W = 6 * S + 70, H = RAMPS.length * (S + 4) + 4, b = new P.Buf(W, H);
  b.rect(0, 0, W, H, [30, 30, 36]);
  RAMPS.forEach(([name, cols], r) => {
    const y = 4 + r * (S + 4);
    cols.forEach((c, i) => b.rect(4 + i * S, y, 4 + i * S + S - 1, y + S, c));
    P.text(b, 6 * S + 8, y + 4, name.toUpperCase(), [220, 220, 220]);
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
