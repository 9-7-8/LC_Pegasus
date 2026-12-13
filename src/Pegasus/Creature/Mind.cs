using System.Linq;
using GameNetcodeStuff;
using UnityEngine;

namespace PegasusMod
{
    /// <summary>The host's pegasus when nobody is riding it.
    /// A tame one stays put where it was got off (her ask, 2026-12-06: "have the pegasus, once tamed, stay put wherever you get
    /// off of it"), or where it woke up or was whistled to. It only leaves that spot to eat: hay from the haynet when it's
    /// hungry and the net is close, and when it's starving (her ask, 2026-12-06: "hungry pegasi (0% hunger) will always walk to go
    /// find food") the haynet wherever it is, or else the nearest grass outdoors. Then it goes back.
    /// A wild one wanders near where it was found, and goes back exactly there every 1 to 3 minutes.
    /// Both stay out of hazards (see Hazard). If its spot is in one, it goes back to right above it instead.</summary>
    internal class Mind
    {
        internal enum Doing { Wait, Go, Return, GoEat, Eat, Come, Graze }
        internal Doing Now = Doing.Wait;
        internal bool Grazing { get; private set; }
        internal float ReturnAt;         // wild: when it next goes back
        internal bool AtHome;            // waiting exactly at its spot
        internal bool AteHay;            // wild: it has had its meal at the haynet, so the net doesn't call it again
#if DEBUG
        internal int Returns;            // how many times it has got there (for the test)
        internal int FoodTrips;          // how many times it set off to find food because it was starving (for the test)
#endif
        internal const float Starving = 0.02f;  // at or below this it can't be ridden (Riding.LeastFood), and goes to find food
        internal const float FedEnough = 0.3f;  // a starving one eats until it has this much, then goes back
        internal const float WaitAtHome = 10f;  // how long a wild one stays at its spot each time it's back (s)
        internal const float FoodSearch = 60f;  // how far a starving one looks for grass (m)
        Vector3 target, centre, stuckPos, homeAt;
        float until, stuckAt, waitFrom, hungryAt, lookAt, stepAt;
        internal bool HoverHome { get; private set; } // its spot is in a hazard, so it hovers above it
        bool fly, hoverThere, ghost, anyLength;
#if DEBUG
        internal Vector3 Target => target; // for the test
#endif
        internal bool Ghost => ghost || Now == Doing.Return && homing; // passing through things, or on the exact last bit of the way home
        bool homing;
        readonly UnityEngine.AI.NavMeshPath path = new UnityEngine.AI.NavMeshPath();
        Vector3[] corners; int corner;

        static bool Tame(Pegasus p) => p.Data != null && !p.Data.Wild;

        internal void Reset(Pegasus p)
        {
            Now = Doing.Wait; Grazing = false; corners = null; ghost = homing = AtHome = false;
            waitFrom = Time.time; until = Time.time + 2f;
            centre = p.transform.position;
            NextReturn();
        }

        /// <summary>It's just appeared here (woken up, put back, or found).</summary>
        internal void Start(Vector3 at) { centre = at; Now = Doing.Wait; AtHome = false; waitFrom = Time.time; until = Time.time + 4f; NextReturn(); }

        /// <summary>Goes home now (to p.Home), instead of waiting for its next time to.</summary>
        internal void GoHome(Pegasus p) => Begin(p, Doing.Return, p.Home);

        internal void NextReturn()
        {
            float a = Plugin.C.ReturnMin.Value, b = Plugin.C.ReturnMax.Value;
            ReturnAt = Time.time + Random.Range(Mathf.Min(a, b), Mathf.Max(a, b));
        }

        /// <summary>Host: this is where it stays now: here, or the ground right below if it's in the air, or the nearest place
        /// players can reach and that's safe.</summary>
        internal void Settle(Pegasus p)
        {
            p.Home = SpotNear(p.transform.position, p.Air);
            AtHome = false; Now = Doing.Wait; until = Time.time + 2f; // waiting first lets StayOut stop a slide towards water
        }

