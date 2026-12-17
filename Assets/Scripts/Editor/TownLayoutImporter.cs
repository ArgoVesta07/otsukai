using System.Collections.Generic;
using System.Globalization;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// Otsukai > Town > Import Layout CSV: reads Design/town-v2/Town_Map_v2.csv (made by town_map.py) and puts,
// under a "Town Layout" object in the open scene:
//   - one TownBuilding placeholder per building (footprint drawn in the Scene view),
//   - a NavTarget (HUD arrow) at each door that has a Target Id,
//   - an ErrandSpot with a trigger there when "Errand Spot" = Ya (not for buildings with a Door to an interior),
//     with the "Label" column as its Idle Label (the name shown when the player stands there; kept if already set).
// Running it again updates the existing objects instead of making new ones, so art placed under them stays; a building
// or door moved by hand (no longer where this tool put it, TownBuilding.toolRoot / toolDoor) is left where it is.
public static class TownLayoutImporter
{
    const string DefaultCsv = "Design/town-v2/Town_Map_v2.csv";
    const string RootName = "Town Layout";

    [MenuItem("Otsukai/Town/Rebuild Steps/Import Layout CSV")]
    static void Import()
    {
        string path = File.Exists(DefaultCsv) ? DefaultCsv
                    : EditorUtility.OpenFilePanel("Town layout CSV", "Design", "csv");
        if (string.IsNullOrEmpty(path)) return;

        string[] lines = File.ReadAllLines(path);
        if (lines.Length < 2)
        {
            Debug.LogWarning("Town layout: the CSV is empty.");
            return;
        }

        Dictionary<string, int> col = new Dictionary<string, int>();
        string[] header = lines[0].Split(',');
        for (int i = 0; i < header.Length; i++) col[header[i].Trim()] = i;

        string[] needed = { "No", "Name", "Size (tiles)", "Enterable", "Root X", "Root Y",
                            "Door X", "Door Y", "Target Id", "Errand Spot" };
        foreach (string c in needed)
        {
            if (!col.ContainsKey(c))
            {
                Debug.LogWarning("Town layout: column '" + c + "' is missing. Run town_map.py again.");
                return;
            }
        }

        GameObject root = GameObject.Find(RootName);
        if (root == null)
        {
            root = new GameObject(RootName);
            Undo.RegisterCreatedObjectUndo(root, "Import town layout");
        }

        int count = 0;
        Dictionary<string, Vector3> rootByNumber = new Dictionary<string, Vector3>();
        Dictionary<string, Vector3> doorByNumber = new Dictionary<string, Vector3>();
        for (int i = 1; i < lines.Length; i++)
        {
            if (string.IsNullOrWhiteSpace(lines[i])) continue;
            string[] v = lines[i].Split(',');
            if (v.Length < header.Length)
            {
                Debug.LogWarning("Town layout: line " + (i + 1) + " has too few columns, skipped.");
                continue;
            }

            string no = v[col["No"]].Trim();
            string objName = no + " " + v[col["Name"]].Trim();
            Vector3 rootPos = new Vector3(Num(v[col["Root X"]]), Num(v[col["Root Y"]]), 0f);
            Vector3 doorPos = new Vector3(Num(v[col["Door X"]]), Num(v[col["Door Y"]]), 0f);
            string targetId = v[col["Target Id"]].Trim();
            bool spot = v[col["Errand Spot"]].Trim() == "Yes";
            string label = col.TryGetValue("Label", out int li) && li < v.Length ? v[li].Trim() : "";

            rootByNumber[no] = rootPos;
            doorByNumber[no] = doorPos;
            bool isNew = !Exists(root.transform, no, objName);
            GameObject building = Numbered(root.transform, no, objName);
            TownBuilding tb = building.GetComponent<TownBuilding>();
            // moved only while it still stands where this tool put it (moved by hand: kept)
            if (HandEdit.MayChange(building.transform.position, tb != null ? tb.toolRoot : HandEdit.Unset, rootPos, isNew))
            {
                Undo.RecordObject(building.transform, "Import town layout");
                building.transform.position = rootPos;
                if (tb != null) { Undo.RecordObject(tb, "Import town layout"); tb.toolRoot = rootPos; }
            }
            else Debug.Log("Town layout: '" + objName + "' was moved by hand, kept where it is.", building);

            string[] size = v[col["Size (tiles)"]].Split('x');
            if (size.Length == 2 && Num(size[0]) > 0f)
            {
                if (tb == null) { tb = Undo.AddComponent<TownBuilding>(building); tb.toolRoot = rootPos; }
                Undo.RecordObject(tb, "Import town layout");
                tb.number = no;
                tb.size = new Vector2(Num(size[0]), Num(size[1]));
                tb.enterable = v[col["Enterable"]].Trim() == "Yes";
            }

            RemoveOtherDoors(building.transform, targetId);
            if (!string.IsNullOrEmpty(targetId))
                PlaceDoor(building.transform, doorPos, targetId, spot, label, tb);

            count++;
        }

        MoveLinkedObjects(rootByNumber, doorByNumber);
        EditorSceneManager.MarkSceneDirty(root.scene);
        Selection.activeGameObject = root;
        Debug.Log("Town layout: " + count + " objects placed from " + path + ".");
    }

