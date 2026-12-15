using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.InputSystem;

public enum DialogueStyle
{
    Box,      // bottom dialogue box, locks the player
    Bubble    // speech bubble next to the NPC, player can keep moving
}

// What happens once a dialogue has finished. New actions get added at the END of this list.
public enum NpcAction
{
    None,
    StartErrand,        // starts the entry's errand
    CompleteStepHere    // completes the current errand step if it targets this NPC
}

// When a dialogue entry is allowed to play, based on its errand
public enum ErrandCondition
{
    Any,          // ignore the errand
    NotStarted,
    Active,       // any step
    AtStep,       // a specific step (see Step)
    Completed,
    Failed,
    Unavailable   // not part of the current story round
}

// Small talk for one time of day (NPC.smallTalk, FamilyData)
[System.Serializable]
public class PhaseLines
{
    [Tooltip("Phase index in TimeOfDay: 0 Morning, 1 Afternoon, 2 Evening, 3 Night. -1 = any time.")]
    public int phase = -1;
    [GameText] [TextArea(1, 3)] public string[] lines;
}

[System.Serializable]
public class DialogueEntry
{
    public string note;   // free note for yourself, not used by the game

    [Header("When")]
    public ErrandData errand;
    public ErrandCondition condition = ErrandCondition.Any;
    [Tooltip("Only used with AtStep. 0 = first step.")]
    public int step;
    [Tooltip("Only plays if this flag is set. Empty = ignore.")]
    public string requiredFlag;

    [Header("What")]
    public DialogueStyle style = DialogueStyle.Box;
    [GameText] [TextArea(2, 4)] public string[] lines;

    [Header("After")]
    public NpcAction afterDialogue = NpcAction.None;
    [Tooltip("Flag set to 1 after this dialogue. Empty = none.")]
    public string flagToSet;
}

public class NPC : MonoBehaviour
{
    [Header("Name and prompt")]
    [GameText] public string npcName = "NPC";
    [Tooltip("Used by errand steps that target this NPC (e.g. 'Mom').")]
    public string targetId = "NPC";
    [GameText] public string promptText = "[E] Talk";

    [Header("Dialogue: the first entry whose conditions match is used")]
    public DialogueEntry[] dialogues;
    public float secondsPerBubbleLine = 3f;

    [Header("Classic & challenge mode (random errands)")]
    [Tooltip("Can this NPC be picked to give random errands in classic and challenge mode?")]
    [FormerlySerializedAs("givesClassicErrands")] public bool givesErrands = true;

    [Tooltip("Family = gives otsukai (main errands, star). Townsperson = gives requests (side errands, !).")]
    public NpcRole role = NpcRole.Townsperson;

    [Tooltip("NavTarget id the arrow uses while this NPC is in another scene (e.g. \"Home\" for someone inside the house). Empty = none.")]
    public string awayNavId = "";

    [Tooltip("Shown while this NPC has a request to give (e.g. a \"!\" above the head). Hidden otherwise.")]
    public GameObject offerMarker;

    [Tooltip("Shown while this family member has an otsukai for the player (e.g. a star). Empty = use the Offer Marker.")]
    public GameObject otsukaiMarker;

    [Tooltip("Said when giving an errand whose ErrandData has no Offer Lines.")]
    [GameText] [TextArea(2, 4)] public string[] offerLines = { "Could you help me with something?" };

    [Tooltip("Said when the player finishes an errand step here (e.g. brings the item back).")]
    [GameText] [TextArea(2, 4)] public string[] thanksLines = { "Thank you so much!" };

    [Tooltip("Said when the player comes back without the needed item.")]
    [GameText] [TextArea(2, 4)] public string[] needItemLines = { "Hmm, you don't have it yet." };

    [Tooltip("Said in classic mode when there's nothing to do here. Empty = use the normal dialogues above.")]
    [GameText] [TextArea(2, 4)] public string[] classicIdleLines;

    [Tooltip("Classic and challenge: when there is nothing to do, one random line that fits the time of day " +
             "(speech bubble). Comes before Classic Idle Lines. Empty = not used.")]
    public PhaseLines[] smallTalk;

