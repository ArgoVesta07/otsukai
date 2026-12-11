using TMPro;
using System.IO;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

// Otsukai > UI > Build HUD v2: the HUD from prototype B (dark see-through panels, light text). In "HudCanvas":
// - "TimePill" (top centre): time-of-day chip, clock, "Day 1", the day bar with a marker and, in challenge, a row with
//   score, misses and the request quota. The old TimerCard is switched off; the incident "!" sits right of the pill.
// - "ErrandStack" (top right): "To do". The tracked errand as a card with a border in its kind's colour (otsukai
//   gold, request blue): chip with the giver, distance, step 1/3, text, time left in the phase; then the other
//   errands one line each with their distance; [Q] and [H] in the header. A click opens "HelpPanel" (explains the
//   mode, also by itself the first time in a mode).
// - "ShoppingMemo" (top left): open from the start and following the tracked errand ([Q] switches it too).
// - "EdgeArrow": on the screen edge with the distance while the goal is off screen (between the top boxes and the minimap).
// - "Minimap" (bottom right, round, smooth circle "Assets/Art/UI/HudCircle.png") with the distance under it;
//   hidden inside rooms.
// The bag button and inventory move to the bottom left, the toast under the pill, and the dialog box gets the same
// dark look, centred at the bottom between them.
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
    static readonly Color Card = new Color(0.17f, 0.19f, 0.25f, 1f);   // opaque: Outline copies the fill, so a clear fill would turn the whole card into the border colour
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
        RectTransform memo = Find(canvas.transform, "ShoppingMemo");
        if (memo != null) Undo.SetTransformParent(memo, canvas.transform, UndoName);
        foreach (string n in new[] { "ErrandStack", "ErrandPanel", "EdgeArrow", "Minimap", "PhaseChip", "TimePill", "HelpPanel", "LeftColumn", "KeyGuide" })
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
        if (arrowSprite == null)   // after Rebuild the new arrow is gone: take the sprite from the old card's arrow
        {
            RectTransform old = Find(canvas.transform, "NavArrowImage");
            if (old != null && old.GetComponent<Image>() != null) arrowSprite = old.GetComponent<Image>().sprite;
        }
        Sprite circle = CircleSprite();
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
        RectTransform challenge = Row("ChallengeRow", pill, 18f, TextAnchor.MiddleCenter);
        TMP_Text score = Text("Score", challenge, font, size * 0.8f, Light);
        TMP_Text strikes = Text("Strikes", challenge, font, size * 0.8f, Light);
        TMP_Text quota = Text("Quota", challenge, font, size * 0.8f, Light);
        foreach (TMP_Text t in new[] { score, strikes, quota }) t.textWrappingMode = TextWrappingModes.NoWrap;
        so.FindProperty("challengeRow").objectReferenceValue = challenge.gameObject;
        so.FindProperty("scoreText").objectReferenceValue = score;
        so.FindProperty("strikesText").objectReferenceValue = strikes;
        so.FindProperty("quotaText").objectReferenceValue = quota;
        so.FindProperty("challengeLabelFormat").stringValue = "";   // the row above replaces the old top-centre line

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

        // ---- Current errand (top right)
        RectTransform stack = Make("ErrandStack", c, typeof(Image), typeof(VerticalLayoutGroup), typeof(ContentSizeFitter));
        stack.anchorMin = stack.anchorMax = stack.pivot = Vector2.one;   // top right, above the minimap: all the way-finding on one side
        stack.anchoredPosition = new Vector2(-20f, -20f);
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
        // Edge arrow (from prototype A): on the screen edge with the distance while the goal is off screen
        RectTransform edge = Make("EdgeArrow", c, typeof(Image));
        edge.anchorMin = edge.anchorMax = Vector2.zero;   // placed in screen pixels by GameHud
        edge.sizeDelta = new Vector2(64f, 64f);
        edge.GetComponent<Image>().sprite = circle;
        edge.GetComponent<Image>().color = Panel;
        edge.GetComponent<Image>().raycastTarget = false;
        RectTransform pointer = Make("Pointer", edge, typeof(Image));
        pointer.sizeDelta = new Vector2(36f, 36f);
        Image pi = pointer.GetComponent<Image>();
        pi.sprite = arrowSprite;
        pi.color = Gold;
        pi.preserveAspect = true;
        pi.raycastTarget = false;
        TMP_Text edgeDistance = Pill("Distance", edge, font, size * 0.8f);
        edge.gameObject.SetActive(false);
        so.FindProperty("edgeArrow").objectReferenceValue = edge;
        so.FindProperty("edgeArrowPointer").objectReferenceValue = pointer;
        so.FindProperty("edgeDistanceText").objectReferenceValue = edgeDistance;
        so.FindProperty("edgeTopMargin").floatValue = 240f;
        so.FindProperty("edgeBottomMargin").floatValue = 320f;
        Hide(Find(c, "ErrandRow"));
        Hide(Find(c, "ListArea"));

        // ---- Things that sat where the list is now
        Place(Find(c, "BagButton"), Vector2.zero, new Vector2(20f, 20f));
        Place(Find(c, "InventoryPanel"), Vector2.zero, new Vector2(20f, 76f));
        Place(Find(c, "ToastPanel"), new Vector2(0.5f, 1f), new Vector2(0f, -170f));
        RestyleMemo(c);
        RestyleDialog(font, size);
        BuildKeyGuide(c, font, size);
        Place(Find(c, "ShoppingMemo"), new Vector2(0f, 1f), new Vector2(20f, -20f));
        ShoppingMemo memo = Object.FindAnyObjectByType<ShoppingMemo>(FindObjectsInactive.Include);
        if (memo != null)
        {
            var mem = new SerializedObject(memo);
            mem.FindProperty("preferOtsukai").boolValue = false;   // follows the tracked errand, so [Q] switches it too
            mem.FindProperty("showOtherSteps").boolValue = true;   // errands without shopping show their steps
            mem.FindProperty("startOpen").boolValue = true;        // always on the left; Tab hides it
            mem.ApplyModifiedProperties();
        }
        RectTransform incident = Find(c, "IncidentCard");
        if (incident != null)
        {
            Undo.SetTransformParent(incident, c, UndoName);
            Place(incident, new Vector2(0.5f, 1f), new Vector2(200f, -20f));   // right of the time pill
        }

        // ---- Help window: first time in each mode, [H], or a click on the to-do list
        RectTransform helpRoot = Make("HelpPanel", c);
        Stretch(helpRoot, 0f);
        RectTransform window = Make("Window", helpRoot, typeof(Image), typeof(VerticalLayoutGroup), typeof(ContentSizeFitter));
        window.anchorMin = window.anchorMax = window.pivot = new Vector2(0.5f, 0.5f);
        window.sizeDelta = new Vector2(640f, 0f);
        window.GetComponent<Image>().color = new Color(Panel.r, Panel.g, Panel.b, 0.96f);
        Column(window.GetComponent<VerticalLayoutGroup>(), 28, 22, 14f);
        window.GetComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;
        TMP_Text helpTitle = Text("Title", window, font, size * 1.3f, Gold);
        TMP_Text helpBody = Text("Body", window, font, size, Light);
        helpBody.lineSpacing = 20f;
        RectTransform close = Make("CloseButton", window, typeof(Image), typeof(Button), typeof(HorizontalLayoutGroup));
        close.GetComponent<Image>().color = Card;
        var ch = close.GetComponent<HorizontalLayoutGroup>();
        ch.padding = new RectOffset(16, 16, 8, 8);
        ch.childAlignment = TextAnchor.MiddleCenter;
        ch.childControlWidth = ch.childControlHeight = true;
        TMP_Text closeText = Text("Text", close, font, size * 0.85f, Light);
        closeText.text = "[H] Close";
        closeText.alignment = TextAlignmentOptions.Center;
        Undo.AddComponent<LocalizeText>(closeText.gameObject);
        HelpPanel help = Undo.AddComponent<HelpPanel>(helpRoot.gameObject);
        var hso = new SerializedObject(help);
        hso.FindProperty("window").objectReferenceValue = window.gameObject;
        hso.FindProperty("titleText").objectReferenceValue = helpTitle;
        hso.FindProperty("bodyText").objectReferenceValue = helpBody;
        hso.ApplyModifiedProperties();
        UnityEventTools.AddPersistentListener(close.GetComponent<Button>().onClick, help.Hide);
        foreach (RectTransform clickable in new[] { stack })
            UnityEventTools.AddPersistentListener(Undo.AddComponent<Button>(clickable.gameObject).onClick, help.Toggle);
        TMP_Text helpHint = Text("HelpHint", header, font, size * 0.7f, Muted);
        helpHint.text = "[H] Help";
        helpHint.textWrappingMode = TextWrappingModes.NoWrap;
        Undo.AddComponent<LocalizeText>(helpHint.gameObject);
        window.gameObject.SetActive(false);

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

    const string CirclePath = "Assets/Art/UI/HudCircle.png";

    // A smooth 256 px circle (soft 1 px edge) for the minimap ring and the edge arrow; Unity's built-in knob is too
    // small and shows steps when scaled up. Made once.
    static Sprite CircleSprite()
    {
        if (!File.Exists(CirclePath))
        {
            Directory.CreateDirectory(Path.GetDirectoryName(CirclePath));
            const int n = 256;
            var tex = new Texture2D(n, n, TextureFormat.RGBA32, false);
            float r = n * 0.5f;
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                {
                    float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(r, r));
                    tex.SetPixel(x, y, new Color(1f, 1f, 1f, Mathf.Clamp01(r - d)));
                }
            File.WriteAllBytes(CirclePath, tex.EncodeToPNG());
            Object.DestroyImmediate(tex);
            AssetDatabase.ImportAsset(CirclePath);
            var importer = (TextureImporter)AssetImporter.GetAtPath(CirclePath);
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.filterMode = FilterMode.Bilinear;
            importer.mipmapEnabled = false;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.SaveAndReimport();
        }
        return AssetDatabase.LoadAssetAtPath<Sprite>(CirclePath);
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
        f.enabled = true;
        foreach (TMP_Text t in memo.GetComponentsInChildren<TMP_Text>(true))
        {
            Undo.RecordObject(t, UndoName);
            t.color = Light;
            t.textWrappingMode = TextWrappingModes.Normal;
        }
    }

    // Bottom centre: what the keys do. Labels are localized (LocalizeText); key names stay as they are.
    static readonly string[,] Keys =
    {
        { "WASD", "Move" }, { "E", "Talk / Check" }, { "Q", "Switch errand" },
        { "Tab", "Memo" }, { "H", "Help" }, { "Esc", "Menu" }
    };

    static void BuildKeyGuide(Transform canvas, TMP_FontAsset font, float size)
    {
        RectTransform bar = Make("KeyGuide", canvas, typeof(Image), typeof(HorizontalLayoutGroup), typeof(ContentSizeFitter), typeof(CanvasGroup));
        bar.anchorMin = bar.anchorMax = bar.pivot = new Vector2(0.5f, 0f);
        bar.anchoredPosition = new Vector2(0f, 20f);
        bar.GetComponent<Image>().color = Panel;
        bar.GetComponent<Image>().raycastTarget = false;
        var h = bar.GetComponent<HorizontalLayoutGroup>();
        h.padding = new RectOffset(14, 14, 6, 6);
        h.spacing = 16f;
        h.childAlignment = TextAnchor.MiddleCenter;
        h.childControlWidth = h.childControlHeight = true;
        h.childForceExpandWidth = h.childForceExpandHeight = false;
        var f = bar.GetComponent<ContentSizeFitter>();
        f.horizontalFit = f.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
        bar.GetComponent<CanvasGroup>().blocksRaycasts = false;

        for (int i = 0; i < Keys.GetLength(0); i++)
        {
            RectTransform item = Row("Key" + Keys[i, 0], bar, 6f, TextAnchor.MiddleLeft);
            RectTransform chip = Make("Key", item, typeof(Image), typeof(HorizontalLayoutGroup));
            chip.GetComponent<Image>().color = Card;
            var ch = chip.GetComponent<HorizontalLayoutGroup>();
            ch.padding = new RectOffset(6, 6, 1, 1);
            ch.childControlWidth = ch.childControlHeight = true;
            TMP_Text key = Text("Text", chip, font, size * 0.7f, Gold);
            key.text = Keys[i, 0];
            key.textWrappingMode = TextWrappingModes.NoWrap;
            TMP_Text label = Text("Label", item, font, size * 0.7f, Light);
            label.text = Keys[i, 1];
            label.textWrappingMode = TextWrappingModes.NoWrap;
            Undo.AddComponent<LocalizeText>(label.gameObject);
        }
        var guide = Undo.AddComponent<KeyGuide>(bar.gameObject);
        var gso = new SerializedObject(guide);
        gso.FindProperty("group").objectReferenceValue = bar.GetComponent<CanvasGroup>();
        gso.ApplyModifiedProperties();
    }

    // Dialog box: dark panel centred at the bottom (clear of the bag button and the minimap), name as a gold chip on
    // its top edge, light text that fills the panel, a blinking "▼ E" hint
    static void RestyleDialog(TMP_FontAsset font, float size)
    {
        DialogBox box = Object.FindAnyObjectByType<DialogBox>(FindObjectsInactive.Include);
        if (box == null) return;
        var dso = new SerializedObject(box);
        var panelGo = dso.FindProperty("panel").objectReferenceValue as GameObject;
        var nameText = dso.FindProperty("nameText").objectReferenceValue as TMP_Text;
        var bodyText = dso.FindProperty("bodyText").objectReferenceValue as TMP_Text;
        if (panelGo == null || nameText == null || bodyText == null) return;

        var panel = (RectTransform)panelGo.transform;
        Undo.RecordObject(panel, UndoName);
        panel.anchorMin = panel.anchorMax = panel.pivot = new Vector2(0.5f, 0f);
        panel.anchoredPosition = new Vector2(0f, 24f);
        panel.sizeDelta = new Vector2(920f, 190f);
        Image bg = panel.GetComponent<Image>();
        if (bg != null) { Undo.RecordObject(bg, UndoName); bg.color = new Color(Panel.r, Panel.g, Panel.b, 0.94f); }
        Outline line = panel.GetComponent<Outline>();
        if (line != null) { Undo.RecordObject(line, UndoName); line.enabled = false; }

        var tag = (RectTransform)nameText.transform.parent;
        Undo.RecordObject(tag, UndoName);
        tag.anchorMin = tag.anchorMax = new Vector2(0f, 1f);
        tag.pivot = new Vector2(0f, 0.5f);
        tag.anchoredPosition = new Vector2(24f, 0f);
        tag.sizeDelta = new Vector2(220f, 44f);
        Image tagBg = tag.GetComponent<Image>();
        if (tagBg != null) { Undo.RecordObject(tagBg, UndoName); tagBg.color = Gold; }
        // The chip grows with the name, so long names never get cut or wrapped
        var tagRow = tag.GetComponent<HorizontalLayoutGroup>();
        if (tagRow == null) tagRow = Undo.AddComponent<HorizontalLayoutGroup>(tag.gameObject);
        tagRow.padding = new RectOffset(14, 14, 4, 4);
        tagRow.childAlignment = TextAnchor.MiddleCenter;
        tagRow.childControlWidth = tagRow.childControlHeight = true;
        tagRow.childForceExpandWidth = tagRow.childForceExpandHeight = false;
        var tagFit = tag.GetComponent<ContentSizeFitter>();
        if (tagFit == null) tagFit = Undo.AddComponent<ContentSizeFitter>(tag.gameObject);
        tagFit.horizontalFit = tagFit.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
        Undo.RecordObject(nameText, UndoName);
        nameText.color = Dark;
        nameText.textWrappingMode = TextWrappingModes.NoWrap;
        nameText.enableAutoSizing = false;

        var body = (RectTransform)bodyText.transform;
        Undo.RecordObject(body, UndoName);
        body.anchorMin = Vector2.zero;
        body.anchorMax = Vector2.one;
        body.offsetMin = new Vector2(28f, 40f);
        body.offsetMax = new Vector2(-28f, -34f);
        Undo.RecordObject(bodyText, UndoName);
        bodyText.color = Light;

        RectTransform hint = Find(panel, "NextHint");
        if (hint != null)
        {
            Undo.RecordObject(hint, UndoName);
            hint.anchorMin = hint.anchorMax = hint.pivot = new Vector2(1f, 0f);
            hint.anchoredPosition = new Vector2(-20f, 10f);
            hint.sizeDelta = new Vector2(220f, 32f);
            TMP_Text t = hint.GetComponent<TMP_Text>();
            if (t != null)
            {
                Undo.RecordObject(t, UndoName);
                t.color = Gold;
                t.fontSize = size * 0.75f;
                t.alignment = TextAlignmentOptions.BottomRight;
                dso.FindProperty("nextHint").objectReferenceValue = t;
                dso.ApplyModifiedProperties();
            }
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
