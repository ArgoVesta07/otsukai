using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

// Challenge mode: endless random days on the shared WorldClock.
// Every day phase has one otsukai from family (star) and a quota of requests from town people ("!");
// a few more requests than the quota are offered, so the player can choose. Talking to the NPC starts the
// errand and its deadline. At phase end, active errands keep running until their deadlines; unaccepted
// otsukai and requests still missing from the quota are strikes. Too many strikes = game over.
// Night sometimes has an otsukai (chance grows each day, needs Allow At Night); the player can't sleep
// until it's done. Each day gets harder (bigger quota, shorter deadlines). Only the best score is kept.
// Put this on its own object in the game scene (e.g. next to the WorldClock).
public class ChallengeManager : MonoBehaviour
{
    public static ChallengeManager Instance;

    [Header("Clock")]
    [Tooltip("Hour each day starts at.")]
    [SerializeField] int startHour = 8;
    [Tooltip("In-game minutes that pass per real second.")]
    [SerializeField] float gameMinutesPerSecond = 2f;

    [Header("Rules")]
    [SerializeField] int strikesAllowed = 3;
    [Tooltip("Bonus points per remaining in-game minute when an errand is finished.")]
    [SerializeField] float bonusPerMinuteLeft = 1f;

    [Header("Requests (from town people)")]
    [Tooltip("Requests the player must finish in each day phase on Day 1.")]
    [SerializeField, FormerlySerializedAs("errandsPerPhaseDay1")] int requestQuotaDay1 = 2;
    [SerializeField, FormerlySerializedAs("errandsPerPhaseCap")] int requestQuotaCap = 4;
    [Tooltip("Every this many days, the quota grows by one.")]
    [SerializeField] int extraErrandEveryDays = 2;
    [Tooltip("Requests offered on top of the quota, so the player can choose.")]
    [SerializeField] int extraOffers = 1;

    [Header("Night")]
    [Tooltip("Chance that night has an otsukai on Day 1 (only otsukai with Allow At Night).")]
    [SerializeField, Range(0f, 1f), FormerlySerializedAs("nightErrandChance")] float nightChanceDay1 = 0.3f;
    [SerializeField, Range(0f, 1f)] float nightChancePerDay = 0.1f;
    [SerializeField, Range(0f, 1f)] float nightChanceMax = 0.7f;

    [Header("Deadlines")]
    [Tooltip("Deadlines are multiplied by this for every day after Day 1 (0.9 = 10% shorter).")]
    [SerializeField, Range(0.5f, 1f)] float dailySpeedUp = 0.9f;
    [Tooltip("Deadlines never get shorter than this share of the original.")]
    [SerializeField, Range(0.1f, 1f)] float minDeadlineShare = 0.5f;

    [Header("Incidents")]
    [Tooltip("Incidents challenge mode may use (only those with Allow In Challenge ticked).")]
    [SerializeField] IncidentData[] incidentPool;
    [Tooltip("In-game minutes between incident rolls.")]
    [SerializeField] float incidentCheckEvery = 30f;
    [SerializeField, Range(0f, 1f)] float incidentChanceDay1 = 0.25f;
    [SerializeField, Range(0f, 1f)] float incidentChancePerDay = 0.1f;
    [SerializeField] int maxIncidents = 2;

