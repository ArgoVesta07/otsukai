import csv, collections, math, sys
import matplotlib; matplotlib.use("Agg")
import matplotlib.pyplot as plt
from matplotlib.patches import Rectangle, Circle

OUT = sys.argv[1]
W0, W1, H0, H1 = -48, 48, -32, 32

# (x0, y0, w, h) in tiles; y0 = bottom
ground = [  # kind, rect, label
    ("rail",  (-48, 29, 96, 3), "Railway"),
    ("river", (-48, -32, 96, 3), "River"),
    ("bridge",(-2, -32, 4, 3), ""),
    ("path",  (-48, -29, 96, 2), "Riverside path (pet walks)"),
    ("road",  (-48, 16, 96, 3), "Ekimae-dori"),
    ("plaza", (-10, 19, 20, 4), "Ekimae plaza (bus stop, taxis)"),
    ("arcade",(-31, 8, 56, 3), "Shotengai (pedestrians)"),
    ("road",  (-48, -2, 96, 3), "Naka-dori"),
    ("road",  (-48, -14, 96, 3), "Minami-dori"),
    ("road",  (-2, -29, 4, 45), ""),          # Chuo-dori, station -> bridge
    ("road",  (-34, -27, 3, 43), ""),         # west street
    ("road",  (25, -27, 3, 43), ""),          # east street
    ("park",  (-47, -21, 12, 6), "Park (pet walks)"),
    ("park",  (30, -27, 17, 12), "Riverside park"),
    ("lot",   (12, -11, 10, 6), "Supermarket parking"),
    ("lot",   (29, -11, 3, 7), ""),
    ("field", (-19, -19, 14, 4), "School field"),
    ("hill",  (12, 19, 36, 10), ""),
    ("path",  (14, 19, 34, 2), ""),
]

# No, name, w, h, x0, y0, enterable, category
B = [
 ("4","Station",14,6,-7,23,False,"civic"),
 ("17","Koban",4,4,10,19,False,"civic"),
 ("12c","High School",11,7,14,21,False,"civic"),
 ("12b","Junior High",11,7,29,21,False,"civic"),
 ("2i","House",5,5,-17,19,False,"house"),
 ("11","Library",10,6,-31,19,True,"civic"),
 ("23","City Hall",12,7,-47,19,True,"civic"),
 # shotengai, west -> east of Chuo-dori
 ("13","Flower Shop",4,5,-24,11,True,"shotengai"),
 ("24","Cake Shop",4,5,-20,11,True,"shotengai"),
 ("20","Bakery",4,5,-16,11,True,"shotengai"),
 ("25","Coffee Shop",4,5,-12,11,True,"shotengai"),
 ("14","Restaurant",6,5,-8,11,True,"shotengai"),
 ("21","Butcher",4,5,2,11,True,"shotengai"),
 ("22","Greengrocer",4,5,6,11,True,"shotengai"),
 ("16","Drugstore",8,5,10,11,True,"shop"),
 # Naka-dori north side
 ("3","Konbini",7,5,-29,1,True,"shop"),
 ("2j","House",5,5,-22,1,False,"house"),
 ("8","Post Office",7,5,-12,1,True,"civic"),
 ("27b","Mode Board",2,2,2,1,True,"civic"),   # second ModeSelectPoint board, town centre crossing
 ("5","Daiso",8,5,4,1,True,"shop"),
 ("2k","House",5,5,15,1,False,"house"),
 ("6","Hospital",12,8,30,1,True,"civic"),
 ("10","Pharmacy",4,4,43,1,True,"shop"),
 # Minami-dori north side
 ("2b","House",5,5,-47,-11,False,"house"),
 ("2c","House",5,5,-41,-11,False,"house"),
 ("2d","House",5,5,-31,-11,False,"house"),
 ("15","Laundromat",4,5,-24,-11,True,"shop"),
 ("2h","House",5,5,-19,-11,False,"house"),
 ("1","Supermarket",8,6,4,-11,True,"shop"),
 ("18","Home Center",12,7,32,-11,True,"shop"),
 # riverside
 ("2e","House",5,5,-47,-27,False,"house"),
 ("2f","House",5,5,-41,-27,False,"house"),
 ("2","Player House",5,5,-31,-27,True,"house"),
 ("19","Trash Point",3,2,-25,-27,True,"trash"),
 ("27","Mode Board",2,2,-22,-27,True,"civic"),   # ModeSelectPoint board, next to home
 ("12a","Elementary School",14,8,-19,-27,False,"civic"),
 ("26","Dagashiya",5,5,3,-27,True,"shop"),
 ("2g","House",5,5,10,-27,False,"house"),
 ("19b","Trash Point",3,2,17,-27,True,"trash"),
]
# NavTarget / ErrandSpot id per building (the ids errand steps use). Buildings with an interior scene
# (a Door) only get a NavTarget, so E isn't shared between the door and an errand spot.
IDS = {"4":"Station","17":"Koban","12c":"HighSchool","12b":"JuniorHigh","3":"Konbini","11":"Library",
       "23":"CityHall","13":"FlowerShop","24":"CakeShop","20":"Bakery","25":"Cafe","14":"Restaurant",
       "21":"Butcher","22":"Greengrocer","16":"Drugstore","8":"PostOffice","5":"Daiso","6":"Hospital",
       "10":"Pharmacy","15":"Laundry","1":"Supermarket","18":"HomeCenter","2":"Home","19":"TrashArea",
       "19b":"TrashAreaEast","12a":"SchoolGate","26":"Dagashiya","27":"ModeBoard","27b":"ModeBoard"}
