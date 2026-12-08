// One-off fix of the Gemini player house v3 (160x160): the door was ~36 px, target 48 px.
// Takes 15 rows (two tile courses) out of the upper roof and puts them back as repeated rows:
// 10 in the ground floor (door bars, windows, posts) and 5 in the upper floor wall, so the size stays 160x160.
// Usage: node Design/art/fix_house_v3.js  ->  Design/art/out/player_house_v3_fixed_160x160.png
const P = require("../../.claude/skills/codixel/core/pixel.js");
const src = P.load(__dirname + "/out/player_house_v3_160x160.png");
const W = src.w, H = src.h;
const ROOF_CUT = [20, 35];      // rows removed from the upper roof (two courses)
const UPPER_REPEAT = [72, 77];  // upper floor rows repeated once (window glass + wall)
const GROUND_REPEAT = [120, 130]; // ground floor rows repeated once (door bars, windows, posts; above the plant)

const rows = [];
for (let y = 0; y < H; y++) {
  if (y >= ROOF_CUT[0] && y < ROOF_CUT[1]) continue;
  rows.push(y);
  if (y === UPPER_REPEAT[1] - 1) for (let r = UPPER_REPEAT[0]; r < UPPER_REPEAT[1]; r++) rows.push(r);
  if (y === GROUND_REPEAT[1] - 1) for (let r = GROUND_REPEAT[0]; r < GROUND_REPEAT[1]; r++) rows.push(r);
}
if (rows.length !== H) throw new Error("row count " + rows.length);
const out = new P.Buf(W, H);
rows.forEach((sy, y) => { for (let x = 0; x < W; x++) out.pset(x, y, src.get(x, sy)); });
P.save(out, __dirname + "/out/player_house_v3_fixed_160x160.png");
console.log("written player_house_v3_fixed_160x160.png");
