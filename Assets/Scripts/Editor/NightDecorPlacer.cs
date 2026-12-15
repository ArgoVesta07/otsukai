using System.Collections.Generic;
using System.Globalization;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

// Otsukai > Town > Place Night Decor: rebuilds the "Night Decor" root (Undo works). Every piece is an HourVisibility
// with its art as children:
//   - a rolling shutter on each town door with opening hours, shown while the place is closed;
//   - a warm light at each such door, shown at night while the place is open;
//   - street lamps (Light 2D) at night, on the wander network points at least LampSpacing tiles apart;
//   - festival lanterns and stalls from Town_Map_v2_night.csv (Kind, X, Y, From, To).
public static class NightDecorPlacer
{
    const string RootName = "Night Decor";
    const string NightCsv = "Design/town-v2/Town_Map_v2_night.csv";
    const string WanderCsv = "Design/town-v2/Town_Map_v2_wander.csv";
    const string SpriteFolder = "Assets/Art/TempSprites/Temp_";
    const string UndoName = "Place night decor";
    const float LampSpacing = 8f;
    static readonly Vector2 NightHours = new Vector2(17.5f, 6f);
    static readonly Vector2 ShutterOffset = new Vector2(0f, 0.76f);   // shutter centre above the building's bottom edge

    [MenuItem("Otsukai/Town/Place Night Decor")]
    public static void Place()
    {
        GameObject old = GameObject.Find(RootName);
        if (old != null) Undo.DestroyObjectImmediate(old);
        GameObject root = new GameObject(RootName);
        Undo.RegisterCreatedObjectUndo(root, UndoName);

        int shutters = 0, lamps = 0, festival = 0;

        // Shop doors with opening hours (town side only, not room exits)
        foreach (Door door in Object.FindObjectsByType<Door>(FindObjectsInactive.Include))
        {
            string id = door.spawnAtTarget;
            if (!door.stayInScene || id == null || !id.EndsWith("/In") || door.openHours == null || door.openHours.Length == 0) continue;
            id = id.Substring(0, id.Length - 3);
            Vector3 at = door.transform.position;
            // The door art sits in the middle of the building's front: the building root is bottom-centre
            Transform building = door.transform.parent;
            Vector3 front = building != null && building.GetComponent<Door>() == null ? building.position : at;

            HourVisibility shutter = Piece(root.transform, "Shutter " + id, front + new Vector3(0f, -0.01f, 0f), null, id, true);
            Art(shutter.transform, "Shutter", ShutterOffset);
            HourVisibility glow = Piece(root.transform, "Shop Light " + id, at, new[] { NightHours }, id, false);
            Light(glow.transform, new Color(1f, 0.85f, 0.6f), 1f, 3f);
            shutters++;
        }

        // Street lamps on the wander network, thinned out
        List<Vector2> kept = new List<Vector2>();
        foreach (string[] v in Rows(WanderCsv))
        {
            Vector2 p = new Vector2(F(v[1]), F(v[2]));
            bool near = false;
            foreach (Vector2 k in kept) if (Vector2.Distance(k, p) < LampSpacing) { near = true; break; }
            if (near) continue;
            kept.Add(p);
            HourVisibility lamp = Piece(root.transform, "Street Lamp " + lamps, p, new[] { NightHours }, null, false);
            Light(lamp.transform, new Color(1f, 0.95f, 0.8f), 0.8f, 4f);
            lamps++;
        }

        // Festival
        foreach (string[] v in Rows(NightCsv))
        {
            if (v.Length < 5) continue;
            string kind = v[0].Trim();
            HourVisibility piece = Piece(root.transform, kind + " " + festival, new Vector2(F(v[1]), F(v[2])),
                                         new[] { new Vector2(F(v[3]), F(v[4])) }, null, false);
            Art(piece.transform, kind, null);
            Light(piece.transform, kind == "Chochin" ? new Color(1f, 0.45f, 0.35f) : new Color(1f, 0.8f, 0.55f),
                  0.7f, kind == "Chochin" ? 1.5f : 3f);
            festival++;
        }

        EditorSceneManager.MarkSceneDirty(root.scene);
        Debug.Log("Night decor: " + shutters + " shops (shutter + light), " + lamps + " street lamps, " + festival + " festival pieces.", root);
    }

    static HourVisibility Piece(Transform parent, string name, Vector2 at, Vector2[] hours, string placeId, bool whileClosed)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent, false);
        go.transform.position = at;
        go.AddComponent<SortingGroup>();
        HourVisibility hv = go.AddComponent<HourVisibility>();
        hv.hours = hours;
        hv.placeId = placeId;
        hv.whileClosed = whileClosed;
        return hv;
    }

    // Child "Visual" with the temp sprite centred at centre; null = standing on the piece's root (bottom-centre)
    static void Art(Transform parent, string kind, Vector2? centre)
    {
        Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>(SpriteFolder + kind + ".png");
        if (sprite == null) { Debug.LogWarning("Night decor: " + SpriteFolder + kind + ".png missing."); return; }
        GameObject visual = new GameObject("Visual");
        visual.transform.SetParent(parent, false);
        visual.transform.localPosition = centre ?? new Vector2(0f, sprite.bounds.size.y / 2f);
        visual.AddComponent<SpriteRenderer>().sprite = sprite;
    }

    static void Light(Transform parent, Color color, float intensity, float radius)
    {
        GameObject go = new GameObject("Light");
        go.transform.SetParent(parent, false);
        go.transform.localPosition = new Vector3(0f, 0.5f, 0f);
        Light2D light = go.AddComponent<Light2D>();
        light.lightType = Light2D.LightType.Point;
        light.color = color;
        light.intensity = intensity;
        light.pointLightOuterRadius = radius;
        light.pointLightInnerRadius = radius * 0.3f;
    }

    static IEnumerable<string[]> Rows(string path)
    {
        if (!File.Exists(path)) { Debug.LogWarning("Night decor: " + path + " missing. Run town_map.py."); yield break; }
        string[] lines = File.ReadAllLines(path);
        for (int i = 1; i < lines.Length; i++)
        {
            string[] v = lines[i].Split(',');
            if (v.Length >= 3 && !string.IsNullOrWhiteSpace(v[0])) yield return v;
        }
    }

    static float F(string s) => float.Parse(s.Trim(), CultureInfo.InvariantCulture);
}
