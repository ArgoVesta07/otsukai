import csv, collections, math, random, sys
import matplotlib; matplotlib.use("Agg")
import matplotlib.pyplot as plt
from matplotlib.patches import Rectangle, Circle

OUT = sys.argv[1]
W0, W1, H0, H1 = -56, 56, -36, 36

# (x0, y0, w, h) in tiles; y0 = bottom
ground = [  # kind, rect, label   (v3: inspired by Takahashi, Okayama; river south, castle hill north-east)
    ("river", (-56, -36, 112, 3), "Takahashi River"),
    ("bridge",(-3, -36, 6, 3), ""),   # the 4-wide Chuo-dori plus a sidewalk each side
    ("path",  (-56, -33, 112, 2), "Riverside path (pet walks)"),
    ("road",  (-56, -31, 112, 3), "Route 180"),
    ("park",  (-23, -28, 21, 6), "Riverside park (hanami)"),   # v5: swapped with the elementary school
    ("field", (-20, -27, 15, 3), "Hanami park dirt square"),
    ("field", (43, -28, 5, 6), "School field (fenced, gate on Route 180)"),
    ("yard",  (48, -28, 8, 6), "Farm house garden"),
    ("path",  (49, -28, 2, 3), "Farm house: dirt path from the street through the fence gap to the door"),
    ("yard",  (17, -24, 4, 3), "Raised lawn behind the east trash point (stone wall, stairs up)"),
    ("road",  (-56, -21, 112, 3), "Minami-dori"),
    ("park",  (-55, -18, 12, 5), "Park (pet walks)"),
    ("lot",   (12, -18, 10, 6), "Supermarket parking"),
    ("paved", (29, -18, 23, 6), "Home center forecourt: the paved ring round both parkings"),
    ("lot",   (44, -18, 8, 6), "Home center parking (east of the store): open onto both streets, bays along both, the aisle between"),
    ("paved", (52, -18, 4, 1), "Sidewalk row in front of the house next to the home center"),
    ("road",  (-56, -12, 112, 3), "Naka-dori"),
    ("rail",  (-56, -3, 112, 3), "JR line"),
    ("arcade",(-39, 1, 65, 4), "Sakaemachi shotengai (pedestrians)"),
    ("road",  (-56, 9, 85, 3), "Kita-dori"),   # ends at the east street: east of it the school block is one piece like the town picture
    # Kurashiki-style canal blocks (2026-12-18): granite paving round machiya and kura, a stone footbridge over the canal
    ("oldstone", (-39, 12, 37, 8), "Canal quarter west"), ("oldstone", (2, 12, 24, 8), "Canal quarter east"),
    ("hill",  (30, 12, 26, 24), "Castle hill (Gagyu-san)"),
    ("river", (-56, 20, 82, 2), "Koya canal (willows)"),   # ends at the east street, below the castle hill
    ("footbridge", (-26, 20, 3, 2), "Stone footbridge"),   # walkable: the bridge sprite (G108b) lies over the water
    ("path",  (-56, 22, 82, 2), ""),
    ("road",  (-56, 24, 86, 3), "Samurai street (Ishibiya-cho)"),
    ("sidewalk",(-56, 27, 86, 1), "Samurai street north sidewalk"),   # a full tile of the sidewalk slabs: buildings stand behind it, like the town picture
    ("forest",(30, 20, 26, 16), "Castle hill forest (steep, not walkable)"),
    # castle path = the G77 kit path cells (HILL_PATH in Design/art/north_props.py): east from the street end, up by
    # the stone lantern, east along the top of the cliff, up to the castle gate
    ("path",  (30, 24, 8, 2), "Castle path (stairs)"),   # = the dirt path of Oput's G80 ground picture
    ("path",  (36, 26, 2, 2), ""),
    ("path",  (36, 28, 14, 2), ""),
    # ---- v4: no plain grass left
    ("hedge", (-56, 0, 112, 1), ""),                     # hedge / fence along both sides of the railway
    ("hedge", (-56, -4, 112, 1), ""),
    ("platform", (2, -5, 12, 2), "Station platform"),   # behind the station (G124 floor, ramp at the west end); not walkable
    ("farm",  (-56, 1, 14, 8), "Vegetable fields"),
    ("field", (29, 1, 27, 11), "High school ground (baseball), up to the school buildings"),   # all dirt, like a Japanese school ground
    # High school block, laid out for the game's tiles (Oput's v2 sketch, Design/art/in/ref_crops/school_ref_v2.jpg, as
    # the idea): slab paving from the gate along the west wall (bike parking, guard booth) and along the building
    # fronts; grass (G85 edge where it meets the dirt) under the railway fence and its trees, round a garden island,
    # by the west wall north of the gate, under the east trees and behind the buildings
    ("schoolpave", (29, 3, 4, 9), "High school paving by the west wall (gate, booth, bikes)"),
    ("schoolpave", (33, 10, 21, 3), "High school paving along the building fronts"),   # up under the fronts: no dirt between paving and doors
    ("yard",  (29, 1, 27, 2), "High school grass by the railway fence"),
    ("yard",  (33, 3, 9, 7), "High school lawn: garden, booth side and the paving's south side down to the railway grass"),
    ("yard",  (55, 12, 1, 8), "High school grass strip east of the junior high"),
    ("yard",  (29, 12, 2, 8), "High school grass by the west wall (north)"),
    ("yard",  (54, 3, 2, 9), "High school grass by the east trees"),
    ("yard",  (29, 19, 27, 1), "High school grass behind the buildings"),
    # north block like the Gemini town (2026-12-16): woods behind the samurai houses, a walled temple yard with its
    # graveyard, a farm lane north from Chuo-dori and rice paddies behind the east samurai houses
    # Measured on the picture (Design/art/in/town_target_day.jpg is the whole 112x72 map, ~17.9 x 18.5 px a tile;
    # near the street picture y + 0.8 = map y, the map top stays the top).
    ("forest",(-56, 33, 34, 3), "Woods behind the samurai houses (solid)"),
    # courtyard sand: wide at the street gate, narrowing to the back gate (Oput's sketch, 2026-12-16)
    ("path",  (-42, 28, 5, 2), "Samurai courtyard (sand, gates front and back)"),
    ("path",  (-41, 30, 3, 1), "Samurai courtyard (sand, gates front and back)"),
    ("path",  (-41, 31, 2, 2), "Samurai courtyard (sand, gates front and back)"),
    ("yard",  (-22, 28, 2, 5), "Temple garden strip"),
    ("paved", (-20, 28, 12, 5), "Temple yard"),
    ("paved", (-22, 33, 15, 2), "Temple graveyard"),
    ("forest",(-22, 35, 15, 1), "Woods behind the temple"),
    ("forest",(-7, 33, 6, 3), "Bamboo grove behind the tea house (solid)"),
    ("path",  (-1, 28, 3, 8), "Farm lane"),
    ("bamboo",(3, 28, 1, 8), "Bamboo along the farm lane"),
    ("path",  (16, 33, 2, 3), "Paddy lane"),
    ("forest",(25, 28, 5, 5), "Bamboo grove (solid)"),
    ("garden",(-29, -23, 3, 2), "Home garden"),
    ("road",  (-42, -31, 3, 58), ""),         # west street, Route 180 -> samurai street (crosses the railway)
    ("road",  (-2, -33, 4, 60), ""),          # Chuo-dori, bridge -> samurai street (crosses the railway)
    ("road",  (26, -31, 3, 58), ""),          # east street (crosses the railway)
]

# No, name, w, h, x0, y0, enterable, category
B = [
 # Route 180, north side (doors on Route 180)
 ("2e","House",5,3,-55,-27,False,"house"),   # behind the sidewalk row; trees behind
 ("2f","House",5,3,-49,-27,False,"house"),
 ("2","Player House",5,5,-37,-28,True,"house"),
 ("19","Trash Point",3,2,-31,-28,True,"trash"),
 ("27","Mode Board",2,2,-27,-28,True,"civic"),   # ModeSelectPoint board, next to home
 ("12a","Elementary School",13,4,30,-27,False,"civic"),   # x 29 stays the west sidewalk   # behind the sidewalk row
 ("38","Farm House",4,2,48,-25,False,"house"),   # its back row stays free for the fence           # back of its garden, right of the school field
 ("26","Dagashiya",5,5,4,-28,True,"shop"),
 ("2g","House",5,5,11,-28,False,"house"),
 ("19b","Trash Point",3,2,18,-28,True,"trash"),
 # Minami-dori, north side
 ("2b","House",5,5,-37,-18,False,"house"),
 ("15","Laundromat",4,5,-31,-18,True,"shop"),
 ("2c","House",5,5,-26,-18,False,"house"),
 ("2d","House",5,5,-20,-18,False,"house"),
 ("2h","House",5,5,-14,-18,False,"house"),
 ("1","Supermarket",8,6,4,-18,True,"shop"),
 ("18","Home Center",12,4,30,-17,True,"shop"),           # its parking on the east side
 # Naka-dori, north side (home side of the railway)
 ("2l","House",5,2,-55,-8,False,"house"),
 ("2m","House",5,2,-49,-8,False,"house"),
 ("3","Konbini",7,5,-37,-9,True,"shop"),
 ("2j","House",5,5,-29,-9,False,"house"),
 ("8","Post Office",7,5,-22,-9,True,"civic"),
 ("2k","House",5,5,-13,-9,False,"house"),
 ("27b","Mode Board",2,2,-6,-6,True,"civic"),   # second ModeSelectPoint board, by the Chuo-dori crossing
 ("4","Station",10,4,4,-9,False,"civic"),   # 4 deep since the platform (2026-12-19)       # station + library complex on the railway (like Bitchu-Takahashi)
 ("11","Library",8,6,14,-9,True,"civic"),
 ("5","Daiso",8,4,30,-8,True,"shop"),   # behind the sidewalk row, like the north block
 ("6","Hospital",11,4,39,-8,True,"civic"),
 ("10","Pharmacy",5,4,51,-8,True,"shop"),   # the pharmacy by the hospital door side, as in Japan
 # Sakaemachi shotengai (doors on the arcade lane)
 ("13","Flower Shop",4,4,-38,5,True,"shotengai"),   # shotengai shops: lot 1 tile back (2026-12-18), art another half tile (transparent foot)
 ("24","Cake Shop",4,4,-34,5,True,"shotengai"),
 ("20","Bakery",5,4,-30,5,True,"shotengai"),   # 5x5 since 2026-12-16 (Gemini art)
 ("25","Coffee Shop",4,4,-25,5,True,"shotengai"),
 ("14","Restaurant",6,4,-21,5,True,"shotengai"),
 ("21","Butcher",4,4,4,5,True,"shotengai"),
 ("22","Greengrocer",4,4,8,5,True,"shotengai"),
 ("16","Drugstore",6,4,12,5,True,"shop"),   # 6 wide since the G113 art (2026-12-18)
 # Kita-dori, north side
 ("23","City Hall",11,6,-55,13,True,"civic"),   # behind the sidewalk row
 ("2i","Machiya",5,3,-39,13,False,"house"),
 ("17","Koban",4,3,-7,13,False,"civic"),
 ("2n","Machiya",5,3,4,13,False,"house"),
 ("2o","Kura",4,3,15,13,False,"house"),
 ("12c","High School",11,7,31,12,False,"civic"),
 ("12b","Junior High",11,7,44,12,False,"civic"),
 # Samurai street (Ishibiya-cho) and the castle
 ("2p","Samurai House",6,5,-55,28,False,"house"),
 ("2q","Samurai House",6,5,-48,28,False,"house"),
 ("2r","Samurai House",6,5,-37,28,False,"house"),
 ("2s","Samurai House",6,5,-30,28,False,"house"),
 ("29","Raikyu-ji Temple",6,3,-17,30,False,"civic"),   # main hall behind the gate, graveyard behind and beside it
 ("2t","Samurai House",6,5,5,28,False,"house"),
 ("2u","Samurai House",6,5,12,28,False,"house"),
 ("28","Castle",8,6,45,30,False,"civic"),       # Bitchu-Matsuyama style castle on the hill: errand goal
 # ---- v4 fill: more houses and small shops so the town doesn't look empty (decor, not enterable)
 ("2v","Machiya Shop",5,3,-19,13,False,"shop"),   # Kita-dori, canal quarter
 ("30","Izakaya",5,3,20,13,False,"shop"),         # Kita-dori east, a machiya
 ("31","Bookstore",4,4,-14,5,False,"shotengai"),  # shotengai west, after the restaurant
 ("32","Ramen Shop",4,4,-10,5,False,"shotengai"),
 ("33","Barber",4,4,-6,5,False,"shotengai"),
 ("34","Tea Shop",4,4,22,5,False,"shotengai"),    # shotengai east, after the drugstore
 ("35","Bike Shop",4,5,22,-9,False,"shop"),       # Naka-dori, next to the library
 ("2w","House",4,5,-9,-18,False,"house"),         # Minami-dori
 ("2x","House",4,5,22,-18,False,"house"),
 ("2y","House",4,4,52,-17,False,"house"),
 ("36","Shrine",5,5,21,-28,False,"civic"),        # small Inari shrine on Route 180
 ("37","Tea House",6,5,-7,28,False,"shop"),       # samurai street, by the Chuo-dori end
 ("2z","Samurai House",6,5,19,28,False,"house"),
 ("39","Kissaten",4,3,10,13,False,"shop"),   # canal quarter east: an old coffee house in a storehouse
 ("40","Kura",4,3,-33,13,False,"house"),
 ("42","Kura",5,3,-13,13,False,"house"),
]
# Decoration (placed like the trees by Place Trees, with a solid foot): kind, x, y (tile centre)
DECOR = [("VendingMachine",2.5,-5.5),("VendingBlue",29.5,-5.5),
         ("VendingMachine",-29.5,-5.5),("VendingTea",-38.5,5.5),
         ("BikeRack",-38.5,-5.5)]   # the station corner bike rack gave way to the pine (2026-12-19)   # taxis taken out for now (Oput, 2026-12-18)
