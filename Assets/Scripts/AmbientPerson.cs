using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// An ambient townsperson (design/ambient-people-v1.md, design/npc-wander-v1.md). Three ways to move:
// - Wander on: random walk on the WanderNetwork, mostly inside its favourite Area, sometimes into a shop for a while;
// - two or more Points: back and forth along them, resting at each end;
// - Roam on: walks to random free spots inside its Area (or the room it is in) and waits there (family at home);
//   with a Home Id it also goes out of that home for a while (roams in front of the door) and back in;
// - one Point: stands still.
// Errands win: while the NPC is the target of a running errand step, or walks along as a companion (Follower), it
// does not move by itself.
// Before each step it checks the half tile ahead for solid colliders (player, crossing barriers,
// road works; other people do not count): blocked = wait, and after a while turn around. Talking is the NPC component's speech bubble.
// Showing / hiding by the clock is asked by AmbientSchedule on the parent (EnterTown / LeaveTown).
public class AmbientPerson : MonoBehaviour
{
    [Tooltip("Route in world space. One point = stands still. Ignored while Wander is on (except the first point = start).")]
    public Vector2[] points;
    [Tooltip("Tiles per second.")]
    public float speed = 2f;
    [Tooltip("Seconds of rest at each end of the route (random between x and y).")]
    public Vector2 waitAtEnds = new Vector2(1f, 3f);
    [Tooltip("Hour ranges when the person is out (see AmbientHours). Empty = always.")]
    public Vector2[] hours;
    [Tooltip("Ticked = out only on weekdays.")]
    public bool weekdaysOnly;
    [Tooltip("Ticked = out only on Saturday and Sunday.")]
    public bool weekendsOnly;
    [Tooltip("Walk around town on the WanderNetwork instead of a fixed route.")]
    public bool wander;
    [Tooltip("Favourite area (world rect) while wandering; zero size = the whole town.")]
    public Rect area;
    [Tooltip("Walk between random free spots inside Area (zero size = the room it starts in) and wait there.")]
    public bool roam;
    [Tooltip("Seconds of rest at each roam spot (random between x and y).")]
    public Vector2 roamWait = new Vector2(5f, 15f);
    [Header("Home (roam)")]
    [Tooltip("Roam: goes in and out of this home through its door (NavTargets <id>/In and <id>/Out). Empty = stays in its room.")]
    public string homeId = "";
    [Tooltip("Seconds inside before going out, and outside before going back in (random between x and y).")]
    public Vector2 insideSeconds = new Vector2(40f, 90f), outsideSeconds = new Vector2(20f, 45f);
    [Tooltip("Outside it roams within this many tiles of the door.")]
    public float outsideRange = 5f;
    [Tooltip("How far ahead (tiles) it looks for something in the way, and how wide.")]
    public float lookAhead = 0.5f, lookRadius = 0.3f;
    [Tooltip("Seconds to fade out at the house door and in on the other side.")]
    public float doorFadeSeconds = 0.25f;
    [Tooltip("Objects under this root (street decor) are walked around instead of waited for.")]
    public string walkAroundRoot = "Town Trees";

    /// <summary>Set by errand logic: stand still where you are (e.g. you are the target of the active step).</summary>
    [System.NonSerialized] public bool holdStill;

    public bool Leaving { get; private set; }

    int target = 1, dir = 1;                 // route
    int cur = -1, prev = -1, next = -1;      // wander
    Vector2 roamGoal; bool hasRoamGoal; RoomArea homeRoom;   // roam
    float homeLeft; bool toDoor; NavTarget homeIn, homeOut;    // home in / out
    float awayUntil = -1f; int awayDay;                        // dropped off somewhere (school): out of sight until this hour
    NPC npc; Follower follower;
    List<int> exitPath;
    float waitLeft, shopLeft, blockedFor;
    bool fading;
    int sideSign = 1;
    bool hiddenInShop;
    System.Random rnd;
    readonly Collider2D[] hits = new Collider2D[8];
    readonly RaycastHit2D[] castHits = new RaycastHit2D[8];

