using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// The player's phone on the HUD (built by Otsukai > UI > Place Phone). Show() rings it, slides it in and shows the
// caller's lines as chat bubbles: E for the next line. The player can keep walking (Lock Player stops them); during
// the call E belongs to the phone, so NPCs and doors don't react. The memo hides while the phone is up.
// Calls that come while one is running wait their turn. Used for errand steps that end by a call and the supa sale.
public class PhoneCall : MonoBehaviour
{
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
    [SerializeField] float ringSeconds = 0.9f;
    [SerializeField] float slideSeconds = 0.25f;
    [Tooltip("How far from its place the phone hides (pixels), and which way.")]
    [SerializeField] float hiddenDrop = 480f;
    [SerializeField] Vector2 hideDirection = Vector2.down;

    class Call { public string caller; public string[] lines; public Action done; }
    readonly Queue<Call> waiting = new Queue<Call>();
    Call call;
    int index;
    float ringLeft, slide, talkSeconds;   // slide: 0 hidden .. 1 shown
    Vector2 shownPos;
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
        handset.anchoredPosition = shownPos + hideDirection * hiddenDrop;
        handset.gameObject.SetActive(false);
    }

    void OnDestroy() { if (instance == this) instance = null; }

    void Update()
    {
        if (handset == null) return;
        if (call == null && waiting.Count > 0 && !DialogBox.IsOpen) Begin(waiting.Dequeue());

        float target = call != null ? 1f : 0f;
        slide = Mathf.MoveTowards(slide, target, Time.unscaledDeltaTime / Mathf.Max(0.01f, slideSeconds));
        handset.anchoredPosition = shownPos + hideDirection * hiddenDrop * (1f - Mathf.SmoothStep(0f, 1f, slide));
        if (call == null && slide <= 0f && handset.gameObject.activeSelf) handset.gameObject.SetActive(false);
        if (call == null) return;

        if (ringLeft > 0f)
        {
            ringLeft -= Time.unscaledDeltaTime;
            handset.localRotation = Quaternion.Euler(0f, 0f, Mathf.Sin(Time.unscaledTime * 40f) * 4f);   // buzz
            if (ringLeft <= 0f) { handset.localRotation = Quaternion.identity; ShowLine(); }
            return;
        }

        talkSeconds += Time.unscaledDeltaTime;
        if (statusText != null)
        {
            int s = Mathf.FloorToInt(talkSeconds);
            statusText.text = Loc.T(talkingText) + string.Format(" {0}:{1:00}", s / 60, s % 60);
        }

        var k = Keyboard.current;
        if (k != null && k.eKey.wasPressedThisFrame && InteractionState.TryUseInteract(this, true)) Next();
    }

    void Begin(Call c)
    {
        call = c;
        index = 0;
        talkSeconds = 0f;
        ringLeft = ringSeconds;
        if (lockPlayer) InteractionState.IsInteracting = true;
        InteractionState.Register(this, int.MaxValue, 0f);   // E is the phone's until the call ends
        memoWasOpen = ShoppingMemo.IsOpen;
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
