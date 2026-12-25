using System.Linq;
using GameNetcodeStuff;
using UnityEngine;
using UnityEngine.InputSystem;

namespace PegasusMod
{
    /// <summary>The "fly back to the ship" key. On the rider's own game it
    /// presses the riding keys for them: up to a safe height, across to a point out in front of the ship's door, down to the
    /// height of the ship's floor, in through the doorway just above the floor, down onto it, and over to beside the lever. Pressing a move, rise or sink key takes the reins back; so does pressing the key again.
    /// A second key flies to the facility's main entrance instead: the same flight across, then it sinks and lands on the ground just in front of the door (Land). Each key
    /// works only as FlyUnlocks allows (On, Off, or bought in the store).</summary>
    internal static class ReturnHome
    {
        // It never lands outside: landing on the ground in front of the door and walking up into it can't work when the ship
        // stands above a slope (the ground there can be metres below the ship's floor).
        // The route: up and across, staying above the ship's roof near it (Fly); down to a hover point well out from the door at the
        // height of the ship's floor (Lower); turn to face the doorway (LineUp); glide in along the door's axis just above the
        // floor (Enter); settle once inside (Settle); then walk to the spot beside the lever (Walk).
        enum Leg { Off, Fly, Lower, LineUp, Enter, Settle, Walk, Land }   // Land: the main entrance's last part
        static Leg leg = Leg.Off;
        static float legAt;            // when this part of the route began
        static float lastAlong, blockedFor;
        internal static int Hops;      // how many times it has hopped the last step in (for the log and the self-test)
        static Pegasus who;
        static bool toDoor;            // this trip goes to the main entrance, not the ship
        static string Trip => toDoor ? "Fly to the main entrance" : "Fly back";
        static Vector3 approach, door, inside, axis;   // axis: horizontal, pointing out of the doorway
        static float hoverY, roofY;
        static Vector3 lastPos; static float lastAt, stuckFor;
        const float Cruise = 10f;      // how far above the ground ahead it flies (m)
        const float Look = 12f;        // how far ahead it checks the ground (m)
        const float Out = 10f;         // how far out from the doorway it lines up (m)
        const float Hover = 0.05f;     // how far above the ship's floor it glides in (m): about where its head is when it walks in, so it fits under the door frame (0.15 is too high)
        const float Clear = 1.4f;      // the ball it checks its way with (m): about its body's half length, so it never clips the hull
        static readonly float[] DoorOut = { 5f, 7f, 9f, 3.5f }; // where in front of the main entrance it may land (m out), first that's clear

        internal static bool Active => leg != Leg.Off;
        internal static string Tip => $"Fly back to the ship : [{Cargo.KeyName(Plugin.C.FlyBackKey.Value)}]";
        internal static string DoorTip => $"Fly to the main door : [{Cargo.KeyName(Plugin.C.FlyToDoorKey.Value)}]";
        internal static string BothTip => $"Fly to ship [{Cargo.KeyName(Plugin.C.FlyBackKey.Value)}] / main door [{Cargo.KeyName(Plugin.C.FlyToDoorKey.Value)}]";

        /// <summary>The local player, every frame (from Hud).</summary>
        internal static void Tick()
        {
            var me = Pegasus.Local;
            var p = Pegasus.RiddenBy(me);
            if (Active && (p == null || p != who || me == null || me.isPlayerDead)) { Stop(); return; }
            if (me == null || p == null || Keyboard.current == null || Riding.Busy(me)) return;
            bool Pressed(Key k) => k != Key.None && Keyboard.current[k].wasPressedThisFrame;
            bool ship = Pressed(Plugin.C.FlyBackKey.Value), door = !ship && Pressed(Plugin.C.FlyToDoorKey.Value);
            if (!ship && !door) return;
            // the same key again takes the reins back; the other key changes where it's going
            if (Active && toDoor == door) { Stop(); Hud.Say("You take the reins again"); return; }
            var trip = door ? FlyUnlocks.Trip.Door : FlyUnlocks.Trip.Ship;
            if (!FlyUnlocks.Allowed(trip)) { Hud.Say(FlyUnlocks.Why(trip)); return; }
            Stop();
            if (door) BeginDoor(me, p); else Begin(me, p);
        }

