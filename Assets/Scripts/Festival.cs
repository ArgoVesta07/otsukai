using System;
using System.Collections.Generic;
using UnityEngine;

// Summer festival (matsuri). Each morning there is a chance of a festival that night on one random street (end to
// end, spilling into the side streets); the town is told in the morning. During the hours the site's root (stalls, lanterns, the "Festival" NavTarget, the lost-child
// spots) is shown and the crowd walks around its area. Errands with Festival Only are offered only then.
// Built by Otsukai > Town > Place Festival from Design/town-v2/Town_Map_v2_festival.csv.
public class Festival : MonoBehaviour
{
    [Serializable]
    public class Site
    {
        public string id;
        [Tooltip("Shown in the announcement, e.g. \"the temple\".")]
        [GameText] public string placeName;
        public GameObject root;
        [Tooltip("World rects the crowd walks in: the street and its branches.")]
        public Rect[] areas;
    }

    public static Festival Instance;

    [Range(0f, 1f)] public float chancePerDay = 0.3f;
    [Tooltip("Hours the festival runs, e.g. (18, 22).")]
    public Vector2 hours = new Vector2(18f, 22f);
    public Site[] sites;

    [Header("Crowd")]
    public Transform[] crowd;
    public float walkSpeed = 0.7f;
    [Tooltip("Tiles ahead it checks for a ringing level crossing: it stops before stepping onto one.")]
    public float crossingLookAhead = 0.7f;
    [Tooltip("Seconds a visitor stands still between walks (min, max).")]
    public Vector2 standSeconds = new Vector2(1f, 4f);

    [Tooltip("Town objects whose name starts with one of these are hidden while they stand inside the festival " +
             "(parked taxis, bike racks).")]
    public string[] hideInside = { "Taxi", "BikeRack" };

    [Tooltip("Incident id of rain: the festival is called off while it rains.")]
    public string rainIncidentId = "Rain";

    [Header("Text")]
    [Tooltip("{0} = site place name")]
    [GameText] public string announceFormat = "Summer festival tonight at {0}!";
    [GameText] public string rainCancelText = "The festival is called off because of the rain.";

    bool rainToldToday;

    int tonight = -1;      // site index, -1 = no festival
    int tonightDay = -1;
    bool shown;
    readonly Dictionary<Transform, Vector2> goals = new Dictionary<Transform, Vector2>();
    readonly Dictionary<Transform, float> waitUntil = new Dictionary<Transform, float>();
    readonly Dictionary<Transform, Rect> walkArea = new Dictionary<Transform, Rect>();   // each visitor stays in one rect

    /// <summary>True while a festival runs and p is inside it (vehicles and street obstacles keep out).</summary>
    public static bool Covers(Vector2 p)
    {
        if (!IsOn) return false;
        Rect[] areas = Instance.sites[Instance.tonight].areas;
        if (areas != null) foreach (Rect r in areas) if (r.Contains(p)) return true;
        return false;
    }

    /// <summary>True while a festival is running right now.</summary>
    public static bool IsOn => Instance != null && Instance.Running;

    /// <summary>Site id of tonight's festival, or null.</summary>
    public static string TonightSite => Instance != null && Instance.tonight >= 0 ? Instance.sites[Instance.tonight].id : null;

    bool Running
    {
        get
        {
            if (tonight < 0 || !WorldClock.IsActive || WorldClock.Instance.Day != tonightDay) return false;
            float hour = WorldClock.Instance.Clock / 60f;
            return hour >= hours.x && hour < hours.y && !IncidentManager.IsActive(rainIncidentId);
        }
    }

    void Awake()
    {
        Instance = this;
        ShowSite(-1);
    }

    void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    void OnEnable()
    {
        if (WorldClock.Instance != null) WorldClock.Instance.DayStarted += Roll;
    }

    void OnDisable()
    {
        if (WorldClock.Instance != null) WorldClock.Instance.DayStarted -= Roll;
    }

    void Start()
    {
        if (WorldClock.Instance != null) { WorldClock.Instance.DayStarted -= Roll; WorldClock.Instance.DayStarted += Roll; }
    }

    // A new day: festival tonight or not
    void Roll()
    {
        tonight = -1;
        rainToldToday = false;
        if (sites == null || sites.Length == 0 || UnityEngine.Random.value >= chancePerDay) return;
        Pick(UnityEngine.Random.Range(0, sites.Length));
    }

    void Pick(int index)
    {
        tonight = index;
        tonightDay = WorldClock.Instance != null ? WorldClock.Instance.Day : 0;
        Toast.Show(Loc.F(announceFormat, Loc.T(sites[index].placeName)));
    }

    /// <summary>Debug: a festival tonight at the next site (in turn), today.</summary>
    public void DebugTonight()
    {
        if (sites == null || sites.Length == 0) return;
        Pick((tonight + 1) % sites.Length);
    }