# West park (G104 kit): picket fence round it with a gap at the front, a tree in each corner, two benches at the back
# and two tables in the middle; the Park West errand spot (-49.5, -15.5) stays clear. Foot rows: front -17, back -13.
DECOR += [("ParkFence",x,-16.5) for x in (-54.0,-52.0,-47.0,-45.0)] + [("ParkFence",x,-12.5) for x in (-54.0,-52.0,-50.0,-48.0,-46.0,-45.0)]
DECOR += [("ParkFenceSide",x,y) for x in (-55.0,-44.0) for y in (-16.5,-15.0,-13.5)] + [("ParkFencePost",x,-16.5) for x in (-51.0,-48.0)]
DECOR += [("Tree",-53.4,-14.4),("Tree",-45.6,-14.4),("ForestTree",-54.0,-16.3),("ForestTree",-45.0,-16.3),
          ("ParkBench",-51.3,-14.2),("ParkBench",-47.7,-14.2),("ParkTable",-52.2,-15.8),("ParkTable",-46.8,-15.8)]
# West farm (G103 ploughed field): wooden fence along the railway side
DECOR += [("FarmFence",x,1.5) for x in (-55.0,-53.0,-51.0,-49.0,-47.0,-45.0)]
# West houses: trees behind and between them (the houses stand behind the sidewalk row)
DECOR += [("Tree",-55.2,-5.5),("SmallTree",-50.0,-5.6),("Tree",-44.6,-5.5),
          ("Tree",-55.2,-22.6),("Tree",-52.4,-22.3),("SmallTree",-49.9,-23.0),("Tree",-47.3,-22.4),("Tree",-44.6,-22.7)]
# West city hall: bushes in the left strip
DECOR += [("Bush",-55.5,13.6)]
DECOR += [("FenceMesh", x, 1.5) for x in range(31, 57, 4)]   # low mesh fence along the railway side of the high school ground, like the town picture (was a tall ball net)
# High school block, measured from the town picture (Design/art/in/ref_crops/east_column.jpg): mesh fence along the
# top under the castle hill woods (the last piece runs past the map edge like in the picture), a column of round trees
# on the west side, round trees along the railway net and up the east side, a small tree between the two buildings.
DECOR += [("FenceMesh", x, 19.75) for x in range(32, 57, 4)]
_SCHOOL_TREES = [(35.0, 7.5), (41.0, 7.5),   # the two ends of the garden island
                 (34.9, 2.8), (36.8, 2.8), (38.7, 2.8), (55.0, 2.8),
                 (55.2, 5.2), (55.2, 7.0), (55.2, 8.8), (55.2, 10.7), (55.5, 13.4), (55.6, 18.1)]
DECOR += [(("ForestTree", "ForestTree2", "ForestTree3")[i % 3], x, y) for i, (x, y) in enumerate(_SCHOOL_TREES)]
DECOR += [("SmallTree", 43.0, 18.1)] + [("Cypress", 30.15, y) for y in (13.0, 15.0, 17.0)]   # narrow trees between the west wall and the high school
# School kits G83/G84/G88 (Oput's sheets): main gate in the west wall where Kita-dori ends, guard booth inside it and
# the bike parking in the corner, a garden island (planter, flower boxes, bench) south of the front paving, the diamond
# on the east half with the curved backstop behind home plate, a spectator bench, dugout on the third-base side, a tool shed.
DECOR += [("SchoolWallSideS", 29.4, 1.5), ("SchoolGateS", 29.62, 8.8), ("SchoolGateN", 29.62, 12.1), ("SchoolWallSideN", 29.4, 12.5),
          ("GuardBooth", 32.0, 7.7), ("BikeShelter", 30.4, 3.6), ("BikeRackBikes", 32.3, 3.6),
          ("PlanterTree", 38.0, 7.3), ("FlowerBox", 35.3, 5.5), ("FlowerBox", 40.7, 5.5), ("BenchSchool", 38.0, 5.1),
          ("SchoolDiamond", 49.0, 4.7), ("BackstopCurve", 49.0, 2.9), ("BenchFlat", 44.2, 2.9),
          ("SchoolBenchSide", 44.3, 6.4), ("SchoolBenchSide", 44.3, 7.6), ("BatRack", 44.3, 8.9), ("BallCart", 43.4, 6.2),
          ("SchoolShed", 41.5, 2.7), ("DrinkFountain", 42.9, 12.2)]   # dugout on the third-base side; tap where the two buildings part
# ---- North block, positions measured on the town picture (see the ground list). y = tile centre = root + 0.5.
def _steps(a, b, n):
    # roots from a, n apart, the last one pulled back so the piece ends at b
    out, v = [], a
    while v < b - 0.01: v = min(v, b - n); out.append(round(v, 2)); v += n
    return out
def _wall_run(x0, x1, y, seg="PlasterWall", ends=True):
    # horizontal wall from x0 to x1: 4-tile segments, end posts on both sides
    e = 1 if ends else 0
    run = [(seg, x + 2.0, y) for x in _steps(x0 + e, x1 - e, 4)]
    return ([(seg + "EndL", x0 + 0.5, y), ] if ends else []) + run + ([(seg + "EndR", x1 - 0.5, y)] if ends else [])
def _run(seg, x0, x1, root):
    # G72 wall from x0 to x1 (side cap lines, whole tiles): 4-tile pieces, then a shorter cut of the same piece
    out, x = [], x0
    while x1 - x >= 4: out.append((seg, x + 2.0, root + 0.5)); x += 4
    if x1 - x > 0.01: r = math.ceil(x1 - x - 0.01); out.append(("%s%d" % (seg, r), x + r / 2, root + 0.5))
    return out
def _side(seg, x, y0, y1):
    # side wall seen from above (its tiled cap) between root y0 and y1: 2-tile pieces, then 1-tile ones, the last one
    # pulled back to end at y1 (roots on a 1/8 tile grid so the tile rows line up)
    out, v = [], y0
    while v < y1 - 0.01:
        n = 2 if y1 - v >= 2 else 1; v = min(v, y1 - n)
        out.append((seg if n == 2 else seg + "1", x, round(v, 3) + 0.5)); v += n
    return out
_C = lambda k, x, root: (k, x, root - 0.02 + 0.5)   # wall corner on the cap line, just in front of the straight pieces
_GR = lambda i: "Grave%d" % (1 + (i * 3) % 4)
# west samurai houses: one plaster wall right behind the roofs, a sand courtyard with a gate on the street and one in
# the wall, garden pines in the 1-tile gaps
DECOR += _wall_run(-56, -22, 33.25)[:-1] + [("SamuraiGate", -40.0, 33.2), ("SamuraiGate", -40.0, 28.45)]
DECOR += [("Matsu", x, 32.9) for x in (-55.4, -48.5, -30.5)] + [("Bush", -38.2, 31.9)]
# short front walls (G72) close the gaps between the houses, at the map edge and beside the courtyard gate (roots
# just behind the houses, so the house corners cover their ends), a stone lantern in front of the wall right of the
# gate; a walled garden right of the last house with three small trees
DECOR += [("PlasterWallShort", x, 28.55) for x in (-55.5, -48.5, -41.5, -38.4, -37.6, -30.5, -23.5)] + [("TempleLantern", -38.3, 28.5)]
DECOR += [_C("PlasterWallCornerBR", -22, 32.75), _C("PlasterWallCornerFR", -22, 28)] + _side("PlasterWallSide", -22, 29.25, 32.75)
DECOR += [("SmallTree", -23.15, y) for y in (29.4, 30.7, 32.0)]
# temple: walled yard, gate on the street with komainu on the sidewalk, hall behind the gate, graves behind and
# beside the hall, a small shrine at the back, a garden strip with two trees on the west side
# G72 wall: lower yard x -20..-8 from the sidewalk (gate gap) to y 33, graveyard x -22..-7 from 33 to the back at 35;
# the strip x -22..-20 lies outside, between the yard and the samurai garden
# the two inner steps at y 33 are thin caps (like the picture), the side caps run past them
DECOR += [_C("TempleWallCornerBL", -22, 35), _C("TempleWallCornerBR", -7, 35), _C("TempleWallCornerFL", -20, 28),
          _C("TempleWallCornerFR", -8, 28), ("TempleWallCap2", -21.0, 34.0), ("TempleWallCap1", -7.5, 34.0)]
