"""The pegasus's animations. Each clip is (seconds, loops, f) where f(t) gives every bone's place at t (0 to 1).
fly is the model's own animation, and gallop is its legs with folded wings. The rest are made here."""
import math
import rig as R

TAU = math.tau
def s(t, n=1, ph=0.0): return math.sin(TAU * (n * t + ph))
def smooth(x): x = max(0.0, min(1.0, x)); return x * x * (3 - 2 * x)
def add(*poses):
    out = {}
    for p in poses:
        for k, v in p.items():
            out[k] = tuple(a + b for a, b in zip(out.get(k, (0, 0, 0)), v)) if k == "move" else list(out.get(k, [])) + list(v)
    return out

NECK = ("b:Bone.001", "b:Bone.002", "b:Bone.013")
TAIL = ("b:Bone.006", "b:Bone.007", "b:Bone.008", "b:Bone.009")
FRONT = {"L": ("b:Bone.023", "b:Bone.024", "b:Bone.025"), "R": ("b:Bone.030", "b:Bone.031", "b:Bone.032")}
HIND = {"L": ("b:Bone.019", "b:Bone.020", "b:Bone.021"), "R": ("b:Bone.026", "b:Bone.027", "b:Bone.028")}


def folded(breath=0.0):
    p = {
        "w:Bone.002": [("S", 0.62), ("Z", 27), ("X", -90), ("Z", 91), ("Y", breath)],
        "w:Bone.003": [("Z", 22)], "w:Bone.004": [("Z", 4)],
    }
    for b, k in (("008", 1), ("009", 2), ("010", 3)): p["w:Bone." + b] = [("Z", -5 * k)]
    return R.mirror(p)


def spread(up=8, tip=6):
    """Wings held open, tips a little up. About Y, - lifts the left wing."""
    return R.mirror({"w:Bone.002": [("Y", -up)], "w:Bone.003": [("Y", -tip)]})


def neck(deg, head=0.0):
    p = {b: [("X", deg / 3)] for b in NECK[1:]}
    p["b:Bone.003"] = [("X", head)]
    return p


def tail(swing, lift=0.0):
    p = {b: [("Z", swing * (0.5 + i * 0.35))] for i, b in enumerate(TAIL)}
    p[TAIL[0]] = p[TAIL[0]] + [("X", lift)]
    return p


def legs(front, hind):
    """front and hind: {"L": (upper, middle, hoof), "R": ...} in degrees about X (+ = back)."""
    p = {}
    for src, names in ((front, FRONT), (hind, HIND)):
        for side, angles in src.items():
            for b, a in zip(names[side], angles): p[b] = [("X", a)]
    return p


# The walk follows the user's horse-movement notes (horse-heroes, docs/source/horse-movement-animations.md): the order
# left hind, left front, right hind, right front, a quarter of a stride apart; each hoof is down for 62% of it, flat and
# moving back at one steady speed (so it doesn't slide); then it lifts and swings forward. The joints are worked out from the hoof.
DOWN, REACH, DROP, WALK_SECS = 0.62, 0.25, 0.055, 1.15
WALK_SPEED = 2 * REACH / (DOWN * WALK_SECS)   # model units a second at normal playback


def planted_leg(rig, names, hind, t, body):
    """The three angles that put one leg's hoof joint where it should be. body: how far the whole body has moved (y, z)."""
    t %= 1.0
    P = [rig.rest[n].translation for n in names]            # upper joint, middle joint, hoof joint
    pts = [(v.y, v.z) for v in P]
    if t < DOWN:
        dy, dz, curl = -REACH + 2 * REACH * t / DOWN, 0.0, 0.0
    else:
        w = (t - DOWN) / (1 - DOWN)
        dy = REACH - 2 * REACH * smooth(w)
        dz = (0.10 if hind else 0.13) * math.sin(math.pi * w) ** 2
        curl = (30 if hind else 40) * math.sin(math.pi * min(1.0, w * 1.25)) ** 2
    ay, az = pts[0][0] + body[0], pts[0][1] + body[1]
    ty, tz = pts[2][0] + dy, pts[2][1] + dz
    l1 = math.dist(pts[0], pts[1]); l2 = math.dist(pts[1], pts[2])
    d = min(math.hypot(ty - ay, tz - az), (l1 + l2) * 0.9995)
    to = math.atan2(tz - az, ty - ay)
    bend = math.acos(max(-1.0, min(1.0, (l1 * l1 + d * d - l2 * l2) / (2 * l1 * d))))
    upper = to + (bend if hind else -bend)                  # hocks point back, knees point forward
    my, mz = ay + l1 * math.cos(upper), az + l1 * math.sin(upper)
    lower = math.atan2(az + d * math.sin(to) - mz, ay + d * math.cos(to) - my)
    rest1 = math.atan2(pts[1][1] - pts[0][1], pts[1][0] - pts[0][0])
    rest2 = math.atan2(pts[2][1] - pts[1][1], pts[2][0] - pts[1][0])
    turn = lambda x: (math.degrees(x) + 180) % 360 - 180
    a = turn(upper - rest1); b = turn(lower - rest2) - a
    return (a, b, curl - a - b)                             # flat on the ground, curled while it swings


