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

## E. Obstacles on your way (new, 2026-12-10)
1. Pull, commit the new `.meta` files (`Temp_RoadWorker.png`, `Temp_Pipe.png`, `PipeCarrier.cs`,
   `PipeCarrierPlacer.cs`, `IncidentTargetTests.cs`; `PipeCarrier.asset.meta` is in the repo).
2. Import CSV → `Design/localization/RoadWorks_v2_ja.csv`.
3. Otsukai > Town > Rebuild Steps > **Place Road Works** (Console: "20 spots") and Otsukai > Town > Rebuild Steps > **Place Pipe Carrier**
   (both also in Rebuild Town). Ctrl+S, commit + push.
4. Test Runner: 6 new tests (IncidentTarget + Route) green.
5. **Free mode** works now: P → Misc → "Incidents (debug, no timer)" → Start / End (in Challenge as before).
6. **RoadWorks**: take an errand (P → Errands → Start), walk toward it, P → RoadWorks Start: the closure appears
   8–20 tiles ahead **on your route** (where the arrow leads you), road worker on each side, E: "Sorry, the road...".
7. **PipeCarrier**: P → PipeCarrier Start, walk: every 10 s two workers carry a long pipe across the street 5–9 tiles
   ahead of you (on the route to the errand, else the way you are walking). The pipe blocks / pushes you while it
   crosses. Settings on `Incident_PipeCarrier` (speed, length, every seconds, ahead tiles).

## F. Ten obstacles (new, 2026-12-10)
Road works, pipe carrier, loose dog + 7 new: spilled oranges, bicycle, truck, school group, mikoshi, uchimizu,
lost tourist, crow. All show up on the street ahead of you (on the route to the tracked errand, else the way you walk).
1. Pull, commit the new `.meta` files (scripts `Pickup`, `OrangeSpill`, `StreetObstacle`, `CrowThief`,
   `OrangeSpillPlacer`, `StreetObstaclePlacer`; sprites `Temp_Orange/Bicycle/Truck/Mikoshi/Puddle/Crow`; the incident
   `.asset.meta` files are in the repo). `OrangePickup.cs` is deleted (replaced by `Pickup`).
2. Import CSV → `Design/localization/OrangeSpill_v1_ja.csv` and `StreetObstacles_v1_ja.csv`.
3. Otsukai > Town > Rebuild Steps > **Place Orange Spill** (again: the orange template changed) and **Place Street Obstacles**
   (both also in Rebuild Town; they run Fill Incident Pool: Console "4 light obstacles on the ClassicManager").
   Ctrl+S, commit + push.
4. Test each in free mode: P → Misc → "Incidents (debug, no timer)" → Start, then walk along a street
   (take an errand first to test "on the route"):
   - **OrangeSpill**: shopper comes, oranges roll away one by one; **E** picks one up ("みかん 1/5" at once),
     **E** at the shopper hands them over (Challenge +20 each).
   - **Bicycle**: rides at you along the street, "Ring ring!"; touch = pushed back + short stop.
   - **Truck**: backs up toward you along the street, cab first away from you ("Beep, beep!" once it is in view),
     stands 10 s, then drives off. Solid.
   - **SchoolGroup** / **Mikoshi**: slow solid group walking toward you; mikoshi fills the street.
   - **Uchimizu**: puddle + shopkeeper on the street 15 s; walking through the puddle is half speed.
   - **LostTourist**: walks straight at you; if it reaches you, a short talk while you stand still: tourist
     "Where is the castle?" → you "Go {north/east...} from here, then take the stone stairs up the hill" (real
     direction to the castle) → tourist "Thank you!", then walks off along the streets toward the castle; it asks only once (re-run Place Street
     Obstacles and Import `StreetObstacles_v2_ja.csv` again for the reply).
   - **Crow**: only with an item the current errand step needs in the bag: takes it ("A crow took your ..."),
     drops it a few tiles away; **E** on it gets it back.
