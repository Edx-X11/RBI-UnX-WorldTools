// RBI UnX Room: editor menus, by Maddie/Matta (E_DX). MIT licence: see LICENSE.md in the package.
// Everything is also on the UnX Room page of the RBI Hub (EDX Assets > RBI Hub).
//   Create CRT TV / CRT Monitor        a chunky set showing the video player, with a power button
//   Create Screen Glow and Beam        the video lights the room; a dusty beam from the projector
//   Create Lava Lamp / Fish Tank       the warm and the teal light of the room
//   Create Segment Clock               a desk clock in Y2K plastic; Wrap Selected in a Clock Shell for EDX Live Weather
//   Create Boombox                     a tape deck everyone hears in step
//   Create Blinds for Selected Window  venetian blinds sized to the window
//   Make Selected ...                  Y2K Plastic colours, Rainy Window, Holo Panel UI
//   Set Up Night Room Lighting         the Rainy Tower bake guide in one click
#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using UdonSharpEditor;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using VRC.Udon;
using Object = UnityEngine.Object;
using RBI.Core;

namespace RBI.UnX
{
    public static class RBIUnXRoomBuilder
    {
        private const string Folder = "Assets/EDX Assets/UnX Room";
        private const string Gen = Folder + "/Generated";
        private const string Menu = "EDX Assets/UnX Room/";
        private const string VideoRT = "Packages/com.edx-x11.videorbi/Runtime/RenderTextures/VideoRBICRT.asset";

        // The Rainy Tower palette.
        public static readonly Color Night = Hex("#160c12"), Rose = Hex("#e7a3ad"), Haze = Hex("#3fa6a0"), Neon = Hex("#e0408f"),
            Sodium = Hex("#f29a3a"), Lamp = Hex("#f2c46a"), Concrete = Hex("#7a7672"), Brick = Hex("#8a4a32");

        private static Color Hex(string h) { Color c; ColorUtility.TryParseHtmlString(h, out c); return c; }

        private static void Folders() { if (!AssetDatabase.IsValidFolder(Gen)) AssetDatabase.CreateFolder(Folder, "Generated"); }

        private static Vector3 Here() { return SceneView.lastActiveSceneView != null ? SceneView.lastActiveSceneView.pivot : Vector3.zero; }

        private static Material Mat(string name, string shader, Action<Material> setup = null)
        {
            Folders();
            string path = Gen + "/" + name + ".mat";
            var m = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (m != null) return m;
            Shader s = Shader.Find(shader);
            if (s == null) { Debug.LogWarning("[RBI UnX] " + shader + " didn't compile: check the Console."); s = Shader.Find("Standard"); }
            m = new Material(s) { enableInstancing = true };
            if (setup != null) setup(m);
            AssetDatabase.CreateAsset(m, path);
            return m;
        }

        private static Material Plain(string name, Color c, float gloss = 0.4f, float metal = 0f)
        {
            return Mat(name, "Standard", m => { m.color = c; m.SetFloat("_Glossiness", gloss); m.SetFloat("_Metallic", metal); });
        }

        private static Material Plastic(string name, Color tint, float alpha)
        {
            return Mat("RBI Y2K Plastic " + name, "RBI/UnX/Y2K Plastic", m => m.SetColor("_Tint", new Color(tint.r, tint.g, tint.b, alpha)));
        }

        private static GameObject Box(Transform parent, string name, Vector3 pos, Vector3 size, Material m, bool collider = false)
        {
            var c = GameObject.CreatePrimitive(PrimitiveType.Cube);
            c.name = name;
            if (!collider) Object.DestroyImmediate(c.GetComponent<Collider>());
            c.transform.SetParent(parent, false);
            c.transform.localPosition = pos;
            c.transform.localScale = size;
            c.GetComponent<Renderer>().sharedMaterial = m;
            return c;
        }

        private static GameObject Root(string name)
        {
            var go = new GameObject(name);
            Undo.RegisterCreatedObjectUndo(go, name);
            go.transform.position = Here();
            return go;
        }

        private static void Done(GameObject go, string message)
        {
            EditorSceneManager.MarkSceneDirty(go.scene);
            Selection.activeGameObject = go;
            EditorGUIUtility.PingObject(go);
            Debug.Log("[RBI UnX] " + message);
        }

        private static Mesh Save(Mesh m)
        {
            Folders();
            string path = Gen + "/" + m.name + ".asset";
            var old = AssetDatabase.LoadAssetAtPath<Mesh>(path);
            if (old != null) { EditorUtility.CopySerialized(m, old); Object.DestroyImmediate(m); return old; }
            AssetDatabase.CreateAsset(m, path);
            return m;
        }

