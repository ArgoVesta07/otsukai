# Gemini group prompts (one picture = one group)

Same objects as `gemini-prompts-ready.md`, but 2–6 per picture: fewer prompts and a more consistent look inside a
group. Rules: top of `gemini-object-list.md`.

How:
1. New Gemini chat per chat name below: paste the **chat setup** from `gemini-prompts.md` (palette attached), wait for "OK".
2. Paste one block. If one object comes out wrong, regenerate the sheet or ask for that one alone (single prompt in
   `gemini-prompts-ready.md`). Once a sheet is approved, attach it to the next block ("match the style").
3. Save the picture under the name given, tell Claude. Claude runs `split.js` (cuts the sheet in reading order:
   rows top to bottom, left to right, then pixelize on each) and sends `Design/art/out/<name>_group_preview.png`.
4. If Gemini puts the objects in another order or count, tell Claude: sizes are matched by position.

Big buildings (wider than 10 tiles) come 2 per sheet, other buildings 4, everything else up to 6.

## Home and houses

### G01 Home extras (chat "Home")

Contents: 1 19 Trash point `96x64` · 2 27 Mode board `64x64` · 3 Umbrella stand `32x48` · 4 Mailbox `32x48`

```
Next: a SHEET of 4 separate objects in a 2x2 grid, wide empty gaps between them (at least a quarter of an object), nothing touching or overlapping, each one whole and centred in its cell.
Every object: 3/4 top-down view, light from the top left, flat cel shading.
1. a Japanese neighbourhood garbage station: low green mesh cage with a lid, a few tied plastic bags inside (ratio 3:2)
2. a small wooden community notice board on two posts with a little roof, blank paper sheets pinned on it (ratio 1:1)
3. a slim metal umbrella stand with two folded umbrellas (blue and clear) (ratio 2:3)
4. a classic round red Japanese post box on a short base (ratio 2:3)
No text, no numbers, no labels anywhere. Plain flat #D0D0D0 background, no ground, no shadows. Match the style of the attached image.
```
Save as `Design/art/in/g01_home_extras.png` → Claude: `node Design/art/split.js Design/art/in/g01_home_extras.png 96x64,64x64,32x48,32x48`

### G02 Neighbour houses (chat "Houses")

Contents: 1 House cream / red-brown `160x160` · 2 House white / dark grey `160x160` · 3 House pale green / blue `160x160` · 4 House light grey / green `160x160` · 5 Narrow house beige `128x160` · 6 Narrow house blue-grey `128x160`

```
Next: a SHEET of 6 separate objects in a 3x2 grid, wide empty gaps between them (at least a quarter of an object), nothing touching or overlapping, each one whole and centred in its cell.
Every building: seen from the front in 3/4 top-down view, light from the top left, entrance door at the bottom centre and TALL (about one third of the building height), low simple roof, blank signs.
1. a two-storey Japanese suburban house, cream walls, red-brown tiled roof, front door, small balcony (ratio 1:1)
2. a two-storey Japanese suburban house, white walls, dark grey tiled roof, front door, small balcony (ratio 1:1)
3. a two-storey Japanese suburban house, pale green walls, blue tiled roof, front door, small balcony (ratio 1:1)
4. a two-storey Japanese suburban house, light grey walls, green tiled roof, front door, small balcony (ratio 1:1)
5. a narrow two-storey Japanese house, beige walls, gabled tiled roof, front door, bicycle beside it (ratio 4:5)
6. a narrow two-storey Japanese house, blue-grey walls, gabled tiled roof, front door, potted plants (ratio 4:5)
No text, no numbers, no labels anywhere. Plain flat #D0D0D0 background, no ground, no shadows. Match the style of the attached image.
```
Save as `Design/art/in/g02_neighbour_houses.png` → Claude: `node Design/art/split.js Design/art/in/g02_neighbour_houses.png 160x160,160x160,160x160,160x160,128x160,128x160`

### G03 Apartment (chat "Houses")

Contents: 1 2v Apartment `192x192`

```
Next: one object, centred, whole.
Every building: seen from the front in 3/4 top-down view, light from the top left, entrance door at the bottom centre and TALL (about one third of the building height), low simple roof, blank signs.
1. a small three-storey Japanese apartment building (apaato), cream walls, outdoor staircase on the side, balconies with railings, flat roof (ratio 1:1)
No text, no numbers, no labels anywhere. Plain flat #D0D0D0 background, no ground, no shadows. Match the style of the attached image.
```
Save as `Design/art/in/g03_apartment.png` → Claude: `node Design/art/split.js Design/art/in/g03_apartment.png 192x192`

## Shotengai

### G04 Shotengai 1 (chat "Shotengai")

Contents: 1 13 Flower shop `128x160` · 2 20 Bakery `128x160` · 3 21 Butcher `128x160` · 4 22 Greengrocer (yaoya) `128x160` · 5 24 Cake shop `128x160` · 6 25 Coffee shop `128x160`

```
Next: a SHEET of 6 separate objects in a 3x2 grid, wide empty gaps between them (at least a quarter of an object), nothing touching or overlapping, each one whole and centred in its cell.
Every shop: a narrow two-storey shop in a Japanese shopping arcade (shotengai), the same shop body and roofline height for all, front view in 3/4 top-down, light from the top left, door at the bottom centre, upper floor with one window.
1. flower shop, ground floor: buckets of colourful flowers on steps, green awning (ratio 4:5)
2. bakery, ground floor: bread on wooden trays behind a glass window, warm orange awning (ratio 4:5)
3. butcher, ground floor: glass meat counter, red-and-white awning (ratio 4:5)
4. greengrocer (yaoya), ground floor: vegetables and fruit in wooden crates on a slanted stand, blank price boards (ratio 4:5)
5. cake shop, ground floor: glass showcase with cakes, pink awning (ratio 4:5)
6. coffee shop, ground floor: wooden front, big window, a small chalkboard stand (blank), brown awning (ratio 4:5)
No text, no numbers, no labels anywhere. Plain flat #D0D0D0 background, no ground, no shadows. Match the style of the attached image.
```
Save as `Design/art/in/g04_shotengai_1.png` → Claude: `node Design/art/split.js Design/art/in/g04_shotengai_1.png 128x160`

### G05 Shotengai 2 (chat "Shotengai")

Contents: 1 31 Bookstore `128x160` · 2 32 Ramen shop `128x160` · 3 33 Barber `128x160` · 4 34 Tea shop `128x160`

```
Next: a SHEET of 4 separate objects in a 2x2 grid, wide empty gaps between them (at least a quarter of an object), nothing touching or overlapping, each one whole and centred in its cell.
Every shop: a narrow two-storey shop in a Japanese shopping arcade (shotengai), the same shop body and roofline height for all, front view in 3/4 top-down, light from the top left, door at the bottom centre, upper floor with one window.
1. bookstore, ground floor: book carts outside, green awning (ratio 4:5)
2. ramen shop, ground floor: red noren curtain (blank), a red paper lantern (ratio 4:5)
3. barber, ground floor: spinning barber pole beside the door, blue awning (ratio 4:5)
4. tea shop, ground floor: wooden front, tea tins on shelves, light green noren (blank) (ratio 4:5)
No text, no numbers, no labels anywhere. Plain flat #D0D0D0 background, no ground, no shadows. Match the style of the attached image.
```
Save as `Design/art/in/g05_shotengai_2.png` → Claude: `node Design/art/split.js Design/art/in/g05_shotengai_2.png 128x160`

### G06 Shotengai big (chat "Shotengai")

Contents: 1 30 Izakaya `160x160` · 2 14 Restaurant `192x160`

```
Next: a SHEET of 2 separate objects in a 2x1 grid, wide empty gaps between them (at least a quarter of an object), nothing touching or overlapping, each one whole and centred in its cell.
Every shop: a narrow two-storey shop in a Japanese shopping arcade (shotengai), the same shop body and roofline height for all, front view in 3/4 top-down, light from the top left, door at the bottom centre, upper floor with one window.
1. izakaya, ground floor: dark wood front, blue noren (blank), two red paper lanterns, sliding door (ratio 1:1)
2. restaurant, ground floor: family restaurant, wide window, plastic food sample showcase, cream walls (ratio 6:5)
No text, no numbers, no labels anywhere. Plain flat #D0D0D0 background, no ground, no shadows. Match the style of the attached image.
```
Save as `Design/art/in/g06_shotengai_big.png` → Claude: `node Design/art/split.js Design/art/in/g06_shotengai_big.png 160x160,192x160`

## Shops

### G07 Shops 1 (chat "Shops")

Contents: 1 10 Pharmacy `128x128` · 2 15 Laundromat `128x160` · 3 35 Bike shop `128x160` · 4 26 Dagashiya `160x160`

```
Next: a SHEET of 4 separate objects in a 2x2 grid, wide empty gaps between them (at least a quarter of an object), nothing touching or overlapping, each one whole and centred in its cell.
Every building: seen from the front in 3/4 top-down view, light from the top left, entrance door at the bottom centre and TALL (about one third of the building height), low simple roof, blank signs.
1. a small pharmacy, white front, green cross sign (no text) (ratio 1:1)
2. a small coin laundry, glass front showing a row of washing machines (ratio 4:5)
3. a bicycle shop, bikes lined up outside, yellow blank sign (ratio 4:5)
4. an old wooden sweets shop, open front, jars and small snacks on low shelves, faded awning, a capsule toy machine (ratio 1:1)
No text, no numbers, no labels anywhere. Plain flat #D0D0D0 background, no ground, no shadows. Match the style of the attached image.
```
Save as `Design/art/in/g07_shops_1.png` → Claude: `node Design/art/split.js Design/art/in/g07_shops_1.png 128x128,128x160,128x160,160x160`

### G08 Shops 2 (chat "Shops")

Contents: 1 3 Konbini `224x160` · 2 5 Daiso (100-yen shop) `256x160` · 3 16 Drugstore `256x160` · 4 1 Supermarket `256x192`

```
Next: a SHEET of 4 separate objects in a 2x2 grid, wide empty gaps between them (at least a quarter of an object), nothing touching or overlapping, each one whole and centred in its cell.
Every building: seen from the front in 3/4 top-down view, light from the top left, entrance door at the bottom centre and TALL (about one third of the building height), low simple roof, blank signs.
1. a Japanese convenience store, glass front, colour stripes along the top (blue, green), blank sign (ratio 7:5)
2. a big one-storey discount shop, pink sign band (blank), glass doors (ratio 8:5)
3. a drugstore, yellow sign band (blank), goods on carts by the door (ratio 8:5)
4. a one-storey Japanese supermarket, wide glass front with automatic doors, flat roof with a big blank sign board, shopping carts (ratio 4:3)
No text, no numbers, no labels anywhere. Plain flat #D0D0D0 background, no ground, no shadows. Match the style of the attached image.
```
Save as `Design/art/in/g08_shops_2.png` → Claude: `node Design/art/split.js Design/art/in/g08_shops_2.png 224x160,256x160,256x160,256x192`

### G09 Shops large 1 (chat "Shops")

Contents: 1 18 Home center `384x192`

```
Next: one object, centred, whole.
Every building: seen from the front in 3/4 top-down view, light from the top left, entrance door at the bottom centre and TALL (about one third of the building height), low simple roof, blank signs.
1. a large DIY store warehouse, orange sign band (blank), plants and bags of soil outside (ratio 2:1)
No text, no numbers, no labels anywhere. Plain flat #D0D0D0 background, no ground, no shadows. Match the style of the attached image.
```
Save as `Design/art/in/g09_shops_large_1.png` → Claude: `node Design/art/split.js Design/art/in/g09_shops_large_1.png 384x192`

## Civic

### G10 Civic 1 (chat "Civic")

Contents: 1 17 Koban `128x128` · 2 8 Post office `224x160` · 3 11 Library `256x192` · 4 4 Station `320x192`

```
Next: a SHEET of 4 separate objects in a 2x2 grid, wide empty gaps between them (at least a quarter of an object), nothing touching or overlapping, each one whole and centred in its cell.
Every building: seen from the front in 3/4 top-down view, light from the top left, entrance door at the bottom centre and TALL (about one third of the building height), low simple roof, blank signs.
1. a tiny Japanese police box, white walls, red lamp over the door (ratio 1:1)
2. a Japanese post office, white walls, red trim stripe, an ATM corner by the door (ratio 7:5)
3. a modern library, brick walls, big windows, wide steps to the door (ratio 4:3)
4. a small rural Japanese train station building, white walls, grey tiled roof, wide entrance with a canopy, a clock (ratio 5:3)
No text, no numbers, no labels anywhere. Plain flat #D0D0D0 background, no ground, no shadows. Match the style of the attached image.
```
Save as `Design/art/in/g10_civic_1.png` → Claude: `node Design/art/split.js Design/art/in/g10_civic_1.png 128x128,224x160,256x192,320x192`

### G11 Civic 2 (chat "Civic")

Contents: 1 6 Hospital `320x192`

```
Next: one object, centred, whole.
Every building: seen from the front in 3/4 top-down view, light from the top left, entrance door at the bottom centre and TALL (about one third of the building height), low simple roof, blank signs.
1. a small three-storey hospital, white walls, many windows, glass entrance with a canopy (ratio 5:3)
No text, no numbers, no labels anywhere. Plain flat #D0D0D0 background, no ground, no shadows. Match the style of the attached image.
```
Save as `Design/art/in/g11_civic_2.png` → Claude: `node Design/art/split.js Design/art/in/g11_civic_2.png 320x192`

### G12 Civic large 1 (chat "Civic")

Contents: 1 23 City hall `384x224` · 2 12a Elementary school `448x192`

```
Next: a SHEET of 2 separate objects in a 2x1 grid, wide empty gaps between them (at least a quarter of an object), nothing touching or overlapping, each one whole and centred in its cell.
Every building: seen from the front in 3/4 top-down view, light from the top left, entrance door at the bottom centre and TALL (about one third of the building height), low simple roof, blank signs.
1. a four-storey city office, grey concrete, rows of windows, flag poles (ratio 12:7)
2. a two-storey Japanese elementary school, cream walls, long rows of windows, a clock in the middle (ratio 7:3)
No text, no numbers, no labels anywhere. Plain flat #D0D0D0 background, no ground, no shadows. Match the style of the attached image.
```
Save as `Design/art/in/g12_civic_large_1.png` → Claude: `node Design/art/split.js Design/art/in/g12_civic_large_1.png 384x224,448x192`

### G13 Civic large 2 (chat "Civic")

Contents: 1 12b Junior high / 12c High school `352x224`

```
Next: one object, centred, whole.
Every building: seen from the front in 3/4 top-down view, light from the top left, entrance door at the bottom centre and TALL (about one third of the building height), low simple roof, blank signs.
1. a three-storey Japanese school building, white walls, long rows of windows, a clock, school gate pillars (ratio 11:7)
No text, no numbers, no labels anywhere. Plain flat #D0D0D0 background, no ground, no shadows. Match the style of the attached image.
```
Save as `Design/art/in/g13_civic_large_2.png` → Claude: `node Design/art/split.js Design/art/in/g13_civic_large_2.png 352x224`

