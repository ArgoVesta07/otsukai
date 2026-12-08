using System;
using System.Collections.Generic;

// Hands errands to NPCs for classic and challenge mode, following each errand's Allowed Givers.
// Kept apart from the managers so it can be tested without a scene (Assets/Tests/EditMode).
public static class ErrandAssigner
{
    /// <summary>
    /// Gives each giver, in list order, one errand from the pool that it may give, until <paramref name="wanted"/>
    /// errands are out. Every errand goes to one NPC at most; givers with nothing that fits are skipped.
    /// <paramref name="pick"/> chooses among the errands that fit one giver (e.g. weighted random).
    /// The pool list itself is not changed.
    /// </summary>
    public static Dictionary<string, ErrandData> Assign(IList<string> givers, IList<ErrandData> pool, int wanted,
                                                        Func<List<ErrandData>, ErrandData> pick)
    {
        Dictionary<string, ErrandData> result = new Dictionary<string, ErrandData>();
        if (givers == null || pool == null || pick == null || wanted <= 0) return result;

        List<ErrandData> left = new List<ErrandData>();
        foreach (ErrandData e in pool)
        {
            if (e != null && !left.Contains(e)) left.Add(e);
        }

        foreach (string giver in givers)
        {
            if (result.Count >= wanted || left.Count == 0) break;
            if (string.IsNullOrEmpty(giver) || result.ContainsKey(giver)) continue;

            List<ErrandData> fits = left.FindAll(e => e.CanBeGivenBy(giver));
            if (fits.Count == 0) continue;

            ErrandData chosen = pick(fits);
            if (chosen == null || !fits.Contains(chosen)) continue;

            left.Remove(chosen);   // one NPC per errand
            result[giver] = chosen;
        }

        return result;
    }
}
