# Gemini object list (every final still sprite)

Rules and chat setup: `Design/art/gemini-prompts.md` (send the **chat setup** first, palette attached).
Each line below is the **Subject** to paste after that. Sizes are 32 px per tile (`pixelize` size = tiles × 32).
One Gemini chat per group; attach the first approved picture of the group with "match the style of this image".

## Rules (read before every chat)

1. **Gemini makes references, never game files.** Every picture goes through `node Design/art/pixelize.js
   <file> <W>x<H>` (exact size, 34-colour palette, outline), then a preview; Claude exports into `Assets/Art` only
   after Oput approves. Oput finishes by hand (detail, glints, text on signs).
2. **Start each chat with the chat setup** from `gemini-prompts.md` + `Design/art/palette.png` attached. One chat per
   group below; attach the first approved picture of the group: "match the style of this image".
3. **One object per picture**, centred, whole, flat light-grey background `#D0D0D0`, no ground, no shadow, no scenery.
4. **Ask for the ratio of the tile size** (e.g. 5×5 → 1:1, 8×6 → 4:3). Sizes here are 32 px per tile.
5. **3/4 top-down, light from the top left**, flat cel shading 3–4 tones, no gradients / blur / glow / texture noise.
6. **No text anywhere** (signs, noren, screens, UI): Gemini garbles kanji. Text is added by hand or by TextMeshPro.
7. **Scale**: a person is 1×2 tiles (chibi, head ⅓); a door is 1×1.5 tiles (tall); buildings keep low, simple roofs.
   Building door at the **bottom centre** (root = bottom-centre in Unity).
8. **2–4 variants, pick one**, save as `Design/art/in/<id>_<name>.png` (any format), tell Claude the size.
9. **Not from Gemini**: ground and floor/wall tiles, animation frames, side/back views, 9-slice UI frames
   (Claude draws those in code from the palette, using Gemini only as a style reference).
10. Keep a group consistent: same outline, same palette, same roof/wall colours across a street.

Not from Gemini: ground tiles (grass, road, water, rail, yard, paved, garden, farm, paddy, bamboo, hedge, grave,
field, floors, walls), animation frames, side/back views. Those are drawn from the approved sprites / in code.

Order (by how much the player sees them): 1 player house + family → 2 neighbour houses → 3 shotengai →
4 naka-dori / minami-dori shops → 5 civic + schools → 6 old town (samurai, temple, castle) → 7 characters →
8 props → 9 trees → 10 interior furniture.

## 1. Home (chat "Home")

| Id | Tiles | Size | Subject |
|---|---|---|---|
| 2 Player house | 5×5 | 160x160 | a cozy two-storey Japanese family house, light beige walls, dark blue tiled roof, small entrance porch with a sliding door, a potted plant |
| 19 Trash point | 3×2 | 96x64 | a Japanese neighbourhood garbage station: low green mesh cage with a lid, a few tied plastic bags inside |
| 27 Mode board | 2×2 | 64x64 | a small wooden community notice board on two posts with a little roof, blank paper sheets pinned on it |
| Umbrella stand | 1×1.5 | 32x48 | a slim metal umbrella stand with two folded umbrellas (blue and clear) |
| Mailbox | 1×1.5 | 32x48 | a classic round red Japanese post box on a short base |

## 2. Neighbour houses (chat "Houses")

| Id | Tiles | Size | Subject |
|---|---|---|---|
| 2b–2o | 5×5 | 160x160 | a two-storey Japanese suburban house, [cream / white / pale green / light grey] walls, [red-brown / dark grey / blue / green] tiled roof, front door, small balcony |
| 2w–2y | 4×5 | 128x160 | a narrow two-storey Japanese house, [colour] walls, gabled tiled roof, front door, bicycle beside it |
| 2v Apartment | 6×6 | 192x192 | a small three-storey Japanese apartment building (apaato), cream walls, outdoor staircase on the side, balconies with railings, flat roof |

Make 4–5 house variants and reuse them with different roof colours.

## 3. Shotengai (chat "Shotengai", all 4×5 = 128x160 unless noted)

Same two-storey shop body for all; only the ground floor changes.

