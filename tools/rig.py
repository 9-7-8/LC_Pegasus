"""Shared by the Blender scripts: the pegasus's two skeletons joined into one, with simple posing.

A pose is {bone: [(axis, degrees), ...]}, plus optional "move": (x, y, z) for the whole body. Body bones start with "b:",
wing bones with "w:". Axes are the resting pose's: X = sideways (its left is +X), Y = backwards (it faces -Y), Z = up.
Each bone turns around its own joint, and everything further along moves with it. About X, + swings a leg back or lowers the head.
"""
import bpy, math
from mathutils import Matrix, Vector

AX = {"X": Vector((1, 0, 0)), "Y": Vector((0, 1, 0)), "Z": Vector((0, 0, 1))}


class Rig:
    def __init__(self):
        self.body, self.wings = bpy.data.objects["Armature"], bpy.data.objects["Armature.001"]
        self.actions = {self.body: self.body.animation_data.action, self.wings: self.wings.animation_data.action}
        # The wings' skeleton hangs from one of the body's bones, so where it is depends on the body's pose. Its real place is
        # the one in the resting pose (taking it in the middle of the flying animation put the wings 0.2 m too low, 2026-11-29).
        w = self.wings
        assert w.parent == self.body and w.parent_type == 'BONE' and w.parent_bone, (w.parent, w.parent_type, w.parent_bone)
        self.wing_parent = 'b:' + w.parent_bone
        self.hung = (w.parent_bone, w.matrix_parent_inverse.copy(), w.matrix_basis.copy())
        for o in (self.body, w): o.data.pose_position = 'REST'
        bpy.context.view_layer.update()
        self.base = {o: o.matrix_world.copy() for o in (self.body, w)}
        for o in (self.body, w): o.data.pose_position = 'POSE'
        bpy.context.view_layer.update()
        self.order, self.parent, self.rest, self.where = [], {}, {}, {}
        for o, p in ((self.body, "b:"), (self.wings, "w:")):
            def add(b, par):
                n = p + b.name
                self.order.append(n); self.parent[n] = par
                self.rest[n] = self.base[o] @ b.matrix_local; self.where[n] = (o, b.name)
                for c in b.children: add(c, n)
            for b in o.data.bones:
                if not b.parent: add(b, None if p == "b:" else self.wing_parent)

    def flying(self, frame):
        """Each bone's place (world) in the model's own flying animation."""
        sc = bpy.context.scene
        w = self.wings
        w.parent = self.body; w.parent_type = 'BONE'; w.parent_bone = self.hung[0]
        w.matrix_parent_inverse = self.hung[1]; w.matrix_basis = self.hung[2]
        self.body.matrix_world = self.base[self.body]
        for o, a in self.actions.items():
            o.data.pose_position = 'POSE'; o.animation_data.action = a
        sc.frame_set(int(frame), subframe=frame - int(frame))
        bpy.context.view_layer.update()
        return {n: o.matrix_world @ o.pose.bones[b].matrix for n, (o, b) in self.where.items()}

    def at_rest(self):
        """Puts the whole model back in its resting pose, with the wings hung as the model has them, and checks it worked."""
        w = self.wings
        for o in (self.body, w): o.animation_data.action = None; o.data.pose_position = "REST"
        w.parent = self.body; w.parent_type = "BONE"; w.parent_bone = self.hung[0]
        w.matrix_parent_inverse = self.hung[1]; w.matrix_basis = self.hung[2]
        self.body.matrix_world = self.base[self.body]
        bpy.context.view_layer.update()
        for o in (self.body, w):
            off = max(abs(a - b) for x, y in zip(o.matrix_world, self.base[o]) for a, b in zip(x, y))
            assert off < 1e-4, (o.name, "is not where it rests", off)

    def solve(self, pose):
        """Each bone's place (world) for a pose."""
        D = {}
        for n in self.order:
            d = D[self.parent[n]] if self.parent[n] else Matrix.Translation(Vector(pose.get("move", (0, 0, 0))))
            h = self.rest[n].translation
            q = Matrix.Identity(4)
            for axis, deg in pose.get(n, ()):
                if axis == "S":   # size: this bone and everything along it (the number is a scale, not degrees)
                    q = Matrix.Scale(deg, 4) @ q; continue
                v = AX[axis] if isinstance(axis, str) else Vector(axis)
                q = Matrix.Rotation(math.radians(deg), 4, v) @ q
            D[n] = d @ Matrix.Translation(h) @ q @ Matrix.Translation(-h)
        return {n: D[n] @ self.rest[n] for n in self.order}

    def local(self, world, n):
        """A bone's place relative to its parent (the whole body's, for the first bone)."""
        p = self.parent[n]
        return (world[p].inverted() @ world[n]) if p else world[n].copy()

    def blend(self, a, b, pick):
        """Mixes two sets of places bone by bone, by their position relative to the parent: pick(bone) = 0 for all a, 1 for all b."""
        out = {}
        for n in self.order:
            la, lb, t = self.local(a, n), self.local(b, n), pick(n)
            ta, ra, sa = la.decompose(); tb, rb, sb = lb.decompose()
            m = Matrix.Translation(ta.lerp(tb, t)) @ ra.slerp(rb, t).to_matrix().to_4x4() @ Matrix.Scale(sum(sa.lerp(sb, t)) / 3, 4)
            out[n] = (out[self.parent[n]] @ m) if self.parent[n] else m
        return out

    def show(self, world):
        """Puts the Blender skeletons in these places, so the meshes follow (for pictures)."""
        for o in (self.body, self.wings): o.animation_data.action = None
        # Keep both skeleton objects still and place each bone, parents first
        self.body.matrix_world = self.base[self.body]
        self.wings.parent = None; self.wings.matrix_world = self.base[self.wings]
        for n in self.order:
            o, b = self.where[n]; pb = o.pose.bones[b]
            pose = self.base[o].inverted() @ world[n]
            rest = pb.bone.matrix_local
            if pb.parent:
                pp = self.base[o].inverted() @ world[("b:" if o is self.body else "w:") + pb.parent.name]
                pb.matrix_basis = (pp @ pb.parent.bone.matrix_local.inverted() @ rest).inverted() @ pose
            else:
                pb.matrix_basis = rest.inverted() @ pose
        bpy.context.view_layer.update()


def mirror(pose):
    """Adds the right wing to a pose that only has the left one."""
    out = dict(pose)
    pairs = {"001": "017", "002": "018", "007": "023", "003": "019", "005": "021", "008": "024", "009": "025", "010": "026",
             "004": "020", "006": "022", "011": "027", "012": "028", "013": "029", "014": "030", "015": "031", "016": "032"}
    for a, b in pairs.items():
        if "w:Bone." + a in pose:
            out["w:Bone." + b] = [(x, d if x in "XS" else -d) for x, d in pose["w:Bone." + a]]
    return out