# Name shown when the player stands at the spot (ErrandSpot Idle Label; English = localization key)
LABELS = {"Station":"Station","Koban":"Koban","HighSchool":"High School","JuniorHigh":"Junior High School",
          "Konbini":"Convenience Store","Library":"Library","CityHall":"City Hall","FlowerShop":"Flower Shop",
          "CakeShop":"Cake Shop","Bakery":"Bakery","Cafe":"Coffee Shop","Restaurant":"Restaurant","Butcher":"Butcher",
          "Greengrocer":"Greengrocer","Drugstore":"Drugstore","PostOffice":"Post Office","Daiso":"100-Yen Shop",
          "Hospital":"Hospital","Pharmacy":"Pharmacy","Laundry":"Laundromat","HomeCenter":"Home Center",
          "TrashArea":"Trash Collection Point","TrashAreaEast":"Trash Collection Point","SchoolGate":"Elementary School",
          "Dagashiya":"Candy Shop","ATM":"ATM","ParkWest":"Park","Bridge":"Bridge","ParkRiverside":"Riverside Park",
          "Mailbox":"Postbox","BusStop":"Bus Stop","ParkTree":"Tree","HillTree":"Tree","RiverBench":"Bench"}
HAS_INTERIOR = {"1","2","27","27b"}   # no ErrandSpot: their own script (Door / ModeSelectPoint) uses E
# Extra errand spots that aren't building doors: name, id, x, y (tile centre)
SPOTS = [("ATM","ATM",-6.5,0.5),("Park West","ParkWest",-41.5,-21.5),("Bridge","Bridge",-0.5,-27.5),
         ("Riverside Park","ParkRiverside",37.5,-27.5)]
# Spots for townsperson requests, listed after the bus stops so the T numbers above stay the same.
# Search spots (lost things) have no label on purpose: the player has to find them.
REQUEST_SPOTS = [("Park Tree","ParkTree",-45.5,-16.5),("River Bench","RiverBench",-44.5,-28.5),
                 ("Shotengai West End","ShotengaiWestEnd",-29.5,9.5),("Chuo-dori South","ChuoDoriSouth",0.5,4.5),
                 ("Chuo-dori North","ChuoDoriNorth",-1.5,13.5),("Hill Tree","HillTree",44.5,24.5),
                 ("School Field","SchoolField",-12.5,-17.5)]
# Road works (incident RoadWorks): one of these is closed at random. Tile rects (x, y = bottom-left tile, w, h).
# Put them where both sides are walls or water, so the player really has to take another way.
# Checked below: on a street, no door blocked, every door still reachable. Written to Town_Map_v2_roadworks.csv
# for Otsukai > Town > Place Road Works.
ROAD_WORKS = [("SchoolPath",-7,-29,1,2),        # riverside path between the elementary school and the river
              ("ShotengaiCrossing",-2,11,4,1),  # Chuo-dori between the restaurant and the butcher
              ("KobanCorner",13,16,1,3)]        # Ekimae-dori between the koban and the drugstore
