// RBI Harborlight Loft: editor tools, by Maddie/Matta (E_DX). MIT licence: see LICENSE.md in the package.
// Rebuilds Harborlight Loft's harbour from scratch, with the same layout as the world. Everything is also on the
// Harborlight Loft page of the RBI Hub (EDX Assets > RBI Hub).
//   Build Harborlight Loft          every part below under one "Harborlight Loft" object, in the world's layout
//   Harbour Water                   the sea round the harbour
//   Harbour Pier                    slate deck under the lobby and the two suites, walkways, coping, piles, amber bollards
//   Quay and Promenade              quay wall, promenade with railing, streetlights and trees, the road and its kerbs
//   Quay Steps                      two stone stairs from the pier walkways up to the promenade
//   Coastline                       one landscape: the headlands with the road and rail tunnels, the far shore, both islands, skerries
//   Lighthouse                      banded lighthouse with turning beams and the keeper's cottage, on its island
//   DJ Island Causeway              a timber causeway from the lobby deck to the DJ island's landing stage
//   Railway Bridge                  UnX City's cantilever bridge, placed north to south into the right headland
// North is world -z (out to sea), the city is +z, map-left is +x. The water is at y -0.14, like Harborlight's.
#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using UdonSharpEditor;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using Object = UnityEngine.Object;
using B = RBI.UnXCity.RBIUnXCityBuilder;
using R = RBI.UnXCity.RBIUnXRailway;

namespace RBI.Harborlight
{
    public static class RBIHarborlightBuilder
    {
        public const string Folder = "Assets/EDX Assets/Harborlight Loft";
        public const string Gen = Folder + "/Generated";
        public const string Menu = "EDX Assets/Harborlight Loft/";
        public const string RootName = "Harborlight Loft";

        // The layout, from Harborlight Loft's scene.
        public const float WaterY = -0.14f, DeckTop = -0.05f, LandY = 1.6f;
        public const float QuayZ = 9f, PromenadeZ1 = 14f, RoadZ1 = 22f, FarPavementZ1 = 26f, LandZ1 = 60f;
        public const float RoadX0 = -44f, RoadX1 = 94f;                // the road runs into a tunnel in each headland
        public const float PierLip = 1.6f, WalkWidth = 3f;
        // Pavilions: x and z centre, half sizes. The lobby, the Media Lounge, the Bedroom, the spawn foyer.
        public static readonly Vector4[] Pavilions =
        {
            new Vector4(0f, 0f, 3.6f, 4.1f), new Vector4(-35f, 0f, 3.6f, 4.1f), new Vector4(35f, 0f, 3.6f, 4.1f), new Vector4(15.6f, -15.6f, 2.6f, 2.6f),
        };
        public static readonly Vector3 LighthouseIsland = new Vector3(36f, 0f, -78f), DJIsland = new Vector3(0f, 0f, -48f);
        // The bridge runs north to south from the far shore into the right headland's promontory. It is 222 m end to end.
        public static readonly Vector3 BridgeCentre = new Vector3(-68f, 0f, -150f);
        public const float BridgeHalf = 111f, RailY = 14.45f, RailPortalTop = RailY + 12f, RoadY = LandY - 0.12f + 0.45f, RoadPortalTop = RoadY + 12f;
        public static readonly float[] StepsX = { -17.5f, 17.5f };

        // Harborlight's colours.
        public static readonly Color Slate = new Color(0.15f, 0.155f, 0.165f), SlateLight = new Color(0.32f, 0.33f, 0.34f),
            Charcoal = new Color(0.07f, 0.07f, 0.075f), Amber = new Color(1f, 0.72f, 0.42f), Timber = new Color(0.22f, 0.15f, 0.1f),
            Stone = new Color(0.42f, 0.4f, 0.37f), Paving = new Color(0.36f, 0.35f, 0.34f), Asphalt = new Color(0.09f, 0.09f, 0.1f),
            RockGrey = new Color(0.27f, 0.25f, 0.24f), Grass = new Color(0.2f, 0.27f, 0.17f), Heather = new Color(0.33f, 0.24f, 0.3f),
            Sea = new Color(0.06f, 0.1f, 0.14f), LeafGreen = new Color(0.13f, 0.22f, 0.12f), Bark = new Color(0.17f, 0.12f, 0.09f);

        // ------------------------------------------------------------ helpers

        public static void Folders()
        {
            if (!AssetDatabase.IsValidFolder(Gen)) AssetDatabase.CreateFolder(Folder, "Generated");
        }

        public static Material Mat(string name, string shader, Action<Material> setup = null)
        {
            Folders();
            string path = Gen + "/" + name + ".mat";
            var m = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (m != null) return m;
            Shader s = Shader.Find(shader);
            if (s == null) { Debug.LogWarning("[RBI Harborlight Loft] " + shader + " isn't available: check the Console."); s = Shader.Find("Standard"); }
            m = new Material(s) { enableInstancing = true };
            if (setup != null) setup(m);
            AssetDatabase.CreateAsset(m, path);
            return m;
        }

        public static Material Plain(string name, Color c, float gloss = 0.3f, float metal = 0f)
        {
            return Mat("HL " + name, "Standard", m => { m.color = c; m.SetFloat("_Glossiness", gloss); m.SetFloat("_Metallic", metal); });
        }

        /// RBI Weathered's aged surface when it's installed, plain Standard otherwise.
        public static Material Aged(string name, Color c, float age)
        {
            if (Shader.Find("RBI/Weathered/Aged Surface") != null)
                return Mat("HL " + name + " (Weathered)", "RBI/Weathered/Aged Surface", m =>
                {
                    m.SetColor("_PaintColour", c); m.SetColor("_BaseColour", c * 0.7f);
                    m.SetFloat("_BaseMetal", 0f); m.SetFloat("_Chips", 0.25f); m.SetFloat("_Age", age); m.SetFloat("_PaintGloss", 0.2f);
                });
            return Plain(name, c, 0.15f);
        }

        public static Material Glow(string name, Color c, float hdr)
        {
            return Mat("HL Glow " + name, "RBI/UnX/City Glow", m => m.SetColor("_Color", new Color(c.r * hdr, c.g * hdr, c.b * hdr, 1)));
        }

        public static Mesh Save(Mesh m)
        {
            Folders();
            string path = Gen + "/" + m.name + ".asset";
            var old = AssetDatabase.LoadAssetAtPath<Mesh>(path);
            if (old != null) { EditorUtility.CopySerialized(m, old); Object.DestroyImmediate(m); return old; }
            AssetDatabase.CreateAsset(m, path);
            return m;
        }