DECOR += _run("TempleWall", -22, -7, 35) + _run("TempleWall", -20, -15, 28) + _run("TempleWall", -13, -8, 28)
DECOR += _side("TempleWallSide", -22, 34, 35) + _side("TempleWallSide", -20, 29, 34) + _side("TempleWallSide", -8, 29, 34) + _side("TempleWallSide", -7, 34, 35)
DECOR += [("TempleGate", -14.1, 28.45), ("KomainuL", -17.5, 28.0), ("KomainuR", -11.6, 28.0), ("TempleShrine", -18.8, 33.7)]
DECOR += [(_GR(i), round(-16.8 + 0.95 * i, 2), 34.35) for i in range(10)] + [(_GR(3), -21.2, 34.35)]
DECOR += [(_GR(i + 2), round(-16.3 + 0.95 * i, 2), 33.45) for i in range(9)] + [(_GR(1), -21.0, 33.45)]
DECOR += [(_GR(i + j), x, y) for i, x in enumerate((-19.4, -18.5)) for j, y in enumerate((31.9, 30.9, 29.7))]
DECOR += [(_GR(i + j + 1), x, y) for i, x in enumerate((-10.3, -9.3)) for j, y in enumerate((32.1, 30.6, 29.3))]
DECOR += [("SmallTree", -21.0, 29.8), ("Bush", -7.45, 31.9), ("Bush", -7.45, 29.2)]
# east samurai houses: plaster wall with a gate where the paddy lane meets it, round trees in the gaps, paddies
# (flat, drawn on the ground) behind the wall: two rows split by the lane
DECOR += _wall_run(5, 25, 33.3) + [("SamuraiGate", 16.8, 33.2)]
DECOR += [("SmallTree", 4.4, 33.4), ("SmallTree", 11.5, 33.2), ("SmallTree", 18.5, 33.2), ("Bush", 11.5, 31.0), ("Bush", 2.5, 33.0)]
PADDIES = {"PaddyL": (11.4, 1.8), "PaddyS": (4.7, 1.8), "PaddyM": (6.3, 1.8), "PaddyR": (10.5, 1.8), "PaddyRT": (10.5, 1.8)}   # w, h (tiles), G78 kit
# like the town picture: a long paddy each side of the lane right behind the wall, the next row cut by the map's top edge
DECOR += [("PaddyL", 10.1, 34.2), ("PaddyS", 6.75, 36.2), ("PaddyM", 12.65, 36.2), ("PaddyR", 23.25, 34.2), ("PaddyRT", 23.25, 36.2)]
# canal bridges (G71, flat on the ground) where the west street and Chuo-dori cross the Koya canal (y 20-22)
DECOR += [("CanalBridge3", -40.5, 20.2), ("CanalBridge4", 0.0, 20.2)]
# benches on the canal path, in the gaps between the cherry trees and clear of the lamps, facing the canal (south, so
# their front shows)
DECOR += [("BenchFront", x, 23.15) for x in (-51.1, -46.0, -31.0, -21.0, -16.0, -11.05, 9.0, 13.7)]   # -26 moved: the footbridge lands there
# Canal quarter (Kurashiki style): willows on the south bank behind the houses, the stone footbridge from the square to
# the canal path with lanterns at both ends, stone steps down to the water on the path side and a tourist boat; in the
# square a rickshaw, benches and potted pines; barrels and a sign by the shops; pines in the gaps between the houses
DECOR += [("Willow" if i % 2 else "Willow2", x, 19.3) for i, x in enumerate((-38.0, -34.5, -30.5, -16.5, -12.5, -8.5, -4.0, 4.0, 8.0, 12.0, 16.0, 20.0, 24.0))]
DECOR += [("CanalBridgeStone", -24.5, 18.6), ("CanalLantern", -27.4, 18.8), ("CanalLantern", -21.6, 18.8),
          ("CanalSteps", -30.0, 21.5), ("Kawabune", -20.5, 20.6),
          ("Rickshaw", -22.5, 14.8), ("Barrels", -20.5, 14.0), ("OldBench", -27.5, 16.5), ("OldBench", -21.5, 16.5),
          ("ShopSign", -13.5, 13.6)]
# Shotengai (2026-12-18): side-view gates over the brick lane at its four entrances (west street, both sides of
# Chuo-dori, east street; mirrored on the east side of each stretch), a front gate over the passage from Kita-dori
# (between the drugstore and the tea shop), banner lamps and planters along the rail side of the lane, nobori flags
# between the shop doors, parked bicycles, a jihanki corner by Chuo-dori and a gachapon in the passage
DECOR += [("ShotengaiGateSide", -38.5, 1.5), ("ShotengaiGateSideR", -3.5, 1.5), ("ShotengaiGateSide", 2.5, 1.5),
          ("ShotengaiGateSideR", 24.5, 1.5), ("ShotengaiGate", 20.0, 4.5)]   # front gate where the passage meets the lane
# glass roof over the lane (G117), lifted 3.2 tiles like Oput set the west one by hand (root y 4.2; that row keeps its
# old key so his object is not placed twice); the link closes the gap over Chuo-dori
DECOR += [("ArcadeRoofWest", -21, 1.5), ("ArcadeRoofEast", 13.5, 4.7), ("ArcadeRoofLink", -0.3, 4.7)]
# roof posts between the banner lamps (clear of lamps, planters and bikes) and at the roof ends, on both sides of the
# lane: the front edge (rail side) and the shop side, there only where no door, nobori or menu board stands
ARCADE_POSTS = (-37.4, -33, -27, -21, -15, -9, -4.2, 3.2, 8, 14, 19.5, 23.8)   # roof ends + halfway between the lamps
_shop_doors = [b[4] + b[2] / 2 for b in B if 3 <= b[5] - 1 <= 5]
DECOR += [("ArcadePost", x, 1.35) for x in ARCADE_POSTS]
DECOR += [("LampBannerPink" if i % 2 else "LampBannerBlue", x, 1.3) for i, x in enumerate((-36, -30, -24, -18, -12, -6, 5, 11, 17, 22))]
DECOR += [("FlowerPlanter", -31.5, 1.4), ("FlowerPlanter", -19.5, 1.4), ("FlowerPlanter", 9.5, 1.4),   # between a post and the next lamp
          ("BikeSilver", -25.5, 1.4), ("BikeRed", -13.5, 1.4), ("BikeRed", 15.5, 1.4),
          ("NoboriRed", -34.3, 4.7), ("NoboriGreen", -21.0, 4.7), ("NoboriIndigo", -10.5, 4.7), ("NoboriGreen", 7.7, 4.7),
          ("NoboriRed", 12.3, 4.7), ("MenuBoard", -20.2, 4.6), ("VendingMachine", 2.5, 4.6), ("VendingBlue", 3.5, 4.6),
          ("Gachapon", 18.9, 7.2)]
_free = lambda x: all(abs(x - d) > 0.7 for d in _shop_doors) and all(abs(x - dx) > 0.8 for k, dx, dy in DECOR if 3 < dy < 6 and not k.startswith("Arcade"))
_back = []
for x in ARCADE_POSTS:   # nudged off a door or nobori when one stands there; none closer than 1.5 to the last one
    x = next((x + o for o in (0, 0.8, -0.8, 1.2, -1.2) if _free(x + o)), None)
    if x is not None and (not _back or x - _back[-1] >= 1.5): _back.append(x)
DECOR += [("ArcadePostBack", x, 4.99) for x in _back]   # at the shop fronts (the lane's last row), up to the roof's back edge
DECOR += [("PotPine", x, 13.6) for x in (-33.5, -7.5, -2.5, 3.5, 9.5, 14.5, 19.5)] + [("Barrels", 25.2, 14.0)]
# the canal promenade behind the houses: stone lanterns between the willows (the roofs reach up to it, no room for benches)
DECOR += [("CanalLantern", x, 18.8) for x in (-36.25, -14.5, -6.25, 6.0, 14.0, 22.0)]
# castle hill: its ground (grass, path, cliffs; G77 kit) as one piece lying over x 30..56, y 20..36, the stone lantern
# by the bend; the castle stands on top, the trees are FOREST
DECOR += [("CastleGround", 43.0, 20.5)]   # new kind: the old CastleHill object had its Visual removed by hand   # the stone lantern is painted in the G80 ground
# Elementary school block (like the Gemini town picture): green mesh fence round the field with the school gate on
# Route 180, a wooden fence and vegetable plots in the school garden. y = tile centre; the fences stand on the inner
# edge of the sidewalk (front: just above it, back: just below the north sidewalk).
DECOR += [("SchoolGate",44.0,-26.75),("FenceMesh",47.0,-26.75),   # the mesh ends at the farm path
          # back fence along the whole block, just inside the north sidewalk: mesh behind the school and field, wood behind the farm
          ("FenceMesh",32.0,-22.2),("FenceMesh",36.0,-22.2),("FenceMesh",40.0,-22.2),("FenceMesh",44.0,-22.2),("FenceMesh",46.0,-22.2),
          ("FarmFence",49.0,-22.2),("FarmFence",51.0,-22.2),("FarmFence",53.0,-22.2),("FarmFence",55.0,-22.2),
          # a row of trees behind the school and the field, in front of the fence (their crowns show above the roof)
          ("Tree",30.5,-22.5),("Tree",33.0,-22.5),("Tree",35.5,-22.5),("Tree",38.0,-22.5),("Tree",40.5,-22.5),("Tree",43.0,-22.5),
          ("Tree",54.9,-22.6),
          # farm house garden (G100 kit): wooden fence along the street with the path gap, four plots right of the house
          ("FarmFence",52.0,-26.75),("FarmFence",54.0,-26.75),("FarmFence",55.5,-26.75),
          ("PlotCabbage",53.2,-26.5),("PlotGreens",55.0,-26.5),("PlotCarrots",53.2,-24.7),("PlotSprouts",55.0,-24.7),
          ("WaterCan",52.0,-25.3)]
# parked cars (G97b) in the bottom bays of the home center parking
DECOR += [("CarRedF",45.0,-17.5),("CarSilverB",49.0,-17.5),("CarBlueB",47.0,-13.5),("CarYellowF",51.0,-13.5)]   # nose-in shows the front, reversed in the back
# Dagashiya / house / shrine block: the house and the shrine on lawn with small trees and conifers behind them,
# a utility pole on the dagashiya's paving corner
# Hanami park like the Gemini town: trees along the back, benches facing the dirt square, hedges along the front with the entrance in the middle
DECOR += [(k,x,-22.6) for k,x in (("SmallTree",-19.3),("Conifer",-17.3),("SmallTree",-15.3),("SmallTree",-13.3),("Conifer",-11.3),("SmallTree",-5.8))]
DECOR += [("BenchFront",x,-24.3) for x in (-17.0,-14.0,-11.0)]
# Riverside path: benches between the sakura and clear of the lamps, facing the river (the first one is the River Bench request spot)
DECOR += [("BenchBack",x,-31.95) for x in (-50.8,-41.1,-26.3,-10.8, 8.9,24.0,39.0,49.3)]   # 4 west of the bridge, 4 east
# house 2k (G102 town house) gets a tree in the lawn strip on its west side
DECOR += [("SmallTree", -13.6, -5.5)]
# station front (G122), west of Chuo-dori: the bus shelter on the Naka-dori curb facing the road (the bus stop sign is
# the spot's own sprite, at its west end), timetable and phone booth along the west edge, the mode board at the back,
# the clock at the Chuo-dori corner; the crosswalk landings (corner tiles by Chuo-dori) stay clear.
# East of Chuo-dori: a pine beside Oput's vending machine, by the platform's west ramp (G124)
DECOR += [("BusShelter", -4.5, -8.5), ("Timetable", -6.5, -6.5), ("PhoneBooth", -6.5, -4.5), ("StationClock", -2.6, -5.5),
          ("PinePlanter", 3.4, -6.4), ("PlatformRampL", 3.2, -4.5)]
# recycling bins in the passage from Kita-dori, opposite the gachapon
DECOR += [("RecycleBins", 21.0, 7.2)]
DECOR += [("HedgeEndL",-19.25,-27.6),("Hedge",-16.5,-27.6),("HedgeEndR",-13.75,-27.6),
          ("HedgeEndL",-10.25,-27.6),("Hedge",-7.5,-27.6),("HedgeEndR",-4.75,-27.6)]
