using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// The player's phone on the HUD (built by Otsukai > UI > Place Phone): a chat panel on the left. Show() rings it,
// brings it in and shows the caller's lines as chat bubbles: E for the next line. The player can keep walking (Lock
// Player stops them); during the call E belongs to the phone, so NPCs and doors don't react. The memo can hide
// meanwhile. How it comes in, rings, shows a line and goes away are picked under Animation (try them in Play mode).
// Calls that come while one is running wait their turn. Used for errand steps that end by a call and the supa sale.
public class PhoneCall : MonoBehaviour
{
    public enum Enter { SlideFromLeft, SlideUp, Pop, Fade }
    public enum Ring { Buzz, Pulse, Bounce, None }
    public enum Line { Pop, Fade, Typewriter, None }
    public enum Exit { SlideToLeft, SlideDown, Shrink, Fade }

    static PhoneCall instance;

    [SerializeField] RectTransform handset;
    [SerializeField] TMP_Text callerText;
    [SerializeField] TMP_Text statusText;
    [SerializeField] TMP_Text bodyText;            // optional single line (older phones); the bubbles replace it
    [SerializeField] TMP_Text avatarText;          // optional first letter of the caller
    [Tooltip("Chat bubbles, oldest first. The last one shows the newest line.")]
    [SerializeField] TMP_Text[] bubbles;
    [SerializeField] TMP_Text hintText;            // optional "[E] Next 1/3"
    [SerializeField] Color newBubble = new Color(0.96f, 0.95f, 0.925f);
    [SerializeField] Color newBubbleText = new Color(0.106f, 0.118f, 0.165f);
    [SerializeField] Color oldBubble = new Color(0.23f, 0.25f, 0.32f);
    [SerializeField] Color oldBubbleText = new Color(0.79f, 0.77f, 0.72f);

    [GameText] [SerializeField] string ringingText = "Incoming call";
    [GameText] [SerializeField] string talkingText = "On the phone";
    [Tooltip("{0} = line number, {1} = lines in the call")]
    [GameText] [SerializeField] string hintFormat = "[E] Next {0}/{1}";
    [Tooltip("Stop the player during calls (off: they can walk while talking).")]
    [SerializeField] bool lockPlayer;
    [SerializeField] bool hideMemoDuringCall = true;
    [SerializeField] float ringSeconds = 0.9f;

    [Header("Animation")]
    [SerializeField] Enter enterStyle = Enter.SlideFromLeft;
    [SerializeField] Ring ringStyle = Ring.Pulse;   // a soft breath; Buzz shakes like an old phone
    [SerializeField] Line lineStyle = Line.Pop;
    [SerializeField] Exit exitStyle = Exit.SlideToLeft;
    [SerializeField] float slideSeconds = 0.25f;
    [Tooltip("How far from its place the phone starts and ends when it slides (pixels).")]
    [SerializeField] float hiddenDrop = 420f;
    [SerializeField] float lineSeconds = 0.18f;            // Pop and Fade of a new line
    [SerializeField] float typeCharsPerSecond = 30f;       // Typewriter

    class Call { public string caller; public string[] lines; public Action done; }
    readonly Queue<Call> waiting = new Queue<Call>();
    Call call;
    int index;
    float ringLeft, slide, talkSeconds, lineTime;   // slide: 0 hidden .. 1 shown
    Vector2 shownPos;
    CanvasGroup group;
    bool memoWasOpen;

    public static bool IsRinging => instance != null && instance.call != null;

    /// <summary>Rings the phone; caller and lines are translated here. done runs after the last line.
    /// Without a phone on the HUD the lines go to the dialog box.</summary>
    public static void Show(string caller, string[] lines, Action done = null)
    {
        if (lines == null || lines.Length == 0) { done?.Invoke(); return; }
        if (instance == null) { DialogBox.OpenOwn(caller, lines, done); return; }
        instance.waiting.Enqueue(new Call { caller = caller, lines = lines, done = done });
    }

    void Awake()
    {
        instance = this;
        if (handset == null) return;
        shownPos = handset.anchoredPosition;
        group = handset.GetComponent<CanvasGroup>();
        if (group == null) group = handset.gameObject.AddComponent<CanvasGroup>();
        group.blocksRaycasts = false;
        handset.gameObject.SetActive(false);
    }

    void OnDestroy() { if (instance == this) instance = null; }

    void Update()
    {
        if (handset == null) return;
        if (call == null && waiting.Count > 0 && !DialogBox.IsOpen) Begin(waiting.Dequeue());

        float dt = Time.unscaledDeltaTime;
        slide = Mathf.MoveTowards(slide, call != null ? 1f : 0f, dt / Mathf.Max(0.01f, slideSeconds));
        Place(Mathf.SmoothStep(0f, 1f, slide), call != null);
        if (call == null && slide <= 0f && handset.gameObject.activeSelf) handset.gameObject.SetActive(false);
        if (call == null) return;

        if (ringLeft > 0f)
        {
            ringLeft -= dt;
            Shake(Time.unscaledTime);
            if (ringLeft <= 0f) ShowLine();
            return;
        }

        talkSeconds += dt;
        if (statusText != null)
        {
            int s = Mathf.FloorToInt(talkSeconds);
            statusText.text = Loc.T(talkingText) + string.Format(" {0}:{1:00}", s / 60, s % 60);
        }
        lineTime += dt;
        bool typing = AnimateLine();

        var k = Keyboard.current;
        if (k != null && k.eKey.wasPressedThisFrame && InteractionState.TryUseInteract(this, true))
        {
            if (typing) lineTime = 999f;   // first E shows the whole line
            else Next();
        }
    }

