using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;

namespace PegasusMod
{
    /// <summary>Loads the pegasus and jar models that tools/export.py and tools/export_jar.py make (their formats are described there).</summary>
    internal static class Model
    {
        internal class Clip { public string Name; public float Seconds; public bool Loop; public int Frames; public float[] Data; }

        internal const float Scale = 1.45f;        // how much bigger than the original model it is in the game
        internal const float WalkSpeed = 0.701f;   // the walk's own speed, before Scale (export.py prints it)

        internal static string[] Bones;
        internal static int[] Parents;
        static Matrix4x4[] bind;
        internal static readonly Dictionary<string, Clip> Clips = new Dictionary<string, Clip>();
        static Mesh mesh, jarGlass, jarLid;
        static Material[] coat;
        static Material glass, lid;

        static byte[] Resource(string name)
        {
            using (var s = typeof(Model).Assembly.GetManifestResourceStream("Pegasus." + name))
            using (var m = new MemoryStream()) { s.CopyTo(m); return m.ToArray(); }
        }

        static string Text(BinaryReader r) => Encoding.UTF8.GetString(r.ReadBytes(r.ReadByte()));
        static Vector3 V3(BinaryReader r) => new Vector3(r.ReadSingle(), r.ReadSingle(), r.ReadSingle());

        internal static void Load()
        {
            using (var r = new BinaryReader(new MemoryStream(Resource("pegasus.bytes"))))
            {
                if (Encoding.ASCII.GetString(r.ReadBytes(4)) != "PEG1") throw new InvalidDataException("not a pegasus file");
                int n = r.ReadInt32();
                Bones = new string[n]; Parents = new int[n]; bind = new Matrix4x4[n];
                for (int i = 0; i < n; i++)
                {
                    Bones[i] = Text(r); Parents[i] = r.ReadInt32();
                    var m = new Matrix4x4();
                    for (int y = 0; y < 4; y++) for (int x = 0; x < 4; x++) m[y, x] = r.ReadSingle();
                    bind[i] = m;
                }
                var verts = new List<Vector3>(); var normals = new List<Vector3>(); var uvs = new List<Vector2>(); var weights = new List<BoneWeight>();
                int parts = r.ReadInt32();
                var tris = new int[parts][];
                for (int p = 0; p < parts; p++)
                {
                    Text(r);
                    int first = verts.Count, count = r.ReadInt32();
                    for (int i = 0; i < count; i++)
                    {
                        verts.Add(V3(r)); normals.Add(V3(r)); uvs.Add(new Vector2(r.ReadSingle(), r.ReadSingle()));
                        var b = r.ReadBytes(4);
                        weights.Add(new BoneWeight
                        {
                            boneIndex0 = b[0], boneIndex1 = b[1], boneIndex2 = b[2], boneIndex3 = b[3],
                            weight0 = r.ReadSingle(), weight1 = r.ReadSingle(), weight2 = r.ReadSingle(), weight3 = r.ReadSingle(),
                        });
                    }
                    tris[p] = new int[r.ReadInt32()];
                    for (int i = 0; i < tris[p].Length; i++) tris[p][i] = r.ReadInt32() + first;
                }
                mesh = new Mesh { name = "Pegasus", subMeshCount = parts, hideFlags = HideFlags.HideAndDontSave };
                mesh.SetVertices(verts); mesh.SetNormals(normals); mesh.SetUVs(0, uvs);
                for (int p = 0; p < parts; p++) mesh.SetTriangles(tris[p], p);
                mesh.boneWeights = weights.ToArray(); mesh.bindposes = bind;
                mesh.RecalculateTangents(); mesh.RecalculateBounds();

                for (int c = r.ReadInt32(); c > 0; c--)
                {
                    var clip = new Clip { Name = Text(r), Seconds = r.ReadSingle(), Loop = r.ReadByte() != 0, Frames = r.ReadInt32() };
                    clip.Data = new float[clip.Frames * n * 8];
                    for (int i = 0; i < clip.Data.Length; i++) clip.Data[i] = r.ReadSingle();
                    Clips[clip.Name] = clip;
                }
            }
            using (var r = new BinaryReader(new MemoryStream(Resource("jar.bytes"))))
            {
                if (Encoding.ASCII.GetString(r.ReadBytes(4)) != "MSH1") throw new InvalidDataException("not a jar file");
                for (int p = r.ReadInt32(), i = 0; i < p; i++)
                {
                    Text(r); for (int k = 0; k < 4; k++) r.ReadSingle();
                    int count = r.ReadInt32();
                    var v = new Vector3[count]; var nn = new Vector3[count];
                    for (int k = 0; k < count; k++) { v[k] = V3(r); nn[k] = V3(r); }
                    var t = new int[r.ReadInt32()];
                    for (int k = 0; k < t.Length; k++) t[k] = r.ReadInt32();
                    var m = new Mesh { name = "PegasusJar" + i, vertices = v, normals = nn, triangles = t, hideFlags = HideFlags.HideAndDontSave };
                    m.RecalculateBounds();
                    if (i == 0) jarGlass = m; else jarLid = m;
                }
            }
        }

