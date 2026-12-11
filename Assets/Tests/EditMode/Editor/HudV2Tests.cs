using NUnit.Framework;
using UnityEngine;

public class HudV2Tests
{
    static readonly Vector2 Screen = new Vector2(1280f, 720f);

    [Test]
    public void EdgePoint_OnScreen_ReturnsTrue()
    {
        Assert.IsTrue(GameHud.EdgePoint(Screen, new Vector2(700f, 400f), 70f, 70f, 70f, out _, out _));
    }

    [Test]
    public void EdgePoint_RightOfScreen_SitsOnRightMargin()
    {
        Assert.IsFalse(GameHud.EdgePoint(Screen, new Vector2(3000f, 360f), 70f, 70f, 70f, out Vector2 edge, out float angle));
        Assert.AreEqual(1280f - 70f, edge.x, 0.01f);
        Assert.AreEqual(360f, edge.y, 0.01f);
        Assert.AreEqual(-90f, angle, 0.01f);   // up-pointing sprite turned to point right
    }

    [Test]
    public void EdgePoint_FarCorner_StaysInsideMarginBox()
    {
        GameHud.EdgePoint(Screen, new Vector2(-5000f, 9000f), 70f, 70f, 70f, out Vector2 edge, out _);
        Assert.That(edge.x, Is.InRange(70f - 0.01f, 1210f + 0.01f));
        Assert.That(edge.y, Is.InRange(70f - 0.01f, 650f + 0.01f));
    }

    [Test]
    public void EdgePoint_BelowScreen_StaysAboveBottomMargin()
    {
        Assert.IsFalse(GameHud.EdgePoint(Screen, new Vector2(640f, -2000f), 70f, 70f, 260f, out Vector2 edge, out _));
        Assert.AreEqual(260f, edge.y, 0.01f);
        Assert.AreEqual(640f, edge.x, 0.01f);
    }

    [Test]
    public void EdgePoint_AboveScreen_StaysUnderTopMargin()
    {
        Assert.IsFalse(GameHud.EdgePoint(Screen, new Vector2(640f, 5000f), 70f, 240f, 260f, out Vector2 edge, out _));
        Assert.AreEqual(720f - 240f, edge.y, 0.01f);
    }

    [Test]
    public void PinOffset_InsideRadius_ScalesToPixels()
    {
        Assert.AreEqual(new Vector2(50f, 0f), MinimapHud.PinOffset(new Vector2(12f, 0f), 24f, 100f, 10f));
    }

    [Test]
    public void PinOffset_FarAway_ClampedToRim()
    {
        Assert.AreEqual(90f, MinimapHud.PinOffset(new Vector2(0f, -500f), 24f, 100f, 10f).magnitude, 0.01f);
    }
}
