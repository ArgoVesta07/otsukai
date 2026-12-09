# Gemini prompt templates (reference art → Otsukai sprites)

Gemini makes the **reference picture**; `Design/art/pixelize.js` turns it into the real sprite (exact size, the
34-colour Otsukai palette, clean outline); Oput finishes by hand. Gemini output is never used as-is.

## Workflow

Faster: `gemini-prompts-groups.md` (2–6 objects per picture, cut by `node Design/art/split.js`). One object per
picture: `gemini-prompts-ready.md`. Full list and rules: `gemini-object-list.md`.

1. New chat: send the **chat setup** below once. Then per object: the template's Subject line (outside a set-up
   chat: base style + template).
2. One object per picture. Generate 2–4 variants, pick one.
3. Save it in `Design/art/in/` (any format: Claude converts JPEG/WEBP), tell Claude the target size.
4. Claude runs `node Design/art/pixelize.js Design/art/in/<file>.png <W>x<H>` → `Design/art/out/<name>_preview.png`.
5. Oput approves → Claude exports into `Assets/Art/...` (import rule first) → Oput adds detail and shading.

Keep using **the same Gemini chat** for one group of assets (all shotengai shops, all townspeople) and attach an
approved earlier picture with "match the style of this image". That keeps the look consistent.

## Chat setup (first message of a new Gemini chat)

Paste this once at the start of a chat, with `Design/art/palette.png` attached. After that, each request only needs
the **Subject** part of a template below ("Next: a bakery, 4:5"). If the style drifts, paste the setup again.

```
For this whole chat you are making reference art for my original 2D game "Otsukai" (errands in a small Japanese
town). Follow these rules for EVERY image unless I say otherwise:

1. View: 3/4 top-down. We see the front face and a little of the top. No perspective, no vanishing point,
   vertical lines stay vertical. Light from the top left.
2. Style: clean pixel-art look, flat cel shading with 3-4 tones per colour, big simple shapes, no gradients,
   no texture noise, no blur, no glow. Use only colours close to the attached palette.
3. One object per image, centred, fully visible, nothing cut off. Plain flat light-grey background (#D0D0D0).
   No ground, no cast shadow, no scenery, no other objects.
4. No text, letters, numbers, logos or watermarks anywhere. Signs and shop curtains stay blank.
5. Scale: the world is a square tile grid. A person is 1 tile wide and 2 tiles tall (chibi proportions, head
   about one third of the height). A door is 1 tile wide and 1.5 tiles tall, so doors look tall compared to
   real buildings. A house is 5x5 tiles. Keep roofs low and simple.
6. I will give the size in tiles; draw the object to fill exactly that width-to-height ratio.
7. Keep the same style, outline thickness and colours as the images you made earlier in this chat.

Reply "OK" and wait for my first object.
```

## Base style (for a single request outside a set-up chat)

```
Pixel-art style reference for a cozy, original 2D top-down game set in a small Japanese town. 3/4 top-down view: we see the front face and a little of the top, no perspective distortion, no
vanishing point, straight vertical lines. Light comes from the top left. Flat cel shading with 3–4 tones per colour,
soft warm palette (muted blues, terracotta red, warm wood, soft green, cream). Clean shapes, no gradients, no
texture noise, no blur, no glow. ONE object only, centred, the whole object visible, nothing cut off.
Plain flat light-grey background (#D0D0D0), no ground, no cast shadow, no scenery, no text, no letters, no logos,
no watermark.
```

Signs and noren stay **blank** (Gemini garbles kanji); Oput writes the text by hand on the final sprite.

## Templates

Ask for the **aspect ratio** of the target size, so the sprite fills its tiles (32 px = 1 tile).

### Building (house, shop, civic)
```
[base style]
Subject: a [two-storey Japanese family house with a blue tiled roof / small konbini / post office / ...],
seen from the front in 3/4 top-down view. The entrance door is at the bottom centre of the front wall and is TALL: about one third of
the building's total height (a person in chibi proportions walks through it). Keep the roof low and simple.
Width-to-height ratio [1:1 for a 5x5-tile house / 7:5 medium building / 4:3 shop / 4:5 shotengai shop].
Simple readable shape, at most [2] windows per floor, [details: bicycle parking, potted plant, awning].
```

### Shotengai shop (4×5 tiles, 128×160)
```
[base style]
Subject: a narrow two-storey shop in a Japanese shopping arcade (shotengai): [bakery / butcher / greengrocer /
flower shop / café / cake shop]. Ground floor open shop front with a blank noren curtain or awning in
[colour], goods on display [bread on trays / vegetables in crates / flower buckets]. Upper floor with one window.
Width-to-height ratio 4:5. The shop front is at the bottom; same roofline height as its neighbours.
```

### Character (1×2 tiles, 32×64)
```
[base style]
Subject: a [high-school boy / housewife in her 40s / retired grandfather / ...], full body, standing,
facing the viewer (front view), arms down, feet together. Chibi proportions: big head (about one third of the
height), short body. Clothes: [navy gakuran school uniform / pink apron over a white blouse / green cardigan,
walking cane]. Hair: [short black / grey bun / ...]. Simple face: two dot eyes, no mouth detail.
Width-to-height ratio 1:2.
```
Walk animations and side/back views are drawn afterwards from the approved front sprite (not by Gemini).

### Prop or furniture
```
[base style]
Subject: a [Japanese red post box / vending machine / bench / umbrella stand / bed / desk / shop shelf with
eggs and milk], 3/4 top-down view. Width-to-height ratio [1:1.5 post box / 2:1 bench / 1:2 bed / 2:2 shelf].
```

### Tree or plant
```
[base style]
Subject: a [round deciduous tree / cherry tree in bloom / pine / hedge], whole tree with trunk, 3/4 top-down view,
crown made of a few big leaf clusters (not individual leaves). Width-to-height ratio 2:3.
```

## Target sizes (from docs/otsukai-guide.md §3)

| Thing | Tiles | `pixelize` size |
|---|---|---|
| Character | 1×2 | 32x64 |
| House | 5×5 | 160x160 |
| Medium building | 7×5 | 224x160 |
| Shop / supa | 8×6 | 256x192 |
| Shotengai shop | 4×5 | 128x160 |
| Door, mailbox | 1×1.5 | 32x48 |
| Bed / desk / shelf / tree / board | 1×2 / 2×1 / 2×2 / 2×3 / 2×2 | 32x64 / 64x32 / 64x64 / 64x96 / 64x64 |

Other buildings: tiles × 32 from `Design/town-v2/Town_Map_v2.csv` (Size column).

Full per-object list with ready Subject lines: `Design/art/gemini-object-list.md`.

## What not to ask Gemini for

- **Tilesets** (road, grass, floors): they must tile seamlessly; Claude draws them in code from the palette.
- **Animation frames**: frames from separate pictures never line up; they are made from the approved sprite.
- **Whole scenes / the town map**: buildings are separate sprites placed by the layout tools.
