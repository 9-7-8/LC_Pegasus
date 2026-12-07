using System.Linq;
using UnityEngine;
using UnityEngine.AI;

namespace PegasusMod
{
    /// <summary>How far pegasi can go on this moon: around its outdoor monster points and the ship. And whether a place is
    /// really part of the moon players can reach, which the box alone can't say on a cave moon like Crystallum, where the
    /// outdoor area is a cave inside a much bigger box, with open ground outside its walls.</summary>
    internal static class Area
    {
        internal static bool Known;
        /// <summary>Whether the moon's walkable ground (its navmesh) can say where players can go. Moons without monsters, like
        /// the Company, have little or none: at the Company, the 0.3.0 test found none within 20 m of the dock where a rider got
        /// off, so the dock counted as outside the map and the pegasus's spot was moved 16 m. There only the box counts.</summary>
        internal static bool NavChecks;
        internal static Vector3 Min, Max, Ship;
        internal const float Edge = 35f;
        internal const float NavReach = 20f;   // a place counts if the moon's walkable ground is this close and in sight
        internal const float RescueAfter = 15f; // how long a pegasus can be lost before it's put back (s)

        static int Solid => StartOfRound.Instance.collidersAndRoomMaskAndDefault;

        internal static void Work()
        {
            Known = false;
            var sor = StartOfRound.Instance;
            NavChecks = sor.currentLevel == null || sor.currentLevel.spawnEnemiesAndScrap;
            var points = GameObject.FindGameObjectsWithTag("OutsideAINode").Select(g => g.transform.position).ToList();
            Ship = sor.outsideShipSpawnPosition.position;
            if (points.Count == 0) { Plugin.Log.LogInfo("No outdoor points on this moon, so pegasi can go 200 m from the ship"); points.Add(Ship + new Vector3(200f, 0f, 200f)); points.Add(Ship - new Vector3(200f, 0f, 200f)); }
            points.Add(Ship);
            Min = points.Aggregate(Vector3.Min) - Vector3.one * Edge;
            Max = points.Aggregate(Vector3.Max) + new Vector3(Edge, Plugin.C.MaxHeight.Value, Edge);
            Known = true;
            Plugin.Log.LogInfo($"Pegasi can go from {Min} to {Max}" + (NavChecks ? "" : " (a moon without monsters, so only its box counts)"));
        }

        /// <summary>Whether nothing solid is between these two places, looking both ways: a wall made of one-sided faces (a
        /// cave's rock, seen from outside) only stops a look from one side.
        /// The versions that report what they hit are used: in the 0.3.0 test the plain Linecast (no hit info) said a 0.3 m line
        /// just above open ground on Experimentation was blocked while the reporting one, on the same line, found nothing, so
        /// ordinary ground counted as outside the map.</summary>
        internal static bool Clear(Vector3 a, Vector3 b) =>
            !Physics.Linecast(a, b, out _, Solid, QueryTriggerInteraction.Ignore) && !Physics.Linecast(b, a, out _, Solid, QueryTriggerInteraction.Ignore);

        /// <summary>Whether a pegasus-wide body could go straight from one to the other, looking both ways.</summary>
        internal static bool Open(Vector3 a, Vector3 b, float radius)
        {
            var d = b - a; float far = d.magnitude;
            if (far < 0.01f) return true;
            var dir = d / far;
            return !Physics.SphereCast(a, radius, dir, out _, far, Solid, QueryTriggerInteraction.Ignore)
                && !Physics.SphereCast(b, radius, -dir, out _, far, Solid, QueryTriggerInteraction.Ignore);
        }

