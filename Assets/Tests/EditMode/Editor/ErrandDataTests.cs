using NUnit.Framework;

public class ErrandDataTests
{
    [TearDown]
    public void TearDown() => TestErrands.DestroyAll();

    [Test]
    public void CanBeGivenBy_NullList_AnyoneMay()
    {
        ErrandData e = TestErrands.Make("Umbrella");
        e.allowedGivers = null;

        Assert.IsTrue(e.CanBeGivenBy("Ken"));
        Assert.IsTrue(e.CanBeGivenBy("Neighbor"));
    }

    [Test]
    public void CanBeGivenBy_EmptyList_AnyoneMay()
    {
        ErrandData e = TestErrands.Make("Umbrella");

        Assert.IsTrue(e.CanBeGivenBy("Tanaka"));
    }

    [Test]
    public void CanBeGivenBy_ListedGiver_Allowed()
    {
        ErrandData e = TestErrands.Make("Coffee", "Tanaka");

        Assert.IsTrue(e.CanBeGivenBy("Tanaka"));
    }

    [Test]
    public void CanBeGivenBy_UnlistedGiver_Refused()
    {
        ErrandData e = TestErrands.Make("Cake", "Suzuki", "Neighbor");

        Assert.IsFalse(e.CanBeGivenBy("Ken"));
        Assert.IsFalse(e.CanBeGivenBy(null));
    }

    [Test]
    public void CanBeGivenBy_OnlyBlankEntries_AnyoneMay()
    {
        // An Inspector list with one empty element must not lock everyone out
        ErrandData e = TestErrands.Make("Umbrella", "", null);

        Assert.IsTrue(e.CanBeGivenBy("Ken"));
    }

    [Test]
    public void CanBeGivenBy_BlankAndListed_OnlyListed()
    {
        ErrandData e = TestErrands.Make("Letter", "", "Yamada");

        Assert.IsTrue(e.CanBeGivenBy("Yamada"));
        Assert.IsFalse(e.CanBeGivenBy("Ken"));
    }

    [Test]
    public void CanBeGivenBy_IdIsCaseSensitive_Refused()
    {
        ErrandData e = TestErrands.Make("Coffee", "Tanaka");

        Assert.IsFalse(e.CanBeGivenBy("tanaka"));
    }

    [Test]
    public void FitsHour_InsideWindow_True()
    {
        ErrandData e = TestErrands.Make("Trash");
        e.earliestHour = 6f;
        e.latestHour = 10f;

        Assert.IsTrue(e.FitsHour(6f * 60f));     // earliest hour counts
        Assert.IsTrue(e.FitsHour(9f * 60f + 59f));
    }

    [Test]
    public void FitsHour_AtOrAfterLatest_False()
    {
        ErrandData e = TestErrands.Make("Trash");
        e.earliestHour = 6f;
        e.latestHour = 10f;

        Assert.IsFalse(e.FitsHour(10f * 60f));   // latest hour is excluded
        Assert.IsFalse(e.FitsHour(5f * 60f));
    }
}
