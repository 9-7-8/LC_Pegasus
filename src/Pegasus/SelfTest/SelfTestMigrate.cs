using System.Collections;
using System.Linq;
using GameNetcodeStuff;
using UnityEngine;
using Object = UnityEngine.Object;

namespace PegasusMod
{
    /// <summary>Saves from 0.2.0 and before had jars (0.3.0 took them out, her ask 2026-12-06). This loads jars the way an old
    /// save does: each is paid back, a full one becomes a figurine of its pegasus where it stood, and the jars go.</summary>
    internal static partial class SelfTest
    {
        static IEnumerator MigratePart(PlayerControllerB me)
        {
            var sor = StartOfRound.Instance; var term = Object.FindObjectOfType<Terminal>();
            var ship = sor.elevatorTransform;
            var old = Store.New(); old.Bags = 3; int oldId = old.Id; string oldName = old.Name; int oldCoat = old.Coat;
            Jar Old(Vector3 local, int saved)
            {
                var j = Object.Instantiate(Jar.Item.spawnPrefab, ship.TransformPoint(local), Quaternion.identity, ship).GetComponent<Jar>();
                j.fallTime = 0f; j.LoadItemSaveData(saved); // as the game does when it loads a save
                j.isInShipRoom = j.isInElevator = true; j.scrapPersistedThroughRounds = true;
                j.NetworkObject.Spawn();
                return j;
            }
            int credits = term.groupCredits, paid = Jar.Refunded, moved = Jar.Migrated;
            Check("migrate: an old jar is paid back at its old price (120 unless it was changed)", () => Jar.Refund == 120 ? null : $"{Jar.Refund}");
            var full = Old(new Vector3(4f, 0.3f, -6.5f), oldId);
            var empty = Old(new Vector3(6f, 0.3f, -7.5f), -1);
            var home = Old(new Vector3(7f, 0.3f, -5.5f), -4); // empty, but home to pegasus 3 in 0.2.0
            Check("migrate: an old jar can't be picked up or seen by the scan", () => full.grabbable || full.GetComponentInChildren<ScanNodeProperties>() != null ? "it can" : null);
            // the ship is on the ground, so the figurine may wake almost at once: watch for it every frame
            Jar.LastFigurine = default;
            yield return Until(() => Jar.LastFigurine.Peg == oldId, 4f);
            bool made = Jar.LastFigurine.Peg == oldId; var figAt = Jar.LastFigurine.At; bool figInShip = Jar.LastFigurine.InShip && Pegasus.InShip(figAt);
            yield return Wait(1f);
            Note($"migrate: credits {credits} -> {term.groupCredits}; {Jar.Migrated - moved} jars changed");
            Check("migrate: every old jar is paid back, once", () => term.groupCredits - credits == 3 * Jar.Refund && Jar.Refunded - paid == 3 * Jar.Refund ? null : $"{term.groupCredits - credits} credits");
            Check("migrate: the jars are gone", () => Object.FindObjectsOfType<Jar>().Any(j => j != null && j.IsSpawned) ? "some are still there" : null);
            Check("migrate: a full jar's pegasus is a figurine in the ship where the jar was, with its name, coat and bags", () => !made ? "no figurine" : !figInShip ? "it isn't in the ship"
                : Store.Get(oldId).Name != oldName || Store.Get(oldId).Coat != oldCoat || Store.Get(oldId).Bags != 3 ? "its details changed" : Flat(figAt - ship.TransformPoint(new Vector3(4f, 0.3f, -6.5f))) > 0.5f ? "somewhere else" : null);
            Check("migrate: an empty one doesn't make a pegasus", () => Object.FindObjectsOfType<Figurine>().Count(f => f.Peg != oldId && f.IsSpawned) == 0 ? null : "it did");
            if (made)
            {
                yield return Until(() => Pegasus.All.Any(x => x.Data?.Id == oldId), 8f);
                var woke = Pegasus.All.FirstOrDefault(x => x.Data?.Id == oldId);
                Check("migrate: the ship is on the ground, so the figurine wakes in the ship as the same pegasus", () => woke == null ? "it didn't wake" : !woke.InShipNow ? $"outside the ship, at {ship.InverseTransformPoint(woke.transform.position):F1} in the ship's own terms" : woke.Data.Bags != 3 || woke.Anim.Bags.Count != 3 ? "its bags changed" : null);
                if (woke != null) { yield return Picture("43-migrated", () => woke.transform.position + Vector3.up * 1.2f, ship.eulerAngles.y + 150f, 4f, 0.6f, true, 0.4f); woke.Net_.Despawn(true); }
            }
            term.groupCredits = credits; term.SyncGroupCreditsClientRpc(credits, term.numberOfItemsInDropship);
            Store.All.Remove(oldId);
            yield return Wait(0.5f);
        }
    }
}
