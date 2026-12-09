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
}