DECOR += [("UtilityPole",4.6,-22.4),("TallBush",10.3,-23.6),("Conifer",12.2,-22.9),("SmallTree",14.6,-22.7),
          ("FlowerShrub",16.5,-26.6),("SmallTree",16.6,-23.4),("SmallTree",21.6,-22.7),("Conifer",23.6,-23.0),
          ("SmallTree",25.4,-22.6),
          ("Stairs2",19.0,-24.1)]   # paved stairs up to the raised lawn (StairZone)
# Oput's placement fixes made in Unity (2026-12-16, read off the Visual offsets in MainScene): kind, x, y as generated
# above -> x, y where he put it. Change the generators above and these stop matching (the run then fails: redo them).
HAND_MOVES = [("PlasterWall", -53.0, 33.25, -55.42, 33.25), ("PlasterWall", -49.0, 33.25, -51.42, 33.25),
    ("PlasterWall", -45.0, 33.25, -47.42, 33.25), ("PlasterWall", -41.0, 33.25, -43.42, 33.25),
    ("PlasterWall", -37.0, 33.25, -36.55, 33.25), ("PlasterWall", -33.0, 33.25, -32.55, 33.25),
    ("PlasterWall", -29.0, 33.25, -28.55, 33.25), ("PlasterWall", -25.0, 33.25, -24.55, 33.25),
    ("PlasterWallEndL", 5.5, 33.3, 4.67, 33.3), ("PlasterWall", 8.0, 33.3, 7.17, 33.3), ("PlasterWall", 12.0, 33.3, 11.17, 33.3),
    ("PlasterWall", 16.0, 33.3, 15.17, 33.3), ("PlasterWall", 20.0, 33.3, 24.02, 33.3), ("PlasterWall", 22.0, 33.3, 26.02, 33.3),
    ("PlasterWallEndR", 24.5, 33.3, 28.52, 33.3),
    ("PlasterWallShort", -41.5, 28.55, -41.65, 28.55), ("PlasterWallShort", -38.4, 28.55, -37.37, 28.55),
    ("SamuraiGate", -40.0, 28.45, -39.5, 28.41), ("SamuraiGate", -40.0, 33.2, -40.0, 33.07), ("SamuraiGate", 16.8, 33.2, 16.69, 33.13),
    ("TempleLantern", -38.3, 28.5, -38.3, 28.15), ("Matsu", -55.4, 32.9, -55.4, 32.38), ("Matsu", -48.5, 32.9, -48.5, 32.13),
    ("Matsu", -30.5, 32.9, -30.5, 32.4), ("TempleWallCap1", -7.5, 34.0, -7.75, 33.32), ("TempleWallCap2", -21.0, 34.0, -20.72, 33.28),
    ("TempleWallSide1", -8.0, 33.5, -7.01, 33.5)]
HAND_ADD = [("PlasterWall", 20.14, 33.3)]   # he copied a wall piece into the gap the moved east wall left
HAND_MOVES += [("Bush", 2.5, 33.0, 2.33, 28.74)]   # 2026-12-17
# Sorting Group Order in Layer Oput set by hand (draw above the Y-sorted rest): kind, x, y -> order (CSV column Order)
HAND_ORDER = {("ArcadeRoofWest", -21, 1.5): 200, ("ArcadeRoofEast", 13.5, 4.7): 200, ("ArcadeRoofLink", -0.3, 4.7): 200,   # glass roof above everyone in the lane
              ("TempleWallSide", -8, 29.5): 1, ("TempleWallSide", -8, 31.5): 1, ("SmallTree", -21.0, 29.8): 1}
HAND_REMOVE = [("SmallTree", 4.4, 33.4), ("SmallTree", 11.5, 33.2), ("SmallTree", 18.5, 33.2), ("TempleWallSide1", -20, 33.5)]   # 2026-12-17
for k, x0, y0 in HAND_REMOVE:
    DECOR.remove(next(d for d in DECOR if d[0] == k and abs(d[1] - x0) < 0.01 and abs(d[2] - y0) < 0.01))
for k, x0, y0, x1, y1 in HAND_MOVES:
    i = next(i for i, (kk, x, y) in enumerate(DECOR) if kk == k and abs(x - x0) < 0.01 and abs(y - y0) < 0.01)
    DECOR[i] = (k, x1, y1)
DECOR += HAND_ADD
# NavTarget / ErrandSpot id per building (the ids errand steps use). Buildings with an interior scene
# (a Door) only get a NavTarget, so E isn't shared between the door and an errand spot.
IDS = {"4":"Station","17":"Koban","12c":"HighSchool","12b":"JuniorHigh","3":"Konbini","11":"Library",
       "23":"CityHall","13":"FlowerShop","24":"CakeShop","20":"Bakery","25":"Cafe","14":"Restaurant",
       "21":"Butcher","22":"Greengrocer","16":"Drugstore","8":"PostOffice","5":"Daiso","6":"Hospital",
       "10":"Pharmacy","15":"Laundry","1":"Supermarket","18":"HomeCenter","2":"Home","19":"TrashArea",
       "19b":"TrashAreaEast","12a":"SchoolGate","26":"Dagashiya","27":"ModeBoard","27b":"ModeBoard",
       "28":"Castle","29":"Temple"}
# Name shown when the player stands at the spot (ErrandSpot Idle Label; English = localization key)
LABELS = {"Station":"Station","Koban":"Koban","HighSchool":"High School","JuniorHigh":"Junior High School",
          "Konbini":"Convenience Store","Library":"Library","CityHall":"City Hall","FlowerShop":"Flower Shop",
          "CakeShop":"Cake Shop","Bakery":"Bakery","Cafe":"Coffee Shop","Restaurant":"Restaurant","Butcher":"Butcher",
          "Greengrocer":"Greengrocer","Drugstore":"Drugstore","PostOffice":"Post Office","Daiso":"100-Yen Shop",
          "Hospital":"Hospital","Pharmacy":"Pharmacy","Laundry":"Laundromat","HomeCenter":"Home Center",
          "TrashArea":"Trash Collection Point","TrashAreaEast":"Trash Collection Point","SchoolGate":"Elementary School",
          "Dagashiya":"Candy Shop","ATM":"ATM","ParkWest":"Park","Bridge":"Bridge","ParkRiverside":"Hanami Spot",
          "Mailbox":"Postbox","BusStop":"Bus Stop","ParkTree":"Tree","HillTree":"Tree","RiverBench":"Bench",
          "Castle":"Castle","Temple":"Temple"}
HAS_INTERIOR = {"1","2","27","27b"}   # no ErrandSpot: their own script (Door / ModeSelectPoint) uses E
# Extra errand spots that aren't building doors: name, id, x, y (tile centre)
SPOTS = [("ATM","ATM",-15.5,-9.5),("Park West","ParkWest",-49.5,-15.5),("Bridge","Bridge",-0.5,-34.5),
         ("Riverside Park","ParkRiverside",-12.5,-24.5)]
# Spots for townsperson requests, listed after the bus stops so the T numbers above stay the same.
# Search spots (lost things) have no label on purpose: the player has to find them.
REQUEST_SPOTS = [("Park Tree","ParkTree",-53.5,-13.5),("River Bench","RiverBench",-50.5,-32.5),
                 ("Shotengai West End","ShotengaiWestEnd",-37.5,2.5),("Chuo-dori South","ChuoDoriSouth",0.5,-5.5),
                 ("Chuo-dori North","ChuoDoriNorth",-1.5,6.5),("Hill Tree","HillTree",37.5,25.5),
                 ("School Field","SchoolField",45.5,-25.5)]
# Road works (incident RoadWorks): one of these is closed at random. Tile rects (x, y = bottom-left tile, w, h).
# Put them where both sides are walls or water, so the player really has to take another way.
# Checked below: on a street, no door blocked, every door still reachable. Written to Town_Map_v2_roadworks.csv
# for Otsukai > Town > Place Road Works.
ROAD_WORKS = [("MinamiDoriSchool",-6,-21,1,3),  # Minami-dori behind the school field
              ("ShotengaiCrossing",-2,5,4,1),   # Chuo-dori between the restaurant and the butcher
              ("KitaDoriKoban",-4,9,1,3),       # Kita-dori by the koban
              # v2 (2026-12-10): more spots, so one is always close to the player (IncidentTarget picks near the player)
              ("NakaDoriWest",-30,-12,1,3), ("NakaDoriEast",14,-12,1,3), ("MinamiDoriEast",20,-21,1,3),
              ("KitaDoriWest",-34,9,1,3), ("KitaDoriEast",18,9,1,3), ("Route180West",-10,-31,1,3),
              ("WestStreetSouth",-42,-16,3,1), ("EastStreetSouth",26,-16,3,1)]
# Loose dog (incident LooseDog): it appears at one of these (Unity x, y), then wanders and chases nearby.
# Checked below: walkable ground. Written to Town_Map_v2_dogspawns.csv for Otsukai > Town > Place Loose Dog.
DOG_SPAWNS = [("WestPark",-50.5,-13.5),        # west park, by Grandpa Kimura's bench
              ("MinamiDori",-10.5,-19.5),      # Minami-dori in front of the houses
              ("ShotengaiEntrance",-36.5,2.5)] # west entrance of the shotengai lane
