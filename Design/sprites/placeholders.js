// Temporary placeholder sprites for Otsukai (16 px per tile, 3/4 top-down view, light from the top left).
// Road worker (1x2). Player + family (Dad, Mom, GrandMother, Sibling, Pet), tree, sakura and forest tree (2x3), picnic sheet (2x2), outdoor bench (2x1), loose dog (1x1), road barrier (1x1), umbrella stand (1x1.5), six townspeople incl. Neighbor (1x2).
// Run: node Design/sprites/placeholders.js          -> preview_placeholders.png (review sheet)
//      node Design/sprites/placeholders.js export   -> PNGs in Assets/Art/TempSprites/
const fs = require("fs");
const path = require("path");
const P = require(path.join(__dirname, "../../.claude/skills/codixel/core/pixel.js"));

const T = 16;   // drawing grid; saved at 32 px per tile (2x2 per drawn pixel, sprite import PPU 32)
const OUT = 2;
const ramp = (n, hue, sat, light, shift = 20) => P.hueRamp(n, { hue, sat, shift, light });

const LEAF = ramp(4, 110, 0.45, [0.18, 0.55], 40);
const BARK = ramp(3, 25, 0.4, [0.18, 0.38], 20);
const WOOD = ramp(3, 28, 0.45, [0.28, 0.52], 20);
const IRON = ramp(2, 220, 0.1, [0.2, 0.32], 10);
const SKIN = ramp(3, 25, 0.45, [0.55, 0.78], 15);
const LINE = [[70, 60, 70], [35, 30, 40]]; // outline: lit side, shaded side
// selout grows the buffer by 1 px per side; crop back so the sprite keeps its tile size
const finish = (b, lit = LINE[0], shade = LINE[1]) => { const o = P.crop(P.selout(b, lit, shade), 1, 1, b.w, b.h); o.wall = b.wall; return o; };

// Round leafy tree: trunk at the bottom centre, crown lit from the top left. 2 x 3 tiles
function tree(leaf = LEAF) {
  const LEAF = leaf, W = 2 * T, H = 3 * T, b = new P.Buf(W, H);
  b.rect(13, 30, 19, H - 3, BARK[1]); b.rect(13, 30, 14, H - 3, BARK[2]); b.rect(18, 30, 19, H - 3, BARK[0]);
  b.rect(12, H - 4, 20, H - 2, BARK[0]);                       // roots
  const clumps = [[16, 17, 13], [9, 21, 8], [23, 21, 8], [12, 11, 8], [20, 10, 8]];
  for (const [x, y, r] of clumps) b.blob(x, y, r, LEAF[0]);
  for (const [x, y, r] of clumps) b.blob(x - 1, y - 1, r - 2, LEAF[1]);
  for (const [x, y, r] of clumps) b.blob(x - 2, y - 3, r - 5, LEAF[2]);
  b.blob(10, 8, 2.5, LEAF[3]); b.blob(17, 6, 2, LEAF[3]);    // highlights
  b.wall = 8;                                                   // only the trunk blocks
  return finish(b, LEAF[1], LEAF[0]);
}

// Cherry tree in bloom (hanami): the round tree with a pink crown. 2 x 3 tiles
const sakura = () => tree(ramp(4, 345, 0.55, [0.55, 0.9], 15));

// Hill forest tree (castle hill, not walkable): dark cedar, stacked triangles. 2 x 3 tiles
function forestTree() {
  const W = 2 * T, H = 3 * T, b = new P.Buf(W, H), dark = ramp(4, 140, 0.35, [0.12, 0.38], 30);
  b.rect(14, H - 10, 18, H - 3, BARK[1]); b.rect(14, H - 10, 15, H - 3, BARK[2]);
  for (const [top, half, bottom] of [[2, 6, 16], [10, 10, 28], [20, 13, H - 9]]) {
    for (let y = top; y < bottom; y++) {
      const w = Math.round(half * (y - top + 1) / (bottom - top));
      b.rect(16 - w, y, 16 + w, y + 1, dark[1]);
      b.rect(16 - w, y, 16 - Math.max(0, w - 3), y + 1, dark[2]);   // lit left edge
      b.rect(16 + Math.max(0, w - 2), y, 16 + w, y + 1, dark[0]);
    }
  }
  b.wall = 8;
  return finish(b, dark[1], dark[0]);
}

// Picnic sheet (hanami): blue and white check with a bento box and two cups, seen from above. 2 x 2 tiles
function picnicSheet() {
  const W = 2 * T, H = 2 * T, b = new P.Buf(W, H), blue = ramp(2, 210, 0.55, [0.42, 0.6]), white = [235, 235, 228];
  for (let y = 6; y < H - 2; y++) for (let x = 1; x < W - 1; x++)
    b.pset(x, y, (Math.floor(x / 5) + Math.floor(y / 5)) % 2 ? blue[1] : white);
  b.rect(1, H - 2, W - 1, H - 1, blue[0]);                                   // front edge
  const box = ramp(3, 10, 0.6, [0.3, 0.55]); b.rect(9, 12, 19, 19, box[1]); b.rect(9, 12, 19, 13, box[2]); b.rect(9, 18, 19, 19, box[0]);
  for (const x of [22, 26]) { b.rect(x, 14, x + 3, 18, [220, 220, 210]); b.rect(x, 14, x + 3, 15, [150, 200, 120]); }
  b.wall = 0;
  return b;
}

// Park bench: wooden slats on iron legs, seen from the front. 2 x 1 tiles
function bench() {
  const W = 2 * T, H = T, b = new P.Buf(W, H);
  b.rect(2, 1, W - 2, 6, WOOD[1]); b.rect(2, 1, W - 2, 2, WOOD[2]); b.rect(2, 3, W - 2, 4, WOOD[0]); // backrest
  b.rect(1, 8, W - 1, 11, WOOD[2]); b.rect(1, 11, W - 1, 12, WOOD[0]);                                  // seat
  for (const x of [3, W - 5]) { b.rect(x, 6, x + 2, 8, IRON[1]); b.rect(x, 12, x + 2, H - 1, IRON[0]); }
  b.wall = 6;
  return b;
}

