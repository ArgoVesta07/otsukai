"""Sidewalk edge tiles: slabs from Oput's G91 kit (Design/art/in/g91_sidewalk_kit.png) and the raised curb from his
G93 curb kit, version A (g93_curb_kit_a.png), one 32 px tile per mask of the roads round a cell (N 1, E 2, S 4, W 8).
A curb runs along every road side, rounded (the kit's arc pieces) where two neighbouring sides are road. Outside the
curb a 3 px strip of road with the curb's shadow (the old Drop shadow's colour and fade), following the curve.
    Walk_<mask>_0.png   slabs + curb; transparent road strip (the painter puts the asphalt under it)
    Curb_<mask>_0.png   curb only, road strip filled: for a sand path ending at a road (riverside path)
Same mask rule in TownGroundPainter.WalkMask and render_town.walk_mask.
    python3 Design/art/sidewalk_tiles.py [out_dir]   (default Design/art/out/north_stage)"""
import sys, os
import numpy as np
from PIL import Image
from scipy import ndimage
sys.path.insert(0, os.path.dirname(__file__))
from ground_tiles import to_palette

HERE = os.path.dirname(__file__)
T = 32
CURB = 5                        # curb width on the map, px (the kit's 69 px top)
S = CURB / 69                   # kit px -> map px
B = round(T / S)                # one tile in kit px
M = round(3 / S)                # road strip outside the curb, kit px
SHADOW = (24, 26, 24)           # = Drop tile
FADE = {1: 95, 2: 60, 3: 32}    # shadow alpha by distance from the curb, px
ROAD = (101, 104, 109)          # main colour of the Road tile
ARCS = {9: (53, 380, 173, 499), 3: (208, 381, 328, 499), 6: (553, 366, 673, 485), 12: (744, 366, 864, 485)}  # N+W, N+E, S+E, S+W

def kit():
    k = Image.open(os.path.join(HERE, "in", "g93_curb_kit_a.png")).convert("RGBA")
    g = Image.open(os.path.join(HERE, "in", "g91_sidewalk_kit.png")).convert("RGBA")
    v = k.crop((415, 197, 484, 499))                     # straight curb, running north-south (top only)
    h = k.crop((208, 65, 519, 125))                      # straight curb seen from the road below (top + face)
    # the kit's arcs are drawn with a 48 px curb against 69 px on the straights: scale them up to match (and round more)
    arcs = {c: (lambda im: im.resize((round(im.width * 69 / 48), round(im.height * 69 / 48)), Image.LANCZOS))(k.crop(b))
            for c, b in ARCS.items()}
    slab = g.crop((61, 48, 300, 280)).resize((B, B), Image.LANCZOS)
    return v, h, arcs, slab

def run(piece, length, vertical):
    """Repeat a straight piece to `length` kit px along its run."""
    out = Image.new("RGBA", (piece.width, length) if vertical else (length, piece.height))
    step = piece.height if vertical else piece.width
    for o in range(0, length, step): out.paste(piece, (0, o) if vertical else (o, 0))
    return out

def outer(arc, corner):
    """The transparent part of an arc piece on its outer side (touching the corner it rounds)."""
    lab, _ = ndimage.label(np.array(arc.getchannel("A")) < 128)
    cx = 0 if corner in (9, 12) else arc.width - 1
    cy = 0 if corner in (9, 3) else arc.height - 1
    return lab == lab[cy, cx]

