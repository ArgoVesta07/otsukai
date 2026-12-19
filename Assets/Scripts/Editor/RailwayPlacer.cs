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
//   two barriers (invisible solid lines, on while closed) and the fumikiri art from Assets/Art/Railway
//   (Design/sprites/crossing.js): a pole with two lamps and a gearbox with a turning arm on each side.
// Blockout looks use Unity's built-in UI box sprite with a tint (on a "Visual" child), until the visual session makes real art.
// Running it again updates everything in place (crossings no longer in the CSV are removed); Undo works.
public static class RailwayPlacer
{
    const string GroundCsv = "Design/town-v2/Town_Map_v2_ground.csv";
    const string CrossingCsv = "Design/town-v2/Town_Map_v2_crossings.csv";
    const string RootName = "Railway";
    const string BlockedName = "Blocked Ground";
    const string TrainName = "Train";
    const string TempFolder = "Assets/Art/TempSprites/";
    const string CrossingPrefix = "Crossing_";
    const string UndoName = "Place railway";
    const float BarrierThickness = 0.3f;

    internal static readonly HashSet<string> BlockedKinds = new HashSet<string> { "rail", "river", "forest", "bamboo", "hedge", "platform" };
    static readonly Color TrainColor = new Color(0.25f, 0.45f, 0.35f);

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
        float half = TrainCars(train, box, rail) / 2f + 2f;   // starts and ends fully off the map
        train.transform.position = new Vector3(map.x - half, rail.y + rail.h / 2f, 0f);
        train.SetActive(false);
        Undo.RecordObject(schedule, UndoName);
        schedule.train = train.transform;
        schedule.trainStartX = map.x - half;
        schedule.trainEndX = map.x + map.w + half;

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

        // old blockout lights (first version of this tool)
        foreach (string old in new[] { "Light Left", "Light Right" })
        {
            Transform t = go.transform.Find(old);
            if (t != null) Undo.DestroyObjectImmediate(t.gameObject);
        }

        // Fumikiri art: north of the track the pole and gearbox stand west of the road, south of it east of the road;
        // each arm turns on its gearbox and lies across the road when down.
        Sprite pole = Art("Crossing_Pole"), gear = Art("Crossing_Gearbox"), glow = Art("Crossing_Glow");
        Sprite arm = Art("Crossing_Arm_" + c.w) ?? Art("Crossing_Arm_4");
        List<SpriteRenderer> lights = new List<SpriteRenderer>();
        List<Transform> arms = new List<Transform>();
        float feet = c.h / 2f + BarrierThickness;
        if (pole != null && gear != null && glow != null && arm != null)
        {
            arms.Add(Side(go, "Side North", 1, feet, c.w, pole, gear, arm, glow, lights));
            arms.Add(Side(go, "Side South", -1, -feet, c.w, pole, gear, arm, glow, lights));
        }
        else Debug.LogWarning("Railway: crossing art missing in " + ArtFolder + " (run 'node Design/sprites/crossing.js export').");

