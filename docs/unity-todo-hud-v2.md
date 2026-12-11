# Unity to-do: HUD v2 (errand card, edge arrow, minimap)

From the HUD prototype canvas ("A + minimap"). Branch `claude/hud-v2` (on top of `claude/busy-sagan-y02a14`).

1. Open Unity, wait for the compile. **Console: no red errors.**
2. Test Runner → EditMode → Run All: the 5 new `HudV2Tests` are green.
3. Otsukai > Localization > Import CSV → `Design/localization/HudV2_v1_ja.csv` ("{0} m", "Step {0}/{1}").
4. Open `MainScene`, **Otsukai > UI > Rebuild HUD v2** (first time: Build HUD v2). Console: "HUD v2: ErrandStack, EdgeArrow and Minimap …".
   The old `ErrandRow` and `ListArea` are only switched off (turn them back on to compare).
5. Play (classic mode, take an errand):
   - Paper card under the clock (and the clock in the same look): chip "★ おつかい・お父さんから", "Step 1/3", the errand text, arrow + "180 m", "昼のうちに あと 2:07"; other errands in a dark box under it.
   - Walk away from the goal: a round arrow with the distance sits on the screen edge, pointing at it.
   - Bottom right: the minimap with a gold pin toward the goal; it hides inside shops and rooms.
   - With 2+ errands the other errands and "[Q]" show under the card.
6. Save the scene, commit + push (Unity adds the `.meta` files of the new scripts).

Tune on the objects: `HudCanvas/ErrandStack` (width, colours, font sizes), `EdgeArrow`, `Minimap`
(MinimapHud: Radius Meters = how far the map reaches, Layers = what the map camera draws).
