"""Run inside Blender (scripts off): makes previews of every animation, or exports the pegasus for the mod.
Usage: blender --background --factory-startup --disable-autoexec FILE.blend --python export.py -- preview OUTDIR
                                                                                          ... -- export OUT.bytes

The file (little-endian; strings are a length byte then UTF-8; Unity axes: X right, Y up, Z forwards):
  "PEG1", bones (int): name, parent (int, -1 = none), bind place (16 floats, row by row)
  parts (int): name, vertices (int): position, normal, uv (8 floats), 4 bones (4 bytes), 4 weights (4 floats); corners (int): ints
  clips (int): name, seconds (float), loops (byte), frames (int), then per frame, per bone: position, rotation xyzw, scale (8 floats)
"""
import bpy, sys, os, struct, math
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from mathutils import Vector, Matrix
import rig as R, clips as C

args = sys.argv[sys.argv.index("--") + 1:]
mode, out = args[0], args[1]
rig = R.Rig()
CLIPS = C.build(rig)
HOOVES = ["b:Bone.025", "b:Bone.032", "b:Bone.022", "b:Bone.029"]
FPS = 24
PICS = 4


def sample(name, t):
    return CLIPS[name][2](t)


def hoof_low(world):
    """The lowest hoof tip, compared with the resting pose (0 = on the ground)."""
    def tip(n, places):
        o, b = rig.where[n]
        return (places[n] @ Vector((0, o.data.bones[b].length, 0))).z
    return min(tip(n, world) for n in HOOVES) - min(tip(n, rig.rest) for n in HOOVES)


def lift(world, dz):
    m = Matrix.Translation((0, 0, dz))
    return {n: m @ w for n, w in world.items()}

# Put the gallop's lowest hoof on the ground, and keep grounded clips' lowest hoof there in every frame
def frames_of(name):
    secs, loop, _ = CLIPS[name]
    n = max(2, round(secs * FPS))
    fs = [sample(name, i / n if loop else i / (n - 1)) for i in range(n)]
    if name == "gallop":
        low = min(hoof_low(f) for f in fs); fs = [lift(f, -low) for f in fs]
    if name in ("idle", "graze"):
        fs = [lift(f, -hoof_low(f)) for f in fs]
    return fs

print("=== REPORT")
ALL = {n: frames_of(n) for n in CLIPS}
for n, fs in ALL.items():
    lows = [hoof_low(f) for f in fs]
    print(f"{n}: {len(fs)} frames, lowest hoof {min(lows):.2f} to {max(lows):.2f}")

# How far each planted hoof joint strays from where it should be in the walk (0 = no sliding or sinking)
worst = 0.0
n_w = len(ALL["walk"])
for names, start in ((C.HIND["L"], 0), (C.FRONT["L"], .25), (C.HIND["R"], .5), (C.FRONT["R"], .75)):
    for i, f in enumerate(ALL["walk"]):
        ph = (i / n_w - start) % 1.0
        if ph < C.DOWN:
            want = rig.rest[names[2]].translation + Vector((0, -C.REACH + 2 * C.REACH * ph / C.DOWN, 0))
            worst = max(worst, (f[names[2]].translation - want).length)
print(f"walk: planted hooves are at most {worst * 100:.1f} cm out; matching speed {C.WALK_SPEED:.3f} units/s")

