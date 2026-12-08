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
}
