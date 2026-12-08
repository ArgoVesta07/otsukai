# Unity to-do for Oput (2026-12-08, branch `ccr-73f745e8-79f8ab`)

Everything Claude built today that needs Unity. Go top to bottom; stop and report at the first red error.

## A. Get the code (5 min)
1. GitHub Desktop: Fetch → switch to branch `ccr-73f745e8-79f8ab` → Pull.
2. Open Unity, wait for the compile. **Console: no red errors.** If there are, send them to Claude first.
3. Window > General > Test Runner → **EditMode** → Run All → **40 green**.
   Tests missing or NUnit errors → tell Claude (tests have no asmdef; first time in this project).

## B. Texts (5 min)
4. Otsukai > Localization > Import CSV, one by one from `Design/localization/`:
   `Townspeople_v1_ja.csv`, `Incidents_v1_ja.csv`, `Errands_v3_ja.csv`, `Hud_v1_ja.csv`, `Requests_v2_ja.csv`, `Family_v1_ja.csv`.
   (`Errands_v3` overwrites the Japanese of the PostLetter steps; skip those rows if you revised them before.)

## C. Scene setup in `MainScene` (20–30 min)
5. **Townspeople:** select `Assets/Data/Townspeople.asset`, check **Npc Prefab** = `NPC` (drag `Assets/Prefab/NPC.prefab` if empty)
   → Otsukai > Town > **Place Townspeople** → Console says "5 placed".
5b. **Request spots:** Otsukai > Town > **Import Layout CSV** → new objects T11–T17 under `Town Layout` (trees, bench,
    search spots) and the ekimae bus stop (T9) becomes a spot. Existing objects only move/update.
