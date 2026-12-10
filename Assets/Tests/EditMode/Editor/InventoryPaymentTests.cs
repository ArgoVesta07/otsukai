using NUnit.Framework;
using UnityEngine;

public class InventoryPaymentTests
{
    GameObject go;
    InventoryManager bag;

    [SetUp]
    public void SetUp()
    {
        go = new GameObject("Inventory");
        bag = go.AddComponent<InventoryManager>();
    }

    [TearDown]
    public void TearDown() { Object.DestroyImmediate(go); }

    [Test]
    public void AddUnpaid_PutsItemInBag_AndOwesTheShop()
    {
        bag.AddUnpaid("Konbini", "Egg", 2);

        Assert.AreEqual(2, bag.GetItemCount("Egg"));
        Assert.AreEqual(2, bag.UnpaidIn("Konbini"));
        Assert.AreEqual(2, bag.UnpaidCount("Egg"));
        Assert.AreEqual(0, bag.UnpaidIn("Supermarket"));
    }

    [Test]
    public void PayAll_PaysOnlyThatShop()
    {
        bag.AddUnpaid("Konbini", "Egg", 1);
        bag.AddUnpaid("Supermarket", "Milk", 1);

        Assert.AreEqual(1, bag.PayAll("Konbini"));
        Assert.AreEqual(0, bag.UnpaidIn("Konbini"));
        Assert.AreEqual(1, bag.UnpaidIn("Supermarket"));
        Assert.AreEqual(1, bag.GetItemCount("Egg"));
    }

    [Test]
    public void RemoveItem_NeverLeavesMoreOwedThanHeld()
    {
        bag.AddItem("Egg", 1);                 // paid earlier
        bag.AddUnpaid("Konbini", "Egg", 2);

        bag.RemoveItem("Egg", 2);

        Assert.AreEqual(1, bag.GetItemCount("Egg"));
        Assert.AreEqual(1, bag.UnpaidCount("Egg"));
    }
}
