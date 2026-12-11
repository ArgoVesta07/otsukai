using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

// Otsukai > UI > Build HUD v2: the HUD from prototype B (dark see-through panels, light text). In "HudCanvas":
// - "TimePill" (top centre): time-of-day chip, clock, "Day 1" and the day bar with a marker. The old TimerCard is
//   switched off; PeriodText moves under the pill and keeps only the challenge line (day, score).
// - "ErrandStack" (top left): "To do" list. The tracked errand opens as a card with a border in its kind's colour
//   (otsukai gold, request blue): chip with the giver, distance, step 1/3, text, time left in the phase.
//   The other errands follow one line each with their distance, and the [Q] hint sits in the header.
// - "Minimap" (bottom right) with the distance under it; hidden inside rooms.
// The bag button and the inventory move to the bottom left, the toast under the time pill, the memo gets the dark look.
// GameHud is pointed at the new objects; old objects are only switched off. Made once: Rebuild HUD v2 deletes the
// new pieces (the errand list goes back first) and builds again.
public static class HudV2Builder
{
    const string CanvasName = "HudCanvas";
    const string UndoName = "Build HUD v2";
    static readonly Color Panel = new Color(0.094f, 0.106f, 0.149f, 0.88f);
    static readonly Color Light = new Color(0.96f, 0.95f, 0.925f);
    static readonly Color Muted = new Color(0.79f, 0.77f, 0.72f);
    static readonly Color Late = new Color(0.94f, 0.73f, 0.66f);
    static readonly Color Gold = new Color(0.94f, 0.76f, 0.29f);
    static readonly Color Dark = new Color(0.106f, 0.118f, 0.165f);
    static readonly Color Card = new Color(1f, 1f, 1f, 0.08f);
    static readonly Color[] DaySegments =
    {
        new Color(0.96f, 0.85f, 0.55f), new Color(0.61f, 0.83f, 0.94f),
        new Color(0.95f, 0.65f, 0.42f), new Color(0.66f, 0.64f, 0.88f)
    };
    static readonly float[] DayHours = { 5f, 4f, 3f, 6f };   // 6-11, 11-15, 15-18, 18-24

    [MenuItem("Otsukai/UI/Rebuild HUD v2")]
    static void Rebuild()
    {
        Canvas canvas = FindCanvas();
        if (canvas == null) { Debug.LogWarning("HUD v2: no canvas named '" + CanvasName + "'."); return; }
        RectTransform listArea = Find(canvas.transform, "ListArea");
        foreach (string n in new[] { "OtherErrands", "SwitchHint" })
        {
            RectTransform t = Find(canvas.transform, n);
            if (t != null && listArea != null) Undo.SetTransformParent(t, listArea, UndoName);
        }
        foreach (string n in new[] { "ErrandStack", "ErrandPanel", "EdgeArrow", "Minimap", "PhaseChip", "TimePill" })
        {
            RectTransform t = Find(canvas.transform, n);
            while (t != null)
            {
                Undo.DestroyObjectImmediate(t.gameObject);
                t = Find(canvas.transform, n);
            }
        }
        Build();
    }

