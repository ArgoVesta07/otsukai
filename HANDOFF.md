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
1. Oput tests the townspeople in Unity (Place Townspeople, import CSV, Classic/Challenge); then PR into `main`.
3. More incidents (rain, closed shop, loose dog, train crossing); only `RoadClosed` exists.
4. Later: door-less decor house prefab for neighbour houses 2b–2k, placement / visual polish, static font atlas.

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
- EditMode tests cover only giver logic so far; they have not been run inside Unity yet. The dotnet compile check can miss Unity-only errors.
- Only one townsperson (Neighbor) exists, so challenge-mode request quotas cannot be filled yet.
