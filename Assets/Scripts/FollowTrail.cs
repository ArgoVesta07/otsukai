using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// The path the player walked, as points a few tiles apart, so a Follower can walk the same way instead of straight
/// through walls. Pure data (no scene), tested in Assets/Tests/EditMode.
/// </summary>
public class FollowTrail
{
    readonly List<Vector2> points = new List<Vector2>();
    readonly float spacing;
    readonly int maxPoints;

    public FollowTrail(float spacing, int maxPoints)
    {
        this.spacing = Mathf.Max(0.01f, spacing);
        this.maxPoints = Mathf.Max(1, maxPoints);
    }

    public int Count => points.Count;

    public void Clear() => points.Clear();

    /// <summary>Adds the player's position when it is at least Spacing from the last point. The oldest points
    /// are dropped past Max Points.</summary>
    public void Record(Vector2 playerPos)
    {
        if (points.Count > 0 && (playerPos - points[points.Count - 1]).sqrMagnitude < spacing * spacing) return;

        points.Add(playerPos);
        if (points.Count > maxPoints) points.RemoveAt(0);
    }

    /// <summary>The point Back points before the newest one (0 = newest). False when the trail is shorter.</summary>
    public bool Back(int back, out Vector2 point)
    {
        int i = points.Count - 1 - back;
        point = i >= 0 && back >= 0 ? points[i] : Vector2.zero;
        return i >= 0 && back >= 0;
    }

    /// <summary>The point to walk to next: drops the points the follower already reached (within reach).
    /// False when the trail is empty.</summary>
    public bool Next(Vector2 followerPos, float reach, out Vector2 target)
    {
        while (points.Count > 0 && (points[0] - followerPos).sqrMagnitude <= reach * reach)
            points.RemoveAt(0);

        target = points.Count > 0 ? points[0] : followerPos;
        return points.Count > 0;
    }
}
