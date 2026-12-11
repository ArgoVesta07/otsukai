using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

// Otsukai > UI > Place Phone: the player's phone (PhoneCall) as a slim chat panel on the left side, middle (the
// memo can hide during calls; how it comes in, rings, shows lines and leaves is set on PhoneCall > Animation): round avatar (first letter of the caller), name,
// "On the phone 0:12", the lines as chat bubbles (the newest light, the two before it dimmed) and "[E] Next 1/3".
// Same dark look as HUD v2. Hidden until a call comes. Running it again deletes the phone and builds it fresh.
public static class PhonePlacer
{
    const string CanvasName = "HudCanvas";
    const string UndoName = "Place phone";
    const string CirclePath = "Assets/Art/UI/HudCircle.png";   // made by Build HUD v2
    static readonly Color Body = new Color(0.106f, 0.118f, 0.165f);
    static readonly Color Light = new Color(0.96f, 0.95f, 0.925f);
    static readonly Color Green = new Color(0.56f, 0.82f, 0.54f);
    static readonly Color Gold = new Color(0.94f, 0.76f, 0.29f);
    static readonly Color Avatar = new Color(0.95f, 0.65f, 0.42f);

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
        Sprite circle = AssetDatabase.LoadAssetAtPath<Sprite>(CirclePath);
        if (circle == null) circle = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/Knob.psd");
        TMP_FontAsset font = TMP_Settings.defaultFontAsset;

        RectTransform root = Make("Phone", canvas.transform);
        root.anchorMin = Vector2.zero; root.anchorMax = Vector2.one; root.offsetMin = root.offsetMax = Vector2.zero;
        root.SetAsLastSibling();   // above the rest of the HUD
        PhoneCall phone = root.gameObject.AddComponent<PhoneCall>();

        RectTransform handset = Make("Handset", root);   // the panel; PhoneCall slides it
        handset.anchorMin = handset.anchorMax = handset.pivot = new Vector2(0f, 0.5f);   // left side, middle
        handset.anchoredPosition = new Vector2(20f, -30f);
        handset.sizeDelta = new Vector2(340f, 0f);
        Panel(handset, round, new Color(Body.r, Body.g, Body.b, 0.94f));
        Column(handset, 14, 12, 8f, TextAnchor.UpperLeft);
        handset.gameObject.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;

        RectTransform header = Make("Header", handset);
        var hr = header.gameObject.AddComponent<HorizontalLayoutGroup>();
        hr.spacing = 10f;
        hr.childAlignment = TextAnchor.MiddleLeft;
        hr.childControlWidth = hr.childControlHeight = true;
        hr.childForceExpandWidth = hr.childForceExpandHeight = false;
        RectTransform avatar = Make("Avatar", header);
        Panel(avatar, circle, Avatar).type = Image.Type.Simple;
        var al = avatar.gameObject.AddComponent<LayoutElement>();
        al.preferredWidth = al.preferredHeight = 48f;
        TMP_Text avatarText = Text("Text", avatar, font, 24f, Body);
        Stretch((RectTransform)avatarText.transform);
        RectTransform who = Make("Who", header);
        Column(who, 0, 0, 2f, TextAnchor.MiddleLeft);
        who.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;
        TMP_Text caller = Text("Caller", who, font, 20f, Light);
        caller.alignment = TextAlignmentOptions.Left;
        TMP_Text status = Text("Status", who, font, 13f, Green);
        status.alignment = TextAlignmentOptions.Left;

        var bubbles = new TMP_Text[3];
        for (int i = 0; i < bubbles.Length; i++)
        {
            RectTransform box = Make("Bubble" + i, handset);
            Panel(box, round, Light);
            var h = box.gameObject.AddComponent<HorizontalLayoutGroup>();
            h.padding = new RectOffset(10, 10, 8, 8);
            h.childControlWidth = h.childControlHeight = true;
            h.childForceExpandWidth = true;
            h.childForceExpandHeight = false;
            bubbles[i] = Text("Text", box, font, 16f, Body);
            bubbles[i].alignment = TextAlignmentOptions.TopLeft;
            bubbles[i].lineSpacing = 10f;
            box.gameObject.SetActive(false);
        }

        TMP_Text hint = Text("Hint", handset, font, 13f, Gold);
        hint.alignment = TextAlignmentOptions.Right;

        var so = new SerializedObject(phone);
        so.FindProperty("handset").objectReferenceValue = handset;
        so.FindProperty("callerText").objectReferenceValue = caller;
        so.FindProperty("statusText").objectReferenceValue = status;
        so.FindProperty("avatarText").objectReferenceValue = avatarText;
        so.FindProperty("hintText").objectReferenceValue = hint;
        SerializedProperty list = so.FindProperty("bubbles");
        list.arraySize = bubbles.Length;
        for (int i = 0; i < bubbles.Length; i++) list.GetArrayElementAtIndex(i).objectReferenceValue = bubbles[i];
        so.FindProperty("hiddenDrop").floatValue = 420f;   // the slide styles start this far off their place
        so.ApplyModifiedPropertiesWithoutUndo();

        EditorSceneManager.MarkSceneDirty(canvas.gameObject.scene);
        Debug.Log("Phone: chat panel on the left of " + CanvasName + ".", root);
    }

    static RectTransform Make(string name, Transform parent)
    {
        var go = new GameObject(name, typeof(RectTransform));
        Undo.RegisterCreatedObjectUndo(go, UndoName);
        go.transform.SetParent(parent, false);
        go.layer = parent.gameObject.layer;
        return (RectTransform)go.transform;
    }

    static Image Panel(RectTransform rt, Sprite sprite, Color color)
    {
        Image img = rt.gameObject.AddComponent<Image>();
        img.sprite = sprite;
        img.type = Image.Type.Sliced;
        img.color = color;
        img.raycastTarget = false;
        return img;
    }

    static void Column(RectTransform rt, int padX, int padY, float spacing, TextAnchor align)
    {
        var v = rt.gameObject.AddComponent<VerticalLayoutGroup>();
        v.padding = new RectOffset(padX, padX, padY, padY);
        v.spacing = spacing;
        v.childAlignment = align;
        v.childControlWidth = v.childControlHeight = true;
        v.childForceExpandWidth = true;
        v.childForceExpandHeight = false;
    }

    static void Stretch(RectTransform rt)
    {
        rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
        rt.offsetMin = rt.offsetMax = Vector2.zero;
    }

    static TMP_Text Text(string name, Transform parent, TMP_FontAsset font, float size, Color color)
    {
        var t = Make(name, parent).gameObject.AddComponent<TextMeshProUGUI>();
        t.font = font;
        t.fontSize = size;
        t.color = color;
        t.textWrappingMode = TextWrappingModes.Normal;
        t.alignment = TextAlignmentOptions.Center;
        t.raycastTarget = false;
        return t;
    }
}