        /// The "Harborlight Loft" root in the open scene, made if it isn't there.
        public static Transform Root()
        {
            var go = GameObject.Find(RootName);
            if (go == null)
            {
                go = new GameObject(RootName);
                Undo.RegisterCreatedObjectUndo(go, RootName);
            }
            return go.transform;
        }

        /// A part under the root, replaced if it was built before, so each builder can be run again.
        public static GameObject Part(string name, params string[] oldNames)
        {
            Transform root = Root();
            foreach (string o in oldNames) { Transform t = root.Find(o); if (t != null) Undo.DestroyObjectImmediate(t.gameObject); }
            Transform old = root.Find(name);
            if (old != null) Undo.DestroyObjectImmediate(old.gameObject);
            var go = new GameObject(name);
            Undo.RegisterCreatedObjectUndo(go, name);
            go.transform.SetParent(root, false);
            return go;
        }

        public static GameObject Emit(Transform parent, string name, B.Builder b, string meshName, Material[] mats, bool walkable, bool shadows = true)
        {
            var go = B.Child(parent, name, Vector3.zero);
            Mesh mesh = Save(b.Build(meshName));
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            var r = go.AddComponent<MeshRenderer>();
            r.sharedMaterials = mats;
            if (!shadows) r.shadowCastingMode = ShadowCastingMode.Off;
            if (walkable) go.AddComponent<MeshCollider>().sharedMesh = mesh;
            GameObjectUtility.SetStaticEditorFlags(go, StaticEditorFlags.BatchingStatic | StaticEditorFlags.ContributeGI |
                                                       StaticEditorFlags.OccluderStatic | StaticEditorFlags.OccludeeStatic | StaticEditorFlags.ReflectionProbeStatic);
            return go;
        }

        static void Done(GameObject go, string message)
        {
            EditorSceneManager.MarkSceneDirty(go.scene);
            Selection.activeGameObject = go;
            Debug.Log("[RBI Harborlight Loft] " + message);
        }

        /// A lumpy rock mass (flat-shaded, low-poly), standing on y = base. Faces that look up become grass.
        public static void Rock(B.Builder b, int rockSub, int grassSub, Vector3 c, Vector3 radii, int seed, int res = 14, float grassAbove = 0.55f, bool closeBase = false)
        {
            int us = res * 2, vs = res;
            var p = new Vector3[us + 1, vs + 1];
            var rnd = new System.Random(seed);
            float ph1 = (float)rnd.NextDouble() * 6.28f, ph2 = (float)rnd.NextDouble() * 6.28f, ph3 = (float)rnd.NextDouble() * 6.28f;
            for (int i = 0; i <= us; i++)
                for (int j = 0; j <= vs; j++)
                {
                    float u = i * Mathf.PI * 2f / us, v = j * Mathf.PI * 0.5f / vs;   // a dome: the bottom half is under the ground
                    float n = 1f + 0.16f * Mathf.Sin(u * 3f + ph1) * Mathf.Cos(v * 4f + ph2) + 0.09f * Mathf.Sin(u * 7f + ph3 + v * 5f)
                              + 0.05f * Mathf.Sin(u * 13f + ph2 * 2f);
                    if (j == vs) n = 1f;
                    float cu = i == us ? 1f : Mathf.Cos(u), su = i == us ? 0f : Mathf.Sin(u);
                    p[i, j] = c + new Vector3(cu * Mathf.Cos(v) * radii.x * n, Mathf.Sin(v) * radii.y * n, su * Mathf.Cos(v) * radii.z * n);
                }
            for (int i = 0; i < us; i++)
                for (int j = 0; j < vs; j++)
                {
                    Vector3 a = p[i, j], bb = p[i + 1, j], cc = p[i + 1, j + 1], d = p[i, j + 1];
                    Vector3 n = Vector3.Cross(bb - a, d - a);
                    if (n.sqrMagnitude < 1e-8f) n = Vector3.Cross(cc - bb, d - bb);
                    n.Normalize();
                    if (Vector3.Dot(n, ((a + cc) * 0.5f) - c) < 0) n = -n;
                    bool grass = grassSub >= 0 && n.y > 0.7f && (a.y + cc.y) * 0.5f > c.y + radii.y * grassAbove;
                    b.Poly4(grass ? grassSub : rockSub, a, bb, cc, d, n);
                }
            if (!closeBase) return;
            var ring = new Vector3[us + 1];
            for (int i = 0; i <= us; i++) ring[i] = p[i, 0];
            b.Fan(rockSub, c, ring, Vector3.down);
        }

        // ------------------------------------------------------------ build everything

        [MenuItem(Menu + "Build Harborlight Loft", false, 0)]
        public static void BuildAll()
        {
            if (!EditorUtility.DisplayDialog("Build Harborlight Loft",
                "Builds the harbour round the origin of the open scene: water, pier, quay and promenade, steps, the coastline with its " +
                "islands, the lighthouse, the DJ island causeway and the railway bridge. Parts you built before are rebuilt. Undo works as normal.", "Build", "Cancel")) return;
            Undo.SetCurrentGroupName("Build Harborlight Loft");
            int group = Undo.GetCurrentGroup();
            Water(); Pier(); Promenade(); Steps(); Coastline(); Lighthouse(); DJIslandAndCauseway(); Railway();
            Undo.CollapseUndoOperations(group);
            if (Shader.Find("RBI/Weathered/Aged Surface") == null)
                Debug.Log("[RBI Harborlight Loft] Install RBI Weathered for aged stone and timber; plain materials are used for now.");
            Done(Root().gameObject, "Built the harbour. Next: add RBI Atmos's daylight and sky (EDX Assets > Atmos) for Harborlight's dusk, " +
                                    "then bake the lighting. The loft building comes in a later version of this package.");
        }

        // ------------------------------------------------------------ water

        [MenuItem(Menu + "Harbour Water", false, 20)]
        public static void Water()
        {
            var part = Part("Harbour Water");
            var b = new B.Builder(1);
            b.Quad(0, new Vector3(0, WaterY, -250f), new Vector3(800f, 0, 0), new Vector3(0, 0, 400f), Vector3.up);
            var sea = Plain("Sea", Sea, 0.93f, 0.1f);
            var go = Emit(part.transform, "Sea", b, "HL Sea", new[] { sea }, false, false);
            go.GetComponent<MeshRenderer>().receiveShadows = true;
            Done(part, "Harbour Water: the sea at y " + WaterY + ". Swap its material for your favourite water shader if you have one.");
        }

        // ------------------------------------------------------------ pier

