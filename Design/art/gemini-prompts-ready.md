# Ready-to-paste Gemini prompts

Copy one block per picture. Every chat starts with **block 0** (chat setup) + `Design/art/palette.png` attached.
After the first approved picture of a chat, attach it to each later request and keep the line
"Match the style of the attached image." Rules: `Design/art/gemini-object-list.md` (top). Save results as
`Design/art/in/<id>_<name>.png` and tell Claude the size (shown after each block).

Words in [a / b / c] brackets: pick one per picture (e.g. one house per roof colour).

## 0. Chat setup (first message of every chat)

See `Design/art/gemini-prompts.md` → "Chat setup". Paste it as is, palette attached, wait for "OK".


## 1. Home (chat "Home")

**2 Player house (5×5)** → `160x160`
```
Next: a cozy two-storey Japanese family house, light beige walls, dark blue tiled roof, small entrance porch with a sliding door, a potted plant.
Seen from the front in 3/4 top-down view, light from the top left. The entrance door is at the bottom centre of the front wall and is TALL (about one third of the building height). Keep the roof low and simple. No text, signs stay blank. Plain #D0D0D0 background, no ground, no shadow.
Width-to-height ratio 1:1. Match the style of the attached image.
```

**19 Trash point (3×2)** → `96x64`
```
Next: a Japanese neighbourhood garbage station: low green mesh cage with a lid, a few tied plastic bags inside.
3/4 top-down view, light from the top left. No text. Plain #D0D0D0 background, no ground, no shadow.
Width-to-height ratio 3:2. Match the style of the attached image.
```

**27 Mode board (2×2)** → `64x64`
```
Next: a small wooden community notice board on two posts with a little roof, blank paper sheets pinned on it.
3/4 top-down view, light from the top left. No text. Plain #D0D0D0 background, no ground, no shadow.
Width-to-height ratio 1:1. Match the style of the attached image.
```

**Umbrella stand (1×1.5)** → `32x48`
```
Next: a slim metal umbrella stand with two folded umbrellas (blue and clear).
3/4 top-down view, light from the top left. No text. Plain #D0D0D0 background, no ground, no shadow.
Width-to-height ratio 2:3. Match the style of the attached image.
```

**Mailbox (1×1.5)** → `32x48`
```
Next: a classic round red Japanese post box on a short base.
3/4 top-down view, light from the top left. No text. Plain #D0D0D0 background, no ground, no shadow.
Width-to-height ratio 2:3. Match the style of the attached image.
```

## 2. Neighbour houses (chat "Houses")

**2b–2o (5×5)** → `160x160`
```
Next: a two-storey Japanese suburban house, [cream / white / pale green / light grey] walls, [red-brown / dark grey / blue / green] tiled roof, front door, small balcony.
Seen from the front in 3/4 top-down view, light from the top left. The entrance door is at the bottom centre of the front wall and is TALL (about one third of the building height). Keep the roof low and simple. No text, signs stay blank. Plain #D0D0D0 background, no ground, no shadow.
Width-to-height ratio 1:1. Match the style of the attached image.
```

**2w–2y (4×5)** → `128x160`
```
Next: a narrow two-storey Japanese house, [colour] walls, gabled tiled roof, front door, bicycle beside it.
Seen from the front in 3/4 top-down view, light from the top left. The entrance door is at the bottom centre of the front wall and is TALL (about one third of the building height). Keep the roof low and simple. No text, signs stay blank. Plain #D0D0D0 background, no ground, no shadow.
Width-to-height ratio 4:5. Match the style of the attached image.
```

**2v Apartment (6×6)** → `192x192`
```
Next: a small three-storey Japanese apartment building (apaato), cream walls, outdoor staircase on the side, balconies with railings, flat roof.
Seen from the front in 3/4 top-down view, light from the top left. The entrance door is at the bottom centre of the front wall and is TALL (about one third of the building height). Keep the roof low and simple. No text, signs stay blank. Plain #D0D0D0 background, no ground, no shadow.
Width-to-height ratio 1:1. Match the style of the attached image.
```

## 4. Shops on the main streets (chat "Shops")

**1 Supermarket (8×6)** → `256x192`
```
Next: a one-storey Japanese supermarket, wide glass front with automatic doors, flat roof with a big blank sign board, shopping carts.
Seen from the front in 3/4 top-down view, light from the top left. The entrance door is at the bottom centre of the front wall and is TALL (about one third of the building height). Keep the roof low and simple. No text, signs stay blank. Plain #D0D0D0 background, no ground, no shadow.
Width-to-height ratio 4:3. Match the style of the attached image.
```

**3 Konbini (7×5)** → `224x160`
```
Next: a Japanese convenience store, glass front, colour stripes along the top (blue, green), blank sign.
Seen from the front in 3/4 top-down view, light from the top left. The entrance door is at the bottom centre of the front wall and is TALL (about one third of the building height). Keep the roof low and simple. No text, signs stay blank. Plain #D0D0D0 background, no ground, no shadow.
Width-to-height ratio 7:5. Match the style of the attached image.
```

**5 Daiso (100-yen shop) (8×5)** → `256x160`
```
Next: a big one-storey discount shop, pink sign band (blank), glass doors.
Seen from the front in 3/4 top-down view, light from the top left. The entrance door is at the bottom centre of the front wall and is TALL (about one third of the building height). Keep the roof low and simple. No text, signs stay blank. Plain #D0D0D0 background, no ground, no shadow.
Width-to-height ratio 8:5. Match the style of the attached image.
```

**16 Drugstore (8×5)** → `256x160`
```
Next: a drugstore, yellow sign band (blank), goods on carts by the door.
Seen from the front in 3/4 top-down view, light from the top left. The entrance door is at the bottom centre of the front wall and is TALL (about one third of the building height). Keep the roof low and simple. No text, signs stay blank. Plain #D0D0D0 background, no ground, no shadow.
Width-to-height ratio 8:5. Match the style of the attached image.
```

**15 Laundromat (4×5)** → `128x160`
```
Next: a small coin laundry, glass front showing a row of washing machines.
Seen from the front in 3/4 top-down view, light from the top left. The entrance door is at the bottom centre of the front wall and is TALL (about one third of the building height). Keep the roof low and simple. No text, signs stay blank. Plain #D0D0D0 background, no ground, no shadow.
Width-to-height ratio 4:5. Match the style of the attached image.
```

**26 Dagashiya (5×5)** → `160x160`
```
Next: an old wooden sweets shop, open front, jars and small snacks on low shelves, faded awning, a capsule toy machine.
Seen from the front in 3/4 top-down view, light from the top left. The entrance door is at the bottom centre of the front wall and is TALL (about one third of the building height). Keep the roof low and simple. No text, signs stay blank. Plain #D0D0D0 background, no ground, no shadow.
Width-to-height ratio 1:1. Match the style of the attached image.
```

**18 Home center (12×6)** → `384x192`
```
Next: a large DIY store warehouse, orange sign band (blank), plants and bags of soil outside.
Seen from the front in 3/4 top-down view, light from the top left. The entrance door is at the bottom centre of the front wall and is TALL (about one third of the building height). Keep the roof low and simple. No text, signs stay blank. Plain #D0D0D0 background, no ground, no shadow.
Width-to-height ratio 2:1. Match the style of the attached image.
```

**35 Bike shop (4×5)** → `128x160`
```
Next: a bicycle shop, bikes lined up outside, yellow blank sign.
Seen from the front in 3/4 top-down view, light from the top left. The entrance door is at the bottom centre of the front wall and is TALL (about one third of the building height). Keep the roof low and simple. No text, signs stay blank. Plain #D0D0D0 background, no ground, no shadow.
Width-to-height ratio 4:5. Match the style of the attached image.
```

**10 Pharmacy (4×4)** → `128x128`
```
Next: a small pharmacy, white front, green cross sign (no text).
Seen from the front in 3/4 top-down view, light from the top left. The entrance door is at the bottom centre of the front wall and is TALL (about one third of the building height). Keep the roof low and simple. No text, signs stay blank. Plain #D0D0D0 background, no ground, no shadow.
Width-to-height ratio 1:1. Match the style of the attached image.
```

## 5. Civic and schools (chat "Civic")

**4 Station (10×6)** → `320x192`
```
Next: a small rural Japanese train station building, white walls, grey tiled roof, wide entrance with a canopy, a clock.
Seen from the front in 3/4 top-down view, light from the top left. The entrance door is at the bottom centre of the front wall and is TALL (about one third of the building height). Keep the roof low and simple. No text, signs stay blank. Plain #D0D0D0 background, no ground, no shadow.
Width-to-height ratio 5:3. Match the style of the attached image.
```

**8 Post office (7×5)** → `224x160`
```
Next: a Japanese post office, white walls, red trim stripe, an ATM corner by the door.
Seen from the front in 3/4 top-down view, light from the top left. The entrance door is at the bottom centre of the front wall and is TALL (about one third of the building height). Keep the roof low and simple. No text, signs stay blank. Plain #D0D0D0 background, no ground, no shadow.
Width-to-height ratio 7:5. Match the style of the attached image.
```

**6 Hospital (10×6)** → `320x192`
```
Next: a small three-storey hospital, white walls, many windows, glass entrance with a canopy.
Seen from the front in 3/4 top-down view, light from the top left. The entrance door is at the bottom centre of the front wall and is TALL (about one third of the building height). Keep the roof low and simple. No text, signs stay blank. Plain #D0D0D0 background, no ground, no shadow.
Width-to-height ratio 5:3. Match the style of the attached image.
```

**11 Library (8×6)** → `256x192`
```
Next: a modern library, brick walls, big windows, wide steps to the door.
Seen from the front in 3/4 top-down view, light from the top left. The entrance door is at the bottom centre of the front wall and is TALL (about one third of the building height). Keep the roof low and simple. No text, signs stay blank. Plain #D0D0D0 background, no ground, no shadow.
Width-to-height ratio 4:3. Match the style of the attached image.
```