        /// <summary>A place to stay near this one: on the ground below it (or the ship's floor), safe and reachable.</summary>
        internal static Vector3 SpotNear(Vector3 pos, bool air)
        {
            var at = pos;
            if (air || !Pegasus.Ground(pos, 0.5f, 1f, out _))
            {
                if (Physics.Raycast(pos + Vector3.up * 0.5f, Vector3.down, out var hit, Hazard.Deep, StartOfRound.Instance.collidersAndRoomMaskAndDefault, QueryTriggerInteraction.Ignore)) at = hit.point;
            }
            // somewhere players can't reach (outside the map, or over or under water with no way out): the nearest place that's fine
            if (!Pegasus.InShip(at) && Area.Lost(at)) at = NotLostNear(at) ?? SafeNear(at, Plugin.C.Wander.Value, at) ?? Area.Spot(at);
            // only moved if it's really somewhere bad (in water, quicksand or a deadly place); standing near an edge or on a slope is
            // fine for staying put (the stricter Hazard.Safe sent it up to 40 m away in the first 0.3.0 test)
            if (!Pegasus.InShip(at) && (Hazard.Body(at, 0f) || !Hazard.GroundBelow(at + Vector3.up * 0.5f, out _))) { var safe = SafeNear(at, Plugin.C.Wander.Value, at); if (safe.HasValue) at = safe.Value; }
            return at;
        }

        /// <summary>The ground right below this place (or the place itself if there's none).</summary>
        internal static Vector3 Below(Vector3 pos) => Physics.Raycast(pos + Vector3.up * 0.5f, Vector3.down, out var hit, Hazard.Deep, StartOfRound.Instance.collidersAndRoomMaskAndDefault, QueryTriggerInteraction.Ignore) ? hit.point : pos;

        /// <summary>The nearest walkable place within 12 m that isn't outside the map, or null.</summary>
        static Vector3? NotLostNear(Vector3 at)
        {
            foreach (float r in new[] { 0f, 2f, 4f, 7f, 12f })
            {
                Vector3? best = null; float near = float.MaxValue;
                for (int i = 0; i < (r == 0f ? 1 : 12); i++)
                {
                    var c = at + Quaternion.Euler(0f, i * 30f, 0f) * Vector3.forward * r;
                    if (!UnityEngine.AI.NavMesh.SamplePosition(c, out var hit, 3f, UnityEngine.AI.NavMesh.AllAreas) || Area.Lost(hit.position)) continue;
                    float d = Vector3.Distance(hit.position, at);
                    if (d < near) { near = d; best = hit.position; }
                }
                if (best.HasValue) return best;
            }
            return null;
        }

        /// <summary>The nearest safe place players can reach, within r, or null.</summary>
        static Vector3? SafeNear(Vector3 pos, float r, Vector3 prefer)
        {
            float near = float.MaxValue; Vector3? best = null;
            for (int i = 0; i < 30; i++)
            {
                var at = pos + Random.insideUnitSphere * Mathf.Lerp(5f, r, i / 29f);
                if (!UnityEngine.AI.NavMesh.SamplePosition(at, out var hit, 12f, UnityEngine.AI.NavMesh.AllAreas) || !Hazard.Safe(hit.position) || !Area.Reachable(pos, hit.position)) continue;
                float far = Vector3.Distance(hit.position, pos) + (Vector3.Distance(hit.position, prefer) > r * 0.9f ? 1000f : 0f);
                if (far < near) { near = far; best = hit.position; }
            }
            return best;
        }

