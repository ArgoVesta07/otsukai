using NUnit.Framework;
using UnityEngine;

public class DoorHoursTests
{
    GameObject made;

    Door MakeDoor(params Vector2[] hours)
    {
        made = new GameObject("TestDoor");
        Door door = made.AddComponent<Door>();
        door.openHours = hours;
        return door;
    }

    [TearDown]
    public void TearDown()
    {
        if (made != null) Object.DestroyImmediate(made);
    }

    [Test]
    public void NoHours_AlwaysOpen()
    {
        Door door = MakeDoor();
        Assert.IsTrue(door.IsOpenAt(3f));
        Assert.IsTrue(door.IsOpenAt(23f));
    }

    [Test]
    public void DayHours_OpenInsideOnly()
    {
        Door door = MakeDoor(new Vector2(9f, 17f));
        Assert.IsFalse(door.IsOpenAt(8.9f));
        Assert.IsTrue(door.IsOpenAt(9f));
        Assert.IsFalse(door.IsOpenAt(17f));
        Assert.IsTrue(door.IsOpenAt(24f + 10f));   // past midnight wraps to 10:00
    }

    [Test]
    public void UnknownPlace_CountsAsOpen()
    {
        Assert.IsTrue(Door.OpenBetween("NoSuchPlace", 0f, 1f));
    }

    [Test]
    public void HourVisibility_ShowsOnlyInsideItsHours()
    {
        made = new GameObject("TestPiece");
        HourVisibility hv = made.AddComponent<HourVisibility>();
        hv.hours = new[] { new Vector2(18f, 22f) };
        Assert.IsFalse(hv.ShouldShow(12f));
        Assert.IsTrue(hv.ShouldShow(19f));
        hv.placeId = "NoSuchPlace";          // unknown place counts as open
        hv.whileClosed = true;
        Assert.IsFalse(hv.ShouldShow(19f));
    }
}
