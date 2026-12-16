# North block (samurai street, temple, castle hill) from Oput's Gemini pictures G67-G69 (Design/art/in, transparent)
# -> pixel sprites at game size, Otsukai palette. The sheets are drawn at ~125 px per tile, so most pieces use one
# scale (32/125); buildings are sized by their width in tiles.
# python3 Design/art/north_props.py          -> Design/art/out/north/<Name>.png + Design/art/out/north_preview.png
# python3 Design/art/north_props.py export   -> also Assets/Art/... (after Oput approves)
import os, sys, json, math
from PIL import Image
HERE = os.path.dirname(os.path.abspath(__file__)); ROOT = os.path.join(HERE, "..", "..")
sys.path.insert(0, HERE)
from ground_tiles import to_palette
IN = os.path.join(HERE, "in")
K = 32 / 125   # sheet px -> game px

GRAVE = 24   # px wide (~40 tall): a family grave a little lower than a person, small like the graveyard in the town picture
# name, source, box (x0, y0, x1, y1) in the source, width in game px (None = K scale)
PIECES = [
    ("PlasterWall", "g68_north_props", (250, 79, 750, 242), 128), ("PlasterWallEndL", "g68_north_props", (873, 74, 1000, 242), None),
    ("PlasterWallEndR", "g68_north_props", (1125, 74, 1251, 242), None), ("PlasterWallCorner", "g68_north_props", (1375, 28, 1502, 242), None),
    ("SamuraiGate", "g68_north_props", (250, 292, 653, 628), None),
    ("StoneWall", "g68_north_props", (250, 697, 750, 873), 128), ("StoneWallSide", "g68_north_props", (873, 567, 965, 873), None),
    ("StoneWallCorner", "g68_north_props", (1100, 645, 1249, 873), None),
    ("Grave1", "g68_north_props", (267, 912, 386, 1128), GRAVE), ("Grave2", "g68_north_props", (491, 921, 610, 1128), GRAVE),
    ("Grave3", "g68_north_props", (715, 936, 835, 1120), GRAVE), ("Grave4", "g68_north_props", (940, 934, 1060, 1126), GRAVE),
    ("TempleLantern", "g68_north_props", (1205, 934, 1276, 1120), None),
    ("KomainuL", "g68_north_props", (1398, 932, 1515, 1120), None), ("KomainuR", "g68_north_props", (1622, 932, 1740, 1120), None),
    ("Matsu", "g68_north_props", (250, 1203, 494, 1464), None), ("RoundTree", "g68_north_props", (539, 1184, 743, 1464), 64),
    ("Cliff", "g69_north_ground", (250, 800, 1000, 1055), 192), ("CliffEndL", "g69_north_ground", (1050, 800, 1250, 1055), None),
    ("CliffEndR", "g69_north_ground", (1300, 800, 1500, 1055), None),
    ("Temple", "g67_29", (20, 46, 1980, 1491), 192),
    ("SamuraiHouse", "g67_2p", (105, 143, 1894, 1564), 192), ("TempleGate", "g67_29g", (209, 91, 1791, 1429), 96),   # 3 tiles like the picture
    ("TempleShrine", "g67_29", (20, 46, 1980, 1491), 88),   # small hall at the back of the graveyard
    ("Castle", "g67_28", (50, 24, 1950, 1450), 256),
    ("TeaHouse", "g70_teahouse", (0, 0, 2000, 1500), 192),   # G70, replaces the old tea house (Building_37)
]

COLOURS = {"TeaHouse": 128}   # more colours where a small part (the bushes) would lose its green
def piece(src, box, w, colours=24, length=None):
    im = Image.open(os.path.join(IN, src + ".png")).convert("RGBA").crop(box)
    if length:   # shorten (tiles, north-south) by cutting a band out of the middle, so both ends keep their posts
        keep = round(length * 32 * im.width / w); top = keep // 2
        cut = Image.new("RGBA", (im.width, keep)); cut.paste(im.crop((0, 0, im.width, top)), (0, 0))
        cut.paste(im.crop((0, im.height - (keep - top), im.width, im.height)), (0, top)); im = cut
    im = im.crop(im.split()[3].point(lambda v: 255 if v > 128 else 0).getbbox())
    w = w or max(1, round(im.width * K)); h = max(1, round(im.height * w / im.width))
    small = im.resize((w, h), Image.BOX)
    if src == "g69_north_ground" and box[1] == 800: small = earth_rock(small)
    out = to_palette(small.convert("RGB"), colours, hue=True).convert("RGBA")
    out.putalpha(small.split()[3].point(lambda v: 255 if v > 140 else 0)); return out

# G71 canal bridges (deck + railings, flat on the ground): street width in tiles, over the 2-tile canal and its walls
BRIDGES = [("CanalBridge3", (250, 322, 800, 1151), 96), ("CanalBridge4", (1099, 322, 1749, 1151), 128)]