        /// <summary>Host: someone whistled. It comes to them (on foot if there's a short way, otherwise flying) and then stays
        /// where it got to.</summary>
        internal void Come(Pegasus p, PlayerControllerB who)
        {
            var pos = who.transform.position;
            // just in front of them, if there's room; otherwise where they're standing
            var ahead = Vector3.ProjectOnPlane(who.transform.forward, Vector3.up).normalized;
            var at = pos;
            bool ship = Pegasus.InShip(pos);
            bool found = false;
            // the best: level, open ground; then any ground that isn't in a hazard; never on top of the player
            for (int pass = 0; pass < 2 && !found; pass++)
                foreach (float far in new[] { 2.5f, 3.5f })
                {
                    foreach (float turn in new[] { 0f, 45f, -45f, 90f, -90f, 135f, -135f, 180f })
                    {
                        var c = pos + Quaternion.Euler(0f, turn, 0f) * ahead * far;
                        if (Physics.Linecast(pos + Vector3.up * 1.2f, c + Vector3.up * 1.2f, out _, StartOfRound.Instance.collidersAndRoomMaskAndDefault, QueryTriggerInteraction.Ignore)) continue;
                        if (ship) { if (Pegasus.Ground(c, 1f, 2f, out var g) && Pegasus.InShip(g.point)) { at = g.point; found = true; break; } }
                        else if (pass == 0) { if (Area.Fits(c, out var fit)) { at = fit; found = true; break; } }
                        else if (Pegasus.Ground(c, 2f, 4f, out var g2) && !Area.Lost(g2.point) && !Hazard.Body(g2.point, 0f)) { at = g2.point; found = true; break; }
                    }
                    if (found) break;
                }
            if (!Pegasus.InShip(at) && Area.Lost(at)) at = Area.Spot(at);
            p.Home = at;
            Begin(p, Doing.Come, at, false, true);
        }

        /// <summary>It can graze here: on the ground outdoors, not at the Company, not in the ship and not in a hazard.</summary>
        static bool CanGraze(Pegasus p, Vector3 pos) => !p.Air && !Care.AtCompany && !Pegasus.InShip(pos) && !Hazard.Body(pos, 0f);

