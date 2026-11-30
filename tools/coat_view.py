"""Run inside Blender (scripts off), with no file open: renders coats from tools/coat_preview on the exported model.
blender --background --factory-startup --disable-autoexec --python tools/coat_view.py -- pegasus.bytes DIR WINGS.jpg NAME[:r,g,b]...
NAME is a .png in DIR (the body's texture, the right way up), and r,g,b is the colour of its wings. Saves DIR/view_NAME.png."""
import bpy, sys, os, struct
from mathutils import Vector

src, out, wings, *names = sys.argv[sys.argv.index("--") + 1:]
f = open(src, "rb")
rd = lambda fmt: struct.unpack("<" + fmt, f.read(struct.calcsize("<" + fmt)))
text = lambda: f.read(rd("B")[0]).decode()
assert f.read(4) == b"PEG1"
for _ in range(rd("i")[0]): text(); rd("i"); rd("16f")
for o in list(bpy.data.objects): bpy.data.objects.remove(o)
sc = bpy.context.scene


def material(name, image=None, colour=(1, 1, 1), rough=0.75):
    m = bpy.data.materials.new(name); m.use_nodes = True
    n = m.node_tree.nodes; b = n["Principled BSDF"]; b.inputs["Roughness"].default_value = rough
    if image:
        t = n.new("ShaderNodeTexImage"); t.image = image
        mix = n.new("ShaderNodeMixRGB"); mix.blend_type = "MULTIPLY"; mix.inputs[0].default_value = 1; mix.inputs[2].default_value = (*colour, 1)
        m.node_tree.links.new(t.outputs[0], mix.inputs[1]); m.node_tree.links.new(mix.outputs[0], b.inputs["Base Color"])
    else: b.inputs["Base Color"].default_value = (*colour, 1)
    return m


parts = {}
for _ in range(rd("i")[0]):
    label = text(); n = rd("i")[0]; vs, uvs = [], []
    for _ in range(n):
        v = rd("8f"); rd("4B"); rd("4f")
        vs.append((-v[0], -v[2], v[1])); uvs.append((v[6], v[7]))   # Unity back to Blender
    k = rd("i")[0]; t = rd(f"{k}i")
    me = bpy.data.meshes.new(label); me.from_pydata(vs, [], [(t[i], t[i + 2], t[i + 1]) for i in range(0, k, 3)])
    layer = me.uv_layers.new()
    for l in me.loops: layer.data[l.index].uv = uvs[l.vertex_index]
    for p in me.polygons: p.use_smooth = True
    o = bpy.data.objects.new(label, me); sc.collection.objects.link(o); parts[label] = o
parts["eyes"].data.materials.append(material("eyes", colour=(0.01, 0.01, 0.01), rough=0.1))
# fold the wings up out of the way: these pictures are for the body
parts["wings"].scale = (0.32, 0.32, 0.32); parts["wings"].location = (0, -0.05, 1.02)

sc.render.engine = "BLENDER_EEVEE_NEXT"; sc.render.resolution_x, sc.render.resolution_y = 560, 460; sc.render.resolution_percentage = 100
sc.render.image_settings.file_format = "PNG"; sc.view_settings.view_transform = "Standard"
sc.world = bpy.data.worlds.new("w"); sc.world.use_nodes = True
sc.world.node_tree.nodes["Background"].inputs[0].default_value = (0.36, 0.42, 0.40, 1); sc.world.node_tree.nodes["Background"].inputs[1].default_value = 0.9
sun = bpy.data.objects.new("Sun", bpy.data.lights.new("Sun", "SUN")); sc.collection.objects.link(sun); sun.data.energy = 2.6; sun.rotation_euler = (0.7, 0.35, 0.8)
cam = bpy.data.objects.new("Cam", bpy.data.cameras.new("Cam")); sc.collection.objects.link(cam); sc.camera = cam
cam.data.type = "ORTHO"; cam.data.ortho_scale = 2.75
cam.location = Vector((5, -4.4, 2.2)); cam.rotation_euler = (Vector((0, 0.0, 0.92)) - cam.location).to_track_quat("-Z", "Y").to_euler()
for item in names:
    name, _, rgb = item.partition(":")
    col = tuple(float(x) ** 2.2 for x in rgb.split(",")) if rgb else (1, 1, 1)
    for label, m in (("body", material(name, bpy.data.images.load(os.path.join(out, name + ".png")))), ("wings", material(name + "w", bpy.data.images.load(os.path.abspath(wings)), col))):
        parts[label].data.materials.clear(); parts[label].data.materials.append(m)
    sc.render.filepath = os.path.join(out, "view_" + name + ".png"); bpy.ops.render.render(write_still=True)
print("=== rendered", len(names))
