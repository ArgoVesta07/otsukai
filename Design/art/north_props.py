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
    # schools: one window bay cut out of each wing (BAY_CUTS) and both at the same scale (0.4), so a storey is 1.3
    # tiles - taller than the player like the houses - and the two still fit side by side on the block
    ("ShopPink", "g89_konbini_east", (0, 0, 2000, 1500), 256), ("HospitalEast", "g92_hospital", (0, 0, 2000, 1500), 352),   # east block (G89, G92, G90)
    ("PharmacyEast", "g90_pharmacy", (0, 0, 2000, 1500), 160),
    # south-east blocks (G99 home center, G98 elementary school, G96 house, G95 farm house, G97b cars, G100 farm kit);
    # the two big ones lose a band of flat roof (ROW_CUTS) so they stay inside their block
    ("HomeCenterEast", "g99_home_center", (100, 0, 1920, 1500), 384), ("SchoolEast", "g98_elementary_school", (0, 0, 2000, 1500), 416),
    ("HouseRed", "g96_house_red", (0, 0, 2000, 1500), 128), ("FarmHouse", "g95_farm_house", (0, 0, 2000, 2000), 128),
    # west column (G101 city hall without its antenna tips, G102 town house, G104 park kit)
    # Kurashiki-style canal blocks (G105-G110)
    ("MachiyaHouse", "g106_machiya", (64, 70, 640, 654), 160), ("MachiyaShop", "g106_machiya", (768, 70, 1344, 653), 160),
    ("KuraGable", "g105_kura", (130, 30, 575, 655), 112), ("KuraLong", "g105_kura", (769, 134, 1306, 638), 160),
    ("Koban", "g107_koban_cafe", (130, 99, 574, 655), 112), ("Kissaten", "g107_koban_cafe", (805, 134, 1306, 655), 128),
    ("Willow", "g109_canal_kit", (86, 73, 288, 358), 64), ("Willow2", "g109_canal_kit", (364, 82, 576, 356), 64),
    ("CanalLantern", "g109_canal_kit", (665, 217, 724, 360), 20), ("CanalSteps", "g109_canal_kit", (86, 432, 368, 576), 64),
    ("Kawabune", "g109_canal_kit", (647, 420, 1052, 586), 96),
    ("OldBench", "g110_old_quarter_kit", (89, 658, 285, 778), 64), ("Rickshaw", "g110_old_quarter_kit", (329, 587, 530, 779), 64),
    ("PotPine", "g110_old_quarter_kit", (572, 589, 704, 778), 40), ("ShopSign", "g110_old_quarter_kit", (740, 605, 856, 778), 32),
    ("Barrels", "g110_old_quarter_kit", (905, 608, 1062, 778), 48),
    # street props (G114, G115; jihanki and gachapon cut at the edge of their front: the side face does not show in our view)
    ("VendingRed", "g129_jihanki", (76, 96, 371, 673), 32), ("VendingBlue", "g129_jihanki", (524, 96, 820, 673), 32),
    ("VendingTea", "g129_jihanki", (973, 96, 1269, 673), 32), ("Gachapon", "g114_vending_kit", (379, 576, 662, 807), 60),
    ("RecycleBins", "g114_vending_kit", (71, 590, 300, 806), 50), ("MenuBoard", "g114_vending_kit", (763, 605, 921, 806), 30),
    ("LampBannerPink", "g115_shotengai_kit", (86, 43, 191, 306), 38), ("LampBannerBlue", "g115_shotengai_kit", (323, 43, 429, 306), 38),
    ("NoboriRed", "g115_shotengai_kit", (561, 88, 648, 306), 30), ("NoboriGreen", "g115_shotengai_kit", (769, 87, 856, 305), 30),
    ("NoboriIndigo", "g115_shotengai_kit", (978, 88, 1065, 306), 30), ("BikeRed", "g115_shotengai_kit", (65, 368, 290, 530), 64),
    ("BikeSilver", "g115_shotengai_kit", (353, 373, 578, 530), 64), ("FlowerPlanter", "g115_shotengai_kit", (652, 412, 853, 524), 64),
    ("PotTree", "g115_shotengai_kit", (950, 352, 1064, 530), 38), ("PoleNew", "g115_shotengai_kit", (523, 577, 629, 843), 51),
    ("ShotengaiGate", "g116_shotengai_gate", (263, 85, 985, 752), 128), ("ShotengaiGateSide", "g116d_shotengai_gate_side", (171, 125, 308, 1869), 16),
    ("CityHall", "g101_city_hall", (122, 100, 1126, 775), 352), ("TownHouse", "g102_town_house", (61, 102, 963, 921), 160),
    ("ParkFence", "g104_park_kit", (35, 297, 271, 360), 64), ("ParkFenceSide", "g104_park_kit", (351, 235, 369, 414), 5),
    ("ParkFencePost", "g104_park_kit", (1071, 334, 1089, 397), 5), ("ParkTable", "g104_park_kit", (358, 527, 488, 654), 35),
    ("ParkBench", "g104_park_kit", (576, 521, 806, 654), 62),
    # parked cars front/back: 52 px (1.6 tiles) so a car stands about as tall as the player, with room in a 2-tile bay
    ("CarRedF", "g97b_cars_front_back", (51, 208, 237, 404), 52), ("CarBlueF", "g97b_cars_front_back", (339, 208, 525, 404), 52),
    ("CarYellowF", "g97b_cars_front_back", (627, 208, 813, 404), 52), ("CarSilverF", "g97b_cars_front_back", (915, 208, 1101, 404), 52),
    ("CarRedL", "g97_cars", (55, 70, 445, 313), 64), ("CarRedR", "g97_cars", (555, 70, 945, 313), 64),
    ("CarBlueL", "g97_cars", (55, 445, 445, 688), 64), ("CarBlueR", "g97_cars", (555, 445, 945, 688), 64),
    ("CarYellowL", "g97_cars", (55, 820, 445, 1062), 64), ("CarYellowR", "g97_cars", (555, 820, 945, 1063), 64),
    ("CarSilverL", "g97_cars", (55, 1195, 445, 1438), 64), ("CarSilverR", "g97_cars", (555, 1195, 945, 1438), 64),
    ("CarRedB", "g97b_cars_front_back", (51, 478, 237, 656), 52), ("CarBlueB", "g97b_cars_front_back", (339, 478, 525, 656), 52),
    ("CarYellowB", "g97b_cars_front_back", (627, 478, 813, 656), 52), ("CarSilverB", "g97b_cars_front_back", (915, 478, 1101, 656), 52),
    ("PlotCabbage", "g100_farm_parking_kit", (36, 216, 172, 331), 64), ("PlotSprouts", "g100_farm_parking_kit", (208, 232, 346, 305), 64),
    ("PlotGreens", "g100_farm_parking_kit", (381, 233, 519, 305), 64), ("PlotCarrots", "g100_farm_parking_kit", (555, 210, 691, 331), 64),
    ("WaterCan", "g100_farm_parking_kit", (919, 244, 1024, 317), 26), ("FarmFence", "g100_farm_parking_kit", (32, 406, 176, 466), 64),
    ("HighSchool", "g81_high_school", (0, 0, 1257, 800), 362), ("JuniorHigh", "g82_junior_high", (0, 0, 1257, 800), 346),
    # G83 school kit (Oput's sheet), at 0.65 of the sheet like its trees match the hill trees (a bench 2 tiles wide)
    ("SchoolDiamond", "g83_school_kit", (4, 27, 287, 281), 198), ("Backstop", "g83_school_kit", (840, 296, 1119, 426), 256),   # diamond 0.8, backstop 8 tiles: a piece of the railway fence
    ("SchoolBenchSide", "g83_school_kit", (188, 461, 237, 547), 32),
    ("ScoreBench", "g83_school_kit", (1016, 178, 1097, 256), 53), ("BatRack", "g83_school_kit", (614, 767, 674, 834), 39),
    ("BallCart", "g83_school_kit", (542, 766, 589, 834), 31), ("SchoolShed", "g83_school_kit", (178, 755, 253, 834), 49),
    ("DrinkFountain", "g83_school_kit", (35, 758, 109, 834), 48), ("PicnicTable", "g83_school_kit", (308, 759, 412, 834), 68),
    # G84 school gate kit, same 0.65: the main gate on the west wall (side view: posts with the leaves open inwards), guard booth
    ("SchoolGateN", "g84_school_gate_kit", (115, 604, 203, 724), 57), ("SchoolGateS", "g84_school_gate_kit", (115, 748, 203, 861), 57),
    ("GuardBooth", "g84_school_gate_kit", (529, 57, 634, 174), 68),
    # G88 school kit 2 (Oput's sheet): bikes, planters, benches, the curved backstop; sizes in tiles chosen for the town
    # (a bench 2 tiles, the bike shelter 2 tiles wide), G87 cypress for the narrow trees by the west wall
    ("BikeShelter", "g88_school_kit2", (641, 49, 802, 381), 64), ("BikeRackBikes", "g88_school_kit2", (939, 227, 1082, 381), 60),
    ("PlanterTree", "g88_school_kit2", (339, 651, 650, 847), 128), ("PlanterBush", "g88_school_kit2", (750, 703, 900, 847), 64),
    ("FlowerBox", "g88_school_kit2", (1000, 736, 1150, 841), 64), ("BenchSchool", "g88_school_kit2", (1249, 736, 1405, 840), 64),
    ("BenchFlat", "g88_school_kit2", (1508, 759, 1662, 835), 64), ("BackstopCurve", "g88_school_kit2", (1194, 1206, 1518, 1437), 144),
    ("Cypress", "g87_trees_b", (1731, 879, 1870, 1210), 36),
    ("SchoolWallUnit", "g84_school_gate_kit", (139, 263, 156, 375), 11), ("SchoolWallCap", "g84_school_gate_kit", (139, 375, 156, 433), 11),
    ("SamuraiHouse", "g67_2p", (105, 143, 1894, 1564), 192), ("TempleGate", "g67_29g", (209, 91, 1791, 1429), 96),   # 3 tiles like the picture
    ("TempleShrine", "g79_temple_shrine", (59, 38, 1061, 867), 104),   # G79: small hall at the back of the graveyard (3.25 tiles like the picture)
    ("Castle", "g67_28", (50, 24, 1950, 1450), 256),
    ("TeaHouse", "g70_teahouse", (0, 0, 2000, 1500), 192),   # G70, replaces the old tea house (Building_37)
]