def paddy():
    # flooded rice field, 4x4 tiles: the town's river water with one G69 rice shoot planted on a 16 px grid (rows
    # staggered), so it matches the river and tiles without a seam
    water = Image.new("RGBA", (128, 128))
    for c in range(4):
        for r in range(4):
            water.paste(Image.open(os.path.join(ROOT, "Assets", "Art", "Terrain", "Ground", "Water_%d_%d.png" % (c, r))).convert("RGBA"), (c * 32, r * 32))
    # lighter than the river (shallow water): each water colour one step up the Water ramp
    up = {(72, 102, 132): (95, 155, 186), (95, 155, 186): (148, 199, 209), (148, 199, 209): (206, 228, 228)}
    water.putdata([up.get(c[:3], c[:3]) + (255,) for c in water.getdata()])
    # one rice tuft (the G69 shoot drawn small): three blades, dark at the foot, light at the tips, a ripple under it
    shoot = Image.new("RGBA", (9, 11)); sp = shoot.load()
    dark, mid, light, ripple = (42, 84, 56, 255), (55, 126, 59, 255), (145, 182, 110, 255), (206, 228, 228, 255)
    for (x0, y0), (x1, y1) in (((4, 9), (4, 0)), ((4, 9), (0, 2)), ((4, 9), (8, 2))):
        n = max(abs(x1 - x0), abs(y1 - y0))
        for i in range(n + 1):
            x, y = round(x0 + (x1 - x0) * i / n), round(y0 + (y1 - y0) * i / n)
            sp[x, y] = light if i >= n - 1 else mid if i >= n // 2 else dark
    for x in (2, 3, 5, 6): sp[x, 10] = ripple
    for gy in range(8):
        for gx in range(8):
            x, y = gx * 16 + (8 if gy % 2 else 0) + 4, gy * 16 + 3
            for dx in (0, -128):   # wrap the staggered rows
                water.alpha_composite(shoot, (x + dx, y)) if 0 <= x + dx + 8 and x + dx < 128 else None
    return water

def ramp_shift(im, step):
    # every colour moved `step` places along its palette ramp (-1 = one shade darker); ramp ends stay
    ramps = [[tuple(int(c[i:i + 2], 16) for i in (0, 2, 4)) for c in r["colors"]] for r in json.load(open(os.path.join(HERE, "palette.json")))["ramps"]]
    nxt = {}
    for r in ramps:
        for i, c in enumerate(r): nxt.setdefault(c, r[min(max(i + step, 0), len(r) - 1)])
    out = im.copy(); px = out.load()
    for y in range(out.height):
        for x in range(out.width):
            c = px[x, y]
            if c[3]: px[x, y] = nxt.get(c[:3], c[:3]) + (c[3],)
    return out

def wall_side():
    # a wall seen end-on from above: its tiled cap as a thin strip, 2 tiles long, tiles up-down (PlasterWall cap colours)
    im = Image.new("RGBA", (12, 64)); px = im.load()
    ink, dark, mid, light, hi = (47, 48, 57, 255), (60, 61, 64, 255), (75, 78, 92, 255), (101, 104, 109, 255), (124, 127, 132, 255)
    for y in range(64):
        seam = y % 4 == 3
        for x in range(12):
            if x in (0, 11): c = ink
            elif x == 5: c = dark if seam else hi        # ridge, lit from the left
            elif x == 6: c = ink if seam else dark
            elif x < 5: c = dark if seam else (light if x == 1 else mid)
            else: c = ink if seam else (mid if x == 7 else dark)
            px[x, y] = c
    return im

def wall_low(wall):
    # the back wall of the temple yard: the plaster wall squashed to about half its height (cap and face kept apart)
    cap, face = wall.crop((0, 0, wall.width, 14)), wall.crop((0, 14, wall.width, wall.height))
    out = Image.new("RGBA", (wall.width, 22))
    out.alpha_composite(cap.resize((wall.width, 9), Image.NEAREST)); out.alpha_composite(face.resize((wall.width, 13), Image.NEAREST), (0, 9))
    return out

def cliff_side(cliff):
    # the slope left of the castle: a narrow cliff with its grass top, one more rock course under it
    top, rock = cliff.crop((0, 0, 56, cliff.height)), cliff.crop((60, 14, 116, cliff.height))
    out = Image.new("RGBA", (56, top.height + rock.height)); out.alpha_composite(rock, (0, top.height)); out.alpha_composite(top)
    return out

def paddy_field(w, h, water):
    # one flooded field: paddy water inside a grass bund with rounded corners and a dark outline, like the picture
    im = Image.new("RGBA", (w, h))
    for x in range(0, w, 128):
        for y in range(0, h, 128): im.paste(water.crop((0, 0, min(128, w - x), min(128, h - y))), (x, y))
    out, R = im.load(), 7
    band = [(42, 84, 56), (145, 182, 110), (92, 165, 72), (92, 165, 72), (42, 84, 56)]
    for y in range(h):
        for x in range(w):
            dx, dy = max(R - x, 0, x - (w - 1 - R)), max(R - y, 0, y - (h - 1 - R))
            d = R - math.hypot(dx, dy) if dx and dy else min(x, y, w - 1 - x, h - 1 - y)
            if d < 0: out[x, y] = (0, 0, 0, 0)
            elif d < len(band): out[x, y] = band[int(d)] + (255,)
    return im

