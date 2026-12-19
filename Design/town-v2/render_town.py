# Whole-town preview with the real game art, to judge the look without Unity.
# python3 Design/town-v2/render_town.py [out.png]   (default Design/town-v2/preview_town.png)
# The ground rules live only here: every tile it paints goes into Town_Map_v2_tiles.csv (Layer,X,Y,Tile,Turn), which
# Otsukai > Town > Paint Ground And Roads (TownGroundPainter.cs) paints as it is. Then the building, tree, decor and
# lamp sprites on top, for the preview. Unity stays the real check.
import csv, os, sys
from PIL import Image

HERE = os.path.dirname(os.path.abspath(__file__)); ROOT = os.path.join(HERE, "..", "..")
GROUND = os.path.join(ROOT, "Assets", "Art", "Terrain", "Ground"); TEMP = os.path.join(ROOT, "Assets", "Art", "TempSprites")
BUILD = os.path.join(ROOT, "Assets", "Art", "Buildings")
T = 32
# OTSUKAI_ART_STAGE=<dir>: files with the same name there are used instead of the game art (previews before export)
STAGE = os.environ.get("OTSUKAI_ART_STAGE")
def art(path):
    staged = STAGE and os.path.join(STAGE, os.path.basename(path))
    return staged if staged and os.path.exists(staged) else path
_cache = {}
def piece(name, c, r):
    k = (name, c, r)
    if k not in _cache:
        p = art(os.path.join(GROUND, "%s_%d_%d.png" % k))
        _cache[k] = Image.open(p).convert("RGBA") if os.path.exists(p) else None
        if _cache[k] is not None: _cache[k].info["tile"] = "%s_%d_%d" % k   # the name the Unity painter loads
    return _cache[k]
def pattern(name, x, y): return piece(name, x % 4, 3 - y % 4)
def band(name, along): return piece(name, along % 4, 0)
BASE = {"road": "Road", "lot": "Road", "paved": "Paved", "schoolpave": "SchoolPave", "plaza": "Stone", "sidewalk": "Sidewalk", "arcade": "Arcade", "path": "Path", "field": "Field", "diamond": "Field",
        "river": "Water", "grave": "Gravel", "farm": "Farm", "paddy": "Paddy", "garden": "Garden", "oldstone": "OldStone", "footbridge": "Water", "platform": "Platform"}   # bamboo stands on plain grass like the town picture
def road_like(k): return k in ("road", "lot", "bridge")
def water(k): return k in ("river", "bridge")   # the bridge ends the riverside path like the river
def grassy(k): return k in (None, "yard", "park", "hill", "forest", "bamboo")   # bamboo stands on plain grass
def paved(k): return k in ("paved", "plaza", "sidewalk", "schoolpave", "oldstone")
def raised(k): return k is not None and not road_like(k) and k not in ("river", "rail")

def rows(name):
    with open(os.path.join(HERE, name), encoding="utf-8") as f: return list(csv.reader(f))[1:]