    [Header("Text")]
    [Tooltip("Banner on the first day. {0} = day number (optional).")]
    [GameText] [SerializeField] string dayTitleFormat = "Challenge · Day {0}";
    [Tooltip("Banner after sleeping.")]
    [GameText] [SerializeField] string nextDayTitle = "Next day";
    [Tooltip("Small text under the day banner. {0} = time of day (needs Time Of Day). Empty = none.")]
    [GameText] [SerializeField] string dayStartSubtitle = "{0}";
    [Tooltip("Under the banner after sleeping. {0} = score, {1} = strikes, {2} = strikes allowed")]
    [GameText] [SerializeField] string daySummaryFormat = "Score {0}   Strikes {1}/{2}";
    [GameText] [SerializeField] string gameOverTitle = "Game over";
    [GameText] [SerializeField] string gameOverFormat = "Score {0} · Reached day {1} · Best {2}";
    [GameText] [SerializeField] string newErrandFormat = "New errand: {0} (by {1})";
    [Tooltip("Pop-up for a strike. {0} = strikes, {1} = strikes allowed, {2} = why (one of the texts below)")]
    [GameText] [SerializeField] string strikeReasonFormat = "{2} Strike {0}/{1}";
    [Tooltip("Why: an errand ran out of time. {0} = the step it was on")]
    [GameText] [SerializeField] string errandTooLateFormat = "Too late: {0}!";
    [GameText] [SerializeField] string scoreFormat = "+{0}";
    [GameText] [SerializeField] string deadlineFormat = "by {0}";   // shown after the errand name on the HUD
    [Tooltip("Errand card while requests are still needed. {0} = how many more")]
    [GameText] [SerializeField] string findErrandsFormat = "Find who needs help ({0} left)";
    [Tooltip("HUD card under the waiting ★ errand while town requests are locked.")]
    [GameText] [SerializeField] string otsukaiFirstHint = "Town requests (!) open after you take this ★ errand.";
    [Tooltip("A townsperson with a request says this while the ★ errand hasn't been taken yet.")]
    [GameText] [SerializeField] string[] lockedOfferLines = { "Isn't your family looking for you? Go and see them first!" };
    [Tooltip("Pop-up at the end of a phase for the otsukai / requests that weren't done. {0} = how many")]
    [GameText] [SerializeField] string missedErrandsFormat = "{0} errand(s) missed!";
    [Tooltip("In-game minutes before a day phase ends to warn about work that would be missed. 0 = no warning.")]
    [SerializeField] float phaseEndWarningMinutes = 30f;
    [Tooltip("That warning. {0} = minutes left, {1} = errands still to take")]
    [GameText] [SerializeField] string phaseEndWarningFormat = "{0} min left: take {1} more errand(s)!";
    [Tooltip("Errand card while a family member is waiting with an otsukai. {0} = their name")]
    [GameText] [SerializeField] string otsukaiWaitingFormat = "{0} has an errand for you";
    [SerializeField] float bannerSeconds = 2.5f;

    // Old key names are kept so earlier best scores aren't lost
    const string BestScoreKey = "Otsukai_ClassicBestScore";
    const string BestDayKey = "Otsukai_ClassicBestDay";

    readonly Dictionary<string, float> incidentTimeLeft = new Dictionary<string, float>();

    sealed class DeferredRequestPhase
    {
        public int requiredCompletions;
        public readonly HashSet<string> activeErrandIds = new HashSet<string>();
    }

    bool active;         // challenge mode is on
    float nextIncidentCheckAt;   // clock minutes

    readonly Dictionary<string, ErrandData> offers = new Dictionary<string, ErrandData>();   // NPC id -> request
    readonly HashSet<string> phaseErrands = new HashSet<string>();   // request ids given out this phase
    readonly List<DeferredRequestPhase> deferredRequestPhases = new List<DeferredRequestPhase>();
    string otsukaiGiver;      // family member waiting with this phase's otsukai (null = none / taken)
    ErrandData otsukaiOffer;
    bool phaseWarned;         // the phase-end warning was shown this phase

    static WorldClock Clock => WorldClock.Instance;
    float Now => Clock != null ? Clock.Clock : 0f;

    public static bool IsActive => Instance != null && Instance.active;
    public int Day => Clock != null ? Clock.Day : 1;
    public int Score { get; private set; }

