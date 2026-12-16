# River bank tiles like the Gemini town picture (Oput's reference, bottom block): the sand path meets the road with a
# thin curb only, a grass strip runs along the river side of the path, and the river wall is a taller cut-stone wall
# (cap stones, block face) with a dark wet line on the water below it. 32 px per tile, Otsukai palette.
# Each band is 128x32 (4 tiles, seamless left-right), cut like the other edge bands: <Name>_<col>_0.png.
# python3 Design/art/riverbank.py           -> Design/art/out/riverbank/*.png + Design/art/out/riverbank_preview.png
# python3 Design/art/riverbank.py export    -> also Assets/Art/Terrain/Ground/<Name>_<col>_0.png (after Oput approves)
import os, random, runpy, sys
from PIL import Image

HERE = os.path.dirname(os.path.abspath(__file__)); ROOT = os.path.join(HERE, "..", "..")
GROUND = os.path.join(ROOT, "Assets", "Art", "Terrain", "Ground")
W = 128
def hx(s): return tuple(int(s[i:i + 2], 16) for i in (0, 2, 4)) + (255,)
STONE_HI, STONE, STONE_LO = hx("cac9c3"), hx("b0afaa"), hx("969692")
MORTAR, MORTAR_DK = hx("878e9f"), hx("666c81")
LEAF_DK, LEAF, LEAF_HI = hx("377e3b"), hx("5ca548"), hx("91b66e")
WET_DK, WET, FOAM = hx("333e5e"), hx("405d86"), hx("94c7d1")

def path_curb():
    # top of the path under the road: light curb stone, a darker lip, then the sand (transparent)
    im = Image.new("RGBA", (W, 32)); px = im.load()
    for x in range(W):
        px[x, 0] = STONE_HI; px[x, 1] = STONE_HI if x % 16 else STONE_LO; px[x, 2] = STONE; px[x, 3] = STONE_LO
    return im

def path_grass(h=18):
    # lower part of the path cell next to the river: lawn with a tufted top edge over the sand
    g = Image.new("RGBA", (W, 32))
    for c in range(4): g.paste(Image.open(os.path.join(GROUND, "Grass_%d_0.png" % c)).convert("RGBA"), (c * 32, 0))
    rnd = random.Random(7); top = []
    for x in range(W):   # tuft height, wraps at 128 so the band repeats without a seam
        top.append(32 - h - (rnd.choice((0, 0, 1, 2, 3, 4)) if x % 3 else rnd.choice((2, 3, 5))))
    im = Image.new("RGBA", (W, 32)); px = im.load(); gp = g.load()
    for x in range(W):
        for y in range(top[x], 32): px[x, y] = gp[x, y]
        px[x, top[x]] = LEAF_HI if top[x] < 32 - h - 1 else LEAF
        if top[x] + 1 < 32: px[x, top[x] + 1] = LEAF
    return im

def embankment():
    # river wall in the first water row: a row of light cap stones, then three courses of darker cut blocks
    rnd = random.Random(11); im = Image.new("RGBA", (W, 32), hx("4b4e5c")); px = im.load()
    def block(x0, x1, y0, y1, hi, body, lo):
        for x in range(x0, x1):
            for y in range(y0, y1):
                c = hi if (y == y0 or x == x0) else lo if (y == y1 - 1 or x == x1 - 1) else body
                if c == body and rnd.random() < 0.08: c = lo   # a little grain
                px[x % W, y] = c
    for x in range(0, W, 16): block(x, x + 15, 0, 7, STONE_HI, STONE, STONE_LO)   # cap stones
    for x in range(W): px[x, 7] = MORTAR_DK                                        # shadow under the cap
    y = 8
    for course, hgt in enumerate((9, 7, 8)):
        x = start = rnd.randint(0, 9) + course * 5
        while x < start + W:
            w = min(rnd.choice((8, 10, 11, 13, 15)), start + W - x)
            body = rnd.choice((STONE_LO, STONE_LO, MORTAR, STONE))
            block(x, x + w - 1, y, y + hgt - 1, STONE if body != STONE else STONE_HI, body, MORTAR_DK)
            x += w
        y += hgt
    return im

def wet_line():
    # top of the second water row: the wet shadow along the foot of the wall and a few light ripples under it
    rnd = random.Random(3); im = Image.new("RGBA", (W, 32)); px = im.load()
    for x in range(W):
        d = 5 + rnd.choice((0, 0, 1, 1, 2))
        for y in range(d): px[x, y] = WET_DK if y < 2 else WET
        if rnd.random() < 0.35: px[x, d] = FOAM
    return im

def bench_back():
    # BenchFront seen from behind (benches on the river path face the water): the far edge of the seat shows above the
    # back of the backrest, which is in shadow, legs as before. 64x43, foot at the bottom like BenchFront.
    sys.path.insert(0, HERE); from ground_tiles import to_palette
    f = Image.open(os.path.join(ROOT, "Assets", "Art", "TempSprites", "Temp_BenchFront.png")).convert("RGBA")
    out = Image.new("RGBA", f.size)
    out.alpha_composite(f.crop((0, 19, 64, 27)), (0, 7))                     # far half of the seat
    back = f.crop((0, 0, 64, 18)); a = back.split()[3]
    dark = to_palette(back.convert("RGB").point(lambda v: int(v * 0.72)), 12, hue=True).convert("RGBA"); dark.putalpha(a)
    out.alpha_composite(dark, (0, 15))                                       # back of the backrest
    out.alpha_composite(f.crop((0, 33, 64, 43)), (0, 33))                    # legs
    return out

BANDS = {"RiverCurb": path_curb, "RiverGrass": path_grass, "Embankment": embankment, "EmbankmentWet": wet_line}

if __name__ == "__main__":
    out = os.path.join(HERE, "out", "riverbank"); os.makedirs(out, exist_ok=True)
    made = {k: f() for k, f in BANDS.items()}
    for k, im in made.items(): im.save(os.path.join(out, k + ".png"))
    bench = bench_back(); bench.save(os.path.join(out, "BenchBack.png"))
    # preview: the real town renderer with these bands in front of the game tiles, cropped to the bottom block
    rt = runpy.run_path(os.path.join(ROOT, "Design", "town-v2", "render_town.py"))
    for k, im in made.items():
        for c in range(4): rt["_cache"][(k, c, 0)] = im.crop((c * 32, 0, c * 32 + 32, 32))
    full = rt["render"](os.path.join(out, "_town.png"))
    full.crop((0, full.height - 8 * 32, full.width, full.height)).save(os.path.join(HERE, "out", "riverbank_preview.png"))
    os.remove(os.path.join(out, "_town.png"))
    if sys.argv[-1] == "export":
        for k, im in made.items():
            for c in range(4): im.crop((c * 32, 0, c * 32 + 32, 32)).save(os.path.join(GROUND, "%s_%d_0.png" % (k, c)))
        bench.save(os.path.join(ROOT, "Assets", "Art", "TempSprites", "Temp_BenchBack.png"))
        print("exported", ", ".join(made), "to", GROUND, "+ Temp_BenchBack.png")
    print("riverbank bands:", ", ".join(made), "-> Design/art/out/riverbank_preview.png")
