using NUnit.Framework;
using UnityEngine;

public class AmbientPeopleTests
{
    static readonly Vector2[] Route = { new Vector2(0, 0), new Vector2(4, 0) };

    [Test]
    public void Step_MovesTowardTarget()
    {
        int target = 1, dir = 1;
        Vector2 p = AmbientRoute.Step(Route, Vector2.zero, 1f, ref target, ref dir, out bool turned);
        Assert.AreEqual(new Vector2(1, 0), p);
        Assert.IsFalse(turned);
        Assert.AreEqual(1, target);
    }

    [Test]
    public void Step_AtLastPoint_TurnsBack()
    {
        int target = 1, dir = 1;
        AmbientRoute.Step(Route, new Vector2(3.5f, 0), 1f, ref target, ref dir, out bool turned);
        Assert.IsTrue(turned);
        Assert.AreEqual(0, target);
        Assert.AreEqual(-1, dir);
    }

    [Test]
    public void Step_AtFirstPoint_TurnsForward()
    {
        int target = 0, dir = -1;
        AmbientRoute.Step(Route, new Vector2(0.5f, 0), 1f, ref target, ref dir, out bool turned);
        Assert.IsTrue(turned);
        Assert.AreEqual(1, target);
        Assert.AreEqual(1, dir);
    }

    [Test]
    public void IsOut_Ranges()
    {
        Vector2[] h = { new Vector2(7, 9), new Vector2(14, 17) };
        Assert.IsTrue(AmbientHours.IsOut(h, 8f));
        Assert.IsFalse(AmbientHours.IsOut(h, 9f));
        Assert.IsTrue(AmbientHours.IsOut(h, 16.9f));
        Assert.IsFalse(AmbientHours.IsOut(h, 20f));
    }

    [Test]
    public void IsOut_WrapsPastMidnight_AndEmptyIsAlways()
    {
        Vector2[] night = { new Vector2(22, 6) };
        Assert.IsTrue(AmbientHours.IsOut(night, 23f));
        Assert.IsTrue(AmbientHours.IsOut(night, 2f));
        Assert.IsFalse(AmbientHours.IsOut(night, 12f));
        Assert.IsTrue(AmbientHours.IsOut(new Vector2[0], 12f));
    }
}