## Old town

### G14 Old town 1 (chat "Old town")

Contents: 1 36 Shrine `160x160` · 2 2p–2u, 2z Samurai house `192x160` · 3 37 Tea house `192x160` · 4 28 Castle `256x192`

```
Next: a SHEET of 4 separate objects in a 2x2 grid, wide empty gaps between them (at least a quarter of an object), nothing touching or overlapping, each one whole and centred in its cell.
Every building: seen from the front in 3/4 top-down view, light from the top left, entrance door at the bottom centre and TALL (about one third of the building height), low simple roof, blank signs.
1. a small Inari shrine: red torii gate in front, a small wooden shrine, two fox statues (ratio 1:1)
2. an Edo-period samurai residence wall and gate: white plaster wall, lower part with black-and-white diamond namako tiles, dark tiled roof, wooden gate (ratio 6:5)
3. a traditional Japanese tea house, wooden walls, red bench outside with a red parasol, dark tiled roof (ratio 6:5)
4. a small mountain-top Japanese castle keep (like Bitchu-Matsuyama): stone base wall, two white storeys, dark curved roofs (ratio 4:3)
No text, no numbers, no labels anywhere. Plain flat #D0D0D0 background, no ground, no shadows. Match the style of the attached image.
```
Save as `Design/art/in/g14_old_town_1.png` → Claude: `node Design/art/split.js Design/art/in/g14_old_town_1.png 160x160,192x160,192x160,256x192`

### G15 Old town large 1 (chat "Old town")

Contents: 1 29 Raikyu-ji temple `384x192`

```
Next: one object, centred, whole.
Every building: seen from the front in 3/4 top-down view, light from the top left, entrance door at the bottom centre and TALL (about one third of the building height), low simple roof, blank signs.
1. a Zen temple main hall, wooden pillars, big sweeping dark tiled roof, wide steps (ratio 2:1)
No text, no numbers, no labels anywhere. Plain flat #D0D0D0 background, no ground, no shadows. Match the style of the attached image.
```
Save as `Design/art/in/g15_old_town_large_1.png` → Claude: `node Design/art/split.js Design/art/in/g15_old_town_large_1.png 384x192`

## Characters (all 1×2 → `32x64`)

### G16 People 1 (chat "People")

Contents: 1 Player `32x64` · 2 Mom `32x64` · 3 Dad `32x64` · 4 GrandMother `32x64` · 5 Sibling `32x64` · 6 Neighbor `32x64`

```
Next: a SHEET of 6 separate objects in a 3x2 grid, wide empty gaps between them (at least a quarter of an object), nothing touching or overlapping, each one whole and centred in its cell.
Every character: full body, standing, front view, arms down, chibi proportions (head about one third of the height), two dot eyes, all drawn at the SAME scale and the same height.
1. a 10-year-old boy, yellow cap, red T-shirt, blue shorts, small backpack (ratio 1:2)
2. a mother in her late 30s, short brown hair, pink apron over a white blouse (ratio 1:2)
3. a father in his 40s, glasses, white shirt, grey trousers (ratio 1:2)
4. a grandmother, grey hair bun, purple cardigan, long skirt (ratio 1:2)
5. a 6-year-old girl, pigtails, yellow randoseru school bag (ratio 1:2)
6. a friendly middle-aged woman, green cardigan, shopping bag (ratio 1:2)
No text, no numbers, no labels anywhere. Plain flat #D0D0D0 background, no ground, no shadows. Match the style of the attached image.
```
Save as `Design/art/in/g16_people_1.png` → Claude: `node Design/art/split.js Design/art/in/g16_people_1.png 32x64`

### G17 People 2 (chat "People")

Contents: 1 Suzuki `32x64` · 2 Tanaka `32x64` · 3 Kimura `32x64` · 4 Yamada `32x64` · 5 Ken `32x64` · 6 office worker `32x64`

```
Next: a SHEET of 6 separate objects in a 3x2 grid, wide empty gaps between them (at least a quarter of an object), nothing touching or overlapping, each one whole and centred in its cell.
Every character: full body, standing, front view, arms down, chibi proportions (head about one third of the height), two dot eyes, all drawn at the SAME scale and the same height.
1. a housewife in her 40s, curly hair, beige coat, shopping basket (ratio 1:2)
2. an office worker, navy suit, tie, briefcase (ratio 1:2)
3. a retired grandfather, white hair, green vest, walking cane (ratio 1:2)
4. a librarian, long black hair, glasses, cardigan, holding books (ratio 1:2)
5. a high-school boy, navy gakuran uniform, messy black hair (ratio 1:2)
6. a office worker (ratio 1:2)
No text, no numbers, no labels anywhere. Plain flat #D0D0D0 background, no ground, no shadows. Match the style of the attached image.
```
Save as `Design/art/in/g17_people_2.png` → Claude: `node Design/art/split.js Design/art/in/g17_people_2.png 32x64`

### G18 People 3 (chat "People")

Contents: 1 housewife `32x64` · 2 student (boy, girl) `32x64` · 3 jogger `32x64` · 4 tourist with camera `32x64` · 5 old man `32x64` · 6 farmer `32x64`

```
Next: a SHEET of 6 separate objects in a 3x2 grid, wide empty gaps between them (at least a quarter of an object), nothing touching or overlapping, each one whole and centred in its cell.
Every character: full body, standing, front view, arms down, chibi proportions (head about one third of the height), two dot eyes, all drawn at the SAME scale and the same height.
1. a housewife (ratio 1:2)
2. a student (boy, girl) (ratio 1:2)
3. a jogger (ratio 1:2)
4. a tourist with camera (ratio 1:2)
5. a old man (ratio 1:2)
6. a farmer (ratio 1:2)
No text, no numbers, no labels anywhere. Plain flat #D0D0D0 background, no ground, no shadows. Match the style of the attached image.
```
Save as `Design/art/in/g18_people_3.png` → Claude: `node Design/art/split.js Design/art/in/g18_people_3.png 32x64`

### G19 People 4 (chat "People")

Contents: 1 shopkeeper with broom `32x64` · 2 taxi driver `32x64` · 3 a high-school baseball playe `32x64` · 4 a track athlete in a tracksu `32x64` · 5 a coach with a whistle `32x64` · 6 angler with a fishing rod `32x64`

```
Next: a SHEET of 6 separate objects in a 3x2 grid, wide empty gaps between them (at least a quarter of an object), nothing touching or overlapping, each one whole and centred in its cell.
Every character: full body, standing, front view, arms down, chibi proportions (head about one third of the height), two dot eyes, all drawn at the SAME scale and the same height.
1. a shopkeeper with broom (ratio 1:2)
2. a taxi driver (ratio 1:2)
3. a high-school baseball player in white uniform and cap (ratio 1:2)
4. a track athlete in a tracksuit (ratio 1:2)
5. a coach with a whistle (ratio 1:2)
6. angler with a fishing rod (ratio 1:2)
No text, no numbers, no labels anywhere. Plain flat #D0D0D0 background, no ground, no shadows. Match the style of the attached image.
```
Save as `Design/art/in/g19_people_4.png` → Claude: `node Design/art/split.js Design/art/in/g19_people_4.png 32x64`

### G20 People 5 (chat "People")

Contents: 1 book lover with a paper bag  `32x64` · 2 shop clerk in an apron `32x64` · 3 commuter with a bag `32x64` · 4 young couple (two pictures) `32x64` · 5 delivery man with a cardboar `32x64` · 6 father with a toddler `32x64`

```
Next: a SHEET of 6 separate objects in a 3x2 grid, wide empty gaps between them (at least a quarter of an object), nothing touching or overlapping, each one whole and centred in its cell.
Every character: full body, standing, front view, arms down, chibi proportions (head about one third of the height), two dot eyes, all drawn at the SAME scale and the same height.
1. book lover with a paper bag of books (ratio 1:2)
2. shop clerk in an apron (ratio 1:2)
3. commuter with a bag (ratio 1:2)
4. young couple (two pictures) (ratio 1:2)
5. delivery man with a cardboard box (ratio 1:2)
6. father with a toddler (ratio 1:2)
No text, no numbers, no labels anywhere. Plain flat #D0D0D0 background, no ground, no shadows. Match the style of the attached image.
```
Save as `Design/art/in/g20_people_5.png` → Claude: `node Design/art/split.js Design/art/in/g20_people_5.png 32x64`

### G21 People 6 (chat "People")

Contents: 1 grandma with a shopping cart `32x64` · 2 old woman with a parasol `32x64` · 3 monk in dark robes `32x64` · 4 teenager with headphones `32x64` · 5 traveller with a suitcase `32x64` · 6 walker with a small dog `32x64`

```
Next: a SHEET of 6 separate objects in a 3x2 grid, wide empty gaps between them (at least a quarter of an object), nothing touching or overlapping, each one whole and centred in its cell.
Every character: full body, standing, front view, arms down, chibi proportions (head about one third of the height), two dot eyes, all drawn at the SAME scale and the same height.
1. grandma with a shopping cart (ratio 1:2)
2. old woman with a parasol (ratio 1:2)
3. monk in dark robes (ratio 1:2)
4. teenager with headphones (ratio 1:2)
5. traveller with a suitcase (ratio 1:2)
6. walker with a small dog (ratio 1:2)
No text, no numbers, no labels anywhere. Plain flat #D0D0D0 background, no ground, no shadows. Match the style of the attached image.
```
Save as `Design/art/in/g21_people_6.png` → Claude: `node Design/art/split.js Design/art/in/g21_people_6.png 32x64`

### G22 People 7 (chat "People")

Contents: 1 shopper with an eco bag `32x64` · 2 kid with a ball `32x64` · 3 hanami group person sitting  `32x64`

```
Next: a SHEET of 3 separate objects in a 3x1 grid, wide empty gaps between them (at least a quarter of an object), nothing touching or overlapping, each one whole and centred in its cell.
Every character: full body, standing, front view, arms down, chibi proportions (head about one third of the height), two dot eyes, all drawn at the SAME scale and the same height.
1. shopper with an eco bag (ratio 1:2)
2. kid with a ball (ratio 1:2)
3. hanami group person sitting on a sheet (ratio 1:2)
No text, no numbers, no labels anywhere. Plain flat #D0D0D0 background, no ground, no shadows. Match the style of the attached image.
```
Save as `Design/art/in/g22_people_7.png` → Claude: `node Design/art/split.js Design/art/in/g22_people_7.png 32x64`

### G23 Animals (chat "People")

Contents: 1 Dog `32x32` · 2 Pet `32x32` · 3 Cat `32x32`

```
Next: a SHEET of 3 separate objects in a 3x1 grid, wide empty gaps between them (at least a quarter of an object), nothing touching or overlapping, each one whole and centred in its cell.
Every object: 3/4 top-down view, light from the top left, flat cel shading. All animals at the same scale.
1. a shiba inu standing, side view facing left (ratio 1:1)
2. a small white family dog with a red collar, side view facing left (ratio 1:1)
3. a calico cat sitting, front view (ratio 1:1)
No text, no numbers, no labels anywhere. Plain flat #D0D0D0 background, no ground, no shadows. Match the style of the attached image.
```
Save as `Design/art/in/g23_animals.png` → Claude: `node Design/art/split.js Design/art/in/g23_animals.png 32x32`

## Props and trees

### G24 Props 1 (chat "Props")

Contents: 1 Bench `64x32` · 2 Vending machine `32x64` · 3 Bike rack `64x32` · 4 Taxi `64x32` · 5 Fountain `96x64` · 6 Stone lantern `32x64`

```
Next: a SHEET of 6 separate objects in a 3x2 grid, wide empty gaps between them (at least a quarter of an object), nothing touching or overlapping, each one whole and centred in its cell.
Every object: 3/4 top-down view, light from the top left, flat cel shading.
1. a wooden park bench with a metal frame (ratio 2:1)
2. a Japanese drink vending machine, rows of colourful bottles, blank panel (ratio 1:2)
3. a bicycle parking rack with two bicycles (ratio 2:1)
4. a Japanese taxi (Crown Comfort style), yellow-orange, blank roof light (ratio 2:1)
5. a round stone plaza fountain (ratio 3:2)
6. a Japanese stone lantern (toro) (ratio 1:2)
No text, no numbers, no labels anywhere. Plain flat #D0D0D0 background, no ground, no shadows. Match the style of the attached image.
```
Save as `Design/art/in/g24_props_1.png` → Claude: `node Design/art/split.js Design/art/in/g24_props_1.png 64x32,32x64,64x32,64x32,96x64,32x64`

### G25 Props 2 (chat "Props")

Contents: 1 Ball net `32x64` · 2 Road barrier `64x32` · 3 Level crossing barrier + signal `32x64` · 4 Bus stop `32x64` · 5 Picnic sheet `64x64` · 6 Dropped money `32x32`

```
Next: a SHEET of 6 separate objects in a 3x2 grid, wide empty gaps between them (at least a quarter of an object), nothing touching or overlapping, each one whole and centred in its cell.
Every object: 3/4 top-down view, light from the top left, flat cel shading.
1. one section of a tall green ball-stop net on a grey pole (ratio 1:2)
2. a yellow-and-black striped road works barrier (ratio 2:1)
3. a Japanese railway crossing signal post with two red lamps and a yellow-black barrier arm (ratio 1:2)
4. a round bus stop sign on a pole with a small bench (ratio 1:2)
5. a blue-white checked picnic sheet with a bento box and cups (ratio 1:1)
6. a brown paper envelope (ratio 1:1)
No text, no numbers, no labels anywhere. Plain flat #D0D0D0 background, no ground, no shadows. Match the style of the attached image.
```
Save as `Design/art/in/g25_props_2.png` → Claude: `node Design/art/split.js Design/art/in/g25_props_2.png 32x64,64x32,32x64,32x64,64x64,32x32`

### G26 Train (chat "Props")

Contents: 1 Train `384x64`

```
Next: one object, centred, whole.
Every object: 3/4 top-down view, light from the top left, flat cel shading.
1. a two-car local train, cream and green, side view seen from above at 3/4 (ratio 6:1)
No text, no numbers, no labels anywhere. Plain flat #D0D0D0 background, no ground, no shadows. Match the style of the attached image.
```
Save as `Design/art/in/g26_train.png` → Claude: `node Design/art/split.js Design/art/in/g26_train.png 384x64`

### G27 Trees (chat "Trees")

Contents: 1 Tree `64x96` · 2 Sakura `64x96` · 3 Forest tree `64x96`