// Loose dog: small brown shiba-like dog, side view facing left. 1 x 1 tile
// fur: ramp of 3; collar: optional color (the family pet wears one)
function dog(fur = ramp(3, 30, 0.55, [0.3, 0.62], 20), collar) {
  const b = new P.Buf(T, T), cream = [235, 220, 190];
  b.rect(5, 7, 13, 11, fur[1]); b.rect(5, 7, 13, 8, fur[2]);   // body
  b.rect(6, 10, 11, 11, cream);                                  // belly
  for (const x of [5, 7, 10, 12]) b.rect(x, 11, x + 1, 14, x < 9 ? fur[1] : fur[0]); // legs
  b.rect(1, 4, 6, 9, fur[1]); b.rect(1, 4, 6, 5, fur[2]);       // head
  b.rect(0, 7, 3, 9, cream); b.pset(0, 7, [30, 20, 20]);         // muzzle + nose
  b.rect(2, 2, 3, 4, fur[1]); b.rect(4, 2, 5, 4, fur[0]);        // ears
  b.pset(3, 5, [20, 15, 15]);                                    // eye
  b.rect(13, 4, 14, 7, fur[2]); b.rect(12, 3, 14, 4, fur[2]);    // curled tail
  if (collar) b.rect(5, 6, 6, 9, collar);
  b.wall = 8;
  return finish(b, fur[1], fur[0]);
}

// Road works barrier (Japanese style): red/white striped board on grey legs, yellow lamp on top. 1 x 1 tile,
// repeated once per closed tile by Otsukai > Town > Place Road Works.
function roadBarrier() {
  const b = new P.Buf(T, T), red = [205, 50, 50], white = [240, 236, 230], leg = IRON;
  b.rect(2, 7, 4, 15, leg[1]); b.rect(12, 7, 14, 15, leg[0]);              // legs
  b.rect(1, 14, 5, 16, leg[0]); b.rect(11, 14, 15, 16, leg[0]);            // feet
  for (let y = 5; y < 10; y++) for (let x = 0; x < 16; x++) b.pset(x, y, ((x + y) >> 2) % 2 ? red : white); // board
  b.rect(0, 10, 16, 11, [120, 30, 30]);                                     // board edge
  b.rect(6, 1, 10, 5, [250, 205, 60]); b.rect(6, 1, 8, 2, [255, 240, 150]); // lamp
  b.wall = 16;
  return finish(b);
}

// Umbrella stand by the front door at home: grey bucket with two umbrella handles. 1 x 1.5 tiles
function umbrellaStand() {
  const b = new P.Buf(T, 24), pot = ramp(3, 210, 0.12, [0.35, 0.6], 10);
  const blue = ramp(3, 215, 0.55, [0.3, 0.55]), red = ramp(3, 355, 0.55, [0.32, 0.55]);
  b.rect(5, 2, 7, 13, blue[1]); b.rect(4, 1, 7, 3, blue[2]); b.rect(3, 2, 4, 4, blue[1]);      // umbrella 1, hooked handle
  b.rect(9, 4, 11, 13, red[1]); b.rect(9, 3, 12, 5, red[2]); b.rect(12, 4, 13, 6, red[1]);    // umbrella 2
  b.rect(3, 12, 13, 23, pot[1]); b.rect(3, 12, 5, 23, pot[2]); b.rect(11, 12, 13, 23, pot[0]); // bucket
  b.rect(3, 12, 13, 13, pot[2]); b.rect(3, 22, 13, 23, pot[0]);
  b.wall = 12;
  return finish(b);
}

// Dropped money (incident DroppedMoney): a brown paper envelope with a red yen mark, lying on the road. 1 x 1 tile
function droppedMoney() {
  const b = new P.Buf(T, T), paper = ramp(3, 35, 0.45, [0.45, 0.72], 10), red = [200, 45, 45];
  b.rect(2, 8, 14, 15, paper[1]); b.rect(2, 8, 14, 9, paper[2]); b.rect(2, 14, 14, 15, paper[0]);   // envelope
  for (let i = 0; i < 6; i++) { b.pset(2 + i, 9 + (i >> 1), paper[0]); b.pset(13 - i, 9 + (i >> 1), paper[0]); } // flap
  b.rect(7, 11, 10, 14, red); b.pset(7, 11, paper[1]); b.pset(9, 11, paper[1]);                     // yen mark
  b.wall = 0;
  return finish(b, paper[1], paper[0]);
}

// Plaza fountain: round stone basin with water and a centre spout. 3 x 2 tiles
function fountain() {
  const W = 3 * T, H = 2 * T, b = new P.Buf(W, H), stone = ramp(3, 30, 0.08, [0.45, 0.75], 10), water = ramp(3, 200, 0.55, [0.45, 0.75]);
  b.rect(2, 12, W - 2, H - 2, stone[1]); b.rect(2, 12, W - 2, 14, stone[2]); b.rect(2, H - 4, W - 2, H - 2, stone[0]); // basin rim
  b.rect(5, 14, W - 5, H - 6, water[1]); for (const x of [10, 22, 34]) b.rect(x, 18, x + 4, 19, water[2]);       // water + ripples
  b.rect(21, 4, 27, 16, stone[1]); b.rect(21, 4, 23, 16, stone[2]);                                              // spout column
  b.rect(19, 0, 29, 4, water[2]); b.rect(17, 3, 19, 8, water[1]); b.rect(29, 3, 31, 8, water[1]);                // spray
  b.wall = 20;
  return finish(b, stone[1], stone[0]);
}

// Vending machine (jidouhanbaiki): white body, lit drink rows, coin slot. 1 x 2 tiles
function vendingMachine() {
  const b = new P.Buf(T, 2 * T), body = ramp(3, 210, 0.1, [0.6, 0.92], 10), cans = [[200, 50, 50], [60, 120, 200], [240, 200, 60], [70, 160, 90]];
  b.rect(1, 2, 15, 31, body[1]); b.rect(1, 2, 3, 31, body[2]); b.rect(13, 2, 15, 31, body[0]);
  b.rect(3, 4, 13, 16, [200, 225, 240]);                                                                           // lit window
  for (let row = 0; row < 3; row++) for (let i = 0; i < 4; i++) b.rect(4 + i * 2 + (i > 1 ? 1 : 0), 5 + row * 4, 5 + i * 2 + (i > 1 ? 1 : 0), 7 + row * 4, cans[(i + row) % 4]);
  b.rect(10, 19, 12, 22, IRON[0]);                                                                                 // coin slot
  b.rect(3, 25, 13, 28, IRON[0]); b.rect(1, 31, 15, 32, IRON[0]);                                                  // pickup flap, base
  b.wall = 32;
  return finish(b, body[1], body[0]);
}