# Cherry trees (sakura, decoration only: no collider, the player walks under them), written to Town_Map_v2_trees.csv.
# Along the river bank, along the Koya canal path, and a grove in the riverside park (hanami / picnic spot).
STREET_X = {x for x in range(-42,-39)} | {x for x in range(-2,2)} | {x for x in range(26,29)}
SAKURA = [(x+0.5,-32.35) for x in range(-54,55,5) if x not in STREET_X]   # foot in the grass strip by the river wall
SAKURA += [(x+0.5,23.4) for x in range(-54,29,5) if x not in STREET_X]
SAKURA += [(-21.5,-24.0),(-8.0,-24.0),(-3.5,-24.0),(-21.5,-27.3),(-3.0,-27.3)]   # hanami park: corners and one in the back row
# Bamboo clumps on the bamboo groves (front row and back row, staggered) and bushes in the park corners (decoration)
BAMBOO = [(x+0.5, y+0.5) for gx,gy,gw,gh in ((-56,33,34,3),(4,33,25,3)) for y in (gy, gy+2) for x in range(gx+(y-gy)//2, gx+gw, 3)]
BUSHES = [(x, y) for px,py,pw,ph in ((-55,-18,12,5),) for x,y in ((px+0.5,py+0.5),(px+pw-0.5,py+0.5),(px+0.5,py+ph-0.5),(px+pw-0.5,py+ph-0.5))]
# Picnic sheets under the trees (decoration; the riverside park spot is where hanami errands go)
PICNIC = [(-17.5,-26.0),(-7.0,-26.0)]
props = [("Postbox",-28.5,12.5),("Postbox",-14.5,-8.5),("Postbox",-38.5,-27.5),("Postbox",-14.5,5.5),
         ("Bus Stop",-6.5,-8.5),("Bus Stop",40.5,-9.5)]   # first bus stop: at the curb of the station-front corner, west of Chuo-dori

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
        assert kind_at.get(t) not in ("road","arcade","plaza","sidewalk","path","river","rail"), ("building on road", b[0], t, kind_at.get(t))
def _near(t, b):
    return max(b[4]-t[0], 0, t[0]-(b[4]+b[2]-1), b[5]-t[1], 0, t[1]-(b[5]+b[3]-1)) if False else \
        max(max(b[4]-t[0], 0, t[0]-(b[4]+b[2]-1)), max(b[5]-t[1], 0, t[1]-(b[5]+b[3]-1)))
FILL = {"house":"yard","trash":"paved","shop":"paved","shotengai":"paved","civic":"paved"}
SCHOOLS = {"12a","12b","12c"}
fill = []
# Lots: each open tile goes to a building of its own block (the open ground + buildings between streets), the one
# nearest sideways first, then up/down, so lot borders are straight lines instead of steps. A block with no building
# (a lawn) stays yard.
def _open(t): return W0 <= t[0] < W1 and H0 <= t[1] < H1 and (t in occupied or kind_at.get(t) in (None, "hill"))
_block, _blocks = {}, []
for x in range(W0, W1):
    for y in range(H0, H1):
        if (x, y) in _block or not _open((x, y)): continue
        comp = [(x, y)]; _block[(x, y)] = len(_blocks); q = collections.deque(comp)
        while q:
            c = q.popleft()
            for dx, dy in ((1,0),(-1,0),(0,1),(0,-1)):
                n = (c[0]+dx, c[1]+dy)
                if n not in _block and _open(n): _block[n] = len(_blocks); comp.append(n); q.append(n)
        _blocks.append(comp)
def _gap(t, b):
    return (max(b[4]-t[0], 0, t[0]-(b[4]+b[2]-1)), max(b[5]-t[1], 0, t[1]-(b[5]+b[3]-1)))
_in_block = collections.defaultdict(list)
for b in B: _in_block[_block.get((b[4], b[5]))].append(b)
for x in range(W0, W1):
    for y in range(H0, H1):
        t = (x, y)
        if t in occupied or kind_at.get(t) not in (None, "hill"): continue
        mine = _in_block.get(_block[t])
        if not mine: k = "yard"
        else:
            b = min(mine, key=lambda b: _gap(t, b))
            k = "yard" if b[0] in ("12b", "12c") else "field" if b[0] in SCHOOLS else ("garden" if b[0] == "29" else "yard" if b[0] in ("36","37","28") else FILL[b[7]])
        kind_at[t] = k; fill.append((k, x, y))
# under each building: its own lot ground (no lawn edge drawn round a shop standing on paving)
for b in B:
    k = "yard" if b[0] in ("12b", "12c") else "field" if b[0] in SCHOOLS else ("garden" if b[0] == "29" else "yard" if b[0] in ("36","37","28") else FILL[b[7]])
    for t in tiles((b[4], b[5], b[2], b[3])):
        if kind_at.get(t) in (None, "hill"): kind_at[t] = k; fill.append((k,) + t)
# merge horizontal runs into rects for the ground CSV
runs = []
for k, x, y in sorted(fill, key=lambda f: (f[2], f[1])):
    if runs and runs[-1][0] == k and runs[-1][2] == y and runs[-1][1] + runs[-1][3] == x: runs[-1][3] += 1
    else: runs.append([k, x, y, 1])
ground += [(k, (x, y, w_, 1), "") for k, x, y, w_ in runs]
WALK = ("oldstone","footbridge","road","arcade","plaza","sidewalk","path","bridge","lot","park","field","diamond","hill","yard","paved","schoolpave","garden","grave","farm","paddy",None)
def door(b):
    cx = b[4] + b[2]/2
    return (math.floor(cx - 0.01), b[5]-1)
for b in B:
    d = door(b)
    assert kind_at.get(d) in ("road","arcade","plaza","sidewalk","path","paved","schoolpave","field","oldstone") or (not b[6] and kind_at.get(d) == "yard"), ("door not on a street", b[0], d, kind_at.get(d))   # a house you cannot enter may open onto its lawn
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
# v3 (2026-12-10): plus a closure every 5 tiles on every road where both sides are not walkable (walls, water, hedge),
# so there is almost always one on the player's way (IncidentTarget picks the one ahead on the route to the errand).
def road_works_ok(rect):
    blocked = tiles(rect)
    if any(kind_at.get(t) not in ("road","path","arcade") or t in doors for t in blocked): return False
    reach = bfs_blocked(door(home), blocked)
    return all(d in reach for d in doors)
rail_rect = next(r for k,r,_ in ground if k == "rail")
hand = [(x+w_/2, y+h_/2) for _,x,y,w_,h_ in ROAD_WORKS]
for k,(x0,y0,w_,h_),_ in ground:
    if k != "road": continue
    along_x = w_ > h_
    for i in range(3, (w_ if along_x else h_) - 3, 5):
        rect = (x0+i, y0, 1, h_) if along_x else (x0, y0+i, w_, 1)
        ends = [(x0+i, y0-1), (x0+i, y0+h_)] if along_x else [(x0-1, y0+i), (x0+w_, y0+i)]
        cx, cy = rect[0]+rect[2]/2, rect[1]+rect[3]/2
        near_rail = any(rail_rect[1]-1 <= t[1] <= rail_rect[1]+rail_rect[3] for t in tiles(rect))   # not on a level crossing
        if near_rail or any(walkable(t) for t in ends) or any(abs(cx-hx)+abs(cy-hy) < 4 for hx,hy in hand): continue
        if road_works_ok(rect): ROAD_WORKS.append(("Auto_%d_%d" % rect[:2],) + rect)
for rid,x0,y0,w_,h_ in ROAD_WORKS:
    blocked = tiles((x0,y0,w_,h_))
    for t in blocked:
        assert kind_at.get(t) in ("road","path","arcade"), ("road works off the street", rid, t, kind_at.get(t))
        assert t not in doors, ("road works on a door", rid, t)
    reach = bfs_blocked(door(home), blocked)
    assert all(d in reach for d in doors), ("road works cut a door off", rid)

for did,x,y in DOG_SPAWNS:
    assert walkable((math.floor(x),math.floor(y))), ("dog spawn not on walkable ground", did)

# level crossings: where a street runs over the railway (rail rect x road rects). One rect per street.
rail = next(r for k,r,_ in ground if k == "rail")
CROSSING_NAMES = {-42: "West", -2: "Chuo", 26: "East"}   # by the street's x; written to Town_Map_v2_crossings.csv
CROSSINGS = []
for k,(x0,y0,w_,h_),_ in ground:
    if k != "road": continue
    xa, xb = max(x0, rail[0]), min(x0+w_, rail[0]+rail[2])
    ya, yb = max(y0, rail[1]), min(y0+h_, rail[1]+rail[3])
    if xa < xb and ya < yb: CROSSINGS.append((CROSSING_NAMES.get(x0, "Crossing%d" % x0), xa, ya, xb-xa, yb-ya))
assert len(CROSSINGS) >= 2, ("the railway needs at least two crossings", CROSSINGS)

# Nudge the sakura (fixed seed) so the rows don't look planted on a ruler; the tile stays the same.
_sk = random.Random(11)
SAKURA = [(round(math.floor(x) + _sk.uniform(0.15, 0.85), 2), round(y + _sk.uniform(-0.15, 0.15), 2)) for x, y in SAKURA]
# Bamboo: dense groves (clumps 1.3 tiles apart, rows staggered, jittered) and one row along the farm lane
_bb = random.Random(5)
def _grove(x0, y0, w, h, step=1.3):
    pts = []
    for j in range(int(h / (step * 0.8)) + 1):
        for i in range(int(w / step) + 1):
            x = x0 + 0.5 + i * step + (j % 2) * step / 2
            if x < x0 + w: pts.append((round(x + _bb.uniform(-0.25, 0.25), 2), round(y0 + 0.4 + j * step * 0.8 + _bb.uniform(-0.2, 0.2), 2)))
    return pts
BAMBOO = _grove(-7, 33, 6, 3) + _grove(25.5, 28, 4.5, 3.0) + [(round(3.4 + _bb.uniform(-0.15, 0.15), 2), r + 0.5) for r in _steps(28, 36, 0.9)]
for x0, y0, x1, y1 in ((27.54, 28.55, 26.21, 28.9), (28.49, 28.58, 27.94, 28.86), (29.92, 28.47, 29.33, 28.87)):   # Oput, in Unity
    i = next(i for i, (x, y) in enumerate(BAMBOO) if abs(x - x0) < 0.01 and abs(y - y0) < 0.01); BAMBOO[i] = (x1, y1)
for x0, y0, x1, y1 in ((25.85, 28.29, 28.51, 31.09), (27.12, 30.31, 25.71, 30.72), (28.05, 29.63, 27.51, 30.9), (27.94, 28.86, 28.06, 28.78),
                       (29.65, 30.55, 29.43, 34.42), (29.45, 29.36, 29.41, 31.82), (26.5, 29.62, 26.82, 29.41), (28.5, 30.52, 29.34, 33.18),
                       (25.93, 30.35, 25.61, 28.81), (29.33, 28.87, 29.22, 29.21)):   # Oput, in Unity 2026-12-17
    i = next(i for i, (x, y) in enumerate(BAMBOO) if abs(x - x0) < 0.01 and abs(y - y0) < 0.01); BAMBOO[i] = (x1, y1)
for x0, y0 in ((-1.08, 33.46), (26.21, 28.9)):   # Oput removed these
    BAMBOO.remove(next(b for b in BAMBOO if abs(b[0] - x0) < 0.01 and abs(b[1] - y0) < 0.01))
for x,y in SAKURA + PICNIC:
    t=(math.floor(x),math.floor(y))
    assert t not in occupied and walkable(t), ("tree or picnic sheet not on open ground", x, y)
    assert t not in doors, ("tree on a door", x, y)

_jitter = random.Random(7)
FOREST = []
# castle hill: staggered rows of round trees over the forest, kept off the path, the cliff faces, the castle and the lantern
_KEEP_OUT = [(29.5, 22.0, 38.6, 26.4), (35.4, 24.0, 38.6, 28.4), (35.4, 26.0, 50.6, 30.4),   # path (+ crown clearance below)
             (30, 21.4, 38.3, 24), (38.5, 24.4, 50.6, 28), (50, 24, 56, 34), (40.5, 28, 43.5, 31.5),   # G80 cliff faces
             (43, 28.4, 55, 36), (37.6, 24.8, 39.2, 28)]                                  # castle plateau, lantern
for j, y in enumerate([20.5 + 1.45 * k for k in range(11)]):
    for i in range(13):
        x, yy = 30.9 + i * 2.1 + (j % 2) * 1.05 + _jitter.uniform(-0.3, 0.3), y + _jitter.uniform(-0.2, 0.2)
        if x < 55.6 and not any(a <= x <= c and b <= yy <= d for a, b, c, d in _KEEP_OUT): FOREST.append((round(x, 2), round(yy, 2)))
# the north block (west of the castle hill) is laid out by hand: staggered rows right behind the walls
FOREST += [(round(x + _jitter.uniform(-0.3, 0.3), 2), round(y + _jitter.uniform(-0.15, 0.15), 2))
           for x0, x1, rows_ in ((-56, -22, (33.9, 35.3)), (-22, -7, (35.1,))) for j, y in enumerate(rows_)
           for x in range(x0 + 1 + j % 2, x1, 2)]
# Frozen 2026-12-17: the woods as placed in Unity (kind, x, y). Place Trees knows each tree by kind + position, so a
# regenerated list would move and re-add trees Oput deleted by hand. Edit this list directly; FOREST above is only
# how it was first made.
FOREST_FIXED = [
    ("ForestTree", 30.79, 20.36), ("ForestTree3", 33.09, 20.33), ("ForestTree3", 35.12, 20.45), ("ForestTree3", 36.93, 20.5), ("ForestTree", 39.02, 20.47),
    ("ForestTree", 41.14, 20.34), ("ForestTree", 43.45, 20.63), ("ForestTree", 45.37, 20.39), ("ForestTree3", 47.78, 20.68), ("ForestTree", 49.85, 20.46),
    ("ForestTree2", 52.19, 20.32), ("ForestTree", 54.22, 20.42), ("ForestTree", 40.09, 21.83), ("ForestTree2", 42.56, 21.92), ("ForestTree3", 44.44, 21.98),
    ("ForestTree3", 46.62, 21.87), ("ForestTree", 48.93, 22.03), ("ForestTree", 50.7, 21.98), ("ForestTree", 52.97, 22.1), ("ForestTree3", 55.19, 21.87),
    ("ForestTree3", 39.53, 23.33), ("ForestTree3", 41.52, 23.44), ("ForestTree3", 43.55, 23.38), ("ForestTree3", 45.8, 23.58), 
    ("ForestTree3", 49.54, 23.48), ("ForestTree", 51.99, 23.6), ("ForestTree3", 54.19, 23.31), ("ForestTree2", 31.65, 27.61), ("ForestTree3", 33.81, 27.7),
    ("ForestTree2", 30.93, 29.01), ("ForestTree2", 33.02, 29.39), ("ForestTree2", 35.32, 29.28), ("ForestTree2", 31.81, 30.73), ("ForestTree2", 34.32, 30.63),
    ("ForestTree", 36.41, 30.85), ("ForestTree3", 38.52, 30.6), ("ForestTree3", 40.18, 30.54), ("ForestTree3", 33.28, 32.06),
    ("ForestTree2", 35.04, 32.28), ("ForestTree3", 37.33, 31.97), ("ForestTree", 39.08, 31.96), ("ForestTree3", 41.64, 32.22), ("ForestTree2", 32.15, 33.43),
    ("ForestTree", 33.9, 33.47), ("ForestTree", 35.99, 33.58), ("ForestTree2", 38.11, 33.52), ("ForestTree", 40.13, 33.71), ("ForestTree2", 42.36, 33.53),
    ("ForestTree3", 31.04, 35.02), ("ForestTree2", 32.9, 35.01), ("ForestTree", 35.13, 35.11), ("ForestTree2", 36.96, 35.02), ("ForestTree", 39.15, 34.91),
    ("ForestTree", 41.56, 35.0), ("ForestTree", -54.73, 33.83), ("ForestTree2", -52.96, 34.03), ("ForestTree", -50.8, 33.79), ("ForestTree3", -49.23, 33.88),
    ("Conifer", -47.26, 33.82), ("ForestTree2", -45.26, 33.95), ("ForestTree3", -42.83, 34.02), ("Conifer", -41.21, 33.96), ("ForestTree", -38.9, 33.79),
    ("ForestTree", -36.77, 34.04), ("ForestTree3", -35.17, 34.04), ("ForestTree3", -33.06, 33.9), ("ForestTree3", -30.71, 34.0), ("ForestTree", -29.2, 33.88),
    ("ForestTree2", -26.99, 33.85), ("ForestTree3", -25.18, 33.85), ("ForestTree3", -22.87, 33.76), ("ForestTree3", -53.97, 35.28), ("ForestTree", -52.29, 35.25),
    ("ForestTree3", -49.93, 35.3), ("ForestTree2", -48.26, 35.45), ("ForestTree3", -45.83, 35.44), ("ForestTree", -44.24, 35.23), ("Conifer", -42.28, 35.38),
    ("ForestTree3", -40.14, 35.19), ("ForestTree3", -38.05, 35.42), ("ForestTree", -35.81, 35.23), ("ForestTree3", -34.21, 35.43), ("ForestTree2", -31.96, 35.36),
    ("ForestTree2", -30.25, 35.17), ("ForestTree2", -27.89, 35.28), ("ForestTree3", -26.26, 35.43), ("ForestTree2", -23.92, 35.39), 
    
]
FOREST = [(x, y) for _, x, y in FOREST_FIXED]   # Oput deleted two hill conifers (30.8, 32.22 / 47.68, 23.47), 2026-12-17
# Oput removed the woods row behind the temple (2026-12-17)
_gone = ((-21.25, 35.21), (-19.26, 35.21), (-17.03, 35.05), (-14.97, 35.23), (-13.14, 34.99), (-10.98, 35.02), (-9.23, 35.0))
def _kept(x, y): return not any(abs(x - a) < 0.01 and abs(y - b) < 0.01 for a, b in _gone)   # applied when writing, so the other trees keep their kinds

# Trees: round trees (kind Tree, walk-through) on a loose grid over lawns and yards, and a ring along the edges of
# the school grounds. A tree stands where its 3x3-tile sprite covers no building (so it never hides a front), its
# trunk is not on a sidewalk, and it keeps clear of doors, spots, decor and the other trees.
_tr = random.Random(3)
_spots = [(x, y) for _, _, x, y in SPOTS + REQUEST_SPOTS]
_clear = [(x, y) for x, y in SAKURA + BUSHES + PICNIC] + [(x, y) for _, x, y in DECOR] + [(x, y) for _, x, y in props]
def _tree_ok(x, y, lawn=True):
    t = (math.floor(x), math.floor(y))
    k = kind_at.get(t)
    if lawn and k not in ("yard", "park", "hill"): return False
    if x < 30 and y >= 26.5: return False   # north block: trees placed by hand
    if x >= 29 and 0 <= y <= 20: return False   # high school block: trees placed by hand (DECOR)
    if t in occupied or any((t[0]+dx, t[1]+dy) in occupied for dx in (-1, 0, 1) for dy in (0, 1, 2)): return False
    if any(kind_at.get((t[0]+dx, t[1]+dy)) in ("road", "lot", "bridge", "rail", "river") for dx, dy in ((0,-1),(-1,0),(1,0))): return False
    # the crown (two tiles above the trunk) must not hang over a road or the railway (over the canal is fine)
    if any(kind_at.get((t[0]+dx, t[1]+dy)) in ("road", "lot", "bridge", "rail", "hedge") for dx in (-1, 0, 1) for dy in (1, 2)): return False
    if any(abs(d[0] - t[0]) <= 2 and abs(d[1] - t[1]) <= 2 for d in doors): return False
    return all(math.hypot(px - x, py - y) > 2.2 for px, py in _spots + _clear + TREES)
TREES, GAP_BUSH = [], []
for gy in range(H0 + 1, H1 - 2, 3):
    for gx in range(W0 + 1 + (gy // 3) % 2, W1 - 1, 3):
        x, y = gx + 0.5 + _tr.uniform(-0.6, 0.6), gy + 0.5 + _tr.uniform(-0.4, 0.4)
        if _tree_ok(x, y): TREES.append((round(x, 2), round(y, 2)))
for k, (x0, y0, w_, h_), _ in list(ground):
    if k != "field" or (x0 >= 29 and y0 >= 0): continue   # the high school block has its trees measured from the town picture (DECOR)
    ring = [(x0 + 0.5, y) for y in range(y0 + 1, y0 + h_)] + [(x0 + w_ - 0.5, y) for y in range(y0 + 1, y0 + h_)] + \
           [(x, y0 + h_ - 2.5) for x in range(x0 + 2, x0 + w_ - 1)]   # crowns end at the ground's top edge
    for x, y in ring[::1]:
        if kind_at.get((math.floor(x), math.floor(y))) == "field" and _tree_ok(x, y + 0.5 if isinstance(y, int) else y, lawn=False):
            TREES.append((x, y + 0.5 if isinstance(y, int) else y))

# Bushes in the 1-tile gaps between neighbouring buildings: one per gap, in its lowest lawn/paving tile that is not
# the sidewalk row
for x, y in sorted((t for t, k in kind_at.items() if k in ("yard", "paved")), key=lambda t: (t[0], t[1])):
    if (x, y) in occupied or (x-1, y) not in occupied or (x+1, y) not in occupied or (x < 30 and y >= 27): continue
    if kind_at.get((x, y-1)) in ("road", "lot", "arcade", "plaza", "sidewalk") or any(bx == x and 0 < y - by < 8 for bx, by in GAP_BUSH): continue
    if all(math.hypot(px - x - 0.5, py - y - 0.5) > 1.5 for px, py in _spots + _clear): GAP_BUSH.append((x, y))

# Street lamps: every LAMP_EVERY tiles along each road, alternating sides, on the sidewalk cell next to the road
# (not on doors, corners, crossings or next to trees/decor). (x, y) = the post's foot. Town_Map_v2_lamps.csv.
LAMP_EVERY = 8
_crossing_tiles = {t for c in CROSSINGS for t in tiles(c[1:5])}
_busy = [(x, y) for x, y in SAKURA + BUSHES + PICNIC + TREES] + [(x + 0.5, y + 0.5) for x, y in GAP_BUSH] + [(x, y) for _, x, y in DECOR] + [(x, y) for _, x, y in props]
def _lamp_ok(t):
    k = kind_at.get(t)
    if not (W0 <= t[0] < W1 and H0 <= t[1] < H1) or t in occupied or t in _crossing_tiles: return False
    if t[0] < 30 and t[1] >= 27: return False   # north block: lamps on the canal side only, like the picture
    if k in ("road", "lot", "rail", "river", "bridge", "hedge", "arcade", "forest", None): return False
    if any(abs(d[0] - t[0]) <= 1 and abs(d[1] - t[1]) <= 1 for d in doors): return False
    # fences and gates are 4 tiles wide: keep the post off their whole length
    if any(k.startswith(("Fence", "SchoolGate")) and abs(x - t[0] - 0.5) < 3 and abs(y - t[1] - 0.5) < 1.5 for k, x, y in DECOR): return False
    return all(math.hypot(bx - t[0] - 0.5, by - t[1] - 0.5) > 1.5 for bx, by in _busy)
LAMPS = []
for k, (x0, y0, w_, h_), _ in ground:
    if k != "road": continue
    horiz = w_ > h_
    for i, a in enumerate(range(3, (w_ if horiz else h_) - 2, LAMP_EVERY)):
        for side in ((i % 2, 1 - i % 2)):
            if horiz:
                t = (x0 + a, y0 + h_) if side == 0 else (x0 + a, y0 - 1)
                foot = (t[0] + 0.5, t[1] + 0.25) if side == 0 else (t[0] + 0.5, t[1] + 0.8)
                road_next = any(kind_at.get((t[0] + d, t[1])) == "road" for d in (-1, 1))
            else:
                t = (x0 - 1, y0 + a) if side == 0 else (x0 + w_, y0 + a)
                foot = (t[0] + 0.8, t[1] + 0.5) if side == 0 else (t[0] + 0.2, t[1] + 0.5)
                road_next = any(kind_at.get((t[0], t[1] + d)) == "road" for d in (-1, 1))
            if not road_next and _lamp_ok(t) and all(math.hypot(foot[0] - lx, foot[1] - ly) > 4 for lx, ly in LAMPS):
                LAMPS.append(foot); break
assert len(LAMPS) >= 20, ("too few street lamps", len(LAMPS))

# Night festival (matsuri, 18-22): on a festival night one whole street is picked at random (end to end) and the
# festival spills BRANCH tiles into every side street joining it. Rows for Town_Map_v2_festival.csv (Otsukai > Town >
# Place Festival): Area (the street and each branch, x, y, w, h tiles: the crowd walks in them), Yatai (stall,
# bottom-centre, on the two outer lanes every 3 tiles, not at a door, a junction or the rail), Pole (entrance poles
# at both street ends), Chochin (lanterns along
# the middle every 4 tiles), Centre (errand arrow), LostChild (in the crowd, ~12 tiles off)
# LostArea (the search area's arrow point) and Mother (the lost child's mother, in a side street off the crowd).
BRANCH = 7
FESTIVAL_STREETS = [("NakaDori","Naka-dori",(-56,-12,112,3),True), ("MinamiDori","Minami-dori",(-56,-21,112,3),True),
                    ("KitaDori","Kita-dori",(-56,9,112,3),True), ("Route180","Route 180",(-56,-31,112,3),True),
                    ("SamuraiStreet","the samurai street",(-56,24,86,3),True), ("WestStreet","the west street",(-42,-31,3,58),False),
                    ("ChuoDori","Chuo-dori",(-2,-33,4,60),False), ("EastStreet","the east street",(26,-31,3,58),False)]
# nothing of the festival on or near the railway: no stall, pole, lantern or crowd from 4 rows below the rail band
# (a stall's art rises ~2.5 tiles) to 2 rows above it
RAIL_LO, RAIL_HI = rail[1] - 4, rail[1] + rail[3] + 2
near_rail = lambda t: RAIL_LO <= t[1] < RAIL_HI
FESTIVAL = []
YATAI_KINDS = ("Takoyaki", "Yakisoba", "CottonCandy", "RingoAme", "Goldfish", "Masks")   # 4 sell (festival items), 2 for the look
for site, label, (x0, y0, w_, h_), horiz in FESTIVAL_STREETS:
    street = {(x, y) for x in range(x0, x0 + w_) for y in range(y0, y0 + h_) if kind_at.get((x, y)) == "road" and not near_rail((x, y))}
    FESTIVAL.append((site, "Area", x0, y0, w_, h_, label))
    # branches: side streets leaving the street, one rect per side street and side
    along = range(x0, x0 + w_) if horiz else range(y0, y0 + h_)
    branch_ends = []
    for edge, step in (((y0 - 1), -1), ((y0 + h_), 1)) if horiz else (((x0 - 1), -1), ((x0 + w_), 1)):
        run = []
        for a in list(along) + [None]:
            t = None if a is None else ((a, edge) if horiz else (edge, a))
            if t is not None and kind_at.get(t) == "road": run.append(a); continue
            if run:
                depth = 0
                while depth < BRANCH and all(kind_at.get((b, edge + step * depth) if horiz else (edge + step * depth, b)) == "road" for b in run):
                    depth += 1
                if depth:
                    lo, hi = min(run), max(run) + 1
                    near, far = edge, edge + step * (depth - 1)
                    if horiz: FESTIVAL.append((site, "Area", lo, min(near, far), hi - lo, depth, ""))
                    else: FESTIVAL.append((site, "Area", min(near, far), lo, depth, hi - lo, ""))
                    mid = (lo + hi) / 2
                    branch_ends.append(((mid, far + 0.5), (mid, edge + 0.5)) if horiz else ((far + 0.5, mid), (edge + 0.5, mid)))
                run = []
    # entrance poles: on both outer lanes at each end of the street (inside the map)
    lanes = (y0, y0 + h_ - 1) if horiz else (x0, x0 + w_ - 1)
    inmap = [a for a in along if any(((a, l) if horiz else (l, a)) in street and abs(a) <= (46 if horiz else 30) for l in lanes)]
    poles = {((a, l) if horiz else (l, a)) for a in (min(inmap), max(inmap)) for l in lanes} & street if inmap else set()
    for t in sorted(poles):
        FESTIVAL.append((site, "Pole", t[0] + 0.5, float(t[1]), 1, 1, ""))
    # stalls on the two outer lanes; W x H = the solid part (along the street)
    for lane, out in ((y0, -1), (y0 + h_ - 1, 1)) if horiz else ((x0, -1), (x0 + w_ - 1, 1)):
        for a in range(along.start, along.stop - 1, 3):
            pair = [(a, lane), (a + 1, lane)] if horiz else [(lane, a), (lane, a + 1)]
            outside = [(t[0], t[1] + out) if horiz else (t[0] + out, t[1]) for t in pair]
            if all(t in street and t not in poles and t not in doors and o not in doors and kind_at.get(o) != "road" and not near_rail(t) for t, o in zip(pair, outside)):
                # Label = kind:view - the counter faces the street: north lane front (F), south lane back (B),
                # west lane counter right (R), east lane counter left (L)
                n = sum(1 for r in FESTIVAL if r[0] == site and r[1] == "Yatai")
                view = ("B" if out < 0 else "F") if horiz else ("R" if out < 0 else "L")
                tag = YATAI_KINDS[n % len(YATAI_KINDS)] + ":" + view
                FESTIVAL.append((site, "Yatai", a + 1.0, float(lane), 2, 1, tag) if horiz else (site, "Yatai", lane + 0.5, float(a), 1, 2, tag))
    mid_line = y0 + h_ / 2 if horiz else x0 + w_ / 2
    for a in range(along.start + 1, along.stop, 4):
        t = (a, math.floor(mid_line)) if horiz else (math.floor(mid_line), a)
        if t in street: FESTIVAL.append((site, "Chochin", a + 0.5, mid_line, 1, 1, "") if horiz else (site, "Chochin", mid_line, a + 0.5, 1, 1, ""))
    c = (x0 + w_ // 2, y0 + h_ // 2)
    c = min(street, key=lambda t: math.dist(t, c))
    FESTIVAL.append((site, "Centre", c[0] + 0.5, c[1] + 0.5, 1, 1, ""))
    # the lost child: in the crowd on the street's middle lane, about 12 tiles from the centre (in the half nearer the
    # map middle, so never at the map edge); the HUD arrow points at LostArea, 3 tiles from the child towards the
    # centre, and hides within the errand step's Near Radius (8): from there the crying does the rest
    mids = [t for t in street if math.floor(mid_line) == (t[1] if horiz else t[0]) and abs(t[0]) <= 44 and abs(t[1]) <= 31] or sorted(street)
    child = min(mids, key=lambda t: abs(math.dist(t, c) - 12) + 0.01 * abs(t[0] if horiz else t[1]))
    toward = [(c[i] > child[i]) - (c[i] < child[i]) for i in (0, 1)]
    near = (child[0] + 3 * toward[0] + 0.5, child[1] + 3 * toward[1] + 0.5)
    child = (child[0] + 0.5, child[1] + 0.5)
    if near_rail((math.floor(near[0]), math.floor(near[1]))): near = child   # the arrow point would land by the rail
    assert walkable((math.floor(child[0]), math.floor(child[1]))), ("lost child not on open ground", site, child)
    # the child's mother waits a little off the crowd: 2 tiles into the side street nearest the centre (else the centre)
    mother = c[0] + 0.5, c[1] + 0.5
    inside = [e for e in branch_ends if abs(e[1][0]) <= 46 and abs(e[1][1]) <= 30]   # not a branch leaving the map
    if inside:
        far, edge = min(inside, key=lambda e: math.dist(e[1], c))
        k = min(2, math.dist(far, edge)) / max(math.dist(far, edge), 1e-6)
        mother = (edge[0] + (far[0] - edge[0]) * k, edge[1] + (far[1] - edge[1]) * k)
    assert walkable((math.floor(mother[0]), math.floor(mother[1]))), ("festival mother not on open ground", site, mother)
    FESTIVAL.append((site, "Mother", mother[0], mother[1], 1, 1, ""))
    FESTIVAL.append((site, "LostChild", child[0], child[1], 1, 1, ""))
    FESTIVAL.append((site, "LostArea", near[0], near[1], 1, 1, ""))
    assert sum(1 for r in FESTIVAL if r[0] == site and r[1] == "Yatai") >= 10, ("too few festival stalls", site)
# crowd areas cut at the rail band (a north-south street is split in two; the first part keeps the street name)
_cut = []
for r in FESTIVAL:
    if r[1] != "Area" or r[3] + r[5] <= RAIL_LO or r[3] >= RAIL_HI: _cut.append(r); continue
    lo = (r[3], RAIL_LO - r[3]) if r[3] < RAIL_LO else None
    hi = (RAIL_HI, r[3] + r[5] - RAIL_HI) if r[3] + r[5] > RAIL_HI else None
    for i, part in enumerate(x for x in (lo, hi) if x):
        _cut.append((r[0], "Area", r[2], part[0], r[4], part[1], r[6] if i == 0 else ""))
FESTIVAL = _cut
for r in FESTIVAL:
    if r[1] != "Area": assert not near_rail((math.floor(r[2]), math.floor(r[3]))), ("festival piece near the railway", r)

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
# catenary poles on the north side of the track (G128), every 10 tiles, not on a road crossing the railway
DECOR += [("CatenaryPole", x + 0.5, 0.6) for x in range(-53, 56, 10)
          if all(kind_at.get((x + d, 0)) == "hedge" for d in (-1, 0, 1))]
# box hedges along both sides of the railway: one run per stretch of hedge ground not under a building, end pieces +
# 4-tile hedges (the last one pulled back so it ends at the run's end); feet 0.3 low so the lamps in front keep their bases
for _row, _y in ((0, 0.2), (-4, -3.8)):
    _xs = [x for x in range(W0, W1) if kind_at.get((x, _row)) == "hedge" and (x, _row) not in occupied] + [None]
    _start = _prev = None
    for x in _xs:
        if x is not None and _prev is not None and x == _prev + 1: _prev = x; continue
        if _start is not None and _prev - _start + 1 >= 3:
            x0, x1 = _start, _prev + 1
            DECOR += [("HedgeEndL", x0 + 0.75, _y), ("HedgeEndR", x1 - 0.75, _y)]
            h = x0 + 1.5
            while h < x1 - 1.5:
                DECOR.append(("Hedge", min(h, x1 - 5.5) + 2, _y)); h += 4
        _start = _prev = x
with open(OUT+"/Town_Map_v2_trees.csv","w",newline="") as f:
    w = csv.writer(f)
    w.writerow(["Kind","X","Y","Order"])
    for i, (x, y) in enumerate(SAKURA):
        if 22 < y < 24 and -26.5 < x < -22.5: continue   # the footbridge lands here
        w.writerow(["Willow" if 22 < y < 24 and i % 2 else "Willow2" if 22 < y < 24 else "Sakura", x, y])
    for x,y in PICNIC: w.writerow(["PicnicSheet",x,y])
    for k, x, y in FOREST_FIXED: w.writerow([k, x, y])
    for x,y in BAMBOO: w.writerow(["Bamboo",x,y])
    for x,y in BUSHES: w.writerow(["Bush",x,y])
    for x,y in TREES: w.writerow(["Tree",x,y])
    for x,y in GAP_BUSH: w.writerow(["Bush",x+0.5,y+0.5])
    for k,x,y in DECOR: w.writerow([k,x,y] + [o for (hk, hx, hy), o in HAND_ORDER.items() if hk == k and abs(hx - x) < 0.01 and abs(hy - y) < 0.01][:1])
with open(OUT+"/Town_Map_v2_lamps.csv","w",newline="") as f:
    w = csv.writer(f)
    w.writerow(["X","Y"])
    for x,y in LAMPS: w.writerow([x,y])
# Level crossings (tile rects on the railway, x/y = bottom-left) for Otsukai > Town > Place Level Crossings
with open(OUT+"/Town_Map_v2_festival.csv","w",newline="") as f:
    w = csv.writer(f)
    w.writerow(["Site","Kind","X","Y","W","H","Label"])
    for r in FESTIVAL: w.writerow(r)
with open(OUT+"/Town_Map_v2_crossings.csv","w",newline="") as f:
    w = csv.writer(f)
    w.writerow(["Id","X","Y","W","H"])
    for r in CROSSINGS: w.writerow(r)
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
    # the postbox next to home is decoration only: posting a letter 3 tiles from the door is no errand (2026-12-10)
    extra = SPOTS + [("Postbox","" if (x,y)==(-38.5,-27.5) else "Mailbox",x,y) for n,x,y in props if n=="Postbox"]
    # Bus stops: decoration only (no Target Id, no errand spot), listed last so the T numbers above stay the same
    # The bus stop in front of the station is also an errand spot (a library book left there)
    extra += [("Bus Stop","BusStop" if (x,y)==(-6.5,-8.5) else "",x,y) for n,x,y in props if n=="Bus Stop"]
    extra += REQUEST_SPOTS
    for i,(name,tid,x,y) in enumerate(extra, 1):
        t = (math.floor(x), math.floor(y))
        assert t not in occupied, ("spot inside a building", name)
        near = min(from_home.get((t[0]+dx,t[1]+dy), 10**9) for dx in (-1,0,1) for dy in (-1,0,1))
        assert near < 10**9, ("spot not reachable", name)
        w.writerow([f"T{i}",name,"0x0","No",x,y,x,y,near,tid,"Yes" if tid else "No",LABELS.get(tid,"")])

# ---- wander network for NPCs (design/npc-wander-v1.md): points on street centre lines every 4 tiles + both ends,
# links between points that see each other (<= 3.6 tiles), a point at every enterable door and a few rest points
# (benches, fountain) linked to the nearest street point. Must stay one connected piece.
WANDER_STREETS = ("road","arcade","path","bridge")
def _tile(p): return (math.floor(p[0]), math.floor(p[1]))
def clear_line(a, b):
    n = int(max(abs(b[0]-a[0]), abs(b[1]-a[1]))*3)+1
    return all(walkable(_tile((a[0]+(b[0]-a[0])*s/n, a[1]+(b[1]-a[1])*s/n))) for s in range(n+1))
wnodes, wtag, wlinks = [], [], set()
def wadd(p, tag=""):
    for i,q in enumerate(wnodes):
        if abs(q[0]-p[0])<0.6 and abs(q[1]-p[1])<0.6: return i
    wnodes.append(p); wtag.append(tag); return len(wnodes)-1
for k,(x0,y0,w_,h_),lab in ground:
    if k not in WANDER_STREETS or lab in ("Samurai courtyard (sand, gates front and back)", "Paddy lane", "Farm lane"): continue   # yards, not streets
    if w_ >= h_: line = [(x0+0.5+i, y0+h_/2) for i in range(0, w_, 4)] + [(x0+w_-0.5, y0+h_/2)]
    else:        line = [(x0+w_/2, y0+0.5+i) for i in range(0, h_, 4)] + [(x0+w_/2, y0+h_-0.5)]
    ids = [wadd(p) for p in line if walkable(_tile(p))]
    for a,b in zip(ids, ids[1:]):
        if clear_line(wnodes[a], wnodes[b]): wlinks.add((min(a,b),max(a,b)))
street_count = len(wnodes)
for a in range(street_count):
    for b in range(a+1, street_count):
        if math.dist(wnodes[a],wnodes[b]) <= 3.6 and clear_line(wnodes[a],wnodes[b]): wlinks.add((a,b))
def wlink_nearest(p, tag, reach):
    best = min(range(street_count), key=lambda i: math.dist(wnodes[i],p))
    assert math.dist(wnodes[best],p) <= reach and clear_line(wnodes[best],p), ("wander point not linked", tag, p)
    i = wadd(p, tag); wlinks.add((min(i,best),max(i,best)))
for b in B:
    if b[6] and IDS.get(b[0]):
        d = door(b); wlink_nearest((d[0]+0.5, d[1]+0.5), "Door:"+IDS[b[0]], 5)
for k,x,y in DECOR:
    if k == "Bench" and kind_at.get(_tile((x, y-1))) != "field": wlink_nearest((x, y-1), "Rest", 9)   # school ground benches: not for passers-by
    if k == "Fountain": wlink_nearest((x, y-1.5), "Rest", 9)
wadj = {i:set() for i in range(len(wnodes))}
for a,b in wlinks: wadj[a].add(b); wadj[b].add(a)
_seen, _st = set(), [0]
while _st:
    v = _st.pop()
    if v not in _seen: _seen.add(v); _st.extend(wadj[v])
assert len(_seen) == len(wnodes), ("wander network in pieces", len(_seen), len(wnodes))
with open(OUT+"/Town_Map_v2_wander.csv","w",newline="") as f:
    w = csv.writer(f)
    w.writerow(["Id","X","Y","Tag","Links"])
    for i,(x,y) in enumerate(wnodes): w.writerow([i, x, y, wtag[i], " ".join(str(j) for j in sorted(wadj[i]))])

# ---- picture
col = {"platform":"#9a9a96","hedge":"#3f6b35","farm":"#b8935a","bamboo":"#5f8f3a","grave":"#a9a9a0","paddy":"#9fcf9a","garden":"#7fb069",
       "oldstone":"#b8b2a6","footbridge":"#a9a9a0","yard":"#b5d48f","paved":"#cfcac0","rail":"#7d7068","river":"#7fb2dc","bridge":"#a9845c","path":"#e2cfa9","road":"#b9b5ad","plaza":"#d9cfc3","sidewalk":"#c4c8cf",
       "arcade":"#e3b98d","park":"#6fa65c","lot":"#a3a3a3","field":"#dcc08e","diamond":"#e8d4a8","schoolpave":"#c8c8c8","hill":"#9cc583","forest":"#4f7a45"}
bc = {"house":"#f1c46d","shop":"#e8896a","shotengai":"#e7a1c4","civic":"#91aee0","trash":"#4f7d4f"}
fig, ax = plt.subplots(figsize=(21,12.6), dpi=100)
ax.add_patch(Rectangle((W0,H0),W1-W0,H1-H0,color="#97c46d",zorder=0))
for k,(x0,y0,w_,h_),lab in ground:
    ax.add_patch(Rectangle((x0,y0),w_,h_,color=col[k],zorder=1))
    if lab: ax.text(x0+w_/2,y0+h_/2,lab,ha="center",va="center",fontsize=7,color="#3a3a3a",zorder=2)
for x in range(W0,W1+1): ax.plot([x,x],[H0,H1],color="#00000014",lw=0.4,zorder=2)
for y in range(H0,H1+1): ax.plot([W0,W1],[y,y],color="#00000014",lw=0.4,zorder=2)
for _,x0,y0,w_,h_ in CROSSINGS:
    ax.add_patch(Rectangle((x0,y0),w_,h_,facecolor="#f2d43a",edgecolor="#222",hatch="\\\\",lw=0.8,zorder=2.5))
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
for k,x,y in DECOR:
    assert k.startswith("ArcadeRoof") or (math.floor(x),math.floor(y)) not in occupied, ("decor inside a building", k, x, y)   # the lifted roof is drawn over the shop fronts
dc = {"BenchFront":"#a0703c","BenchBack":"#a0703c","Hedge":"#3f6b35","HedgeEndL":"#3f6b35","HedgeEndR":"#3f6b35","WallTile":"#7a7a7a","Stairs2":"#b0b0b0","UtilityPole":"#8a8a8a","TallBush":"#4c8a55","Conifer":"#2f5f3a","SmallTree":"#4c8a55","FlowerShrub":"#c07090","Net":"#4c8a55","SchoolGate":"#3f7d4f","FenceMesh":"#4c8a55","FenceWood":"#9a6b3f","VegPlot":"#6b8f3a","Fountain":"#7fc4e8","Bench":"#a0703c","VendingMachine":"#e04a6a","BikeRack":"#6d6d6d","Taxi":"#f2c037",
      "Lantern":"#c9c3b5","ShrineGate":"#d9472b"}
for k,x,y in DECOR:
    ax.add_patch(Rectangle((x-0.5,y-0.5),1,1,facecolor=dc.get(k,"#8a8a8a"),edgecolor="#222",lw=0.6,zorder=5.5))
    ax.text(x,y+0.95,k if k!="Bench" else "",ha="center",va="center",fontsize=4.5,zorder=5.6)
for x,y in SAKURA:
    ax.add_patch(Circle((x,y),0.9,facecolor="#f4b6c8",edgecolor="#b55a7a",lw=0.6,zorder=5))
for x,y in FOREST:
    ax.add_patch(Circle((x,y),0.9,facecolor="#2f5a33",edgecolor="#1c3a20",lw=0.6,zorder=5))
for x,y in PICNIC:
    ax.add_patch(Rectangle((x-1,y-0.75),2,1.5,facecolor="#5b8fd6",edgecolor="#333",lw=0.6,zorder=5))
for did,x,y in DOG_SPAWNS:
    ax.add_patch(Circle((x,y),0.6,facecolor="#8a5a2b",edgecolor="#333",lw=0.6,zorder=5))
for rid,x0,y0,w_,h_ in ROAD_WORKS:
    ax.add_patch(Rectangle((x0,y0),w_,h_,facecolor="#f39c34",edgecolor="#333",hatch="///",lw=0.6,zorder=5))
ax.set_xlim(W0,W1); ax.set_ylim(H0,H1); ax.set_aspect("equal")
ax.set_xticks(range(W0,W1+1,8)); ax.set_yticks(range(H0,H1+1,8)); ax.tick_params(labelsize=7)
ax.set_title("Otsukai town v5 (Takahashi) · 112x72 tiles · blue numbers = walking distance from the player's door (tiles)",fontsize=10,loc="left")
import matplotlib.patches as mp
handles=[mp.Patch(color=c,label=l) for l,c in [("House","#f1c46d"),("Shop","#e8896a"),("Shotengai","#e7a1c4"),("Public","#91aee0"),("Trash point","#4f7d4f"),("Postbox","#d64545"),("Bus stop","#2f6db5"),("Door (enter)","#6b4423"),("Door (decor)","#9a9a9a"),("Road works (one at a time)","#f39c34"),("Loose dog spawn","#8a5a2b"),("Level crossing","#f2d43a"),("Sakura","#f4b6c8"),("Picnic sheet (hanami)","#5b8fd6"),("House yard (hedge)","#b5d48f"),("Paved (shops, offices)","#cfcac0"),("Garden","#7fb069"),("Vegetable field","#b8935a"),("Rice paddy","#9fcf9a"),("Bamboo (solid)","#5f8f3a"),("Hedge / rail fence (solid)","#3f6b35"),("Graveyard","#a9a9a0")]]
ax.legend(handles=handles,loc="upper left",bbox_to_anchor=(1.01,1),fontsize=8,frameon=False)
plt.tight_layout(); plt.savefig(OUT+"/Town_Map_v2.png")
for b in sorted(B,key=lambda b: dist[b[0]]):
    if b[6] or b[0] in ("12a","4","28","29"): print(f"{b[0]:>4} {b[1]:<13} {dist[b[0]]:>3} tile  ~{dist[b[0]]/5:4.1f}s @speed5")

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
 ("Castle: lunch for grandpa", ["2","28","2"]),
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

# the ground tiles Unity paints (Town_Map_v2_tiles.csv) and the preview follow every layout change
import os; sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import render_town
render_town.render(os.path.join(render_town.HERE, "preview_town.png"))
print("tiles ->", os.path.join(render_town.HERE, "Town_Map_v2_tiles.csv"))
