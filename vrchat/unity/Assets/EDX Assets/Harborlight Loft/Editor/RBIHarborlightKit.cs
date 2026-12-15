// RBI Harborlight Loft: the toolkit the harbour builders share, by Maddie/Matta (E_DX). MIT licence: see LICENSE.md in the package.
// Ported from the editor scripts that built the original Harborlight Loft world (CozyHarbourLayout and friends): a mesh builder,
// world-space noise, the generated rock, grass, foam, beam and lighthouse textures, low-poly rock shapes, outlines with signed
// distances, a height-map terrain with waterline foam, and sea stacks. Nothing here comes from any other asset.
#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using Object = UnityEngine.Object;

namespace RBI.Harborlight
{
    /// <summary>A mesh under construction: vertices, normals, UVs and sub-meshes, with a transform stack.</summary>
    public sealed class MeshBuilder
    {
        public readonly List<Vector3> v = new List<Vector3>();
        public readonly List<Vector3> n = new List<Vector3>();
        public readonly List<Vector2> uv = new List<Vector2>();
        readonly List<List<int>> subs = new List<List<int>> { new List<int>() };
        int cur;
        public Matrix4x4 xf = Matrix4x4.identity;

        public int SubCount { get { return subs.Count; } }

        public void Sub(int i)
        {
            while (subs.Count <= i) subs.Add(new List<int>());
            cur = i;
        }

        public void Push(Matrix4x4 m, Action build)
        {
            Matrix4x4 old = xf;
            xf = old * m;
            build();
            xf = old;
        }

        public int Vert(Vector3 p, Vector3 normal, Vector2 texcoord)
        {
            v.Add(xf.MultiplyPoint3x4(p));
            Vector3 nn = xf.MultiplyVector(normal);
            n.Add(nn.sqrMagnitude > 1e-12f ? nn.normalized : normal);
            uv.Add(texcoord);
            return v.Count - 1;
        }

        /// A triangle, wound so it faces the way its vertex normals point.
        public void Tri(int a, int b, int c)
        {
            Vector3 faceN = Vector3.Cross(v[b] - v[a], v[c] - v[a]);
            Vector3 avgN = n[a] + n[b] + n[c];
            List<int> t = subs[cur];
            if (Vector3.Dot(faceN, avgN) < 0f) { t.Add(a); t.Add(c); t.Add(b); }
            else { t.Add(a); t.Add(b); t.Add(c); }
        }

        public void Quad(int a, int b, int c, int d) { Tri(a, b, c); Tri(a, c, d); }

        /// An axis-aligned box with planar UVs in metres.
        public void Box(Vector3 center, Vector3 size)
        {
            Vector3 e = size * 0.5f;
            Vector3[] normals = { Vector3.right, Vector3.left, Vector3.up, Vector3.down, Vector3.forward, Vector3.back };
            foreach (Vector3 fn in normals)
            {
                Vector3 a1, a2;
                if (Mathf.Abs(fn.x) > 0.5f) { a1 = Vector3.forward; a2 = Vector3.up; }
                else if (Mathf.Abs(fn.y) > 0.5f) { a1 = Vector3.right; a2 = Vector3.forward; }
                else { a1 = Vector3.right; a2 = Vector3.up; }
                Vector3 fc = center + Vector3.Scale(fn, e), s1 = Vector3.Scale(a1, e), s2 = Vector3.Scale(a2, e);
                Vector3[] corners = { fc - s1 - s2, fc + s1 - s2, fc + s1 + s2, fc - s1 + s2 };
                int[] idx = new int[4];
                for (int i = 0; i < 4; i++) idx[i] = Vert(corners[i], fn, PlanarUV(corners[i], fn));
                Quad(idx[0], idx[1], idx[2], idx[3]);
            }
        }

        public static Vector2 PlanarUV(Vector3 p, Vector3 n)
        {
            float ax = Mathf.Abs(n.x), ay = Mathf.Abs(n.y), az = Mathf.Abs(n.z);
            if (ax >= ay && ax >= az) return new Vector2(n.x > 0 ? p.z : -p.z, p.y);
            if (az >= ay) return new Vector2(n.z > 0 ? -p.x : p.x, p.y);
            return new Vector2(p.x, n.y > 0 ? p.z : -p.z);
        }

        /// A surface of revolution round the y axis from a profile of (radius, height) points.
        public void Lathe(Vector2[] profile, int segments, bool capBottom = false, bool capTop = false)
        {
            float vAcc = 0f;
            for (int i = 0; i < profile.Length - 1; i++)
            {
                Vector2 p0 = profile[i], p1 = profile[i + 1], t = p1 - p0;
                float len = t.magnitude;
                if (len < 1e-6f) continue;
                Vector2 pn = new Vector2(t.y, -t.x).normalized;
                float circ = 2f * Mathf.PI * Mathf.Max(0.005f, (p0.x + p1.x) * 0.5f);
                int start = v.Count;
                for (int j = 0; j <= segments; j++)
                {
                    float a = (float)j / segments * Mathf.PI * 2f, ca = Mathf.Cos(a), sa = Mathf.Sin(a);
                    Vector3 nrm = new Vector3(pn.x * ca, pn.y, pn.x * sa).normalized;
                    float u = (float)j / segments * circ;
                    Vert(new Vector3(p0.x * ca, p0.y, p0.x * sa), nrm, new Vector2(u, vAcc));
                    Vert(new Vector3(p1.x * ca, p1.y, p1.x * sa), nrm, new Vector2(u, vAcc + len));
                }
                for (int j = 0; j < segments; j++)
                {
                    int a0 = start + j * 2, a1 = a0 + 1, b0 = a0 + 2, b1 = a0 + 3;
                    if (p0.x < 1e-5f && p1.x < 1e-5f) continue;
                    if (p0.x < 1e-5f) { Tri(a0, b1, a1); continue; }
                    if (p1.x < 1e-5f) { Tri(a0, b0, a1); continue; }
                    Quad(a0, b0, b1, a1);
                }
                vAcc += len;
            }
            if (capBottom) Disc(profile[0].x, profile[0].y, Vector3.down, segments);
            if (capTop) Disc(profile[profile.Length - 1].x, profile[profile.Length - 1].y, Vector3.up, segments);
        }

        public void Disc(float r, float y, Vector3 normal, int segments)
        {
            if (r < 1e-5f) return;
            int c = Vert(new Vector3(0f, y, 0f), normal, Vector2.zero);
            int start = v.Count;
            for (int j = 0; j <= segments; j++)
            {
                float a = (float)j / segments * Mathf.PI * 2f;
                Vert(new Vector3(Mathf.Cos(a) * r, y, Mathf.Sin(a) * r), normal, new Vector2(Mathf.Cos(a) * r, Mathf.Sin(a) * r));
            }
            for (int j = 0; j < segments; j++) Tri(c, start + j, start + j + 1);
        }

        public void Cylinder(float r0, float r1, float y0, float y1, int seg = 16, bool caps = true)
        {
            Lathe(new[] { new Vector2(r0, y0), new Vector2(r1, y1) }, seg, caps, caps);
        }

        public void Sphere(Vector3 c, float r, int seg = 14)
        {
            Vector2[] prof = new Vector2[seg / 2 + 1];
            for (int i = 0; i < prof.Length; i++)
            {
                float a = -Mathf.PI * 0.5f + Mathf.PI * i / (prof.Length - 1);
                prof[i] = new Vector2(Mathf.Cos(a) * r, Mathf.Sin(a) * r);
            }
            prof[0].x = 0f; prof[prof.Length - 1].x = 0f;
            Push(Matrix4x4.Translate(c), () => Lathe(prof, seg));
        }

