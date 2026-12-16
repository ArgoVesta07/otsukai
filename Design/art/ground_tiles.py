# Ground tiles from the Gemini sheet G60 (Design/art/in/g60_ground.jpg, 4x3 swatches) at 32 px per tile, Otsukai palette.
# Each swatch = 4x4 tiles (128x128, painted as a 4x4 pattern so the repeat is less visible); track and crossing fill the
# 3-row railway band (128x96 and 64x96).
# python3 Design/art/ground_tiles.py           -> Design/art/out/ground/*.png + Design/sprites/preview_ground.png (mock of the town)
# python3 Design/art/ground_tiles.py export    -> also Assets/Art/Terrain/Terrain_<Name>.png (after Oput approves)
import json, os, runpy, sys
from PIL import Image
HERE = os.path.dirname(os.path.abspath(__file__)); ROOT = os.path.join(HERE, "..", "..")
SRC = Image.open(os.path.join(HERE, "in", "g60_ground.jpg")).convert("RGB")
XS, YS, SW = [50, 544, 1038, 1533], [50, 541, 1033], 417          # swatch left / top edges and size (measured)
PAL = [tuple(int(c[i:i + 2], 16) for i in (0, 2, 4)) for r in json.load(open(os.path.join(HERE, "palette.json")))["ramps"] for c in r["colors"]]

