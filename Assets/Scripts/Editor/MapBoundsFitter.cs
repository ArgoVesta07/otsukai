using System.Globalization;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// Otsukai > Town > Fit Map Bounds: sizes the town edge from the "ground" row of Design/town-v2/Town_Map_v2_ground.csv
// (written by town_map.py): the CameraFollow bounds (Center / Size) and the "MapBounds" Edge Collider 2D that keeps
// the player inside the map. Run it after the map size changes. Safe to re-run; Undo works.
public static class MapBoundsFitter
{
    const string CsvPath = "Design/town-v2/Town_Map_v2_ground.csv";
    const string BoundsName = "MapBounds";
    const string UndoName = "Fit map bounds";

    [MenuItem("Otsukai/Town/Rebuild Steps/Fit Map Bounds")]
    static void Fit()
    {
        if (!TryReadMap(out Rect map))
        {
            Debug.LogWarning("Map bounds: no 'ground' row in " + CsvPath + ". Run 'python3 Design/town-v2/town_map.py Design/town-v2'.");
            return;
        }

        CameraFollow cam = Object.FindAnyObjectByType<CameraFollow>(FindObjectsInactive.Include);
        if (cam != null)
        {
            SerializedObject so = new SerializedObject(cam);
            so.FindProperty("boundsCenter").vector2Value = map.center;
            so.FindProperty("boundsSize").vector2Value = map.size;
            so.ApplyModifiedProperties();   // records Undo
        }
        else Debug.LogWarning("Map bounds: no CameraFollow in the scene.");

        GameObject go = GameObject.Find(BoundsName);
        EdgeCollider2D edge = go != null ? go.GetComponent<EdgeCollider2D>() : null;
        if (edge != null)
        {
            Undo.RecordObject(edge.transform, UndoName);
            Undo.RecordObject(edge, UndoName);
            edge.transform.position = Vector3.zero;
            edge.offset = Vector2.zero;
            edge.points = new[]
            {
                new Vector2(map.xMin, map.yMin), new Vector2(map.xMax, map.yMin), new Vector2(map.xMax, map.yMax),
                new Vector2(map.xMin, map.yMax), new Vector2(map.xMin, map.yMin)
            };
        }
        else Debug.LogWarning("Map bounds: no '" + BoundsName + "' object with an Edge Collider 2D in the scene.");

        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        Debug.Log("Map bounds: " + map.width + "x" + map.height + " around (" + map.center.x + ", " + map.center.y + ").");
    }

    static bool TryReadMap(out Rect map)
    {
        map = default;
        if (!File.Exists(CsvPath)) return false;
        string[] lines = File.ReadAllLines(CsvPath);
        for (int i = 1; i < lines.Length; i++)
        {
            string[] v = lines[i].Split(',');
            if (v.Length < 5 || v[0].Trim() != "ground") continue;
            float F(string s) => float.Parse(s, CultureInfo.InvariantCulture);
            map = new Rect(F(v[1]), F(v[2]), F(v[3]), F(v[4]));
            return true;
        }
        return false;
    }
}