    [MenuItem("Otsukai/UI/Build HUD v2")]
    static void Build()
    {
        GameHud hud = Object.FindAnyObjectByType<GameHud>(FindObjectsInactive.Include);
        Canvas canvas = FindCanvas();
        if (hud == null || canvas == null)
        {
            Debug.LogWarning("HUD v2: needs a GameHud and a canvas named '" + CanvasName + "' in the open scene.");
            return;
        }
        if (Find(canvas.transform, "ErrandStack") != null)
        {
            Debug.LogWarning("HUD v2 is already built. Use Otsukai > UI > Rebuild HUD v2 to make it again.");
            return;
        }

        var so = new SerializedObject(hud);
        var oldShort = so.FindProperty("errandShortText").objectReferenceValue as TMP_Text;
        var oldArrow = so.FindProperty("navArrow").objectReferenceValue as RectTransform;
        Image oldArrowImage = oldArrow != null ? oldArrow.GetComponent<Image>() : null;
        Sprite arrowSprite = oldArrowImage != null ? oldArrowImage.sprite : null;
        Sprite circle = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/Knob.psd");
        TMP_FontAsset font = oldShort != null ? oldShort.font : TMP_Settings.defaultFontAsset;
        float size = oldShort != null ? oldShort.fontSize : 20f;
        Transform c = canvas.transform;

        // ---- Time pill (top centre)
        RectTransform pill = Make("TimePill", c, typeof(Image), typeof(VerticalLayoutGroup), typeof(ContentSizeFitter));
        pill.anchorMin = pill.anchorMax = pill.pivot = new Vector2(0.5f, 1f);
        pill.anchoredPosition = new Vector2(0f, -16f);
        pill.sizeDelta = new Vector2(330f, 0f);
        pill.GetComponent<Image>().color = Panel;
        Column(pill.GetComponent<VerticalLayoutGroup>(), 18, 10, 8f);
        pill.GetComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;
        RectTransform timeRow = Row("TimeRow", pill, 12f, TextAnchor.MiddleCenter);
        RectTransform chip = Chip("PhaseChip", timeRow, font, size * 0.85f, out TMP_Text chipText);
        TMP_Text clock = Text("TimerText", timeRow, font, size * 1.5f, Light);
        clock.textWrappingMode = TextWrappingModes.NoWrap;
        TMP_Text day = Text("DayText", timeRow, font, size * 0.75f, Muted);
        day.textWrappingMode = TextWrappingModes.NoWrap;
        RectTransform bar = Row("DayBar", pill, 3f, TextAnchor.MiddleLeft);
        var barLayout = bar.GetComponent<HorizontalLayoutGroup>();
        barLayout.childForceExpandWidth = barLayout.childForceExpandHeight = true;
        Undo.AddComponent<LayoutElement>(bar.gameObject).preferredHeight = 8f;
        for (int i = 0; i < DaySegments.Length; i++)
        {
            RectTransform seg = Make("Segment" + i, bar, typeof(Image), typeof(LayoutElement));
            seg.GetComponent<Image>().color = DaySegments[i];
            seg.GetComponent<LayoutElement>().flexibleWidth = DayHours[i];
        }
        RectTransform marker = Make("Marker", bar, typeof(Image), typeof(LayoutElement));
        marker.GetComponent<LayoutElement>().ignoreLayout = true;
        marker.anchorMin = new Vector2(0f, 0f);
        marker.anchorMax = new Vector2(0f, 1f);
        marker.sizeDelta = new Vector2(4f, 8f);
        marker.GetComponent<Image>().color = Color.white;

        so.FindProperty("timerCard").objectReferenceValue = pill.gameObject;
        so.FindProperty("timerText").objectReferenceValue = clock;
        so.FindProperty("phaseChip").objectReferenceValue = chip.GetComponent<Image>();
        so.FindProperty("phaseChipText").objectReferenceValue = chipText;
        so.FindProperty("dayText").objectReferenceValue = day;
        so.FindProperty("dayMarker").objectReferenceValue = marker;
        so.FindProperty("timerNormalColor").colorValue = Light;
        so.FindProperty("timerWarningColor").colorValue = Late;
        so.FindProperty("freeLabelFormat").stringValue = "";
        so.FindProperty("classicLabelFormat").stringValue = "";
        Hide(Find(c, "TimerCard"));
        Place(Find(c, "PeriodText"), new Vector2(0.5f, 1f), new Vector2(0f, -112f));   // challenge line under the pill

        // ---- To-do list (top left)
        RectTransform stack = Make("ErrandStack", c, typeof(Image), typeof(VerticalLayoutGroup), typeof(ContentSizeFitter));
        stack.anchorMin = stack.anchorMax = stack.pivot = new Vector2(0f, 1f);
        stack.anchoredPosition = new Vector2(20f, -20f);
        stack.sizeDelta = new Vector2(380f, 0f);
        stack.GetComponent<Image>().color = Panel;
        Column(stack.GetComponent<VerticalLayoutGroup>(), 14, 12, 10f);
        stack.GetComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;

        RectTransform header = Row("Header", stack, 8f, TextAnchor.MiddleLeft);
        TMP_Text title = Text("Title", header, font, size * 0.75f, Muted);
        title.text = "To do";
        Undo.AddComponent<LocalizeText>(title.gameObject);
        Undo.AddComponent<LayoutElement>(title.gameObject).flexibleWidth = 1f;
        RectTransform hint = Find(c, "SwitchHint");
        if (hint != null) Undo.SetTransformParent(hint, header, UndoName);

        RectTransform panel = Make("ErrandPanel", stack, typeof(Image), typeof(Outline), typeof(VerticalLayoutGroup));
        panel.GetComponent<Image>().color = Card;
        Outline border = panel.GetComponent<Outline>();
        border.effectColor = Gold;
        border.effectDistance = new Vector2(2f, -2f);
        border.useGraphicAlpha = false;   // the card fill is almost clear; the border must not be
        Column(panel.GetComponent<VerticalLayoutGroup>(), 12, 10, 4f);
        RectTransform top = Row("Top", panel, 8f, TextAnchor.MiddleLeft);
        RectTransform kindChip = Chip("KindChip", top, font, size * 0.7f, out TMP_Text kind);
        Undo.AddComponent<LayoutElement>(Make("Space", top).gameObject).flexibleWidth = 1f;
        RectTransform arrow = Make("NavArrowImage", top, typeof(Image), typeof(LayoutElement));
        Image ai = arrow.GetComponent<Image>();
        ai.sprite = arrowSprite;
        ai.color = Light;
        ai.preserveAspect = true;
        var le = arrow.GetComponent<LayoutElement>();
        le.preferredWidth = le.preferredHeight = 22f;
        TMP_Text distance = Text("DistanceText", top, font, size * 0.85f, Light);
        distance.textWrappingMode = TextWrappingModes.NoWrap;
        TMP_Text step = Text("StepText", panel, font, size * 0.7f, Muted);
        TMP_Text shortText = Text("ErrandShortText", panel, font, size, Light);
        TMP_Text detail = Text("ErrandDetailText", panel, font, size * 0.9f, Light);
        TMP_Text phaseLeft = Text("PhaseLeftText", panel, font, size * 0.7f, Late);

        RectTransform others = Make("OthersBox", stack, typeof(VerticalLayoutGroup));
        Column(others.GetComponent<VerticalLayoutGroup>(), 2, 0, 4f);
        RectTransform list = Find(c, "OtherErrands");
        if (list != null) Undo.SetTransformParent(list, others, UndoName);
        LeftAlignRowPrefab(so.FindProperty("otherErrandRowPrefab").objectReferenceValue as TMP_Text);

        so.FindProperty("errandRow").objectReferenceValue = panel.gameObject;
        so.FindProperty("errandShortText").objectReferenceValue = shortText;
        so.FindProperty("errandDetail").objectReferenceValue = detail.gameObject;
        so.FindProperty("errandDetailText").objectReferenceValue = detail;
        so.FindProperty("navArrow").objectReferenceValue = arrow;
        so.FindProperty("stepText").objectReferenceValue = step;
        so.FindProperty("distanceText").objectReferenceValue = distance;
        so.FindProperty("kindText").objectReferenceValue = kind;
        so.FindProperty("kindChip").objectReferenceValue = kindChip.GetComponent<Image>();
        so.FindProperty("errandOutline").objectReferenceValue = border;
        so.FindProperty("phaseLeftText").objectReferenceValue = phaseLeft;
        so.FindProperty("otherErrandsBox").objectReferenceValue = others.gameObject;
        so.FindProperty("colorOtherRowsByKind").boolValue = true;
        so.FindProperty("otsukaiTextColor").colorValue = Gold;
        so.FindProperty("edgeArrow").objectReferenceValue = null;   // B has no edge arrow: the minimap shows the way
        so.FindProperty("edgeArrowPointer").objectReferenceValue = null;
        so.FindProperty("edgeDistanceText").objectReferenceValue = null;
        Hide(Find(c, "ErrandRow"));
        Hide(Find(c, "ListArea"));

        // ---- Things that sat where the list is now
        Place(Find(c, "BagButton"), Vector2.zero, new Vector2(20f, 20f));
        Place(Find(c, "InventoryPanel"), Vector2.zero, new Vector2(20f, 76f));
        Place(Find(c, "ToastPanel"), new Vector2(0.5f, 1f), new Vector2(0f, -150f));
        RestyleMemo(c);

        // ---- Minimap (bottom right)
        RectTransform root = Make("Minimap", c);
        root.anchorMin = root.anchorMax = root.pivot = new Vector2(1f, 0f);
        root.sizeDelta = new Vector2(200f, 200f);
        root.anchoredPosition = new Vector2(-24f, 64f);   // room for the line under the map
        RectTransform body = Make("Body", root);           // hidden inside rooms
        Stretch(body, 0f);
        RectTransform ring = Make("Ring", body, typeof(Image));
        Stretch(ring, 0f);
        ring.GetComponent<Image>().sprite = circle;
        ring.GetComponent<Image>().color = Dark;
        RectTransform frame = Make("Frame", ring, typeof(Image), typeof(Mask));
        Stretch(frame, 5f);
        frame.GetComponent<Image>().sprite = circle;
        frame.GetComponent<Mask>().showMaskGraphic = false;
        RectTransform view = Make("View", frame, typeof(RawImage));
        Stretch(view, 0f);
        view.GetComponent<RawImage>().raycastTarget = false;
        RectTransform dot = Make("PlayerDot", frame, typeof(Image));
        dot.sizeDelta = new Vector2(12f, 12f);
        dot.GetComponent<Image>().sprite = circle;
        dot.GetComponent<Image>().color = new Color(0.85f, 0.33f, 0.31f);
        RectTransform pin = Make("Pin", frame, typeof(Image), typeof(Outline));
        pin.sizeDelta = new Vector2(20f, 20f);
        pin.GetComponent<Image>().sprite = circle;
        pin.GetComponent<Image>().color = Gold;
        pin.GetComponent<Outline>().effectColor = Dark;
        pin.GetComponent<Outline>().effectDistance = new Vector2(2f, -2f);
        TMP_Text mapLabel = Pill("Label", body, font, size * 0.85f);

        MinimapHud map = Undo.AddComponent<MinimapHud>(root.gameObject);
        var mso = new SerializedObject(map);
        mso.FindProperty("frame").objectReferenceValue = body.gameObject;
        mso.FindProperty("label").objectReferenceValue = mapLabel;
        mso.FindProperty("view").objectReferenceValue = view.GetComponent<RawImage>();
        mso.FindProperty("pin").objectReferenceValue = pin;
        mso.ApplyModifiedProperties();

        so.ApplyModifiedProperties();
        EditorSceneManager.MarkSceneDirty(canvas.gameObject.scene);
        Debug.Log("HUD v2 (B): TimePill, ErrandStack and Minimap in '" + CanvasName + "'. Old TimerCard, ErrandRow and ListArea switched off.", canvas);
    }