def build(rig):
    solve = rig.solve

    def idle(t):
        return solve(add(folded(1.5 * s(t)), neck(1.5 * s(t), 2 * s(t, 1, 0.2)), tail(7 * s(t, 2)), {"move": (0, 0, 0)}))

    def graze(t):
        chew = 3 * s(t, 4)
        return solve(add(folded(1.0 * s(t)), {"b:Bone.002": [("X", 78)], "b:Bone.013": [("X", 26)], "b:Bone.003": [("X", -46 + chew)]},
                         tail(9 * s(t, 2)), legs({"L": (-9, 0, 0), "R": (7, 0, 0)}, {})))

    def walk(t):
        body = (0.0, -DROP + 0.010 * math.cos(TAU * (2 * t - 0.12)))
        f = {"L": planted_leg(rig, FRONT["L"], False, t - 0.25, body), "R": planted_leg(rig, FRONT["R"], False, t - 0.75, body)}
        h = {"L": planted_leg(rig, HIND["L"], True, t, body), "R": planted_leg(rig, HIND["R"], True, t - 0.5, body)}
        # The head is lowest in the middle of each front hoof's time on the ground
        nod = math.cos(TAU * (2 * t - 2 * (0.25 + DOWN / 2)))
        return solve(add(folded(1.5 * s(t, 2)), neck(3 + 4 * nod, -2.5 * nod), tail(6 * s(t)), legs(f, h), {"move": (0, body[0], body[1])}))

    def fly(t): return rig.flying(t * 30.0)

    def gallop(t):
        a, b = rig.flying(t * 30.0), solve(folded(4 * s(t)))
        return rig.blend(a, b, lambda n: 1.0 if n.startswith("w:") else 0.0)

    def hover(t):
        a = rig.flying(t * 30.0)
        tuck = 4 * s(t)
        b = solve(add(neck(-4 + 2 * s(t)), tail(6 * s(t), -8), legs(
            {"L": (-32 + tuck, 62 - tuck, 24), "R": (-20 - tuck, 48 + tuck, 24)},
            {"L": (10 + tuck, -14, 14), "R": (18 - tuck, -20, 14)}),
            {"b:Bone": [("X", -10)], "move": (0, 0, 0.07 * s(t, 1, 0.25))}))
        return rig.blend(b, a, lambda n: 1.0 if n.startswith("w:") and n not in ("w:Bone.034",) else 0.0)

    def glide(t):
        return solve(add(spread(9 + 2 * s(t), 7 + 2 * s(t, 1, 0.1)), neck(6 + 1.5 * s(t)), tail(4 * s(t, 2), -20), legs(
            {"L": (-38, 78, 24), "R": (-34, 72, 24)}, {"L": (30, -8, 22), "R": (34, -10, 22)})))

    def buck(t):
        up = smooth(t / 0.3) * (1 - smooth((t - 0.72) / 0.28))
        paw = 14 * s(t, 3) * up
        return solve(add(
            {"b:Bone": [("X", -38 * up)], "move": (0, 0.12 * up, 0.30 * up)}, neck(-6 * up, 12 * up),
            legs({"L": (-30 * up + paw, 70 * up, 20 * up), "R": (-30 * up - paw, 70 * up, 20 * up)}, {"L": (38 * up, 0, 0), "R": (38 * up, 0, 0)}),
            rig_wings(up), tail(10 * s(t, 2), -10 * up)))

    def rig_wings(open_):
        """From folded to half open, by shrinking every turn. Used for short moments."""
        p = folded()
        return {k: [(a, (1 - (1 - d) * (1 - open_)) if a == "S" else d * (1 - 0.75 * open_)) for a, d in v] for k, v in p.items()}

    def die(t):
        d = smooth(t / 0.75)
        kneel = smooth(t / 0.4)
        return solve(add(folded(), neck(26 * d, 10 * d), tail(0, 12 * d),
                         legs({"L": (-30 * kneel, 55 * kneel, 10 * kneel), "R": (-22 * kneel, 45 * kneel, 10 * kneel)},
                              {"L": (-20 * kneel, -18 * kneel, 10 * kneel), "R": (-12 * kneel, -12 * kneel, 10 * kneel)}),
                         {"b:Bone": [("Y", 84 * d)], "move": (0, 0, -0.80 * d)}))

    return {
        "idle": (3.2, True, idle), "graze": (4.0, True, graze), "walk": (WALK_SECS, True, walk), "gallop": (30 / 24, True, gallop),
        "fly": (30 / 24, True, fly), "hover": (30 / 24, True, hover), "glide": (3.0, True, glide), "buck": (1.3, False, buck), "die": (1.8, False, die),
    }
