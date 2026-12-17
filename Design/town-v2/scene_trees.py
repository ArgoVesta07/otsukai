"""Writes the trees and decor as they stand in Assets/Scenes/MainScene.unity ("Town Trees", with Oput's hand edits:
moves, copies, deletions) to a CSV like Town_Map_v2_trees.csv, so previews show the town as it is in Unity:
    python3 Design/town-v2/scene_trees.py out.csv
    OTSUKAI_TREES=out.csv python3 Design/town-v2/render_town.py preview.png
"""
import csv, glob, os, re, sys
from PIL import Image

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))

def main(out):
    txt = open(os.path.join(ROOT, "Assets", "Scenes", "MainScene.unity"), encoding="utf-8").read()
    docs = re.split(r"^--- !u!(\d+) &(\d+).*$", txt, flags=re.M)
    objs = {docs[i + 1]: (docs[i], docs[i + 2]) for i in range(1, len(docs), 3)}
    go = {f: ((re.search(r"m_Name: (.*)", b) or re.search("()", "")).group(1), "m_IsActive: 0" not in b) for f, (t, b) in objs.items() if t == "1"}
    sprite = {}   # GameObject -> sprite guid
    for f, (t, b) in objs.items():
        m, s = re.search(r"m_GameObject: \{fileID: (\d+)", b), re.search(r"m_Sprite: \{fileID: -?\d+, guid: (\w+)", b)
        if t == "212" and m and s and "m_Enabled: 1" in b: sprite[m.group(1)] = s.group(1)
    tf = {}
    for f, (t, b) in objs.items():
        if t != "4": continue
        g, p, par = (re.search(r, b) for r in (r"m_GameObject: \{fileID: (\d+)", r"m_LocalPosition: \{x: ([-\d.e]+), y: ([-\d.e]+)", r"m_Father: \{fileID: (\d+)"))
        if g and p and par: tf[f] = (g.group(1), float(p.group(1)), float(p.group(2)), par.group(1))   # prefab stubs have no position
    png = {}
    for meta in glob.glob(os.path.join(ROOT, "Assets", "Art", "TempSprites", "*.png.meta")):
        guid = re.search(r"guid: (\w+)", open(meta).read()).group(1)
        png[guid] = meta[:-5]
    root = next(f for f, v in tf.items() if go.get(v[0], ("",))[0] == "Town Trees")
    rows = []
    for f, (g, x, y, par) in tf.items():
        if par != root or not go.get(g, ("", False))[1]: continue
        for vf, (vg, vx, vy, vpar) in tf.items():
            if vpar == f and go.get(vg, ("", False))[1] and sprite.get(vg) in png:
                path = png[sprite[vg]]; h = Image.open(path).height / 32
                kind = os.path.basename(path)[5:-4]
                rows.append([kind, round(tf[root][1] + x + vx, 3), round(tf[root][2] + y + vy - h / 2 + 0.5, 3)])
    with open(out, "w", newline="") as fh:
        w = csv.writer(fh); w.writerow(["Kind", "X", "Y"]); w.writerows(rows)
    print(len(rows), "objects from the scene ->", out)

if __name__ == "__main__":
    main(sys.argv[1])