    static Canvas FindCanvas()
    {
        foreach (Canvas c in Object.FindObjectsByType<Canvas>(FindObjectsInactive.Include))
            if (c.name == CanvasName) return c;
        return null;
    }

    static RectTransform Find(Transform root, string name)
    {
        foreach (Transform t in root.GetComponentsInChildren<Transform>(true))
            if (t.name == name && t != root) return t as RectTransform;
        return null;
    }

    static RectTransform Make(string name, Transform parent, params System.Type[] components)
    {
        var go = new GameObject(name, typeof(RectTransform));
        foreach (System.Type t in components) go.AddComponent(t);
        Undo.RegisterCreatedObjectUndo(go, UndoName);
        go.transform.SetParent(parent, false);
        go.layer = parent.gameObject.layer;
        return (RectTransform)go.transform;
    }

    static void Hide(RectTransform t)
    {
        if (t == null) return;
        Undo.RecordObject(t.gameObject, UndoName);
        t.gameObject.SetActive(false);
    }

    // Moves a panel to an anchor (pivot on the same corner) and offset
    static void Place(RectTransform t, Vector2 anchor, Vector2 offset)
    {
        if (t == null) return;
        Undo.RecordObject(t, UndoName);
        t.anchorMin = t.anchorMax = t.pivot = anchor;
        t.anchoredPosition = offset;
    }