// Bicycle rack with two parked bicycles, side view. 2 x 1 tiles
function bikeRack() {
  const W = 2 * T, b = new P.Buf(W, T), frames = [ramp(3, 210, 0.5, [0.35, 0.6]), ramp(3, 120, 0.4, [0.35, 0.6])];
  b.rect(0, 13, W, 15, IRON[1]);                                                                                   // rail
  frames.forEach((f, i) => {
    const x = 2 + i * 15;
    for (const wx of [x, x + 9]) { b.rect(wx, 8, wx + 6, 9, IRON[0]); b.rect(wx, 13, wx + 6, 14, IRON[0]); b.rect(wx, 9, wx + 1, 13, IRON[0]); b.rect(wx + 5, 9, wx + 6, 13, IRON[0]); b.pset(wx + 3, 11, IRON[1]); } // wheels (rings)
    b.rect(x + 3, 6, x + 11, 8, f[1]); b.rect(x + 2, 4, x + 4, 6, IRON[0]); b.rect(x + 10, 3, x + 13, 5, f[2]);         // frame, seat, handlebar
  });
  b.wall = 4;
  return finish(b);
}

// Taxi waiting at the station: dark green sedan with a roof sign, side view. 2.5 x 1.5 tiles
function taxi() {
  const W = 40, H = 24, b = new P.Buf(W, H), body = ramp(3, 150, 0.45, [0.22, 0.42]), glass = [150, 190, 210];
  b.rect(1, 11, W - 1, 20, body[1]); b.rect(1, 11, W - 1, 12, body[2]); b.rect(1, 19, W - 1, 20, body[0]);       // lower body
  b.rect(9, 4, 31, 11, body[1]); b.rect(11, 5, 19, 10, glass); b.rect(21, 5, 29, 10, glass);                       // cabin + windows
  b.rect(17, 1, 23, 4, [240, 210, 80]);                                                                            // roof sign
  b.rect(1, 13, 3, 15, [250, 240, 180]); b.rect(W - 3, 13, W - 1, 15, [210, 60, 60]);                             // lights
  for (const x of [6, 28]) { b.rect(x, 17, x + 7, 24, IRON[0]); b.rect(x + 2, 19, x + 5, 22, IRON[1]); }          // wheels
  b.wall = 24;
  return finish(b, body[1], body[0]);
}

// Stone lantern (tourou) at the temple: base, post, light box, roof. 1 x 2 tiles
function lantern() {
  const b = new P.Buf(T, 2 * T), stone = ramp(3, 40, 0.06, [0.4, 0.7], 10);
  b.rect(3, 27, 13, 32, stone[1]); b.rect(3, 27, 13, 28, stone[2]);   // base
  b.rect(6, 15, 10, 27, stone[1]); b.rect(6, 15, 7, 27, stone[2]);    // post
  b.rect(3, 9, 13, 15, stone[1]); b.rect(6, 10, 10, 13, [250, 220, 140]); // light box
  b.rect(1, 6, 15, 9, stone[0]); b.rect(3, 4, 13, 6, stone[1]); b.rect(7, 1, 9, 4, stone[2]); // roof + knob
  b.wall = 32;
  return finish(b, stone[1], stone[0]);
}

// Ball net (baseball field fence): green mesh on a grey post, one segment per tile, repeated in a row. 1 x 2 tiles
function net() {
  const b = new P.Buf(T, 2 * T), mesh = [70, 130, 80], post = IRON;
  for (let y = 2; y < 2 * T; y++) for (let x = 0; x < T; x++) if ((x + y) % 4 === 0 || (x - y + 64) % 4 === 0) b.pset(x, y, mesh);
  b.rect(0, 0, T, 2, mesh);                                   // top rope
  b.rect(0, 0, 2, 2 * T, post[0]); b.rect(0, 0, 1, 2 * T, post[1]); // post on the left edge
  b.wall = 2 * T;
  return b;
}

// Cat sitting, front view: calico (white, orange and black patches), tail curled at the side. 1 x 1 tile
function cat() {
  const b = new P.Buf(T, T), white = [240, 236, 228], orange = [220, 140, 60], black = [45, 40, 40], pink = [230, 150, 160];
  b.rect(4, 8, 12, 16, white); b.rect(4, 8, 7, 12, orange); b.rect(9, 12, 12, 16, black);   // body with patches
  b.rect(4, 2, 12, 9, white); b.rect(4, 2, 8, 5, orange); b.rect(9, 2, 12, 4, black);       // head
  b.rect(4, 0, 6, 2, orange); b.rect(10, 0, 12, 2, black);                                    // ears
  b.pset(6, 5, black); b.pset(9, 5, black); b.pset(7, 7, pink); b.pset(8, 7, pink);           // eyes, nose
  b.rect(12, 12, 15, 14, orange); b.rect(14, 10, 15, 12, orange);                             // tail
  b.rect(5, 15, 7, 16, white); b.rect(9, 15, 11, 16, white);                                  // paws
  b.wall = 0;
  return finish(b, white, [150, 140, 130]);
}