5. More natural (2026-12-10, after the first test): everything appears and disappears **outside the camera**
   (the orange shopper walks away after the thanks), and nothing appears within 5 tiles of a level crossing.
6. Round 3 (2026-12-10): moving obstacles **follow the streets** (bicycle, truck, groups no longer leave the road),
   the truck backs up along the street and drives off the way it came, two obstacles never appear within 6 tiles of
   each other (a mover waits behind another up to 3 s), the school group is a loose crowd of 7 that bobs, and two new
   light obstacles: **BaseballTeam** (running kids, small push) and **TourGroup** (slow crowd that stops for pictures).
   Pull, commit the new `.meta` files (`Temp_BaseballKid.png`, incidents `BaseballTeam`, `TourGroup` are in the repo),
   Import CSV `Design/localization/StreetObstacles_v2_ja.csv`, run **Place Street Obstacles** again (rebuilds the
   bodies, adds the two new objects, refills the pools: Console "6 light obstacles on the ClassicManager"), Ctrl+S, push.
7. Round 4: crowds (school group, baseball team, tour group) no longer wait or overlap: each member steps aside
   around a truck / other group and comes back to its place after. The tour group has a **guide with a flag**
   walking in front. Pull, run **Place Street Obstacles** again (adds the guide), commit `Temp_TourGuide.png.meta`.
8. Classic: at a phase change (50 %) one light obstacle may start: oranges, school group, mikoshi or uchimizu.
   Every value is on the `Incident_<Id>` object (speed, every seconds, ahead tiles, push, hold...).

## G. Around home (2026-12-10)
- Player no longer drawn behind the mode board (and shop shelves, letter desk): standing props sort by their feet.
- Family (Mom, Grandmother, Dad) + Pet + Sibling roam inside the house, go out to the front of the door for a while
  and back in (`AmbientPerson` Home Id = Home, times on the component). Errands still stop them where they are.
  Neighbor walks the streets near home (wander network).
- The postbox next to home is decoration only: posting a letter now means the ekimae / yuubin / shotengai postbox
  (PostLetter deadline 40 → 70 min).
1. Pull, then Otsukai > Town > **Rebuild Town** (Import Layout CSV removes the home postbox spot, Place Building
   Sprites fixes the sorting), then Otsukai > Town > **Place Family** (Console "... pets / neighbours moving").
   Ctrl+S, commit + push.
   Animals (pet, loose dog, cat) now turn toward where they walk (`FaceMovement`): also run **Place Loose Dog** and
   **Place Ambient People** (both in Rebuild Town) and commit `FaceMovement.cs.meta`.
2. Test: stand in front of / behind the mode board; watch the family for a minute (in and out of the house, also
   from inside); start PostLetter: the arrow goes to a postbox in town, not the one by the house.

## H. Paying at the register (shopping)
1. Pull, Console clean. Test Runner: 3 new InventoryPaymentTests green.
2. Import CSV `Design/localization/Register_v1_ja.csv`.
3. Otsukai > Town > Setup Once > **Place Umbrella Stand** once (the stand at home stays free).
   Then Otsukai > Town > Rebuild Steps > **Build Interiors** (or Rebuild Town): Console "added a register ('Counter Spot', Supermarket) in Room Supermarket".
4. Ctrl+S, commit + push (new `.meta` files).
5. Free mode: P > Errands > start a shopping otsukai (e.g. eggs). Tab: the memo shows where to buy ("（コンビニ）").
6. Take the items: memo shows ▣ + （未払い）; the step does NOT finish yet.
7. Try to leave the shop: toast "先にレジでお会計してください。".
8. Counter: "[E] お会計" -> cashier "ありがとうございました！", the step finishes, the door opens.
9. With BusyCounters running, paying waits in line first. (Konbini, Supermarket, PostOffice, Pharmacy)
10. Every shop room has a cashier (temp shopkeeper sprite) behind the counter who says the thanks. With all items picked, the arrow points at the register, not a shelf.

