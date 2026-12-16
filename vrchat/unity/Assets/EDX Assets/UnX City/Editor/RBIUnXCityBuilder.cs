// RBI UnX City: editor tools, by Maddie/Matta (E_DX). MIT licence: see LICENSE.md in the package.
// The city outside the window. Everything is also on the UnX City page of the RBI Hub (EDX Assets > RBI Hub).
//   Tower Stacker...                   deck-access towers, tenements and low-rise shops, floor by floor
//   Cables and Fairy Lights...         sagging cables between posts, with twinkling bulbs if you like
//   Create Cut-out Skyline             four layers of distant city, hazier the further back
//   Create Neon River                  streaky neon reflections on the water, no probes (Quest-friendly)
//   Neon River: Reflect Selected Lights
//   Create Viaduct with Train          brick arches, rails, wires and tunnels; a train on the server clock (RBIUnXRailway.cs)
//   Create Railway Bridge with Train   a red cantilever bridge on granite, after Harborlight Loft's (RBIUnXRailway.cs)
//   Create Roof Beacon / Tank Lights   the red flash on the tower and the lit water tank
//   Make Selected Neon > ...           palette glow materials; Add Sign Flicker to Selected
//   Create Layout Switcher (A/B/C)     swap the view outside: river, neon canyon, the hill
#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using UdonSharpEditor;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace RBI.UnXCity
{
    public static class RBIUnXCityBuilder
    {
        public const string Folder = "Assets/EDX Assets/UnX City";
        public const string Gen = Folder + "/Generated";
        public const string Menu = "EDX Assets/UnX City/";

        // The Rainy Tower palette.
        public static readonly Color Night = Hex("#160c12"), Rose = Hex("#e7a3ad"), Haze = Hex("#3fa6a0"), Neon = Hex("#e0408f"),
            Sodium = Hex("#f29a3a"), Lamp = Hex("#f2c46a"), Concrete = Hex("#7a7672"), Brick = Hex("#8a4a32");

        public static Color Hex(string h) { Color c; ColorUtility.TryParseHtmlString(h, out c); return c; }

        public static void Folders() { if (!AssetDatabase.IsValidFolder(Gen)) AssetDatabase.CreateFolder(Folder, "Generated"); }

        public static Vector3 Here() { return SceneView.lastActiveSceneView != null ? SceneView.lastActiveSceneView.pivot : Vector3.zero; }

        public static Material Mat(string name, string shader, Action<Material> setup = null)
        {
            Folders();
            string path = Gen + "/" + name + ".mat";
            var m = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (m != null) return m;
            Shader s = Shader.Find(shader);
            if (s == null) { Debug.LogWarning("[RBI UnX City] " + shader + " isn't available: check the Console."); s = Shader.Find("Standard"); }
            m = new Material(s) { enableInstancing = true };
            if (setup != null) setup(m);
            AssetDatabase.CreateAsset(m, path);
            return m;
        }

        public static Material Plain(string name, Color c, float gloss = 0.3f, float metal = 0f)
        {
            return Mat(name, "Standard", m => { m.color = c; m.SetFloat("_Glossiness", gloss); m.SetFloat("_Metallic", metal); });
        }

        /// A wall material: RBI Weathered's aged surface when RBI Weathered is installed, plain Standard otherwise.
        public static Material Wall(string name, Color c, float age)
        {
            if (Shader.Find("RBI/Weathered/Aged Surface") != null)
                return Mat("RBI City " + name + " (Weathered)", "RBI/Weathered/Aged Surface", m =>
                {
                    m.SetColor("_PaintColour", c);
                    m.SetColor("_BaseColour", c * 0.7f);
                    m.SetFloat("_BaseMetal", 0f);
                    m.SetFloat("_Chips", 0.3f);
                    m.SetFloat("_Age", age);
                    m.SetFloat("_PaintGloss", 0.25f);
                });
            return Textured("RBI City " + name, c, KindOf(name), 0.15f);
        }

        static string KindOf(string name)
        {
            string n = name.ToLowerInvariant();
            if (n.Contains("brick")) return "brick";
            if (n.Contains("granite") || n.Contains("stone")) return "stone";
            return "concrete";
        }

        /// A Standard material with a generated, tileable texture (one repeat per metre on the builder's metre UVs):
        /// brick (stretcher bond), stone (speckled granite), concrete (pitted, with form lines), gravel or wood (grain).
        public static Material Textured(string name, Color c, string kind, float gloss = 0.2f, float metal = 0f)
        {
            Texture2D tex = CityTex(kind);
            return Mat(name, "Standard", m => { m.color = c; m.mainTexture = tex; m.SetFloat("_Glossiness", gloss); m.SetFloat("_Metallic", metal); });
        }

        static Texture2D CityTex(string kind)
        {
            Folders();
            string path = Gen + "/RBI City Texture " + kind + ".png";
            var have = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
            if (have != null) return have;
            const int N = 256;
            var t = new Texture2D(N, N, TextureFormat.RGBA32, true);
            float seed = kind.Length * 13.7f;
            for (int y = 0; y < N; y++)
                for (int x = 0; x < N; x++)
                {
                    float u = x / (float)N, v = y / (float)N, k;
                    float noise = Mathf.PerlinNoise(u * 24f + seed, v * 24f + seed) * 0.5f + Mathf.PerlinNoise(u * 80f + seed, v * 80f) * 0.5f;
                    switch (kind)
                    {
                        case "brick":
                            {
                                float rv = v * 13.3f; int row = Mathf.FloorToInt(rv);
                                float ru = u * 4f + (row % 2) * 0.5f, fu = ru - Mathf.Floor(ru), fv = rv - row;
                                bool mortar = fu < 0.04f || fv < 0.1f;
                                float tint = Mathf.PerlinNoise(Mathf.Floor(ru) * 3.1f + seed, row * 1.7f);
                                k = mortar ? 1.25f : 0.8f + 0.35f * tint + 0.1f * noise;
                                break;
                            }
                        case "stone": k = 0.82f + 0.25f * noise + (Mathf.PerlinNoise(u * 200f, v * 200f + seed) > 0.72f ? 0.18f : 0f); break;
                        case "gravel": k = 0.6f + 0.6f * Mathf.PerlinNoise(u * 60f + seed, v * 60f) * Mathf.PerlinNoise(u * 140f, v * 140f + seed); break;
                        case "wood": k = 0.8f + 0.2f * Mathf.Sin((v * 20f + Mathf.PerlinNoise(u * 2f, v * 6f + seed) * 3f) * Mathf.PI * 2f) * 0.5f + 0.1f * noise; break;
                        default:
                            {
                                bool form = Mathf.Repeat(v * 4f, 1f) < 0.008f;   // shuttering lines every 25 cm
                                bool pit = Mathf.PerlinNoise(u * 300f + seed, v * 300f) > 0.8f;
                                k = (0.85f + 0.22f * noise) * (form ? 0.82f : 1f) * (pit ? 0.78f : 1f);
                                break;
                            }
                    }
                    k = Mathf.Clamp(k, 0.3f, 1.3f) * 0.8f;
                    t.SetPixel(x, y, new Color(k, k, k, 1f));
                }
            t.Apply();
            File.WriteAllBytes(path, t.EncodeToPNG());
            Object.DestroyImmediate(t);
            AssetDatabase.ImportAsset(path);
            var imp = (TextureImporter)AssetImporter.GetAtPath(path);
            imp.wrapMode = TextureWrapMode.Repeat; imp.anisoLevel = 4; imp.SaveAndReimport();
            return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        }

        public static Material Glow(string name, Color c, float hdr)
        {
            return Mat("RBI City Glow " + name, "RBI/UnX/City Glow", m => m.SetColor("_Color", new Color(c.r * hdr, c.g * hdr, c.b * hdr, 1)));
        }

        public static GameObject Root(string name, Vector3 at)
        {
            var go = new GameObject(name);
            Undo.RegisterCreatedObjectUndo(go, name);
            go.transform.position = at;
            return go;
        }

        public static GameObject Child(Transform parent, string name, Vector3 local)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = local;
            return go;
        }

        public static GameObject Prim(PrimitiveType type, Transform parent, string name, Vector3 pos, Vector3 size, Material m, bool collider = false)
        {
            var c = GameObject.CreatePrimitive(type);
            c.name = name;
            if (!collider) Object.DestroyImmediate(c.GetComponent<Collider>());
            c.transform.SetParent(parent, false);
            c.transform.localPosition = pos;
            c.transform.localScale = size;
            c.GetComponent<Renderer>().sharedMaterial = m;
            return c;
        }

        public static void Done(GameObject go, string message)
        {
            EditorSceneManager.MarkSceneDirty(go.scene);
            Selection.activeGameObject = go;
            EditorGUIUtility.PingObject(go);
            Debug.Log("[RBI UnX City] " + message);
        }

        public static Mesh Save(Mesh m)
        {
            Folders();
            string path = Gen + "/" + m.name + ".asset";
            var old = AssetDatabase.LoadAssetAtPath<Mesh>(path);
            if (old == null) { AssetDatabase.CreateAsset(m, path); return m; }
            // Copied in array by array: EditorUtility.CopySerialized leaves the old geometry when the new mesh is bigger.
            old.Clear();
            old.indexFormat = m.indexFormat;
            old.SetVertices(m.vertices); old.SetNormals(m.normals); old.SetTangents(m.tangents); old.SetColors(m.colors);
            var uv = new List<Vector2>();
            for (int ch = 0; ch < 2; ch++) { m.GetUVs(ch, uv); old.SetUVs(ch, uv); }
            old.subMeshCount = m.subMeshCount;
            for (int i = 0; i < m.subMeshCount; i++) old.SetTriangles(m.GetTriangles(i), i, false);
            old.RecalculateBounds();
            EditorUtility.SetDirty(old);
            Object.DestroyImmediate(m);
            return old;
        }

        public static string Safe(string s) { foreach (char c in Path.GetInvalidFileNameChars()) s = s.Replace(c, '_'); return s; }

        // ------------------------------------------------------------ a small mesh builder with submeshes

        public class Builder
        {
            public readonly List<Vector3> V = new List<Vector3>();
            public readonly List<Vector3> N = new List<Vector3>();
            public readonly List<Vector2> UV = new List<Vector2>();
            public readonly List<Vector2> UV2 = new List<Vector2>();
            public readonly List<Color> C = new List<Color>();
            public readonly List<int>[] T;

            public Builder(int submeshes) { T = new List<int>[submeshes]; for (int i = 0; i < submeshes; i++) T[i] = new List<int>(); }

            /// A flat quad from its centre, right and up half-extents, facing along `normal`.
            public void Quad(int sub, Vector3 centre, Vector3 right, Vector3 up, Vector3 normal)
            {
                int b = V.Count;
                V.Add(centre - right - up); V.Add(centre + right - up); V.Add(centre + right + up); V.Add(centre - right + up);
                for (int i = 0; i < 4; i++) { N.Add(normal); C.Add(Color.white); UV2.Add(Vector2.zero); }
                float w = right.magnitude * 2f, h = up.magnitude * 2f;
                UV.Add(new Vector2(0, 0)); UV.Add(new Vector2(w, 0)); UV.Add(new Vector2(w, h)); UV.Add(new Vector2(0, h));
                // Wind so the face points along the normal.
                // Unity draws the clockwise side: (b, b+1, b+2) faces along Cross(right, up).
                if (Vector3.Dot(Vector3.Cross(right, up), normal) >= 0f) T[sub].AddRange(new[] { b, b + 1, b + 2, b, b + 2, b + 3 });
                else T[sub].AddRange(new[] { b, b + 2, b + 1, b, b + 3, b + 2 });
            }

            /// A box from its centre and size, all six faces outward.
            public void Box(int sub, Vector3 c, Vector3 size, bool bottom = false)
            {
                Vector3 hx = new Vector3(size.x * 0.5f, 0, 0), hy = new Vector3(0, size.y * 0.5f, 0), hz = new Vector3(0, 0, size.z * 0.5f);
                Quad(sub, c + hz, hx, hy, Vector3.forward);
                Quad(sub, c - hz, -hx, hy, Vector3.back);
                Quad(sub, c + hx, -hz, hy, Vector3.right);
                Quad(sub, c - hx, hz, hy, Vector3.left);
                Quad(sub, c + hy, hx, -hz, Vector3.up);
                if (bottom) Quad(sub, c - hy, hx, hz, Vector3.down);
            }

            /// Any four-cornered face (a, b, c, d in order round the edge), facing along `normal`.
            public void Poly4(int sub, Vector3 a, Vector3 b, Vector3 c, Vector3 d, Vector3 normal)
            {
                int s = V.Count;
                V.Add(a); V.Add(b); V.Add(c); V.Add(d);
                Vector3 ax = (b - a).sqrMagnitude > 1e-8f ? (b - a).normalized : (c - b).normalized, ay = Vector3.Cross(normal, ax);
                foreach (Vector3 p in new[] { a, b, c, d }) { N.Add(normal); C.Add(Color.white); UV2.Add(Vector2.zero); UV.Add(new Vector2(Vector3.Dot(p, ax), Vector3.Dot(p, ay))); }
                if (Vector3.Dot(Vector3.Cross(b - a, d - a), normal) >= 0f) T[sub].AddRange(new[] { s, s + 1, s + 2, s, s + 2, s + 3 });
                else T[sub].AddRange(new[] { s, s + 2, s + 1, s, s + 3, s + 2 });
            }

            /// A flat fan from a centre point to a ring of points, facing along `normal` (end caps, arch fronts).
            public void Fan(int sub, Vector3 centre, Vector3[] ring, Vector3 normal)
            {
                for (int i = 0; i + 1 < ring.Length; i++)
                {
                    int s = V.Count;
                    Vector3 p1 = ring[i], p2 = ring[i + 1];
                    V.Add(centre); V.Add(p1); V.Add(p2);
                    for (int k = 0; k < 3; k++) { N.Add(normal); C.Add(Color.white); UV2.Add(Vector2.zero); }
                    UV.Add(Vector2.zero); UV.Add(new Vector2(1, 0)); UV.Add(new Vector2(0, 1));
                    if (Vector3.Dot(Vector3.Cross(p1 - centre, p2 - centre), normal) >= 0f) T[sub].AddRange(new[] { s, s + 1, s + 2 });
                    else T[sub].AddRange(new[] { s, s + 2, s + 1 });
                }
            }

            /// A square beam of thickness `t` from a to b, at any angle (trusses, masts, pantographs).
            public void Beam(int sub, Vector3 a, Vector3 b, float t)
            {
                Vector3 f = b - a;
                float len = f.magnitude;
                if (len < 1e-4f) return;
                f /= len;
                Vector3 refUp = Mathf.Abs(f.y) > 0.95f ? Vector3.right : Vector3.up;
                Vector3 r = Vector3.Cross(refUp, f).normalized, u = Vector3.Cross(f, r);
                Vector3 c = (a + b) * 0.5f, h = f * len * 0.5f, R = r * t * 0.5f, U = u * t * 0.5f;
                Quad(sub, c + R, h, U, r); Quad(sub, c - R, h, U, -r);
                Quad(sub, c + U, h, R, u); Quad(sub, c - U, h, R, -u);
                Quad(sub, c + h, R, U, f); Quad(sub, c - h, R, U, -f);
            }

            /// A round bar (wheels, caissons, rods) along `axis`, with its ends capped.
            public void Cyl(int sub, Vector3 c, Vector3 axis, float radius, float halfLength, int sides = 12, bool caps = true)
            {
                axis = axis.normalized;
                Vector3 e1 = Vector3.Cross(axis, Mathf.Abs(axis.y) > 0.9f ? Vector3.right : Vector3.up).normalized, e2 = Vector3.Cross(axis, e1);
                Vector3 h = axis * halfLength;
                var ring = new Vector3[sides + 1];
                for (int i = 0; i <= sides; i++)
                {
                    float a = i * Mathf.PI * 2f / sides;
                    ring[i] = (e1 * Mathf.Cos(a) + e2 * Mathf.Sin(a)) * radius;
                }
                for (int i = 0; i < sides; i++)
                    Poly4(sub, c - h + ring[i], c - h + ring[i + 1], c + h + ring[i + 1], c + h + ring[i], (ring[i] + ring[i + 1]).normalized);
                if (!caps) return;
                var top = new Vector3[sides + 1]; var bottom = new Vector3[sides + 1];
                for (int i = 0; i <= sides; i++) { top[i] = c + h + ring[i]; bottom[i] = c - h + ring[i]; }
                Fan(sub, c + h, top, axis); Fan(sub, c - h, bottom, -axis);
            }

            public Mesh Build(string name)
            {
                var m = new Mesh { name = name };
                if (V.Count > 65000) m.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;
                m.SetVertices(V); m.SetNormals(N); m.SetUVs(0, UV); m.SetUVs(1, UV2); m.SetColors(C);
                m.subMeshCount = T.Length;
                for (int i = 0; i < T.Length; i++) m.SetTriangles(T[i], i);
                m.RecalculateTangents(); m.RecalculateBounds();
                return m;
            }
        }

        // ------------------------------------------------------------ Tower Stacker

        [MenuItem(Menu + "Tower Stacker...", false, 10)]
        private static void OpenStacker() { EditorWindow.GetWindow<RBITowerStackerWindow>(false, "Tower Stacker", true); }

        [MenuItem(Menu + "Cables and Fairy Lights...", false, 11)]
        private static void OpenCables() { EditorWindow.GetWindow<RBICablesWindow>(false, "Cables", true); }

        // ------------------------------------------------------------ the cut-out skyline

        [MenuItem(Menu + "Create Cut-out Skyline", false, 20)]
        public static void CreateSkyline() { CreateSkyline(Here(), 1); }

        public static GameObject CreateSkyline(Vector3 at, int seed)
        {
            var root = Root("RBI Skyline", at);
            float[] depth = { 0.15f, 0.4f, 0.65f, 0.9f };
            float[] distance = { 70f, 130f, 210f, 320f };
            float[] tallest = { 0.85f, 0.95f, 1f, 0.8f };
            for (int i = 0; i < depth.Length; i++)
            {
                var tex = SkylineTexture("RBI Skyline Layer " + (i + 1) + " seed " + seed, seed * 17 + i, 16 + i * 6, tallest[i]);
                float d = depth[i];
                int layer = i;
                var mat = Mat("RBI Skyline Layer " + (i + 1) + " seed " + seed, "RBI/UnX/Skyline Card", m =>
                {
                    m.SetTexture("_MainTex", tex);
                    m.SetFloat("_Depth", d);
                    m.SetFloat("_Seed", seed * 3 + layer);
                    m.SetVector("_Grid", new Vector4(120 + layer * 40, 28 + layer * 6, 0, 0));
                    m.SetColor("_Haze", Haze);
                    m.SetColor("_Body", Night * 0.5f);
                    m.SetColor("_Strip", Neon * 3f);
                    m.SetFloat("_Lit", Mathf.Lerp(0.32f, 0.18f, d));
                });
                // Wide enough to fill the view at that distance, and tall in proportion to the texture.
                float w = distance[i] * 2.4f, h = w / 4f;
                var card = Prim(PrimitiveType.Quad, root.transform, "Layer " + (i + 1) + " (" + distance[i] + " m)",
                    new Vector3(0, h * 0.5f - 2f, distance[i]), new Vector3(w, h, 1), mat);
                card.transform.localRotation = Quaternion.identity;
                GameObjectUtility.SetStaticEditorFlags(card, StaticEditorFlags.BatchingStatic);
            }
            Done(root, "Skyline: four cut-out layers in front of the view (+Z). Turn the root to face where the window looks out, " +
                       "and move layers closer or further to taste. Fog from RBI Atmos thickens the haze.");
            return root;
        }

        /// Paints a skyline silhouette into a texture's alpha: blocks, stepped tops, the odd mast.
        public static Texture2D SkylineTexture(string name, int seed, int buildings, float tallest)
        {
            Folders();
            const int W = 2048, H = 512;
            var tex = new Texture2D(W, H, TextureFormat.RGBA32, false);
            var px = new Color32[W * H];
            for (int x = 0; x < W; x++)
            {
                float u = (x + 0.5f) / W;
                float h = CityRules.SkylineHeight(seed, u, buildings, tallest);
                // Stepped tops and masts, from the column's own hash.
                int col = Mathf.FloorToInt(u * buildings * 6f);
                if (CityRules.Hash(seed, col, 21) > 0.82f) h += 0.04f;
                if (CityRules.Hash(seed, Mathf.FloorToInt(u * W / 6f), 22) > 0.985f) h += 0.12f;
                int top = Mathf.Clamp(Mathf.RoundToInt(h * H * 0.92f), 1, H);
                for (int y = 0; y < H; y++) px[y * W + x] = new Color32(255, 255, 255, (byte)(y < top ? 255 : 0));
            }
            tex.SetPixels32(px);
            tex.Apply();
            string path = Gen + "/" + Safe(name) + ".png";
            File.WriteAllBytes(path, tex.EncodeToPNG());
            Object.DestroyImmediate(tex);
            AssetDatabase.ImportAsset(path);
            var imp = (TextureImporter)AssetImporter.GetAtPath(path);
            imp.alphaIsTransparency = true;
            imp.wrapMode = TextureWrapMode.Clamp;
            imp.mipmapEnabled = true;
            imp.textureCompression = TextureImporterCompression.CompressedHQ;
            imp.SaveAndReimport();
            return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        }

        // ------------------------------------------------------------ the neon river

        [MenuItem(Menu + "Create Neon River", false, 21)]
        public static void CreateRiver()
        {
            var root = Root("RBI Neon River", Here());
            var mat = Mat("RBI Neon River", "RBI/UnX/Neon River", m =>
            {
                m.SetColor("_C0", Neon * 3.2f); m.SetColor("_C1", Haze * 3f); m.SetColor("_C2", Sodium * 3f);
                m.SetColor("_C3", Lamp * 2.6f); m.SetColor("_C4", Rose * 2.6f);
            });
            var water = Prim(PrimitiveType.Plane, root.transform, "Water", Vector3.zero, new Vector3(6, 1, 30), mat);
            GameObjectUtility.SetStaticEditorFlags(water, StaticEditorFlags.BatchingStatic);
            Done(root, "Neon River: a 60 m x 300 m river. Put up to six lights on its far bank, select them (lights, signs or " +
                       "any objects), then use UnX City > Neon River: Reflect Selected Lights.");
        }

        [MenuItem(Menu + "Neon River: Reflect Selected Lights", false, 22)]
        public static void ReflectSelected()
        {
            Material river = null;
            foreach (var r in Object.FindObjectsOfType<Renderer>())
                if (r.sharedMaterial != null && r.sharedMaterial.shader.name == "RBI/UnX/Neon River") { river = r.sharedMaterial; break; }
            if (river == null) { EditorUtility.DisplayDialog("Neon River", "There's no Neon River in the scene yet: create one first.", "OK"); return; }
            var picks = Selection.gameObjects;
            Undo.RecordObject(river, "Reflect lights");
            for (int i = 0; i < 6; i++)
            {
                if (i < picks.Length)
                {
                    var go = picks[i];
                    Color c = Lamp * 2.5f;
                    var light = go.GetComponent<Light>();
                    if (light != null) c = light.color * Mathf.Max(1.5f, light.intensity);
                    else
                    {
                        var rend = go.GetComponent<Renderer>();
                        if (rend != null && rend.sharedMaterial != null && rend.sharedMaterial.HasProperty("_Color")) c = rend.sharedMaterial.GetColor("_Color");
                    }
                    Vector3 p = go.transform.position;
                    river.SetVector("_L" + i, new Vector4(p.x, p.y, p.z, 1));
                    river.SetColor("_C" + i, c);
                }
                else river.SetVector("_L" + i, new Vector4(0, 0, 0, 0));
            }
            EditorUtility.SetDirty(river);
            Debug.Log("[RBI UnX City] Neon River reflects " + Mathf.Min(6, picks.Length) + " light(s).");
        }

        // ------------------------------------------------------------ viaduct and train

        [MenuItem(Menu + "Create Viaduct with Train", false, 22)]
        public static void CreateViaduct() { RBIUnXRailway.CreateViaduct(); }

        // ------------------------------------------------------------ beacon and tank lights

        [MenuItem(Menu + "Create Roof Beacon", false, 24)]
        public static void CreateBeacon() { Beacon(false); }

        [MenuItem(Menu + "Create Tank Lights", false, 25)]
        public static void CreateTank() { Beacon(true); }

        private static void Beacon(bool tank)
        {
            Vector3 at = Here();
            var sel = Selection.activeGameObject;
            if (sel != null)
            {
                var r = sel.GetComponentInChildren<Renderer>();
                at = r != null ? new Vector3(r.bounds.center.x, r.bounds.max.y, r.bounds.center.z) : sel.transform.position;
            }
            var root = Root(tank ? "RBI Tank Lights" : "RBI Roof Beacon", at);
            var metal = Plain("RBI City Mast", Hex("#3a3840"), 0.4f, 0.7f);
            var lamps = new List<Renderer>();
            Light light;
            if (tank)
            {
                Prim(PrimitiveType.Cylinder, root.transform, "Tank", new Vector3(0, 2.5f, 0), new Vector3(5f, 2.5f, 5f), Wall("Tank Concrete", Concrete, 0.6f));
                var glow = Glow("Tank Haze", Haze, 2.2f);
                for (int i = 0; i < 6; i++)
                {
                    float a = i * Mathf.PI * 2f / 6f;
                    lamps.Add(Prim(PrimitiveType.Sphere, root.transform, "Lamp " + (i + 1), new Vector3(Mathf.Cos(a) * 2.6f, 4.9f, Mathf.Sin(a) * 2.6f), Vector3.one * 0.25f, glow).GetComponent<Renderer>());
                }
                light = Child(root.transform, "Glow", new Vector3(0, 5.5f, 0)).AddComponent<Light>();
                light.color = Haze; light.range = 12f;
            }
            else
            {
                Prim(PrimitiveType.Cylinder, root.transform, "Mast", new Vector3(0, 3f, 0), new Vector3(0.18f, 3f, 0.18f), metal);
                lamps.Add(Prim(PrimitiveType.Sphere, root.transform, "Beacon", new Vector3(0, 6.2f, 0), Vector3.one * 0.45f, Glow("Beacon Red", new Color(1f, 0.08f, 0.06f), 4f)).GetComponent<Renderer>());
                light = Child(root.transform, "Flash", new Vector3(0, 6.2f, 0)).AddComponent<Light>();
                light.color = new Color(1f, 0.12f, 0.08f); light.range = 25f;
            }
            light.type = LightType.Point; light.shadows = LightShadows.None; light.renderMode = LightRenderMode.ForceVertex;
            var b = root.AddUdonSharpComponent<RBIBeacon>();
            b.pulse = tank; b.period = tank ? 6f : 2.4f; b.lamps = lamps.ToArray(); b.lamp = light;
            b.offsetSeconds = UnityEngine.Random.Range(0f, 2f);
            EditorUtility.SetDirty(b);
            Done(root, tank ? "Tank Lights: a lit water tank that breathes slowly. Select a roof first to put it on top."
                            : "Roof Beacon: a red aviation flash on the server clock. Select a tower first to put it on the roof.");
        }

        // ------------------------------------------------------------ neon and flicker

        private static void Neonify(string name, Color c)
        {
            var mat = Glow(name, c, 3f);
            foreach (var go in Selection.gameObjects)
                foreach (var r in go.GetComponentsInChildren<Renderer>())
                {
                    Undo.RecordObject(r, "Make Neon");
                    var mats = r.sharedMaterials;
                    for (int i = 0; i < mats.Length; i++) mats[i] = mat;
                    r.sharedMaterials = mats;
                }
        }

        [MenuItem(Menu + "Make Selected Neon/Neon Pink", false, 30)] private static void N1() { Neonify("Neon", Neon); }
        [MenuItem(Menu + "Make Selected Neon/Haze Teal", false, 31)] private static void N2() { Neonify("Haze", Haze); }
        [MenuItem(Menu + "Make Selected Neon/Sodium Orange", false, 32)] private static void N3() { Neonify("Sodium", Sodium); }
        [MenuItem(Menu + "Make Selected Neon/Rose", false, 33)] private static void N4() { Neonify("Rose", Rose); }
        [MenuItem(Menu + "Make Selected Neon/Lamp Warm", false, 34)] private static void N5() { Neonify("Lamp", Lamp); }

        [MenuItem(Menu + "Add Sign Flicker to Selected", false, 35)]
        public static void AddFlicker()
        {
            var signs = new List<Renderer>();
            foreach (var go in Selection.gameObjects) signs.AddRange(go.GetComponentsInChildren<Renderer>());
            if (signs.Count == 0) { EditorUtility.DisplayDialog("Sign Flicker", "Select the neon signs (any objects with City Glow materials) first.", "OK"); return; }
            var root = Root("RBI Sign Flicker", signs[0].bounds.center);
            var f = root.AddUdonSharpComponent<RBISignFlicker>();
            f.signs = signs.ToArray();
            f.seed = UnityEngine.Random.Range(1, 9999);
            EditorUtility.SetDirty(f);
            Done(root, "Sign Flicker on " + signs.Count + " sign(s). Fault sets how many are failing; give it a buzz sound if you like.");
        }

        // ------------------------------------------------------------ layouts

        [MenuItem(Menu + "Create Layout Switcher (A/B/C)", false, 40)]
        public static void CreateLayouts()
        {
            var root = Root("RBI Layouts", Here());
            var layouts = new GameObject[3];
            for (int i = 0; i < 3; i++)
            {
                layouts[i] = Child(root.transform, "Layout " + CityRules.LayoutName(i), Vector3.zero);
                layouts[i].SetActive(i == 0);
            }
            // A chunky switch, with the layout's name on a small sign above it.
            var sw = Prim(PrimitiveType.Cube, root.transform, "Switch", new Vector3(0, 1.1f, 0), new Vector3(0.12f, 0.18f, 0.05f), Plain("RBI City Switch", Rose, 0.6f), true);
            var canvasGo = Child(root.transform, "Label", new Vector3(0, 1.3f, 0));
            canvasGo.transform.localScale = Vector3.one * 0.001f;
            var canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.WorldSpace;
            ((RectTransform)canvasGo.transform).sizeDelta = new Vector2(300, 60);
            var textGo = Child(canvasGo.transform, "Text", Vector3.zero);
            var text = textGo.AddComponent<Text>();
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.fontSize = 36; text.alignment = TextAnchor.MiddleCenter; text.color = Rose;
            text.text = CityRules.LayoutName(0);
            ((RectTransform)textGo.transform).sizeDelta = new Vector2(300, 60);
            var s = sw.AddUdonSharpComponent<RBILayoutSwitcher>();
            s.layouts = layouts; s.label = text;
            EditorUtility.SetDirty(s);
            Done(root, "Layouts: put the river view under Layout A, the neon canyon under B and the hill under C. Press the " +
                       "switch in VRChat to change the view for everyone.");
        }
    }

    // ================================================================== Tower Stacker window

    public class RBITowerStackerWindow : EditorWindow
    {
        private int _style = CityRules.DeckAccess, _floors = 14, _seed = 1;
        private float _width = 32f, _depth = 12f, _bay = 2.6f, _lit = 0.35f, _age = 0.5f;
        private bool _balconies = true, _roof = true, _beacon = true, _shops = true;
        private static readonly string[] Styles = { "Deck-access tower", "Tenement", "Low-rise shops" };

        private void OnGUI()
        {
            EditorGUILayout.LabelField("Stack a building floor by floor", EditorStyles.boldLabel);
            int s = GUILayout.Toolbar(_style, Styles);
            if (s != _style)
            {
                _style = s;
                // Sensible sizes for each style.
                if (s == CityRules.DeckAccess) { _floors = 14; _width = 32f; _depth = 12f; _bay = 2.6f; }
                else if (s == CityRules.Tenement) { _floors = 4; _width = 24f; _depth = 12f; _bay = 2.4f; }
                else { _floors = 2; _width = 20f; _depth = 10f; _bay = 3.2f; }
            }
            _floors = EditorGUILayout.IntSlider("Floors", _floors, 1, s == CityRules.Tenement ? 6 : 30);
            _width = EditorGUILayout.Slider("Width (m)", _width, 6f, 80f);
            _depth = EditorGUILayout.Slider("Depth (m)", _depth, 6f, 30f);
            _bay = EditorGUILayout.Slider("Window bay (m)", _bay, 1.6f, 5f);
            _lit = EditorGUILayout.Slider("Windows lit", _lit, 0f, 1f);
            _age = EditorGUILayout.Slider(new GUIContent("Age", "Used when RBI Weathered is installed"), _age, 0f, 1f);
            _seed = EditorGUILayout.IntField("Seed", _seed);
            if (_style == CityRules.DeckAccess) _balconies = EditorGUILayout.Toggle("Deck walkways", _balconies);
            if (_style != CityRules.DeckAccess) _shops = EditorGUILayout.Toggle("Shopfronts at street level", _shops);
            _roof = EditorGUILayout.Toggle(_style == CityRules.Tenement ? "Chimney stacks" : "Roof plant and tank", _roof);
            if (_style == CityRules.DeckAccess) _beacon = EditorGUILayout.Toggle("Red roof beacon", _beacon);
            EditorGUILayout.HelpBox("Height " + CityRules.BuildingHeight(_style, _floors).ToString("0.0") + " m, " +
                CityRules.Bays(_width, _bay) + " windows along the front. The front faces +Z. Windows are one draw each for lit " +
                "and dark glass; the whole building is one mesh.", MessageType.None);
            if (GUILayout.Button("Build", GUILayout.Height(28))) Build();
            if (GUILayout.Button("Build a Row of Five (varied)")) for (int i = 0; i < 5; i++) Build(i);
        }

        private void Build(int index = -1)
        {
            int seed = index < 0 ? _seed : _seed * 101 + index;
            int floors = index < 0 ? _floors : Mathf.Max(1, _floors + Mathf.RoundToInt((CityRules.Hash(seed, 1, 1) - 0.5f) * _floors * 0.4f));
            float width = index < 0 ? _width : _width * (0.8f + CityRules.Hash(seed, 2, 2) * 0.4f);
            Vector3 at = RBIUnXCityBuilder.Here() + (index < 0 ? Vector3.zero : new Vector3(index * (_width + 4f), 0, 0));
            var go = Stack(at, _style, floors, width, _depth, _bay, _lit, seed, _balconies, _roof, _shops, _age);
            if (_style == CityRules.DeckAccess && _beacon && _roof)
            {
                Selection.activeGameObject = go;
                RBIUnXCityBuilder.CreateBeacon();
                Selection.activeGameObject.transform.SetParent(go.transform, true);
            }
            RBIUnXCityBuilder.Done(go, Styles[_style] + ": " + floors + " floors.");
        }

        /// Builds the building mesh: walls, dark glass, lit windows, trim.
        public static GameObject Stack(Vector3 at, int style, int floors, float width, float depth, float bay, float lit, int seed,
                                       bool balconies, bool roof, bool shops, float age)
        {
            const int Walls = 0, Dark = 1, Lit = 2, Trim = 3, Shop = 4;
            var b = new RBIUnXCityBuilder.Builder(5);
            float height = CityRules.BuildingHeight(style, floors);
            b.Box(Walls, new Vector3(0, height * 0.5f, 0), new Vector3(width, height, depth));
            int bays = CityRules.Bays(width, bay), sideBays = CityRules.Bays(depth, bay);
            float storey = CityRules.StoreyHeight(style);
            float winH = style == CityRules.Tenement ? 1.9f : 1.4f;
            float winW = Mathf.Min(bay * 0.62f, 1.8f);

            for (int f = 0; f < floors; f++)
            {
                float y0 = CityRules.FloorY(style, f);
                bool ground = f == 0;
                float h = ground ? CityRules.GroundHeight(style) : storey;
                float cy = y0 + h * 0.55f;
                if (ground && shops && style != CityRules.DeckAccess)
                {
                    // A lit shopfront along the street, with a fascia band for a sign you make.
                    b.Quad(Shop, new Vector3(0, 1.4f, depth * 0.5f + 0.02f), new Vector3(width * 0.45f, 0, 0), new Vector3(0, 1.1f, 0), Vector3.forward);
                    b.Box(Trim, new Vector3(0, 3.0f, depth * 0.5f + 0.15f), new Vector3(width * 0.95f, 0.6f, 0.3f));
                    continue;
                }
                // Front and back faces.
                for (int side = 0; side < 2; side++)
                {
                    float z = side == 0 ? depth * 0.5f + 0.02f : -depth * 0.5f - 0.02f;
                    Vector3 n = side == 0 ? Vector3.forward : Vector3.back;
                    for (int i = 0; i < bays; i++)
                    {
                        float x = CityRules.BayCentre(width, bays, i);
                        bool on = CityRules.WindowLit(seed + side * 7919, f, i, lit);
                        b.Quad(on ? Lit : Dark, new Vector3(x, cy, z), new Vector3(winW * 0.5f, 0, 0), new Vector3(0, winH * 0.5f, 0), n);
                        if (style == CityRules.Tenement)   // stone sills
                            b.Box(Trim, new Vector3(x, cy - winH * 0.5f - 0.08f, z + (side == 0 ? 0.06f : -0.06f)), new Vector3(winW + 0.2f, 0.12f, 0.14f));
                    }
                }
                // Gable ends, fewer windows.
                for (int side = 0; side < 2; side++)
                {
                    float x = side == 0 ? width * 0.5f + 0.02f : -width * 0.5f - 0.02f;
                    Vector3 n = side == 0 ? Vector3.right : Vector3.left;
                    for (int i = 0; i < sideBays; i += 2)
                    {
                        float z = CityRules.BayCentre(depth, sideBays, i);
                        bool on = CityRules.WindowLit(seed + 31 + side, f, i, lit * 0.8f);
                        b.Quad(on ? Lit : Dark, new Vector3(x, cy, z), new Vector3(0, 0, winW * 0.4f), new Vector3(0, winH * 0.5f, 0), n);
                    }
                }
                // Deck-access walkway along the front, with a solid parapet (the classic concrete balcony band).
                if (style == CityRules.DeckAccess && balconies && f > 0)
                {
                    b.Box(Trim, new Vector3(0, y0 - 0.1f, depth * 0.5f + 0.9f), new Vector3(width, 0.2f, 1.8f), true);
                    b.Box(Walls, new Vector3(0, y0 + 0.5f, depth * 0.5f + 1.75f), new Vector3(width, 1.0f, 0.12f), true);
                }
            }

            if (style == CityRules.Tenement)
            {
                // Cornice and, if asked, chimney stacks with pots.
                b.Box(Trim, new Vector3(0, height + 0.2f, 0), new Vector3(width + 0.4f, 0.4f, depth + 0.4f));
                if (roof)
                    for (int i = 0; i < 3; i++)
                    {
                        float x = -width * 0.35f + i * width * 0.35f;
                        b.Box(Walls, new Vector3(x, height + 1.4f, 0), new Vector3(1.6f, 2.4f, 0.9f));
                        for (int p = 0; p < 3; p++) b.Box(Trim, new Vector3(x - 0.45f + p * 0.45f, height + 2.85f, 0), new Vector3(0.22f, 0.5f, 0.22f));
                    }
            }
            else
            {
                // Parapet, and plant room / lift motor room on the roof.
                b.Box(Trim, new Vector3(0, height + 0.5f, depth * 0.5f - 0.1f), new Vector3(width, 1f, 0.2f));
                b.Box(Trim, new Vector3(0, height + 0.5f, -depth * 0.5f + 0.1f), new Vector3(width, 1f, 0.2f));
                b.Box(Trim, new Vector3(width * 0.5f - 0.1f, height + 0.5f, 0), new Vector3(0.2f, 1f, depth));
                b.Box(Trim, new Vector3(-width * 0.5f + 0.1f, height + 0.5f, 0), new Vector3(0.2f, 1f, depth));
                if (roof && style == CityRules.DeckAccess)
                {
                    b.Box(Walls, new Vector3(-width * 0.25f, height + 1.6f, 0), new Vector3(6f, 3.2f, depth * 0.6f));
                    b.Box(Walls, new Vector3(width * 0.3f, height + 1.2f, 0), new Vector3(3f, 2.4f, 3f));
                }
            }

            var root = RBIUnXCityBuilder.Root("RBI " + (style == CityRules.Tenement ? "Tenement" : style == CityRules.LowRise ? "Shops" : "Tower") + " " + seed, at);
            var mf = root.AddComponent<MeshFilter>();
            mf.sharedMesh = RBIUnXCityBuilder.Save(b.Build("RBI Building " + style + "-" + floors + "-" + seed + "-" + Mathf.RoundToInt(width)));
            var mr = root.AddComponent<MeshRenderer>();
            Color wall = style == CityRules.Tenement ? RBIUnXCityBuilder.Brick : RBIUnXCityBuilder.Concrete;
            mr.sharedMaterials = new[]
            {
                RBIUnXCityBuilder.Wall(style == CityRules.Tenement ? "Tenement Brick" : "Concrete", wall, age),
                RBIUnXCityBuilder.Plain("RBI City Dark Glass", RBIUnXCityBuilder.Night * 0.8f, 0.85f),
                RBIUnXCityBuilder.Glow("Window Warm", RBIUnXCityBuilder.Lamp, 1.4f),
                RBIUnXCityBuilder.Wall("Trim", style == CityRules.Tenement ? RBIUnXCityBuilder.Hex("#b5a48f") : RBIUnXCityBuilder.Concrete * 0.85f, age),
                RBIUnXCityBuilder.Glow("Shopfront", RBIUnXCityBuilder.Sodium, 1.2f),
            };
            root.AddComponent<MeshCollider>().sharedMesh = mf.sharedMesh;
            GameObjectUtility.SetStaticEditorFlags(root, StaticEditorFlags.BatchingStatic | StaticEditorFlags.ContributeGI | StaticEditorFlags.OccluderStatic | StaticEditorFlags.OccludeeStatic);
            return root;
        }
    }

    // ================================================================== Cables and fairy lights window

    public class RBICablesWindow : EditorWindow
    {
        private float _sag = 0.8f, _thickness = 0.02f, _spacing = 0.45f;
        private bool _bulbs = true, _mixed = false, _chain = true;

        private void OnGUI()
        {
            EditorGUILayout.LabelField("Hang cables between the selected objects", EditorStyles.boldLabel);
            EditorGUILayout.HelpBox("Select two or more posts, walls or building corners (in the order to string them), then press " +
                "String. Each cable hangs from the top of one to the top of the next.", MessageType.None);
            _sag = EditorGUILayout.Slider("Sag in the middle (m)", _sag, 0f, 6f);
            _thickness = EditorGUILayout.Slider("Cable thickness (m)", _thickness, 0.005f, 0.1f);
            _chain = EditorGUILayout.Toggle(new GUIContent("Chain in order", "Off: one cable from the first selected to each of the others"), _chain);
            _bulbs = EditorGUILayout.Toggle("Fairy lights", _bulbs);
            if (_bulbs)
            {
                _spacing = EditorGUILayout.Slider("Bulb every (m)", _spacing, 0.15f, 2f);
                _mixed = EditorGUILayout.Toggle("Mixed colours", _mixed);
            }
            using (new EditorGUI.DisabledScope(Selection.gameObjects.Length < 2))
                if (GUILayout.Button("String", GUILayout.Height(28))) StringSelected();
        }

        private static Vector3 Top(GameObject go)
        {
            var r = go.GetComponentInChildren<Renderer>();
            return r != null ? new Vector3(r.bounds.center.x, r.bounds.max.y, r.bounds.center.z) : go.transform.position;
        }

        private void StringSelected()
        {
            // Selection order: Unity keeps it in Selection.objects for clicks made one at a time.
            var picks = new List<GameObject>();
            foreach (var o in Selection.objects) if (o is GameObject) picks.Add((GameObject)o);
            var points = new List<Vector3>();
            foreach (var p in picks) points.Add(Top(p));
            var root = RBIUnXCityBuilder.Root("RBI Cables", points[0]);
            var cable = new RBIUnXCityBuilder.Builder(1);
            var bulbs = new RBIUnXCityBuilder.Builder(1);
            int pairs = 0;
            for (int i = 1; i < points.Count; i++)
            {
                Vector3 a = (_chain ? points[i - 1] : points[0]) - root.transform.position, bb = points[i] - root.transform.position;
                Tube(cable, a, bb, _sag, _thickness);
                if (_bulbs) Bulbs(bulbs, a, bb, _sag, _spacing, _mixed, i);
                pairs++;
            }
            string id = root.GetInstanceID().ToString();
            var c = RBIUnXCityBuilder.Child(root.transform, "Cable", Vector3.zero);
            c.AddComponent<MeshFilter>().sharedMesh = RBIUnXCityBuilder.Save(cable.Build("RBI Cable " + id));
            c.AddComponent<MeshRenderer>().sharedMaterial = RBIUnXCityBuilder.Plain("RBI City Cable", RBIUnXCityBuilder.Night * 0.5f, 0.4f);
            GameObjectUtility.SetStaticEditorFlags(c, StaticEditorFlags.BatchingStatic);
            if (_bulbs)
            {
                var l = RBIUnXCityBuilder.Child(root.transform, "Fairy Lights", Vector3.zero);
                l.AddComponent<MeshFilter>().sharedMesh = RBIUnXCityBuilder.Save(bulbs.Build("RBI Fairy Lights " + id));
                var r = l.AddComponent<MeshRenderer>();
                r.sharedMaterial = RBIUnXCityBuilder.Mat("RBI Fairy Lights", "RBI/UnX/Fairy Lights");
                r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                r.receiveShadows = false;
            }
            RBIUnXCityBuilder.Done(root, pairs + " cable(s)" + (_bulbs ? " with fairy lights" : "") + ".");
        }

        private static void Tube(RBIUnXCityBuilder.Builder b, Vector3 a, Vector3 c, float sag, float radius)
        {
            const int Sides = 5;
            int steps = Mathf.Clamp(Mathf.CeilToInt(Vector3.Distance(a, c) / 0.5f), 4, 64);
            int start = b.V.Count;
            for (int s = 0; s <= steps; s++)
            {
                float t = (float)s / steps;
                Vector3 p = CityRules.CablePoint(a, c, sag, t);
                Vector3 next = CityRules.CablePoint(a, c, sag, Mathf.Min(1f, t + 0.01f)) - CityRules.CablePoint(a, c, sag, Mathf.Max(0f, t - 0.01f));
                Vector3 fwd = next.normalized, side = Vector3.Cross(fwd, Vector3.up).normalized, up = Vector3.Cross(side, fwd);
                for (int k = 0; k < Sides; k++)
                {
                    float ang = k * Mathf.PI * 2f / Sides;
                    Vector3 n = side * Mathf.Cos(ang) + up * Mathf.Sin(ang);
                    b.V.Add(p + n * radius); b.N.Add(n); b.UV.Add(new Vector2(k / (float)Sides, t)); b.UV2.Add(Vector2.zero); b.C.Add(Color.white);
                }
            }
            for (int s = 0; s < steps; s++)
                for (int k = 0; k < Sides; k++)
                {
                    int i0 = start + s * Sides + k, i1 = start + s * Sides + (k + 1) % Sides;
                    int j0 = i0 + Sides, j1 = i1 + Sides;
                    b.T[0].AddRange(new[] { i0, j0, i1, i1, j0, j1 });
                }
        }

        private static void Bulbs(RBIUnXCityBuilder.Builder b, Vector3 a, Vector3 c, float sag, float spacing, bool mixed, int seed)
        {
            Color[] palette = { RBIUnXCityBuilder.Lamp, RBIUnXCityBuilder.Rose, RBIUnXCityBuilder.Neon, RBIUnXCityBuilder.Haze };
            float len = CityRules.CableLength(a, c, sag, 32);
            int n = CityRules.Bulbs(len, spacing);
            for (int i = 0; i < n; i++)
            {
                // Hang each bulb a little below the cable.
                Vector3 p = CityRules.CablePoint(a, c, sag, (i + 0.5f) / n) + Vector3.down * 0.05f;
                Color col = palette[CityRules.BulbColour(i, mixed)];
                float phase = CityRules.Hash(seed, i, 13);
                int start = b.V.Count;
                Vector2[] corners = { new Vector2(-1, -1), new Vector2(1, -1), new Vector2(1, 1), new Vector2(-1, 1) };
                for (int k = 0; k < 4; k++)
                {
                    b.V.Add(p); b.N.Add(Vector3.up); b.UV.Add(corners[k]); b.UV2.Add(new Vector2(phase, 0)); b.C.Add(col);
                }
                b.T[0].AddRange(new[] { start, start + 2, start + 1, start, start + 3, start + 2 });
            }
        }
    }
}
#endif
