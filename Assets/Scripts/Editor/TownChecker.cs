using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

// Otsukai > Check Town: looks at the open scene (no Play needed) and lists what looks wrong in the Console, one
// warning per kind of problem with the objects' names. Click a warning to select the first object it names.
// - rail, water and forest tiles (Town_Map_v2_ground.csv) the player could walk on;
// - doors, errand spots and people the player can't reach from home (walking tile by tile around solid colliders);
// - errand ids (ErrandData steps, companions) with no matching NavTarget / ErrandSpot / NPC / Follower in the scene;
// - level crossings without barriers or lights, no TrainSchedule or no train;
// - rooms (RoomArea) inside the town map; camera bounds / MapBounds not matching the map size.
// It only reports; it never changes the scene.
public static class TownChecker
{
    const string GroundCsv = "Design/town-v2/Town_Map_v2_ground.csv";
    const int MaxNames = 8;

    static int problems;

    [MenuItem("Otsukai/Town/Check Town")]
    static void Check() => Run();

    // Returns the number of problems found (Otsukai > Town > Rebuild Town runs it at the end)
    internal static int Run()
    {
        problems = 0;
        List<RailwayPlacer.Rect> areas = RailwayPlacer.ReadRects(GroundCsv, out List<string> kinds);
        int mapIndex = kinds.IndexOf("ground");
        if (mapIndex < 0)
        {
            Debug.LogWarning("Check town: no 'ground' row in " + GroundCsv + ". Run town_map.py.");
            return 1;
        }
        RailwayPlacer.Rect map = areas[mapIndex];
        Physics2D.SyncTransforms();

        bool[,] open = OpenTiles(map);
        CheckBlockedGround(map, areas, kinds, open);
        CheckReachable(map, open);
        CheckIds();
        CheckRailway();
        CheckRoomsAndBounds(map);

        if (problems == 0) Debug.Log("Check town: no problems found.");
        else Debug.LogWarning("Check town: " + problems + " problem(s), see the warnings above.");
        return problems;
    }

    // ---------- walking grid ----------

    // True for tiles whose centre has no solid collider (people and the dog don't count: they move or step aside)
    static bool[,] OpenTiles(RailwayPlacer.Rect map)
    {
        bool[,] open = new bool[map.w, map.h];
        for (int x = 0; x < map.w; x++)
        for (int y = 0; y < map.h; y++)
            open[x, y] = IsOpen(new Vector2(map.x + x + 0.5f, map.y + y + 0.5f));
        return open;
    }

    static bool IsOpen(Vector2 p)
    {
        foreach (Collider2D c in Physics2D.OverlapPointAll(p))
        {
            if (c.isTrigger || !c.enabled) continue;
            if (c.GetComponentInParent<PlayerMovement>() || c.GetComponentInParent<NPC>() ||
                c.GetComponentInParent<Follower>() || c.GetComponentInParent<LooseDog>()) continue;
            return false;
        }
        return true;
    }

    static bool InMap(RailwayPlacer.Rect map, Vector2 p) =>
        p.x >= map.x && p.y >= map.y && p.x < map.x + map.w && p.y < map.y + map.h;

    static Vector2Int Tile(RailwayPlacer.Rect map, Vector2 p) =>
        new Vector2Int(Mathf.FloorToInt(p.x) - map.x, Mathf.FloorToInt(p.y) - map.y);

    // ---------- checks ----------

    static void CheckBlockedGround(RailwayPlacer.Rect map, List<RailwayPlacer.Rect> areas, List<string> kinds, bool[,] open)
    {
        string[,] kindAt = new string[map.w, map.h];
        for (int i = 0; i < areas.Count; i++)
        {
            RailwayPlacer.Rect a = areas[i];
            for (int x = Mathf.Max(a.x, map.x); x < Mathf.Min(a.x + a.w, map.x + map.w); x++)
            for (int y = Mathf.Max(a.y, map.y); y < Mathf.Min(a.y + a.h, map.y + map.h); y++)
                kindAt[x - map.x, y - map.y] = kinds[i];
        }

        Dictionary<string, List<string>> walkable = new Dictionary<string, List<string>>();
        for (int x = 0; x < map.w; x++)
        for (int y = 0; y < map.h; y++)
        {
            string k = kindAt[x, y];
            if (k == null || !RailwayPlacer.BlockedKinds.Contains(k) || !open[x, y]) continue;
            if (!walkable.TryGetValue(k, out List<string> list)) walkable[k] = list = new List<string>();
            list.Add("(" + (map.x + x) + ", " + (map.y + y) + ")");
        }
        foreach (KeyValuePair<string, List<string>> kv in walkable)
            Report(kv.Value.Count + " " + kv.Key + " tile(s) can be walked on (run Otsukai > Town > Place Railway): " +
                   Names(kv.Value), null);
    }

