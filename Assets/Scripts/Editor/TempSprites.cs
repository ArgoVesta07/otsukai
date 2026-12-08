using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// Temporary sprites from Design/sprites/placeholders.js (Assets/Art/TempSprites), by naming convention:
// Temp_Player, Temp_NPC_<NPC Target Id>, Temp_Dog. Otsukai > Tools > Apply Temp Sprites puts them on the player and
// on every NPC that has one (Visual child: sprite, white colour, Y offset = half the sprite height so the root stays
// at the feet). NPCs without a matching file are left alone. Place Family / Place Townspeople use the same helper.
// Town Layout spots named "... Tree" / "... Bench" (T11, T12, T16) get Temp_Tree / Temp_Bench on a new Visual child.
public static class TempSprites
{
    public const string Folder = "Assets/Art/TempSprites/";
    const string UndoName = "Apply temp sprites";

    public static Sprite ForNpc(string id) =>
        string.IsNullOrEmpty(id) ? null : AssetDatabase.LoadAssetAtPath<Sprite>(Folder + "Temp_NPC_" + id + ".png");

    // Sets the sprite on the object's "Visual" child (or its first SpriteRenderer). False if there is none.
    public static bool Apply(GameObject go, Sprite sprite)
    {
        if (go == null || sprite == null) return false;
        Transform visual = go.transform.Find("Visual");
        SpriteRenderer sr = visual != null ? visual.GetComponent<SpriteRenderer>() : go.GetComponentInChildren<SpriteRenderer>(true);
        if (sr == null) return false;

        Undo.RecordObject(sr, UndoName);
        sr.sprite = sprite;
        sr.color = Color.white;
        PrefabUtility.RecordPrefabInstancePropertyModifications(sr);

        if (sr.transform != go.transform)
        {
            Undo.RecordObject(sr.transform, UndoName);
            Vector3 p = sr.transform.localPosition;
            sr.transform.localPosition = new Vector3(p.x, sprite.bounds.extents.y, p.z);
            PrefabUtility.RecordPrefabInstancePropertyModifications(sr.transform);
        }
        return true;
    }

    [MenuItem("Otsukai/Tools/Apply Temp Sprites")]
    static void ApplyAll()
    {
        int n = 0;
        PlayerMovement player = Object.FindAnyObjectByType<PlayerMovement>(FindObjectsInactive.Include);
        if (player != null && Apply(player.gameObject, AssetDatabase.LoadAssetAtPath<Sprite>(Folder + "Temp_Player.png"))) n++;

        foreach (NPC npc in Object.FindObjectsByType<NPC>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            if (Apply(npc.gameObject, ForNpc(npc.targetId))) n++;

        foreach (LooseDog dog in Object.FindObjectsByType<LooseDog>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            if (Apply(dog.gameObject, AssetDatabase.LoadAssetAtPath<Sprite>(Folder + "Temp_Dog.png"))) n++;

        GameObject layout = GameObject.Find("Town Layout");
        if (layout != null)
            foreach (Transform spot in layout.transform)
            {
                string file = spot.name.EndsWith(" Tree") ? "Temp_Tree" : spot.name.EndsWith(" Bench") ? "Temp_Bench" : null;
                if (file == null) continue;
                if (spot.Find("Visual") == null)
                {
                    GameObject visual = new GameObject("Visual", typeof(SpriteRenderer));
                    Undo.RegisterCreatedObjectUndo(visual, UndoName);
                    Undo.SetTransformParent(visual.transform, spot, UndoName);
                    visual.transform.localPosition = Vector3.zero;
                }
                if (Apply(spot.gameObject, AssetDatabase.LoadAssetAtPath<Sprite>(Folder + file + ".png"))) n++;
            }

        EditorSceneManager.MarkAllScenesDirty();
        Debug.Log("Temp sprites: " + n + " objects updated.");
    }
}
