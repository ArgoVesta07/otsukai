using System.Globalization;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

// Otsukai > Town > Place Trees: decoration from Design/town-v2/Town_Map_v2_trees.csv (written by town_map.py):
// cherry trees (Sakura) by the river, the canal and the hanami park, picnic sheets, and the castle hill forest.
// Each is a root at the bottom of its tile + a "Visual" child with Assets/Art/TempSprites/Temp_<Kind>.png.
// No colliders: the player walks under the sakura, and the forest is already solid (Place Railway, Blocked Ground).
// Picnic sheets lie on the ground (sorting order below people). The "Town Trees" object is rebuilt on every run;
// change positions in town_map.py, not in the scene. Undo works.
public static class TreePlacer
{
    const string CsvPath = "Design/town-v2/Town_Map_v2_trees.csv";
    const string SpriteFolder = "Assets/Art/TempSprites/";
    const string RootName = "Town Trees";
    const string UndoName = "Place trees";
    const int GroundSortingOrder = -50;   // above the Road tilemap (-90), below everything Y-sorted (0)

    [MenuItem("Otsukai/Town/Rebuild Steps/Place Trees")]
    static void Place()
    {
        if (!File.Exists(CsvPath))
        {
            Debug.LogWarning("Trees: " + CsvPath + " not found. Run 'python3 Design/town-v2/town_map.py Design/town-v2'.");
            return;
        }

        GameObject old = GameObject.Find(RootName);
        if (old != null) Undo.DestroyObjectImmediate(old);
        GameObject root = new GameObject(RootName);
        Undo.RegisterCreatedObjectUndo(root, UndoName);

        int placed = 0;
        string[] lines = File.ReadAllLines(CsvPath);
        for (int i = 1; i < lines.Length; i++)
        {
            string[] v = lines[i].Split(',');
            if (v.Length < 3 || string.IsNullOrWhiteSpace(v[0])) continue;
            string kind = v[0].Trim();
            Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>(SpriteFolder + "Temp_" + kind + ".png");
            if (sprite == null) { Debug.LogWarning("Trees: " + SpriteFolder + "Temp_" + kind + ".png missing, '" + kind + "' skipped."); continue; }

            float x = float.Parse(v[1], CultureInfo.InvariantCulture), y = float.Parse(v[2], CultureInfo.InvariantCulture);
            GameObject go = new GameObject(kind + " " + i);
            go.transform.SetParent(root.transform, false);
            go.transform.position = new Vector3(x, y - 0.5f, 0f);   // CSV = tile centre; root = bottom of the tile

            GameObject visual = new GameObject("Visual");
            visual.transform.SetParent(go.transform, false);
            visual.transform.localPosition = new Vector3(0f, sprite.bounds.size.y / 2f, 0f);
            SpriteRenderer sr = visual.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            // Y-sort by the root (feet), not by the sprite centre, so people walk behind the crown and in front of the trunk
            SortingGroup group = go.AddComponent<SortingGroup>();
            if (kind == "PicnicSheet")
            {
                group.sortingOrder = GroundSortingOrder;
                go.AddComponent<HourVisibility>().hours = new[] { new Vector2(10f, 17f) };   // hanami by day only
            }
            placed++;
        }

        EditorSceneManager.MarkSceneDirty(root.scene);
        Debug.Log("Trees: " + placed + " placed under '" + RootName + "' from " + CsvPath + ".");
    }
}