    WanderNetwork Net => WanderNetwork.Instance;
    bool Wandering => wander && Net != null && Net.Count > 0;

    void Awake()
    {
        rnd = new System.Random(Random.Range(0, int.MaxValue));   // own seed per person
        npc = GetComponent<NPC>();
        follower = GetComponent<Follower>();
    }

    void Start()
    {
        if (Wandering && cur < 0) StartAt(Net.Nearest(transform.position));
        if (roam) { homeRoom = RoomArea.At(transform.position); waitLeft = Rand(roamWait); }
        if (roam && !string.IsNullOrEmpty(homeId)) FindHome();
    }

    /// <summary>True while a running errand needs this NPC where it is (step target, or walking along).</summary>
    public bool HeldByErrand
    {
        get
        {
            if (follower != null && follower.IsFollowing) return true;
            QuestManager quest = QuestManager.Instance;
            return quest != null && npc != null && (quest.IsCurrentTarget(npc.targetId) || quest.HasCompanion(npc.targetId));
        }
    }

    /// <summary>The NPC with this Target Id goes out of sight where it is (dropped at school) until the clock
    /// reaches hour, or the next day, then it is back at home.</summary>
    public static void SendAway(string npcId, float hour)
    {
        if (string.IsNullOrEmpty(npcId)) return;
        foreach (AmbientPerson p in FindObjectsByType<AmbientPerson>())
        {
            if (p.npc == null || p.npc.targetId != npcId) continue;
            p.awayUntil = hour;
            p.awayDay = WorldClock.Instance != null ? WorldClock.Instance.Day : 0;
            p.SetVisible(false);
        }
    }

    void OnEnable()
    {
        if (fading) { fading = false; SetAlpha(1f); }   // switched off halfway through a door
    }

    void Update()
    {
        if (fading) return;
        float dt = Time.deltaTime;
        if (awayUntil >= 0f)
        {
            WorldClock clock = WorldClock.Instance;
            bool back = clock == null || clock.Day != awayDay || clock.Clock >= awayUntil * 60f || HeldByErrand;
            if (!back) return;
            awayUntil = -1f;
            if (homeIn != null) transform.position = homeIn.transform.position;   // came home
            SetVisible(true);
            waitLeft = Rand(roamWait);
            return;
        }
        if (HeldByErrand)
        {
            if (hiddenInShop) { shopLeft = 0f; SetVisible(true); }   // come out of the shop at once
            return;
        }
        if (shopLeft > 0f) { shopLeft -= dt; if (shopLeft <= 0f) SetVisible(true); return; }
        if (waitLeft > 0f) { waitLeft -= dt; return; }
        if (holdStill || InteractionState.IsInteracting) return;

        Vector2 pos = transform.position;
        Vector2 goal;
        if (roam)
        {
            if (Homed) HomeRoutine(pos, dt);
            if (toDoor) goal = DoorSpot;
            else
            {
                if (!hasRoamGoal && !PickRoamGoal(pos)) { waitLeft = Rand(roamWait); return; }
                goal = roamGoal;
            }
        }
        else if (Wandering) { if (next < 0) return; goal = Net.points[next]; }
        else if (points != null && points.Length >= 2) goal = points[target];
        else return;

        Vector2 way = goal - pos;
        if (way.sqrMagnitude > 0.0001f && LevelCrossing.WaitBefore(pos, pos + way.normalized * lookAhead)) return;   // wait for the train

        if (Blocked(pos, goal - pos, out bool decor))
        {
            if (decor && SideStep(pos, goal - pos, dt)) { blockedFor = 0f; return; }   // around a bench or a taxi
            blockedFor += dt;
            float limit = Net != null ? Net.blockedTurnSeconds : 3f;
            if (blockedFor >= limit)
            {
                blockedFor = 0f;
                if (toDoor) GoThroughDoor();   // can't get to the door: just go through
                else if (roam) hasRoamGoal = false;
                else TurnAround();
            }
            return;
        }
        blockedFor = 0f;

        if (roam)
        {
            transform.position = Vector2.MoveTowards(pos, goal, speed * dt);
            if (((Vector2)transform.position - goal).sqrMagnitude < 0.0001f)
            {
                if (toDoor) GoThroughDoor();
                else { hasRoamGoal = false; waitLeft = Rand(roamWait); }
            }
            return;
        }
        if (!Wandering)
        {
            bool turned;
            transform.position = AmbientRoute.Step(points, pos, speed * dt, ref target, ref dir, out turned);
            if (turned) waitLeft = Rand(waitAtEnds);
            return;
        }

        Vector2 moved = Vector2.MoveTowards(pos, goal, speed * dt);
        transform.position = moved;
        if ((moved - goal).sqrMagnitude < 0.0001f) Arrive(next);
    }

