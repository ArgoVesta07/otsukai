// Puts approved Gemini art into the game: for each entry below, cuts the object out of its sheet (split.js),
// pixelizes it at the size of the game sprite it replaces, and overwrites that PNG. The .meta files stay, so every
// reference in Unity (Place Building Sprites, Build Interiors, Apply Temp Sprites) keeps working with the new art.
// Run: node Design/art/apply.js            (all entries)      node Design/art/apply.js --dry   (list, write nothing)
// Run it again after `node Design/sprites/*.js export`, which writes the blockouts back over these files.
// Only approved art goes in MAP. Then in Unity: Otsukai > Town > Rebuild Town (or Place Building Sprites,
// Build Interiors, Tools > Apply Temp Sprites).
const fs = require("fs");
const path = require("path");
const { execFileSync } = require("child_process");
const P = require(path.join(__dirname, "../../.claude/skills/codixel/core/pixel.js"));

const ROOT = path.join(__dirname, "../..");
const B = (k) => `Assets/Art/Buildings/Building_${k}.png`, T = (k) => `Assets/Art/TempSprites/Temp_${k}.png`,
  I = (k) => `Assets/Art/Interior/Interior_${k}.png`;

// [sheet in Design/art/in (without .png), object number in reading order, game sprite(s) it replaces]
const MAP = [
  // home
  ["g01c_home_extras", 1, [B("19"), B("19b")]], ["g01_home_extras", 2, [B("ModeBoard")]],
  ["g01c_home_extras", 2, [T("UmbrellaStand")]], ["single_mailbox", 1, [B("Mailbox")]],
  // neighbour houses (variants spread over the street)
  ["g02_neighbour_houses", 1, [B("2b"), B("2f"), B("2j"), B("2n")]], ["g02_neighbour_houses", 2, [B("2c"), B("2g"), B("2k"), B("2o")]],
  ["g02_neighbour_houses", 3, [B("2d"), B("2h"), B("2l")]], ["g02_neighbour_houses", 4, [B("2e"), B("2i"), B("2m")]],
  ["g02_neighbour_houses", 5, [B("2w"), B("2y")]], ["g02_neighbour_houses", 6, [B("2x")]], ["g03_apartment", 1, [B("2v")]],
  // shotengai
  ["g04_shotengai_1", 1, [B("13")]], ["g04_shotengai_1", 2, [B("20")]], ["g04_shotengai_1", 3, [B("21")]],
  ["g04_shotengai_1", 4, [B("22")]], ["g04_shotengai_1", 5, [B("24")]], ["g04_shotengai_1", 6, [B("25")]],
  ["g05_shotengai_2", 1, [B("31")]], ["g05_shotengai_2", 2, [B("32")]], ["g05_shotengai_2", 3, [B("33")]], ["g05_shotengai_2", 4, [B("34")]],
  ["g06_shotengai_big", 1, [B("30")]], ["g06_shotengai_big", 2, [B("14")]],
  // shops
  ["g07_shops_1", 1, [B("10")]], ["g07_shops_1", 2, [B("15")]], ["g07_shops_1", 3, [B("35")]], ["g07_shops_1", 4, [B("26")]],
  ["g08_shops_2", 1, [B("3")]], ["g08_shops_2", 2, [B("5")]], ["g08_shops_2", 3, [B("16")]], ["g08_shops_2", 4, [B("1")]],
  ["g09_shops_large_1", 1, [B("18")]],
  // civic
  ["g10_civic_1", 1, [B("17")]], ["g10_civic_1", 2, [B("8")]], ["g10_civic_1", 3, [B("11")]], ["g10_civic_1", 4, [B("4")]],
  ["g11_civic_2", 1, [B("6")]], ["g12_civic_large_1", 1, [B("23")]], ["g12_civic_large_1", 2, [B("12a")]],
  ["g13_civic_large_2", 1, [B("12b"), B("12c")]],
  // old town
  ["g14_old_town_1", 1, [B("36")]], ["g14_old_town_1", 2, ["2p", "2q", "2r", "2s", "2t", "2u", "2z"].map(B)],
  ["g14_old_town_1", 3, [B("37")]], ["g14_old_town_1", 4, [B("28")]], ["g15_old_town_large_1", 1, [B("29")]],
  // people and animals
  ["g16_people_1", 1, [T("Player")]], ["g16_people_1", 2, [T("NPC_Mom")]], ["g16_people_1", 3, [T("NPC_Dad")]],
  ["g16_people_1", 4, [T("NPC_GrandMother")]], ["g16_people_1", 5, [T("NPC_Sibling")]], ["g16_people_1", 6, [T("NPC_Neighbor")]],
  ["g17_people_2", 1, [T("NPC_Suzuki")]], ["g17_people_2", 2, [T("NPC_Tanaka")]], ["g17_people_2", 3, [T("NPC_Kimura")]],
  ["g17_people_2", 4, [T("NPC_Yamada")]], ["g17_people_2", 5, [T("NPC_Ken")]],
  // ambient people (AmbientPeople.asset points at these)
  ["g18_people_3", 1, [T("Ambient_Housewife")]], ["g18_people_3", 2, [T("Ambient_Student")]], ["g18_people_3", 3, [T("Ambient_Jogger")]],
  ["g18_people_3", 4, [T("Ambient_Tourist")]], ["g18_people_3", 5, [T("Ambient_OldMan")]], ["g18_people_3", 6, [T("Ambient_Farmer")]],
  ["g19_people_4", 1, [T("Ambient_Shopkeeper")]], ["g19_people_4", 2, [T("Ambient_TaxiDriver")]], ["g19_people_4", 3, [T("Ambient_BaseballPlayer")]],
  ["g19_people_4", 4, [T("Ambient_Athlete")]], ["g19_people_4", 5, [T("Ambient_Coach")]], ["g19_people_4", 6, [T("Ambient_Angler")]],
  ["g20_people_5", 1, [T("Ambient_BookLover")]], ["g20_people_5", 2, [T("Ambient_Clerk")]], ["g20_people_5", 3, [T("Ambient_Commuter")]],
  ["g20_people_5", 5, [T("Ambient_Delivery")]], ["g20_people_5", 6, [T("Ambient_Father")]], ["g21_people_6", 1, [T("Ambient_GrandmaCart")]],
  ["g21_people_6", 2, [T("Ambient_Parasol")]], ["g21_people_6", 3, [T("Ambient_Monk")]], ["g21_people_6", 4, [T("Ambient_Teen")]],
  ["g21_people_6", 5, [T("Ambient_Traveller")]], ["g21_people_6", 6, [T("Ambient_DogWalker")]], ["g22_people_7", 1, [T("Ambient_EcoShopper")]],
  ["g22_people_7", 2, [T("Ambient_Kid")]], ["g22_people_7", 3, [T("Ambient_Hanami")]],
  ["g23_animals", 1, [T("Dog")]], ["g23_animals", 2, [T("NPC_Pet")]], ["g23_animals", 3, [T("Cat")]],
  // props and trees (bike rack and crossing signal wait for the redo)
  ["g24_props_1", 1, [T("Bench")]], ["g24_props_1", 2, [T("VendingMachine")]], ["g24_props_1", 4, [T("Taxi")]],
  ["g24_props_1", 5, [T("Fountain")]], ["g24_props_1", 6, [T("Lantern")]],
  ["g25_props_2", 1, [T("Net")]], ["g25_props_2", 2, [T("RoadBarrier")]], ["g25_props_2", 4, [B("BusStop")]],
  ["g25_props_2", 5, [T("PicnicSheet")]], ["g25_props_2", 6, [T("DroppedMoney")]],
  ["g27_trees", 1, [T("Tree")]], ["g27_trees", 2, [T("Sakura")]], ["g27_trees", 3, [T("ForestTree")]],
  // interior pieces that exist in the game today
  ["g28_interior_player_house_1", 1, [I("Bed")]], ["g28_interior_player_house_1", 2, [I("Desk")]],
  ["g29_interior_player_house_2", 6, [I("Bookshelf")]],
  // generic shop furniture used by every room today (per-room sprites need InteriorPlan support first)
  ["g31_interior_supermarket_1", 5, [I("Counter")]], ["g35_interior_daiso", 1, [I("Shelf")]],
  ["g52_interior_common", 6, [I("Bench")]], ["g48_interior_laundry", 2, [I("Washer")]],
  ["g47_interior_cafe", 3, [I("CafeTable")]],   // #1 on this sheet is the leftover panel grid
];
// Finished sprites copied as they are (already fixed by hand or by a script)
const COPY = [["out/player_house_v3_fixed_160x160.png", B("2")]];
// split.js --gap per sheet where the default merged or broke objects
const GAP = { g25_props_2: 30, g28_interior_player_house_1: 30 };