        /// <summary>Whether this place (a pegasus's feet) is outside the part of the moon players can reach: outside the
        /// moon's box, with no ground below, with something solid between it and the ground below (above a cave's roof, or
        /// inside rock), or with none of the moon's walkable ground near and in sight (past a cave's walls).</summary>
        internal static bool Lost(Vector3 at)
        {
            if (!Known) return false;
            if (at.x < Min.x || at.x > Max.x || at.z < Min.z || at.z > Max.z || at.y > Max.y + 5f || at.y < Min.y) return true;
            var eye = at + Vector3.up * 0.5f;
            if (!Physics.Raycast(eye, Vector3.down, out var hit, Hazard.Deep, Solid, QueryTriggerInteraction.Ignore)) return true;
            var ground = hit.point + Vector3.up * 0.2f;
            if (!Clear(ground, eye)) return true;
            if (!NavChecks) return false;
            if (!NavMesh.SamplePosition(hit.point, out var nav, NavReach, NavMesh.AllAreas)) return true;
            return !Clear(ground + Vector3.up * 0.8f, nav.position + Vector3.up * 1f);
        }

#if DEBUG
        /// <summary>For the test: which of Lost's checks this place fails, or null.</summary>
        internal static string Why(Vector3 at)
        {
            if (!Known) return null;
            if (at.x < Min.x || at.x > Max.x || at.z < Min.z || at.z > Max.z || at.y > Max.y + 5f || at.y < Min.y) return "outside the box";
            var eye = at + Vector3.up * 0.5f;
            if (!Physics.Raycast(eye, Vector3.down, out var hit, Hazard.Deep, Solid, QueryTriggerInteraction.Ignore)) return "no ground below";
            var ground = hit.point + Vector3.up * 0.2f;
            if (!Clear(ground, eye))
            {
                string by = Physics.Linecast(ground, eye, out var up, Solid, QueryTriggerInteraction.Ignore) ? $"up: {up.collider.name} (layer {LayerMask.LayerToName(up.collider.gameObject.layer)}, {up.collider.GetType().Name}) at {up.point:F2}" : "up: clear";
                string by2 = Physics.Linecast(eye, ground, out var dn, Solid, QueryTriggerInteraction.Ignore) ? $"down: {dn.collider.name} (layer {LayerMask.LayerToName(dn.collider.gameObject.layer)}, {dn.collider.GetType().Name}) at {dn.point:F2}" : "down: clear";
                return $"ground {hit.point:F2} ({hit.collider.name}) not in sight; {by}; {by2}";
            }
            if (!NavChecks) return null;
            if (!NavMesh.SamplePosition(hit.point, out var nav, NavReach, NavMesh.AllAreas)) return "no walkable ground within reach";
            if (!Clear(ground + Vector3.up * 0.8f, nav.position + Vector3.up * 1f))
            {
                Physics.Linecast(ground + Vector3.up * 0.8f, nav.position + Vector3.up * 1f, out var h, Solid, QueryTriggerInteraction.Ignore);
                return $"walkable ground {nav.position:F1} out of sight, blocked by {h.collider?.name} at {h.point:F1}";
            }
            return null;
        }
#endif

        /// <summary>Whether a pegasus could get from one place to the other without passing through the moon: in a straight
        /// line with room for its body, or both on the same walkable ground (so in the same part of the moon). And never to
        /// somewhere lost.</summary>
        internal static bool Reachable(Vector3 from, Vector3 to)
        {
            if (Lost(to)) return false;
            if (Open(from + Vector3.up * 1.2f, to + Vector3.up * 1.2f, 0.5f)) return true;
            return Connected(from, to);
        }

        /// <summary>Whether the walkable ground under these two places joins up.</summary>
        internal static bool Connected(Vector3 from, Vector3 to)
        {
            if (!NavChecks) return true; // no walkable ground to go by (see NavChecks)
            if (!Under(from, out var a) || !Under(to, out var b)) return false;
            var path = new NavMeshPath();
            return NavMesh.CalculatePath(a, b, NavMesh.AllAreas, path) && path.status == NavMeshPathStatus.PathComplete;
        }

        static bool Under(Vector3 at, out Vector3 nav)
        {
            nav = at;
            var from = at;
            if (Physics.Raycast(at + Vector3.up * 0.5f, Vector3.down, out var hit, Hazard.Deep, Solid, QueryTriggerInteraction.Ignore)) from = hit.point;
            if (!NavMesh.SamplePosition(from, out var h, 4f, NavMesh.AllAreas)) return false;
            nav = h.position;
            return true;
        }

        /// <summary>Somewhere a pegasus can stand, as near this as possible: here if it's fine, otherwise one of the moon's
        /// outdoor monster points with room for it, away from hazards; failing that, the ship.</summary>
        internal static Vector3 Spot(Vector3 near)
        {
            if (near != Vector3.zero && Fits(near, out var here)) return here;
            foreach (var point in GameObject.FindGameObjectsWithTag("OutsideAINode").Select(g => g.transform.position).OrderBy(p => Vector3.Distance(p, near)))
                if (Fits(point, out var at)) return at;
            return Ship;
        }

        /// <summary>Whether a pegasus fits standing here: level ground, room for its body, no hazard, and not lost.</summary>
        internal static bool Fits(Vector3 point, out Vector3 at)
        {
            at = point;
            if (!Pegasus.Ground(point, 2f, 4f, out var hit) || hit.normal.y < 0.85f || !Hazard.Safe(hit.point)) return false;
            if (Physics.CheckCapsule(hit.point + Vector3.up * 1.6f, hit.point + Vector3.up * 2.6f, 1.2f, Solid, QueryTriggerInteraction.Ignore)) return false;
            if (Lost(hit.point)) return false;
            at = hit.point;
            return true;
        }
    }
}
