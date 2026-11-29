"""python tools/make_wings.py OUT.png
Paints the wings' texture with code alone: no pictures go into it. It's laid out for the model's own wing texture map, where the
front edge runs along the top, and the feathers fan out from it towards the bottom and right."""
import sys
import numpy as np
from PIL import Image, ImageFilter

N = 1024
y, x = np.mgrid[0:N, 0:N].astype(np.float64) / N     # x to the right, y down
rng = np.random.default_rng(937)

# Feathers fan out from a point above the front edge. "turn" goes round it and "far" goes away from it.
px, py = 0.22, -0.10
dx, dy = x - px, y - py
far = np.hypot(dx, dy)
turn = np.arctan2(dy, dx)

img = np.zeros((N, N, 3)) + np.array([0.925, 0.920, 0.910])


def rows(width, length, start, end, dark):
    """One layer of overlapping feathers: each has a pale shaft, darker edges and a rounded tip."""
    global img
    band = np.floor((far - start) / length)
    shift = (band % 2) * 0.5
    f = turn / width + shift
    along = ((far - start) / length) % 1.0
    across = (f % 1.0) - 0.5                           # -0.5 to 0.5 across a feather
    k = (np.floor(f).astype(int) * 73 + band.astype(int) * 151) % 997
    tone = rng.uniform(-0.022, 0.022, 997)[k]          # each feather is slightly different
    edge = np.clip((np.abs(across) - 0.36) / 0.14, 0, 1) ** 1.5
    tip = np.clip((along + 0.45 * across ** 2 * 4 - 0.80) / 0.20, 0, 1) ** 1.6
    shaft = np.exp(-(across / 0.035) ** 2) * (1 - along) * 0.8
    barbs = np.sin((along * length * 620 + np.abs(across) * width * 560)) * 0.007
    shade = 1 + tone + barbs - dark * np.maximum(edge * 0.7, tip) + 0.030 * shaft
    use = np.clip((far - start) / 0.03, 0, 1) * np.clip((end - far) / 0.03, 0, 1)
    img = img * (1 - use[..., None]) + img * shade[..., None] * use[..., None]


rows(0.075, 0.055, 0.00, 0.60, 0.16)     # small feathers near the front edge
rows(0.060, 0.120, 0.52, 0.80, 0.15)     # middle ones
rows(0.048, 0.900, 0.72, 1.60, 0.17)     # long flight feathers

# A little warmer towards the tips, with soft cloudy variation so it isn't flat
warm = np.clip((far - 0.6) / 0.6, 0, 1)[..., None]
img = img * (1 - warm * np.array([0.00, 0.012, 0.035]))
cloud = Image.fromarray((rng.random((24, 24)) * 255).astype(np.uint8)).resize((N, N), Image.BICUBIC)
img *= 1 + (np.asarray(cloud)[..., None] / 255.0 - 0.5) * 0.030

out = Image.fromarray((np.clip(img, 0, 1) * 255).astype(np.uint8)).filter(ImageFilter.GaussianBlur(0.6))
out.save(sys.argv[1], optimize=True)
print("painted", out.size)
