# Handoff (session of 2026-11-23 → 12-08)

Read `CLAUDE.md` and `docs/otsukai-guide.md` first. Talk to Oput in casual Indonesian, step by step, wait for "lanjut".

## Working on
Phase 2 content. **Townspeople NPCs**: Oput approved the five people and option B (fitting givers). Code + data are
pushed on `ccr-73f745e8-79f8ab` (`ErrandData.allowedGivers`, `TownspeopleData` + `Assets/Data/Townspeople.asset`,
Otsukai > Town > Place Townspeople, `Design/localization/Townspeople_v1_ja.csv`). Waiting for Oput to test in Unity.
Also: Rain (`IncidentData` speed factor + counter item + ends at phase change, `IncidentEffects` on Player, classic
`weather` roll) and RoadWorks assets, `Design/localization/Incidents_v1_ja.csv`. Then closed shops (`IncidentData.closedTargetIds`, Door refuses "<id>/In" while closed, QuestManager.CanGiveNow skips
blocked errands) and `LooseDog`. Summary of all content: `docs/content-summary.md`. Follower now walks the player's path (`FollowTrail`) and
comes through doors; free-mode HUD points at the mode board; DebugPanel can start challenge incidents.
**Oput's Unity checklist: `docs/unity-todo.md`.** 8 new townsperson requests (favours, 5 of them search steps with
`ErrandStep.hideArrow`), spots T11–T17 in `town_map.py`, 7 items, givers of Umbrella / Wallet / Cake narrowed. PostLetter is now an otsukai (Oput's choice),
texts in `Design/localization/Errands_v3_ja.csv`.
Also done while waiting: `design/incidents-v1.md` (incident draft, questions Q1–Q5 for Oput) and the first EditMode tests
(`Assets/Tests/EditMode/Editor/`, 40 tests; giver assignment moved into `ErrandAssigner` so it can be tested).

## Done
- PR #1 and PR #2 merged into `main`: bug fixes (errand items, save giver, one action per E, data errors), town layout v2 (96×64) with editor tools, 17 otsukai + 7 townsperson requests with en/ja texts, Follower escorts, StairZone, How to Play text, blockout sprites for every building and prop, building name labels, signpost mode boards, in-scene doors, 15 interiors + House/Supermarket moved into `MainScene` and restyled, English names everywhere, folder `Design/town-v2`.
- On branch `claude/compassionate-albattani-kdh3ix`, **not yet in `main`**: guide update (rooms, doors, tools, townspeople plan), CLAUDE.md commands/architecture/decisions, this file. Open a PR so a new session (which starts from `main`) sees them.

## Next steps
1. **Progress 2026-12-08 (session branch `claude/otsukai-unity-todo-test-yq2a3n`, merged from `ccr-73f745e8-79f8ab`):**
   unity-todo A–C done and the scene is pushed (libraries 37 errands / 30 items, IncidentEffects, temp sprites incl.
   tree/bench, all incident tools). Fixed on the way: ClassicManager duplicate Tooltip (CS0579), RoadWorksPlacer lost
   `Build`/`Read`, ja for "Game saved", Apply Temp Sprites now dresses T11/T12/T16. EditMode tests: 40/40 green in Unity.
   **Resume at D14** (play test, Oput plays manually and sends screenshots). After D: Collect Game Texts again, then PR.
   Compile check that binds method bodies: NuGet `unityengine.modules` 2021.3.33 + `unity3d.sdk` UnityEditor.dll as
   references, stubs for TMPro / UI / Localization / InputSystem (the plain net8.0 check skips bodies).
   Oput runs `docs/unity-todo.md` (all tools are one click now: Place Family / Townspeople / Road Works / Loose Dog /
   Rain Overlay / Umbrella Stand, Fill Incident Pool, Apply Temp Sprites). Fix what breaks, then PR into `main`.
2. **32 px per tile migration** (decided 2026-12-08, after step 1): `BuildingSpriteImporter` PPU 32, regenerate
   `Design/sprites/buildings.js` and `placeholders.js` at 32 px (`T = 32`, scale drawing coordinates), Pixel Perfect
   Camera Assets PPU 32 + Reference 768×432, check Visual Y offsets (Apply Temp Sprites recomputes them).
3. Final art: Gemini references → `Design/art/pixelize.js` (palette `Design/art/palette.js`, prompts
   `Design/art/gemini-prompts.md`). **Player house approved (2026-12-08):** `Design/art/out/player_house_v3_fixed_160x160.png`
   (Gemini v3, roof lowered and door raised to ~47 px by `Design/art/fix_house_v3.js`). Goes into `Assets/Art/Buildings`
   with the 32 px migration (step 2). Oput's finishing: double glint on the lower windows.
4. Later: Story mode, door-less decor houses 2b–2k, walk animations.

## Split into two sessions (from 2026-12-08)
- **Systems session** (this branch `ccr-73f745e8-79f8ab`): step 1 (Unity test fixes, PR into `main`), then Phase 2/3
  content. Owns `Assets/Scripts/`, `Assets/Data/`, `Assets/Localization/`, `Design/town-v2/`, `Design/localization/`,
  `docs/unity-todo.md`, `docs/content-summary.md`.
- **Visual session** (own branch, started from `ccr-73f745e8-79f8ab`, since `main` lacks the art tools): step 3 now
  (Gemini references, previews); step 2 only after the systems PR is merged into `main` (merge `main` in first). Owns `Design/art/`,
  `Design/sprites/`, `Assets/Art/`, `BuildingSpriteImporter.cs`, camera / Pixel Perfect settings.
- Shared files (`HANDOFF.md`, `docs/otsukai-guide.md`): each session edits only its own section and fetches + merges
  before pushing. Code changes the visual work needs (a new tool, a script field) go to the systems session.

## Files changed this session (by area)
- Gameplay: `Assets/Scripts/` QuestManager, ErrandData, SaveData/SaveSystem, InteractionState, NPC, Follower, Door, SceneTransition, NavTarget, RoomArea, CameraFoll, GameHud, PlayerMovement, StairZone, InteriorPlan, TownBuilding, ShoppingMemo, ErrandSpot, Classic/ChallengeManager, StaticReset.
- Editor tools: `Assets/Scripts/Editor/` TownLayoutImporter, TownGroundPainter, TownSpritePlacer, BuildingSpriteImporter, InteriorBuilder, SceneRoomMover, RoomRestyler, RootVisualConverter, FloorFitter.
- Data/art: `Assets/Data/Errands`, `Assets/Data/Item`, `Assets/Data/InteriorPlan.asset`, `Assets/Art/Buildings`, `Assets/Art/Interior`, `Assets/Scenes/MainScene.unity`, `Assets/Prefab/House|Supermarket.prefab`, localization tables; `House.unity` / `Supermarket.unity` deleted.
- Design/docs: `Design/town-v2/`, `Design/sprites/buildings.js`, `Design/localization/*.csv`, `docs/otsukai-guide.md`, `CLAUDE.md`, `.claude/skills/codixel/`.

## Open issues
- DotGothic font atlas is dynamic: the font asset changes on most commits and logs a harmless "inconsistent result" warning.
- Japanese texts written by Claude are not checked by a native speaker (Oput revised the errand CSV once).
- Build Interiors deletes and rebuilds `Interiors`: hand edits there are lost; edit `InteriorPlan` or the builder instead.
- Rooms share six templates, so same-type shops look alike; Supermarket shelf and counter positions may need hand tuning.
- EditMode tests cover only giver logic so far; they pass inside Unity (40/40, 2026-12-08). The dotnet compile check can miss Unity-only errors.