```
Next: a SHEET of 3 separate objects in a 3x1 grid, wide empty gaps between them (at least a quarter of an object), nothing touching or overlapping, each one whole and centred in its cell.
Every object: 3/4 top-down view, light from the top left, flat cel shading.
1. a round deciduous street tree, whole tree with trunk, crown of a few big leaf clusters (ratio 2:3)
2. a cherry tree in full bloom, pink crown, whole tree with trunk, crown of a few big leaf clusters (ratio 2:3)
3. a dark green Japanese cedar / pine for a hillside forest, whole tree with trunk, crown of a few big leaf clusters (ratio 2:3)
No text, no numbers, no labels anywhere. Plain flat #D0D0D0 background, no ground, no shadows. Match the style of the attached image.
```
Save as `Design/art/in/g27_trees.png` → Claude: `node Design/art/split.js Design/art/in/g27_trees.png 64x96`

## Interiors (chat "Interior")

### G28 Interior Player house 1 (chat "Interior")

Contents: 1 bed `32x64` · 2 study desk with chair `64x32` · 3 sofa `96x32` · 4 low table (chabudai) `64x32` · 5 TV on a stand `64x32` · 6 kitchen counter with sink `96x32`

```
Next: a SHEET of 6 separate objects in a 3x2 grid, wide empty gaps between them (at least a quarter of an object), nothing touching or overlapping, each one whole and centred in its cell.
Every piece: furniture seen in 3/4 top-down view (front face and a little of the top), light from the top left, standing on its own, all at the same scale.
1. bed for a small Japanese player house (ratio 1:2)
2. study desk with chair for a small Japanese player house (ratio 2:1)
3. sofa for a small Japanese player house (ratio 3:1)
4. low table (chabudai) for a small Japanese player house (ratio 2:1)
5. TV on a stand for a small Japanese player house (ratio 2:1)
6. kitchen counter with sink for a small Japanese player house (ratio 3:1)
No text, no numbers, no labels anywhere. Plain flat #D0D0D0 background, no ground, no shadows. Match the style of the attached image.
```
Save as `Design/art/in/g28_interior_player_house_1.png` → Claude: `node Design/art/split.js Design/art/in/g28_interior_player_house_1.png 32x64,64x32,96x32,64x32,64x32,96x32`

### G29 Interior Player house 2 (chat "Interior")

Contents: 1 gas stove `32x32` · 2 fridge `32x64` · 3 dining table with 4 chairs `96x64` · 4 shoe shelf (genkan) `64x32` · 5 wardrobe `64x64` · 6 bookshelf `64x64`

```
Next: a SHEET of 6 separate objects in a 3x2 grid, wide empty gaps between them (at least a quarter of an object), nothing touching or overlapping, each one whole and centred in its cell.
Every piece: furniture seen in 3/4 top-down view (front face and a little of the top), light from the top left, standing on its own, all at the same scale.
1. gas stove for a small Japanese player house (ratio 1:1)
2. fridge for a small Japanese player house (ratio 1:2)
3. dining table with 4 chairs for a small Japanese player house (ratio 3:2)
4. shoe shelf (genkan) for a small Japanese player house (ratio 2:1)
5. wardrobe for a small Japanese player house (ratio 1:1)
6. bookshelf for a small Japanese player house (ratio 1:1)
No text, no numbers, no labels anywhere. Plain flat #D0D0D0 background, no ground, no shadows. Match the style of the attached image.
```
Save as `Design/art/in/g29_interior_player_house_2.png` → Claude: `node Design/art/split.js Design/art/in/g29_interior_player_house_2.png 32x32,32x64,96x64,64x32,64x64,64x64`

### G30 Interior Player house 3 (chat "Interior")

Contents: 1 laundry basket `32x32` · 2 family altar shelf `32x32`

```
Next: a SHEET of 2 separate objects in a 2x1 grid, wide empty gaps between them (at least a quarter of an object), nothing touching or overlapping, each one whole and centred in its cell.
Every piece: furniture seen in 3/4 top-down view (front face and a little of the top), light from the top left, standing on its own, all at the same scale.
1. laundry basket for a small Japanese player house (ratio 1:1)
2. family altar shelf for a small Japanese player house (ratio 1:1)
No text, no numbers, no labels anywhere. Plain flat #D0D0D0 background, no ground, no shadows. Match the style of the attached image.
```
Save as `Design/art/in/g30_interior_player_house_3.png` → Claude: `node Design/art/split.js Design/art/in/g30_interior_player_house_3.png 32x32`

### G31 Interior Supermarket 1 (chat "Interior")

Contents: 1 long goods shelf `128x32` · 2 chilled case `96x32` · 3 vegetable display table `96x64` · 4 bread shelf `64x64` · 5 register counter `96x32` · 6 basket stack `32x32`

```
Next: a SHEET of 6 separate objects in a 3x2 grid, wide empty gaps between them (at least a quarter of an object), nothing touching or overlapping, each one whole and centred in its cell.
Every piece: furniture seen in 3/4 top-down view (front face and a little of the top), light from the top left, standing on its own, all at the same scale.
1. long goods shelf (snacks, cans, bottles, rice bags) for a small Japanese supermarket (ratio 4:1)
2. chilled case for a small Japanese supermarket (ratio 3:1)
3. vegetable display table for a small Japanese supermarket (ratio 3:2)
4. bread shelf for a small Japanese supermarket (ratio 1:1)
5. register counter for a small Japanese supermarket (ratio 3:1)
6. basket stack for a small Japanese supermarket (ratio 1:1)
No text, no numbers, no labels anywhere. Plain flat #D0D0D0 background, no ground, no shadows. Match the style of the attached image.
```
Save as `Design/art/in/g31_interior_supermarket_1.png` → Claude: `node Design/art/split.js Design/art/in/g31_interior_supermarket_1.png 128x32,96x32,96x64,64x64,96x32,32x32`

### G32 Interior Supermarket 2 (chat "Interior")

Contents: 1 shopping cart `32x32`

```
Next: one object, centred, whole.
Every piece: furniture seen in 3/4 top-down view (front face and a little of the top), light from the top left, standing on its own, all at the same scale.
1. shopping cart for a small Japanese supermarket (ratio 1:1)
No text, no numbers, no labels anywhere. Plain flat #D0D0D0 background, no ground, no shadows. Match the style of the attached image.
```
Save as `Design/art/in/g32_interior_supermarket_2.png` → Claude: `node Design/art/split.js Design/art/in/g32_interior_supermarket_2.png 32x32`

### G33 Interior Konbini 1 (chat "Interior")

Contents: 1 drinks fridge wall `96x64` · 2 magazine rack `64x32` · 3 onigiri / bento shelf `64x32` · 4 register counter with hot-snack case `96x32` · 5 copy / print machine `32x64` · 6 ATM `32x64`

```
Next: a SHEET of 6 separate objects in a 3x2 grid, wide empty gaps between them (at least a quarter of an object), nothing touching or overlapping, each one whole and centred in its cell.
Every piece: furniture seen in 3/4 top-down view (front face and a little of the top), light from the top left, standing on its own, all at the same scale.
1. drinks fridge wall for a small Japanese konbini (ratio 3:2)
2. magazine rack for a small Japanese konbini (ratio 2:1)
3. onigiri / bento shelf for a small Japanese konbini (ratio 2:1)
4. register counter with hot-snack case for a small Japanese konbini (ratio 3:1)
5. copy / print machine for a small Japanese konbini (ratio 1:2)
6. ATM for a small Japanese konbini (ratio 1:2)
No text, no numbers, no labels anywhere. Plain flat #D0D0D0 background, no ground, no shadows. Match the style of the attached image.
```
Save as `Design/art/in/g33_interior_konbini_1.png` → Claude: `node Design/art/split.js Design/art/in/g33_interior_konbini_1.png 96x64,64x32,64x32,96x32,32x64,32x64`

### G34 Interior Konbini 2 (chat "Interior")

Contents: 1 coffee machine `32x32`

```
Next: one object, centred, whole.
Every piece: furniture seen in 3/4 top-down view (front face and a little of the top), light from the top left, standing on its own, all at the same scale.
1. coffee machine for a small Japanese konbini (ratio 1:1)
No text, no numbers, no labels anywhere. Plain flat #D0D0D0 background, no ground, no shadows. Match the style of the attached image.
```
Save as `Design/art/in/g34_interior_konbini_2.png` → Claude: `node Design/art/split.js Design/art/in/g34_interior_konbini_2.png 32x32`

### G35 Interior Daiso (chat "Interior")

Contents: 1 small-goods shelf `96x64` · 2 bargain bin `64x32`

```
Next: a SHEET of 2 separate objects in a 2x1 grid, wide empty gaps between them (at least a quarter of an object), nothing touching or overlapping, each one whole and centred in its cell.
Every piece: furniture seen in 3/4 top-down view (front face and a little of the top), light from the top left, standing on its own, all at the same scale.
1. small-goods shelf (kitchen, stationery) for a small Japanese daiso (ratio 3:2)
2. bargain bin for a small Japanese daiso (ratio 2:1)
No text, no numbers, no labels anywhere. Plain flat #D0D0D0 background, no ground, no shadows. Match the style of the attached image.
```
Save as `Design/art/in/g35_interior_daiso.png` → Claude: `node Design/art/split.js Design/art/in/g35_interior_daiso.png 96x64,64x32`

### G36 Interior Home center (chat "Interior")

Contents: 1 tool shelf `96x64` · 2 pallet of soil / fertilizer bags `64x32` · 3 plant pots on a rack `64x32` · 4 paint cans shelf `64x64`

```
Next: a SHEET of 4 separate objects in a 2x2 grid, wide empty gaps between them (at least a quarter of an object), nothing touching or overlapping, each one whole and centred in its cell.
Every piece: furniture seen in 3/4 top-down view (front face and a little of the top), light from the top left, standing on its own, all at the same scale.
1. tool shelf for a small Japanese home center (ratio 3:2)
2. pallet of soil / fertilizer bags for a small Japanese home center (ratio 2:1)
3. plant pots on a rack for a small Japanese home center (ratio 2:1)
4. paint cans shelf for a small Japanese home center (ratio 1:1)
No text, no numbers, no labels anywhere. Plain flat #D0D0D0 background, no ground, no shadows. Match the style of the attached image.
```
Save as `Design/art/in/g36_interior_home_center.png` → Claude: `node Design/art/split.js Design/art/in/g36_interior_home_center.png 96x64,64x32,64x32,64x64`

### G37 Interior Flower shop (chat "Interior")

Contents: 1 stepped flower bucket stand `96x64` · 2 cooler with bouquets `64x64` · 3 wrapping counter `64x32`

```
Next: a SHEET of 3 separate objects in a 3x1 grid, wide empty gaps between them (at least a quarter of an object), nothing touching or overlapping, each one whole and centred in its cell.
Every piece: furniture seen in 3/4 top-down view (front face and a little of the top), light from the top left, standing on its own, all at the same scale.
1. stepped flower bucket stand for a small Japanese flower shop (ratio 3:2)
2. cooler with bouquets for a small Japanese flower shop (ratio 1:1)
3. wrapping counter for a small Japanese flower shop (ratio 2:1)
No text, no numbers, no labels anywhere. Plain flat #D0D0D0 background, no ground, no shadows. Match the style of the attached image.
```
Save as `Design/art/in/g37_interior_flower_shop.png` → Claude: `node Design/art/split.js Design/art/in/g37_interior_flower_shop.png 96x64,64x64,64x32`

### G38 Interior Cake shop (chat "Interior")

Contents: 1 glass cake showcase `96x32` · 2 shelf with boxed sweets `64x64` · 3 café table `64x64`

```
Next: a SHEET of 3 separate objects in a 3x1 grid, wide empty gaps between them (at least a quarter of an object), nothing touching or overlapping, each one whole and centred in its cell.
Every piece: furniture seen in 3/4 top-down view (front face and a little of the top), light from the top left, standing on its own, all at the same scale.
1. glass cake showcase for a small Japanese cake shop (ratio 3:1)
2. shelf with boxed sweets for a small Japanese cake shop (ratio 1:1)
3. café table for a small Japanese cake shop (ratio 1:1)
No text, no numbers, no labels anywhere. Plain flat #D0D0D0 background, no ground, no shadows. Match the style of the attached image.
```
Save as `Design/art/in/g38_interior_cake_shop.png` → Claude: `node Design/art/split.js Design/art/in/g38_interior_cake_shop.png 96x32,64x64,64x64`

### G39 Interior Bakery (chat "Interior")

Contents: 1 bread tray shelf `96x64` · 2 tray and tongs stand `32x32` · 3 bread basket table `64x32`

```
Next: a SHEET of 3 separate objects in a 3x1 grid, wide empty gaps between them (at least a quarter of an object), nothing touching or overlapping, each one whole and centred in its cell.
Every piece: furniture seen in 3/4 top-down view (front face and a little of the top), light from the top left, standing on its own, all at the same scale.
1. bread tray shelf for a small Japanese bakery (ratio 3:2)
2. tray and tongs stand for a small Japanese bakery (ratio 1:1)
3. bread basket table for a small Japanese bakery (ratio 2:1)
No text, no numbers, no labels anywhere. Plain flat #D0D0D0 background, no ground, no shadows. Match the style of the attached image.
```
Save as `Design/art/in/g39_interior_bakery.png` → Claude: `node Design/art/split.js Design/art/in/g39_interior_bakery.png 96x64,32x32,64x32`

### G40 Interior Butcher (chat "Interior")

Contents: 1 meat showcase fridge `96x32` · 2 scale on the counter `32x32` · 3 hanging menu board (blank) `64x32`

```
Next: a SHEET of 3 separate objects in a 3x1 grid, wide empty gaps between them (at least a quarter of an object), nothing touching or overlapping, each one whole and centred in its cell.
Every piece: furniture seen in 3/4 top-down view (front face and a little of the top), light from the top left, standing on its own, all at the same scale.
1. meat showcase fridge for a small Japanese butcher (ratio 3:1)
2. scale on the counter for a small Japanese butcher (ratio 1:1)
3. hanging menu board (blank) for a small Japanese butcher (ratio 2:1)
No text, no numbers, no labels anywhere. Plain flat #D0D0D0 background, no ground, no shadows. Match the style of the attached image.
```
Save as `Design/art/in/g40_interior_butcher.png` → Claude: `node Design/art/split.js Design/art/in/g40_interior_butcher.png 96x32,32x32,64x32`

### G41 Interior Dagashiya (chat "Interior")

Contents: 1 low sweets shelf with jars `96x32` · 2 capsule toy machines `64x32` · 3 old wooden register counter `64x32` · 4 ice-cream freezer `64x32`

```
Next: a SHEET of 4 separate objects in a 2x2 grid, wide empty gaps between them (at least a quarter of an object), nothing touching or overlapping, each one whole and centred in its cell.
Every piece: furniture seen in 3/4 top-down view (front face and a little of the top), light from the top left, standing on its own, all at the same scale.
1. low sweets shelf with jars for a small Japanese dagashiya (ratio 3:1)
2. capsule toy machines for a small Japanese dagashiya (ratio 2:1)
3. old wooden register counter for a small Japanese dagashiya (ratio 2:1)
4. ice-cream freezer for a small Japanese dagashiya (ratio 2:1)
No text, no numbers, no labels anywhere. Plain flat #D0D0D0 background, no ground, no shadows. Match the style of the attached image.
```
Save as `Design/art/in/g41_interior_dagashiya.png` → Claude: `node Design/art/split.js Design/art/in/g41_interior_dagashiya.png 96x32,64x32,64x32,64x32`