    void Update()
    {
        if (tonight >= 0 && !rainToldToday && WorldClock.IsActive && WorldClock.Instance.Day == tonightDay &&
            WorldClock.Instance.Clock / 60f >= hours.x && WorldClock.Instance.Clock / 60f < hours.y &&
            IncidentManager.IsActive(rainIncidentId))
        {
            rainToldToday = true;
            Toast.Show(Loc.T(rainCancelText));
        }

        bool run = Running;
        if (run != shown)
        {
            shown = run;
            ShowSite(run ? tonight : -1);
            if (run) Scatter(sites[tonight].areas);
            else FailUnfinished(IncidentManager.IsActive(rainIncidentId));
        }
        Walk();
        if (!run) HideOffScreen();
    }

    // The stalls are gone: errands still needing the festival fail (a walk home after it can still finish).
    // Called off by rain: they are dropped instead, so no Challenge strike for the weather.
    void FailUnfinished(bool rained)
    {
        QuestManager quest = QuestManager.Instance;
        if (quest == null) return;
        List<ErrandData> fail = new List<ErrandData>();
        foreach (ActiveErrand errand in quest.Active)
            if (errand.data != null && errand.data.festivalOnly && errand.CurrentStep != null && errand.CurrentStep.NavId.StartsWith("Festival"))
                fail.Add(errand.data);
        foreach (ErrandData data in fail)
            if (rained) quest.ForgetErrand(data.errandId);
            else quest.ForceFail(data);
    }

    readonly List<GameObject> hidden = new List<GameObject>();

    void ShowSite(int index)
    {
        foreach (GameObject go in hidden) if (go != null) go.SetActive(true);
        hidden.Clear();
        if (index >= 0 && sites[index].areas != null && hideInside != null)
            foreach (Transform t in FindObjectsByType<Transform>(FindObjectsInactive.Exclude))
            {
                if (!System.Array.Exists(hideInside, p => t.name.StartsWith(p))) continue;
                foreach (Rect r in sites[index].areas)
                    if (r.Contains(t.position)) { t.gameObject.SetActive(false); hidden.Add(t.gameObject); break; }
            }

        // Tonight's site comes up whole; when it ends (index -1) its stalls stay and go one by one once off screen
        if (sites != null)
            for (int i = 0; i < sites.Length; i++)
            {
                GameObject root = sites[i].root;
                if (root == null) continue;
                if (i == index) { root.SetActive(true); foreach (Transform c in root.transform) c.gameObject.SetActive(true); }
                else if (index >= 0 || !root.activeSelf) root.SetActive(false);
            }
        if (crowd != null && index >= 0)   // visitors come in now; when it ends they go once off screen (HideOffScreen)
            foreach (Transform t in crowd)
                if (t != null) t.gameObject.SetActive(true);
    }

    void HideOffScreen()
    {
        if (crowd != null)
            foreach (Transform t in crowd)
                if (t != null && t.gameObject.activeSelf && !WanderNetwork.OnScreen(t.position, 1f)) t.gameObject.SetActive(false);
        if (sites == null) return;
        foreach (Site site in sites)
            if (site.root != null && site.root.activeSelf)
                foreach (Transform t in site.root.transform)
                    if (t.gameObject.activeSelf && !WanderNetwork.OnScreen(t.position, 2f)) t.gameObject.SetActive(false);
    }

    // Each visitor gets a rect (bigger rects get more people) and a spot in it
    void Scatter(Rect[] areas)
    {
        if (crowd == null || areas == null || areas.Length == 0) return;
        float total = 0f;
        foreach (Rect r in areas) total += r.width * r.height;
        foreach (Transform t in crowd)
        {
            if (t == null) continue;
            float pick = UnityEngine.Random.value * total;
            Rect area = areas[areas.Length - 1];
            foreach (Rect r in areas) { pick -= r.width * r.height; if (pick <= 0f) { area = r; break; } }
            walkArea[t] = area;
            Vector2 start = RandomIn(area);
            for (int i = 0; i < 10 && WanderNetwork.OnScreen(start, 1f); i++) start = RandomIn(area);   // appear off screen
            t.position = start;
            goals[t] = RandomIn(area);
        }
    }

    void Walk()
    {
        if (crowd == null) return;
        foreach (Transform t in crowd)
        {
            if (t == null || !t.gameObject.activeSelf) continue;
            if (waitUntil.TryGetValue(t, out float until) && Time.time < until) continue;
            if (!walkArea.TryGetValue(t, out Rect area)) continue;
            if (!goals.TryGetValue(t, out Vector2 goal)) goals[t] = goal = RandomIn(area);

            Vector2 next = Vector2.MoveTowards(t.position, goal, walkSpeed * Time.deltaTime);
            if (LevelCrossing.WaitBefore(t.position, next + (goal - next).normalized * crossingLookAhead)) continue;   // train coming
            Rigidbody2D rb = t.GetComponent<Rigidbody2D>();
            if (rb != null) rb.MovePosition(next); else t.position = next;

            if (Vector2.Distance(next, goal) < 0.05f)
            {
                goals[t] = RandomIn(area);
                waitUntil[t] = Time.time + UnityEngine.Random.Range(standSeconds.x, standSeconds.y);
            }
        }
    }

    static Vector2 RandomIn(Rect r) =>
        new Vector2(UnityEngine.Random.Range(r.xMin, r.xMax), UnityEngine.Random.Range(r.yMin, r.yMax));
}