        public Mesh Build(string name)
        {
            var m = new Mesh { name = name };
            if (v.Count > 65000) m.indexFormat = IndexFormat.UInt32;
            m.SetVertices(v); m.SetNormals(n); m.SetUVs(0, uv);
            m.subMeshCount = subs.Count;
            for (int i = 0; i < subs.Count; i++) m.SetTriangles(subs[i], i, true);
            m.RecalculateBounds(); m.RecalculateTangents();
            return m;
        }
    }

    /// <summary>One mesh with a sub-mesh per material.</summary>
    public sealed class Multi
    {
        public readonly MeshBuilder mb = new MeshBuilder();
        readonly List<Material> mats = new List<Material>();
        public bool Empty { get { return mats.Count == 0; } }
        public Material[] MaterialsArray() { return mats.ToArray(); }

        public MeshBuilder Use(Material m)
        {
            int i = mats.IndexOf(m);
            if (i < 0) { mats.Add(m); i = mats.Count - 1; }
            mb.Sub(i);
            return mb;
        }

        public GameObject Emit(Transform parent, string name, bool lightmapped)
        {
            Mesh mesh = mb.Build(name);
            if (lightmapped) Unwrapping.GenerateSecondaryUVSet(mesh);
            mesh = HL.SaveMesh(mesh, name);
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            var r = go.AddComponent<MeshRenderer>();
            r.sharedMaterials = mats.ToArray();
            GameObjectUtility.SetStaticEditorFlags(go, lightmapped
                ? StaticEditorFlags.BatchingStatic | StaticEditorFlags.ContributeGI | StaticEditorFlags.OccludeeStatic | StaticEditorFlags.ReflectionProbeStatic
                : StaticEditorFlags.BatchingStatic | StaticEditorFlags.OccludeeStatic);
            return go;
        }
    }

    /// <summary>Shared helpers, noise, materials and generators.</summary>
    public static class HL
    {
        public const float WaterY = -0.45f;   // 40 cm below the pier deck (the original world had it at -0.14, which read as level with the deck)
        public const string Folder = "Assets/EDX Assets/Harborlight Loft", Gen = Folder + "/Generated", TexDir = Gen + "/Textures";

        // ------------------------------------------------------------ assets