### G42 Interior Post office (chat "Interior")

Contents: 1 service counter with glass window `128x32` · 2 parcel scale `32x32` · 3 writing desk with forms `64x32` · 4 ATM `32x64`

```
Next: a SHEET of 4 separate objects in a 2x2 grid, wide empty gaps between them (at least a quarter of an object), nothing touching or overlapping, each one whole and centred in its cell.
Every piece: furniture seen in 3/4 top-down view (front face and a little of the top), light from the top left, standing on its own, all at the same scale.
1. service counter with glass window for a small Japanese post office (ratio 4:1)
2. parcel scale for a small Japanese post office (ratio 1:1)
3. writing desk with forms for a small Japanese post office (ratio 2:1)
4. ATM for a small Japanese post office (ratio 1:2)
No text, no numbers, no labels anywhere. Plain flat #D0D0D0 background, no ground, no shadows. Match the style of the attached image.
```
Save as `Design/art/in/g42_interior_post_office.png` → Claude: `node Design/art/split.js Design/art/in/g42_interior_post_office.png 128x32,32x32,64x32,32x64`

### G43 Interior City hall (chat "Interior")

Contents: 1 long service counter `128x32` · 2 number ticket machine `32x64` · 3 brochure rack `32x64`

```
Next: a SHEET of 3 separate objects in a 3x1 grid, wide empty gaps between them (at least a quarter of an object), nothing touching or overlapping, each one whole and centred in its cell.
Every piece: furniture seen in 3/4 top-down view (front face and a little of the top), light from the top left, standing on its own, all at the same scale.
1. long service counter for a small Japanese city hall (ratio 4:1)
2. number ticket machine for a small Japanese city hall (ratio 1:2)
3. brochure rack for a small Japanese city hall (ratio 1:2)
No text, no numbers, no labels anywhere. Plain flat #D0D0D0 background, no ground, no shadows. Match the style of the attached image.
```
Save as `Design/art/in/g43_interior_city_hall.png` → Claude: `node Design/art/split.js Design/art/in/g43_interior_city_hall.png 128x32,32x64,32x64`

### G44 Interior Hospital (chat "Interior")

Contents: 1 reception counter `128x32` · 2 medicine window `64x32` · 3 wheelchair `32x32` · 4 vending machine `32x64`

```
Next: a SHEET of 4 separate objects in a 2x2 grid, wide empty gaps between them (at least a quarter of an object), nothing touching or overlapping, each one whole and centred in its cell.
Every piece: furniture seen in 3/4 top-down view (front face and a little of the top), light from the top left, standing on its own, all at the same scale.
1. reception counter for a small Japanese hospital (ratio 4:1)
2. medicine window for a small Japanese hospital (ratio 2:1)
3. wheelchair for a small Japanese hospital (ratio 1:1)
4. vending machine for a small Japanese hospital (ratio 1:2)
No text, no numbers, no labels anywhere. Plain flat #D0D0D0 background, no ground, no shadows. Match the style of the attached image.
```
Save as `Design/art/in/g44_interior_hospital.png` → Claude: `node Design/art/split.js Design/art/in/g44_interior_hospital.png 128x32,64x32,32x32,32x64`

### G45 Interior Pharmacy (chat "Interior")

Contents: 1 medicine shelf `64x64` · 2 counter `96x32` · 3 blood pressure machine `32x64`

```
Next: a SHEET of 3 separate objects in a 3x1 grid, wide empty gaps between them (at least a quarter of an object), nothing touching or overlapping, each one whole and centred in its cell.
Every piece: furniture seen in 3/4 top-down view (front face and a little of the top), light from the top left, standing on its own, all at the same scale.
1. medicine shelf for a small Japanese pharmacy (ratio 1:1)
2. counter for a small Japanese pharmacy (ratio 3:1)
3. blood pressure machine for a small Japanese pharmacy (ratio 1:2)
No text, no numbers, no labels anywhere. Plain flat #D0D0D0 background, no ground, no shadows. Match the style of the attached image.
```
Save as `Design/art/in/g45_interior_pharmacy.png` → Claude: `node Design/art/split.js Design/art/in/g45_interior_pharmacy.png 64x64,96x32,32x64`

### G46 Interior Library (chat "Interior")

Contents: 1 tall bookshelf `64x64` · 2 reading table with 4 chairs `96x64` · 3 return counter `96x32` · 4 book return box `32x32` · 5 picture-book corner rug `64x64`

```
Next: a SHEET of 5 separate objects in a 3x2 grid, wide empty gaps between them (at least a quarter of an object), nothing touching or overlapping, each one whole and centred in its cell.
Every piece: furniture seen in 3/4 top-down view (front face and a little of the top), light from the top left, standing on its own, all at the same scale.
1. tall bookshelf for a small Japanese library (ratio 1:1)
2. reading table with 4 chairs for a small Japanese library (ratio 3:2)
3. return counter for a small Japanese library (ratio 3:1)
4. book return box for a small Japanese library (ratio 1:1)
5. picture-book corner rug for a small Japanese library (ratio 1:1)
No text, no numbers, no labels anywhere. Plain flat #D0D0D0 background, no ground, no shadows. Match the style of the attached image.
```
Save as `Design/art/in/g46_interior_library.png` → Claude: `node Design/art/split.js Design/art/in/g46_interior_library.png 64x64,96x64,96x32,32x32,64x64`

### G47 Interior Cafe (chat "Interior")

Contents: 1 counter with coffee machine `96x32` · 2 café table with 2 chairs `64x64` · 3 menu chalkboard (blank) `32x64` · 4 cake showcase `64x32`

```
Next: a SHEET of 4 separate objects in a 2x2 grid, wide empty gaps between them (at least a quarter of an object), nothing touching or overlapping, each one whole and centred in its cell.
Every piece: furniture seen in 3/4 top-down view (front face and a little of the top), light from the top left, standing on its own, all at the same scale.
1. counter with coffee machine for a small Japanese cafe (ratio 3:1)
2. café table with 2 chairs for a small Japanese cafe (ratio 1:1)
3. menu chalkboard (blank) for a small Japanese cafe (ratio 1:2)
4. cake showcase for a small Japanese cafe (ratio 2:1)
No text, no numbers, no labels anywhere. Plain flat #D0D0D0 background, no ground, no shadows. Match the style of the attached image.
```
Save as `Design/art/in/g47_interior_cafe.png` → Claude: `node Design/art/split.js Design/art/in/g47_interior_cafe.png 96x32,64x64,32x64,64x32`

### G48 Interior Laundry (chat "Interior")

Contents: 1 washing machine `32x32` · 2 stacked dryer `32x64` · 3 folding table `64x32` · 4 bench `64x32` · 5 coin changer `32x64`

```
Next: a SHEET of 5 separate objects in a 3x2 grid, wide empty gaps between them (at least a quarter of an object), nothing touching or overlapping, each one whole and centred in its cell.
Every piece: furniture seen in 3/4 top-down view (front face and a little of the top), light from the top left, standing on its own, all at the same scale.
1. washing machine for a small Japanese laundry (ratio 1:1)
2. stacked dryer for a small Japanese laundry (ratio 1:2)
3. folding table for a small Japanese laundry (ratio 2:1)
4. bench for a small Japanese laundry (ratio 2:1)
5. coin changer for a small Japanese laundry (ratio 1:2)
No text, no numbers, no labels anywhere. Plain flat #D0D0D0 background, no ground, no shadows. Match the style of the attached image.
```
Save as `Design/art/in/g48_interior_laundry.png` → Claude: `node Design/art/split.js Design/art/in/g48_interior_laundry.png 32x32,32x64,64x32,64x32,32x64`

### G49 Interior Restaurant (chat "Interior")

Contents: 1 booth table with benches `96x64` · 2 table for two `64x64` · 3 food sample showcase `96x32` · 4 kitchen pass window `96x32`

```
Next: a SHEET of 4 separate objects in a 2x2 grid, wide empty gaps between them (at least a quarter of an object), nothing touching or overlapping, each one whole and centred in its cell.
Every piece: furniture seen in 3/4 top-down view (front face and a little of the top), light from the top left, standing on its own, all at the same scale.
1. booth table with benches for a small Japanese restaurant (ratio 3:2)
2. table for two for a small Japanese restaurant (ratio 1:1)
3. food sample showcase for a small Japanese restaurant (ratio 3:1)
4. kitchen pass window for a small Japanese restaurant (ratio 3:1)
No text, no numbers, no labels anywhere. Plain flat #D0D0D0 background, no ground, no shadows. Match the style of the attached image.
```
Save as `Design/art/in/g49_interior_restaurant.png` → Claude: `node Design/art/split.js Design/art/in/g49_interior_restaurant.png 96x64,64x64,96x32,96x32`

### G50 Interior Greengrocer (chat "Interior")

Contents: 1 slanted crate stand `96x64` · 2 fruit crate pile `64x32` · 3 scale counter `64x32`

```
Next: a SHEET of 3 separate objects in a 3x1 grid, wide empty gaps between them (at least a quarter of an object), nothing touching or overlapping, each one whole and centred in its cell.
Every piece: furniture seen in 3/4 top-down view (front face and a little of the top), light from the top left, standing on its own, all at the same scale.
1. slanted crate stand for a small Japanese greengrocer (ratio 3:2)
2. fruit crate pile for a small Japanese greengrocer (ratio 2:1)
3. scale counter for a small Japanese greengrocer (ratio 2:1)
No text, no numbers, no labels anywhere. Plain flat #D0D0D0 background, no ground, no shadows. Match the style of the attached image.
```
Save as `Design/art/in/g50_interior_greengrocer.png` → Claude: `node Design/art/split.js Design/art/in/g50_interior_greengrocer.png 96x64,64x32,64x32`

### G51 Interior Drugstore (chat "Interior")

Contents: 1 goods shelf `96x64`

```
Next: one object, centred, whole.
Every piece: furniture seen in 3/4 top-down view (front face and a little of the top), light from the top left, standing on its own, all at the same scale.
1. goods shelf for a small Japanese drugstore (ratio 3:2)
No text, no numbers, no labels anywhere. Plain flat #D0D0D0 background, no ground, no shadows. Match the style of the attached image.
```
Save as `Design/art/in/g51_interior_drugstore.png` → Claude: `node Design/art/split.js Design/art/in/g51_interior_drugstore.png 96x64`

### G52 Interior common (chat "Interior")

Contents: 1 door mat `64x32` · 2 potted plant `32x32` · 3 round wall clock `32x32` · 4 wall window with curtains `64x32` · 5 small rubbish bin `32x32` · 6 waiting bench `64x32`

```
Next: a SHEET of 6 separate objects in a 3x2 grid, wide empty gaps between them (at least a quarter of an object), nothing touching or overlapping, each one whole and centred in its cell.
Every piece: furniture seen in 3/4 top-down view (front face and a little of the top), light from the top left, standing on its own, all at the same scale.
1. a door mat (ratio 2:1)
2. a potted plant (ratio 1:1)
3. a round wall clock (ratio 1:1)
4. a wall window with curtains (ratio 2:1)
5. a small rubbish bin (ratio 1:1)
6. a waiting bench (ratio 2:1)
No text, no numbers, no labels anywhere. Plain flat #D0D0D0 background, no ground, no shadows. Match the style of the attached image.
```
Save as `Design/art/in/g52_interior_common.png` → Claude: `node Design/art/split.js Design/art/in/g52_interior_common.png 64x32,32x32,32x32,64x32,32x32,64x32`

## Item icons (chat "Items", all 1×1 → `32x32`)

### G53 Items 1 (chat "Items")

Contents: 1 ball `32x32` · 2 bento box `32x32` · 3 bill envelope with a window `32x32` · 4 loaf of bread `32x32` · 5 cake box `32x32` · 6 cap `32x32`

```
Next: a SHEET of 6 separate objects in a 3x2 grid, wide empty gaps between them (at least a quarter of an object), nothing touching or overlapping, each one whole and centred in its cell.
Every item: a single small object for an inventory icon, 3/4 top-down view, light from the top left, bold simple shape readable at 16x16, no hands.
1. a ball (ratio 1:1)
2. a bento box (ratio 1:1)
3. a bill envelope with a window (ratio 1:1)
4. a loaf of bread (ratio 1:1)
5. a cake box (ratio 1:1)
6. a cap (ratio 1:1)
No text, no numbers, no labels anywhere. Plain flat #D0D0D0 background, no ground, no shadows. Match the style of the attached image.
```
Save as `Design/art/in/g53_items_1.png` → Claude: `node Design/art/split.js Design/art/in/g53_items_1.png 32x32`

### G54 Items 2 (chat "Items")

Contents: 1 folded clean laundry `32x32` · 2 paper coffee cup `32x32` · 3 bag of dirty laundry `32x32` · 4 egg pack `32x32` · 5 fertilizer bag `32x32` · 6 flower bouquet `32x32`

```
Next: a SHEET of 6 separate objects in a 3x2 grid, wide empty gaps between them (at least a quarter of an object), nothing touching or overlapping, each one whole and centred in its cell.
Every item: a single small object for an inventory icon, 3/4 top-down view, light from the top left, bold simple shape readable at 16x16, no hands.
1. folded clean laundry (ratio 1:1)
2. a paper coffee cup (ratio 1:1)
3. a bag of dirty laundry (ratio 1:1)
4. an egg pack (ratio 1:1)
5. a fertilizer bag (ratio 1:1)
6. a flower bouquet (ratio 1:1)
No text, no numbers, no labels anywhere. Plain flat #D0D0D0 background, no ground, no shadows. Match the style of the attached image.
```
Save as `Design/art/in/g54_items_2.png` → Claude: `node Design/art/split.js Design/art/in/g54_items_2.png 32x32`

### G55 Items 3 (chat "Items")

Contents: 1 glasses `32x32` · 2 letter `32x32` · 3 library book `32x32` · 4 wrapped meat pack `32x32` · 5 pharmacy paper bag `32x32` · 6 melon pan `32x32`

```
Next: a SHEET of 6 separate objects in a 3x2 grid, wide empty gaps between them (at least a quarter of an object), nothing touching or overlapping, each one whole and centred in its cell.
Every item: a single small object for an inventory icon, 3/4 top-down view, light from the top left, bold simple shape readable at 16x16, no hands.
1. glasses (ratio 1:1)
2. a letter (ratio 1:1)
3. a library book (ratio 1:1)
4. a wrapped meat pack (ratio 1:1)
5. a pharmacy paper bag (ratio 1:1)
6. a melon pan (ratio 1:1)
No text, no numbers, no labels anywhere. Plain flat #D0D0D0 background, no ground, no shadows. Match the style of the attached image.
```
Save as `Design/art/in/g55_items_3.png` → Claude: `node Design/art/split.js Design/art/in/g55_items_3.png 32x32`