        // A quad bowed outwards like CRT glass, w x h, bulging 'bulge' at the middle.
        private static Mesh CurvedScreen(string name, float w, float h, float bulge)
        {
            const int N = 16;
            var v = new List<Vector3>(); var uv = new List<Vector2>(); var t = new List<int>();
            for (int y = 0; y <= N; y++)
                for (int x = 0; x <= N; x++)
                {
                    float u = x / (float)N, vv = y / (float)N;
                    float cx = u * 2 - 1, cy = vv * 2 - 1;
                    float z = -bulge * (1 - cx * cx * 0.6f) * (1 - cy * cy * 0.6f);
                    v.Add(new Vector3((u - 0.5f) * w, (vv - 0.5f) * h, z));
                    uv.Add(new Vector2(u, vv));
                }
            for (int y = 0; y < N; y++)
                for (int x = 0; x < N; x++)
                {
                    int i = y * (N + 1) + x;
                    t.AddRange(new[] { i, i + N + 1, i + 1, i + 1, i + N + 1, i + N + 2 });
                }
            var m = new Mesh { name = name };
            m.SetVertices(v); m.SetUVs(0, uv); m.SetTriangles(t, 0);
            m.RecalculateNormals(); m.RecalculateTangents(); m.RecalculateBounds();
            return m;
        }

        // A turned shape from a profile of (radius, height) points, around Y, origin at the bottom.
        private static Mesh Lathe(string name, Vector2[] profile, int sides, bool capTop)
        {
            var v = new List<Vector3>(); var uv = new List<Vector2>(); var t = new List<int>();
            for (int p = 0; p < profile.Length; p++)
                for (int s = 0; s <= sides; s++)
                {
                    float a = s / (float)sides * Mathf.PI * 2;
                    v.Add(new Vector3(Mathf.Cos(a) * profile[p].x, profile[p].y, Mathf.Sin(a) * profile[p].x));
                    uv.Add(new Vector2(s / (float)sides, p / (float)(profile.Length - 1)));
                }
            for (int p = 0; p < profile.Length - 1; p++)
                for (int s = 0; s < sides; s++)
                {
                    int i = p * (sides + 1) + s, j = i + sides + 1;
                    t.AddRange(new[] { i, j, i + 1, i + 1, j, j + 1 });
                }
            if (capTop)
            {
                int c = v.Count; var top = profile[profile.Length - 1];
                v.Add(new Vector3(0, top.y, 0)); uv.Add(new Vector2(0.5f, 1));
                int ring = (profile.Length - 1) * (sides + 1);
                for (int s = 0; s < sides; s++) t.AddRange(new[] { ring + s, c, ring + s + 1 });
            }
            var m = new Mesh { name = name };
            m.SetVertices(v); m.SetUVs(0, uv); m.SetTriangles(t, 0);
            m.RecalculateNormals(); m.RecalculateBounds();
            return m;
        }

        /// A box that tapers from a front face (fw × fh at z0) to a smaller back face (bw × bh at z1): a CRT's tube housing.
        /// All six faces wound outwards; normals from the faces.
        private static Mesh TaperBox(string name, float fw, float fh, float bw, float bh, float z0, float z1, float yc)
        {
            Vector3 F(float sx, float sy) { return new Vector3(sx * fw / 2, yc + sy * fh / 2, z0); }
            Vector3 B(float sx, float sy) { return new Vector3(sx * bw / 2, yc + sy * bh / 2, z1); }
            var quads = new[]
            {
                new[] { F(-1, -1), F(1, -1), F(1, 1), F(-1, 1) },        // front
                new[] { B(1, -1), B(-1, -1), B(-1, 1), B(1, 1) },        // back
                new[] { F(-1, 1), F(1, 1), B(1, 1), B(-1, 1) },          // top
                new[] { B(-1, -1), B(1, -1), F(1, -1), F(-1, -1) },      // bottom
                new[] { F(1, -1), B(1, -1), B(1, 1), F(1, 1) },          // right
                new[] { B(-1, -1), F(-1, -1), F(-1, 1), B(-1, 1) },      // left
            };
            Vector3 centre = new Vector3(0f, yc, (z0 + z1) * 0.5f);
            var v = new List<Vector3>(); var t = new List<int>(); var uv = new List<Vector2>();
            foreach (var q in quads)
            {
                int s0 = v.Count;
                v.AddRange(q); uv.AddRange(new[] { new Vector2(0, 0), new Vector2(1, 0), new Vector2(1, 1), new Vector2(0, 1) });
                Vector3 n = Vector3.Cross(q[1] - q[0], q[2] - q[0]);
                Vector3 outward = (q[0] + q[2]) * 0.5f - centre;
                // Unity draws the clockwise side: keep the winding whose face normal points away from the middle.
                if (Vector3.Dot(n, outward) > 0f) t.AddRange(new[] { s0, s0 + 1, s0 + 2, s0, s0 + 2, s0 + 3 });
                else t.AddRange(new[] { s0, s0 + 2, s0 + 1, s0, s0 + 3, s0 + 2 });
            }
            var m = new Mesh { name = name };
            m.SetVertices(v); m.SetUVs(0, uv); m.SetTriangles(t, 0);
            m.RecalculateNormals(); m.RecalculateBounds();
            Unwrapping.GenerateSecondaryUVSet(m);
            return m;
        }