        struct Rect2 { public float x0, x1, z0, z1; public Rect2(float a, float b, float c, float d) { x0 = a; x1 = b; z0 = c; z1 = d; } }

        static List<Rect2> PierRects()
        {
            var r = new List<Rect2>();
            foreach (Vector4 p in Pavilions)
                r.Add(new Rect2(p.x - p.z - PierLip, p.x + p.z + PierLip, p.y - p.w - PierLip, p.y + p.w + PierLip));
            float hw = WalkWidth * 0.5f;
            Vector4 lobby = Pavilions[0], media = Pavilions[1], bed = Pavilions[2], foyer = Pavilions[3];
            r.Add(new Rect2(media.x + media.z + PierLip, lobby.x - lobby.z - PierLip, -hw, hw));          // lobby to the Media Lounge
            r.Add(new Rect2(lobby.x + lobby.z + PierLip, bed.x - bed.z - PierLip, -hw, hw));              // lobby to the Bedroom
            r.Add(new Rect2(foyer.x - hw, foyer.x + hw, foyer.y + foyer.w + PierLip, -hw));                // foyer to the walkway
            foreach (float sx in StepsX) r.Add(new Rect2(sx - 1.4f, sx + 1.4f, hw, QuayZ - 3.1f));       // spurs to the quay steps
            return r;
        }

        [MenuItem(Menu + "Harbour Pier", false, 21)]
        public static void Pier()
        {
            var part = Part("Harbour Pier");
            // Submeshes: 0 slate deck, 1 coping, 2 timber piles, 3 bollard metal, 4 bollard glow.
            var b = new B.Builder(5);
            var rects = PierRects();
            foreach (Rect2 r in rects)
            {
                float cx = (r.x0 + r.x1) * 0.5f, cz = (r.z0 + r.z1) * 0.5f, sx = r.x1 - r.x0, sz = r.z1 - r.z0;
                b.Box(0, new Vector3(cx, DeckTop - 0.2f, cz), new Vector3(sx, 0.4f, sz), true);
                // Coping round the edge, a lighter slate a little proud of the deck.
                b.Box(1, new Vector3(cx, DeckTop + 0.02f, r.z0 + 0.12f), new Vector3(sx, 0.05f, 0.24f));
                b.Box(1, new Vector3(cx, DeckTop + 0.02f, r.z1 - 0.12f), new Vector3(sx, 0.05f, 0.24f));
                b.Box(1, new Vector3(r.x0 + 0.12f, DeckTop + 0.02f, cz), new Vector3(0.24f, 0.05f, sz));
                b.Box(1, new Vector3(r.x1 - 0.12f, DeckTop + 0.02f, cz), new Vector3(0.24f, 0.05f, sz));
                // Timber piles under the edges.
                for (float x = r.x0 + 0.3f; x <= r.x1 - 0.3f + 0.01f; x += Mathf.Max(2f, (sx - 0.6f) / Mathf.Max(1, Mathf.Round((sx - 0.6f) / 4f))))
                    foreach (float z in new[] { r.z0 + 0.3f, r.z1 - 0.3f })
                        b.Cyl(2, new Vector3(x, DeckTop - 1.8f, z), Vector3.up, 0.17f, 1.6f, 8, false);
                // Amber bollards along the long sides of walkways and spurs.
                bool walk = sx > 8f || sz > 8f;
                if (!walk) continue;
                bool alongX = sx >= sz;
                float len = alongX ? sx : sz;
                for (float t = 2f; t < len - 1f; t += 5f)
                    foreach (float side in new[] { -1f, 1f })
                    {
                        Vector3 pos = alongX ? new Vector3(r.x0 + t, DeckTop, cz + side * (sz * 0.5f - 0.35f)) : new Vector3(cx + side * (sx * 0.5f - 0.35f), DeckTop, r.z0 + t);
                        b.Cyl(3, pos + Vector3.up * 0.3f, Vector3.up, 0.09f, 0.3f, 10);
                        b.Cyl(4, pos + Vector3.up * 0.66f, Vector3.up, 0.075f, 0.06f, 10);
                        b.Cyl(3, pos + Vector3.up * 0.74f, Vector3.up, 0.11f, 0.02f, 10);
                    }
            }
            Emit(part.transform, "Slate Deck", b, "HL Pier", new[]
            {
                Plain("Pier Slate", Slate, 0.32f), Plain("Pier Coping", SlateLight, 0.25f), Aged("Pier Piles", Timber, 0.7f),
                Plain("Bollard Charcoal", Charcoal, 0.45f, 0.6f), Glow("Bollard Amber", Amber, 1.6f),
            }, true);
            Done(part, "Harbour Pier: slate deck under the lobby (at the origin), the Media Lounge (x -35), the Bedroom (x +35) and the spawn foyer, " +
                       "with walkways between them, coping, timber piles and amber bollards. Walkable.");
        }

        // ------------------------------------------------------------ quay and promenade

