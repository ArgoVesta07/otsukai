# Challenges v2: design (approved by Oput 2026-12-08)

Oput picked these on 2026-12-08: **4a** sold out, **6** a railway across the middle of the map with level crossings,
and **7–11** (checkout queue, chatty neighbour, crows at the trash point, rush-hour bikes, dropped money).
Builds on `design/incidents-v1.md` (`IncidentData`, `IncidentManager`, `IncidentTarget`, `IncidentEffects`,
`closedTargetIds`, the loose dog's push + stun). Everything stays editable in assets and `town_map.py`.

## 6. Railway and level crossings (踏切): always on, not an incident

**Map change (layout v3, approved 2026-12-08).** The town is now 112×72 and modelled on Takahashi, Okayama
(Oput will base the final buildings on real Takahashi ones). Source: `Design/town-v2/town_map.py`.

```
 y 36  castle hill (Gagyu-san, castle = errand goal) · samurai street · Raikyu-ji temple
       Koya canal (sakura on the path)
       city hall · library · flower/cake/bakery/cafe/restaurant · koban · drugstore · schools
       Kita-dori · Sakaemachi shotengai (arcade)
 y -3  ═══╪══════════════════╪═══════════════════╪═══════  JR line (3 tiles, y -3..0)
       West               Chuo-dori              East        = 3 level crossings
       STATION + LIBRARY (one complex, like Bitchu-Takahashi) · konbini · post office + ATM · Daiso · hospital · pharmacy
       Naka-dori · Minami-dori · supa · laundry · Juntendo · SD
       Route 180 · player house · trash point · dagashiya · riverside park (hanami spot, sakura)
 y -36 Takahashi River (bridge on Chuo-dori)
```

- Home side keeps the frequent errands (trash, SD, laundry, konbini, supa, post office, station). Shotengai, city
  hall, flower/cake shops, schools, temple and castle are across the tracks, so most townsperson requests cross once.
- Rail tiles are not walkable except at the crossings (`town_map.py` checks every door is still reachable).
- Crossings are written to `Design/town-v2/Town_Map_v2_crossings.csv` (Id, X, Y, W, H in tiles): West, Chuo, East.
- Walking distances are printed by `town_map.py` (castle 141 tiles from home); Challenge deadlines come from
  `deadlines.py` (0.8 × route tiles + 10 per step + 10, +40 for search requests).

**Crossing behaviour** (`LevelCrossing` on each crossing, one shared `TrainSchedule` in the scene):
- Every `trainEveryMinutes` in-game minutes a train comes. All crossings close together:
  bell + flashing lights for `warningSeconds`, barriers down (solid collider) for `closedSeconds`, a train sprite
  slides along the rail, then barriers up.
- Runs in every mode (Free, Classic, Challenge). Story mode later.
- A player standing on the tracks when the barriers come down is pushed to the nearer side (no getting stuck).
- Followers (sister, dog) wait with the player; they never cross while closed.

| Knob | Proposal |
|---|---|
| `trainEveryMinutes` | 60 (= about 1 real minute at 1 game minute per second) |
| `warningSeconds` | 3 |
| `closedSeconds` | 8 |
| Challenge only: incident **TrainDelay** | crossings stay closed 20 s once (rare) |

## 4a. Sold out (売り切れ) — built 2026-12-09 (incidents SoldOutEgg / Milk / Bread)

- New `IncidentData.soldOut`: list of (shop id, item id), e.g. Supermarket / Egg.
- The `ShopItem` shelf for that item in that shop shows "Sold out" and gives nothing.
- The HUD detail of a shopping errand that needs it says "Eggs are sold out at the Supermarket. Try somewhere else."
- **Konbini gets shelves** (Egg, Milk, Bread) so there is always another shop. Konbini prices / smaller stock: not in v2.
- Not picked while the player is already carrying the item; not picked if no other shop stocks it.
- Challenge (random) and Classic (low chance, like rain).
- Built: Challenge only for now (Classic only rolls the weather; adding more Classic incidents is its own step).
  The shelf shows "Egg: sold out" instead of a HUD line; the start message names the konbini. OtsukaiBuyEggs became a
  shopping-list step so konbini eggs count. Not-carrying / other-shop checks skipped: the konbini always stocks all three.

## 7. Checkout queue (レジ待ち) — built 2026-12-09 (incident BusyCounters)

- New `IncidentData.queueTargetIds` + `queueSeconds` (proposal 6 s).
- At a busy counter the errand step does not finish on E: the player has to stand at the counter while a small
  bar fills ("Waiting in line…"). Walking away resets it.
- Built: Konbini, Post Office, Pharmacy, Challenge only, from day 2. The wait shows as a countdown in the [E] prompt
  ("Waiting in line... 5") instead of a bar. Supermarket left out: shopping has no counter step (the list completes
  when everything is in the bag).

## 8. Chatty neighbour (立ち話)

- A townsperson (or Neighbor) walks up to the player in the street and starts a 3–4 line talk.
- The player can listen (time passes, in Challenge the clock keeps running) or press **Q** "Sorry, I'm in a hurry".
- Skipping makes that person unhappy: they give **no requests for the rest of the day**. **Question for Oput.**
- Happens only outdoors, never while a follower is walking with the player. Challenge + Classic.

## 9. Crows at the trash point (カラス)

- On the TrashArea / TrashAreaEast: crows (2–3 sprites) and 4 pieces of litter around the point.
- The take-out-the-trash step there is blocked until the player picks up all litter ([E] on each piece).
- Crows fly off when the player comes close (visual only).
- Challenge only, morning phase only (trash day).

## 10. Rush-hour bikes (自転車)

- Morning only. 2–3 bicycles ride back and forth along fixed lanes (`BIKE_LANES` in `town_map.py`, on roads).
- Touching one pushes the player back + short stun (reuse the loose dog's code), "Watch out!".
- They stop at a closed level crossing like everyone else.
- Challenge only.

## 11. Dropped money (財布を落とした / お金を落とした) — built 2026-12-09 (incident DroppedMoney)

- Only while the player carries **Money** (from the ATM step of an errand such as BuyFertilizer).
- The Money item disappears and lands **somewhere on the path the player just walked** (20–40 tiles back,
  on walkable ground), as a search spot: no arrow, the HUD says "You dropped the money somewhere on the way…".
- Picking it up gives the Money back. Not picked inside rooms, not more than once per errand.
- Challenge + Classic (low chance).
- Built: Challenge only for now (same reason as sold out). Picked up by walking over it (no E).

## Questions for Oput (all answered "OK" on 2026-12-08)

- **Q1. Railway position:** answered: layout v3 (Takahashi), above.
- **Q2. Trains:** one every 60 in-game minutes, closed 8 s (+3 s warning). More often / longer?
- **Q3. Chatty neighbour skip:** no requests from that person for the rest of the day. OK, or something else
  (lose score in Challenge, or no penalty)?
- **Q4. Sold out items:** Egg, Milk, Bread (Supermarket ↔ Konbini). Others?
- **Q5. Classic mode:** sold out, chatty neighbour and dropped money also in Classic (low chance), the rest
  Challenge only. OK?

## Build order after approval

1. **Railway + crossings** first: it changes the map, so every later spot (bikes, crows, search spots) uses the new
   coordinates. Oput re-runs the town tools once (Import Layout CSV, Paint Ground And Roads, Place Building Sprites,
   Place Road Works, Place Loose Dog, Build Interiors, Place Townspeople).
2. Checkout queue (small), sold out, dropped money.
3. Crows, bikes, chatty neighbour.
Each step: en/ja texts in a `Design/localization/*.csv`, a unity-todo section, EditMode tests for the pure logic.