const dry = process.argv.includes("--dry");
const tmp = fs.mkdtempSync(path.join(require("os").tmpdir(), "otsukai-apply-"));
let written = 0, problems = 0;
const pieces = {};   // sheet -> list of piece files

for (const [from, dest] of COPY) {
  const a = path.join(__dirname, from), b = path.join(ROOT, dest);
  if (!fs.existsSync(a) || !fs.existsSync(b)) { console.log(`MISSING ${from} or ${dest}`); problems++; continue; }
  console.log(`${from} -> ${dest} (copy)`);
  if (!dry) { fs.copyFileSync(a, b); written++; }
}

for (const [sheet, n, dests] of MAP) {
  const src = path.join(__dirname, "in", sheet + ".png");
  if (!fs.existsSync(src)) { console.log(`MISSING sheet ${sheet}.png`); problems++; continue; }
  if (!pieces[sheet]) {
    const copy = path.join(tmp, sheet + ".png");
    fs.copyFileSync(src, copy);
    const args = [path.join(__dirname, "split.js"), copy];
    if (GAP[sheet]) args.push("--gap", String(GAP[sheet]));
    // split writes pieces into Design/art/in under the names of the committed review pieces:
    // take copies into tmp, then put back what was there before
    const inDir = path.join(__dirname, "in"), mine = (f) => f.startsWith(sheet + "_") && /_\d+\.png$/.test(f);
    const before = new Map(fs.readdirSync(inDir).filter(mine).map((f) => [f, fs.readFileSync(path.join(inDir, f))]));
    const out = execFileSync("node", args, { encoding: "utf8" });
    pieces[sheet] = [...out.matchAll(/-> (.+\.png)/g)].map((m) => {
      const from = path.resolve(process.cwd(), m[1]), to = path.join(tmp, path.basename(from));
      fs.copyFileSync(from, to);
      return to;
    });
    for (const f of fs.readdirSync(inDir).filter(mine)) {
      if (before.has(f)) fs.writeFileSync(path.join(inDir, f), before.get(f)); else fs.unlinkSync(path.join(inDir, f));
    }
  }
  const piece = pieces[sheet][n - 1];
  if (!piece) { console.log(`MISSING object ${n} in ${sheet} (only ${pieces[sheet].length} found)`); problems++; continue; }
  for (const dest of dests) {
    const target = path.join(ROOT, dest);
    if (!fs.existsSync(target)) { console.log(`MISSING game sprite ${dest}`); problems++; continue; }
    const { w, h } = P.load(target);
    console.log(`${sheet} #${n} -> ${dest} (${w}x${h})`);
    if (dry) continue;
    // pixelize writes into Design/art/out under the same names as the review sprites: keep what was there
    const made = path.join(__dirname, "out", path.basename(piece, ".png") + `_${w}x${h}.png`);
    const pv = path.join(__dirname, "out", path.basename(piece, ".png") + "_preview.png");
    const keep = [made, pv].map((f) => (fs.existsSync(f) ? fs.readFileSync(f) : null));
    execFileSync("node", [path.join(__dirname, "pixelize.js"), piece, `${w}x${h}`], { stdio: "ignore" });
    fs.copyFileSync(made, target);
    [made, pv].forEach((f, i) => (keep[i] ? fs.writeFileSync(f, keep[i]) : fs.unlinkSync(f)));
    written++;
  }
}
console.log(`${dry ? "would write" : "wrote"} ${dry ? MAP.reduce((a, m) => a + m[2].length, COPY.length) : written} sprites, ${problems} problems`);
if (problems) process.exit(1);
