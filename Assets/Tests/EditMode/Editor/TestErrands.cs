using System.Collections.Generic;
using UnityEngine;

// Factory for ErrandData in EditMode tests. Call DestroyAll in TearDown.
public static class TestErrands
{
    static readonly List<ErrandData> made = new List<ErrandData>();

    public static ErrandData Make(string id, params string[] allowedGivers)
    {
        ErrandData e = ScriptableObject.CreateInstance<ErrandData>();
        e.errandId = id;
        e.kind = ErrandKind.Request;
        e.allowedGivers = allowedGivers;
        made.Add(e);
        return e;
    }

    public static void DestroyAll()
    {
        foreach (ErrandData e in made)
        {
            if (e != null) Object.DestroyImmediate(e);
        }
        made.Clear();
    }
}
