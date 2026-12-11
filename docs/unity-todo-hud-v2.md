# Unity to-do: HUD v2 (prototype B: to-do list, time pill, minimap)

From the HUD prototype canvas, design B. Branch `claude/hud-v2` (on top of `claude/busy-sagan-y02a14`).

1. Open Unity, wait for the compile. **Console: no red errors.**
2. Test Runner → EditMode → Run All: the `HudV2Tests` are green.
3. Otsukai > Localization > Import CSV → `Design/localization/HudV2_v1_ja.csv`.
4. Open `MainScene`, **Otsukai > UI > Rebuild HUD v2** (first time on a fresh scene: Build HUD v2).
   Console: "HUD v2 (B): TimePill, ErrandStack and Minimap …". Old TimerCard, ErrandRow and ListArea are only switched off.
5. Play (classic mode, take an errand):
   - Top centre: chip 朝 / 昼 / 夕方 / 夜 (coloured), the clock, "1日目", the day bar with a white marker.
   - Top left: "やること" with "[Q] 切替". The tracked errand is a card with a gold (おつかい) or blue (頼まれごと) border:
     chip "★ おつかい・お父さんから", arrow + "33 m", "ステップ 1/2", the text, "昼のうちに あと 2:07".
     Other errands one line each, in their kind's colour, with their distance.
   - Bottom right: minimap with a ring, gold pin and "目的地まで 33 m"; hidden inside shops and rooms.
   - Bag button and inventory bottom left, toasts under the time pill, the memo (Tab) dark and sized to its lines.
   - Challenge: the day / score line sits under the time pill.
6. Save the scene, commit + push (Unity adds the `.meta` files of the new scripts).

Tune on the objects: `HudCanvas/TimePill`, `ErrandStack`, `Minimap` (MinimapHud: Radius Meters, Layers).