        static Material Lit(string name, Color c, float smooth, Texture tex = null)
        {
            var m = new Material(Shader.Find("HDRP/Lit")) { name = name, hideFlags = HideFlags.HideAndDontSave };
            m.SetColor("_BaseColor", c); m.SetFloat("_Smoothness", smooth); m.SetFloat("_Metallic", 0f);
            if (tex != null) m.SetTexture("_BaseColorMap", tex);
            return m;
        }

        /// <summary>Made once the game's shaders are loaded. Kept between lobbies.</summary>
        static void Materials()
        {
            if (coat != null && coat[0] != null) return;
            var wings = new Texture2D(2, 2, TextureFormat.RGB24, true) { name = "PegasusWings", hideFlags = HideFlags.HideAndDontSave };
            ImageConversion.LoadImage(wings, Resource("wings.jpg"));
            coat = new[]
            {
                Lit("PegasusBody", new Color(0.80f, 0.80f, 0.83f), 0.04f),
                Lit("PegasusWings", Color.white, 0.03f, wings),
                Lit("PegasusEyes", new Color(0.03f, 0.02f, 0.02f), 0.85f),
            };
            lid = Lit("PegasusJarLid", new Color(0.02f, 0.30f, 0.06f), 0.6f);
            glass = Lit("PegasusJarGlass", new Color(0.75f, 0.95f, 0.9f, 0.16f), 0.92f);
            glass.SetFloat("_SurfaceType", 1f); glass.SetFloat("_BlendMode", 0f); glass.SetFloat("_ZWrite", 0f);
            glass.SetFloat("_EnableBlendModePreserveSpecularLighting", 1f);
            UnityEngine.Rendering.HighDefinition.HDMaterial.ValidateMaterial(glass);
            glass.renderQueue = 3000;
        }

        /// <summary>Adds an animated pegasus under this object.</summary>
        internal static PegAnim Build(Transform parent, float scale, int layer)
        {
            Materials();
            var root = new GameObject("PegasusModel") { layer = layer };
            root.transform.SetParent(parent, false);
            root.transform.localScale = Vector3.one * scale;
            var bones = new Transform[Bones.Length];
            for (int i = 0; i < bones.Length; i++)
            {
                bones[i] = new GameObject(Bones[i]).transform;
                bones[i].SetParent(Parents[i] < 0 ? root.transform : bones[Parents[i]], false);
            }
            var skin = new GameObject("Skin") { layer = layer };
            skin.transform.SetParent(root.transform, false);
            var r = skin.AddComponent<SkinnedMeshRenderer>();
            r.sharedMesh = mesh; r.bones = bones; r.rootBone = root.transform; r.sharedMaterials = coat;
            r.localBounds = new Bounds(new Vector3(0f, 1f, 0f), new Vector3(7f, 6f, 5f)); // big enough for the wings in any pose
            r.quality = SkinQuality.Bone4;
            var a = root.AddComponent<PegAnim>();
            a.Bones = bones; a.Skin = r;
            a.Play("idle", 1f, 0f);
            return a;
        }