// Townsperson, front view. 1 x 2 tiles. Feet at the bottom.
// hair, top and bottom are ramps; extras draws role details on top.
function person({ hair, top, bottom, hairStyle = "short", extras }) {
  const b = new P.Buf(T, 2 * T);
  // legs / skirt
  if (bottom.skirt) { b.rect(4, 21, 12, 27, bottom[1]); b.rect(4, 21, 5, 27, bottom[2]); b.rect(5, 27, 7, 30, SKIN[1]); b.rect(9, 27, 11, 30, SKIN[1]); }
  else { b.rect(5, 21, 8, 30, bottom[1]); b.rect(8, 21, 11, 30, bottom[0]); b.rect(5, 21, 6, 30, bottom[2]); }
  b.rect(4, 29, 8, 31, [45, 35, 35]); b.rect(8, 29, 12, 31, [45, 35, 35]);   // shoes
  // body + arms
  b.rect(4, 13, 12, 22, top[1]); b.rect(4, 13, 6, 22, top[2]); b.rect(11, 13, 12, 22, top[0]);
  b.rect(2, 14, 4, 21, top[1]); b.rect(12, 14, 14, 21, top[0]);
  b.rect(2, 21, 4, 23, SKIN[1]); b.rect(12, 21, 14, 23, SKIN[0]);           // hands
  b.rect(7, 12, 9, 13, SKIN[0]);                                            // neck
  // head
  b.rect(4, 4, 12, 12, SKIN[1]); b.rect(4, 4, 6, 12, SKIN[2]); b.rect(11, 5, 12, 12, SKIN[0]);
  b.pset(6, 8, [30, 25, 30]); b.pset(9, 8, [30, 25, 30]);                   // eyes
  b.rect(3, 2, 13, 5, hair[1]); b.rect(3, 2, 8, 3, hair[2]);                // hair top
  if (hairStyle === "long") { b.rect(3, 5, 4, 14, hair[1]); b.rect(12, 5, 13, 14, hair[0]); }
  else if (hairStyle === "bun") { b.rect(3, 5, 4, 8, hair[1]); b.rect(12, 5, 13, 8, hair[0]); b.blob(8, 1.5, 2.5, hair[1]); }
  else if (hairStyle === "bald") { b.rect(3, 2, 13, 5, SKIN[1]); b.rect(3, 4, 4, 8, hair[1]); b.rect(12, 4, 13, 8, hair[0]); }
  else { b.rect(3, 5, 4, 8, hair[1]); b.rect(12, 5, 13, 8, hair[0]); }
  if (extras) extras(b);
  b.wall = 30;
  return finish(b);
}

// Child, front view: same big head as adults, shorter body and legs, so the head starts 6 px lower. 1 x 2 tiles.
function kid({ hair, top, bottom, hairStyle = "short", extras }) {
  const b = new P.Buf(T, 2 * T);
  if (bottom.skirt) { b.rect(4, 22, 12, 26, bottom[1]); b.rect(4, 22, 5, 26, bottom[2]); }
  else { b.rect(5, 22, 8, 26, bottom[1]); b.rect(8, 22, 11, 26, bottom[0]); b.rect(5, 22, 6, 26, bottom[2]); }
  b.rect(5, 26, 7, 29, SKIN[1]); b.rect(9, 26, 11, 29, SKIN[0]);           // bare legs
  b.rect(4, 29, 8, 31, [45, 35, 35]); b.rect(8, 29, 12, 31, [45, 35, 35]);   // shoes
  b.rect(4, 18, 12, 23, top[1]); b.rect(4, 18, 6, 23, top[2]); b.rect(11, 18, 12, 23, top[0]);
  b.rect(3, 19, 4, 23, top[1]); b.rect(12, 19, 13, 23, top[0]);
  b.rect(3, 23, 4, 24, SKIN[1]); b.rect(12, 23, 13, 24, SKIN[0]);           // hands
  b.rect(4, 9, 12, 18, SKIN[1]); b.rect(4, 9, 6, 18, SKIN[2]); b.rect(11, 10, 12, 18, SKIN[0]);
  b.pset(6, 13, [30, 25, 30]); b.pset(9, 13, [30, 25, 30]);                 // eyes
  b.rect(3, 7, 13, 10, hair[1]); b.rect(3, 7, 8, 8, hair[2]);
  if (hairStyle === "twintails") { b.rect(3, 10, 4, 13, hair[1]); b.rect(12, 10, 13, 13, hair[0]); b.rect(1, 9, 3, 15, hair[1]); b.rect(13, 9, 15, 15, hair[0]); }
  else if (hairStyle === "bob") { b.rect(3, 10, 5, 16, hair[1]); b.rect(11, 10, 13, 16, hair[0]); b.rect(4, 9, 12, 11, hair[1]); }
  else if (hairStyle === "sidetail") { b.rect(3, 10, 4, 13, hair[1]); b.rect(12, 10, 13, 13, hair[0]); b.rect(13, 8, 15, 10, [230, 90, 120]); b.rect(13, 10, 15, 17, hair[1]); b.rect(14, 17, 15, 19, hair[0]); }
  else if (hairStyle === "bangs") { b.rect(3, 10, 4, 15, hair[1]); b.rect(12, 10, 13, 15, hair[0]); b.rect(4, 10, 12, 12, hair[1]); b.rect(6, 11, 7, 12, SKIN[1]); b.rect(9, 11, 10, 12, SKIN[1]); }
  else { b.rect(3, 10, 4, 13, hair[1]); b.rect(12, 10, 13, 13, hair[0]); }
  if (extras) extras(b);
  b.wall = 30;
  return finish(b);
}

const FAMILY = {
  // player (boy): older child, red T-shirt, shorts, blue cap (the cap is the silhouette mark)
  Player: () => person({
    hair: ramp(3, 20, 0.3, [0.1, 0.25]),
    top: ramp(3, 2, 0.6, [0.35, 0.6]), bottom: ramp(3, 215, 0.35, [0.25, 0.42]),
    extras: b => { const cap = ramp(3, 215, 0.6, [0.3, 0.55]); b.rect(3, 1, 13, 4, cap[1]); b.rect(3, 1, 8, 2, cap[2]); b.rect(3, 4, 14, 5, cap[0]);
                   b.rect(5, 25, 11, 29, SKIN[1]); b.rect(8, 25, 9, 29, [0, 0, 0, 0]); },
  }),
  // mom: long hair, green apron over a cream sweater
  Mom: () => person({
    hair: ramp(3, 20, 0.35, [0.12, 0.28]), hairStyle: "long",
    top: ramp(3, 40, 0.3, [0.6, 0.82]), bottom: Object.assign(ramp(3, 25, 0.3, [0.35, 0.5]), { skirt: true }),
    extras: b => { const a = ramp(3, 150, 0.4, [0.4, 0.62]); b.rect(5, 15, 11, 27, a[1]); b.rect(5, 15, 11, 16, a[2]); },
  }),
  // grandmother: white bun, purple cardigan, long dark skirt
  GrandMother: () => person({
    hair: ramp(3, 0, 0, [0.7, 0.92]), hairStyle: "bun",
    top: ramp(3, 290, 0.3, [0.35, 0.58]), bottom: Object.assign(ramp(3, 230, 0.15, [0.22, 0.36]), { skirt: true }),
    extras: b => { b.rect(4, 26, 12, 29, ramp(3, 230, 0.15, [0.22, 0.36])[1]); },
  }),
  // dad: short hair, glasses, light blue shirt with rolled sleeves, grey slacks, belt
  Dad: () => person({
    hair: ramp(3, 20, 0.2, [0.1, 0.24]),
    top: ramp(3, 205, 0.3, [0.5, 0.78]), bottom: ramp(3, 220, 0.08, [0.3, 0.46]),
    extras: b => { b.rect(5, 8, 11, 9, [50, 45, 50]); b.pset(6, 8, [200, 220, 240]); b.pset(9, 8, [200, 220, 240]);
                   b.rect(4, 21, 12, 22, [60, 45, 35]); b.rect(2, 18, 4, 21, SKIN[1]); b.rect(12, 18, 14, 21, SKIN[0]); },
  }),
  // little sister (option C picked 2026-12-08; to be revised in the visual phase)
  // short hair with bangs, light green hoodie, red skirt
  Sibling: () => kid({
    hair: ramp(3, 15, 0.3, [0.1, 0.24]), hairStyle: "bangs",
    top: ramp(3, 135, 0.35, [0.5, 0.75]), bottom: Object.assign(ramp(3, 0, 0.5, [0.35, 0.55]), { skirt: true }),
    extras: b => { const h = ramp(3, 135, 0.35, [0.5, 0.75]); b.rect(3, 16, 13, 18, h[0]); b.pset(7, 20, [250, 250, 250]); b.pset(8, 20, [250, 250, 250]); },
  }),
};