        internal void Think(Pegasus p, float dt)
        {
            var pos = p.transform.position;
            if (p.Home == Vector3.zero) p.Home = pos;
            bool tame = Tame(p);
            if (!tame && Now != Doing.Return && Now != Doing.GoEat && Now != Doing.Eat && Time.time >= ReturnAt) Begin(p, Doing.Return, p.Home);
            // a haynet with hay calls wild ones from anywhere on the moon (5ek)
            if (!tame && (Now == Doing.Wait || Now == Doing.Go) && Time.time >= hungryAt)
            {
                hungryAt = Time.time + 2f;
                if (Haynet.Calls(p, out var hay)) { if (Begin(p, Doing.GoEat, hay, false, true)) { centre = hay; Plugin.Log.LogInfo($"A wild pegasus is coming to the haynet, {Vector3.Distance(pos, hay):0} m away"); } else hungryAt = Time.time + 10f; }
            }
            StayOut(p, pos);
            if (tame && (Now == Doing.Wait || Now == Doing.Graze) && Time.time >= hungryAt)
            {
                hungryAt = Time.time + 1f;
                if (p.Data.Food <= Starving && Now != Doing.Graze && !CanGraze(p, pos)) FindFood(p, pos);
                else if (Now == Doing.Wait && Haynet.Wants(p, out var spot) && Vector3.Distance(spot, p.Home) <= Haynet.Near) { if (!Begin(p, Doing.GoEat, spot)) hungryAt = Time.time + 5f; }
            }
            if (Now == Doing.Eat)
            {
                Grazing = true;
                p.Drive(Vector3.zero, 4f, 4f, dt);
                if (Haynet.Net_ != null)
                {
                    var face = Flat(Haynet.Net_.transform.position - pos);
                    if (face.sqrMagnitude > 0.05f) p.Yaw = Mathf.MoveTowardsAngle(p.Yaw, Quaternion.LookRotation(face).eulerAngles.y, 180f * dt);
                }
                if (Time.time >= until) { Haynet.Eat(p); Now = Doing.Wait; waitFrom = Time.time; until = Time.time + 2f; if (!Tame(p)) GoHome(p); } // a wild one goes out to its new spot
                return;
            }
            if (Now == Doing.Graze)
            {
                // a starving one eats grass here until it has enough (or for a few minutes), then goes back to its spot
                Grazing = !p.Air;
                p.Drive(Vector3.zero, 4f, 4f, dt);
                if (p.Data.Food >= FedEnough || !CanGraze(p, pos) || Time.time > waitFrom + 180f)
                {
                    if (p.Data.Food < FedEnough) hungryAt = Time.time + 60f; // grass isn't feeding it (GrazingPerTrip 0?): no going back and forth
                    Now = Doing.Wait; waitFrom = Time.time; until = Time.time;
                }
                return;
            }

            if (Now == Doing.Wait)
            {
                // Waiting in the air is hovering; on the ground it stands with its head up (until 0.6.2 it grazed all the time,
                // head down: the owner's play night, 2026-12-12). It grazes now and then (PegIdle.Grazes): it still eats grass either way (Care).
                Grazing = false;
                if (AtHome)
                {
                    p.Vel = Vector3.zero; p.Place(Vector3.MoveTowards(pos, HomeSpot(), 3f * dt)); p.Air = HoverHome; // exactly there, even if it's close to a wall
                    if (!tame && Time.time >= until) { AtHome = false; Choose(p); }
                    return;
                }
                p.Drive(Vector3.zero, 4f, 4f, dt);
                if (Time.time < until) return;
                if (!tame) { Choose(p); return; }
                // a tame one that isn't at its spot goes back to it
                homeAt = p.Home;
                if (Vector3.Distance(pos, HomeSpot()) < 0.05f) { AtHome = true; centre = p.Home; return; }
                Begin(p, Doing.Return, p.Home);
                return;
            }
            Grazing = false;
            if (Now == Doing.Return) target = HomeSpot(); // water can rise or fall on the way
            var left = target - pos; var flat = new Vector3(left.x, 0f, left.z);

            // The last bit of the way home is exact
            homing = Now == Doing.Return && flat.magnitude < 2.5f && Mathf.Abs(left.y) < 3f;
            if (homing)
            {
                p.Vel = Vector3.zero;
                p.Place(Vector3.MoveTowards(pos, target, 3f * dt));
                if (Vector3.Distance(p.transform.position, target) < 0.001f)
                {
                    p.Place(target); p.Air = HoverHome; ghost = false; corners = null;
                    Now = Doing.Wait; waitFrom = Time.time; until = Time.time + WaitAtHome; AtHome = true; homing = false;
                    centre = homeAt;
#if DEBUG
                    Returns++;
#endif
                    NextReturn();
                }
                return;
            }
            bool going = Now == Doing.Go || Now == Doing.GoEat || Now == Doing.Come;
            if (going && (hoverThere ? left.magnitude < 2f : flat.magnitude < 1.5f && !p.Air || ghost && left.magnitude < 0.01f))
            {
                if (ghost && !hoverThere) { p.Air = false; p.Vel = Vector3.zero; } // it came down through something, right where it was going
                var was = Now;
                Now = was == Doing.GoEat ? Doing.Eat : Doing.Wait; waitFrom = Time.time; ghost = false; corners = null;
                until = Time.time + (was == Doing.GoEat ? Haynet.EatSeconds : tame ? 0f : Random.Range(6f, 20f));
                if (was == Doing.Come) { p.Home = SpotNear(p.transform.position, p.Air); AtHome = false; }
                if (foodTrip) { foodTrip = false; if (CanGraze(p, p.transform.position)) Now = Doing.Graze; }
                return;
            }

            // Stuck: fly instead of walking, then pass through whatever's in the way
            if (Time.time >= stuckAt)
            {
                if ((pos - stuckPos).magnitude < 1f)
                {
                    if (fly || InShipWalk(pos))
                    {
                        // It only passes through things to somewhere players can reach. On a cave moon, going through a
                        // wall to somewhere past it left it outside the map (Crystallum, 2026-12-06).
                        if (!Pegasus.InShip(target) && Area.Lost(target)) { Stop(p); return; }
                        ghost = true;
                    }
                    else if (Now == Doing.Return || Now == Doing.Come || Hazard.SafeFlight(pos, target, Mathf.Max(pos.y, target.y) + 3f)) { fly = true; corners = null; }
                    else { Stop(p); return; } // it can't get there safely, so it goes somewhere else
                }
                stuckPos = pos; stuckAt = Time.time + 5f;
            }

            bool hurry = Now == Doing.Return || Now == Doing.Come;
            float speed = fly ? (hurry ? 9f : 6f) : (hurry && flat.magnitude > 8f ? 6f : 1.5f);
            Vector3 want;
            if (!fly)
            {
                while (corners != null && corner < corners.Length - 1 && Flat(corners[corner] - pos).magnitude < 0.8f) corner++;
                var to = Flat((corners != null ? corners[corner] : target) - pos);
                want = to.sqrMagnitude > 0.01f ? to.normalized * speed : Vector3.zero;
                // Something may have changed since it chose this way, such as rising water
                if (Time.time >= stepAt && to.sqrMagnitude > 0.01f && !Pegasus.InShip(pos))
                {
                    stepAt = Time.time + 0.25f;
                    if (!Hazard.SafeStep(pos + to.normalized * 1.5f) && !Hazard.Body(pos, 0f))
                    {
                        if (Now != Doing.Return && Now != Doing.Come) { Stop(p); return; }
                        fly = true; corners = null; p.Vel = Vector3.zero;
                        return;
                    }
                }
            }
            else
            {
                if (!p.Air) { if (Pegasus.Ground(pos, 1f, 1f, out _)) p.TakeOff(3f); else p.Air = true; }
                float far = flat.magnitude;
                // Up and over, then down when it's close. A wild one never leaves the sphere around its centre.
                float cruise = Mathf.Max(pos.y, target.y) + (far > 12f ? 3f : 0f);
                cruise = Mathf.Min(cruise, target.y + 14f);
                if (!tame && Now != Doing.Return && Now != Doing.GoEat)
                {
                    float r = Plugin.C.Wander.Value * 0.95f, across = Flat(pos - centre).magnitude;
                    cruise = Mathf.Min(cruise, centre.y + Mathf.Sqrt(Mathf.Max(0f, r * r - across * across)));
                }
                // Close to somewhere on the ground, it aims a little below it, so that it lands instead of hovering just above
                float height = far > 7f ? cruise : hoverThere ? target.y : target.y - 1f;
                height = Mathf.Max(height, Hazard.Over(new Vector3(pos.x, height, pos.z), Hazard.Above)); // above any water on the way
                want = (far > 0.3f ? flat / far * Mathf.Min(speed, far + 0.5f) : Vector3.zero) + Vector3.up * Mathf.Clamp((height - pos.y) * 1.2f, -5f, 5f);
            }
            var heading = Flat(want);
            if (heading.sqrMagnitude > 0.05f) p.Yaw = Mathf.MoveTowardsAngle(p.Yaw, Quaternion.LookRotation(heading).eulerAngles.y, 130f * dt);
            if (ghost)
            {
                p.Vel = left.normalized * (fly ? 6f : 1.5f); p.Air = fly;
                p.Place(Vector3.MoveTowards(pos, target, (fly ? 6f : 1.5f) * dt));
            }
            else p.Drive(want, 6f, 6f, dt);
        }