def big_tile(m, v, h, arcs, slab, with_slab):
    im = Image.new("RGBA", (B, B))
    x0, y0 = (M if m & 8 else 0), (M if m & 1 else 0)
    x1, y1 = (B - M if m & 2 else B), (B - M if m & 4 else B)
    if with_slab: im.paste(slab.crop((x0, y0, x1, y1)), (x0, y0))
    corners = {c: (x0 if c in (9, 12) else x1 - arcs[c].width, y0 if c in (9, 3) else y1 - arcs[c].height)
               for c in arcs if m & c == c}
    cw = lambda c: arcs[c].width if c in corners else 0
    ch = lambda c: arcs[c].height if c in corners else 0
    if m & 1: im.alpha_composite(run(v.rotate(90, expand=True), x1 - x0 - cw(9) - cw(3), False), (x0 + cw(9), y0))
    if m & 4: im.alpha_composite(run(h, x1 - x0 - cw(12) - cw(6), False), (x0 + cw(12), y1 - h.height))
    if m & 8: im.alpha_composite(run(v, y1 - y0 - ch(9) - ch(12), True), (x0, y0 + ch(9)))
    if m & 2: im.alpha_composite(run(v.transpose(Image.FLIP_LEFT_RIGHT), y1 - y0 - ch(3) - ch(6), True), (x1 - v.width, y0 + ch(3)))
    for c, (cx, cy) in corners.items():
        arc = arcs[c]
        box = (cx, cy, cx + arc.width, cy + arc.height)
        part = np.array(im.crop(box)); part[outer(arc, c)] = 0     # nothing outside the rounded curb
        part = Image.fromarray(part); part.alpha_composite(arc); im.paste(part, box[:2])
    # the walkway (slab, or the sand under a Curb tile): inside the road strips, minus the rounded-off corners
    inside = Image.new("L", (B, B)); inside.paste(255, (x0, y0, x1, y1))
    ins = np.array(inside) > 0
    for c, (cx, cy) in corners.items():
        o = outer(arcs[c], c); ins[cy:cy + o.shape[0], cx:cx + o.shape[1]] &= ~o
    return im, ins

def tiles():
    v, h, arcs, slab = kit()
    out = {}
    for name, with_slab in (("Walk", True), ("Curb", False)):
        for m in range(1, 16):
            big, ins = big_tile(m, v, h, arcs, slab, with_slab)
            small = big.resize((T, T), Image.LANCZOS)
            a = np.array(small.getchannel("A")) > 128
            inside = np.array(Image.fromarray(ins.astype(np.uint8) * 255).resize((T, T), Image.BOX)) > 127
            rgb = to_palette(small.convert("RGB"), 10, hue=True).convert("RGBA")
            px = np.array(rgb); px[..., 3] = np.where(a, 255, 0)
            dist = ndimage.distance_transform_edt(~(a | inside))
            for y in range(T):
                for x in range(T):
                    if a[y, x]: continue
                    if inside[y, x]:
                        if with_slab: px[y, x] = tuple(np.array(rgb)[y, x][:3]) + (255,)
                        else: px[y, x] = (0, 0, 0, 0)          # the sand path shows through
                        continue
                    al = FADE.get(round(dist[y, x]), 0)
                    if with_slab: px[y, x] = SHADOW + (al,) if al else (0, 0, 0, 0)
                    else:   # the road strip is part of the tile, shadow mixed in
                        f = al / 255
                        px[y, x] = tuple(round(ROAD[i] * (1 - f) + SHADOW[i] * f) for i in range(3)) + (255,)
            out[(name, m)] = Image.fromarray(px)
    return out

if __name__ == "__main__":
    dst = sys.argv[1] if len(sys.argv) > 1 else os.path.join(HERE, "out", "north_stage")
    os.makedirs(dst, exist_ok=True)
    t = tiles()
    assert len(t) == 30 and all(im.size == (T, T) for im in t.values())
    w1 = t[("Walk", 1)]
    assert w1.getpixel((16, 31))[3] == 255 and 0 < w1.getpixel((16, 2))[3] < 255   # road north: shadow strip at the top
    assert t[("Walk", 9)].getpixel((0, 0))[3] < 255 and t[("Walk", 9)].getpixel((31, 31))[3] == 255   # rounded corner
    assert t[("Curb", 8)].getpixel((20, 16))[3] == 0 and t[("Curb", 8)].getpixel((0, 16))[3] == 255  # sand shows inside
    for (n, m), im in t.items(): im.save(os.path.join(dst, "%s_%d_0.png" % (n, m)))
    print(len(t), "sidewalk tiles ->", dst)
