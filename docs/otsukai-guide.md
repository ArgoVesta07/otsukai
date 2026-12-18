# Otsukai (おつかい) — project guide

2D top-down (3/4 view) pixel-art errand game set in a small Japanese town.
Solo dev: **Oput** (animation student in Japan, aiming for background art; Unity beginner).
Repo: https://github.com/ArgoVesta07/otsukai — Oput commits with GitHub Desktop.

---

## 1. How to work with Oput

- Explain in **Indonesian**, casual (lu/gw). Go **step by step** and wait for "lanjut" before the next step.
- Be concise. Unity instructions must be concrete (which object, which component, which field).
- **Code, comments and Debug.Log in English.** Also every name Claude makes: GameObjects, assets, CSV columns and values, generator labels. Only the chat with Oput is Indonesian.
- **Everything editable in the Inspector / prefabs / ScriptableObjects.** No hardcoded text, numbers or visuals in scripts.
- **All player-facing text in English + Japanese** (see Localization). Japanese = standard style, kanji, short (panels are small). Not childish hiragana-only.
- When replacing a script, give the whole file and say what changed. Keep old serialized fields alive with `[FormerlySerializedAs]` when renaming.
- Before touching a script, read the current version in the repo (it may differ from earlier drafts).

## 2. Tech setup

- Unity **6.6 (6000.6.4f1)**, **URP 2D** (Renderer2D).
- Packages in use: Localization, TextMeshPro, Addressables (via Localization), Input System + legacy keys.
- Font: **DotGothic16-Regular SDF** (dynamic, multi-atlas) is the TMP default; LiberationSans SDF as fallback. "Inconsistent result" import warning is harmless.
- Scenes: `MainMenu`, `MainScene` (town **and every interior**: rooms sit outside the map; the old `House` / `Supermarket` scenes were removed).
- Data: `Assets/Data/` → `Errands/`, `Incidents/`, `Item/`, `Story/`, `TimeOfDay.asset`.

## 3. Pixel / visual standard (decided)

