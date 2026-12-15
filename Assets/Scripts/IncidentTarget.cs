using System.Collections.Generic;
using UnityEngine;

// Something in the scene that changes while an incident is active.
// Example: road block -> "Show While Active" = a barrier object with a collider.
// Example: shop busy  -> "Hide While Active" = the shelf's trigger, "Show While Active" = a "Closed" sign.
// Put this on an object that stays active (not on one of the objects it switches).
public class IncidentTarget : MonoBehaviour
{
    [Tooltip("Must match the Incident Id of the IncidentData asset.")]
    public string incidentId = "RoadClosed";

    public GameObject[] showWhileActive;
    public GameObject[] hideWhileActive;

    [Tooltip("Show only one of Show While Active, picked at random each time the incident starts " +
             "(e.g. road works at one of several spots).")]
    public bool pickOneAtRandom;

    [Tooltip("With Pick One At Random: pick the spot ahead of the player instead: on the walking route to the " +
             "tracked errand, Near Min to Near Max tiles along it (else the spot closest to the straight line), so " +
             "the player really runs into it.")]
    public bool pickNearPlayer;
    public float nearMin = 8f;
    public float nearMax = 20f;

    bool wasOn;
    int picked = -1;

    void OnEnable()
    {
        IncidentManager.Changed += Apply;
        Apply();   // also correct after entering a scene while the incident is already running
    }

    void OnDisable()
    {
        IncidentManager.Changed -= Apply;
    }

    int PickNearPlayer()
    {
        PlayerMovement player = PlayerMovement.Current;
        if (player == null) return Random.Range(0, showWhileActive.Length);

        Vector2[] spots = new Vector2[showWhileActive.Length];
        for (int i = 0; i < spots.Length; i++)
            spots[i] = showWhileActive[i] != null && !Festival.Covers(showWhileActive[i].transform.position)
                ? (Vector2)showWhileActive[i].transform.position : new Vector2(1e6f, 1e6f);   // never inside the festival

        List<Vector2> route = WanderNetwork.RouteAheadOfPlayer();
        int onRoute = route != null ? PickOnRoute(route, spots, nearMin, nearMax) : -1;
        if (onRoute >= 0) return onRoute;
        Vector2? goal = route != null ? route[route.Count - 1] : (Vector2?)null;
        return PickNear(player.transform.position, goal, spots, nearMin, nearMax);
    }

    // The first spot on the route (within 2 tiles of it) that is min..max along it; -1 when none.
    public static int PickOnRoute(IList<Vector2> route, Vector2[] spots, float min, float max)
    {
        int best = -1;
        float bestAlong = float.MaxValue;
        for (int i = 0; i < spots.Length; i++)
        {
            float along = WanderGraph.AlongDistance(route, spots[i], 2f);
            if (along >= min && along <= max && along < bestAlong) { bestAlong = along; best = i; }
        }
        return best;
    }

    // Index of the spot the player will run into: among spots min..max away, the one closest to the line
    // player -> goal (no goal: the closest of them). None in that range: the closest spot at least min away, else 0.
    public static int PickNear(Vector2 player, Vector2? goal, Vector2[] spots, float min, float max)
    {
        int best = -1, fallback = -1;
        float bestScore = float.MaxValue, fallbackDistance = float.MaxValue;
        for (int i = 0; i < spots.Length; i++)
        {
            float d = Vector2.Distance(player, spots[i]);
            if (d < min) continue;
            if (d < fallbackDistance) { fallbackDistance = d; fallback = i; }
            if (d > max) continue;
            float score = goal.HasValue ? DistanceToSegment(spots[i], player, goal.Value) : d;
            if (score < bestScore) { bestScore = score; best = i; }
        }
        return best >= 0 ? best : fallback >= 0 ? fallback : 0;
    }

    static float DistanceToSegment(Vector2 p, Vector2 a, Vector2 b)
    {
        Vector2 ab = b - a;
        float t = ab.sqrMagnitude > 0f ? Mathf.Clamp01(Vector2.Dot(p - a, ab) / ab.sqrMagnitude) : 0f;
        return Vector2.Distance(p, a + ab * t);
    }

    void Apply()
    {
        bool on = IncidentManager.IsActive(incidentId);
        if (on && !wasOn && showWhileActive != null && showWhileActive.Length > 0)
            picked = pickNearPlayer ? PickNearPlayer() : Random.Range(0, showWhileActive.Length);   // same spot until it ends
        wasOn = on;

        if (showWhileActive != null)
        {
            for (int i = 0; i < showWhileActive.Length; i++)
            {
                GameObject go = showWhileActive[i];
                if (go != null) go.SetActive(on && (!pickOneAtRandom || i == picked));
            }
        }

        if (hideWhileActive != null)
        {
            foreach (GameObject go in hideWhileActive)
                if (go != null) go.SetActive(!on);
        }
    }
}
