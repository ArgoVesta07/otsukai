using NUnit.Framework;
using UnityEngine;

public class LevelCrossingTests
{
    // A crossing whose track covers x -2..2, y -1..1
    static readonly Bounds Track = new Bounds(Vector3.zero, new Vector3(4f, 2f, 0f));

    [Test]
    public void OnTrack_CountsTheBarrierMarginNorthAndSouthOnly()
    {
        Assert.IsTrue(LevelCrossing.OnTrack(Track, new Vector2(0f, 0f), 0f));
        Assert.IsTrue(LevelCrossing.OnTrack(Track, new Vector2(0f, 1.5f), 0.7f), "just north of the track, at the barrier");
        Assert.IsFalse(LevelCrossing.OnTrack(Track, new Vector2(0f, 1.5f), 0f));
        Assert.IsFalse(LevelCrossing.OnTrack(Track, new Vector2(2.5f, 0f), 0.7f), "beside the road, not on it");
        Assert.IsFalse(LevelCrossing.OnTrack(Track, new Vector2(0f, 3f), 0.7f));
    }
}