COLOURS = {"MachiyaHouse": 48, "MachiyaShop": 48, "KuraGable": 48, "KuraLong": 48, "Koban": 48, "Kissaten": 48, "Willow": 32, "Willow2": 32, "CityHall": 48, "TownHouse": 48, "HomeCenterEast": 48, "SchoolEast": 48, "HouseRed": 48, "FarmHouse": 48, "TeaHouse": 128, "HighSchool": 128, "JuniorHigh": 128, "ShopPink": 48, "HospitalEast": 48, "PharmacyEast": 64}   # more colours where a small part (the bushes) would lose its green
def piece(src, box, w, colours=24, length=None, hmax=None):
    im = Image.open(os.path.join(IN, src + ".png")).convert("RGBA")
    for a, b in sorted(ROW_CUTS.get(src, ()), reverse=True):   # cut horizontal bands out (image coordinates), lower one first
        cut = Image.new("RGBA", (im.width, im.height - (b - a))); cut.paste(im.crop((0, 0, im.width, a)), (0, 0))
        cut.paste(im.crop((0, b, im.width, im.height)), (0, a)); im = cut
    im = im.crop(box)
    for a, b in sorted(BAY_CUTS.get(src, ()), reverse=True):   # cut vertical bands out (right one first, so x stays valid)
        cut = Image.new("RGBA", (im.width - (b - a), im.height)); cut.paste(im.crop((0, 0, a, im.height)), (0, 0))
        cut.paste(im.crop((b, 0, im.width, im.height)), (a, 0)); im = cut
    if length:   # shorten (tiles, north-south) by cutting a band out of the middle, so both ends keep their posts
        keep = round(length * 32 * im.width / w); top = keep // 2
        cut = Image.new("RGBA", (im.width, keep)); cut.paste(im.crop((0, 0, im.width, top)), (0, 0))
        cut.paste(im.crop((0, im.height - (keep - top), im.width, im.height)), (0, top)); im = cut
    im = im.crop(im.split()[3].point(lambda v: 255 if v > 128 else 0).getbbox())
    w = w or max(1, round(im.width * K)); h = max(1, round(im.height * w / im.width))
    if hmax: h = min(h, hmax)   # a little squat rather than taller than the lot (the street behind must stay visible)
    small = im.resize((w, h), Image.BOX)
    if src == "g69_north_ground" and box[1] == 800: small = earth_rock(small)
    out = to_palette(small.convert("RGB"), colours, hue=True).convert("RGBA")
    if src in LEAF_FIX:   # bushes: the palette match turns their soft green grey-teal; the Leaf ramp by brightness keeps them green
        sp, op = small.load(), out.load()
        for y in range(small.height):
            for x in range(small.width):
                r, g, b, _ = sp[x, y]
                if g > r + 12 and g > b + 4: op[x, y] = LEAF[min(3, int((r * 0.3 + g * 0.59 + b * 0.11) / 48))]
    out.putalpha(small.split()[3].point(lambda v: 255 if v > 140 else 0)); return out
