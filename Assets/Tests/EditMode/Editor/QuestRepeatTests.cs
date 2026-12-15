using System.Reflection;
using NUnit.Framework;
using UnityEngine;

// A finished errand only starts again after ForgetErrand: every giver that repeats errands (Classic, Challenge,
// SupaSale, SpotErrandGiver) must call it first.
public class QuestRepeatTests
{
    GameObject go;
    QuestManager quest;

    [SetUp]
    public void SetUp()
    {
        go = new GameObject("Quest");
        InventoryManager bag = go.AddComponent<InventoryManager>();
        quest = go.AddComponent<QuestManager>();
        typeof(QuestManager).GetField("inventory", BindingFlags.NonPublic | BindingFlags.Instance).SetValue(quest, bag);
    }

    [TearDown]
    public void TearDown()
    {
        Object.DestroyImmediate(go);
        TestErrands.DestroyAll();
    }

    [Test]
    public void CompletedErrand_StartsAgainOnlyAfterForget()
    {
        ErrandData e = TestErrands.Make("Repeat");
        e.timeLimit = 0f;
        e.steps = new[] { new ErrandStep { targetId = "Spot" } };

        Assert.IsTrue(quest.StartErrand(e, 0f, null, true));
        Assert.IsTrue(quest.TryCompleteStep("Spot"));
        Assert.IsFalse(quest.StartErrand(e, 0f, null, true), "a completed errand must not start without ForgetErrand");

        quest.ForgetErrand(e.errandId);
        Assert.IsTrue(quest.StartErrand(e, 0f, null, true));
    }
}
