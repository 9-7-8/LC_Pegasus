using System.Collections;
using System.IO;
using System.Linq;
using UnityEngine;
using Object = UnityEngine.Object;

namespace PegasusMod
{
    /// <summary>--pegasus-probe: measures the inside of the ship (its room box, walls and furniture, in the ship's own
    /// coordinates) and takes pictures of it, so the haynet can go inside (her ask, 2026-12-06). Debug builds only.</summary>
    internal static partial class SelfTest
    {
        static bool Probe => HasFlag("--pegasus-probe");

        static IEnumerator ProbeRun()
        {
            var sor = StartOfRound.Instance;
            var ship = sor.elevatorTransform;
            var room = sor.shipInnerRoomBounds;
            var lines = new System.Collections.Generic.List<string>();
            lines.Add($"ship at {ship.position:F2}, rotation {ship.eulerAngles:F1}");
            var b = room.bounds;
            lines.Add($"room box world {b.min:F2} to {b.max:F2}; ship-local corners {ship.InverseTransformPoint(b.min):F2} to {ship.InverseTransformPoint(b.max):F2}");
            var floorFrom = sor.playerSpawnPositions[0].position;
            Physics.Raycast(floorFrom + Vector3.up * 0.8f, Vector3.down, out var floor, 4f, Cargo.ItemMask, QueryTriggerInteraction.Ignore);
            lines.Add($"floor y {floor.point.y:F2} (local {ship.InverseTransformPoint(floor.point):F2}), spawn 0 local {ship.InverseTransformPoint(floorFrom):F2}");
            int solid = sor.collidersAndRoomMaskAndDefault;
            // rays from the middle of the room, 1.4 m up, every 15 degrees in the ship's own frame
            var mid = new Vector3(b.center.x, floor.point.y + 1.4f, b.center.z);
            lines.Add($"room middle local {ship.InverseTransformPoint(mid):F2}");
            foreach (var y in new[] { 0.5f, 1.4f, 2.4f })
                for (int a = 0; a < 360; a += 15)
                {
                    var from = new Vector3(b.center.x, floor.point.y + y, b.center.z);
                    var dir = ship.rotation * (Quaternion.Euler(0f, a, 0f) * Vector3.forward);
                    if (Physics.Raycast(from, dir, out var h, 30f, solid, QueryTriggerInteraction.Ignore))
                        lines.Add($"ray {y:0.0} m up, {a} deg: {h.distance:F2} m, local {ship.InverseTransformPoint(h.point):F2}, normal local {(Quaternion.Inverse(ship.rotation) * h.normal):F2}, {h.collider.name} ({h.collider.transform.root.name})");
                    else lines.Add($"ray {y:0.0} m up, {a} deg: nothing");
                }
            Physics.Raycast(mid, Vector3.up, out var roof, 10f, solid, QueryTriggerInteraction.Ignore);
            lines.Add($"ceiling {roof.distance + 1.4f:F2} m above the floor ({roof.collider?.name})");
            foreach (var c in Object.FindObjectsOfType<Collider>().Where(c => c.enabled && !c.isTrigger && b.Intersects(c.bounds)).OrderBy(c => c.name))
                lines.Add($"collider {c.name} ({c.transform.root.name}/{c.transform.parent?.name}) layer {LayerMask.LayerToName(c.gameObject.layer)}: local min {ship.InverseTransformPoint(c.bounds.min):F2} max {ship.InverseTransformPoint(c.bounds.max):F2}");
            foreach (var u in Object.FindObjectsOfType<PlaceableShipObject>())
                lines.Add($"furniture {u.name} ({u.parentObject?.name}) at local {ship.InverseTransformPoint(u.transform.position):F2}");
            File.WriteAllLines(Path.Combine(BepInEx.Paths.BepInExRootPath, "Pegasus-probe.txt"), lines);
            Note($"probe: {lines.Count} lines written");
            for (int a = 0; a < 360; a += 90)
            {
                float turn = ship.eulerAngles.y + a;
                yield return Picture($"probe-{a}", () => mid, turn, 0.01f, 0f, true, 0.6f);
            }
            Check("probe written", () => null);
        }
    }
}
