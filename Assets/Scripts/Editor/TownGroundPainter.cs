using System.Globalization;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Tilemaps;

// Otsukai > Town > Paint Ground And Roads: paints the "Ground" and "Road" tilemaps of the open scene from
// Design/town-v2/Town_Map_v2_ground.csv (written by town_map.py). Both tilemaps are cleared first; Undo works.
// Pick the tiles in the window. Defaults: placeholder grass / road of the "Town" palette, and the blockout tiles of
// Design/sprites/terrain.js (Assets/Art/Terrain) for water and the railway (Tile assets made in Assets/Art/Terrain/Tiles).
// The railway is gravel with the track on its middle row; streets painted over it leave the crossings as road.
public class TownGroundPainter : EditorWindow
{
    const string CsvPath = "Design/town-v2/Town_Map_v2_ground.csv";
    const string TileFolder = "Assets/Art/Tilesets/TIles/";
    const string TerrainFolder = "Assets/Art/Terrain/";

    TileBase groundTile;   // "ground" row: whole map, on the Ground tilemap
    TileBase roadTile;     // road, plaza, arcade, path, lot, bridge
    TileBase waterTile;    // river
    TileBase railTile;     // railway (gravel)
    TileBase trackTile;    // railway middle row
    // park, field and hill stay grass: they clear the Road tilemap. Any other kind with an
    // Assets/Art/Terrain/Terrain_<Kind>.png (yard, paved, garden, farm, paddy, bamboo, hedge, grave) uses that tile.
    readonly System.Collections.Generic.Dictionary<string, TileBase> kindTiles = new System.Collections.Generic.Dictionary<string, TileBase>();

    [MenuItem("Otsukai/Town/Paint Ground And Roads")]
    static void Open() => GetWindow<TownGroundPainter>("Paint Town").LoadDefaults();

    // Paints with the default tiles, no window, no dialog (Otsukai > Town > Rebuild Town)
    internal static void PaintDefaults()
    {
        TownGroundPainter w = CreateInstance<TownGroundPainter>();
        w.LoadDefaults();
        w.Paint(false);
        DestroyImmediate(w);
    }

    void LoadDefaults()
    {
        TownGroundPainter w = this;
        w.groundTile = AssetDatabase.LoadAssetAtPath<TileBase>(TileFolder + "Tile_Grass_1x1_0.asset");
        w.roadTile = AssetDatabase.LoadAssetAtPath<TileBase>(TileFolder + "Tile_Road_1x1_0.asset");
        w.waterTile = AssetDatabase.LoadAssetAtPath<TileBase>(TileFolder + "Tile_Floor_1x1_0.asset");
        w.railTile = w.waterTile;
        w.waterTile = TerrainTile("Water") ?? w.waterTile;
        w.railTile = TerrainTile("Gravel") ?? w.railTile;
        w.trackTile = TerrainTile("Track");
    }

    void OnGUI()
    {
        EditorGUILayout.HelpBox("Clears the Ground and Road tilemaps, then paints them from " + CsvPath + ".", MessageType.Info);
        groundTile = (TileBase)EditorGUILayout.ObjectField("Ground (grass)", groundTile, typeof(TileBase), false);
        roadTile = (TileBase)EditorGUILayout.ObjectField("Road / path / plaza", roadTile, typeof(TileBase), false);
        waterTile = (TileBase)EditorGUILayout.ObjectField("River", waterTile, typeof(TileBase), false);
        railTile = (TileBase)EditorGUILayout.ObjectField("Railway", railTile, typeof(TileBase), false);
        trackTile = (TileBase)EditorGUILayout.ObjectField("Railway track (middle row)", trackTile, typeof(TileBase), false);

        if (GUILayout.Button("Paint")) Paint(true);
    }

    void Paint(bool ask)
    {
        Tilemap ground = FindTilemap("Ground");
        Tilemap road = FindTilemap("Road");
        if (ground == null || road == null) return;

        if (!File.Exists(CsvPath))
        {
            Debug.LogWarning("Town paint: " + CsvPath + " not found. Run town_map.py first.");
            return;
        }

        if (ask && !EditorUtility.DisplayDialog("Paint town", "This clears the Ground and Road tilemaps and paints them again. " +
                                         "You can undo it with Ctrl+Z.", "Paint", "Cancel"))
            return;

        Undo.RegisterCompleteObjectUndo(new Object[] { ground, road }, "Paint town");
        ground.ClearAllTiles();
        road.ClearAllTiles();

        string[] lines = File.ReadAllLines(CsvPath);
        int painted = 0;
        for (int i = 1; i < lines.Length; i++)
        {
            string[] v = lines[i].Split(',');
            if (v.Length < 5) continue;

            BoundsInt area = new BoundsInt(Int(v[1]), Int(v[2]), 0, Int(v[3]), Int(v[4]), 1);
            string kind = v[0].Trim();

            if (kind == "ground") Fill(ground, area, groundTile);
            else Fill(road, area, TileFor(kind));
            if (kind == "rail" && trackTile != null)
                Fill(road, new BoundsInt(area.x, area.y + area.size.y / 2, 0, area.size.x, 1, 1), trackTile);
            painted++;
        }

        EditorSceneManager.MarkSceneDirty(ground.gameObject.scene);
        Debug.Log("Town paint: " + painted + " areas painted from " + CsvPath + ".");
    }

    TileBase TileFor(string kind)
    {
        switch (kind)
        {
            case "river": return waterTile;
            case "rail": return railTile;
            case "park":
            case "field":
            case "hill":
            case "forest": return null;   // forest: grass until the visual session; Place Railway makes it solid   // grass from the Ground tilemap shows through
            default:
                if (!kindTiles.TryGetValue(kind, out TileBase t))
                    kindTiles[kind] = t = TerrainTile(char.ToUpperInvariant(kind[0]) + kind.Substring(1));
                return t != null ? t : roadTile;
        }
    }

    // A Tile asset for Assets/Art/Terrain/Terrain_<name>.png, made once in Assets/Art/Terrain/Tiles; null if the PNG is missing
    static TileBase TerrainTile(string name)
    {
        Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>(TerrainFolder + "Terrain_" + name + ".png");
        if (sprite == null) return null;
        string path = TerrainFolder + "Tiles/Tile_" + name + ".asset";
        Tile tile = AssetDatabase.LoadAssetAtPath<Tile>(path);
        if (tile != null) return tile;
        if (!AssetDatabase.IsValidFolder(TerrainFolder + "Tiles")) AssetDatabase.CreateFolder("Assets/Art/Terrain", "Tiles");
        tile = CreateInstance<Tile>();
        tile.sprite = sprite;
        AssetDatabase.CreateAsset(tile, path);
        return tile;
    }

    static void Fill(Tilemap map, BoundsInt area, TileBase tile)
    {
        TileBase[] tiles = new TileBase[area.size.x * area.size.y];
        for (int i = 0; i < tiles.Length; i++) tiles[i] = tile;
        map.SetTilesBlock(area, tiles);
    }

    static Tilemap FindTilemap(string objectName)
    {
        GameObject go = GameObject.Find(objectName);
        Tilemap map = go != null ? go.GetComponent<Tilemap>() : null;
        if (map == null) Debug.LogWarning("Town paint: no active Tilemap named '" + objectName + "' in the open scene.");
        return map;
    }

    static int Int(string s)
    {
        return int.Parse(s.Trim(), CultureInfo.InvariantCulture);
    }
}
