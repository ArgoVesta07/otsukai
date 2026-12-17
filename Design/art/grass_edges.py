"""Grass edge overlay for bare ground (Oput's G85 picture, Design/art/in/g85_grass_edges.png).

Only G85's fringe is used: the dark rim and the tufts under its bottom edge, one tile wide, scaled to 32 px and put in
the town's grass colours. A bare cell (the school ground) gets that strip on every side where grass touches it, and a
small rounded tuft in a corner where only the diagonal is grass. One PNG per neighbour mask:
    Assets/Art/Terrain/Ground/FieldGrass_<mask>_0.png   mask bits: N 1, E 2, S 4, W 8, NE 16, SE 32, SW 64, NW 128
(a diagonal bit only when both its sides are bare), plus 256 when the school paving is above: its curb face (PaveCurb)
is drawn on top. Where two neighbouring sides are edged (grass, or the curb on the north) and one of them is grass, the
dirt's corner is rounded off with grass, its rim following the curve.
TownGroundPainter / render_town.py pick the tile with the same mask.
    python3 Design/art/grass_edges.py [out_folder]
"""
import os, sys
from PIL import Image

HERE = os.path.dirname(os.path.abspath(__file__))
SRC = os.path.join(HERE, "in", "g85_grass_edges.png")
GRASS = [(145, 182, 110), (92, 165, 72), (55, 126, 59), (42, 84, 56)]   # town Grass tile colours, then the Leaf ramp down

def canon(m):
    """Drop a diagonal bit unless both its sides are bare (same rule in TownGroundPainter.FieldGrassMask)."""
    for d, a, b in ((16, 1, 2), (32, 4, 2), (64, 4, 8), (128, 1, 8)):
        if m & d and (m & a or m & b): m &= ~d
    return m

def strip():
    # G85 bottom edge of the middle tile: rim from y 1330, tufts end by y 1430
    # G85 is drawn with 8 px art pixels: sample one per art pixel (centres), so the tufts keep their shape at 32 px
    big = Image.open(SRC).convert("RGBA")
    band = Image.new("RGBA", (32, 14))
    for y in range(14):
        for x in range(32): band.putpixel((x, y), big.getpixel((762 + 8 * x + 4, 1330 + 8 * y + 4)))
    src = Image.new("RGBA", (32, 32)); src.paste(band, (0, 0))
    out = Image.new("RGBA", (32, 32))
    for y in range(32):
        for x in range(32):
            r, g, b, a = src.getpixel((x, y))
            if a < 128: continue
            br = 0.3 * r + 0.59 * g + 0.11 * b
            out.putpixel((x, y), GRASS[0 if br >= 140 else 1 if br >= 120 else 2 if br >= 100 else 3] + (255,))
    return out

def depth(n):
    """Rows of the strip from the grass to its outermost tuft, and the colour of each row (most common)."""
    rows = []
    for y in range(32):
        cols = [n.getpixel((x, y)) for x in range(32) if n.getpixel((x, y))[3]]
        if len(cols) < 16: break
        rows.append(max(set(cols), key=cols.count))
    return rows

CURB_H = 9   # rows of the paving's curb face (north_props.py PaveCurb)
R = 12       # radius of a rounded dirt corner, px

def tile(mask, n, curb=None):
    sides = {1: n, 2: n.rotate(-90), 4: n.rotate(180), 8: n.rotate(90)}
    im = Image.new("RGBA", (32, 32))
    prof = depth(n); D = len(prof)
    # rounded corners: (vertical side bit, horizontal side bit, corner sign x, sign y) in image coords (y down)
    for v, h, sx, sy in ((1, 2, 1, -1), (4, 2, 1, 1), (4, 8, -1, 1), (1, 8, -1, -1)):
        vd = D if mask & v else CURB_H if (v == 1 and mask & 256) else None
        hd = D if mask & h else None
        if vd is None or hd is None: continue
        # corner point of the cell, then the circle centre R inside both edge lines
        px0, py0 = (31 if sx > 0 else 0), (31 if sy > 0 else 0)
        cx, cy = px0 - sx * (hd + R), py0 - sy * (vd + R)
        for y in range(32):
            for x in range(32):
                if (x - cx) * sx <= 0 or (y - cy) * sy <= 0: continue   # only the corner quadrant beyond the centre
                e = ((x - cx) ** 2 + (y - cy) ** 2) ** 0.5 - R        # distance past the curve, into the grass
                if e < 0: continue
                im.putpixel((x, y), (prof[max(0, D - 1 - int(e))] if e < D else prof[0])[:3] + (255,))
    for bit, s in sides.items():
        if mask & bit: im.alpha_composite(s)
    for d, a, b, (cx, cy) in ((16, 1, 2, (31, 0)), (32, 4, 2, (31, 31)), (64, 4, 8, (0, 31)), (128, 1, 8, (0, 0))):
        if not mask & d: continue
        both = Image.new("RGBA", (32, 32))   # the two strips' overlap, cut round: a tuft in the corner
        for y in range(32):
            for x in range(32):
                if sides[a].getpixel((x, y))[3] and sides[b].getpixel((x, y))[3] and (x - cx) ** 2 + (y - cy) ** 2 <= 36:
                    both.putpixel((x, y), sides[a].getpixel((x, y)))
        im.alpha_composite(both)
    if mask & 256 and curb is not None: im.alpha_composite(curb)
    return im

MASKS = sorted(({canon(m) for m in range(256)} | {canon(m) | 256 for m in range(256)}) - {0})

if __name__ == "__main__":
    out = sys.argv[1] if len(sys.argv) > 1 else os.path.join(HERE, "out", "north_stage")
    os.makedirs(out, exist_ok=True)
    assert canon(1 | 16) == 1 and canon(16) == 16 and canon(1 | 2 | 16) == 3   # self-check of the diagonal rule
    n = strip()
    curb = Image.open(os.path.join(out, "PaveCurb_0_0.png")).convert("RGBA")   # made by north_props.py
    for m in MASKS: tile(m, n, curb).save(os.path.join(out, "FieldGrass_%d_0.png" % m))
    print(len(MASKS), "grass edge tiles ->", out)