    static void Column(VerticalLayoutGroup v, int padX, int padY, float spacing)
    {
        v.padding = new RectOffset(padX, padX, padY, padY);
        v.spacing = spacing;
        v.childAlignment = TextAnchor.UpperLeft;
        v.childControlWidth = v.childControlHeight = true;
        v.childForceExpandWidth = true;
        v.childForceExpandHeight = false;
    }

    static RectTransform Row(string name, Transform parent, float spacing, TextAnchor align)
    {
        RectTransform row = Make(name, parent, typeof(HorizontalLayoutGroup));
        var h = row.GetComponent<HorizontalLayoutGroup>();
        h.spacing = spacing;
        h.childAlignment = align;
        h.childControlWidth = h.childControlHeight = true;
        h.childForceExpandWidth = h.childForceExpandHeight = false;
        return row;
    }

    static void Stretch(RectTransform rt, float inset)
    {
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = new Vector2(inset, inset);
        rt.offsetMax = new Vector2(-inset, -inset);
    }

    static TMP_Text Text(string name, Transform parent, TMP_FontAsset font, float size, Color color)
    {
        var t = Make(name, parent, typeof(TextMeshProUGUI)).GetComponent<TextMeshProUGUI>();
        t.font = font;
        t.fontSize = size;
        t.color = color;
        t.textWrappingMode = TextWrappingModes.Normal;
        t.raycastTarget = false;
        return t;
    }

