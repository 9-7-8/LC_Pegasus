"""Run inside Blender (scripts off): tries ways of folding the wings and makes pictures of them.
Usage: blender --background --factory-startup --disable-autoexec FILE.blend --python fold_test.py -- OUTDIR"""
import bpy, sys, os
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from mathutils import Vector
import rig as R
out = sys.argv[sys.argv.index("--") + 1]; os.makedirs(out, exist_ok=True)
sc = bpy.context.scene
sc.render.engine = "BLENDER_WORKBENCH"; sc.render.resolution_x, sc.render.resolution_y = 560, 440; sc.render.image_settings.file_format = "PNG"
sh = sc.display.shading; sh.light = "STUDIO"; sh.color_type = "OBJECT"; sh.show_cavity = True
for o in bpy.data.objects:
    if o.type == "MESH": o.color = (0.45, 0.65, 0.95, 1) if o.name == "Mesh.001" else (0.8, 0.8, 0.8, 1)
cam = bpy.data.objects.new("PreviewCam", bpy.data.cameras.new("PreviewCam")); sc.collection.objects.link(cam); sc.camera = cam
cam.data.type = "ORTHO"; cam.data.ortho_scale = 3.4
VIEWS = {"side": (8, 0, 1), "front": (0, -8, 1), "top": (0, 0, 9), "back34": (5, 6, 4)}

def shoot(tag):
    for n, pos in VIEWS.items():
        cam.location = pos
        cam.rotation_euler = (Vector((0, 0.1, 0.95)) - Vector(pos)).to_track_quat("-Z", "Y").to_euler()
        sc.render.filepath = os.path.join(out, f"{tag}_{n}.png"); bpy.ops.render.render(write_still=True)

rig = R.Rig()
print("=== REPORT")
print("bones", len(rig.order), "| skeletons' own turn:", [tuple(round(x, 3) for x in m.to_euler()) for m in rig.base.values()])

def fold(arm=0, elbow=0, wrist=0, second=0, inner=0, fan=0, size=1.0, tilt=0):
    """The wing folds flat first (about Z), then the whole wing turns to lie along the side: tip back, trailing feathers down."""
    p = {
        "w:Bone.002": [("S", size), ("Z", arm), ("X", -90), ("Z", 90 + tilt)],
        "w:Bone.007": [("Z", elbow)], "w:Bone.003": [("Z", wrist)],
        "w:Bone.004": [("Z", second)], "w:Bone.013": [("Z", inner)],
    }
    for b, k in (("005", 0), ("008", 1), ("009", 2), ("010", 3)): p["w:Bone." + b] = [("Z", fan * k)]
    for b, k in (("006", 0), ("011", 1), ("012", 2)): p["w:Bone." + b] = [("Z", fan * k * 0.6)]
    return R.mirror(p)

TRIES = {
    "E": fold(size=0.7),
    "F": fold(wrist=60, fan=-10, size=0.7),
    "G": fold(arm=-30, elbow=40, wrist=50, second=-20, inner=-20, fan=-10, size=0.7),
    "H": fold(arm=-20, elbow=-20, wrist=90, second=-40, inner=-40, fan=-10, size=0.75),
    "I": fold(arm=-50, elbow=70, wrist=35, second=-40, inner=-30, fan=-14, size=0.7),
}
for tag, p in TRIES.items():
    rig.show(rig.solve(p)); shoot(tag); print("drawn", tag)
print("=== END")