**23 City hall (12×7)** → `384x224`
```
Next: a four-storey city office, grey concrete, rows of windows, flag poles.
Seen from the front in 3/4 top-down view, light from the top left. The entrance door is at the bottom centre of the front wall and is TALL (about one third of the building height). Keep the roof low and simple. No text, signs stay blank. Plain #D0D0D0 background, no ground, no shadow.
Width-to-height ratio 12:7. Match the style of the attached image.
```

**17 Koban (4×4)** → `128x128`
```
Next: a tiny Japanese police box, white walls, red lamp over the door.
3/4 top-down view, light from the top left. No text. Plain #D0D0D0 background, no ground, no shadow.
Width-to-height ratio 1:1. Match the style of the attached image.
```

**12a Elementary school (14×6)** → `448x192`
```
Next: a two-storey Japanese elementary school, cream walls, long rows of windows, a clock in the middle.
Seen from the front in 3/4 top-down view, light from the top left. The entrance door is at the bottom centre of the front wall and is TALL (about one third of the building height). Keep the roof low and simple. No text, signs stay blank. Plain #D0D0D0 background, no ground, no shadow.
Width-to-height ratio 7:3. Match the style of the attached image.
```

**12b Junior high / 12c High school (11×7)** → `352x224`
```
Next: a three-storey Japanese school building, white walls, long rows of windows, a clock, school gate pillars.
Seen from the front in 3/4 top-down view, light from the top left. The entrance door is at the bottom centre of the front wall and is TALL (about one third of the building height). Keep the roof low and simple. No text, signs stay blank. Plain #D0D0D0 background, no ground, no shadow.
Width-to-height ratio 11:7. Match the style of the attached image.
```

## 6. Old town (chat "Old town")

**2p–2u, 2z Samurai house (6×5)** → `192x160`
```
Next: an Edo-period samurai residence wall and gate: white plaster wall, lower part with black-and-white diamond namako tiles, dark tiled roof, wooden gate.
Seen from the front in 3/4 top-down view, light from the top left. The entrance door is at the bottom centre of the front wall and is TALL (about one third of the building height). Keep the roof low and simple. No text, signs stay blank. Plain #D0D0D0 background, no ground, no shadow.
Width-to-height ratio 6:5. Match the style of the attached image.
```

**37 Tea house (6×5)** → `192x160`
```
Next: a traditional Japanese tea house, wooden walls, red bench outside with a red parasol, dark tiled roof.
Seen from the front in 3/4 top-down view, light from the top left. The entrance door is at the bottom centre of the front wall and is TALL (about one third of the building height). Keep the roof low and simple. No text, signs stay blank. Plain #D0D0D0 background, no ground, no shadow.
Width-to-height ratio 6:5. Match the style of the attached image.
```

**29 Raikyu-ji temple (12×6)** → `384x192`
```
Next: a Zen temple main hall, wooden pillars, big sweeping dark tiled roof, wide steps.
Seen from the front in 3/4 top-down view, light from the top left. The entrance door is at the bottom centre of the front wall and is TALL (about one third of the building height). Keep the roof low and simple. No text, signs stay blank. Plain #D0D0D0 background, no ground, no shadow.
Width-to-height ratio 2:1. Match the style of the attached image.
```

**36 Shrine (5×5)** → `160x160`
```
Next: a small Inari shrine: red torii gate in front, a small wooden shrine, two fox statues.
3/4 top-down view, light from the top left. No text. Plain #D0D0D0 background, no ground, no shadow.
Width-to-height ratio 1:1. Match the style of the attached image.
```

**28 Castle (8×6)** → `256x192`
```
Next: a small mountain-top Japanese castle keep (like Bitchu-Matsuyama): stone base wall, two white storeys, dark curved roofs.
Seen from the front in 3/4 top-down view, light from the top left. The entrance door is at the bottom centre of the front wall and is TALL (about one third of the building height). Keep the roof low and simple. No text, signs stay blank. Plain #D0D0D0 background, no ground, no shadow.
Width-to-height ratio 4:3. Match the style of the attached image.
```

## 3. Shotengai (chat "Shotengai")

First picture sets the shared shop body; later ones change only the ground floor.

**13 Flower shop (4×5)** → `128x160`
```
Next: a narrow two-storey shop in a Japanese shopping arcade (shotengai), upper floor with one window, same roofline as its neighbours. Ground floor: buckets of colourful flowers on steps, green awning.
Seen from the front in 3/4 top-down view, light from the top left. The entrance door is at the bottom centre of the front wall and is TALL (about one third of the building height). Keep the roof low and simple. No text, signs stay blank. Plain #D0D0D0 background, no ground, no shadow.
Width-to-height ratio 4:5. Match the style of the attached image.
```

**20 Bakery (4×5)** → `128x160`
```
Next: a narrow two-storey shop in a Japanese shopping arcade (shotengai), upper floor with one window, same roofline as its neighbours. Ground floor: bread on wooden trays behind a glass window, warm orange awning.
Seen from the front in 3/4 top-down view, light from the top left. The entrance door is at the bottom centre of the front wall and is TALL (about one third of the building height). Keep the roof low and simple. No text, signs stay blank. Plain #D0D0D0 background, no ground, no shadow.
Width-to-height ratio 4:5. Match the style of the attached image.
```

**21 Butcher (4×5)** → `128x160`
```
Next: a narrow two-storey shop in a Japanese shopping arcade (shotengai), upper floor with one window, same roofline as its neighbours. Ground floor: glass meat counter, red-and-white awning.
Seen from the front in 3/4 top-down view, light from the top left. The entrance door is at the bottom centre of the front wall and is TALL (about one third of the building height). Keep the roof low and simple. No text, signs stay blank. Plain #D0D0D0 background, no ground, no shadow.
Width-to-height ratio 4:5. Match the style of the attached image.
```

**22 Greengrocer (yaoya) (4×5)** → `128x160`
```
Next: a narrow two-storey shop in a Japanese shopping arcade (shotengai), upper floor with one window, same roofline as its neighbours. Ground floor: vegetables and fruit in wooden crates on a slanted stand, blank price boards.
Seen from the front in 3/4 top-down view, light from the top left. The entrance door is at the bottom centre of the front wall and is TALL (about one third of the building height). Keep the roof low and simple. No text, signs stay blank. Plain #D0D0D0 background, no ground, no shadow.
Width-to-height ratio 4:5. Match the style of the attached image.
```

**24 Cake shop (4×5)** → `128x160`
```
Next: a narrow two-storey shop in a Japanese shopping arcade (shotengai), upper floor with one window, same roofline as its neighbours. Ground floor: glass showcase with cakes, pink awning.
Seen from the front in 3/4 top-down view, light from the top left. The entrance door is at the bottom centre of the front wall and is TALL (about one third of the building height). Keep the roof low and simple. No text, signs stay blank. Plain #D0D0D0 background, no ground, no shadow.
Width-to-height ratio 4:5. Match the style of the attached image.
```

**25 Coffee shop (4×5)** → `128x160`
```
Next: a narrow two-storey shop in a Japanese shopping arcade (shotengai), upper floor with one window, same roofline as its neighbours. Ground floor: wooden front, big window, a small chalkboard stand (blank), brown awning.
Seen from the front in 3/4 top-down view, light from the top left. The entrance door is at the bottom centre of the front wall and is TALL (about one third of the building height). Keep the roof low and simple. No text, signs stay blank. Plain #D0D0D0 background, no ground, no shadow.
Width-to-height ratio 4:5. Match the style of the attached image.
```

**31 Bookstore (4×5)** → `128x160`
```
Next: a narrow two-storey shop in a Japanese shopping arcade (shotengai), upper floor with one window, same roofline as its neighbours. Ground floor: book carts outside, green awning.
Seen from the front in 3/4 top-down view, light from the top left. The entrance door is at the bottom centre of the front wall and is TALL (about one third of the building height). Keep the roof low and simple. No text, signs stay blank. Plain #D0D0D0 background, no ground, no shadow.
Width-to-height ratio 4:5. Match the style of the attached image.
```

**32 Ramen shop (4×5)** → `128x160`
```
Next: a narrow two-storey shop in a Japanese shopping arcade (shotengai), upper floor with one window, same roofline as its neighbours. Ground floor: red noren curtain (blank), a red paper lantern.
Seen from the front in 3/4 top-down view, light from the top left. The entrance door is at the bottom centre of the front wall and is TALL (about one third of the building height). Keep the roof low and simple. No text, signs stay blank. Plain #D0D0D0 background, no ground, no shadow.
Width-to-height ratio 4:5. Match the style of the attached image.
```

**33 Barber (4×5)** → `128x160`
```
Next: a narrow two-storey shop in a Japanese shopping arcade (shotengai), upper floor with one window, same roofline as its neighbours. Ground floor: spinning barber pole beside the door, blue awning.
Seen from the front in 3/4 top-down view, light from the top left. The entrance door is at the bottom centre of the front wall and is TALL (about one third of the building height). Keep the roof low and simple. No text, signs stay blank. Plain #D0D0D0 background, no ground, no shadow.
Width-to-height ratio 4:5. Match the style of the attached image.
```

**34 Tea shop (4×5)** → `128x160`
```
Next: a narrow two-storey shop in a Japanese shopping arcade (shotengai), upper floor with one window, same roofline as its neighbours. Ground floor: wooden front, tea tins on shelves, light green noren (blank).
Seen from the front in 3/4 top-down view, light from the top left. The entrance door is at the bottom centre of the front wall and is TALL (about one third of the building height). Keep the roof low and simple. No text, signs stay blank. Plain #D0D0D0 background, no ground, no shadow.
Width-to-height ratio 4:5. Match the style of the attached image.
```

