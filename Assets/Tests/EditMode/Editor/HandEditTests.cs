using NUnit.Framework;
using UnityEngine;

// Rebuild Town must never undo what Oput changed by hand: HandEdit.MayChange is the rule that decides it.
public class HandEditTests
{
    static readonly Vector4 Target = new Vector4(5f, 2f, 0f, 0f);
    static readonly Vector4 LastSet = new Vector4(3f, 2f, 0f, 0f);
    static readonly Vector4 Moved = new Vector4(4f, 7f, 0f, 0f);

    [Test]
    public void NewObject_MayChange() => Assert.IsTrue(HandEdit.MayChange(Moved, HandEdit.Unset, Target, true));

    [Test]
    public void StillWhatTheToolSet_MayChange() => Assert.IsTrue(HandEdit.MayChange(LastSet, LastSet, Target, false));

    [Test]
    public void MovedByHand_IsKept() => Assert.IsFalse(HandEdit.MayChange(Moved, LastSet, Target, false));

    [Test]
    public void NoRecordAndDifferentFromData_IsKept() => Assert.IsFalse(HandEdit.MayChange(Moved, HandEdit.Unset, Target, false));

    [Test]
    public void AlreadyAtTarget_MayChange() => Assert.IsTrue(HandEdit.MayChange(Target, LastSet, Target, false));
}