| Id | Subject (ground floor) |
|---|---|
| 13 Flower shop | buckets of colourful flowers on steps, green awning |
| 20 Bakery | bread on wooden trays behind a glass window, warm orange awning |
| 21 Butcher | glass meat counter, red-and-white awning |
| 22 Greengrocer (yaoya) | vegetables and fruit in wooden crates on a slanted stand, blank price boards |
| 24 Cake shop | glass showcase with cakes, pink awning |
| 25 Coffee shop | wooden front, big window, a small chalkboard stand (blank), brown awning |
| 31 Bookstore | book carts outside, green awning |
| 32 Ramen shop | red noren curtain (blank), a red paper lantern |
| 33 Barber | spinning barber pole beside the door, blue awning |
| 34 Tea shop | wooden front, tea tins on shelves, light green noren (blank) |
| 30 Izakaya (5×5, 160x160) | dark wood front, blue noren (blank), two red paper lanterns, sliding door |
| 14 Restaurant (6×5, 192x160) | family restaurant, wide window, plastic food sample showcase, cream walls |

## 4. Shops on the main streets (chat "Shops")

| Id | Tiles | Size | Subject |
|---|---|---|---|
| 1 Supermarket | 8×6 | 256x192 | a one-storey Japanese supermarket, wide glass front with automatic doors, flat roof with a big blank sign board, shopping carts |
| 3 Konbini | 7×5 | 224x160 | a Japanese convenience store, glass front, colour stripes along the top (blue, green), blank sign |
| 5 Daiso (100-yen shop) | 8×5 | 256x160 | a big one-storey discount shop, pink sign band (blank), glass doors |
| 16 Drugstore | 8×5 | 256x160 | a drugstore, yellow sign band (blank), goods on carts by the door |
| 15 Laundromat | 4×5 | 128x160 | a small coin laundry, glass front showing a row of washing machines |
| 26 Dagashiya | 5×5 | 160x160 | an old wooden sweets shop, open front, jars and small snacks on low shelves, faded awning, a capsule toy machine |
| 18 Home center | 12×6 | 384x192 | a large DIY store warehouse, orange sign band (blank), plants and bags of soil outside |
| 35 Bike shop | 4×5 | 128x160 | a bicycle shop, bikes lined up outside, yellow blank sign |
| 10 Pharmacy | 4×4 | 128x128 | a small pharmacy, white front, green cross sign (no text) |

## 5. Civic and schools (chat "Civic")

| Id | Tiles | Size | Subject |
|---|---|---|---|
| 4 Station | 10×6 | 320x192 | a small rural Japanese train station building, white walls, grey tiled roof, wide entrance with a canopy, a clock |
| 8 Post office | 7×5 | 224x160 | a Japanese post office, white walls, red trim stripe, an ATM corner by the door |
| 6 Hospital | 10×6 | 320x192 | a small three-storey hospital, white walls, many windows, glass entrance with a canopy |
| 11 Library | 8×6 | 256x192 | a modern library, brick walls, big windows, wide steps to the door |
| 23 City hall | 12×7 | 384x224 | a four-storey city office, grey concrete, rows of windows, flag poles |
| 17 Koban | 4×4 | 128x128 | a tiny Japanese police box, white walls, red lamp over the door |
| 12a Elementary school | 14×6 | 448x192 | a two-storey Japanese elementary school, cream walls, long rows of windows, a clock in the middle |
| 12b Junior high / 12c High school | 11×7 | 352x224 | a three-storey Japanese school building, white walls, long rows of windows, a clock, school gate pillars |

## 6. Old town (chat "Old town")

| Id | Tiles | Size | Subject |
|---|---|---|---|
| 2p–2u, 2z Samurai house | 6×5 | 192x160 | an Edo-period samurai residence wall and gate: white plaster wall, lower part with black-and-white diamond namako tiles, dark tiled roof, wooden gate |
| 37 Tea house | 6×5 | 192x160 | a traditional Japanese tea house, wooden walls, red bench outside with a red parasol, dark tiled roof |
| 29 Raikyu-ji temple | 12×6 | 384x192 | a Zen temple main hall, wooden pillars, big sweeping dark tiled roof, wide steps |
| 36 Shrine | 5×5 | 160x160 | a small Inari shrine: red torii gate in front, a small wooden shrine, two fox statues |
| 28 Castle | 8×6 | 256x192 | a small mountain-top Japanese castle keep (like Bitchu-Matsuyama): stone base wall, two white storeys, dark curved roofs |