### G56 Items 4 (chat "Items")

Contents: 1 milk carton `32x32` · 2 yen notes `32x32` · 3 three loose mandarin oranges `32x32` · 4 parcel box with string `32x32` · 5 printed sheet `32x32` · 6 small shopping memo `32x32`

```
Next: a SHEET of 6 separate objects in a 3x2 grid, wide empty gaps between them (at least a quarter of an object), nothing touching or overlapping, each one whole and centred in its cell.
Every item: a single small object for an inventory icon, 3/4 top-down view, light from the top left, bold simple shape readable at 16x16, no hands.
1. a milk carton (ratio 1:1)
2. yen notes (ratio 1:1)
3. three loose mandarin oranges lying apart on their own, no bag (ratio 1:1)
4. a parcel box with string (ratio 1:1)
5. a printed sheet (ratio 1:1)
6. a small shopping memo (ratio 1:1)
No text, no numbers, no labels anywhere. Plain flat #D0D0D0 background, no ground, no shadows. Match the style of the attached image.
```
Save as `Design/art/in/g56_items_4.png` → Claude: `node Design/art/split.js Design/art/in/g56_items_4.png 32x32`

### G57 Items 5 (chat "Items")

Contents: 1 shuttlecock `32x32` · 2 kitchen sponge `32x32` · 3 train pass card `32x32` · 4 tied trash bag `32x32` · 5 USB stick `32x32` · 6 folded umbrella `32x32`

```
Next: a SHEET of 6 separate objects in a 3x2 grid, wide empty gaps between them (at least a quarter of an object), nothing touching or overlapping, each one whole and centred in its cell.
Every item: a single small object for an inventory icon, 3/4 top-down view, light from the top left, bold simple shape readable at 16x16, no hands.
1. a shuttlecock (ratio 1:1)
2. a kitchen sponge (ratio 1:1)
3. a train pass card (ratio 1:1)
4. a tied trash bag (ratio 1:1)
5. a USB stick (ratio 1:1)
6. a folded umbrella (ratio 1:1)
No text, no numbers, no labels anywhere. Plain flat #D0D0D0 background, no ground, no shadows. Match the style of the attached image.
```
Save as `Design/art/in/g57_items_5.png` → Claude: `node Design/art/split.js Design/art/in/g57_items_5.png 32x32`

### G58 Items 6 (chat "Items")

Contents: 1 wallet `32x32`

```
Next: one object, centred, whole.
Every item: a single small object for an inventory icon, 3/4 top-down view, light from the top left, bold simple shape readable at 16x16, no hands.
1. a wallet (ratio 1:1)
No text, no numbers, no labels anywhere. Plain flat #D0D0D0 background, no ground, no shadows. Match the style of the attached image.
```
Save as `Design/art/in/g58_items_6.png` → Claude: `node Design/art/split.js Design/art/in/g58_items_6.png 32x32`

## UI

UI mocks are whole screens, one per picture: section 12 of `gemini-prompts-ready.md` (11 prompts).

## Redo after batch 1 (2026-12-09)

Lesson from batch 1: thin wires, mesh, see-through frames and thin poles break at 32 px (the grey background
shows through and the shape falls apart). Ask for **solid, chunky shapes with thick parts** for small props.
Paste in the same chat as the original group, with its approved sheet attached.

### G01b Home extras redo (chat "Home") → `Design/art/in/g01b_home_extras.png`, sizes `96x64,32x48`
```
Next: a SHEET of 2 separate objects side by side, wide empty gap between them, nothing touching.
Draw them with SOLID, CHUNKY shapes: no see-through mesh, no thin wires, no gaps you can see the background through,
thick simple parts, readable when shrunk to a tiny sprite. 3/4 top-down view, light from the top left.
1. a Japanese neighbourhood garbage station: a low wide box with SOLID green metal panels (no mesh) and a closed
   green lid, three tied white garbage bags piled on top of the lid (ratio 3:2)
2. a SOLID grey metal umbrella stand shaped like a small box (closed sides, no bars), with two folded umbrellas,
   one blue and one white, sticking out of the top (ratio 2:3)
No text, no numbers, no labels. Plain flat #D0D0D0 background, no ground, no shadows. Match the style of the attached image.
```

### G24b / G25b Props redo (chat "Props") → `Design/art/in/g25b_props_redo.png`, sizes `64x32,32x64`
```
Next: a SHEET of 2 separate objects side by side, wide empty gap between them, nothing touching.
Draw them with SOLID, CHUNKY shapes: thick posts and frames (at least as thick as a finger on a person), no thin
wires, no see-through gaps, readable when shrunk to a tiny sprite. 3/4 top-down view, light from the top left.
1. a short bicycle parking rack made of thick grey metal loops, with ONE red bicycle parked in it, seen from the
   front-side (ratio 2:1)
2. a Japanese railway crossing signal: ONE thick black-and-yellow striped post, a big black X sign near the top,
   TWO big round red lamps under it, and a short thick yellow-black barrier arm pointing to the side (ratio 1:2)
No text, no numbers, no labels. Plain flat #D0D0D0 background, no ground, no shadows. Match the style of the attached image.
```

### G20b Young couple redo (chat "People") → `Design/art/in/g20b_couple.png`, size `32x64`
```
Next: a SHEET of 2 separate characters side by side, wide empty gap between them, NOT holding hands, not touching.
Every character: full body, standing, front view, arms down, chibi proportions (head about one third of the
height), two dot eyes, the SAME scale and height as the characters in the attached image.
1. a young man in his 20s, casual red jacket, jeans (ratio 1:2)
2. a young woman in her 20s, light pink coat, long brown hair (ratio 1:2)
No text, no numbers, no labels. Plain flat #D0D0D0 background, no ground, no shadows. Match the style of the attached image.
```

### G17 People 2 (not made yet; Ken already exists as `single_ken`) → `Design/art/in/g17_people_2.png`, size `32x64`
```
Next: a SHEET of 5 separate characters in one row, wide empty gaps between them, nothing touching.
Every character: full body, standing, front view, arms down, chibi proportions (head about one third of the
height), two dot eyes, the SAME scale and height as the characters in the attached image. Items they carry stay
close to the body (inside the character's width).
1. Mrs. Suzuki: a housewife in her 40s, short curly brown hair, beige coat, small shopping basket in one hand (ratio 1:2)
2. Mr. Tanaka: an office worker in his 30s, navy suit, red tie, briefcase in one hand (ratio 1:2)
3. Grandpa Kimura: a retired grandfather, white hair, green knitted vest over a white shirt, brown walking cane (ratio 1:2)
4. Ms. Yamada: a librarian in her 30s, long black hair, round glasses, pale yellow cardigan, two books held at the chest (ratio 1:2)
5. a young office worker woman, grey suit jacket and skirt, short black bob hair, small shoulder bag (ratio 1:2)
No text, no numbers, no labels. Plain flat #D0D0D0 background, no ground, no shadows. Match the style of the attached image.
```

## Redo interiors straight (front-facing), after batch 2 (2026-12-09)

Batch 2 came out isometric (rotated 45°), which does not match the straight room floors and the buildings.
Send this once in the "Interior" chat (attach `palette.png` and one approved building, e.g. `out/g08_shops_2_1_224x160.png`),
then paste G31–G52 again unchanged and save each as `g<NN>b_<same name>.png`:

```
From now on draw every object in the same view as the attached building: STRAIGHT front-facing 3/4 top-down view.
The front side faces the viewer straight on and is parallel to the bottom edge of the picture, the top surface is
visible above it, left and right sides are NOT visible. NO isometric, NO diagonal, NO rotation, no perspective
vanishing to the sides. Long counters and shelves are wide horizontal rectangles. Use ONLY colours from the attached
palette. Reply "OK".
```

### G59 Items redo (chat "Items", after G55–G57) → `Design/art/in/g59_items_redo.png`, size `32x32`

Glasses lost their thin frame at 32 px, the yen notes looked like dollars, the printed sheet vanished into the
background, the umbrella was too thin. Attach the G57 sheet.

```
Next: a SHEET of 4 separate objects in a 2x2 grid, wide empty gaps between them (at least a quarter of an object), nothing touching or overlapping, each one whole and centred in its cell.
Every item: a single small object for an inventory icon, 3/4 top-down view, light from the top left, bold simple shape readable at 16x16, no hands, solid chunky shapes with thick parts, no thin wires.
1. a pair of folded reading glasses with a THICK chunky black frame, small round lenses, arms folded behind the lenses, compact solid shape (ratio 1:1)
2. a small stack of Japanese yen banknotes, beige and light blue, plain, no portrait, no symbols (ratio 1:1)
3. a printed A4 sheet with a few thick dark grey lines, slightly curled corner, with a thin dark outline so it stands out from a light background (ratio 1:1)
4. a closed folded umbrella, thick, dark green with a light strap, curved wooden handle (ratio 1:1)
No text, no numbers, no labels anywhere. Plain flat #D0D0D0 background, no ground, no shadows. Match the style of the attached image.
```
Save as `Design/art/in/g59_items_redo.png` → Claude: `node Design/art/split.js Design/art/in/g59_items_redo.png 32x32`

### G60 Ground tiles in the town style (chat "Town") → `Design/art/in/g60_ground.png`, tiles `32x32`
Attach `Design/art/in/town_target_day.jpg` as the style reference.

```
Using the attached town picture as the exact style and colour reference, make a pixel art GROUND TEXTURE SHEET for a
top-down 3/4 view Japanese town game. Plain flat white background. No buildings, no people, no cars, no trees, no text.

Draw 12 separate square swatches in a 4x3 grid, each swatch big (about 400x400 px) and clearly separated by white space.
Each swatch is a seamless repeating texture seen straight from above, same light from the top-left as the reference:
1. grass (short lawn, small darker tufts)        2. asphalt road (plain, no lines)
3. asphalt road with a white dashed centre line  4. grey sidewalk paving stones
5. warm red-brown brick paving (shopping arcade) 6. sandy dirt path / park ground
7. railway ballast gravel (brown-grey stones)     8. railway track: two steel rails left-right on wooden sleepers over gravel
9. level crossing: concrete slabs between the rails 10. river water (blue, small light ripples)
11. stone river embankment wall top               12. school ground (packed sand)

Clean pixel art, crisp 1-pixel edges, no blur, no gradients beyond 3-4 shades per colour, no outline around the swatches.
```

### G61 Edges and curbs (chat "Town", after G60) → `Design/art/in/g61_edges.png`
Attach `Design/art/in/town_target_day.jpg` and the G60 result. Long straight strips only: the corners are made in code.

```
Same pixel art style and colours as the attached pictures (top-down 3/4 view Japanese town, light from the top-left).
Plain flat white background, no text, no people, no cars, no buildings.

Draw 8 long horizontal STRIPS, one under the other, each about 1600 px wide, clearly separated by white space.
Each strip repeats seamlessly left-right. Seen in 3/4 view, so raised things show their top AND their front face:
1. sidewalk along a road: grey paving stones on top, a raised concrete curb at the bottom edge showing its light top
   and darker front face, then a thin strip of asphalt with a soft shadow under the curb  (strip height about 260 px)
2. the same sidewalk seen from the other side: asphalt at the TOP, curb front face hidden, only the curb top line
   (strip height about 200 px)
3. grass lawn meeting a paved sidewalk: grass on top, a low dark-green edge with a few tufts hanging over the paving
   (strip height about 200 px)
4. river embankment: stone paving on top, then a tall vertical stone retaining wall face going down into the water,
   dark wet line and small ripples at the bottom (strip height about 400 px)
5. railway embankment: gravel top, low concrete edge, a green hedge strip along it (strip height about 260 px)
6. shopping arcade brick paving meeting the road: brick on top, a thin granite edge, then asphalt (about 200 px)
7. dirt park ground meeting grass: sandy dirt on top, soft uneven grass edge (about 200 px)
8. plain asphalt road in NEUTRAL grey (not blue), very subtle speckles, with a white solid edge line near the bottom
   (about 200 px)

Clean pixel art, crisp edges, no blur, 3-5 shades per colour, same scale as the G60 tiles.
```

### G62 Level crossing parts (chat "Town", after G60/G61) → `Design/art/in/g62_crossing.png`
Attach `Design/art/in/town_target_day.jpg` and the G60 ground sheet. Separate parts so the arm can turn in the game.
Game sizes after pixelize: pole 32x96, gearbox 32x48, arm 148x16 (and 116x16), lamp glow 12x12.

```
Same pixel art style, shading and outline as the attached town pictures (top-down 3/4 view Japanese town, light from
the top-left, textured, soft shading, dark brown-grey outlines, not flat cartoon colours).
Plain flat white background, no ground, no road, no text, no shadows on the ground.

A Japanese railway level crossing (fumikiri) drawn as SEPARATE PARTS, well spaced, each part alone:
1. the warning pole, standing upright, seen from the front in 3/4 view: yellow and black crossbuck X sign on top,
   a small speaker horn, two round red lamps side by side (lamps OFF, dark red), a small black box with two red arrows,
   a grey control box, a black and yellow striped post, concrete foot. Tall and thin, about 1 : 3 width to height.
2. the same pole again with BOTH lamps ON (bright red with a glow).
3. the barrier mechanism box alone: a squat grey-and-yellow striped housing with the motor box on top, about 2 : 3.
4. the barrier arm alone, lying perfectly HORIZONTAL: long thin pole with yellow and black diagonal stripes, a heavy
   counterweight at the left end, a small red reflector at the right end, a small red tag hanging under it.
   Very long and thin, about 9 : 1.
5. a single round red lamp glow, seen from the front, alone.
```

### G63 Trees, fields and the river bridge (chat "Town", after G60–G62) → `Design/art/in/g63_nature.png`
Attach `Design/art/in/town_target_day.jpg` and the G60 ground sheet. Game sizes after pixelize: trees 64x96 (2x3 tiles),
bamboo clump 64x96, bush 32x32; swatches become 4x4-tile ground tiles; the bridge is a 4-tile-wide road bridge.

