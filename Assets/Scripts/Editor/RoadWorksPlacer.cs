using System.Collections.Generic;
using System.Globalization;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

// Otsukai > Town > Place Road Works: builds the RoadWorks incident from Design/town-v2/Town_Map_v2_roadworks.csv
// (written by town_map.py, which checks every spot is on a street and leaves a way around).
// Makes or updates "Incident_RoadWorks" (IncidentTarget, Incident Id RoadWorks, Pick One At Random) with one child per
// spot: a solid BoxCollider2D over the closed tiles, one barrier sprite per tile and a road worker on each side
// (ErrandSpot with a line on E). The spot is picked ahead of the player (IncidentTarget Pick Near Player). Positions come from the CSV,
// so move spots in town_map.py, not in the scene. Spots no longer in the CSV are removed. Also fills the Challenge
// incident pool (IncidentPoolTool). The old
// "Incident_RoadClosed" object is removed too. Running it again never duplicates anything; Undo works.
public static class RoadWorksPlacer
{
    const string CsvPath = "Design/town-v2/Town_Map_v2_roadworks.csv";
    const string SpritePath = "Assets/Art/TempSprites/Temp_RoadBarrier.png";
    const string WorkerSpritePath = "Assets/Art/TempSprites/Temp_RoadWorker.png";
    const string WorkerLabel = "Road works";
    const string WorkerLine = "Sorry, the road is closed. Please go around.";
    const string RootName = "Incident_RoadWorks";
    const string OldRootName = "Incident_RoadClosed";
    const string IncidentId = "RoadWorks";
    const string SpotPrefix = "RoadWorks_";
    const string UndoName = "Place road works";

    struct Spot { public string id; public int x, y, w, h; }

    [MenuItem("Otsukai/Town/Rebuild Steps/Place Road Works")]
    static void Place()
    {
        if (!File.Exists(CsvPath))
        {
            Debug.LogWarning("Road works: " + CsvPath + " not found. Run 'python3 Design/town-v2/town_map.py Design/town-v2'.");
            return;
        }
        List<Spot> spots = Read();
        Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>(SpritePath);
        if (sprite == null) Debug.LogWarning("Road works: " + SpritePath + " missing, barriers get no sprite.");
        Sprite workerSprite = AssetDatabase.LoadAssetAtPath<Sprite>(WorkerSpritePath);
        if (workerSprite == null) Debug.LogWarning("Road works: " + WorkerSpritePath + " missing, workers get no sprite.");

        GameObject old = GameObject.Find(OldRootName);
        if (old != null)
        {
            Undo.DestroyObjectImmediate(old);
            Debug.Log("Road works: removed the old '" + OldRootName + "'.");
        }

        GameObject root = GameObject.Find(RootName);
        if (root == null)
        {
            root = new GameObject(RootName);
            Undo.RegisterCreatedObjectUndo(root, UndoName);
        }
        IncidentTarget target = root.GetComponent<IncidentTarget>();
        if (target == null) target = Undo.AddComponent<IncidentTarget>(root);

        // spots made by an earlier run, by id
        Dictionary<string, Transform> existing = new Dictionary<string, Transform>();
        foreach (Transform child in root.transform)
            if (child.name.StartsWith(SpotPrefix)) existing[child.name.Substring(SpotPrefix.Length)] = child;

        List<GameObject> shown = new List<GameObject>();
        foreach (Spot s in spots)
        {
            if (!existing.TryGetValue(s.id, out Transform t))
            {
                GameObject go = new GameObject(SpotPrefix + s.id);
                Undo.RegisterCreatedObjectUndo(go, UndoName);
                Undo.SetTransformParent(go.transform, root.transform, UndoName);
                t = go.transform;
            }
            existing.Remove(s.id);
            Build(t.gameObject, s, sprite, workerSprite);
            shown.Add(t.gameObject);
        }
        foreach (Transform gone in existing.Values) Undo.DestroyObjectImmediate(gone.gameObject);

        Undo.RecordObject(target, UndoName);
        target.incidentId = IncidentId;
        target.pickOneAtRandom = true;
        target.pickNearPlayer = true;
        target.showWhileActive = shown.ToArray();

        IncidentPoolTool.Fill();
        EditorSceneManager.MarkSceneDirty(root.scene);
        Debug.Log("Road works: " + shown.Count + " spots under '" + RootName + "'.");
    }

