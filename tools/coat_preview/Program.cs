using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using PegasusMod;

/// <summary>Paints coats without the game, using the mod's own Coat.cs.
/// dotnet run --project tools/coat_preview -- pegasus.bytes OUTDIR number...   (a picture of each coat's texture, as .ppm)
/// dotnet run --project tools/coat_preview -- pegasus.bytes OUTDIR check       (checks, and how common each kind is)</summary>
static class Program
{
    static int Main(string[] a)
    {
        var map = Load(a[0], out int points);
        Directory.CreateDirectory(a[1]);
        Console.WriteLine($"{points} points, {map.Used * 100.0 / map.Part.Length:0}% of the texture used, {map.Overlaps} overlapping pixels");
        foreach (var g in map.Part.GroupBy(p => p).OrderBy(g => g.Key)) Console.WriteLine($"  {g.Key}: {g.Count()}");
        if (a[2] == "check") return Check(map);
        if (a[2] == "kinds")
        {
            // the first few numbers of each kind that's hard to find by chance
            var all = Enumerable.Range(1, 4000).Select(i => new Coat(i)).ToList();
            var some = all.Where(c => !c.Magic && c.Grey == 0).GroupBy(c => c.Pattern).Where(g => g.Key != Coat.White.None).SelectMany(g => g.Take(3))
                .Concat(all.Where(c => c.Magic).GroupBy(c => c.Palette).Select(g => g.First()))
                .Concat(all.Where(c => !c.Magic && c.Pattern == Coat.White.None && c.Grey > 0.2 && c.Grey < 0.7).Take(2))
                .Concat(all.Where(c => !c.Magic && c.Pattern == Coat.White.None && c.Grey == 0 && c.Dilute == Coat.Dilution.Dun).Take(2));
            Console.WriteLine("KINDS " + string.Join(" ", some.Select(c => c.Number)));
            return 0;
        }
        Regions(map, Path.Combine(a[1], "regions.ppm"));
        foreach (var s in a.Skip(2))
        {
            int n = int.Parse(s);
            var c = new Coat(n);
            var t = Stopwatch.StartNew();
            var px = c.Paint(map);
            c.Wings(out var r, out var g, out var b);
            Console.WriteLine($"COAT {n}|{c.Describe()}|{r:0.000},{g:0.000},{b:0.000}|{t.ElapsedMilliseconds} ms");
            Save(Path.Combine(a[1], $"coat{n}.ppm"), px);
        }
        return 0;
    }

    static int Check(CoatMap map)
    {
        int bad = 0;
        void Must(string what, bool ok) { Console.WriteLine((ok ? "PASS  " : "FAIL  ") + what); if (!ok) bad++; }
        Must("no pixel is used twice", map.Overlaps == 0);
        foreach (Region r in Enum.GetValues(typeof(Region))) Must($"some of the texture is {r}", map.Part.Count(p => p == r) > 150);
        int left = map.Part.Where((p, i) => p != Region.None && map.X[i] < -0.001f).Count(), right = map.Part.Where((p, i) => p != Region.None && map.X[i] > 0.001f).Count();
        Must($"both sides get about the same space ({left} and {right})", Math.Abs(left - right) < 0.15 * (left + right));
        bool Same(byte[] x, byte[] y) => x.AsSpan().SequenceEqual(y);
        var one = new Coat(12345).Paint(map);
        Must("the same number always gives the same coat", Same(one, new Coat(12345).Paint(map)));
        Must("different numbers give different coats", !Same(one, new Coat(12346).Paint(map)));
        Must("the biggest number works", new Coat(int.MaxValue).Paint(map).Length == one.Length);
        Must("the locked coats are what they've always been, down to every pixel", Locked(map) is string first && (Known == "" || first == Known) && Show(first));
        // pure black and pure white (0.6.13): numbers of their own, one colour all over
        double Light(byte[] px) { double s = 0; int k = 0; for (int i = 0; i < map.Part.Length; i++) if (map.Part[i] != Region.None) { s += px[i * 3] + px[i * 3 + 1] + px[i * 3 + 2]; k++; } return s / (3 * 255.0 * k); }
        double dark = Light(new Coat(Coat.PureBlack).Paint(map)), pale = Light(new Coat(Coat.PureWhite).Paint(map));
        Console.WriteLine($"pure black {dark:0.000}, pure white {pale:0.000} (how light, 0 to 1)");
        Must("pure black is black all over, and pure white is white all over", dark < 0.08 && pale > 0.85);
        Must("pure black and pure white are lower than any hand-made coat's number", Coat.PureBlack < -2000000000 && Coat.PureWhite < -2000000000 && Coat.PureBlack != Coat.PureWhite);
        Must("a new pegasus is pure black or pure white only now and then", Coat.Pick(0.01, 7) == Coat.PureBlack && Coat.Pick(0.05, 7) == Coat.PureWhite && Coat.Pick(0.5, 7) == 7);
        var many = Enumerable.Range(1, 20000).Select(i => new Coat(i * 7919)).ToList();
        string Share<T>(Func<Coat, T> f) => string.Join(", ", many.GroupBy(f).OrderByDescending(g => g.Count()).Select(g => $"{g.Key} {g.Count() * 100.0 / many.Count:0.0}%"));
        Console.WriteLine("colours: " + Share(c => c.Colour)); Console.WriteLine("dilutions: " + Share(c => c.Dilute)); Console.WriteLine("patterns: " + Share(c => c.Pattern));
        Console.WriteLine($"grey {many.Count(c => c.Grey > 0) * 100.0 / many.Count:0.0}%, magical {many.Count(c => c.Magic) * 100.0 / many.Count:0.0}% ({Share(c => c.Magic ? c.Palette : -1)})");
        Must("every colour, dilution, pattern and palette turns up", many.Select(c => c.Colour).Distinct().Count() == 3 && many.Select(c => c.Dilute).Distinct().Count() == 6
            && many.Select(c => c.Pattern).Distinct().Count() == 6 && many.Where(c => c.Magic).Select(c => c.Palette).Distinct().Count() == 6);
        Console.WriteLine(bad == 0 ? "ALL PASSED" : $"{bad} FAILED");
        return bad == 0 ? 0 : 1;
    }

