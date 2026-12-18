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
// With the Gemini ground art (Design/art/ground_tiles.py export -> Assets/Art/Terrain/Ground/<Name>_<col>_<row>.png)
// it paints those instead, in a 4x4 pattern, the track over the whole 3-row railway and the crossing slabs, and adds
// three overlay tilemaps it makes when missing: "Edges" (sidewalks, curbs, hedges, river wall), "Edges Side" (the
// sidewalks along roads to the left / right, the tiles turned 90 degrees) and "Road Paint" (centre and edge lines).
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

    [MenuItem("Otsukai/Town/Rebuild Steps/Paint Ground And Roads")]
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

        if (Piece("Grass", 0, 0) != null) PaintGeminiArt(ground, road, lines);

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

    // ---- Gemini ground art (Assets/Art/Terrain/Ground)
    const string GroundArt = TerrainFolder + "Ground/";
    const string CrossingCsv = "Design/town-v2/Town_Map_v2_crossings.csv";
    static readonly System.Collections.Generic.Dictionary<string, TileBase> pieces = new System.Collections.Generic.Dictionary<string, TileBase>();

    // A Tile for Ground/<name>_<col>_<row>.png (made once in Terrain/Tiles/Ground); null if the PNG is missing
    static TileBase Piece(string name, int col, int row)
    {
        string key = name + "_" + col + "_" + row;
        if (pieces.TryGetValue(key, out TileBase cached) && cached != null) return cached;
        Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>(GroundArt + key + ".png");
        if (sprite == null) return null;
        string folder = TerrainFolder + "Tiles/Ground";
        if (!AssetDatabase.IsValidFolder(TerrainFolder + "Tiles")) AssetDatabase.CreateFolder("Assets/Art/Terrain", "Tiles");
        if (!AssetDatabase.IsValidFolder(folder)) AssetDatabase.CreateFolder(TerrainFolder + "Tiles", "Ground");
        string path = folder + "/" + key + ".asset";
        Tile tile = AssetDatabase.LoadAssetAtPath<Tile>(path);
        if (tile == null)
        {
            tile = CreateInstance<Tile>();
            tile.sprite = sprite;
            tile.flags = TileFlags.None;   // lets the side sidewalks and lines turn 90 degrees
            AssetDatabase.CreateAsset(tile, path);
        }
        pieces[key] = tile;
        return tile;
    }

    static int Mod(int a, int m) => ((a % m) + m) % m;
    static TileBase Pattern(string name, int x, int y) => Piece(name, Mod(x, 4), 3 - Mod(y, 4));
    static TileBase Band(string name, int along) => Piece(name, Mod(along, 4), 0);

    // Kind -> base art; null = grass from the Ground tilemap shows through; "" = keep the older tile of that kind
    static string BaseArt(string kind)
    {
        switch (kind)
        {
            case "road": case "lot": return "Road";
            case "paved": return "Paved";
            case "plaza": return "Stone";   // station square: stone paving, not the sidewalk slabs
            case "sidewalk": return "Sidewalk";   // a whole tile of the sidewalk slabs, curb included (north samurai street)
            case "arcade": return "Arcade";
            case "path": return "Path";
            case "field": case "diamond": return "Field";
            case "schoolpave": return "SchoolPave";   // G88 slab paving of the high school
            case "river": return "Water";
            case "grave": return "Gravel";
            case "farm": return "Farm";
            case "paddy": return "Paddy";
            case "garden": return "Garden";
            case "yard": case "park": case "hill": case "forest": case "hedge": case "bamboo": return null;   // bamboo on plain grass, like the town picture
            default: return "";   // anything new keeps its older tile
        }
    }

    static bool Paved(string k) => k == "paved" || k == "plaza" || k == "sidewalk" || k == "schoolpave";
    static bool RoadLike(string k) => k == "road" || k == "lot" || k == "bridge";
    static bool Water(string k) => k == "river" || k == "bridge";   // the bridge ends the riverside path like the river
    static bool Green(string k) => k == "yard" || k == "park" || k == "farm";   // blocks without a sidewalk (Oput 2026-12-18)
    static bool Grassy(string k) => k == null || k == "yard" || k == "park" || k == "hill" || k == "forest" || k == "bamboo";   // bamboo stands on plain grass

    void PaintGeminiArt(Tilemap ground, Tilemap road, string[] csv)
    {
        var kind = new System.Collections.Generic.Dictionary<Vector2Int, string>();
        var roads = new System.Collections.Generic.List<RectInt>();
        var lots = new System.Collections.Generic.List<RectInt>();
        RectInt map = default, rail = default, bridge = default, diamond = default;
        for (int i = 1; i < csv.Length; i++)
        {
            string[] v = csv[i].Split(',');
            if (v.Length < 5) continue;
            string k = v[0].Trim();
            RectInt r = new RectInt(Int(v[1]), Int(v[2]), Int(v[3]), Int(v[4]));
            if (k == "ground") { map = r; continue; }
            if (k == "rail") rail = r;
            if (k == "bridge") bridge = r;
            if (k == "diamond") diamond = r;
            if (k == "road") roads.Add(r);
            if (k == "lot") lots.Add(r);
            for (int x = r.xMin; x < r.xMax; x++) for (int y = r.yMin; y < r.yMax; y++) kind[new Vector2Int(x, y)] = k;
        }
        var crossings = new System.Collections.Generic.List<RectInt>();
        if (File.Exists(CrossingCsv))
            foreach (string line in File.ReadAllLines(CrossingCsv))
            {
                string[] v = line.Split(',');
                if (v.Length >= 5 && v[0] != "Id") crossings.Add(new RectInt(Int(v[1]), Int(v[2]), Int(v[3]), Int(v[4])));
            }
        bool Raised(string n) => n == "arcade" || n == "hedge";   // road shadow (Drop) only by these: a sidewalk or path edge has its shadow in its own tile
        string K(int x, int y) => kind.TryGetValue(new Vector2Int(x, y), out string k) ? k : null;
        // grass touching a school-ground cell: N 1, E 2, S 4, W 8, NE 16, SE 32, SW 64, NW 128; a diagonal only when
        // both its sides are bare (same rule as Design/art/grass_edges.py, which drew FieldGrass_<mask>_0.png)
        int FieldGrassMask(int x, int y)
        {
            int m = 0;
            if (Grassy(K(x, y + 1))) m |= 1; if (Grassy(K(x + 1, y))) m |= 2; if (Grassy(K(x, y - 1))) m |= 4; if (Grassy(K(x - 1, y))) m |= 8;
            if ((m & 3) == 0 && Grassy(K(x + 1, y + 1))) m |= 16; if ((m & 6) == 0 && Grassy(K(x + 1, y - 1))) m |= 32;
            if ((m & 12) == 0 && Grassy(K(x - 1, y - 1))) m |= 64; if ((m & 9) == 0 && Grassy(K(x - 1, y + 1))) m |= 128;
            if (K(x, y + 1) == "schoolpave") m |= 256;   // paving above: the tile carries its curb face (and rounded corners)
            return m;
        }
        bool InCrossing(int x, int y) { foreach (RectInt c in crossings) if (c.Contains(new Vector2Int(x, y))) return true; return false; }
        // roads round a sidewalk cell: N 1, E 2, S 4, W 8 (Design/art/sidewalk_tiles.py drew Walk_<mask>_0.png)
        int WalkMask(int x, int y)
        {
            bool R(int a, int b) => RoadLike(K(a, b)) && !InCrossing(a, b);
            return (R(x, y + 1) ? 1 : 0) | (R(x + 1, y) ? 2 : 0) | (R(x, y - 1) ? 4 : 0) | (R(x - 1, y) ? 8 : 0);
        }

        Tilemap edges = OverlayMap(road, "Edges", -88), side = OverlayMap(road, "Edges Side", -87), paint = OverlayMap(road, "Road Paint", -86);
        Undo.RegisterCompleteObjectUndo(new Object[] { edges, side, paint }, "Paint town");
        edges.ClearAllTiles(); side.ClearAllTiles(); paint.ClearAllTiles();
        Matrix4x4 left = Matrix4x4.Rotate(Quaternion.Euler(0, 0, 90)), right = Matrix4x4.Rotate(Quaternion.Euler(0, 0, -90));
        void Turned(Tilemap m, int x, int y, TileBase t, Matrix4x4 turn)
        {
            if (t == null) return;
            Vector3Int c = new Vector3Int(x, y, 0);
            m.SetTile(c, t); m.SetTransformMatrix(c, turn);
        }

        for (int x = map.xMin; x < map.xMax; x++)
            for (int y = map.yMin; y < map.yMax; y++)
            {
                Vector3Int cell = new Vector3Int(x, y, 0);
                ground.SetTile(cell, Pattern("Grass", x, y));
                string k = K(x, y);

                // base
                if (k == "rail" && rail.height == 3) road.SetTile(cell, Piece("Track", Mod(x, 4), rail.yMax - 1 - y));
                else if (k == "bridge" && bridge.height == 3)   // the bridge art is 6x3 tiles (walk | 4-tile road | walk)
                    road.SetTile(cell, Piece("Bridge", x - bridge.xMin, bridge.yMax - 1 - y) ?? road.GetTile(cell));
                else if (k != null)
                {
                    string art = BaseArt(k);
                    if (art == null) road.SetTile(cell, null);
                    else if (art != "") road.SetTile(cell, Pattern(art, x, y) ?? road.GetTile(cell));
                }
                if (k == "diamond") paint.SetTile(cell, Piece("Diamond", x - diamond.xMin, diamond.yMax - 1 - y));   // chalk lines
                foreach (RectInt c in crossings)
                    if (c.Contains(new Vector2Int(x, y)) && c.height == 3)
                        road.SetTile(cell, Piece("Crossing", Mod(x - c.xMin, 2), c.yMax - 1 - y) ?? road.GetTile(cell));

                // a soft shadow on the road where a raised sidewalk, plaza or arcade meets it (the south side gets the
                // curb face below instead, painted from the sidewalk cell; it overwrites this one)
                if (RoadLike(k) && k != "bridge" && !InCrossing(x, y))
                {
                    if (Raised(K(x, y - 1))) Turned(edges, x, y, Band("Drop", x), Matrix4x4.Rotate(Quaternion.Euler(0, 0, 180)));
                    if (Raised(K(x - 1, y))) Turned(side, x, y, Band("Drop", y), left);
                    else if (Raised(K(x + 1, y))) Turned(side, x, y, Band("Drop", y), right);
                }
                if (InCrossing(x, y) || k == "rail" || RoadLike(k)) continue;
                string below = K(x, y - 1), above = K(x, y + 1);

                // "Edges": one band per cell, the first rule that fits
                TileBase e = null;
                if (k == "river")
                {
                    if (above != "river" && !RoadLike(above)) e = Band("Embankment", x);
                    else if (above == "river" && K(x, y + 2) != "river" && !RoadLike(K(x, y + 2))) e = Band("EmbankmentWet", x);   // wet line under the wall
                }
                else if (k == "path" && (Water(below) || Water(K(x, y - 2))))   // riverside path: curb to the road, grass by the wall
                    e = RoadLike(above) ? Piece("Curb", WalkMask(x, y), 0) : Water(below) ? Band("RiverGrass", x) : null;
                else if (k == "hedge") e = above == "rail" ? Band("HedgeSouth", x) : below == "rail" ? Band("HedgeNorth", x) : null;
                else if (k == "arcade") e = RoadLike(below) ? Band("ArcadeEdge", x) : null;
                else if (Green(k) && WalkMask(x, y) != 0) e = Piece("Curb", WalkMask(x, y), 0);   // lawns, parks, fields: just the curb, no slabs
                else if (WalkMask(x, y) != 0)   // sidewalk slabs with a curb on every road side, rounded at block corners
                {
                    road.SetTile(cell, Pattern("Road", x, y));   // asphalt outside the curb
                    e = Piece("Walk", WalkMask(x, y), 0);
                }
                else if (Grassy(k) && Paved(below)) e = Band("GrassEdge", x);
                else if (Grassy(k) && Paved(above)) { Turned(edges, x, y, Band("GrassEdge", x), Matrix4x4.Rotate(Quaternion.Euler(0, 0, 180))); }
                else if (k == "field" && FieldGrassMask(x, y) != 0) e = Piece("FieldGrass", FieldGrassMask(x, y), 0);   // G85 grass fringe on every grassy side
                else if (k == "path" && Grassy(below)) e = Band("ParkEdge", x);
                if (e != null) edges.SetTile(cell, e);

                // "Edges Side": sidewalk along a road on the left or right
                if (k == "river" || k == "hedge" || k == "arcade") continue;
                if (k == "path" && (Water(below) || Water(K(x, y - 2))))   // riverside path below its top row: curb where it ends at a road
                { if (!RoadLike(above) && (WalkMask(x, y) & 10) != 0) side.SetTile(cell, Piece("Curb", WalkMask(x, y) & 10, 0)); }
                else if (WalkMask(x, y) != 0) { }   // its curbs are in the Walk tile
                else if (k == "field" && K(x - 1, y) == "schoolpave") side.SetTile(cell, Band("PaveSideL", y));   // paving edge line beside the dirt
                else if (k == "field" && K(x + 1, y) == "schoolpave") side.SetTile(cell, Band("PaveSideR", y));
                else if (Grassy(k) && Paved(K(x + 1, y))) Turned(side, x, y, Band("GrassEdge", y), left);    // grass tufts over the paving
                else if (Grassy(k) && Paved(K(x - 1, y))) Turned(side, x, y, Band("GrassEdge", y), right);
            }

        // "Road Paint": dashed centre line, a crosswalk on each side of every crossing of two roads, parking bays
        bool Shared(int x, int y)
        {
            int n = 0;
            foreach (RectInt o in roads) if (o.Contains(new Vector2Int(x, y))) n++;
            return n > 1;
        }
        foreach (RectInt r in roads)
        {
            bool horizontal = r.width > r.height;
            int width = horizontal ? r.height : r.width, length = horizontal ? r.width : r.height;
            Vector2Int At(int a, int b) => horizontal ? new Vector2Int(r.xMin + a, r.yMin + b) : new Vector2Int(r.xMin + b, r.yMin + a);
            bool Junction(int a) { for (int b = 0; b < width; b++) { Vector2Int c = At(a, b); if (Shared(c.x, c.y)) return true; } return false; }
            Matrix4x4 along = horizontal ? Matrix4x4.identity : left;
            for (int a = 0; a < length; a++)
            {
                if (Junction(a)) continue;
                // not on a stub: the road must go on past the crosswalk (a road ending one tile after a crossroads gets none)
                bool crosswalk = (a > 0 && Junction(a - 1) && a + 1 < length && !Junction(a + 1)) ||
                                 (a < length - 1 && Junction(a + 1) && a - 1 >= 0 && !Junction(a - 1));
                for (int b = 0; b < width; b++)
                {
                    Vector2Int c = At(a, b);
                    if (InCrossing(c.x, c.y) || K(c.x, c.y) != "road") continue;
                    int step = horizontal ? c.x : c.y;
                    if (crosswalk) { Turned(paint, c.x, c.y, Band("Zebra", horizontal ? c.x : c.y), horizontal ? Matrix4x4.identity : left); continue; }
                    if ((a == length - 1 && a > 0 && Junction(a - 1)) || (a == 0 && length > 1 && Junction(1))) continue;   // one-tile stub past a crossroads: no lone dash
                    if (width == 3 && b == 1) Turned(paint, c.x, c.y, Band("LineCentre", step), along);
                    else if (width == 4 && b == 1) Turned(paint, c.x, c.y, Band("DashEdge", step), horizontal ? Matrix4x4.identity : right);
                    else if (width == 4 && b == 2) Turned(paint, c.x, c.y, Band("DashEdge", step), horizontal ? Matrix4x4.Rotate(Quaternion.Euler(0, 0, 180)) : left);
                }
            }
        }
        // the bridge deck carries on Chuo-dori's lane lines (deck = the 4 middle columns of the 6-wide bridge)
        if (bridge.height == 3 && bridge.width == 6)
            for (int y = bridge.yMin; y < bridge.yMax; y++)
            {
                Turned(paint, bridge.xMin + 2, y, Band("DashEdge", y), right);
                Turned(paint, bridge.xMin + 3, y, Band("DashEdge", y), left);
            }
        // parking: a bay line every 2 tiles (a car is 2 tiles wide) in the two rows along each long side (the aisle between stays clear)
        foreach (RectInt r in lots)
            if (r.width <= 6)   // narrow lot: columns of bays along its long sides, a line between each 2 rows (cars seen from the side)
            {
                for (int x = r.xMin; x < r.xMax; x++)
                    if (x - r.xMin < 2 || r.xMax - x <= 2)
                        for (int y = r.yMin + 1; y < r.yMax - 1; y += 2) paint.SetTile(new Vector3Int(x, y, 0), Band("LineEdge", y));
            }
            else
            for (int x = r.xMin + 2; x < r.xMax; x += 2)
                for (int y = r.yMin; y < r.yMax; y++)
                {
                    int row = y - r.yMin;
                    if (row < 2 || (r.height >= 6 && row >= r.height - 2)) Turned(paint, x, y, Band("LineEdge", y), left);   // a lower lot: bays along the bottom only, the rest is the aisle
                }
    }

    // A tilemap next to the Road tilemap (same grid and sorting layer), made when missing
    static Tilemap OverlayMap(Tilemap road, string name, int order)
    {
        Transform t = road.transform.parent.Find(name);
        if (t == null)
        {
            GameObject go = new GameObject(name, typeof(Tilemap), typeof(TilemapRenderer));
            Undo.RegisterCreatedObjectUndo(go, "Paint town");
            go.transform.SetParent(road.transform.parent, false);
            t = go.transform;
        }
        TilemapRenderer source = road.GetComponent<TilemapRenderer>(), r = t.GetComponent<TilemapRenderer>();
        r.sortingLayerID = source.sortingLayerID;
        r.sortingOrder = order;
        r.sharedMaterial = source.sharedMaterial;
        return t.GetComponent<Tilemap>();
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