    // Root at the centre of the closed tiles, collider over all of them, one barrier sprite per tile.
    static void Build(GameObject go, Spot s, Sprite sprite, Sprite workerSprite)
    {
        Undo.RecordObject(go.transform, UndoName);
        go.transform.position = new Vector3(s.x + s.w / 2f, s.y + s.h / 2f, 0f);

        BoxCollider2D box = go.GetComponent<BoxCollider2D>();
        if (box == null) box = Undo.AddComponent<BoxCollider2D>(go);
        Undo.RecordObject(box, UndoName);
        box.isTrigger = false;
        box.offset = Vector2.zero;
        box.size = new Vector2(s.w, s.h);

        for (int i = go.transform.childCount - 1; i >= 0; i--)
            Undo.DestroyObjectImmediate(go.transform.GetChild(i).gameObject);
        for (int dx = 0; dx < s.w; dx++)
        for (int dy = 0; dy < s.h; dy++)
        {
            GameObject tile = new GameObject("Barrier");
            Undo.RegisterCreatedObjectUndo(tile, UndoName);
            Undo.SetTransformParent(tile.transform, go.transform, UndoName);
            tile.transform.position = new Vector3(s.x + dx + 0.5f, s.y + dy + 0.5f, 0f);
            tile.AddComponent<SpriteRenderer>().sprite = sprite;
        }

        // One worker on each open side: left/right of a barrier across a street, below/above one along it
        bool across = s.h >= s.w;
        Vector2 c = go.transform.position, side = across ? new Vector2(s.w / 2f + 0.6f, 0f) : new Vector2(0f, s.h / 2f + 0.6f);
        AddWorker(go.transform, c - side, workerSprite);
        AddWorker(go.transform, c + side, workerSprite);

        Undo.RecordObject(go, UndoName);
        go.SetActive(false);   // IncidentTarget shows it while the incident runs
    }

    static void AddWorker(Transform parent, Vector2 at, Sprite sprite)
    {
        GameObject worker = new GameObject("Worker");
        Undo.RegisterCreatedObjectUndo(worker, UndoName);
        Undo.SetTransformParent(worker.transform, parent, UndoName);
        worker.transform.position = new Vector3(at.x, at.y - 0.5f, 0f);   // root = feet
        worker.AddComponent<SortingGroup>();

        GameObject visual = new GameObject("Visual");
        visual.transform.SetParent(worker.transform, false);
        visual.transform.localPosition = new Vector3(0f, sprite != null ? sprite.bounds.size.y / 2f : 1f, 0f);
        visual.AddComponent<SpriteRenderer>().sprite = sprite;

        BoxCollider2D talk = worker.AddComponent<BoxCollider2D>();
        talk.isTrigger = true;
        talk.offset = new Vector2(0f, 0.5f);
        talk.size = new Vector2(1.5f, 1.5f);
        ErrandSpot spot = worker.AddComponent<ErrandSpot>();
        spot.targetId = "RoadWorker";   // no errand uses it: only the label and the line on E
        spot.idleLabel = WorkerLabel;
        spot.inspectLines = new[] { WorkerLine };
    }

    static List<Spot> Read()
    {
        List<Spot> list = new List<Spot>();
        string[] lines = File.ReadAllLines(CsvPath);
        for (int i = 1; i < lines.Length; i++)
        {
            string[] v = lines[i].Split(',');
            if (v.Length < 5 || string.IsNullOrWhiteSpace(v[0])) continue;
            list.Add(new Spot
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