        bool foodTrip;

        /// <summary>Host: it's starving where it can't graze, so it goes to eat: at the haynet if it has hay, otherwise on the
        /// nearest grass outdoors. If there's nowhere, it waits and tries again.</summary>
        void FindFood(Pegasus p, Vector3 pos)
        {
            if (Haynet.Up && Haynet.Hay > 0.004f && StartOfRound.Instance.shipHasLanded && !StartOfRound.Instance.shipIsLeaving && Haynet.Stand(out var spot) && !Hazard.Body(spot, 0.3f))
            {
                foodTrip = false;
                if (Begin(p, Doing.GoEat, spot, false, true)) { Count(p, "the haynet"); return; }
            }
            if (Care.AtCompany) { hungryAt = Time.time + 5f; return; } // there's no grass at the Company
            // from inside the ship, it looks outside its door first
            var ship = StartOfRound.Instance.elevatorTransform;
            var door = ship.TransformPoint(Haynet.OutsideDoor);
            bool inShip = Pegasus.InShip(pos);
            for (int i = 0; i < 40; i++)
            {
                var at = (inShip && i < 20 ? door : pos) + Random.insideUnitSphere * Mathf.Lerp(6f, inShip && i < 20 ? 20f : FoodSearch, (i % 20) / 19f);
                if (!UnityEngine.AI.NavMesh.SamplePosition(at, out var hit, 8f, UnityEngine.AI.NavMesh.AllAreas)) continue;
                var g = hit.position;
                if (Pegasus.InShip(g) || !Hazard.Safe(g) || Area.Lost(g) || !inShip && !Area.Reachable(pos, g)) continue;
                if (Begin(p, Doing.Go, g, false, true)) { foodTrip = true; Count(p, "grass"); return; }
            }
            foodTrip = false;
            hungryAt = Time.time + 5f;
        }