        /// <summary>The main entrance on this moon, from outside: the EntranceTeleport that leads into the building with entranceId
        /// 0. Null where there isn't one (the Company).</summary>
        internal static EntranceTeleport MainEntrance() =>
            Object.FindObjectsOfType<EntranceTeleport>().FirstOrDefault(e => e != null && e.isEntranceToBuilding && e.entranceId == 0);

        static void BeginDoor(PlayerControllerB me, Pegasus p)
        {
            var sor = StartOfRound.Instance;
            if (sor == null || !sor.shipHasLanded || sor.inShipPhase || sor.shipIsLeaving) { Hud.Say("The ship isn't down"); return; }
            if (p.Break != Breaking.No) return;
            if (me.isInsideFactory) { Hud.Say("Not from in here"); return; }
            if (p.InShipNow) { Hud.Say("Ride out of the ship first"); return; }
            var main = MainEntrance();
            if (main == null) { Hud.Say("There's no main entrance here"); Plugin.Log.LogInfo("Fly to the main entrance: none on this moon"); return; }
            // where players come out of it: just outside the door, facing away from it
            var t = main.entrancePoint != null ? main.entrancePoint : main.transform;
            door = t.position;
            axis = Vector3.ProjectOnPlane(t.forward, Vector3.up);
            if (axis.sqrMagnitude < 0.04f) axis = Vector3.ProjectOnPlane(t.position - main.transform.position, Vector3.up);
            axis = axis.sqrMagnitude < 0.0001f ? Vector3.forward : axis.normalized;
            // a spot on the ground out in front of the door with room for all of it, nearest first that's clear
            approach = door;
            int solid = sor.collidersAndRoomMaskAndDefault;
            foreach (float o in DoorOut)
            {
                var g = Floor(door + axis * o + Vector3.up * 3f, 8f);
                if (!g.HasValue) continue;
                var at = g.Value;
                if (Physics.CheckCapsule(at + Vector3.up * (Pegasus.Radius + Pegasus.StepUp), at + Vector3.up * (Pegasus.TallRidden - Pegasus.Radius), Pegasus.Radius * 0.9f, solid, QueryTriggerInteraction.Ignore)) continue;
                approach = at; break;
            }
            hoverY = approach.y;
            if (!p.Air && Flat(p.transform.position, approach) < 6f) { Hud.Say("You're already at the main entrance"); return; }
            who = p; toDoor = true; Go(Leg.Fly, p.transform.position, "start");
            lastPos = p.transform.position; lastAt = Time.time; stuckFor = 0f;
            Hud.Say("Flying to the main entrance");
            Plugin.Log.LogInfo($"Fly to the main entrance: from {p.transform.position} to {approach} (door {door}, out {axis})");
        }

