using System.Globalization;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

// Otsukai > Town > Place Trees: decoration from Design/town-v2/Town_Map_v2_trees.csv (written by town_map.py):
// cherry trees (Sakura) by the river, the canal and the hanami park, picnic sheets, and the castle hill forest.
// Each is a root at the bottom of its tile + a "Visual" child with Assets/Art/TempSprites/Temp_<Kind>.png.
// Trees have no collider (the player walks under the sakura; the forest is already solid via Place Railway, Blocked
// Ground); street decor (fountain, benches, vending machines, bike racks, taxis, lanterns, the ball net) gets a solid
// box at its foot, sizes in FootSize.
// Picnic sheets lie on the ground (sorting order below people). The "Town Trees" object is rebuilt on every run;
// change positions in town_map.py, not in the scene. Undo works.
public static class TreePlacer
{
    const string CsvPath = "Design/town-v2/Town_Map_v2_trees.csv";
    const string SpriteFolder = "Assets/Art/TempSprites/";
    const string RootName = "Town Trees";
    const string UndoName = "Place trees";
    const int GroundSortingOrder = -50;   // above the Road tilemap (-90), below everything Y-sorted (0)

    // Solid foot (tiles, width x depth) per decor kind; kinds not listed walk-through
    static readonly System.Collections.Generic.Dictionary<string, Vector2> FootSize =
        new System.Collections.Generic.Dictionary<string, Vector2>
        {
            { "Fountain", new Vector2(2.6f, 1.2f) }, { "Bench", new Vector2(1.8f, 0.5f) },
            { "VendingMachine", new Vector2(0.9f, 0.6f) }, { "BikeRack", new Vector2(1.8f, 0.5f) },
            { "Taxi", new Vector2(2.3f, 0.9f) }, { "Lantern", new Vector2(0.5f, 0.4f) }, { "Net", new Vector2(1f, 0.3f) },
            { "WallTile", new Vector2(1f, 0.4f) }, { "FenceMesh", new Vector2(4f, 0.3f) }, { "FenceWood", new Vector2(4f, 0.3f) }, { "FenceEnd", new Vector2(0.4f, 0.3f) },
            { "BenchFront", new Vector2(1.8f, 0.4f) }, { "BenchBack", new Vector2(1.8f, 0.4f) }, { "Hedge", new Vector2(4f, 0.4f) }, { "HedgeEndL", new Vector2(1.5f, 0.4f) }, { "HedgeEndR", new Vector2(1.5f, 0.4f) },
        };

    // Kinds not in FootSize: north block walls are solid along their sprite (the side strips, seen from above, over
    // their whole length), small stone things get a small foot; gates and everything else stay walk-through
    static bool AutoFoot(string kind, Sprite sprite, out Vector2 foot)
    {
        Vector2 size = sprite.bounds.size;
        foot = Vector2.zero;
        if (kind.Contains("WallSide") || kind.Contains("WallCap")) foot = size;
        else if (kind.Contains("Wall")) foot = new Vector2(size.x, 0.4f);
        else if (kind.StartsWith("Grave") || kind.StartsWith("Komainu") || kind.EndsWith("Lantern")) foot = new Vector2(Mathf.Min(size.x, 0.8f), 0.4f);
        return foot != Vector2.zero;
    }

    // Pictures that lie on the ground (the castle hill, paddies, canal bridges): drawn under people
    static bool IsFlat(string kind) => kind == "CastleHill" || kind.StartsWith("Paddy") || kind.StartsWith("CanalBridge");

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
        NavTarget[] targets = Object.FindObjectsByType<NavTarget>(FindObjectsInactive.Include);   // doors and errand spots stay reachable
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
            bool solid = FootSize.TryGetValue(kind, out Vector2 foot) || AutoFoot(kind, sprite, out foot);
            if (solid && System.Array.Exists(targets, t =>
                    Vector2.Distance(t.transform.position, go.transform.position) < 1.5f))
                Debug.LogWarning("Trees: " + go.name + " stands at a door or errand spot, left without a collider.", go);
            else if (solid)
            {
                BoxCollider2D box = go.AddComponent<BoxCollider2D>();
                box.size = foot;
                box.offset = new Vector2(0f, foot.y / 2f);
            }
            if (kind.StartsWith("Stairs"))   // walked on: drawn under people, slows the player (StairZone)
            {
                group.sortingOrder = GroundSortingOrder;
                BoxCollider2D steps = go.AddComponent<BoxCollider2D>();
                steps.isTrigger = true;
                steps.size = sprite.bounds.size;
                steps.offset = new Vector2(0f, sprite.bounds.size.y / 2f);
                go.AddComponent<StairZone>();
            }
            if (IsFlat(kind)) group.sortingOrder = GroundSortingOrder;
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