if mode == "preview":
    os.makedirs(out, exist_ok=True)
    sc = bpy.context.scene
    sc.render.engine = "BLENDER_WORKBENCH"; sc.render.resolution_x, sc.render.resolution_y = 560, 440; sc.render.image_settings.file_format = "PNG"
    sh = sc.display.shading; sh.light = "STUDIO"; sh.color_type = "OBJECT"; sh.show_cavity = True
    for o in bpy.data.objects:
        if o.type == "MESH": o.color = (0.45, 0.65, 0.95, 1) if o.name == "Mesh.001" else (0.8, 0.8, 0.8, 1)
    bpy.ops.mesh.primitive_plane_add(size=5, location=(0, 0, -0.03)); bpy.context.object.color = (0.25, 0.4, 0.25, 1)
    cam = bpy.data.objects.new("PreviewCam", bpy.data.cameras.new("PreviewCam")); sc.collection.objects.link(cam); sc.camera = cam
    cam.data.type = "ORTHO"; cam.data.ortho_scale = 4.4
    pos = Vector((7, -3.2, 2.6))
    cam.location = pos; cam.rotation_euler = (Vector((0, 0, 0.9)) - pos).to_track_quat("-Z", "Y").to_euler()
    for n, fs in ALL.items():
        if len(args) > 2 and n not in args[2:]: continue
        for k in range(PICS):
            rig.show(fs[round(k * (len(fs) - 1) / (PICS - 1)) if not CLIPS[n][1] else (k * len(fs)) // PICS])
            sc.render.filepath = os.path.join(out, f"{n}_{k}.png"); bpy.ops.render.render(write_still=True)

if mode == "export":
    K = Matrix(((-1, 0, 0, 0), (0, 0, 1, 0), (0, -1, 0, 0), (0, 0, 0, 1)))   # Blender to Unity (mirrors, so triangles flip too)
    KI = K.inverted()
    conv = lambda m: K @ m @ KI
    idx = {n: i for i, n in enumerate(rig.order)}
    f = open(out, "wb")
    w = lambda fmt, *a: f.write(struct.pack("<" + fmt, *a))
    def text(x): b = x.encode(); w("B", len(b)); f.write(b)
    f.write(b"PEG1"); w("i", len(rig.order))
    for n in rig.order:
        text(n); w("i", idx[rig.parent[n]] if rig.parent[n] else -1)
        w("16f", *[v for row in conv(rig.rest[n]).inverted() for v in row])
    # Meshes in their resting pose
    rig.at_rest()
    inner = sorted((p for p in (bpy.data.objects['Mesh.001'].matrix_world @ v.co for v in bpy.data.objects['Mesh.001'].data.vertices) if p.x > 0), key=lambda p: p.x)[:60]
    joins = sum(p.z for p in inner) / len(inner)
    print(f'the wings join the body at {joins:.3f} (it should be about 1.16)')
    assert 1.145 < joins < 1.175, 'the wings are in the wrong place'
    parts = [("body", "Mesh.003", "b:"), ("wings", "Mesh.001", "w:"), ("eyes", "Mesh", None)]
    # The whole body used one spot on its texture, so give each part of it its own space (in the resting pose). Coat.cs works
    # out where each pixel is on the body from this. The coat numbers don't depend on it, so it can change later.
    # We choose the cuts: down the middle, around each leg, the head, the ears and the tail, and down the back of each leg.
    # (Blender's automatic cuts made 454 pieces, most of them tiny, and used a third of the texture. These make about 40.)
    import bmesh, collections
    body = bpy.data.objects["Mesh.003"]
    for o in bpy.context.view_layer.objects: o.select_set(False)
    body.hide_set(False); body.select_set(True); bpy.context.view_layer.objects.active = body
    body.data.uv_layers.active = body.data.uv_layers.new(name="Coat")
    bpy.ops.object.mode_set(mode="EDIT"); bpy.ops.mesh.select_all(action="SELECT")
    bm = bmesh.from_edit_mesh(body.data); bw = body.matrix_world; dl = bm.verts.layers.deform.active
    PIECES = {1: ("023", "024", "025"), 2: ("030", "031", "032"), 3: ("019", "020", "021", "022"), 4: ("026", "027", "028", "029"), 5: ("007", "008", "009"), 6: ("004",), 7: ("003",)}
    piece = {"Bone." + b: k for k, bs in PIECES.items() for b in bs}
    LEG_X = {1: 0.11, 2: -0.11, 3: 0.17, 4: -0.18}
    def kind(v):
        groups = v[dl]
        return piece.get(body.vertex_groups[max(groups.items(), key=lambda t: t[1])[0]].name, 0) if len(groups) else 0
    of = {f: collections.Counter(kind(v) for v in f.verts).most_common(1)[0][0] for f in bm.faces}
    for e in bm.edges:
        two = len(e.link_faces) == 2
        e.seam = (two and of[e.link_faces[0]] != of[e.link_faces[1]]) or all(abs((bw @ v.co).x - 0.005) < 0.004 for v in e.verts) \
            or (two and e.calc_face_angle(0) > math.radians(75))
        k = of[e.link_faces[0]] if e.link_faces else 0
        if k in LEG_X and not e.seam:
            a, b = (bw @ v.co for v in e.verts)
            e.seam = abs(a.z - b.z) > abs(a.x - b.x) * 1.5 and all(abs(q.x - LEG_X[k]) < 0.012 for q in (a, b)) and sum(f.normal.y for f in e.link_faces) > 0.8
    bmesh.update_edit_mesh(body.data)
    bpy.ops.uv.unwrap(method="MINIMUM_STRETCH", fill_holes=True, no_flip=True, iterations=30, margin=0.004)
    bpy.ops.uv.select_all(action="SELECT")
    bpy.ops.uv.average_islands_scale()   # the same amount of detail everywhere
    bpy.ops.uv.pack_islands(rotate=True, scale=True, margin_method="FRACTION", margin=0.008, shape_method="CONCAVE")
    bpy.ops.object.mode_set(mode="OBJECT")
    us = [l.uv for l in body.data.uv_layers.active.data]
    assert body.data.uv_layers.active.name == "Coat" and 0.5 < max(u.x for u in us) <= 1.0001 and min(u.x for u in us) >= -0.0001, "the new texture layout didn't work"
    w("i", len(parts))
    for label, oname, prefix in parts:
        o = bpy.data.objects[oname]; me = o.data; me.calc_loop_triangles()
        mw = o.matrix_world; nm = mw.to_3x3().inverted().transposed(); uv = me.uv_layers.active.data
        head = None
        if prefix is None:
            head = ("b:" + o.parent_bone) if o.parent_type == "BONE" and o.parent_bone else "b:Bone.003"
            print("eyes: parent", o.parent_type, repr(o.parent_bone), "-> using", head)
        verts, key, tris, dropped, worst = [], {}, [], 0, 0.0
        flipped = 0
        for t in me.loop_triangles:
            corner = []
            for l in t.loops:
                vi = me.loops[l].vertex_index
                nrm = (nm @ Vector(me.corner_normals[l].vector)).normalized()
                k = (vi, tuple(round(x, 3) for x in nrm), tuple(round(x, 5) for x in uv[l].uv))
                if k not in key:
                    if prefix is None: ws = [(idx[head], 1.0)]
                    else:
                        ws = sorted(((idx[prefix + o.vertex_groups[g.group].name], g.weight) for g in me.vertices[vi].groups
                                     if g.weight > 1e-4 and prefix + o.vertex_groups[g.group].name in idx), key=lambda x: -x[1])
                        total = sum(x[1] for x in ws) or 1.0
                        if len(ws) > 4: dropped += 1; worst = max(worst, sum(x[1] for x in ws[4:]) / total)
                        ws = ws[:4]
                    total = sum(x[1] for x in ws)
                    assert total > 0, (label, vi)
                    ws = [(a, b / total) for a, b in ws] + [(0, 0.0)] * (4 - len(ws))
                    key[k] = len(verts)
                    verts.append((K.to_3x3() @ (mw @ me.vertices[vi].co), K.to_3x3() @ nrm, uv[l].uv.copy(), ws))
                corner.append(key[k])
            a, b, c = corner[0], corner[2], corner[1]   # flipped for Unity
            pa, pb, pc = (verts[i][0] for i in (a, b, c))
            if (pb - pa).cross(pc - pa).dot(verts[a][1] + verts[b][1] + verts[c][1]) < 0: flipped += 1
            tris += [a, b, c]
        text(label); w("i", len(verts))
        for p, n, u, ws in verts:
            w("8f", *p, *n, *u); w("4B", *[x[0] for x in ws]); w("4f", *[x[1] for x in ws])
        w("i", len(tris)); w(f"{len(tris)}i", *tris)
        lo = [round(min(v[0][i] for v in verts), 2) for i in range(3)]; hi = [round(max(v[0][i] for v in verts), 2) for i in range(3)]
        print(f"{label}: {len(verts)} vertices, {len(tris)//3} triangles, {flipped} facing inwards, {dropped} had more than 4 bones (most weight dropped {worst:.0%}), box {lo} {hi}")
    w("i", len(ALL))
    for n, fs in ALL.items():
        text(n); w("f", CLIPS[n][0]); w("B", 1 if CLIPS[n][1] else 0); w("i", len(fs))
        last = {}
        for world in fs:
            for b in rig.order:
                par = rig.parent[b]
                m = conv(world[b]) if not par else conv(world[par]).inverted() @ conv(world[b])
                p, q, sc3 = m.decompose()
                if b in last and last[b].dot(q) < 0: q = -q
                last[b] = q.copy()
                w("8f", p.x, p.y, p.z, q.x, q.y, q.z, q.w, sum(sc3) / 3)
    f.close()
    print("saved", os.path.getsize(out), "bytes")
print("=== END")