# one window bay per wing, cut pillar-middle to pillar-middle (one window period: 176 / 168 px), so the wing stays seamless
BAY_CUTS = {"g81_high_school": [(200, 376), (884, 1060)], "g82_junior_high": [(216, 384), (873, 1041)]}
LEAF_FIX = {"g81_high_school", "g82_junior_high", "g98_elementary_school"}
# flat-roof bands taken out so a building keeps to its block depth: home center 4 tiles, school 5.2, red house 4
ROW_CUTS = {"g121_post_office": [(200, 360)], "g126_library": [(200, 380)], "g127_bike_shop": [(200, 330)], "g99_home_center": [(480, 730)], "g98_elementary_school": [(440, 620)], "g96_house_red": [(300, 360)]}
LEAF = [(42, 84, 56), (55, 126, 59), (92, 165, 72), (145, 182, 110)]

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

# G72 wall pieces (Oput's sheet), one palette pass so corners, straights and side caps match. Temple wall: the
# sheet's 4-tile segment = 128 px. Samurai wall: scaled to the G68 plaster wall's height (42 px), they meet at the
# garden corner. Corners are cut where their side cap leaves the front wall (front corners lose the cap above, back
# corners the cap and end face below) and padded so the side cap is the sprite's centre: town_map.py puts them on the
# cap line. Side pieces: 4 tile rows of the cap (74 source px) repeated to 2 tiles, so they tile up-down.
KT, KS = 32 / 156.25, 42 / 191
FIT = {"PlasterWallCornerFR": 42, "PlasterWallCornerBR": 42}   # px tall: Gemini drew these corners a bit lower than the
SIDE_W = {"PlasterWallSide": 22}                                # straight pieces, so they are fitted (and the cap widened)
G72 = [   # name, box in g72_walls.png, scale, kind
    ("TempleWall", (125, 327, 750, 492), KT, "straight"), ("TempleWallSide", (910, 250, 1002, 324), KT, "side"),
    ("TempleWallCornerFR", (1200, 87, 1428, 367), KT, "front"), ("TempleWallCornerFL", (1563, 87, 1792, 367), KT, "front"),
    ("TempleWallCornerBR", (1200, 444, 1427, 715), KT, "back"), ("TempleWallCornerBL", (1563, 443, 1792, 715), KT, "back"),
    ("PlasterWallSide", (175, 990, 268, 1064), KS, "side"), ("PlasterWallShort", (1200, 1012, 1375, 1203), KS, "straight"),
    ("PlasterWallCornerFR", (445, 811, 691, 1116), KS, "front"), ("PlasterWallCornerBR", (444, 1192, 691, 1469), KS, "back"),
]
def g72_pieces():
    import numpy as np
    src = Image.open(os.path.join(IN, "g72_walls.png")).convert("RGBA"); small = []
    for name, box, k, kind in G72:
        im = src.crop(box)
        if kind == "side":
            tall = Image.new("RGBA", (im.width, im.height * 4))
            for i in range(4): tall.paste(im, (0, i * im.height))
            small.append((name, tall.resize((SIDE_W.get(name, round(im.width * k)), 64), Image.BOX))); continue
        a = np.array(im)[:, :, 3] > 128; wid = a.sum(1); wide = wid > 1.5 * 93
        rows = np.nonzero(wide)[0]
        if kind == "front": cut, cap = rows[0], a[:rows[0] - 10]          # keep from the wall's cap down
        elif kind == "back":
            end = rows[0] + np.argmin(wide[rows[0]:]); cut, cap = end, a[end + 10:]   # keep down to the wall's foot
        if kind != "straight":
            xs = np.nonzero(cap.any(0))[0]; cx = (xs[0] + xs[-1] + 1) / 2   # side cap centre
            im = im.crop((0, cut, im.width, im.height)) if kind == "front" else im.crop((0, 0, im.width, cut))
            half = max(cx, im.width - cx); pad = Image.new("RGBA", (round(2 * half), im.height))
            pad.paste(im, (round(half - cx), 0)); im = pad
        k = FIT[name] / im.height if name in FIT else k
        small.append((name, im.resize((max(1, round(im.width * k)), max(1, round(im.height * k))), Image.BOX)))
    # one palette pass over all pieces (on the cap colour, so the background adds no colour)
    W = sum(i.width + 4 for _, i in small); H = max(i.height for _, i in small)
    atlas = Image.new("RGBA", (W, H), (54, 60, 69, 255)); x = 0; at = []
    for n, i in small: atlas.alpha_composite(i, (x, 0)); at.append((n, x, i)); x += i.width + 4
    pal = to_palette(atlas.convert("RGB"), 32, hue=True).convert("RGBA")
    out = {}
    for n, x, i in at:
        o = pal.crop((x, 0, x + i.width, i.height)); o.putalpha(i.split()[3].point(lambda v: 255 if v > 140 else 0)); out[n] = o
    # back corners: the bottom of the side cap still shows the top of its end face, so the cap strip goes over it
    for n in out:
        if "CornerB" in n:
            side = out[n.split("Corner")[0] + "Side"]; o = out[n]
            o.alpha_composite(side.crop((0, 54, side.width, 64)), ((o.width - side.width) // 2, o.height - 10))
    # shorter cuts of the straight temple wall and the side caps (a cut of a seamless piece goes last in a run)
    for r in (1, 2, 3): out["TempleWall%d" % r] = out["TempleWall"].crop((0, 0, 32 * r, out["TempleWall"].height))
    for n in ("TempleWallSide", "PlasterWallSide"): out[n + "1"] = out[n].crop((0, 32, out[n].width, 64))
    # the yard's inner steps are drawn thin like the picture: only the cap and a white edge of the wall (top 18 px)
    for r in (1, 2): out["TempleWallCap%d" % r] = out["TempleWall"].crop((0, 0, 32 * r, 18))
    return list(out.items())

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

def sand_to_path(src, out):
    # the painted dirt path in the town's own Path colours (a plain palette match splits it into yellow and pink)
    PATH = [(186, 165, 130), (201, 170, 138), (220, 196, 163)]
    a, o = src.load(), out.load()
    for y in range(src.height):
        for x in range(src.width):
            r, g, b = a[x, y]
            if r > 185 and g > 150 and b < 160 and r - b > 55:
                l = r * 0.3 + g * 0.59 + b * 0.11
                o[x, y] = PATH[0] if l < 176 else PATH[2] if l > 200 else PATH[1]
    return out

# G77 castle hill kit (Oput's Gemini sheet, 88 px per tile on white): the hill is laid out from these pieces on a
# 2-tile grid (one sheet tile = 2 game tiles, so the path is 2 tiles wide like the walkable path in town_map.py)
KIT = {"Grass": (28, 28, 116, 116), "EW": (259, 28, 433, 116), "NS": (489, 28, 577, 116), "ES": (604, 28, 692, 116),
       "WS": (719, 28, 807, 116), "NE": (604, 143, 692, 231), "NW": (719, 143, 807, 231), "S": (1036, 28, 1124, 116),
       "Cliff": (28, 259, 317, 425), "CliffEndL": (462, 259, 548, 433), "CliffEndR": (575, 259, 677, 433),
       "Tree1": (44, 462, 158, 595), "Tree2": (202, 464, 313, 592), "Tree3": (346, 464, 457, 592), "Bush": (491, 528, 545, 593),
       "Lantern": (42, 741, 81, 834), "Rocks": (144, 782, 204, 829), "Tuft": (261, 785, 314, 829), "Flowers": (377, 782, 430, 832)}
# = town_map.py: path cells (x, y of the cell's bottom-left, piece), cliffs (x, top y, piece), small things on the grass
HILL_PATH = [(30, 24, "EW0"), (32, 24, "EW1"), (34, 24, "EW0"), (36, 24, "NW"), (36, 26, "ES"), (38, 26, "EW1"), (40, 26, "EW0"),
             (42, 26, "EW1"), (44, 26, "EW0"), (46, 26, "EW1"), (48, 26, "NW"), (48, 28, "S")]
HILL_CLIFF = [(30, 24, "Cliff", 6), (36, 24, "CliffEndR", 0), (40, 26, "CliffEndL", 0), (42, 26, "Cliff", 6.5), (48.5, 26, "Cliff", 2.5),
              (51, 26, "CliffEndR", 0)]   # last value: length in tiles of a straight piece
HILL_SMALL = [("Rocks", 34.6, 26.3), ("Tuft", 31.4, 26.6), ("Tuft", 44.2, 28.4), ("Flowers", 41.0, 28.5), ("Tuft", 53.8, 28.2)]
def kit(name, sprite=True):
    im = Image.open(os.path.join(IN, "g77_castle_kit.png")).convert("RGBA").crop(KIT["EW" if name.startswith("EW") else name])
    if name.startswith("EW"): im = im.crop((87 * int(name[2]), 0, 87 * int(name[2]) + 88, 88))
    if sprite: return im.crop(im.split()[3].point(lambda v: 255 if v > 128 else 0).getbbox())
    return im.crop((2, 2, im.width - 2, im.height - 2)).resize(im.size, Image.BOX)   # ground tile: drop the soft rim
def kit_sprite(name, w):
    im = kit(name); h = round(im.height * w / im.width); small = im.resize((w, h), Image.BOX)
    out = to_palette(small.convert("RGB"), 24, hue=True).convert("RGBA")
    out.putalpha(small.split()[3].point(lambda v: 255 if v > 140 else 0)); return out
def castle_hill():
    # ground of the castle hill, map x 30..56, y 20..36, laid out at the sheet's scale (44 px per game tile) and shrunk
    # once: grass, the dirt path, the earthy cliffs (G77). Trees are separate sprites (town_map.py places them).
    T = 44; W, H = 26 * T, 16 * T
    c = Image.new("RGBA", (W, H)); g = kit("Grass", False)
    for x in range(0, W, 88):
        for y in range(0, H, 88): c.paste(g, (x, y))
    for x, y, n in HILL_PATH: c.paste(kit(n, False), (round((x - 30) * T), round((36 - y - 2) * T)))
    for x, top, n, w in HILL_CLIFF:
        im = kit(n); im = im.crop((0, 0, round(w * T), im.height)) if w else im
        c.alpha_composite(im, (round((x - 30) * T), round((36 - top) * T) - 4))
    for n, x, y in HILL_SMALL:
        im = kit(n); c.alpha_composite(im, (round((x - 30) * T - im.width / 2), round((36 - y) * T - im.height)))
    small = c.convert("RGB").resize((26 * 32, 16 * 32), Image.BOX)
    return sand_to_path(small, to_palette(small, 64, hue=True)).convert("RGBA")

# G80: Oput's painted castle hill ground (grass, dirt path, cliffs, lantern; no trees). The picture covers map
# x 29..56, y 19.2..36.8 at ~74 x 75.7 px a tile (measured on its path: the street end at px 75 = x 30, the lower path
# px 830..965 = y 26..24). Cut to x 30..56, y 20..36 like the old hill: the street end with its sidewalk (cell x 30,
# y 24..27) stays the town's own ground, and the school fence below y 20 is left out.
def castle_ground():
    src = Image.open(os.path.join(IN, "g80_castle_ground.jpg")).convert("RGB")
    X0, SX, Y0, SY = 75, 74.0, 19.2, 75.7
    box = (X0, round(src.height - (36 - Y0) * SY), round(X0 + 26 * SX), round(src.height - (20 - Y0) * SY))
    small = src.crop(box).resize((26 * 32, 16 * 32), Image.BOX)
    out = sand_to_path(small, to_palette(small, 64, hue=True)).convert("RGBA")
    # blend with the town: the grass IS the town's Grass tile pattern (same cells as the Ground tilemap, so it lines
    # up), the cliff rock goes to the Earth ramp by brightness rank like the G77 cliffs; path and lantern stay
    G = os.path.join(ROOT, "Assets", "Art", "Terrain", "Ground")
    grass = {(c, r): Image.open(os.path.join(G, "Grass_%d_%d.png" % (c, r))).convert("RGBA").load() for c in range(4) for r in range(4)}
    a, o = small.load(), out.load(); rock = []
    for y in range(out.height):
        for x in range(out.width):
            r, g, b = a[x, y]
            if g > r + 10 and g > b + 10:
                tx, ty = 30 + x // 32, 35 - y // 32
                o[x, y] = grass[(tx % 4, 3 - ty % 4)][x % 32, y % 32]
            elif o[x, y][:3] not in ((186, 165, 130), (201, 170, 138), (220, 196, 163)) and r > b + 15:
                rock.append((r * 0.3 + g * 0.59 + b * 0.11, x, y))
    rock.sort(); share = (0.15, 0.45, 0.78, 0.93, 1.0)
    for i, (_, x, y) in enumerate(rock): o[x, y] = EARTH[next(k for k, c in enumerate(share) if i < c * len(rock))] + (255,)
    out.paste((0, 0, 0, 0), (0, (36 - 28) * 32, 32, (36 - 24) * 32))   # the street end's sidewalk shows through
    return out

# G78 paddy kit (Oput's Gemini sheet, transparent): a paddy of any size is 9-sliced from its complete paddy (rounded
# grass bund round the water) with the planted field tiled inside, drawn at the sheet's scale and shrunk once
PADDY_KIT_SCALE = 0.25   # sheet px -> game px: a rice row every ~12 px, the bund ~12 px like the town picture
def paddy_kit(w, h):
    kit_ = Image.open(os.path.join(IN, "g78_paddy_kit.png")).convert("RGBA")
    p, field = kit_.crop((153, 1156, 647, 1405)), kit_.crop((1400, 50, 1800, 450))
    W, H = round(w * 32 / PADDY_KIT_SCALE), round(h * 32 / PADDY_KIT_SCALE)
    L, R, T, B = 70, 70, 75, 65   # corner sizes (bund + the rounded water corner)
    c = Image.new("RGBA", (W, H))
    for x in range(0, W, field.width):
        for y in range(0, H, field.height): c.paste(field, (x, y))
    def run(src, x0, y0, x1, y1, horiz):
        n = x1 - x0 if horiz else y1 - y0; step = src.width if horiz else src.height
        for k in range(0, n, step):
            part = src.crop((0, 0, min(step, n - k), src.height)) if horiz else src.crop((0, 0, src.width, min(step, n - k)))
            c.paste(part, (x0 + k, y0) if horiz else (x0, y0 + k))
    run(p.crop((200, 0, 249, T)), L, 0, W - R, 0, True); run(p.crop((200, p.height - B, 249, p.height)), L, H - B, W - R, 0, True)
    run(p.crop((0, 100, L, 149)), 0, T, 0, H - B, False); run(p.crop((p.width - R, 100, p.width, 149)), W - R, T, 0, H - B, False)
    for box, at in (((0, 0, L, T), (0, 0)), ((p.width - R, 0, p.width, T), (W - R, 0)),
                    ((0, p.height - B, L, p.height), (0, H - B)), ((p.width - R, p.height - B, p.width, p.height), (W - R, H - B))):
        corner = p.crop(box); c.paste(corner, at)
    small = c.resize((round(w * 32), round(h * 32)), Image.BOX)
    out = to_palette(small.convert("RGB"), 32, hue=True).convert("RGBA")
    out.putalpha(small.split()[3].point(lambda v: 255 if v > 128 else 0)); return out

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
    # the diamond's clay matched the palette's orange: give it the darker colour of the town's Field tile, so it sits on the ground
    FIELD = {(205, 142, 106): (201, 170, 138), (197, 138, 109): (201, 170, 138), (177, 137, 90): (186, 165, 130)}
    for n, im in made:
        if n == "SchoolDiamond": im.putdata([FIELD.get(p[:3], p[:3]) + (p[3],) for p in im.getdata()])
    # Oput widened the bridges in Unity (x scale 1.31 / 1.24): stretched across, same length
    made += [(n, (lambda im: im.resize((round(im.width * {"CanalBridge3": 1.305, "CanalBridge4": 1.236}[n]), im.height), Image.NEAREST))(
        piece("g71_canal_bridge", b, w, length=2.6))) for n, b, w in BRIDGES] + [("Paddy", paddy())]
    # castle hill ground built from the G77 kit (the G73 painting is no longer used), plus its tree and lantern sprites
    made += [("CastleGround", castle_ground()), ("HillTree1", kit_sprite("Tree1", 64)), ("HillTree2", kit_sprite("Tree2", 62)),
             ("HillTree3", kit_sprite("Tree3", 62)), ("HillLantern", kit_sprite("Lantern", 28))]
    m = dict(made)
    # the west wall of the school block, seen side on: its unit repeated north-south (tiles long), the end cap at the fence
    def school_wall(tiles, cap):
        unit, end = m["SchoolWallUnit"], m["SchoolWallCap"]; h = round(tiles * 32)
        im = Image.new("RGBA", (unit.width, h)); y = h - (end.height if cap else 0)
        if cap: im.alpha_composite(end, (0, y))
        while y > 0: y -= unit.height; im.alpha_composite(unit, (0, max(y, 0)) if y >= 0 else (0, 0), (0, -y) if y < 0 else (0, 0))
        return im
    made += [("SchoolWallSideS", school_wall(7.3, True)), ("SchoolWallSideN", school_wall(7.3, False))]   # north part: from the north gate post (its collider ends there) to the top fence
    m = dict(made)
    sys.path.insert(0, os.path.join(ROOT, "Design", "town-v2"))
    PADDIES = {"PaddyL": (11.4, 1.8), "PaddyS": (4.7, 1.8), "PaddyM": (6.3, 1.8), "PaddyR": (10.5, 1.8), "PaddyRT": (10.5, 1.8)}   # = town_map.py
    made += [("ForestTreeDark", ramp_shift(m["RoundTree"], -1)), ("CliffSide", cliff_side(m["Cliff"]))] + g72_pieces()
    made += [(n, paddy_kit(w, h)) for n, (w, h) in PADDIES.items()]
    for n, im in made: im.save(os.path.join(out, n + ".png"))
    # stage: the same pictures under their game file names (render_town.py reads them with OTSUKAI_ART_STAGE)
    stage = os.path.join(HERE, "out", "north_stage"); os.makedirs(stage, exist_ok=True)
    m = dict(made)
    files = {"Building_%s.png" % k: m["SamuraiHouse"] for k in ("2p", "2q", "2r", "2s", "2t", "2u", "2z")}
    files.update({"Building_12c.png": m["HighSchool"], "Building_12b.png": m["JuniorHigh"]})
    files.update({"Building_5.png": m["ShopPink"], "Building_6.png": m["HospitalEast"], "Building_10.png": m["PharmacyEast"]})
    files.update({"Building_18.png": m["HomeCenterEast"], "Building_12a.png": m["SchoolEast"], "Building_2y.png": m["HouseRed"],
                  "Building_38.png": m["FarmHouse"]})
    # west column: city hall, four town houses (every other one mirrored so the rows do not look copied), park kit
    files.update({"Building_23.png": m["CityHall"], "Building_2e.png": m["TownHouse"], "Building_2l.png": m["TownHouse"], "Building_2k.png": m["TownHouse"],
                  "Building_2f.png": m["TownHouse"].transpose(Image.FLIP_LEFT_RIGHT), "Building_2m.png": m["TownHouse"].transpose(Image.FLIP_LEFT_RIGHT)})
    # Kurashiki canal blocks: machiya / kura fronts (every other one mirrored), the stone footbridge, canal and street props
    flip = lambda im: im.transpose(Image.FLIP_LEFT_RIGHT)
    files.update({"Building_2i.png": m["MachiyaHouse"], "Building_2n.png": flip(m["MachiyaHouse"]), "Building_2v.png": m["MachiyaShop"],
                  "Building_30.png": flip(m["MachiyaShop"]), "Building_40.png": m["KuraGable"], "Building_2o.png": flip(m["KuraGable"]),
                  "Building_42.png": m["KuraLong"], "Building_17.png": m["Koban"], "Building_39.png": m["Kissaten"]})
    files.update({"Temp_VendingMachine.png": m["VendingRed"], "Temp_UtilityPole.png": m["PoleNew"],
                  "Temp_ShotengaiGateSideR.png": flip(m["ShotengaiGateSide"])})
    files.update({"Temp_%s.png" % n: m[n] for n in ("VendingBlue", "VendingTea", "Gachapon", "RecycleBins", "MenuBoard", "LampBannerPink",
                  "LampBannerBlue", "NoboriRed", "NoboriGreen", "NoboriIndigo", "BikeRed", "BikeSilver", "FlowerPlanter", "PotTree",
                  "ShotengaiGate", "ShotengaiGateSide")})
    files.update({"Temp_%s.png" % n: m[n] for n in ("Willow", "Willow2", "CanalLantern", "CanalSteps", "Kawabune", "OldBench", "Rickshaw", "PotPine", "ShopSign", "Barrels")})
    files["Temp_CanalBridgeStone.png"] = piece("g108b_stone_bridge", (147, 63, 717, 1055), 96, 24, length=4.6)
    # old quarter paving (G110): one 4x4-tile pattern, OldStone_<col>_<row from top>
    old = to_palette(Image.open(os.path.join(IN, "g110_old_quarter_kit.png")).convert("RGB").crop((86, 86, 490, 490)).resize((128, 128), Image.BOX).point(lambda v: min(255, int(v * 1.12))), 12).convert("RGBA")
    files.update({"OldStone_%d_%d.png" % (c, r): old.crop((c * 32, r * 32, c * 32 + 32, r * 32 + 32)) for c in range(4) for r in range(4)})
    # shotengai shops (G111-G113): a little narrower than their lot (a gap between the gables, like the town picture)
    # and at most 5.2 tiles tall, so the roofs end at Kita-dori behind them
    SHOPS = [("13", "g111_shops_west1", (64, 41, 367, 543), 3.5), ("24", "g111_shops_west1", (497, 41, 799, 537), 3.5),
             ("20", "g111_shops_west1", (896, 91, 1262, 540), 4.5), ("25", "g111_shops_west1", (1361, 41, 1663, 550), 3.5),
             ("14", "g112_shops_west2", (33, 41, 399, 545), 4.8), ("31", "g112_shops_west2", (497, 41, 799, 541), 3.5),
             ("32", "g112_shops_west2", (897, 42, 1262, 549), 3.5), ("33", "g112_shops_west2", (1361, 41, 1663, 539), 3.5),
             ("21", "g113_shops_east", (55, 73, 320, 563), 3.3), ("22", "g113_shops_east", (404, 73, 669, 564), 3.3),
             ("16", "g113_shops_east", (733, 217, 1109, 563), 5.6), ("34", "g113_shops_east", (1173, 73, 1438, 563), 3.3)]
    for no, src, box, tiles_w in SHOPS:   # + 16 px clear at the foot: the front stands half a tile behind the lot edge
        im = piece(src, box, round(tiles_w * 32), 48, hmax=166)
        files["Building_%s.png" % no] = Image.new("RGBA", (im.width, im.height + 16)); files["Building_%s.png" % no].paste(im, (0, 0))
    # shotengai glass roof (G117): the strip repeats every 288 px; one sprite per lane stretch, 3 tiles deep,
    # glass baked half see-through (frame opaque) - RoofFade fades it further while the player walks under it
    strip = Image.open(os.path.join(IN, "g117_arcade_roof.png")).convert("RGBA").crop((0, 70, 1152, 366))
    def roof(w_px):
        src_w = round(w_px * strip.height / 96)
        long = Image.new("RGBA", (src_w, strip.height))
        for x in range(0, src_w, 288): long.paste(strip.crop((0, 0, 288, strip.height)), (x, 0))
        small = long.resize((w_px, 96), Image.BOX)
        out = to_palette(small.convert("RGB"), 16, hue=True).convert("RGBA")
        px = out.load()
        for y in range(96):
            for x in range(out.width):
                r, g, b, _ = px[x, y]
                px[x, y] = (r, g, b, 70 if r + g + b > 450 else 255)   # light blue-grey glass (faint, shops show through), dark green steel
        return out
    # station row (G121-G127): our own ekimae - station, post office (box symmetric round the body: the round sign
    # sticks out right), konbini, library, bike shop; flat roofs cut down a little so they keep near their block depth
    files.update({"Building_4.png": piece("g130_station_compact", (0, 70, 1260, 684), 352, 32),
                  "Building_8.png": piece("g121_post_office", (295, 172, 1715, 1149), 284, 32, hmax=180),
                  "Building_3.png": piece("g125_konbini", (311, 258, 1689, 1243), 224, 32),
                  "Building_11.png": piece("g126_library", (319, 137, 1681, 1189), 256, 32, hmax=190),
                  "Building_35.png": piece("g127_bike_shop", (144, 151, 728, 872), 128, 32, hmax=176),
                  "Building_2j.png": m["TownHouse"].transpose(Image.FLIP_LEFT_RIGHT)})
    # station-front kit (G122, one scale: the 3-tile shelter) and platform kit (G124)
    for n, box in (("BusSign", (314, 236, 463, 693)), ("BusShelter", (631, 172, 1369, 693)), ("Timetable", (1478, 337, 1764, 689)),
                   ("RoundPostbox", (174, 978, 324, 1355)), ("PhoneBooth", (449, 891, 671, 1353)), ("StationClock", (786, 793, 940, 1354)),
                   ("PinePlanter", (1018, 952, 1377, 1355)), ("EkimaeBench", (1455, 1093, 1867, 1351))):
        files["Temp_%s.png" % n] = piece("g122_ekimae_kit", box, round((box[2] - box[0]) * 96 / 738), 32)
    for n, box in (("PlatformRampL", (891, 143, 1314, 498)), ("PlatformRampR", (1428, 143, 1896, 498)), ("PlatformPost", (846, 647, 1042, 1001)),
                   ("PlatformBench", (1040, 839, 1297, 1000)), ("PlatformSign", (1324, 647, 1534, 810)),
                   ("PlatformVending", (1600, 749, 1734, 1001)), ("PlatformBin", (1797, 850, 1896, 1000))):
        files["Temp_%s.png" % n] = piece("g124_platform_kit", box, round((box[2] - box[0]) * 128 / 696), 32)
    # platform floor (G124): 4 x 2 tiles; pattern rows 3 (track side, y -4) and 0 (y -5) - render_town pattern() rows
    pf = to_palette(Image.open(os.path.join(IN, "g124_platform_kit.png")).convert("RGB").crop((104, 143, 800, 498)).resize((128, 64), Image.BOX), 16).convert("RGBA")
    for c in range(4):
        files["Platform_%d_3.png" % c] = pf.crop((c * 32, 0, c * 32 + 32, 32)); files["Platform_%d_0.png" % c] = pf.crop((c * 32, 32, c * 32 + 32, 64))
    # railway (G128): track 4 x 3 tiles (6 sleepers, rows top to bottom as render_town's Track rows), train cars at one
    # scale (lead car 2.9 tiles tall; the tail is the lead mirrored), catenary pole without its cantilever (drawn for a
    # track running into the picture, ours runs left-right); the bus stop spot shows the G122 bus sign
    rw = Image.open(os.path.join(IN, "g128_railway_kit.png")).convert("RGB")
    one = rw.crop((10, 105, 135, 215)).resize((128, 48), Image.BOX)   # double track like the town picture: two in the band
    two = Image.new("RGB", (128, 96)); two.paste(one, (0, 0)); two.paste(one, (0, 48))
    tr = to_palette(two, 16).convert("RGBA")
    for c in range(4):
        for r in range(3): files["Track_%d_%d.png" % (c, r)] = tr.crop((c * 32, r * 32, c * 32 + 32, r * 32 + 32))
    files["Temp_TrainLead.png"] = piece("g128_railway_kit", (28, 654, 549, 835), 150, 32)   # 1.6 tiles tall: fits one track
    files["Temp_TrainMid.png"] = piece("g128_railway_kit", (612, 679, 1122, 835), round(510 * 150 / 521), 32)
    files["Temp_CatenaryPole.png"] = piece("g128_railway_kit", (995, 316, 1052, 576), round(57 * 128 / 260), 32)
    files["Building_BusStop.png"] = files["Temp_BusSign.png"]
    # festival stalls (G118-G120): six kinds x front / back / counter-left / counter-right, same order in every sheet
    YATAI = ("Takoyaki", "Yakisoba", "CottonCandy", "RingoAme", "Goldfish", "Masks")
    for src, view, xs, (y0, y1), w in (("g118_yatai_front", "F", (22, 356, 689, 1022, 1356, 1689), (80, 430), 64),
                                       ("g119_yatai_back", "B", (22, 356, 689, 1022, 1356, 1689), (80, 460), 64),
                                       ("g120_yatai_side_left", "L", (22, 310, 598, 886, 1174, 1462), (64, 515), 48),
                                       ("g120b_yatai_side_right", "R", (26, 314, 602, 890, 1178, 1466), (64, 515), 48)):
        for k, x in zip(YATAI, xs):
            files["Temp_Yatai%s%s.png" % (k, view)] = piece(src, (x - 4, y0, x + (293 if view in "FB" else 245), y1), w, 32)
    files.update({"Temp_ArcadeRoofWest.png": roof(34 * 32), "Temp_ArcadeRoofEast.png": roof(21 * 32),
                  "Temp_ArcadeRoofLink.png": roof(211)})   # link over Chuo-dori, between the west roof's end and the east roof
    # roof post: the roof's own rib (its colours across one rib, G117) stood up from the lane to the roof edge,
    # with a foot plate and a bracket; 107 px = the roof lifted 3.2 tiles (Oput's position) above the lane front
    rib = [(35, 58, 57), (72, 104, 91), (103, 141, 119), (103, 141, 119), (98, 136, 116), (103, 134, 121), (72, 104, 91), (35, 58, 57)]
    def post(h):   # shop-side posts stand half a tile further back (the lane's last row), so they are taller
        im = Image.new("RGBA", (12, h))
        for y in range(h):
            for x in range(8): im.putpixel((x + 2, y), rib[x] + (255,))
        for y in list(range(0, 3)) + list(range(h - 4, h)):
            for x in range(12): im.putpixel((x, y), (rib[0] if x in (0, 11) or y in (0, h - 1) else rib[2]) + (255,))
        return im
    files.update({"Temp_ArcadePost.png": post(107), "Temp_ArcadePostBack.png": post(87)})
    files.update({"Temp_%s.png" % n: m[n] for n in ("ParkFence", "ParkFenceSide", "ParkFencePost", "ParkTable", "ParkBench")})
    # ploughed field ground (G103): one 4x4-tile pattern, Farm_<col>_<row from top> like the other ground patterns
    # half the picture per pattern so the furrows are ~11 px apart; coloured by brightness on the Earth browns
    # (a palette match turned the soil red)
    src = Image.open(os.path.join(IN, "g103_ploughed_field.png")).convert("L").crop((0, 0, 512, 512)).resize((128, 128), Image.BOX)
    order = sorted(range(128 * 128), key=lambda i: src.getpixel((i % 128, i // 128)))
    farm = Image.new("RGBA", (128, 128)); browns = [(98, 76, 66)] * 22 + [(151, 119, 87)] * 50 + [(183, 165, 130)] * 28
    for r, i in enumerate(order): farm.putpixel((i % 128, i // 128), browns[r * 100 // (128 * 128)] + (255,))
    files.update({"Farm_%d_%d.png" % (c, r): farm.crop((c * 32, r * 32, c * 32 + 32, r * 32 + 32)) for c in range(4) for r in range(4)})
    files.update({"Temp_%s.png" % n: m[n] for n in ("CarRedL", "CarRedR", "CarBlueL", "CarBlueR", "CarYellowL", "CarYellowR", "CarSilverL", "CarSilverR", "CarRedF", "CarBlueF", "CarYellowF", "CarSilverF", "CarRedB", "CarBlueB",
                  "CarYellowB", "CarSilverB", "PlotCabbage", "PlotSprouts", "PlotGreens", "PlotCarrots", "WaterCan", "FarmFence")})
    files.update({"Building_29.png": m["Temple"], "Building_28.png": m["Castle"], "Building_37.png": m["TeaHouse"], "Temp_ForestTree.png": m["HillTree1"],
                  "Temp_ForestTree2.png": m["HillTree2"], "Temp_ForestTree3.png": m["HillTree3"], "Temp_HillLantern.png": m["HillLantern"],
                  "Temp_StoneWallCornerL.png": m["StoneWallCorner"].transpose(Image.FLIP_LEFT_RIGHT),
                  "Temp_PlasterWallCornerL.png": m["PlasterWallCorner"].transpose(Image.FLIP_LEFT_RIGHT)})
    for n in ("PlasterWall", "PlasterWallEndL", "PlasterWallEndR", "PlasterWallCorner", "SamuraiGate", "StoneWall",
              "StoneWallSide", "StoneWallCorner", "Grave1", "Grave2", "Grave3", "Grave4", "TempleLantern", "KomainuL",
              "KomainuR", "Matsu", "TempleGate", "Cliff", "CliffEndL", "CliffEndR", "TempleShrine", "CliffSide", "CastleGround", "CanalBridge3", "CanalBridge4", "PaddyL", "PaddyS", "PaddyM", "PaddyR", "PaddyRT",
              "SchoolDiamond", "Backstop", "ScoreBench", "BatRack", "BallCart", "SchoolShed", "DrinkFountain", "PicnicTable",
              "SchoolGateN", "SchoolGateS", "GuardBooth", "SchoolBenchSide", "BikeShelter", "BikeRackBikes",
              "PlanterTree", "PlanterBush", "FlowerBox", "BenchSchool", "BenchFlat", "BackstopCurve", "Cypress", "SchoolWallSideS", "SchoolWallSideN"):
        files["Temp_%s.png" % n] = m[n]
    files.update({"Temp_%s.png" % n: im for n, im in made if n.startswith(("TempleWall", "PlasterWallS", "PlasterWallCornerFR", "PlasterWallCornerBR"))})
    if os.path.exists(os.path.join(stage, "Temp_TempleWallLow.png")): os.remove(os.path.join(stage, "Temp_TempleWallLow.png"))   # replaced by G72
    # full sidewalk tile for the row in front of the north block: the SidewalkSouth band (slabs, curb) with its slab
    # rows carried up over the transparent top, so no other ground shows between the band and the buildings
    G = os.path.join(ROOT, "Assets", "Art", "Terrain", "Ground")
    for c in range(4):
        band = Image.open(os.path.join(G, "SidewalkSouth_%d_0.png" % c)).convert("RGBA"); t = band.copy()
        for i, r in enumerate(list(range(10, 19)) + [19]): t.paste(band.crop((0, r, 32, r + 1)), (0, i))
        for r in range(4): files["Sidewalk_%d_%d.png" % (c, r)] = t
    # school paving (G88 slab tile): one picture = 2x2 tiles, repeated into the 4x4 ground pattern SchoolPave_<c>_<r>
    slab = to_palette(Image.open(os.path.join(IN, "g88_school_kit2.png")).convert("RGB").crop((549, 449, 701, 601)).resize((64, 64), Image.BOX), 8).convert("RGBA")
    pave = Image.new("RGBA", (128, 128))
    for i in range(4): pave.paste(slab, ((i % 2) * 64, (i // 2) * 64))
    for c in range(4):
        for r in range(4): files["SchoolPave_%d_%d.png" % (c, r)] = pave.crop((c * 32, r * 32, c * 32 + 32, r * 32 + 32))
    # the paving's raised edge (G88 edge tile, its curb rows at the same scale): the front face hangs over the top of the
    # dirt cell below the paving; a thin edge line where the dirt is beside it
    curb = to_palette(Image.open(os.path.join(IN, "g88_school_kit2.png")).convert("RGB").crop((799, 538, 951, 560)).resize((64, 9), Image.BOX), 6).convert("RGBA")
    for c in range(4):
        t = Image.new("RGBA", (32, 32)); t.paste(curb.crop(((c % 2) * 32, 0, (c % 2) * 32 + 32, 9)), (0, 0))
        files["PaveCurb_%d_0.png" % c] = t
        for side, x in (("PaveSideL", 0), ("PaveSideR", 31)):
            t = Image.new("RGBA", (32, 32))
            cols = sorted({p for p in curb.getdata() if p[3]}, key=lambda p: sum(p[:3]))   # the curb's own (palette) greys
            for y in range(32): t.putpixel((x, y), cols[0]); t.putpixel((x + (1 if x == 0 else -1), y), cols[len(cols) // 2])
            files["%s_%d_0.png" % (side, c)] = t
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
