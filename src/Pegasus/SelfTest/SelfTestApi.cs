using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using GameNetcodeStuff;
using UnityEngine;
using Object = UnityEngine.Object;

namespace PegasusMod
{
    internal static partial class SelfTest
    {
        // ---------------- the public API (5hr): coats, tack, names, wild pegasi and the events
        static IEnumerator ApiPart(Pegasus p, PlayerControllerB me)
        {
            var info = Api.Of(p.gameObject);
            Check("api: a pegasus can be found from its game object", () => info != null && info.Id == p.Data.Id && info.Name == p.Data.Name ? null : "it can't");
            int riders = 0; PlayerControllerB lastRider = null;
            Action<PegasusInfo, PlayerControllerB> onRider = (x, who) => { if (x.Id == p.Data.Id) { riders++; lastRider = who; } };
            Api.RiderChanged += onRider;

            // a hand-made coat, painted over a template: blue with a white blaze down the middle
            var tex = Api.CoatTemplate(7);
            Check("api: a coat template is 512 x 512", () => tex != null && tex.width == CoatMap.Size && tex.height == CoatMap.Size ? null : "it isn't");
            var px = tex.GetPixels32();
            for (int i = 0; i < px.Length; i++) { int x = i % tex.width; px[i] = Mathf.Abs(x - tex.width / 2) < 20 ? new Color32(250, 250, 250, 255) : new Color32((byte)(px[i].r / 4), (byte)(px[i].g / 3), 200, 255); }
            tex.SetPixels32(px); tex.Apply(true);
            int blue = Api.AddCoat("selftest.blue", tex, new Color(0.3f, 0.5f, 1f), 0f);
            Check("api: a hand-made coat's number is below 0 and the same from its id", () => blue < 0 && Api.CoatNumber("selftest.blue") == blue ? null : $"{blue}");
            int own = p.Data.Coat;
            yield return Mount(p, me); // so it stays still
            Check("api: RiderChanged says who got on", () => riders == 1 && lastRider == me ? null : $"{riders} calls, rider {lastRider?.playerUsername}");
            me.transform.rotation = Quaternion.Euler(0f, p.Yaw, 0f);
            Check("api: SetCoat works on the host", () => Api.SetCoat(info, blue) ? null : "refused");
            yield return Until(() => p.Anim.Look != null && p.Anim.Look.Number == blue, 5f);
            Check("api: it wears the hand-made coat's own texture", () => p.Anim.Look?.Number != blue ? "not worn" : p.Anim.Skin.sharedMaterials[0].GetTexture("_BaseColorMap") != tex ? "a different texture" : null);
            yield return Picture("25-api-coat", () => p.transform.position + Vector3.up * 1.4f, p.Yaw + 40f, 5f, 0.7f);

            // a hand-made coat whose mod isn't here: a made-up coat instead
            int missing = Api.CoatNumber("selftest.not-installed");
            Api.SetCoat(info, missing);
            yield return Until(() => p.Anim.Look != null && p.Anim.Look.Number == missing && p.Anim.Look.Ready, 10f);
            Check("api: a coat whose mod is missing wears a made-up coat", () => p.Anim.Look?.Number != missing ? "not worn" : p.Anim.Look.Texture == null ? "not painted" : null);

            // tack: a coloured block at every place
            var colours = new Dictionary<TackPlace, Color> { [TackPlace.Back] = Color.red, [TackPlace.Neck] = Color.yellow, [TackPlace.Head] = Color.green, [TackPlace.Chest] = Color.cyan, [TackPlace.Rump] = Color.magenta };
            foreach (var kv in colours)
            {
                var place = kv.Key; var colour = kv.Value;
                Api.AddTack("selftest." + place, () =>
                {
                    var c = GameObject.CreatePrimitive(PrimitiveType.Cube);
                    Object.Destroy(c.GetComponent<Collider>());
                    c.transform.localScale = new Vector3(0.35f, 0.12f, 0.35f);
                    c.GetComponent<Renderer>().material = Model.Lit("SelftestTack", colour, 0.2f);
                    return c;
                }, place, place == TackPlace.Back ? 1.5f : 1f, place == TackPlace.Back ? 2f : 1f);
            }
            Api.SetCoat(info, own);
            foreach (var place in colours.Keys) Api.SetTack(info, "selftest." + place, true);
            Api.SetTack(info, "selftest.not-installed", true);
            yield return Wait(0.5f);
            var held = p.Anim.GetComponentsInChildren<Transform>(true).Where(t => t.name.StartsWith("Tack_")).ToList();
            Check("api: each kind of tack is built once, and tack nobody added is skipped", () => held.Count == 5 ? null : $"{held.Count} pieces");
            Vector3 Local(string id) { var t = held.FirstOrDefault(h => h.name == "Tack_selftest." + id); return t == null ? Vector3.zero : p.transform.InverseTransformPoint(t.position); }
            var back = Local("Back"); var head = Local("Head"); var neck = Local("Neck"); var chest = Local("Chest"); var rump = Local("Rump");
            Note($"tack places (m, from its feet; x right, y up, z forwards): back {back:F2}, neck {neck:F2}, head {head:F2}, chest {chest:F2}, rump {rump:F2}");
            Check("api: the tack places are in the right order on its body", () =>
                !(back.y > 1.4f && back.y < 2.3f) ? "the back isn't at saddle height" : !(head.y > back.y && head.z > neck.z) ? "the head isn't up and in front"
                : !(neck.z > back.z && neck.y > back.y + 0.1f && neck.y < head.y) ? "the neck isn't ahead of the back, between it and the head in height" : !(chest.z > back.z && chest.y < back.y) ? "the chest isn't low and in front"
                : !(rump.z < back.z) ? "the rump isn't behind" : held.Any(h => Mathf.Abs(p.transform.InverseTransformPoint(h.position).x) > 0.15f) ? "something is off the middle" : null);
            Check("api: tack changes its speed and stamina", () => Mathf.Abs(Tack.Speed(p) - 1.5f) < 0.001f && Mathf.Abs(Tack.Stamina(p) - 2f) < 0.001f ? null : $"speed x{Tack.Speed(p)}, stamina x{Tack.Stamina(p)}");
            Check("api: tack is kept in its saved details", () => Store.All.TryGetValue(p.Data.Id, out var d) && d.Tack != null && d.Tack.Count == 6 ? null : "it isn't");
            Check("api: PegasusInfo lists its tack", () => info.Tack.Count == 6 ? null : $"{info.Tack.Count}");
            yield return Picture("25-api-tack-side", () => p.transform.position + Vector3.up * 1.4f, p.Yaw + 90f, 4.5f, 0.6f);
            yield return Picture("25-api-tack-front", () => p.transform.position + Vector3.up * 1.4f, p.Yaw + 35f, 4.5f, 1.2f);
            foreach (var place in colours.Keys) Api.SetTack(info, "selftest." + place, false);
            Api.SetTack(info, "selftest.not-installed", false);
            yield return Wait(0.3f);
            Check("api: taking tack off takes it away", () => p.Anim.GetComponentsInChildren<Transform>(true).Any(t => t.name.StartsWith("Tack_")) ? "still there" : Tack.Speed(p) != 1f ? "still faster" : null);
            yield return Until(() => p.Anim.Look != null && p.Anim.Look.Number == own && p.Anim.Look.Ready, 10f);
            yield return Dismount(p, me);
            Check("api: RiderChanged says they got off", () => riders == 2 && lastRider == null ? null : $"{riders} calls, rider {lastRider?.playerUsername}");
            Api.RiderChanged -= onRider;

            // names and the wild count hook
            Api.AddNames("Selftestia");
            bool named = false;
            for (int i = 0; i < 200 && !named; i++) { var d = Store.New(); named = d.Name == "Selftestia"; Store.All.Remove(d.Id); }
            Check("api: added names are given out", () => named ? null : "never in 200 new ones");
            Func<SelectableLevel, int, int> more = (l, n) => n + 2;
            Api.WildCount += more;
            int asked = Api.AskWildCount(StartOfRound.Instance.currentLevel, 1);
            Api.WildCount -= more;
            Check("api: WildCount hooks change the number", () => asked == 3 && Api.AskWildCount(StartOfRound.Instance.currentLevel, 1) == 1 ? null : $"{asked}");

            // a wild one from the API, tamed from the API
            int tamed = 0, appeared = 0;
            Action<PegasusInfo> onTamed = x => tamed++, onWild = x => appeared++;
            Api.Tamed += onTamed; Api.WildAppeared += onWild;
            var wildAt = p.transform.position + Quaternion.Euler(0f, p.Yaw + 90f, 0f) * Vector3.forward * 12f;
            if (Pegasus.Ground(wildAt + Vector3.up * 5f, 1f, 20f, out var hit)) wildAt = hit.point;
            var wild = Api.SpawnWild(wildAt, blue);
            Check("api: SpawnWild gives a wild one", () => wild != null && wild.Wild && wild.Coat == blue ? null : wild == null ? "none" : $"wild {wild.Wild}, coat {wild.Coat}");
            if (wild != null)
            {
                yield return Until(() => Api.All.Any(x => x.Id == wild.Id), 5f);
                Check("api: it's in Api.All", () => Api.All.Any(x => x.Id == wild.Id) ? null : "it isn't");
                Check("api: Tame works on the host", () => Api.Tame(wild) ? null : "refused");
                yield return Until(() => tamed > 0, 3f);
                Check("api: Tamed is told", () => tamed == 1 && !wild.Wild ? null : $"{tamed} times, wild {wild.Wild}");
                Check("api: Feed and ChangeHealth work", () =>
                {
                    Api.ChangeHealth(wild, -0.25f); float h = wild.Health; Api.ChangeHealth(wild, 0.1f);
                    wild.P.Data.Food = 0.2f; Api.Feed(wild, 0.5f);
                    return Mathf.Abs(h - 0.75f) > 0.01f ? $"health {h}" : Mathf.Abs(wild.Health - 0.85f) > 0.01f ? $"health {wild.Health}" : Mathf.Abs(wild.Food - 0.7f) > 0.01f ? $"food {wild.Food}" : null;
                });
                // gone again, so the wild tests later find the moon as they expect
                int wid = wild.Id; wild.P.Net_.Despawn(true); Store.All.Remove(wid);
                yield return Wait(0.5f);
            }
            Api.Tamed -= onTamed; Api.WildAppeared -= onWild;
            Check("api: WildAppeared isn't told for one the API made itself", () => appeared == 0 ? null : $"{appeared}");
            CustomCoats.All.Remove(blue);
            foreach (var place in colours.Keys) Tack.Kinds.Remove("selftest." + place);
        }
    }
}