        Undo.RecordObject(crossing, UndoName);
        crossing.barriers = barriers;
        crossing.lights = lights.ToArray();
        crossing.arms = arms.ToArray();
        crossing.armDownAngles = new[] { 0f, 180f };
    }

    const string ArtFolder = "Assets/Art/Railway/";
    static Sprite Art(string name) => AssetDatabase.LoadAssetAtPath<Sprite>(ArtFolder + name + ".png");

    // Lamp centres on the pole sprite (px from its top left) and the arm's turning point on the gearbox and on the
    // arm sprite (as a share of its size: the arms come in two lengths); measured on the Gemini art G62
    // (Design/art/in/g62_*.png pixelized to Assets/Art/Railway)
    static readonly Vector2[] LampPx = { new Vector2(7, 45), new Vector2(26, 45) };
    static readonly Vector2 GearPivotPx = new Vector2(24, 26), ArmPivotShare = new Vector2(0.149f, 0.42f);
    const float Px = 1f / 32f;

    // One side of the crossing: pole + gearbox (one sorting group at their feet), the arm pivot (returned) and two lamp glows
    static Transform Side(GameObject crossing, string name, int side, float feetY, int roadWidth, Sprite pole, Sprite gear,
                          Sprite arm, Sprite glow, List<SpriteRenderer> lights)
    {
        GameObject root = Child(crossing, name);
        float gearX = side * -(roadWidth / 2f + 0.5f), poleX = side * -(roadWidth / 2f + 1.5f);
        root.transform.localPosition = new Vector3((gearX + poleX) / 2f, feetY, 0f);
        if (root.GetComponent<UnityEngine.Rendering.SortingGroup>() == null) Undo.AddComponent<UnityEngine.Rendering.SortingGroup>(root);
        BoxCollider2D foot = root.GetComponent<BoxCollider2D>();
        if (foot == null) foot = Undo.AddComponent<BoxCollider2D>(root);
        Undo.RecordObject(foot, UndoName);
        foot.isTrigger = false;
        foot.size = new Vector2(1.6f, 0.4f);
        foot.offset = new Vector2(0f, 0.2f);
        float localGear = gearX - (gearX + poleX) / 2f, localPole = poleX - (gearX + poleX) / 2f;

        Put(Child(root, "Pole"), pole, new Vector2(localPole, 1.5f), 0);
        Put(Child(root, "Gearbox"), gear, new Vector2(localGear, 0.75f), 0);
        foreach (Vector2 lamp in LampPx)
        {
            GameObject l = Child(root, lamp.x < 16 ? "Lamp Left" : "Lamp Right");
            SpriteRenderer sr = Put(l, glow, new Vector2(localPole + (lamp.x - 16f) * Px, (96f - lamp.y) * Px), 2);
            sr.enabled = false;
            lights.Add(sr);
        }

        GameObject pivot = Child(root, "Arm Pivot");
        pivot.transform.localPosition = new Vector3(localGear + (GearPivotPx.x - 16f) * Px, (48f - GearPivotPx.y) * Px, 0f);
        pivot.transform.localEulerAngles = new Vector3(0f, 0f, 90f);   // up while open
        Vector2 armSize = arm.rect.size, armPivot = Vector2.Scale(armSize, ArmPivotShare);
        SpriteRenderer armSr = Put(Child(pivot, "Arm"), arm,
            new Vector2((armSize.x / 2f - armPivot.x) * Px, -(armSize.y / 2f - armPivot.y) * Px), 1);
        armSr.flipY = side < 0;   // the south arm turns to 180: keep the tag under the bar
        return pivot.transform;
    }

    static SpriteRenderer Put(GameObject go, Sprite sprite, Vector2 localPos, int order)
    {
        go.transform.localPosition = localPos;
        go.transform.localRotation = Quaternion.identity;   // made under the turned arm pivot, it would keep a -90 turn
        go.transform.localScale = Vector3.one;
        SpriteRenderer sr = go.GetComponent<SpriteRenderer>();
        if (sr == null) sr = Undo.AddComponent<SpriteRenderer>(go);
        Undo.RecordObject(sr, UndoName);
        sr.sprite = sprite;
        sr.color = Color.white;
        sr.sortingOrder = order;
        return sr;
    }

    // Invisible solid line across the road, on while closed (the arm is the picture)
    static GameObject Barrier(GameObject parent, string name, float y, float width, Sprite box)
    {
        GameObject b = Child(parent, name);
        b.transform.localPosition = new Vector3(0f, y, 0f);
        Transform oldVisual = b.transform.Find("Visual");
        if (oldVisual != null) Undo.DestroyObjectImmediate(oldVisual.gameObject);
        BoxCollider2D col = b.GetComponent<BoxCollider2D>();
        if (col == null) col = Undo.AddComponent<BoxCollider2D>(b);
        Undo.RecordObject(col, UndoName);
        col.isTrigger = false;
        col.offset = Vector2.zero;
        col.size = new Vector2(width, BarrierThickness);
        b.SetActive(false);   // LevelCrossing shows it while closed
        return b;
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

    // Train cars (G128 art in TempSprites), two like the town picture: rear car = the lead car as drawn (cab facing west),
    // front car = the lead mirrored (cab facing east: TrainSchedule runs the train west to east); wheels on the lower
    // rail of the south track (the band holds two tracks).
    // Without the art: the old blockout box. Returns the train's length.
    static float TrainCars(GameObject train, Sprite box, Rect rail)
    {
        Sprite lead = AssetDatabase.LoadAssetAtPath<Sprite>(TempFolder + "Temp_TrainLead.png");
        if (lead == null)
        {
            Debug.LogWarning("Railway: train art missing in " + TempFolder + ", using the blockout box.");
            Box(train, box, TrainColor, new Vector2(12f, rail.h - 0.6f));
            return 12f;
        }
        Transform blockout = train.transform.Find("Visual");
        if (blockout != null) Undo.DestroyObjectImmediate(blockout.gameObject);

        const float Wheels = -0.95f;   // the south track's lower rail, from the middle of the rail band
        Sprite[] cars = { lead, lead };
        float length = 0f;
        foreach (Sprite s in cars) length += s.bounds.size.x;
        float x = -length / 2f;
        for (int i = 0; i < cars.Length; i++)
        {
            GameObject car = Child(train, "Car" + i);
            SpriteRenderer sr = car.GetComponent<SpriteRenderer>();
            if (sr == null) sr = Undo.AddComponent<SpriteRenderer>(car);
            Undo.RecordObject(sr, UndoName);
            Undo.RecordObject(car.transform, UndoName);
            sr.sprite = cars[i];
            sr.flipX = i == cars.Length - 1;
            Bounds b = cars[i].bounds;   // centre pivot, so flipping keeps the bounds
            car.transform.localPosition = new Vector3(x - b.min.x, Wheels - b.min.y, 0f);
            x += b.size.x;
        }
        Transform extra;   // a car left over from a longer train
        while ((extra = train.transform.Find("Car" + cars.Length)) != null) Undo.DestroyObjectImmediate(extra.gameObject);
        return length;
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