```
Same pixel art style, shading and outlines as the attached town pictures (top-down 3/4 view Japanese town, light from
the top-left, soft shading, textured, not flat). Plain flat white background, no text, no people.

PART A - single objects, each alone and well spaced, each with a soft dark oval shadow on the ground under it:
1. cherry blossom (sakura) tree in full bloom, trunk visible, about 2 wide : 3 tall
2. round green deciduous tree, about 2 : 3
3. dark green Japanese pine / cedar tree for a hill forest, about 2 : 3
4. a clump of green bamboo, tall and thin, about 2 : 3
5. a small round green bush, about 1 : 1

PART B - square ground textures seen straight from above, each about 400x400 px, seamless when repeated:
6. vegetable field: straight rows of green leafy crops on brown soil
7. rice paddy: shallow water with neat rows of young green rice
8. bamboo grove floor: dry leaves and soil with a few small shoots
9. flower garden: dark soil with small colourful flowers and green leaves

PART C - a concrete road bridge over a river, seen from above in 3/4 view, the road runs straight up and down:
10. a vertical strip about 500 px wide and 1000 px tall that repeats seamlessly top to bottom: grey asphalt deck in the
    middle, a raised sidewalk on each side, low concrete parapet walls with their top and inner face along both edges,
    lamp posts every so often
11. the same bridge seen where it meets the riverbank: the deck, the parapets ending, and the bridge's side face and
    one pillar going down into the blue water, about 500 x 500 px
```

### G64 Lot props for the south blocks (chat "Town", after G60–G63) → `Design/art/in/g64_lot_props.png`
Attach `town_target_day.jpg` (style). One sheet, **transparent background** (or plain flat #FFFFFF if transparency is
not possible), every object separate with empty space around it, no text, no labels, no ground under the objects,
no drop shadows on the background.

```
Pixel art sprite sheet, same style, palette and top-down 3/4 view as the attached town picture (cozy Japanese small
town, soft shading, dark outlines). Transparent background. Every object separate, with clear empty space between
them, no text, no labels, no ground tiles. Draw:
Row 1 - low trimmed hedge: one straight segment that tiles left-right seamlessly (1 tile wide, about half a tile tall),
        its left end cap, its right end cap, and a corner piece.
Row 2 - small round tree (about 1 tile wide, 2 tiles tall), small dark conifer (same size), a flowering shrub with
        pink flowers, a tall bush with leaves (1 tile).
Row 3 - wooden park bench seen from the front-top, a wooden park bench seen from the side, a stone flower planter box
        with red flowers, two clay flower pots with plants, a small stone garden lantern.
Row 4 - green wire-mesh school fence: one straight segment that tiles left-right seamlessly, its end post, and a
        double school gate with two square stone pillars.
Row 5 - low wooden garden fence segment that tiles left-right, a small vegetable plot (2x2 tiles, rows of green
        vegetables in brown soil with a wooden border), a concrete utility pole with a little crossbar (1 tile wide,
        3 tiles tall), a green public trash/recycling box.
Row 6 - raised ground: a low stone retaining wall face (front view, about half a tile tall, light grey cut stone with
        a paved top edge) as one straight segment that tiles left-right seamlessly, its left end and right end; and
        stone stairs going up into the raised ground (seen from the front, 2 tiles wide and 1.5 tiles deep, grey stone
        steps with a thin metal handrail on each side), plus the same stairs 3 tiles wide.
```

### G65 Paved stairs and raised paving edges (chat "Town") → `Design/art/in/g65_stairs.png`
Attach `town_target_day.jpg` and `ref_stairs_plaza.png` (the stairs in the town picture, zoomed). Transparent background.

```
Pixel art tile pieces, exactly the style of the stairs in the attached pictures: top-down 3/4 view, light grey stone
paving, grey stone steps seen from above as horizontal step lines, thin raised stone side walls along the stairs,
thin stone curb along the edge of the raised paving. Transparent background, every piece separate with empty space
around it, no text, no grass, no props. Draw:
1. a straight flight of steps going up (north), 2 tiles wide and 2 tiles long, with a thin side wall on both sides
2. the same flight 3 tiles wide
3. the stone curb edge of a raised paved area, as a straight horizontal strip 4 tiles long that tiles left-right
   seamlessly (the raised side above, the lower side below)
4. the same curb as a straight vertical strip 4 tiles long that tiles up-down seamlessly
5. the four curb corners (outer top-left, top-right, bottom-left, bottom-right) and two inner corners
6. a stepped stair like in the picture: three short flights going up diagonally to the left, each 1 tile wide
```

### G66 Buildings of the south blocks (one building per picture, chat "Buildings") → `Design/art/in/g66_<id>.png`
Attach `town_target_day.jpg` each time and say which building in it to copy. Plain flat white background, the
building alone, front view from slightly above (3/4 top-down), no ground, no shadow on the background, no text
outside the building. At least 1000 px wide. Same prompt per building, only the name and size change:

```
Pixel art, same style as the attached town picture. Draw only the <BUILDING> from the picture, alone, centred, front
view from slightly above. Plain white background, no ground tiles, no other objects. The picture must have the
proportions <W>:<H> (width : height) and the building fills it edge to edge.
```

| File | Building | W:H (tiles) |
|---|---|---|
| g66_26.png | dagashiya (candy shop, red tiled roof, shop sign, sweets in front) | 5:5 |
| g66_2g.png | two-storey Japanese house with dark tiled roof | 5:5 |
| g66_19b.png | small garbage station hut with green roof | 3:2 |
| g66_36.png | small Inari shrine with a red torii in front | 5:5 |
| g66_12a.png | elementary school (cream building, clock in the middle) | 14:6 |

### G67 Buildings of the north block (samurai street, temple, castle; one building per picture, chat "Buildings") → `Design/art/in/g67_<id>.png`
Attach `town_target_day.jpg` each time and say which building in it to copy (top row of the picture). Same rules as
G66: transparent background (or plain flat white), the building alone, front view from slightly above (3/4
top-down), orthographic, no ground, no shadow, no text. At least 1000 px wide.

```
Pixel art, same style as the attached town picture. Draw only the <BUILDING> from the top row of the picture, alone,
centred, front view from slightly above (3/4 top-down view, orthographic, no perspective), the front facing the
viewer, the roof seen a little from above. Light from the top left. Transparent background, no ground tiles, no
shadow, no other objects, no text. The picture must have the proportions <W>:<H> (width : height) and the building
fills it edge to edge.
```

| File | Building | W:H (tiles) |
|---|---|---|
| g67_2p.png | two-storey samurai house: wide dark blue-grey tiled roof, white plaster walls, dark wooden beams and lattice windows, wooden entrance in the middle | 6:5 |
| g67_29.png | temple main hall: dark tiled roof with curved eaves, wooden front with a short stair and offering box in the middle | 6:5 |
| g67_29g.png | temple front gate (small roofed gate building, dark tiled roof, open wooden doors in the middle) | 4:3 |
| g67_28.png | wide castle with lower wings on both sides, like in the picture, on a tall grey stone base (white walls, dark layered roofs, small windows) | 8:6 |

### G68 Walls, gates and small props of the north block (chat "Town") → `Design/art/in/g68_north_props.png`
Attach `town_target_day.jpg`. One sheet, transparent background, every object separate with empty space around it.

```
Pixel art sprite sheet, same style, palette and top-down 3/4 view as the top row of the attached town picture
(samurai street, temple and graveyard). Transparent background. Every object separate, with clear empty space
between them, no text, no labels, no ground tiles, no shadows. Light from the top left. Draw:
Row 1 - white plaster wall with a dark tiled roof cap (like behind the samurai houses, about 1 tile tall): one
        straight segment 4 tiles long that tiles left-right seamlessly, its left end, its right end, and a corner piece.
Row 2 - small roofed samurai gate in that wall (2 tiles wide, about 2 tiles tall, dark tiled roof, closed wooden doors).
Row 3 - grey stone temple wall with a dark tiled cap: one straight segment 4 tiles long that tiles left-right
        seamlessly, the same wall as a vertical segment that tiles up-down, and a corner piece.
Row 4 - four different small grey Japanese gravestones (each about 1 tile, tall stone on a base), a small stone
        lantern, a pair of stone guardian lions (komainu, left and right).
Row 5 - small Japanese garden pine (matsu) with a crooked trunk and flat cloud-shaped green layers (about 2 tiles wide,
        2 tiles tall), and a round dense deciduous forest tree like the forest in the picture (2x3 tiles).
```

### G69 Ground of the north block (chat "Town", after G60) → `Design/art/in/g69_north_ground.png`
Attach `town_target_day.jpg` and the G60 ground sheet. Transparent background, every piece separate.

```
Pixel art ground pieces, same style as the attached town picture, top-down 3/4 view, 32 px per tile. Transparent
background, every piece separate with empty space around it, no text, no props. Draw:
1. rice paddy: a flooded field 4x4 tiles, light blue water with short green rice shoots in rows, that tiles
   seamlessly in both directions
2. the grass bund (raised earth path) around a paddy: one straight horizontal strip 4 tiles long that tiles
   left-right, the same as a vertical strip that tiles up-down, and the four corners
3. rock cliff face of the castle hill: grey-brown rock with grass on the top edge, a straight strip 4 tiles long and
   2 tiles tall that tiles left-right seamlessly, its left end and its right end
4. dirt stairs going up the cliff (seen from the front, 2 tiles wide, 2 tiles tall, earth steps with wooden edges)
```

### G70-G76 North block, second pass (2026-12-16, after Oput's review: nothing guessed, natural ground and woods)
Oput's review of the north layout: tea house still old, temple wall wrong, walls missing between the samurai houses,
the canal crossings need bridges, and the woods, bamboo, paddies, dirt paths and castle hill look placed by hand. So
the woods, bamboo and castle hill become painted pieces (ground layer, the player never walks inside them) instead of
single trees, and every missing piece is drawn by Gemini. Each prompt: attach the crop from `Design/art/in/ref_crops/`
named in the table (cut from `town_target_day.jpg`, 4x) **and** `town_target_day.jpg` itself for the style.

| File (`Design/art/in/`) | Attach | Chat | What |
|---|---|---|---|
| g70_teahouse.png | ref_crops/teahouse.png | Buildings | tea house as in the picture |
| g71_canal_bridge.png | ref_crops/canal_bridge.png | Town | the short bridges where the streets cross the canal |
| g72_walls.png | ref_crops/temple.png, ref_crops/samurai_front.png, g68_north_props.png | Town | temple wall and samurai wall pieces |
| g73_castle_hill.png | ref_crops/castle_hill.png | Town | the castle hill painted as one piece, without the castle |
| g74_woods.png | ref_crops/woods.png | Town | the woods behind the samurai houses, seamless left-right |
| g75_bamboo.png | ref_crops/bamboo.png, ref_crops/bamboo_east.png | Town | bamboo grove, seamless left-right |
| g76_paddies.png | ref_crops/paddies.png, ref_crops/farm_lane.png, ref_crops/samurai_front.png | Town | paddy, dirt lanes, sand courtyard |

**G70 tea house** (proportions 4:3)
```
Pixel art, same style as the attached town picture. Draw only the tea house shown in the attached close-up (dark
blue-grey tiled roof, wooden front with sliding doors and two small paper signs, a red paper umbrella over a red
bench on its right side, two small round bushes in front), alone, centred, front view from slightly above (3/4
top-down view, orthographic, no perspective). Light from the top left. Transparent background, no ground tiles, no
shadow, no text. The picture must have the proportions 4:3 (width : height) and the tea house with its umbrella
fills it edge to edge.
```

**G71 canal bridges** (proportions 16:9)
```
Pixel art, same style and top-down 3/4 view as the attached town picture. Draw the short road bridge shown in the
attached close-up, where a street crosses the narrow canal: a flat light grey concrete deck with a low light grey
railing (posts and a rail) along its left and right edges, seen from above. Draw two of them side by side with empty
space between: one 3 tiles wide, one 4 tiles wide, both 3 tiles long (north-south). Only the deck and the railings:
transparent background, no water, no road, no grass, no shadow, no text. 1 tile = the width of a person.
```

**G72 walls** (proportions 4:3)
```
Pixel art sprite sheet, same style, palette and top-down 3/4 view as the attached town picture. Transparent
background, every piece separate with empty space around it, no text, no ground, no shadow. Light from the top left.
Row 1 - the temple yard wall from the attached temple close-up (white plaster under a dark blue-grey tiled cap, as
        high as half a person): a straight front segment 4 tiles long that tiles left-right seamlessly; the same wall
        running away from the viewer, seen from above (only its tiled cap with a thin white edge, a third of a tile
        wide), 2 tiles long, tiling up-down seamlessly; its four corners (front-left, front-right, back-left,
        back-right).
Row 2 - the samurai wall from the attached sheet (white plaster panels, wooden posts, dark tiled cap): the same wall
        running away from the viewer, seen from above, 2 tiles long, tiling up-down seamlessly; its four corners; a
        short front piece 1 tile long and one 2 tiles long that closes the gap between two houses (as between the
        samurai houses in the attached close-up).
```

**G73 castle hill** (proportions 3:2)
```
Pixel art, same style as the attached town picture. Redraw the attached close-up of the castle hill at much higher
resolution, keeping the composition exactly: the same forest of round trees, the same winding dirt path from the
street on the left up to the plateau, the same earthy cliffs round the plateau, the stone lantern. Remove the castle:
where it stands, draw plain grass on the plateau, a little wider than the castle. No buildings, no people, no text.
Top-down 3/4 view, orthographic, light from the top left. The picture must have the proportions 3:2 and show
exactly the area of the close-up, edge to edge.
```

**G74 woods** (proportions 16:9)
```
Pixel art, same style as the attached town picture. Dense woods like the attached close-up of the woods behind the
samurai houses: round and slightly conical trees of two or three greens, packed so no ground shows between the
crowns, the bottom edge showing the trunks standing on grass. Top-down 3/4 view, light from the top left. It must
tile left-right seamlessly (the left edge continues the right edge). Only woods: no wall, no buildings, no text.
The picture has the proportions 16:9; the trees are the size of the trees in the picture (a crown about 2 tiles
wide, a tile is the width of a person).
```

**G75 bamboo** (proportions 16:9)
```
Pixel art, same style as the attached town picture. A dense bamboo grove like the attached close-ups: tall green
stalks packed tightly, leaves at the top, the stalk bases standing on grass along the bottom edge, soft leafy top
edge. Top-down 3/4 view, light from the top left. It must tile left-right seamlessly. Transparent background above
the leaf tops, no other objects, no text. The picture has the proportions 16:9, the grove fills its width.
```

**G76 paddies and dirt** (proportions 4:3)
```
Pixel art sprite sheet, same style, palette and top-down 3/4 view as the attached town picture. Transparent
background, every piece separate with empty space around it, no text, no shadow. Light from the top left.
1 - one flooded rice paddy like in the attached close-up: water with rows of young rice inside a raised grass bund
    with rounded corners, 6 tiles wide and 2 tiles tall.
2 - the dirt farm lane from the attached close-up: 3 tiles wide, 4 tiles long, running up-down, natural uneven
    grass edges, tiling up-down seamlessly.
3 - the narrow dirt lane between the paddies: 1.5 tiles wide, 3 tiles long, running up-down, tiling up-down
    seamlessly.
4 - the sandy courtyard patch between the samurai houses in the attached close-up: an irregular rounded patch about
    4 tiles wide and 3 tiles tall, grass tufts on its edges.
```

### G79 Small hall in the temple graveyard (replaces TempleShrine, which was only the big hall shrunk)

