"""Run inside Blender (scripts off): pictures of the pegasus with this wing texture, open and folded.
Usage: blender --background --factory-startup --disable-autoexec FILE.blend --python wing_view.py -- WINGS.png OUTDIR"""
import bpy, sys, os
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from mathutils import Vector
import rig as R, clips as C
tex, out = sys.argv[sys.argv.index("--") + 1:]
os.makedirs(out, exist_ok=True)
rig = R.Rig(); CL = C.build(rig)
def material(name, colour, image=None):
    m = bpy.data.materials.new(name); m.use_nodes = True
    b = next(n for n in m.node_tree.nodes if n.type == "BSDF_PRINCIPLED")
    b.inputs["Base Color"].default_value = colour; b.inputs["Roughness"].default_value = 0.95
    if image:
        t = m.node_tree.nodes.new("ShaderNodeTexImage"); t.image = bpy.data.images.load(image)
        m.node_tree.links.new(t.outputs["Color"], b.inputs["Base Color"])
    return m
for name, mat in (("Mesh.003", material("body", (0.8, 0.8, 0.83, 1))), ("Mesh.001", material("wings", (1, 1, 1, 1), tex)), ("Mesh", material("eyes", (0.03, 0.02, 0.02, 1)))):
    o = bpy.data.objects[name]; o.data.materials.clear(); o.data.materials.append(mat)
for o in list(bpy.data.objects):
    if o.type in ("LIGHT", "CAMERA"): bpy.data.objects.remove(o)
sc = bpy.context.scene
sc.render.engine = "BLENDER_EEVEE_NEXT"; sc.render.resolution_x, sc.render.resolution_y = 800, 620; sc.render.image_settings.file_format = "PNG"
sc.view_settings.view_transform = "Standard"
w = bpy.data.worlds.new("W"); sc.world = w; w.use_nodes = True
w.node_tree.nodes["Background"].inputs[0].default_value = (0.32, 0.38, 0.45, 1); w.node_tree.nodes["Background"].inputs[1].default_value = 0.7
sun = bpy.data.objects.new("Sun", bpy.data.lights.new("Sun", "SUN")); sun.data.energy = 2.2; sun.rotation_euler = (0.7, 0.35, 0.5); sc.collection.objects.link(sun)
cam = bpy.data.objects.new("Cam", bpy.data.cameras.new("Cam")); sc.collection.objects.link(cam); sc.camera = cam
for tag, clip, t, pos, size in (("open", "glide", 0.0, (3.2, -4.6, 4.4), 5.6), ("folded", "idle", 0.0, (6, -1.6, 2.2), 2.9), ("up", "fly", 0.5, (5, -5, 2.5), 5.0)):
    rig.show(CL[clip][2](t))
    cam.data.type = "ORTHO"; cam.data.ortho_scale = size
    cam.location = pos; cam.rotation_euler = (Vector((0, 0, 1.05)) - Vector(pos)).to_track_quat("-Z", "Y").to_euler()
    sc.render.filepath = os.path.join(out, tag + ".png"); bpy.ops.render.render(write_still=True)
print("=== DONE")