        void Count(Pegasus p, string where)
        {
            Plugin.Log.LogInfo($"{p.Data.Name} is starving, so it's going to find food ({where})");
#if DEBUG
            FoodTrips++;
#endif
        }

        /// <summary>It's moving about inside the ship, where it only ever walks.</summary>
        bool InShipWalk(Vector3 pos) => Pegasus.InShip(pos) || Pegasus.InShip(target);

        static Vector3 Flat(Vector3 v) => new Vector3(v.x, 0f, v.z);

        /// <summary>Where it goes when it goes home: exactly to its spot, or right above it if the spot is in a hazard.</summary>
        Vector3 HomeSpot()
        {
            if (Pegasus.InShip(homeAt)) { HoverHome = false; return homeAt; }
            float y = Hazard.Over(homeAt, Hazard.Above);
            HoverHome = y > homeAt.y + 0.01f;
            return new Vector3(homeAt.x, y, homeAt.z);
        }

#if DEBUG
        /// <summary>For the test: stops waiting.</summary>
        internal void Hurry() { if (Now == Doing.Wait && !AtHome) until = Time.time; }
#endif

        void Stop(Pegasus p)
        {
            p.Vel = Vector3.zero;
            Now = Doing.Wait; Grazing = false; ghost = false; corners = null; waitFrom = Time.time; until = Time.time + 1f; foodTrip = false;
        }

        /// <summary>Stops it drifting into a hazard, and gets it out if it's in one (its rider left it there, or the water has risen).</summary>
        void StayOut(Pegasus p, Vector3 pos)
        {
            if (Now == Doing.Return || Now == Doing.Graze || AtHome || Pegasus.InShip(pos)) return;
            if (Now == Doing.Wait && p.Vel.sqrMagnitude > 0.5f && !Hazard.Body(pos, 0f))
            {
                var ahead = pos + p.Vel.normalized * Mathf.Max(1.5f, p.Vel.magnitude * 0.2f);
                if (p.Air ? Hazard.Body(ahead, 0.3f) || !Hazard.GroundBelow(ahead, out _) && Hazard.GroundBelow(pos, out _) : !Hazard.SafeStep(ahead)) p.Vel = Vector3.zero;
            }
            if (Time.time < lookAt) return;
            lookAt = Time.time + 1f;
            if (Now != Doing.Wait && Now != Doing.Eat)
            {
                if (Hazard.Body(target, 0.3f)) Stop(p);
                return;
            }
            if (!Hazard.Body(pos, 0.3f)) return;
            // The nearest safe place. If there isn't one, it hovers above the hazard. A tame one then stays there.
            var best = SafeNear(pos, Plugin.C.Wander.Value, centre);
            if (best.HasValue) { if (Tame(p)) p.Home = best.Value; Begin(p, Doing.Go, best.Value, true, true); }
            else Begin(p, Doing.Go, new Vector3(pos.x, Hazard.Over(pos, Hazard.Above * 2f), pos.z), true, true, true);
        }

        /// <summary>Somewhere to go, around its centre. Null if this try didn't find anywhere safe.</summary>
        internal static Vector3? Pick(Vector3 centre, Vector3 from, float r, out bool hover)
        {
            var at = centre + Random.insideUnitSphere * (r * 0.85f);
            hover = Random.value < 0.25f;
            if (hover)
            {
                if (at.y < centre.y + 4f) at.y = centre.y + Random.Range(4f, 10f);
                if (Vector3.Distance(at, centre) > r * 0.9f || Physics.CheckSphere(at + Vector3.up * 1.2f, 2f, StartOfRound.Instance.collidersAndRoomMaskAndDefault, QueryTriggerInteraction.Ignore) || !Hazard.SafeAir(at) || !Area.Reachable(from, at)) return null;
                return at;
            }
            if (!UnityEngine.AI.NavMesh.SamplePosition(at, out var hit, 12f, UnityEngine.AI.NavMesh.AllAreas)) return null;
            if (Vector3.Distance(hit.position, centre) > r * 0.9f || Vector3.Distance(hit.position, from) < 3f || !Hazard.Safe(hit.position) || !Area.Reachable(from, hit.position) || Pegasus.InShip(hit.position)) return null;
            return hit.position;
        }