## I. Supa sale (new incident)
1. Pull, Console clean. Import CSV `Design/localization/SupaSale_v1_ja.csv`.
2. Otsukai > Town > Rebuild Steps > **Place Supa Sale** (also in Rebuild Town). Console: "7 shoppers outside, 5 inside".
3. Ctrl+S, commit + push (new `.meta` files, `SupaSale.asset`).
4. Free mode: P > Errands > a supermarket shopping errand, then P > Misc > Start **SupaSale**.
   Toast "タイムセール", shoppers crowd the door and the aisles (solid, you squeeze past).
5. Wait: shelves run out one by one ("… sold out"), a needed item gives "セールで…が売り切れた！".
6. Challenge: each item taken during the sale gives +15. Classic: crowd only, nothing sells out.
7. Areas are pink boxes on `Incident_SupaSale` (select it); move them in the Inspector if shoppers stand in walls.

## J. Errands that make sense (escorts, lines at each place)
1. Pull, Console clean. Import CSV `Design/localization/ErrandStory_v1_ja.csv`.
2. Otsukai > Town > **Place Family** (Mom / Dad / Grandmother get a Follower), Ctrl+S, commit + push.
3. P > Errands > **HospitalVisit**: the giver walks along to the hospital, says he'll call -> card "Wait for ...'s call",
   no arrow, he stays at the hospital -> after ~40 s a phone call (dialog) -> pharmacy (pharmacist line) ->
   back to the hospital, talk to him -> he walks home with you; the errand ends at the front door ("We're home").
4. **CityHallVisit** the same with city hall (~35 s). **SiblingToDagashiya**: she picks sweets (~20 s), pick her up,
   walk home. **WalkThePet**: a line at each stop, ends back home.
5. Every place errand now says what happened (dialog box): ATM, shops, laundry, koban, post office, library, ...
6. **BuyEggs / ClassicBuyEggs** are now shopping lists, so the eggs have to be paid at the register.

## K. Staff at every counter
1. Pull, Console clean. Import CSV `Design/localization/CounterStaff_v1_ja.csv`.
2. Otsukai > Town > Rebuild Steps > **Build Interiors** (or Rebuild Town). Ctrl+S, commit + push.
3. Every room with a counter (konbini, supa, post office, city hall, hospital, pharmacy, library, shops, cafe) has a
   person behind it. Walk up with nothing to do: "[E] 話す" -> one line from them.
4. Errand step or paying there: they greet first ("いらっしゃいませ！", "ご予約はされていますか？"), then the step / payment
   happens (and its own lines). Names and lines: `Assets/Data/InteriorPlan.asset` > room > Staff (supa: Default Staff).

## L. Sister stays at school, arrow for town requests
1. Otsukai > Town > **Place Family**. The Console should say "NavTarget on 'Sister' was 'Neighbor', now 'Sibling'".
2. Ctrl+S, commit + push.
3. Classic: Walk your sister to school. After drop-off she is gone (in school) and is back home at 15:00
   (or the next day). The "Help people around town" arrow no longer points at her.

## M. Phone, sale call, obstacles by the clock
1. Pull, wait for the compile. Test Runner: the 2 new CanStartAt tests and the 4 PhoneCallTests are green.
2. Import CSV `Design/localization/PhoneSale_v1_ja.csv` and `Design/localization/Phone_v2_ja.csv`.
3. Otsukai > **UI > Place Phone**: a chat panel on the left, middle (the memo hides during calls). Ctrl+S.
   PhoneCall > Animation: pick how it comes in (Slide From Left / Slide Up / Pop / Fade), rings (Buzz / Pulse /
   Bounce / None), shows a line (Pop / Fade / Typewriter / None) and leaves (Slide To Left / Slide Down / Shrink / Fade);
   changes work while playing.
