using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// Otsukai > Tools > Apply Item Icons:
// 1. every ItemData gets its icon from Assets/Art/Items/Item_<Item Id>.png (inventory, shopping memo);
// 2. town ErrandSpots where a request hands over a found item (ball in the tree, glasses by the river, ...) get a
//    "GroundItem" child with that icon, set as Visual While Needed: it shows only while the step needs the spot.
// Found item = a Request step with a Reward Item and no Required Item, at a spot outside the Interiors (shop counters
// inside rooms also give items, but those are bought, not found). Safe to re-run: updates in place. Undo works.
public static class ItemIconPlacer
{
    const string Folder = "Assets/Art/Items/";
    const string ChildName = "GroundItem";
    const string UndoName = "Apply item icons";
    const float TreeHeight = 2f;   // items stuck in a tree sit up in its crown

    [MenuItem("Otsukai/Town/Rebuild Steps/Apply Item Icons")]
    public static void Apply()
    {
        Undo.IncrementCurrentGroup();
        int group = Undo.GetCurrentGroup();

        // 1. Icons
        int icons = 0;
        var missing = new List<string>();
        foreach (string guid in AssetDatabase.FindAssets("t:ItemData"))
        {
            ItemData item = AssetDatabase.LoadAssetAtPath<ItemData>(AssetDatabase.GUIDToAssetPath(guid));
            if (item == null || string.IsNullOrEmpty(item.itemId)) continue;
            Sprite icon = AssetDatabase.LoadAssetAtPath<Sprite>(Folder + "Item_" + item.itemId + ".png");
            if (icon == null) { missing.Add(item.itemId); continue; }
            if (item.icon == icon) continue;
            Undo.RecordObject(item, UndoName);
            item.icon = icon;
            EditorUtility.SetDirty(item);
            icons++;
        }

        // 2. Found items on the ground: spot id -> item id
        var found = new Dictionary<string, string>();
        foreach (string guid in AssetDatabase.FindAssets("t:ErrandData"))
        {
            ErrandData errand = AssetDatabase.LoadAssetAtPath<ErrandData>(AssetDatabase.GUIDToAssetPath(guid));
            if (errand == null || errand.kind != ErrandKind.Request || errand.steps == null) continue;
            foreach (ErrandStep step in errand.steps)
            {
                if (step == null || string.IsNullOrEmpty(step.targetId) || string.IsNullOrEmpty(step.rewardItem)) continue;
                if (!string.IsNullOrEmpty(step.requiredItem) || (step.requiredItems != null && step.requiredItems.Length > 0)) continue;
                if (found.TryGetValue(step.targetId, out string other) && other != step.rewardItem)
                    Debug.LogWarning("Item icons: spot '" + step.targetId + "' hands over both " + other + " and " +
                                     step.rewardItem + "; it shows " + other + ".");
                else found[step.targetId] = step.rewardItem;
            }
        }

        int placed = 0;
        GameObject interiors = GameObject.Find("Interiors");
        foreach (ErrandSpot spot in Object.FindObjectsByType<ErrandSpot>(FindObjectsInactive.Include))
        {
            if (!found.TryGetValue(spot.targetId, out string itemId)) continue;
            if (interiors != null && spot.transform.IsChildOf(interiors.transform)) continue;
            Sprite icon = AssetDatabase.LoadAssetAtPath<Sprite>(Folder + "Item_" + itemId + ".png");
            if (icon == null) continue;   // already listed as missing

            Transform child = spot.transform.Find(ChildName);
            if (child == null)
            {
                GameObject go = new GameObject(ChildName, typeof(SpriteRenderer));
                Undo.RegisterCreatedObjectUndo(go, UndoName);
                Undo.SetTransformParent(go.transform, spot.transform, UndoName);
                child = go.transform;
            }

            Undo.RecordObject(child, UndoName);
            child.localPosition = new Vector3(0f, spot.name.EndsWith(" Tree") ? TreeHeight : 0f, 0f);
            SpriteRenderer sr = child.GetComponent<SpriteRenderer>();
            Undo.RecordObject(sr, UndoName);
            sr.sprite = icon;
            SpriteRenderer visual = spot.GetComponentInChildren<SpriteRenderer>(true);
            sr.sortingOrder = (visual != null && visual != sr ? visual.sortingOrder : 0) + 1;   // in front of the tree / bench
            Undo.RecordObject(child.gameObject, UndoName);
            child.gameObject.SetActive(false);   // ErrandSpot shows it while needed

            Undo.RecordObject(spot, UndoName);
            spot.visualWhileNeeded = child.gameObject;
            placed++;
        }

        Undo.CollapseUndoOperations(group);
        EditorSceneManager.MarkAllScenesDirty();
        AssetDatabase.SaveAssets();
        Debug.Log("Item icons: " + icons + " icons set, " + placed + " ground items placed." +
                  (missing.Count > 0 ? " No icon yet for: " + string.Join(", ", missing) + "." : ""));
    }
}