# Loose dog (incident LooseDog): it appears at one of these (Unity x, y), then wanders and chases nearby.
# Checked below: walkable ground. Written to Town_Map_v2_dogspawns.csv for Otsukai > Town > Place Loose Dog.
DOG_SPAWNS = [("WestPark",-41.5,-18.5),        # west park, by Grandpa Kimura's bench
              ("MinamiDori",-10.5,-12.5),      # Minami-dori in front of the houses
              ("ShotengaiEntrance",-27.5,9.5)] # west entrance of the shotengai lane
props = [("Postbox",-9.5,20.5),("Postbox",-4.5,1.5),("Postbox",-34.5,-26.5),("Postbox",-25.5,11.5),
         ("Bus Stop",7.5,20.5),("Bus Stop",29.5,0.5)]

def tiles(r):
    x0,y0,w,h = r
    return {(x,y) for x in range(x0,x0+w) for y in range(y0,y0+h)}

# ---- checks
occupied = {}
for b in B:
    for t in tiles(b[4:6]+b[2:4] if False else (b[4],b[5],b[2],b[3])):
        assert W0 <= t[0] < W1 and H0 <= t[1] < H1, ("out of map", b[0])
        assert t not in occupied, ("overlap", b[0], occupied.get(t))
        occupied[t] = b[0]
kind_at = {}
for k,r,_ in ground:
    for t in tiles(r): kind_at[t] = k   # later entries win (bridge over river, roads over park)
for b in B:
    for t in tiles((b[4],b[5],b[2],b[3])):
        assert kind_at.get(t) not in ("road","arcade","plaza","path","river","rail"), ("building on road", b[0], t, kind_at.get(t))
WALK = ("road","arcade","plaza","path","bridge","lot","park","field","hill",None)
def door(b):
    cx = b[4] + b[2]/2
    return (math.floor(cx - 0.01), b[5]-1)
for b in B:
    d = door(b)
    assert kind_at.get(d) in ("road","arcade","plaza","path"), ("door not on a street", b[0], d, kind_at.get(d))
for n,x,y in props:
    assert (math.floor(x),math.floor(y)) not in occupied, ("prop inside building", n)

# ---- walking distance (BFS over everything that isn't a building, river or rail)
def walkable(t):
    return W0 <= t[0] < W1 and H0 <= t[1] < H1 and t not in occupied and kind_at.get(t) in WALK
def bfs(src):
    dist = {src:0}; q = collections.deque([src])
    while q:
        c = q.popleft()
        for dx,dy in ((1,0),(-1,0),(0,1),(0,-1)):
            n=(c[0]+dx,c[1]+dy)
            if n not in dist and walkable(n): dist[n]=dist[c]+1; q.append(n)
    return dist
home = next(b for b in B if b[0]=="2")
from_home = bfs(door(home))
dist = {b[0]: from_home.get(door(b)) for b in B}
assert all(v is not None for v in dist.values()), dist

# road works: on a street, not on a door, and the town stays connected while one is closed
def bfs_blocked(src, blocked):
    dist = {src:0}; q = collections.deque([src])
    while q:
        c = q.popleft()
        for dx,dy in ((1,0),(-1,0),(0,1),(0,-1)):
            n=(c[0]+dx,c[1]+dy)
            if n not in dist and n not in blocked and walkable(n): dist[n]=dist[c]+1; q.append(n)
    return dist
doors = {door(b) for b in B}
for rid,x0,y0,w_,h_ in ROAD_WORKS:
    blocked = tiles((x0,y0,w_,h_))
    for t in blocked:
        assert kind_at.get(t) in ("road","path","arcade"), ("road works off the street", rid, t, kind_at.get(t))
        assert t not in doors, ("road works on a door", rid, t)
    reach = bfs_blocked(door(home), blocked)
    assert all(d in reach for d in doors), ("road works cut a door off", rid)

for did,x,y in DOG_SPAWNS:
    assert walkable((math.floor(x),math.floor(y))), ("dog spawn not on walkable ground", did)

