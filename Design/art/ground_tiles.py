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

def to_palette(im, colours=14):
    q = im.quantize(colours, method=Image.Quantize.MEDIANCUT, dither=Image.Dither.NONE).convert("RGB")
    near = {}
    def n(c):
        if c not in near: near[c] = min(PAL, key=lambda p: (p[0] - c[0]) ** 2 * 0.3 + (p[1] - c[1]) ** 2 * 0.59 + (p[2] - c[2]) ** 2 * 0.11)
        return near[c]
    out = Image.new("RGB", q.size); out.putdata([n(c) for c in q.getdata()]); return out

def make(src, w, h, wrap=True):
    m = 6 if wrap else 0
    im = src.resize((w + m, h + m), Image.LANCZOS)
    return to_palette(seamless(im, m) if m else im)

def tiles():
    t = {}
    for i, name in [(0, "Grass"), (1, "Road"), (3, "Paved"), (4, "Arcade"), (5, "Path"), (6, "Gravel"), (9, "Water"), (10, "Stone"), (11, "Field")]:
        t[name] = make(swatch(i, 40 if name == "Path" else 14), 128, 128)
    t["RoadLine"] = make(swatch(2), 128, 128)
    tr = SRC.crop((XS[3] + 1, 594, XS[3] + 1 + 414, 906))                 # rails centred, 6 sleeper periods wide (wraps in x)
    t["Track"] = to_palette(tr.resize((128, 96), Image.LANCZOS))
    cr = SRC.crop((50 + 140, 1033 + 52, 50 + 140 + 240, 1033 + 364))       # two slabs wide, rails centred
    t["Crossing"] = make(cr, 64, 96, wrap=False)
    return t

if __name__ == "__main__":
    T = tiles(); out = os.path.join(HERE, "out", "ground"); os.makedirs(out, exist_ok=True)
    for k, im in T.items(): im.save(os.path.join(out, k + ".png"))
    # mock: a real part of the town (rail, shotengai arcade, river) painted with the new tiles
    sys.argv = ["town_map.py", "/tmp"]; g = runpy.run_path(os.path.join(ROOT, "Design", "town-v2", "town_map.py"))
    ka, occ = g["kind_at"], g["occupied"]
    cross = {(x, y) for _, x0, y0, w, h in g["CROSSINGS"] for x in range(x0, x0 + w) for y in range(y0, y0 + h)}
    KIND = {"road": "Road", "plaza": "Paved", "paved": "Paved", "lot": "Road", "arcade": "Arcade", "path": "Path", "rail": "Gravel",
            "river": "Water", "bridge": "Path", "field": "Field", "yard": "Grass", "park": "Grass", "hill": "Grass", "garden": "Grass"}
    X0, X1, Y0, Y1 = -46, -18, -14, 8
    mock = Image.new("RGB", ((X1 - X0) * 32, (Y1 - Y0) * 32))
    for y in range(Y0, Y1):
        for x in range(X0, X1):
            k = ka.get((x, y)); px, py = (x - X0) * 32, (Y1 - 1 - y) * 32
            if (x, y) in cross: tile = T["Crossing"]; sx, sy = (x % 2) * 32, (-1 - y) * 32
            elif k == "rail": tile = T["Track"]; sx, sy = (x % 4) * 32, (-1 - y) * 32
            else: tile = T[KIND.get(k, "Grass")]; sx, sy = (x % 4) * 32, (3 - y % 4) * 32
            mock.paste(tile.crop((sx, sy, sx + 32, sy + 32)), (px, py))
            if (x, y) in occ: mock.paste((70, 70, 80), (px, py, px + 32, py + 32))
    mock = mock.resize((mock.width * 2, mock.height * 2), Image.NEAREST)
    sheet = Image.new("RGB", (mock.width + 24 + 4 * 140, max(mock.height, 3 * 140)), (24, 24, 28))
    sheet.paste(mock, (0, 0))
    for i, (k, im) in enumerate(T.items()):
        sheet.paste(im, (mock.width + 24 + (i % 4) * 140, (i // 4) * 140))
    sheet.save(os.path.join(ROOT, "Design", "sprites", "preview_ground.png"))
    if len(sys.argv) > 1 and sys.argv[-1] == "export": pass   # wired once approved
    print("tiles:", ", ".join(T), "-> preview_ground.png")