const PEOPLE = {
  // housewife, pink apron over a light blouse
  Suzuki: () => person({
    hair: ramp(3, 20, 0.35, [0.15, 0.3]), hairStyle: "bun",
    top: ramp(3, 200, 0.15, [0.6, 0.85]), bottom: Object.assign(ramp(3, 230, 0.25, [0.3, 0.5]), { skirt: true }),
    extras: b => { const a = ramp(3, 340, 0.55, [0.55, 0.8]); b.rect(5, 15, 11, 26, a[1]); b.rect(5, 15, 11, 16, a[2]); b.rect(7, 18, 9, 20, a[0]); },
  }),
  // office worker, navy suit, white shirt, red tie
  Tanaka: () => person({
    hair: ramp(3, 220, 0.1, [0.1, 0.22]),
    top: ramp(3, 220, 0.4, [0.18, 0.38]), bottom: ramp(3, 220, 0.4, [0.15, 0.32]),
    extras: b => { b.rect(7, 13, 9, 17, [235, 235, 235]); b.rect(7, 14, 9, 18, [190, 40, 50]); b.rect(13, 19, 15, 23, [60, 40, 30]); },
  }),
  // retiree, bald with grey sides, green cardigan, cane
  Kimura: () => person({
    hair: ramp(3, 0, 0, [0.6, 0.85]), hairStyle: "bald",
    top: ramp(3, 120, 0.3, [0.28, 0.5]), bottom: ramp(3, 30, 0.2, [0.35, 0.5]),
    extras: b => { b.rect(14, 18, 15, 31, WOOD[0]); b.rect(13, 18, 15, 19, WOOD[1]); },
  }),
  // librarian, long dark hair, yellow cardigan, glasses, book
  Yamada: () => person({
    hair: ramp(3, 15, 0.3, [0.1, 0.25]), hairStyle: "long",
    top: ramp(3, 48, 0.6, [0.5, 0.75]), bottom: Object.assign(ramp(3, 25, 0.3, [0.3, 0.45]), { skirt: true }),
    extras: b => { b.rect(5, 8, 11, 9, [60, 50, 60]); b.pset(6, 8, [200, 220, 240]); b.pset(9, 8, [200, 220, 240]); b.rect(2, 18, 5, 22, [70, 110, 170]); },
  }),
  // neighbor (older lady next door): grey hair under a straw sun hat, orange blouse, brown skirt, watering can
  Neighbor: () => person({
    hair: ramp(3, 0, 0, [0.55, 0.8]), hairStyle: "short",
    top: ramp(3, 25, 0.55, [0.45, 0.7]), bottom: Object.assign(ramp(3, 25, 0.3, [0.22, 0.36]), { skirt: true }),
    extras: b => { const hat = ramp(3, 45, 0.5, [0.5, 0.75]); b.rect(2, 3, 14, 5, hat[1]); b.rect(4, 1, 12, 3, hat[2]); b.rect(4, 3, 12, 4, [190, 60, 60]);
                   const can = ramp(3, 160, 0.3, [0.35, 0.55]); b.rect(12, 20, 16, 25, can[1]); b.rect(12, 20, 16, 21, can[2]); },
  }),
  // high-school student, gakuran (dark uniform with gold buttons), purple sports bag
  Ken: () => person({
    hair: ramp(3, 230, 0.15, [0.08, 0.2]),
    top: ramp(3, 240, 0.3, [0.12, 0.28]), bottom: ramp(3, 240, 0.3, [0.1, 0.24]),
    extras: b => { for (const y of [14, 16, 18]) b.pset(8, y, [220, 190, 80]); const bag = ramp(3, 275, 0.45, [0.3, 0.55]); b.rect(12, 16, 16, 21, bag[1]); b.rect(12, 16, 16, 17, bag[2]); },
  }),
};

// Road worker (road works incident): yellow helmet, orange safety vest with a reflective stripe, navy work clothes,
// red light baton in the right hand. 1 x 2 tiles
const roadWorker = () => person({
  hair: ramp(3, 20, 0.2, [0.1, 0.22]),
  top: ramp(3, 220, 0.35, [0.2, 0.36]), bottom: ramp(3, 220, 0.35, [0.18, 0.32]),
  extras: b => { const helm = ramp(3, 50, 0.85, [0.45, 0.7]); b.rect(3, 1, 13, 5, helm[1]); b.rect(3, 1, 8, 2, helm[2]); b.rect(2, 4, 14, 5, helm[0]);
                 const vest = ramp(3, 25, 0.9, [0.45, 0.65]); b.rect(4, 13, 12, 21, vest[1]); b.rect(4, 13, 6, 21, vest[2]);
                 b.rect(4, 17, 12, 18, [235, 235, 220]);                                        // reflective stripe
                 b.rect(13, 16, 15, 23, [230, 60, 50]); b.rect(13, 16, 15, 17, [255, 170, 150]); },   // light baton
});

