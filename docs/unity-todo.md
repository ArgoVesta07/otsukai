# Unity to-do for Oput: town layout v3 + railway (2026-12-08, branch `claude/otsukai-unity-todo-test-yq2a3n`)

The town is now 112×72 (Takahashi layout) with a railway, 3 level crossings and trains every 60 game minutes.
Go top to bottom; stop and report at the first red error. The previous to-do (A–D) is done and merged (PR #4).

## A. Get the code (5 min)
1. GitHub Desktop: Fetch → Pull (branch `claude/otsukai-unity-todo-test-yq2a3n`).
2. Open Unity, wait for the compile. **Console: no red errors.**
3. Test Runner → EditMode → Run All → **44 green** (4 new: TrainScheduleTests).

## B. Texts (2 min)
4. Otsukai > Localization > Import CSV → `Design/localization/TownV3_v1_ja.csv` (Hanami Spot, Castle, Temple).

## C. Rebuild the town in `MainScene` (15 min). Run in this order, check the Console after each.
**One click:** Otsukai > Town > **Rebuild Town** does steps 5–13 (plus **Place Trees**: sakura, picnic sheets,
castle hill forest) and then **Otsukai > Check Town** (problems are
warnings in the Console; click one to select the object). Check Town alone can be run any time.
5. **Otsukai > Town > Import Layout CSV**: buildings, doors, spots move to the new places; also the House and
   Supermarket prefabs, both mode boards, and the player + family standing in front of the house.
6. **Paint Ground And Roads** (window → Paint): new ground, railway, canal.
7. **Fit Map Bounds** (new): camera bounds 112×72, `MapBounds` edge ±56 / ±36.
   Console: "Map bounds: 112x72 around (0, 0)."
8. **Place Building Sprites**.
9. **Place Road Works** and **Place Loose Dog** (new spots).
10. **Build Interiors**: rooms move to y -60 and lower (below the map).
11. **Place Townspeople** (new spots: Suzuki in the shotengai arcade, Tanaka at the station, Kimura in the west park,
    Yamada by the library door, Ken on Kita-dori by the high school).
12. **Place Railway** (new): object `Railway` with the train, `Blocked Ground` (rail, river, canal and the castle hill forest solid) and
    `Crossing_West` / `Crossing_Chuo` / `Crossing_East`. Console: "Railway: 3 crossings, … blocked …".
13. Tools > **Apply Temp Sprites**.
14. By hand (not made by tools):
    - **Neighbor** NPC: Position (-31.5, -29.5) (Route 180, next to home).
    - **Dog**: Position (-37.5, -29.5) (left of the home door).
    - **StairZone_Hill**: Position (40, 27), its Box Collider 2D Size (20, 6), Offset (0, 0) (the castle stairs; the
      forest around them is solid, so only the stairs are slowed).
    - Look in the Hierarchy for anything left on the old map (e.g. a lone sign or NPC in the middle of a road):
      tell Claude what it is rather than deleting it.
15. Save the scene (Ctrl+S).

## D. Play test (15 min). P = DebugPanel.
16. Free mode: walk from home to the station, the shotengai and the castle hill. Camera stops at the map edge,
    you can't walk into the river, the canal or onto the rails (only over the 3 crossings and the bridges).
17. DebugPanel → **Train now**: lights blink ~3 s, yellow barriers appear, a green box (train) slides along the
    rails, barriers go away. Try it standing **on** a crossing: you get moved off the track, not stuck.
18. Same with an escort errand (sister / dog following): they wait behind you, then follow over.
19. Let the clock run to the next full hour (or +1 hour in DebugPanel): a train comes on its own.
20. Enter 2–3 shops (konbini, library, bakery) and leave: rooms work, the camera in the room is right.
21. Otsukai > Localization > Collect Game Texts: send Claude the log.
22. Commit + push in GitHub Desktop (scene + whatever Unity changed), tell Claude.

## Not done yet (next steps)
- **Town layout v5** (new, 2026-12-09): elementary school moved east on Route 180 (70 tiles from home), hanami park
  next to home, baseball diamond in front of the high schools, baseball club + track club (7–8 and 15–18).
  Pull, then:
  1. Import CSV → `Design/localization/AmbientPeople_v1_ja.csv` (club lines added).
  2. Otsukai > Town > **Rebuild Town** (Console: "added 11 new default people"). Read **Check Town**. Ctrl+S, commit + push.
  Also new (same Rebuild): the high school ground is all dirt (`Terrain_Field`, also the SD field) with a ball net
  (`Temp_Net`) along the railway side. Commit the new `.meta` files.
  3. Play: SD and the hanami park swapped places; at 15:00 the baseball team stands on the diamond and two runners
     go up and down Kita-dori. SiblingToSchool deadline is now 80 min (Challenge).
- **Wandering people, part 1** (new, 2026-12-09, `design/npc-wander-v1.md`): 20 new ambient people walk around town
  on the street network (favourite area, shop visits, rest on benches, wait when blocked, walk to a door when their
  hours end). Pull, then:
  1. Import CSV → `Design/localization/AmbientPeople_v1_ja.csv` (new lines added).
  2. Otsukai > Town > **Rebuild Town** (new step: Place Wander Network makes `Wander Network`; Place Ambient People
     adds the 20 new people to your `AmbientPeople.asset`, Console "added 20 new default people"). Ctrl+S.
  3. Test Runner: 4 new WanderGraph tests green.
  4. Play: people walk along streets and through the shotengai, sometimes vanish into a shop and come out again,
     stop in front of you, wait at a closed crossing (P → Train now). Evening: they walk to a door and disappear.
- **Wandering people, part 2** (new, 2026-12-09): the 5 townspeople wander in their favourite area, Mom / Grandmother /
  Dad walk around inside the house; anyone stops while an errand step needs them (or walks along as a companion).
  Pull, then:
  1. Otsukai > Town > **Place Townspeople** and Otsukai > Town > **Place Family** (adds an AmbientPerson to them;
     settings: Wander / Area / Speed in `Townspeople.asset`, Roam in `Family.asset`). Ctrl+S.
  2. Play: Suzuki walks around the shotengai, Tanaka around the station...; take a request from one of them whose
     step is "talk to X": X stops where it is until you arrive. At home Mom and the others move between spots in the
     room and wait there. Take an escort errand (Dad / hospital): he follows you, no wandering.
- **Ambient people** (new, 2026-12-09, `design/ambient-people-v1.md`): 15 walkers / standers + a cat, decor only.
  Pull (the cat sprite `Temp_Cat.png` is in), commit the new `.meta` files, then:
  1. Import CSV → `Design/localization/AmbientPeople_v1_ja.csv`.
  2. Otsukai > Town > **Place Ambient People** (also part of Rebuild Town). The first run makes
     `Assets/Data/AmbientPeople.asset` (edit people, routes, hours, lines there, then run it again). Ctrl+S.
  3. Test Runner: 5 new tests green. Play: people walk on Naka-dori, Minami-dori, the river path, the shotengai...;
     stand in front of one: it stops and waits; talk (E): one line in a bubble; DebugPanel jump to night: most go home.
- Town layout **v4** (new, 2026-12-09: 13 more buildings, ground tiles yard/paved/garden/farm/paddy/bamboo/hedge/grave,
  decor fountain/benches/vending machines/bike racks/taxis/lanterns): Pull, then
  1. Commit the `.meta` files Unity makes for the new PNGs (`Assets/Art/Buildings`, `TempSprites`, `Terrain`).
  2. Otsukai > Town > **Rebuild Town** (one click), then read the **Check Town** result at the end of the Console.
  3. Look at the map: no plain grass left, decor on the plaza / station / parks. Ctrl+S, commit + push.
  Decor has no collider yet (you can walk through the fountain and taxis).
- Castle errand **CastleBento** (new, 2026-12-09): Pull, then
  1. Otsukai > Localization > Import CSV → `Design/localization/CastleBento_v1_ja.csv`.
  2. Otsukai > **Fill Errand And Item Libraries** (Console: "2 added" in total: CastleBento + Bento).
  3. Ctrl+S. Test: DebugPanel / Classic morning, Mom gives "Bring Grandpa his bento", walk up the castle stairs,
     the Castle spot takes the bento.
- Checkout queue, incident **BusyCounters** (new, 2026-12-09): Pull, then
  1. Unity makes `Assets/Data/Incidents/BusyCounters.asset.meta` on import: commit it with the scene.
  2. Otsukai > Localization > Import CSV → `Design/localization/BusyCounters_v1_ja.csv`.
  3. Otsukai > Town > **Fill Incident Pool** (Console: one more incident).
  4. Test: Test Runner, 46 green. Play in Challenge: DebugPanel → incident pool button **BusyCounters** (on),
     take PayBills to the konbini counter, press E: "Waiting in line... 6" counts down,
     the step finishes at 0; walk away halfway and it starts again.
- Sold out, incidents **SoldOutEgg / SoldOutMilk / SoldOutBread** (new, 2026-12-09): Pull, then
  1. Commit the `.meta` files Unity makes for the 3 new incident assets.
  2. Import CSV → `Design/localization/SoldOut_v1_ja.csv`.
  3. Otsukai > Town > **Build Interiors** (the konbini gets ShopItems "Shelf Egg / Milk / Bread" on its shelves),
     then **Fill Incident Pool**. Ctrl+S.
  4. Test Runner: 47 green. Play in Challenge: DebugPanel → SoldOutEgg on, take the eggs otsukai (Mom): the
     supermarket egg shelf says "Egg: sold out", the konbini egg shelf gives eggs, the step finishes.
- Dropped money, incident **DroppedMoney** (new, 2026-12-09), after Oput approves the envelope sprite:
  Pull, commit the new `.meta` files, Import CSV → `Design/localization/DroppedMoney_v1_ja.csv`,
  Otsukai > Town > **Place Dropped Money**, then **Fill Incident Pool**, Ctrl+S. Test Runner: 48 green.
  Play in Challenge: DebugPanel → DroppedMoney on, take WithdrawCash (ATM gives Money), walk ~40 tiles:
  "You dropped the money..." and the Money leaves the bag; walk back along the way, step on the envelope: money back.
- Temple spot errands.
- Challenge deadlines: retuned to the v3 distances (2026-12-09, `Design/town-v2/deadlines.py`); nothing to do in Unity.
- Bell sound, TrainDelay incident (Challenge).
