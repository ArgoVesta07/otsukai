using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

// The player's phone on the HUD (built by Otsukai > UI > Place Phone). Show() rings it, slides it up and shows the
// caller's lines one by one: E for the next line. The player stands still during the call. Calls that come while
// one is running wait their turn. Used for errand steps that end by a call (hospital pick-up) and the supa sale.
public class PhoneCall : MonoBehaviour
{
    static PhoneCall instance;

    [SerializeField] RectTransform handset;
    [SerializeField] TMP_Text callerText;
    [SerializeField] TMP_Text statusText;
    [SerializeField] TMP_Text bodyText;

    [GameText] [SerializeField] string ringingText = "Incoming call";
    [GameText] [SerializeField] string talkingText = "On the phone";
    [SerializeField] float ringSeconds = 0.9f;
    [SerializeField] float slideSeconds = 0.25f;
    [Tooltip("How far below its place the phone hides (pixels).")]
    [SerializeField] float hiddenDrop = 480f;

    class Call { public string caller; public string[] lines; public Action done; }
    readonly Queue<Call> waiting = new Queue<Call>();
    Call call;
    int index;
    float ringLeft, slide;   // slide: 0 hidden .. 1 shown
    Vector2 shownPos;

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
        handset.anchoredPosition = shownPos + Vector2.down * hiddenDrop;
        handset.gameObject.SetActive(false);
    }

    void OnDestroy() { if (instance == this) instance = null; }

    void Update()
    {
        if (handset == null) return;
        if (call == null && waiting.Count > 0 && !DialogBox.IsOpen) Begin(waiting.Dequeue());

        float target = call != null ? 1f : 0f;
        slide = Mathf.MoveTowards(slide, target, Time.unscaledDeltaTime / Mathf.Max(0.01f, slideSeconds));
        handset.anchoredPosition = shownPos + Vector2.down * hiddenDrop * (1f - Mathf.SmoothStep(0f, 1f, slide));
        if (call == null && slide <= 0f && handset.gameObject.activeSelf) handset.gameObject.SetActive(false);
        if (call == null) return;

        if (ringLeft > 0f)
        {
            ringLeft -= Time.unscaledDeltaTime;
            handset.localRotation = Quaternion.Euler(0f, 0f, Mathf.Sin(Time.unscaledTime * 40f) * 4f);   // buzz
            if (ringLeft <= 0f) { handset.localRotation = Quaternion.identity; ShowLine(); }
            return;
        }

        var k = Keyboard.current;
        if (k != null && k.eKey.wasPressedThisFrame && InteractionState.TryUseInteract(this, true)) Next();
    }

    void Begin(Call c)
    {
        call = c;
        index = 0;
        ringLeft = ringSeconds;
        InteractionState.IsInteracting = true;
        handset.gameObject.SetActive(true);
        if (callerText != null) callerText.text = Loc.T(c.caller);
        if (statusText != null) statusText.text = Loc.T(ringingText);
        if (bodyText != null) bodyText.text = "";
    }

    void ShowLine()
    {
        if (statusText != null) statusText.text = Loc.T(talkingText);
        if (bodyText != null) bodyText.text = Loc.T(call.lines[index]);
    }

    void Next()
    {
        index++;
        if (index < call.lines.Length) { ShowLine(); return; }
        Action done = call.done;
        call = null;
        InteractionState.IsInteracting = false;
        done?.Invoke();
    }
}