4. Free mode: P > Misc > Start **SupaSale**: the phone rings, Mom asks for 2 sale items as chat bubbles,
   "通話中 0:05" counts up, E goes through the lines. You can keep walking; E only talks to the phone meanwhile.
   (PhoneCall > Lock Player stops the player during calls instead.)
   Start **HospitalVisit**: Dad's "come pick me up" comes on the phone too.
   Buy and pay at the supa before the sale ends, bring them home. Let it end first: the errand fails (no strike).
5. Obstacles only start in their hours: school kids 6–9 / 14–16, baseball 15–18, tourists 10–16/17,
   trucks and crows 6–11, road works and pipes 8–17, uchimizu 6–10 / 16–19, supa sale 15–19,
   **mikoshi festival 18–22** (the night). The loose dog only during **WalkThePet** (Challenge picks it first then).
   Hours are on each incident asset (When > Hours). The Debug panel still starts anything any time.

## N. ★ errand first (Challenge)
1. Pull, import CSV `Design/localization/OtsukaiFirst_v1_ja.csv`.
2. Challenge: at a phase start only the ★ shows; the card says "Town requests (!) open after you take this ★ errand."
   A townsperson says "Isn't your family looking for you?". After taking the ★ errand the "!" marks appear.
3. Any mode: while a ★ errand waits, the card and arrow show it even if a request is tracked.
4. H (help window) in Challenge has the new line under the rules.

## O. Classic save: continue or new game
1. Pull, import CSV `Design/localization/ClassicSave_v1_ja.csv`.
2. Play Classic until a phase change (that saves), go back to free mode.
3. Mode board: the Classic button reads "Classic (Day 1 · Afternoon)". Press it: the story panel shows
   "Classic", Continue (Day 1 · Afternoon), "N errands done", New game, Back.
4. Continue: the pop-up says "Classic continued: Day 1 · Afternoon (N done)".
5. New game: asks first; Yes deletes the save and starts at Day 1 ("New classic game: Day 1").
6. Without a save the Classic button starts right away, as before.
7. Main menu: open the **MainMenu** scene, Otsukai > UI > **Add Classic Continue To Main Menu**, Ctrl+S.
   With a classic save the menu shows "Continue (Classic Day 1 · Afternoon)" above Start and a classic line
   under the best score; Continue goes into town and classic goes on. No save: both hidden. Move them if they overlap.

## P. Shop opening hours (time of day, step 1)

1. Pull, wait for the compile; Test Runner: the 3 `DoorHoursTests` pass.
2. Import CSV `Design/localization/ShopHours_v1_ja.csv`.
3. Otsukai > Town > Rebuild Steps > **Build Interiors** (copies the hours from `InteriorPlan.asset` onto the town doors).
4. Supermarket door (not built by the tool): select it, set **Open Hours** size 1 = (9, 21). Ctrl+S, commit + push.
5. Test: P > Debug, jump to night (or set the clock to 20:00), go to the post office: "ただいま営業時間外です。", no entry. Konbini and Laundry stay open.
6. Classic / Challenge mornings: no errand to the post office or city hall shows up before it can open in that phase.

## Q. Time-of-day light (step 2)

1. Pull, wait for the compile.
2. Hierarchy: **Global Light 2D** > Add Component > **Time Of Day Light**. Ctrl+S, commit + push.
3. Play (Free mode), P > Debug speed up the clock: morning pinkish → white noon → warm afternoon → orange evening → blue night. Inside a room: plain light by day, warm lamp light at night.
4. Too dark or too strong? Tune the Gradient / Intensity curve on the component (x of the curve = hour).

## R. Night decor (step 3): shutters, shop lights, street lamps, festival

1. Pull, wait for the compile and the import of 3 new temp sprites (Shutter, Chochin, Yatai); Test Runner: `DoorHoursTests` (4) pass.
2. If not done in P: Supermarket door Open Hours = (9, 21) (so it gets a shutter too).
3. Otsukai > Town > Rebuild Steps > **Place Night Decor** (also part of Rebuild Town). Console: "Night decor: N shops, N street lamps, 27 festival pieces".
4. Ctrl+S, commit + push (with the 3 new .png.meta).
5. Play, speed the clock to night: closed shops show a grey shutter, open ones (konbini) a warm light; street lamps light up from 17:30;
   (the festival moved to section S: Place Night Decor no longer builds lanterns or stalls).
