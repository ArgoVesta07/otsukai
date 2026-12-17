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
// Picnic sheets lie on the ground (sorting order below people). The "Town Trees" object is rebuilt on every run.
// Hand edits in the scene survive it: before rebuilding, the placer saves every object that was moved (by its root or
// its Visual), given another Sorting Group order, deleted or left without its Visual to
// Design/town-v2/Town_Map_v2_tree_edits.csv (keyed by kind and the CSV position, which each object's name carries
// after "@"), and applies that file when placing. Undo works.
public static class TreePlacer
{
    const string CsvPath = "Design/town-v2/Town_Map_v2_trees.csv";
    const string EditsPath = "Design/town-v2/Town_Map_v2_tree_edits.csv";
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

    class Edit { public float x, y; public int order; public bool hasOrder, removed; }
    static string Key(string kind, string x, string y) => kind.Trim() + "|" + x.Trim() + "|" + y.Trim();
    static string F(float f) => f.ToString("0.###", CultureInfo.InvariantCulture);

    static System.Collections.Generic.Dictionary<string, Edit> LoadEdits()
    {
        var edits = new System.Collections.Generic.Dictionary<string, Edit>();
        if (!File.Exists(EditsPath)) return edits;
        string[] lines = File.ReadAllLines(EditsPath);
        for (int i = 1; i < lines.Length; i++)
        {
            string[] v = lines[i].Split(',');   // Kind,X,Y,NewX,NewY,Order,Removed
            if (v.Length < 7) continue;
            var e = new Edit { removed = v[6].Trim() == "1" };
            e.x = float.Parse(v[3], CultureInfo.InvariantCulture); e.y = float.Parse(v[4], CultureInfo.InvariantCulture);
            e.hasOrder = int.TryParse(v[5], out e.order);
            edits[Key(v[0], v[1], v[2])] = e;
        }
        return edits;
    }

