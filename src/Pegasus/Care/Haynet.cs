using System;
using System.Linq;
using HarmonyLib;
using UnityEngine;
using Object = UnityEngine.Object;

namespace PegasusMod
{
    /// <summary>The haynet inside the ship (her ask, 2026-12-06: "just put the hay inside the ship instead, so the horse is always
    /// near it"; before 0.3.0 it hung on the outside). It's free, but it's only there once hay has been bought for this ship (her
    /// ask, 2026-12-04), and then it stays for good, saved with the ship, even after
    /// the crew is fired (her answer, 2026-12-05). You buy its hay at the terminal. Hay left in it stays through take-off and is
    /// saved with the ship (her ask, 2026-12-18: "hay, now that it's inside, should no longer disappear when the ship leaves");
    /// being fired empties it. The host decides how much hay there is and whether the net is up. Every game
    /// makes its own net, because it never moves.</summary>
    internal static class Haynet
    {
        internal const float Tall = 1.15f, Near = 30f, EatSeconds = 1f, WildMeal = 0.25f; // a wild one's meal: a quarter of what an empty pegasus eats (an eighth of a full net since 0.6.15)
        /// <summary>The top of the net, and which way is away from the wall, from the ship's own point of view. It hangs on the
        /// wall of the ship's wide room, between the light switch and the file cabinet, where a pegasus eating there stands
        /// clear of the way in from the door (measured in the game, 2026-12-07: that wall is at z = -3.32, from x = 2.06 to 5.26).</summary>
        internal static readonly Vector3 At = new Vector3(3.6f, 1.75f, -3.6f), Out = Vector3.back;
        internal const float Hull = -3.32f;
        /// <summary>A place on the ground just outside the ship's door, from the ship's own point of view (the door is at x = -6.9).</summary>
        internal static readonly Vector3 OutsideDoor = new Vector3(-12f, 0f, -6.6f);

        /// <summary>How much hay one purchase puts in: a full net. 2 since 0.6.15 (her ask, 2026-12-20: "double the functional
        /// amount of hay you get per purchase"); it was 1. The unit didn't change, so hay saved by older versions keeps its amount.</summary>
        internal const float Full = 2f;
        internal static float Hay; // 1 = enough to feed an empty pegasus completely; a full net holds Full
        internal static bool Up;   // hay has been bought for this ship, so the net is there
        internal static bool Heard; // a player who isn't the host: the host has told us about the net since this game started
        internal static GameObject Net_;
        internal const string SaveKey = "Pegasus_HaynetUp", HaySaveKey = "Pegasus_HaynetHay";
        static Transform hay;

        internal static void Make()
        {
            Hay = 0f;
            Up = Heard = false;
            float saved = 0f;
            if (Net.IsHost)
                try
                {
                    string file = GameNetworkManager.Instance.currentSaveFileName;
                    Up = ES3.Load(SaveKey, file, false);
                    saved = Up ? Mathf.Clamp(ES3.Load(HaySaveKey, file, 0f), 0f, Full) : 0f;
                    if (Up) Plugin.Log.LogInfo($"Haynet loaded from the save: {saved * 100f:0}% full");
                }
                catch (Exception e) { Plugin.Log.LogWarning($"Couldn't load the haynet: {e.Message}"); }
            var ship = StartOfRound.Instance.elevatorTransform;
            Net_ = new GameObject("PegasusHaynet");
            Net_.transform.SetParent(ship, false);
            Net_.transform.localPosition = At - Vector3.up * Tall; Net_.transform.localRotation = Quaternion.LookRotation(Out);
            Shape.Haynet.Build(Net_.transform, Tall, 0);
            Shape.Haynet.Paint(Net_.transform);
            hay = Net_.transform.Find("Hay");
            // the bracket: a bar from the hull to the hook, with a plate where it's fixed on
            float far = Mathf.Abs(At.z - Hull);
            Bar(new Vector3(0f, Tall, -far / 2f), new Vector3(0.05f, 0.05f, far + 0.06f));
            Bar(new Vector3(0f, Tall, -far + 0.02f), new Vector3(0.22f, 0.30f, 0.04f));
            Set(saved, Up);
            if (!Net.IsHost) Net.Act("askhay", 0); // the host says whether it's up, and how much hay is in it
        }

