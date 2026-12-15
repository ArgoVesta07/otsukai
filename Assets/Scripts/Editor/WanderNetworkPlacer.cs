using System.Collections.Generic;
using System.Globalization;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// Otsukai > Town > Place Wander Network: reads Design/town-v2/Town_Map_v2_wander.csv (written by town_map.py) into
// the WanderNetwork component on "Wander Network" (made once; the behaviour settings on it are kept). Run it after a
// layout change (part of Rebuild Town). Undo works.
public static class WanderNetworkPlacer
{
    const string CsvPath = "Design/town-v2/Town_Map_v2_wander.csv";
    const string RootName = "Wander Network";
    const string UndoName = "Place wander network";

    [MenuItem("Otsukai/Town/Rebuild Steps/Place Wander Network")]
    static void Place()
    {
        if (!File.Exists(CsvPath))
        {
            Debug.LogWarning("Wander network: " + CsvPath + " not found. Run 'python3 Design/town-v2/town_map.py Design/town-v2'.");
            return;
        }

        var pts = new List<Vector2>(); var tags = new List<string>(); var nbrs = new List<int[]>();
        string[] lines = File.ReadAllLines(CsvPath);
        for (int i = 1; i < lines.Length; i++)
        {
            string[] v = lines[i].Split(',');
            if (v.Length < 5) continue;
            pts.Add(new Vector2(float.Parse(v[1], CultureInfo.InvariantCulture), float.Parse(v[2], CultureInfo.InvariantCulture)));
            tags.Add(v[3].Trim());
            var n = new List<int>();
            foreach (string s in v[4].Split(new[] { ' ' }, System.StringSplitOptions.RemoveEmptyEntries)) n.Add(int.Parse(s));
            nbrs.Add(n.ToArray());
        }

        GameObject go = GameObject.Find(RootName);
        if (go == null) { go = new GameObject(RootName); Undo.RegisterCreatedObjectUndo(go, UndoName); }
        WanderNetwork net = go.GetComponent<WanderNetwork>() ?? Undo.AddComponent<WanderNetwork>(go);

        Undo.RecordObject(net, UndoName);
        net.points = pts.ToArray();
        net.tags = tags.ToArray();
        net.linkStart = new int[pts.Count + 1];
        var flat = new List<int>();
        for (int i = 0; i < nbrs.Count; i++) { net.linkStart[i] = flat.Count; flat.AddRange(nbrs[i]); }
        net.linkStart[pts.Count] = flat.Count;
        net.links = flat.ToArray();

        EditorSceneManager.MarkSceneDirty(go.scene);
        Debug.Log("Wander network: " + pts.Count + " points, " + flat.Count / 2 + " links from " + CsvPath + ".", go);
    }
}
