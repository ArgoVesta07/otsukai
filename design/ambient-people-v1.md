# Ambient people v1 (draft, 2026-12-09)

Goal: the town feels lived in. Decor only: no errands, no "!" marker, no NpcRegistry entry, no save data.

## Rules
- **Walkers** go back and forth along a fixed route (list of points), at 2 tiles/s (player: 5). They wait
  1–3 s at each end. When the player stands in their way they stop until the way is clear (no pushing).
- **Standers** stay at one spot, facing a direction; some sit on a bench.
- Talk (E): one short line, picked at random from 1–2 lines (en + ja). Uses the normal SpeechBubble.
- **Hours**: each person has `fromHour` / `toHour` (game clock). Outside those hours they are hidden.
  At night (18:00–6:00) only 3 people stay out.
- Data in one asset `Assets/Data/AmbientPeople.asset` (name, kind, points, hours, tint, lines);
  **Otsukai > Town > Place Ambient People** builds `Ambient People` (rebuilt every run, part of Rebuild Town).
- Sprites: the existing townspeople sprites with another Visual tint (new art in the visual phase).
- Colliders: a small solid circle at the feet, like the other NPCs.

## People (Unity x, y; road centres from `town_map.py`)
| # | Who | Kind | Where | Hours |
|---|---|---|---|---|
| 1 | Office worker | walker | Naka-dori, station crossing ↔ post office (-2,-10.5) ↔ (-24,-10.5) | 7–19 |
| 2 | Mother with shopping bag | walker | Minami-dori, supermarket ↔ laundry (8,-19.5) ↔ (-22,-19.5) | 9–17 |
| 3 | Two schoolkids (one entry, 2 sprites side by side) | walker | Route 180, SD ↔ dagashiya (-12,-29.5) ↔ (5,-29.5) | 7–9, 14–17 |
| 4 | Jogger | walker | riverside path, west ↔ east (-50,-32) ↔ (50,-32), 3 tiles/s | 6–9, 16–19 |
| 5 | Old man walking a dog | walker | riverside path, bridge ↔ park (0,-32) ↔ (-45,-32) | 7–11, 15–18 |
| 6 | Shopper | walker | shotengai, bakery ↔ yaoya (-14,2.5) ↔ (8,2.5) | 10–19 |
| 7 | Student with bag | walker | Kita-dori, library ↔ high school (-26,10.5) ↔ (19,10.5) | 7–9, 15–18 |
| 8 | Tourist with camera | walker | samurai street ↔ castle stairs (-20,25.5) ↔ (30,25.5) | 9–16 |
| 9 | Couple on a bench | stander (sit) | Kita plaza bench (-27.5,15.5) | 10–20 |
| 10 | Grandma resting | stander (sit) | west park bench (-46.5,-15.5) | 8–16 |
| 11 | Man at the vending machine | stander | station vending machine (2.5,-6.5) | 6–22 |
| 12 | Taxi driver | stander | next to the taxis (9,-11.5) | 6–24 |
| 13 | Shopkeeper sweeping | stander | in front of the tea shop (20,1.5) | 8–18 |
| 14 | Farmer | stander | vegetable fields (-49,5) | 6–17 |
| 15 | Hanami group | stander | picnic sheet, riverside park (36,-26) | 10–17 |

Night (18:00–6:00) keeps: 1 (until 19), 11 (vending machine) and 12 (taxi driver).

## Lines (en / ja), short
1. "Late again... the train was full." / 「また遅刻だ…電車が満員で。」
2. "Eggs are cheap at the supermarket today." / 「今日はスーパーで卵が安いのよ。」
3. "Race you to the dagashiya!" / 「駄菓子屋まで競争だ！」
4. "Good morning! Nice day for a run." / 「おはよう！走るのにいい日だね。」
5. "Pochi loves this path." / 「ポチはこの道が好きでね。」
6. "The croquettes at the butcher are the best." / 「肉屋のコロッケが一番だよ。」
7. "Exams next week... I'm not ready." / 「来週テストか…やばい。」
8. "Is this the way to the castle?" / 「お城はこっちですか？」
9. "The fountain is nice in the evening." / 「夕方の噴水、きれいだね。」
10. "My legs need a little rest." / 「ちょっと休憩させてね。」
11. "Hmm, hot or cold coffee..." / 「ホットかアイスか…」
12. "Need a taxi? Just kidding, you're too young." / 「タクシー？…君にはまだ早いか。」
13. "Welcome! We have new tea leaves." / 「いらっしゃい！新茶が入ったよ。」
14. "The radishes are almost ready." / 「大根、もうすぐ収穫だ。」
15. "Want a rice ball? Ha ha." / 「おにぎり、食べる？」

## Open questions for Oput
- Q1: 15 people OK, or fewer/more?
- Q2: Should walkers be blocked by the player (stop and wait), or walk through the player?
- Q3: Any people you want (e.g. a cat on a wall, a postman on a bike)?