        /// <summary>Host, while saving in orbit: whether the net is up, and how much hay is in it.</summary>
        internal static void Save()
        {
            try
            {
                string file = GameNetworkManager.Instance.currentSaveFileName;
                ES3.Save(SaveKey, Up, file);
                ES3.Save(HaySaveKey, Hay, file);
            }
            catch (Exception e) { Plugin.Log.LogWarning($"Couldn't save the haynet: {e.Message}"); }
        }

        /// <summary>Everyone, when the crew is fired: the net stays up, but its hay goes with the rest of the ship's things.</summary>
        internal static void Fired()
        {
            if (Hay > 0.004f) Plugin.Log.LogInfo("Fired: the haynet was emptied");
            Set(0f);
            if (Net.IsHost) { Net.SendHay(); Save(); }
        }

        static void Bar(Vector3 at, Vector3 size)
        {
            var bar = GameObject.CreatePrimitive(PrimitiveType.Cube);
            Object.DestroyImmediate(bar.GetComponent<Collider>()); // nothing can bump into any of it
            bar.name = "Hook"; bar.transform.SetParent(Net_.transform, false);
            bar.transform.localPosition = at; bar.transform.localScale = size;
            Shape.Haynet.Paint(Net_.transform);
        }

        /// <summary>Everyone: this much hay is in it now, and whether the net is there at all.</summary>
        internal static void Set(float amount, bool up)
        {
            Up = up; Set(amount);
        }

        /// <summary>Everyone: this much hay is in it now.</summary>
        internal static void Set(float amount)
        {
            Hay = Mathf.Clamp(amount, 0f, Full);
            if (Net_ != null) Net_.SetActive(Up);
            if (hay == null) return;
            hay.gameObject.SetActive(Hay > 0.004f);
            hay.localScale = new Vector3(Tall, Tall * Mathf.Lerp(0.35f, 1f, Hay / Full), Tall);
        }

        /// <summary>Where a pegasus stands to eat: on the ground in front of the net, so its mouth is by the hay.</summary>
        internal static bool Stand(out Vector3 spot)
        {
            spot = Vector3.zero;
            if (Net_ == null) return false;
            var t = Net_.transform;
            var at = t.position + Vector3.up * 0.6f + t.forward * 1.75f;
            if (!Physics.Raycast(at, Vector3.down, out var hit, 8f, StartOfRound.Instance.collidersAndRoomMaskAndDefault, QueryTriggerInteraction.Ignore)) return false;
            spot = hit.point;
            return true;
        }

        /// <summary>Host: whether this pegasus should go and eat.</summary>
        internal static bool Wants(Pegasus p, out Vector3 spot)
        {
            spot = Vector3.zero;
            var sor = StartOfRound.Instance;
            return Up && Hay > 0.004f && p.Data != null && !p.Data.Wild && !p.Dying && p.Data.Food < 0.9f && sor.shipHasLanded && !sor.shipIsLeaving
                && Stand(out spot) && Vector3.Distance(p.transform.position, spot) <= Near && !Hazard.Body(spot, 0.3f);
        }

        /// <summary>On the ground just outside the ship's door (or the net's spot if there isn't ground there).</summary>
        internal static Vector3 Outside()
        {
            var door = StartOfRound.Instance.elevatorTransform.TransformPoint(OutsideDoor);
            if (UnityEngine.AI.NavMesh.SamplePosition(door, out var hit, 10f, UnityEngine.AI.NavMesh.AllAreas) && !Pegasus.InShip(hit.position)) return hit.position;
            return Stand(out var spot) ? spot : door;
        }

        /// <summary>Host: whether the net calls this wild pegasus (5ek, her ask 2026-12-05: "can we also have a full haynet attract
        /// wild pegasi from anywhere on the moon? To make taming easier"). Anywhere on the moon, while nobody is on it.</summary>
        internal static bool Calls(Pegasus p, out Vector3 spot)
        {
            spot = Vector3.zero;
            var sor = StartOfRound.Instance;
            return Plugin.C.HaynetCallsWild.Value && Up && Hay > 0.004f && p.Data != null && p.Data.Wild && !p.Dying && !p.Dead && p.Rider < 0
                && p.Break == Breaking.No && !p.Mind.AteHay && sor.shipHasLanded && !sor.shipIsLeaving && !Care.AtCompany
                && Stand(out spot) && !Hazard.Body(spot, 0.3f);
        }

