# Preview of the festival sites from town_map.py (one whole street + short branches into the side streets each).
# python3 Design/town-v2/festival_preview.py  -> Design/town-v2/preview_festival.png (nothing in the game changes)
import math, os, random, runpy, sys
import matplotlib; matplotlib.use("Agg")
import matplotlib.pyplot as plt, matplotlib.patches as mp

HERE = os.path.dirname(os.path.abspath(__file__))
sys.argv = ["town_map.py", os.environ.get("TM_OUT", "/tmp")]
g = runpy.run_path(os.path.join(HERE, "town_map.py"))
ka, occ, doors = g["kind_at"], g["occupied"], g["doors"]
W0, W1, H0, H1 = g["W0"], g["W1"], g["H0"], g["H1"]
SITES = {}
for site, kind, x, y, w, h, label in g["FESTIVAL"]:
    SITES.setdefault(site, []).append((kind, x, y, w, h))

COL = {"road": "#9a9a9a", "arcade": "#c9b8a8", "plaza": "#bdb3a6", "path": "#d8cdb0", "park": "#8cc46e", "river": "#5c9bd6",
       "rail": "#6b5b4b", "bridge": "#a08060", "forest": "#3f6b35", "yard": "#b5d48f", "paved": "#cfcac0", "garden": "#7fb069"}
def draw(ax, site):
    rows = SITES[site]
    for x in range(W0, W1):
        for y in range(H0, H1):
            c = "#3a3a3a" if (x, y) in occ else COL.get(ka.get((x, y)), "#a8d08d")
            ax.add_patch(mp.Rectangle((x, y), 1, 1, color=c, lw=0))
    stalls = 0
    rnd = random.Random(3)
    for kind, x, y, w, h in rows:
        if kind == "Area":
            ax.add_patch(mp.Rectangle((x, y), w, h, color="#ffcf6b", alpha=0.55, lw=0))
            ax.scatter([rnd.uniform(x, x + w) for _ in range(max(1, w * h // 6))],
                       [rnd.uniform(y, y + h) for _ in range(max(1, w * h // 6))], s=5, c="#222", zorder=5)
        elif kind == "Yatai":
            stalls += 1
            ax.add_patch(mp.Rectangle((x - 1, y), 2, 1, color="#d23c3c", lw=0, zorder=4))
        elif kind == "Chochin":
            ax.plot(x, y, "o", ms=2.5, color="#ff7a3c", zorder=6)
        elif kind in ("Centre", "LostChild"):
            ax.text(x, y, "C" if kind == "Centre" else "K", ha="center", va="center", fontsize=8, color="#7a1fa2", weight="bold", zorder=7)
    for t in doors: ax.add_patch(mp.Rectangle(t, 1, 1, fill=False, ec="#2a62c9", lw=0.6, zorder=3))
    ax.set_xlim(W0, W1); ax.set_ylim(H0, H1); ax.set_aspect("equal"); ax.axis("off")
    ax.set_title(f"{site}: {stalls} stalls", fontsize=9)

names = list(SITES)
fig, axes = plt.subplots(2, 4, figsize=(24, 9))
for ax, site in zip(axes.flat, names): draw(ax, site)
fig.legend(handles=[mp.Patch(color="#ffcf6b", label="festival area (street + side branches), dots = visitors"),
                    mp.Patch(color="#d23c3c", label="stall (yatai)"),
                    mp.Patch(fill=False, ec="#2a62c9", label="shop door (kept free)"),
                    mp.Patch(color="#ff7a3c", label="lantern"), mp.Patch(color="#7a1fa2", label="C centre / K lost child"),
                    mp.Patch(color="#3a3a3a", label="building")], loc="lower center", ncol=5, fontsize=9)
fig.tight_layout(rect=(0, 0.05, 1, 1))
fig.savefig(os.path.join(HERE, "preview_festival.png"), dpi=110)
print("written", os.path.join(HERE, "preview_festival.png"))
