"""Run inside Blender (scripts off): measures where the wings join the body, at rest and through the flying animation,
and (with an output folder) takes close-up pictures. Changes and saves nothing.
Usage: blender --background --factory-startup --disable-autoexec FILE.blend --python wing_check.py -- [OUTDIR]"""
import bpy, sys, os
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from mathutils import Vector
import rig as R, clips as C
args = sys.argv[sys.argv.index("--") + 1:]
rig = R.Rig()
print("=== REPORT")
print("the wings hang from", rig.wing_parent, "| their skeleton's own turn at rest:", [round(x, 3) for x in rig.base[rig.wings].to_euler()])
body = bpy.data.objects["Mesh.003"]
pts = [body.matrix_world @ v.co for v in body.data.vertices]
wings = bpy.data.objects["Mesh.001"]
for o in (rig.body, rig.wings): o.data.pose_position = "REST"
bpy.context.view_layer.update()
wp = [wings.matrix_world @ v.co for v in wings.data.vertices]
inner = sorted((p for p in wp if p.x > 0), key=lambda p: p.x)[:60]
print("wing's inner edge at rest: x %.2f to %.2f, y %.2f to %.2f, z %.2f to %.2f" % (
    min(p.x for p in inner), max(p.x for p in inner), min(p.y for p in inner), max(p.y for p in inner), min(p.z for p in inner), max(p.z for p in inner)))
print("the body, slice by slice (y: bottom to top; half-width at each height):")
for y in (-0.4, -0.3, -0.2, -0.1, 0.0, 0.1, 0.2):
    s = [p for p in pts if abs(p.y - y) < 0.05 and p.z > 0.6]
    if not s: continue
    row = []
    for z in (0.8, 0.9, 1.0, 1.1, 1.2, 1.3):
        w = [abs(p.x) for p in s if abs(p.z - z) < 0.06]
        row.append("z%.1f: %.2f" % (z, max(w)) if w else "z%.1f: -" % z)
    print("  y %+.1f: %.2f to %.2f | %s" % (y, min(p.z for p in s), max(p.z for p in s), ", ".join(row)))
for o in (rig.body, rig.wings): o.data.pose_position = "POSE"
# Through the flying animation: how far each wing's base moves compared with the back it should be fixed to
print("flying: each wing's base compared with the front of the back (0 = it stays fixed to it)")
B = rig.wing_parent
for wing in ("w:Bone.034", "w:Bone.001", "w:Bone.017"):
    rel0 = rig.rest[B].inverted() @ rig.rest[wing].translation
    out = []
    for f in range(0, 30, 3):
        w = rig.flying(f)
        d = (w[B].inverted() @ w[wing].translation) - rel0
        out.append("%.2f" % d.length)
    print("  %s: %s" % (wing, " ".join(out)))
w0 = [rig.flying(f) for f in range(0, 30, 5)]
print("front of the back, height:", " ".join("%.2f" % w["b:Bone.001"].translation.z for w in w0), "(rest %.2f)" % rig.rest["b:Bone.001"].translation.z)
print("wing base, height:        ", " ".join("%.2f" % w["w:Bone.001"].translation.z for w in w0), "(rest %.2f)" % rig.rest["w:Bone.001"].translation.z)

if args:
    out = args[0]; os.makedirs(out, exist_ok=True)
    CL = C.build(rig)
    sc = bpy.context.scene
    sc.render.engine = "BLENDER_WORKBENCH"; sc.render.resolution_x, sc.render.resolution_y = 560, 440; sc.render.image_settings.file_format = "PNG"
    sh = sc.display.shading; sh.light = "STUDIO"; sh.color_type = "OBJECT"; sh.show_cavity = True
    for o in bpy.data.objects:
        if o.type == "MESH": o.color = (0.45, 0.65, 0.95, 1) if o.name == "Mesh.001" else (0.8, 0.8, 0.8, 1)
    cam = bpy.data.objects.new("PreviewCam", bpy.data.cameras.new("PreviewCam")); sc.collection.objects.link(cam); sc.camera = cam
    cam.data.type = "ORTHO"; cam.data.ortho_scale = 2.9
    for name, t in (("idle", 0.0), ("glide", 0.0), ("fly", 0.0), ("fly", 0.25), ("fly", 0.5), ("fly", 0.75), ("gallop", 0.5), ("hover", 0.5)):
        rig.show(CL[name][2](t))
        for view, pos in (("side", (8, -0.6, 1.6)), ("front", (1.2, -8, 1.8))):
            cam.location = pos; cam.rotation_euler = (Vector((0, 0, 1.0)) - Vector(pos)).to_track_quat("-Z", "Y").to_euler()
            sc.render.filepath = os.path.join(out, "%s%02d_%s.png" % (name, t * 100, view)); bpy.ops.render.render(write_still=True)
print("=== END")