        private static GameObject MeshObject(Transform parent, string name, Mesh mesh, Material mat)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            go.AddComponent<MeshRenderer>().sharedMaterial = mat;
            return go;
        }

        private static Texture VideoTexture() { return AssetDatabase.LoadAssetAtPath<Texture>(VideoRT); }

        private static T Find<T>() where T : Object { return Object.FindObjectOfType<T>(); }

        // ---------------------------------------------------------------- CRT sets

        private static Material CrtMaterial()
        {
            return Mat("RBI CRT Screen", "RBI/UnX/CRT Screen", m =>
            {
                Texture vt = VideoTexture();
                if (vt != null) { m.SetTexture("_MainTex", vt); m.SetFloat("_UseGlobal", 0f); }
            });
        }

        private static void Crt(string name, Vector3 body, Vector2 screen, float bulge, Material shell, string note)
        {
            EDXUIKit.WhenReady(name, new Type[] { typeof(RBICRTPower) }, () =>
            {
                var root = Root(name);
                Box(root.transform, "Body", new Vector3(0, body.y / 2, 0), body, shell, true);
                // The tube's housing tapers back from the cabinet, as on a real set.
                MeshObject(root.transform, "Back", Save(TaperBox("RBI CRT Housing " + body.x.ToString("0.00"), body.x * 0.92f, body.y * 0.88f, body.x * 0.5f, body.y * 0.48f,
                                                               body.z * 0.5f - 0.01f, body.z * 1.05f, body.y * 0.48f)), shell);
                Box(root.transform, "Bezel", new Vector3(0, body.y / 2 + 0.01f, -body.z / 2 - 0.005f), new Vector3(screen.x + 0.06f, screen.y + 0.06f, 0.012f), Plain("RBI CRT Bezel", Night * 1.6f, 0.3f));
                var scr = MeshObject(root.transform, "Screen", Save(CurvedScreen("RBI CRT Glass " + screen.x.ToString("0.00"), screen.x, screen.y, bulge)), CrtMaterial());
                scr.transform.localPosition = new Vector3(0, body.y / 2 + 0.01f, -body.z / 2 - 0.012f);
                scr.transform.localRotation = Quaternion.Euler(0, 180, 0);
                var btn = Box(root.transform, "Power", new Vector3(body.x * 0.4f, body.y * 0.08f, -body.z / 2 - 0.01f), new Vector3(0.03f, 0.02f, 0.02f), Plain("RBI CRT Button", Rose, 0.6f), true);
                var power = btn.AddUdonSharpComponent<RBICRTPower>();
                power.screens = new Renderer[] { scr.GetComponent<Renderer>() };
                power.glowLight = Find<RBIScreenGlow>() != null ? Find<RBIScreenGlow>().glowLight : null;
                EditorUtility.SetDirty(power);
                Done(root, name + " made. " + note + (VideoTexture() != null
                    ? " It shows VideoRBI's picture (VideoRBICRT)."
                    : " Set its picture on the RBI CRT Screen material (any render texture), or tick Use the video player for _Udon_VideoTex."));
            });
        }

        [MenuItem(Menu + "Create CRT TV", false, 10)]
        public static void CrtTv() { Crt("RBI CRT TV", new Vector3(0.62f, 0.5f, 0.5f), new Vector2(0.46f, 0.35f), 0.035f, Plastic("Smoke", Night * 2f, 0.9f), "Click the red button to switch it."); }

        [MenuItem(Menu + "Create CRT Monitor", false, 11)]
        public static void CrtMonitor() { Crt("RBI CRT Monitor", new Vector3(0.42f, 0.36f, 0.4f), new Vector2(0.31f, 0.24f), 0.02f, Plastic("Haze", Haze, 0.85f), "A see-through Haze plastic monitor, very Y2K."); }

        // ---------------------------------------------------------------- glow and beam