**30 Izakaya (5×5)** → `160x160`
```
Next: a narrow two-storey shop in a Japanese shopping arcade (shotengai), upper floor with one window, same roofline as its neighbours. Ground floor: dark wood front, blue noren (blank), two red paper lanterns, sliding door.
Seen from the front in 3/4 top-down view, light from the top left. The entrance door is at the bottom centre of the front wall and is TALL (about one third of the building height). Keep the roof low and simple. No text, signs stay blank. Plain #D0D0D0 background, no ground, no shadow.
Width-to-height ratio 1:1. Match the style of the attached image.
```

**14 Restaurant (6×5)** → `192x160`
```
Next: a narrow two-storey shop in a Japanese shopping arcade (shotengai), upper floor with one window, same roofline as its neighbours. Ground floor: family restaurant, wide window, plastic food sample showcase, cream walls.
Seen from the front in 3/4 top-down view, light from the top left. The entrance door is at the bottom centre of the front wall and is TALL (about one third of the building height). Keep the roof low and simple. No text, signs stay blank. Plain #D0D0D0 background, no ground, no shadow.
Width-to-height ratio 6:5. Match the style of the attached image.
```

## 7. Characters (chat "People", all 1×2 → `32x64`)

**Player** → `32x64`
```
Next: a 10-year-old boy, yellow cap, red T-shirt, blue shorts, small backpack. Full body, standing, facing the viewer (front view), arms down, feet together. Chibi proportions: head about one third of the height. Simple face: two dot eyes. Light from the top left. Plain #D0D0D0 background, no shadow, no text. Width-to-height ratio 1:2. Match the style of the attached image.
```

**Mom** → `32x64`
```
Next: a mother in her late 30s, short brown hair, pink apron over a white blouse. Full body, standing, facing the viewer (front view), arms down, feet together. Chibi proportions: head about one third of the height. Simple face: two dot eyes. Light from the top left. Plain #D0D0D0 background, no shadow, no text. Width-to-height ratio 1:2. Match the style of the attached image.
```

**Dad** → `32x64`
```
Next: a father in his 40s, glasses, white shirt, grey trousers. Full body, standing, facing the viewer (front view), arms down, feet together. Chibi proportions: head about one third of the height. Simple face: two dot eyes. Light from the top left. Plain #D0D0D0 background, no shadow, no text. Width-to-height ratio 1:2. Match the style of the attached image.
```

**GrandMother** → `32x64`
```
Next: a grandmother, grey hair bun, purple cardigan, long skirt. Full body, standing, facing the viewer (front view), arms down, feet together. Chibi proportions: head about one third of the height. Simple face: two dot eyes. Light from the top left. Plain #D0D0D0 background, no shadow, no text. Width-to-height ratio 1:2. Match the style of the attached image.
```

**Sibling** → `32x64`
```
Next: a 6-year-old girl, pigtails, yellow randoseru school bag. Full body, standing, facing the viewer (front view), arms down, feet together. Chibi proportions: head about one third of the height. Simple face: two dot eyes. Light from the top left. Plain #D0D0D0 background, no shadow, no text. Width-to-height ratio 1:2. Match the style of the attached image.
```

**Neighbor** → `32x64`
```
Next: a friendly middle-aged woman, green cardigan, shopping bag. Full body, standing, facing the viewer (front view), arms down, feet together. Chibi proportions: head about one third of the height. Simple face: two dot eyes. Light from the top left. Plain #D0D0D0 background, no shadow, no text. Width-to-height ratio 1:2. Match the style of the attached image.
```

**Suzuki** → `32x64`
```
Next: a housewife in her 40s, curly hair, beige coat, shopping basket. Full body, standing, facing the viewer (front view), arms down, feet together. Chibi proportions: head about one third of the height. Simple face: two dot eyes. Light from the top left. Plain #D0D0D0 background, no shadow, no text. Width-to-height ratio 1:2. Match the style of the attached image.
```

**Tanaka** → `32x64`
```
Next: an office worker, navy suit, tie, briefcase. Full body, standing, facing the viewer (front view), arms down, feet together. Chibi proportions: head about one third of the height. Simple face: two dot eyes. Light from the top left. Plain #D0D0D0 background, no shadow, no text. Width-to-height ratio 1:2. Match the style of the attached image.
```

**Kimura** → `32x64`
```
Next: a retired grandfather, white hair, green vest, walking cane. Full body, standing, facing the viewer (front view), arms down, feet together. Chibi proportions: head about one third of the height. Simple face: two dot eyes. Light from the top left. Plain #D0D0D0 background, no shadow, no text. Width-to-height ratio 1:2. Match the style of the attached image.
```

**Yamada** → `32x64`
```
Next: a librarian, long black hair, glasses, cardigan, holding books. Full body, standing, facing the viewer (front view), arms down, feet together. Chibi proportions: head about one third of the height. Simple face: two dot eyes. Light from the top left. Plain #D0D0D0 background, no shadow, no text. Width-to-height ratio 1:2. Match the style of the attached image.
```

**Ken** → `32x64`
```
Next: a high-school boy, navy gakuran uniform, messy black hair. Full body, standing, facing the viewer (front view), arms down, feet together. Chibi proportions: head about one third of the height. Simple face: two dot eyes. Light from the top left. Plain #D0D0D0 background, no shadow, no text. Width-to-height ratio 1:2. Match the style of the attached image.
```

**Ambient office worker** → `32x64`
```
Next: a office worker. Full body, standing, facing the viewer (front view), arms down, feet together. Chibi proportions: head about one third of the height. Simple face: two dot eyes. Light from the top left. Plain #D0D0D0 background, no shadow, no text. Width-to-height ratio 1:2. Match the style of the attached image.
```

**Ambient housewife** → `32x64`
```
Next: a housewife. Full body, standing, facing the viewer (front view), arms down, feet together. Chibi proportions: head about one third of the height. Simple face: two dot eyes. Light from the top left. Plain #D0D0D0 background, no shadow, no text. Width-to-height ratio 1:2. Match the style of the attached image.
```

**Ambient student (boy, girl)** → `32x64`
```
Next: a student (boy, girl). Full body, standing, facing the viewer (front view), arms down, feet together. Chibi proportions: head about one third of the height. Simple face: two dot eyes. Light from the top left. Plain #D0D0D0 background, no shadow, no text. Width-to-height ratio 1:2. Match the style of the attached image.
```

**Ambient jogger** → `32x64`
```
Next: a jogger. Full body, standing, facing the viewer (front view), arms down, feet together. Chibi proportions: head about one third of the height. Simple face: two dot eyes. Light from the top left. Plain #D0D0D0 background, no shadow, no text. Width-to-height ratio 1:2. Match the style of the attached image.
```

**Ambient tourist with camera** → `32x64`
```
Next: a tourist with camera. Full body, standing, facing the viewer (front view), arms down, feet together. Chibi proportions: head about one third of the height. Simple face: two dot eyes. Light from the top left. Plain #D0D0D0 background, no shadow, no text. Width-to-height ratio 1:2. Match the style of the attached image.
```

**Ambient old man** → `32x64`
```
Next: a old man. Full body, standing, facing the viewer (front view), arms down, feet together. Chibi proportions: head about one third of the height. Simple face: two dot eyes. Light from the top left. Plain #D0D0D0 background, no shadow, no text. Width-to-height ratio 1:2. Match the style of the attached image.
```

**Ambient farmer** → `32x64`
```
Next: a farmer. Full body, standing, facing the viewer (front view), arms down, feet together. Chibi proportions: head about one third of the height. Simple face: two dot eyes. Light from the top left. Plain #D0D0D0 background, no shadow, no text. Width-to-height ratio 1:2. Match the style of the attached image.
```

**Ambient shopkeeper with broom** → `32x64`
```
Next: a shopkeeper with broom. Full body, standing, facing the viewer (front view), arms down, feet together. Chibi proportions: head about one third of the height. Simple face: two dot eyes. Light from the top left. Plain #D0D0D0 background, no shadow, no text. Width-to-height ratio 1:2. Match the style of the attached image.
```

**Ambient taxi driver** → `32x64`
```
Next: a taxi driver. Full body, standing, facing the viewer (front view), arms down, feet together. Chibi proportions: head about one third of the height. Simple face: two dot eyes. Light from the top left. Plain #D0D0D0 background, no shadow, no text. Width-to-height ratio 1:2. Match the style of the attached image.
```

**Club kids: a high-school baseball player in white u** → `32x64`
```
Next: a high-school baseball player in white uniform and cap. Full body, standing, facing the viewer (front view), arms down, feet together. Chibi proportions: head about one third of the height. Simple face: two dot eyes. Light from the top left. Plain #D0D0D0 background, no shadow, no text. Width-to-height ratio 1:2. Match the style of the attached image.
```

**Club kids: a track athlete in a tracksuit** → `32x64`
```
Next: a track athlete in a tracksuit. Full body, standing, facing the viewer (front view), arms down, feet together. Chibi proportions: head about one third of the height. Simple face: two dot eyes. Light from the top left. Plain #D0D0D0 background, no shadow, no text. Width-to-height ratio 1:2. Match the style of the attached image.
```

**Club kids: a coach with a whistle** → `32x64`
```
Next: a coach with a whistle. Full body, standing, facing the viewer (front view), arms down, feet together. Chibi proportions: head about one third of the height. Simple face: two dot eyes. Light from the top left. Plain #D0D0D0 background, no shadow, no text. Width-to-height ratio 1:2. Match the style of the attached image.
```

**More ambient (from `AmbientPeople.asset`): angler with a fishing rod** → `32x64`
```
Next: angler with a fishing rod. Full body, standing, facing the viewer (front view), arms down, feet together. Chibi proportions: head about one third of the height. Simple face: two dot eyes. Light from the top left. Plain #D0D0D0 background, no shadow, no text. Width-to-height ratio 1:2. Match the style of the attached image.
```