    // ---- schedule

    /// <summary>Called when its hours start: wanderers appear at a door in their area, others just show.</summary>
    public void EnterTown()
    {
        Leaving = false; exitPath = null; shopLeft = 0f; waitLeft = 0f;
        gameObject.SetActive(true);
        if (TryGetComponent(out NPC npc)) npc.enabled = true;
        SetVisible(true);
        if (!Wandering) return;
        int door = RandomDoor();
        if (door >= 0) { transform.position = Net.points[door]; StartAt(door); }
    }

    /// <summary>Called when its hours end: wanderers walk to the nearest door and disappear there.</summary>
    public void LeaveTown()
    {
        if (HeldByErrand) return;   // the schedule asks again next check
        if (!Wandering || hiddenInShop || next < 0) { gameObject.SetActive(false); return; }
        Leaving = true;
        if (TryGetComponent(out NPC npc)) npc.enabled = false;   // on the way home: no chat
        exitPath = Net.IsDoor(next) ? new List<int>()
                 : WanderGraph.PathTo(next, Net.IsDoor, i => Net.Neighbours(i), Net.Count);
        if (exitPath == null) { Leaving = false; gameObject.SetActive(false); }
    }

    // ---- wandering

    void StartAt(int point)
    {
        if (point < 0) return;
        cur = point; prev = -1;
        next = Pick();
    }

    void Arrive(int point)
    {
        prev = cur; cur = point;
        if (Leaving)
        {
            if (exitPath.Count == 0) { Leaving = false; gameObject.SetActive(false); return; }
            next = exitPath[0]; exitPath.RemoveAt(0);
            return;
        }
        if (Net.IsDoor(cur) && rnd.NextDouble() < Net.shopVisitChance) { SetVisible(false); shopLeft = Rand(Net.shopVisitSeconds); }
        else if (Net.IsRest(cur)) waitLeft = 2f * Rand(Net.pauseSeconds);
        else if (rnd.NextDouble() < Net.pauseChance) waitLeft = Rand(Net.pauseSeconds);
        next = Pick();
    }

    int Pick()
    {
        System.Func<int, bool> inside = area.width > 0f && area.height > 0f ? i => area.Contains(Net.points[i]) : (System.Func<int, bool>)null;
        return WanderGraph.PickNext(Net.Neighbours(cur), prev, inside, Net.areaBias, rnd);
    }

    int RandomDoor()
    {
        var doors = new List<int>();
        for (int i = 0; i < Net.Count; i++)
            if (Net.IsDoor(i) && (area.width <= 0f || area.Contains(Net.points[i]))) doors.Add(i);
        if (doors.Count == 0) return Net.Nearest(area.width > 0f ? area.center : (Vector2)transform.position, Net.IsDoor);
        return doors[rnd.Next(doors.Count)];
    }