    /// <summary>Saved pegasi keep only their number, so these can't change: 0.1.0 is released with them. If the model's texture layout changes, the pixels will move, so check the pictures before changing this.</summary>
    const string Known = "black champagne/grey bay/grey chestnut/d45ff5a329af39f8";
    static string Locked(CoatMap map)
    {
        // some of each kind: every pixel, and the colour of the wings
        ulong h = 14695981039346656037UL;
        foreach (int n in new[] { 1, 2, 27, 28, 33, 41, 60, 64, 71, 1000, 12345, int.MaxValue })
        {
            var c = new Coat(n);
            foreach (var b in c.Paint(map)) h = unchecked((h ^ b) * 1099511628211UL);
            c.Wings(out var r, out var g, out var bl);
            foreach (var v in new[] { r, g, bl }) h = unchecked((h ^ (ulong)Math.Round(v * 255)) * 1099511628211UL);
        }
        return new Coat(1).Describe() + "/" + new Coat(2).Describe() + "/" + new Coat(1000).Describe() + "/" + h.ToString("x16");
    }
    static bool Show(string s) { Console.WriteLine("first coats: " + s); return true; }

    static CoatMap Load(string file, out int points)
    {
        using var r = new BinaryReader(File.OpenRead(file));
        string Text() => Encoding.UTF8.GetString(r.ReadBytes(r.ReadByte()));
        if (Encoding.ASCII.GetString(r.ReadBytes(4)) != "PEG1") throw new InvalidDataException();
        var names = new string[r.ReadInt32()];
        for (int i = 0; i < names.Length; i++) { names[i] = Text(); r.ReadInt32(); for (int k = 0; k < 16; k++) r.ReadSingle(); }
        r.ReadInt32();
        if (Text() != "body") throw new InvalidDataException("the body should be first");
        points = r.ReadInt32();
        var pos = new float[points * 3]; var uv = new float[points * 2]; var bones = new int[points * 4]; var w = new float[points * 4];
        for (int i = 0; i < points; i++)
        {
            for (int k = 0; k < 3; k++) pos[i * 3 + k] = r.ReadSingle();
            for (int k = 0; k < 3; k++) r.ReadSingle();
            uv[i * 2] = r.ReadSingle(); uv[i * 2 + 1] = r.ReadSingle();
            for (int k = 0; k < 4; k++) bones[i * 4 + k] = r.ReadByte();
            for (int k = 0; k < 4; k++) w[i * 4 + k] = r.ReadSingle();
        }
        var tris = new int[r.ReadInt32()];
        for (int i = 0; i < tris.Length; i++) tris[i] = r.ReadInt32();
        return new CoatMap(pos, uv, bones, w, tris, names);
    }

    static void Save(string path, byte[] px)
    {
        int n = CoatMap.Size;
        using var f = File.Create(path);
        f.Write(Encoding.ASCII.GetBytes($"P6 {n} {n} 255\n"));
        for (int y = n - 1; y >= 0; y--) f.Write(px, y * n * 3, n * 3); // pictures start at the top
    }

    static void Regions(CoatMap map, string path)
    {
        byte[][] c = { new byte[] { 20, 20, 20 }, new byte[] { 150, 150, 150 }, new byte[] { 230, 200, 60 }, new byte[] { 230, 120, 200 }, new byte[] { 220, 40, 40 }, new byte[] { 240, 140, 30 },
            new byte[] { 60, 120, 240 }, new byte[] { 40, 200, 220 }, new byte[] { 60, 190, 80 }, new byte[] { 140, 80, 220 } };
        Save(path, map.Part.SelectMany(p => c[(int)p]).ToArray());
    }
}