**More ambient (from `AmbientPeople.asset`): book lover with a paper bag of books** → `32x64`
```
Next: book lover with a paper bag of books. Full body, standing, facing the viewer (front view), arms down, feet together. Chibi proportions: head about one third of the height. Simple face: two dot eyes. Light from the top left. Plain #D0D0D0 background, no shadow, no text. Width-to-height ratio 1:2. Match the style of the attached image.
```

**More ambient (from `AmbientPeople.asset`): shop clerk in an apron** → `32x64`
```
Next: shop clerk in an apron. Full body, standing, facing the viewer (front view), arms down, feet together. Chibi proportions: head about one third of the height. Simple face: two dot eyes. Light from the top left. Plain #D0D0D0 background, no shadow, no text. Width-to-height ratio 1:2. Match the style of the attached image.
```

**More ambient (from `AmbientPeople.asset`): commuter with a bag** → `32x64`
```
Next: commuter with a bag. Full body, standing, facing the viewer (front view), arms down, feet together. Chibi proportions: head about one third of the height. Simple face: two dot eyes. Light from the top left. Plain #D0D0D0 background, no shadow, no text. Width-to-height ratio 1:2. Match the style of the attached image.
```

**More ambient (from `AmbientPeople.asset`): young couple (two pictures)** → `32x64`
```
Next: young couple (two pictures). Full body, standing, facing the viewer (front view), arms down, feet together. Chibi proportions: head about one third of the height. Simple face: two dot eyes. Light from the top left. Plain #D0D0D0 background, no shadow, no text. Width-to-height ratio 1:2. Match the style of the attached image.
```

**More ambient (from `AmbientPeople.asset`): delivery man with a cardboard box** → `32x64`
```
Next: delivery man with a cardboard box. Full body, standing, facing the viewer (front view), arms down, feet together. Chibi proportions: head about one third of the height. Simple face: two dot eyes. Light from the top left. Plain #D0D0D0 background, no shadow, no text. Width-to-height ratio 1:2. Match the style of the attached image.
```

**More ambient (from `AmbientPeople.asset`): father with a toddler** → `32x64`
```
Next: father with a toddler. Full body, standing, facing the viewer (front view), arms down, feet together. Chibi proportions: head about one third of the height. Simple face: two dot eyes. Light from the top left. Plain #D0D0D0 background, no shadow, no text. Width-to-height ratio 1:2. Match the style of the attached image.
```

**More ambient (from `AmbientPeople.asset`): grandma with a shopping cart** → `32x64`
```
Next: grandma with a shopping cart. Full body, standing, facing the viewer (front view), arms down, feet together. Chibi proportions: head about one third of the height. Simple face: two dot eyes. Light from the top left. Plain #D0D0D0 background, no shadow, no text. Width-to-height ratio 1:2. Match the style of the attached image.
```

**More ambient (from `AmbientPeople.asset`): old woman with a parasol** → `32x64`
```
Next: old woman with a parasol. Full body, standing, facing the viewer (front view), arms down, feet together. Chibi proportions: head about one third of the height. Simple face: two dot eyes. Light from the top left. Plain #D0D0D0 background, no shadow, no text. Width-to-height ratio 1:2. Match the style of the attached image.
```

**More ambient (from `AmbientPeople.asset`): monk in dark robes** → `32x64`
```
Next: monk in dark robes. Full body, standing, facing the viewer (front view), arms down, feet together. Chibi proportions: head about one third of the height. Simple face: two dot eyes. Light from the top left. Plain #D0D0D0 background, no shadow, no text. Width-to-height ratio 1:2. Match the style of the attached image.
```

**More ambient (from `AmbientPeople.asset`): teenager with headphones** → `32x64`
```
Next: teenager with headphones. Full body, standing, facing the viewer (front view), arms down, feet together. Chibi proportions: head about one third of the height. Simple face: two dot eyes. Light from the top left. Plain #D0D0D0 background, no shadow, no text. Width-to-height ratio 1:2. Match the style of the attached image.
```

**More ambient (from `AmbientPeople.asset`): traveller with a suitcase** → `32x64`
```
Next: traveller with a suitcase. Full body, standing, facing the viewer (front view), arms down, feet together. Chibi proportions: head about one third of the height. Simple face: two dot eyes. Light from the top left. Plain #D0D0D0 background, no shadow, no text. Width-to-height ratio 1:2. Match the style of the attached image.
```

**More ambient (from `AmbientPeople.asset`): walker with a small dog** → `32x64`
```
Next: walker with a small dog. Full body, standing, facing the viewer (front view), arms down, feet together. Chibi proportions: head about one third of the height. Simple face: two dot eyes. Light from the top left. Plain #D0D0D0 background, no shadow, no text. Width-to-height ratio 1:2. Match the style of the attached image.
```

**More ambient (from `AmbientPeople.asset`): shopper with an eco bag** → `32x64`
```
Next: shopper with an eco bag. Full body, standing, facing the viewer (front view), arms down, feet together. Chibi proportions: head about one third of the height. Simple face: two dot eyes. Light from the top left. Plain #D0D0D0 background, no shadow, no text. Width-to-height ratio 1:2. Match the style of the attached image.
```

**More ambient (from `AmbientPeople.asset`): kid with a ball** → `32x64`
```
Next: kid with a ball. Full body, standing, facing the viewer (front view), arms down, feet together. Chibi proportions: head about one third of the height. Simple face: two dot eyes. Light from the top left. Plain #D0D0D0 background, no shadow, no text. Width-to-height ratio 1:2. Match the style of the attached image.
```

**More ambient (from `AmbientPeople.asset`): hanami group person sitting on a sheet** → `32x64`
```
Next: hanami group person sitting on a sheet. Full body, standing, facing the viewer (front view), arms down, feet together. Chibi proportions: head about one third of the height. Simple face: two dot eyes. Light from the top left. Plain #D0D0D0 background, no shadow, no text. Width-to-height ratio 1:2. Match the style of the attached image.
```

**Dog (1×1)** → `32x32`
```
Next: a shiba inu dog standing, side view facing left, 3/4 top-down view, light from the top left. Plain #D0D0D0 background, no shadow. Width-to-height ratio 1:1. Match the style of the attached image.
```

**Pet (1×1)** → `32x32`
```
Next: a small white family dog with a red collar, side view facing left, 3/4 top-down view, light from the top left. Plain #D0D0D0 background, no shadow. Width-to-height ratio 1:1. Match the style of the attached image.
```

**Cat (1×1)** → `32x32`
```
Next: a calico cat sitting, front view, 3/4 top-down view, light from the top left. Plain #D0D0D0 background, no shadow. Width-to-height ratio 1:1. Match the style of the attached image.
```

## 8. Props (chat "Props")

**Bench (2×1)** → `64x32`
```
Next: a wooden park bench with a metal frame, 3/4 top-down view, light from the top left. No text. Plain #D0D0D0 background, no ground, no shadow. Width-to-height ratio 2:1. Match the style of the attached image.
```

**Vending machine (1×2)** → `32x64`
```
Next: a Japanese drink vending machine, rows of colourful bottles, blank panel, 3/4 top-down view, light from the top left. No text. Plain #D0D0D0 background, no ground, no shadow. Width-to-height ratio 1:2. Match the style of the attached image.
```

**Bike rack (2×1)** → `64x32`
```
Next: a bicycle parking rack with two bicycles, 3/4 top-down view, light from the top left. No text. Plain #D0D0D0 background, no ground, no shadow. Width-to-height ratio 2:1. Match the style of the attached image.
```

**Taxi (2×1)** → `64x32`
```
Next: a Japanese taxi (Crown Comfort style), yellow-orange, blank roof light, 3/4 top-down view, light from the top left. No text. Plain #D0D0D0 background, no ground, no shadow. Width-to-height ratio 2:1. Match the style of the attached image.
```

**Fountain (3×2)** → `96x64`
```
Next: a round stone plaza fountain, 3/4 top-down view, light from the top left. No text. Plain #D0D0D0 background, no ground, no shadow. Width-to-height ratio 3:2. Match the style of the attached image.
```

**Stone lantern (1×2)** → `32x64`
```
Next: a Japanese stone lantern (toro), 3/4 top-down view, light from the top left. No text. Plain #D0D0D0 background, no ground, no shadow. Width-to-height ratio 1:2. Match the style of the attached image.
```

**Ball net (1×2)** → `32x64`
```
Next: one section of a tall green ball-stop net on a grey pole, 3/4 top-down view, light from the top left. No text. Plain #D0D0D0 background, no ground, no shadow. Width-to-height ratio 1:2. Match the style of the attached image.
```

**Road barrier (2×1)** → `64x32`
```
Next: a yellow-and-black striped road works barrier, 3/4 top-down view, light from the top left. No text. Plain #D0D0D0 background, no ground, no shadow. Width-to-height ratio 2:1. Match the style of the attached image.
```

**Level crossing barrier + signal (1×2)** → `32x64`
```
Next: a Japanese railway crossing signal post with two red lamps and a yellow-black barrier arm, 3/4 top-down view, light from the top left. No text. Plain #D0D0D0 background, no ground, no shadow. Width-to-height ratio 1:2. Match the style of the attached image.
```

**Train (12×2)** → `384x64`
```
Next: a two-car local train, cream and green, side view seen from above at 3/4, 3/4 top-down view, light from the top left. No text. Plain #D0D0D0 background, no ground, no shadow. Width-to-height ratio 6:1. Match the style of the attached image.
```

**Bus stop (1×2)** → `32x64`
```
Next: a round bus stop sign on a pole with a small bench, 3/4 top-down view, light from the top left. No text. Plain #D0D0D0 background, no ground, no shadow. Width-to-height ratio 1:2. Match the style of the attached image.
```