    bool playerNear;
    bool inDialogue;     // bottom box is open (player locked)
    bool bubbleActive;   // speech bubble is showing (player free)
    bool wasQuiet;
    Follower follower;

    // Walking along with the player (Follower): no prompt and no talking, so E reaches the place the player
    // is walking to. Talking works again when the errand's current step is this NPC ("Give the medicine to Mom").
    bool Quiet
    {
        get
        {
            if (follower == null || !follower.IsFollowing) return false;
            QuestManager quest = QuestManager.Instance;
            return quest == null || !quest.IsCurrentTarget(targetId);
        }
    }

    void Awake()
    {
        follower = GetComponent<Follower>();
    }

    void OnEnable()
    {
        if (givesErrands)
            NpcRegistry.Register(targetId, npcName, role, awayNavId);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponent<PlayerMovement>() != null)
        {
            playerNear = true;

            if (!bubbleActive && !Quiet)
                InteractionPrompt.Show(promptText, this, transform, PromptPriority);
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.GetComponent<PlayerMovement>() != null)
        {
            playerNear = false;
            InteractionPrompt.Hide(this);

            if (bubbleActive)
            {
                bubbleActive = false;
                SpeechBubble.Hide();
            }

            // Safety net: player left while the box was open (e.g. teleported)
            if (inDialogue)
            {
                inDialogue = false;
                InteractionState.IsInteracting = false;
                DialogBox.Cancel();
            }
        }
    }

    void Update()
    {
        UpdateOfferMarker();

        // Started or stopped walking along while the player is next to us: hide or bring back the prompt
        bool quiet = Quiet;
        if (quiet != wasQuiet && playerNear && !inDialogue && !bubbleActive)
        {
            if (quiet || InteractionState.IsInteracting) InteractionPrompt.Hide(this);
            else InteractionPrompt.Show(promptText, this, transform, PromptPriority);
        }
        wasQuiet = quiet;

        if (playerNear && !inDialogue && !bubbleActive && !quiet && !InteractionState.IsInteracting)
            InteractionPrompt.Show(promptText, this, transform, PromptPriority);
        else if (playerNear && !inDialogue && !bubbleActive && InteractionState.IsInteracting)
            InteractionPrompt.Hide(this);

        var k = Keyboard.current;
        if (k == null) return;
        if (!k.eKey.wasPressedThisFrame) return;

        // Dialogue input takes the press so nothing else acts on it in the same frame.
        if (inDialogue)
        {
            if (InteractionState.TryUseInteract(this, true))
                DialogBox.Next();
            return;
        }

        if (!playerNear || quiet) return;

        if (bubbleActive)
        {
            if (InteractionState.TryUseInteract(this)) SpeechBubble.Skip();
            return;
        }

        if (InteractionState.IsInteracting) return;
        if (!InteractionState.TryUseInteract(this)) return;

        StartTalk();
    }

    DialogueEntry FindEntry()
    {
        if (dialogues == null) return null;

        foreach (DialogueEntry entry in dialogues)
        {
            if (Matches(entry)) return entry;
        }

        return null;
    }

    bool Matches(DialogueEntry entry)
    {
        if (!string.IsNullOrEmpty(entry.requiredFlag) && !GameFlags.Has(entry.requiredFlag))
            return false;

        if (entry.condition == ErrandCondition.Any) return true;

        QuestManager quest = QuestManager.Instance;
        if (quest == null || entry.errand == null) return false;

        ErrandState state = quest.GetState(entry.errand.errandId);

        switch (entry.condition)
        {
            case ErrandCondition.NotStarted: return state == ErrandState.NotStarted;
            case ErrandCondition.Active:     return state == ErrandState.Active;
            case ErrandCondition.AtStep:     return quest.GetStep(entry.errand.errandId) == entry.step;
            case ErrandCondition.Completed:  return state == ErrandState.Completed;
            case ErrandCondition.Failed:     return state == ErrandState.Failed;
            case ErrandCondition.Unavailable: return state == ErrandState.Unavailable;
            default:                         return false;
        }
    }

    void UpdateOfferMarker()
    {
        bool request = (ClassicManager.IsActive && ClassicManager.Instance.HasOffer(targetId)) ||
                       (ChallengeManager.IsActive && ChallengeManager.Instance.HasOffer(targetId)) ||
                       (QuestManager.Instance != null && QuestManager.Instance.IsCurrentTarget(targetId));   // waiting for the player (delivery)
        bool otsukai = (ClassicManager.IsActive && ClassicManager.Instance.HasOtsukai(targetId)) ||
                       (ChallengeManager.IsActive && ChallengeManager.Instance.HasOtsukai(targetId));

        if (otsukaiMarker != null)
        {
            SetMarker(otsukaiMarker, otsukai);
            SetMarker(offerMarker, request);
        }
        else
        {
            SetMarker(offerMarker, request || otsukai);
        }
    }

    static void SetMarker(GameObject marker, bool show)
    {
        if (marker != null && marker.activeSelf != show) marker.SetActive(show);
    }

    void StartTalk()
    {
        // Finishing an errand step here (any mode, e.g. a debug-started errand in free mode), or taking an errand, comes first
        bool stepWaitsHere = QuestManager.Instance != null && QuestManager.Instance.IsCurrentTarget(targetId);
        if ((ClassicManager.IsActive || ChallengeManager.IsActive || stepWaitsHere) && TryErrandTalk()) return;

        DialogueEntry entry = FindEntry();

        if (entry == null)
        {
            Debug.Log(npcName + " has no dialogue that matches right now.");
            return;
        }

        // Nothing to say: still run the entry's action if it has one
        if (entry.lines == null || entry.lines.Length == 0)
        {
            Finish(entry);
            return;
        }

        Say(entry.lines, entry.style, () => Finish(entry));
    }

    // Classic and challenge mode. Returns true if the talk was handled here.
    bool TryErrandTalk()
    {
        QuestManager quest = QuestManager.Instance;
        if (quest == null) return false;

        // 1. An errand step happens here (e.g. bringing the eggs back)
        ActiveErrand waiting = quest.FindWaitingFor(targetId);
        if (waiting != null)
        {
            if (!quest.HasItemsFor(waiting))
                Say(needItemLines, DialogueStyle.Bubble, null);
            else
                Say(thanksLines, DialogueStyle.Box, () => quest.TryCompleteStep(targetId));
            return true;
        }

        // 2. Classic: this family member has an otsukai. Talking takes it right away.
        ClassicManager classicMode = ClassicManager.IsActive ? ClassicManager.Instance : null;
        if (classicMode != null && classicMode.HasOtsukai(targetId))
        {
            ErrandData otsukai = classicMode.OtsukaiFor(targetId);
            string[] askLines = otsukai.offerLines != null && otsukai.offerLines.Length > 0 ? otsukai.offerLines : offerLines;
            Say(askLines, DialogueStyle.Box, () => classicMode.AcceptOtsukai(targetId));
            return true;
        }

        // 3. Challenge: this NPC has an otsukai or a secret request. Talking takes it right away.
        ChallengeManager challenge = ChallengeManager.IsActive ? ChallengeManager.Instance : null;
        if (challenge != null && challenge.HasOtsukai(targetId))
        {
            ErrandData otsukai = challenge.OtsukaiFor(targetId);
            string[] lines = otsukai != null && otsukai.offerLines != null && otsukai.offerLines.Length > 0
                ? otsukai.offerLines
                : offerLines;
            Say(lines, DialogueStyle.Box, () => challenge.AcceptOtsukai(targetId));
            return true;
        }

        if (challenge != null && challenge.HasOffer(targetId))
        {
            ErrandData challengeOffer = challenge.OfferFor(targetId);
            string[] lines = challengeOffer != null && challengeOffer.offerLines != null && challengeOffer.offerLines.Length > 0
                ? challengeOffer.offerLines
                : offerLines;
            Say(lines, DialogueStyle.Box, () => challenge.AcceptOffer(targetId));
            return true;
        }

        if (challenge != null && challenge.HasLockedOffer(targetId))   // ★ errand first: say so
        {
            Say(challenge.LockedOfferLines, DialogueStyle.Bubble, null);
            return true;
        }

        ClassicManager classic = ClassicManager.IsActive ? ClassicManager.Instance : null;
        if (classic == null) return TrySmallTalk();

        // 4. Classic: this NPC has a request to offer (shown on a card: Accept / Later)
        ErrandData offer = classic.OfferFor(targetId);
        if (offer != null)
        {
            if (!classic.CanTakeMore)
            {
                Toast.Show(classic.TooManyErrandsText);
                return true;
            }

            string[] lines = offer.offerLines != null && offer.offerLines.Length > 0 ? offer.offerLines : offerLines;
            Say(lines, DialogueStyle.Box, () =>
            {
                // Show the offer card; without one in the scene, accept right away
                if (!ErrandOfferPanel.Show(offer, npcName, () => classic.AcceptOffer(targetId)))
                    classic.AcceptOffer(targetId);
            });
            return true;
        }

        // 5. Nothing to do: small talk for the time of day, else the classic idle lines
        if (TrySmallTalk()) return true;
        if (classicIdleLines != null && classicIdleLines.Length > 0)
        {
            Say(classicIdleLines, DialogueStyle.Bubble, null);
            return true;
        }

        return false;
    }

    // One random small-talk line for the current phase (or any time). False if there is none.
    bool TrySmallTalk()
    {
        if (smallTalk == null || smallTalk.Length == 0) return false;

        int phase = WorldClock.Instance != null ? WorldClock.Instance.PhaseIndex : -1;
        System.Collections.Generic.List<string> pool = new System.Collections.Generic.List<string>();
        foreach (PhaseLines p in smallTalk)
        {
            if (p == null || p.lines == null || (p.phase >= 0 && p.phase != phase)) continue;
            foreach (string line in p.lines)
                if (!string.IsNullOrEmpty(line)) pool.Add(line);
        }
        if (pool.Count == 0) return false;

        Say(new[] { pool[Random.Range(0, pool.Count)] }, DialogueStyle.Bubble, null);
        return true;
    }

    // Shows lines in the dialogue box or a speech bubble, then runs 'after'
    void Say(string[] lines, DialogueStyle style, System.Action after)
    {
        if (lines == null || lines.Length == 0)
        {
            after?.Invoke();
            return;
        }

        InteractionPrompt.Hide(this);

        if (style == DialogueStyle.Bubble)
            StartBubble(lines, after);
        else
            StartBox(lines, after);
    }

    void StartBox(string[] lines, System.Action after)
    {
        inDialogue = true;
        InteractionState.IsInteracting = true;   // locks the player's movement

        DialogBox.Open(npcName, lines, () =>
        {
            inDialogue = false;
            InteractionState.IsInteracting = false;

            if (playerNear)
                InteractionPrompt.Show(promptText, this, transform, PromptPriority);

            after?.Invoke();
        });
    }

    void StartBubble(string[] lines, System.Action after)
    {
        bubbleActive = true;   // the player is NOT locked
        InteractionState.Register(this, int.MaxValue, 0f);

        SpeechBubble.Show(transform, lines, secondsPerBubbleLine, () =>
        {
            bubbleActive = false;
            InteractionState.Unregister(this);

            if (playerNear)
                InteractionPrompt.Show(promptText, this, transform, PromptPriority);

            after?.Invoke();
        });
    }

    int PromptPriority
    {
        get
        {
            QuestManager quest = QuestManager.Instance;
            return quest != null && quest.IsCurrentTarget(targetId) ? 100 : 0;
        }
    }

    void OnDisable()
    {
        playerNear = false;
        InteractionPrompt.Hide(this);
    }

    void Finish(DialogueEntry entry)
    {
        if (!string.IsNullOrEmpty(entry.flagToSet))
            GameFlags.Set(entry.flagToSet);

        if (entry.afterDialogue == NpcAction.None) return;

        QuestManager quest = QuestManager.Instance;
        if (quest == null)
        {
            Debug.LogWarning("QuestManager was not found!");
            return;
        }

        switch (entry.afterDialogue)
        {
            case NpcAction.StartErrand:
                quest.StartErrand(entry.errand);
                break;

            case NpcAction.CompleteStepHere:
                quest.TryCompleteStep(targetId);
                break;
        }
    }
}