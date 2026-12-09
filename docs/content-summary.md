# Content summary (as of 2026-12-08)

What the game holds right now: NPCs, errands, incidents. Source: `MainScene`, `Assets/Data/Townspeople.asset`,
`Assets/Data/Errands`, `Assets/Data/Incidents`. Townspeople and the new incidents are on branch
`ccr-73f745e8-79f8ab` and still need Oput's Unity setup (see HANDOFF.md).

## NPCs (11)

| NPC | Id | Role | Gives |
|---|---|---|---|
| Mom | Mom | Family | any otsukai (★) |
| GrandMother | GrandMother | Family | any otsukai (★) |
| Dad (made by Otsukai > Town > Place Family) | Dad | Family | any otsukai (★); the only one for CityHallVisit |
| Neighbor (next to the player's house) | Neighbor | Townsperson | Cake, Flowers, Umbrella, Wallet |
| Mrs. Suzuki (shotengai) | Suzuki | Townsperson | Shopping list, Oranges, Umbrella, Wallet |
| Mr. Tanaka (station plaza) | Tanaka | Townsperson | Coffee, Train pass |
| Grandpa Kimura (west park) | Kimura | Townsperson | Ball in tree, Glasses, Medicine, Flowers, Wallet |
| Ms. Yamada (library) | Yamada | Townsperson | Letter, Lost book, Wallet |
| Ken (school hill) | Ken | Townsperson | Shuttlecock, Brother's cap |
| Sister | Sibling | companion only | — (walks along on sibling escorts) |
| Dog | Pet | companion only | — (walks along on WalkThePet) |

Family NPCs (small talk by time of day in `Assets/Data/Family.asset`) give every otsukai except CityHallVisit (Allowed Givers = Dad). An otsukai whose givers are all away is
skipped, so the phase still gets another one. Requests follow `ErrandData.allowedGivers`.

## Otsukai — main errands from family (21)

Hours = when it can be handed out. CD = days before it can come again.

| Errand | Steps | Hours | CD | Notes |
|---|---|---|---|---|
| TakeOutTrash | trash to the collection point | until 10:00 | 1 | |
| SiblingToSchool | walk sister to school | until 9:00 | 0 | escort (Sibling) |
| CastleBento | take Grandpa's bento to the castle (up the stairs) | 8:00–13:00 | 2 | item Bento given at start |
| SiblingToDagashiya | take sister to the dagashiya | 11–18 | 1 | escort (Sibling) |
| WalkThePet | park → bridge → riverside park | until 18 | 0 | escort (Pet) |
| OtsukaiBuyEggs | buy eggs → bring home | any | 0 | also at night |
| OtsukaiShopping | groceries (shopping list) → bring home | any | 0 | |
| MelonPan | melon bread at the bakery → bring | until 18 | 2 | |
| BuyMeat | meat at the butcher → bring | until 18 | 1 | |
| BuyFlowers | flowers at the flower shop → bring | until 18 | 1 | |
| DaisoRun | sponge at Daiso → bring | until 18 | 2 | |
| BuyFertilizer | ATM → fertilizer at Juntendo → bring | until 18 | 3 | 3 steps |
| WithdrawCash | ATM → bring the money | until 18 | 1 | |
| PostLetter | letter from the desk at home → postbox | until 18 | 1 | |
| PayBills | pay the bill at the konbini | any | 2 | |
| PrintAtKonbini | print at the konbini → bring | any | 1 | |
| SendParcel | parcel at the post office | until 18 | 1 | |
| ReturnBook | book to the library | any | 2 | |
| DoLaundry | laundromat → bring clean clothes | until 15 | 2 | |
| HospitalVisit | take giver to hospital → pharmacy → give medicine | until 15 | 3 | escort (Giver) |
| CityHallVisit | go to city hall with Dad | 9–15 | 3 | escort (Giver), Dad only |

## Requests — side errands from townspeople (15)

Favours that fit who asks and where they stand (no "servant" errands). "Search" = no HUD arrow, the step text gives a hint.

| Request | Story | Where | Givers | Hours | CD |
|---|---|---|---|---|---|
| NeighborCoffee | stuck waiting at the station, wants a coffee | coffee shop | Tanaka | 6–15 | 1 |
| NeighborMedicine | back hurts, medicine at the pharmacy | pharmacy | Kimura | until 18 | 2 |
| NeighborCake | birthday cake for the grandson | cake shop | Neighbor | until 18 | 3 |
| NeighborFlowers | anniversary flowers for the wife | flower shop | Kimura, Neighbor | until 18 | 3 |
| NeighborLetter | can't leave the desk, post a letter | postbox | Yamada | any | 1 |
| ForgottenUmbrella | son forgot his umbrella | station | Suzuki, Neighbor | until 18 | 2 |
| FoundWallet | found a wallet, take it to the koban | koban | Kimura, Suzuki, Yamada, Neighbor | any | 2 |
| KimuraBallInTree | grandson's ball stuck in the park tree | ParkTree (west park corner) | Kimura | 6–18 | 2 |
| KimuraGlasses | lost glasses by the river (search) | RiverBench (riverside path, south of the park) | Kimura | 6–18 | 2 |
| SuzukiShoppingList | dropped her list in the shotengai (search) | ShotengaiWestEnd | Suzuki | 6–18 | 1 |
| SuzukiOranges | bag tore, oranges rolled down the street (search) | ChuoDoriSouth | Suzuki | 6–18 | 2 |
| TanakaTrainPass | lost his pass between konbini and station (search) | ChuoDoriNorth | Tanaka | 6–11 | 2 |
| YamadaLostBook | library book left at the bus stop | BusStop (station plaza, east) | Yamada | 9–18 | 2 |
| KenShuttlecock | badminton after school, shuttlecock in a tree | HillTree (behind the junior high) | Ken | 11–18 | 1 |
| KenBrothersCap | little brother lost his cap on the SD field (search) | SchoolField | Ken | 11–18 | 2 |

Request spots (T11–T17 + T9 in `Town_Map_v2.csv`) come into the scene with Otsukai > Town > Import Layout CSV.
Search spots have no label, so they can't be seen until an errand needs them.

## Old / story errands (2, not handed out at random)

BuyEggs (Mom's first dialogue), ClassicBuyEggs.

## Incidents (11)

Challenge mode rolls one every 30 in-game minutes (chance 25% + 10%/day, max 2 at once). Classic only gets Rain, as mood.

| Incident | Effect | Length | From day |
|---|---|---|---|
| RoadWorks | barrier at one of 3 spots (riverside path by the school, Chuo-dori in the shotengai, Ekimae-dori by the koban); always a way around | 40 s | 1 |
| Rain | player speed 85% unless carrying an Umbrella (stand by the door at home, one at a time) (challenge); mood only in classic | until the next phase | 1 |
| ClosedKonbini | konbini door won't open; PayBills / PrintAtKonbini not handed out | 90 s | 1 |
| ClosedBakery | bakery door won't open; MelonPan not handed out | 90 s | 1 |
| ClosedCafe | coffee shop door won't open; NeighborCoffee not handed out | 90 s | 1 |
| LooseDog | dog at one of the spawn points, chases within 4 tiles; touch = pushed 1.5 tiles + 0.75 s frozen | 60 s | 2 |
| SoldOutEgg / SoldOutMilk / SoldOutBread | that item's supermarket shelf shows "sold out"; the konbini shelves (Egg, Milk, Bread) still sell it | until the next phase | 2 |
| DroppedMoney | while carrying Money in town, it falls out once and lands 20–40 tiles back on the path just walked; walk over it to get it back (no arrow) | until the next phase | 2 |
| BusyCounters | errand steps at the Konbini, Post Office and Pharmacy counters need 6 s standing in line (walking away restarts it) | until the next phase | 2 |

A closed-shop incident never starts while a running errand goes to that shop, or while the player is inside it.
