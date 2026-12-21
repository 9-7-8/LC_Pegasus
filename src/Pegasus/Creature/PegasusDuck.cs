using UnityEngine;

namespace PegasusMod
{
    /// <summary>Its rider ducks under low things at the ship, like the top of the door frame (0.6.17). Sitting up, a rider's
    /// head is about a metre above the pegasus's own head, so on its back the pair can't fit through the doorway. Near the
    /// ship, every game measures the room above the pegasus (where it is and just ahead of it) against the ship itself, and
    /// its rider leans forwards and sinks onto its back by exactly as much as is missing, plus a margin, and sits up again
    /// once there's room. Every game works it out from the pegasus's own place, so nothing more has to be sent: everyone
    /// sees the same rider ducking. Its body shrinks only as far as the rider has actually ducked, so neither can go
    /// into anything.</summary>
    internal partial class Pegasus
    {
        internal const float MostDuck = TallRidden - Tall;  // a rider can get down to its own height, no lower (m)
        internal const float DuckMargin = 0.1f;             // room left between the rider and what they duck under (m)
        internal const float DuckNear = 6f;                 // how close to the ship's room it has to be (m)
        internal const float DuckSpeed = 3f;                // how fast a rider ducks or sits up (m/s)
        internal const float DuckSeat = 0.25f;              // how much of the duck is sinking onto its back; the rest is leaning forwards
        internal const float DuckLean = 75f;                // the furthest a rider leans forwards (degrees)
        static readonly float[] DuckAhead = { 0.5f, 1f, 1.5f, 2f }; // where it looks for low things ahead of it (m)

        /// <summary>How far its rider is ducking now (m): 0 sitting up, MostDuck right down.</summary>
        internal float Duck;
        /// <summary>The part of the duck that's sinking onto its back (the rest is leaning forwards).</summary>
        internal float DuckDown => Mathf.Min(Duck, DuckSeat);
        /// <summary>The part of the duck that's leaning forwards.</summary>
        internal float DuckLeanDrop => Duck - DuckDown;

        bool toldDuck; float deepestDuck, lowestRoof;

        /// <summary>Whether this place is close enough to the ship for its rider to look out for low things.</summary>
        internal static bool NearShip(Vector3 at)
        {
            var box = StartOfRound.Instance != null ? StartOfRound.Instance.shipInnerRoomBounds : null;
            if (box == null) return false;
            var b = box.bounds; b.Expand(DuckNear * 2f);
            return b.Contains(at);
        }

        /// <summary>The room above its own head at this place (m), up to what a rider sitting up would need plus the margin.
        /// It looks up from the top of its body with a ball nearly as wide as it, so the top of a door frame counts.</summary>
        internal static float RoomAbove(Vector3 pos)
        {
            float most = MostDuck + DuckMargin;
            return Physics.SphereCast(pos + Vector3.up * (Tall - Radius), Radius * 0.95f, Vector3.up, out var hit, most, Solid, QueryTriggerInteraction.Ignore)
                ? hit.distance : most;
        }

        /// <summary>How far a rider has to duck here (m), going this way: what's missing above it and above where it's
        /// about to be, plus the margin. 0 away from the ship.</summary>
        internal static float DuckFor(Vector3 pos, Vector3 way)
        {
            if (!NearShip(pos)) return 0f;
            float room = RoomAbove(pos);
            way.y = 0f;
            if (way.sqrMagnitude > 0.0001f)
            {
                way.Normalize();
                foreach (float a in DuckAhead) room = Mathf.Min(room, RoomAbove(pos + way * a));
            }
            return Mathf.Clamp(MostDuck + DuckMargin - room, 0f, MostDuck);
        }

        /// <summary>Every game, every frame: ducks its rider or sits them up. It ducks for where it's going (or facing, standing
        /// still); it sits up only as far as there's room where it is now.</summary>
        void DuckStep(float dt)
        {
            if (Rider < 0 || Dead) { Duck = 0f; toldDuck = false; return; }
            var flat = new Vector3(Vel.x, 0f, Vel.z);
            var way = flat.sqrMagnitude > 0.09f ? flat : transform.forward;
            float want = DuckFor(transform.position, way);
            Duck = Mathf.MoveTowards(Duck, want, DuckSpeed * dt);
            if (!Mine) return;
            // One line in the log each time a rider ducks under something and sits up again, for testing
            if (Duck > 0.02f)
            {
                if (!toldDuck) { toldDuck = true; deepestDuck = 0f; lowestRoof = float.MaxValue; }
                deepestDuck = Mathf.Max(deepestDuck, Duck);
                lowestRoof = Mathf.Min(lowestRoof, Tall + RoomAbove(transform.position));
            }
            else if (toldDuck)
            {
                toldDuck = false;
                string roof = lowestRoof < Tall + MostDuck + DuckMargin - 0.001f ? $"the lowest thing above it was {lowestRoof:0.00} m above its hooves" : "nothing was right above it";
                Plugin.Log.LogInfo($"Rider ducked: down {deepestDuck:0.00} m at most (a rider sitting up needs {TallRidden:0.00} m); {roof}; sitting up again at {transform.position}");
                LastDuck = deepestDuck;
            }
        }

        /// <summary>How far its rider ducked the last time they sat up again (for the self-test).</summary>
        internal float LastDuck;

        /// <summary>Ducks its rider straight away as far as this place needs, for when it's put somewhere new.</summary>
        internal void DuckNow(Vector3 at) { if (Rider >= 0) Duck = Mathf.Max(Duck, DuckFor(at, Vector3.zero)); }
    }
}
