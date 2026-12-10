# Unity to-do for Oput: system fixes (2026-12-09, branch `claude/busy-sagan-y02a14`)

Errand feedback, wandering people, Challenge pacing, item icons, rain indoors. Go top to bottom; stop and report at
the first red error. Already in the scene (checked in the repo): texts imported, Place Trees, StairZone_Hill,
Apply Item Icons (24 icons, 8 ground items), Place Rain Overlay. The previous to-do (layout v3–v5, wandering
people, ambient people) is merged on `main`.

## A. Get the code (5 min)
1. GitHub Desktop: Fetch → Pull (branch `claude/busy-sagan-y02a14`).
2. Open Unity, wait for the compile. **Console: no red errors.**
3. Test Runner → EditMode → Run All → all green.

## B. One setting (1 min)
4. Hierarchy → **ChallengeManager** → Inspector: **Game Minutes Per Second** 2 → **1** (phases and deadlines twice
   as long in real seconds). Ctrl+S, commit + push.

## C. Play test (20 min). P = DebugPanel.
5. **"!" on delivery**: take a request whose step is "bring X to Y" (e.g. Suzuki shopping list): "!" shows above Y
   while it waits, and goes away after you hand it over. Mom too when you come home with the eggs.
6. **No queues**: on a busy street people walk through each other; one that bumps into you waits, then turns back.
   At a closed crossing (P → Train now) they still wait.
7. **Pop-ups**: when a step finishes, "Done: … Next: …" shows and the task card grows for a moment; at the end
   "Errand complete!". Two messages in a row both show (queued, not overwritten).
8. **Challenge**: take no errand until ~10:30: "30 min left: take 1 more errand(s)!". At 11:00 the strike says
   "1 errand(s) missed! Strike 1/3". Let a taken errand run out: "Too late: <step>! Strike …".
9. **Debug giver**: P → Start **KenShuttlecock**: the card says bring it back to **Ken**.
10. **Found items**: P → Start **KimuraGlasses**: glasses lie at RiverBench, gone after E. KenShuttlecock: the
    shuttlecock sits in the HillTree (tell Claude if it is too high / low).
11. **Item icons**: open the bag: icons instead of first letters (7 items still have none: laundry ×2, coffee,
    egg, fertilizer, flowers, wallet).
12. **Rain**: Challenge, P → Rain on: grey-blue outside; inside the konbini no tint and normal speed; back outside
    the rain returns.
13. **Forest**: castle hill pines no longer stand in straight rows. **Stairs**: slow only on the castle hill stairs,
    not on the canal path.

## D. Still not tested from earlier (same session is fine)
- **CastleBento**: Mom gives "Bring Grandpa his bento", walk up the castle stairs, the Castle spot takes it.
- **BusyCounters**: Challenge, P → BusyCounters on, PayBills at the konbini counter, E: "Waiting in line... 6"
  counts down; walk away and it restarts.
- **SoldOut**: Challenge, P → SoldOutEgg on, eggs otsukai: supermarket shelf "Egg: sold out", konbini shelf works.
- **DroppedMoney**: Challenge, P → DroppedMoney on, WithdrawCash, walk ~40 tiles: money drops; step on the
  envelope on the way back: money back.
- **Townspeople stop** while an errand step needs them; **family** walks between spots inside the house.
- **Suzuki** "Find Suzuki's shopping list": **no** arrow on that step.

## E. Road works near the player (new, 2026-12-10)
1. Pull, commit the new `Temp_RoadWorker.png.meta` and `IncidentTargetTests.cs.meta`.
2. Import CSV → `Design/localization/RoadWorks_v2_ja.csv`.
3. Otsukai > Town > **Place Road Works** (Console: "11 spots"). Ctrl+S, commit + push.
4. Test Runner: 3 new IncidentTarget tests green.
5. Play Challenge, take an errand, walk toward it, P → RoadWorks on: the closure appears ahead of you on the way
   (not next to you, not across town), with a road worker on each side; E on a worker: "Sorry, the road is closed...".

## Not done yet (next steps)
- Icons for the last 7 items (Gemini prompts G54, G58 in `Design/art/gemini-prompts-groups.md`).
- Temple spot errands.
- Bell sound, TrainDelay incident (Challenge).
- Decor has no collider yet (fountain, taxis).