def swatch(i, inset=14):
    x, y = XS[i % 4], YS[i // 4]
    return SRC.crop((x + inset, y + inset, x + SW - inset, y + SW - inset))

def seamless(im, m):
    # cross-fade the last m px into the first m px on both axes, then drop them: the tile wraps without a seam
    w, h = im.size; px = im.load(); out = Image.new("RGB", (w - m, h - m)); o = out.load()
    for y in range(h - m):
        for x in range(w - m):
            c = px[x, y]
            if x < m: a = x / m; d = px[x + w - m, y]; c = tuple(int(c[k] * a + d[k] * (1 - a)) for k in range(3))
            if y < m:
                a = y / m; d = px[x, y + h - m]
                if x < m: b = x / m; e = px[x + w - m, y + h - m]; d = tuple(int(d[k] * b + e[k] * (1 - b)) for k in range(3))
                c = tuple(int(c[k] * a + d[k] * (1 - a)) for k in range(3))
            o[x, y] = c
    return out

def to_palette(im, colours=14, hue=False):
    q = im.quantize(colours, method=Image.Quantize.MEDIANCUT, dither=Image.Dither.NONE).convert("RGB")
    near = {}
    def d(p, c):
        if not hue: return (p[0] - c[0]) ** 2 * 0.3 + (p[1] - c[1]) ** 2 * 0.59 + (p[2] - c[2]) ** 2 * 0.11
        r = (p[0] + c[0]) / 2   # "redmean": keeps hues (flowers, bamboo green) instead of only lightness
        return (2 + r / 256) * (p[0] - c[0]) ** 2 + 4 * (p[1] - c[1]) ** 2 + (2 + (255 - r) / 256) * (p[2] - c[2]) ** 2
    def n(c):
        if c not in near: near[c] = min(PAL, key=lambda p: d(p, c))
        return near[c]
    out = Image.new("RGB", q.size); out.putdata([n(c) for c in q.getdata()]); return out

def make(src, w, h, wrap=True, colours=14, hue=False):
    m = 6 if wrap else 0
    im = src.resize((w + m, h + m), Image.LANCZOS)
    return to_palette(seamless(im, m) if m else im, colours, hue)

EDGE = Image.open(os.path.join(HERE, "in", "g61_edges.jpg")).convert("RGB")
BR_SRC = Image.open(os.path.join(HERE, "in", "g63_bridge.png")).convert("RGB")
def strip(y0, y1, h):
    # a G61 strip band (source rows y0..y1), 128 px wide and seamless left-right, h px tall
    src = EDGE.crop((80, y0, 80 + 436, y1)).resize((134, h), Image.LANCZOS)
    w = 128; px = src.load(); out = Image.new("RGB", (w, h)); o = out.load()
    for y in range(h):
        for x in range(w):
            c = px[x, y]
            if x < 6: a = x / 6; d = px[x + w, y]; c = tuple(int(c[k] * a + d[k] * (1 - a)) for k in range(3))
            o[x, y] = c
    return to_palette(out, 16)

def edges():
    return {"SidewalkSouth": strip(25, 100, 23),     # block above a road: paving, curb top and front face
            "CurbShadow": strip(100, 113, 4),         # shadow on the asphalt under that curb
            "SidewalkNorth": strip(190, 260, 21),     # block below a road: paving with the curb line on top
            "GrassEdge": strip(330, 360, 9),          # lawn tufts over paving below it
            "Embankment": strip(465, 560, 29),        # river wall face and the wet line, top of the water
            "Hedge": strip(645, 716, 22),             # rail edge: concrete kerb and hedge
            "ArcadeEdge": strip(770, 812, 13)}        # arcade bricks, granite edge, onto the road

def line_tile(rows, length=38, period=64, w=128):
    # white road paint, rows = tile rows it covers; dashed when length < period
    im = Image.new("RGBA", (w, 32), (0, 0, 0, 0)); px = im.load()
    for x in range(w):
        if x % period >= length: continue
        for i, y in enumerate(rows):
            c = (241, 242, 243) if i == 0 else (207, 210, 215)
            if (x * 7 + y * 13) % 23 == 0: c = (171, 177, 187)          # worn paint
            px[x, y] = c + (255,)
    return im

def place(strip_img, top, h=32):
    # a strip (RGB, 128 wide) on a transparent 128x32 band at row `top`
    im = Image.new("RGBA", (128, h), (0, 0, 0, 0)); im.paste(strip_img.convert("RGBA"), (0, top)); return im

def edge_set():
    # (the river wall bands come from riverbank.py, not from here)
    # transparent 128x32 bands; the painter cuts each into 4 tiles (x mod 4), vertical ones are turned 90 degrees
    E = edges()
    park = strip(895, 960, 20)
    return {"SidewalkSouth": place(E["SidewalkSouth"], 32 - 23), "CurbShadow": place(E["CurbShadow"], 0),
            "SidewalkNorth": place(E["SidewalkNorth"], 0), "GrassEdge": place(E["GrassEdge"], 32 - 9),
            "HedgeSouth": place(E["Hedge"], 0),
            "HedgeNorth": place(E["Hedge"].transpose(Image.FLIP_TOP_BOTTOM), 32 - 22), "ArcadeEdge": place(E["ArcadeEdge"], 32 - 13),
            "ParkEdge": place(park, 32 - 20), "LineCentre": line_tile([15, 16, 17]),
            "LineSouth": line_tile([27, 28, 29], 128, 128), "LineNorth": line_tile([2, 3, 4], 128, 128),
            "Drop": drop(), "Diamond": diamond(), "DashEdge": line_tile([0, 1]), "LineEdge": line_tile([0, 1], 128, 128), "Zebra": zebra()}

def drop():
    # soft shadow at the top of a road cell where a raised sidewalk / plaza / arcade meets it (turned for the other sides)
    im = Image.new("RGBA", (128, 32))
    for y, a in enumerate((95, 60, 32, 12)):
        for x in range(128): im.putpixel((x, y), (24, 26, 24, a))
    return im

def diamond():
    # baseball diamond lines for a 7x6-tile area of school dirt: base paths, foul lines, bases, mound, batter's boxes
    from PIL import ImageDraw
    im = Image.new("RGBA", (224, 192)); d = ImageDraw.Draw(im)
    chalk = min(PAL, key=lambda c: -sum(c)) + (235,)
    home, first, second, third = (112, 176), (190, 108), (112, 40), (34, 108)
    d.polygon([home, first, second, third], fill=(120, 84, 52, 70))         # infield dirt, a touch darker
    d.ellipse((102, 102, 122, 120), fill=(120, 84, 52, 110))                  # pitcher's mound
    d.rectangle((110, 109, 114, 111), fill=chalk)                             # pitcher's plate
    for a, b in ((home, first), (first, second), (second, third), (third, home)): d.line([a, b], fill=chalk, width=2)
    d.line([first, (223, 79)], fill=chalk, width=2); d.line([third, (0, 79)], fill=chalk, width=2)   # foul lines on
    for bx, by in (first, second, third): d.rectangle((bx - 4, by - 4, bx + 4, by + 4), fill=chalk)
    d.polygon([(107, 171), (117, 171), (117, 177), (112, 181), (107, 177)], fill=chalk)              # home plate
    for bx in (96, 120): d.rectangle((bx, 166, bx + 7, 185), outline=chalk)                         # batter's boxes
    return im

def street_lamp():
    # Oput's lamp picture (Design/art/in/street_lamp.png, transparent), 80 px tall (2.5 tiles: taller than a person,
    # the head ~14 px wide) in a 16x80 sprite, foot at the bottom
    src = Image.open(os.path.join(HERE, "in", "street_lamp.png")).convert("RGBA")
    src = src.crop(src.split()[3].point(lambda v: 255 if v > 128 else 0).getbbox())
    H = 80; W = min(16, max(1, round(src.width * H / src.height)))
    im = src.resize((W, H), Image.BOX)
    spr = to_palette(im.convert("RGB"), 12, hue=True)
    # the glass lands on cream / skin tones: any warm colour becomes the warm light ramp (lit glass), the iron stays grey
    spr.putdata([((239, 239, 209) if sum(c) > 560 else (232, 222, 158)) if c[0] - c[2] > 30 else c for c in spr.getdata()])
    spr = spr.convert("RGBA"); spr.putalpha(im.split()[3].point(lambda v: 255 if v > 140 else 0))
    out = Image.new("RGBA", (16, H)); out.alpha_composite(spr, ((16 - W) // 2, 0)); return out

def zebra():
    # crosswalk bars (along the road), two per tile; the painter turns it for roads running up-down
    im = Image.new("RGBA", (128, 32), (0, 0, 0, 0)); px = im.load()
    for top in (4, 20):
        for y in range(top, top + 8):
            for x in range(128):
                if 3 <= x % 32 < 29:
                    c = (241, 242, 243) if y == top else (207, 210, 215)
                    if (x * 7 + y * 13) % 29 == 0: c = (171, 177, 187)
                    px[x, y] = c + (255,)
    return im

def export(T, E):
    # Assets/Art/Terrain/Ground/<Name>_<col>_<row>.png, one 32x32 sprite each; col = x mod 4, row from the top
    dst = os.path.join(ROOT, "Assets", "Art", "Terrain", "Ground"); os.makedirs(dst, exist_ok=True)
    n = 0
    for name, im in [(k, v) for k, v in T.items() if k != "RoadLine"] + list(E.items()):   # RoadLine: dashes are drawn as LineCentre
        for r in range(im.height // 32):
            for c in range(im.width // 32):
                im.crop((c * 32, r * 32, c * 32 + 32, r * 32 + 32)).save(os.path.join(dst, "%s_%d_%d.png" % (name, c, r))); n += 1
    print("exported", n, "tiles to", dst)

def tiles():
    t = {}
    for i, name in [(0, "Grass"), (1, "Road"), (3, "Paved"), (4, "Arcade"), (5, "Path"), (6, "Gravel"), (9, "Water"), (10, "Stone"), (11, "Field")]:
        t[name] = make(swatch(i, 40 if name == "Path" else 14), 128, 128)
    t["RoadLine"] = make(swatch(2), 128, 128)
    G63 = Image.open(os.path.join(HERE, "in", "g63_ground.png")).convert("RGB")   # high-res swatches (opaque)
    for name, box in [("Farm", (180, 52, 820, 692)), ("Paddy", (1180, 52, 1820, 692)), ("Bamboo", (180, 804, 820, 1444)),
                      ("Garden", (1180, 804, 1820, 1444))]:
        t[name] = make(G63.crop(box), 128, 128, colours=28, hue=True)
    BR = Image.open(os.path.join(HERE, "in", "g63_bridge.png")).convert("RGB")
    # 6x3: parapet + walk (1 tile) | the 4-tile road, as wide as Chuo-dori | walk + parapet (1 tile)
    # sides in stone grey (the palette has no beige stone), the deck is the town's own asphalt so the road runs on
    br = Image.new("RGB", (192, 96))
    for (x0, x1), dx in (((184, 332), 0), ((668, 816), 160)):
        side = BR.crop((x0, 700, x1, 1174)).resize((32, 96), Image.LANCZOS).convert("L").convert("RGB")
        br.paste(to_palette(side, 10), (dx, 0))
    br.paste(t["Road"].crop((0, 0, 128, 96)), (32, 0))
    t["Bridge"] = br
    tr = SRC.crop((XS[3] + 1, 594, XS[3] + 1 + 414, 906))                 # rails centred, 6 sleeper periods wide (wraps in x)
    t["Track"] = to_palette(tr.resize((128, 96), Image.LANCZOS))
    cr = SRC.crop((50 + 140, 1033 + 52, 50 + 140 + 240, 1033 + 364))       # two slabs wide, rails centred
    t["Crossing"] = make(cr, 64, 96, wrap=False)
    return t

if __name__ == "__main__":
    EXPORT = sys.argv[-1] == "export"
    T = tiles(); out = os.path.join(HERE, "out", "ground"); os.makedirs(out, exist_ok=True)
    for k, im in list(T.items()) + list(edges().items()): im.save(os.path.join(out, k + ".png"))
    # mock: a real part of the town (rail, shotengai arcade, river) painted with the new tiles
    sys.argv = ["town_map.py", "/tmp"]; g = runpy.run_path(os.path.join(ROOT, "Design", "town-v2", "town_map.py"))
    ka, occ = g["kind_at"], g["occupied"]
    cross = {(x, y) for _, x0, y0, w, h in g["CROSSINGS"] for x in range(x0, x0 + w) for y in range(y0, y0 + h)}
    KIND = {"road": "Road", "plaza": "Paved", "paved": "Paved", "lot": "Road", "arcade": "Arcade", "path": "Path", "rail": "Gravel",
            "river": "Water", "bridge": "Path", "field": "Field", "yard": "Grass", "park": "Grass", "hill": "Grass", "garden": "Grass"}
    X0, X1, Y0, Y1 = -46, -18, -36, 8
    mock = Image.new("RGB", ((X1 - X0) * 32, (Y1 - Y0) * 32))
    for y in range(Y0, Y1):
        for x in range(X0, X1):
            k = ka.get((x, y)); px, py = (x - X0) * 32, (Y1 - 1 - y) * 32
            if (x, y) in cross: tile = T["Crossing"]; sx, sy = (x % 2) * 32, (-1 - y) * 32
            elif k == "rail": tile = T["Track"]; sx, sy = (x % 4) * 32, (-1 - y) * 32
            else: tile = T[KIND.get(k, "Grass")]; sx, sy = (x % 4) * 32, (3 - y % 4) * 32
            mock.paste(tile.crop((sx, sy, sx + 32, sy + 32)), (px, py))
    E = edges(); ROADS = {"road", "lot", "bridge"}
    def put(img, x, y, dx, dy, w=32, h=None, rot=False):
        img = img.rotate(90, expand=True) if rot else img
        h = h or img.height; sx = (x % 4) * 32 if not rot else 0; sy = 0 if not rot else (3 - y % 4) * 32
        mock.paste(img.crop((sx, sy, sx + w, sy + h)), ((x - X0) * 32 + dx, (Y1 - 1 - y) * 32 + dy))
    for y in range(Y0, Y1):
        for x in range(X0, X1):
            k = ka.get((x, y))
            if k in ROADS or k in ("rail", "river") or (x, y) in cross: continue
            if k == "hedge": put(E["Hedge"], x, y, 0, 32 - 22 if ka.get((x, y - 1)) != "rail" else 0); continue
            if k == "arcade":
                if ka.get((x, y - 1)) in ROADS: put(E["ArcadeEdge"], x, y, 0, 32 - 13)
                continue
            if ka.get((x, y - 1)) in ROADS: put(E["SidewalkSouth"], x, y, 0, 32 - 23); put(E["CurbShadow"], x, y - 1, 0, 0)
            if ka.get((x, y + 1)) in ROADS: put(E["SidewalkNorth"], x, y, 0, 0)
            if ka.get((x - 1, y)) in ROADS: put(E["SidewalkNorth"], x, y, 0, 0, w=21, h=32, rot=True)
            if ka.get((x + 1, y)) in ROADS: put(E["SidewalkNorth"], x, y, 11, 0, w=21, h=32, rot=True)
            if KIND.get(k) == "Grass" and KIND.get(ka.get((x, y - 1))) == "Paved": put(E["GrassEdge"], x, y, 0, 32 - 9)
            if ka.get((x, y - 1)) == "river": put(E["Embankment"], x, y - 1, 0, 0)
    for y in range(Y0, Y1):
        for x in range(X0, X1):
            if (x, y) in occ: px, py = (x - X0) * 32, (Y1 - 1 - y) * 32; mock.paste((70, 70, 80), (px, py, px + 32, py + 32))
    mock = mock.resize((mock.width * 2, mock.height * 2), Image.NEAREST)
    sheet = Image.new("RGB", (mock.width + 24 + 4 * 140, max(mock.height, 3 * 140)), (24, 24, 28))
    sheet.paste(mock, (0, 0))
    for i, (k, im) in enumerate(T.items()):
        sheet.paste(im, (mock.width + 24 + (i % 4) * 140, (i // 4) * 140))
    sheet.save(os.path.join(ROOT, "Design", "sprites", "preview_ground.png"))
    street_lamp().save(os.path.join(out, "StreetLamp.png"))
    if EXPORT:
        export(T, edge_set())
        street_lamp().save(os.path.join(ROOT, "Assets", "Art", "TempSprites", "Temp_StreetLamp.png"))
    print("tiles:", ", ".join(T), "-> preview_ground.png")
