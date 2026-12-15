using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// Otsukai > Town > Place Umbrella Stand: an umbrella stand inside the player's house, next to the exit door
// (the Door whose Spawn At Target is "Home/Out"). Taking from it gives one Umbrella (the counter to Rain);
// with one in the bag there is nothing to take. Made once: if "UmbrellaStand" already exists it is only
// updated (item settings, sprite), never moved, so move it by hand where it looks right.
public static class UmbrellaStandPlacer
{
    const string Name = "UmbrellaStand";
    const string ExitTarget = "Home/Out";
    const string ItemId = "Umbrella";
    const string SpritePath = "Assets/Art/TempSprites/Temp_UmbrellaStand.png";
    static readonly Vector3 OffsetFromDoor = new Vector3(1.5f, 1f, 0f);   // inside the room, beside the door
    const string UndoName = "Place umbrella stand";

    [MenuItem("Otsukai/Town/Setup Once/Place Umbrella Stand")]
    static void Place()
    {
        GameObject go = GameObject.Find(Name);
        if (go == null)
        {
            Door exit = null;
            foreach (Door d in Object.FindObjectsByType<Door>(FindObjectsInactive.Include))
                if (d.spawnAtTarget == ExitTarget) { exit = d; break; }
            if (exit == null)
            {
                Debug.LogWarning("Umbrella stand: no Door with Spawn At Target '" + ExitTarget + "' (the house exit) in the open scene.");
                return;
            }

            go = new GameObject(Name);
            Undo.RegisterCreatedObjectUndo(go, UndoName);
            if (exit.transform.parent != null) Undo.SetTransformParent(go.transform, exit.transform.parent, UndoName);
            go.transform.position = exit.transform.position + OffsetFromDoor;
            Debug.Log("Umbrella stand: placed next to the house exit. Move it if it overlaps furniture.", go);
        }

        BoxCollider2D box = go.GetComponent<BoxCollider2D>();
        if (box == null) box = Undo.AddComponent<BoxCollider2D>(go);
        Undo.RecordObject(box, UndoName);
        box.isTrigger = true;
        box.size = new Vector2(1.5f, 1.5f);
        box.offset = new Vector2(0f, 0.5f);

        ShopItem item = go.GetComponent<ShopItem>();
        if (item == null) item = Undo.AddComponent<ShopItem>(go);
        Undo.RecordObject(item, UndoName);
        item.itemId = ItemId;
        item.amountPerTake = 1;
        item.onlyWhenNeeded = false;
        item.maxCarried = 1;
        item.payAtCounter = false;   // it's ours, nothing to pay

        Transform visual = go.transform.Find("Visual");
        if (visual == null)
        {
            GameObject v = new GameObject("Visual");
            Undo.RegisterCreatedObjectUndo(v, UndoName);
            Undo.SetTransformParent(v.transform, go.transform, UndoName);
            v.transform.localPosition = new Vector3(0f, 0.75f, 0f);   // half of 1.5 tiles: root at the feet
            visual = v.transform;
        }
        SpriteRenderer sr = visual.GetComponent<SpriteRenderer>();
        if (sr == null) sr = Undo.AddComponent<SpriteRenderer>(visual.gameObject);
        Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>(SpritePath);
        if (sprite == null) Debug.LogWarning("Umbrella stand: " + SpritePath + " missing.");
        Undo.RecordObject(sr, UndoName);
        sr.sprite = sprite;

        EditorSceneManager.MarkSceneDirty(go.scene);
        Selection.activeGameObject = go;
    }
}
