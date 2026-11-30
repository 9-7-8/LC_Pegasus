"""Run inside Blender: makes the mod's small models, in the same format as the jar (see export_jar.py), each 1 m tall.
Usage: blender --background --factory-startup --disable-autoexec --python export_goods.py -- BAG.glb OUTDIR [PICTURE.png]

saddlebag_icon.png and carrot_icon.png are pictures of two of them, for the game's inventory.
bag.bytes is Quaternius's bag. carrot.bytes and haynet.bytes are made here with code, using nothing else."""
import bpy, sys, os, struct, math, random
from mathutils import Matrix, Vector
args = sys.argv[sys.argv.index("--") + 1:]
src, out = args[:2]
picture = args[2] if len(args) > 2 else None
K = Matrix(((-1, 0, 0), (0, 0, 1), (0, -1, 0)))   # Blender to Unity


def material(name, colour):
    m = bpy.data.materials.get(name) or bpy.data.materials.new(name)
    m.use_nodes = True; m.node_tree.nodes["Principled BSDF"].inputs["Base Color"].default_value = (*colour, 1)
    m.node_tree.nodes["Principled BSDF"].inputs["Roughness"].default_value = 0.8
    return m


def add(name, verts, faces, mat, smooth=True):
    me = bpy.data.meshes.new(name); me.from_pydata(verts, [], faces); me.validate(); me.update()
    for p in me.polygons: p.use_smooth = smooth
    o = bpy.data.objects.new(name, me); bpy.context.scene.collection.objects.link(o); me.materials.append(mat)
    return o


def tube(points, r, sides=5):
    """A thin rope through these points."""
    vs, fs = [], []
    for i, p in enumerate(points):
        a, b = points[max(0, i - 1)], points[min(len(points) - 1, i + 1)]
        d = (b - a).normalized(); s = d.cross(Vector((0, 0, 1)) if abs(d.z) < 0.9 else Vector((1, 0, 0))).normalized(); t = d.cross(s)
        for k in range(sides):
            an = 2 * math.pi * k / sides; vs.append(p + (s * math.cos(an) + t * math.sin(an)) * r)
        if i:
            for k in range(sides):
                n = (k + 1) % sides; q = (i - 1) * sides
                fs.append((q + k, q + n, i * sides + n, i * sides + k))
    return vs, fs


def join(bits):
    vs, fs = [], []
    for v, f in bits:
        n = len(vs); vs += v; fs += [tuple(n + i for i in x) for x in f]
    return vs, fs


def carrot():
    rnd = random.Random(4); orange = material("Carrot", (0.82, 0.20, 0.02)); green = material("Leaves", (0.07, 0.26, 0.04))
    rings, sides, vs, fs = 22, 14, [], []
    for i in range(rings + 1):
        t = i / rings
        r = 0.115 * (t ** 0.62) * (1 if t < 0.93 else 1 - ((t - 0.93) / 0.07) ** 2 * 0.65) * (1 + rnd.uniform(-0.035, 0.03)) + 0.004
        bend = 0.03 * math.sin(t * 2.6)
        for k in range(sides):
            a = 2 * math.pi * k / sides; vs.append((bend + r * math.cos(a), r * math.sin(a), 0.68 * t))
        if i:
            for k in range(sides):
                n = (k + 1) % sides; q = (i - 1) * sides
                fs.append((q + k, q + n, i * sides + n, i * sides + k))
    fs += [tuple(reversed(range(sides))), tuple(range(rings * sides, (rings + 1) * sides))]
    objs = [add("CarrotRoot", vs, fs, orange)]
    bits = []
    for n in range(9):
        a = 2 * math.pi * n / 9 + rnd.uniform(-0.3, 0.3); lean = rnd.uniform(0.05, 0.17); tall = rnd.uniform(0.23, 0.32)
        stem = [Vector((0.02 + math.cos(a) * lean * t * t, math.sin(a) * lean * t * t, 0.66 + tall * t)) for t in (0, 0.35, 0.7, 1)]
        bits.append(tube(stem, 0.006, 4))
        for t in (0.45, 0.6, 0.75, 0.88, 1.0):   # small leaves up each stem
            p = Vector((0.02 + math.cos(a) * lean * t * t, math.sin(a) * lean * t * t, 0.66 + tall * t))
            for side in (-1, 1):
                d = Vector((math.cos(a + side * 1.2), math.sin(a + side * 1.2), 0.6)).normalized() * 0.055
                w = d.cross(Vector((0, 0, 1))).normalized() * 0.014
                up = Vector((0, 0, 0.004))
                bits.append(([p, p + d * 0.5 + w, p + d, p + d * 0.5 - w, p + d * 0.5 + up], [(0, 1, 4), (1, 2, 4), (2, 3, 4), (3, 0, 4), (0, 3, 2, 1)]))
    objs.append(add("CarrotLeaves", *join(bits), green, False))
    return objs


