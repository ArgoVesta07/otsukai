using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// Top-right HUD: timer card, navigation arrow + errand card, incident "!" card.
// Layout, colors and sizes live on the UI objects; this script only fills them in.
// The errand text and arrow target come from the tracked errand's current step (ErrandData asset).
// The timer shows the story round time when a round is running, otherwise the errand's own timer.
// In challenge mode it shows the clock, and the other running errands are listed under the card.
[DefaultExecutionOrder(100)]   // runs after the player and camera have moved
public class GameHud : MonoBehaviour
{
    static GameHud instance;

    [Header("Timer")]
    [SerializeField] GameObject timerCard;
    [SerializeField] TMP_Text timerText;
    [SerializeField] Color timerNormalColor = Color.white;
    [SerializeField] Color timerWarningColor = new Color(1f, 0.55f, 0.45f);
    [SerializeField] float warningSeconds = 30f;
    [SerializeField] TMP_Text periodText;   // optional "Day 1 · Morning" label
    [SerializeField] TMP_Text phaseChipText;   // optional time-of-day chip in the clock card
    [SerializeField] Image phaseChip;
    [Tooltip("Chip colour per time of day, in TimeOfDay phase order (morning, afternoon, evening, night).")]
    [SerializeField] TMP_Text dayText;          // optional "Day 1" next to the clock
    [GameText] [SerializeField] string dayFormat = "Day {0}";
    [Tooltip("Marker on the day bar: its anchors move from the left (6:00) to the right (24:00).")]
    [SerializeField] RectTransform dayMarker;
    [SerializeField] Color[] phaseChipColors =
    {
        new Color(0.96f, 0.85f, 0.55f), new Color(0.61f, 0.83f, 0.94f),
        new Color(0.95f, 0.65f, 0.42f), new Color(0.66f, 0.64f, 0.88f)
    };

    [Header("Errand")]
    [SerializeField] GameObject errandRow;
    [SerializeField] TMP_Text errandShortText;
    [SerializeField] GameObject errandDetail;      // the detail text object, hidden when collapsed
    [SerializeField] TMP_Text errandDetailText;
    [SerializeField] float autoCollapseSeconds = 1f;   // 0 = stays open until toggled again
    [Tooltip("The errand card grows and shrinks back when a new errand or step shows (seconds, 0 = off).")]
    [SerializeField] float pulseSeconds = 0.5f;
    [SerializeField] float pulseScale = 1.15f;

    [Header("Other errands (when more than one is running)")]
    [SerializeField] Transform otherErrandsParent;     // rows are created under this
    [SerializeField] TMP_Text otherErrandRowPrefab;    // one line of text per errand
    [SerializeField] GameObject otherErrandsBox;       // optional box around the list, hidden while it is empty
    [SerializeField] bool colorOtherRowsByKind;         // otsukai rows in the otsukai colour, requests in theirs
    [SerializeField] GameObject switchHint;            // optional "[Q] Switch", shown when 2+ errands run
    [SerializeField] Key switchKey = Key.Q;
    [Tooltip("Key that expands the errand card. None = only by clicking the card (Tab opens the shopping memo).")]
    [SerializeField] Key detailKey = Key.None;

    [Header("Otsukai (main errand)")]
    [Tooltip("Put in front of otsukai on the HUD (e.g. a star). Empty = nothing.")]
    [SerializeField] string otsukaiPrefix = "\u2605 ";
    [SerializeField] Color otsukaiTextColor = new Color(1f, 0.85f, 0.3f);

    [Header("Free mode")]
    [Tooltip("{0} = time of day (Morning...)")]
    [GameText] [SerializeField] string freeLabelFormat = "{0}";
    [Tooltip("Card text in free mode when there is nothing to do; the arrow points at the closest mode board. " +
             "Empty = no card and no arrow.")]
    [GameText] [SerializeField] string pickModeText = "Pick a mode at the board";
    [Tooltip("NavTarget id of the mode boards (ModeSelectPoint).")]
    [SerializeField] string modeBoardNavId = "ModeBoard";

