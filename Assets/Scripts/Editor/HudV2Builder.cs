using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

// Otsukai > UI > Build HUD v2: the errand card, edge arrow and minimap from the HUD prototype (canvas "A + minimap").
// In "HudCanvas":
// - "ErrandPanel" (top right, under the clock): a card that grows with its text. Step 1/3, the errand text,
//   arrow + distance in meters, and the other running errands with the [Q] hint (moved in from ListArea).
// - "EdgeArrow": sits on the screen edge with the distance while the goal is off screen.
// - "Minimap" (bottom right): MinimapHud, hidden inside rooms.
// GameHud is pointed at the new objects. The old ErrandRow and ListArea are only switched off, not deleted.
// Made once: run it again and existing pieces are kept (delete one to rebuild it). Fonts and colours are copied
// from the old errand card; restyle on the objects.
public static class HudV2Builder
{
    const string CanvasName = "HudCanvas";
    const string UndoName = "Build HUD v2";
    const float PanelWidth = 420f;
    static readonly Color Gold = new Color(0.94f, 0.76f, 0.29f);
    static readonly Color Ink = new Color(0.11f, 0.12f, 0.16f);

    [MenuItem("Otsukai/UI/Build HUD v2")]
    static void Build()
    {
        GameHud hud = Object.FindAnyObjectByType<GameHud>(FindObjectsInactive.Include);
        Canvas canvas = null;
        foreach (Canvas c in Object.FindObjectsByType<Canvas>(FindObjectsInactive.Include))
            if (c.name == CanvasName) { canvas = c; break; }
        if (hud == null || canvas == null)
        {
            Debug.LogWarning("HUD v2: needs a GameHud and a canvas named '" + CanvasName + "' in the open scene.");
            return;
        }

        var so = new SerializedObject(hud);
        var oldShort = so.FindProperty("errandShortText").objectReferenceValue as TMP_Text;
        var oldRow = so.FindProperty("errandRow").objectReferenceValue as GameObject;
        var oldArrow = so.FindProperty("navArrow").objectReferenceValue as RectTransform;
        Image oldCard = oldShort != null ? oldShort.GetComponentInParent<Image>() : null;
        Image oldArrowImage = oldArrow != null ? oldArrow.GetComponent<Image>() : null;
        Sprite arrowSprite = oldArrowImage != null ? oldArrowImage.sprite : null;
        Sprite circle = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/Knob.psd");
        TMP_FontAsset font = oldShort != null ? oldShort.font : TMP_Settings.defaultFontAsset;
        float size = oldShort != null ? oldShort.fontSize : 20f;
        Color textColor = oldShort != null ? oldShort.color : Color.white;
        Color cardColor = oldCard != null ? oldCard.color : new Color(0.1f, 0.12f, 0.17f, 0.85f);

        // ---- Errand panel
        RectTransform panel = Find(canvas.transform, "ErrandPanel");
        if (panel == null)
        {
            panel = Make("ErrandPanel", canvas.transform, typeof(Image), typeof(VerticalLayoutGroup), typeof(ContentSizeFitter));
            panel.anchorMin = panel.anchorMax = panel.pivot = Vector2.one;
            panel.anchoredPosition = new Vector2(-30f, -90f);   // under the clock card
            panel.sizeDelta = new Vector2(PanelWidth, 0f);
            Image bg = panel.GetComponent<Image>();
            bg.color = cardColor;
            if (oldCard != null) { bg.sprite = oldCard.sprite; bg.type = oldCard.type; }
            var v = panel.GetComponent<VerticalLayoutGroup>();
            v.padding = new RectOffset(16, 16, 12, 12);
            v.spacing = 6f;
            v.childControlWidth = v.childControlHeight = true;
            v.childForceExpandWidth = true;
            v.childForceExpandHeight = false;
            panel.GetComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            TMP_Text step = Text("StepText", panel, font, size * 0.75f, new Color(textColor.r, textColor.g, textColor.b, 0.7f));
            TMP_Text shortText = Text("ErrandShortText", panel, font, size * 1.1f, textColor);
            TMP_Text detail = Text("ErrandDetailText", panel, font, size, textColor);

            RectTransform navRow = Make("NavRow", panel, typeof(HorizontalLayoutGroup));
            var h = navRow.GetComponent<HorizontalLayoutGroup>();
            h.spacing = 8f;
            h.childAlignment = TextAnchor.MiddleLeft;
            h.childControlWidth = h.childControlHeight = true;
            h.childForceExpandWidth = h.childForceExpandHeight = false;
            RectTransform arrow = Make("NavArrowImage", navRow, typeof(Image), typeof(LayoutElement));
            arrow.GetComponent<Image>().sprite = arrowSprite;
            arrow.GetComponent<Image>().color = Gold;
            arrow.GetComponent<Image>().preserveAspect = true;
            var le = arrow.GetComponent<LayoutElement>();
            le.preferredWidth = le.preferredHeight = 30f;
            TMP_Text distance = Text("DistanceText", navRow, font, size, Gold);

            // The other running errands and the [Q] hint move in under the card
            Transform others = Find(canvas.transform, "OtherErrands");
            Transform hint = Find(canvas.transform, "SwitchHint");
            if (others != null) Undo.SetTransformParent(others, panel, UndoName);
            if (hint != null) Undo.SetTransformParent(hint, panel, UndoName);

            so.FindProperty("errandRow").objectReferenceValue = panel.gameObject;
            so.FindProperty("errandShortText").objectReferenceValue = shortText;
            so.FindProperty("errandDetail").objectReferenceValue = detail.gameObject;
            so.FindProperty("errandDetailText").objectReferenceValue = detail;
            so.FindProperty("navArrow").objectReferenceValue = arrow;
            so.FindProperty("stepText").objectReferenceValue = step;
            so.FindProperty("distanceText").objectReferenceValue = distance;

            if (oldRow != null) { Undo.RecordObject(oldRow, UndoName); oldRow.SetActive(false); }
            Transform listArea = Find(canvas.transform, "ListArea");
            if (listArea != null) { Undo.RecordObject(listArea.gameObject, UndoName); listArea.gameObject.SetActive(false); }
        }

        // ---- Edge arrow
        if (Find(canvas.transform, "EdgeArrow") == null)
        {
            RectTransform edge = Make("EdgeArrow", canvas.transform, typeof(Image));
            edge.anchorMin = edge.anchorMax = Vector2.zero;   // placed in screen pixels by GameHud
            edge.sizeDelta = new Vector2(72f, 72f);
            Image ring = edge.GetComponent<Image>();
            ring.sprite = circle;
            ring.color = cardColor;
            ring.raycastTarget = false;
            RectTransform pointer = Make("Pointer", edge, typeof(Image));
            pointer.sizeDelta = new Vector2(44f, 44f);
            Image p = pointer.GetComponent<Image>();
            p.sprite = arrowSprite;
            p.color = Gold;
            p.preserveAspect = true;
            p.raycastTarget = false;
            TMP_Text d = Text("Distance", edge, font, size * 0.9f, textColor);
            RectTransform dr = (RectTransform)d.transform;
            dr.anchorMin = dr.anchorMax = new Vector2(0.5f, 0f);
            dr.pivot = new Vector2(0.5f, 1f);
            dr.anchoredPosition = new Vector2(0f, -4f);
            dr.sizeDelta = new Vector2(140f, size * 1.4f);
            d.alignment = TextAlignmentOptions.Center;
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
            RectTransform pin = Make("Pin", frame, typeof(Image));
            pin.sizeDelta = new Vector2(20f, 20f);
            pin.GetComponent<Image>().sprite = circle;
            pin.GetComponent<Image>().color = Gold;

            MinimapHud map = Undo.AddComponent<MinimapHud>(root.gameObject);
            var mso = new SerializedObject(map);
            mso.FindProperty("frame").objectReferenceValue = frame.gameObject;
            mso.FindProperty("view").objectReferenceValue = view.GetComponent<RawImage>();
            mso.FindProperty("pin").objectReferenceValue = pin;
            mso.ApplyModifiedProperties();
        }

        so.ApplyModifiedProperties();
        EditorSceneManager.MarkSceneDirty(canvas.gameObject.scene);
        Debug.Log("HUD v2: ErrandPanel, EdgeArrow and Minimap in '" + CanvasName + "'. Old ErrandRow and ListArea switched off.", canvas);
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
}