    /// <summary>Extra points outside errands (e.g. returning spilled oranges), shown as "+N".</summary>
    public void AddBonus(int points)
    {
        if (points <= 0) return;
        Score += points;
        Toast.Show(Loc.F(scoreFormat, points));
    }
    public int Strikes { get; private set; }
    public int StrikesAllowed => strikesAllowed;
    public int PhaseTotal { get; private set; }   // request quota this phase
    public int PhaseDone { get; private set; }    // requests finished this phase
    public int RequestsNeeded => Mathf.Max(0, PhaseTotal - PhaseDone);
    public int OffersLeft => OffersLocked ? 0 : offers.Count;

    // The ★ errand comes first: town requests stay hidden until it has been taken this phase
    bool OffersLocked => otsukaiGiver != null;
    public bool HasLockedOffer(string npcId) => active && OffersLocked && !string.IsNullOrEmpty(npcId) && offers.ContainsKey(npcId);
    public string OtsukaiFirstHint => active && OffersLocked && offers.Count > 0 ? Loc.T(otsukaiFirstHint) : null;
    public string[] LockedOfferLines => lockedOfferLines;
    public string FindErrandsText => Loc.F(findErrandsFormat, RequestsNeeded);

    // The family member waiting with an otsukai (null = none), for the HUD card and arrow
    public string OtsukaiGiverId => active ? otsukaiGiver : null;
    public string OtsukaiWaitingText =>
        OtsukaiGiverId != null ? Loc.F(otsukaiWaitingFormat, Loc.T(NpcRegistry.NameOf(otsukaiGiver))) : null;

    // No sleeping while a night otsukai is still waiting to be picked up
    public bool BlocksSleep => OtsukaiGiverId != null;
    public bool Running => active && WorldClock.IsActive && Clock.Running;
    public static int BestScore => PlayerPrefs.GetInt(BestScoreKey, 0);
    public static int BestDay => PlayerPrefs.GetInt(BestDayKey, 0);

    public float MinutesLeftInDay => Clock != null ? Clock.MinutesUntilNight : 0f;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    void OnDestroy()
    {
        Unhook();
    }

    // ---------- Start / stop ----------

    public void StartChallenge()
    {
        if (Clock == null || Clock.TimeOfDay == null)
        {
            Debug.LogWarning("Challenge: needs a WorldClock with a Time Of Day asset in the scene.");
            return;
        }

        SaveSystem.ResetProgress();   // clear errands, items and flags; challenge never saves

        TimeManager time = TimeManager.Instance;
        if (time != null) time.EnterFreeMode();   // make sure story mode is off

        QuestManager quest = QuestManager.Instance;
        if (quest != null)
            quest.SetAvailableErrands(new string[0]);   // NPCs can't hand out errands; this manager does

        Unhook();
        Hook();

        active = true;
        Score = 0;
        Strikes = 0;
        ClearPhase();
        deferredRequestPhases.Clear();
        EndAllIncidents();

        float start = startHour * 60f;
        TimeOfDayData.Phase phase = Clock.TimeOfDay.Get(Clock.TimeOfDay.IndexAt(start));
        string phaseName = phase != null ? Loc.T(phase.name) : "";
        string subtitle = string.IsNullOrEmpty(dayStartSubtitle) ? "" : Loc.F(dayStartSubtitle, phaseName);

        Clock.Begin(ClockMode.Challenge, 1, start, startHour, gameMinutesPerSecond,
                    Loc.F(dayTitleFormat, 1), subtitle,
                    () => Loc.T(nextDayTitle),
                    () => Loc.F(daySummaryFormat, Score, Strikes, strikesAllowed));
    }

    void Hook()
    {
        QuestManager quest = QuestManager.Instance;
        if (quest != null)
        {
            quest.ErrandCompleted += OnErrandCompleted;
            quest.ErrandFailed += OnErrandFailed;
        }

        if (Clock != null)
        {
            Clock.DayStarted += OnDayStarted;
            Clock.NightStarted += OnNightStarted;
            Clock.PhaseChanged += OnPhaseChanged;
            Clock.DayEnded += OnDayEnded;
        }
    }

    void OnDayStarted()
    {
        if (!active) return;

        nextIncidentCheckAt = Now + incidentCheckEvery;
        EndAllIncidents();
    }

