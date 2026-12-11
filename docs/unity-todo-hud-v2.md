# Unity to-do: HUD v2 (prototype B: to-do list, time pill, minimap)

From the HUD prototype canvas, design B. Branch `claude/hud-v2` (on top of `claude/busy-sagan-y02a14`).

1. Open Unity, wait for the compile. **Console: no red errors.**
2. Test Runner → EditMode → Run All: the `HudV2Tests` are green.
3. Otsukai > Localization > Import CSV → `Design/localization/HudV2_v1_ja.csv`.
4. Open `MainScene`, **Otsukai > UI > Rebuild HUD v2** (first time on a fresh scene: Build HUD v2).
   Console: "HUD v2 (B): TimePill, ErrandStack and Minimap …". Old TimerCard, ErrandRow and ListArea are only switched off.
5. Play (classic mode, take an errand):
   - Top centre: chip 朝 / 昼 / 夕方 / 夜 (coloured), the clock, "1日目", the day bar with a white marker.
   - Top right: "やること" with "[Q] 切替" and "[H] ヘルプ". The tracked errand is a card with a gold (おつかい) or blue (頼まれごと) border:
     chip "★ おつかい・お父さんから", arrow + "33 m", "ステップ 1/2", the text, "昼のうちに あと 2:07".
     Other errands under the card, one line each in their kind's colour with their distance.
   - Top left: the memo, open from the start, for the tracked errand: press [Q] and it switches too. Tab hides it.
   - Goal off screen: a round arrow with the distance on the screen edge (between the top boxes and the minimap).
   - Bottom right: round minimap (smooth ring, smoothed map picture), gold pin and "目的地まで 33 m"; hidden inside shops and rooms.
   - Memo dark and sized to its lines; bag button and inventory bottom left; toasts under the time pill.
   - Bottom centre: key guide "[WASD] 移動 [E] 話す・調べる [Q] 切り替え [Tab] メモ [H] ヘルプ [Esc] メニュー"; it fades out while the dialog box is open.
   - Talk to someone: the dialog box is dark, centred at the bottom between the bag button and the minimap, name in a gold chip, the "[E]" hint blinks.
   - Challenge: "スコア / ミス / 頼まれごと 0/2" row inside the time pill; the incident "!" right of the pill.
   - First time in a mode a help window explains it; [H] or a click on the to-do list opens it again.
     (To see it again from the start: delete the PlayerPrefs keys "Otsukai_HelpSeen_*".)
6. Save the scene, commit + push (Unity adds the `.meta` files of the new scripts).

Tune on the objects: `HudCanvas/TimePill`, `ErrandStack`, `Minimap` (MinimapHud: Radius Meters, Layers).