# ---- CSV
# Ground areas in tile coordinates (x, y = bottom-left tile), for Otsukai > Town > Paint Ground And Roads.
# Later rows paint over earlier ones.
with open(OUT+"/Town_Map_v2_ground.csv","w",newline="") as f:
    w = csv.writer(f)
    w.writerow(["Kind","X","Y","W","H","Label"])
    w.writerow(["ground",W0,H0,W1-W0,H1-H0,"Whole map (Ground tilemap)"])
    for k,(x0,y0,w_,h_),lab in ground:
        w.writerow([k,x0,y0,w_,h_,lab])
with open(OUT+"/Town_Map_v2_dogspawns.csv","w",newline="") as f:
    w = csv.writer(f)
    w.writerow(["Id","X","Y"])
    for r in DOG_SPAWNS: w.writerow(r)
with open(OUT+"/Town_Map_v2_roadworks.csv","w",newline="") as f:
    w = csv.writer(f)
    w.writerow(["Id","X","Y","W","H"])
    for r in ROAD_WORKS: w.writerow(r)
with open(OUT+"/Town_Map_v2.csv","w",newline="") as f:
    w = csv.writer(f)
    w.writerow(["No","Name","Size (tiles)","Enterable","Root X","Root Y","Door X","Door Y",
                "Walk From Home (tiles)","Target Id","Errand Spot","Label"])
    for b in B:
        d = door(b)
        tid = IDS.get(b[0], "")
        spot = "Yes" if tid and b[0] not in HAS_INTERIOR else "No"
        w.writerow([b[0],b[1],f"{b[2]}x{b[3]}","Yes" if b[6] else "No", b[4]+b[2]/2, b[5], d[0]+0.5, d[1]+0.5,
                    dist[b[0]], tid, spot, LABELS.get(tid, "") if spot == "Yes" else ""])
    # spots and mailboxes: size 0x0, root = the spot itself
    extra = SPOTS + [("Postbox","Mailbox",x,y) for n,x,y in props if n=="Postbox"]
    # Bus stops: decoration only (no Target Id, no errand spot), listed last so the T numbers above stay the same
    # The ekimae bus stop is also an errand spot (a library book left there)
    extra += [("Bus Stop","BusStop" if (x,y)==(7.5,20.5) else "",x,y) for n,x,y in props if n=="Bus Stop"]
    extra += REQUEST_SPOTS
    for i,(name,tid,x,y) in enumerate(extra, 1):
        t = (math.floor(x), math.floor(y))
        assert t not in occupied, ("spot inside a building", name)
        near = min(from_home.get((t[0]+dx,t[1]+dy), 10**9) for dx in (-1,0,1) for dy in (-1,0,1))
        assert near < 10**9, ("spot not reachable", name)
        w.writerow([f"T{i}",name,"0x0","No",x,y,x,y,near,tid,"Yes" if tid else "No",LABELS.get(tid,"")])

# ---- picture
col = {"rail":"#7d7068","river":"#7fb2dc","bridge":"#a9845c","path":"#e2cfa9","road":"#b9b5ad","plaza":"#d9cfc3",
       "arcade":"#e3b98d","park":"#6fa65c","lot":"#a3a3a3","field":"#dcc08e","hill":"#9cc583"}
bc = {"house":"#f1c46d","shop":"#e8896a","shotengai":"#e7a1c4","civic":"#91aee0","trash":"#4f7d4f"}
fig, ax = plt.subplots(figsize=(19.2,11.2), dpi=100)
ax.add_patch(Rectangle((W0,H0),96,64,color="#97c46d",zorder=0))
for k,(x0,y0,w_,h_),lab in ground:
    ax.add_patch(Rectangle((x0,y0),w_,h_,color=col[k],zorder=1))
    if lab: ax.text(x0+w_/2,y0+h_/2,lab,ha="center",va="center",fontsize=7,color="#3a3a3a",zorder=2)