    // Objects that stand for a layout building but live outside "Town Layout": the House and Supermarket prefab
    // instances (enterable, with their own Door) and the two mode boards. They move to the CSV root position too.
    static readonly Dictionary<string, string> PrefabFor = new Dictionary<string, string>
    {
        { "1", "Assets/Prefab/Supermarket.prefab" },
        { "2", "Assets/Prefab/House.prefab" },
    };
    static readonly string[] ModeBoards = { "27", "27b" };

    static void MoveLinkedObjects(Dictionary<string, Vector3> rootByNumber, Dictionary<string, Vector3> doorByNumber)
    {
        foreach (KeyValuePair<string, string> p in PrefabFor)
        {
            if (!rootByNumber.TryGetValue(p.Key, out Vector3 pos)) continue;
            bool found = false;
            foreach (Transform t in UnityEngine.Object.FindObjectsByType<Transform>(FindObjectsInactive.Include))
            {
                if (!PrefabUtility.IsOutermostPrefabInstanceRoot(t.gameObject) ||
                    PrefabUtility.GetPrefabAssetPathOfNearestInstanceRoot(t.gameObject) != p.Value) continue;
                found = true;
                Vector3 delta = pos - t.position;
                if (p.Key == "2" && delta != Vector3.zero) MoveHomeGroup(t.position, delta);
                Move(t, pos);
                // the prefab's door sits on its wall line: put it on the layout door, half a tile in front of the wall
                if (doorByNumber.TryGetValue(p.Key, out Vector3 doorPos))
                    foreach (Door d in t.GetComponentsInChildren<Door>(true)) Move(d.transform, doorPos);
            }
            if (!found) Debug.LogWarning("Town layout: no instance of " + p.Value + " in the scene, building " + p.Key + " not moved.");
        }

        // mode boards: each layout spot takes the nearest board not taken yet
        List<Transform> boards = new List<Transform>();
        foreach (ModeSelectPoint m in UnityEngine.Object.FindObjectsByType<ModeSelectPoint>(FindObjectsInactive.Include))
            if (!boards.Contains(m.transform.root)) boards.Add(m.transform.root);
        foreach (string no in ModeBoards)
        {
            if (!rootByNumber.TryGetValue(no, out Vector3 pos) || boards.Count == 0) continue;
            Transform nearest = boards[0];
            foreach (Transform b in boards)
                if (Vector2.Distance(b.position, pos) < Vector2.Distance(nearest.position, pos)) nearest = b;
            boards.Remove(nearest);
            Move(nearest, pos);
        }
    }

    // The player and the family stand in front of the house in town: they move along with it
    // (only those within HomeRadius tiles of the old house, so nobody inside a room is moved)
    const float HomeRadius = 8f;

