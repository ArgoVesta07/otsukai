using System.Collections.Generic;
using System.Globalization;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// Otsukai > Town > Place Railway: builds the "Railway" object of the open scene from the town layout CSVs
// (written by town_map.py):
// - TrainSchedule on the root, with a blockout train that runs the width of the map;
// - "Blocked Ground": solid colliders over every rail, water and forest (steep castle hill) tile (Town_Map_v2_ground.csv, last row wins, so
//   streets painted over the rail leave the crossings open and the bridge stays walkable);
// - one "Crossing_<Id>" per row of Town_Map_v2_crossings.csv: LevelCrossing, a trigger over the track tiles,
//   two barriers (solid, shown while closed) and two warning lights.
// Blockout looks use Unity's built-in UI box sprite with a tint (on a "Visual" child), until the visual session makes real art.
// Running it again updates everything in place (crossings no longer in the CSV are removed); Undo works.
public static class RailwayPlacer
{
    const string GroundCsv = "Design/town-v2/Town_Map_v2_ground.csv";
    const string CrossingCsv = "Design/town-v2/Town_Map_v2_crossings.csv";
    const string RootName = "Railway";
    const string BlockedName = "Blocked Ground";
    const string TrainName = "Train";
    const string CrossingPrefix = "Crossing_";
    const string UndoName = "Place railway";
    const float BarrierThickness = 0.3f;

    internal static readonly HashSet<string> BlockedKinds = new HashSet<string> { "rail", "river", "forest", "bamboo", "hedge" };
    static readonly Color TrainColor = new Color(0.25f, 0.45f, 0.35f);
    static readonly Color BarrierColor = new Color(0.95f, 0.8f, 0.2f);
    static readonly Color LightColor = new Color(0.9f, 0.15f, 0.15f);

    internal struct Rect { public string id; public int x, y, w, h; }

    [MenuItem("Otsukai/Town/Rebuild Steps/Place Railway")]
    static void Place()
    {
        if (!File.Exists(GroundCsv) || !File.Exists(CrossingCsv))
        {
            Debug.LogWarning("Railway: " + GroundCsv + " or " + CrossingCsv + " not found. Run 'python3 Design/town-v2/town_map.py Design/town-v2'.");
            return;
        }
        List<Rect> areas = ReadRects(GroundCsv, out List<string> kinds);
        List<Rect> crossings = ReadRects(CrossingCsv, out _);

        int mapIndex = kinds.IndexOf("ground");
        int railIndex = kinds.IndexOf("rail");
        if (mapIndex < 0 || railIndex < 0)
        {
            Debug.LogWarning("Railway: no 'ground' or 'rail' row in " + GroundCsv + ".");
            return;
        }
        Rect map = areas[mapIndex], rail = areas[railIndex];
        Sprite box = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd");

        GameObject root = GameObject.Find(RootName);
        if (root == null)
        {
            root = new GameObject(RootName);
            Undo.RegisterCreatedObjectUndo(root, UndoName);
        }
        TrainSchedule schedule = root.GetComponent<TrainSchedule>();
        if (schedule == null) schedule = Undo.AddComponent<TrainSchedule>(root);

        // Train: hidden until TrainSchedule runs it from one map edge to the other
        GameObject train = Child(root, TrainName);
        train.transform.position = new Vector3(map.x - 10f, rail.y + rail.h / 2f, 0f);
        Box(train, box, TrainColor, new Vector2(12f, rail.h - 0.6f));
        train.SetActive(false);
        Undo.RecordObject(schedule, UndoName);
        schedule.train = train.transform;
        schedule.trainStartX = map.x - 10f;
        schedule.trainEndX = map.x + map.w + 10f;

        int blocked = BuildBlockedGround(Child(root, BlockedName), areas, kinds, map);

        Dictionary<string, Transform> existing = new Dictionary<string, Transform>();
        foreach (Transform child in root.transform)
            if (child.name.StartsWith(CrossingPrefix)) existing[child.name.Substring(CrossingPrefix.Length)] = child;
        foreach (Rect c in crossings)
        {
            existing.Remove(c.id);
            BuildCrossing(Child(root, CrossingPrefix + c.id), c, box);
        }
        foreach (Transform gone in existing.Values) Undo.DestroyObjectImmediate(gone.gameObject);

        EditorSceneManager.MarkSceneDirty(root.scene);
        Debug.Log("Railway: " + crossings.Count + " crossings, " + blocked + " blocked rail / water areas under '" + RootName + "'.");
    }

