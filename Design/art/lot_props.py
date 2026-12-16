# G64 lot props (Design/art/in/g64_lot_props.png, transparent) -> pixel sprites at game size, Otsukai palette.
# python3 Design/art/lot_props.py          -> Design/art/out/g64/<Name>.png + Design/sprites/preview_lot_props.png
# python3 Design/art/lot_props.py export   -> also Assets/Art/TempSprites/Temp_<Name>.png (Place Trees uses them by kind)
# Run from the repo root. Sizes are px at 32 px per tile; tileable ones (fence, hedge, wall) are 128 px wide.
import sys
sys.path.insert(0, "Design/art")
from PIL import Image
from ground_tiles import to_palette
SRC = Image.open("Design/art/in/g64_lot_props.png").convert("RGBA")
PROPS = [("Hedge", (48, 60, 456, 192), (128, 41)), ("HedgeEndL", (546, 60, 702, 192), (48, 41)),
         ("HedgeEndR", (798, 54, 954, 192), (48, 43)), ("HedgeCorner", (1044, 60, 1200, 264), (48, 63)),
         ("SmallTree", (66, 252, 240, 504), (53, 77)), ("Conifer", (342, 258, 504, 504), (49, 75)),
         ("FlowerShrub", (600, 354, 750, 504), (46, 46)), ("TallBush", (846, 318, 1002, 504), (48, 57)),
         ("BenchFront", (54, 570, 270, 714), (64, 43)), ("BenchSide", (360, 540, 462, 720), (30, 53)),
         ("Planter", (594, 594, 756, 708), (48, 34)), ("Pots", (852, 594, 1002, 708), (45, 34)),
         ("StoneLantern", (1122, 564, 1194, 708), (22, 43)), ("FenceMesh", (48, 798, 498, 978), (128, 51)),
         ("FenceEnd", (576, 798, 708, 978), (40, 54)), ("SchoolGate", (798, 774, 1266, 978), (128, 56)),
         ("UtilityPole", (1338, 798, 1560, 1206), (67, 123)), ("VegPlot", (570, 1026, 840, 1230), (64, 48)),
         ("RecycleBox", (1650, 1062, 1782, 1206), (40, 43)), ("FenceWood", (48, 1098, 504, 1206), (128, 30)),
         ("Wall", (48, 1320, 504, 1458), (128, 39)), ("WallEndL", (546, 1272, 804, 1458), (77, 55)),
         ("WallEndR", (846, 1272, 1104, 1458), (77, 55)), ("StairsFront2", (1146, 1242, 1452, 1458), (64, 45)),
         ("StairsFront3", (1548, 1242, 1950, 1458), (96, 52))]

def prop(box, size):
    src = SRC.crop(box)
    src = src.crop(src.split()[3].point(lambda v: 255 if v > 40 else 0).getbbox())
    im = src.resize(size, Image.LANCZOS)
    rgb = to_palette(im.convert("RGB"), 24, hue=True)
    out = rgb.convert("RGBA"); out.putalpha(im.split()[3].point(lambda v: 255 if v > 128 else 0))
    return out

if __name__ == "__main__":
    import os
    os.makedirs("Design/art/out/g64", exist_ok=True)
    made = [(n, prop(b, s)) for n, b, s in PROPS]
    for n, im in made:
        im.save("Design/art/out/g64/%s.png" % n)
        if sys.argv[-1] == "export": im.save("Assets/Art/TempSprites/Temp_%s.png" % n)
    wall = dict(made)["Wall"]   # one-tile piece of the tileable retaining wall, for short runs
    wall.crop((0, 0, 32, wall.height)).save("Design/art/out/g64/WallTile.png")
    if sys.argv[-1] == "export": wall.crop((0, 0, 32, wall.height)).save("Assets/Art/TempSprites/Temp_WallTile.png")
    sheet = Image.new("RGBA", (700, 330), (140, 180, 100, 255)); x = y = 6; row_h = 0
    for n, im in made:
        if x + im.width > 694: x = 6; y += row_h + 8; row_h = 0
        sheet.alpha_composite(im, (x, y)); x += im.width + 8; row_h = max(row_h, im.height)
    sheet.resize((sheet.width * 2, sheet.height * 2), Image.NEAREST).save("Design/sprites/preview_lot_props.png")
    print(len(made), "props")
