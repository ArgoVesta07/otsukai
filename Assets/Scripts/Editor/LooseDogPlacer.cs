using System.Collections.Generic;
using System.Globalization;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// Otsukai > Town > Place Loose Dog: builds the LooseDog incident from Design/town-v2/Town_Map_v2_dogspawns.csv
// (written by town_map.py). Makes or updates "Incident_LooseDog" (IncidentTarget, Incident Id LooseDog) with:
//   "LooseDog"   the dog (trigger CircleCollider2D, LooseDog component, child Visual with Temp_Dog), hidden until the
//                incident starts. A LooseDog already in the scene is reused, its tuning values are kept.
//   "DogSpawns"  one empty object per CSV row ("DogSpawn_<Id>"), set as the dog's Spawn Points.
// Spawn positions come from the CSV, so move them in town_map.py. Also fills the Challenge incident pool. Running it again never duplicates; Undo works.
public static class LooseDogPlacer
{
    const string CsvPath = "Design/town-v2/Town_Map_v2_dogspawns.csv";
    const string SpritePath = "Assets/Art/TempSprites/Temp_Dog.png";
    const string RootName = "Incident_LooseDog";
    const string DogName = "LooseDog";
    const string SpawnsName = "DogSpawns";
    const string SpawnPrefix = "DogSpawn_";
    const string IncidentId = "LooseDog";
    const float TouchRadius = 0.4f;
    const string UndoName = "Place loose dog";

    [MenuItem("Otsukai/Town/Rebuild Steps/Place Loose Dog")]
    static void Place()
    {
        if (!File.Exists(CsvPath))
        {
            Debug.LogWarning("Loose dog: " + CsvPath + " not found. Run 'python3 Design/town-v2/town_map.py Design/town-v2'.");
            return;
        }

        GameObject root = FindOrMake(RootName, null);
        IncidentTarget target = root.GetComponent<IncidentTarget>();
        if (target == null) target = Undo.AddComponent<IncidentTarget>(root);

        // the dog
        LooseDog dog = Object.FindAnyObjectByType<LooseDog>(FindObjectsInactive.Include);
        GameObject dogGo = dog != null ? dog.gameObject : FindOrMake(DogName, root.transform);
        CircleCollider2D col = dogGo.GetComponent<CircleCollider2D>();
        if (col == null) col = Undo.AddComponent<CircleCollider2D>(dogGo);
        Undo.RecordObject(col, UndoName);
        col.isTrigger = true;
        col.radius = TouchRadius;
        if (dog == null) dog = Undo.AddComponent<LooseDog>(dogGo);
        if (dogGo.GetComponent<FaceMovement>() == null) Undo.AddComponent<FaceMovement>(dogGo);   // sprite looks left

        Transform visual = dogGo.transform.Find("Visual");
        if (visual == null)
        {
            visual = FindOrMake("Visual", dogGo.transform).transform;
            visual.localPosition = new Vector3(0f, 0.5f, 0f);   // half of 1 tile: root at the feet
        }
        SpriteRenderer sr = visual.GetComponent<SpriteRenderer>();
        if (sr == null) sr = Undo.AddComponent<SpriteRenderer>(visual.gameObject);
        Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>(SpritePath);
        if (sprite != null) { Undo.RecordObject(sr, UndoName); sr.sprite = sprite; sr.color = Color.white; }
        else Debug.LogWarning("Loose dog: " + SpritePath + " missing, the dog keeps its sprite.");

        // spawn points
        Transform spawns = FindOrMake(SpawnsName, root.transform).transform;
        Dictionary<string, Transform> existing = new Dictionary<string, Transform>();
        foreach (Transform t in spawns)
            if (t.name.StartsWith(SpawnPrefix)) existing[t.name.Substring(SpawnPrefix.Length)] = t;

        List<Transform> points = new List<Transform>();
        string[] lines = File.ReadAllLines(CsvPath);
        for (int i = 1; i < lines.Length; i++)
        {
            string[] v = lines[i].Split(',');
            if (v.Length < 3 || string.IsNullOrWhiteSpace(v[0])) continue;
            string id = v[0].Trim();
            if (!existing.TryGetValue(id, out Transform p)) p = FindOrMake(SpawnPrefix + id, spawns).transform;
            existing.Remove(id);
            Undo.RecordObject(p, UndoName);
            p.position = new Vector3(float.Parse(v[1], CultureInfo.InvariantCulture), float.Parse(v[2], CultureInfo.InvariantCulture), 0f);
            points.Add(p);
        }
        foreach (Transform gone in existing.Values) Undo.DestroyObjectImmediate(gone.gameObject);

        SerializedObject so = new SerializedObject(dog);
        SerializedProperty sp = so.FindProperty("spawnPoints");
        sp.arraySize = points.Count;
        for (int i = 0; i < points.Count; i++) sp.GetArrayElementAtIndex(i).objectReferenceValue = points[i];
        so.ApplyModifiedProperties();

        Undo.RecordObject(target, UndoName);
        target.incidentId = IncidentId;
        target.pickOneAtRandom = false;
        target.showWhileActive = new[] { dogGo };

        Undo.RecordObject(dogGo, UndoName);
        dogGo.SetActive(false);   // IncidentTarget shows it while the incident runs

        IncidentPoolTool.Fill();
        EditorSceneManager.MarkSceneDirty(root.scene);
        Debug.Log("Loose dog: dog + " + points.Count + " spawn points under '" + RootName + "'.", root);
    }

    static GameObject FindOrMake(string name, Transform parent)
    {
        Transform found = parent != null ? parent.Find(name) : null;
        if (found == null && parent == null)
        {
            GameObject g = GameObject.Find(name);
            if (g != null) found = g.transform;
        }
        if (found != null) return found.gameObject;

        GameObject go = new GameObject(name);
        Undo.RegisterCreatedObjectUndo(go, UndoName);
        if (parent != null)
        {
            Undo.SetTransformParent(go.transform, parent, UndoName);
            go.transform.localPosition = Vector3.zero;
        }
        return go;
    }
}