    // Reads the hand edits off the current "Town Trees" and writes them to EditsPath. Objects whose name has no "@" key
    // (placed before keys existed) are matched to the CSV line in their name, so run it before town_map.py changes the CSV.
    [MenuItem("Otsukai/Town/Rebuild Steps/Save Tree Edits")]
    public static void SaveEdits()
    {
        GameObject root = GameObject.Find(RootName);
        if (root == null || !File.Exists(CsvPath)) return;
        string[] lines = File.ReadAllLines(CsvPath);
        var rows = new System.Collections.Generic.List<string>();   // keys of the CSV, in order
        var csvOrder = new System.Collections.Generic.Dictionary<string, int>();   // the CSV's own Order column
        for (int i = 1; i < lines.Length; i++)
        {
            string[] v = lines[i].Split(',');
            rows.Add(v.Length >= 3 ? Key(v[0], v[1], v[2]) : "");
            if (v.Length >= 4 && int.TryParse(v[3], out int o)) csvOrder[rows[rows.Count - 1]] = o;
        }
        var found = new System.Collections.Generic.HashSet<string>();
        var output = new System.Collections.Generic.List<string> { "Kind,X,Y,NewX,NewY,Order,Removed" };
        int moved = 0, removed = 0, ordered = 0;
        foreach (Transform t in root.transform)
        {
            string key = null;
            int at = t.name.IndexOf(" @ ");
            if (at >= 0)
            {
                string kindPart = t.name.Substring(0, t.name.LastIndexOf(' ', at - 1));
                string[] xy = t.name.Substring(at + 3).Split(' ');
                if (xy.Length == 2) key = Key(kindPart, xy[0], xy[1]);
            }
            else
            {
                int sp = t.name.LastIndexOf(' ');
                if (sp > 0 && int.TryParse(t.name.Substring(sp + 1), out int line) && line >= 1 && line <= rows.Count) key = rows[line - 1];
            }
            if (key == null) { Debug.LogWarning("Trees: '" + t.name + "' is not from the trees CSV, its edits are not saved.", t); continue; }
            found.Add(key);
            string[] k = key.Split('|');
            float x = float.Parse(k[1], CultureInfo.InvariantCulture), y = float.Parse(k[2], CultureInfo.InvariantCulture);

            Transform visual = t.Find("Visual");
            SpriteRenderer sr = visual != null ? visual.GetComponent<SpriteRenderer>() : null;
            // removed by hand: the object switched off or its Visual deleted (a hidden Visual may be HourVisibility's, not a removal)
            bool gone = !t.gameObject.activeSelf || visual == null || sr == null || sr.sprite == null;
            float nx = x, ny = y;
            if (!gone)
            {
                nx = t.position.x + visual.localPosition.x;
                ny = t.position.y + 0.5f + visual.localPosition.y - sr.sprite.bounds.size.y / 2f;
            }
            SortingGroup group = t.GetComponent<SortingGroup>();
            int order = group != null ? group.sortingOrder : 0;
            int expected = csvOrder.TryGetValue(key, out int co) ? co : IsFlat(k[0]) || k[0].StartsWith("Stairs") || k[0] == "PicnicSheet" ? GroundSortingOrder : 0;
            bool isMoved = Mathf.Abs(nx - x) > 0.005f || Mathf.Abs(ny - y) > 0.005f, isOrdered = order != expected;
            if (t.childCount > 1) Debug.LogWarning("Trees: '" + t.name + "' has extra children; only its Visual is saved. Put copies in town_map.py.", t);
            if (!gone && !isMoved && !isOrdered) continue;
            output.Add(string.Join(",", k[0], k[1], k[2], F(nx), F(ny), isOrdered ? order.ToString() : "", gone ? "1" : "0"));
            if (gone) removed++; else { if (isMoved) moved++; if (isOrdered) ordered++; }
        }
        // deleted outright, or removed earlier (never placed): stays removed while the CSV still has it
        foreach (string key in rows)
            if (key != "" && !found.Contains(key) &&
                AssetDatabase.LoadAssetAtPath<Sprite>(SpriteFolder + "Temp_" + key.Split('|')[0] + ".png") != null)   // not just a missing sprite
            {
                string[] k = key.Split('|');
                output.Add(string.Join(",", k[0], k[1], k[2], k[1], k[2], "", "1"));
                removed++;
            }
        File.WriteAllLines(EditsPath, output);
        Debug.Log("Trees: hand edits saved to " + EditsPath + " (" + moved + " moved, " + ordered + " sorting order, " + removed + " removed).");
    }

    [MenuItem("Otsukai/Town/Rebuild Steps/Place Trees")]
    static void Place()
    {
        if (!File.Exists(CsvPath))
        {
            Debug.LogWarning("Trees: " + CsvPath + " not found. Run 'python3 Design/town-v2/town_map.py Design/town-v2'.");
            return;
        }
        SaveEdits();   // keep what was changed by hand in the scene
        var edits = LoadEdits();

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
            edits.TryGetValue(Key(kind, v[1], v[2]), out Edit edit);
            if (edit != null && edit.removed) continue;
            if (edit != null) { x = edit.x; y = edit.y; }
            GameObject go = new GameObject(kind + " " + i + " @ " + v[1].Trim() + " " + v[2].Trim());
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
            else if (v.Length > 3 && int.TryParse(v[3], out int order)) group.sortingOrder = order;   // Order column: set by hand in town_map.py
            if (kind == "PicnicSheet")
            {
                group.sortingOrder = GroundSortingOrder;
                go.AddComponent<HourVisibility>().hours = new[] { new Vector2(10f, 17f) };   // hanami by day only
            }
            if (v.Length >= 4 && int.TryParse(v[3], out int csvOrder)) group.sortingOrder = csvOrder;   // Order column (town_map.py HAND_ORDER)
            if (edit != null && edit.hasOrder) group.sortingOrder = edit.order;
            placed++;
        }

        EditorSceneManager.MarkSceneDirty(root.scene);
        Debug.Log("Trees: " + placed + " placed under '" + RootName + "' from " + CsvPath + ".");
    }
}