        static void Begin(PlayerControllerB me, Pegasus p)
        {
            var sor = StartOfRound.Instance;
            if (sor == null || !sor.shipHasLanded || sor.inShipPhase || sor.shipIsLeaving) { Hud.Say("The ship isn't down"); return; }
            if (p.Break != Breaking.No) return;
            if (me.isInsideFactory) { Hud.Say("Not from in here"); return; }
            if (p.InShipNow) { Hud.Say("You're already in the ship"); return; }
            var lever = Object.FindObjectOfType<StartMatchLever>();
            if (sor.shipDoorNode == null || lever == null || sor.shipInnerRoomBounds == null) { Hud.Say("Can't find the ship's door"); Plugin.Log.LogWarning("Fly back: no shipDoorNode, lever or shipInnerRoomBounds"); return; }
            var room = sor.shipInnerRoomBounds;
            var node = sor.shipDoorNode.position;
            var l = lever.transform.position;
            // the door's axis: straight out from the nearest face of the ship's room to the door node (lever to door if that fails)
            var face = room.ClosestPoint(node);
            axis = Vector3.ProjectOnPlane(node - face, Vector3.up);
            if (axis.sqrMagnitude < 0.04f) axis = Vector3.ProjectOnPlane(node - l, Vector3.up);
            axis = axis.normalized;
            float floor = (Floor(face - axis * 1.5f, 3f) ?? Floor(node, 3f) ?? node).y;
            hoverY = floor + Hover;
            door = new Vector3(face.x, hoverY, face.z);
            approach = door + axis * Out;
            roofY = (sor.shipBounds != null ? sor.shipBounds.bounds.max.y : floor + 6f) + 3f;
            // beside the lever, on the door's side of it, on the floor
            var outward = Vector3.ProjectOnPlane(node - l, Vector3.up).normalized;
            inside = Floor(l + outward * 1.6f, 3f) ?? Floor(room.bounds.center, 3f) ?? l;
            who = p; toDoor = false; Go(Leg.Fly, p.transform.position, "start");
            lastPos = p.transform.position; lastAt = Time.time; stuckFor = 0f;
            Hud.Say("Flying back to the ship");
            Plugin.Log.LogInfo($"Fly back: from {p.transform.position} to the door's hover point {approach} (floor {floor:0.00}, glide at {hoverY:0.00}, axis {axis}), door {door}, inside {inside}");
        }

        internal static void Stop() { leg = Leg.Off; who = null; toDoor = false; }

        /// <summary>On to the next part of the route, logged so a test run shows where it went.</summary>
        static void Go(Leg next, Vector3 pos, string why)
        {
            if (leg != Leg.Off) Plugin.Log.LogInfo($"{Trip}: {leg} -> {next} at {pos} after {Time.time - legAt:0.0} s ({why})");
            leg = next; legAt = Time.time; blockedFor = 0f; lastAlong = float.MaxValue;
        }

        /// <summary>Where it is against the doorway, for the log and the self-test.</summary>
        static string Where(Vector3 pos) =>
            $"{Flat(pos, approach):0.0} m from the hover point, {Vector3.Dot(Vector3.ProjectOnPlane(pos - door, Vector3.up), axis):0.00} m out from the doorway, {pos.y - (hoverY - Hover):0.00} m above the ship's floor" + (who != null ? $", rider ducking {who.Duck:0.00} m" : "");

#if DEBUG
        /// <summary>For the self-test: as if the rider had pressed the key. True if it started.</summary>
        internal static bool BeginForTest(PlayerControllerB me, Pegasus p) { if (!Active) Begin(me, p); return Active; }
        /// <summary>For the self-test: the spot beside the lever it walks to.</summary>
        internal static Vector3 Inside => inside;
        /// <summary>For the self-test: the doorway (at gliding height), the way out of it, and the ship's floor there.</summary>
        internal static Vector3 Door => door;
        internal static Vector3 Axis => axis;
        internal static float ShipFloor => hoverY - Hover;
        /// <summary>For the self-test: which part of the route it's on, for how long, and where it is against the doorway.</summary>
        internal static string Stage => who == null ? leg.ToString() : $"{leg} for {Time.time - legAt:0.0} s, {Where(who.transform.position)}";
#endif

        static Vector3? Floor(Vector3 at, float range) =>
            Physics.Raycast(at + Vector3.up * 1.5f, Vector3.down, out var hit, range, StartOfRound.Instance.collidersAndRoomMaskAndDefault, QueryTriggerInteraction.Ignore) ? hit.point : (Vector3?)null;

        static float Flat(Vector3 a, Vector3 b) { a.y = 0f; b.y = 0f; return Vector3.Distance(a, b); }

        static float Heading(Vector3 from, Vector3 to) { var d = to - from; return Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg; }

        /// <summary>Rise or sink towards this height, gently as it gets close (Climb scales the rise/sink speed).</summary>
        static void Height(ref Riding.Keys k, float y, float want, float band = 0.12f, float least = 0.12f)
        {
            float d = want - y;
            if (Mathf.Abs(d) < band) return;
            k.Up = d > 0f; k.Down = d < 0f; k.Climb = Mathf.Clamp(Mathf.Abs(d) / 2.5f, least, 1f);
        }