// Baseball team kid out running (BaseballTeam obstacle): white uniform with a navy belt, navy cap with a brim,
// brown glove on the left hand. 1 x 2 tiles
const baseballKid = () => kid({
  hair: ramp(3, 20, 0.2, [0.1, 0.22]),
  top: ramp(3, 220, 0.05, [0.78, 0.95]), bottom: ramp(3, 220, 0.05, [0.75, 0.92]),
  extras: b => { const cap = ramp(3, 225, 0.5, [0.18, 0.35]); b.rect(3, 6, 13, 10, cap[1]); b.rect(3, 6, 8, 7, cap[2]); b.rect(2, 9, 10, 11, cap[0]);
                 b.rect(4, 22, 12, 23, ramp(3, 225, 0.5, [0.18, 0.35])[1]);                       // belt
                 b.rect(1, 21, 4, 25, [150, 95, 55]); b.rect(1, 21, 4, 22, [185, 130, 80]); },      // glove
});

// Tour guide leading the TourGroup obstacle: navy blazer, white cap, small red flag on a pole in the right hand.
// 1 x 2 tiles
const tourGuide = () => person({
  hair: ramp(3, 25, 0.3, [0.12, 0.26]), hairStyle: "bun",
  top: ramp(3, 225, 0.45, [0.2, 0.36]), bottom: ramp(3, 225, 0.3, [0.25, 0.4]),
  extras: b => { b.rect(3, 1, 13, 4, [240, 240, 235]); b.rect(3, 1, 8, 2, [255, 255, 250]); b.rect(2, 3, 11, 5, [220, 220, 215]);   // cap
                 b.rect(14, 0, 15, 22, [120, 90, 60]);                                                   // pole
                 b.rect(9, 0, 14, 5, [220, 50, 50]); b.rect(9, 0, 14, 1, [250, 120, 110]); b.rect(11, 2, 12, 3, [250, 250, 245]); },   // flag
});

// Long pipe carried by two road workers (PipeCarrier incident): grey steel pipe, lit on top, dark end openings. 3 x 1 tiles
function pipe() {
  const b = new P.Buf(3 * T, T), steel = ramp(3, 210, 0.08, [0.35, 0.72]);
  b.rect(1, 6, 3 * T - 1, 11, steel[1]); b.rect(1, 6, 3 * T - 1, 7, steel[2]); b.rect(1, 10, 3 * T - 1, 11, steel[0]);
  b.rect(0, 6, 2, 11, [40, 40, 45]); b.rect(3 * T - 2, 6, 3 * T, 11, [40, 40, 45]);   // openings
  b.wall = 0;
  return finish(b);
}

// One rolling orange (OrangeSpill incident): small round mandarin with a leaf, centred in the tile. 1 x 1 tile
function orange() {
  const b = new P.Buf(T, T), o = ramp(3, 30, 0.85, [0.42, 0.7]);
  b.blob(8, 9, 4, o[0]); b.blob(7.5, 8.5, 3.2, o[1]); b.blob(6.5, 7.5, 1.4, o[2]);
  b.rect(8, 4, 10, 5, [70, 140, 60]);
  b.wall = 0;
  return finish(b);
}

// Street obstacles (2026-12-10). Side view, facing right where it moves.
// Mamachari with a rider: basket in front, rider in a grey jacket. 2 x 2 tiles
function bicycle() {
  const b = new P.Buf(2 * T, 2 * T), frame = [190, 60, 70], tyre = [40, 40, 45], metal = [170, 170, 175];
  for (const cx of [7, 25]) { b.blob(cx, 26, 5, tyre); b.blob(cx, 26, 3.4, [0, 0, 0, 0]); b.pset(cx, 26, metal); }
  b.rect(7, 25, 25, 26, frame); b.rect(13, 18, 15, 26, frame); b.rect(13, 18, 24, 19, frame);   // frame
  b.rect(23, 15, 25, 25, metal); b.rect(22, 14, 28, 15, metal);                               // fork + bar
  b.rect(25, 16, 31, 20, [150, 110, 60]);                                                      // basket
  const jacket = ramp(3, 220, 0.1, [0.35, 0.6]);
  b.rect(11, 6, 19, 16, jacket[1]); b.rect(11, 6, 13, 16, jacket[2]); b.rect(19, 9, 24, 11, jacket[1]);   // body, arm
  b.rect(12, 16, 16, 22, [50, 55, 80]); b.rect(14, 20, 18, 24, [50, 55, 80]);                  // legs on the pedal
  b.rect(12, 0, 19, 6, SKIN[1]); b.rect(11, 0, 19, 2, [40, 30, 30]); b.pset(17, 3, [30, 25, 30]);   // head
  b.wall = 0;
  return finish(b);
}

// Small delivery / garbage truck seen from above, cab at the top. 2 x 4 tiles
function truck() {
  const b = new P.Buf(2 * T, 4 * T), body = ramp(3, 200, 0.15, [0.6, 0.88]), cab = ramp(3, 140, 0.45, [0.35, 0.55]);
  b.rect(2, 16, 30, 62, body[1]); b.rect(2, 16, 6, 62, body[2]); b.rect(26, 16, 30, 62, body[0]);   // cargo box
  b.rect(4, 22, 28, 23, body[0]); b.rect(4, 40, 28, 41, body[0]);
  b.rect(4, 2, 28, 16, cab[1]); b.rect(4, 2, 8, 16, cab[2]); b.rect(7, 4, 25, 9, [150, 200, 230]);  // cab + windscreen
  b.rect(10, 56, 22, 58, [240, 170, 40]);                                                     // reversing light
  b.wall = 0;
  return finish(b);
}

// Mikoshi (portable shrine): gold roof, red body, carrying poles. 2 x 2 tiles
function mikoshi() {
  const b = new P.Buf(2 * T, 2 * T), gold = ramp(3, 45, 0.75, [0.45, 0.75]), red = ramp(3, 0, 0.6, [0.3, 0.5]);
  b.rect(0, 20, 32, 22, [130, 90, 50]);                                         // poles
  b.rect(9, 10, 23, 20, red[1]); b.rect(9, 10, 12, 20, red[2]); b.rect(20, 10, 23, 20, red[0]);
  b.rect(5, 6, 27, 10, gold[1]); b.rect(5, 6, 16, 7, gold[2]); b.rect(8, 3, 24, 6, gold[1]);   // roof
  b.rect(14, 0, 18, 3, gold[2]);                                                 // phoenix
  b.rect(10, 22, 22, 26, gold[0]);                                               // base
  b.wall = 0;
  return finish(b);
}

