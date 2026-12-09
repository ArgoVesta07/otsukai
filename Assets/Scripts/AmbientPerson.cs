using UnityEngine;

// An ambient townsperson (design/ambient-people-v1.md). With two or more points it walks back and forth along them,
// waits a moment at each end, and stops while the player is right in front (it never pushes). Talking is the NPC
// component's speech bubble. Showing / hiding by the clock is done by AmbientSchedule on the parent, because a
// hidden object can't update itself.
public class AmbientPerson : MonoBehaviour
{
    [Tooltip("Route in world space. One point = stands still.")]
    public Vector2[] points;
    [Tooltip("Tiles per second.")]
    public float speed = 2f;
    [Tooltip("Seconds of rest at each end of the route (random between x and y).")]
    public Vector2 waitAtEnds = new Vector2(1f, 3f);
    [Tooltip("Stops when the player is closer than this (tiles) and in front of it.")]
    public float stopDistance = 1.4f;
    [Tooltip("Hour ranges when the person is out (see AmbientHours). Empty = always.")]
    public Vector2[] hours;

    int target = 1, dir = 1;
    float waitLeft;
    static Transform player;

    void Update()
    {
        if (points == null || points.Length < 2) return;
        if (waitLeft > 0f) { waitLeft -= Time.deltaTime; return; }

        Vector2 pos = transform.position;
        Vector2 heading = points[target] - pos;
        if (Blocked(pos, heading) || InteractionState.IsInteracting) return;

        bool turned;
        transform.position = AmbientRoute.Step(points, pos, speed * Time.deltaTime, ref target, ref dir, out turned);
        if (turned) waitLeft = Random.Range(waitAtEnds.x, waitAtEnds.y);
    }

    bool Blocked(Vector2 pos, Vector2 heading)
    {
        if (player == null)
        {
            PlayerMovement p = FindAnyObjectByType<PlayerMovement>();
            if (p == null) return false;
            player = p.transform;
        }
        Vector2 toPlayer = (Vector2)player.position - pos;
        return toPlayer.sqrMagnitude < stopDistance * stopDistance && Vector2.Dot(toPlayer, heading) > 0f;
    }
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