        [MenuItem(Menu + "Create Screen Glow and Projector Beam", false, 12)]
        public static void Glow()
        {
            EDXUIKit.WhenReady("screen glow", new Type[] { typeof(RBIScreenGlow) }, () =>
            {
                Folders();
                var root = Root("RBI Screen Glow");
                var light = new GameObject("Glow Light").AddComponent<Light>();
                light.transform.SetParent(root.transform, false);
                light.transform.localPosition = new Vector3(0, 0, -1.2f);
                light.type = LightType.Point; light.range = 8f; light.shadows = LightShadows.None;
                light.lightmapBakeType = LightmapBakeType.Realtime; light.color = Rose;
                string rtPath = Gen + "/RBI Screen Sample.renderTexture";
                var rt = AssetDatabase.LoadAssetAtPath<RenderTexture>(rtPath);
                if (rt == null)
                {
                    rt = new RenderTexture(16, 16, 0, RenderTextureFormat.ARGB32) { useMipMap = false, filterMode = FilterMode.Bilinear };
                    AssetDatabase.CreateAsset(rt, rtPath);
                }
                var g = root.AddUdonSharpComponent<RBIScreenGlow>();
                g.source = VideoTexture(); g.small = rt; g.glowLight = light;
                EditorUtility.SetDirty(g);
                // The beam: a cone from the lens (here) towards the wall 3 m away.
                var beam = new GameObject("Projector Beam");
                beam.transform.SetParent(root.transform, false);
                beam.transform.localPosition = new Vector3(0, 0.3f, 1.5f);
                beam.transform.localRotation = Quaternion.Euler(-90, 0, 0);
                var cone = Lathe("RBI Projector Cone", new[] { new Vector2(0.03f, 0f), new Vector2(0.9f, 3f) }, 24, false);
                var bm = MeshObject(beam.transform, "Cone", Save(cone), Mat("RBI Projector Beam", "RBI/UnX/Projector Beam"));
                bm.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                foreach (var p in Object.FindObjectsOfType<RBICRTPower>()) { Undo.RecordObject(p, "Glow"); if (p.glowLight == null) p.glowLight = light; EditorUtility.SetDirty(p); }
                Done(root, "Screen glow made: the video now lights the room (one realtime light, no shadows)."
                    + (g.source == null ? " Set its Source to your video's render texture." : "")
                    + " Point the Projector Beam from your projector to the screen, and scale it to fit.");
            });
        }

        // ---------------------------------------------------------------- lava lamp

        [MenuItem(Menu + "Create Lava Lamp", false, 13)]
        public static void LavaLamp()
        {
            EDXUIKit.WhenReady("the lava lamp", new Type[] { typeof(RBILavaLamp) }, () =>
            {
                var root = Root("RBI Lava Lamp");
                Material metal = Plain("RBI Lamp Metal", Hex("#b8b0a8"), 0.75f, 0.9f);
                MeshObject(root.transform, "Base", Save(Lathe("RBI Lava Base", new[] { new Vector2(0.075f, 0), new Vector2(0.075f, 0.01f), new Vector2(0.045f, 0.12f), new Vector2(0.04f, 0.13f) }, 32, true)), metal);
                float bottleR = 0.045f, bottleH = 0.22f;
                var bottle = MeshObject(root.transform, "Bottle", Save(Lathe("RBI Lava Bottle", new[] { new Vector2(0.032f, 0), new Vector2(bottleR, bottleH * 0.35f), new Vector2(0.03f, bottleH) }, 32, true)),
                    Mat("RBI Lava Lamp", "RBI/UnX/Lava Lamp", m => { m.SetFloat("_Radius", bottleR); m.SetFloat("_Height", bottleH); }));
                bottle.transform.localPosition = new Vector3(0, 0.13f, 0);
                var cap = MeshObject(root.transform, "Cap", Save(Lathe("RBI Lava Cap", new[] { new Vector2(0.03f, 0), new Vector2(0.02f, 0.05f) }, 32, true)), metal);
                cap.transform.localPosition = new Vector3(0, 0.13f + bottleH, 0);
                var bulb = new GameObject("Bulb").AddComponent<Light>();
                bulb.transform.SetParent(root.transform, false);
                bulb.transform.localPosition = new Vector3(0, 0.2f, 0);
                bulb.type = LightType.Point; bulb.range = 2.5f; bulb.color = Neon; bulb.shadows = LightShadows.None;
                bulb.lightmapBakeType = LightmapBakeType.Mixed;
                var col = root.AddComponent<CapsuleCollider>();
                col.center = new Vector3(0, 0.2f, 0); col.height = 0.4f; col.radius = 0.08f;
                var lamp = root.AddUdonSharpComponent<RBILavaLamp>();
                lamp.bottle = bottle.GetComponent<Renderer>(); lamp.bulb = bulb;
                EditorUtility.SetDirty(lamp);
                Done(root, "Lava lamp made: click it to switch; the wax takes a couple of minutes to warm up, the same for everyone.");
            });
        }

        // ---------------------------------------------------------------- fish tank

