using NUnit.Framework;
using UnityEngine;

public class IncidentTargetTests
{
    // spots along a street: too close, ahead on the way, off to the side, too far
    static readonly Vector2[] Spots = { new Vector2(3, 0), new Vector2(12, 0), new Vector2(10, 9), new Vector2(40, 0) };

    [Test]
    public void PickNear_PrefersSpotOnTheWayToTheGoal()
    {
        Assert.AreEqual(1, IncidentTarget.PickNear(Vector2.zero, new Vector2(30, 0), Spots, 8f, 20f));
    }

    [Test]
    public void PickNear_NoGoal_ClosestInRange()
    {
        Assert.AreEqual(1, IncidentTarget.PickNear(Vector2.zero, null, Spots, 8f, 20f));
    }

    [Test]
    public void PickNear_NoneInRange_ClosestBeyondMin()
    {
        Vector2[] far = { new Vector2(2, 0), new Vector2(50, 0), new Vector2(30, 0) };
        Assert.AreEqual(2, IncidentTarget.PickNear(Vector2.zero, null, far, 8f, 20f));
    }
}