    // Coloured chip with dark text; GameHud sets the colour
    static RectTransform Chip(string name, Transform parent, TMP_FontAsset font, float size, out TMP_Text text)
    {
        RectTransform chip = Make(name, parent, typeof(Image), typeof(HorizontalLayoutGroup));
        chip.GetComponent<Image>().color = Gold;
        var h = chip.GetComponent<HorizontalLayoutGroup>();
        h.padding = new RectOffset(10, 10, 2, 2);
        h.childControlWidth = h.childControlHeight = true;
        h.childForceExpandWidth = h.childForceExpandHeight = false;
        text = Text("Text", chip, font, size, Dark);
        text.textWrappingMode = TextWrappingModes.NoWrap;
        return chip;
    }

    // Dark label under the minimap, sized to its text
    static TMP_Text Pill(string name, Transform parent, TMP_FontAsset font, float size)
    {
        RectTransform pill = Make(name, parent, typeof(Image), typeof(HorizontalLayoutGroup), typeof(ContentSizeFitter));
        pill.anchorMin = pill.anchorMax = new Vector2(0.5f, 0f);
        pill.pivot = new Vector2(0.5f, 1f);
        pill.anchoredPosition = new Vector2(0f, -8f);
        pill.GetComponent<Image>().color = Panel;
        var h = pill.GetComponent<HorizontalLayoutGroup>();
        h.padding = new RectOffset(14, 14, 4, 4);
        h.childControlWidth = h.childControlHeight = true;
        var f = pill.GetComponent<ContentSizeFitter>();
        f.horizontalFit = f.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
        TMP_Text t = Text("Text", pill, font, size, Light);
        t.textWrappingMode = TextWrappingModes.NoWrap;
        return t;
    }

    // Shopping memo: dark see-through panel with light text, grows with its lines
    static void RestyleMemo(Transform canvas)
    {
        RectTransform memo = Find(canvas, "ShoppingMemo");
        if (memo == null) return;
        Image img = memo.GetComponent<Image>();
        if (img != null) { Undo.RecordObject(img, UndoName); img.color = Panel; }
        Outline line = memo.GetComponent<Outline>();
        if (line != null) { Undo.RecordObject(line, UndoName); line.enabled = false; }
        Undo.RecordObject(memo, UndoName);
        memo.sizeDelta = new Vector2(380f, memo.sizeDelta.y);
        var v = memo.GetComponent<VerticalLayoutGroup>();
        if (v == null) v = Undo.AddComponent<VerticalLayoutGroup>(memo.gameObject);
        Column(v, 20, 16, 10f);
        var f = memo.GetComponent<ContentSizeFitter>();
        if (f == null) f = Undo.AddComponent<ContentSizeFitter>(memo.gameObject);
        f.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
        foreach (TMP_Text t in memo.GetComponentsInChildren<TMP_Text>(true))
        {
            Undo.RecordObject(t, UndoName);
            t.color = Light;
            t.textWrappingMode = TextWrappingModes.Normal;
        }
    }

    static void LeftAlignRowPrefab(TMP_Text row)
    {
        if (row == null || !PrefabUtility.IsPartOfPrefabAsset(row)) return;
        string path = AssetDatabase.GetAssetPath(row);
        GameObject root = PrefabUtility.LoadPrefabContents(path);
        foreach (TMP_Text t in root.GetComponentsInChildren<TMP_Text>(true)) t.alignment = TextAlignmentOptions.Left;
        PrefabUtility.SaveAsPrefabAsset(root, path);
        PrefabUtility.UnloadPrefabContents(root);
    }
}