**Picnic sheet (2×2)** → `64x64`
```
Next: a blue-white checked picnic sheet with a bento box and cups, 3/4 top-down view, light from the top left. No text. Plain #D0D0D0 background, no ground, no shadow. Width-to-height ratio 1:1. Match the style of the attached image.
```

**Dropped money (1×1)** → `32x32`
```
Next: a brown paper envelope, 3/4 top-down view, light from the top left. No text. Plain #D0D0D0 background, no ground, no shadow. Width-to-height ratio 1:1. Match the style of the attached image.
```

## 9. Trees (chat "Trees")

**Tree (2×3)** → `64x96`
```
Next: a round deciduous street tree, 3/4 top-down view, light from the top left. Whole tree with trunk, crown made of a few big leaf clusters. No text. Plain #D0D0D0 background, no ground, no shadow. Width-to-height ratio 2:3. Match the style of the attached image.
```

**Sakura (2×3)** → `64x96`
```
Next: a cherry tree in full bloom, pink crown, 3/4 top-down view, light from the top left. Whole tree with trunk, crown made of a few big leaf clusters. No text. Plain #D0D0D0 background, no ground, no shadow. Width-to-height ratio 2:3. Match the style of the attached image.
```

**Forest tree (2×3)** → `64x96`
```
Next: a dark green Japanese cedar / pine for a hillside forest, 3/4 top-down view, light from the top left. Whole tree with trunk, crown made of a few big leaf clusters. No text. Plain #D0D0D0 background, no ground, no shadow. Width-to-height ratio 2:3. Match the style of the attached image.
```

## 11. Interior furniture (chat "Interior")

One piece per picture. Size = tiles × 32 (e.g. 3×1 → `96x32`, 2×2 → `64x64`, 1×2 → `32x64`).

### Player house (Home)

**bed (1×2)** → `32x64`
```
Next: a bed for a small Japanese player house. 3/4 top-down view (front face and a little of the top), light from the top left, standing on its own, as if against a room's back wall. No text, labels stay blank. Plain #D0D0D0 background, no floor, no shadow. Match the style of the attached image. Width-to-height ratio 1:2.
```

**study desk with chair (2×1)** → `64x32`
```
Next: a study desk with chair for a small Japanese player house. 3/4 top-down view (front face and a little of the top), light from the top left, standing on its own, as if against a room's back wall. No text, labels stay blank. Plain #D0D0D0 background, no floor, no shadow. Match the style of the attached image. Width-to-height ratio 2:1.
```

**sofa (3×1)** → `96x32`
```
Next: a sofa for a small Japanese player house. 3/4 top-down view (front face and a little of the top), light from the top left, standing on its own, as if against a room's back wall. No text, labels stay blank. Plain #D0D0D0 background, no floor, no shadow. Match the style of the attached image. Width-to-height ratio 3:1.
```

**low table (chabudai) (2×1)** → `64x32`
```
Next: a low table (chabudai) for a small Japanese player house. 3/4 top-down view (front face and a little of the top), light from the top left, standing on its own, as if against a room's back wall. No text, labels stay blank. Plain #D0D0D0 background, no floor, no shadow. Match the style of the attached image. Width-to-height ratio 2:1.
```

**TV on a stand (2×1)** → `64x32`
```
Next: a TV on a stand for a small Japanese player house. 3/4 top-down view (front face and a little of the top), light from the top left, standing on its own, as if against a room's back wall. No text, labels stay blank. Plain #D0D0D0 background, no floor, no shadow. Match the style of the attached image. Width-to-height ratio 2:1.
```

**kitchen counter with sink (3×1)** → `96x32`
```
Next: a kitchen counter with sink for a small Japanese player house. 3/4 top-down view (front face and a little of the top), light from the top left, standing on its own, as if against a room's back wall. No text, labels stay blank. Plain #D0D0D0 background, no floor, no shadow. Match the style of the attached image. Width-to-height ratio 3:1.
```

**gas stove (1×1)** → `32x32`
```
Next: a gas stove for a small Japanese player house. 3/4 top-down view (front face and a little of the top), light from the top left, standing on its own, as if against a room's back wall. No text, labels stay blank. Plain #D0D0D0 background, no floor, no shadow. Match the style of the attached image. Width-to-height ratio 1:1.
```

**fridge (1×2)** → `32x64`
```
Next: a fridge for a small Japanese player house. 3/4 top-down view (front face and a little of the top), light from the top left, standing on its own, as if against a room's back wall. No text, labels stay blank. Plain #D0D0D0 background, no floor, no shadow. Match the style of the attached image. Width-to-height ratio 1:2.
```

**dining table with 4 chairs (3×2)** → `96x64`
```
Next: a dining table with 4 chairs for a small Japanese player house. 3/4 top-down view (front face and a little of the top), light from the top left, standing on its own, as if against a room's back wall. No text, labels stay blank. Plain #D0D0D0 background, no floor, no shadow. Match the style of the attached image. Width-to-height ratio 3:2.
```

**shoe shelf (genkan) (2×1)** → `64x32`
```
Next: a shoe shelf (genkan) for a small Japanese player house. 3/4 top-down view (front face and a little of the top), light from the top left, standing on its own, as if against a room's back wall. No text, labels stay blank. Plain #D0D0D0 background, no floor, no shadow. Match the style of the attached image. Width-to-height ratio 2:1.
```

**wardrobe (2×2)** → `64x64`
```
Next: a wardrobe for a small Japanese player house. 3/4 top-down view (front face and a little of the top), light from the top left, standing on its own, as if against a room's back wall. No text, labels stay blank. Plain #D0D0D0 background, no floor, no shadow. Match the style of the attached image. Width-to-height ratio 1:1.
```

**bookshelf (2×2)** → `64x64`
```
Next: a bookshelf for a small Japanese player house. 3/4 top-down view (front face and a little of the top), light from the top left, standing on its own, as if against a room's back wall. No text, labels stay blank. Plain #D0D0D0 background, no floor, no shadow. Match the style of the attached image. Width-to-height ratio 1:1.
```

**laundry basket (1×1)** → `32x32`
```
Next: a laundry basket for a small Japanese player house. 3/4 top-down view (front face and a little of the top), light from the top left, standing on its own, as if against a room's back wall. No text, labels stay blank. Plain #D0D0D0 background, no floor, no shadow. Match the style of the attached image. Width-to-height ratio 1:1.
```

**family altar shelf (1×1)** → `32x32`
```
Next: a family altar shelf for a small Japanese player house. 3/4 top-down view (front face and a little of the top), light from the top left, standing on its own, as if against a room's back wall. No text, labels stay blank. Plain #D0D0D0 background, no floor, no shadow. Match the style of the attached image. Width-to-height ratio 1:1.
```

### Supermarket

**long goods shelf (4×1)** → `128x32`
```
Next: a long goods shelf (snacks, cans, bottles, rice bags) for a small Japanese supermarket. 3/4 top-down view (front face and a little of the top), light from the top left, standing on its own, as if against a room's back wall. No text, labels stay blank. Plain #D0D0D0 background, no floor, no shadow. Match the style of the attached image. Width-to-height ratio 4:1.
```

**chilled case (3×1)** → `96x32`
```
Next: a chilled case for a small Japanese supermarket. 3/4 top-down view (front face and a little of the top), light from the top left, standing on its own, as if against a room's back wall. No text, labels stay blank. Plain #D0D0D0 background, no floor, no shadow. Match the style of the attached image. Width-to-height ratio 3:1.
```

**vegetable display table (3×2)** → `96x64`
```
Next: a vegetable display table for a small Japanese supermarket. 3/4 top-down view (front face and a little of the top), light from the top left, standing on its own, as if against a room's back wall. No text, labels stay blank. Plain #D0D0D0 background, no floor, no shadow. Match the style of the attached image. Width-to-height ratio 3:2.
```

**bread shelf (2×2)** → `64x64`
```
Next: a bread shelf for a small Japanese supermarket. 3/4 top-down view (front face and a little of the top), light from the top left, standing on its own, as if against a room's back wall. No text, labels stay blank. Plain #D0D0D0 background, no floor, no shadow. Match the style of the attached image. Width-to-height ratio 1:1.
```

**register counter (3×1)** → `96x32`
```
Next: a register counter for a small Japanese supermarket. 3/4 top-down view (front face and a little of the top), light from the top left, standing on its own, as if against a room's back wall. No text, labels stay blank. Plain #D0D0D0 background, no floor, no shadow. Match the style of the attached image. Width-to-height ratio 3:1.
```

**basket stack (1×1)** → `32x32`
```
Next: a basket stack for a small Japanese supermarket. 3/4 top-down view (front face and a little of the top), light from the top left, standing on its own, as if against a room's back wall. No text, labels stay blank. Plain #D0D0D0 background, no floor, no shadow. Match the style of the attached image. Width-to-height ratio 1:1.
```

**shopping cart (1×1)** → `32x32`
```
Next: a shopping cart for a small Japanese supermarket. 3/4 top-down view (front face and a little of the top), light from the top left, standing on its own, as if against a room's back wall. No text, labels stay blank. Plain #D0D0D0 background, no floor, no shadow. Match the style of the attached image. Width-to-height ratio 1:1.
```

### Konbini

**drinks fridge wall (3×2)** → `96x64`
```
Next: a drinks fridge wall for a small Japanese konbini. 3/4 top-down view (front face and a little of the top), light from the top left, standing on its own, as if against a room's back wall. No text, labels stay blank. Plain #D0D0D0 background, no floor, no shadow. Match the style of the attached image. Width-to-height ratio 3:2.
```