    // Solid boxes over the rail and water tiles: each row split into runs, runs with the same span merged upwards.
    static int BuildBlockedGround(GameObject go, List<Rect> areas, List<string> kinds, Rect map)
    {
        string[,] kindAt = new string[map.w, map.h];
        for (int i = 0; i < areas.Count; i++)
        {
            Rect a = areas[i];
            for (int x = Mathf.Max(a.x, map.x); x < Mathf.Min(a.x + a.w, map.x + map.w); x++)
            for (int y = Mathf.Max(a.y, map.y); y < Mathf.Min(a.y + a.h, map.y + map.h); y++)
                kindAt[x - map.x, y - map.y] = kinds[i];
        }

        List<RectInt> boxes = new List<RectInt>();
        List<RectInt> open = new List<RectInt>();   // boxes that reached the row below
        for (int y = 0; y < map.h; y++)
        {
            List<RectInt> next = new List<RectInt>();
            for (int x = 0; x < map.w; x++)
            {
                if (!BlockedKinds.Contains(kindAt[x, y] ?? "")) continue;
                int start = x;
                while (x < map.w && BlockedKinds.Contains(kindAt[x, y] ?? "")) x++;
                int index = open.FindIndex(r => r.x == start && r.width == x - start && r.yMax == y);
                if (index >= 0)
                {
                    RectInt grown = open[index];
                    grown.height++;
                    open.RemoveAt(index);
                    next.Add(grown);
                }
                else next.Add(new RectInt(start, y, x - start, 1));
            }
            boxes.AddRange(open);   // not continued in this row: finished
            open = next;
        }
        boxes.AddRange(open);

        go.transform.position = Vector3.zero;
        foreach (BoxCollider2D old in go.GetComponents<BoxCollider2D>()) Undo.DestroyObjectImmediate(old);
        foreach (RectInt r in boxes)
        {
            BoxCollider2D c = Undo.AddComponent<BoxCollider2D>(go);
            c.offset = new Vector2(map.x + r.x + r.width / 2f, map.y + r.y + r.height / 2f);
            c.size = new Vector2(r.width, r.height);
        }
        return boxes.Count;
    }

    static void BuildCrossing(GameObject go, Rect c, Sprite box)
    {
        go.transform.position = new Vector3(c.x + c.w / 2f, c.y + c.h / 2f, 0f);

        BoxCollider2D area = go.GetComponent<BoxCollider2D>();
        if (area == null) area = Undo.AddComponent<BoxCollider2D>(go);
        Undo.RecordObject(area, UndoName);
        area.isTrigger = true;
        area.offset = Vector2.zero;
        area.size = new Vector2(c.w, c.h);

        LevelCrossing crossing = go.GetComponent<LevelCrossing>();
        if (crossing == null) crossing = Undo.AddComponent<LevelCrossing>(go);

        float north = c.h / 2f + BarrierThickness / 2f, south = -north;
        GameObject[] barriers = { Barrier(go, "Barrier North", north, c.w, box), Barrier(go, "Barrier South", south, c.w, box) };

        // lights at the roadside, left and right of the north barrier (blink in turn)
        SpriteRenderer[] lights =
        {
            Light(go, "Light Left", new Vector2(-c.w / 2f - 0.4f, north + 0.4f), box),
            Light(go, "Light Right", new Vector2(c.w / 2f + 0.4f, north + 0.4f), box)
        };

        Undo.RecordObject(crossing, UndoName);
        crossing.barriers = barriers;
        crossing.lights = lights;
    }

