# Draft of the NPC wander network (design/npc-wander-v1.md): draws design/wander-network-v1.png. Run from the repo root.
import sys, runpy, io, contextlib, math, itertools
sys.argv=["town_map.py","/tmp/claude-0/s/746136451263/scratchpad/graph/out"]
import matplotlib; matplotlib.use("Agg")
import matplotlib.pyplot as plt
plt_save = plt.savefig
cap = {}
plt.savefig = lambda *a, **k: cap.setdefault("fig", plt.gcf())
with contextlib.redirect_stdout(io.StringIO()):
    g = runpy.run_path("/home/user/otsukai/Design/town-v2/town_map.py")
W = g["walkable"]; ground = g["ground"]; B = g["B"]; door = g["door"]
STREETS = ("road","arcade","path","bridge")
nodes = []; edges = set()
def tile(p): return (math.floor(p[0]), math.floor(p[1]))
def clear(a, b):
    n = int(max(abs(b[0]-a[0]), abs(b[1]-a[1]))*3)+1
    return all(W(tile((a[0]+(b[0]-a[0])*s/n, a[1]+(b[1]-a[1])*s/n))) for s in range(n+1))
def add(p):
    for i,q in enumerate(nodes):
        if abs(q[0]-p[0])<0.6 and abs(q[1]-p[1])<0.6: return i
    nodes.append(p); return len(nodes)-1
for k,(x0,y0,w,h),_ in ground:
    if k not in STREETS: continue
    line = []
    if w >= h:
        y = y0 + h/2
        xs = [x0+0.5+i for i in range(0, w, 4)] + [x0+w-0.5]
        line = [(x,y) for x in xs]
    else:
        x = x0 + w/2
        ys = [y0+0.5+i for i in range(0, h, 4)] + [y0+h-0.5]
        line = [(x,y) for y in ys]
    ids = [add(p) for p in line if W(tile(p))]
    for a,b in zip(ids, ids[1:]):
        if clear(nodes[a], nodes[b]): edges.add((min(a,b),max(a,b)))
street_n = len(nodes)
# cross links between streets
for a,b in itertools.combinations(range(street_n),2):
    pa,pb = nodes[a],nodes[b]
    if math.dist(pa,pb) <= 3.6 and clear(pa,pb): edges.add((a,b))
# doors of enterable buildings
doors = 0
for b in B:
    if not b[6]: continue
    d = door(b); p = (d[0]+0.5, d[1]+0.5)
    best = min(range(street_n), key=lambda i: math.dist(nodes[i],p))
    if math.dist(nodes[best],p) <= 5 and clear(nodes[best],p):
        i = add(p); edges.add((min(i,best),max(i,best))); doors += 1
# connectivity
adj = {i:set() for i in range(len(nodes))}
for a,b in edges: adj[a].add(b); adj[b].add(a)
seen=set(); comps=[]
for s in adj:
    if s in seen: continue
    st=[s]; c=[]
    while st:
        v=st.pop()
        if v in seen: continue
        seen.add(v); c.append(v); st.extend(adj[v])
    comps.append(c)
print("nodes", len(nodes), "edges", len(edges), "doors", doors, "components", sorted(len(c) for c in comps)[::-1][:6])
fig = cap["fig"]; ax = fig.axes[0]
for a,b in edges: ax.plot([nodes[a][0],nodes[b][0]],[nodes[a][1],nodes[b][1]], color="#d0306a", lw=1.2, zorder=20)
ax.scatter([p[0] for p in nodes[:street_n]],[p[1] for p in nodes[:street_n]], s=8, color="#d0306a", zorder=21)
ax.scatter([p[0] for p in nodes[street_n:]],[p[1] for p in nodes[street_n:]], s=18, color="#2050c0", marker="s", zorder=22)
ax.set_title("Wander network draft: pink = street points + links, blue squares = shop doors", loc="left", fontsize=10)
plt_save("/home/user/otsukai/design/wander-network-v1.png")
