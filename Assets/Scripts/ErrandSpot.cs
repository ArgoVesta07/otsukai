using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

// A place the player can interact with to complete an errand step (shelf, mailbox, counter, ...).
// Needs a Collider2D with Is Trigger ticked. Which errand uses it is set in the ErrandData asset.
// When no errand needs it, it can still show its name ("Postbox") and say something when E is pressed.
public class ErrandSpot : MonoBehaviour
{
    [Tooltip("Must match the Target Id of the errand step that uses this spot.")]
    public string targetId = "EggShelf";

    [GameText] public string promptText = "[E] Interact";

    [Tooltip("Ticked = the [E] prompt only shows when an active errand needs this spot.")]
    public bool onlyWhenNeeded = true;

    [Header("When no errand needs this spot")]
    [Tooltip("Name shown near the object, e.g. \"Postbox\". Empty = show nothing.")]
    [GameText] public string idleLabel = "";

    [Tooltip("Said in a speech bubble when E is pressed. Empty = E does nothing.")]
    [GameText] [TextArea(2, 4)] public string[] inspectLines;

    public float secondsPerInspectLine = 2.5f;

    [Tooltip("Shown only while an errand step needs this spot (e.g. the lost wallet on the ground), hidden " +
             "otherwise. Empty = none.")]
    public GameObject visualWhileNeeded;

    [Tooltip("Said now and then over that visual while it shows and the player is near, so it can be found " +
             "(e.g. a lost child crying). Empty = silent.")]
    [GameText] public string[] callLines;
    public float callEverySeconds = 5f;
    [Tooltip("Tiles: the call is heard within this distance.")]
    public float callRange = 12f;
    float nextCall;

    [Header("Register (counter of a shop with shelves)")]
    [Tooltip("Shown while the player carries unpaid items from this shop.")]
    [GameText] public string payText = "[E] Pay";
    [Tooltip("Said by the cashier after paying.")]
    [GameText] public string[] payThanksLines = { "Thank you very much!" };
    [Tooltip("Who says the thanks (the cashier behind the counter). Empty = this spot.")]
    public Transform cashier;

    [Header("Staff (counter of a room; Build Interiors fills these from the Interior Plan)")]
    [GameText] public string staffName;
    [Tooltip("Said first when the player uses this counter (errand step or paying).")]
    [GameText] public string[] staffGreeting;
    [Tooltip("Said on E when nothing needs this counter.")]
    [GameText] public string[] staffIdleLines;
    [GameText] public string talkText = "[E] Talk";

    [Header("Queue (incident with Queue Target Ids)")]
    [Tooltip("Shown while the player waits in line here. {0} = seconds left.")]
    [GameText] public string queueText = "Waiting in line... {0}";

    bool playerNear;
    float queueLeft = -1f;   // < 0 = not waiting in line

    bool HasInspectLines => inspectLines != null && inspectLines.Length > 0;
    bool HasStaffTalk => !string.IsNullOrEmpty(staffName) && staffIdleLines != null && staffIdleLines.Length > 0;

    static readonly List<ErrandSpot> all = new List<ErrandSpot>();

    void OnEnable() { all.Add(this); }

    /// <summary>The counter of a shop: its errand spot inside a room (null = none, so shelves there are free).</summary>
    public static ErrandSpot CounterOf(string shopId)
    {
        if (string.IsNullOrEmpty(shopId)) return null;
        foreach (ErrandSpot spot in all)
            if (spot.targetId == shopId && RoomArea.At(spot.transform.position) != null) return spot;
        return null;
    }