        [MenuItem(Menu + "Create Fish Tank", false, 14)]
        public static void FishTank()
        {
            var root = Root("RBI Fish Tank");
            float w = 0.6f, h = 0.35f, d = 0.3f;
            Material water = Mat("RBI Fish Tank", "RBI/UnX/Fish Tank", m => m.SetFloat("_Depth", d / w));
            var front = Box(root.transform, "Water (front)", new Vector3(0, h / 2 + 0.04f, -d / 2), new Vector3(w, h, 0.002f), water);
            var side = Box(root.transform, "Water (side)", new Vector3(w / 2, h / 2 + 0.04f, 0), new Vector3(0.002f, h, d), water);
            // Water on the other end too, so the tank looks filled from either side (only the back is solid).
            var side2 = Box(root.transform, "Water (other side)", new Vector3(-w / 2, h / 2 + 0.04f, 0), new Vector3(0.002f, h, d), water);
            Box(root.transform, "Lid", new Vector3(0, h + 0.05f, 0), new Vector3(w + 0.02f, 0.03f, d + 0.02f), Plain("RBI Tank Trim", Night * 1.5f, 0.6f));
            Box(root.transform, "Stand", new Vector3(0, 0.02f, 0), new Vector3(w + 0.02f, 0.04f, d + 0.02f), Plain("RBI Tank Trim", Night * 1.5f, 0.6f), true);
            Box(root.transform, "Back", new Vector3(0, h / 2 + 0.04f, d / 2), new Vector3(w, h, 0.004f), Plain("RBI Tank Back", Haze * 0.3f, 0.2f));
            // A black aluminium frame on every edge and a bed of gravel, so it reads as a glass tank from any side.
            Material trim = Plain("RBI Tank Trim", Night * 1.5f, 0.6f, 0.4f);
            foreach (float sx in new[] { -1f, 1f }) foreach (float sz in new[] { -1f, 1f })
                Box(root.transform, "Frame Post", new Vector3(sx * w / 2, h / 2 + 0.04f, sz * d / 2), new Vector3(0.012f, h, 0.012f), trim);
            foreach (float sz in new[] { -1f, 1f }) Box(root.transform, "Frame Rail", new Vector3(0, 0.045f, sz * d / 2), new Vector3(w, 0.012f, 0.012f), trim);
            foreach (float sx in new[] { -1f, 1f }) Box(root.transform, "Frame Rail", new Vector3(sx * w / 2, 0.045f, 0), new Vector3(0.012f, 0.012f, d), trim);
            Box(root.transform, "Gravel", new Vector3(0, 0.055f, 0), new Vector3(w - 0.01f, 0.03f, d - 0.01f), Plain("RBI Tank Gravel", new Color(0.62f, 0.55f, 0.46f), 0.15f));
            var light = new GameObject("Tank Glow").AddComponent<Light>();
            light.transform.SetParent(root.transform, false);
            light.transform.localPosition = new Vector3(0, h * 0.6f, -d);
            light.type = LightType.Point; light.range = 2.2f; light.color = Haze; light.intensity = 0.8f; light.shadows = LightShadows.None;
            light.lightmapBakeType = LightmapBakeType.Baked;
            foreach (var g in new[] { front, side, side2 }) g.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            Done(root, "Fish tank made: teal glow, caustics, bubbles and fish, all in the shader. Bake the light for the glow on the walls.");
        }

        // ---------------------------------------------------------------- clocks

        private static Material SegmentMaterial(bool lcd, Color colour)
        {
            string name = lcd ? "RBI Segment LCD" : "RBI Segment LED " + ColorUtility.ToHtmlStringRGB(colour);
            return Mat(name, "RBI/UnX/Segment Display", m =>
            {
                m.SetFloat("_LCD", lcd ? 1f : 0f);
                if (lcd) { m.SetColor("_On", new Color(0.06f, 0.07f, 0.06f)); m.SetColor("_Off", new Color(0.36f, 0.42f, 0.36f)); m.SetColor("_Back", new Color(0.55f, 0.66f, 0.55f)); }
                else { m.SetColor("_On", colour * 2.6f); m.SetColor("_Off", colour * 0.12f); m.SetColor("_Back", Night * 0.6f); }
            });
        }

        [MenuItem(Menu + "Create Segment Clock", false, 15)]
        public static void SegmentClock()
        {
            EDXUIKit.WhenReady("the clock", new Type[] { typeof(RBISegmentClock) }, () =>
            {
                var root = Root("RBI Segment Clock");
                Box(root.transform, "Shell", new Vector3(0, 0.05f, 0), new Vector3(0.2f, 0.1f, 0.08f), Plastic("Rose", Rose, 0.55f), true);
                Box(root.transform, "Inner", new Vector3(0, 0.05f, 0.005f), new Vector3(0.18f, 0.08f, 0.06f), Plain("RBI Clock Inner", Night, 0.2f));
                var face = GameObject.CreatePrimitive(PrimitiveType.Quad);
                Object.DestroyImmediate(face.GetComponent<Collider>());
                face.name = "Display";
                face.transform.SetParent(root.transform, false);
                face.transform.localPosition = new Vector3(0, 0.05f, -0.041f);
                face.transform.localScale = new Vector3(0.16f, 0.06f, 1);
                face.GetComponent<Renderer>().sharedMaterial = SegmentMaterial(false, Rose);
                var light = new GameObject("Backlight").AddComponent<Light>();
                light.transform.SetParent(root.transform, false);
                light.transform.localPosition = new Vector3(0, 0.05f, -0.12f);
                light.type = LightType.Point; light.range = 0.8f; light.intensity = 0.4f; light.color = Rose; light.shadows = LightShadows.None;
                light.lightmapBakeType = LightmapBakeType.Baked;
                var clock = root.AddUdonSharpComponent<RBISegmentClock>();
                clock.display = face.GetComponent<Renderer>();
                clock.daylight = Find<RBI.Atmos.RBIDaylight>();
                clock.weather = Find<RBI.Atmos.RBIWeather>();
                EditorUtility.SetDirty(clock);
                Done(root, "Clock made in Rose plastic." + (clock.daylight != null ? " It follows RBI Daylight, so it agrees with the sky." : " It shows each player's own time.")
                    + " Swap the display to the LCD look on its material, or Rose/Haze/Neon LEDs.");
            });
        }