    static GameObject Barrier(GameObject parent, string name, float y, float width, Sprite box)
    {
        GameObject b = Child(parent, name);
        b.transform.localPosition = new Vector3(0f, y, 0f);
        Box(b, box, BarrierColor, new Vector2(width, BarrierThickness));
        BoxCollider2D col = b.GetComponent<BoxCollider2D>();
        if (col == null) col = Undo.AddComponent<BoxCollider2D>(b);
        Undo.RecordObject(col, UndoName);
        col.isTrigger = false;
        col.offset = Vector2.zero;
        col.size = new Vector2(width, BarrierThickness);
        b.SetActive(false);   // LevelCrossing shows it while closed
        return b;
    }

    static SpriteRenderer Light(GameObject parent, string name, Vector2 pos, Sprite box)
    {
        GameObject l = Child(parent, name);
        l.transform.localPosition = pos;
        SpriteRenderer sr = Box(l, box, LightColor, new Vector2(0.4f, 0.4f));
        sr.enabled = false;
        return sr;
    }

    // The named child of parent, made if missing; its transform and active state are recorded for Undo
    static GameObject Child(GameObject parent, string name)
    {
        Transform t = parent.transform.Find(name);
        if (t == null)
        {
            GameObject go = new GameObject(name);
            Undo.RegisterCreatedObjectUndo(go, UndoName);
            Undo.SetTransformParent(go.transform, parent.transform, UndoName);
            t = go.transform;
        }
        Undo.RecordObject(t, UndoName);
        Undo.RecordObject(t.gameObject, UndoName);
        return t.gameObject;
    }

    // A tinted box sprite of the given size (blockout look) on a "Visual" child, scaled to size. Simple draw mode:
    // the built-in box sprite is not Full Rect, so Sliced would warn.
    static SpriteRenderer Box(GameObject go, Sprite sprite, Color color, Vector2 size)
    {
        SpriteRenderer old = go.GetComponent<SpriteRenderer>();   // made by the first version of this tool
        if (old != null) Undo.DestroyObjectImmediate(old);

        GameObject visual = Child(go, "Visual");
        Vector2 spriteSize = sprite != null ? (Vector2)sprite.bounds.size : Vector2.one;
        visual.transform.localPosition = Vector3.zero;
        visual.transform.localScale = new Vector3(size.x / spriteSize.x, size.y / spriteSize.y, 1f);

        SpriteRenderer sr = visual.GetComponent<SpriteRenderer>();
        if (sr == null) sr = Undo.AddComponent<SpriteRenderer>(visual);
        Undo.RecordObject(sr, UndoName);
        sr.sprite = sprite;
        sr.color = color;
        sr.drawMode = SpriteDrawMode.Simple;
        return sr;
    }

    // Rows of Kind/Id,X,Y,W,H; the first column goes to kinds (and to Rect.id)
    internal static List<Rect> ReadRects(string path, out List<string> kinds)
    {
        List<Rect> list = new List<Rect>();
        kinds = new List<string>();
        string[] lines = File.ReadAllLines(path);
        for (int i = 1; i < lines.Length; i++)
        {
            string[] v = lines[i].Split(',');
            if (v.Length < 5 || string.IsNullOrWhiteSpace(v[0])) continue;
            kinds.Add(v[0].Trim());
            list.Add(new Rect
            {
                id = v[0].Trim(),
                x = int.Parse(v[1], CultureInfo.InvariantCulture),
                y = int.Parse(v[2], CultureInfo.InvariantCulture),
                w = int.Parse(v[3], CultureInfo.InvariantCulture),
                h = int.Parse(v[4], CultureInfo.InvariantCulture)
            });
        }
        return list;
    }
}