    void TurnAround()
    {
        if (Wandering)
        {
            if (cur < 0) return;
            int back = cur; cur = next; prev = next; next = back;   // walk back to the last point, then not this way again
            if (Leaving) exitPath = WanderGraph.PathTo(next, Net.IsDoor, i => Net.Neighbours(i), Net.Count) ?? new List<int>();
            return;
        }
        if (points == null || points.Length < 2) return;
        dir = -dir;
        target = Mathf.Clamp(target + dir, 0, points.Length - 1);
    }

    // ---- home in / out

    bool Homed => homeIn != null && homeOut != null && homeRoom != null;
    bool Inside => homeRoom != null && homeRoom.Contains(transform.position);
    Vector2 DoorSpot => Inside ? (Vector2)homeIn.transform.position : (Vector2)homeOut.transform.position;

    void FindHome()
    {
        homeIn = NavTarget.FindExact(homeId + "/In");
        homeOut = NavTarget.FindExact(homeId + "/Out");
        if (homeOut == null)   // no outside spawn point: the town target of the home (its door)
            foreach (NavTarget t in FindObjectsByType<NavTarget>(FindObjectsInactive.Exclude))
                if (t.targetId == homeId && RoomArea.At(t.transform.position) == null) { homeOut = t; break; }
        if (homeIn != null) homeRoom = RoomArea.At(homeIn.transform.position);
        homeLeft = Rand(Inside ? insideSeconds : outsideSeconds);
        if (!Homed) Debug.LogWarning("AmbientPerson '" + name + "': home '" + homeId + "' has no In / Out targets or room; stays put.", this);
    }

    // Counts down the time in / out; then heads for the door. Far from home and out of view (after an escort): back in.
    void HomeRoutine(Vector2 pos, float dt)
    {
        bool nearDoor = Vector2.Distance(pos, homeOut.transform.position) <= outsideRange + 1f;
        if (!Inside && !nearDoor)
        {
            if (!WanderNetwork.OnScreen(pos, 2f)) { transform.position = homeIn.transform.position; homeLeft = Rand(insideSeconds); }
            else toDoor = true;
            return;
        }
        if (toDoor) return;
        homeLeft -= dt;
        if (homeLeft <= 0f) { toDoor = true; hasRoamGoal = false; }
    }

    // Steps out of (or into) the home: to the spawn point on the other side of the door
    void GoThroughDoor()
    {
        if (!fading) StartCoroutine(DoorFade());
    }

    // Fades out at the door, moves to the other side, fades back in (like the player's door fade)
    IEnumerator DoorFade()
    {
        fading = true;
        for (float t = 0f; t < doorFadeSeconds; t += Time.deltaTime) { SetAlpha(1f - t / doorFadeSeconds); yield return null; }
        bool wasInside = Inside;
        transform.position = wasInside ? homeOut.transform.position : homeIn.transform.position;
        toDoor = false;
        hasRoamGoal = false;
        homeLeft = Rand(wasInside ? outsideSeconds : insideSeconds);
        waitLeft = Rand(roamWait) * 0.3f;
        for (float t = 0f; t < doorFadeSeconds; t += Time.deltaTime) { SetAlpha(t / doorFadeSeconds); yield return null; }
        SetAlpha(1f);
        fading = false;
    }

    void SetAlpha(float a)
    {
        foreach (SpriteRenderer r in GetComponentsInChildren<SpriteRenderer>(true)) { Color c = r.color; c.a = a; r.color = c; }
    }

    // Blocked by street decor: try a step sideways (the side that worked last time first). False = both sides blocked.
    bool SideStep(Vector2 pos, Vector2 heading, float dt)
    {
        Vector2 side = new Vector2(-heading.y, heading.x).normalized;
        for (int k = 0; k < 2; k++, sideSign = -sideSign)
            if (!Blocked(pos, side * sideSign, out _))
            {
                transform.position = pos + side * sideSign * speed * dt;
                return true;
            }
        return false;
    }

    // ---- roaming