        /// <summary>The last step in when gliding can't get it through the doorway (its body stops at the door frame): it hops
        /// onto the ship's floor just inside the doorway, if there's room there for all of it, and walks from there.</summary>
        static bool HopIn(Pegasus p)
        {
            var sor = StartOfRound.Instance;
            int solid = sor.collidersAndRoomMaskAndDefault;
            foreach (float inward in new[] { 1.2f, 1.6f, 2.0f })
            {
                var flat = door - axis * inward;
                var at = Floor(new Vector3(flat.x, hoverY + 1f, flat.z), 3f);
                if (!at.HasValue || !Pegasus.InShip(at.Value)) continue;
                var spot = at.Value;
                float yaw = Heading(spot + axis, spot);
                float tall = Pegasus.TallRidden - Pegasus.DuckFor(spot, Vector3.zero); // its rider ducks if the ship's low there
                bool body = Physics.CheckCapsule(spot + Vector3.up * (Pegasus.Radius + Pegasus.StepUp), spot + Vector3.up * (tall - Pegasus.Radius), Pegasus.Radius * 0.9f, solid, QueryTriggerInteraction.Ignore);
                if (body || Pegasus.Ends.Any(e => Pegasus.Into(spot, yaw, e) > 0.02f)) continue;
                p.DuckNow(spot); p.Place(spot); p.Vel = Vector3.zero; p.Air = false; p.Turn(yaw);
                Plugin.Log.LogInfo($"Fly back: hopped in through the doorway to {spot}");
                Hops++;
                return true;
            }
            return false;
        }

        /// <summary>Is the way ahead blocked, for a ball the size of its body?</summary>
        static bool Blocked(Vector3 pos, Vector3 dir, float far) =>
            dir.sqrMagnitude > 0.0001f && Physics.SphereCast(pos + Vector3.up * 1.6f, Clear, dir.normalized, out _, far, StartOfRound.Instance.collidersAndRoomMaskAndDefault, QueryTriggerInteraction.Ignore);

