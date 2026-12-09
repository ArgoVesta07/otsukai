using NUnit.Framework;
using UnityEngine;

public class FollowTrailTests
{
    [Test]
    public void Back_CountsFromNewest_FalseWhenTooShort()
    {
        var trail = new FollowTrail(1f, 10);
        for (int x = 0; x < 5; x++) trail.Record(new Vector2(x, 0f));

        Assert.IsTrue(trail.Back(3, out Vector2 p));
        Assert.AreEqual(new Vector2(1f, 0f), p);
        Assert.IsFalse(trail.Back(5, out _));
    }

    [Test]
    public void Record_CloserThanSpacing_Skipped()
    {
        var trail = new FollowTrail(1f, 10);

        trail.Record(Vector2.zero);
        trail.Record(new Vector2(0.5f, 0f));
        trail.Record(new Vector2(1f, 0f));

        Assert.AreEqual(2, trail.Count);
    }

    [Test]
    public void Record_PastMaxPoints_DropsOldest()
    {
        var trail = new FollowTrail(1f, 2);

        trail.Record(new Vector2(0f, 0f));
        trail.Record(new Vector2(1f, 0f));
        trail.Record(new Vector2(2f, 0f));

        Assert.AreEqual(2, trail.Count);
        Assert.IsTrue(trail.Next(new Vector2(-5f, 0f), 0.1f, out Vector2 first));
        Assert.AreEqual(new Vector2(1f, 0f), first);
    }

    [Test]
    public void Next_FollowsPathInOrder()
    {
        // Player went around a corner: right, then up
        var trail = new FollowTrail(1f, 10);
        trail.Record(new Vector2(1f, 0f));
        trail.Record(new Vector2(2f, 0f));
        trail.Record(new Vector2(2f, 1f));

        trail.Next(Vector2.zero, 0.1f, out Vector2 a);
        Assert.AreEqual(new Vector2(1f, 0f), a);

        trail.Next(new Vector2(1f, 0f), 0.1f, out Vector2 b);   // reached the first point
        Assert.AreEqual(new Vector2(2f, 0f), b);
    }

    [Test]
    public void Next_EmptyTrail_FalseAndStays()
    {
        var trail = new FollowTrail(1f, 10);

        Assert.IsFalse(trail.Next(new Vector2(3f, 4f), 0.1f, out Vector2 target));
        Assert.AreEqual(new Vector2(3f, 4f), target);
    }

    [Test]
    public void Clear_Empties()
    {
        var trail = new FollowTrail(1f, 10);
        trail.Record(Vector2.zero);

        trail.Clear();

        Assert.AreEqual(0, trail.Count);
    }
}