def render(out):
    g = rows("Town_Map_v2_ground.csv")
    map_ = next(r for r in g if r[0] == "ground"); W0, H0, W, H = map(int, map_[1:5]); W1, H1 = W0 + W, H0 + H
    kind, roads, lots = {}, [], []; rail = bridge = diamond = None
    for r in g:
        if r[0] == "ground": continue
        k = r[0]; x0, y0, w, h = map(int, r[1:5])
        if k == "rail": rail = (x0, y0, w, h)
        if k == "bridge": bridge = (x0, y0, w, h)
        if k == "diamond": diamond = (x0, y0, w, h)
        if k == "road": roads.append((x0, y0, w, h))
        if k == "lot": lots.append((x0, y0, w, h))
        for x in range(x0, x0 + w):
            for y in range(y0, y0 + h): kind[(x, y)] = k
    crossings = [tuple(map(int, r[1:5])) for r in rows("Town_Map_v2_crossings.csv")]
    def K(x, y): return kind.get((x, y))
    def in_rect(r, x, y): return r[0] <= x < r[0] + r[2] and r[1] <= y < r[1] + r[3]
    def in_crossing(x, y): return any(in_rect(c, x, y) for c in crossings)
    def walk_mask(x, y):   # = TownGroundPainter.WalkMask
        r = lambda a, b: road_like(K(a, b)) and not in_crossing(a, b)
        return r(x, y + 1) * 1 | r(x + 1, y) * 2 | r(x, y - 1) * 4 | r(x - 1, y) * 8
    def field_grass(x, y):   # = TownGroundPainter.FieldGrassMask
        g = lambda dx, dy: grassy(K(x + dx, y + dy))
        m = g(0, 1) * 1 | g(1, 0) * 2 | g(0, -1) * 4 | g(-1, 0) * 8
        if not m & 3 and g(1, 1): m |= 16
        if not m & 6 and g(1, -1): m |= 32
        if not m & 12 and g(-1, -1): m |= 64
        if not m & 9 and g(-1, 1): m |= 128
        if K(x, y + 1) == "schoolpave": m |= 256
        return m

    layers = {n: Image.new("RGBA", (W * T, H * T)) for n in ("ground", "road", "edges", "side", "paint")}
    cells = {n: {} for n in layers}   # (x, y) -> (tile, turn): one tile per tilemap cell, the last one painted wins
    def put(layer, x, y, im, turn=0):
        if im is None: return
        cells[layer][(x, y)] = (im.info["tile"], turn)
        if turn: im = im.rotate(turn)
        layers[layer].alpha_composite(im, ((x - W0) * T, (H1 - 1 - y) * T))
    def setp(layer, x, y, im, turn=0):   # a tilemap cell holds one tile: clear it first
        px, py = (x - W0) * T, (H1 - 1 - y) * T
        layers[layer].paste((0, 0, 0, 0), (px, py, px + T, py + T)); cells[layer].pop((x, y), None); put(layer, x, y, im, turn)

    for x in range(W0, W1):
        for y in range(H0, H1):
            put("ground", x, y, pattern("Grass", x, y))
            k = K(x, y)
            if k == "rail" and rail[3] == 3: put("road", x, y, piece("Track", x % 4, rail[1] + rail[3] - 1 - y))
            elif k == "bridge" and bridge[3] == 3: put("road", x, y, piece("Bridge", x - bridge[0], bridge[1] + bridge[3] - 1 - y))
            elif k in BASE: put("road", x, y, pattern(BASE[k], x, y))
            elif k in ("yard", "park", "hill", "forest", "hedge", "bamboo"): cells["road"][(x, y)] = ("", 0)   # grass shows: clears the placeholder road tile
            if k == "diamond": setp("paint", x, y, piece("Diamond", x - diamond[0], diamond[1] + diamond[3] - 1 - y))
            for c in crossings:
                if in_rect(c, x, y) and c[3] == 3: setp("road", x, y, piece("Crossing", (x - c[0]) % 2, c[1] + c[3] - 1 - y))
            if road_like(k) and k != "bridge" and not in_crossing(x, y):
                drop = lambda n: n in ("arcade", "hedge", "platform")   # a sidewalk or path edge has its shadow in its own tile
                if drop(K(x, y - 1)): setp("edges", x, y, band("Drop", x), 180)
                if drop(K(x - 1, y)): setp("side", x, y, band("Drop", y), 90)
                elif drop(K(x + 1, y)): setp("side", x, y, band("Drop", y), -90)
            if in_crossing(x, y) or k in ("rail", "platform") or road_like(k): continue
            below, above = K(x, y - 1), K(x, y + 1)
            e = None
            if k == "river":
                if above != "river" and not road_like(above): e = band("Embankment", x)
                elif above == "river" and K(x, y + 2) != "river" and not road_like(K(x, y + 2)): e = band("EmbankmentWet", x)
            elif k == "path" and (water(below) or water(K(x, y - 2))):   # riverside path: sand with a curb to the road, grass by the wall
                e = piece("Curb", walk_mask(x, y), 0) if road_like(above) else band("RiverGrass", x) if water(below) else None
            elif k == "hedge": e = band("HedgeSouth", x) if above == "rail" else band("HedgeNorth", x) if below == "rail" else None
            elif k == "arcade": e = band("ArcadeEdge", x) if road_like(below) else None
            elif k in ("yard", "park", "farm", "oldstone") and walk_mask(x, y): e = piece("Curb", walk_mask(x, y), 0)   # lawns, parks, fields: just the curb (= TownGroundPainter.Green)
            elif walk_mask(x, y):   # sidewalk slabs, curb on every road side, rounded at block corners; asphalt outside
                setp("road", x, y, pattern("Road", x, y)); e = piece("Walk", walk_mask(x, y), 0)
            elif grassy(k) and paved(below): e = band("GrassEdge", x)
            elif grassy(k) and paved(above): setp("edges", x, y, band("GrassEdge", x), 180)
            elif k == "field" and field_grass(x, y): e = piece("FieldGrass", field_grass(x, y), 0)   # G85 grass fringe on every grassy side
            elif k == "path" and grassy(below): e = band("ParkEdge", x)
            if e is not None: setp("edges", x, y, e)
            if k in ("river", "hedge", "arcade"): continue
            if k == "path" and (water(below) or water(K(x, y - 2))):   # riverside path below its top row: curb where it meets a road
                if not road_like(above) and walk_mask(x, y) & 10: setp("side", x, y, piece("Curb", walk_mask(x, y) & 10, 0))
            elif walk_mask(x, y): pass   # its curbs are in the Walk tile
            elif k == "field" and K(x - 1, y) == "schoolpave": setp("side", x, y, band("PaveSideL", y))   # paving edge line beside the dirt
            elif k == "field" and K(x + 1, y) == "schoolpave": setp("side", x, y, band("PaveSideR", y))
            elif grassy(k) and paved(K(x + 1, y)): setp("side", x, y, band("GrassEdge", y), 90)
            elif grassy(k) and paved(K(x - 1, y)): setp("side", x, y, band("GrassEdge", y), -90)

    def shared(x, y): return sum(1 for o in roads if in_rect(o, x, y)) > 1
    for r in roads:
        horiz = r[2] > r[3]; width, length = (r[3], r[2]) if horiz else (r[2], r[3])
        at = (lambda a, b: (r[0] + a, r[1] + b)) if horiz else (lambda a, b: (r[0] + b, r[1] + a))
        def junction(a): return any(shared(*at(a, b)) for b in range(width))
        along = 0 if horiz else 90
        for a in range(length):
            if junction(a): continue
            cw = (a > 0 and junction(a - 1) and a + 1 < length and not junction(a + 1)) or \
                 (a < length - 1 and junction(a + 1) and a - 1 >= 0 and not junction(a - 1))
            for b in range(width):
                x, y = at(a, b)
                if in_crossing(x, y) or K(x, y) != "road": continue
                step = x if horiz else y
                if cw: setp("paint", x, y, band("Zebra", step), along); continue
                if (a == length - 1 and a > 0 and junction(a - 1)) or (a == 0 and length > 1 and junction(1)): continue   # one-tile stub: no lone dash
                if width == 3 and b == 1: setp("paint", x, y, band("LineCentre", step), along)
                elif width == 4 and b == 1: setp("paint", x, y, band("DashEdge", step), 0 if horiz else -90)
                elif width == 4 and b == 2: setp("paint", x, y, band("DashEdge", step), 180 if horiz else 90)
    if bridge and bridge[2] == 6 and bridge[3] == 3:
        for y in range(bridge[1], bridge[1] + 3):
            setp("paint", bridge[0] + 2, y, band("DashEdge", y), -90); setp("paint", bridge[0] + 3, y, band("DashEdge", y), 90)
    for r in lots:
        if r[2] <= 6:   # narrow lot: columns of bays, a line between each 2 rows (same as the Unity painter)
            for x in range(r[0], r[0] + r[2]):
                if x - r[0] < 2 or r[0] + r[2] - x <= 2:
                    for y in range(r[1] + 1, r[1] + r[3] - 1, 2): setp("paint", x, y, band("LineEdge", y))
            continue
        for x in range(r[0] + 2, r[0] + r[2], 2):   # a bay every 2 tiles: a car is 2 tiles wide
            for y in range(r[1], r[1] + r[3]):
                row = y - r[1]
                if row < 2 or (r[3] >= 6 and row >= r[3] - 2): setp("paint", x, y, band("LineEdge", y), 90)   # a lower lot: bays along the bottom only

    with open(os.path.join(HERE, "Town_Map_v2_tiles.csv"), "w", newline="") as f:   # read by TownGroundPainter.cs
        w = csv.writer(f); w.writerow(["Layer", "X", "Y", "Tile", "Turn"])
        for n in layers:
            for (x, y), (t, turn) in sorted(cells[n].items()): w.writerow([n, x, y, t, turn])

    img = layers["ground"]
    for n in ("road", "edges", "side", "paint"): img.alpha_composite(layers[n])

    # standing sprites, back to front (higher y first), bottom-centre at their foot; pieces lying on the ground first
    FLAT = ("PlatformRamp", "CastleHill", "CastleGround", "SchoolDiamond", "Paddy", "CanalBridge", "PicnicSheet", "Stairs")
    sprites = []
    def sprite(path, fx, fy):
        path = art(path)
        flat = os.path.basename(path).startswith(tuple("Temp_" + k for k in FLAT))
        if os.path.exists(path): sprites.append((fy, fx, Image.open(path).convert("RGBA"), flat))
    for r in rows("Town_Map_v2.csv"):
        sprite(os.path.join(BUILD, "Building_%s.png" % r[0]), float(r[4]), float(r[5]))
    trees = os.environ.get("OTSUKAI_TREES")   # scene_trees.py output: the decor as it stands in Unity
    for k, x, y, *_ in (list(csv.reader(open(trees)))[1:] if trees else rows("Town_Map_v2_trees.csv")):
        sprite(os.path.join(TEMP, "Temp_%s.png" % k), float(x), float(y) - 0.5)
    if os.path.exists(os.path.join(HERE, "Town_Map_v2_lamps.csv")):
        for x, y in rows("Town_Map_v2_lamps.csv"): sprite(os.path.join(TEMP, "Temp_StreetLamp.png"), float(x), float(y))
    roof = lambda s: s[2].width >= 600 and s[2].height == 96   # arcade roof (Order 200): drawn over everything
    for fy, fx, im, _ in sorted(sprites, key=lambda s: (roof(s), not s[3], -s[0])):
        img.alpha_composite(im, (round((fx - W0) * T - im.width / 2), round((H1 - fy) * T - im.height)))
    img.save(out)
    return img

if __name__ == "__main__":
    out = sys.argv[1] if len(sys.argv) > 1 else os.path.join(HERE, "preview_town.png")
    im = render(out); print("town preview", im.size, "->", out)
