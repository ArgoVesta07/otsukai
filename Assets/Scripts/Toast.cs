using System.Collections.Generic;
using TMPro;
using UnityEngine;

// Short pop-up message on screen ("Saved", "Got Egg", ...). Call Toast.Show("text") from any script.
// Put this on a root canvas (e.g. HudCanvas). Position, size and look live on the UI objects.
// Messages wait their turn, so one never hides another; the same text twice in a row is shown once.
public class Toast : MonoBehaviour
{
    static Toast instance;

    [SerializeField] CanvasGroup group;      // on the toast panel, controls the fade
    [SerializeField] TMP_Text label;
    [SerializeField] float showSeconds = 2f;
    [SerializeField] float fadeSeconds = 0.25f;

    float timeLeft;
    readonly Queue<KeyValuePair<string, float>> waiting = new Queue<KeyValuePair<string, float>>();

    void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);

        if (group != null)
        {
            group.alpha = 0f;
            group.blocksRaycasts = false;
        }
    }

    // Shows a message. seconds <= 0 uses the default duration from the Inspector.
    public static void Show(string text, float seconds = 0f)
    {
        if (instance == null)
        {
            Debug.Log("[Toast] " + text);
            return;
        }

        float time = seconds > 0f ? seconds : instance.showSeconds;
        if (instance.timeLeft > 0f && instance.label.text == text) return;   // already showing
        foreach (KeyValuePair<string, float> m in instance.waiting)
            if (m.Key == text) return;                                       // already waiting
        instance.waiting.Enqueue(new KeyValuePair<string, float>(text, time));
    }

    // Shows a message right away, replacing the one on screen (no queue): for counters like "Orange 2/5"
    public static void ShowNow(string text, float seconds = 0f)
    {
        if (instance == null)
        {
            Debug.Log("[Toast] " + text);
            return;
        }

        instance.label.text = text;
        instance.timeLeft = seconds > 0f ? seconds : instance.showSeconds;
        if (instance.group != null) instance.group.alpha = 1f;
    }

    void Update()
    {
        // Unscaled time so it still works if the game is paused later
        float dt = Time.unscaledDeltaTime;
        if (timeLeft > 0f) timeLeft -= dt;

        // Next message once the last one has faded out (straight away if nothing is showing)
        if (timeLeft <= 0f && (group == null || group.alpha <= 0f) && waiting.Count > 0)
        {
            KeyValuePair<string, float> next = waiting.Dequeue();
            label.text = next.Key;
            timeLeft = next.Value;
        }

        if (group == null) return;

        float target = timeLeft > 0f ? 1f : 0f;
        float speed = fadeSeconds > 0f ? dt / fadeSeconds : 1f;
        group.alpha = Mathf.MoveTowards(group.alpha, target, speed);
    }
}