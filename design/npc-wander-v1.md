# NPC wandering v1 (approved 2026-12-09: all open questions as drafted)

Goal: people move around town by themselves, so the town feels alive, while errands still find them.
Builds on `design/ambient-people-v1.md` (fixed routes, hours, stop for the player).

## 1. Wander network (streets)
- `town_map.py` makes a graph of **points on the street centre lines** (every 4 tiles along each street, plus both
  ends) and **links** between points that see each other in a straight walkable line (≤ 3.6 tiles apart).
  Every **door of an enterable building** gets a point linked to the nearest street point.
- Written to `Design/town-v2/Town_Map_v2_wander.csv` (`Id,X,Y,Door,Links`; `Door` = building Target Id or empty).
- Picture: `design/wander-network-v1.png` (pink = street points and links, blue squares = shop doors).
  Built by `town_map.py` (it fails if the network falls apart): 297 points incl. 24 doors and 8 rest points (benches, fountain).
- Editor tool **Place Wander Network** stores it on a `WanderNetwork` component in the scene (part of Rebuild Town),
  so a layout change only needs the town pipeline again.

## 2. Who wanders how
| Who | How | Area |
|---|---|---|
| **Wanderers** (new ambient people) | random walk on the network: at each point pick a random linked point, never straight back unless it is a dead end | their **favourite area** (a rectangle): 80% of the picks stay inside it, 20% may leave, so people mix |
| **Townspeople** (Suzuki, Tanaka, Kimura, Yamada, Ken) | same as wanderers, slower (1.5 tiles/s), with their own favourite area around their old spot | e.g. Suzuki: shotengai west, Tanaka: station / Naka-dori |
| **Route walkers** (ambient v1) | unchanged: back and forth on a fixed route | — |
| **Standers** (ambient v1) | unchanged | — |
| **Family** (Mom, Grandmother, Dad, Sibling, Pet) | move between a few **home spots** (points inside the house room and the yard), wait 5–15 s at each | the home room + yard only |

- **Shop visits:** when a wanderer reaches a door point, 30% chance it "goes in": hidden for 10–30 s, then comes out
  at the same door and walks on.
- **Pauses:** at any street point, 10% chance to stop for 2–5 s (looking around).
- Speed: wanderers 1.8–2.4 tiles/s (random per person), player 5.

## 3. Blocking (one rule for everything)
Before each step the NPC checks the next half tile with a physics cast against solid colliders (not itself):
- blocked by the **player** → wait; after 3 s still blocked → pick another link (turn around);
- other wandering NPCs do **not** block: they pass through each other (2026-12-09: waiting for each other made
  long queues that never cleared);
- blocked by a **closed crossing barrier** → wait until it opens (the barriers are solid only while closed);
- blocked by **road works** → pick another link.

## 4. Errands win over wandering
- An NPC that is the **target of the active step** (or the giver of a waiting "Giver" step) **stops wandering**
  and stands where it is until the step is done, so the HUD arrow (NavTarget on the NPC) leads to it.
- A townsperson offering a request ("!") keeps wandering but only inside its favourite area.
- **Escort / pick-up errands** (`companionId`, `Follower`): while following, the Follower drives the NPC and
  wandering is off; it may leave the home area. When the errand ends the NPC walks back to its area.
- Family talk, Classic otsukai offers and the Bed logic are not changed.

## 5. Hours and numbers
- Same hours as ambient v1 (`AmbientHours`); a wanderer whose hours end walks to the nearest door and disappears
  there (no popping out in the middle of the street); at the start of its hours it appears at a random door in its area.
- Daytime target: about **35–40 people** in town (16 ambient v1 + 5 townspeople + Neighbor + **~20 new wanderers**).
  Night: 8–10.
- New wanderers by area: station / Naka-dori 5, shotengai 5, Minami-dori + supermarket 3, Kita-dori + plaza 3,
  samurai street / temple / castle 2, riverside 2.

## 6. Data (Inspector-editable)
- `AmbientPeopleData` entries get `mode` (Route / Stand / Wander), `area` (Rect), `speed` range.
- `TownspeopleData` entries get `wander` (on/off) and `area`.
- `FamilyData` entries get `homeSpots` (points) and `wander` (on/off).
- Chances and times (shop visit 30%, pause 10%, waits) are fields on the `WanderNetwork` component.

## 6b. Built (2026-12-09)
- Townspeople: `TownspeopleData.wander / area / speed` (all 5 on); family: `FamilyData.roam` (Mom, Grandmother, Dad).
- Family roam picks random free points inside the room it starts in (straight-line circle cast), not fixed home
  spots: no positions to maintain when rooms move. Sibling and Pet are not in `Family.asset` yet, so they stand still.
- Errand hold: `AmbientPerson.HeldByErrand` = `QuestManager.IsCurrentTarget(npc id)` or `Follower.IsFollowing`.
- Not built: walking back home after an escort (the NPC stays where the escort ended, as before).

## 7. Edge cases
- Player standing in a door: the NPC waits there, then turns around after 3 s.
- Rebuild Town while people are mid-walk: positions reset to their start points (no saved state).
- Save / load: wandering is not saved; NPCs start at random points in their area.
- An NPC hidden inside a shop when it becomes an errand target: it comes out at once and stops.

## 8. Tests (EditMode, pure logic)
- Next-link choice: never straight back unless dead end; area bias stays inside 80% of the time (fixed seed).
- Network load from CSV: links are symmetric, every point reachable.
- Errand stop: target of the active step → wandering off.

## Open questions for Oput
- Q1: Should family members ever leave the house by themselves (e.g. Mom to the konbini in the morning)? Draft: no.
- Q2: Can wanderers walk through the shotengai, parks and the plaza too, or streets only? Draft: streets + shotengai;
  parks and plaza get a few "rest points" (bench, fountain) as extra network points.
- Q3: 20 new wanderers OK?