        [MenuItem(Menu + "Quay and Promenade", false, 22)]
        public static void Promenade()
        {
            var part = Part("Quay and Promenade");
            // Submeshes: 0 quay stone, 1 paving, 2 asphalt, 3 kerbs, 4 road paint, 5 railing metal, 6 ground.
            var b = new B.Builder(7);
            float x0 = RoadX0, x1 = RoadX1, len = x1 - x0, cx = (x0 + x1) * 0.5f;
            // Quay wall from the water up to the promenade, and the land behind it.
            b.Box(0, new Vector3(cx, (LandY - 2.5f) * 0.5f, QuayZ + 0.6f), new Vector3(len, LandY + 2.5f, 1.2f), true);
            b.Box(0, new Vector3(cx, LandY - 0.12f, QuayZ + 0.15f), new Vector3(len, 0.24f, 0.5f));                     // copestones
            b.Box(1, new Vector3(cx, LandY - 0.1f, (QuayZ + 1.2f + PromenadeZ1) * 0.5f), new Vector3(len, 0.2f, PromenadeZ1 - QuayZ - 1.2f));
            b.Box(2, new Vector3(cx, LandY - 0.22f, (PromenadeZ1 + RoadZ1) * 0.5f), new Vector3(len, 0.2f, RoadZ1 - PromenadeZ1));
            b.Box(1, new Vector3(cx, LandY - 0.1f, (RoadZ1 + FarPavementZ1) * 0.5f), new Vector3(len, 0.2f, FarPavementZ1 - RoadZ1));
            b.Box(6, new Vector3(cx, LandY - 0.15f, (FarPavementZ1 + LandZ1) * 0.5f), new Vector3(len, 0.3f, LandZ1 - FarPavementZ1));
            b.Box(6, new Vector3(cx, (LandY - 0.3f - 3f) * 0.5f, (QuayZ + LandZ1) * 0.5f + 0.6f), new Vector3(len, 3f - 0.3f + LandY, LandZ1 - QuayZ - 1.2f));   // fill
            // Kerbs and the road markings: a centre line of dashes and edge lines.
            foreach (float z in new[] { PromenadeZ1, RoadZ1 })
                b.Box(3, new Vector3(cx, LandY - 0.06f, z), new Vector3(len, 0.12f, 0.25f));
            float mid = (PromenadeZ1 + RoadZ1) * 0.5f;
            for (float x = x0 + 1f; x < x1 - 3f; x += 6f) b.Quad(4, new Vector3(x + 1.5f, LandY - 0.115f, mid), new Vector3(1.5f, 0, 0), new Vector3(0, 0, 0.06f), Vector3.up);
            foreach (float z in new[] { PromenadeZ1 + 0.45f, RoadZ1 - 0.45f })
                b.Quad(4, new Vector3(cx, LandY - 0.115f, z), new Vector3(len * 0.5f, 0, 0), new Vector3(0, 0, 0.05f), Vector3.up);
            // Railing along the quay edge, with gaps at the top of each stair.
            float railZ = QuayZ + 0.25f;
            var gaps = new List<Vector2>();
            foreach (float sx in StepsX) gaps.Add(new Vector2(sx - 1.3f, sx + 1.3f));
            float segStart = x0;
            gaps.Add(new Vector2(x1, x1));
            foreach (Vector2 g in gaps)
            {
                float a = segStart, e = g.x;
                if (e - a > 0.5f)
                {
                    foreach (float y in new[] { 1.05f, 0.55f }) b.Beam(5, new Vector3(a, LandY + y, railZ), new Vector3(e, LandY + y, railZ), y > 1f ? 0.06f : 0.035f);
                    for (float x = a; x <= e + 0.01f; x += Mathf.Max(1f, (e - a) / Mathf.Max(1, Mathf.Round((e - a) / 2.4f))))
                        b.Beam(5, new Vector3(x, LandY, railZ), new Vector3(x, LandY + 1.08f, railZ), 0.05f);
                }
                segStart = g.y;
            }
            var mats = new[]
            {
                Aged("Quay Stone", Stone, 0.6f), Plain("Paving", Paving, 0.2f), Plain("Asphalt", Asphalt, 0.35f), Plain("Kerb", SlateLight, 0.2f),
                Plain("Road Paint", new Color(0.8f, 0.78f, 0.72f), 0.3f), Plain("Railing", Charcoal, 0.4f, 0.6f), Plain("Ground", new Color(0.16f, 0.17f, 0.15f), 0.1f),
            };
            Emit(part.transform, "Quay and Road", b, "HL Promenade", mats, true);

            // Streetlights along the promenade every 14 m, and trees between them.
            var lights = B.Child(part.transform, "Streetlights", Vector3.zero);
            var lb = new B.Builder(2);
            var lampHeads = new List<Vector3>();
            for (float x = x0 + 6f; x < x1 - 4f; x += 14f)
            {
                Vector3 foot = new Vector3(x, LandY, QuayZ + 2.2f);
                lb.Cyl(0, foot + Vector3.up * 0.25f, Vector3.up, 0.16f, 0.25f, 10);
                lb.Cyl(0, foot + Vector3.up * 2.6f, Vector3.up, 0.07f, 2.4f, 10, false);
                lb.Beam(0, foot + new Vector3(0, 4.9f, 0), foot + new Vector3(0, 5.1f, -1.1f), 0.08f);
                Vector3 head = foot + new Vector3(0, 5f, -1.15f);
                lb.Box(0, head + Vector3.up * 0.08f, new Vector3(0.5f, 0.12f, 0.35f));
                lb.Quad(1, head - Vector3.up * 0.0f, new Vector3(0.22f, 0, 0), new Vector3(0, 0, 0.15f), Vector3.down);
                lampHeads.Add(head);
            }
            Emit(lights.transform, "Posts", lb, "HL Streetlights", new[] { Plain("Lamp Post", Charcoal, 0.4f, 0.5f), Glow("Streetlight 2700K", new Color(1f, 0.78f, 0.52f), 2.4f) }, false);
            foreach (Vector3 h in lampHeads)
            {
                var lg = B.Child(lights.transform, "Lamp Light", h - Vector3.up * 0.2f);
                var l = lg.AddComponent<Light>();
                l.type = LightType.Point; l.color = new Color(1f, 0.78f, 0.52f); l.range = 9f; l.intensity = 1.4f;
                l.lightmapBakeType = LightmapBakeType.Baked; l.shadows = LightShadows.Soft;
            }
            var trees = B.Child(part.transform, "Trees", Vector3.zero);
            var tb = new B.Builder(2);
            int seed = 11;
            for (float x = x0 + 13f; x < x1 - 4f; x += 14f)
            {
                Vector3 foot = new Vector3(x, LandY, QuayZ + 3.6f);
                tb.Cyl(0, foot + Vector3.up * 1.4f, Vector3.up, 0.16f, 1.4f, 8, false);
                Rock(tb, 1, -1, foot + Vector3.up * 2.4f, new Vector3(1.6f, 2.3f, 1.6f), seed++, 8, 0.55f, true);
                Rock(tb, 1, -1, foot + new Vector3(0.6f, 2.9f, 0.3f), new Vector3(1.1f, 1.6f, 1.1f), seed++, 7, 0.55f, true);
            }
            Emit(trees.transform, "Promenade Trees", tb, "HL Promenade Trees", new[] { Plain("Bark", Bark, 0.1f), Plain("Leaves", LeafGreen, 0.15f) }, false);
            Done(part, "Quay and Promenade: the quay wall, the promenade with its railing, streetlights (baked 2700K lights) and trees, and " +
                       "a two-lane road between the two headland tunnels. Walkable.");
        }

        // ------------------------------------------------------------ quay steps