        [MenuItem(Menu + "Wrap Selected in a Clock Shell (EDX Live Weather)", false, 16)]
        public static void ClockShell()
        {
            var sel = Selection.activeGameObject;
            if (sel == null) { EditorUtility.DisplayDialog("RBI UnX", "Select the EDX Live Weather display (or anything) to wrap first.", "OK"); return; }
            var rs = sel.GetComponentsInChildren<Renderer>();
            Bounds b = rs.Length > 0 ? rs[0].bounds : new Bounds(sel.transform.position, Vector3.one * 0.2f);
            foreach (var r in rs) b.Encapsulate(r.bounds);
            var root = new GameObject("RBI Clock Shell (" + sel.name + ")");
            Undo.RegisterCreatedObjectUndo(root, "Clock shell");
            root.transform.position = b.center;
            Vector3 s = b.size + new Vector3(0.04f, 0.04f, 0.04f);
            Material shell = Plastic("Haze", Haze, 0.5f);
            float t = 0.008f;
            Box(root.transform, "Top", new Vector3(0, s.y / 2, 0), new Vector3(s.x, t, s.z), shell);
            Box(root.transform, "Bottom", new Vector3(0, -s.y / 2, 0), new Vector3(s.x, t, s.z), shell, true);
            Box(root.transform, "Left", new Vector3(-s.x / 2, 0, 0), new Vector3(t, s.y, s.z), shell);
            Box(root.transform, "Right", new Vector3(s.x / 2, 0, 0), new Vector3(t, s.y, s.z), shell);
            Box(root.transform, "Back", new Vector3(0, 0, s.z / 2), new Vector3(s.x, s.y, t), shell);
            var light = new GameObject("Warm Backlight").AddComponent<Light>();
            light.transform.SetParent(root.transform, false);
            light.transform.localPosition = new Vector3(0, 0, -s.z);
            light.type = LightType.Point; light.range = Mathf.Max(0.6f, s.magnitude * 2f); light.intensity = 0.5f; light.color = Lamp; light.shadows = LightShadows.None;
            light.lightmapBakeType = LightmapBakeType.Baked;
            Done(root, "Clock shell made round " + sel.name + " in Haze plastic with a warm backlight. Change its colour with Make Selected > Y2K Plastic.");
        }

        // ---------------------------------------------------------------- boombox

        [MenuItem(Menu + "Create Boombox", false, 17)]
        public static void Boombox()
        {
            EDXUIKit.WhenReady("the boombox", new Type[] { typeof(RBIBoombox) }, () =>
            {
                var root = Root("RBI Boombox");
                Material body = Plastic("Smoke", Night * 2f, 0.92f);
                Box(root.transform, "Body", new Vector3(0, 0.12f, 0), new Vector3(0.5f, 0.24f, 0.13f), body, true);
                Material cone = Plain("RBI Speaker", Night * 0.8f, 0.2f);
                foreach (float x in new[] { -0.16f, 0.16f })
                {
                    // A turned speaker: a rim, the cone dishing inwards and a dust cap (traced outside-right, so it faces out).
                    var sp = MeshObject(root.transform, "Speaker", Save(Lathe("RBI Boombox Speaker", new[] {
                        new Vector2(0.07f, -0.004f), new Vector2(0.07f, 0.006f), new Vector2(0.06f, 0.008f), new Vector2(0.05f, 0.002f),
                        new Vector2(0.02f, -0.01f), new Vector2(0.018f, 0.004f), new Vector2(0.001f, 0.008f) }, 24, false)), cone);
                    sp.transform.localPosition = new Vector3(x, 0.11f, -0.066f);
                    sp.transform.localRotation = Quaternion.Euler(-90, 0, 0);
                }
                Material chrome = Plain("RBI Lamp Metal", Hex("#b8b0a8"), 0.75f, 0.9f);
                Box(root.transform, "Handle", new Vector3(0, 0.29f, 0), new Vector3(0.36f, 0.02f, 0.03f), chrome);
                foreach (float x in new[] { -0.17f, 0.17f }) Box(root.transform, "Handle Post", new Vector3(x, 0.265f, 0), new Vector3(0.02f, 0.05f, 0.025f), chrome);
                var lcd = GameObject.CreatePrimitive(PrimitiveType.Quad);
                Object.DestroyImmediate(lcd.GetComponent<Collider>());
                lcd.name = "Display"; lcd.transform.SetParent(root.transform, false);
                lcd.transform.localPosition = new Vector3(0, 0.19f, -0.066f);
                lcd.transform.localScale = new Vector3(0.1f, 0.035f, 1f);
                lcd.GetComponent<Renderer>().sharedMaterial = SegmentMaterial(false, Haze);
                var audio = root.AddComponent<AudioSource>();
                audio.spatialBlend = 1f; audio.rolloffMode = AudioRolloffMode.Linear; audio.maxDistance = 12f; audio.playOnAwake = false;
                var bb = root.AddUdonSharpComponent<RBIBoombox>();
                bb.speaker = audio; bb.display = lcd.GetComponent<Renderer>(); bb.tracks = new AudioClip[0];
                var canvas = EDXUIKit.Canvas(root.scene, "Buttons", 480, 70, 0.0009f);
                canvas.transform.SetParent(root.transform, false);
                canvas.transform.localPosition = new Vector3(0, 0.235f, -0.02f);
                canvas.transform.localRotation = Quaternion.Euler(70, 0, 0);
                UdonBehaviour ub = UdonSharpEditorUtility.GetBackingUdonBehaviour(bb);
                string[] labels = { "<<", "Play", ">>", "-", "+" };
                string[] events = { "_Back", "_PlayPause", "_Next", "_Quieter", "_Louder" };
                for (int i = 0; i < labels.Length; i++)
                {
                    Text t; Image im;
                    EDXUIKit.Btn(canvas, events[i], i * 96, 0, 90, 70, labels[i], 28, ub, events[i], out t, out im);
                }
                EditorUtility.SetDirty(bb);
                Done(root, "Boombox made: add your songs to its Tracks (audio you have the rights to). Everyone hears the same song at the same moment.");
            });
        }

