# Preview of a festival that fills one whole street (end to end) plus short branches into the side streets.
# python3 Design/town-v2/festival_preview.py  -> Design/town-v2/preview_festival.png (nothing in the game changes)
import math, os, random, runpy, sys
import matplotlib; matplotlib.use("Agg")
import matplotlib.pyplot as plt, matplotlib.patches as mp

HERE = os.path.dirname(os.path.abspath(__file__))
sys.argv = ["town_map.py", os.environ.get("TM_OUT", "/tmp")]
g = runpy.run_path(os.path.join(HERE, "town_map.py"))
ka, occ, doors = g["kind_at"], g["occupied"], g["doors"]
W0, W1, H0, H1 = g["W0"], g["W1"], g["H0"], g["H1"]
ROADS = {lab: r for k, r, lab in g["ground"] if k == "road" and lab}
ROADS["West street"] = (-42, -31, 3, 58)
BRANCH = 7   # tiles the festival runs into each side street

def festival(rect, horizontal):
    x0, y0, w, h = rect
    tiles = {(x, y) for x in range(x0, x0 + w) for y in range(y0, y0 + h) if ka.get((x, y)) == "road"}
    branches = set()
    if horizontal:
        for x in range(x0, x0 + w):
            for side, step in ((y0 - 1, -1), (y0 + h, 1)):
                y = side
                if ka.get((x, y)) != "road": continue
                for _ in range(BRANCH):
                    if ka.get((x, y)) != "road": break
                    branches.add((x, y)); y += step
    else:
        for y in range(y0, y0 + h):
            for side, step in ((x0 - 1, -1), (x0 + w, 1)):
                x = side
                if ka.get((x, y)) != "road": continue
                for _ in range(BRANCH):
                    if ka.get((x, y)) != "road": break
                    branches.add((x, y)); x += step
    area = tiles | branches
    # stalls: the outer lanes, every 3 tiles, not at a door, a junction or a rail crossing
    stalls = []
    lanes = [(y0, -1), (y0 + h - 1, 1)] if horizontal else [(x0, -1), (x0 + w - 1, 1)]
    for lane, out in lanes:
        run = range(x0, x0 + w - 1, 3) if horizontal else range(y0, y0 + h - 1, 3)
        for a in run:
            pair = [(a, lane), (a + 1, lane)] if horizontal else [(lane, a), (lane, a + 1)]
            outside = [(t[0], t[1] + out) if horizontal else (t[0] + out, t[1]) for t in pair]
            if all(t in tiles and t not in doors and ka.get(o) != "road" and o not in doors for t, o in zip(pair, outside)):
                stalls.append((pair, out))
    rnd = random.Random(3)
    free = [t for t in area if not any(t in p for p, _ in stalls)]
    crowd = rnd.sample(free, min(55, len(free)))
    ends = [min(tiles), max(tiles)]
    return area, branches, stalls, crowd, ends

COL = {"road": "#9a9a9a", "arcade": "#c9b8a8", "plaza": "#bdb3a6", "path": "#d8cdb0", "park": "#8cc46e", "river": "#5c9bd6",
       "rail": "#6b5b4b", "bridge": "#a08060", "forest": "#3f6b35", "yard": "#b5d48f", "paved": "#cfcac0", "garden": "#7fb069"}
def draw(ax, name, horizontal):
    rect = ROADS[name]
    area, branches, stalls, crowd, ends = festival(rect, horizontal)
    for x in range(W0, W1):
        for y in range(H0, H1):
            c = "#3a3a3a" if (x, y) in occ else COL.get(ka.get((x, y)), "#a8d08d")
            ax.add_patch(mp.Rectangle((x, y), 1, 1, color=c, lw=0))
    for t in area:
        ax.add_patch(mp.Rectangle(t, 1, 1, color="#ffcf6b", alpha=0.55 if t not in branches else 0.4, lw=0))
    for pair, out in stalls:
        x, y = pair[0]
        w, h = (2, 1) if horizontal else (1, 2)
        ax.add_patch(mp.Rectangle((x, y), w, h, color="#d23c3c", lw=0))
    for t in doors:
        if t in area: ax.add_patch(mp.Rectangle(t, 1, 1, fill=False, ec="#2a62c9", lw=1.2))
    ax.scatter([t[0] + 0.5 for t in crowd], [t[1] + 0.5 for t in crowd], s=6, c="#222", zorder=5)
    for t in ends: ax.text(t[0] + 0.5, t[1] + 0.5, "G", ha="center", va="center", fontsize=9, color="#b00", zorder=6)
    mid = (rect[0] + rect[2] / 2, rect[1] + rect[3] / 2)
    if horizontal: ax.annotate("", (rect[0] + rect[2] - 3, mid[1] + 0.5), (rect[0] + 3, mid[1] + 0.5),
                               arrowprops=dict(arrowstyle="->", color="#7a1fa2", lw=1.5), zorder=6)
    else: ax.annotate("", (mid[0] + 0.5, rect[1] + rect[3] - 3), (mid[0] + 0.5, rect[1] + 3),
                      arrowprops=dict(arrowstyle="->", color="#7a1fa2", lw=1.5), zorder=6)
    ax.set_xlim(W0, W1); ax.set_ylim(H0, H1); ax.set_aspect("equal"); ax.axis("off")
    ax.set_title(f"{name}: {len(stalls)} stalls (red), {len(crowd)} visitors (dots), branches {BRANCH} tiles", fontsize=9)

fig, axes = plt.subplots(1, 2, figsize=(20, 7.5))
draw(axes[0], "Naka-dori", True)
draw(axes[1], "West street", False)
fig.legend(handles=[mp.Patch(color="#ffcf6b", label="festival area (street + side branches)"),
                    mp.Patch(color="#d23c3c", label="stall (yatai)"),
                    mp.Patch(fill=False, ec="#2a62c9", label="shop door (kept free)"),
                    mp.Patch(color="#7a1fa2", label="mikoshi route"),
                    mp.Patch(color="#3a3a3a", label="building")], loc="lower center", ncol=5, fontsize=9)
fig.tight_layout(rect=(0, 0.05, 1, 1))
fig.savefig(os.path.join(HERE, "preview_festival.png"), dpi=110)
print("written", os.path.join(HERE, "preview_festival.png"))
