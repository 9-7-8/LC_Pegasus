using System;
using System.Collections;
using System.Linq;
using GameNetcodeStuff;
using UnityEngine;

namespace PegasusMod
{
    /// <summary>The idle moves (0.6.3): on while it stands still with nobody on it, its head higher than the clip alone,
    /// gone again when someone gets on, and the occasional moves planned from the shared clock. Part of --pegasus-features.</summary>
    internal static partial class SelfTest
    {
        static IEnumerator IdlePart(Pegasus p, PlayerControllerB me)
        {
            var idle = p.Idle;
            Check("idle: a live pegasus has the idle moves", () => idle != null && p.Anim.Idle == idle ? null : "it doesn't");
            if (idle == null) yield break;

            // the plan: the same numbers for the same pegasus and time on every game, different for another pegasus
            Check("idle: the occasional moves are planned the same way every time, and differently for each pegasus", () =>
                PegIdle.Roll(p.Id, 1, 12345, 0) != PegIdle.Roll(p.Id, 1, 12345, 0) ? "two answers for the same thing"
                : Enumerable.Range(0, 20).All(s => PegIdle.Roll(p.Id, 1, s, 0) == PegIdle.Roll(p.Id + 1, 1, s, 0)) ? "another pegasus has the same plan" : null);
            int grazes = 0, shakes = 0, wings = 0;
            for (double t = 0; t < 1200; t += 0.5)
            {
                if (PegIdle.GrazesAt(p.Id, t, false)) grazes++;
                if (PegIdle.During(p.Id, 2, t, PegIdle.ShakeEvery, PegIdle.ShakeChance, PegIdle.ShakeFor, out _, out _)) shakes++;
                if (PegIdle.During(p.Id, 4, t, PegIdle.WingsEvery, PegIdle.WingsChance, PegIdle.WingsFor, out _, out _)) wings++;
            }
            Note($"idle: in 20 minutes it would graze {grazes / 2f:0} s, shake its head {shakes / 2f:0.0} s and settle its wings {wings / 2f:0.0} s");
            Check("idle: in 20 minutes it grazes, shakes its head and settles its wings, and grazes less than a third of the time", () =>
                grazes == 0 || shakes == 0 || wings == 0 ? $"grazes {grazes}, shakes {shakes}, wings {wings}" : grazes > 2400 / 3 ? $"it grazes {grazes / 24f:0}% of the time" : null);

            // standing still: on, and its head is higher than the clip's own
            Stand(p, p.transform.position);
            var face = p.transform.position - me.transform.position; face.y = 0f;
            if (face.sqrMagnitude > 0.01f) me.transform.rotation = Quaternion.LookRotation(face); // so it's seen, and its bones are posed
            int headBone = Array.IndexOf(Model.Bones, "b:Bone.003");
            var head = headBone >= 0 ? p.Anim.Bones[headBone] : null;
            Check("idle: its head bone was found", () => head != null ? null : "it wasn't");
            if (head == null) yield break;
            float Height() => head.position.y - p.transform.position.y;
            Plugin.C.IdleAnimations.Value = false;
            yield return Wait(0.8f);
            yield return new WaitForEndOfFrame();
            float plain = Height();
            Check("idle: with IdleAnimations off it just stands", () => idle.Weight > 0f ? $"weight {idle.Weight:0.00}" : p.Anim.Current != "idle" ? $"it's playing {p.Anim.Current}" : null);
            Plugin.C.IdleAnimations.Value = true;
            yield return Until(() => idle.Weight >= 1f && idle.HeadWeight >= 1f, 20f); // after any graze
            yield return new WaitForEndOfFrame();
            float up = Height();
            Note($"idle: head {plain:0.00} m up with the clip alone, {up:0.00} m with the idle moves (look {p.Anim.Current})");
            Check("idle: standing still with nobody on it, the idle moves are on", () => idle.Weight < 1f ? $"weight {idle.Weight:0.00}" : null);
            Check("idle: it holds its head up, higher than the clip alone", () => up < plain + 0.03f ? $"{up:0.00} m against {plain:0.00} m" : null);
            yield return Picture("26-idle-head-up", () => p.transform.position + Vector3.up * 1.6f, p.Yaw + 90f, 4.5f, 0.4f, true);

            // getting on: they blend out (FadeOut), and the riding clip is left alone
            yield return Mount(p, me);
            yield return new WaitForEndOfFrame();
            float riding = Height();
            Check("idle: once someone is on, the idle moves have blended out", () => idle.Weight > 0f || idle.HeadWeight > 0f ? $"weight {idle.Weight:0.00}, head {idle.HeadWeight:0.00}" : p.Anim.Current == "graze" ? "it's grazing with a rider" : null);
            Check("idle: riding, its head is where the clip puts it", () => Near(riding, plain, 0.02f, "head height"));
            yield return Dismount(p, me);
            Stand(p, p.transform.position);
            yield return Wait(PegIdle.FadeIn + 0.5f);
            Check("idle: after getting off, they blend back in", () => idle.Weight < 0.99f ? $"weight {idle.Weight:0.00}" : null);
        }
    }
}