        /// <summary>The keys the rider would press now. "real" is what they are pressing: any move, rise or sink takes over.</summary>
        internal static Riding.Keys Keys(Pegasus p, Riding.Keys real)
        {
            if (real.Move.sqrMagnitude > 0.04f || real.Up || real.Down) { Stop(); Hud.Say("You take the reins again"); return real; }
            var sor = StartOfRound.Instance;
            if (sor == null || sor.shipIsLeaving || !sor.shipHasLanded) { Stop(); return real; }
            var pos = p.transform.position;
            var k = new Riding.Keys { Look = real.Look };
            bool resting = !p.Air && p.Stamina < 0.35f && leg != Leg.Walk && leg != Leg.Settle && !(toDoor && (leg == Leg.Land || Flat(pos, approach) < 4f)); // down at the main entrance is arriving, not resting

            // stuck: no progress for a while (not while it rests or turns on the spot)
            if (Time.time - lastAt > 1f)
            {
                bool still = Vector3.Distance(pos, lastPos) < 0.4f && !resting && leg != Leg.LineUp;
                stuckFor = still ? stuckFor + (Time.time - lastAt) : 0f;
                lastPos = pos; lastAt = Time.time;
                if (stuckFor > 6f)
                {
                    Plugin.Log.LogInfo($"{Trip}: gave up at {pos} ({leg} for {Time.time - legAt:0.0} s; {(toDoor ? $"{Flat(pos, approach):0.0} m from the landing spot" : Where(pos))})");
                    string why = toDoor ? "Your pegasus can't find a way there from here" : "Your pegasus can't find a way back from here";
                    Stop(); Hud.Say(why); return real;
                }
            }
            if (resting) { Hud.Say("Your pegasus is catching its breath"); return k; } // too tired to fly: it waits, then goes on

            // to the main entrance: on the ground near the landing spot (or once it has come down there) it has arrived;
            // anywhere else on the ground it takes off
            if (toDoor && !p.Air)
            {
                if (leg == Leg.Land || Flat(pos, approach) < 4f)
                {
                    Stop(); Hud.Say("You're at the main entrance");
                    Plugin.Log.LogInfo($"Fly to the main entrance: arrived at {pos}, {Flat(pos, door):0.0} m from the door");
                    return new Riding.Keys { Look = real.Look };
                }
                k.Up = true; return k;
            }

            // on the ground outside the ship: on the ship floor's level close to the door (it touched down in the doorway, or the
            // ground there is level with the floor), it walks in; anywhere else it takes off again (it never walks up to the door)
            if (!p.Air && !p.InShipNow && leg != Leg.Walk)
            {
                if (Mathf.Abs(pos.y - (hoverY - Hover)) < 0.4f && Flat(pos, door) < 6f) Go(Leg.Walk, pos, "on the ground by the door, level with the floor");
                else { k.Up = true; return k; }
            }

            switch (leg)
            {
                case Leg.Fly:
                    {
                        float d = Flat(pos, approach);
                        if (d < 4f) { Go(toDoor ? Leg.Land : Leg.Lower, pos, toDoor ? "over the landing spot" : "over the hover point"); break; }
                        k.Look = Heading(pos, approach);
                        var fwd = Quaternion.Euler(0f, k.Look, 0f) * Vector3.forward;
                        k.Move = new Vector2(0f, Mathf.Clamp01(d / 8f) * 0.8f + 0.2f);
                        // the height to keep: above the ground below and ahead; above the ship's roof while near the ship, unless
                        // it's already out in front of the doorway (then the hover point's height)
                        float ground = pos.y - 50f;
                        foreach (float ahead in new[] { 0f, Look * 0.5f, Look })
                        {
                            var g = Floor(pos + fwd * ahead + Vector3.up * 60f, 200f);
                            if (g.HasValue) ground = Mathf.Max(ground, g.Value.y);
                        }
                        float want = ground + Cruise;
                        bool nearShip = sor.shipBounds != null && Flat(pos, sor.shipBounds.bounds.center) < sor.shipBounds.bounds.extents.magnitude + 12f;
                        bool inFront = Vector3.Dot(Vector3.ProjectOnPlane(pos - door, Vector3.up), axis) > Out * 0.5f;
                        if (toDoor) { if (d < 20f) want = ground + Mathf.Lerp(3f, Cruise, (d - 4f) / 16f); } // coming down as it nears the entrance
                        else
                        {
                            if (nearShip && !inFront) want = Mathf.Max(want, roofY);
                            if (d < 20f && inFront) want = Mathf.Max(ground + 2f, hoverY + 1f);
                        }
                        bool blocked = Blocked(pos, fwd, 6f);
                        if (blocked) { k.Up = true; k.Move *= 0.2f; }
                        else Height(ref k, pos.y, want, 1f);
                        break;
                    }
                case Leg.Lower:
                    {
                        // come down to the floor's height out in front of the doorway. It can't stop on a point in the air (it only
                        // turns while moving, and coasts), so near the hover point it just stops moving and sinks; anywhere within 6 m
                        // of it, on the door's side, is good enough to line up from
                        float d = Flat(pos, approach);
                        if (d > 4f) { k.Look = Heading(pos, approach); k.Move = new Vector2(0f, Mathf.Clamp(d / 8f, 0.21f, 0.5f)); }
                        // never below the ground under it (where the ground out there is higher than the ship's floor)
                        var under = Floor(new Vector3(pos.x, pos.y + 1f, pos.z), 60f);
                        float y = under.HasValue ? Mathf.Max(hoverY, under.Value.y + 0.5f) : hoverY;
                        Height(ref k, pos.y, y);
                        float dy = Mathf.Abs(pos.y - y), there = Time.time - legAt;
                        if (dy < 0.4f && d < 6f) Go(Leg.LineUp, pos, "at the floor's height in front of the doorway");
                        else if (there > 10f && dy < 1f) Go(Leg.LineUp, pos, "near enough, after 10 s");
                        else if (there > 20f) Go(Leg.LineUp, pos, "moving on after 20 s");
                        break;
                    }
                case Leg.LineUp:
                    {
                        // turn to face the doorway, creeping towards it
                        float face = Heading(pos, door - axis * 2f);
                        k.Look = face; k.Move = new Vector2(0f, 0.21f); // riding only turns it while a move key is held (over 0.2): it creeps towards the door as it turns
                        Height(ref k, pos.y, hoverY, 0.05f, 0.05f);
                        if (Mathf.Abs(Mathf.DeltaAngle(p.Yaw, face)) < 15f) Go(Leg.Enter, pos, "facing the doorway");
                        else if (Time.time - legAt > 8f) Go(Leg.Enter, pos, "moving on after 8 s");
                        break;
                    }
                case Leg.Enter:
                    {
                        // glide in along the door's axis, aiming at a point on the axis a little ahead, so it stays in the middle
                        var flatPos = Vector3.ProjectOnPlane(pos - door, Vector3.up);
                        float along = Vector3.Dot(flatPos, axis);                       // > 0 outside the doorway, < 0 inside
                        var aim = door + axis * (along - 2.5f);
                        k.Look = Heading(pos, aim);
                        k.Move = new Vector2(0f, along > 3f ? 0.35f : 0.22f);
                        // hold the glide height closely: lower and it catches the floor's edge, higher and its head the door frame
                        Height(ref k, pos.y, hoverY, 0.03f, 0.05f);
                        if (p.InShipNow && along < -1.2f) { Go(Leg.Settle, pos, "inside"); break; }
                        // no headway at the doorway for a while: hop the last step in
                        blockedFor = along > lastAlong - 0.01f ? blockedFor + Time.deltaTime : 0f;
                        lastAlong = Mathf.Min(lastAlong, along);
                        if (blockedFor > 1.5f && along < 4f)
                        {
                            Plugin.Log.LogInfo($"Fly back: stopped at the doorway ({Where(pos)})");
                            if (HopIn(p)) { Go(Leg.Walk, p.transform.position, "hopped in"); return new Riding.Keys { Look = real.Look }; }
                            blockedFor = 0f;
                        }
                        break;
                    }
                case Leg.Settle:
                    {
                        if (!p.Air) { Go(Leg.Walk, pos, "on the floor"); break; }
                        k.Down = true; k.Climb = 0.3f;   // it's over the ship's floor now: down onto it
                        break;
                    }
                case Leg.Land:
                    {
                        // the main entrance: over the landing spot, it sinks onto the ground (arriving is above, once it's down)
                        float d = Flat(pos, approach);
                        if (d > 1.5f) { k.Look = Heading(pos, approach); k.Move = new Vector2(0f, Mathf.Clamp(d / 8f, 0.21f, 0.5f)); }
                        var under = Floor(new Vector3(pos.x, pos.y + 1f, pos.z), 60f);
                        k.Down = true; k.Climb = under.HasValue && pos.y - under.Value.y < 3f ? 0.4f : 1f;
                        break;
                    }
                case Leg.Walk:
                    {
                        if (p.Air) { k.Down = true; k.Climb = 0.3f; break; }
                        // through the doorway first if it isn't in yet, then to beside the lever
                        var floorDoor = new Vector3(door.x, hoverY - Hover, door.z);
                        if (!p.InShipNow && Flat(pos, floorDoor) > 1.2f)
                        {
                            k.Look = Heading(pos, floorDoor - axis * 1.5f); k.Move = new Vector2(0f, 0.4f);
                            break;
                        }
                        float d = Flat(pos, inside);
                        if (d < 0.8f)
                        {
                            Stop(); Hud.Say("Home: you're in the ship");
                            Plugin.Log.LogInfo($"Fly back: arrived at {pos}");
                            return new Riding.Keys { Look = real.Look };
                        }
                        k.Look = Heading(pos, inside); k.Move = new Vector2(0f, Mathf.Clamp(d / 3f, 0.3f, 0.7f));
                        break;
                    }
            }
            return k;
        }
    }
}