- **32 px per tile** (decided 2026-12-08, was 16: keeps the detail of Gemini references, see `Design/art/`).
  Sprite import: PPU 32, Filter **Point**, Compression **None**. 1 tile is still 1 Unity unit, so code, colliders,
  the town layout and tilemaps keep their sizes; only sprites and the camera reference change.
  **Migrated 2026-12-09** (branch `claude/gemini-pixelize-preview-ebx7pd`, waiting for Oput's Unity check):
  `BuildingSpriteImporter` PPU 32, blockout and temp sprites saved at 32 px (still drawn on the 16 px grid, 2×2 per
  pixel), Pixel Perfect Camera Assets PPU 32 + Reference 768×432. Terrain tiles (`Assets/Art/Terrain`) too; the old tiles in `Assets/Art/Placeholders` stay 16 px.
- **Pixel Perfect Camera** (URP): Assets PPU 32, Reference 768×432 (same view as 384×216 at 16), Upscale Render Texture on.
- Palette: 74 colours (since 2026-12-16, was 43; 4 neutral road greys and 3 neutral stone greys added for the ground, stairs and curbs), `Design/art/palette.js` (`otsukai.gpl` / `.hex` for Aseprite, GIMP, Krita). Final art uses only these; `pixelize.js` allows up to 32 per sprite by default.
- Renderer2D: Transparency Sort Mode = **Custom Axis (0, 1, 0)** (Y-sort).
- Object structure: **root** (scale 1, Sorting Group, colliders, scripts) + child **Visual** (SpriteRenderer, Y offset = half height). Swapping final art = only replace the sprite in Visual.
- Buildings: root at **bottom-centre**; wall collider covers only the lower (wall) part, not the roof.
- Tilemap Grid: `Ground` (order -100), `Road` (order -90). Palette "Town" (placeholder tiles).
- Camera view: **3/4 top-down** (like Pokémon / Stardew / Mother). HD-2D was considered and rejected (would need a full 3D rebuild).

| Thing | Tiles | Pixels |
|---|---|---|
| Tile | 1×1 | 32×32 |
| Character | 1×2 | 32×64 |
| House | 5×5 | 160×160 |
| Medium building | 7×5 | 224×160 |
| Shop / supa | 8×6 | 256×192 |
| Shotengai shop | 4×5 | 128×160 |
| Door, mailbox | 1×1.5 | 32×48 |
| Bed 1×2 · Desk 2×1 · Shelf 2×2 · Tree 2×3 · Board 2×2 · Marker 1×1 | | |
| Road width | 2–3 | |

Prefabs: Player, NPC, House, Supermarket, OfferMarker (square "!"), OtsukaiMarker (pink star).

## 4. Game systems (Phase 1 — DONE)

### Modes
| Mode | Summary |
|---|---|
| **Free** | Walk around with the clock running, nothing saved. Default when entering the town. Must still sleep at night. |
| **Classic** (relaxed) | Day/phase cycle, autosave `classic.json` (day, phase, completed) at each phase change. 2–3 otsukai per day at random phases from Family NPCs. Townsperson requests are optional (Accept / Later panel). Unfinished errands **expire** at phase change (notice only). |
| **Challenge** | Score + strikes. Each day phase: 1 otsukai + request quota (2 → +1 every 2 days, cap 4) + 1 extra offer. Night: otsukai chance 0.3 + 0.1/day (max 0.7). Requests auto-accepted on talk. Strike = otsukai missed/failed, or each request missing from quota. Deadlines count from pickup and shrink per day. Best score/day in PlayerPrefs `Otsukai_ClassicBestScore` / `Otsukai_ClassicBestDay`. Game over → `WorldClock.Stop()`. |
| **Story** | TimeManager rounds + DayData/StoryData. Currently **"coming soon"** (`ModeSelectUI.storyAvailable = false`). |

Mode switching: `ModeSelectPoint` (board in town) → `ModeSelectUI`. Inside a mode it only offers "Go back to free mode?".

### Time — `WorldClock` + `TimeOfDayData`
- Phases: Morning 6:00, Afternoon 11:00, Evening 15:00, Night 18:00 (`isNight`).
- Events: `PhaseChanged`, `NightStarted`, `DayEnded`, `DayStarted`.
- Night → must sleep in **Bed** (NavTarget "Bed"); HUD shows "Go to bed" + arrow. Sleep blocked while errands are active (`HasUnfinishedWork`).
- Debug: `DebugSpeed`, `DebugAddMinutes`, `DebugJumpToNight` (DebugPanel).

### Errands
- **Otsukai (おつかい / "Errand")** = main missions from **Family** NPCs (Mom, Grandmother…), around home. Marked with pink star, HUD prefix "★".
- **Request (頼まれごと)** = side missions from **Townsperson** NPCs, marked with "!".
- `ErrandData` (SO): `kind`, steps (`targetId`, `navTargetId`, `requiredItem(s)`, `shoppingList`), `allowAtNight`, `offerInClassic`, `classicWeight`, `allowInChallenge`, `challengeDeadlineMinutes`, `challengeScore`, offer lines. Target `"Giver"` = the NPC who gave it; `{giver}` in text = giver's name.
- Shopping steps: `shoppingList` with empty `targetId` auto-completes when all items are in the bag **and paid**. Items come from `ShopItem` shelves and stay unpaid until the player pays at the shop's counter (its errand spot inside the room: "[E] Pay", queues with BusyCounters); the room exit door won't open with unpaid items. `ShoppingMemo` (Tab) shows the list as a paper memo, with the shop to buy each item and the unpaid state.
- Step story fields: `doneSpeaker` + `doneLines` (dialog when the step is done), `companionStays` (the companion waits where it is), `waitSeconds` (step ends by itself: a phone call), `arriveDistance` (step ends on arrival, no E; e.g. walk home to NavTarget `Home`). Escorts: HospitalVisit / CityHallVisit (go, wait for the call, pick up, walk home), SiblingToDagashiya, WalkThePet end at home.
- `QuestManager` tracks active errands; `NpcRegistry` (id, name, role, awayNavId); `NPC.TryErrandTalk` order: waiting step → classic otsukai → challenge → classic request panel → idle line.
- `IncidentManager` / `IncidentData` (e.g. RoadWorks) = random obstacles (Challenge).
- HUD (`GameHud`): task card + nav arrow priority: tracked errand → otsukai giver → challenge offer → bed.

### Doors and rooms (Phase 2)
- No scene loading in town: `Door` with **Stay In Scene** fades and moves the player to the NavTarget **Spawn At Target** (+ Spawn Offset). Town door → `<id>/In`, room exit → `<id>/Out`. **Place Name** shows above "[E] Enter".
- `RoomArea` on each room = camera bounds while inside. `NavTarget.Find` prefers targets in the player's room, then town; inside a room the HUD arrow points at the exit when the goal is outside, and at the step's own target when it is inside.
- Errand spots of shops are at the counter inside (`InteriorPlan.asset`); ATM, postboxes, parks, bridge and trash points stay outside.
- Counter staff: `InteriorPlan` room `staff` (name, greeting, idle lines; `defaultStaff` for the supermarket). Build Interiors puts a Cashier sprite behind the counter and copies the staff onto the counter `ErrandSpot`: greeting before an errand step or paying, idle line on E otherwise.

### Editor tools (menu Otsukai)
| Menu | What it does |
|---|---|
| Town > Rebuild Town | runs the town tools below in order (Import Layout → Paint → Fit Map Bounds → Building Sprites → Road Works → Loose Dog → Dropped Money → Pipe Carrier → Orange Spill → Street Obstacles → Build Interiors → Townspeople → Railway → Trees → Wander Network → Ambient People → Apply Temp Sprites → Apply Item Icons), one Undo step, then Check Town |
| Town > Place Wander Network | `Wander Network`: street graph for wandering NPCs from `Town_Map_v2_wander.csv` (behaviour chances on the component) |
| Town > Place Ambient People | `Ambient People`: decor walkers / standers + cat from `Assets/Data/AmbientPeople.asset` (made once with defaults), hidden outside their hours |
| Town > Place Trees | `Town Trees`: sakura, picnic sheets and the castle hill forest from `Town_Map_v2_trees.csv` (Temp sprites, no colliders) |
| Town > Check Town | reports problems in the open scene, no Play needed: walkable rail/water/forest, doors/spots/people the player can't reach, errand ids missing from the scene, crossings without barriers, rooms inside the map, camera/MapBounds size |
| Town > Fit Map Bounds | CameraFollow bounds + `MapBounds` edge from the map size in `Town_Map_v2_ground.csv` |
| Town > Place Railway | `Railway`: TrainSchedule + blockout train, `Blocked Ground` (rail, water, castle forest solid), `Crossing_<Id>` (LevelCrossing, barriers, lights) from `Town_Map_v2_crossings.csv` |
| Town > Import Layout CSV | `Design/town-v2/Town_Map_v2.csv` → `Town Layout` placeholders, NavTargets, ErrandSpots + labels (renames by layout number) |
| Town > Paint Ground And Roads | Ground/Road tilemaps from `Town_Map_v2_ground.csv` (placeholders) and `Town_Map_v2_tiles.csv` (the art tiles; written by `render_town.py`, where the ground rules live) |
| Town > Place Building Sprites | blockout sprites + wall colliders on `Town Layout`, House/Supermarket prefab sprites, signpost mode boards |
| Town > Build Interiors | rooms from `Assets/Data/InteriorPlan.asset` (rebuilds `Interiors` + `InteriorTiles`, turns town doors into room doors) |
| Town > Place Townspeople | townspeople NPCs from `Assets/Data/Townspeople.asset` |
| Town > Place Family | family small talk + sprites from `Assets/Data/Family.asset`, makes missing members (Dad); family, Pet and Sibling roam the home and go in and out of it (`AmbientPerson.homeId`), Neighbor walks the streets near home |
| Town > Place Loose Dog | `Incident_LooseDog`: dog + spawn points from `Town_Map_v2_dogspawns.csv` |
| Town > Place Dropped Money | `Incident_DroppedMoney` (DroppedMoney + hidden envelope sprite) for the DroppedMoney incident |
| Town > Place Pipe Carrier | `Incident_PipeCarrier`: two road workers carry a solid pipe across the street ahead of the player while the PipeCarrier incident runs |
| Town > Place Orange Spill | `Incident_OrangeSpill`: a shopper ahead of the player drops oranges that roll away (E picks up, E hands back; Challenge bonus) |
| Town > Place Street Obstacles | `Incident_<Id>` for Bicycle, Truck, SchoolGroup, Mikoshi, Uchimizu, LostTourist, BaseballTeam, TourGroup (`StreetObstacle`, moving along the street network) and Crow (`CrowThief`): obstacles on the street ahead of the player |
| Town > Place Supa Sale | `Incident_SupaSale`: SupaSale incident, shoppers crowd the supermarket door and aisles, shelves have a small stock the crowd buys up (sold out = too slow); Challenge +15 per item taken during the sale |
| Town > Place Night Decor | shutters on shops while closed (own art: `Assets/Art/Buildings/Shutter_<Place Id>.png`, same size as the building art, transparent except the shutter; else a generic temp shutter), shop lights and street lamps at night |
| Town > Place Rain Overlay | grey-blue screen tint in `HudCanvas` shown while it rains |
| Content > Fill Errand And Item Libraries | every ErrandData / ItemData asset into QuestManager / InventoryManager libraries (run after adding errands or items) |
| Town > Fill Incident Pool | every IncidentData into the ChallengeManager pool, Classic weather = Rain, Classic light obstacles = every incident with Light In Classic |
| Town > Rebuild Steps > Apply Item Icons | `Assets/Art/Items/Item_<Item Id>.png` onto every ItemData icon; found items (request reward at a town spot, e.g. ball in the tree) as a `GroundItem` child shown only while needed |
| Town > Rebuild Steps > Apply Temp Sprites | `Assets/Art/TempSprites` onto player / NPCs / dog by id (`Temp_NPC_<Target Id>`) |
| Town > Place Umbrella Stand | umbrella stand (ShopItem Umbrella, max 1 in the bag) next to the house exit, made once |
| Town > Place Road Works | `Incident_RoadWorks` barriers + two road workers per spot from `Town_Map_v2_roadworks.csv` (20 spots; the one 8–20 tiles ahead on the walking route to the tracked errand is used), fixes the Challenge incident pool |
| Town > Restyle Home And Supermarket | blockout look for `Rooms From Scenes` |
| Tools > Convert To Root + Visual / Fit Floor To Walls | prop structure / interior floor helpers |

Sprites: `node Design/sprites/buildings.js` (preview) / `export` → `Assets/Art/Buildings`, `Assets/Art/Interior` (+ json with sizes and wall heights). Pixel art follows the **codixel** skill (`.claude/skills/codixel`): preview first, game files after approval.

### Other scripts
Inventory (`InventoryManager/UI/Row`, `ItemData`), `Door` + `SceneTransition` (spawn by NavTarget id), `SaveSystem/SaveData/SavePoint`, `DialogBox`, `SpeechBubble`, `Toast`, `PeriodBanner`, `PauseMenu`, `MainMenu`, `InteractionPrompt`, `ErrandSpot` (proximity label, no E needed for simple info), `CameraFollow` (file `CameraFoll.cs`, map bounds), `StaticReset`, `GameFlags`.

## 5. Localization workflow

- Table **"UI"**: main menu (LocalizeStringEvent / LocalizedString).
- Table **"Game"**: in-game text. **The English text is the key.**
  - In scripts: mark string fields with `[GameText]`; read with `Loc.T(text)` / `Loc.F(format, args)` (safe on bad formats).
  - Static TMP text in scenes/prefabs: add `LocalizeText` component.
- Editor menu **Otsukai > Localization**: **Collect Game Texts** (scans SOs, prefabs, scenes → fills table, reports missing ja / unused keys), **Export CSV**, **Import CSV** (columns Key,en,ja; UTF-8 BOM).
- To change displayed wording without breaking keys: edit the en/ja columns, not the key.
- After adding any new text: Collect → fill ja (CSV) → Import.

## 6. Roadmap

| Phase | Content | Status |
|---|---|---|
| 1 | Core systems (above) | **Done** |
| 1.5 | Tidy map, sizes, prefabs | **Done** (2026-11-25) |
| 2 | Content: more errands, requests, incidents, NPCs | **In progress** (21 otsukai + 15 requests done) |
| 3 | Story mode flow | Later |
| 4 | Final visuals (art, layered art, time-of-day lighting) | Later |
| 5 | Polish: UI animation, sound | Later |

### Phase 1.5 checklist
- [x] Resize town to **96×64 tiles** (centre 0,0): Otsukai > Town > Rebuild Steps > Paint Ground And Roads, CameraFollow `boundsSize` 96×64, `MapBounds` Edge Collider 2D around ±48 / ±32.
- [x] Place buildings / NPCs per the town plan (section 7). Neighbour houses 2b–2k are still placeholders (need a door-less decor house prefab).
- [x] Props as root + Visual (Otsukai > Tools > Convert To Root + Visual): ModeBoard ×2, Bed, LetterDesk, Egg/Milk/BreadShelf. Mailboxes are Town Layout spots (no art yet).
- [x] Interior tilemap floors (`FloorTiles`, Otsukai > Tools > Fit Floor To Walls) + camera bounds: House 22×22, Supermarket 22×12.
- [x] Spawn NavTargets on every door (Import Layout CSV).
- [x] **StairZone** script (slows the player; `StairZone_Hill` on the school hill path). Visual offset on stairs not done.
- [x] Update How to Play text (Memo = Tab, switch = Q, modes).
- [x] Playtest + commit (errand test list passed, 2026-11-25).

## 7. Town plan (96×64 tiles) — layout v2

Source of truth: `Design/town-v2/` → `Town_Map_v2.png` (map), `Town_Map_v2.csv` (positions, doors, Target Ids,
walking distance from home), `town_map.py` (edit positions here, then run `python3 Design/town-v2/town_map.py Design/town-v2`:
checks overlaps / doors-on-road and rewrites PNG + CSV).
Into the scene: **Otsukai > Town > Rebuild Steps > Import Layout CSV** (TownBuilding placeholders, NavTarget at doors, ErrandSpot where
errands happen; re-running moves existing objects). CSV positions are Unity coords (centre 0,0), root = bottom-centre.

Layout concept (north → south):
- **North**: railway, **station** + ekimae plaza (bus stop), **koban**; civic block **shiyakusho + library**; **SMA + SMP** on the hill (NE, path/stairs).
- **Shotengai** (pedestrian lane): bunga, kue, roti, kopi, restoran | daging, yaoya, drugstore.
- **Naka-dori**: **konbini** (close to home on purpose: frequent errands), **yuubin + ATM**, **Daiso**; **hospital + apotek** next door (east).
- **Minami-dori**: houses, **laundry**, **supa** (+ parking), **Juntendo** (+ parking, east).
- **Riverside (south)**: **player house**, **gomi station** right next to it, **SD** + **dagashiya** across, river path + parks (pet walk), bridge.
- Rule: the more often an errand happens, the closer to home (trash 5, SD 16, laundry 22, konbini 31 … hospital 92 tiles).
- Mailboxes: ekimae, yuubin, shotengai (errand spots); the one next to home is decoration only (2026-12-10). Extra spots: ATM, ParkWest, Bridge, ParkRiverside.

| No | Building | Tiles | Enter | Root (Unity x, y) | Target Id | Walk from home |
|---|---|---|---|---|---|---|
| 1 | Supa | 8×6 | yes | 8, -11 | Supermarket | 52 |
| 2 | Player house | 5×5 | yes | -28.5, -27 | Home | 0 |
| 2b–2k | Neighbor houses | 5×5 | no | see CSV | — | — |
| 3 | Konbini | 7×5 | yes | -25.5, 1 | Konbini | 31 |
| 4 | Station | 14×6 | no | 0, 23 | Station | 78 |
| 5 | Daiso | 8×5 | yes | 8, 1 | Daiso | 64 |
| 6 | Hospital | 12×8 | yes | 36, 1 | Hospital | 92 |
| 8 | Yuubin + ATM | 7×5 | yes | -8.5, 1 | PostOffice / ATM | 48 |
| 10 | Apotek | 4×4 | yes | 45, 1 | Pharmacy | 101 |
| 11 | Library | 10×6 | yes | -26, 19 | Library | 54 |
| 12a | SD | 14×8 | no | -12, -27 | SchoolGate | 16 |
| 12b / 12c | SMP / SMA (hill) | 11×7 | no | 34.5, 21 / 19.5, 21 | JuniorHigh / HighSchool | 111 / 96 |
| 13 | Flower shop | 4×5 | yes | -22, 11 | FlowerShop | 50 |
| 14 | Restaurant | 6×5 | yes | -5, 11 | Restaurant | 61 |
| 15 | Laundry | 4×5 | yes | -22, -11 | Laundry | 22 |
| 16 | Drugstore | 8×5 | yes | 14, 11 | Drugstore | 80 |
| 17 | Koban | 4×4 | no | 12, 19 | Koban | 86 |
| 18 | Juntendo | 12×7 | yes | 38, -11 | HomeCenter | 82 |
| 19 / 19b | Gomi station | 3×2 | — | -23.5, -27 / 18.5, -27 | TrashArea / TrashAreaEast | 5 / 47 |
| 20 | Bakery | 5×5 | yes | -14, 11 | Bakery | 52 |
| 21 | Butcher | 4×5 | yes | 4, 11 | Butcher | 70 |
| 22 | Yaoya | 4×5 | yes | 8, 11 | Greengrocer | 74 |
| 23 | Shiyakusho | 12×7 | yes | -41, 19 | CityHall | 59 |
| 24 | Cake shop | 4×5 | yes | -18, 11 | CakeShop | 52 |
| 25 | Coffee shop | 4×5 | yes | -10, 11 | Cafe | 56 |
| 26 | Dagashiya | 5×5 | yes | 5.5, -27 | Dagashiya | 34 |
| 27 / 27b | Mode board (ModeSelectPoint), near home / town centre | 2×2 | E | -21, -27 / 3, 1 | ModeBoard | 7 / 59 |

**Changing the layout later (visual phase).** Systems find places by id, not by position, so moving buildings is safe
if it goes through the pipeline: edit `town_map.py` → run it (it fails on overlaps, doors off the road, road works off the
street or cutting a door off) → Import Layout CSV → Paint Ground And Roads → Place Building Sprites → Place Road Works → Place Loose Dog →
Build Interiors. New spots go at the **end** of the spot lists so T numbers don't shift. Placed by hand or kept elsewhere,
so check them after a move: townspeople positions (`Townspeople.asset`, then Place Townspeople), Neighbor NPC, `StairZone_Hill`, Classic/Challenge deadlines (`challengeDeadlineMinutes`: run `python3 Design/town-v2/deadlines.py write`, formula in
the script). If the map size changes: CameraFollow `boundsSize`, `MapBounds` edge collider,
and rooms must stay outside the map (Build Interiors places them).

Walk = tiles door-to-door from the player's door (player speed 5 → divide by 5 for seconds).
"Enter = no" buildings are decorative doors for now (can be changed). Map size may be tightened after playtest if walking feels too long.

## 8. Townspeople (code + data done 2026-12-08, waiting for Oput's Unity test)

Five townspeople next to Neighbor: `Assets/Data/Townspeople.asset` (name, id, position, Visual tint, 2 idle lines en+ja) + **Otsukai > Town > Rebuild Steps > Place Townspeople** (NPC prefab instances, Townsperson + Gives Errands, NavTarget id = NPC id).

| Name (en / ja) | Who | Where (Unity x, y) |
|---|---|---|
| Mrs. Suzuki / 鈴木さん | housewife | shotengai arcade by the bakery (-30.5, 2.5) |
| Mr. Tanaka / 田中さん | office worker | in front of the station (6.5, -10.5) |
| Grandpa Kimura / 木村のおじいさん | retiree | west park (-47.5, -16.5) |
| Ms. Yamada / 山田さん | librarian | next to the library door (19.5, -10.5) |
| Ken / 健太 | high-school student | Kita-dori by the high school (33.5, 10.5) |

Givers (decided: option B): `ErrandData.allowedGivers` (NPC ids; empty = anyone with the role), used by Classic and Challenge for requests and otsukai. Coffee → Tanaka, Medicine → Kimura, Cake → Suzuki + Neighbor, Flowers → Kimura + Neighbor, Letter → Yamada, Umbrella / Wallet → anyone. Texts: `Design/localization/Townspeople_v1_ja.csv`. Incidents: see `design/incidents-v1.md` (all built). Everything in the game at a glance: `docs/content-summary.md`.

## 9. Planned content (Phase 2) — errand ideas

| Errand | Where | Notes |
|---|---|---|
| Return borrowed book | Library | item: Book |
| Buy flowers | Flower shop | |
| Print something | Konbini | |
| Pay bills (electric/water/gas) | Konbini | |
| Wash clothes | Laundry | maybe wait time |
| Send a parcel | Yuubin | item: Parcel |
| Withdraw money | ATM (yuubin) | gives Money item |
| Accompany parent to hospital | Hospital | escort / follow NPC |
| Accompany dad to shiyakusho | Shiyakusho | escort |
| Take out the trash | Gomi station | near home |
| Buy fertilizer | Juntendo | |
| Buy mom's favorite bread | Bakery | |
| Buy meat | Butcher | |
| Shopping at 100-yen shop | Daiso | shoppingList |
| Take little sibling to dagashiya | Dagashiya | escort |
| Take little sibling to school | SD | escort, morning only |
| Walk the pet around town | Parks / river | undecided (needs follower system) |

All of these exist as ErrandData assets (17). Escorts use `ErrandData.companionId` + a `Follower` component on the NPC / pet ("Giver", "Sibling", "Pet").

## 10. Art plan (Phase 4, can start early)

- Gemini makes reference pictures (`Design/art/gemini-prompts.md`), `Design/art/pixelize.js` turns them into sprites at
  the exact sizes above with the Otsukai palette; Oput adds detail / shading / finishing. Backgrounds: Oput by hand
  where possible (portfolio).
- Order: house → supa → shotengai shops → civic buildings → props.
- Later ideas: layered art (more "alive"), Light 2D time-of-day + lit windows/street lamps at night, blob shadows, bloom/vignette, swaying grass.

## 11. Known gotchas

- Scene references must point to **scene objects**, not prefab assets (e.g. NPC OtsukaiMarker).
- Ground tilemap must stay below sprites (order -100) or it hides the player.
- Errand step `navTargetId` left over from copied assets sends the arrow to the wrong NPC — clear it.
- `LocalizeText` private fields are `[NonSerialized]` on purpose (domain reload was wiping them).
- Unity "GUIView" assertion and DotGothic "inconsistent result" warnings are harmless.
- New PNGs: commit the import rule (`BuildingSpriteImporter`) before the images, or they import at 100 PPU / Multiple.
- Only one action per E press (`InteractionState.TryUseInteract`): take it only when the object really does something.
- Template deny rules block `rm -rf`; use `git rm` or plain `rm` on single files.
- Rebuild Town keeps hand edits (2026-12-17): Place Trees only adds rows never placed before (`Town_Map_v2_tree_placed.txt`), Import Layout / Place Building Sprites leave a building, door, Visual or wall collider alone once it differs from what they last set. Other placers (incidents, interiors, people, night decor, railway) still rebuild their objects: hand edits there go into their data.
