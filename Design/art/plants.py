# Run from the repo root: python3 Design/art/plants.py  (G63 plants -> Assets/Art/TempSprites)
# Downscale a transparent Gemini plant with its own alpha (pixelize drops the light leaves), palette-map, add a ground shadow.
import sys
sys.path.insert(0, "Design/art")
from PIL import Image
from ground_tiles import to_palette
def plant(name, w, h, rx, ry=3):
    src = Image.open(f"Design/art/in/g63_{name}.png").convert("RGBA")
    a = src.split()[3].point(lambda v: 255 if v > 160 else 0); src.putalpha(a); src = src.crop(src.getbbox())
    s = min(w / src.width, (h - ry) / src.height)
    im = src.resize((max(1, round(src.width * s)), max(1, round(src.height * s))), Image.LANCZOS)
    rgb = to_palette(im.convert("RGB"), 24, hue=(name != "bamboo"))
    al = im.split()[3].point(lambda v: 255 if v > 128 else 0)
    out = Image.new("RGBA", (w, h)); x0 = (w - im.width) // 2; y0 = h - ry - im.height
    sh = Image.new("RGBA", (w, h)); from PIL import ImageDraw
    ImageDraw.Draw(sh).ellipse((w / 2 - w * rx, h - ry * 2 - 1, w / 2 + w * rx, h - 1), fill=(30, 32, 28, 130))   # centred on the foot row
    out.alpha_composite(sh); spr = rgb.convert("RGBA"); spr.putalpha(al); out.alpha_composite(spr, (x0, y0))
    return out
for name, file, w, h, rx in [("bamboo", "Temp_Bamboo", 64, 96, 0.32), ("pine", "Temp_ForestTree", 96, 96, 0.22), ("tree", "Temp_Tree", 96, 96, 0.22), ("sakura", "Temp_Sakura", 96, 96, 0.3), ("bush", "Temp_Bush", 32, 32, 0.4)]:
    plant(name, w, h, rx).save(f"Assets/Art/TempSprites/{file}.png")
