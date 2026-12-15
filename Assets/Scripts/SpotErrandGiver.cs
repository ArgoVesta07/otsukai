using UnityEngine;
using UnityEngine.InputSystem;

// A spot that hands out one errand itself, outside the Classic / Challenge offer rolls (the festival mother asks for
// help finding her child). Shows Marker ("!") while the errand can be given, shouts now and then, and starts the
// errand on E after the offer lines. Works in every mode; once done it waits until the next day.
public class SpotErrandGiver : MonoBehaviour
{
    public ErrandData errand;
    [Tooltip("Giver id of the errand (\"Giver\" steps go back here).")]
    public string giverId = "LostChildParent";
    [GameText] public string giverName = "Mother";
    [Tooltip("Shown while the errand can be given (the \"!\").")]
    public GameObject marker;
    [GameText] public string promptText = "[E] Talk";
    public float radius = 1.2f;
    [GameText] public string[] shoutLines;
    public float shoutEverySeconds = 7f;
    public float shoutRange = 14f;

    bool shown;
    float nextShout;
    int doneDay = -1;
    QuestManager hooked;

    void OnDisable()
    {
        SetShown(false);
        if (hooked != null) hooked.ErrandCompleted -= OnCompleted;
        hooked = null;
    }

    void OnCompleted(ActiveErrand e)
    {
        if (e.data == errand && WorldClock.Instance != null) doneDay = WorldClock.Instance.Day;
    }

    bool Available(QuestManager quest)
    {
        if (errand == null || quest == null) return false;
        if (WorldClock.Instance != null && WorldClock.Instance.Day == doneDay) return false;
        return quest.GetState(errand.errandId) != ErrandState.Active && quest.CanGiveNow(errand);
    }

    void Update()
    {
        QuestManager quest = QuestManager.Instance;
        if (quest != null && hooked != quest)
        {
            if (hooked != null) hooked.ErrandCompleted -= OnCompleted;
            hooked = quest;
            quest.ErrandCompleted += OnCompleted;
        }

        bool available = Available(quest);
        if (marker != null && marker.activeSelf != available) marker.SetActive(available);

        PlayerMovement player = PlayerMovement.Current;
        float dist = player != null ? Vector2.Distance(player.transform.position, transform.position) : float.MaxValue;

        if (available && shoutLines != null && shoutLines.Length > 0 && Time.time >= nextShout)
        {
            nextShout = Time.time + shoutEverySeconds;
            if (dist <= shoutRange)
                SpeechBubble.Show(transform, new[] { shoutLines[Random.Range(0, shoutLines.Length)] }, 2f, null, true);
        }

        bool near = available && dist <= radius && !InteractionState.IsInteracting;
        SetShown(near);
        if (!near) return;

        Keyboard k = Keyboard.current;
        if (k == null || !k.eKey.wasPressedThisFrame || !InteractionState.TryUseInteract(this)) return;

        string[] lines = new string[errand.offerLines != null ? errand.offerLines.Length : 0];
        for (int i = 0; i < lines.Length; i++) lines[i] = Loc.T(errand.offerLines[i]);
        ErrandData data = errand;
        string name = Loc.T(giverName);
        DialogBox.OpenOwn(name, lines, () =>
        {
            quest.ForgetErrand(data.errandId);   // done on an earlier night: StartErrand refuses completed errands
            quest.StartErrand(data, -1f, null, true, giverId, name);
        });
    }

    void SetShown(bool show)
    {
        if (show) InteractionPrompt.Show(promptText, this, transform, 50);
        else if (shown) InteractionPrompt.Hide(this);
        shown = show;
    }
}
