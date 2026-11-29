"""Run inside Blender (scripts off): prints the meshes, skeleton, animation, weights and texture layout. Changes and saves nothing."""
import bpy, sys
from mathutils import Vector
print("=== REPORT")
print("blender", bpy.app.version_string, "| fps", bpy.context.scene.render.fps, "| text blocks:", [t.name for t in bpy.data.texts], "| linked files:", [l.filepath for l in bpy.data.libraries])
for o in bpy.data.objects:
    print("object", o.type, repr(o.name), "parent", o.parent.name if o.parent else None, "scale", [round(x, 3) for x in o.scale], "size", [round(x, 2) for x in o.dimensions],
          "mods", [(m.type, getattr(m, "object", None) and m.object.name) for m in o.modifiers])
for o in bpy.data.objects:
    if o.type == "MESH":
        m = o.data; m.calc_loop_triangles()
        cs = [o.matrix_world @ v.co for v in m.vertices]
        lo = [round(min(c[i] for c in cs), 2) for i in range(3)]; hi = [round(max(c[i] for c in cs), 2) for i in range(3)]
        most = max((sum(1 for g in v.groups if g.weight > 0.001) for v in m.vertices), default=0)
        none = sum(1 for v in m.vertices if not any(g.weight > 0.001 for g in v.groups))
        print("MESH", o.name, "tris", len(m.loop_triangles), "verts", len(m.vertices), "box", lo, hi, "groups", len(o.vertex_groups), "most bones per vertex", most, "vertices with none", none, "materials", [x.name if x else None for x in m.materials])
        for uv in m.uv_layers:
            us = [d.uv for d in uv.data]
            print("  UV", uv.name, "range", [round(min(u[0] for u in us), 2), round(min(u[1] for u in us), 2)], [round(max(u[0] for u in us), 2), round(max(u[1] for u in us), 2)])
            # How much of the texture is used by more than one triangle (mirrored or overlapping parts)
            N = 256; count = {}
            for t in m.loop_triangles:
                a, b, c = (uv.data[l].uv for l in t.loops)
                x0, x1 = int(min(a[0], b[0], c[0]) * N), int(max(a[0], b[0], c[0]) * N)
                y0, y1 = int(min(a[1], b[1], c[1]) * N), int(max(a[1], b[1], c[1]) * N)
                d = (b[1] - c[1]) * (a[0] - c[0]) + (c[0] - b[0]) * (a[1] - c[1])
                if abs(d) < 1e-12 or (x1 - x0) * (y1 - y0) > 40000: continue
                for y in range(y0, y1 + 1):
                    for x in range(x0, x1 + 1):
                        px, py = (x + .5) / N, (y + .5) / N
                        w0 = ((b[1] - c[1]) * (px - c[0]) + (c[0] - b[0]) * (py - c[1])) / d
                        w1 = ((c[1] - a[1]) * (px - c[0]) + (a[0] - c[0]) * (py - c[1])) / d
                        if w0 > 0 and w1 > 0 and w0 + w1 < 1: count[(x, y)] = count.get((x, y), 0) + 1
            used = len(count); over = sum(1 for v in count.values() if v > 1)
            print("  texture used %.0f%%, of which %.0f%% is shared by more than one triangle" % (100 * used / N / N, 100 * over / max(1, used)))
    if o.type == "ARMATURE":
        print("SKELETON", o.name, "bones", len(o.data.bones))
        def walk(b, n):
            h, t = o.matrix_world @ b.head_local, o.matrix_world @ b.tail_local
            print("  " * n + b.name, "deform" if b.use_deform else "-", [round(x, 2) for x in h], "len", round((t - h).length, 2))
            for c in b.children: walk(c, n + 1)
        for b in o.data.bones:
            if not b.parent: walk(b, 1)
for a in bpy.data.actions:
    print("ACTION", a.name, "frames", [round(x, 1) for x in a.frame_range], "curves", len(a.fcurves), "bones moved", len({f.data_path.split('"')[1] for f in a.fcurves if '"' in f.data_path}))
for i in bpy.data.images:
    print("IMAGE", i.name, list(i.size), i.filepath, "packed" if i.packed_file else "")
print("=== END")
