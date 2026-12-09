using System.Collections.Generic;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;

public class ChallengeManagerTests
{
    GameObject questObject;
    GameObject challengeObject;
    QuestManager quest;
    ChallengeManager challenge;

    [SetUp]
    public void SetUp()
    {
        QuestManager.Instance = null;
        ChallengeManager.Instance = null;

        questObject = new GameObject("QuestManagerTests");
        questObject.AddComponent<InventoryManager>();
        quest = questObject.AddComponent<QuestManager>();
        QuestManager.Instance = quest;

        challengeObject = new GameObject("ChallengeManagerTests");
        challenge = challengeObject.AddComponent<ChallengeManager>();
        ChallengeManager.Instance = challenge;
        SetField(challenge, "active", true);
    }

    [TearDown]
    public void TearDown()
    {
        if (challengeObject != null) Object.DestroyImmediate(challengeObject);
        if (questObject != null) Object.DestroyImmediate(questObject);
        ChallengeManager.Instance = null;
        QuestManager.Instance = null;
        TestErrands.DestroyAll();
    }

    [Test]
    public void EndPhase_ActiveRequestBeforeDeadline_RemainsActiveWithoutStrike()
    {
        ErrandData data = MakeErrand("RequestBeforeDeadline", ErrandKind.Request);
        Assert.IsTrue(quest.StartErrand(data, 120f, "by 12:00", true));
        SetProperty(challenge, "PhaseTotal", 1);
        GetField<HashSet<string>>(challenge, "phaseErrands").Add(data.errandId);
        Invoke(challenge, "Hook");

        InvokeEndPhase(challenge);

        Assert.AreEqual(1, quest.Active.Count);
        Assert.AreEqual(0, challenge.Strikes);

        quest.ForceFail(data);

        Assert.AreEqual(1, challenge.Strikes);
    }

    [Test]
    public void EndPhase_ActiveOtsukaiBeforeDeadline_RemainsActiveAndCanFailLater()
    {
        ErrandData data = MakeErrand("OtsukaiBeforeDeadline", ErrandKind.Otsukai);
        Assert.IsTrue(quest.StartErrand(data, 120f, "by 12:00", true));
        Invoke(challenge, "Hook");

        InvokeEndPhase(challenge);

        Assert.AreEqual(1, quest.Active.Count);
        Assert.AreEqual(0, challenge.Strikes);

        quest.ForceFail(data);

        Assert.AreEqual(1, challenge.Strikes);
    }

    [Test]
    public void EndPhase_ActiveExtraRequestCompletesQuota_ExtraFailureDoesNotStrike()
    {
        ErrandData needed = MakeErrand("NeededRequest", ErrandKind.Request);
        ErrandData extra = MakeErrand("ExtraRequest", ErrandKind.Request);
        Assert.IsTrue(quest.StartErrand(needed, 120f, "by 12:00", true));
        Assert.IsTrue(quest.StartErrand(extra, 120f, "by 12:00", true));
        SetProperty(challenge, "PhaseTotal", 1);
        HashSet<string> phaseErrands = GetField<HashSet<string>>(challenge, "phaseErrands");
        phaseErrands.Add(needed.errandId);
        phaseErrands.Add(extra.errandId);
        Invoke(challenge, "Hook");

        InvokeEndPhase(challenge);
        quest.DebugCompleteErrand(quest.Active[0]);
        quest.ForceFail(extra);

        Assert.AreEqual(0, challenge.Strikes);
    }

    static ErrandData MakeErrand(string id, ErrandKind kind)
    {
        ErrandData data = TestErrands.Make(id);
        data.kind = kind;
        data.steps = new[] { new ErrandStep { shortText = "Complete the errand" } };
        return data;
    }

    static void InvokeEndPhase(ChallengeManager manager)
    {
        Invoke(manager, "EndPhase");
    }

    static void Invoke(object target, string methodName)
    {
        MethodInfo method = target.GetType().GetMethod(methodName, BindingFlags.Instance | BindingFlags.NonPublic);
        Assert.IsNotNull(method, methodName + " should exist.");
        method.Invoke(target, null);
    }

    static void SetProperty(object target, string propertyName, object value)
    {
        PropertyInfo property = target.GetType().GetProperty(propertyName);
        Assert.IsNotNull(property, propertyName + " should exist.");
        MethodInfo setter = property.GetSetMethod(true);
        Assert.IsNotNull(setter, propertyName + " should have a setter.");
        setter.Invoke(target, new[] { value });
    }

    static T GetField<T>(object target, string fieldName)
    {
        FieldInfo field = target.GetType().GetField(fieldName, BindingFlags.Instance | BindingFlags.NonPublic);
        Assert.IsNotNull(field, fieldName + " should exist.");
        return (T)field.GetValue(target);
    }

    static void SetField(object target, string fieldName, object value)
    {
        FieldInfo field = target.GetType().GetField(fieldName, BindingFlags.Instance | BindingFlags.NonPublic);
        Assert.IsNotNull(field, fieldName + " should exist.");
        field.SetValue(target, value);
    }
}
