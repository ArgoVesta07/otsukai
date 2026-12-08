# Content summary (as of 2026-12-08)

What the game holds right now: NPCs, errands, incidents. Source: `MainScene`, `Assets/Data/Townspeople.asset`,
`Assets/Data/Errands`, `Assets/Data/Incidents`. Townspeople and the new incidents are on branch
`ccr-73f745e8-79f8ab` and still need Oput's Unity setup (see HANDOFF.md).

## NPCs (10)

| NPC | Id | Role | Gives |
|---|---|---|---|
| Mom | Mom | Family | any otsukai (★) |
| GrandMother | GrandMother | Family | any otsukai (★) |
| Neighbor | Neighbor | Townsperson | Cake, Flowers, Umbrella, Wallet |
| Mrs. Suzuki | Suzuki | Townsperson | Cake, Umbrella, Wallet |
| Mr. Tanaka | Tanaka | Townsperson | Coffee, Umbrella, Wallet |
| Grandpa Kimura | Kimura | Townsperson | Medicine, Flowers, Umbrella, Wallet |
| Ms. Yamada | Yamada | Townsperson | Letter, Umbrella, Wallet |
| Ken | Ken | Townsperson | Umbrella, Wallet |
| Sister | Sibling | companion only | — (walks along on sibling escorts) |
| Dog | Pet | companion only | — (walks along on WalkThePet) |

Family NPCs give every otsukai (no Allowed Givers set on otsukai). Requests follow `ErrandData.allowedGivers`.

## Otsukai — main errands from family (19)

Hours = when it can be handed out. CD = days before it can come again.

| Errand | Steps | Hours | CD | Notes |
|---|---|---|---|---|
| TakeOutTrash | trash to the collection point | until 10:00 | 1 | |
| SiblingToSchool | walk sister to school | until 9:00 | 0 | escort (Sibling) |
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
| PayBills | pay the bill at the konbini | any | 2 | |
| PrintAtKonbini | print at the konbini → bring | any | 1 | |
| SendParcel | parcel at the post office | until 18 | 1 | |
| ReturnBook | book to the library | any | 2 | |
| DoLaundry | laundromat → bring clean clothes | until 15 | 2 | |
| HospitalVisit | take giver to hospital → pharmacy → give medicine | until 15 | 3 | escort (Giver) |
| CityHallVisit | go to city hall with giver | 9–15 | 3 | escort (Giver) |

## Requests — side errands from townspeople (7)

| Request | Steps | Givers | Hours | CD |
|---|---|---|---|---|
| NeighborCoffee | coffee at the coffee shop → bring | Tanaka | 6–15 | 1 |
| NeighborMedicine | medicine at the pharmacy → bring | Kimura | until 18 | 2 |
| NeighborCake | cake at the cake shop → bring | Suzuki, Neighbor | until 18 | 3 |
| NeighborFlowers | flowers → bring | Kimura, Neighbor | until 18 | 3 |
| NeighborLetter | post the letter | Yamada | any | 1 |
| ForgottenUmbrella | umbrella to the station | anyone | until 18 | 2 |
| FoundWallet | wallet to the koban | anyone | any | 2 |

## Old / story errands (3, not handed out at random)

BuyEggs (Mom's first dialogue), ClassicBuyEggs, PostLetter (LetterDesk → mailbox).
Note: PostLetter has no `allowInChallenge` saved, so it defaults to **on**; if it is in the Errand Library, challenge
mode can hand it out as a request. Untick it if that is not wanted.

## Incidents (7)

Challenge mode rolls one every 30 in-game minutes (chance 25% + 10%/day, max 2 at once). Classic only gets Rain, as mood.

| Incident | Effect | Length | From day |
|---|---|---|---|
| RoadClosed | barrier on a road | 20 s | 1 |
| RoadWorks | barrier on another road | 40 s | 2 |
| Rain | player speed 85% unless carrying an Umbrella (challenge); mood only in classic | until the next phase | 1 |
| ClosedKonbini | konbini door won't open; PayBills / PrintAtKonbini not handed out | 90 s | 1 |
| ClosedBakery | bakery door won't open; MelonPan not handed out | 90 s | 1 |
| ClosedCafe | coffee shop door won't open; NeighborCoffee not handed out | 90 s | 1 |
| LooseDog | dog at one of the spawn points, chases within 4 tiles; touch = pushed 1.5 tiles + 0.75 s frozen | 60 s | 2 |

A closed-shop incident never starts while a running errand goes to that shop, or while the player is inside it.