    [Header("Classic mode")]
    [Tooltip("{0} = time of day (Morning...), {1} = errands done")]
    [GameText] [SerializeField] string classicLabelFormat = "{0}";

    [Header("Challenge mode")]
    [Tooltip("{0} = day, {1} = score, {2} = strikes, {3} = strikes allowed, {4} = time of day, " +
             "{5} = requests done this phase, {6} = request quota this phase")]
    [GameText] [SerializeField] string challengeLabelFormat = "Day {0}   Score {1}   Strikes {2}/{3}";
    [SerializeField] GameObject challengeRow;           // optional row of the three values below, shown only in challenge
    [SerializeField] TMP_Text scoreText;
    [SerializeField] TMP_Text strikesText;
    [SerializeField] TMP_Text quotaText;
    [GameText] [SerializeField] string scoreFormat = "Score {0}";
    [Tooltip("{0} = misses, {1} = misses allowed")]
    [GameText] [SerializeField] string strikesFormat = "Miss {0}/{1}";
    [Tooltip("{0} = requests done this time of day, {1} = quota")]
    [GameText] [SerializeField] string quotaFormat = "Requests {0}/{1}";
    [Tooltip("Card text when everything of this time of day is done. {0} = next time of day, {1} = time left (h:mm)")]
    [GameText] [SerializeField] string challengeFreeTimeFormat = "All done! Free time until {0} ({1} left)";
    [Tooltip("The clock turns to the warning color when this many in-game minutes are left in the day.")]
    [SerializeField] float challengeWarningMinutes = 60f;

    [Header("Failed errand text")]
    [Tooltip("How long the failed card stays on screen (seconds).")]
    [SerializeField] float failedCardSeconds = 3f;
    [GameText] [SerializeField] string failedShortText = "Time's up";
    [GameText] [SerializeField, TextArea(2, 4)] string failedDetailText = "You ran out of time.";

    [Header("Navigation")]
    [SerializeField] RectTransform navArrow;
    [SerializeField] string fallbackTargetId = "Exit";   // used when the real target isn't in this scene

    [Header("Distance and step (optional)")]
    [SerializeField] TMP_Text distanceText;
    [Tooltip("{0} = meters to where the arrow points (1 tile = 1 m)")]
    [GameText] [SerializeField] string distanceFormat = "{0} m";
    [SerializeField] TMP_Text stepText;
    [Tooltip("{0} = step number, {1} = steps in the errand. Hidden for one-step errands.")]
    [GameText] [SerializeField] string stepFormat = "Step {0}/{1}";
    [SerializeField] TMP_Text kindText;                 // "★ Errand · from Mom"
    [SerializeField] Image kindChip;                    // optional chip behind kindText, coloured by kind
    [SerializeField] Outline errandOutline;             // optional card border, coloured by kind
    [SerializeField] Color otsukaiChipColor = new Color(0.94f, 0.76f, 0.29f);
    [SerializeField] Color requestChipColor = new Color(0.61f, 0.75f, 0.93f);
    [GameText] [SerializeField] string otsukaiKindText = "\u2605 Errand";
    [GameText] [SerializeField] string requestKindText = "Request";
    [Tooltip("Added after the kind when the giver is known. {0} = giver name")]
    [GameText] [SerializeField] string giverFormat = " \u00b7 from {0}";
    [SerializeField] TMP_Text phaseLeftText;            // errands end with their phase (classic, challenge)
    [Tooltip("{0} = time of day, {1} = time left in it (h:mm)")]
    [GameText] [SerializeField] string phaseLeftFormat = "Before {0} ends: {1}";

    [Header("Edge arrow (optional): sits on the screen edge while the goal is off screen")]
    [SerializeField] RectTransform edgeArrow;
    [SerializeField] RectTransform edgeArrowPointer;   // turns toward the goal; its sprite points up
    [SerializeField] TMP_Text edgeDistanceText;
    [SerializeField] float edgeMargin = 70f;           // pixels kept free from the screen edge
    [SerializeField] float edgeTopMargin = 240f;       // more at the top, so it stays under the HUD boxes
    [SerializeField] float edgeBottomMargin = 320f;    // more at the bottom, so it stays above the minimap