        public static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path)) return;
            string parent = Path.GetDirectoryName(path).Replace('\\', '/');
            EnsureFolder(parent);
            AssetDatabase.CreateFolder(parent, Path.GetFileName(path));
        }

        /// Saves a mesh asset, replacing one of the same name (a fresh asset, so changed sub-meshes never draw stale buffers).
        public static Mesh SaveMesh(Mesh m, string name)
        {
            EnsureFolder(Gen + "/Meshes");
            string path = Gen + "/Meshes/" + Sanitize(name) + ".asset";
            if (AssetDatabase.LoadAssetAtPath<Mesh>(path) != null) AssetDatabase.DeleteAsset(path);
            AssetDatabase.CreateAsset(m, path);
            return m;
        }

        public static string Sanitize(string s)
        {
            foreach (char c in Path.GetInvalidFileNameChars()) s = s.Replace(c, '_');
            return s;
        }


        /// Distant scenery: batching static, no shadows, probe-lit, no lightmap.
        public static GameObject EmitFar(Multi m, Transform parent, string name)
        {
            if (m.Empty || m.mb.v.Count == 0) return null;
            GameObject g = m.Emit(parent, name, false);
            Far(g);
            return g;
        }

        public static void Far(GameObject g)
        {
            GameObjectUtility.SetStaticEditorFlags(g, StaticEditorFlags.BatchingStatic | StaticEditorFlags.OccludeeStatic);
            MeshRenderer r = g.GetComponent<MeshRenderer>();
            if (r == null) return;
            r.shadowCastingMode = ShadowCastingMode.Off; r.receiveShadows = false;
            r.lightProbeUsage = LightProbeUsage.Off; r.reflectionProbeUsage = ReflectionProbeUsage.Off;
            r.receiveGI = ReceiveGI.LightProbes;
        }

        public static GameObject EmitNear(Multi m, Transform parent, string name, bool lightmapped)
        {
            if (m.Empty || m.mb.v.Count == 0) return null;
            return m.Emit(parent, name, lightmapped);
        }

        public static GameObject EmitGlow(Multi m, Transform parent, string name)
        {
            if (m.Empty || m.mb.v.Count == 0) return null;
            GameObject g = m.Emit(parent, name, false);
            MeshRenderer r = g.GetComponent<MeshRenderer>();
            r.shadowCastingMode = ShadowCastingMode.Off; r.receiveShadows = false;
            return g;
        }

        public static Transform Child(Transform parent, string name)
        {
            var g = new GameObject(name);
            g.transform.SetParent(parent, false);
            return g.transform;
        }

        // ------------------------------------------------------------ geometry helpers

        public static Bounds MM(Vector3 a, Vector3 b) { Bounds x = new Bounds(a, Vector3.zero); x.Encapsulate(b); return x; }
        public static void Bx(MeshBuilder mb, Vector3 a, Vector3 b) { Bounds x = MM(a, b); mb.Box(x.center, x.size); }

        /// An open tube of radius r from a to b.
        public static void Rod(MeshBuilder mb, Vector3 a, Vector3 b, float r, int seg, bool caps = false)
        {
            Vector3 d = b - a; float len = d.magnitude; if (len < 1e-4f) return;
            mb.Push(Matrix4x4.TRS(a, Quaternion.FromToRotation(Vector3.up, d / len), Vector3.one), () => mb.Cylinder(r, r, 0f, len, seg, caps));
        }

        /// A square bar of width w from a to b.
        public static void Bar(MeshBuilder mb, Vector3 a, Vector3 b, float w)
        {
            Vector3 d = b - a; float len = d.magnitude; if (len < 1e-4f) return;
            Vector3 up = Mathf.Abs(Vector3.Dot(d / len, Vector3.up)) > 0.95f ? Vector3.forward : Vector3.up;
            mb.Push(Matrix4x4.TRS((a + b) * 0.5f, Quaternion.LookRotation(d / len, up), Vector3.one), () => mb.Box(Vector3.zero, new Vector3(w, w, len)));
        }

        /// A box of width w and thickness t whose centre line runs from a to b (follows a gentle slope).
        public static void Slab(MeshBuilder mb, Vector3 a, Vector3 b, float w, float t)
        {
            Vector3 d = b - a; float len = d.magnitude; if (len < 1e-4f) return;
            mb.Push(Matrix4x4.TRS((a + b) * 0.5f, Quaternion.LookRotation(d / len, Vector3.up), Vector3.one), () => mb.Box(Vector3.zero, new Vector3(w, t, len)));
        }

        public static void Paint(MeshBuilder mb, int start, Vector2 uv) { for (int i = start; i < mb.uv.Count; i++) mb.uv[i] = uv; }
        public static void MapUV(MeshBuilder mb, int start, Func<Vector3, Vector2> f) { for (int i = start; i < mb.uv.Count; i++) mb.uv[i] = f(mb.v[i]); }

        // rock atlas bands (rows 0-170 rock, 171-341 shingle, 342-511 granite; v = 0 is the bottom row)
        public static Vector2 RockUV(Vector3 p) { return new Vector2((p.x + p.z) * 0.11f, 0.1665f + 0.125f * Mathf.Sin(p.y * 0.9f + (p.x - p.z) * 0.02f)); }
        public static Vector2 ShingleUV(Vector3 p) { return new Vector2(p.x * 0.3f, 0.5f + 0.125f * Mathf.Sin(p.z * 0.45f + p.x * 0.07f)); }
        public static Vector2 GraniteUV(Vector3 p) { return new Vector2((p.x + p.z) * 0.18f, 0.834f + 0.125f * Mathf.Sin(p.y * 0.55f)); }
        public static Vector2 GrassUV(Vector3 p) { return new Vector2(p.x * 0.42f, p.z * 0.42f); }

        // lighthouse atlas cells (4 x 4)
        public const int LWhite = 0, LRed = 1, LBlack = 2, LLampGlass = 3, LSlate = 4, LDoor = 5, LWindowGlow = 6, LNavRed = 7,
                         LTrainGreen = 8, LCream = 9, LDarkGrey = 10, LTrainWindow = 11, LTunnel = 12, LBrass = 13, LChimney = 14, LNavWhite = 15;
        public static Vector2 Cell(int i) { return new Vector2(((i % 4) + 0.5f) / 4f, ((i / 4) + 0.5f) / 4f); }

        // ------------------------------------------------------------ noise

        public static float Hash(int x, int y, int seed)
        {
            unchecked
            {
                int h = x * 374761393 + y * 668265263 + seed * 1442695041;
                h = (h ^ (h >> 13)) * 1274126177;
                return ((h ^ (h >> 16)) & 0x7fffffff) / (float)int.MaxValue;
            }
        }

        /// World-space value noise in 0..1.
        public static float VN(float x, float z, int s)
        {
            int x0 = Mathf.FloorToInt(x), z0 = Mathf.FloorToInt(z);
            float fx = x - x0, fz = z - z0;
            fx = fx * fx * (3f - 2f * fx); fz = fz * fz * (3f - 2f * fz);
            return Mathf.Lerp(Mathf.Lerp(Hash(x0, z0, s), Hash(x0 + 1, z0, s), fx), Mathf.Lerp(Hash(x0, z0 + 1, s), Hash(x0 + 1, z0 + 1, s), fx), fz);
        }

        public static float Fbm(float x, float z, int oct, int s)
        {
            float sum = 0f, amp = 0.5f, norm = 0f, f = 1f;
            for (int o = 0; o < oct; o++) { sum += VN(x * f, z * f, s + o * 17) * amp; norm += amp; amp *= 0.5f; f *= 2.03f; }
            return sum / norm;
        }

        public static float Smooth01(float t) { t = Mathf.Clamp01(t); return t * t * (3f - 2f * t); }

        /// Tileable value noise (period = cells), for textures.
        static float TileValue(float u, float v, int cells, int seed)
        {
            float x = u * cells, y = v * cells;
            int x0 = Mathf.FloorToInt(x), y0 = Mathf.FloorToInt(y);
            float fx = x - x0, fy = y - y0;
            fx = fx * fx * (3f - 2f * fx); fy = fy * fy * (3f - 2f * fy);
            int m = cells;
            float a = Hash(((x0 % m) + m) % m, ((y0 % m) + m) % m, seed), b = Hash(((x0 + 1) % m + m) % m, ((y0 % m) + m) % m, seed);
            float c = Hash(((x0 % m) + m) % m, ((y0 + 1) % m + m) % m, seed), d = Hash(((x0 + 1) % m + m) % m, ((y0 + 1) % m + m) % m, seed);
            return Mathf.Lerp(Mathf.Lerp(a, b, fx), Mathf.Lerp(c, d, fx), fy);
        }

        public static float TF(float u, float v, int cells, int oct, int seed)
        {
            float s = 0f, amp = 0.5f, norm = 0f;
            for (int o = 0; o < oct; o++) { s += TileValue(u, v, cells << o, seed + o * 31) * amp; norm += amp; amp *= 0.5f; }
            return s / norm;
        }

        // ------------------------------------------------------------ materials

        public sealed class Mats
        {
            public Material rock, grass, red, light, foam, beam, sea, rockTri, tunnelLamp;
            public Material quayStone, castIron, glow, deck, rope, pile;
        }

        static Mats cached;

        /// Forget the materials made this session, so the next build regenerates the textures (they're tinted toward the fog).
        public static void ResetMaterials() { cached = null; }

        /// The harbour's materials, made once per build in Generated/ (textures are generated too).
        public static Mats Materials()
        {
            if (cached != null && cached.rock != null) return cached;
            var m = new Mats();
            EnsureFolder(Gen);
            m.rock = Std("Mat_Harbour_RockAtlas", Color.white, 0.12f, 0f, RockAtlas());
            m.grass = Std("Mat_Harbour_GrassHeather", new Color(0.92f, 0.92f, 0.92f), 0.05f, 0f, GrassTex());
            m.grass.SetTexture("_DetailAlbedoMap", MacroNoiseTex());
            m.grass.SetTextureScale("_DetailAlbedoMap", new Vector2(0.08f, 0.08f));
            m.grass.EnableKeyword("_DETAIL_MULX2");
            m.rockTri = Triplanar("Mat_Harbour_RockTriplanar", RockTileTex(), 0.11f);
            m.sea = Std("Mat_Harbour_Sea", new Color(0.20f, 0.29f, 0.42f), 0.92f, 0.05f, null);
            m.tunnelLamp = Std("Mat_Harbour_TunnelLampDim", new Color(0.9f, 0.75f, 0.5f), 0.3f, 0f, null);
            Emissive(m.tunnelLamp, new Color(0.55f, 0.40f, 0.22f), null);
            Color red = new Color(0xB0 / 255f, 0x30 / 255f, 0x2A / 255f);                       // Forth Bridge red
            red = Color.Lerp(red, new Color(0.55f, 0.30f, 0.26f), 0.18f);                        // slightly desaturated and warm
            m.red = Std("Mat_Harbour_BridgeRed", Tint(red, 0.12f), 0.28f, 0.15f, null);
            Texture2D emit;
            Texture2D la = LighthouseAtlas(out emit);
            m.light = Std("Mat_Harbour_LighthouseAtlas", Color.white, 0.35f, 0f, la);
            Emissive(m.light, new Color(1.6f, 1.6f, 1.6f), emit);
            m.foam = FoamMaterial();
            m.beam = BeamMaterial();
            m.quayStone = Std("Mat_Harbour_QuayStone", new Color(0.52f, 0.50f, 0.47f), 0.2f, 0f, null);
            m.castIron = Std("Mat_Harbour_CastIron", new Color(0.07f, 0.07f, 0.07f), 0.45f, 0.6f, null);
            m.glow = Std("Mat_Harbour_LanternGlow", new Color(1f, 0.85f, 0.6f), 0.3f, 0f, null);
            Emissive(m.glow, new Color(1.6f, 1.1f, 0.6f), null);
            m.deck = Std("Mat_Harbour_DeckTimber", new Color(0.32f, 0.22f, 0.15f), 0.2f, 0f, null);
            m.rope = Std("Mat_Harbour_Rope", new Color(0.62f, 0.50f, 0.32f), 0.1f, 0f, null);
            m.pile = Std("Mat_Harbour_WetPiling", new Color(0.17f, 0.13f, 0.10f), 0.35f, 0f, null);
            foreach (Material x in new[] { m.rock, m.grass, m.red, m.light }) { x.enableInstancing = true; EditorUtility.SetDirty(x); }
            AssetDatabase.SaveAssets();
            cached = m;
            return m;
        }

        public static Color Tint(Color c, float k)
        {
            Color f = RenderSettings.fogColor;
            return new Color(Mathf.Lerp(c.r, f.r, k), Mathf.Lerp(c.g, f.g, k), Mathf.Lerp(c.b, f.b, k), c.a);
        }

        public static Material Std(string name, Color c, float gloss, float metal, Texture2D albedo)
        {
            EnsureFolder(Gen + "/Materials");
            string path = Gen + "/Materials/" + name + ".mat";
            Material m = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (m == null) { m = new Material(Shader.Find("Standard")); AssetDatabase.CreateAsset(m, path); }
            m.shader = Shader.Find("Standard");
            m.color = c; m.SetFloat("_Glossiness", gloss); m.SetFloat("_Metallic", metal);
            m.mainTexture = albedo;
            EditorUtility.SetDirty(m);
            return m;
        }

        public static void Emissive(Material m, Color e, Texture2D map)
        {
            m.SetColor("_EmissionColor", e);
            if (map != null) m.SetTexture("_EmissionMap", map);
            m.EnableKeyword("_EMISSION");
            m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.None;
            EditorUtility.SetDirty(m);
        }

        /// World-space triplanar rock, so cliffs and boulders never show stretched textures. Plain Standard if the shader is missing.
        static Material Triplanar(string name, Texture2D tile, float perMetre)
        {
            Shader sh = Shader.Find("RBI/Harborlight/Triplanar Rock");
            if (sh == null) return Std(name, Color.white, 0.12f, 0f, tile);
            EnsureFolder(Gen + "/Materials");
            string path = Gen + "/Materials/" + name + ".mat";
            Material m = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (m == null) { m = new Material(sh); AssetDatabase.CreateAsset(m, path); }
            m.shader = sh;
            m.SetTexture("_MainTex", tile);
            m.SetFloat("_Scale", perMetre);
            m.enableInstancing = true;
            EditorUtility.SetDirty(m);
            return m;
        }

        static Material FoamMaterial()
        {
            Material f = Std("Mat_Harbour_Foam", new Color(0.93f, 0.94f, 0.96f, 1f), 0.2f, 0f, FoamTex());
            f.SetFloat("_Mode", 2f);
            f.SetOverrideTag("RenderType", "Transparent");
            f.SetInt("_SrcBlend", (int)BlendMode.SrcAlpha); f.SetInt("_DstBlend", (int)BlendMode.OneMinusSrcAlpha); f.SetInt("_ZWrite", 0);
            f.DisableKeyword("_ALPHATEST_ON"); f.EnableKeyword("_ALPHABLEND_ON"); f.DisableKeyword("_ALPHAPREMULTIPLY_ON");
            f.renderQueue = 3001;
            f.SetFloat("_SpecularHighlights", 0f); f.EnableKeyword("_SPECULARHIGHLIGHTS_OFF");
            f.SetFloat("_GlossyReflections", 0f); f.EnableKeyword("_GLOSSYREFLECTIONS_OFF");
            EditorUtility.SetDirty(f);
            return f;
        }

        static Material BeamMaterial()
        {
            string[] names = { "Legacy Shaders/Particles/Additive (Soft)", "Legacy Shaders/Particles/Additive", "Mobile/Particles/Additive" };
            Shader sh = null;
            foreach (string n in names) { sh = Shader.Find(n); if (sh != null) break; }
            if (sh == null) sh = Shader.Find("Standard");
            EnsureFolder(Gen + "/Materials");
            string path = Gen + "/Materials/Mat_Harbour_LighthouseBeam.mat";
            Material b = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (b == null) { b = new Material(sh); AssetDatabase.CreateAsset(b, path); }
            b.shader = sh;
            if (b.HasProperty("_MainTex")) b.SetTexture("_MainTex", BeamTex());
            if (b.HasProperty("_TintColor")) b.SetColor("_TintColor", new Color(0.55f, 0.47f, 0.33f, 0.5f));
            if (b.HasProperty("_InvFade")) b.SetFloat("_InvFade", 0.6f);
            b.renderQueue = 3100;
            EditorUtility.SetDirty(b);
            return b;
        }

        // ------------------------------------------------------------ generated textures

        public static Texture2D SaveTex(string name, int w, int h, Color[] px, TextureWrapMode wrap, bool alpha)
        {
            EnsureFolder(TexDir);
            string path = TexDir + "/" + name + ".png";
            var t = new Texture2D(w, h, TextureFormat.RGBA32, false);
            t.SetPixels(px); t.Apply();
            byte[] png = t.EncodeToPNG();
            Object.DestroyImmediate(t);
            bool same = File.Exists(path) && System.Linq.Enumerable.SequenceEqual(File.ReadAllBytes(path), png);
            if (!same) { File.WriteAllBytes(path, png); AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate); }
            var ti = (TextureImporter)AssetImporter.GetAtPath(path);
            if (ti != null && (ti.wrapMode != wrap || !ti.mipmapEnabled || ti.alphaIsTransparency != alpha || ti.maxTextureSize != Mathf.Max(w, h)))
            {
                ti.textureType = TextureImporterType.Default; ti.sRGBTexture = true; ti.wrapMode = wrap; ti.mipmapEnabled = true;
                ti.alphaIsTransparency = alpha; ti.maxTextureSize = Mathf.Max(w, h); ti.anisoLevel = 2;
                ti.SaveAndReimport();
            }
            return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        }

        /// 256 tileable layered rock with lichen, for the triplanar rock.
        static Texture2D RockTileTex()
        {
            const int N = 256;
            var px = new Color[N * N];
            for (int y = 0; y < N; y++)
                for (int x = 0; x < N; x++)
                {
                    float u = x / (float)N, v = y / (float)N;
                    float warp = TF(u, v, 4, 3, 111);
                    float strata = 0.5f + 0.5f * Mathf.Sin((v * 6f + warp * 1.2f) * Mathf.PI * 2f);
                    float n = TF(u, v, 16, 4, 112), crack = TF(u, v, 32, 2, 113);
                    Color c = Color.Lerp(new Color(0.15f, 0.14f, 0.15f), new Color(0.36f, 0.34f, 0.33f), strata * 0.5f + n * 0.5f);
                    if (crack < 0.3f) c *= 0.7f;
                    float lichen = TF(u, v, 24, 2, 114);
                    if (lichen > 0.66f) c = Color.Lerp(c, new Color(0.40f, 0.42f, 0.30f), Mathf.Clamp01((lichen - 0.66f) * 6f) * 0.45f);
                    c = Tint(c, 0.15f); c.a = 1f;
                    px[y * N + x] = c;
                }
            return SaveTex("Tex_Harbour_RockTile", N, N, px, TextureWrapMode.Repeat, false);
        }

        /// 128 tileable grey macro noise (Standard detail x2: darker and lighter grass patches).
        static Texture2D MacroNoiseTex()
        {
            const int N = 128;
            var px = new Color[N * N];
            for (int y = 0; y < N; y++)
                for (int x = 0; x < N; x++)
                {
                    float g = Mathf.Lerp(0.34f, 0.58f, TF(x / (float)N, y / (float)N, 4, 4, 121));
                    px[y * N + x] = new Color(g, g * 1.02f, g * 0.96f, 1f);
                }
            return SaveTex("Tex_Harbour_GrassMacro", N, N, px, TextureWrapMode.Repeat, false);
        }

        /// 512 x 512: layered dark rock, shingle pebbles and dressed granite in three bands.
        static Texture2D RockAtlas()
        {
            const int W = 512, H = 512;
            var px = new Color[W * H];
            for (int y = 0; y < H; y++)
                for (int x = 0; x < W; x++)
                {
                    float u = x / (float)W;
                    Color c;
                    if (y < 171)
                    {
                        float vb = y / 170f;
                        float warp = TF(u, vb * 0.33f, 6, 3, 11);
                        float strata = 0.5f + 0.5f * Mathf.Sin((vb * 7f + warp * 1.6f) * Mathf.PI * 2f);
                        float n = TF(u, vb * 0.33f, 24, 3, 12);
                        c = Color.Lerp(new Color(0.13f, 0.12f, 0.13f), new Color(0.33f, 0.31f, 0.31f), strata * 0.55f + n * 0.45f);
                        float lichen = TF(u, vb * 0.33f, 40, 2, 13);
                        if (lichen > 0.64f) c = Color.Lerp(c, new Color(0.38f, 0.40f, 0.28f), Mathf.Clamp01((lichen - 0.64f) * 6f) * 0.5f);
                        if (strata < 0.08f) c *= 0.7f;
                    }
                    else if (y < 342) c = Pebbles(u, (y - 171) / 170f);
                    else
                    {
                        float vb = (y - 342) / 169f;
                        float n = TF(u, vb * 0.33f, 32, 3, 21), speck = Hash(x, y, 22);
                        c = new Color(0.40f, 0.39f, 0.38f) * (0.82f + 0.3f * n) + new Color(1f, 1f, 1f) * ((speck - 0.5f) * 0.07f);
                        int course = Mathf.FloorToInt(vb * 4f);
                        float fv = vb * 4f - course, fu = u * 8f + (course % 2) * 0.5f;
                        fu -= Mathf.Floor(fu);
                        if (fv < 0.05f || fu < 0.025f) c *= 0.62f;
                    }
                    c = Tint(c, 0.2f); c.a = 1f;
                    px[y * W + x] = c;
                }
            return SaveTex("Tex_Harbour_RockAtlas", W, H, px, TextureWrapMode.Repeat, false);
        }

        static Color Pebbles(float u, float vb)
        {
            const int CU = 22, CV = 7;
            float gx = u * CU, gy = vb * CV;
            int ix = Mathf.FloorToInt(gx), iy = Mathf.FloorToInt(gy);
            float d1 = 9f, d2 = 9f; int best = 0;
            for (int j = -1; j <= 1; j++)
                for (int i = -1; i <= 1; i++)
                {
                    int cx = ix + i, cy = iy + j, wx = ((cx % CU) + CU) % CU;
                    float px = cx + 0.15f + 0.7f * Hash(wx, cy, 31), py = cy + 0.15f + 0.7f * Hash(wx, cy, 32);
                    float dx = gx - px, dy = (gy - py) * 1.6f, d = Mathf.Sqrt(dx * dx + dy * dy);
                    if (d < d1) { d2 = d1; d1 = d; best = wx * 131 + cy; } else if (d < d2) d2 = d;
                }
            Color c = Color.Lerp(new Color(0.30f, 0.29f, 0.28f), new Color(0.58f, 0.55f, 0.50f), Hash(best, 7, 33));
            if (Hash(best, 9, 34) > 0.8f) c = Color.Lerp(c, new Color(0.45f, 0.36f, 0.30f), 0.6f);
            return c * Mathf.Lerp(0.45f, 1f, Mathf.Clamp01((d2 - d1) * 5f));
        }

        /// 256 tileable rough grass with heather and bracken patches.
        static Texture2D GrassTex()
        {
            const int N = 256;
            var px = new Color[N * N];
            for (int y = 0; y < N; y++)
                for (int x = 0; x < N; x++)
                {
                    float u = x / (float)N, v = y / (float)N;
                    float g = TF(u, v, 16, 4, 41), heather = TF(u, v, 4, 3, 42), bracken = TF(u, v, 5, 3, 43), speck = Hash(x, y, 44);
                    Color c = Color.Lerp(new Color(0.17f, 0.24f, 0.10f), new Color(0.31f, 0.37f, 0.16f), g);
                    if (heather > 0.62f) c = Color.Lerp(c, Color.Lerp(new Color(0.28f, 0.19f, 0.26f), new Color(0.38f, 0.25f, 0.34f), speck), Mathf.Clamp01((heather - 0.62f) * 6f) * 0.55f);
                    if (bracken > 0.66f) c = Color.Lerp(c, new Color(0.42f, 0.28f, 0.14f), Mathf.Clamp01((bracken - 0.66f) * 8f) * 0.8f);
                    c *= 0.85f + 0.3f * speck;
                    c = Tint(c, 0.2f); c.a = 1f;
                    px[y * N + x] = c;
                }
            return SaveTex("Tex_Harbour_GrassHeather", N, N, px, TextureWrapMode.Repeat, false);
        }

        /// 256 x 256 in 4 x 4 solid cells (lighthouse, cottage, nav lights, train, tunnel), with a matching emission map.
        static Texture2D LighthouseAtlas(out Texture2D emission)
        {
            Color[] col =
            {
                new Color(0.86f, 0.85f, 0.80f), new Color(0.66f, 0.13f, 0.11f), new Color(0.06f, 0.06f, 0.07f), new Color(1.00f, 0.86f, 0.58f),
                new Color(0.20f, 0.21f, 0.24f), new Color(0.22f, 0.14f, 0.09f), new Color(0.95f, 0.76f, 0.46f), new Color(0.90f, 0.10f, 0.08f),
                new Color(0.10f, 0.24f, 0.18f), new Color(0.86f, 0.80f, 0.62f), new Color(0.16f, 0.16f, 0.17f), new Color(0.92f, 0.80f, 0.56f),
                new Color(0.015f, 0.015f, 0.02f), new Color(0.72f, 0.56f, 0.28f), new Color(0.45f, 0.24f, 0.18f), new Color(1.00f, 0.96f, 0.88f),
            };
            var emi = new Color[16];
            emi[LLampGlass] = new Color(1.0f, 0.74f, 0.38f); emi[LWindowGlow] = new Color(0.80f, 0.52f, 0.25f); emi[LNavRed] = new Color(1f, 0.06f, 0.04f);
            emi[LTrainWindow] = new Color(0.70f, 0.52f, 0.28f); emi[LNavWhite] = new Color(0.9f, 0.86f, 0.78f);
            const int N = 256;
            Color[] a = new Color[N * N], e = new Color[N * N];
            for (int y = 0; y < N; y++)
                for (int x = 0; x < N; x++)
                {
                    int cell = (y / 64) * 4 + (x / 64);
                    float n = 0.96f + 0.06f * Hash(x, y, 51);
                    bool lit = cell == LLampGlass || cell == LWindowGlow || cell == LNavRed || cell == LTrainWindow || cell == LNavWhite;
                    Color c = Tint(col[cell] * n, lit ? 0f : 0.1f); c.a = 1f;
                    a[y * N + x] = c;
                    Color ec = emi[cell]; ec.a = 1f;
                    e[y * N + x] = ec;
                }
            emission = SaveTex("Tex_Harbour_LighthouseEmission", N, N, e, TextureWrapMode.Clamp, false);
            return SaveTex("Tex_Harbour_LighthouseAtlas", N, N, a, TextureWrapMode.Clamp, false);
        }

        /// 256 x 64 foam strip: dense at the rock (v = 0), fading out by v = 1.
        static Texture2D FoamTex()
        {
            const int W = 256, H = 64;
            var px = new Color[W * H];
            for (int y = 0; y < H; y++)
                for (int x = 0; x < W; x++)
                {
                    float u = x / (float)W, v = y / (float)(H - 1);
                    float bell = Smooth01(v / 0.18f) * (1f - Smooth01((v - 0.30f) / 0.70f));
                    float streak = TF(u, v * 0.25f, 16, 3, 61), dots = TF(u, v * 0.25f, 48, 2, 62);
                    float a = bell * Mathf.Clamp01(0.25f + 1.1f * streak * (0.6f + 0.6f * dots) - 0.15f);
                    px[y * W + x] = new Color(1f, 1f, 1f, Mathf.Clamp01(a * 0.5f));
                }
            return SaveTex("Tex_Harbour_Foam", W, H, px, TextureWrapMode.Repeat, true);
        }

        /// 64 x 64 beam gradient: bright at the lamp, fading to nothing at the far end.
        static Texture2D BeamTex()
        {
            const int N = 64;
            var px = new Color[N * N];
            for (int y = 0; y < N; y++)
                for (int x = 0; x < N; x++)
                {
                    float u = x / (float)N, v = y / (float)(N - 1);
                    float b = Mathf.Pow(1f - v, 1.7f) * Smooth01(v / 0.04f + 0.3f) * (0.85f + 0.15f * TF(u, v * 0.5f, 8, 2, 71));
                    px[y * N + x] = new Color(b, b * 0.92f, b * 0.78f, b);
                }
            return SaveTex("Tex_Harbour_LighthouseBeam", N, N, px, TextureWrapMode.Clamp, true);
        }

        // ------------------------------------------------------------ low-poly rock shapes

        public sealed class Proto { public Vector3[] v; public int[] t; public string name; }
        static List<Proto> protos;

        public static List<Proto> Protos()
        {
            if (protos != null) return protos;
            protos = new List<Proto>
            {
                MakeProto("HL_Rock_Boulder", 0, new Vector3(1.20f, 0.80f, 1.00f), 1, 0.28f, 0.35f),
                MakeProto("HL_Rock_Slab", 1, new Vector3(1.50f, 0.45f, 1.10f), 1, 0.22f, 0.55f),
                MakeProto("HL_Rock_Lump", 2, new Vector3(1.00f, 0.95f, 0.90f), 1, 0.35f, 0.25f),
                MakeProto("HL_Rock_Stack", 3, new Vector3(0.70f, 1.00f, 0.65f), 1, 0.16f, 0.08f),
                MakeProto("HL_Rock_FarA", 4, new Vector3(1.30f, 0.70f, 1.00f), 0, 0.30f, 0.3f),
                MakeProto("HL_Rock_FarB", 5, new Vector3(1.00f, 0.60f, 1.40f), 0, 0.30f, 0.4f),
            };
            return protos;
        }

        /// A noise-displaced subdivided polyhedron (icosahedron for near rocks, octahedron for far ones) with soft terraces.
        static Proto MakeProto(string name, int seed, Vector3 shape, int kind, float rough, float terrace)
        {
            var v = new List<Vector3>(); var t = new List<int>();
            if (kind == 1)
            {
                float p = (1f + Mathf.Sqrt(5f)) / 2f;
                Vector3[] iv = { new Vector3(-1, p, 0), new Vector3(1, p, 0), new Vector3(-1, -p, 0), new Vector3(1, -p, 0), new Vector3(0, -1, p), new Vector3(0, 1, p), new Vector3(0, -1, -p), new Vector3(0, 1, -p), new Vector3(p, 0, -1), new Vector3(p, 0, 1), new Vector3(-p, 0, -1), new Vector3(-p, 0, 1) };
                int[] it = { 0, 11, 5, 0, 5, 1, 0, 1, 7, 0, 7, 10, 0, 10, 11, 1, 5, 9, 5, 11, 4, 11, 10, 2, 10, 7, 6, 7, 1, 8, 3, 9, 4, 3, 4, 2, 3, 2, 6, 3, 6, 8, 3, 8, 9, 4, 9, 5, 2, 4, 11, 6, 2, 10, 8, 6, 7, 9, 8, 1 };
                foreach (Vector3 x in iv) v.Add(x.normalized);
                t.AddRange(it);
            }
            else
            {
                v.AddRange(new[] { Vector3.right, Vector3.left, Vector3.up, Vector3.down, Vector3.forward, Vector3.back });
                t.AddRange(new[] { 2, 4, 0, 2, 0, 5, 2, 5, 1, 2, 1, 4, 3, 0, 4, 3, 5, 0, 3, 1, 5, 3, 4, 1 });
            }
            var mid = new Dictionary<long, int>();
            Func<int, int, int> M = (a, b) =>
            {
                long key = a < b ? ((long)a << 32) | (uint)b : ((long)b << 32) | (uint)a;
                int r;
                if (mid.TryGetValue(key, out r)) return r;
                v.Add(((v[a] + v[b]) * 0.5f).normalized); mid[key] = v.Count - 1; return v.Count - 1;
            };
            var nt = new List<int>();
            for (int i = 0; i < t.Count; i += 3)
            {
                int a = t[i], b = t[i + 1], c = t[i + 2], ab = M(a, b), bc = M(b, c), ca = M(c, a);
                nt.AddRange(new[] { a, ab, ca, b, bc, ab, c, ca, bc, ab, bc, ca });
            }
            var outV = new Vector3[v.Count];
            for (int i = 0; i < v.Count; i++)
            {
                Vector3 p = v[i];
                float n = VN(p.x * 1.9f + p.z * 0.7f + seed * 3.1f, p.y * 1.9f + seed * 1.7f, 90 + seed) - 0.5f;
                float n2 = VN(p.z * 3.7f + seed, p.x * 3.7f - p.y * 2.1f, 95 + seed) - 0.5f;
                Vector3 q = Vector3.Scale(p * (1f + rough * (n * 1.6f + n2 * 0.6f)), shape);
                q.y = Mathf.Lerp(q.y, Mathf.Round(q.y * 3f) / 3f, terrace);
                if (q.y < -0.35f * shape.y) q.y = Mathf.Lerp(q.y, -0.35f * shape.y, 0.6f);
                outV[i] = q;
            }
            return new Proto { v = outV, t = nt.ToArray(), name = name };
        }

        /// One flat-shaded rock, pushed down so its lowest point is at least 0.3 m under `ground` (it never floats).
        public static void AddRock(MeshBuilder mb, Proto p, Vector3 pos, Quaternion rot, Vector3 scale, Func<Vector3, Vector2> uv, float ground = WaterY)
        {
            float minY = float.MaxValue;
            foreach (Vector3 v in p.v) minY = Mathf.Min(minY, (pos + rot * Vector3.Scale(v, scale)).y);
            if (minY > ground - 0.3f) pos.y -= minY - (ground - 0.3f);
            for (int i = 0; i < p.t.Length; i += 3)
            {
                Vector3 a = pos + rot * Vector3.Scale(p.v[p.t[i]], scale), b = pos + rot * Vector3.Scale(p.v[p.t[i + 1]], scale), c = pos + rot * Vector3.Scale(p.v[p.t[i + 2]], scale);
                Vector3 n = Vector3.Cross(b - a, c - a);
                if (n.sqrMagnitude < 1e-10f) continue;
                n.Normalize();
                if (Vector3.Dot(n, (a + b + c) / 3f - pos) < 0f) n = -n;
                mb.Tri(mb.Vert(a, n, uv(a)), mb.Vert(b, n, uv(b)), mb.Vert(c, n, uv(c)));
            }
        }

        /// The height of the built terrain meshes (hidden temporary colliders on layer 31), for grounding rocks.
        public sealed class GroundProbe : IDisposable
        {
            readonly List<GameObject> objs = new List<GameObject>();
            public GroundProbe(params GameObject[] meshes)
            {
                foreach (GameObject m in meshes)
                {
                    if (m == null || m.GetComponent<MeshFilter>() == null) continue;
                    var g = new GameObject("__groundprobe") { hideFlags = HideFlags.HideAndDontSave, layer = 31 };
                    g.transform.SetPositionAndRotation(m.transform.position, m.transform.rotation);
                    g.transform.localScale = m.transform.lossyScale;
                    g.AddComponent<MeshCollider>().sharedMesh = m.GetComponent<MeshFilter>().sharedMesh;
                    objs.Add(g);
                }
                Physics.SyncTransforms();
            }
            public float H(float x, float z, float fallback)
            {
                RaycastHit h;
                return Physics.Raycast(new Vector3(x, 300f, z), Vector3.down, out h, 400f, 1 << 31, QueryTriggerInteraction.Collide) ? h.point.y : fallback;
            }
            /// The lowest ground under a footprint (centre and 8 points at radius r), never above the height function.
            public float MinFoot(Vector2 q, float r, Func<float, float, float> f)
            {
                float g = Mathf.Min(H(q.x, q.y, f(q.x, q.y)), f(q.x, q.y));
                for (int i = 0; i < 8; i++)
                {
                    float a = i * Mathf.PI / 4f, x = q.x + Mathf.Cos(a) * r, z = q.y + Mathf.Sin(a) * r;
                    g = Mathf.Min(g, Mathf.Min(H(x, z, f(x, z)), f(x, z)));
                }
                return g - 0.2f;
            }
            public void Dispose() { foreach (GameObject g in objs) if (g != null) Object.DestroyImmediate(g); objs.Clear(); }
        }

        // ------------------------------------------------------------ outlines

        public sealed class Poly
        {
            public Vector2[] p; public bool[] shore;
            public Poly(Vector2[] pts, bool[] shoreEdges) { p = pts; shore = shoreEdges; }
            public bool Inside(Vector2 q)
            {
                bool c = false;
                for (int i = 0, j = p.Length - 1; i < p.Length; j = i++)
                    if (((p[i].y > q.y) != (p[j].y > q.y)) && (q.x < (p[j].x - p[i].x) * (q.y - p[i].y) / (p[j].y - p[i].y) + p[i].x)) c = !c;
                return c;
            }
            /// Distance to the nearest shore edge (other edges are land or the map's edge).
            public float ShoreDist(Vector2 q)
            {
                float best = float.MaxValue;
                for (int i = 0; i < p.Length; i++)
                {
                    if (shore != null && !shore[i]) continue;
                    Vector2 a = p[i], b = p[(i + 1) % p.Length], ab = b - a;
                    float t = Mathf.Clamp01(Vector2.Dot(q - a, ab) / Mathf.Max(1e-6f, ab.sqrMagnitude));
                    best = Mathf.Min(best, Vector2.Distance(q, a + ab * t));
                }
                return best;
            }
            /// Signed: + inside (distance to the shore), - outside.
            public float SD(float x, float z) { Vector2 q = new Vector2(x, z); float d = ShoreDist(q); return Inside(q) ? d : -d; }
            /// Points along the shore every `step` metres, with the inward normal.
            public List<KeyValuePair<Vector2, Vector2>> ShorePoints(float step, int seed)
            {
                var l = new List<KeyValuePair<Vector2, Vector2>>();
                float acc = 0f; int k = 0;
                for (int i = 0; i < p.Length; i++)
                {
                    if (shore != null && !shore[i]) continue;
                    Vector2 a = p[i], b = p[(i + 1) % p.Length], ab = b - a;
                    float len = ab.magnitude; if (len < 1e-4f) continue;
                    Vector2 n = new Vector2(-ab.y, ab.x) / len;
                    if (!Inside((a + b) * 0.5f + n * 0.3f)) n = -n;
                    while (acc < len)
                    {
                        l.Add(new KeyValuePair<Vector2, Vector2>(a + ab * (acc / len), n));
                        acc += step * (0.7f + 0.6f * Hash(k++, i, seed));
                    }
                    acc -= len;
                }
                return l;
            }
        }

        /// A rough ellipse with radial noise.
        public static Poly Blob(Vector2 c, Vector2 r, int n, float jitter, int seed)
        {
            var p = new Vector2[n];
            for (int i = 0; i < n; i++)
            {
                float a = i * Mathf.PI * 2f / n, k = 1f + jitter * (VN(i * 0.9f, seed * 1.3f, seed) - 0.5f) * 2f;
                p[i] = c + new Vector2(Mathf.Cos(a) * r.x, Mathf.Sin(a) * r.y) * k;
            }
            return new Poly(p, null);
        }

        // ------------------------------------------------------------ height-map terrain and foam

        public sealed class TerrainSpec
        {
            public float x0, x1, z0, z1, step;
            public Func<float, float, float> h;
            public Func<float, float, bool> skip;
            public float grassThreshold = 0.4f, grassMinY = 0.9f;
            public int seed;
        }

        public sealed class TerrainStats { public int tris, foamSegs; }

        /// A height field over a rectangle (cells under water are dropped). Each triangle is shingle (low and gentle), grass and
        /// heather (gentle, high, in patches) or rock; smooth normals; foam where a triangle crosses the waterline.
        public static TerrainStats Terrain(Multi land, Multi foam, Mats m, TerrainSpec s)
        {
            var st = new TerrainStats();
            int nx = Mathf.CeilToInt((s.x1 - s.x0) / s.step), nz = Mathf.CeilToInt((s.z1 - s.z0) / s.step);
            var H = new float[nx + 1, nz + 1];
            for (int i = 0; i <= nx; i++) for (int j = 0; j <= nz; j++) H[i, j] = s.h(s.x0 + i * s.step, s.z0 + j * s.step);
            Func<int, int, Vector3> P = (i, j) => new Vector3(s.x0 + i * s.step, H[i, j], s.z0 + j * s.step);
            Func<int, int, Vector3> N = (i, j) =>
            {
                float hx = H[Mathf.Min(i + 1, nx), j] - H[Mathf.Max(i - 1, 0), j], hz = H[i, Mathf.Min(j + 1, nz)] - H[i, Mathf.Max(j - 1, 0)];
                return new Vector3(-hx / (2f * s.step), 1f, -hz / (2f * s.step)).normalized;
            };
            for (int i = 0; i < nx; i++)
                for (int j = 0; j < nz; j++)
                {
                    float top = Mathf.Max(Mathf.Max(H[i, j], H[i + 1, j]), Mathf.Max(H[i, j + 1], H[i + 1, j + 1]));
                    if (top < WaterY - 0.25f) continue;
                    float cx = s.x0 + (i + 0.5f) * s.step, cz = s.z0 + (j + 0.5f) * s.step;
                    if (s.skip != null && s.skip(cx, cz)) continue;
                    bool flip = ((i + j) & 1) == 0;
                    int[][] tris = flip ? new[] { new[] { 0, 1, 2 }, new[] { 0, 2, 3 } } : new[] { new[] { 0, 1, 3 }, new[] { 1, 2, 3 } };
                    int[] ci = { i, i + 1, i + 1, i }, cj = { j, j, j + 1, j + 1 };
                    foreach (int[] tr in tris)
                    {
                        Vector3 a = P(ci[tr[0]], cj[tr[0]]), b = P(ci[tr[1]], cj[tr[1]]), c = P(ci[tr[2]], cj[tr[2]]);
                        if (Mathf.Max(a.y, Mathf.Max(b.y, c.y)) < WaterY - 0.25f) continue;
                        Vector3 fn = Vector3.Cross(b - a, c - a).normalized; if (fn.y < 0f) fn = -fn;
                        float ay = (a.y + b.y + c.y) / 3f, tx = (a.x + b.x + c.x) / 3f, tz = (a.z + b.z + c.z) / 3f;
                        int cls;
                        if (ay < 0.45f && fn.y > 0.55f) cls = 1;
                        else if (fn.y > 0.80f && ay > s.grassMinY && Fbm(tx * 0.07f, tz * 0.07f, 3, s.seed + 5) > s.grassThreshold) cls = 2;
                        else cls = 0;
                        MeshBuilder mb = land.Use(cls == 2 ? m.grass : cls == 1 ? m.rock : m.rockTri);
                        Func<Vector3, Vector2> uv = cls == 2 ? (Func<Vector3, Vector2>)GrassUV : cls == 1 ? (Func<Vector3, Vector2>)ShingleUV : RockUV;
                        int va = mb.Vert(a, N(ci[tr[0]], cj[tr[0]]), uv(a)), vb = mb.Vert(b, N(ci[tr[1]], cj[tr[1]]), uv(b)), vc = mb.Vert(c, N(ci[tr[2]], cj[tr[2]]), uv(c));
                        mb.Tri(va, vb, vc);
                        st.tris++;
                        if (foam != null) st.foamSegs += FoamSegment(foam.Use(m.foam), a, b, c);
                    }
                }
            return st;
        }

        /// A foam strip where a triangle crosses the waterline: a little up the shore to about a metre out over the water.
        static int FoamSegment(MeshBuilder fm, Vector3 a, Vector3 b, Vector3 c)
        {
            Vector3[] q = { a, b, c };
            var pts = new List<Vector3>();
            for (int e = 0; e < 3; e++)
            {
                Vector3 p0 = q[e], p1 = q[(e + 1) % 3];
                if ((p0.y - WaterY) * (p1.y - WaterY) < 0f) pts.Add(Vector3.Lerp(p0, p1, (WaterY - p0.y) / (p1.y - p0.y)));
            }
            if (pts.Count != 2) return 0;
            Vector3 fn = Vector3.Cross(b - a, c - a); if (fn.y < 0f) fn = -fn;
            Vector3 outDir = new Vector3(fn.x, 0f, fn.z);
            if (outDir.sqrMagnitude < 1e-6f) return 0;
            outDir.Normalize();
            float y = WaterY + 0.035f;
            Vector3 s0 = new Vector3(pts[0].x, y, pts[0].z), s1 = new Vector3(pts[1].x, y, pts[1].z);
            float u0 = (s0.x + s0.z) * 0.22f, u1 = u0 + Vector3.Distance(s0, s1) * 0.22f;
            float w0 = 0.15f, w1 = 0.45f + 0.35f * VN(s0.x * 0.4f, s0.z * 0.4f, 131);
            int i0 = fm.Vert(s0 - outDir * w0, Vector3.up, new Vector2(u0, 0f)), i1 = fm.Vert(s1 - outDir * w0, Vector3.up, new Vector2(u1, 0f));
            int i2 = fm.Vert(s1 + outDir * w1, Vector3.up, new Vector2(u1, 1f)), i3 = fm.Vert(s0 + outDir * w1, Vector3.up, new Vector2(u0, 1f));
            fm.Quad(i0, i1, i2, i3);
            return 1;
        }

        /// Foam that follows a rock cluster's real waterline (radius per angle from the rock vertices near the water).
        public static void FoamAround(MeshBuilder fm, Vector2 c, MeshBuilder rocks, int start, float fallbackR, int seed)
        {
            const int Bins = 24;
            var r = new float[Bins];
            for (int i = start; i < rocks.v.Count; i++)
            {
                Vector3 v = rocks.v[i];
                if (Mathf.Abs(v.y - WaterY) > 0.5f) continue;
                Vector2 d = new Vector2(v.x - c.x, v.z - c.y);
                int b = ((int)Mathf.Floor((Mathf.Atan2(d.y, d.x) + Mathf.PI) / (2f * Mathf.PI) * Bins)) % Bins;
                r[b] = Mathf.Max(r[b], d.magnitude);
            }
            for (int pass = 0; pass < Bins; pass++)
                for (int i = 0; i < Bins; i++) if (r[i] <= 0f) r[i] = Mathf.Max(r[(i + 1) % Bins], r[(i + Bins - 1) % Bins]);
            for (int i = 0; i < Bins; i++) if (r[i] <= 0f) r[i] = fallbackR;
            var s = new float[Bins];
            for (int i = 0; i < Bins; i++) s[i] = (r[(i + Bins - 1) % Bins] + 2f * r[i] + r[(i + 1) % Bins]) * 0.25f;
            float y = WaterY + 0.035f, u = 0f;
            int st = fm.v.Count;
            for (int i = 0; i <= Bins; i++)
            {
                int k = i % Bins;
                float a = (k + 0.5f) / Bins * 2f * Mathf.PI - Mathf.PI;
                Vector3 d = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
                float rr = s[k] * 0.92f, outW = 0.3f + 0.45f * VN(k * 0.7f, seed * 0.37f, seed);
                if (i > 0) u += 2f * Mathf.PI * rr / Bins * 0.22f;
                fm.Vert(new Vector3(c.x, y, c.y) + d * Mathf.Max(0.05f, rr - 0.15f), Vector3.up, new Vector2(u, 0f));
                fm.Vert(new Vector3(c.x, y, c.y) + d * (rr + outW), Vector3.up, new Vector2(u, 1f));
            }
            for (int i = 0; i < Bins; i++) { int a0 = st + i * 2; fm.Quad(a0, a0 + 2, a0 + 3, a0 + 1); }
        }

        /// One tall, irregular, leaning sea stack: a closed column with a flared base under the water and a grassy cap.
        public static void SeaStack(Multi mm, Material sideMat, Material capMat, Vector2 c, float height, float rBase, int seed)
        {
            const int Sides = 9;
            int rings = Mathf.Max(4, Mathf.CeilToInt(height / 1.3f));
            var p = new Vector3[rings + 1, Sides];
            for (int k = 0; k <= rings; k++)
            {
                float t = k / (float)rings, y = Mathf.Lerp(WaterY - 0.6f, WaterY + height, t);
                float r = rBase * Mathf.Lerp(1f, 0.55f, Mathf.Pow(t, 0.8f)) + (k <= 1 ? 0.7f * (1 - k) + 0.3f : 0f);
                float lean = (VN(seed * 1.7f, 3.1f, seed) - 0.5f) * 1.2f * t;
                for (int j = 0; j < Sides; j++)
                {
                    float a = (j + (VN(j * 1.3f, k * 0.9f, seed + 2) - 0.5f) * 0.5f) / Sides * 2f * Mathf.PI;
                    float rr = r * (0.75f + 0.5f * VN(j * 0.8f + seed, k * 0.6f, seed + 5));
                    p[k, j] = new Vector3(c.x + Mathf.Cos(a) * rr + lean, y + (VN(j * 2.1f, k * 1.7f, seed + 9) - 0.5f) * 0.4f * (k > 0 && k < rings ? 1f : 0f), c.y + Mathf.Sin(a) * rr);
                }
            }
            MeshBuilder side = mm.Use(sideMat);
            for (int k = 0; k < rings; k++)
                for (int j = 0; j < Sides; j++)
                {
                    Vector3 a = p[k, j], b = p[k, (j + 1) % Sides], cc = p[k + 1, (j + 1) % Sides], d = p[k + 1, j];
                    foreach (Vector3[] tri in new[] { new[] { a, b, cc }, new[] { a, cc, d } })
                    {
                        Vector3 n = Vector3.Cross(tri[1] - tri[0], tri[2] - tri[0]).normalized, mid = (tri[0] + tri[1] + tri[2]) / 3f;
                        if (Vector3.Dot(n, new Vector3(mid.x - c.x, 0f, mid.z - c.y)) < 0f) n = -n;
                        side.Tri(side.Vert(tri[0], n, RockUV(tri[0])), side.Vert(tri[1], n, RockUV(tri[1])), side.Vert(tri[2], n, RockUV(tri[2])));
                    }
                }
            Vector3 top = Vector3.zero;
            for (int j = 0; j < Sides; j++) top += p[rings, j];
            top /= Sides; top.y += 0.35f;
            MeshBuilder cap = mm.Use(capMat);
            int ci = cap.Vert(top, Vector3.up, GrassUV(top));
            for (int j = 0; j < Sides; j++)
            {
                Vector3 a = p[rings, j], b = p[rings, (j + 1) % Sides];
                cap.Tri(ci, cap.Vert(a, Vector3.up, GrassUV(a)), cap.Vert(b, Vector3.up, GrassUV(b)));
            }
        }
    }
}
#endif