    // New phase: settle missed work, then give out this phase's otsukai and requests
    void OnPhaseChanged()
    {
        if (!active) return;

        EndPhaseIncidents();
        EndPhase();
        if (!active) return;   // the strikes ended the run

        StartPhase();
    }

    // Going to sleep (only possible once the night otsukai is done): settle the night
    void OnDayEnded(int day)
    {
        if (!active) return;
        EndPhase();
    }

    // Active errands keep their own deadlines across phase changes. Unaccepted work is settled here.
    void EndPhase()
    {
        int requestsNeeded = RequestsNeeded;
        int deferredRequests = DeferActiveRequests(requestsNeeded);
        int missed = (otsukaiGiver != null ? 1 : 0) + requestsNeeded - deferredRequests;
        ClearPhase();
        for (int i = 0; i < missed && active; i++)
            AddStrike(Loc.F(missedErrandsFormat, missed));
    }

    int DeferActiveRequests(int requestsNeeded)
    {
        if (requestsNeeded <= 0) return 0;

        QuestManager quest = QuestManager.Instance;
        if (quest == null) return 0;

        DeferredRequestPhase deferred = new DeferredRequestPhase();
        foreach (ActiveErrand errand in quest.Active)
        {
            if (errand == null || errand.IsOtsukai || errand.data == null) continue;

            string id = errand.data.errandId;
            if (phaseErrands.Contains(id))
                deferred.activeErrandIds.Add(id);
        }

        int required = Mathf.Min(requestsNeeded, deferred.activeErrandIds.Count);
        if (required == 0) return 0;

        deferred.requiredCompletions = required;
        deferredRequestPhases.Add(deferred);
        return required;
    }

    void ClearPhase()
    {
        offers.Clear();
        phaseErrands.Clear();
        otsukaiGiver = null;
        otsukaiOffer = null;
        PhaseTotal = 0;
        PhaseDone = 0;
        phaseWarned = false;
    }

    // Strikes EndPhase would give right now: the otsukai not taken, plus requests short of the quota that
    // aren't running either (running ones keep their own deadlines)
    int MissingAtPhaseEnd()
    {
        int running = 0;
        QuestManager quest = QuestManager.Instance;
        if (quest != null)
            foreach (ActiveErrand e in quest.Active)
                if (e != null && !e.IsOtsukai && e.data != null && phaseErrands.Contains(e.data.errandId)) running++;

        return (otsukaiGiver != null ? 1 : 0) + Mathf.Max(0, RequestsNeeded - running);
    }

    // Night ends phase incidents; active errands continue until their deadlines.
    void OnNightStarted()
    {
        if (!active) return;
        EndAllIncidents();
    }

    void GameOver()
    {
        active = false;
        ClearPhase();
        deferredRequestPhases.Clear();
        EndAllIncidents();
        int day = Day;
        if (Clock != null) Clock.Stop();   // nothing else happens on the clock (e.g. the sleep banner)

        QuestManager quest = QuestManager.Instance;
        if (quest != null)
        {
            Unhook();
            quest.DebugClearActive();
        }

        // Keep the best result
        int best = BestScore;
        if (Score > best)
        {
            best = Score;
            PlayerPrefs.SetInt(BestScoreKey, Score);
        }
        if (day > PlayerPrefs.GetInt(BestDayKey, 0)) PlayerPrefs.SetInt(BestDayKey, day);
        PlayerPrefs.Save();

        string subtitle = Loc.F(gameOverFormat, Score, day, best);
        PeriodBanner.Show(Loc.T(gameOverTitle), subtitle, bannerSeconds + 1f, () =>
        {
            TimeManager time = TimeManager.Instance;
            if (time != null) time.EnterFreeMode();
        });
    }

    // Leaves challenge mode without a result (e.g. back to the main menu)
    public void Stop()
    {
        active = false;
        ClearPhase();
        deferredRequestPhases.Clear();
        EndAllIncidents();
        Unhook();
    }