5c. **QuestManager object → Errand Library:** add the 8 new errands from `Assets/Data/Errands`: `KimuraBallInTree`,
    `KimuraGlasses`, `SuzukiShoppingList`, `SuzukiOranges`, `TanakaTrainPass`, `YamadaLostBook`, `KenShuttlecock`,
    `KenBrothersCap`. **Item Library:** add `Ball`, `Glasses`, `ShoppingList`, `Oranges`, `TrainPass`, `Shuttlecock`,
    `Cap` from `Assets/Data/Item`. (Without this, saves and the bag can't find them.)
5d. **Dad:** in the house, select **GrandMother** → Ctrl+D → rename `Dad`, move him to a free spot (living room).
    **NPC** component: Npc Name `Dad`, Target Id `Dad`, Role **Family**, Classic Idle Lines =
    `It's my day off. Finally some rest.` and `Don't forget your homework.` (copy exactly, they are the text keys);
    clear his Dialogues or give them the same lines. Child **NavTarget** id → `Dad`. Visual sprite → `Temp_NPC_Dad`.
    Dad now gives CityHallVisit (only him) and any other otsukai. Without a Dad NPC, CityHallVisit is simply never offered.
6. **Player:** Add Component → `IncidentEffects`.
7. **ChallengeManager → Incident Pool:** add `Rain`, `ClosedKonbini`, `ClosedBakery`, `ClosedCafe`, `LooseDog`
   (from `Assets/Data/Incidents`). RoadWorks is added by step 9. (The old `RoadClosed` asset is deleted; an empty slot
   in the list is normal until step 9.)
8. **ClassicManager → Weather:** `Rain`.
9. **Road works:** Otsukai > Town > **Place Road Works** → Console "3 spots". It deletes the old `Incident_RoadClosed`
   (+ its Barrier), makes `Incident_RoadWorks` with 3 hidden barriers (riverside path by the SD, Chuo-dori in the shotengai,
   Ekimae-dori by the koban) and puts RoadWorks into the Incident Pool. Spots are moved in `town_map.py`, not by hand.
10. **Loose dog:**
    - New object `LooseDog`: child `Visual` (any sprite for now), on the root **CircleCollider2D** (Is Trigger) + **LooseDog**.
    - 3 empty objects as spawn points (west park, minami-dori, shotengai entrance) → drag into **Spawn Points**.
    - **Untick** (disable) the `LooseDog` object.
    - New object `Incident_LooseDog` + **IncidentTarget**: Incident Id `LooseDog`, Show While Active = the `LooseDog` object.
11. **Umbrella stand:** Otsukai > Town > **Place Umbrella Stand** → it appears in the house next to the exit door
    (selected). Move it if it overlaps something; running the tool again never moves it.
12. Optional: rain overlay (Image on the HUD canvas, grey-blue, low alpha) + IncidentTarget (Id `Rain`, Show While Active = Image).
12b. **Temp sprites** (`Assets/Art/TempSprites`, should import as 16 PPU, Point; if they look blurry/huge: right-click
    the folder → Reimport). Drag each into the **Sprite Renderer → Sprite** of the object's child `Visual`.
    The Visual Y offset = half the sprite height: 1 for people (16×32), 0.5 for dogs / bench, 1.5 for the tree.
    - `Player` → `Temp_Player`. Mom / GrandMother → `Temp_NPC_Mom` / `Temp_NPC_GrandMother`, sister → `Temp_NPC_Sibling`,
      pet → `Temp_NPC_Pet`, `LooseDog` → `Temp_Dog`. Set the Sprite Renderer **Color** to white if it was tinted.
    - Townspeople: in `Townspeople.asset` drag `Temp_NPC_<Id>` into each person's **Sprite** → run **Place Townspeople**
      again (it sets the sprite and turns the tint white).
    - `Town Layout` T11 ParkTree / T16 HillTree → `Temp_Tree`, T12 RiverBench → `Temp_Bench` (on a child Visual, or a
      new child object if the placeholder has none).
    - `Temp_NPC_Dad` is art only: there is no Dad NPC yet.
13. **Save the scene.**

## D. Play test (20–30 min). P = DebugPanel.
14. **Free:** HUD says "Pick a mode at the board", arrow points at the nearest board. Talk to Suzuki, Tanaka, Kimura,
    Yamada, Ken: speech bubbles.
15. **Classic:** "!" on townspeople; each gives only their own requests (table in `docs/content-summary.md`),
    e.g. Tanaka only Coffee / Train pass, Ken only Shuttlecock / Cap.
    Mom or Grandmother can give **PostLetter** (desk at home → postbox). Only **Dad** gives CityHallVisit (he walks along).
15b. **New requests** (Classic, talk to each townsperson; Debug Panel can speed time):
    - Tree / bus stop requests: arrow to the spot, [E] there, bring the item back.
    - Search requests (Glasses, Shopping list, Oranges, Train pass, Cap): **no arrow**, the HUD detail gives the hint;
      the [E] prompt appears only when you walk over the spot. Too hard to find? Tell Claude (spot box is 2×1.5 tiles).
16. **Challenge** (DebugPanel > Challenge incidents > Start):
    - Rain: walking is slower; take an umbrella from the stand at home ([E] Take Umbrella; with one in the bag the
      stand shows nothing) → normal speed again. Ends at the next phase.
    - ClosedKonbini: konbini door says "Closed for now." and won't open. Inside the konbini, it is never picked at random.
    - LooseDog: dog appears at a spawn point, runs at you, pushes you back (not through walls), short freeze, "Woof!".
    - RoadWorks: barrier (red/white boards) appears at **one** of the 3 spots, solid, you have to walk around; goes away
      after 40 s. Start it a few times: the spot changes.
17. **Escorts:** SiblingToSchool, HospitalVisit, WalkThePet: the companion walks your path (around walls) and comes through
    doors with you instead of popping in later.

## E. Before tomorrow's playtest
18. Optional: ClassicManager / ChallengeManager **Game Minutes Per Second** 1 → 2 (short sessions see more phases).
19. Main menu: friends press **JP**.
20. Commit in GitHub Desktop ("setup: townspeople, incidents, dog") → Push → tell Claude. Then Claude opens the PR into `main`.
