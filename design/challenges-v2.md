# Challenges v2: design draft (waiting for Oput's answers)

Oput picked these on 2026-12-08: **4a** sold out, **6** a railway across the middle of the map with level crossings,
and **7–11** (checkout queue, chatty neighbour, crows at the trash point, rush-hour bikes, dropped money).
Builds on `design/incidents-v1.md` (`IncidentData`, `IncidentManager`, `IncidentTarget`, `IncidentEffects`,
`closedTargetIds`, the loose dog's push + stun). Everything stays editable in assets and `town_map.py`.

## 6. Railway and level crossings (踏切): always on, not an incident

**Map change.** The railway moves from the top edge (y 29–32) to the middle of the town, between Naka-dori's
buildings and the shotengai. The north half moves up 3 tiles into the space the old railway leaves.

```
 y 32  schools (hill) · library · city hall · koban          north half (+3 tiles)
       Ekimae-dori
       shotengai shops ·· shotengai lane
       STATION + ekimae plaza (on the railway, by Chuo-dori)
 y ~8  ══════╪═════════════╪═════════════╪══════  railway (3 tiles)
          west street    Chuo-dori    east street   = 3 crossings
       konbini · post office · Daiso · hospital         south half (home side)
       Naka-dori · Minami-dori · supa · laundry · home · river
```

- Home side keeps the frequent errands (trash, SD, laundry, konbini, supa, post office). Shotengai, station, library,
  city hall, schools, drugstore and koban are across the tracks, so most townsperson requests cross at least once.
- The station moves onto the railway next to the Chuo-dori crossing, with the ekimae plaza and bus stop beside it.
  The old station spot at the top becomes open ground (a shrine or park later, visual session).
- `town_map.py` checks: rail tiles are not walkable except the crossings; every door is still reachable; road works,
  dog spawns and request spots move with the north half. Walking distances and Challenge deadlines are re-printed.
- The hospital shrinks from 12×8 to 12×6 so it fits under the railway.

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

## 4a. Sold out (売り切れ)

- New `IncidentData.soldOut`: list of (shop id, item id), e.g. Supermarket / Egg.
- The `ShopItem` shelf for that item in that shop shows "Sold out" and gives nothing.
- The HUD detail of a shopping errand that needs it says "Eggs are sold out at the Supermarket. Try somewhere else."
- **Konbini gets shelves** (Egg, Milk, Bread) so there is always another shop. Konbini prices / smaller stock: not in v2.
- Not picked while the player is already carrying the item; not picked if no other shop stocks it.
- Challenge (random) and Classic (low chance, like rain).

## 7. Checkout queue (レジ待ち)

- New `IncidentData.queueTargetIds` + `queueSeconds` (proposal 6 s).
- At a busy counter the errand step does not finish on E: the player has to stand at the counter while a small
  bar fills ("Waiting in line…"). Walking away resets it.
- Proposal: Supermarket, Konbini, Post Office, Pharmacy. Challenge only.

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

## 11. Dropped money (財布を落とした / お金を落とした)

- Only while the player carries **Money** (from the ATM step of an errand such as BuyFertilizer).
- The Money item disappears and lands **somewhere on the path the player just walked** (20–40 tiles back,
  on walkable ground), as a search spot: no arrow, the HUD says "You dropped the money somewhere on the way…".
- Picking it up gives the Money back. Not picked inside rooms, not more than once per errand.
- Challenge + Classic (low chance).

## Questions for Oput

- **Q1. Railway position:** between Naka-dori and the shotengai as drawn above (home side keeps konbini, post office,
  supa). OK, or somewhere else?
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