        // ---------------------------------------------------------------- blinds

        [MenuItem(Menu + "Create Blinds for Selected Window", false, 18)]
        public static void Blinds()
        {
            EDXUIKit.WhenReady("blinds", new Type[] { typeof(RBIBlinds) }, () =>
            {
                var sel = Selection.activeTransform;
                Vector3 size = sel != null ? new Vector3(Mathf.Abs(sel.lossyScale.x), Mathf.Abs(sel.lossyScale.y), 0f) : new Vector3(1.2f, 1.4f, 0);
                var root = Root("RBI Blinds");
                if (sel != null) { root.transform.position = sel.position + sel.up * size.y / 2 - sel.forward * 0.05f; root.transform.rotation = sel.rotation; }
                var drop = new GameObject("Drop").transform;
                drop.SetParent(root.transform, false);
                Material slat = Plain("RBI Blind Slat", Hex("#e8e1d6"), 0.35f);
                int n = Mathf.Max(4, Mathf.RoundToInt(size.y / 0.045f));
                var slats = new List<Transform>();
                for (int i = 0; i < n; i++)
                {
                    var pivot = new GameObject("Slat " + i).transform;
                    pivot.SetParent(drop, false);
                    pivot.localPosition = new Vector3(0, -(i + 0.5f) * size.y / n, 0);
                    Box(pivot, "Blade", Vector3.zero, new Vector3(size.x, 0.004f, 0.045f), slat);
                    slats.Add(pivot);
                }
                Box(root.transform, "Headrail", new Vector3(0, 0.02f, 0), new Vector3(size.x + 0.02f, 0.04f, 0.05f), slat, true);
                var bl = root.AddUdonSharpComponent<RBIBlinds>();
                bl.slats = slats.ToArray(); bl.drop = drop;
                var lights = new List<Material>();
                foreach (var r in Object.FindObjectsOfType<Renderer>())
                    if (r.sharedMaterial != null && r.sharedMaterial.shader.name == "RBI/Atmos/Window Light" && !lights.Contains(r.sharedMaterial)) lights.Add(r.sharedMaterial);
                bl.windowLights = lights.ToArray();
                EditorUtility.SetDirty(bl);
                Done(root, "Blinds made with " + n + " slats: click the headrail to tilt them. Call _UpDown from a button to pull them up."
                    + (lights.Count > 0 ? " Your Window Light dims as they close." : ""));
            });
        }

        // ---------------------------------------------------------------- materials for selected things

        private static void Apply(Material m)
        {
            int n = 0;
            foreach (GameObject go in Selection.gameObjects)
                foreach (Renderer r in go.GetComponentsInChildren<Renderer>())
                {
                    Undo.RecordObject(r, "Material");
                    var mats = r.sharedMaterials;
                    for (int i = 0; i < mats.Length; i++) mats[i] = m;
                    r.sharedMaterials = mats;
                    n++;
                }
            Debug.Log("[RBI UnX] " + m.name + " on " + n + " renderer(s).");
        }