def haynet():
    rnd = random.Random(9)
    hay, rope, iron = material("Hay", (0.50, 0.36, 0.11)), material("Net", (0.045, 0.10, 0.17)), material("Hook", (0.10, 0.10, 0.11))
    # a full net's shape: how wide it is at each height
    top, low = 0.80, 0.02
    def wide(t): return 0.27 * math.sin(math.pi * min(1, t * 1.02) ** 0.80) ** 0.62 + 0.012   # t: 0 at the bottom, 1 at the neck
    def at(t, a, k=1.0): return Vector((math.cos(a) * wide(t) * k, math.sin(a) * wide(t) * k, low + (top - low) * t))
    rings, sides, vs, fs = 14, 20, [], []
    for i in range(rings + 1):
        for s in range(sides): vs.append(at(0.02 + 0.93 * i / rings, 2 * math.pi * s / sides, 0.90 + rnd.uniform(-0.07, 0.05)))
        if i:
            for s in range(sides):
                n = (s + 1) % sides; q = (i - 1) * sides
                fs.append((q + s, q + n, i * sides + n, i * sides + s))
    fs += [tuple(reversed(range(sides))), tuple(range(rings * sides, (rings + 1) * sides))]
    bits = [(vs, fs)]
    for _ in range(420):   # straws poking out through the net
        t, a = rnd.uniform(0.05, 0.93), rnd.uniform(0, 2 * math.pi)
        p = at(t, a, 0.86); o = Vector((math.cos(a), math.sin(a), rnd.uniform(-0.9, 0.5)))
        d = (o + Vector([rnd.uniform(-0.9, 0.9) for _ in range(3)])).normalized() * rnd.uniform(0.06, 0.13)
        w = d.cross(Vector((0.3, 0.2, 1))).normalized() * 0.0035; h = d.cross(w).normalized() * 0.0035
        bits.append(([p - w, p + w, p + h, p + d], [(0, 1, 3), (1, 2, 3), (2, 0, 3), (0, 2, 1)]))
    objs = [add("HayInside", *join(bits), hay, False)]
    # the net: ropes that spiral up both ways, so they cross in diamonds
    bits = []
    for n in range(11):
        for way in (-1, 1):
            bits.append(tube([at(t / 16, 2 * math.pi * n / 11 + way * 1.5 * t / 16, 1.0) for t in range(17)], 0.0055, 4))
    bits.append(tube([Vector((0.035 * math.cos(a / 8 * 2 * math.pi), 0.035 * math.sin(a / 8 * 2 * math.pi), top)) for a in range(9)], 0.011, 5))
    bits.append(tube([Vector((0, 0, top - 0.01)), Vector((0.006, 0, 0.87)), Vector((0, 0, 0.95))], 0.010, 5))
    objs.append(add("NetRopes", *join(bits), rope))
    ring = [Vector((0.028 * math.cos(a / 12 * 2 * math.pi), 0, 0.965 + 0.028 * math.sin(a / 12 * 2 * math.pi))) for a in range(13)]
    objs.append(add("NetHook", *join([tube(ring, 0.007, 5), tube([Vector((0, 0.05, 0.993)), Vector((0, -0.02, 0.993))], 0.007, 5)]), iron))
    return objs