**magazine rack (2×1)** → `64x32`
```
Next: a magazine rack for a small Japanese konbini. 3/4 top-down view (front face and a little of the top), light from the top left, standing on its own, as if against a room's back wall. No text, labels stay blank. Plain #D0D0D0 background, no floor, no shadow. Match the style of the attached image. Width-to-height ratio 2:1.
```

**onigiri / bento shelf (2×1)** → `64x32`
```
Next: a onigiri / bento shelf for a small Japanese konbini. 3/4 top-down view (front face and a little of the top), light from the top left, standing on its own, as if against a room's back wall. No text, labels stay blank. Plain #D0D0D0 background, no floor, no shadow. Match the style of the attached image. Width-to-height ratio 2:1.
```

**register counter with hot-snack case (3×1)** → `96x32`
```
Next: a register counter with hot-snack case for a small Japanese konbini. 3/4 top-down view (front face and a little of the top), light from the top left, standing on its own, as if against a room's back wall. No text, labels stay blank. Plain #D0D0D0 background, no floor, no shadow. Match the style of the attached image. Width-to-height ratio 3:1.
```

**copy / print machine (1×2)** → `32x64`
```
Next: a copy / print machine for a small Japanese konbini. 3/4 top-down view (front face and a little of the top), light from the top left, standing on its own, as if against a room's back wall. No text, labels stay blank. Plain #D0D0D0 background, no floor, no shadow. Match the style of the attached image. Width-to-height ratio 1:2.
```

**ATM (1×2)** → `32x64`
```
Next: a ATM for a small Japanese konbini. 3/4 top-down view (front face and a little of the top), light from the top left, standing on its own, as if against a room's back wall. No text, labels stay blank. Plain #D0D0D0 background, no floor, no shadow. Match the style of the attached image. Width-to-height ratio 1:2.
```

**coffee machine (1×1)** → `32x32`
```
Next: a coffee machine for a small Japanese konbini. 3/4 top-down view (front face and a little of the top), light from the top left, standing on its own, as if against a room's back wall. No text, labels stay blank. Plain #D0D0D0 background, no floor, no shadow. Match the style of the attached image. Width-to-height ratio 1:1.
```

### Daiso

**small-goods shelf (3×2)** → `96x64`
```
Next: a small-goods shelf (kitchen, stationery) for a small Japanese daiso. 3/4 top-down view (front face and a little of the top), light from the top left, standing on its own, as if against a room's back wall. No text, labels stay blank. Plain #D0D0D0 background, no floor, no shadow. Match the style of the attached image. Width-to-height ratio 3:2.
```

**bargain bin (2×1)** → `64x32`
```
Next: a bargain bin for a small Japanese daiso. 3/4 top-down view (front face and a little of the top), light from the top left, standing on its own, as if against a room's back wall. No text, labels stay blank. Plain #D0D0D0 background, no floor, no shadow. Match the style of the attached image. Width-to-height ratio 2:1.
```

### Home center

**tool shelf (3×2)** → `96x64`
```
Next: a tool shelf for a small Japanese home center. 3/4 top-down view (front face and a little of the top), light from the top left, standing on its own, as if against a room's back wall. No text, labels stay blank. Plain #D0D0D0 background, no floor, no shadow. Match the style of the attached image. Width-to-height ratio 3:2.
```

**pallet of soil / fertilizer bags (2×1)** → `64x32`
```
Next: a pallet of soil / fertilizer bags for a small Japanese home center. 3/4 top-down view (front face and a little of the top), light from the top left, standing on its own, as if against a room's back wall. No text, labels stay blank. Plain #D0D0D0 background, no floor, no shadow. Match the style of the attached image. Width-to-height ratio 2:1.
```

**plant pots on a rack (2×1)** → `64x32`
```
Next: a plant pots on a rack for a small Japanese home center. 3/4 top-down view (front face and a little of the top), light from the top left, standing on its own, as if against a room's back wall. No text, labels stay blank. Plain #D0D0D0 background, no floor, no shadow. Match the style of the attached image. Width-to-height ratio 2:1.
```

**paint cans shelf (2×2)** → `64x64`
```
Next: a paint cans shelf for a small Japanese home center. 3/4 top-down view (front face and a little of the top), light from the top left, standing on its own, as if against a room's back wall. No text, labels stay blank. Plain #D0D0D0 background, no floor, no shadow. Match the style of the attached image. Width-to-height ratio 1:1.
```

### Flower shop

**stepped flower bucket stand (3×2)** → `96x64`
```
Next: a stepped flower bucket stand for a small Japanese flower shop. 3/4 top-down view (front face and a little of the top), light from the top left, standing on its own, as if against a room's back wall. No text, labels stay blank. Plain #D0D0D0 background, no floor, no shadow. Match the style of the attached image. Width-to-height ratio 3:2.
```

**cooler with bouquets (2×2)** → `64x64`
```
Next: a cooler with bouquets for a small Japanese flower shop. 3/4 top-down view (front face and a little of the top), light from the top left, standing on its own, as if against a room's back wall. No text, labels stay blank. Plain #D0D0D0 background, no floor, no shadow. Match the style of the attached image. Width-to-height ratio 1:1.
```

**wrapping counter (2×1)** → `64x32`
```
Next: a wrapping counter for a small Japanese flower shop. 3/4 top-down view (front face and a little of the top), light from the top left, standing on its own, as if against a room's back wall. No text, labels stay blank. Plain #D0D0D0 background, no floor, no shadow. Match the style of the attached image. Width-to-height ratio 2:1.
```

### Cake shop

**glass cake showcase (3×1)** → `96x32`
```
Next: a glass cake showcase for a small Japanese cake shop. 3/4 top-down view (front face and a little of the top), light from the top left, standing on its own, as if against a room's back wall. No text, labels stay blank. Plain #D0D0D0 background, no floor, no shadow. Match the style of the attached image. Width-to-height ratio 3:1.
```

**shelf with boxed sweets (2×2)** → `64x64`
```
Next: a shelf with boxed sweets for a small Japanese cake shop. 3/4 top-down view (front face and a little of the top), light from the top left, standing on its own, as if against a room's back wall. No text, labels stay blank. Plain #D0D0D0 background, no floor, no shadow. Match the style of the attached image. Width-to-height ratio 1:1.
```

**café table (2×2)** → `64x64`
```
Next: a café table for a small Japanese cake shop. 3/4 top-down view (front face and a little of the top), light from the top left, standing on its own, as if against a room's back wall. No text, labels stay blank. Plain #D0D0D0 background, no floor, no shadow. Match the style of the attached image. Width-to-height ratio 1:1.
```

### Bakery

**bread tray shelf (3×2)** → `96x64`
```
Next: a bread tray shelf for a small Japanese bakery. 3/4 top-down view (front face and a little of the top), light from the top left, standing on its own, as if against a room's back wall. No text, labels stay blank. Plain #D0D0D0 background, no floor, no shadow. Match the style of the attached image. Width-to-height ratio 3:2.
```

**tray and tongs stand (1×1)** → `32x32`
```
Next: a tray and tongs stand for a small Japanese bakery. 3/4 top-down view (front face and a little of the top), light from the top left, standing on its own, as if against a room's back wall. No text, labels stay blank. Plain #D0D0D0 background, no floor, no shadow. Match the style of the attached image. Width-to-height ratio 1:1.
```

**bread basket table (2×1)** → `64x32`
```
Next: a bread basket table for a small Japanese bakery. 3/4 top-down view (front face and a little of the top), light from the top left, standing on its own, as if against a room's back wall. No text, labels stay blank. Plain #D0D0D0 background, no floor, no shadow. Match the style of the attached image. Width-to-height ratio 2:1.
```

### Butcher

**meat showcase fridge (3×1)** → `96x32`
```
Next: a meat showcase fridge for a small Japanese butcher. 3/4 top-down view (front face and a little of the top), light from the top left, standing on its own, as if against a room's back wall. No text, labels stay blank. Plain #D0D0D0 background, no floor, no shadow. Match the style of the attached image. Width-to-height ratio 3:1.
```

**scale on the counter (1×1)** → `32x32`
```
Next: a scale on the counter for a small Japanese butcher. 3/4 top-down view (front face and a little of the top), light from the top left, standing on its own, as if against a room's back wall. No text, labels stay blank. Plain #D0D0D0 background, no floor, no shadow. Match the style of the attached image. Width-to-height ratio 1:1.
```

**hanging menu board (blank) (2×1)** → `64x32`
```
Next: a hanging menu board (blank) for a small Japanese butcher. 3/4 top-down view (front face and a little of the top), light from the top left, standing on its own, as if against a room's back wall. No text, labels stay blank. Plain #D0D0D0 background, no floor, no shadow. Match the style of the attached image. Width-to-height ratio 2:1.
```

### Dagashiya

**low sweets shelf with jars (3×1)** → `96x32`
```
Next: a low sweets shelf with jars for a small Japanese dagashiya. 3/4 top-down view (front face and a little of the top), light from the top left, standing on its own, as if against a room's back wall. No text, labels stay blank. Plain #D0D0D0 background, no floor, no shadow. Match the style of the attached image. Width-to-height ratio 3:1.
```

**capsule toy machines (2×1)** → `64x32`
```
Next: a capsule toy machines for a small Japanese dagashiya. 3/4 top-down view (front face and a little of the top), light from the top left, standing on its own, as if against a room's back wall. No text, labels stay blank. Plain #D0D0D0 background, no floor, no shadow. Match the style of the attached image. Width-to-height ratio 2:1.
```

**old wooden register counter (2×1)** → `64x32`
```
Next: a old wooden register counter for a small Japanese dagashiya. 3/4 top-down view (front face and a little of the top), light from the top left, standing on its own, as if against a room's back wall. No text, labels stay blank. Plain #D0D0D0 background, no floor, no shadow. Match the style of the attached image. Width-to-height ratio 2:1.
```

