using NUnit.Framework;
using UnityEngine;

public class IncidentManagerTests
{
    IncidentData rain;
    IncidentData road;

    [SetUp]
    public void SetUp()
    {
        IncidentManager.EndAll();
        rain = Make("Rain", 0.85f, "Umbrella");
        road = Make("RoadWorks", 1f, "");
    }

    [TearDown]
    public void TearDown()
    {
        IncidentManager.EndAll();
        Object.DestroyImmediate(rain);
        Object.DestroyImmediate(road);
        TestErrands.DestroyAll();
    }

    static ErrandData Errand(params string[] targets)
    {
        ErrandData e = TestErrands.Make("Errand");
        e.steps = new ErrandStep[targets.Length];
        for (int i = 0; i < targets.Length; i++) e.steps[i] = new ErrandStep { targetId = targets[i] };
        return e;
    }

    static IncidentData Make(string id, float speed, string counter)
    {
        IncidentData d = ScriptableObject.CreateInstance<IncidentData>();
        d.incidentId = id;
        d.playerSpeedFactor = speed;
        d.counterItemId = counter;
        return d;
    }

    [Test]
    public void QueueSeconds_BusyCounterActive_WaitAtListedTargetOnly()
    {
        road.queueTargetIds = new[] { "Konbini" };
        road.queueSeconds = 6f;
        IncidentManager.Begin(road, false);

        Assert.AreEqual(6f, IncidentManager.QueueSeconds("Konbini"));
        Assert.AreEqual(0f, IncidentManager.QueueSeconds("Library"));
    }

    [Test]
    public void IsSoldOut_ListedShopAndItem_OnlyThere()
    {
        road.soldOutShopId = "Supermarket";
        road.soldOutItemIds = new[] { "Egg" };
        IncidentManager.Begin(road, false);

        Assert.IsTrue(IncidentManager.IsSoldOut("Supermarket", "Egg"));
        Assert.IsFalse(IncidentManager.IsSoldOut("Konbini", "Egg"));
        Assert.IsFalse(IncidentManager.IsSoldOut("Supermarket", "Milk"));
    }

    [Test]
    public void QueueSeconds_NothingActive_Zero()
    {
        Assert.AreEqual(0f, IncidentManager.QueueSeconds("Konbini"));
    }

    [Test]
    public void PlayerSpeedFactor_NothingActive_One()
    {
        Assert.AreEqual(1f, IncidentManager.PlayerSpeedFactor(id => false));
    }

    [Test]
    public void PlayerSpeedFactor_Rain_Slows()
    {
        IncidentManager.Begin(rain, false);

        Assert.AreEqual(0.85f, IncidentManager.PlayerSpeedFactor(id => false));
    }

    [Test]
    public void PlayerSpeedFactor_RainWithUmbrella_One()
    {
        IncidentManager.Begin(rain, false);

        Assert.AreEqual(1f, IncidentManager.PlayerSpeedFactor(id => id == "Umbrella"));
    }

    [Test]
    public void PlayerSpeedFactor_IncidentWithoutSlowdown_One()
    {
        IncidentManager.Begin(road, false);

        Assert.AreEqual(1f, IncidentManager.PlayerSpeedFactor(null));
    }

    [Test]
    public void PlayerSpeedFactor_TestIncidentWithoutData_Ignored()
    {
        IncidentManager.Begin("Test");

        Assert.AreEqual(1f, IncidentManager.PlayerSpeedFactor(null));
    }

    [Test]
    public void PlayerSpeedFactor_AfterEnd_One()
    {
        IncidentManager.Begin(rain, false);
        IncidentManager.End("Rain", false);

        Assert.AreEqual(1f, IncidentManager.PlayerSpeedFactor(id => false));
    }

    [Test]
    public void IsClosed_ShopClosedWhileActive_True()
    {
        road.closedTargetIds = new[] { "Konbini" };
        IncidentManager.Begin(road, false);

        Assert.IsTrue(IncidentManager.IsClosed("Konbini"));
        Assert.IsFalse(IncidentManager.IsClosed("Bakery"));
    }

    [Test]
    public void IsClosed_AfterEnd_False()
    {
        road.closedTargetIds = new[] { "Konbini" };
        IncidentManager.Begin(road, false);
        IncidentManager.End("RoadWorks", false);

        Assert.IsFalse(IncidentManager.IsClosed("Konbini"));
    }

    [Test]
    public void Blocks_ErrandGoingToClosedShop_True()
    {
        road.closedTargetIds = new[] { "Konbini" };
        IncidentManager.Begin(road, false);

        Assert.IsTrue(IncidentManager.Blocks(Errand("Konbini", "Giver")));
        Assert.IsFalse(IncidentManager.Blocks(Errand("Bakery", "Giver")));
    }

    [Test]
    public void Blocks_NavTargetCounts_True()
    {
        road.closedTargetIds = new[] { "Cafe" };
        ErrandData e = Errand("");
        e.steps[0].navTargetId = "Cafe";

        Assert.IsTrue(road.Blocks(e));
    }

    [Test]
    public void Blocks_NoClosedTargets_False()
    {
        Assert.IsFalse(rain.Blocks(Errand("Konbini")));
        Assert.IsFalse(rain.Closes(""));
        Assert.IsFalse(rain.Blocks(null));
    }

    [Test]
    public void CanStartAt_OnlyInsideItsHours()
    {
        road.hours = new[] { new Vector2(15f, 18f) };

        Assert.IsFalse(road.CanStartAt(14.9f, null));
        Assert.IsTrue(road.CanStartAt(15f, null));
        Assert.IsFalse(road.CanStartAt(18f, null));
    }

    [Test]
    public void CanStartAt_ErrandBound_OnlyWhileThatErrandRuns()
    {
        rain.onlyDuringErrandId = "WalkThePet";

        Assert.IsFalse(rain.CanStartAt(10f, id => false));
        Assert.IsTrue(rain.CanStartAt(10f, id => id == "WalkThePet"));
        Assert.IsTrue(road.CanStartAt(10f, null));   // no hours, no errand = any time
    }
}
