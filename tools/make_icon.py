"""python -I tools/make_icon.py <a game picture of a rider (21-sitting-looking-180.png)>
Makes release/icon.png (256 x 256, the size Thunderstore needs) from a real screenshot, cropped to the rider and pegasus.
It only crops and shrinks the picture."""
import os, sys
from PIL import Image

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
im = Image.open(sys.argv[1]).convert("RGB")
assert im.size == (1000, 750), im.size   # the size the test's pictures are, with the pegasus in the same place in each one
x, y, size = 480, 410, 680               # the middle of the picture, and how much to keep
box = (x - size // 2, y - size // 2, x + size // 2, y + size // 2)
assert box[0] >= 0 and box[1] >= 0 and box[2] <= 1000 and box[3] <= 750, box
icon = im.crop(box).resize((256, 256), Image.LANCZOS)
os.makedirs(os.path.join(ROOT, "release"), exist_ok=True)
out = os.path.join(ROOT, "release", "icon.png")
icon.save(out, optimize=True)
print(out, Image.open(out).size, os.path.getsize(out) // 1024, "KB")