        /// <summary>Host: it eats as much as it needs, if there's that much.</summary>
        internal static void Eat(Pegasus p)
        {
            if (p.Data.Wild)
            {
                // a wild one is never hungry, but it eats a meal of hay once (5ek)
                if (p.Mind.AteHay || Hay <= 0.004f) return;
                p.Mind.AteHay = true;
                Set(Hay - Mathf.Min(Hay, WildMeal));
                p.Data.Tries++; // easier to tame, as if it had thrown someone off once more
                p.Home = Outside(); // its new spot: just outside the ship's door, where the crew can find it
                Net.SendHay(); Net.SendInfo(p);
                Plugin.Log.LogInfo($"A wild pegasus ate from the haynet: taming chance now {Wild.TameChance(p.Data.Tries) * 100f:0}%");
                return;
            }
            float eaten = Mathf.Min(Hay, 1f - p.Data.Food);
            if (eaten <= 0f) return;
            p.Data.Food += eaten; Set(Hay - eaten);
            Net.SendHay(); Net.SendInfo(p);
        }

        /// <summary>Host: a player has bought hay at the terminal.</summary>
        internal static void Buy()
        {
            var term = Object.FindObjectOfType<Terminal>();
            var sor = StartOfRound.Instance;
            int price = Plugin.C.HayPrice.Value;
            if (term == null || Hay > Full - 0.005f || term.groupCredits < price) return;
            term.groupCredits -= price;
            term.SyncGroupCreditsClientRpc(term.groupCredits, term.numberOfItemsInDropship);
            if (!Up) Plugin.Log.LogInfo("The first hay was bought, so the haynet is up now");
            Set(Full, true); Net.SendHay();
        }

        // ---------------- the terminal ----------------
        static TerminalNode node;
        internal static TerminalNode Answer(Terminal term)
        {
            int price = Plugin.C.HayPrice.Value;
            string text;
            if (Hay > Full - 0.005f) text = "The haynet is already full.";
            else if (term.groupCredits < price) text = $"You don't have enough credits. Hay costs ${price}, and you have ${term.groupCredits}.";
            else
            {
                text = (Up ? "The haynet in the ship is now full." : "A haynet has been hung up inside the ship, by the file cabinet, and it's now full.")
                    + $" It cost ${price}.\n\nHay left in it stays there, even when the ship leaves.";
                Net.Act("hay", 0);
            }
            if (node == null) { node = ScriptableObject.CreateInstance<TerminalNode>(); node.name = "PegasusHay"; node.hideFlags = HideFlags.HideAndDontSave; }
            node.clearPreviousText = true; node.maxCharactersToType = 35;
            node.displayText = "\n\n\n" + text + "\n\n";
            return node;
        }

        internal static bool IsHay(string typed)
        {
            var words = new string((typed ?? "").ToLowerInvariant().Where(ch => char.IsLetter(ch) || ch == ' ').ToArray()).Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            return words.Length == 1 && words[0] == "hay" || words.Length == 2 && words[0] == "buy" && words[1] == "hay";
        }

        [HarmonyPatch(typeof(Terminal))]
        internal static class TerminalPatches
        {
            [HarmonyPrefix, HarmonyPatch("ParsePlayerSentence"), HarmonyPriority(Priority.High)]
            static bool Buy(Terminal __instance, ref TerminalNode __result)
            {
                if (__instance.currentNode != null && __instance.currentNode.overrideOptions) return true; // it's asking them to confirm something else
                string all = __instance.screenText.text;
                if (__instance.textAdded <= 0 || __instance.textAdded > all.Length || !IsHay(all.Substring(all.Length - __instance.textAdded))) return true;
                __result = Answer(__instance);
                return false;
            }

            /// <summary>Adds hay to the end of the store's list of items.</summary>
            [HarmonyPrefix, HarmonyPatch("TextPostProcess")]
            static void List(ref string modifiedDisplayText)
            {
                const string items = "[buyableItemsList]";
                if (modifiedDisplayText != null && modifiedDisplayText.Contains(items))
                    modifiedDisplayText = modifiedDisplayText.Replace(items, items + $"\n* Hay (fills the haynet)  //  Price: ${Plugin.C.HayPrice.Value}");
            }
        }
    }
}