        /// <summary>A wild one picks somewhere to wander to.</summary>
        void Choose(Pegasus p)
        {
            // Around where it was found, unless it's somewhere further away: then around there until it goes back
            float r = Plugin.C.Wander.Value;
            if (Vector3.Distance(p.transform.position, p.Home) <= r) centre = p.Home;
            for (int i = 0; i < 20; i++)
            {
                var at = Pick(centre, p.transform.position, r, out bool hover);
                if (at.HasValue && Begin(p, Doing.Go, at.Value, hover, false, hover)) return;
            }
            Now = Doing.Wait;
            until = Time.time + 5f; // nowhere suitable: try again soon
        }

        /// <summary>Sets off. Returns false, and doesn't, if it can't get there safely. Going home always works, and so does
        /// anything that must ("mustGo": getting out of a hazard, coming to a whistle, finding food).</summary>
        bool Begin(Pegasus p, Doing what, Vector3 to, bool mustFly = false, bool mustGo = false, bool hover = false)
        {
            // A home players can't reach would only lead it out too, so it goes to the nearest place that's fine
            if (what == Doing.Return) { if (!Pegasus.InShip(to) && Area.Lost(to)) to = Area.Spot(to); homeAt = to; to = HomeSpot(); mustFly |= HoverHome; }
            Now = what; target = to; AtHome = false; hoverThere = hover; ghost = false; corners = null; corner = 1; fly = true;
            foodTrip = false;
            stuckPos = p.transform.position; stuckAt = Time.time + 6f;
            var from = p.transform.position;
            bool tame = Tame(p);
            // A tame one going somewhere on purpose takes any way on foot; wild ones only short ones
            anyLength = tame || what == Doing.GoEat;
            // It walks if there's a short and safe enough way. Otherwise it flies.
            if (!mustFly && !p.Air && UnityEngine.AI.NavMesh.SamplePosition(from, out var a, 2f, UnityEngine.AI.NavMesh.AllAreas) && UnityEngine.AI.NavMesh.SamplePosition(to, out var b, 2f, UnityEngine.AI.NavMesh.AllAreas)
                && UnityEngine.AI.NavMesh.CalculatePath(a.position, b.position, UnityEngine.AI.NavMesh.AllAreas, path) && path.status == UnityEngine.AI.NavMeshPathStatus.PathComplete && path.corners.Length > 1)
            {
                float length = 0f;
                for (int i = 1; i < path.corners.Length; i++) length += Vector3.Distance(path.corners[i - 1], path.corners[i]);
                bool staysNear = tame || what == Doing.Return || what == Doing.GoEat || path.corners.All(c => Vector3.Distance(c, centre) < Plugin.C.Wander.Value * 0.95f);
                if (staysNear && (anyLength || length < Vector3.Distance(from, to) * 1.6f + 3f) && Hazard.SafeWalk(path.corners)) { fly = false; corners = path.corners; }
            }
            // Inside the ship it only ever walks, straight there, and passes through things if it gets stuck
            if (fly && !mustFly && !p.Air && (Pegasus.InShip(from) || Pegasus.InShip(to)) && Mathf.Abs(to.y - from.y) < 1.5f) { fly = false; corners = new[] { from, to }; }
            if (fly && !mustGo && what != Doing.Return && (!Hazard.SafeFlight(from, to, Mathf.Max(from.y, to.y) + 3f) || !Area.Reachable(from, to))) { Now = Doing.Wait; until = Time.time + 1f; return false; }
            return true;
        }
    }
}
