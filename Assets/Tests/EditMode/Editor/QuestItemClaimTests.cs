using System.Reflection;
using NUnit.Framework;
using UnityEngine;

// The core errand item rules: one item can't count for two errands, and shelf items must be paid first.
public class QuestItemClaimTests
{
    GameObject go;
    InventoryManager bag;
    QuestManager quest;

    [SetUp]
    public void SetUp()
    {
        go = new GameObject("Quest");
        bag = go.AddComponent<InventoryManager>();
        quest = go.AddComponent<QuestManager>();
        // Awake doesn't run in EditMode tests: hand the bag over like Awake does
        typeof(QuestManager).GetField("inventory", BindingFlags.NonPublic | BindingFlags.Instance).SetValue(quest, bag);
    }

    [TearDown]
    public void TearDown()
    {
        Object.DestroyImmediate(go);
        TestErrands.DestroyAll();
    }

    static ErrandData Errand(string id, ErrandStep step)
    {
        ErrandData e = TestErrands.Make(id);
        e.timeLimit = 0f;
        e.steps = new[] { step };
        return e;
    }

    [Test]
    public void OneEgg_CountsForTheFirstErrandOnly()
    {
        quest.StartErrand(Errand("A", new ErrandStep { targetId = "Mom", requiredItem = "Egg" }), 0f, null, true);
        quest.StartErrand(Errand("B", new ErrandStep { targetId = "Suzuki", requiredItem = "Egg" }), 0f, null, true);

        bag.AddItem("Egg", 1);

        Assert.IsTrue(quest.HasItemsFor(quest.Active[0]));
        Assert.IsFalse(quest.HasItemsFor(quest.Active[1]));
        Assert.AreEqual(0, quest.HeldFor(quest.Active[1], "Egg"));
    }

    [Test]
    public void ShelfItems_WaitForPayment_UntilPaid()
    {
        ErrandStep shop = new ErrandStep { targetId = "", shoppingList = new[] { new ItemAmount { itemId = "Egg", amount = 1 } } };
        quest.StartErrand(Errand("Shop", shop), 0f, null, true);
        ActiveErrand errand = quest.Active[0];

        bag.AddUnpaid("Konbini", "Egg", 1);
        Assert.IsTrue(quest.WaitsForPayment(errand));

        bag.PayAll("Konbini");
        Assert.IsFalse(quest.WaitsForPayment(errand));
        Assert.IsTrue(quest.HasItemsFor(errand));
    }
}