    void Unhook()
    {
        QuestManager quest = QuestManager.Instance;
        if (quest != null)
        {
            quest.ErrandCompleted -= OnErrandCompleted;
            quest.ErrandFailed -= OnErrandFailed;
        }

        if (Clock != null)
        {
            Clock.DayStarted -= OnDayStarted;
            Clock.NightStarted -= OnNightStarted;
            Clock.PhaseChanged -= OnPhaseChanged;
            Clock.DayEnded -= OnDayEnded;
        }
    }

    // ---------- Update ----------

    void Update()
    {
        if (!Running || Clock.IsNight) return;
        if (InteractionState.IsInteracting) return;   // the clock is paused too

        TickIncidents(Time.deltaTime);

        float minutesLeft = Clock.MinutesUntilNextPhase;
        if (!phaseWarned && phaseEndWarningMinutes > 0f && minutesLeft > 0f && minutesLeft <= phaseEndWarningMinutes)
        {
            phaseWarned = true;
            int missing = MissingAtPhaseEnd();
            if (missing > 0) Toast.Show(Loc.F(phaseEndWarningFormat, Mathf.CeilToInt(minutesLeft), missing));
        }

        if (Now >= nextIncidentCheckAt)
        {
            TryStartIncident();
            nextIncidentCheckAt = Now + incidentCheckEvery;
        }
    }

    // ---------- Errands ----------

    float SpeedFactor()
    {
        return Mathf.Pow(dailySpeedUp, Day - 1);
    }

    int RequestQuota()
    {
        int extra = extraErrandEveryDays > 0 ? (Day - 1) / extraErrandEveryDays : 0;
        return Mathf.Min(requestQuotaDay1 + extra, requestQuotaCap);
    }

    float NightChance()
    {
        return Mathf.Min(nightChanceMax, nightChanceDay1 + nightChancePerDay * (Day - 1));
    }

    // Day phase: 1 otsukai + requests (quota + a few extra). Night: maybe 1 otsukai.
    void StartPhase()
    {
        ClearPhase();

        QuestManager quest = QuestManager.Instance;
        if (quest == null) return;

        bool night = Clock != null && Clock.IsNight;
        if (night)
        {
            if (Random.value < NightChance()) GiveOtsukai(quest, true);
            return;   // a quiet night: straight to bed
        }

        GiveOtsukai(quest, false);
        GiveRequests(quest, RequestQuota());
    }

    void GiveOtsukai(QuestManager quest, bool night)
    {
        List<string> family = NpcRegistry.FreeGiversShuffled(NpcRole.Family);
        List<ErrandData> options = Candidates(quest, null, night, ErrandKind.Otsukai);
        options.RemoveAll(e => !family.Exists(e.CanBeGivenBy));   // only otsukai someone at home can give (e.g. Dad's)
        ErrandData pick = PickByWeight(options);

        if (pick == null || family.Count == 0)
        {
            if (!night)
                Debug.LogWarning("Challenge: no otsukai this phase. Needs an NPC with Role = Family and an ErrandData " +
                                 "with Kind = Otsukai + Allow In Challenge.");
            return;
        }

        string giver = family.Find(id => pick.CanBeGivenBy(id));
        if (giver == null)
        {
            Debug.LogWarning("Challenge: no free family member is in the Allowed Givers of otsukai " + pick.errandId + ".");
            return;
        }

        otsukaiGiver = giver;
        otsukaiOffer = pick;
        Debug.Log("Challenge: otsukai " + pick.errandId + " from " + otsukaiGiver);
    }