// Puddle from uchimizu (water splashed on the street). 2 x 2 tiles
function puddle() {
  const b = new P.Buf(2 * T, 2 * T), w = ramp(3, 205, 0.45, [0.45, 0.78]);
  b.blob(16, 17, 11, w[0]); b.blob(12, 14, 6, w[1]); b.blob(22, 20, 5, w[1]); b.blob(10, 12, 2, w[2]); b.blob(21, 18, 1.5, w[2]);
  b.wall = 0;
  return b;   // no outline: it lies flat on the ground
}

// Crow, side view, wings spread, facing right. 1 x 1 tile
function crow() {
  const b = new P.Buf(T, T), k = ramp(3, 240, 0.15, [0.08, 0.28]);
  b.rect(4, 7, 12, 11, k[1]); b.rect(0, 4, 7, 8, k[0]); b.rect(9, 3, 14, 7, k[0]);   // body, wings
  b.rect(11, 6, 15, 9, k[1]); b.pset(13, 7, [230, 230, 230]); b.rect(15, 8, 16, 9, [60, 60, 60]);   // head, eye, beak
  b.rect(2, 10, 5, 12, k[1]);                                                     // tail
  b.wall = 0;
  return finish(b, k[2], k[0]);
}

// Night (2026-12-15). Rolling shutter over a closed shop door: grey slats, a dark bottom rail. 2 x 1.5 tiles
function shutter() {
  const b = new P.Buf(2 * T, 24), s = ramp(3, 210, 0.05, [0.45, 0.72]);
  b.rect(0, 0, 2 * T, 24, s[1]);
  for (let y = 1; y < 22; y += 3) b.rect(0, y, 2 * T, y + 1, s[0]);   // slats
  b.rect(0, 0, 2 * T, 2, s[2]); b.rect(0, 22, 2 * T, 24, [60, 60, 65]); // box at the top, bottom rail
  b.wall = 24;
  return finish(b, s[1], s[0]);
}

// Festival paper lantern (chochin): red, black top and bottom caps, a white band. 1 x 1 tile
function chochin() {
  const b = new P.Buf(T, T), r = ramp(3, 2, 0.75, [0.38, 0.66]);
  b.rect(7, 0, 9, 2, [40, 40, 40]);                                   // hanger
  b.blob(8, 8.5, 5.5, r[1]); b.blob(6.5, 7, 2.2, r[2]);
  b.rect(4, 7, 12, 9, [245, 235, 215]);                               // band
  b.rect(5, 2, 11, 4, [30, 30, 30]); b.rect(5, 13, 11, 15, [30, 30, 30]); // caps
  b.wall = 0;
  return finish(b, r[1], r[0]);
}

// Festival entrance pole (one each side of the street at both ends): red pole, a stack of lanterns. 1 x 3 tiles
function festivalPole() {
  const b = new P.Buf(T, 3 * T), red = ramp(3, 2, 0.7, [0.3, 0.55]), lamp = chochin();
  b.rect(7, 4, 9, 3 * T, red[1]); b.rect(7, 4, 8, 3 * T, red[2]);       // pole
  b.rect(3, 2, 13, 4, red[0]);                                          // cap
  const put = (y) => { for (let j = 0; j < lamp.h; j++) for (let i = 0; i < lamp.w; i++) { const c = lamp.px[j * lamp.w + i]; if (c >>> 24) b.pset(i, y + j, c); } };
  put(5); put(15); put(25);
  b.rect(5, 3 * T - 3, 11, 3 * T, [70, 50, 40]);                        // foot
  b.wall = 0;
  return finish(b, red[1], red[0]);
}

// Festival stall (yatai): striped red and white awning on two posts, wooden counter. 2 x 2 tiles
function yatai() {
  const b = new P.Buf(2 * T, 2 * T), wood = ramp(3, 28, 0.45, [0.3, 0.6]), red = [205, 50, 50], white = [240, 236, 230];
  for (let x = 0; x < 2 * T; x++) for (let y = 2; y < 10; y++) b.pset(x, y, (x >> 2) % 2 ? red : white);   // awning
  b.rect(0, 10, 2 * T, 11, [150, 35, 35]);
  b.rect(2, 11, 4, 22, wood[0]); b.rect(28, 11, 30, 22, wood[0]);      // posts
  b.rect(0, 20, 2 * T, 32, wood[1]); b.rect(0, 20, 2 * T, 22, wood[2]); // counter
  b.rect(8, 16, 12, 20, [250, 200, 80]); b.rect(18, 16, 22, 20, [240, 120, 90]); // goods on the counter
  b.wall = 32;
  return finish(b, wood[1], wood[0]);
}

const ALL = {
  ...Object.fromEntries(Object.entries(FAMILY).map(([k, f]) => [k === "Player" ? "Player" : "NPC_" + k, f])),
  NPC_Pet: () => dog(ramp(3, 40, 0.25, [0.55, 0.85], 15), [200, 40, 50]),
  Tree: () => tree(), Sakura: sakura, ForestTree: forestTree, PicnicSheet: picnicSheet, Bench: bench, Dog: dog, RoadBarrier: roadBarrier, UmbrellaStand: umbrellaStand, DroppedMoney: droppedMoney, RoadWorker: roadWorker, Pipe: pipe, Orange: orange, Bicycle: bicycle, BaseballKid: baseballKid, TourGuide: tourGuide, Truck: truck, Mikoshi: mikoshi, Puddle: puddle, Crow: crow,
  Fountain: fountain, VendingMachine: vendingMachine, BikeRack: bikeRack, Taxi: taxi, Lantern: lantern, Cat: cat, Net: net, Shutter: shutter, Chochin: chochin, Yatai: yatai, FestivalPole: festivalPole, ...Object.fromEntries(Object.entries(PEOPLE).map(([k, f]) => ["NPC_" + k, f])) };

module.exports = { P, T, OUT, ramp, finish, ALL };   // shared with item_icons.js

