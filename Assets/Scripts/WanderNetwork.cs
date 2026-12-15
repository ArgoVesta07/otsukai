using System;
using System.Collections.Generic;
using UnityEngine;

// The street graph NPCs wander on (design/npc-wander-v1.md), made by town_map.py (Town_Map_v2_wander.csv) and
// stored here by Otsukai > Town > Place Wander Network. Points are tile centres in world space; links are kept as
// one flat list (linkStart[i] .. linkStart[i + 1] are the neighbours of point i). Tags: "Door:<Target Id>", "Rest".
public class WanderNetwork : MonoBehaviour
{
    public static WanderNetwork Instance { get; private set; }

    [Header("Network (written by Place Wander Network)")]
    public Vector2[] points = new Vector2[0];
    public string[] tags = new string[0];
    public int[] linkStart = { 0 };
    public int[] links = new int[0];

    [Header("Behaviour")]
    [Tooltip("Chance that the next point is picked inside the person's favourite area (when there is one inside).")]
    [Range(0f, 1f)] public float areaBias = 0.8f;
    [Tooltip("Chance to go into a shop when reaching its door.")]
    [Range(0f, 1f)] public float shopVisitChance = 0.3f;
    [Tooltip("Seconds spent inside a shop (random between x and y).")]
    public Vector2 shopVisitSeconds = new Vector2(10f, 30f);
    [Tooltip("Chance to stop for a moment at a street point.")]
    [Range(0f, 1f)] public float pauseChance = 0.1f;
    [Tooltip("Seconds of a pause (random between x and y). Rest points (benches) use twice as long.")]
    public Vector2 pauseSeconds = new Vector2(2f, 5f);
    [Tooltip("Seconds an NPC waits when blocked before it turns around.")]
    public float blockedTurnSeconds = 3f;

    void OnEnable() { Instance = this; }
    void OnDisable() { if (Instance == this) Instance = null; }

    public int Count => points.Length;

    public ArraySegment<int> Neighbours(int i) => new ArraySegment<int>(links, linkStart[i], linkStart[i + 1] - linkStart[i]);

    public bool IsDoor(int i) => tags[i] != null && tags[i].StartsWith("Door:");
    public bool IsRest(int i) => tags[i] == "Rest";

    /// <summary>Nearest point to p (optionally only points matching the filter); -1 when none.</summary>
    public int Nearest(Vector2 p, Func<int, bool> filter = null)
    {
        int best = -1; float bestD = float.MaxValue;
        for (int i = 0; i < points.Length; i++)
        {
            if (filter != null && !filter(i)) continue;
            float d = (points[i] - p).sqrMagnitude;
            if (d < bestD) { bestD = d; best = i; }
        }
        return best;
    }

    /// <summary>Walking route from -> to along the streets: from, the network points on the way, to.</summary>
    public List<Vector2> RouteTo(Vector2 from, Vector2 to)
    {
        var route = new List<Vector2> { from };
        int start = Nearest(from), end = Nearest(to);
        if (start >= 0 && end >= 0 && start != end)
        {
            List<int> path = WanderGraph.PathTo(start, i => i == end, i => Neighbours(i), Count);
            if (path != null) { route.Add(points[start]); foreach (int i in path) route.Add(points[i]); }
        }
        route.Add(to);
        return route;
    }

    /// <summary>The player's route to the tracked errand's arrow target, or null (no network, no player, no errand,
    /// or the player is inside a room). Used to put obstacles where the player is going.</summary>
    public static List<Vector2> RouteAheadOfPlayer()
    {
        PlayerMovement player = PlayerMovement.Current;
        if (Instance == null || player == null || RoomArea.At(player.transform.position) != null) return null;
        ActiveErrand tracked = QuestManager.Instance != null ? QuestManager.Instance.Tracked : null;
        NavTarget nav = tracked != null ? NavTarget.Find(tracked.CurrentNavId) : null;
        return nav != null ? Instance.RouteTo(player.transform.position, nav.transform.position) : null;
    }

    /// <summary>A street point the given distance ahead of the player: along the route to the tracked errand, else
    /// in the direction the player walks (moveDir, zero = none). Snapped to the nearest network point (street centre).
    /// False when the player is inside a room or there is no direction.</summary>
    /// <summary>offScreen: moves further ahead (up to 12 more tiles) until the point is outside the camera, false if
    /// it never is. Never a point within crossingClearance tiles of a level crossing.</summary>
    // inFestival: only points inside tonight's festival (the mikoshi); otherwise festival points are skipped
    public static bool PointAheadOfPlayer(float ahead, Vector2 moveDir, out Vector2 at, out Vector2 walk, bool offScreen = false,
                                          bool inFestival = false)
    {
        at = walk = Vector2.zero;
        PlayerMovement player = PlayerMovement.Current;
        if (player == null || RoomArea.At(player.transform.position) != null) return false;
        Vector2 p = player.transform.position;
        List<Vector2> route = RouteAheadOfPlayer();
        if (route == null && moveDir == Vector2.zero) return false;
        if (crossings == null) crossings = FindObjectsByType<LevelCrossing>(FindObjectsInactive.Exclude);
        for (float a = ahead; a <= ahead + 12f; a += 2f)
        {
            if (route != null) at = WanderGraph.PointAlong(route, a, out walk);
            else { walk = moveDir; at = p + moveDir * a; }
            if (Instance != null && Instance.Count > 0)
            {
                int i = Instance.Nearest(at, n => !NearCrossing(Instance.points[n], crossings) && Festival.Covers(Instance.points[n]) == inFestival);
                if (i < 0) return false;
                at = Instance.points[i];
            }
            else if (NearCrossing(at, crossings) || Festival.Covers(at) != inFestival) continue;
            if (!offScreen || !OnScreen(at, 3f)) return true;
        }
        return false;
    }

