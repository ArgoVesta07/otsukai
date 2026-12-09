# Challenge deadlines from walking distances on the current layout (town_map.py).
#   python3 Design/town-v2/deadlines.py          -> prints old / new per errand
#   python3 Design/town-v2/deadlines.py write    -> also writes challengeDeadlineMinutes into Assets/Data/Errands
# Run from the repo root. Route = from where the errand is handed out (home for otsukai, the farthest allowed
# townsperson for requests) through every step target to the last one (BFS over walkable tiles, doors from the CSV).
# Deadline (game minutes) = 0.8 x tiles + 10 per step + 10, + SEARCH for hidden-target requests, rounded up to 10.
# Why 0.8: player 5 tiles/s and Challenge clock 2 game min/s -> 0.4 game min per tile; the deadline shrinks to
# half on late days (ChallengeManager minDeadlineShare 0.5), so day 1 is twice the walk and the hardest day is just enough.
import sys, re, math, glob, os, io, contextlib, tempfile

SEARCH = 40                       # extra minutes for requests where the player has to look around (hideArrow)
TOWNSPEOPLE = {"Suzuki": (-30.5, 2.5), "Tanaka": (6.5, -10.5), "Kimura": (-47.5, -16.5),   # Townspeople.asset
               "Yamada": (19.5, -10.5), "Ken": (33.5, 10.5), "Neighbor": (-31.5, -29.5)}    # + Neighbor NPC
WRITE = len(sys.argv) > 1 and sys.argv[1] == "write"

out = tempfile.mkdtemp()
sys.argv = ["town_map.py", out]
g = {"__name__": "town_map"}
with contextlib.redirect_stdout(io.StringIO()):
    exec(compile(open("Design/town-v2/town_map.py").read(), "town_map.py", "exec"), g)
bfs = g["bfs"]

pts = {}
for line in open(out + "/Town_Map_v2.csv").read().splitlines()[1:]:
    v = line.split(",")
    if len(v) > 9 and v[9]:
        for t in v[9].split("/"):
            pts.setdefault(t.strip(), []).append((math.floor(float(v[6])), math.floor(float(v[7]))))
for n, i, x, y in g["SPOTS"] + g["REQUEST_SPOTS"]:
    pts.setdefault(i, []).append((math.floor(x), math.floor(y)))
home = pts["Home"][0]
pts["EggShelf"] = pts["Supermarket"]       # shelves are inside the supermarket
pts["LetterDesk"] = [home]
pts[""] = pts["Supermarket"]               # shopping step without a target: the list is bought at the supermarket
people = {k: (math.floor(x), math.floor(y)) for k, (x, y) in TOWNSPEOPLE.items()}

cache = {}
def nearest(a, cands):
    if a not in cache: cache[a] = bfs(a)
    best = None
    for c in cands:
        for dx, dy in ((0, 0), (0, -1), (0, 1), (-1, 0), (1, 0), (-1, -1), (1, -1)):
            v = cache[a].get((c[0] + dx, c[1] + dy))
            if v is not None:
                if best is None or v < best[0]: best = (v, (c[0] + dx, c[1] + dy))
                break
    return best

for f in sorted(glob.glob("Assets/Data/Errands/*.asset")):
    s = open(f).read(); name = os.path.basename(f)[:-6]
    if re.search(r"allow(InChallenge|InClassic): 0", s): continue
    otsukai = re.search(r"^  kind: 1", s, re.M) is not None
    targets = re.findall(r"targetId: (\S*)", s)
    m = re.search(r"allowedGivers:(.*?)\n  offerLines", s, re.S)
    givers = re.findall(r"- (\S+)", m.group(1) if m else "")
    starts = [home] if otsukai else [people[x] for x in (givers or people)]
    worst = 0
    for st in starts:
        cur, tot = st, 0
        for t in targets:
            r = nearest(cur, [st] if t == "Giver" else pts[t])
            assert r is not None, (name, t, "unreachable")
            tot += r[0]; cur = r[1]
        worst = max(worst, tot)
    search = "hideArrow: 1" in s
    old = int(re.search(r"(?:challenge|classic)DeadlineMinutes: (\d+)", s).group(1))
    new = int(math.ceil((0.8 * worst + 10 * len(targets) + 10 + (SEARCH if search else 0)) / 10) * 10)
    print(f"{name:20} {worst:4} tiles  {len(targets)} steps{'  search' if search else '        '}  old {old:4}  new {new:4}")
    if WRITE and new != old:
        open(f, "w").write(re.sub(r"((?:challenge|classic)DeadlineMinutes: )\d+", lambda m: m.group(1) + str(new), s))
