"""Run inside Blender (scripts off): renders the resting pose and the flying animation from a few angles, for checking by eye.
Usage: blender --background --factory-startup --disable-autoexec FILE.blend --python preview.py -- OUTDIR"""
import bpy, sys, os, math
from mathutils import Vector
out = sys.argv[sys.argv.index("--") + 1]
os.makedirs(out, exist_ok=True)
sc = bpy.context.scene
sc.render.engine = "BLENDER_WORKBENCH"
sc.render.resolution_x, sc.render.resolution_y = 640, 480
sc.render.image_settings.file_format = "PNG"
sc.display.shading.light = "STUDIO"
sc.display.shading.color_type = "SINGLE"
sc.display.shading.single_color = (0.75, 0.75, 0.8)
sc.display.shading.show_cavity = True
cam = bpy.data.objects.new("PreviewCam", bpy.data.cameras.new("PreviewCam"))
sc.collection.objects.link(cam); sc.camera = cam
cam.data.type = "ORTHO"
VIEWS = {"side": ((8, 0, 1), 3.6), "front": ((0, -8, 1), 6.4), "top": ((0, 0, 9), 6.4), "threequarter": ((5, -6, 3.5), 5.0)}

def shoot(tag, names):
    for n in names:
        pos, size = VIEWS[n]
        cam.location = pos; cam.data.ortho_scale = size
        cam.rotation_euler = (Vector((0, 0, 0.95)) - Vector(pos)).to_track_quat("-Z", "Y").to_euler()
        sc.render.filepath = os.path.join(out, f"{tag}_{n}.png")
        bpy.ops.render.render(write_still=True)

arms = [o for o in bpy.data.objects if o.type == "ARMATURE"]
print("=== REPORT")
for a in arms:
    ad = a.animation_data
    print(a.name, "action", ad.action.name if ad and ad.action else None, "nla", len(ad.nla_tracks) if ad else 0, "constraints", [(b.name, c.type) for b in a.pose.bones for c in b.constraints][:8])
    a.data.pose_position = "REST"
shoot("rest", ["side", "front", "top", "threequarter"])
for a in arms: a.data.pose_position = "POSE"
for f in (0, 8, 15, 22):
    sc.frame_set(f)
    shoot(f"fly{f:02d}", ["side", "front"])
print("=== END")