Attach `Design/art/in/ref_crops/temple_shrine.png` (close-up) and `Design/art/in/town_target_day.jpg`. Save as `g79_temple_shrine.png`.

```
Pixel art, same style as the attached town picture. Draw only the small hall shown in the attached close-up (the
little building at the back of the temple graveyard): one storey, a single wide dark blue-grey tiled roof with a
plain ridge (no second roof, no curved front gable), a dark wooden front with open slatted doors and a small altar
inside, a low grey stone base with one step. Alone, centred, front view from slightly above (3/4 top-down view,
orthographic, no perspective), the roof seen a little from above. Light from the top left. Transparent background,
no ground, no shadow, no graves, no text. The picture must have the proportions 5:4 (width : height) and the
building fills it edge to edge.
```

### G81-G82 School buildings of the north-east block (2026-12-17; one building per picture, chat "Buildings")

Attach the close-up and `Design/art/in/town_target_day.jpg` to each.

**G81 high school** → `g81_high_school.png` (attach `ref_crops/school_high.png`)
```
Pixel art, same style as the attached town picture. Draw only the school building shown in the attached close-up
(Japanese high school: long four-storey beige concrete building, flat roof with a low parapet, rows of blue windows,
a taller centre tower with a round clock, glass entrance doors at the bottom of the tower, small round bushes in
planters along the front), alone, centred, front view from slightly above (3/4 top-down view, orthographic, no
perspective), the roof seen a little from above. Light from the top left. Transparent background, no ground, no
shadow, no trees, no text. The picture must have the proportions 11:7 (width : height) and the building fills it
edge to edge.
```

**G82 junior high school** → `g82_junior_high.png` (attach `ref_crops/school_junior.png`)
```
Pixel art, same style as the attached town picture. Draw only the school building shown in the attached close-up
(Japanese junior high school: long four-storey beige concrete building, flat roof with a low parapet, rows of blue
windows, a taller centre tower with a school emblem instead of a clock, glass entrance doors at the bottom of the
tower, small round bushes in planters along the front), alone, centred, front view from slightly above (3/4 top-down
view, orthographic, no perspective), the roof seen a little from above. Light from the top left. Transparent
background, no ground, no shadow, no trees, no text. The picture must have the proportions 11:7 (width : height) and
the building fills it edge to edge.
```

### G85 Grass edge overlay (reusable on any ground: field dirt, path, sand)
Attach: `Design/art/in/town_target_day.jpg` and `Design/art/in/g83_school_kit.png` (for the style). Save as `g85_grass_edges.png`.
The grass is drawn on a transparent background, so the same pieces lie over the school ground, the dirt paths and the
sand: the ground under them shows through where there is no grass.
```
Pixel art tile set, same style and palette as the attached town picture, top-down view, 32 px per tile drawn large
(one tile = one square of a strict grid). A grass patch edge set ("autotile") for laying grass over bare ground: only
the grass is drawn, the outside of the grass is fully transparent (no dirt, no sand, no ground colour). The grass edge is
a soft natural border with small tufts and a few single blades poking out, a slightly darker rim, no hard outline.
Draw these 13 tiles on a strict grid with no gaps and no frames, every tile the same square size:
Row 1-3, a 3x3 block that forms one grass patch with rounded corners: top-left outer corner, top edge, top-right outer
corner / left edge, full grass (no edge), right edge / bottom-left outer corner, bottom edge, bottom-right outer corner.
Row 4, four inner corners (grass on three quarters, bare in one corner): bare top-left, bare top-right, bare
bottom-left, bare bottom-right.
The full grass tile and every edge must tile seamlessly with its neighbours (edges repeat left-right or up-down).
Transparent background outside the grass. No text, no labels, no shadow, no props.
```

### G95 Farm house right of the elementary school (east, x 51..56; replaces the bare vegetable garden corner)

Attach: `Design/art/in/ref_crops/farm_house.png` + `Design/art/in/town_target_day.jpg`. Save as `g95_farm_house.png`.

```
Pixel art, same style as the attached town picture. Draw only the small farm house shown in the attached close-up:
a one-storey Japanese country house with a dark blue tiled gable roof (ridge running front to back, as in the
close-up), cream plaster walls with dark wooden posts, a wooden double door on the left of the front, one window with
a wooden frame on the right, a small sign under the roof, a stone step at the door. Alone, centred, front view from
slightly above (3/4 top-down view, orthographic, no perspective), the roof seen a little from above. Light from the
top left. Transparent background, no ground, no garden, no fence, no trees, no shadow, no text. The picture must have
the proportions 1:1 and the house fills it edge to edge.
```

### G101 City hall (shiyakusho, west column; replaces the grey blockout, building 23)
Attach `Design/art/in/ref_crops/west_city_hall.png` and `town_target_day.jpg`. Save as `g101_city_hall.png`.
```
Pixel art, same style as the attached town picture. Draw only the city hall shown in the attached close-up: a wide
two-storey civic building with beige walls, a flat grey roof with a few small roof units, a central clock tower
slightly taller than the rest with a round white clock, blue windows in rows, a glass double entrance with a small
canopy and three stone steps in the middle, a long low hedge in front on each side of the entrance. Alone, centred,
front view from slightly above (3/4 top-down view, orthographic, no perspective), the roof seen a little from above.
Light from the top left. Transparent background, no ground, no street lamp, no shadow, no text. The picture must have
the proportions 3:2 and the building fills it edge to edge.
```

### G102 Traditional town house (west column houses 2e, 2f, 2l, 2m; replaces the modern blockout houses)
Attach `Design/art/in/ref_crops/west_houses.png` and `town_target_day.jpg`. Save as `g102_town_house.png`.
```
Pixel art, same style as the attached town picture. Draw only one of the two-storey traditional Japanese town houses
shown in the attached close-up: dark blue-grey tiled roofs (a hip roof on top and a small tiled roof between the
floors), white plaster upper wall with a small wooden window, dark wooden lower wall with a wooden sliding entrance
door in the middle and a lattice window on each side. Alone, centred, front view from slightly above (3/4 top-down
view, orthographic, no perspective), the roof seen a little from above. Light from the top left. Transparent
background, no ground, no garden, no fence, no shadow, no text. The picture must have the proportions 1:1 and the
house fills it edge to edge.
```

### G103 Ploughed field ground (west column field between the city hall and the railway)
Attach `Design/art/in/ref_crops/west_field.png` and `town_target_day.jpg`. Save as `g103_ploughed_field.png`.
```
Pixel art ground texture, same style and palette as the attached town picture, top-down view. A bare ploughed farm
field of brown soil with straight furrows running left to right, as in the attached close-up, no plants, no fence,
no objects. It must tile seamlessly in both directions (the left edge continues the right edge, the top edge
continues the bottom edge). Square picture, 1:1, the soil fills it edge to edge. No text, no border.
```

### G104 Park kit (west column park): wooden picket fence pieces and small wooden tables
Attach `Design/art/in/ref_crops/west_park.png`, `town_target_day.jpg` and `g100_farm_parking_kit.png`. Save as
`g104_park_kit.png`.
```
Pixel art sprite sheet, same style and palette as the attached town picture and the attached kit, top-down 3/4 view,
32 px per tile drawn large. Transparent background, every piece separate with empty space around it, no text, no
ground, no shadow. Light from the top left. Draw, like the park in the attached close-up:
Row 1 - a low brown wooden picket fence: a straight front piece 2 tiles long that tiles left-right seamlessly; the
same fence running away from the viewer, seen from the side and above (posts and rails in a vertical line), 2 tiles
long, tiling up-down seamlessly; its four corners (front-left, front-right, back-left, back-right); an end post.
Row 2 - a small square wooden park table seen from above (about 1 tile), and a wooden park bench seen from the front
(about 2 tiles wide) like the two in the close-up.
```

### Canal blocks in the Kurashiki Bikan style (decided 2026-12-18; replaces the first G105-G108 draft)
Inspiration only (white kura with namako walls, lattice merchant houses, willow canal, stone bridges); no real
building copied. Every prompt: attach `Design/art/in/town_target_day.jpg` for the style.

### G105 Kura storehouse (two variants)
Save as `g105_kura.png`.
```
Pixel art, same style and palette as the attached town picture. Two traditional Japanese kura storehouses side by
side with empty space between them, like the old canal quarter of Kurashiki: white plaster upper walls, the lower
walls in a namako pattern (dark grey square tiles with raised white plaster lines in a diagonal lattice), a heavy dark
grey tiled gable roof, small barred windows with thick white shutters. Left one: two storeys, the gable facing the
viewer, a thick plaster door. Right one: one and a half storeys, the long side facing the viewer, a wooden door with a
short tiled awning. Front view from slightly above (3/4 top-down view, orthographic, no perspective), the roofs seen a
little from above. Light from the top left. Transparent background, no ground, no shadow, no text. The picture must
have the proportions 2:1; each building about 4 tiles wide.
```

### G106 Machiya merchant houses (two variants)
Save as `g106_machiya.png`.
```
Pixel art, same style and palette as the attached town picture. Two traditional two-storey Japanese merchant houses
(machiya) side by side with empty space between them, like the old canal quarter of Kurashiki: dark grey tiled roof
with a low eave over the ground floor, fine dark wooden lattice (koshi) over the ground floor front, white plaster
upper storey with a long low lattice window (mushiko mado), a noren curtain over the entrance. Left one: a house, dark
blue noren. Right one: a small shop, the front open with a few goods on a wooden stand, an indigo noren and a hanging
wooden sign without readable text. Front view from slightly above (3/4 top-down view, orthographic, no perspective),
the roofs seen a little from above. Light from the top left. Transparent background, no ground, no shadow, no text. The
picture must have the proportions 2:1; each building about 5 tiles wide.
```

### G107 Koban and kissaten in the same style
Save as `g107_koban_cafe.png`.
```
Pixel art, same style and palette as the attached town picture. Two small buildings side by side with empty space
between them, in the style of the old canal quarter of Kurashiki. Left: a one-storey police box (koban) with white
plaster walls and a namako tile lower wall, dark grey tiled roof, a round gold emblem over a dark wooden door, a small
red lamp, one barred window. Right: a small old coffee house (kissaten) in a converted storehouse, white walls, dark
tiled roof, a wooden door and a small wooden sign without readable text, a potted plant. Front view from slightly above
(3/4 top-down view, orthographic, no perspective), the roofs seen a little from above. Light from the top left.
Transparent background, no ground, no shadow, no text. The picture must have the proportions 2:1; each building about
4 tiles wide.
```

### G108 Stone arch bridge over the canal
Save as `g108_stone_bridge.png`.
```
Pixel art, same style and palette as the attached town picture. A low arched stone bridge over a small canal, like the
old bridges of Kurashiki: grey granite blocks, low stone parapets on both sides with small stone posts at the ends,
the deck seen from above, running from the bottom of the picture to the top (people walk across it up and down).
Top-down 3/4 view, orthographic, light from the top left. Transparent background, no water, no ground, no shadow, no
text. The picture must have the proportions 3:4; the bridge is 4 tiles wide and 4 tiles long.
```

### G109 Canal bank kit
Save as `g109_canal_kit.png`.
```
Pixel art sprite sheet, same style and palette as the attached town picture, top-down 3/4 view, 32 px per tile drawn
large. Transparent background, every piece separate with empty space around it, no text, no ground, no shadow. Light
from the top left. Pieces for an old Japanese canal like Kurashiki:
Row 1 - a weeping willow tree (yanagi), long hanging light green branches, about 2 tiles wide and 3 tiles tall, in two
variants; a small stone lantern (1 tile); a low stone bollard.
Row 2 - stone steps going down from the bank into the canal water, seen from above, 2 tiles wide; a small wooden
landing stage; a small flat wooden tourist boat (kawabune) seen from above, about 3 tiles long, with a boatman in a
conical straw hat standing at the back.
Row 3 - the canal bank stone wall seen from the front (grey granite blocks, the top edge slightly lighter): a straight
piece 2 tiles long that tiles left-right seamlessly, one tile high.
```

### G110 Old quarter ground and street props
Save as `g110_old_quarter_kit.png`.
```
Pixel art sprite sheet, same style and palette as the attached town picture, top-down 3/4 view, 32 px per tile drawn
large. Transparent background, every piece separate with empty space around it, no text, no shadow. Light from the
top left. Pieces for an old Japanese canal quarter like Kurashiki:
Row 1 - a 4x4 tile square of grey granite paving stones (irregular rectangles, worn edges) that tiles seamlessly in
both directions; a 2x2 tile square of the same paving with a darker drain channel along one edge.
Row 2 - a wooden bench seen from the front (2 tiles wide); a wooden rickshaw parked, seen from the side; a large
ceramic pot with a small pine; a wooden shop sign board on a stand without readable text; a stack of wooden barrels.
```

### Shotengai shops (2026-12-18): colourful gable-front shops like the town picture, replacing the blue-roof row
Attach `Design/art/in/ref_crops/shotengai_west.png` (or `_east.png` for G113) and `Design/art/in/town_target_day.jpg`.
Every sheet: four shops side by side with empty space between them, each a small two-storey Japanese shotengai shop
with the gable facing the viewer, a striped fabric awning over the open shop front, a sign board under the gable with
a simple PICTURE of what it sells (no letters), goods or a small stand in front. Front view from slightly above (3/4
top-down view, orthographic, no perspective), the roofs seen a little from above. Light from the top left.
Transparent background, no ground, no shadow, no readable text.

### G111 Shops west 1 - save as `g111_shops_west1.png`
```
Pixel art, same style and palette as the attached town picture. Four small two-storey Japanese shotengai shops side by
side with empty space between them, each with the gable facing the viewer, a striped fabric awning over the open shop
front and a sign board under the gable showing a simple picture instead of letters. From left to right: a flower shop
(pink roof, pink and white awning, buckets of flowers in front), a cake shop (light pink roof, red and white awning,
a glass cake showcase), a bakery a little wider than the others (brown roof, orange and white awning, bread on trays),
a coffee shop (dark brown roof, brown and cream awning, a small chalk stand). Front view from slightly above (3/4
top-down view, orthographic, no perspective), the roofs seen a little from above. Light from the top left.
Transparent background, no ground, no shadow, no readable text. Proportions 3:1; the shops 4, 4, 5 and 4 tiles wide.
```

### G112 Shops west 2 - save as `g112_shops_west2.png`
```
Pixel art, same style and palette as the attached town picture. Four small two-storey Japanese shotengai shops side by
side with empty space between them, each with the gable facing the viewer, a fabric awning over the shop front and a
sign board under the gable showing a simple picture instead of letters. From left to right: a family restaurant wider
than the others (orange roof, orange and white striped awning, a menu stand), a bookstore (green roof, green awning,
book racks in front), a ramen shop (orange roof, red awning with a dark noren curtain, a red lantern), a barber (blue
roof, red white and blue striped awning, a barber pole by the door). Front view from slightly above (3/4 top-down view,
orthographic, no perspective), the roofs seen a little from above. Light from the top left. Transparent background,
no ground, no shadow, no readable text. Proportions 3:1; the shops 6, 4, 4 and 4 tiles wide.
```

