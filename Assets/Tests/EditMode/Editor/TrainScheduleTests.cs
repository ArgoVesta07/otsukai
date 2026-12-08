using NUnit.Framework;

public class TrainScheduleTests
{
    [Test]
    public void TrainDue_FirstCall_OnlyRemembersSlot()
    {
        int last = -1;
        Assert.IsFalse(TrainSchedule.TrainDue(ref last, 6 * 60 + 30, 60));
        Assert.AreEqual(6, last);
    }

    [Test]
    public void TrainDue_NewSlot_True()
    {
        int last = 6;
        Assert.IsFalse(TrainSchedule.TrainDue(ref last, 6 * 60 + 59, 60));
        Assert.IsTrue(TrainSchedule.TrainDue(ref last, 7 * 60, 60));
    }

    [Test]
    public void TrainDue_ClockWentBack_False()
    {
        int last = 22;
        Assert.IsFalse(TrainSchedule.TrainDue(ref last, 6 * 60, 60));
        Assert.AreEqual(6, last);
    }

    [Test]
    public void TrainDue_ZeroInterval_False()
    {
        int last = 3;
        Assert.IsFalse(TrainSchedule.TrainDue(ref last, 500, 0));
    }
}
