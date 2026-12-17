"""Sidewalk edge tiles from Oput's G91 kit (Design/art/in/g91_sidewalk_kit.png): one 32 px tile per mask of the
roads around a sidewalk cell (N 1, E 2, S 4, W 8), slabs with a curb on every road side and a rounded curb where two
neighbouring sides are road (block corners). Outside the curb the tile is transparent: the painter puts the road
asphalt under it. Same mask rule in TownGroundPainter.WalkMask and render_town.walk_mask.
    python3 Design/art/sidewalk_tiles.py [out_dir]   -> Walk_<mask>_0.png (default Design/art/out/north_stage)"""
import sys, os
from PIL import Image
sys.path.insert(0, os.path.dirname(__file__))
from ground_tiles import to_palette

KIT = os.path.join(os.path.dirname(__file__), "in", "g91_sidewalk_kit.png")
COLS, ROWS, W, H = (61, 361, 661, 961, 1261, 1561), (48, 341), 239, 232   # the kit's tile grid

def box(c, r): return (COLS[c], ROWS[r], COLS[c] + W, ROWS[r] + H)

def tiles():
    kit = Image.open(KIT).convert("RGBA")
    get = lambda c, r: kit.crop(box(c, r))
    full, north, south, west = get(0, 0), get(1, 0), get(2, 0), get(3, 0)
    east = west.transpose(Image.FLIP_LEFT_RIGHT)
    corner = {1 | 8: get(0, 1), 1 | 2: get(1, 1), 4 | 8: get(2, 1), 4 | 2: get(3, 1)}   # rounded block corners
    # a quarter of the tile from the two sides it touches
    quarter = [((1, 8), (0, 0)), ((1, 2), (1, 0)), ((4, 8), (0, 1)), ((4, 2), (1, 1))]
    side = {1: north, 2: east, 4: south, 8: west}
    out = {}
    for m in range(1, 16):
        if m in corner: big = corner[m]
        else:   # straight sides, or 3+ road sides (a 1-tile strip end): per quarter, square curb corners there
            big = Image.new("RGBA", (W, H))
            for (a, b), (qx, qy) in quarter:
                q = (qx * W // 2, qy * H // 2, W if qx else W // 2, H if qy else H // 2)
                part = (side[a] if m & a else side[b] if m & b else full).crop(q)
                if m & a and m & b:
                    part.alpha_composite(side[b].crop(q))   # both curbs over each other: a square corner
                    part.putalpha(Image.fromarray(__import__("numpy").minimum(side[a].crop(q).getchannel("A"), side[b].crop(q).getchannel("A"))))
                big.paste(part, q[:2])
        small = big.resize((32, 32), Image.LANCZOS)
        rgb = to_palette(small.convert("RGB"), 8, hue=True).convert("RGBA")
        rgb.putalpha(small.getchannel("A").point(lambda v: 255 if v > 128 else 0))
        out[m] = rgb
    return out

if __name__ == "__main__":
    dst = sys.argv[1] if len(sys.argv) > 1 else os.path.join(os.path.dirname(__file__), "out", "north_stage")
    os.makedirs(dst, exist_ok=True)
    t = tiles()
    assert len(t) == 15 and all(im.size == (32, 32) for im in t.values())
    assert t[1].getpixel((16, 31))[3] == 255 and t[1].getpixel((16, 0))[3] == 0   # road north: open at the top only
    assert t[1 | 8].getpixel((0, 0))[3] == 0 and t[1 | 8].getpixel((31, 31))[3] == 255   # rounded top-left corner
    for m, im in t.items(): im.save(os.path.join(dst, "Walk_%d_0.png" % m))
    print(len(t), "sidewalk tiles ->", dst)