        [MenuItem(Menu + "Quay Steps", false, 23)]
        public static void Steps()
        {
            var part = Part("Quay Steps");
            var b = new B.Builder(2);
            const int risers = 10;
            float zFoot = QuayZ - 3.1f, run = 3.1f, width = 2.4f;
            float rise = (LandY - DeckTop) / risers, tread = run / risers;
            foreach (float sx in StepsX)
            {
                for (int i = 0; i < risers; i++)
                {
                    float top = DeckTop + rise * (i + 1), z0 = zFoot + tread * i;
                    b.Box(0, new Vector3(sx, (DeckTop - 0.3f + top) * 0.5f, (z0 + QuayZ + 1.2f) * 0.5f), new Vector3(width, top - DeckTop + 0.3f, QuayZ + 1.2f - z0), false);
                }
                foreach (float side in new[] { -1f, 1f })   // side walls with a handrail
                {
                    float x = sx + side * (width * 0.5f + 0.18f);
                    b.Poly4(1, new Vector3(x, DeckTop, zFoot), new Vector3(x, DeckTop, QuayZ + 0.4f), new Vector3(x, LandY + 0.5f, QuayZ + 0.4f), new Vector3(x, DeckTop + 0.5f, zFoot), Vector3.right * side);
                    b.Beam(1, new Vector3(x, DeckTop + 0.95f, zFoot), new Vector3(x, LandY + 0.95f, QuayZ + 0.4f), 0.06f);
                }
            }
            Emit(part.transform, "Stairs", b, "HL Quay Steps", new[] { Aged("Quay Stone", Stone, 0.6f), Plain("Railing", Charcoal, 0.4f, 0.6f) }, true);
            Done(part, "Quay Steps: two stone stairs from the pier walkways up to the promenade, with handrails. Walkable.");
        }

        // ------------------------------------------------------------ coastline

        /// A tunnel cut into the landscape: its mouth, the way it goes in, its half width, and the top of its stone block.
        struct Bore
        {
            public Vector2 mouth, dir; public float half, top, floor;
            public Bore(float x, float z, float dx, float dz, float half, float top, float floor)
            { mouth = new Vector2(x, z); dir = new Vector2(dx, dz); this.half = half; this.top = top; this.floor = floor; }
        }

        const float GridX0 = -200f, GridX1 = 230f, GridZ0 = -312f, GridZ1 = 141f, Cell = 3f, SeaFloor = -4f;
        static readonly float BoreDepth = R.TunnelDepth + 6f;

        static Bore[] Bores()
        {
            float north = BridgeCentre.z - BridgeHalf, south = BridgeCentre.z + BridgeHalf, road = (PromenadeZ1 + RoadZ1) * 0.5f;
            return new[]
            {
                new Bore(RoadX0, road, -1, 0, 9f, RoadPortalTop, LandY - 0.35f),
                new Bore(RoadX1, road, 1, 0, 9f, RoadPortalTop, LandY - 0.35f),
                new Bore(BridgeCentre.x, south, 0, 1, 14f, RailPortalTop, RailY - 0.6f),
                new Bore(BridgeCentre.x, north, 0, -1, 14f, RailPortalTop, RailY - 0.6f),
            };
        }

        static float Hash(int x, int z)
        {
            unchecked
            {
                uint h = (uint)(x * 374761393 + z * 668265263);
                h = (h ^ (h >> 13)) * 1274126177u;
                return ((h ^ (h >> 16)) & 0xffffff) / 16777215f;
            }
        }

        static float ValueNoise(float x, float z)
        {
            int xi = Mathf.FloorToInt(x), zi = Mathf.FloorToInt(z);
            float fx = x - xi, fz = z - zi;
            fx = fx * fx * (3f - 2f * fx); fz = fz * fz * (3f - 2f * fz);
            float a = Mathf.Lerp(Hash(xi, zi), Hash(xi + 1, zi), fx), b = Mathf.Lerp(Hash(xi, zi + 1), Hash(xi + 1, zi + 1), fx);
            return Mathf.Lerp(a, b, fz) * 2f - 1f;
        }

        /// Smooth noise in -1..1, in four octaves.
        public static float Fbm(float x, float z)
        {
            float sum = 0f, amp = 0.5f, f = 1f;
            for (int i = 0; i < 4; i++) { sum += amp * ValueNoise(x * f + i * 17.3f, z * f - i * 9.1f); amp *= 0.5f; f *= 2.03f; }
            return sum / 0.9375f;
        }

        /// Two inside distances joined with a rounded corner of radius r.
        static float RoundMin(float a, float b, float r)
        {
            if (a < r && b < r) return r - new Vector2(r - a, r - b).magnitude;
            return Mathf.Min(a, b);
        }

        /// A smooth union of two inside distances.
        static float SmoothMax(float a, float b, float k)
        {
            float h = Mathf.Clamp01(0.5f + 0.5f * (a - b) / k);
            return Mathf.Lerp(b, a, h) + k * h * (1f - h);
        }

        /// A wobbly coastline: how far the coast is pushed in or out at (x, z).
        static float Wobble(float x, float z) { return Fbm(x * 0.02f + 3f, z * 0.02f + 11f) * 9f + Fbm(x * 0.07f, z * 0.07f) * 3f; }

        /// Hill tops: higher further inland, rolling.
        static float HillTop(float x, float z, float sd, float baseTop)
        {
            return baseTop + Fbm(x * 0.012f + 50f, z * 0.012f - 30f) * 10f + Fbm(x * 0.05f, z * 0.05f + 70f) * 2.5f + Mathf.Min(sd, 80f) * 0.12f;
        }

        static float Rise(float sd, float top) { return SeaFloor + (top - SeaFloor) * Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(-5f, 7f, sd)); }

