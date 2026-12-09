# Gemini object list (every final still sprite)

Rules and chat setup: `Design/art/gemini-prompts.md` (send the **chat setup** first, palette attached).
Each line below is the **Subject** to paste after that. Sizes are 32 px per tile (`pixelize` size = tiles × 32).
One Gemini chat per group; attach the first approved picture of the group with "match the style of this image".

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
| 11 Library | 8×6 | 320x192 → use 256x192 | a modern library, brick walls, big windows, wide steps to the door |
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
| Club kids | a high-school baseball player in white uniform and cap; a track athlete in a tracksuit |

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