        [MenuItem(Menu + "Make Selected/Y2K Plastic Rose", false, 30)] private static void P1() { Apply(Plastic("Rose", Rose, 0.45f)); }
        [MenuItem(Menu + "Make Selected/Y2K Plastic Haze", false, 31)] private static void P2() { Apply(Plastic("Haze", Haze, 0.45f)); }
        [MenuItem(Menu + "Make Selected/Y2K Plastic Neon", false, 32)] private static void P3() { Apply(Plastic("Neon", Neon, 0.5f)); }
        [MenuItem(Menu + "Make Selected/Y2K Plastic Lime", false, 33)] private static void P4() { Apply(Plastic("Lime", Hex("#b7e35a"), 0.45f)); }
        [MenuItem(Menu + "Make Selected/Y2K Plastic Grape", false, 34)] private static void P5() { Apply(Plastic("Grape", Hex("#7b4bb8"), 0.5f)); }
        [MenuItem(Menu + "Make Selected/Y2K Plastic Clear", false, 35)] private static void P6() { Apply(Plastic("Clear", Color.white, 0.12f)); }
        [MenuItem(Menu + "Make Selected/Y2K Plastic Smoke", false, 36)] private static void P7() { Apply(Plastic("Smoke", Night * 2f, 0.85f)); }
        [MenuItem(Menu + "Make Selected/Rainy Window (Quest)", false, 40)] private static void W1() { Apply(Mat("RBI Rainy Window", "RBI/UnX/Rainy Window")); }
        [MenuItem(Menu + "Make Selected/Rainy Window (Refraction, PC)", false, 41)] private static void W2() { Apply(Mat("RBI Rainy Window Refraction", "RBI/UnX/Rainy Window (Refraction)")); }

        [MenuItem(Menu + "Make Selected/Holo Panel UI", false, 42)]
        private static void Holo()
        {
            Material m = Mat("RBI Holo Panel", "RBI/UnX/Holo Panel");
            int n = 0;
            foreach (GameObject go in Selection.gameObjects)
                foreach (Image img in go.GetComponentsInChildren<Image>(true))
                {
                    Undo.RecordObject(img, "Holo panel");
                    img.material = m;
                    n++;
                }
            Debug.Log("[RBI UnX] Holo Panel on " + n + " UI image(s). Text stays as it was, crisp on top.");
        }

        // ---------------------------------------------------------------- the bake guide in one click

        [MenuItem(Menu + "Set Up Night Room Lighting", false, 50)]
        public static void NightLighting()
        {
            if (!EditorUtility.DisplayDialog("RBI UnX: night room lighting",
                "This sets the scene up the Rainy Tower way:\n\n• Ambient light from a colour: Night #160c12, so unlit corners fall into deep plum shadow\n"
                + "• Lightmap compression off (no green/purple banding in the dark)\n• Indirect bounces 3, lightmap resolution 30\n"
                + "• A box-projected reflection probe round the selected room (or 7 x 3 x 5 m where you're looking)\n"
                + "• Light probes filling the room (with RBI World Tools)\n\nYou can undo the probe objects; lighting settings can be changed back in the Lighting window.", "Set it up", "Cancel")) return;
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight = Night;
            try
            {
                var ls = Lightmapping.lightingSettings;
                ls.lightmapCompression = LightmapCompression.None;
                ls.maxBounces = 3;
                ls.lightmapResolution = 30;
                EditorUtility.SetDirty(ls);
            }
            catch { Debug.LogWarning("[RBI UnX] This scene has no Lighting Settings asset: in Window > Rendering > Lighting press New, then run this again for the bake settings."); }

            Bounds room = new Bounds(Here() + Vector3.up * 1.5f, new Vector3(7, 3, 5));
            if (Selection.activeGameObject != null)
            {
                var rs = Selection.activeGameObject.GetComponentsInChildren<Renderer>();
                if (rs.Length > 0) { room = rs[0].bounds; foreach (var r in rs) room.Encapsulate(r.bounds); }
            }
            var probe = new GameObject("RBI Room Reflection Probe");
            Undo.RegisterCreatedObjectUndo(probe, "Reflection probe");
            probe.transform.position = room.center;
            var rp = probe.AddComponent<ReflectionProbe>();
            rp.mode = UnityEngine.Rendering.ReflectionProbeMode.Baked;
            rp.boxProjection = true; rp.size = room.size; rp.resolution = 256;
            if (Type.GetType("RBI.WorldTools.RBILightProbeGrid, Assembly-CSharp-Editor") != null || HasMenu("EDX Assets/World Tools/Light Probe Grid"))
                EditorApplication.ExecuteMenuItem("EDX Assets/World Tools/Light Probe Grid");
            EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
            Debug.Log("[RBI UnX] Night room lighting set up. Mark the room's walls, floor and furniture Static (Contribute GI), give emissive props (fairy lights, tank, lava lamp) Baked emission, then bake.");
        }

        private static bool HasMenu(string path)
        {
            foreach (var m in TypeCache.GetMethodsWithAttribute<MenuItem>())
                foreach (MenuItem a in m.GetCustomAttributes(typeof(MenuItem), false)) if (a.menuItem == path) return true;
            return false;
        }

        [MenuItem(Menu + "Help and Source (GitHub)", false, 90)]
        private static void Help() { Application.OpenURL("https://github.com/Edx-X11/RBI-UnX-WorldTools/wiki/UnX-Room"); }
    }
}
#endif