    // Where the arrow points this frame (MinimapHud draws its pin there)
    public static bool HasGoal { get; private set; }
    public static Vector3 Goal { get; private set; }

    [Header("Incident")]
    [SerializeField] GameObject incidentCard;

    [Header("Testing")]
    [SerializeField] bool debugIncidentKey = true;   // press F9 to toggle a test incident

    RectTransform layoutRoot;
    Transform player;
    bool expanded;
    float collapseTimer;
    string shownShort;   // what the card currently shows, to avoid rebuilding every frame
    string shownDetail;
    ActiveErrand shownErrand;
    int shownStepIndex = -1;
    bool holdDetailOpen;
    float pulseLeft;
    Color normalShortColor = Color.white;
    Color normalDetailColor = Color.white;
    readonly List<TMP_Text> otherRows = new List<TMP_Text>();

    void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);

        if (errandRow != null)
            layoutRoot = errandRow.transform.parent as RectTransform;

        if (errandShortText != null) normalShortColor = errandShortText.color;
        if (errandDetailText != null) normalDetailColor = errandDetailText.color;

        SetExpanded(false);
    }

    void Update()
    {
        if (pulseLeft > 0f && errandRow != null)
        {
            pulseLeft = Mathf.Max(0f, pulseLeft - Time.deltaTime);
            float t = Mathf.Sin(pulseLeft / pulseSeconds * Mathf.PI);   // 0 -> 1 -> 0
            errandRow.transform.localScale = Vector3.one * Mathf.Lerp(1f, pulseScale, t);
        }

        // Auto-collapse the expanded errand card after a delay
        if (expanded && autoCollapseSeconds > 0f && !holdDetailOpen)
        {
            collapseTimer -= Time.deltaTime;
            if (collapseTimer <= 0f)
                SetExpanded(false);
        }

        var k = Keyboard.current;
        if (k == null) return;

        if (detailKey != Key.None && k[detailKey].wasPressedThisFrame)
            ToggleDetail();

        if (k[switchKey].wasPressedThisFrame && QuestManager.Instance != null)
        {
            QuestManager.Instance.CycleTracked();
            SetExpanded(false);
        }

        if (debugIncidentKey && k.f9Key.wasPressedThisFrame)
        {
            if (IncidentManager.IsActive("Test"))
                IncidentManager.End("Test");
            else
                IncidentManager.Begin("Test");
        }
    }

    ErrandData seenFailed;
    float failedAt;

    void LateUpdate()
    {
        QuestManager quest = QuestManager.Instance;
        ActiveErrand tracked = quest != null ? quest.Tracked : null;
        if (tracked != null && !tracked.IsOtsukai && OtsukaiWaitingText() != null) tracked = null;   // ★ waiting comes first
        // The failed card shows for a few seconds after an errand fails
        ErrandData lastFailed = quest != null ? quest.LastFailed : null;
        if (lastFailed != seenFailed)
        {
            seenFailed = lastFailed;
            failedAt = Time.time;
        }
        bool showFailed = tracked == null && lastFailed != null && Time.time - failedAt < failedCardSeconds;

        UpdateTimer(tracked, showFailed);
        UpdateErrand(tracked, showFailed);
        UpdateArrow(tracked);
        UpdateOtherErrands(quest, tracked);

        if (incidentCard != null)
            SetActive(incidentCard, IncidentManager.HasActive);
    }

    // Family member waiting with an otsukai (classic or challenge), or null
    static string OtsukaiGiverId()
    {
        if (ClassicManager.IsActive && ClassicManager.Instance.OtsukaiGiverId != null) return ClassicManager.Instance.OtsukaiGiverId;
        if (ChallengeManager.IsActive && ChallengeManager.Instance.OtsukaiGiverId != null) return ChallengeManager.Instance.OtsukaiGiverId;
        return null;
    }

    static string OtsukaiWaitingText()
    {
        if (ClassicManager.IsActive && ClassicManager.Instance.OtsukaiWaitingText != null) return ClassicManager.Instance.OtsukaiWaitingText;
        if (ChallengeManager.IsActive && ChallengeManager.Instance.OtsukaiWaitingText != null) return ChallengeManager.Instance.OtsukaiWaitingText;
        return null;
    }

    // Time to sleep: night with nothing left to do, or the story day is over
    bool ShowsModeHint => !string.IsNullOrEmpty(pickModeText) && WorldClock.IsActive &&
                          WorldClock.Instance.Mode == ClockMode.Free;

    static bool WantsBed()
    {
        if (WorldClock.IsActive && WorldClock.Instance.WantsBed) return true;
        return TimeManager.Instance != null && TimeManager.Instance.AwaitingSleep;
    }

    // Hook this to the errand card's Button OnClick so the mouse can expand it too.
    public void ToggleDetail()
    {
        SetExpanded(!expanded);
    }

    void SetExpanded(bool value)
    {
        expanded = value;
        collapseTimer = autoCollapseSeconds;   // restart the countdown every time it opens

        if (errandDetail != null)
            errandDetail.SetActive(expanded);

        // Swap: show either the short text or the detail text, never both
        if (errandShortText != null)
            errandShortText.gameObject.SetActive(!expanded);

        RebuildLayout();
    }

    void UpdateTimer(ActiveErrand tracked, bool showFailed)
    {
        if (phaseChip != null) SetActive(phaseChip.gameObject, WorldClock.IsActive);

        // Free, classic and challenge mode: the card shows the shared clock
        if (WorldClock.IsActive)
        {
            WorldClock clock = WorldClock.Instance;
            if (phaseChipText != null) phaseChipText.text = clock.PhaseName;
            if (phaseChip != null && phaseChipColors.Length > 0)
                phaseChip.color = phaseChipColors[Mathf.Clamp(clock.PhaseIndex, 0, phaseChipColors.Length - 1)];
            if (dayText != null) dayText.text = Loc.F(dayFormat, clock.Day, clock.WeekdayName);
            if (dayMarker != null)
            {
                float t = Mathf.Clamp01((clock.Clock - 360f) / (1440f - 360f));
                dayMarker.anchorMin = new Vector2(t, dayMarker.anchorMin.y);
                dayMarker.anchorMax = new Vector2(t, dayMarker.anchorMax.y);
            }
            SetActive(timerCard, true);
            timerText.text = clock.ClockText;
            timerText.color = timerNormalColor;

            string label;
            if (challengeRow != null) SetActive(challengeRow, ChallengeManager.IsActive);
            if (ChallengeManager.IsActive)
            {
                ChallengeManager challenge = ChallengeManager.Instance;
                if (scoreText != null) scoreText.text = Loc.F(scoreFormat, challenge.Score);
                if (strikesText != null)
                {
                    strikesText.text = Loc.F(strikesFormat, challenge.Strikes, challenge.StrikesAllowed);
                    strikesText.color = challenge.Strikes >= challenge.StrikesAllowed - 1 ? timerWarningColor : timerNormalColor;
                }
                if (quotaText != null) quotaText.text = Loc.F(quotaFormat, challenge.PhaseDone, challenge.PhaseTotal);
                if (!clock.IsNight && challenge.MinutesLeftInDay <= challengeWarningMinutes)
                    timerText.color = timerWarningColor;

                label = Loc.F(challengeLabelFormat,
                    challenge.Day, challenge.Score, challenge.Strikes, challenge.StrikesAllowed, clock.PhaseName,
                    challenge.PhaseDone, challenge.PhaseTotal);
            }
            else if (ClassicManager.IsActive)
            {
                label = Loc.F(classicLabelFormat, clock.PhaseName, ClassicManager.Instance.Completed);
            }
            else
            {
                label = Loc.F(freeLabelFormat, clock.PhaseName);
            }

            if (periodText != null) periodText.text = label;
            return;
        }

        TimeManager time = TimeManager.Instance;
        bool inRound = time != null && time.Running;
        bool roundTimer = time != null && time.HasTimer;
        bool errandTimer = !roundTimer && tracked != null && tracked.HasTimer;

        bool show = inRound || errandTimer || showFailed;
        SetActive(timerCard, show);

        if (periodText != null)
            periodText.text = inRound ? time.CurrentLabel : "";

        if (!show) return;

        if (!roundTimer && !errandTimer && !showFailed)
        {
            timerText.text = "";   // a round without a time limit: only the label is shown
            return;
        }

        float timeLeft = roundTimer ? time.TimeLeft : errandTimer ? tracked.timeLeft : 0f;
        int seconds = Mathf.CeilToInt(timeLeft);
        timerText.text = string.Format("{0:00}:{1:00}", seconds / 60, seconds % 60);
        timerText.color = timeLeft <= warningSeconds ? timerWarningColor : timerNormalColor;
    }

    void UpdateErrand(ActiveErrand tracked, bool showFailed)
    {
        string shortText = null;
        string detailText = null;
        bool otsukai = tracked != null && tracked.IsOtsukai;

        if (tracked != null && tracked.CurrentStep != null)
        {
            shortText = tracked.Fill(Loc.T(tracked.CurrentStep.shortText));
            if (otsukai) shortText = otsukaiPrefix + shortText;
            if (!string.IsNullOrEmpty(tracked.deadlineLabel))
                shortText += "  " + tracked.deadlineLabel;
            detailText = tracked.Fill(Loc.T(tracked.CurrentStep.detailText));
            if (InSearchArea(tracked) && !string.IsNullOrEmpty(tracked.CurrentStep.nearHint))
                detailText = Loc.T(tracked.CurrentStep.nearHint);
        }
        else if (OtsukaiWaitingText() != null)
        {
            // A family member is waiting with an otsukai
            shortText = otsukaiPrefix + OtsukaiWaitingText();
            string hint = ChallengeManager.IsActive ? ChallengeManager.Instance.OtsukaiFirstHint : null;
            detailText = hint != null ? shortText + "\n" + hint : shortText;
            otsukai = true;
        }
        else if (ChallengeManager.IsActive && ChallengeManager.Instance.RequestsNeeded > 0 && ChallengeManager.Instance.OffersLeft > 0)
        {
            // Challenge: requests are still needed, waiting at town people
            shortText = ChallengeManager.Instance.FindErrandsText;
            detailText = shortText;
        }
        else if (WantsBed() && WorldClock.Instance != null)
        {
            // Night and nothing left to do (or the story day is over)
            shortText = WorldClock.Instance.GoToBedText;
            detailText = WorldClock.Instance.GoToBedDetail;
        }
        else if (showFailed)
        {
            shortText = Loc.T(failedShortText);
            detailText = Loc.T(failedDetailText);
        }
        else if (ChallengeManager.IsActive && WorldClock.IsActive && !WorldClock.Instance.IsNight &&
                 ChallengeManager.Instance.RequestsNeeded == 0)
        {
            // Challenge: everything of this time of day is done, the player may walk around until the next one
            WorldClock clock = WorldClock.Instance;
            TimeOfDayData.Phase next = clock.TimeOfDay != null ? clock.TimeOfDay.Get(clock.PhaseIndex + 1) : null;
            int left = Mathf.CeilToInt(clock.MinutesUntilNextPhase);
            shortText = Loc.F(challengeFreeTimeFormat, next != null ? Loc.T(next.name) : "",
                              string.Format("{0}:{1:00}", left / 60, left % 60));
            detailText = shortText;
        }
        else if (ClassicManager.IsActive && WorldClock.IsActive && !WorldClock.Instance.IsNight)
        {
            // Classic: nothing to do, helping town people is optional
            shortText = ClassicManager.Instance.HelpTownText;
            detailText = shortText;
        }
        else if (ShowsModeHint)
        {
            // Free mode: nothing to do until a mode is picked
            shortText = Loc.T(pickModeText);
            detailText = shortText;
        }

        int stepIndex = tracked != null ? tracked.stepIndex : -1;
        if (stepText != null)
        {
            int steps = tracked != null && tracked.data.steps != null ? tracked.data.steps.Length : 0;
            SetActive(stepText.gameObject, steps > 1);
            if (steps > 1) stepText.text = Loc.F(stepFormat, stepIndex + 1, steps);
        }
        if (kindText != null)
        {
            bool known = tracked != null;
            SetActive((kindChip != null ? kindChip.gameObject : kindText.gameObject), known);
            if (known)
            {
                string kind = Loc.T(otsukai ? otsukaiKindText : requestKindText);
                if (!string.IsNullOrEmpty(tracked.giverName)) kind += Loc.F(giverFormat, tracked.giverName);
                kindText.text = kind;
                if (kindChip != null) kindChip.color = otsukai ? otsukaiChipColor : requestChipColor;
                if (errandOutline != null) errandOutline.effectColor = otsukai ? otsukaiChipColor : requestChipColor;
            }
        }
        if (phaseLeftText != null)
        {
            bool timed = tracked != null && WorldClock.IsActive && (ClassicManager.IsActive || ChallengeManager.IsActive);
            SetActive(phaseLeftText.gameObject, timed);
            if (timed)
            {
                int left = Mathf.CeilToInt(WorldClock.Instance.MinutesUntilNextPhase);
                phaseLeftText.text = Loc.F(phaseLeftFormat, WorldClock.Instance.PhaseName, string.Format("{0}:{1:00}", left / 60, left % 60));
            }
        }
        if (tracked != shownErrand || stepIndex != shownStepIndex)
        {
            if (tracked != null && pulseSeconds > 0f) pulseLeft = pulseSeconds;   // new errand or next step
            shownErrand = tracked;
            shownStepIndex = stepIndex;
            holdDetailOpen = tracked != null && tracked.CurrentStep != null &&
                             !string.IsNullOrEmpty(tracked.CurrentStep.detailText);
            SetExpanded(holdDetailOpen);
        }

        if (errandShortText != null) errandShortText.color = otsukai ? otsukaiTextColor : normalShortColor;
        if (errandDetailText != null) errandDetailText.color = otsukai ? otsukaiTextColor : normalDetailColor;

        bool show = !string.IsNullOrEmpty(shortText);
        SetActive(errandRow, show);
        if (!show) return;

        if (shownShort != shortText || shownDetail != detailText)
        {
            shownShort = shortText;
            shownDetail = detailText;
            errandShortText.text = shortText;
            errandDetailText.text = detailText;
            RebuildLayout();
        }
    }

    // Lists the running errands that aren't the tracked one
    void UpdateOtherErrands(QuestManager quest, ActiveErrand tracked)
    {
        int count = quest != null ? quest.Active.Count : 0;

        if (switchHint != null)
            SetActive(switchHint, count > 1);
        if (otherErrandsBox != null)
            SetActive(otherErrandsBox, count > (tracked != null ? 1 : 0));

        if (otherErrandsParent == null || otherErrandRowPrefab == null) return;

        int others = Mathf.Max(0, count - (tracked != null ? 1 : 0));

        // Make the number of rows match
        while (otherRows.Count < others)
        {
            otherRows.Add(Instantiate(otherErrandRowPrefab, otherErrandsParent));
            RebuildLayout();
        }
        while (otherRows.Count > others)
        {
            Destroy(otherRows[otherRows.Count - 1].gameObject);
            otherRows.RemoveAt(otherRows.Count - 1);
            RebuildLayout();
        }

        int row = 0;
        for (int i = 0; i < count && row < otherRows.Count; i++)
        {
            ActiveErrand e = quest.Active[i];
            if (e == tracked) continue;

            string text = e.CurrentStep != null ? e.Fill(Loc.T(e.CurrentStep.shortText)) : e.data.errandId;
            if (e.IsOtsukai) text = otsukaiPrefix + text;
            if (!string.IsNullOrEmpty(e.deadlineLabel))
            {
                text += "  " + e.deadlineLabel;
            }
            else if (e.HasTimer)
            {
                int s = Mathf.CeilToInt(e.timeLeft);
                text += string.Format("  {0:00}:{1:00}", s / 60, s % 60);
            }

            NavTarget at = e.CurrentStep != null && !e.CurrentStep.hideArrow ? NavTarget.Find(e.CurrentNavId) : null;   // search steps stay hidden
            if (at != null && player != null)
                text += "  " + Loc.F(distanceFormat, Mathf.RoundToInt(((Vector2)(WayTo(at.transform.position) - player.position)).magnitude));
            if (otherRows[row].text != text) otherRows[row].text = text;
            if (colorOtherRowsByKind) otherRows[row].color = e.IsOtsukai ? otsukaiChipColor : requestChipColor;
            row++;
        }
    }

    // The player is inside the tracked step's search area (Near Radius around its arrow target)
    bool InSearchArea(ActiveErrand e)
    {
        if (e == null || e.CurrentStep == null || e.CurrentStep.nearRadius <= 0f || player == null) return false;
        NavTarget at = NavTarget.Find(e.CurrentNavId);
        return at != null && Vector2.Distance(at.transform.position, player.position) <= e.CurrentStep.nearRadius;
    }

    void UpdateArrow(ActiveErrand tracked)
    {
        if (navArrow == null) return;

        if (player == null)
        {
            GameObject p = PlayerMovement.FindPlayer();
            if (p != null) player = p.transform;
        }

        // A search step with an area target keeps its arrow; the detail text supplies the clue.
        if (tracked != null && tracked.CurrentStep != null && tracked.CurrentStep.hideArrow &&
            (string.IsNullOrEmpty(tracked.CurrentNavId) || string.IsNullOrEmpty(tracked.CurrentStep.detailText)))
        {
            SetActive(navArrow.gameObject, false);
            HideGoal();
            return;
        }

        NavTarget target = null;
        string navId = tracked != null ? tracked.CurrentNavId : null;

        if (navId == null)
            navId = OtsukaiGiverId();   // go to the family member with an otsukai

        if (navId == null && ClassicManager.IsActive && player != null && ClassicManager.Instance.CanTakeMore)
            navId = ClassicManager.Instance.NearestOfferNavId(player.position);

        if (navId == null && ChallengeManager.IsActive && player != null && ChallengeManager.Instance.OffersLeft > 0)
            navId = ChallengeManager.Instance.NearestOfferNavId(player.position);

        if (navId == null && WantsBed() && WorldClock.Instance != null)
            navId = WorldClock.Instance.BedNavId;

        if (navId == null && ShowsModeHint)
            navId = modeBoardNavId;

        if (!string.IsNullOrEmpty(navId))
        {
            target = NavTarget.Find(navId);
            if (target == null) target = NavTarget.Find(NpcRegistry.NavIdFor(navId));   // NPC in another scene
            if (target == null) target = NavTarget.Find(fallbackTargetId);
        }

        // Inside a room, the step's own target there (a desk, a shelf) beats an arrow id that leads to the building
        if (tracked != null && player != null)
        {
            RoomArea room = RoomArea.At(player.position);
            NavTarget here = room != null ? NavTarget.Find(tracked.CurrentTargetId) : null;
            if (here != null && RoomArea.At(here.transform.position) == room) target = here;
        }

        // Everything picked but not paid: the register of this shop, not a shelf with the same id
        if (tracked != null && player != null && QuestManager.Instance != null && QuestManager.Instance.WaitsForPayment(tracked))
        {
            RoomArea room = RoomArea.At(player.position);
            ErrandSpot register = room != null ? ErrandSpot.CounterOf(room.PlaceId) : null;
            NavTarget at = register != null ? register.GetComponent<NavTarget>() : null;
            if (at != null) target = at;
        }

        if (InSearchArea(tracked)) target = null;   // close enough: search by the hint (and the crying)

        bool show = target != null && player != null;
        SetActive(navArrow.gameObject, show);
        if (!show) { HideGoal(); return; }

        Vector3 goal = WayTo(target.transform.position);

        // The arrow sprite points up, so subtract 90 degrees from the world angle
        Vector2 dir = goal - player.position;
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg - 90f;
        navArrow.localRotation = Quaternion.Euler(0f, 0f, angle);

        HasGoal = true;
        Goal = goal;
        string distance = Loc.F(distanceFormat, Mathf.RoundToInt(dir.magnitude));
        if (distanceText != null)
        {
            SetActive(distanceText.gameObject, true);
            if (distanceText.text != distance) distanceText.text = distance;
        }
        UpdateEdgeArrow(goal, distance);
    }

    // Where to walk for a target: inside a room with the target elsewhere, the room's way out; in town with the target
    // inside a room (a family member roaming the house), that building's door
    Vector3 WayTo(Vector3 goal)
    {
        RoomArea playerRoom = RoomArea.At(player.position), goalRoom = RoomArea.At(goal);
        if (playerRoom != null && goalRoom != playerRoom && playerRoom.Exit != null) return playerRoom.Exit.position;
        if (playerRoom == null && goalRoom != null)
        {
            NavTarget door = NavTarget.FindExact(goalRoom.PlaceId + "/Out");
            if (door != null) return door.transform.position;
        }
        return goal;
    }

    void HideGoal()
    {
        HasGoal = false;
        if (distanceText != null) SetActive(distanceText.gameObject, false);
        if (edgeArrow != null) SetActive(edgeArrow.gameObject, false);
    }

    void UpdateEdgeArrow(Vector3 goal, string distance)
    {
        if (edgeArrow == null) return;
        Camera cam = Camera.main;
        Vector2 pos = Vector2.zero;
        float angle = 0f;
        bool show = cam != null &&
                    !EdgePoint(new Vector2(Screen.width, Screen.height), cam.WorldToScreenPoint(goal), edgeMargin, edgeTopMargin, edgeBottomMargin, out pos, out angle);
        SetActive(edgeArrow.gameObject, show);
        if (!show) return;

        edgeArrow.position = pos;   // the HUD canvas is Screen Space Overlay, so position is in screen pixels
        if (edgeArrowPointer != null) edgeArrowPointer.localRotation = Quaternion.Euler(0f, 0f, angle);
        if (edgeDistanceText != null && edgeDistanceText.text != distance) edgeDistanceText.text = distance;
    }

    // True when the point is on screen inside the margins. Otherwise edge is where the line from the screen
    // centre to the point leaves the margin box, and angle turns an up-pointing sprite toward the point.
    public static bool EdgePoint(Vector2 screen, Vector2 point, float margin, float topMargin, float bottomMargin, out Vector2 edge, out float angle)
    {
        Vector2 centre = screen * 0.5f;
        Vector2 d = point - centre;
        Vector2 min = new Vector2(margin, Mathf.Min(bottomMargin, centre.y - 1f));
        Vector2 max = new Vector2(Mathf.Max(screen.x - margin, centre.x + 1f), Mathf.Max(screen.y - topMargin, centre.y + 1f));
        angle = Mathf.Atan2(d.y, d.x) * Mathf.Rad2Deg - 90f;
        edge = point;
        if (point.x >= min.x && point.x <= max.x && point.y >= min.y && point.y <= max.y) return true;

        float tx = d.x > 0f ? (max.x - centre.x) / d.x : d.x < 0f ? (min.x - centre.x) / d.x : float.MaxValue;
        float ty = d.y > 0f ? (max.y - centre.y) / d.y : d.y < 0f ? (min.y - centre.y) / d.y : float.MaxValue;
        edge = centre + d * Mathf.Min(tx, ty);
        return false;
    }

    void SetActive(GameObject go, bool value)
    {
        if (go != null && go.activeSelf != value)
        {
            go.SetActive(value);
            RebuildLayout();
        }
    }

    void RebuildLayout()
    {
        if (layoutRoot != null)
            LayoutRebuilder.MarkLayoutForRebuild(layoutRoot);
    }
}