6. Shutter in the wrong place (it is put 0.75 tile above the door object)? Tell Claude, or move `Shutter <id>/Visual` by hand.

## S. Summer festival (random site, crowd, stalls, 3 night errands)

1. Pull, wait for the compile.
2. Import CSV `Design/localization/Festival_v1_ja.csv`.
3. Otsukai > Content > **Create Festival Errands** (4 items + 3 errands in Assets/Data, libraries filled).
4. Otsukai > Town > Rebuild Steps > **Place Night Decor** again (drops the old fixed lanterns/stalls), then **Place Festival**.
   Console: "Festival: 8 sites, 349 stalls, 55 visitors" (each site = one whole street + short branches;
   picture: `Design/town-v2/preview_festival.png`). Run Place Festival again whenever town_map.py changes.
5. Ctrl+S, commit + push (new assets + metas, scene).
6. Test (Free mode): P > Debug **Festival tonight (...)** (each click = next street), **To night** → at 18:00 the site shows
   stalls, lanterns and the crowd until 22:00. Debug > Errands > Start **FestivalCandyApple** / **FestivalYakisoba** /
   **FestivalLostChild**: buy at a stall with E (paid at once), find the crying child, bring them to the mother at the centre.
7. Classic / Challenge: on a festival day the morning shows "今夜は…で夏祭り！"; at night the 3 errands can be given.
   Chance per day: Festival > Chance Per Day (0.3).

## T. Festival fixes + menu tidy

1. Pull, wait for the compile. The Otsukai menu is regrouped: Town (Rebuild Town, Check Town, Place Family, Rebuild Steps >,
   Setup Once >), Content (Create Festival Errands, Fill Errand And Item Libraries), UI, Localization, Tools.
2. Otsukai > Town > Rebuild Steps > **Place Festival** again (adds the "Lost Area" points, new visitor looks).
3. Ctrl+S, commit + push.
4. Test: Festival tonight + To night, Start **FestivalLostChild**: the arrow leads to the side street where the child is,
   the child cries within 12 tiles. Taxis and bike racks inside the festival street are gone during it, back after.
   Road works never close the festival street; the mikoshi only comes on festival nights.

## U. Odd-logic fixes (time of day, festival, weekdays)

1. Pull, wait for the compile.
2. Import CSV `Design/localization/WeekAndRain_v1_ja.csv` (also changes the HUD day label to "1日目（月）").
3. Otsukai > Town > Rebuild Steps > **Place Trees** (picnic sheets only 10-17) and **Place Ambient People** (weekday-only people).
4. Ctrl+S, commit + push.
5. Test:
   - Night: no picnic sheets in the riverside park.
   - Festival tonight + start Rain (Debug > Misc): toast "雨のため、お祭りは中止です。", no stalls or crowd.
   - Festival ending at 22:00 (or rain): visitors walk on and vanish only off screen; at 18:00 they come from off screen.
   - Day 6 and 7 (Sat, Sun): no elementary school kids, office workers, school group, nor "take sister to school"; students (club activities) and kids still out.
   - A day person walking home after their hours has no [E] Talk.
   - The lost child's crying no longer cuts a conversation bubble.
   - Run **Place Festival** again: the lost child now stands in the crowd on the festival street, about 12 tiles from the centre; the arrow points at the centre, follow the crying.

## V. Lost child: the mother asks, search area, the child follows

1. Pull, wait for the compile.
2. Import CSV `Design/localization/Festival_v1_ja.csv` again (5 new lines).
3. Otsukai > Town > Rebuild Steps > **Place Festival** (mother with "!", child that fidgets and follows).
4. Ctrl+S, commit + push.
5. Test (Debug: Festival tonight, To night):
   - The mother stands a little off the crowd, 2 tiles into the side street nearest the centre, with "!" and shouts now and then; Tanaka and others no longer give this errand.
   - E on her: her lines, then the errand starts; the arrow leads near the child, and within 8 tiles it hides and the
     card says "このあたりから泣き声が聞こえる…".
   - The child shuffles a little (2 tiles); E on the child, then the child follows you; E on the mother finishes it.
   - After that the child stays by the mother, and no "!" until the next day.

