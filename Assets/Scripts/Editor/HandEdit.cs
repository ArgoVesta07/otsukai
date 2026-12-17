using UnityEngine;

// Town tools change a value only while it is still what they set last time, so whatever Oput changes by hand in the
// scene (positions, colliders) survives Rebuild Town. "last" is the value the tool stored (Unset = no record yet).
public static class HandEdit
{
    public static readonly Vector3 Unset = new Vector3(float.NaN, 0f, 0f);

    public static bool MayChange(Vector4 current, Vector4 last, Vector4 target, bool created)
    {
        if (created || Same(current, target)) return true;
        if (float.IsNaN(last.x)) return false;   // no record: a value that differs from the data counts as set by hand
        return Same(current, last);
    }

    static bool Same(Vector4 a, Vector4 b) => (a - b).sqrMagnitude < 1e-6f;
}
