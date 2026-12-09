using NUnit.Framework;
using UnityEngine;

public class InteractionStateTests
{
    GameObject ordinaryObject;
    GameObject objectiveObject;
    GameObject nearerObject;

    [SetUp]
    public void SetUp()
    {
        InteractionState.Reset();
        ordinaryObject = new GameObject("Ordinary interaction");
        objectiveObject = new GameObject("Objective interaction");
        nearerObject = new GameObject("Near interaction");
    }

    [TearDown]
    public void TearDown()
    {
        InteractionState.Reset();
        Object.DestroyImmediate(ordinaryObject);
        Object.DestroyImmediate(objectiveObject);
        Object.DestroyImmediate(nearerObject);
    }

    [Test]
    public void Register_HigherPriorityObjectiveWinsOverCloserInteraction()
    {
        InteractionState.Register(ordinaryObject, 0, 0.25f);
        InteractionState.Register(objectiveObject, 100, 25f);

        Assert.AreSame(objectiveObject, InteractionState.FocusedOwner);
    }

    [Test]
    public void Register_EqualPrioritySelectsNearestInteraction()
    {
        InteractionState.Register(ordinaryObject, 0, 4f);
        InteractionState.Register(nearerObject, 0, 1f);

        Assert.AreSame(nearerObject, InteractionState.FocusedOwner);
    }

    [Test]
    public void Unregister_FocusedObjectiveRestoresAvailableNearbyInteraction()
    {
        InteractionState.Register(ordinaryObject, 0, 1f);
        InteractionState.Register(objectiveObject, 100, 25f);

        InteractionState.Unregister(objectiveObject);

        Assert.AreSame(ordinaryObject, InteractionState.FocusedOwner);
    }

    [Test]
    public void TryUseInteract_UnfocusedTargetCannotConsumeFocusedTargetsPress()
    {
        InteractionState.Register(ordinaryObject, 0, 4f);
        InteractionState.Register(objectiveObject, 100, 25f);

        Assert.IsFalse(InteractionState.TryUseInteract(ordinaryObject));
        Assert.IsTrue(InteractionState.TryUseInteract(objectiveObject));
        Assert.IsFalse(InteractionState.TryUseInteract(objectiveObject));
    }
}