        /// An island with a flat top of `top` inside `flat` metres, down to the sea bed by `edge`.
        static float Island(float x, float z, Vector3 c, float flat, float edge, float top, float rough)
        {
            float d = new Vector2(x - c.x, z - c.z).magnitude + Fbm(x * 0.08f, z * 0.08f) * rough;
            if (d >= edge) return SeaFloor;
            float t = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(edge, flat, d));
            float h = Mathf.Lerp(SeaFloor, top, t);
            if (d > flat) h += Fbm(x * 0.25f + 40f, z * 0.25f) * 0.9f * (1f - t) * t * 4f;   // crags on the slope, never on the top
            return h;
        }

        /// The height of the ground at (x, z): sea bed, the town's land behind the quay, the headlands and the far shore, the islands.
        public static float Height(float x, float z)
        {
            float roll = Fbm(x * 0.012f + 50f, z * 0.012f - 30f), wob = Wobble(x, z);
            float h = SeaFloor;
            // The town's land behind the quay, under the promenade, rising gently into hills beyond.
            if (x >= RoadX0 && x <= RoadX1 && z > QuayZ + 1f)
                h = LandY - 0.35f + Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(LandZ1, LandZ1 + 80f, z)) * (8f + roll * 4f);
            // The right headland (map-right, -x), with a promontory reaching north for the railway bridge.
            float southRail = BridgeCentre.z + BridgeHalf;
            float main = RoundMin(RoadX0 - 3f - x, z - 4f, 22f);
            float prom = RoundMin(RoundMin(x - (BridgeCentre.x - 40f), BridgeCentre.x + 22f - x, 12f), z - southRail, 18f);
            float right = SmoothMax(main, prom, 12f) + wob;
            h = Mathf.Max(h, Rise(right, HillTop(x, z, right, 28f)));
            // The left headland (map-left, +x).
            float left = RoundMin(x - (RoadX1 + 3f), z + 20f, 26f) + wob;
            h = Mathf.Max(h, Rise(left, HillTop(x, z, left, 26f)));
            // The far shore, where the bridge comes from.
            float north = BridgeCentre.z - BridgeHalf;
            float far = RoundMin(RoundMin(north - 3f - z, x - (BridgeCentre.x - 75f), 30f), BridgeCentre.x + 70f - x, 30f) + wob;
            h = Mathf.Max(h, Rise(far, HillTop(x, z, far, 26f)));
            // The two islands, with flat tops for the lighthouse and the DJ suite.
            h = Mathf.Max(h, Island(x, z, LighthouseIsland, 9.5f, 15.5f, 3f, 1.6f));
            h = Mathf.Max(h, Island(x, z, DJIsland, 8f, 13.5f, 2f, 1.2f));
            // Skerries: low rocks out in the water, kept clear of the pier, the causeway and the bridge.
            var rnd = new System.Random(7);
            for (int i = 0; i < 22; i++)
            {
                var c = new Vector3(-150f + (float)rnd.NextDouble() * 330f, 0f, -230f + (float)rnd.NextDouble() * 210f);
                float r = 2.5f + (float)rnd.NextDouble() * 4f, peak = 0.3f + (float)rnd.NextDouble() * 2f;
                if (Mathf.Abs(c.x - BridgeCentre.x) < 14f + r) continue;
                if (c.x > -50f && c.x < 50f && c.z > -30f) continue;
                if (Mathf.Abs(c.x) < 8f + r && c.z > DJIsland.z) continue;
                if ((c - LighthouseIsland).magnitude < 22f || (c - DJIsland).magnitude < 20f) continue;
                float d = new Vector2(x - c.x, z - c.z).magnitude + Fbm(x * 0.3f, z * 0.3f) * 0.8f;
                if (d < r) h = Mathf.Max(h, SeaFloor + (peak - SeaFloor) * Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(r, r * 0.25f, d)));
            }
            // The tunnels: the ground covers each tunnel block (at least up to its top, blending into the hill round it), and stays
            // below the tunnel floor in front of the mouth, so nothing stands in the opening.
            foreach (Bore t in Bores())
            {
                Vector2 rel = new Vector2(x, z) - t.mouth;
                float along = Vector2.Dot(rel, t.dir), lateral = Mathf.Abs(rel.x * t.dir.y - rel.y * t.dir.x);
                if (along > 0.5f)
                {
                    float outside = Mathf.Max(lateral - (t.half + 1.5f), along - (BoreDepth + 1.5f));
                    float w = 1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0f, 10f, outside));
                    if (w > 0f) h = Mathf.Max(h, Mathf.Lerp(h, t.top - 0.3f, w));
                }
                else if (along > -30f && lateral < t.half + 2f) h = Mathf.Min(h, t.floor);
            }
            return h;
        }

        static bool InBore(float x, float z)
        {
            foreach (Bore t in Bores())
            {
                Vector2 rel = new Vector2(x, z) - t.mouth;
                float along = Vector2.Dot(rel, t.dir), lateral = Mathf.Abs(rel.x * t.dir.y - rel.y * t.dir.x);
                if (along > 0f && along < BoreDepth && lateral < t.half) return true;
            }
            return false;
        }

        [MenuItem(Menu + "Coastline", false, 24)]
        public static void Coastline()
        {
            var part = Part("Coastline");
            // Submeshes: 0 rock, 1 grass, 2 heather, 3 shingle.
            var b = new B.Builder(4);
            int nx = Mathf.RoundToInt((GridX1 - GridX0) / Cell), nz = Mathf.RoundToInt((GridZ1 - GridZ0) / Cell);
            var hs = new float[nx + 1, nz + 1];
            for (int i = 0; i <= nx; i++) for (int j = 0; j <= nz; j++) hs[i, j] = Height(GridX0 + i * Cell, GridZ0 + j * Cell);
            for (int i = 0; i < nx; i++)
                for (int j = 0; j < nz; j++)
                {
                    float x = GridX0 + i * Cell, z = GridZ0 + j * Cell;
                    float h00 = hs[i, j], h10 = hs[i + 1, j], h11 = hs[i + 1, j + 1], h01 = hs[i, j + 1];
                    if (Mathf.Max(Mathf.Max(h00, h10), Mathf.Max(h11, h01)) <= SeaFloor + 0.05f) continue;   // bare sea bed: nobody sees it
                    if (InBore(x + Cell * 0.5f, z + Cell * 0.5f)) continue;                                       // the tunnel blocks fill these
                    Vector3 a = new Vector3(x, h00, z), bb = new Vector3(x + Cell, h10, z), c = new Vector3(x + Cell, h11, z + Cell), d = new Vector3(x, h01, z + Cell);
                    Vector3 nrm = Vector3.Cross(c - a, bb - d).normalized;
                    if (nrm.y < 0f) nrm = -nrm;
                    float yc = (h00 + h10 + h11 + h01) * 0.25f;
                    int sub;
                    if (yc < 0.9f && nrm.y > 0.55f) sub = 3;
                    else if (nrm.y < 0.74f || yc < 0.9f) sub = 0;
                    else sub = yc > 12f && Fbm(x * 0.05f + 7f, z * 0.05f) > 0.1f ? 2 : 1;
                    b.Poly4(sub, a, bb, c, d, nrm);
                }
            Emit(part.transform, "Landscape", b, "HL Coastline", new[]
            {
                Plain("Rock", RockGrey, 0.12f), Plain("Grass", Grass, 0.08f), Plain("Heather", Heather, 0.08f), Plain("Shingle", new Color(0.4f, 0.38f, 0.35f), 0.2f),
            }, true);
            // The road's tunnel portals, one in each headland, on the road's centre line.
            var pb = new B.Builder(2);
            R.Portal(pb, 0, 1, RoadX0, -1f, RoadY, 9f, RoadPortalTop - RoadY);
            R.Portal(pb, 0, 1, RoadX1, 1f, RoadY, 9f, RoadPortalTop - RoadY);
            var portals = Emit(part.transform, "Road Tunnels", pb, "HL Road Tunnels", new[]
            {
                Aged("Portal Stone", new Color(0.37f, 0.35f, 0.33f), 0.5f), Plain("Tunnel Dark", new Color(0.02f, 0.015f, 0.015f), 0f),
            }, true);
            portals.transform.localPosition = new Vector3(0, 0, (PromenadeZ1 + RoadZ1) * 0.5f);
            Done(part, "Coastline: one landscape with cliffs, shingle, grass and heather. The right headland takes the road and the railway " +
                       "into tunnels, the left one the road, the far shore the other end of the railway, and the two islands and the skerries " +
                       "stand in the water. Walkable.");
        }

        // ------------------------------------------------------------ lighthouse

        [MenuItem(Menu + "Lighthouse", false, 25)]
        public static void Lighthouse()
        {
            var part = Part("Lighthouse", "Lighthouse Island");
            part.transform.position = LighthouseIsland;
            const float baseY = 3f, towerH = 15f;
            // Submeshes: 0 unused, 1 unused, 2 white, 3 red, 4 lantern glow, 5 dark metal, 6 cottage roof. It stands on the
            // Coastline's island, whose top is flat at y 3.
            var b = new B.Builder(7);
            // A banded Scottish lighthouse, tapering as it rises.
            const int bands = 6;
            for (int i = 0; i < bands; i++)
            {
                float y0 = i == 0 ? baseY - 1.5f : baseY + towerH * i / bands, y1 = baseY + towerH * (i + 1) / bands;   // the base goes into the rock
                float r0 = Mathf.Lerp(2.1f, 1.4f, (float)i / bands), r1 = Mathf.Lerp(2.1f, 1.4f, (float)(i + 1) / bands);
                Frustum(b, i % 2 == 0 ? 2 : 3, new Vector3(0, y0, 0), r0, r1, y1 - y0, 16);
            }
            float top = baseY + towerH;
            b.Cyl(5, new Vector3(0, top + 0.15f, 0), Vector3.up, 2.1f, 0.15f, 16);                    // gallery
            for (int i = 0; i < 16; i++)
            {
                float a = i * Mathf.PI * 2f / 16;
                b.Beam(5, new Vector3(Mathf.Cos(a) * 1.95f, top + 0.3f, Mathf.Sin(a) * 1.95f), new Vector3(Mathf.Cos(a) * 1.95f, top + 1.2f, Mathf.Sin(a) * 1.95f), 0.05f);
            }
            b.Cyl(4, new Vector3(0, top + 1.3f, 0), Vector3.up, 1.1f, 1f, 12);                        // lamp room
            Frustum(b, 3, new Vector3(0, top + 2.3f, 0), 1.35f, 0.15f, 1.3f, 12);                     // cap
            b.Box(2, new Vector3(0, baseY + 1.2f, 2.15f), new Vector3(1f, 2.2f, 0.2f));               // door surround
            b.Quad(5, new Vector3(0, baseY + 1.05f, 2.26f), new Vector3(0.38f, 0, 0), new Vector3(0, 0.95f, 0), Vector3.forward);
            // The keeper's cottage beside it.
            Vector3 cot = new Vector3(6.5f, baseY - 0.6f, 1.5f);
            b.Box(2, cot + new Vector3(0, 1.5f, 0), new Vector3(6f, 3f, 4f), false);
            Gable(b, 6, cot + new Vector3(0, 3f, 0), 6f, 4f, 1.6f);
            b.Box(6, cot + new Vector3(2f, 4.2f, 0.6f), new Vector3(0.6f, 1.2f, 0.6f));               // chimney
            foreach (float wx in new[] { -1.7f, 0.2f, 1.9f })
                b.Quad(4, cot + new Vector3(wx, 1.9f, 2.01f), new Vector3(0.4f, 0, 0), new Vector3(0, 0.45f, 0), Vector3.forward);
            Emit(part.transform, "Lighthouse and Cottage", b, "HL Lighthouse", new[]
            {
                Plain("Rock", RockGrey, 0.12f), Plain("Grass", Grass, 0.08f), Aged("Lighthouse White", new Color(0.86f, 0.85f, 0.82f), 0.35f),
                Aged("Lighthouse Red", new Color(0.62f, 0.12f, 0.1f), 0.35f), Glow("Lantern", new Color(1f, 0.86f, 0.55f), 3f),
                Plain("Gallery Metal", Charcoal, 0.4f, 0.6f), Aged("Cottage Roof", new Color(0.18f, 0.19f, 0.21f), 0.5f),
            }, false);

            // Two beams back to back, turning on the server clock.
            var beamRoot = B.Child(part.transform, "Beams", new Vector3(0, top + 1.3f, 0));
            var bb = new B.Builder(1);
            foreach (float dir in new[] { 1f, -1f }) Cone(bb, 0, Vector3.zero, Vector3.forward * dir, 0.5f, 5f, 70f, 14);
            var beamGo = B.Child(beamRoot.transform, "Beam Cones", Vector3.zero);
            beamGo.AddComponent<MeshFilter>().sharedMesh = Save(bb.Build("HL Lighthouse Beams"));
            var br = beamGo.AddComponent<MeshRenderer>();
            br.sharedMaterial = Mat("HL Lighthouse Beam", "RBI/Harborlight/Light Beam", m => { m.SetColor("_Color", new Color(1.1f, 0.95f, 0.7f, 1)); m.SetFloat("_Length", 70f); });
            br.shadowCastingMode = ShadowCastingMode.Off; br.receiveShadows = false; br.lightProbeUsage = LightProbeUsage.Off; br.reflectionProbeUsage = ReflectionProbeUsage.Off;
            var turn = part.AddUdonSharpComponent<RBILighthouse>();
            turn.beams = beamRoot.transform;
            EditorUtility.SetDirty(turn);
            Done(part, "Lighthouse: on its island north-west of the pier (build the Coastline for the island), a banded lighthouse, a lit lamp room, two beams turning every " +
                       "12 s on the server clock (everyone sees the same), and the keeper's cottage.");
        }

        /// A tapered round section from radius r0 at `bottom` to r1 at `bottom + h`, sides only.
        static void Frustum(B.Builder b, int sub, Vector3 bottom, float r0, float r1, float h, int sides)
        {
            for (int i = 0; i < sides; i++)
            {
                float a0 = i * Mathf.PI * 2f / sides, a1 = (i + 1) * Mathf.PI * 2f / sides;
                Vector3 d0 = new Vector3(Mathf.Cos(a0), 0, Mathf.Sin(a0)), d1 = new Vector3(Mathf.Cos(a1), 0, Mathf.Sin(a1));
                Vector3 n = ((d0 + d1) * 0.5f * h + Vector3.up * (r0 - r1)).normalized;
                b.Poly4(sub, bottom + d0 * r0, bottom + d1 * r0, bottom + d1 * r1 + Vector3.up * h, bottom + d0 * r1 + Vector3.up * h, n);
            }
        }

        /// An open cone from `apex` along `dir`: radius r0 at the apex end, r1 at `length`. For the beams.
        static void Cone(B.Builder b, int sub, Vector3 apex, Vector3 dir, float r0, float r1, float length, int sides)
        {
            dir.Normalize();
            Vector3 e1 = Vector3.Cross(dir, Vector3.up).normalized, e2 = Vector3.Cross(dir, e1);
            for (int i = 0; i < sides; i++)
            {
                float a0 = i * Mathf.PI * 2f / sides, a1 = (i + 1) * Mathf.PI * 2f / sides;
                Vector3 c0 = e1 * Mathf.Cos(a0) + e2 * Mathf.Sin(a0), c1 = e1 * Mathf.Cos(a1) + e2 * Mathf.Sin(a1);
                b.Poly4(sub, apex + c0 * r0, apex + c1 * r0, apex + dir * length + c1 * r1, apex + dir * length + c0 * r1, ((c0 + c1) * 0.5f).normalized);
            }
        }

        /// A pitched roof with gable ends over a box of `width` (x) by `depth` (z), eaves at `eaveCentre`.
        static void Gable(B.Builder b, int sub, Vector3 eaveCentre, float width, float depth, float rise)
        {
            const float over = 0.35f;
            float hx = width * 0.5f + over, hz = depth * 0.5f + over;
            Vector3 ridgeA = eaveCentre + new Vector3(-hx, rise, 0), ridgeB = eaveCentre + new Vector3(hx, rise, 0);
            Vector3 fa = eaveCentre + new Vector3(-hx, 0, hz), fb = eaveCentre + new Vector3(hx, 0, hz), ba = eaveCentre + new Vector3(-hx, 0, -hz), bk = eaveCentre + new Vector3(hx, 0, -hz);
            b.Poly4(sub, fa, fb, ridgeB, ridgeA, new Vector3(0, hz, rise).normalized);
            b.Poly4(sub, bk, ba, ridgeA, ridgeB, new Vector3(0, hz, -rise).normalized);
            b.Fan(sub, eaveCentre + new Vector3(-width * 0.5f, 0, 0), new[] { eaveCentre + new Vector3(-width * 0.5f, 0, hz - over), eaveCentre + new Vector3(-width * 0.5f, rise, 0), eaveCentre + new Vector3(-width * 0.5f, 0, -(hz - over)) }, Vector3.left);
            b.Fan(sub, eaveCentre + new Vector3(width * 0.5f, 0, 0), new[] { eaveCentre + new Vector3(width * 0.5f, 0, hz - over), eaveCentre + new Vector3(width * 0.5f, rise, 0), eaveCentre + new Vector3(width * 0.5f, 0, -(hz - over)) }, Vector3.right);
        }

        // ------------------------------------------------------------ DJ island and causeway

        [MenuItem(Menu + "DJ Island Causeway", false, 26)]
        public static void DJIslandAndCauseway()
        {
            var part = Part("DJ Island Causeway", "DJ Island and Causeway");
            // Submeshes: 0-2 unused, 3 timber deck, 4 stone, 5 railing. The island itself is part of the Coastline.
            var b = new B.Builder(6);
            Vector3 c = DJIsland;
            // Stone landing stage on the lobby side.
            float zLand = c.z + 11f;
            b.Box(4, new Vector3(c.x, DeckTop - 0.4f, zLand + 1.5f), new Vector3(6f, 0.9f, 4f), true);
            // Timber causeway on stone piers from the lobby deck to the landing stage.
            Vector4 lobby = Pavilions[0];
            float z0 = lobby.y - lobby.w - PierLip, z1 = zLand + 3.5f;
            const float hw = 1.25f;
            b.Box(3, new Vector3(c.x, DeckTop - 0.1f, (z0 + z1) * 0.5f), new Vector3(hw * 2f, 0.2f, z0 - z1), true);
            for (float z = z1 + 1f; z < z0 - 0.5f; z += 6f)
                b.Box(4, new Vector3(c.x, (DeckTop - 0.2f - 3f) * 0.5f, z), new Vector3(hw * 2f + 0.4f, 3f + DeckTop - 0.2f, 1.1f), true);
            foreach (float s in new[] { -1f, 1f })
            {
                float x = c.x + s * (hw - 0.05f);
                b.Beam(5, new Vector3(x, DeckTop + 1f, z1), new Vector3(x, DeckTop + 1f, z0), 0.06f);
                for (float z = z1; z <= z0 + 0.01f; z += 2.4f) b.Beam(5, new Vector3(x, DeckTop, z), new Vector3(x, DeckTop + 1.02f, z), 0.06f);
            }
            Emit(part.transform, "Island and Causeway", b, "HL DJ Island", new[]
            {
                Plain("Rock", RockGrey, 0.12f), Plain("Grass", Grass, 0.08f), Plain("Shingle", new Color(0.4f, 0.38f, 0.35f), 0.2f),
                Aged("Causeway Timber", Timber, 0.6f), Aged("Quay Stone", Stone, 0.6f), Plain("Causeway Rail", Timber * 0.8f, 0.2f),
            }, true);
            Done(part, "DJ Island Causeway: a stone landing stage and a railed timber causeway on stone piers from the lobby deck to the DJ " +
                       "island (build the Coastline for the island). Walkable. The DJ suite itself comes in a later version.");
        }

        // ------------------------------------------------------------ railway

        [MenuItem(Menu + "Railway Bridge", false, 27)]
        public static void Railway()
        {
            Transform root = Root();
            Transform old = root.Find("Railway Bridge");
            if (old != null) Undo.DestroyObjectImmediate(old.gameObject);
            GameObject bridge = R.CreateBridge(BridgeCentre, 90f);
            bridge.name = "Railway Bridge";
            bridge.transform.SetParent(root, true);
            Done(bridge, "Railway Bridge: UnX City's cantilever bridge, running north to south at x " + BridgeCentre.x +
                         ", from the far shore into its tunnel in the right headland's promontory, like Harborlight's.");
        }
    }
}
#endif