    static void CheckReachable(RailwayPlacer.Rect map, bool[,] open)
    {
        PlayerMovement player = Object.FindAnyObjectByType<PlayerMovement>(FindObjectsInactive.Include);
        if (player == null || !InMap(map, player.transform.position))
        {
            Report("the player is not in the town map, so reachability was not checked.", player);
            return;
        }

        // flood fill from the player's tile over open tiles
        bool[,] reached = new bool[map.w, map.h];
        Queue<Vector2Int> queue = new Queue<Vector2Int>();
        Vector2Int start = Tile(map, player.transform.position);
        reached[start.x, start.y] = true;
        queue.Enqueue(start);
        Vector2Int[] steps = { Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right };
        while (queue.Count > 0)
        {
            Vector2Int t = queue.Dequeue();
            foreach (Vector2Int d in steps)
            {
                Vector2Int n = t + d;
                if (n.x < 0 || n.y < 0 || n.x >= map.w || n.y >= map.h || reached[n.x, n.y] || !open[n.x, n.y]) continue;
                reached[n.x, n.y] = true;
                queue.Enqueue(n);
            }
        }

        List<string> blocked = new List<string>(), cut = new List<string>();
        Object first = null;
        foreach (Component c in Places())
        {
            Vector2 p = c.transform.position;
            if (!InMap(map, p)) continue;   // rooms and things kept outside the map
            Vector2Int t = Tile(map, p);
            bool near = false;
            foreach (Vector2Int d in new[] { Vector2Int.zero, Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right })
            {
                Vector2Int n = t + d;
                if (n.x >= 0 && n.y >= 0 && n.x < map.w && n.y < map.h && reached[n.x, n.y]) { near = true; break; }
            }
            if (!IsOpen(p) && !(c is NPC)) blocked.Add(Label(c));
            else if (!near) cut.Add(Label(c));
            else continue;
            if (first == null) first = c;
        }
        if (blocked.Count > 0) Report(blocked.Count + " door(s) / spot(s) inside a wall or blocked ground: " + Names(blocked), first);
        if (cut.Count > 0) Report(cut.Count + " door(s) / spot(s) / people can't be reached from the player: " + Names(cut), first);
    }

    static void CheckIds()
    {
        HashSet<string> places = new HashSet<string>(), navs = new HashSet<string>(), companions = new HashSet<string>();
        foreach (NavTarget n in Object.FindObjectsByType<NavTarget>(FindObjectsInactive.Include)) { places.Add(n.targetId); navs.Add(n.targetId); }
        foreach (ErrandSpot s in Object.FindObjectsByType<ErrandSpot>(FindObjectsInactive.Include)) places.Add(s.targetId);
        foreach (NPC n in Object.FindObjectsByType<NPC>(FindObjectsInactive.Include)) places.Add(n.targetId);
        foreach (Follower f in Object.FindObjectsByType<Follower>(FindObjectsInactive.Include))
        {
            NPC npc = f.GetComponent<NPC>();
            companions.Add(!string.IsNullOrEmpty(f.followerId) ? f.followerId : npc != null ? npc.targetId : "");
        }

        QuestManager quest = Object.FindAnyObjectByType<QuestManager>(FindObjectsInactive.Include);
        if (quest == null || quest.ErrandLibrary == null) { Report("no QuestManager with an Errand Library in the scene.", quest); return; }

        List<string> missing = new List<string>();
        foreach (ErrandData e in quest.ErrandLibrary)
        {
            if (e == null) { missing.Add("(empty slot in Errand Library)"); continue; }
            if (!string.IsNullOrEmpty(e.companionId) && e.companionId != "Giver" && !companions.Contains(e.companionId))
                missing.Add(e.name + " companion '" + e.companionId + "'");
            if (e.steps == null) continue;
            foreach (ErrandStep s in e.steps)
            {
                if (!string.IsNullOrEmpty(s.targetId) && s.targetId != "Giver" && !places.Contains(s.targetId))
                    missing.Add(e.name + " target '" + s.targetId + "'");
                if (!string.IsNullOrEmpty(s.navTargetId) && s.navTargetId != "Giver" && !navs.Contains(s.navTargetId))
                    missing.Add(e.name + " arrow '" + s.navTargetId + "'");
            }
        }
        if (missing.Count > 0) Report(missing.Count + " errand id(s) with nothing in the scene: " + Names(missing), quest);
    }

