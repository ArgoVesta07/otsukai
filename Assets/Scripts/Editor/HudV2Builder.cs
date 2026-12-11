using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

// Otsukai > UI > Build HUD v2: the errand card, edge arrow and minimap from the HUD prototype ("A + minimap").
// In "HudCanvas":
// - "ErrandStack" (top right, under the clock): "ErrandPanel", a paper card that grows with its text (kind chip with
//   the giver, step 1/3, the errand text, arrow + distance in meters, time left in the phase), and under it
//   "OthersBox" with the other running errands and the [Q] hint (moved in from ListArea).
// - "EdgeArrow": sits on the screen edge with the distance while the goal is off screen.
// - "Minimap" (bottom right): MinimapHud, hidden inside rooms.
// The clock card gets the same paper look. GameHud is pointed at the new objects; the old ErrandRow and ListArea are
// only switched off. Made once: Rebuild HUD v2 deletes the three pieces (the errand list goes back first) and builds again.
public static class HudV2Builder
{
    const string CanvasName = "HudCanvas";
    const string UndoName = "Build HUD v2";
    const float PanelWidth = 420f;
    static readonly Color Paper = new Color(0.984f, 0.965f, 0.914f);
    static readonly Color Ink = new Color(0.17f, 0.165f, 0.2f);
    static readonly Color Muted = new Color(0.35f, 0.345f, 0.4f);
    static readonly Color Late = new Color(0.54f, 0.23f, 0.18f);
    static readonly Color Gold = new Color(0.94f, 0.76f, 0.29f);
    static readonly Color Amber = new Color(0.55f, 0.36f, 0f);
    static readonly Color Dark = new Color(0.1f, 0.12f, 0.17f, 0.85f);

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
        foreach (string n in new[] { "ErrandStack", "ErrandPanel", "EdgeArrow", "Minimap" })
        {
            RectTransform t = Find(canvas.transform, n);
            if (t != null) Undo.DestroyObjectImmediate(t.gameObject);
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

        var so = new SerializedObject(hud);
        var oldShort = so.FindProperty("errandShortText").objectReferenceValue as TMP_Text;
        var oldRow = so.FindProperty("errandRow").objectReferenceValue as GameObject;
        var oldArrow = so.FindProperty("navArrow").objectReferenceValue as RectTransform;
        Image oldArrowImage = oldArrow != null ? oldArrow.GetComponent<Image>() : null;
        Sprite arrowSprite = oldArrowImage != null ? oldArrowImage.sprite : null;
        Sprite circle = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/Knob.psd");
        TMP_FontAsset font = oldShort != null ? oldShort.font : TMP_Settings.defaultFontAsset;
        float size = oldShort != null ? oldShort.fontSize : 20f;

        // ---- Errand card + other errands
        if (Find(canvas.transform, "ErrandStack") == null)
        {
            RectTransform stack = Make("ErrandStack", canvas.transform, typeof(VerticalLayoutGroup), typeof(ContentSizeFitter));
            stack.anchorMin = stack.anchorMax = stack.pivot = Vector2.one;
            stack.anchoredPosition = new Vector2(-30f, -92f);   // under the clock card
            stack.sizeDelta = new Vector2(PanelWidth, 0f);
            Column(stack.GetComponent<VerticalLayoutGroup>(), 0, 0, 8f);
            stack.GetComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            RectTransform panel = Make("ErrandPanel", stack, typeof(Image), typeof(Outline), typeof(VerticalLayoutGroup));
            Paperize(panel.gameObject);
            Column(panel.GetComponent<VerticalLayoutGroup>(), 16, 12, 6f);

            RectTransform header = Make("Header", panel, typeof(HorizontalLayoutGroup));   // lets the chip hug its text
            var hh = header.GetComponent<HorizontalLayoutGroup>();
            hh.childControlWidth = hh.childControlHeight = true;
            hh.childForceExpandWidth = hh.childForceExpandHeight = false;
            RectTransform chip = Make("KindChip", header, typeof(Image), typeof(HorizontalLayoutGroup));
            chip.GetComponent<Image>().color = Gold;
            var ch = chip.GetComponent<HorizontalLayoutGroup>();
            ch.padding = new RectOffset(10, 10, 3, 3);
            ch.childControlWidth = ch.childControlHeight = true;
            ch.childForceExpandWidth = ch.childForceExpandHeight = false;
            TMP_Text kind = Text("KindText", chip, font, size * 0.75f, Ink);
            kind.textWrappingMode = TextWrappingModes.NoWrap;

            TMP_Text step = Text("StepText", panel, font, size * 0.75f, Muted);
            TMP_Text shortText = Text("ErrandShortText", panel, font, size * 1.1f, Ink);
            TMP_Text detail = Text("ErrandDetailText", panel, font, size, Ink);

            RectTransform navRow = Make("NavRow", panel, typeof(HorizontalLayoutGroup));
            var h = navRow.GetComponent<HorizontalLayoutGroup>();
            h.spacing = 8f;
            h.childAlignment = TextAnchor.MiddleLeft;
            h.childControlWidth = h.childControlHeight = true;
            h.childForceExpandWidth = h.childForceExpandHeight = false;
            RectTransform arrow = Make("NavArrowImage", navRow, typeof(Image), typeof(LayoutElement));
            Image ai = arrow.GetComponent<Image>();
            ai.sprite = arrowSprite;
            ai.color = Ink;
            ai.preserveAspect = true;
            var le = arrow.GetComponent<LayoutElement>();
            le.preferredWidth = le.preferredHeight = 28f;
            TMP_Text distance = Text("DistanceText", navRow, font, size, Ink);
            TMP_Text phaseLeft = Text("PhaseLeftText", panel, font, size * 0.75f, Late);

            RectTransform box = Make("OthersBox", stack, typeof(Image), typeof(VerticalLayoutGroup));
            box.GetComponent<Image>().color = Dark;
            Column(box.GetComponent<VerticalLayoutGroup>(), 14, 8, 4f);
            foreach (string n in new[] { "OtherErrands", "SwitchHint" })
            {
                RectTransform t = Find(canvas.transform, n);
                if (t != null) Undo.SetTransformParent(t, box, UndoName);
            }
            LeftAlignRowPrefab(so.FindProperty("otherErrandRowPrefab").objectReferenceValue as TMP_Text);

            so.FindProperty("errandRow").objectReferenceValue = panel.gameObject;
            so.FindProperty("errandShortText").objectReferenceValue = shortText;
            so.FindProperty("errandDetail").objectReferenceValue = detail.gameObject;
            so.FindProperty("errandDetailText").objectReferenceValue = detail;
            so.FindProperty("navArrow").objectReferenceValue = arrow;
            so.FindProperty("stepText").objectReferenceValue = step;
            so.FindProperty("distanceText").objectReferenceValue = distance;
            so.FindProperty("kindText").objectReferenceValue = kind;
            so.FindProperty("kindChip").objectReferenceValue = chip.GetComponent<Image>();
            so.FindProperty("phaseLeftText").objectReferenceValue = phaseLeft;
            so.FindProperty("otherErrandsBox").objectReferenceValue = box.gameObject;
            so.FindProperty("otsukaiTextColor").colorValue = Amber;   // gold text can't be read on paper

            if (oldRow != null && oldRow.transform.IsChildOf(canvas.transform) && oldRow.name == "ErrandRow")
            { Undo.RecordObject(oldRow, UndoName); oldRow.SetActive(false); }
            RectTransform listArea = Find(canvas.transform, "ListArea");
            if (listArea != null) { Undo.RecordObject(listArea.gameObject, UndoName); listArea.gameObject.SetActive(false); }

            // Clock card in the same paper look
            var timerCard = so.FindProperty("timerCard").objectReferenceValue as GameObject;
            if (timerCard != null) Paperize(timerCard);
            so.FindProperty("timerNormalColor").colorValue = Ink;
            so.FindProperty("timerWarningColor").colorValue = Late;
        }

        // ---- Edge arrow
        if (Find(canvas.transform, "EdgeArrow") == null)
        {
            RectTransform edge = Make("EdgeArrow", canvas.transform, typeof(Image), typeof(Outline));
            edge.anchorMin = edge.anchorMax = Vector2.zero;   // placed in screen pixels by GameHud
            edge.sizeDelta = new Vector2(72f, 72f);
            Paperize(edge.gameObject);
            edge.GetComponent<Image>().sprite = circle;
            RectTransform pointer = Make("Pointer", edge, typeof(Image));
            pointer.sizeDelta = new Vector2(44f, 44f);
            Image p = pointer.GetComponent<Image>();
            p.sprite = arrowSprite;
            p.color = Ink;
            p.preserveAspect = true;
            p.raycastTarget = false;
            RectTransform label = Make("Distance", edge, typeof(Image), typeof(HorizontalLayoutGroup), typeof(ContentSizeFitter));
            label.anchorMin = label.anchorMax = new Vector2(0.5f, 0f);
            label.pivot = new Vector2(0.5f, 1f);
            label.anchoredPosition = new Vector2(0f, -6f);
            label.GetComponent<Image>().color = Ink;
            var lh = label.GetComponent<HorizontalLayoutGroup>();
            lh.padding = new RectOffset(10, 10, 2, 2);
            lh.childControlWidth = lh.childControlHeight = true;
            var lf = label.GetComponent<ContentSizeFitter>();
            lf.horizontalFit = lf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            TMP_Text d = Text("Text", label, font, size * 0.9f, Paper);
            d.textWrappingMode = TextWrappingModes.NoWrap;
            edge.gameObject.SetActive(false);

            so.FindProperty("edgeArrow").objectReferenceValue = edge;
            so.FindProperty("edgeArrowPointer").objectReferenceValue = pointer;
            so.FindProperty("edgeDistanceText").objectReferenceValue = d;
        }

        // ---- Minimap
        if (Find(canvas.transform, "Minimap") == null)
        {
            RectTransform root = Make("Minimap", canvas.transform);
            root.anchorMin = root.anchorMax = root.pivot = new Vector2(1f, 0f);
            root.anchoredPosition = new Vector2(-24f, 24f);
            root.sizeDelta = new Vector2(200f, 200f);
            RectTransform frame = Make("Frame", root, typeof(Image), typeof(Mask));
            Stretch(frame, 0f);
            frame.GetComponent<Image>().sprite = circle;
            frame.GetComponent<Image>().color = Ink;
            RectTransform view = Make("View", frame, typeof(RawImage));
            Stretch(view, 5f);
            view.GetComponent<RawImage>().raycastTarget = false;
            RectTransform player = Make("PlayerDot", frame, typeof(Image));
            player.sizeDelta = new Vector2(12f, 12f);
            player.GetComponent<Image>().sprite = circle;
            player.GetComponent<Image>().color = new Color(0.85f, 0.33f, 0.31f);
            RectTransform pin = Make("Pin", frame, typeof(Image), typeof(Outline));
            pin.sizeDelta = new Vector2(20f, 20f);
            pin.GetComponent<Image>().sprite = circle;
            pin.GetComponent<Image>().color = Gold;
            pin.GetComponent<Outline>().effectColor = Ink;
            pin.GetComponent<Outline>().effectDistance = new Vector2(2f, -2f);

            MinimapHud map = Undo.AddComponent<MinimapHud>(root.gameObject);
            var mso = new SerializedObject(map);
            mso.FindProperty("frame").objectReferenceValue = frame.gameObject;
            mso.FindProperty("view").objectReferenceValue = view.GetComponent<RawImage>();
            mso.FindProperty("pin").objectReferenceValue = pin;
            mso.ApplyModifiedProperties();
        }

        so.ApplyModifiedProperties();
        EditorSceneManager.MarkSceneDirty(canvas.gameObject.scene);
        Debug.Log("HUD v2: ErrandStack, EdgeArrow and Minimap in '" + CanvasName + "'. Old ErrandRow and ListArea switched off.", canvas);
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
        foreach (System.Type c in components) go.AddComponent(c);
        Undo.RegisterCreatedObjectUndo(go, UndoName);
        go.transform.SetParent(parent, false);
        go.layer = parent.gameObject.layer;
        return (RectTransform)go.transform;
    }

    // Cream fill with a thick ink outline (the prototype's paper card)
    static void Paperize(GameObject go)
    {
        Image img = go.GetComponent<Image>();
        if (img != null) { Undo.RecordObject(img, UndoName); img.color = Paper; }
        Outline line = go.GetComponent<Outline>();
        if (line == null) line = Undo.AddComponent<Outline>(go);
        Undo.RecordObject(line, UndoName);
        line.effectColor = Ink;
        line.effectDistance = new Vector2(3f, -3f);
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