EARTH = [(46, 30, 25), (98, 76, 66), (151, 119, 87), (183, 165, 130), (206, 202, 182)]   # dark wood + the Earth ramp
def earth_rock(im):
    # the castle hill cliff is earthy like the town picture: rock (not grass) goes to the Earth ramp by brightness rank
    # (fixed shares per colour, so cracks and lit faces stay apart); grass keeps its colour. The palette has no
    # grey-brown, and a plain hue match turns it orange.
    px = im.load(); rock = []
    for y in range(im.height):
        for x in range(im.width):
            r, g, b, a = px[x, y]
            if a and not (g > r + 10 and g > b + 10): rock.append((r * 0.3 + g * 0.59 + b * 0.11, x, y))
    rock.sort()
    share = (0.15, 0.45, 0.78, 0.93, 1.0)   # cumulative: mostly mid brown, few pale highlights, like the picture
    for i, (_, x, y) in enumerate(rock):
        px[x, y] = EARTH[next(k for k, c in enumerate(share) if i < c * len(rock))] + (px[x, y][3],)
    return im

if __name__ == "__main__":
    out = os.path.join(HERE, "out", "north"); os.makedirs(out, exist_ok=True)
    made = [(n, piece(s, b, w, COLOURS.get(n, 24))) for n, s, b, w in PIECES]
    made += [(n, piece("g71_canal_bridge", b, w, length=2.6)) for n, b, w in BRIDGES] + [("Paddy", paddy())]
    m = dict(made)
    sys.path.insert(0, os.path.join(ROOT, "Design", "town-v2"))
    PADDIES = {"PaddyL": (12.0, 1.7), "PaddyS": (5.0, 1.5), "PaddyM": (6.5, 1.5), "PaddyR": (10.9, 1.7), "PaddyRT": (10.9, 1.5)}   # = town_map.py
    made += [("ForestTreeDark", ramp_shift(m["RoundTree"], -1)), ("TempleWallSide", wall_side()), ("TempleWallLow", wall_low(m["PlasterWall"])),
             ("CliffSide", cliff_side(m["Cliff"]))]
    made += [(n, paddy_field(round(w * 32), round(h * 32), m["Paddy"])) for n, (w, h) in PADDIES.items()]
    for n, im in made: im.save(os.path.join(out, n + ".png"))
    # stage: the same pictures under their game file names (render_town.py reads them with OTSUKAI_ART_STAGE)
    stage = os.path.join(HERE, "out", "north_stage"); os.makedirs(stage, exist_ok=True)
    m = dict(made)
    files = {"Building_%s.png" % k: m["SamuraiHouse"] for k in ("2p", "2q", "2r", "2s", "2t", "2u", "2z")}
    files.update({"Building_29.png": m["Temple"], "Building_28.png": m["Castle"], "Building_37.png": m["TeaHouse"], "Temp_ForestTree.png": m["ForestTreeDark"],
                  "Temp_ForestTree2.png": m["RoundTree"].transpose(Image.FLIP_LEFT_RIGHT),
                  "Temp_StoneWallCornerL.png": m["StoneWallCorner"].transpose(Image.FLIP_LEFT_RIGHT),
                  "Temp_PlasterWallCornerL.png": m["PlasterWallCorner"].transpose(Image.FLIP_LEFT_RIGHT)})
    for n in ("PlasterWall", "PlasterWallEndL", "PlasterWallEndR", "PlasterWallCorner", "SamuraiGate", "StoneWall",
              "StoneWallSide", "StoneWallCorner", "Grave1", "Grave2", "Grave3", "Grave4", "TempleLantern", "KomainuL",
              "KomainuR", "Matsu", "TempleGate", "Cliff", "CliffEndL", "CliffEndR", "TempleShrine", "TempleWallSide",
              "TempleWallLow", "CliffSide", "CanalBridge3", "CanalBridge4", "PaddyL", "PaddyS", "PaddyM", "PaddyR", "PaddyRT"):
        files["Temp_%s.png" % n] = m[n]
    for n, im in files.items(): im.save(os.path.join(stage, n))
    # preview on grass, with a 1x2-tile person for scale, at 2x
    person = Image.open(os.path.join(ROOT, "Assets", "Art", "TempSprites", "Temp_NPC_Dad.png")).convert("RGBA")
    rows, row, x = [], [], 0
    for n, im in [("Person", person)] + made:
        if x + im.width > 700: rows.append(row); row, x = [], 0
        row.append(im); x += im.width + 12
    rows.append(row)
    H = sum(max(i.height for i in r) + 16 for r in rows)
    sheet = Image.new("RGBA", (720, H), (110, 160, 95, 255)); y = 8
    for r in rows:
        h = max(i.height for i in r); x = 8
        for im in r: sheet.alpha_composite(im, (x, y + h - im.height)); x += im.width + 12
        y += h + 16
    sheet.resize((sheet.width * 2, sheet.height * 2), Image.NEAREST).save(os.path.join(HERE, "out", "north_preview.png"))
    print("north pieces:", ", ".join(n for n, _ in made), "-> Design/art/out/north_preview.png")