    // Hands requests to random free town people (secret until the player talks to them)
    void GiveRequests(QuestManager quest, int quota)
    {
        List<string> givers = NpcRegistry.FreeGiversShuffled(NpcRole.Townsperson);
        int count = Mathf.Min(quota + extraOffers, givers.Count);
        List<ErrandData> pool = Candidates(quest, null, false, ErrandKind.Request);

        // Each free NPC (in random order) gets one request it may give (Allowed Givers), until enough are out
        foreach (KeyValuePair<string, ErrandData> pair in ErrandAssigner.Assign(givers, pool, count, PickByWeight))
        {
            offers[pair.Key] = pair.Value;
            phaseErrands.Add(pair.Value.errandId);
        }

        // Never ask for more than what was actually given out
        PhaseTotal = Mathf.Min(quota, offers.Count);

        if (offers.Count > 0)
            Debug.Log("Challenge: quota " + PhaseTotal + ", requests at " + string.Join(", ", offers.Keys));
        else if (NpcRegistry.CountOf(NpcRole.Townsperson) == 0)
            Debug.LogWarning("Challenge: no town people can give requests (Gives Errands + Role = Townsperson on NPCs).");
        else
            Debug.LogWarning("Challenge: no request to hand out. Check the Errand Library and " +
                             "Kind = Request / 'Allow In Challenge' / 'Min Day' / 'Weight' on the ErrandData assets.");
    }

    public bool HasOtsukai(string npcId)
    {
        return active && otsukaiGiver != null && otsukaiGiver == npcId;
    }

    /// <summary>Returns the current otsukai for its giver, if that NPC has one.</summary>
    public ErrandData OtsukaiFor(string npcId)
    {
        return HasOtsukai(npcId) ? otsukaiOffer : null;
    }

    // The player talked to the family member: the otsukai starts, its deadline counts from here
    public bool AcceptOtsukai(string npcId)
    {
        if (!HasOtsukai(npcId)) return false;

        ErrandData pick = otsukaiOffer;
        otsukaiGiver = null;
        otsukaiOffer = null;
        return StartWithDeadline(pick, npcId);
    }

    public bool HasOffer(string npcId)
    {
        return active && !OffersLocked && !string.IsNullOrEmpty(npcId) && offers.ContainsKey(npcId);
    }

    /// <summary>Returns the current request offer for an NPC, if one is assigned.</summary>
    public ErrandData OfferFor(string npcId)
    {
        return HasOffer(npcId) ? offers[npcId] : null;
    }

    // The player talked to an NPC with a request: start it now, the deadline counts from here
    public bool AcceptOffer(string npcId)
    {
        if (!HasOffer(npcId)) return false;

        ErrandData pick = offers[npcId];
        offers.Remove(npcId);
        return StartWithDeadline(pick, npcId);
    }

    bool StartWithDeadline(ErrandData pick, string npcId)
    {
        QuestManager quest = QuestManager.Instance;
        if (quest == null || pick == null) return false;

        float minutes = pick.challengeDeadlineMinutes * Mathf.Max(SpeedFactor(), minDeadlineShare);
        float seconds = minutes / gameMinutesPerSecond;
        string by = FormatClock(Now + minutes);

        quest.ForgetErrand(pick.errandId);   // the same errand can come back later
        if (!quest.StartErrand(pick, seconds, Loc.F(deadlineFormat, by), true, npcId, NpcRegistry.NameOf(npcId)))
        {
            Debug.LogWarning("Challenge: couldn't start errand " + pick.errandId + ".");
            return false;
        }

        ActiveErrand started = null;
        foreach (ActiveErrand e in quest.Active)
        {
            if (e.data == pick) started = e;
        }

        string name = started != null && started.CurrentStep != null
            ? started.Fill(Loc.T(started.CurrentStep.shortText))
            : pick.errandId;
        Toast.Show(Loc.F(newErrandFormat, name, by));
        Debug.Log("Challenge: errand " + pick.errandId + " from " + npcId + " (by " + by + ")");
        return true;
    }

    // NavTarget id of the closest NPC with an errand (in this scene), or null
    public string NearestOfferNavId(Vector3 from)
    {
        string best = null;
        float bestDistance = float.MaxValue;

        foreach (string id in offers.Keys)
        {
            NavTarget target = NavTarget.Find(id);
            if (target == null) continue;

            float d = (target.transform.position - from).sqrMagnitude;
            if (d < bestDistance)
            {
                bestDistance = d;
                best = id;
            }
        }

        // None in this scene (e.g. inside a house): any id, so the arrow falls back to the exit
        if (best == null)
        {
            foreach (string id in offers.Keys) return id;
        }

        return best;
    }