**ice-cream freezer (2×1)** → `64x32`
```
Next: a ice-cream freezer for a small Japanese dagashiya. 3/4 top-down view (front face and a little of the top), light from the top left, standing on its own, as if against a room's back wall. No text, labels stay blank. Plain #D0D0D0 background, no floor, no shadow. Match the style of the attached image. Width-to-height ratio 2:1.
```

### Post office

**service counter with glass window (4×1)** → `128x32`
```
Next: a service counter with glass window for a small Japanese post office. 3/4 top-down view (front face and a little of the top), light from the top left, standing on its own, as if against a room's back wall. No text, labels stay blank. Plain #D0D0D0 background, no floor, no shadow. Match the style of the attached image. Width-to-height ratio 4:1.
```

**parcel scale (1×1)** → `32x32`
```
Next: a parcel scale for a small Japanese post office. 3/4 top-down view (front face and a little of the top), light from the top left, standing on its own, as if against a room's back wall. No text, labels stay blank. Plain #D0D0D0 background, no floor, no shadow. Match the style of the attached image. Width-to-height ratio 1:1.
```

**writing desk with forms (2×1)** → `64x32`
```
Next: a writing desk with forms for a small Japanese post office. 3/4 top-down view (front face and a little of the top), light from the top left, standing on its own, as if against a room's back wall. No text, labels stay blank. Plain #D0D0D0 background, no floor, no shadow. Match the style of the attached image. Width-to-height ratio 2:1.
```

**ATM (1×2)** → `32x64`
```
Next: a ATM for a small Japanese post office. 3/4 top-down view (front face and a little of the top), light from the top left, standing on its own, as if against a room's back wall. No text, labels stay blank. Plain #D0D0D0 background, no floor, no shadow. Match the style of the attached image. Width-to-height ratio 1:2.
```

### City hall

**long service counter (4×1)** → `128x32`
```
Next: a long service counter for a small Japanese city hall. 3/4 top-down view (front face and a little of the top), light from the top left, standing on its own, as if against a room's back wall. No text, labels stay blank. Plain #D0D0D0 background, no floor, no shadow. Match the style of the attached image. Width-to-height ratio 4:1.
```

**number ticket machine (1×2)** → `32x64`
```
Next: a number ticket machine for a small Japanese city hall. 3/4 top-down view (front face and a little of the top), light from the top left, standing on its own, as if against a room's back wall. No text, labels stay blank. Plain #D0D0D0 background, no floor, no shadow. Match the style of the attached image. Width-to-height ratio 1:2.
```

**brochure rack (1×2)** → `32x64`
```
Next: a brochure rack for a small Japanese city hall. 3/4 top-down view (front face and a little of the top), light from the top left, standing on its own, as if against a room's back wall. No text, labels stay blank. Plain #D0D0D0 background, no floor, no shadow. Match the style of the attached image. Width-to-height ratio 1:2.
```

### Hospital

**reception counter (4×1)** → `128x32`
```
Next: a reception counter for a small Japanese hospital. 3/4 top-down view (front face and a little of the top), light from the top left, standing on its own, as if against a room's back wall. No text, labels stay blank. Plain #D0D0D0 background, no floor, no shadow. Match the style of the attached image. Width-to-height ratio 4:1.
```

**medicine window (2×1)** → `64x32`
```
Next: a medicine window for a small Japanese hospital. 3/4 top-down view (front face and a little of the top), light from the top left, standing on its own, as if against a room's back wall. No text, labels stay blank. Plain #D0D0D0 background, no floor, no shadow. Match the style of the attached image. Width-to-height ratio 2:1.
```

**wheelchair (1×1)** → `32x32`
```
Next: a wheelchair for a small Japanese hospital. 3/4 top-down view (front face and a little of the top), light from the top left, standing on its own, as if against a room's back wall. No text, labels stay blank. Plain #D0D0D0 background, no floor, no shadow. Match the style of the attached image. Width-to-height ratio 1:1.
```

**vending machine (1×2)** → `32x64`
```
Next: a vending machine for a small Japanese hospital. 3/4 top-down view (front face and a little of the top), light from the top left, standing on its own, as if against a room's back wall. No text, labels stay blank. Plain #D0D0D0 background, no floor, no shadow. Match the style of the attached image. Width-to-height ratio 1:2.
```

### Pharmacy

**medicine shelf (2×2)** → `64x64`
```
Next: a medicine shelf for a small Japanese pharmacy. 3/4 top-down view (front face and a little of the top), light from the top left, standing on its own, as if against a room's back wall. No text, labels stay blank. Plain #D0D0D0 background, no floor, no shadow. Match the style of the attached image. Width-to-height ratio 1:1.
```

**counter (3×1)** → `96x32`
```
Next: a counter for a small Japanese pharmacy. 3/4 top-down view (front face and a little of the top), light from the top left, standing on its own, as if against a room's back wall. No text, labels stay blank. Plain #D0D0D0 background, no floor, no shadow. Match the style of the attached image. Width-to-height ratio 3:1.
```

**blood pressure machine (1×2)** → `32x64`
```
Next: a blood pressure machine for a small Japanese pharmacy. 3/4 top-down view (front face and a little of the top), light from the top left, standing on its own, as if against a room's back wall. No text, labels stay blank. Plain #D0D0D0 background, no floor, no shadow. Match the style of the attached image. Width-to-height ratio 1:2.
```

### Library

**tall bookshelf (2×2)** → `64x64`
```
Next: a tall bookshelf for a small Japanese library. 3/4 top-down view (front face and a little of the top), light from the top left, standing on its own, as if against a room's back wall. No text, labels stay blank. Plain #D0D0D0 background, no floor, no shadow. Match the style of the attached image. Width-to-height ratio 1:1.
```

**reading table with 4 chairs (3×2)** → `96x64`
```
Next: a reading table with 4 chairs for a small Japanese library. 3/4 top-down view (front face and a little of the top), light from the top left, standing on its own, as if against a room's back wall. No text, labels stay blank. Plain #D0D0D0 background, no floor, no shadow. Match the style of the attached image. Width-to-height ratio 3:2.
```

**return counter (3×1)** → `96x32`
```
Next: a return counter for a small Japanese library. 3/4 top-down view (front face and a little of the top), light from the top left, standing on its own, as if against a room's back wall. No text, labels stay blank. Plain #D0D0D0 background, no floor, no shadow. Match the style of the attached image. Width-to-height ratio 3:1.
```

**book return box (1×1)** → `32x32`
```
Next: a book return box for a small Japanese library. 3/4 top-down view (front face and a little of the top), light from the top left, standing on its own, as if against a room's back wall. No text, labels stay blank. Plain #D0D0D0 background, no floor, no shadow. Match the style of the attached image. Width-to-height ratio 1:1.
```

**picture-book corner rug (2×2)** → `64x64`
```
Next: a picture-book corner rug for a small Japanese library. 3/4 top-down view (front face and a little of the top), light from the top left, standing on its own, as if against a room's back wall. No text, labels stay blank. Plain #D0D0D0 background, no floor, no shadow. Match the style of the attached image. Width-to-height ratio 1:1.
```

### Cafe

**counter with coffee machine (3×1)** → `96x32`
```
Next: a counter with coffee machine for a small Japanese cafe. 3/4 top-down view (front face and a little of the top), light from the top left, standing on its own, as if against a room's back wall. No text, labels stay blank. Plain #D0D0D0 background, no floor, no shadow. Match the style of the attached image. Width-to-height ratio 3:1.
```

**café table with 2 chairs (2×2)** → `64x64`
```
Next: a café table with 2 chairs for a small Japanese cafe. 3/4 top-down view (front face and a little of the top), light from the top left, standing on its own, as if against a room's back wall. No text, labels stay blank. Plain #D0D0D0 background, no floor, no shadow. Match the style of the attached image. Width-to-height ratio 1:1.
```

**menu chalkboard (blank) (1×2)** → `32x64`
```
Next: a menu chalkboard (blank) for a small Japanese cafe. 3/4 top-down view (front face and a little of the top), light from the top left, standing on its own, as if against a room's back wall. No text, labels stay blank. Plain #D0D0D0 background, no floor, no shadow. Match the style of the attached image. Width-to-height ratio 1:2.
```

**cake showcase (2×1)** → `64x32`
```
Next: a cake showcase for a small Japanese cafe. 3/4 top-down view (front face and a little of the top), light from the top left, standing on its own, as if against a room's back wall. No text, labels stay blank. Plain #D0D0D0 background, no floor, no shadow. Match the style of the attached image. Width-to-height ratio 2:1.
```

### Laundry

**washing machine (1×1)** → `32x32`
```
Next: a washing machine for a small Japanese laundry. 3/4 top-down view (front face and a little of the top), light from the top left, standing on its own, as if against a room's back wall. No text, labels stay blank. Plain #D0D0D0 background, no floor, no shadow. Match the style of the attached image. Width-to-height ratio 1:1.
```

**stacked dryer (1×2)** → `32x64`
```
Next: a stacked dryer for a small Japanese laundry. 3/4 top-down view (front face and a little of the top), light from the top left, standing on its own, as if against a room's back wall. No text, labels stay blank. Plain #D0D0D0 background, no floor, no shadow. Match the style of the attached image. Width-to-height ratio 1:2.
```

**folding table (2×1)** → `64x32`
```
Next: a folding table for a small Japanese laundry. 3/4 top-down view (front face and a little of the top), light from the top left, standing on its own, as if against a room's back wall. No text, labels stay blank. Plain #D0D0D0 background, no floor, no shadow. Match the style of the attached image. Width-to-height ratio 2:1.
```

**bench (2×1)** → `64x32`
```
Next: a bench for a small Japanese laundry. 3/4 top-down view (front face and a little of the top), light from the top left, standing on its own, as if against a room's back wall. No text, labels stay blank. Plain #D0D0D0 background, no floor, no shadow. Match the style of the attached image. Width-to-height ratio 2:1.
```