## 7. Characters (chat "People", all 1×2 = 32x64, front view)

| Id | Subject |
|---|---|
| Player | a 10-year-old boy, yellow cap, red T-shirt, blue shorts, small backpack |
| Mom | a mother in her late 30s, short brown hair, pink apron over a white blouse |
| Dad | a father in his 40s, glasses, white shirt, grey trousers |
| GrandMother | a grandmother, grey hair bun, purple cardigan, long skirt |
| Sibling | a 6-year-old girl, pigtails, yellow randoseru school bag |
| Neighbor | a friendly middle-aged woman, green cardigan, shopping bag |
| Suzuki | a housewife in her 40s, curly hair, beige coat, shopping basket |
| Tanaka | an office worker, navy suit, tie, briefcase |
| Kimura | a retired grandfather, white hair, green vest, walking cane |
| Yamada | a librarian, long black hair, glasses, cardigan, holding books |
| Ken | a high-school boy, navy gakuran uniform, messy black hair |
| Ambient: office worker / housewife / student (boy, girl) / jogger / tourist with camera / old man / farmer / shopkeeper with broom / taxi driver | one picture each, same rules |
| Club kids | a high-school baseball player in white uniform and cap; a track athlete in a tracksuit; a coach with a whistle |
| More ambient (from `AmbientPeople.asset`) | angler with a fishing rod; book lover with a paper bag of books; shop clerk in an apron; commuter with a bag; young couple (two pictures); delivery man with a cardboard box; father with a toddler; grandma with a shopping cart; old woman with a parasol; monk in dark robes; teenager with headphones; traveller with a suitcase; walker with a small dog; shopper with an eco bag; kid with a ball; hanami group person sitting on a sheet |

Animals (same chat): **Dog** (shiba inu, 1×1 32x32), **Pet** (small white dog, 1×1), **Cat** (calico cat sitting, 1×1).

## 8. Props (chat "Props")

| Thing | Tiles | Size | Subject |
|---|---|---|---|
| Bench | 2×1 | 64x32 | a wooden park bench with a metal frame |
| Vending machine | 1×2 | 32x64 | a Japanese drink vending machine, rows of colourful bottles, blank panel |
| Bike rack | 2×1 | 64x32 | a bicycle parking rack with two bicycles |
| Taxi | 2×1 | 64x32 | a Japanese taxi (Crown Comfort style), yellow-orange, blank roof light |
| Fountain | 3×2 | 96x64 | a round stone plaza fountain |
| Stone lantern | 1×2 | 32x64 | a Japanese stone lantern (toro) |
| Ball net | 1×2 | 32x64 | one section of a tall green ball-stop net on a grey pole |
| Road barrier | 2×1 | 64x32 | a yellow-and-black striped road works barrier |
| Level crossing barrier + signal | 1×2 | 32x64 | a Japanese railway crossing signal post with two red lamps and a yellow-black barrier arm |
| Train | 12×2 | 384x64 | a two-car local train, cream and green, side view seen from above at 3/4 |
| Bus stop | 1×2 | 32x64 | a round bus stop sign on a pole with a small bench |
| Picnic sheet | 2×2 | 64x64 | a blue-white checked picnic sheet with a bento box and cups |
| Dropped money | 1×1 | 32x32 | a brown paper envelope |

## 9. Trees (chat "Trees")

| Thing | Tiles | Size | Subject |
|---|---|---|---|
| Tree | 2×3 | 64x96 | a round deciduous street tree |
| Sakura | 2×3 | 64x96 | a cherry tree in full bloom, pink crown |
| Forest tree | 2×3 | 64x96 | a dark green Japanese cedar / pine for a hillside forest |

## 10. Interior furniture (chat "Interior", 3/4 view)

Bed 1×2 (32x64) · Desk 2×1 (64x32) · Shelf 2×2 (64x64, goods: eggs / milk / bread / snacks) · Bookshelf 2×2 ·
Counter with register 3×1 (96x32) · Café table with two chairs 2×2 · Bench 2×1 · Washing machine 1×1 (32x32).

Furniture for every room is in **section 11** (by room).

