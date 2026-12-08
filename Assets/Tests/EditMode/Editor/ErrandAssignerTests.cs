using System.Collections.Generic;
using NUnit.Framework;

public class ErrandAssignerTests
{
    // Deterministic pick: the first errand that fits
    static ErrandData First(List<ErrandData> fits) => fits[0];

    [TearDown]
    public void TearDown() => TestErrands.DestroyAll();

    [Test]
    public void Assign_RestrictedErrand_GoesToItsGiver()
    {
        ErrandData coffee = TestErrands.Make("NeighborCoffee", "Tanaka");
        ErrandData umbrella = TestErrands.Make("ForgottenUmbrella");

        var result = ErrandAssigner.Assign(new[] { "Ken", "Tanaka" }, new[] { coffee, umbrella }, 2, First);

        Assert.AreSame(umbrella, result["Ken"]);
        Assert.AreSame(coffee, result["Tanaka"]);
    }

    [Test]
    public void Assign_GiverWithNothingAllowed_Skipped()
    {
        ErrandData coffee = TestErrands.Make("NeighborCoffee", "Tanaka");

        var result = ErrandAssigner.Assign(new[] { "Ken", "Tanaka" }, new[] { coffee }, 2, First);

        Assert.IsFalse(result.ContainsKey("Ken"));
        Assert.AreSame(coffee, result["Tanaka"]);
        Assert.AreEqual(1, result.Count);
    }

    [Test]
    public void Assign_EveryErrandGivenOnce()
    {
        ErrandData umbrella = TestErrands.Make("ForgottenUmbrella");
        ErrandData wallet = TestErrands.Make("FoundWallet");

        var result = ErrandAssigner.Assign(new[] { "Suzuki", "Ken", "Kimura" }, new[] { umbrella, wallet }, 3, First);

        Assert.AreEqual(2, result.Count);
        CollectionAssert.AreEquivalent(new[] { umbrella, wallet }, result.Values);
    }

    [Test]
    public void Assign_StopsAtWanted()
    {
        ErrandData a = TestErrands.Make("A");
        ErrandData b = TestErrands.Make("B");
        ErrandData c = TestErrands.Make("C");

        var result = ErrandAssigner.Assign(new[] { "Suzuki", "Ken", "Kimura" }, new[] { a, b, c }, 2, First);

        Assert.AreEqual(2, result.Count);
        Assert.IsFalse(result.ContainsKey("Kimura"));
    }

    [Test]
    public void Assign_DuplicateInPool_GivenOnce()
    {
        ErrandData a = TestErrands.Make("A");

        var result = ErrandAssigner.Assign(new[] { "Suzuki", "Ken" }, new[] { a, a }, 2, First);

        Assert.AreEqual(1, result.Count);
    }

    [Test]
    public void Assign_DoesNotChangePool()
    {
        ErrandData a = TestErrands.Make("A");
        List<ErrandData> pool = new List<ErrandData> { a };

        ErrandAssigner.Assign(new[] { "Suzuki" }, pool, 1, First);

        Assert.AreEqual(1, pool.Count);
    }

    [Test]
    public void Assign_PickReturnsNull_GiverSkipped()
    {
        ErrandData a = TestErrands.Make("A");

        var result = ErrandAssigner.Assign(new[] { "Suzuki" }, new[] { a }, 1, fits => null);

        Assert.AreEqual(0, result.Count);
    }

    [Test]
    public void Assign_BadInput_Empty()
    {
        ErrandData a = TestErrands.Make("A");

        Assert.AreEqual(0, ErrandAssigner.Assign(null, new[] { a }, 1, First).Count);
        Assert.AreEqual(0, ErrandAssigner.Assign(new[] { "Ken" }, null, 1, First).Count);
        Assert.AreEqual(0, ErrandAssigner.Assign(new[] { "Ken" }, new[] { a }, 0, First).Count);
        Assert.AreEqual(0, ErrandAssigner.Assign(new[] { "Ken" }, new[] { a }, 1, null).Count);
        Assert.AreEqual(0, ErrandAssigner.Assign(new[] { "", null }, new[] { a }, 1, First).Count);
    }

    [Test]
    public void Assign_RealGiverTable_EveryOneFits()
    {
        // The table from docs/content-summary.md (15 requests)
        ErrandData[] pool =
        {
            TestErrands.Make("NeighborCoffee", "Tanaka"),
            TestErrands.Make("NeighborMedicine", "Kimura"),
            TestErrands.Make("NeighborCake", "Neighbor"),
            TestErrands.Make("NeighborFlowers", "Kimura", "Neighbor"),
            TestErrands.Make("NeighborLetter", "Yamada"),
            TestErrands.Make("ForgottenUmbrella", "Suzuki", "Neighbor"),
            TestErrands.Make("FoundWallet", "Kimura", "Suzuki", "Yamada", "Neighbor"),
            TestErrands.Make("KimuraBallInTree", "Kimura"),
            TestErrands.Make("KimuraGlasses", "Kimura"),
            TestErrands.Make("SuzukiShoppingList", "Suzuki"),
            TestErrands.Make("SuzukiOranges", "Suzuki"),
            TestErrands.Make("TanakaTrainPass", "Tanaka"),
            TestErrands.Make("YamadaLostBook", "Yamada"),
            TestErrands.Make("KenShuttlecock", "Ken"),
            TestErrands.Make("KenBrothersCap", "Ken"),
        };
        string[] givers = { "Neighbor", "Suzuki", "Tanaka", "Kimura", "Yamada", "Ken" };

        var result = ErrandAssigner.Assign(givers, pool, 6, First);

        Assert.AreEqual(6, result.Count);
        foreach (KeyValuePair<string, ErrandData> pair in result)
            Assert.IsTrue(pair.Value.CanBeGivenBy(pair.Key), pair.Key + " got " + pair.Value.errandId);
    }
}