## W. Festival: mikoshi on the street, entrance poles, solid stalls, a slow end

1. Pull, wait for the compile.
2. Otsukai > Town > Rebuild Steps > **Place Street Obstacles** (the mikoshi now walks only on the festival street) and
   **Place Festival** (entrance poles, solid stalls).
3. Ctrl+S, commit + push (with `Temp_FestivalPole.png.meta`).
4. Test (Debug: Festival tonight, To night):
   - Red lantern poles stand on both sides at the two ends of the festival street.
   - Stalls are solid: you walk around them; on a north-south street the middle lane stays open.
   - Debug > Misc > Mikoshi: it comes along the festival street ahead of you (not on other streets).
   - At 22:00 (or rain) stalls and lanterns on screen stay, and go once they are off screen.

## X. Own shutter art per shop (for later, when the building art is redrawn)

- Draw `Assets/Art/Buildings/Shutter_<Place Id>.png` (e.g. `Shutter_Bakery.png`): the same size as that building's
  art, transparent everywhere except the closed shutter / door. Then Otsukai > Town > Rebuild Steps > **Place Night
  Decor**: it lays it exactly over the building (Console: "... N with their own Shutter_<Id> art"). Shops without one
  keep the generic grey shutter.

## Y. Temporary item icons, solid street decor

1. Pull, wait for the import (11 new PNGs in `Assets/Art/Items`).
2. Otsukai > Town > Rebuild Steps > **Apply Item Icons** (Console: 35 icons set) and **Place Trees** (fountain, benches,
   vending machines, bike racks, taxis, lanterns and the ball net get a solid foot; a warning names any piece left
   without one because it stands at a door or errand spot).
3. Ctrl+S, commit + push (with the new `.png.meta` files and `Assets/Data/Item`).
4. Test: bag icons for laundry, coffee, egg, fertilizer, flowers, wallet and the four festival foods; walk into the
   fountain, a bench, a vending machine and a taxi: you stop at their foot, and pass behind their top part.

## Z. Temple errands, train delay + bell, weekend people, NPC fixes, more bubbles

1. Pull, wait for the compile.
2. Otsukai > Content > **Create Temple Errands** (Ohagi, Omamori, TempleOffering, TempleOmamori, TempleSweeping) and
   **Create Train Delay Incident**; then Otsukai > Town > Setup Once > **Fill Incident Pool**.
3. Otsukai > Town > Rebuild Steps > **Apply Item Icons** (ohagi, omamori) and **Place Ambient People** (weekend people).
4. Import CSV `Design/localization/Temple_v1_ja.csv` and `Weekend_v1_ja.csv`.
5. Ctrl+S, commit + push (new assets in `Assets/Data`, new `.png.meta`).
6. Test:
   - Debug > Errands: TempleOffering (Grandmother gives ohagi, E at the temple, back to her), TempleOmamori (charm at
     the temple, give it to the sister at home), TempleSweeping (mornings, from Kimura).
   - Debug > Misc > TrainDelay, then a train: the crossing stays closed about three times as long. Near a crossing
     the bell rings "kan kan" (louder when close).
   - Day 6 or 7: kids play in the riverside park, a picnic family in the west park (10-16), a morning market vendor and
     shopper in front of the station (7-11).
   - Family members fade out and in at the house door; walkers step around benches and taxis instead of turning back.
   - Two people talking at once (e.g. the lost child crying while someone else speaks): both bubbles show.

