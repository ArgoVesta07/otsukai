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
//   - a rolling shutter on each town door with opening hours, shown while the place is closed: the shop's own
//     Assets/Art/Buildings/Shutter_<Place Id>.png when there is one (drawn the same size as the building art, empty
//     where there is no shutter; it is laid exactly over the building's Visual), else the generic temp shutter;
//   - a warm light at each such door, shown at night while the place is open;
//   - street lamps from Design/town-v2/Town_Map_v2_lamps.csv (town_map.py puts them on the sidewalks): the post
//     (Temp_StreetLamp) stands all day, its Light 2D at the lamp head comes on at night.
// The summer festival is its own object (Place Festival).
public static class NightDecorPlacer
{
    const string RootName = "Night Decor";
    const string LampCsv = "Design/town-v2/Town_Map_v2_lamps.csv";
    const string SpriteFolder = "Assets/Art/TempSprites/Temp_";
    const string UndoName = "Place night decor";
    const string OwnShutterFolder = "Assets/Art/Buildings/Shutter_";
    const float LampHead = 2.1f;   // tiles from the post's foot to the lamp glass (Temp_StreetLamp is 2.5 tiles tall)
    static readonly Vector2 NightHours = new Vector2(17.5f, 6f);
    static readonly Vector2 ShutterOffset = new Vector2(0f, 0.76f);   // shutter centre above the building's bottom edge

    [MenuItem("Otsukai/Town/Rebuild Steps/Place Night Decor")]
    public static void Place()
    {
        GameObject old = GameObject.Find(RootName);
        if (old != null) Undo.DestroyObjectImmediate(old);
        GameObject root = new GameObject(RootName);
        Undo.RegisterCreatedObjectUndo(root, UndoName);

        int shutters = 0, own = 0, lamps = 0;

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
            Sprite ownSprite = AssetDatabase.LoadAssetAtPath<Sprite>(OwnShutterFolder + id + ".png");
            Transform buildingVisual = building != null ? building.Find("Visual") : null;
            if (ownSprite != null && buildingVisual != null)
            {
                GameObject visual = new GameObject("Visual");   // same place as the building's Visual (same size, centre pivot)
                visual.transform.SetParent(shutter.transform, false);
                visual.transform.position = buildingVisual.position;
                visual.AddComponent<SpriteRenderer>().sprite = ownSprite;
                own++;
            }
            else Art(shutter.transform, "Shutter", ShutterOffset);
            HourVisibility glow = Piece(root.transform, "Shop Light " + id, at, new[] { NightHours }, id, false);
            Light(glow.transform, new Color(1f, 0.85f, 0.6f), 1f, 3f);
            shutters++;
        }

        // Street lamps on the sidewalks: a post that is always there, a light at its head at night
        foreach (string[] v in Rows(LampCsv))
        {
            Vector2 foot = new Vector2(F(v[0]), F(v[1]));
            GameObject post = new GameObject("Street Lamp " + lamps);
            post.transform.SetParent(root.transform, false);
            post.transform.position = foot;
            post.AddComponent<SortingGroup>();
            Art(post.transform, "StreetLamp", null);
            HourVisibility night = Piece(post.transform, "Night", foot + new Vector2(0f, LampHead - 0.5f), new[] { NightHours }, null, false);
            Light(night.transform, new Color(1f, 0.95f, 0.8f), 0.8f, 4f);
            lamps++;
        }

        EditorSceneManager.MarkSceneDirty(root.scene);
        Debug.Log("Night decor: " + shutters + " shops (shutter + light, " + own + " with their own Shutter_<Id> art), " +
                  lamps + " street lamps.", root);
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
            if (v.Length >= 2 && !string.IsNullOrWhiteSpace(v[0])) yield return v;
        }
    }

    static float F(string s) => float.Parse(s.Trim(), CultureInfo.InvariantCulture);
}
