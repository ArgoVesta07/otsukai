using System.Collections.Generic;
using NUnit.Framework;

public class WanderGraphTests
{
    // 0 - 1 - 2 - 3, and 1 - 4 (a branch); 3 and 4 are dead ends
    static readonly int[][] Graph = { new[] { 1 }, new[] { 0, 2, 4 }, new[] { 1, 3 }, new[] { 2 }, new[] { 1 } };
    static IList<int> N(int i) => Graph[i];

    [Test]
    public void PickNext_NeverStraightBack_UnlessDeadEnd()
    {
        var rnd = new System.Random(1);
        for (int k = 0; k < 50; k++) Assert.AreNotEqual(0, WanderGraph.PickNext(N(1), 0, null, 0.8f, rnd));
        Assert.AreEqual(2, WanderGraph.PickNext(N(3), 2, null, 0.8f, rnd));
    }

    [Test]
    public void PickNext_AreaBias_PrefersInside()
    {
        var rnd = new System.Random(7);
        int inside = 0;
        for (int k = 0; k < 1000; k++) if (WanderGraph.PickNext(N(1), 0, n => n == 4, 0.8f, rnd) == 4) inside++;
        // 80% forced inside + half of the other 20% by chance = about 90%
        Assert.That(inside, Is.InRange(850, 950));
    }

    [Test]
    public void PathTo_FindsShortestPath_StartExcluded()
    {
        List<int> path = WanderGraph.PathTo(0, n => n == 3, N, Graph.Length);
        CollectionAssert.AreEqual(new[] { 1, 2, 3 }, path);
    }

    [Test]
    public void PathTo_NoGoal_Null()
    {
        Assert.IsNull(WanderGraph.PathTo(0, n => n == 99, N, Graph.Length));
    }
}