    const float crossingClearance = 5f;

    /// <summary>Seconds an obstacle waits before looking for a spot again when none was found.</summary>
    public const float RetrySeconds = 0.5f;

    static LevelCrossing[] crossings;   // the crossings never move or change, so found once per scene
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetCrossings() => crossings = null;
    void OnDestroy() => crossings = null;   // next scene finds its own

    static bool NearCrossing(Vector2 p, LevelCrossing[] crossings)
    {
        foreach (LevelCrossing c in crossings)
            if (c != null && Vector2.Distance(p, c.transform.position) < crossingClearance) return true;
        return false;
    }

    /// <summary>True if p is inside the main camera's view grown by margin tiles on every side.</summary>
    public static bool OnScreen(Vector2 p, float margin)
    {
        Camera cam = Camera.main;
        if (cam == null) return false;
        float h = cam.orthographicSize + margin, w = cam.orthographicSize * cam.aspect + margin;
        Vector2 c = cam.transform.position;
        return Mathf.Abs(p.x - c.x) <= w && Mathf.Abs(p.y - c.y) <= h;
    }
}

// Pure graph helpers, tested in WanderGraphTests.
public static class WanderGraph
{
    /// <summary>Picks the next point from the neighbours of the current one. Never straight back to previous unless it
    /// is the only way. With probability areaBias it picks among the neighbours inside the area (if any).</summary>
    public static int PickNext(IList<int> neighbours, int previous, Func<int, bool> insideArea, float areaBias, System.Random rnd)
    {
        if (neighbours.Count == 0) return -1;
        var forward = new List<int>();
        foreach (int n in neighbours) if (n != previous) forward.Add(n);
        if (forward.Count == 0) return previous;

        if (insideArea != null && rnd.NextDouble() < areaBias)
        {
            var inside = forward.FindAll(n => insideArea(n));
            if (inside.Count > 0) return inside[rnd.Next(inside.Count)];
        }
        return forward[rnd.Next(forward.Count)];
    }

    /// <summary>Shortest path (by links) from start to the first point matching goal, start excluded; null if none.</summary>
    public static List<int> PathTo(int start, Func<int, bool> goal, Func<int, IList<int>> neighbours, int count)
    {
        var from = new int[count];
        for (int i = 0; i < count; i++) from[i] = -2;
        from[start] = -1;
        var queue = new Queue<int>();
        queue.Enqueue(start);
        while (queue.Count > 0)
        {
            int c = queue.Dequeue();
            if (goal(c))
            {
                var path = new List<int>();
                for (int v = c; v != start; v = from[v]) path.Add(v);
                path.Reverse();
                return path;
            }
            foreach (int n in neighbours(c))
                if (from[n] == -2) { from[n] = c; queue.Enqueue(n); }
        }
        return null;
    }

    /// <summary>Distance along the route to the point of the route closest to p, or -1 when p is more than maxOff
    /// away from the route.</summary>
    public static float AlongDistance(IList<Vector2> route, Vector2 p, float maxOff)
    {
        float walked = 0f, best = -1f, bestOff = maxOff;
        for (int i = 0; i + 1 < route.Count; i++)
        {
            Vector2 a = route[i], ab = route[i + 1] - a;
            float len = ab.magnitude;
            float t = len > 0f ? Mathf.Clamp(Vector2.Dot(p - a, ab) / len, 0f, len) : 0f;
            float off = Vector2.Distance(p, a + (len > 0f ? ab / len * t : Vector2.zero));
            if (off <= bestOff) { bestOff = off; best = walked + t; }
            walked += len;
        }
        return best;
    }

    /// <summary>The point the given distance along the route (clamped to its end) and the walking direction there.</summary>
    public static Vector2 PointAlong(IList<Vector2> route, float distance, out Vector2 direction)
    {
        direction = Vector2.right;
        for (int i = 0; i + 1 < route.Count; i++)
        {
            Vector2 ab = route[i + 1] - route[i];
            float len = ab.magnitude;
            if (len <= 0f) continue;
            direction = ab / len;
            if (distance <= len) return route[i] + direction * distance;
            distance -= len;
        }
        return route[route.Count - 1];
    }
}