## AA. Final art: bakery (2026-12-16)
Palette is 67 colours now (pixelize up to 32 per sprite). The bakery is the first building with final art (Gemini,
pixelized), 5x5 tiles; flower, cake and bakery shops moved 1 tile west to make room.
1. Pull. 2. Otsukai > Town > Rebuild Town. 3. Ctrl+S, commit + push.
4. Check: the bakery art at the shotengai, its door still on the arcade lane, the wall collider stops where the roof starts.

## AB. Fumikiri art (2026-12-16)
Pole (crossbuck, two lamps, arrows, horn), gearbox and an arm that turns down while the bell rings and up after the
train (`LevelCrossing` Arms, Arm Seconds). Art: `Assets/Art/Railway` (Design/sprites/crossing.js).
1. Pull, wait for the import (sprites 32 px per unit). 2. Otsukai > Town > Rebuild Steps > Place Railway.
3. Ctrl+S, commit + push (with the new .png.meta files).
4. Check: DebugPanel > Train now: lamps blink, arms go down, train passes, arms go up; the player stops at the arm.

## AC. Gemini ground art (G60 + G61)
1. GitHub Desktop: Fetch, **Pull**. Wait for the import (210 new tiles in `Assets/Art/Terrain/Ground`).
2. Otsukai > Town > Rebuild Steps > **Paint Ground And Roads** (or Rebuild Town). It makes three new tilemaps next to Road:
   `Edges`, `Edges Side`, `Road Paint`, and the Tile assets in `Assets/Art/Terrain/Tiles/Ground`.
3. Look: grass, roads in neutral grey with a dashed centre line (Chuo-dori: edge lines), sidewalks with curbs along every
   block, hedges along the rail, the track over the whole railway, crossing slabs, river wall, arcade edge, park edges.
4. Ctrl+S, commit (with the new .meta and Tile assets), push.
Kept from before: farm, paddy and bamboo (no Gemini art yet). Forest, yards, gardens and parks are now plain grass.

## AD. Fumikiri from Gemini (G62)
1. **Pull**, wait for the import (Crossing_Pole, Crossing_Gearbox, Crossing_Arm_3/4 in `Assets/Art/Railway` are replaced).
2. Otsukai > Town > Rebuild Steps > **Place Railway**.
3. DebugPanel **Train now**: lamps blink on the two round lamps, the arm turns on the motor box and covers the road.
   If a lamp glow or the arm's turning point is off, tell Claude how many pixels (LampPx / GearPivotPx in RailwayPlacer).
4. Ctrl+S, commit, push.

## AE. Road paint: crosswalks, Chuo-dori centre line, parking bays
1. **Pull**, wait for the import (12 new tiles in `Assets/Art/Terrain/Ground`).
2. Otsukai > Town > Rebuild Steps > **Paint Ground And Roads**, then **Place Railway** again (see AD: the arms only move
   to their new turning point when Place Railway runs after the pull).
3. Look: a zebra crossing on each side of every crossroads, the dashed centre line stops at it; Chuo-dori has a dashed
   centre line between its two lanes; the supermarket and home centre car parks have bay lines with a clear aisle.
4. Ctrl+S, commit, push.

## AF. Trees, fields, garden and the bridge from Gemini (G63)
1. **Pull**, wait for the import (new tiles in `Assets/Art/Terrain/Ground`, new Temp_Bamboo / Temp_Bush, replaced
   Temp_Sakura / Temp_Tree / Temp_ForestTree).
2. Otsukai > Town > Rebuild Steps: **Paint Ground And Roads**, **Place Trees**, **Apply Temp Sprites** (the round trees at spots).
3. Look: sakura, pines and round trees with a ground patch under them; bamboo clumps on the north groves, bushes in the
   park corners; vegetable fields, rice paddies, bamboo floor and flower gardens; the river bridge with sidewalks,
   parapets and lamps; the station square in stone.
4. Ctrl+S, commit, push.