## 11. Interiors, by room (chat "Interior", 3/4 view, front face + a little of the top)

Floors and walls are tiles drawn in code. Rooms are built by **Otsukai > Town > Build Interiors** from
`Assets/Data/InteriorPlan.asset`. Pieces stand against the back wall unless noted. Doors / windows on walls: 1×2.

**Common (every room):** door mat 2×1 (64x32) · potted plant 1×1 (32x32) · wall clock 1×1 · wall window 2×1 ·
cash register counter 3×1 (96x32) · waiting bench 2×1 · rubbish bin 1×1.

| Room (Target Id) | Status | Pieces (tiles → size) |
|---|---|---|
| Player house (Home) | built | bed 1×2 (32x64) · study desk with chair 2×1 · sofa 3×1 (96x32) · low table (chabudai) 2×1 · TV on a stand 2×1 · kitchen counter with sink 3×1 · gas stove 1×1 · fridge 1×2 · dining table with 4 chairs 3×2 (96x64) · shoe shelf (genkan) 2×1 · wardrobe 2×2 · bookshelf 2×2 · laundry basket 1×1 · family altar shelf 1×1 |
| Supermarket | built | long goods shelf 4×1 (128x32) ×4 variants (snacks, cans, bottles, rice bags) · chilled case 3×1 (milk, eggs, meat) · vegetable display table 3×2 · bread shelf 2×2 · register counter 3×1 · basket stack 1×1 · shopping cart 1×1 |
| Konbini | built | drinks fridge wall 3×2 · magazine rack 2×1 · onigiri / bento shelf 2×1 · register counter with hot-snack case 3×1 · copy / print machine 1×2 (print errand) · ATM 1×2 · coffee machine 1×1 |
| Daiso | built | small-goods shelf 3×2 ×2 variants (kitchen, stationery) · bargain bin 2×1 |
| Home center | built | tool shelf 3×2 · pallet of soil / fertilizer bags 2×1 · plant pots on a rack 2×1 · paint cans shelf 2×2 |
| Flower shop | built | stepped flower bucket stand 3×2 · cooler with bouquets 2×2 · wrapping counter 2×1 |
| Cake shop | built | glass cake showcase 3×1 · shelf with boxed sweets 2×2 · café table 2×2 |
| Bakery | built | bread tray shelf 3×2 · tray and tongs stand 1×1 · bread basket table 2×1 |
| Butcher | built | meat showcase fridge 3×1 · scale on the counter 1×1 · hanging menu board (blank) 2×1 |
| Dagashiya | built | low sweets shelf with jars 3×1 · capsule toy machines 2×1 · old wooden register counter 2×1 · ice-cream freezer 2×1 |
| Post office | built | service counter with glass window 4×1 · parcel scale 1×1 · writing desk with forms 2×1 · ATM 1×2 · waiting bench |
| City hall | built | long service counter 4×1 · number ticket machine 1×2 · waiting bench ×2 · brochure rack 1×2 |
| Hospital | built | reception counter 4×1 · waiting bench ×3 · medicine window 2×1 · wheelchair 1×1 · vending machine 1×2 |
| Pharmacy | built | medicine shelf 2×2 ×2 · counter 3×1 · blood pressure machine 1×2 |
| Library | built | tall bookshelf 2×2 ×3 variants · reading table with 4 chairs 3×2 · return counter 3×1 · book return box 1×1 · picture-book corner rug 2×2 |
| Cafe | built | counter with coffee machine 3×1 · café table with 2 chairs 2×2 · menu chalkboard (blank) 1×2 · cake showcase 2×1 |
| Laundry | built | washing machine 1×1 ×4 · stacked dryer 1×2 · folding table 2×1 · bench 2×1 · coin changer 1×2 |
| Restaurant | **not built yet** | booth table with benches 3×2 · table for two 2×2 · food sample showcase 3×1 · register counter · kitchen pass window 3×1 |
| Greengrocer | **not built yet** | slanted crate stand 3×2 · fruit crate pile 2×1 · scale counter 2×1 |
| Drugstore | **not built yet** | goods shelf 3×2 ×2 (cosmetics, medicine boxes) · register counter · basket stack |
| Later (enter = no today) | idea | ramen counter with stools 4×1 · izakaya low table 2×2 · barber chair + mirror 1×2 · bookstore shelves · tea tins shelf · bike repair stand · station ticket machine + gate 1×2 · koban desk · classroom desks 1×1 + blackboard 4×1 · temple altar 3×2 · shrine offering box 2×1 |

