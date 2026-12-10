# Incidents v1 — design (built, waiting for the Unity test)

Status: 2026-12-08. **Update 2026-12-10:** RoadWorks has 20 spots (hand + generated every 5 tiles where both street sides are blocked) and uses the first one 8–20 tiles along the walking route to the tracked errand (`IncidentTarget.pickNearPlayer`, route = wander network), with two road workers per spot (line on E). New incident **PipeCarrier**: two workers carry a solid pipe across the street 5–9 tiles ahead every 10 s (`PipeCarrier`). Debug panel can start incidents in free mode. New incident **OrangeSpill** (replaces the SuzukiOranges request): a shopper walks toward the player on the street ahead and drops oranges that roll away (3 Classic / 5 Challenge); hand them back for thanks (+20 each in Challenge). Classic now starts a light obstacle (IncidentData.lightInClassic) at a phase change, 50 %. Built the same day: Bicycle, Truck, SchoolGroup, Mikoshi, Uchimizu, LostTourist (one `StreetObstacle` component, kinds Along / Parked / Zone) and Crow (`CrowThief`: takes an item the current step needs, drops it nearby as a `Pickup`). Oranges and the crow's item are picked up with E. Light in Classic: oranges, school group, uchimizu, mikoshi. Later the same day: obstacles appear and leave out of view, never near level crossings, follow the street network, keep 6 tiles apart; the truck backs up along the street; new light obstacles **BaseballTeam** (running kids) and **TourGroup** (crowd that stops for pictures), so 12 street obstacles in all. **Update:** the old RoadClosed incident is removed; RoadWorks now picks one of 3 spots from
`town_map.py` (`ROAD_WORKS`, placed with Otsukai > Town > Place Road Works). All of Q1–Q5 decided (Q1 yes, Q2 until next phase, Q3 Konbini/Bakery/Cafe, Q4 c = road works,
Q5 knockback + stun OK). **All built** (Rain, RoadWorks, ClosedKonbini/Bakery/Cafe, LooseDog), waiting for the Unity test.
Built differently from the draft: closed doors read `Door.spawnAtTarget` ("<id>/In") instead of a door/sign setup, and
the dog picks its own spawn point (`LooseDog.spawnPoints`) instead of `IncidentTarget.pickOneAtRandom`.

## What exists today

- `IncidentData` (SO): id, duration (real seconds, 0 = until the day ends), start/end toast, challenge weight, min day.
- `IncidentManager` (static): which incidents are active, `Changed` event.
- `IncidentTarget` (scene): shows / hides objects while its incident is active (e.g. a barrier).
- `ChallengeManager` rolls for a new incident every `incidentCheckEvery` (30 s), chance 0.25 + 0.1/day, max 2 at once,
  from its `incidentPool`. Only **Challenge** mode has incidents. Only `RoadClosed` exists.

Today an incident can only switch objects on and off. The four new ones need three small additions, all data-driven.

## Shared additions

| Addition | Where | Used by |
|---|---|---|
| `playerSpeedFactor` (1 = no change) + `counterItemId` (carrying this item cancels it, empty = nothing does) | `IncidentData` | Rain (Umbrella) |
| `closedTargetIds` (errand target ids that cannot be used while active) | `IncidentData` | Closed shop |
| `IncidentTarget.pickOneAtRandom` (show only one random object of `showWhileActive`) | `IncidentTarget` | Loose dog (spawn spot) |

Rules for `closedTargetIds`:
- The incident is **not picked** while an active errand still needs one of those targets (no unfair strikes).
- While it is active, Classic / Challenge do not hand out errands that need a closed target.
- The door of a closed place says "Closed today" instead of "[E] Enter" (door hidden + sign shown through `IncidentTarget`).

A small `IncidentEffects` component on the Player applies the speed factor through the existing
`PlayerMovement.SetSpeedFactor` (the same path StairZone uses, so the slowest factor wins).

## The four incidents

### 1. Rain (雨) — `Rain`
- **Feel:** the town gets grey and slower; carrying an umbrella feels smart.
- **Effect:** player speed × **0.85** unless the bag holds `Umbrella`. Grey tint + rain overlay on the camera
  (`IncidentTarget` → `showWhileActive`, placeholder art first).
- **Duration:** 0 = rest of the day (or until the phase ends, see Q2). Start: "It started to rain." / End: "The rain stopped."
- **Umbrella source:** an `Umbrella` item already exists for `ForgottenUmbrella`. Proposal: an umbrella stand at home
  (ShopItem-style pickup, free).

### 2. Closed shop (臨時休業) — `Closed_<Shop>`
- **Feel:** "oh no, plan B": the player has to go to another shop.
- **Effect:** one asset per shop, `closedTargetIds` = that shop. Proposed first set: `Closed_Konbini`, `Closed_Bakery`,
  `Closed_Cafe`. Supermarket and Pharmacy are left out on purpose (otsukai and Medicine depend on them).
- **Duration:** 90 s. Start: "The konbini is closed for a while." (one text per asset).
- Shopping errands with alternatives (buy eggs at supa **or** konbini) would make this more interesting, but that is a
  bigger change. Not in v1.

### 3. Loose dog (放し飼いの犬) — `LooseDog`
- **Feel:** a small moving obstacle; funny, not scary.
- **Effect:** a dog appears at one of 3 spots (west park, minami-dori, shotengai entrance). It wanders; when the player
  is within **4 tiles** it runs at them (speed **3.5**, player is 5). On touch: player pushed back **1.5 tiles**,
  can't move for **0.75 s**, toast "Woof!". Nothing is lost from the bag.
- **New script:** `LooseDog` (wander inside a radius, chase, knockback). Every number in the Inspector.
- **Duration:** 60 s, then it "goes home" (fades out). Min day: 2.

### 4. Train crossing (踏切) — problem
The railway runs along the **top edge** of the map (y 29–32) and no road crosses it, so a level crossing would never
block the player. See **Q4**.

## Questions for Oput

- **Q1. Classic mode too?** Incidents are Challenge-only today. Proposal: Rain also in Classic (mood only, no slowdown),
  the rest Challenge-only.
- **Q2. Rain length:** rest of the day, or until the next phase (shorter, about 4 in-game hours)?
- **Q3. Closed shops:** Konbini, Bakery, Cafe OK? Others?
- **Q4. Train crossing:** (a) drop it for now, (b) move the railway so a road crosses it (map change: `town_map.py`,
  re-import, ground repaint), or (c) swap it for **road works** (a second RoadClosed-style barrier on another street,
  data only, zero code).
- **Q5. Dog:** is knockback + short stun OK, or only a slowdown while the dog is close?

## Build order after approval

1. Shared additions (`IncidentData` fields, `IncidentTarget.pickOneAtRandom`, `IncidentEffects`, closed-target checks).
2. Rain asset + overlay + umbrella stand. 3. Closed shop assets + door signs. 4. `LooseDog` + asset.
5. en/ja CSV for all new texts. 6. Add the assets to ChallengeManager's `incidentPool`.