for x in range(W0,W1+1): ax.plot([x,x],[H0,H1],color="#00000014",lw=0.4,zorder=2)
for y in range(H0,H1+1): ax.plot([W0,W1],[y,y],color="#00000014",lw=0.4,zorder=2)
for b in B:
    no,name,w_,h_,x0,y0,ent,cat = b
    ax.add_patch(Rectangle((x0,y0),w_,h_,facecolor=bc[cat],edgecolor="#333",lw=1.4,zorder=3))
    ax.text(x0+w_/2,y0+h_/2+0.4,no,ha="center",va="center",fontsize=8,fontweight="bold",zorder=4)
    if w_>=5: ax.text(x0+w_/2,y0+h_/2-0.9,name,ha="center",va="center",fontsize=6.5,zorder=4)
    d=door(b); ax.add_patch(Rectangle((x0+w_/2-0.75,y0-0.25),1.5,0.5,color="#6b4423" if ent else "#9a9a9a",zorder=4))
    if ent and no!="2":
        ax.text(x0+w_/2,y0+h_+0.45,f"{dist[no]}",ha="center",va="center",fontsize=6,color="#1d4f91",zorder=4)
for n,x,y in props:
    ax.add_patch(Rectangle((x-0.5,y-0.5),1,1,color="#d64545" if n=="Postbox" else "#2f6db5",ec="#333",lw=0.6,zorder=5))
for did,x,y in DOG_SPAWNS:
    ax.add_patch(Circle((x,y),0.6,facecolor="#8a5a2b",edgecolor="#333",lw=0.6,zorder=5))
for rid,x0,y0,w_,h_ in ROAD_WORKS:
    ax.add_patch(Rectangle((x0,y0),w_,h_,facecolor="#f39c34",edgecolor="#333",hatch="///",lw=0.6,zorder=5))
ax.set_xlim(W0,W1); ax.set_ylim(H0,H1); ax.set_aspect("equal")
ax.set_xticks(range(W0,W1+1,8)); ax.set_yticks(range(H0,H1+1,8)); ax.tick_params(labelsize=7)
ax.set_title("Otsukai town v2 · 96x64 tiles · blue numbers = walking distance from the player's door (tiles)",fontsize=10,loc="left")
import matplotlib.patches as mp
handles=[mp.Patch(color=c,label=l) for l,c in [("House","#f1c46d"),("Shop","#e8896a"),("Shotengai","#e7a1c4"),("Public","#91aee0"),("Trash point","#4f7d4f"),("Postbox","#d64545"),("Bus stop","#2f6db5"),("Door (enter)","#6b4423"),("Door (decor)","#9a9a9a"),("Road works (one at a time)","#f39c34"),("Loose dog spawn","#8a5a2b")]]
ax.legend(handles=handles,loc="upper left",bbox_to_anchor=(1.01,1),fontsize=8,frameon=False)
plt.tight_layout(); plt.savefig(OUT+"/Town_Map_v2.png")
for b in sorted(B,key=lambda b: dist[b[0]]):
    if b[6] or b[0] in ("12a","4"): print(f"{b[0]:>4} {b[1]:<13} {dist[b[0]]:>3} tile  ~{dist[b[0]]/5:4.1f}s @speed5")

routes = [
 ("1 Return library book", ["2","11","2"]),
 ("2 Buy flowers", ["2","13","2"]),
 ("3 Print at konbini", ["2","3","2"]),
 ("4 Laundromat", ["2","15","2"]),
 ("5 Send parcel at post office", ["2","8","2"]),
 ("6 Parent to hospital + pharmacy", ["2","6","10","2"]),
 ("7 Pay bill at konbini", ["2","3","2"]),
 ("8 Take out trash", ["2","19","2"]),
 ("9 ATM, then fertilizer", ["2","8","18","2"]),
 ("10 Mom's favourite bread", ["2","20","2"]),
 ("11 Buy meat", ["2","21","2"]),
 ("12 Withdraw cash", ["2","8","2"]),
 ("13 Daiso", ["2","5","2"]),
 ("14 Dog walk (loop)", ["2","19b","2"]),
 ("15 Sister to dagashiya", ["2","26","2"]),
 ("16 Sister to school", ["2","12a","2"]),
 ("17 Dad to city hall", ["2","23","2"]),
 ("Shotengai shopping: bread+meat+veg", ["2","20","21","22","2"]),
]
byno = {b[0]:b for b in B}
cache = {}
def leg(a,b):
    if a not in cache: cache[a]=bfs(door(byno[a]))
    return cache[a][door(byno[b])]
print()
for name, stops in routes:
    d = sum(leg(stops[i],stops[i+1]) for i in range(len(stops)-1))
    print(f"{name:<40} {d:>4} tile ~{d/5:5.1f}s")
