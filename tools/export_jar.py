"""Run inside Blender: turns the jar (GLB) into a small file for the mod, 1 m tall, standing on 0, in the middle.
Usage: blender --background --factory-startup --disable-autoexec --python export_jar.py -- IN.glb OUT.bytes

The file (little-endian, Unity axes): "MSH1", parts (int): name (length byte, then UTF-8), colour (4 floats),
vertices (int): position, normal (6 floats each); corners (int): ints"""
import bpy, sys, os, struct
from mathutils import Matrix, Vector
src, out = sys.argv[sys.argv.index("--") + 1:][:2]
for o in list(bpy.data.objects): bpy.data.objects.remove(o)
bpy.ops.import_scene.gltf(filepath=src)
bpy.context.view_layer.update()
K = Matrix(((-1, 0, 0), (0, 0, 1), (0, -1, 0)))
parts = {}
print("=== REPORT")
for o in [o for o in bpy.data.objects if o.type == "MESH"]:
    me = o.data; me.calc_loop_triangles(); nm = o.matrix_world.to_3x3().inverted().transposed()
    print("mesh", o.name, "materials", [m.name if m else None for m in me.materials])
    for t in me.loop_triangles:
        m = me.materials[t.material_index] if me.materials else None
        vs, tris, key = parts.setdefault(m.name if m else "none", ([], [], {}))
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
with open(out, "wb") as f:
    w = lambda fmt, *a: f.write(struct.pack("<" + fmt, *a))
    f.write(b"MSH1"); w("i", len(parts))
    for name, (vs, tris, _) in parts.items():
        m = bpy.data.materials.get(name); col = (1, 1, 1, 1); extra = ""
        if m and m.use_nodes:
            b = next((n for n in m.node_tree.nodes if n.type == "BSDF_PRINCIPLED"), None)
            if b:
                col = tuple(b.inputs["Base Color"].default_value)[:3] + (b.inputs["Alpha"].default_value,)
                extra = f"base linked {b.inputs['Base Color'].is_linked}, transmission {b.inputs['Transmission Weight'].default_value:.2f}"
        e = name.encode()[:200]; w("B", len(e)); f.write(e); w("4f", *col)
        w("i", len(vs))
        for p, n in vs: w("6f", *((p - mid) / size), *n)
        w("i", len(tris)); w(f"{len(tris)}i", *tris)
        ys = [((v[0] - mid) / size).y for v in vs]
        print(f"part {name!r}: {len(vs)} vertices, {len(tris)//3} triangles, height {min(ys):.2f} to {max(ys):.2f}, colour {[round(x, 2) for x in col]} {extra}")
print("width", round((hi[0] - lo[0]) / size, 3), "| saved", os.path.getsize(out), "bytes")
print("=== END")