def save(objs, path):
    bpy.context.view_layer.update()
    parts = {}
    for o in objs:
        me = o.data; me.calc_loop_triangles(); nm = o.matrix_world.to_3x3().inverted().transposed()
        for t in me.loop_triangles:
            m = me.materials[t.material_index]
            vs, tris, key = parts.setdefault(m.name, ([], [], {}))
            c = []
            for l in t.loops:
                vi = me.loops[l].vertex_index; n = (nm @ Vector(me.corner_normals[l].vector)).normalized()
                k = (o.name, vi, tuple(round(x, 3) for x in n))
                if k not in key:
                    key[k] = len(vs); vs.append((K @ (o.matrix_world @ me.vertices[vi].co), K @ n))
                c.append(key[k])
            tris += [c[0], c[2], c[1]]
    every = [v[0] for vs, _, _ in parts.values() for v in vs]
    lo = [min(p[i] for p in every) for i in range(3)]; hi = [max(p[i] for p in every) for i in range(3)]
    size = hi[1] - lo[1]; mid = Vector(((lo[0] + hi[0]) / 2, lo[1], (lo[2] + hi[2]) / 2))
    with open(path, "wb") as f:
        w = lambda fmt, *a: f.write(struct.pack("<" + fmt, *a))
        f.write(b"MSH1"); w("i", len(parts))
        for name, (vs, tris, _) in parts.items():
            col = tuple(bpy.data.materials[name].node_tree.nodes["Principled BSDF"].inputs["Base Color"].default_value)
            e = name.encode(); w("B", len(e)); f.write(e); w("4f", *col)
            w("i", len(vs))
            for p, n in vs: w("6f", *((p - mid) / size), *n)
            w("i", len(tris)); w(f"{len(tris)}i", *tris)
            print(f"=== {os.path.basename(path)} {name}: {len(vs)} vertices, {len(tris) // 3} triangles, colour {[round(x, 3) for x in col[:3]]}")
    print(f"=== {os.path.basename(path)}: {(hi[0] - lo[0]) / size:.2f} wide and {(hi[2] - lo[2]) / size:.2f} deep for each 1 of height, {os.path.getsize(path)} bytes")
    return size


for o in list(bpy.data.objects): bpy.data.objects.remove(o)
bpy.ops.import_scene.gltf(filepath=src)
bag = [o for o in bpy.data.objects if o.type == "MESH"]
goods = {"bag": bag, "carrot": carrot(), "haynet": haynet()}
sizes = {n: save(objs, os.path.join(out, n + ".bytes")) for n, objs in goods.items()}

sc = bpy.context.scene
sc.render.engine = "BLENDER_EEVEE_NEXT"; sc.view_settings.view_transform = "Standard"
cam = bpy.data.objects.new("IconCam", bpy.data.cameras.new("IconCam")); sc.collection.objects.link(cam); sc.camera = cam
cam.data.type = "ORTHO"
light = bpy.data.objects.new("IconSun", bpy.data.lights.new("IconSun", "SUN")); sc.collection.objects.link(light); light.data.energy = 6; light.rotation_euler = (0.6, 0.3, 0.4)
sc.render.film_transparent = True; sc.render.image_settings.color_mode = "RGBA"; sc.render.resolution_x = sc.render.resolution_y = 128
for n, file in (("bag", "saddlebag_icon.png"), ("carrot", "carrot_icon.png")):
    for other, objs in goods.items():
        for o in objs: o.hide_render = other != n
    pts = [o.matrix_world @ v.co for o in goods[n] for v in o.data.vertices]
    lo = Vector([min(q[i] for q in pts) for i in range(3)]); hi = Vector([max(q[i] for q in pts) for i in range(3)])
    mid = (lo + hi) / 2; cam.data.ortho_scale = max(hi - lo) * 1.12
    cam.location = mid + Vector((-1.2, -5, 1.6)); cam.rotation_euler = (mid - cam.location).to_track_quat("-Z", "Y").to_euler()
    sc.render.filepath = os.path.abspath(os.path.join(out, file)); bpy.ops.render.render(write_still=True)
for objs in goods.values():
    for o in objs: o.hide_render = False
bpy.data.objects.remove(light); sc.render.film_transparent = False

if picture:
    for i, (n, objs) in enumerate(goods.items()):
        for o in objs:
            if o.parent is None: o.matrix_world = Matrix.Translation((i * 1.1 - 1.1, 0, 0)) @ Matrix.Scale(1 / sizes[n], 4) @ o.matrix_world
    sc.render.engine = "BLENDER_EEVEE_NEXT"; sc.render.resolution_x, sc.render.resolution_y = 1200, 600; sc.view_settings.view_transform = "Standard"
    sc.world = bpy.data.worlds.new("w"); sc.world.use_nodes = True
    sc.world.node_tree.nodes["Background"].inputs[0].default_value = (0.36, 0.42, 0.40, 1)
    sun = bpy.data.objects.new("Sun", bpy.data.lights.new("Sun", "SUN")); sc.collection.objects.link(sun); sun.data.energy = 3; sun.rotation_euler = (0.7, 0.35, 0.5)
    cam = bpy.data.objects.new("Cam", bpy.data.cameras.new("Cam")); sc.collection.objects.link(cam); sc.camera = cam
    cam.data.type = "ORTHO"; cam.data.ortho_scale = 3.7
    target = Vector((0, 0, 0.35)); cam.location = target + Vector((0, -5, 1.4)); cam.rotation_euler = (target - cam.location).to_track_quat("-Z", "Y").to_euler()
    sc.render.filepath = picture; bpy.ops.render.render(write_still=True)