    // A random point inside the area / home room that can be reached in a straight line. False = none found.
    // shortcut: brought outside its home room (escort), it stands still there; add a walk home if that looks odd.
    bool PickRoamGoal(Vector2 pos)
    {
        Rect box;
        if (area.width > 0f && area.height > 0f) box = area;
        else if (Homed && !Inside)
        {
            Vector2 door = homeOut.transform.position;
            box = new Rect(door.x - outsideRange, door.y - outsideRange, 2f * outsideRange, 2f * outsideRange);
        }
        else if (homeRoom != null && homeRoom.Contains(pos)) box = new Rect(homeRoom.Center - homeRoom.size / 2f + Vector2.one, homeRoom.size - 2f * Vector2.one);
        else return false;
        if (!box.Contains(pos)) return false;

        for (int tries = 0; tries < 8; tries++)
        {
            Vector2 p = new Vector2(box.x + (float)rnd.NextDouble() * box.width, box.y + (float)rnd.NextDouble() * box.height);
            Vector2 d = p - pos;
            if (d.magnitude < 1f || !ClearLine(pos, d)) continue;
            roamGoal = p; hasRoamGoal = true;
            return true;
        }
        return false;
    }

    bool ClearLine(Vector2 from, Vector2 delta)
    {
        int n = Physics2D.CircleCast(from, lookRadius, delta.normalized, ContactFilter2D.noFilter, castHits, delta.magnitude + lookRadius);
        for (int i = 0; i < n; i++)
            if (!castHits[i].collider.isTrigger && !castHits[i].collider.transform.IsChildOf(transform)) return false;
        return true;
    }

    // ---- helpers

    // decor = only street decor (walkAroundRoot) is in the way, nothing that moves or must be waited for
    bool Blocked(Vector2 pos, Vector2 heading, out bool decor)
    {
        decor = false;
        float dist = heading.magnitude;
        if (dist < 0.001f) return false;
        Vector2 probe = pos + heading / dist * Mathf.Min(lookAhead, dist);
        int n = Physics2D.OverlapCircle(probe, lookRadius, ContactFilter2D.noFilter, hits);
        bool blocked = false, other = false;
        for (int i = 0; i < n; i++)
            if (!hits[i].isTrigger && !hits[i].transform.IsChildOf(transform)
                && hits[i].GetComponentInParent<AmbientPerson>() == null)   // people pass each other, so no queues
            {
                blocked = true;
                if (hits[i].transform.root.name != walkAroundRoot) other = true;
            }
        decor = blocked && !other;
        return blocked;
    }

    void SetVisible(bool on)
    {
        hiddenInShop = !on;
        foreach (Renderer r in GetComponentsInChildren<Renderer>(true)) r.enabled = on;
        foreach (Collider2D c in GetComponentsInChildren<Collider2D>(true)) c.enabled = on;
    }

    float Rand(Vector2 range) => range.x + (float)rnd.NextDouble() * (range.y - range.x);
}

// Pure helpers, tested in AmbientPeopleTests.
public static class AmbientRoute
{
    /// <summary>Moves from pos toward points[target] by up to step; at the last / first point it turns around
    /// (target and dir change, turned = true).</summary>
    public static Vector2 Step(Vector2[] points, Vector2 pos, float step, ref int target, ref int dir, out bool turned)
    {
        turned = false;
        Vector2 next = Vector2.MoveTowards(pos, points[target], step);
        if ((next - points[target]).sqrMagnitude > 0.0001f) return next;

        if (target + dir < 0 || target + dir >= points.Length) { dir = -dir; turned = true; }
        target += dir;
        return next;
    }
}

public static class AmbientHours
{
    /// <summary>True when hour (0–24, fractional) is inside one of the ranges. (22, 6) wraps past midnight.
    /// No ranges = always out.</summary>
    public static bool IsOut(Vector2[] ranges, float hour)
    {
        if (ranges == null || ranges.Length == 0) return true;
        foreach (Vector2 r in ranges)
        {
            bool inside = r.x <= r.y ? hour >= r.x && hour < r.y : hour >= r.x || hour < r.y;
            if (inside) return true;
        }
        return false;
    }
}