    // Errands challenge mode may hand out right now
    List<ErrandData> Candidates(QuestManager quest, List<ErrandData> exclude, bool night, ErrandKind kind)
    {
        List<ErrandData> options = new List<ErrandData>();
        if (quest.ErrandLibrary == null) return options;

        foreach (ErrandData e in quest.ErrandLibrary)
        {
            if (e == null || e.kind != kind) continue;
            if (!e.allowInChallenge || e.minDay > Day || e.weight <= 0f) continue;
            if (quest.GetState(e.errandId) == ErrandState.Active) continue;   // already running
            if (exclude != null && exclude.Contains(e)) continue;             // already given out this phase
            if (night && !e.allowAtNight) continue;
            if (!quest.CanGiveNow(e)) continue;
            options.Add(e);
        }

        return options;
    }

    static ErrandData PickByWeight(List<ErrandData> options)
    {
        if (options == null || options.Count == 0) return null;

        float total = 0f;
        foreach (ErrandData e in options) total += e.weight;

        float roll = Random.value * total;
        foreach (ErrandData e in options)
        {
            roll -= e.weight;
            if (roll <= 0f) return e;
        }

        return options[options.Count - 1];
    }

    void OnErrandCompleted(ActiveErrand errand)
    {
        if (!active) return;

        float minutesLeft = errand.timeLeft * gameMinutesPerSecond;
        int points = errand.data.challengeScore + Mathf.RoundToInt(minutesLeft * bonusPerMinuteLeft);
        Score += points;
        if (!errand.IsOtsukai && phaseErrands.Contains(errand.data.errandId)) PhaseDone++;
        ResolveDeferredRequest(errand, true);
        Toast.Show(Loc.F(scoreFormat, points));
    }

    void ResolveDeferredRequest(ActiveErrand errand, bool completed)
    {
        for (int i = deferredRequestPhases.Count - 1; i >= 0; i--)
        {
            DeferredRequestPhase deferred = deferredRequestPhases[i];
            if (!deferred.activeErrandIds.Remove(errand.data.errandId)) continue;

            if (completed)
                deferred.requiredCompletions--;

            int missed = Mathf.Max(0, deferred.requiredCompletions - deferred.activeErrandIds.Count);
            deferred.requiredCompletions -= missed;
            if (deferred.requiredCompletions == 0)
                deferredRequestPhases.RemoveAt(i);

            for (int strike = 0; strike < missed && active; strike++)
                AddStrike(TooLate(errand));
            if (!active) return;
        }
    }

    // A failed otsukai is a strike right away. A deferred request is a strike only if no active alternative remains.
    void OnErrandFailed(ActiveErrand errand)
    {
        if (!active) return;

        if (errand.IsOtsukai)
            AddStrike(TooLate(errand));
        else
            ResolveDeferredRequest(errand, false);
    }

    // "Too late: Bring the coffee to Tanaka!"
    string TooLate(ActiveErrand errand)
    {
        string step = errand.CurrentStep != null ? errand.Fill(Loc.T(errand.CurrentStep.shortText)) : errand.data.errandId;
        return Loc.F(errandTooLateFormat, step);
    }

    // reason = why, already translated (shown in the strike pop-up)
    void AddStrike(string reason)
    {
        Strikes++;
        Toast.Show(Loc.F(strikeReasonFormat, Strikes, strikesAllowed, reason));

        if (Strikes >= strikesAllowed)
            GameOver();
    }

    // ---------- Incidents ----------

