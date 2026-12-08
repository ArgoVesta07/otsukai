using System.Collections.Generic;
using System.Globalization;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// Otsukai > Town > Place Road Works: builds the RoadWorks incident from Design/town-v2/Town_Map_v2_roadworks.csv
// (written by town_map.py, which checks every spot is on a street and leaves a way around).
// Makes or updates "Incident_RoadWorks" (IncidentTarget, Incident Id RoadWorks, Pick One At Random) with one child per
// spot: a solid BoxCollider2D over the closed tiles and one barrier sprite per tile. Positions come from the CSV,
// so move spots in town_map.py, not in the scene. Spots no longer in the CSV are removed. Also fills the Challenge
// incident pool (IncidentPoolTool). The old
// "Incident_RoadClosed" object is removed too. Running it again never duplicates anything; Undo works.
public static class RoadWorksPlacer
{
    const string CsvPath = "Design/town-v2/Town_Map_v2_roadworks.csv";
    const string SpritePath = "Assets/Art/TempSprites/Temp_RoadBarrier.png";
    const string RootName = "Incident_RoadWorks";
    const string OldRootName = "Incident_RoadClosed";
    const string IncidentId = "RoadWorks";
    const string SpotPrefix = "RoadWorks_";
    const string UndoName = "Place road works";

    struct Spot { public string id; public int x, y, w, h; }

    [MenuItem("Otsukai/Town/Place Road Works")]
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
            Build(t.gameObject, s, sprite);
            shown.Add(t.gameObject);
        }
        foreach (Transform gone in existing.Values) Undo.DestroyObjectImmediate(gone.gameObject);

        Undo.RecordObject(target, UndoName);
        target.incidentId = IncidentId;
        target.pickOneAtRandom = true;
        target.showWhileActive = shown.ToArray();

        IncidentPoolTool.Fill();
        EditorSceneManager.MarkSceneDirty(root.scene);
        Debug.Log("Road works: " + shown.Count + " spots under '" + RootName + "'.");
    }
}