## AG. Street lamps, wider bridge, curb shadows, loose trees
1. **Pull**, wait for the import (new Temp_StreetLamp, new Bridge_* and Drop_* tiles).
2. Otsukai > Town > Rebuild Town (layout moved: the bridge is now 6 tiles wide, sakura and bamboo are nudged, street
   lamps have their own CSV). Or the steps alone: Import Layout CSV, Paint Ground And Roads, Place Trees, Place Night Decor,
   Place Railway (blocked water around the wider bridge), Place Wander Network.
3. Look: lamp posts on the sidewalks (about every 8 tiles, alternating sides) whose light comes on at night at the lamp
   head; a thin shadow on the road along every raised sidewalk / plaza side; the bridge deck is the same asphalt as
   Chuo-dori with a walk each side; tree shadows sit right under the roots; the bamboo grove is a loose thicket.
   Lots: each building's ground is a clean rectangle in its block (no more steps between lawn and paving), round trees
   on the lawns, bushes in the gaps between buildings, a ring of trees and a chalk baseball diamond on the high school
   ground, a denser castle forest, grass tufts on every lawn/paving edge. Whole-town preview without Unity:
   `python3 Design/town-v2/render_town.py` -> `Design/town-v2/preview_town.png`.
4. Ctrl+S, commit, push.

## AH. Elementary school block (first block like the Gemini town picture)
1. **Pull**, wait for the import (25 new Temp_* sprites from G64: fences, gate, hedges, small trees, benches, planters,
   utility pole, vegetable plot, retaining wall, stairs).
2. Otsukai > Town > **Rebuild Town** (the pocket park became the school vegetable garden, the field got wider).
3. Look at the elementary school: green mesh fence round the sand field with the school gate on Route 180 (walk in
   through the gate; the fence is solid), wooden fence and four vegetable plots on the right. The School Field request
   spot is still inside the field.
4. Ctrl+S, commit, push.

## AI. Stairs to the raised lawn + new temple art (dagashiya / shrine block)
1. **Pull**, wait for the import (new Building_29 temple art, Temp_Stairs2 / Stairs3 / StairsStepped), then
   Otsukai > Town > **Rebuild Town**.
2. Behind the east trash point (Route 180, between the house and the shrine): paved stone stairs up to the lawn.
   Walk up: the player slows down (StairZone on the `Stairs2` object). The temple on Raikyu-ji uses the new art.
3. Ctrl+S, commit, push.

## AJ. Hanami park like the Gemini town
1. **Pull**, then Otsukai > Town > **Rebuild Town** (new dirt square in the park, decor moved).
2. Riverside park (south of Route 180's west part): trees along the back, three benches facing a dirt square,
   hedges along the front with the entrance in the middle (the Hanami Spot errand point). Benches and hedges are solid.
3. Ctrl+S, commit, push.

## AK. Font error fix + art pass back (2026-12-16, branch `claude/vigilant-fermat-kauwdl`)
Error was `IndexOutOfRangeException ... TMP_MaterialManager.GetFallbackMaterial` (text shows "dddd"): the DotGothic
font asset had saved an empty 4th atlas slot. The font is back to the clean version; the art pass (AA–AJ) is back too.
1. **Close Unity.** GitHub Desktop: Fetch → switch to branch `claude/vigilant-fermat-kauwdl` → Pull.
2. Open Unity. Console: Clear → no red errors; the HUD text reads normally in Play.
3. Otsukai > Town > **Rebuild Town** (27 temp sprites got new `.meta` files, this re-links hedges, fences, stairs...).
4. Commit the new `.png.meta` files in `Assets/Art/TempSprites` + the scene, push.
5. From now on: if GitHub Desktop shows `DotGothic16-Regular SDF.asset` changed, **don't commit it** (right-click →
   Discard changes). It only holds letters cached while playing. If the error comes back: select the font asset →
   Inspector ⋮ menu → **Clear Dynamic Data**.

## Not done yet (next steps)
- Icons for the last 7 items (Gemini prompts G54, G58 in `Design/art/gemini-prompts-groups.md`).
- Temple spot errands.
- Bell sound, TrainDelay incident (Challenge).