    static void MoveHomeGroup(Vector3 oldHouse, Vector3 delta)
    {
        List<Transform> group = new List<Transform>();
        foreach (PlayerMovement pm in UnityEngine.Object.FindObjectsByType<PlayerMovement>(FindObjectsInactive.Include))
            group.Add(pm.transform);
        foreach (NPC npc in UnityEngine.Object.FindObjectsByType<NPC>(FindObjectsInactive.Include))
            if (npc.role == NpcRole.Family) group.Add(npc.transform);
        foreach (Transform t in group)
            if (Vector2.Distance(t.position, oldHouse) <= HomeRadius) Move(t, t.position + delta);
    }

    static void Move(Transform t, Vector3 pos)
    {
        if (t.position == pos) { Debug.Log("Town layout: '" + t.name + "' already at (" + pos.x + ", " + pos.y + ").", t); return; }
        Undo.RecordObject(t, "Import town layout");
        Debug.Log("Town layout: moved '" + t.name + "' to (" + pos.x + ", " + pos.y + ").", t);
        t.position = pos;
    }

    // A changed or removed Target Id: the old "Door <id>" child (NavTarget, errand spot) goes; room doors stay
    static void RemoveOtherDoors(Transform building, string keepId)
    {
        for (int i = building.childCount - 1; i >= 0; i--)
        {
            Transform c = building.GetChild(i);
            if (c.name.StartsWith("Door ") && c.name != "Door " + keepId && c.GetComponent<Door>() == null)
                Undo.DestroyObjectImmediate(c.gameObject);
        }
    }

    static void PlaceDoor(Transform building, Vector3 pos, string targetId, bool spot, string label, TownBuilding tb)
    {
        bool isNew = building.Find("Door " + targetId) == null;
        GameObject door = Child(building, "Door " + targetId);
        if (HandEdit.MayChange(door.transform.position, tb != null ? tb.toolDoor : HandEdit.Unset, pos, isNew))
        {
            Undo.RecordObject(door.transform, "Import town layout");
            door.transform.position = pos;
            if (tb != null) { Undo.RecordObject(tb, "Import town layout"); tb.toolDoor = pos; }
        }
        else Debug.Log("Town layout: '" + building.name + "/" + door.name + "' was moved by hand, kept where it is.", door);

        NavTarget nav = door.GetComponent<NavTarget>();
        if (nav == null) nav = Undo.AddComponent<NavTarget>(door);
        Undo.RecordObject(nav, "Import town layout");
        nav.targetId = targetId;

        // Buildings with a room (Build Interiors) have a Door here instead of an errand spot: leave them alone
        if (!spot || door.GetComponent<Door>() != null) return;

        BoxCollider2D box = door.GetComponent<BoxCollider2D>();
        if (box == null)
        {
            box = Undo.AddComponent<BoxCollider2D>(door);
            box.size = new Vector2(2f, 1.5f);
        }
        box.isTrigger = true;

        ErrandSpot es = door.GetComponent<ErrandSpot>();
        if (es == null) es = Undo.AddComponent<ErrandSpot>(door);
        Undo.RecordObject(es, "Import town layout");
        es.targetId = targetId;
        if (string.IsNullOrEmpty(es.idleLabel)) es.idleLabel = label;
    }

    // The child for this layout number ("23 ..."), renamed if the name in the CSV changed; made if missing
    static GameObject Numbered(Transform parent, string no, string childName)
    {
        foreach (Transform t in parent)
        {
            if (!t.name.StartsWith(no + " ")) continue;
            if (t.name != childName)
            {
                Undo.RecordObject(t.gameObject, "Import town layout");
                t.name = childName;
            }
            return t.gameObject;
        }
        return Child(parent, childName);
    }

    static bool Exists(Transform parent, string no, string childName)
    {
        foreach (Transform t in parent) if (t.name.StartsWith(no + " ")) return true;
        return parent.Find(childName) != null;
    }

    static GameObject Child(Transform parent, string childName)
    {
        Transform t = parent.Find(childName);
        if (t != null) return t.gameObject;

        GameObject go = new GameObject(childName);
        Undo.RegisterCreatedObjectUndo(go, "Import town layout");
        go.transform.SetParent(parent, false);
        return go;
    }

    static float Num(string s)
    {
        return float.TryParse(s.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out float f) ? f : 0f;
    }
}