    // Unpaid items from this shop in the bag, so this counter works as the register
    bool HasUnpaid
    {
        get
        {
            QuestManager quest = QuestManager.Instance;
            return quest != null && quest.Inventory != null && quest.Inventory.UnpaidIn(targetId) > 0 &&
                   CounterOf(targetId) == this;
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponent<PlayerMovement>() != null)
            playerNear = true;
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.GetComponent<PlayerMovement>() != null)
        {
            playerNear = false;
            queueLeft = -1f;   // left the line: start again next time
            SetPrompt(null, false, 0);
        }
    }

    void OnDisable()
    {
        all.Remove(this);
        playerNear = false;
        queueLeft = -1f;
        SetPrompt(null, false, 0);
    }

    void Update()
    {
        bool hasCalls = callLines != null && callLines.Length > 0;
        if (visualWhileNeeded != null || hasCalls)
        {
            bool show = IsCurrentErrandTarget;
            if (visualWhileNeeded != null && visualWhileNeeded.activeSelf != show) visualWhileNeeded.SetActive(show);
            if (show && hasCalls && Time.time >= nextCall)
            {
                nextCall = Time.time + callEverySeconds;
                PlayerMovement player = PlayerMovement.Current;
                Transform speaker = visualWhileNeeded != null ? visualWhileNeeded.transform : transform;
                if (player != null && Vector2.Distance(player.transform.position, transform.position) <= callRange)
                    SpeechBubble.Show(speaker, new[] { callLines[Random.Range(0, callLines.Length)] }, 2f, null, true);
            }
        }

        if (!playerNear) return;

        bool busy = InteractionState.IsInteracting;
        bool pay = HasUnpaid;
        bool needed = CanUse() || pay;

        if (queueLeft >= 0f)
        {
            if (!needed) { queueLeft = -1f; SetPrompt(null, false, 0); return; }
            queueLeft -= Time.deltaTime;
            if (queueLeft > 0f) { SetPrompt(Loc.F(queueText, Mathf.CeilToInt(queueLeft)), false, 100); return; }
            queueLeft = -1f;
            Serve(pay);
            return;
        }

        int promptPriority = IsCurrentErrandTarget || pay ? 100 : 0;
        if (busy) SetPrompt(null, false, 0);
        else if (needed) SetPrompt(pay ? payText : promptText, false, promptPriority);
        else if (HasStaffTalk) SetPrompt(talkText, false, 0);
        else SetPrompt(idleLabel, true, 0);

        var k = Keyboard.current;
        if (k == null || !k.eKey.wasPressedThisFrame) return;
        // Only take the press when this spot does something, so a ShopItem on the same shelf still gets it
        if (busy || (!needed && !HasInspectLines && !HasStaffTalk) || !InteractionState.TryUseInteract(this)) return;

        if (needed)
        {
            float wait = IncidentManager.QueueSeconds(targetId);
            if (wait > 0f) queueLeft = wait;   // busy counter: stand here until the line moves
            else Serve(pay);
        }
        else if (HasStaffTalk)
        {
            DialogBox.OpenOwn(staffName, staffIdleLines);
        }
        else if (HasInspectLines)
        {
            SpeechBubble.Show(transform, inspectLines, secondsPerInspectLine);
        }
    }

    // The staff greets the player first (if there is someone at this counter), then the counter does its job
    void Serve(bool pay)
    {
        if (!string.IsNullOrEmpty(staffName) && staffGreeting != null && staffGreeting.Length > 0)
            DialogBox.OpenOwn(staffName, staffGreeting, () => Act(pay));
        else
            Act(pay);
    }

    // Pays for the shop's items first (register), then finishes the errand step waiting here, if any
    void Act(bool pay)
    {
        if (pay)
        {
            QuestManager.Instance.Inventory.PayAll(targetId);
            if (payThanksLines != null && payThanksLines.Length > 0)
                SpeechBubble.Show(cashier != null ? cashier : transform, payThanksLines, secondsPerInspectLine);
        }
        if (CanUse()) CompleteStep();
    }

    void CompleteStep()
    {
        QuestManager quest = QuestManager.Instance;
        if (quest == null)
        {
            Debug.LogWarning("QuestManager was not found!");
            return;
        }

        if (!quest.TryCompleteStep(targetId))
            Debug.Log(targetId + ": nothing to do here right now.");
    }

    bool CanUse()
    {
        if (!onlyWhenNeeded) return true;

        QuestManager quest = QuestManager.Instance;
        return quest != null && quest.IsCurrentTarget(targetId);
    }

    bool IsCurrentErrandTarget
    {
        get
        {
            QuestManager quest = QuestManager.Instance;
            return quest != null && quest.IsCurrentTarget(targetId);
        }
    }

    // Updates this spot's prompt candidate without affecting nearby interactables.
    void SetPrompt(string text, bool asLabel, int priority)
    {
        if (string.IsNullOrEmpty(text)) text = null;

        if (text == null)
        {
            InteractionPrompt.Hide(this);
        }
        else if (asLabel)
        {
            InteractionPrompt.ShowLabel(text, this, transform, priority);
        }
        else
        {
            InteractionPrompt.Show(text, this, transform, priority);
        }
    }
}