        /// <summary>The jar's mesh and materials, as one object under this one, this tall.</summary>
        internal static MeshRenderer BuildJar(Transform parent, float height, int layer)
        {
            MeshRenderer Part(string name, Mesh m)
            {
                var g = new GameObject(name) { layer = layer };
                g.transform.SetParent(parent, false); g.transform.localScale = Vector3.one * height;
                g.AddComponent<MeshFilter>().sharedMesh = m;
                return g.AddComponent<MeshRenderer>();
            }
            Part("Lid", jarLid);
            return Part("Glass", jarGlass);
        }

        /// <summary>Puts the real materials on a jar (they can't be made before the game has loaded its shaders).</summary>
        internal static void PaintJar(Transform jar)
        {
            Materials();
            foreach (var r in jar.GetComponentsInChildren<MeshRenderer>(true))
                if (r.name == "Glass") r.sharedMaterial = glass; else if (r.name == "Lid") r.sharedMaterial = lid;
        }
    }

    /// <summary>Plays the clips on one pegasus, fading from each to the next.</summary>
    internal class PegAnim : MonoBehaviour
    {
        internal Transform[] Bones;
        internal SkinnedMeshRenderer Skin;
        internal string Current => now?.Name;
        Model.Clip now, before;
        float t, tBefore, rate = 1f, rateBefore, fade = 1f, fadeTime;

        /// <summary>Plays this clip (or changes how fast it plays, if it's already playing).</summary>
        internal void Play(string clip, float speed, float fadeSeconds = 0.3f)
        {
            if (now != null && now.Name == clip) { rate = speed; return; }
            before = now; tBefore = t; rateBefore = rate;
            now = Model.Clips[clip]; t = 0f; rate = speed;
            fade = before == null || fadeSeconds <= 0f ? 1f : 0f; fadeTime = fadeSeconds;
        }

        static float Step(Model.Clip c, float at, float by)
        {
            at += by / c.Seconds;
            return c.Loop ? Mathf.Repeat(at, 1f) : Mathf.Clamp01(at);
        }

        static void Sample(Model.Clip c, float at, int bone, int bones, out Vector3 p, out Quaternion q, out float s)
        {
            float f = at * (c.Loop ? c.Frames : c.Frames - 1);
            int a = Mathf.Min((int)f, c.Frames - 1), b = c.Loop ? (a + 1) % c.Frames : Mathf.Min(a + 1, c.Frames - 1);
            float k = Mathf.Clamp01(f - a);
            int i = (a * bones + bone) * 8, j = (b * bones + bone) * 8;
            var d = c.Data;
            p = Vector3.Lerp(new Vector3(d[i], d[i + 1], d[i + 2]), new Vector3(d[j], d[j + 1], d[j + 2]), k);
            q = Quaternion.Slerp(new Quaternion(d[i + 3], d[i + 4], d[i + 5], d[i + 6]), new Quaternion(d[j + 3], d[j + 4], d[j + 5], d[j + 6]), k);
            s = Mathf.Lerp(d[i + 7], d[j + 7], k);
        }

        void LateUpdate()
        {
            if (now == null || Bones == null) return;
            float dt = Time.deltaTime;
            t = Step(now, t, dt * rate);
            if (fade < 1f)
            {
                fade = Mathf.Min(1f, fade + dt / fadeTime);
                tBefore = Step(before, tBefore, dt * rateBefore);
            }
            if (Skin != null && !Skin.isVisible && fade >= 1f) return; // nobody can see it
            float mix = Mathf.SmoothStep(0f, 1f, fade);
            for (int i = 0; i < Bones.Length; i++)
            {
                Sample(now, t, i, Bones.Length, out var p, out var q, out var s);
                if (fade < 1f)
                {
                    Sample(before, tBefore, i, Bones.Length, out var p0, out var q0, out var s0);
                    p = Vector3.Lerp(p0, p, mix); q = Quaternion.Slerp(q0, q, mix); s = Mathf.Lerp(s0, s, mix);
                }
                Bones[i].localPosition = p; Bones[i].localRotation = q; Bones[i].localScale = new Vector3(s, s, s);
            }
        }
    }
}
