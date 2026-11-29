"""Puts preview pictures together in one image. Usage: python -I sheet.py DIR COLUMNS OUT.png name1 name2 ... (names without .png)"""
import os, sys
from PIL import Image, ImageDraw
d, cols, out, names = sys.argv[1], int(sys.argv[2]), sys.argv[3], sys.argv[4:]
W, H = 440, 346
sh = Image.new("RGB", (W * cols, H * ((len(names) + cols - 1) // cols)))
for i, n in enumerate(names):
    im = Image.open(os.path.join(d, n + ".png")).convert("RGB").resize((W, H))
    ImageDraw.Draw(im).text((6, 6), n, fill=(255, 255, 0))
    sh.paste(im, ((i % cols) * W, (i // cols) * H))
sh.save(out); print("sheet", sh.size)