### G113 Shops east - save as `g113_shops_east.png`
```
Pixel art, same style and palette as the attached town picture. Four Japanese shotengai shops side by side with empty
space between them, each with a fabric awning over the shop front and a sign board showing a simple picture instead
of letters. From left to right: a butcher (red gable roof facing the viewer, red and white awning, a meat showcase),
a greengrocer (green gable roof, green and white awning, crates of vegetables in front), a drugstore twice as wide as
the others (one storey and a half, flat grey roof, a long red and white sign band, glass front, baskets of goods),
a tea shop (green gable roof, dark green awning, tea jars in front). Front view from slightly above (3/4 top-down view,
orthographic, no perspective), the roofs seen a little from above. Light from the top left. Transparent background,
no ground, no shadow, no readable text. Proportions 3:1; the shops 4, 4, 8 and 4 tiles wide.
```

### Street props, whole town (2026-12-18): new vending machines and shotengai furniture in the house style
Attach `Design/art/in/town_target_day.jpg` and one finished sheet for the style (`g110_old_quarter_kit.png`).
Every sheet: pixel art sprite sheet, top-down 3/4 view (front seen from slightly above), 32 px per tile drawn large,
transparent background, every piece separate with empty space around it, no shadow, no ground, no readable text.

### G114 Vending machines and street corner - save as `g114_vending_kit.png`
```
Pixel art sprite sheet, same style and palette as the attached pictures, top-down 3/4 view (front seen from slightly
above, orthographic), 32 px per tile drawn large. Transparent background, every piece separate with empty space around
it, no shadow, no ground, no readable text (labels are blank or simple shapes). Light from the top left.
Row 1 - three Japanese drink vending machines (jihanki), each 1 tile wide and 2 tiles tall, rows of small cans and
bottles behind glass, round buttons, a coin slot and the pick-up slot at the bottom: a red one, a blue one, a white one
with green trim (tea).
Row 2 - two recycling bins for cans and bottles side by side (1 tile wide); a row of three capsule-toy machines
(gachapon, colourful, 2 tiles wide); a small wooden A-frame menu board; a tall cylindrical cigarette-butt stand.
```

### G115 Shotengai furniture - save as `g115_shotengai_kit.png`
```
Pixel art sprite sheet, same style and palette as the attached pictures, top-down 3/4 view (front seen from slightly
above, orthographic), 32 px per tile drawn large. Transparent background, every piece separate with empty space around
it, no shadow, no ground, no readable text. Light from the top left. Pieces for a cosy Japanese shopping street:
Row 1 - a shopping-street lamp post (dark green, 1 tile wide, 3 tiles tall) with a small hanging cloth banner on one
side, in two variants (pink banner, light blue banner, plain shapes only); three nobori standing flags on poles (red,
green, indigo, a simple white circle on each, 1 tile wide, 2.5 tiles tall).
Row 2 - a parked mamachari bicycle seen from the side with a front basket (2 tiles long), in red and in silver; a long
wooden flower planter box with small colourful flowers (2 tiles wide); a round stone planter with a small tree (1 tile).
Row 3 - a wooden utility pole with a crossbar and a transformer can, no wires (1 tile wide, 4 tiles tall).
```

### G116 Shotengai gate - save as `g116_shotengai_gate.png`
```
Pixel art, same style and palette as the attached pictures. A Japanese shopping-street entrance gate standing over a
pedestrian lane: two slim dark green posts and a wide arched sign board across the top with a row of small round
lights and a simple flower emblem in the middle (no letters), a few paper lanterns hanging under it. Front view from
slightly above (3/4 top-down view, orthographic). Light from the top left. Transparent background, no ground, no
shadow, no readable text. Proportions 3:2; the gate is 4 tiles wide (the lane passes under it).
```

### G118-G120 Festival stalls (yatai): six kinds, three views (2026-12-18)
Why three views: on an east-west street the stalls on the north lane show their front (counter towards the viewer),
the ones on the south lane show their back; on a north-south street they turn their side to the viewer (counter to
the left; mirrored for the right). Six kinds: the four that sell (takoyaki, yakisoba, cotton candy, candy apple =
the festival items) and two for the look (goldfish scooping, masks). Same order in every sheet.
Make G118 first; attach it to G119 and G120 so the stalls stay the same.

**G118 fronts** - attach `Assets/Art/TempSprites/Temp_Yatai.png`, `Design/art/in/town_target_day.jpg`.
Save as `Design/art/in/g118_yatai_front.png`.
```
Pixel art sprite sheet, same style and colours as the attached festival stall and town picture, top-down 3/4 game
view (orthographic, from the front and slightly above, no perspective, not isometric). Six Japanese festival stalls
(yatai) in one row, empty space between them, each with its counter facing the viewer, a striped fabric roof, a
hanging red paper lantern and a sign board showing a simple picture instead of letters, each about 2 tiles wide and
2 tiles tall. From left to right: takoyaki (red and white roof, a griddle with round dimples), yakisoba (orange and
white roof, a flat iron plate with noodles), cotton candy (pink and white roof, fluffy pink and white bags hanging),
candy apple (red roof, shiny red apples on sticks standing in rows), goldfish scooping (blue and white roof, a low
shallow water tub with orange goldfish in front), masks (green and white roof, a board of colourful character masks).
Transparent background, no ground, no shadow, no people, no readable text. Proportions 4:1.
```

**G119 backs** - attach G118, `Design/art/in/town_target_day.jpg`. Save as `Design/art/in/g119_yatai_back.png`.
```
Pixel art sprite sheet, same style as the attached six festival stalls, same order. The same six stalls seen from
BEHIND in the same top-down 3/4 view (orthographic, from slightly above, not isometric): the striped roof seen from
above and behind, the plain back panel of each stall (wood or tarp), a stool and a cool box or gas bottle behind the
counter, the lantern seen from behind; the food is hidden by the stall. Each about 2 tiles wide and 2 tiles tall.
Transparent background, no ground, no shadow, no people, no text. Proportions 4:1.
```

**G120 sides** - attach G118, `Design/art/in/town_target_day.jpg`. Save as `Design/art/in/g120_yatai_side.png`.
```
Pixel art sprite sheet, same style as the attached six festival stalls, same order. The same six stalls turned a
quarter so each counter faces LEFT, in the same top-down 3/4 view (orthographic, from the front and slightly above,
no perspective, not isometric): we see each stall's narrow right side, its striped roof from above running from top
to bottom, and the counter with its food and lantern on the left side. Each about 1.5 tiles wide and 2.5 tiles tall.
Not slanted: the stall's front and back edges are straight horizontal lines. Transparent background, no ground, no
shadow, no people, no text. Proportions 3:1.
```

### Station row (south of the railway, west street to east street; 2026-12-19): our own "ekimae" design
Konbini, library, station and bike shop stay. House 2j becomes the G102 town house (mirrored). New: a retro post
office and a small station-front corner (the empty paving left of Chuo-dori, by the mode board).

**G121 retro post office** - attach `Design/art/in/g106_machiya.png`, `Design/art/in/town_target_day.jpg`.
Save as `Design/art/in/g121_post_office.png`.
```
Pixel art, same style and palette as the attached pictures. A small two-storey Showa-era Japanese post office (yuubin-
kyoku), alone, centred, that anyone in Japan knows at a glance: cream tiled walls, a flat roof with a dark parapet,
a wide RED sign band under the roof carrying the big white post office mark (the Japanese postal symbol: a short
horizontal bar above a letter T, like this: 〒), the same red mark again on a small round sign sticking out at the
corner, glass double doors in the middle under a small red canopy, a little ATM corner with its own glass door on the
right, two windows upstairs, a classic round red post box standing at the left of the entrance. Front view from
slightly above (3/4 top-down view, orthographic, no perspective), the roof seen a little from above. Light from the
top left. Transparent background, no ground, no shadow, no letters (only the postal symbol). Proportions 7:5; the
building 7 tiles wide.
```

**G123 station** - attach `Design/art/in/g106_machiya.png`, `Design/art/in/town_target_day.jpg`.
Save as `Design/art/in/g123_station.png`.
```
Pixel art, same style and palette as the attached pictures. A small-town Japanese railway station building, alone,
centred, that reads as a station at a glance: one storey, wide and low, dark grey tiled roof with deep eaves, cream
plaster walls with dark wooden posts, a wide open entrance in the middle under a gabled porch, a long white station
name board under the gable showing only a simple train picture (no letters), a ticket window with a small counter on
the left of the entrance, a row of ticket gates seen through the entrance, a round clock above the porch, behind the
building the long flat roof of the platform with thin posts showing over the top. Front view from slightly above
(3/4 top-down view, orthographic, no perspective), the roof seen a little from above. Light from the top left.
Transparent background, no ground, no rails, no people, no shadow, no letters. Proportions 5:3; the building 10
tiles wide.
```

**G122 station-front kit** - attach `Design/art/in/g110_old_quarter_kit.png`, `Design/art/in/town_target_day.jpg`.
Save as `Design/art/in/g122_ekimae_kit.png`.
```
Pixel art sprite sheet, same style and palette as the attached pictures, top-down 3/4 view (orthographic, from the
front and slightly above, not isometric), 32 px per tile drawn large. Transparent background, every piece separate
with empty space around it, no ground, no shadow, no readable text. Light from the top left.
Row 1 - a bus stop: a round sign on a pole (a simple bus picture, no letters), a small shelter with a curved roof and
a bench inside (3 tiles wide), a timetable board on a post.
Row 2 - a classic round red Japanese post box on a short pillar; a retro green phone booth; a tall station clock on a
post (round white face); a stone planter with a small pine (2 tiles wide); a wooden bench (2 tiles wide).
```

**G124 platform kit** (the station gets a platform along the track behind it) - attach `g123_station.png` when it is
made, `Design/art/in/g110_old_quarter_kit.png`, `Design/art/in/town_target_day.jpg`.
Save as `Design/art/in/g124_platform_kit.png`.
```
Pixel art sprite sheet, same style and palette as the attached pictures, seen from above as in a top-down RPG map
(3/4 view, orthographic, not isometric), 32 px per tile drawn large. Transparent background, every piece separate
with empty space around it, no shadow, no readable text. Light from the top left. Pieces of a small Japanese railway
platform that runs left-right along the track, the track side at the top:
Row 1 - a section of the platform floor 2 tiles deep and 4 tiles long that tiles left-right seamlessly: grey concrete
slabs, a yellow tactile warning strip along the top, a white edge line and a thin dark edge at the very top (the drop
to the track); its left end and right end (a short sloping ramp down).
Row 2 - a section of the platform roof seen from above, 2 tiles deep and 4 tiles long, tiling left-right seamlessly
(dark grey metal sheet with a gutter), and one roof post; a platform bench (2 tiles wide); a hanging station name
sign showing only a train picture; a small vending machine; a waste bin.
```

**G125-G127 the rest of the station row** (konbini, library, bike shop), same look as G121/G123. Attach
`Design/art/in/g123_station.png` and `Design/art/in/g121_post_office.png` to each.

G125 konbini - save as `Design/art/in/g125_konbini.png`.
```
Pixel art, same style and palette as the attached pictures. A small Japanese convenience store of our own made-up
chain (not a real brand), alone, centred: one storey, flat roof with a low parapet and two roof units, a long sign
band in warm orange and cream with a simple sun picture (no letters), a wide glass front showing shelves and a
counter, automatic glass double doors, a magazine rack behind the glass, two colourful bins and a small bicycle rack
in front. Front view from slightly above (3/4 top-down view, orthographic, no perspective). Light from the top left.
Transparent background, no ground, no shadow, no letters. Proportions 7:5; the building 7 tiles wide.
```

G126 library - save as `Design/art/in/g126_library.png`.
```
Pixel art, same style and palette as the attached pictures. A small Taisho-era Japanese town library, alone, centred:
two storeys of red brick with white stone bands and corners, tall arched windows, a dark grey hipped roof, a small
pediment over the entrance with a round window, wooden double doors at the top of three stone steps, a book-return
box by the door, two small shrubs in stone pots. Front view from slightly above (3/4 top-down view, orthographic, no
perspective), the roof seen a little from above. Light from the top left. Transparent background, no ground, no
shadow, no letters. Proportions 4:3; the building 8 tiles wide.
```

G127 bike shop - save as `Design/art/in/g127_bike_shop.png`.
```
Pixel art, same style and palette as the attached pictures. A small Showa-era Japanese bicycle shop, alone, centred:
two storeys, a narrow wooden house front with a blue tiled roof, the ground floor open with a half-raised metal
shutter, a sign board showing only a bicycle picture, three bicycles standing in front (a red mamachari, a silver one,
a child's bike), a tyre pump and a rack of tyres hanging inside. Front view from slightly above (3/4 top-down view,
orthographic, no perspective). Light from the top left. Transparent background, no ground, no shadow, no letters.
Proportions 4:5; the building 4 tiles wide.
```

**G129 jihanki, straight front** (replaces the G114 machines, whose right side was cropped off) - attach
`Design/art/in/g121_post_office.png`, `Design/art/in/town_target_day.jpg`. Save as `Design/art/in/g129_jihanki.png`.
```
Pixel art sprite sheet, same style and palette as the attached pictures. Three Japanese drink vending machines (jihanki)
in one row with empty space between them, each seen STRAIGHT from the front and slightly above (3/4 top-down game
view, orthographic): only the front face and a thin strip of the top are visible, no side face at all. Each 1 tile
wide and 2 tiles tall: rows of small colourful bottles and cans behind glass, buttons under each row, a coin slot and
a pick-up flap at the bottom. Left: red body. Middle: blue body. Right: white body with green trim (tea machine).
Transparent background, no ground, no shadow, no readable text. Proportions 2:1.
```

**G130 compact station + platform canopy** (2026-12-19; the G123 station hides its own platform) - attach
`g123_station.png`, `g124_platform_kit.png`, `town_target_day.jpg`; save as `g130_station_compact.png`:
```
Pixel art sprite sheet, same style and palette as the attached station and platform kit, top-down 3/4 game view
(orthographic, seen from the front and slightly above, not isometric), 32 px per tile drawn large. Transparent
background, every piece separate with empty space around it, no shadow, no letters. Light from the top left.
Row 1 - the same small-town station building but compact: 6 tiles wide, one storey, dark grey tiled roof with a
gabled porch over the open entrance in the middle, a train picture on the name board (no letters), a ticket window,
ticket gates seen through the entrance, a round clock over the porch; NOTHING behind it (no platform roof).
Row 2 - a section of a platform canopy seen from the front, 4 tiles long, that tiles left-right seamlessly: a thin
dark grey metal roof seen a little from above on slim posts (one post per 2 tiles), about 2.5 tiles tall; its left
end and its right end.
```
