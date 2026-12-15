// Temporary item icons (1 x 1 tile, drawn on 16 px, saved at 32 px) for items without Gemini art yet.
// Run: node Design/sprites/item_icons.js          -> Design/sprites/preview_item_icons.png
//      node Design/sprites/item_icons.js export   -> Assets/Art/Items/Item_<Item Id>.png (only ids without a file)
// Then Otsukai > Town > Rebuild Steps > Apply Item Icons. Real art later replaces the file with the same name.
const fs = require("fs");
const path = require("path");
const P = require(path.join(__dirname, "../../.claude/skills/codixel/core/pixel.js"));

const T = 16, OUT = 2;
const ramp = (n, hue, sat, light, shift = 20) => P.hueRamp(n, { hue, sat, shift, light });
const LINE = [[70, 60, 70], [35, 30, 40]];
const finish = (b) => P.crop(P.selout(b, LINE[0], LINE[1]), 1, 1, b.w, b.h);
const W = [240, 236, 228], CREAM = [250, 236, 200];

const ICONS = {
  CleanLaundry() {   // folded shirts, blue on white
    const b = new P.Buf(T, T), blue = ramp(3, 210, 0.5, [0.45, 0.75]);
    b.rect(2, 9, 14, 14, W); b.rect(2, 9, 14, 10, CREAM);
    b.rect(3, 4, 13, 9, blue[1]); b.rect(3, 4, 13, 5, blue[2]); b.rect(7, 4, 9, 6, blue[0]);
    return finish(b);
  },
  DirtyLaundry() {   // basket with crumpled clothes
    const b = new P.Buf(T, T), wood = ramp(3, 30, 0.45, [0.3, 0.55]), cloth = ramp(2, 40, 0.15, [0.45, 0.6]);
    b.blob(6, 6, 3, cloth[1]); b.blob(10, 6, 3, [150, 120, 160]); b.blob(8, 5, 2, cloth[0]);
    b.rect(2, 8, 14, 14, wood[1]); b.rect(2, 8, 14, 9, wood[2]);
    for (let x = 3; x < 14; x += 3) b.rect(x, 9, x + 1, 14, wood[0]);
    return finish(b);
  },
  Coffee() {         // paper cup with lid and sleeve
    const b = new P.Buf(T, T), brown = ramp(3, 25, 0.45, [0.25, 0.5]);
    b.rect(5, 4, 11, 14, W); b.rect(4, 3, 12, 5, brown[0]); b.rect(5, 2, 11, 3, brown[0]);
    b.rect(5, 8, 11, 11, brown[2]); b.rect(10, 5, 11, 14, [210, 205, 200]);
    return finish(b);
  },
  CottonCandy() {    // pink cloud on a stick
    const b = new P.Buf(T, T), pink = ramp(3, 330, 0.6, [0.7, 0.9]);
    b.rect(7, 9, 9, 15, [220, 200, 160]);
    b.blob(8, 6, 5, pink[0]); b.blob(7, 5, 4, pink[1]); b.blob(6, 4, 2, pink[2]);
    return finish(b);
  },
  Egg() {            // two eggs in a carton
    const b = new P.Buf(T, T), card = ramp(2, 40, 0.25, [0.6, 0.75]);
    b.rect(2, 9, 14, 14, card[0]); b.rect(2, 9, 14, 10, card[1]);
    b.blob(5.5, 8, 2.5, CREAM, 1, 0, 1.3); b.blob(10.5, 8, 2.5, CREAM, 1, 0, 1.3);
    b.pset(4, 6, W); b.pset(9, 6, W);
    return finish(b);
  },
  Fertilizer() {     // green bag with a leaf
    const b = new P.Buf(T, T), green = ramp(3, 110, 0.45, [0.3, 0.55]);
    b.rect(4, 3, 12, 14, [215, 200, 160]); b.rect(4, 3, 12, 4, [180, 165, 130]);
    b.rect(5, 7, 11, 12, green[1]); b.blob(8, 9, 2, green[2]); b.rect(8, 9, 9, 12, green[0]);
    return finish(b);
  },
  Flowers() {        // small bouquet in paper
    const b = new P.Buf(T, T), stem = ramp(2, 110, 0.45, [0.3, 0.45]);
    b.rect(7, 8, 9, 14, stem[1]);
    b.blob(5, 5, 2, [230, 90, 120]); b.blob(10, 5, 2, [250, 200, 70]); b.blob(8, 3, 2, [200, 120, 220]);
    for (let y = 9; y < 15; y++) b.rect(8 - (15 - y) / 2, y, 8 + (15 - y) / 2 + 1, y + 1, [235, 225, 240]);
    return finish(b);
  },
  RingoAme() {       // candy apple on a stick
    const b = new P.Buf(T, T), red = ramp(3, 355, 0.75, [0.35, 0.6]);
    b.rect(7, 1, 9, 6, [220, 200, 160]);
    b.blob(8, 9, 5, red[0]); b.blob(7, 8, 4, red[1]); b.rect(5, 6, 7, 8, red[2]);
    return finish(b);
  },
  Takoyaki() {       // boat tray with four balls
    const b = new P.Buf(T, T), ball = ramp(3, 30, 0.55, [0.35, 0.6]);
    b.rect(1, 10, 15, 14, [200, 170, 120]); b.rect(2, 14, 14, 15, [170, 140, 95]);
    for (const x of [4, 8, 12]) { b.blob(x, 8, 2.5, ball[1]); b.blob(x - 0.5, 7.5, 1.2, ball[2]); }
    b.rect(3, 6, 13, 7, [70, 40, 30]); b.pset(6, 5, [120, 180, 90]); b.pset(10, 5, [120, 180, 90]);
    return finish(b);
  },
  Wallet() {         // brown wallet with a clasp
    const b = new P.Buf(T, T), leather = ramp(3, 22, 0.45, [0.22, 0.45]);
    b.rect(2, 4, 14, 12, leather[1]); b.rect(2, 4, 14, 5, leather[2]); b.rect(2, 8, 14, 9, leather[0]);
    b.rect(11, 7, 13, 10, [220, 190, 90]);
    return finish(b);
  },
  Ohagi() {          // three bean-paste rice balls on a small plate
    const b = new P.Buf(T, T), bean = ramp(3, 350, 0.35, [0.2, 0.38]);
    b.rect(1, 11, 15, 14, W); b.rect(2, 14, 14, 15, [200, 195, 190]);
    for (const x of [4, 8, 12]) { b.blob(x, 9, 2.6, bean[1], 1, 0, 1.2); b.blob(x - 0.7, 8, 1, bean[2]); }
    return finish(b);
  },
  Omamori() {        // red charm bag with a knot
    const b = new P.Buf(T, T), red = ramp(3, 355, 0.7, [0.35, 0.6]);
    b.rect(5, 5, 11, 14, red[1]); b.rect(5, 5, 6, 14, red[2]); b.rect(6, 7, 10, 12, [235, 200, 90]);
    b.rect(7, 2, 9, 5, [250, 220, 120]); b.rect(6, 1, 10, 2, [250, 220, 120]);
    return finish(b);
  },
  Yakisoba() {       // clear pack with brown noodles and red ginger
    const b = new P.Buf(T, T), nood = ramp(3, 30, 0.5, [0.35, 0.55]);
    b.rect(1, 6, 15, 14, [235, 235, 235]); b.rect(2, 7, 14, 13, nood[1]);
    for (let x = 2; x < 14; x += 2) b.rect(x, 8 + (x % 4 ? 1 : 0), x + 1, 12, nood[2]);
    b.rect(9, 7, 12, 9, [220, 60, 70]); b.rect(3, 10, 5, 11, [120, 180, 90]);
    return finish(b);
  },
};

if (require.main === module && process.argv[2] === "export") {
  const out = path.join(__dirname, "../../Assets/Art/Items");
  let n = 0;
  for (const [id, make] of Object.entries(ICONS)) {
    const file = path.join(out, "Item_" + id + ".png");
    if (fs.existsSync(file)) continue;   // never over real art
    P.save(make().scaled(OUT), file); n++;
  }
  console.log("exported", n, "item icons to", out);
} else if (require.main === module) {
  P.save(P.sheet(Object.entries(ICONS).map(([k, f]) => ({ buf: f(), label: k, scale: 6 })), { cols: 6, gap: 10 }),
         path.join(__dirname, "preview_item_icons.png"));
  console.log("item icon preview written");
}