**coin changer (1×2)** → `32x64`
```
Next: a coin changer for a small Japanese laundry. 3/4 top-down view (front face and a little of the top), light from the top left, standing on its own, as if against a room's back wall. No text, labels stay blank. Plain #D0D0D0 background, no floor, no shadow. Match the style of the attached image. Width-to-height ratio 1:2.
```

### Restaurant

**booth table with benches (3×2)** → `96x64`
```
Next: a booth table with benches for a small Japanese restaurant. 3/4 top-down view (front face and a little of the top), light from the top left, standing on its own, as if against a room's back wall. No text, labels stay blank. Plain #D0D0D0 background, no floor, no shadow. Match the style of the attached image. Width-to-height ratio 3:2.
```

**table for two (2×2)** → `64x64`
```
Next: a table for two for a small Japanese restaurant. 3/4 top-down view (front face and a little of the top), light from the top left, standing on its own, as if against a room's back wall. No text, labels stay blank. Plain #D0D0D0 background, no floor, no shadow. Match the style of the attached image. Width-to-height ratio 1:1.
```

**food sample showcase (3×1)** → `96x32`
```
Next: a food sample showcase for a small Japanese restaurant. 3/4 top-down view (front face and a little of the top), light from the top left, standing on its own, as if against a room's back wall. No text, labels stay blank. Plain #D0D0D0 background, no floor, no shadow. Match the style of the attached image. Width-to-height ratio 3:1.
```

**kitchen pass window (3×1)** → `96x32`
```
Next: a kitchen pass window for a small Japanese restaurant. 3/4 top-down view (front face and a little of the top), light from the top left, standing on its own, as if against a room's back wall. No text, labels stay blank. Plain #D0D0D0 background, no floor, no shadow. Match the style of the attached image. Width-to-height ratio 3:1.
```

### Greengrocer

**slanted crate stand (3×2)** → `96x64`
```
Next: a slanted crate stand for a small Japanese greengrocer. 3/4 top-down view (front face and a little of the top), light from the top left, standing on its own, as if against a room's back wall. No text, labels stay blank. Plain #D0D0D0 background, no floor, no shadow. Match the style of the attached image. Width-to-height ratio 3:2.
```

**fruit crate pile (2×1)** → `64x32`
```
Next: a fruit crate pile for a small Japanese greengrocer. 3/4 top-down view (front face and a little of the top), light from the top left, standing on its own, as if against a room's back wall. No text, labels stay blank. Plain #D0D0D0 background, no floor, no shadow. Match the style of the attached image. Width-to-height ratio 2:1.
```

**scale counter (2×1)** → `64x32`
```
Next: a scale counter for a small Japanese greengrocer. 3/4 top-down view (front face and a little of the top), light from the top left, standing on its own, as if against a room's back wall. No text, labels stay blank. Plain #D0D0D0 background, no floor, no shadow. Match the style of the attached image. Width-to-height ratio 2:1.
```

### Drugstore

**goods shelf (3×2)** → `96x64`
```
Next: a goods shelf for a small Japanese drugstore. 3/4 top-down view (front face and a little of the top), light from the top left, standing on its own, as if against a room's back wall. No text, labels stay blank. Plain #D0D0D0 background, no floor, no shadow. Match the style of the attached image. Width-to-height ratio 3:2.
```

### Common pieces (any room)

**door mat (2×1)** → `64x32`
```
Next: a door mat. 3/4 top-down view (front face and a little of the top), light from the top left, standing on its own, as if against a room's back wall. No text, labels stay blank. Plain #D0D0D0 background, no floor, no shadow. Match the style of the attached image. Width-to-height ratio 2:1.
```

**potted plant (1×1)** → `32x32`
```
Next: a potted plant. 3/4 top-down view (front face and a little of the top), light from the top left, standing on its own, as if against a room's back wall. No text, labels stay blank. Plain #D0D0D0 background, no floor, no shadow. Match the style of the attached image. Width-to-height ratio 1:1.
```

**round wall clock (1×1)** → `32x32`
```
Next: a round wall clock. 3/4 top-down view (front face and a little of the top), light from the top left, standing on its own, as if against a room's back wall. No text, labels stay blank. Plain #D0D0D0 background, no floor, no shadow. Match the style of the attached image. Width-to-height ratio 1:1.
```

**wall window with curtains (2×1)** → `64x32`
```
Next: a wall window with curtains. 3/4 top-down view (front face and a little of the top), light from the top left, standing on its own, as if against a room's back wall. No text, labels stay blank. Plain #D0D0D0 background, no floor, no shadow. Match the style of the attached image. Width-to-height ratio 2:1.
```

**cash register counter (3×1)** → `96x32`
```
Next: a cash register counter. 3/4 top-down view (front face and a little of the top), light from the top left, standing on its own, as if against a room's back wall. No text, labels stay blank. Plain #D0D0D0 background, no floor, no shadow. Match the style of the attached image. Width-to-height ratio 3:1.
```

**waiting bench (2×1)** → `64x32`
```
Next: a waiting bench. 3/4 top-down view (front face and a little of the top), light from the top left, standing on its own, as if against a room's back wall. No text, labels stay blank. Plain #D0D0D0 background, no floor, no shadow. Match the style of the attached image. Width-to-height ratio 2:1.
```

**small rubbish bin (1×1)** → `32x32`
```
Next: a small rubbish bin. 3/4 top-down view (front face and a little of the top), light from the top left, standing on its own, as if against a room's back wall. No text, labels stay blank. Plain #D0D0D0 background, no floor, no shadow. Match the style of the attached image. Width-to-height ratio 1:1.
```

## 12. UI mocks (chat "UI")

Paste this setup instead of block 0 (palette attached):
```
For this chat you make UI style mocks for my original cozy 2D pixel-art game "Otsukai" (errands in a small
Japanese town). Rules for every image: 16:9 game screen, pixel-art look with crisp 1-2 px outlines, flat colours
close to the attached palette, warm Japanese stationery feel (paper, wood, washi tape, stamps). NO TEXT, NO
LETTERS, NO NUMBERS anywhere: leave empty boxes or light lines where text goes. Keep the same frame style,
corner shape and colours in every image. Reply "OK".
```
Then one block per screen (all → mock only, Claude draws the real 9-slice parts):

**HUD** → `mock 16:9`
```
Next: the in-game HUD over a simple top-down town: top-left a small card with a clock icon and a sun icon; below it a task card with a star icon and two empty text lines; top-right a small timer card; a round arrow marker near the centre pointing to the right. Match the style of the attached image.
```

**Dialog** → `mock 16:9`
```
Next: a dialogue box across the bottom of the screen with a small name tab on its top-left edge and a small down-arrow mark at the bottom-right; the game world is blurred behind. Match the style of the attached image.
```

**Speech bubble + [E] prompt** → `mock 16:9`
```
Next: a chibi character with a small speech bubble above the head (tail pointing down), and next to a door a small square key-cap icon with an empty label plate beside it. Match the style of the attached image.
```

**Shopping memo** → `mock 16:9`
```
Next: a paper shopping memo pinned to the screen's right side with a strip of washi tape, five lines each with an empty checkbox, two of them checked. Match the style of the attached image.
```

**Inventory** → `mock 16:9`
```
Next: a small bag panel on the left side with six rows, each row an empty square icon slot, an empty name line and a small count box; one row highlighted. Match the style of the attached image.
```

**Errand offer** → `mock 16:9`
```
Next: a centred request card with a square portrait frame on the left, three empty text lines, and two buttons at the bottom (green accept, grey later). Match the style of the attached image.
```

**Mode select** → `mock 16:9`
```
Next: a wooden notice board in the middle of the screen with four pinned paper cards side by side, each with a simple icon (house, calendar, stopwatch, book) and empty text lines; the fourth card has a small padlock. Match the style of the attached image.
```

**Period banner + toast** → `mock 16:9`
```
Next: a wide paper ribbon with folded ends across the upper third of the screen, empty; and a small rounded notice pill sliding in at the top centre. Match the style of the attached image.
```

**Pause menu** → `mock 16:9`
```
Next: a centred paper panel with a wooden frame and four stacked buttons (one highlighted), game dimmed behind. Match the style of the attached image.
```

**Buttons sheet** → `mock 16:9`
```
Next: a sheet of UI buttons in three states each (normal, hover, pressed): green, grey and red, plus small square icon buttons; on a plain #D0D0D0 background. Match the style of the attached image.
```

**Icons sheet** → `mock 16:9`
```
Next: a sheet of small UI icons on #D0D0D0: star, exclamation mark, clock, sun (morning), high sun (afternoon), sunset (evening), moon (night), stopwatch, padlock, checkbox empty, checkbox checked, arrow. Match the style of the attached image.
```

## 13. Item icons (chat "Items", each 1×1 → `32x32`)

```
Next: [ITEM], a single small object for an inventory icon, 3/4 top-down view, light from the top left, bold simple
shape readable at 16x16, no hand, no text. Plain #D0D0D0 background, no shadow. Width-to-height ratio 1:1.
Match the style of the attached image.
```
Replace [ITEM] with: a ball · a bento box · a bill envelope with a window · a loaf of bread · a cake box · a cap ·
folded clean laundry · a paper coffee cup · a bag of dirty laundry · an egg pack · a fertilizer bag · a flower bouquet ·
glasses · a letter · a library book · a wrapped meat pack · a pharmacy paper bag · a melon pan · a milk carton ·
yen notes · three loose mandarin oranges · a parcel box with string · a printed sheet · a small shopping memo · a
shuttlecock · a kitchen sponge · a train pass card · a tied trash bag · a USB stick · a folded umbrella · a wallet.