    // Shown amount e (0..1) as the chosen way in (coming) or out (going)
    void Place(float e, bool coming)
    {
        Vector2 dir = Vector2.zero;
        float scale = 1f, alpha = 1f;
        if (coming)
        {
            if (enterStyle == Enter.SlideFromLeft) dir = Vector2.left;
            else if (enterStyle == Enter.SlideUp) dir = Vector2.down;
            else if (enterStyle == Enter.Pop) { scale = Mathf.LerpUnclamped(0.7f, 1f, BackOut(e)); alpha = e; }
            else alpha = e;
        }
        else
        {
            if (exitStyle == Exit.SlideToLeft) dir = Vector2.left;
            else if (exitStyle == Exit.SlideDown) dir = Vector2.down;
            else if (exitStyle == Exit.Shrink) { scale = Mathf.Lerp(0.7f, 1f, e); alpha = e; }
            else alpha = e;
        }
        handset.anchoredPosition = shownPos + dir * hiddenDrop * (1f - e);
        handset.localScale = Vector3.one * scale;
        handset.localRotation = Quaternion.identity;
        group.alpha = alpha;
    }

    // Ringing, on top of Place
    void Shake(float t)
    {
        if (ringStyle == Ring.Buzz) handset.localRotation = Quaternion.Euler(0f, 0f, Mathf.Sin(t * 40f) * 2.5f);
        else if (ringStyle == Ring.Pulse) handset.localScale *= 1f + 0.025f * (0.5f - 0.5f * Mathf.Cos(t * 7f));
        else if (ringStyle == Ring.Bounce) handset.anchoredPosition += Vector2.up * Mathf.Abs(Mathf.Sin(t * 12f)) * 10f;
    }

    static float BackOut(float x)   // overshoots a little, then settles
    {
        const float c = 1.70158f;
        float m = x - 1f;
        return 1f + (c + 1f) * m * m * m + c * m * m;
    }

    // The newest line's animation; true while the typewriter is still writing
    bool AnimateLine()
    {
        TMP_Text text = Newest();
        if (text == null) return false;
        Transform box = text.transform.parent != null && bubbles != null && bubbles.Length > 0 ? text.transform.parent : text.transform;
        float k = Mathf.Clamp01(lineTime / Mathf.Max(0.01f, lineSeconds));
        box.localScale = Vector3.one * (lineStyle == Line.Pop ? Mathf.LerpUnclamped(0.85f, 1f, BackOut(k)) : 1f);
        text.alpha = lineStyle == Line.Fade ? k : 1f;
        if (lineStyle != Line.Typewriter) { text.maxVisibleCharacters = 99999; return false; }
        int shown = Mathf.FloorToInt(lineTime * typeCharsPerSecond);
        text.maxVisibleCharacters = shown;
        return shown < text.text.Length;
    }

    TMP_Text Newest()
    {
        if (bubbles != null && bubbles.Length > 0) return bubbles[bubbles.Length - 1];
        return bodyText;
    }

    void Begin(Call c)
    {
        call = c;
        index = 0;
        talkSeconds = 0f;
        ringLeft = ringSeconds;
        if (lockPlayer) InteractionState.IsInteracting = true;
        InteractionState.Register(this, int.MaxValue, 0f);   // E is the phone's until the call ends
        memoWasOpen = hideMemoDuringCall && ShoppingMemo.IsOpen;
        if (memoWasOpen) ShoppingMemo.SetOpen(false);

        handset.gameObject.SetActive(true);
        string caller = Loc.T(c.caller);
        if (callerText != null) callerText.text = caller;
        if (avatarText != null) avatarText.text = Initial(caller);
        if (statusText != null) statusText.text = Loc.T(ringingText);
        if (bodyText != null) bodyText.text = "";
        if (hintText != null) hintText.text = "";
        ShowBubbles(-1);
    }

    void ShowLine()
    {
        lineTime = 0f;
        if (bodyText != null) bodyText.text = Loc.T(call.lines[index]);
        if (hintText != null) hintText.text = Loc.F(hintFormat, index + 1, call.lines.Length);
        ShowBubbles(index);
    }

    // The newest line in the last bubble, the ones before it (dimmed) above it
    void ShowBubbles(int newest)
    {
        if (bubbles == null) return;
        for (int i = 0; i < bubbles.Length; i++)
        {
            TMP_Text b = bubbles[i];
            if (b == null) continue;
            int line = newest - (bubbles.Length - 1 - i);
            bool show = line >= 0;
            GameObject box = b.transform.parent != null ? b.transform.parent.gameObject : b.gameObject;
            if (box.activeSelf != show) box.SetActive(show);
            if (!show) continue;
            bool isNew = line == newest;
            b.text = Loc.T(call.lines[line]);
            b.color = isNew ? newBubbleText : oldBubbleText;
            b.maxVisibleCharacters = 99999;
            box.transform.localScale = Vector3.one;
            Image back = box.GetComponent<Image>();
            if (back != null) back.color = isNew ? newBubble : oldBubble;
        }
    }

    // shortcut: first letter of the name, skipping a leading お (お母さん -> 母); a portrait sprite would be better
    public static string Initial(string name)
    {
        if (string.IsNullOrEmpty(name)) return "";
        int i = name.Length > 1 && name[0] == 'お' ? 1 : 0;
        return name.Substring(i, 1).ToUpperInvariant();
    }

    void Next()
    {
        index++;
        if (index < call.lines.Length) { ShowLine(); return; }
        Action done = call.done;
        call = null;
        if (lockPlayer) InteractionState.IsInteracting = false;
        InteractionState.Unregister(this);
        if (memoWasOpen) ShoppingMemo.SetOpen(true);
        done?.Invoke();
    }
}