if (require.main === module && process.argv[2] === "export") {
  const out = path.join(__dirname, "../../Assets/Art/TempSprites");
  fs.mkdirSync(out, { recursive: true });
  for (const [key, make] of Object.entries(ALL)) P.save(make().scaled(OUT), path.join(out, "Temp_" + key + ".png"));
  console.log("exported", Object.keys(ALL).length, "placeholders to", out);
} else if (require.main === module && process.argv[2] === "money") {
  const ph = path.join(__dirname, "../../Assets/Art/Placeholders/Placeholders/");
  const road = P.load(ph + "Tile_Road_1x1.png"), scene = new P.Buf(6 * T, 3 * T);
  const put = (src, x, y) => { for (let j = 0; j < src.h; j++) for (let i = 0; i < src.w; i++) { const c = src.px[j * src.w + i]; if (c >>> 24) scene.pset(x + i, y + j, c); } };
  for (let ty = 0; ty < 3; ty++) for (let tx = 0; tx < 6; tx++) put(road, tx * T, ty * T);
  put(droppedMoney(), 2 * T, T); put(ALL.Player(), 4 * T, T - T);
  P.save(P.sheet([{ buf: droppedMoney(), label: "DroppedMoney", scale: 8 }, { buf: scene, label: "mock: on the road, player for scale", scale: 4 }], { cols: 2, gap: 10 }),
         path.join(__dirname, "preview_money.png"));
  console.log("money preview written");
} else if (require.main === module && process.argv[2] === "night") {
  P.save(P.sheet(["Shutter", "Chochin", "Yatai", "FestivalPole", "Player"].map(k => ({ buf: ALL[k](), label: k, scale: 6 })), { cols: 5, gap: 12 }),
         path.join(__dirname, "preview_night.png"));
  console.log("night preview written");
} else if (require.main === module && process.argv[2] === "decor") {
  const items = (process.argv[3] === "cat" ? ["Cat"] : process.argv[3] === "net" ? ["Net"] : ["Fountain", "Bench", "VendingMachine", "BikeRack", "Taxi", "Lantern"]).map(k => ({ buf: ALL[k](), label: k, scale: 6 }));
  items.push({ buf: ALL.Player(), label: "Player (scale)", scale: 6 });
  P.save(P.sheet(items, { cols: 7, gap: 12 }), path.join(__dirname, process.argv[3] ? "preview_" + process.argv[3] + ".png" : "preview_decor.png"));
  console.log("decor preview written");
} else if (require.main === module && process.argv[2] === "baseball") {
  // Mock: Kita-dori on top, outfield grass, dirt infield, ball net along the bottom, hedge + railway below
  const ph = path.join(__dirname, "../../Assets/Art/Placeholders/Placeholders/");
  const terrain = require(path.join(__dirname, "terrain.js")).TILES;
  const grass = P.load(ph + "Tile_Grass_1x1.png"), road = P.load(ph + "Tile_Road_1x1.png");
  const W = 18, H = 13, scene = new P.Buf(W * T, H * T);
  const put = (src, x, y) => { for (let j = 0; j < src.h; j++) for (let i = 0; i < src.w; i++) { const c = src.px[j * src.w + i]; if (c >>> 24) scene.pset(x + i, y + j, c); } };
  for (let ty = 0; ty < H; ty++) for (let tx = 0; tx < W; tx++)
    put(ty < 2 ? road : ty === 10 ? terrain.Hedge() : ty === 11 ? terrain.Track() : ty === 12 ? terrain.Gravel()
        : terrain.Field(), tx * T, ty * T);   // the whole ground is dirt
  for (let tx = 0; tx < W; tx++) put(net(), tx * T, 8 * T);           // net on the last outfield row, above the hedge
  for (const [x, y] of [[9, 4], [10, 6], [12, 5], [6, 5], [9, 7], [2, 4], [15, 4]]) put(ALL.NPC_Ken(), x * T, (y - 1) * T);
  put(bench(), 1 * T, 6 * T);
  P.save(P.sheet([{ buf: terrain.Field(), label: "Field", scale: 6 }, { buf: net(), label: "Net", scale: 6 },
                  { buf: scene, label: "mock: Kita-dori, dirt ground, ball net, hedge + railway", scale: 3 }], { cols: 3, gap: 10 }),
         path.join(__dirname, "preview_baseball.png"));
  console.log("baseball preview written");
} else if (require.main === module && process.argv[2] === "hanami") {
  // Mock: riverside path with cherry trees, picnic sheets on the grass, the castle hill forest behind
  const ph = path.join(__dirname, "../../Assets/Art/Placeholders/Placeholders/");
  const terrain = require(path.join(__dirname, "terrain.js")).TILES;
  const grass = P.load(ph + "Tile_Grass_1x1.png"), road = P.load(ph + "Tile_Road_1x1.png"), water = terrain.Water();
  const scene = new P.Buf(24 * T, 12 * T);
  const put = (src, x, y) => { for (let j = 0; j < src.h; j++) for (let i = 0; i < src.w; i++) { const c = src.px[j * src.w + i]; if (c >>> 24) scene.pset(x + i, y + j, c); } };
  for (let ty = 0; ty < 12; ty++) for (let tx = 0; tx < 24; tx++) put(ty >= 10 ? water : ty === 8 || ty === 9 ? road : grass, tx * T, ty * T);
  for (let tx = 0; tx < 24; tx += 3) for (const ty of [0, 1.5]) put(forestTree(), (tx + (ty ? 1.5 : 0)) * T, ty * T);
  for (let tx = 1; tx < 24; tx += 5) put(sakura(), tx * T, 5 * T);
  put(picnicSheet(), 4 * T, 6 * T); put(picnicSheet(), 14 * T, 6 * T);
  const items = [["Sakura", sakura], ["PicnicSheet", picnicSheet], ["ForestTree", forestTree]].map(([k, f]) => ({ buf: f(), label: k, scale: 4 }));
  items.push({ buf: scene, label: "mock: forest, sakura by the river path, picnic sheets", scale: 2 });
  P.save(P.sheet(items, { cols: 4, gap: 10 }), path.join(__dirname, "preview_hanami.png"));
  console.log("hanami preview written");
} else if (require.main === module) {
  const items = Object.entries(ALL).map(([k, make]) => ({ buf: make(), label: k, scale: 4 }));
  P.save(P.sheet(items, { cols: 8, gap: 8 }), path.join(__dirname, "preview_placeholders.png"));
  for (const [k, make] of Object.entries(ALL)) {
    const b = make(), e = P.edgeCheck(b);
    console.log(k, b.w + "x" + b.h, "colors", P.colorCount(b).length, "nubs", e.nubs.length, "strips", e.strips.length, "holes", e.holes.length);
  }
}