    static void CheckRailway()
    {
        TrainSchedule[] schedules = Object.FindObjectsByType<TrainSchedule>(FindObjectsInactive.Include);
        if (schedules.Length != 1) Report(schedules.Length + " TrainSchedule objects (should be 1; run Place Railway).", null);
        foreach (TrainSchedule s in schedules)
            if (s.train == null) Report("TrainSchedule has no train.", s);

        LevelCrossing[] crossings = Object.FindObjectsByType<LevelCrossing>(FindObjectsInactive.Include);
        if (crossings.Length == 0) Report("no level crossings (run Place Railway).", null);
        foreach (LevelCrossing c in crossings)
        {
            bool barriersOk = c.barriers != null && c.barriers.Length > 0;
            if (barriersOk)
                foreach (GameObject b in c.barriers)
                {
                    BoxCollider2D box = b != null ? b.GetComponent<BoxCollider2D>() : null;
                    if (box == null || box.isTrigger) barriersOk = false;
                }
            if (!barriersOk) Report(c.name + ": a barrier is missing or not solid.", c);
            if (c.lights == null || c.lights.Length == 0 || System.Array.Exists(c.lights, l => l == null))
                Report(c.name + ": a warning light is missing.", c);
        }
    }

    static void CheckRoomsAndBounds(RailwayPlacer.Rect map)
    {
        UnityEngine.Rect town = new UnityEngine.Rect(map.x, map.y, map.w, map.h);
        List<string> inside = new List<string>();
        Object first = null;
        foreach (RoomArea r in Object.FindObjectsByType<RoomArea>(FindObjectsInactive.Include))
        {
            UnityEngine.Rect room = new UnityEngine.Rect(r.Center - r.size / 2f, r.size);
            if (!room.Overlaps(town)) continue;
            inside.Add(r.name);
            if (first == null) first = r;
        }
        if (inside.Count > 0) Report(inside.Count + " room(s) overlap the town map: " + Names(inside), first);

        CameraFollow cam = Object.FindAnyObjectByType<CameraFollow>(FindObjectsInactive.Include);
        if (cam != null)
        {
            SerializedObject so = new SerializedObject(cam);
            if (so.FindProperty("boundsSize").vector2Value != town.size || so.FindProperty("boundsCenter").vector2Value != town.center)
                Report("camera bounds don't match the map " + map.w + "x" + map.h + " (run Otsukai > Town > Fit Map Bounds).", cam);
        }
        GameObject edgeGo = GameObject.Find("MapBounds");
        EdgeCollider2D edge = edgeGo != null ? edgeGo.GetComponent<EdgeCollider2D>() : null;
        if (edge == null) Report("no 'MapBounds' Edge Collider 2D.", null);
        else
            foreach (Vector2 p in edge.points)
            {
                Vector2 w = edge.transform.TransformPoint(p + edge.offset);
                if (!Mathf.Approximately(w.x, town.xMin) && !Mathf.Approximately(w.x, town.xMax) ||
                    !Mathf.Approximately(w.y, town.yMin) && !Mathf.Approximately(w.y, town.yMax))
                {
                    Report("MapBounds doesn't match the map edge (run Otsukai > Town > Fit Map Bounds).", edge);
                    break;
                }
            }
    }

    // ---------- helpers ----------

    // Doors (NavTargets), errand spots and people: what errands and the HUD arrow send the player to
    static IEnumerable<Component> Places()
    {
        foreach (NavTarget n in Object.FindObjectsByType<NavTarget>(FindObjectsInactive.Exclude)) yield return n;
        foreach (ErrandSpot s in Object.FindObjectsByType<ErrandSpot>(FindObjectsInactive.Exclude)) yield return s;
        foreach (NPC n in Object.FindObjectsByType<NPC>(FindObjectsInactive.Exclude)) yield return n;
    }

    static string Label(Component c) => c.name + (c.transform.parent != null ? " (" + c.transform.parent.name + ")" : "");

    static string Names(List<string> names) =>
        string.Join(", ", names.GetRange(0, Mathf.Min(MaxNames, names.Count))) +
        (names.Count > MaxNames ? " … and " + (names.Count - MaxNames) + " more" : "");

    static void Report(string message, Object context)
    {
        problems++;
        Debug.LogWarning("Check town: " + message, context);
    }
}