Restaurant, Greengrocer and Drugstore are enterable on the map but have no room yet: adding them to `InteriorPlan`
is a systems-session task; the art can be made now.

## 12. UI (chat "UI")

UI is built in Unity (Canvas, TextMeshPro, DotGothic16). Gemini makes **one style mock per screen** (a look
reference, no text, at 16:9); Claude then draws the real parts in code: **9-slice frames** (corners stay sharp,
the middle stretches), icons and buttons from the palette, at the UI's pixel scale (reference 768×432, so a 2 px
frame = 1 screen pixel at 1×). Text comes from the localization table, never baked into images.

Ask Gemini for: "a pixel-art game UI mock, 16:9, no text, empty boxes where text goes, warm cozy Japanese
stationery look (paper, wood, washi tape), palette attached".

| Screen / part (script) | What to design | Real parts Claude makes |
|---|---|---|
| HUD (`GameHud`) | top-left clock + day / period card, task card with ★ otsukai or "!" request, timer card (Challenge), incident card, nav arrow around the player | card frame 9-slice, ★ / ! icons 16×16, timer icon, period icons (morning / afternoon / evening / night) 16×16, nav arrow 32×32 |
| Dialog (`DialogBox`) | bottom box with a name tab and a "next" mark | box 9-slice, name tab 9-slice, next arrow 8×8 (2 frames) |
| Speech bubble (`SpeechBubble`) | small bubble above an NPC with a tail | bubble 9-slice + tail |
| Interaction prompt (`InteractionPrompt`) | "[E] Enter" key cap + place name | key cap 16×16, label plate 9-slice |
| Shopping memo (`ShoppingMemo`, Tab) | a paper memo pinned with washi tape, checkbox lines | memo paper 9-slice, tape piece, checkbox empty / checked 12×12 |
| Inventory (`InventoryUI`) | small bag panel with rows: icon + name + count | panel 9-slice, row highlight, item icons (section 13) |
| Errand offer (`ErrandOfferPanel`) | request card with portrait slot, Accept / Later buttons | card 9-slice, button normal / hover / pressed, portrait frame 40×40 |
| Mode select (`ModeSelectUI`) | notice board with three pinned cards (Free / Classic / Challenge, Story locked) | board frame, card 9-slice, lock icon, mode icons 24×24 |
| Period banner (`PeriodBanner`) | wide ribbon across the screen "Morning" etc. | ribbon 9-slice with folded ends |
| Toast (`Toast`) | small notice sliding in from the top | pill 9-slice |
| Pause menu (`PauseMenu`) | centred panel, 4 buttons | panel 9-slice, buttons (shared with offer) |
| Main menu (`MainMenu`) | title screen: town at sunset behind, logo area, 4 buttons | background picture **by Oput** (portfolio), logo by hand (kana おつかい), buttons shared |
| Loading (`SceneTransition`) | fade card with a small walking-kid icon | icon 32×32 (from the player sprite) |
| World markers | otsukai star above Family NPC, "!" above townsperson | 16×16 each, 2-frame bob |

Order: HUD + dialog + prompt first (seen all the time), then memo + inventory + offer, then menus.

## 13. Item icons (chat "Items", 1×1 = 32x32, also shown at 16×16 in the HUD)

One picture each, plain object, no hand, 3/4 view: Ball · Bento · Bill (envelope with a window) · Bread · Cake (box) ·
Cap · Clean laundry (folded) · Coffee (paper cup) · Dirty laundry (bag) · Egg (pack) · Fertilizer (bag) · Flowers
(bouquet) · Glasses · Letter · Library book · Meat (wrapped pack) · Medicine (paper bag) · Melon pan · Milk (carton) ·
Money (yen notes) · Oranges (net bag) · Parcel (box with string) · Printout (paper) · Shopping list (memo) ·
Shuttlecock · Sponge · Train pass · Trash bag · USB stick · Umbrella · Wallet.
(From `Assets/Data/Item/`; a new ItemData needs a new icon.)
