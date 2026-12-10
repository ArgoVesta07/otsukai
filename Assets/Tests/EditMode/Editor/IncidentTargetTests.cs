using System.Collections.Generic;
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

public class RouteTests
{
    // east 10, then north 10
    static readonly List<Vector2> Route = new List<Vector2> { Vector2.zero, new Vector2(10, 0), new Vector2(10, 10) };

    [Test]
    public void AlongDistance_MeasuresAlongTheRoute()
    {
        Assert.AreEqual(14f, WanderGraph.AlongDistance(Route, new Vector2(10.5f, 4), 2f), 0.01f);
        Assert.AreEqual(-1f, WanderGraph.AlongDistance(Route, new Vector2(3, 6), 2f));
    }

    [Test]
    public void PointAlong_GivesPointAndDirection()
    {
        Vector2 p = WanderGraph.PointAlong(Route, 13f, out Vector2 dir);
        Assert.AreEqual(new Vector2(10, 3), p);
        Assert.AreEqual(Vector2.up, dir);
    }

    [Test]
    public void PickOnRoute_FirstSpotAheadOnTheRoute()
    {
        Vector2[] spots = { new Vector2(3, 0), new Vector2(5, 8), new Vector2(10, 12), new Vector2(10, 9) };
        Assert.AreEqual(3, IncidentTarget.PickOnRoute(Route, spots, 8f, 25f));
    }
}
