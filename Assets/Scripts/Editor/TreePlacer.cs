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
// Picnic sheets lie on the ground (sorting order below people).
// Hand edits in the scene are never undone: a run only ADDS objects for CSV rows that were never placed
// (TownTreesRecord on "Town Trees" lists the rows placed so far, by kind and CSV position, which each object's name
// carries after "@"; Town_Map_v2_tree_placed.txt is only read once, for scenes made before the record). Existing objects, copies, moves, orders and deletions made by hand stay as they
// are. An object whose row left the CSV (moved or dropped in town_map.py) goes only while it is untouched; edited,
// it stays and is reported. A Visual still at the height the tool gave it follows a resized sprite (so the feet stay on
// the ground); a Visual moved by hand is left alone. Undo works.
public static class TreePlacer
{
    const string CsvPath = "Design/town-v2/Town_Map_v2_trees.csv";
    const string EditsPath = "Design/town-v2/Town_Map_v2_tree_edits.csv";
    const string PlacedPath = "Design/town-v2/Town_Map_v2_tree_placed.txt";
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
            { "Backstop", new Vector2(8f, 0.3f) }, { "SchoolBenchSide", new Vector2(0.8f, 1f) },
            { "BikeShelter", new Vector2(2f, 0.5f) }, { "BikeRackBikes", new Vector2(1.8f, 0.5f) }, { "PlanterTree", new Vector2(4f, 1f) },
            { "PlanterBush", new Vector2(2f, 0.8f) }, { "FlowerBox", new Vector2(2f, 0.6f) }, { "BenchSchool", new Vector2(1.8f, 0.4f) },
            { "BenchFlat", new Vector2(1.8f, 0.4f) }, { "BackstopCurve", new Vector2(4.4f, 0.4f) }, { "ScoreBench", new Vector2(1.6f, 0.4f) }, { "BatRack", new Vector2(1f, 0.3f) },
            { "SchoolShed", new Vector2(1.5f, 0.8f) }, { "DrinkFountain", new Vector2(1.2f, 0.5f) }, { "PicnicTable", new Vector2(2f, 0.8f) },
            { "GuardBooth", new Vector2(2f, 0.8f) }, { "SchoolGateN", new Vector2(0.6f, 0.4f) }, { "SchoolGateS", new Vector2(0.6f, 0.4f) },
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
        else if (kind.StartsWith("Car")) foot = new Vector2(size.x * 0.9f, Mathf.Min(1.2f, size.y * 0.6f));   // parked car body
        else if (kind.StartsWith("FarmFence")) foot = new Vector2(size.x, 0.3f);
        else if (kind == "ParkFenceSide") foot = new Vector2(0.3f, size.y);           // runs away from the viewer
        else if (kind.StartsWith("ParkFence")) foot = new Vector2(Mathf.Max(size.x, 0.3f), 0.3f);
        else if (kind == "ParkTable" || kind == "ParkBench") foot = new Vector2(size.x * 0.9f, 0.4f);
        else if (kind == "OldBench" || kind == "Rickshaw" || kind == "Barrels") foot = new Vector2(size.x * 0.9f, 0.5f);
        else if (kind == "BusShelter" || kind == "PinePlanter" || kind == "EkimaeBench" || kind == "PlatformBench") foot = new Vector2(size.x * 0.9f, 0.5f);
        else if (kind == "BusSign" || kind == "StationClock" || kind == "Timetable" || kind == "RoundPostbox") foot = new Vector2(0.4f, 0.3f);
        else if (kind == "PhoneBooth" || kind == "PlatformVending") foot = new Vector2(Mathf.Min(size.x, 0.9f), 0.5f);
        else if (kind.StartsWith("ArcadePost") || kind == "CatenaryPole") foot = new Vector2(0.3f, 0.3f);
        else if (kind == "PotPine" || kind == "ShopSign" || kind == "PotTree" || kind == "MenuBoard") foot = new Vector2(Mathf.Min(size.x, 0.8f), 0.4f);
        else if (kind.StartsWith("Vending")) foot = new Vector2(0.9f, 0.6f);
        else if (kind == "Gachapon" || kind == "RecycleBins" || kind.StartsWith("Bike") || kind == "FlowerPlanter") foot = new Vector2(size.x * 0.9f, 0.5f);
        else if (kind.StartsWith("LampBanner") || kind.StartsWith("ShotengaiGate")) foot = new Vector2(0.4f, 0.4f);   // gates: the near / left post (the other post below)
        else if (kind.StartsWith("Grave") || kind.StartsWith("Komainu") || kind.EndsWith("Lantern")) foot = new Vector2(Mathf.Min(size.x, 0.8f), 0.4f);
        return foot != Vector2.zero;
    }

    static void AddPost(GameObject go, Vector2 offset)
    {
        BoxCollider2D post = go.AddComponent<BoxCollider2D>();
        post.size = new Vector2(0.4f, 0.4f);
        post.offset = offset;
    }

    // Pictures that lie on the ground (the castle hill, paddies, canal bridges): drawn under people
    static bool IsFlat(string kind) => kind == "CastleHill" || kind == "CastleGround" || kind == "SchoolDiamond" || kind.StartsWith("Paddy") || kind.StartsWith("CanalBridge") || kind == "CanalSteps" || kind == "Kawabune" || kind.StartsWith("PlatformRamp");

    class Edit { public float x, y; public int order; public bool hasOrder, removed; }
    static string Key(string kind, string x, string y) => kind.Trim() + "|" + x.Trim() + "|" + y.Trim();
    static string F(float f) => f.ToString("0.###", CultureInfo.InvariantCulture);

    // The trees CSV the scene's older names ("Kind 12", no "@") were placed from (2026-12-17): their line numbers
    // point into this file, not into the current CSV
    const string LegacyCsvPath = "Design/town-v2/Town_Map_v2_trees_legacy.csv";
    static System.Collections.Generic.List<string> legacyRows;
    static System.Collections.Generic.List<string> LegacyRows()
    {
        if (legacyRows != null) return legacyRows;
        legacyRows = new System.Collections.Generic.List<string>();
        if (File.Exists(LegacyCsvPath))
        {
            string[] lines = File.ReadAllLines(LegacyCsvPath);
            for (int i = 1; i < lines.Length; i++) { string[] v = lines[i].Split(','); legacyRows.Add(v.Length >= 3 ? Key(v[0], v[1], v[2]) : ""); }
        }
        return legacyRows;
    }

    // The CSV key an object carries in its name ("Kind 12 @ x y"); legacy names ("Kind 12") by their line in the legacy CSV
    static string KeyOf(Transform t, System.Collections.Generic.List<string> rows)
    {
        if (LegacyRows().Count > 0) rows = LegacyRows();
        int at = t.name.IndexOf(" @ ");
        if (at >= 0)
        {
            string kindPart = t.name.Substring(0, t.name.LastIndexOf(' ', at - 1));
            string[] xy = t.name.Substring(at + 3).Split(' ');
            return xy.Length == 2 ? Key(kindPart, xy[0], xy[1]) : null;   // a copy ("... (1)") has no key
        }
        int sp = t.name.LastIndexOf(' ');
        return sp > 0 && int.TryParse(t.name.Substring(sp + 1), out int line) && line >= 1 && line <= rows.Count ? rows[line - 1] : null;
    }

    static int DefaultOrder(string kind, string orderColumn) =>
        int.TryParse(orderColumn, out int o) ? o : IsFlat(kind) || kind.StartsWith("Stairs") || kind == "PicnicSheet" ? GroundSortingOrder : 0;

    // Still exactly as placed: switched on, Visual and sprite there, at the key's position, default order, no extra children
    static bool Untouched(Transform t, string key, int expectedOrder)
    {
        string[] k = key.Split('|');
        Transform visual = t.Find("Visual");
        SpriteRenderer sr = visual != null ? visual.GetComponent<SpriteRenderer>() : null;
        if (!t.gameObject.activeSelf || sr == null || sr.sprite == null || t.childCount > 1) return false;
        float x = t.position.x + visual.localPosition.x;
        float y = t.position.y + 0.5f + visual.localPosition.y - sr.sprite.bounds.size.y / 2f;
        SortingGroup g = t.GetComponent<SortingGroup>();
        return Mathf.Abs(x - float.Parse(k[1], CultureInfo.InvariantCulture)) < 0.005f &&
               Mathf.Abs(y - float.Parse(k[2], CultureInfo.InvariantCulture)) < 0.005f &&
               (g != null ? g.sortingOrder : 0) == expectedOrder && visual.localScale == Vector3.one;
    }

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
            string key = KeyOf(t, rows);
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
        var edits = LoadEdits();   // only used for rows placed for the first time (a fresh "Town Trees")
        string[] lines = File.ReadAllLines(CsvPath);
        var rows = new System.Collections.Generic.List<string>();
        for (int i = 1; i < lines.Length; i++)
        {
            string[] v = lines[i].Split(',');
            rows.Add(v.Length >= 3 ? Key(v[0], v[1], v[2]) : "");
        }

        GameObject root = GameObject.Find(RootName);
        bool fresh = root == null;
        if (fresh)
        {
            root = new GameObject(RootName);
            Undo.RegisterCreatedObjectUndo(root, UndoName);
        }
        TownTreesRecord record = root.GetComponent<TownTreesRecord>();
        if (record == null) record = fresh ? root.AddComponent<TownTreesRecord>() : Undo.AddComponent<TownTreesRecord>(root);
        else Undo.RecordObject(record, UndoName);
        int refreshed = RefreshVisuals(root, record);

        var placedBefore = new System.Collections.Generic.HashSet<string>();
        if (fresh) { }   // "Town Trees" deleted: everything is placed again (with Town_Map_v2_tree_edits.csv)
        else if (record.placed.Count > 0) placedBefore.UnionWith(record.placed);
        else if (File.Exists(PlacedPath)) placedBefore.UnionWith(File.ReadAllLines(PlacedPath));   // scene from before the record
        else placedBefore.UnionWith(rows);   // first run of this version: the scene already has every row
        if (!fresh) placedBefore.UnionWith(LegacyRows());   // every row of the legacy CSV was placed once

        // what is in the scene now, by key; objects whose row left the CSV go only while untouched
        var inScene = new System.Collections.Generic.HashSet<string>();
        var csvKeys = new System.Collections.Generic.HashSet<string>(rows);
        int dropped = 0;
        for (int c = root.transform.childCount - 1; c >= 0; c--)
        {
            Transform t = root.transform.GetChild(c);
            string key = KeyOf(t, rows);
            if (key == null) continue;   // a copy or something added by hand: kept
            inScene.Add(key);
            if (csvKeys.Contains(key)) continue;
            if (Untouched(t, key, DefaultOrder(key.Split('|')[0], ""))) { Undo.DestroyObjectImmediate(t.gameObject); dropped++; }
            else Debug.LogWarning("Trees: '" + t.name + "' is no longer in the CSV but was edited by hand, so it stays. Delete it yourself if it should go.", t);
        }

        int placed = 0, kept = 0, skipped = 0;
        NavTarget[] targets = Object.FindObjectsByType<NavTarget>(FindObjectsInactive.Include);   // doors and errand spots stay reachable
        for (int i = 1; i < lines.Length; i++)
        {
            string[] v = lines[i].Split(',');
            if (v.Length < 3 || string.IsNullOrWhiteSpace(v[0])) continue;
            string kind = v[0].Trim();
            string rowKey = rows[i - 1];
            if (inScene.Contains(rowKey)) { kept++; continue; }        // there already: left exactly as it is
            if (placedBefore.Contains(rowKey)) { skipped++; continue; }   // placed before and deleted by hand
            Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>(SpriteFolder + "Temp_" + kind + ".png");
            if (sprite == null) { Debug.LogWarning("Trees: " + SpriteFolder + "Temp_" + kind + ".png missing, '" + kind + "' skipped."); continue; }
            placedBefore.Add(rowKey);

            float x = float.Parse(v[1], CultureInfo.InvariantCulture), y = float.Parse(v[2], CultureInfo.InvariantCulture);
            edits.TryGetValue(Key(kind, v[1], v[2]), out Edit edit);
            if (edit != null && edit.removed) continue;
            if (edit != null) { x = edit.x; y = edit.y; }
            GameObject go = new GameObject(kind + " " + i + " @ " + v[1].Trim() + " " + v[2].Trim());
            if (!fresh) Undo.RegisterCreatedObjectUndo(go, UndoName);
            go.transform.SetParent(root.transform, false);
            go.transform.position = new Vector3(x, y - 0.5f, 0f);   // CSV = tile centre; root = bottom of the tile

            GameObject visual = new GameObject("Visual");
            visual.transform.SetParent(go.transform, false);
            visual.transform.localPosition = new Vector3(0f, sprite.bounds.size.y / 2f, 0f);
            record.autoVisuals.Add(visual.transform); record.autoY.Add(sprite.bounds.size.y / 2f);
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
                // gates stand on two posts: the front gate's left and right, the side gate's near and far (3 tiles up)
                if (kind == "ShotengaiGate") { box.offset = new Vector2(-1.8f, 0.2f); AddPost(go, new Vector2(1.8f, 0.2f)); }
                else if (kind.StartsWith("ShotengaiGateSide")) AddPost(go, new Vector2(0f, 3.0f));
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
            if (kind.StartsWith("ArcadeRoof")) go.AddComponent<RoofFade>();   // see-through while the player walks under it
            placed++;
        }

        placedBefore.IntersectWith(csvKeys);
        record.placed = new System.Collections.Generic.List<string>(placedBefore);
        EditorSceneManager.MarkSceneDirty(root.scene);
        Debug.Log("Trees: " + placed + " new placed under '" + RootName + "', " + kept + " left as they are, " + skipped +
                  " deleted by hand stay deleted, " + dropped + " untouched ones whose row left the CSV removed, " + refreshed +
                  " Visuals moved to their resized sprite's height.");
    }

    // A Visual still where the tool put it (x 0, scale 1, recorded height) moves to its sprite's current half height;
    // a Visual with no record that already sits at the half height gets one. Anything else was moved by hand: kept.
    static int RefreshVisuals(GameObject root, TownTreesRecord record)
    {
        for (int i = record.autoVisuals.Count - 1; i >= 0; i--)
            if (record.autoVisuals[i] == null) { record.autoVisuals.RemoveAt(i); record.autoY.RemoveAt(i); }
        var known = new System.Collections.Generic.HashSet<Transform>(record.autoVisuals);
        int moved = 0;
        foreach (Transform t in root.transform)
        {
            Transform visual = t.Find("Visual");
            SpriteRenderer sr = visual != null ? visual.GetComponent<SpriteRenderer>() : null;
            if (sr == null || sr.sprite == null || visual.localScale != Vector3.one || Mathf.Abs(visual.localPosition.x) > 0.001f) continue;
            float half = sr.sprite.bounds.size.y / 2f;
            int at = record.autoVisuals.IndexOf(visual);
            if (at < 0)
            {
                if (!known.Contains(visual) && Mathf.Abs(visual.localPosition.y - half) < 0.001f) { record.autoVisuals.Add(visual); record.autoY.Add(half); }
                continue;
            }
            if (Mathf.Abs(visual.localPosition.y - record.autoY[at]) > 0.001f) { record.autoVisuals.RemoveAt(at); record.autoY.RemoveAt(at); continue; }   // moved by hand since
            if (Mathf.Abs(half - record.autoY[at]) < 0.001f) continue;
            Undo.RecordObject(visual, UndoName);
            visual.localPosition = new Vector3(0f, half, visual.localPosition.z);
            record.autoY[at] = half;
            moved++;
        }
        return moved;
    }
}
