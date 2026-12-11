using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

// Otsukai > UI > Place Phone: the player's phone (PhoneCall) on the right of "HudCanvas": dark body, light screen
// with "Incoming call", the caller, the line and an [E] hint. Hidden until a call comes. Running it again deletes
// the phone and builds it fresh. Undo works.
public static class PhonePlacer
{
    const string CanvasName = "HudCanvas";
    const string UndoName = "Place phone";
    static readonly Color Body = new Color(0.12f, 0.13f, 0.17f);
    static readonly Color Screen = new Color(0.87f, 0.92f, 0.86f);
    static readonly Color Ink = new Color(0.12f, 0.13f, 0.17f);
    static readonly Color Muted = new Color(0.36f, 0.42f, 0.38f);

    [MenuItem("Otsukai/UI/Place Phone")]
    static void Place()
    {
        Canvas canvas = null;
        foreach (Canvas c in Object.FindObjectsByType<Canvas>(FindObjectsInactive.Include))
            if (c.name == CanvasName) canvas = c;
        if (canvas == null) { Debug.LogWarning("Phone: no canvas named '" + CanvasName + "'."); return; }

        Transform old = canvas.transform.Find("Phone");
        if (old != null) Undo.DestroyObjectImmediate(old.gameObject);

        Sprite round = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd");
        TMP_FontAsset font = TMP_Settings.defaultFontAsset;

        RectTransform root = Make("Phone", canvas.transform);
        root.anchorMin = Vector2.zero; root.anchorMax = Vector2.one; root.offsetMin = root.offsetMax = Vector2.zero;
        root.SetAsLastSibling();   // above the rest of the HUD
        PhoneCall phone = root.gameObject.AddComponent<PhoneCall>();

        RectTransform handset = Make("Handset", root);
        handset.anchorMin = handset.anchorMax = handset.pivot = new Vector2(1f, 0.5f);
        handset.anchoredPosition = new Vector2(-40f, 0f);
        handset.sizeDelta = new Vector2(230f, 380f);
        Panel(handset, round, Body);

        RectTransform screen = Make("Screen", handset);
        screen.anchorMin = Vector2.zero; screen.anchorMax = Vector2.one;
        screen.offsetMin = new Vector2(14f, 56f); screen.offsetMax = new Vector2(-14f, -40f);
        Panel(screen, round, Screen);

        RectTransform button = Make("HomeButton", handset);
        button.anchorMin = button.anchorMax = button.pivot = new Vector2(0.5f, 0f);
        button.anchoredPosition = new Vector2(0f, 14f);
        button.sizeDelta = new Vector2(30f, 30f);
        Panel(button, round, Muted);

        TMP_Text status = Text("Status", screen, font, 15f, Muted, new Vector2(0f, 1f), new Vector2(1f, 1f), -10f, 22f);
        TMP_Text caller = Text("Caller", screen, font, 24f, Ink, new Vector2(0f, 1f), new Vector2(1f, 1f), -34f, 32f);
        caller.fontStyle = FontStyles.Bold;
        TMP_Text line = Text("Line", screen, font, 18f, Ink, new Vector2(0f, 0f), new Vector2(1f, 1f), 0f, 0f);
        line.rectTransform.offsetMin = new Vector2(12f, 30f);
        line.rectTransform.offsetMax = new Vector2(-12f, -76f);
        line.alignment = TextAlignmentOptions.TopLeft;
        TMP_Text hint = Text("Hint", screen, font, 14f, Muted, new Vector2(0f, 0f), new Vector2(1f, 0f), 6f, 22f);
        hint.rectTransform.pivot = new Vector2(0.5f, 0f);
        hint.alignment = TextAlignmentOptions.Right;
        hint.text = "[E] >";   // DotGothic has no ▶

        var so = new SerializedObject(phone);
        so.FindProperty("handset").objectReferenceValue = handset;
        so.FindProperty("callerText").objectReferenceValue = caller;
        so.FindProperty("statusText").objectReferenceValue = status;
        so.FindProperty("bodyText").objectReferenceValue = line;
        so.FindProperty("hiddenDrop").floatValue = 1200f;   // from the middle right, all the way off screen
        so.ApplyModifiedPropertiesWithoutUndo();

        EditorSceneManager.MarkSceneDirty(canvas.gameObject.scene);
        Debug.Log("Phone: placed on the right of " + CanvasName + ".", root);
    }

    static RectTransform Make(string name, Transform parent)
    {
        var go = new GameObject(name, typeof(RectTransform));
        Undo.RegisterCreatedObjectUndo(go, UndoName);
        go.transform.SetParent(parent, false);
        go.layer = parent.gameObject.layer;
        return (RectTransform)go.transform;
    }

    static void Panel(RectTransform rt, Sprite sprite, Color color)
    {
        Image img = rt.gameObject.AddComponent<Image>();
        img.sprite = sprite;
        img.type = Image.Type.Sliced;
        img.color = color;
        img.raycastTarget = false;
    }

    // Text across the screen: anchors from min to max; top (y offset from the anchor) and height for a top row
    static TMP_Text Text(string name, Transform parent, TMP_FontAsset font, float size, Color color,
                         Vector2 min, Vector2 max, float y, float height)
    {
        RectTransform rt = Make(name, parent);
        rt.anchorMin = min; rt.anchorMax = max;
        rt.pivot = new Vector2(0.5f, 1f);
        rt.anchoredPosition = new Vector2(0f, y);
        rt.sizeDelta = new Vector2(-24f, height);
        var t = rt.gameObject.AddComponent<TextMeshProUGUI>();
        t.font = font;
        t.fontSize = size;
        t.color = color;
        t.textWrappingMode = TextWrappingModes.Normal;
        t.alignment = TextAlignmentOptions.Center;
        t.raycastTarget = false;
        return t;
    }
}