    void TryStartIncident()
    {
        if (incidentPool == null || incidentTimeLeft.Count >= maxIncidents) return;

        float chance = Mathf.Clamp01(incidentChanceDay1 + incidentChancePerDay * (Day - 1));
        if (Random.value > chance) return;

        List<IncidentData> options = new List<IncidentData>();
        float total = 0f;

        foreach (IncidentData inc in incidentPool)
        {
            if (inc == null || !inc.allowInChallenge || inc.minDay > Day || inc.weight <= 0f) continue;
            if (IncidentManager.IsActive(inc.incidentId)) continue;
            if (!inc.CanStartNow()) continue;         // its hours (baseball after school), or its errand (dog walk)
            if (BlocksRunningErrand(inc)) continue;   // never close a shop the player is heading to
            if (PlayerInside(inc)) continue;          // or the one they are standing in
            if (!string.IsNullOrEmpty(inc.onlyDuringErrandId)) { StartIncident(inc); return; }   // the dog on a dog walk comes first
            options.Add(inc);
            total += inc.weight;
        }

        if (options.Count == 0) return;

        float roll = Random.value * total;
        IncidentData pick = options[options.Count - 1];
        foreach (IncidentData inc in options)
        {
            roll -= inc.weight;
            if (roll <= 0f) { pick = inc; break; }
        }

        StartIncident(pick);
    }

    void StartIncident(IncidentData pick)
    {
        IncidentManager.Begin(pick);
        // Duration is in real seconds, like in story mode. 0 = until the day ends.
        incidentTimeLeft[pick.incidentId] = pick.duration > 0f ? pick.duration : float.MaxValue;
    }

    static bool BlocksRunningErrand(IncidentData inc)
    {
        QuestManager quest = QuestManager.Instance;
        if (quest == null) return false;
        foreach (ActiveErrand e in quest.Active)
        {
            if (inc.Blocks(e.data)) return true;
        }
        return false;
    }

    static bool PlayerInside(IncidentData inc)
    {
        PlayerMovement player = PlayerMovement.Current;
        RoomArea room = player != null ? RoomArea.At(player.transform.position) : null;
        return room != null && inc.Closes(room.PlaceId);
    }

    void TickIncidents(float dt)
    {
        if (incidentTimeLeft.Count == 0) return;

        List<string> ids = new List<string>(incidentTimeLeft.Keys);
        foreach (string id in ids)
        {
            float left = incidentTimeLeft[id] - dt;
            if (left <= 0f)
            {
                incidentTimeLeft.Remove(id);
                IncidentManager.End(id);
            }
            else
            {
                incidentTimeLeft[id] = left;
            }
        }
    }

    public IncidentData[] IncidentPool => incidentPool;

    // DebugPanel: start / end an incident of the pool right away (skips the chance and the shop checks)
    public void DebugSetIncident(IncidentData inc, bool on)
    {
        if (inc == null) return;
        if (on)
        {
            IncidentManager.Begin(inc);
            incidentTimeLeft[inc.incidentId] = inc.duration > 0f ? inc.duration : float.MaxValue;
        }
        else
        {
            incidentTimeLeft.Remove(inc.incidentId);
            IncidentManager.End(inc.incidentId);
        }
    }

    // Incidents like rain last one phase
    void EndPhaseIncidents()
    {
        if (incidentPool == null) return;
        foreach (IncidentData inc in incidentPool)
        {
            if (inc != null && inc.endsAtPhaseChange && incidentTimeLeft.Remove(inc.incidentId))
                IncidentManager.End(inc.incidentId);
        }
    }

    void EndAllIncidents()
    {
        incidentTimeLeft.Clear();
        IncidentManager.EndAll();
    }

    // ---------- Helpers ----------

    static string FormatClock(float minutes)
    {
        int total = Mathf.FloorToInt(minutes);
        int h = (total / 60) % 24;
        int m = total % 60;
        return h.ToString("00") + ":" + m.ToString("00");
    }

    // Debug: jump the clock forward
    public void DebugAddMinutes(float minutes)
    {
        if (Clock != null) Clock.DebugAddMinutes(minutes);
    }
}