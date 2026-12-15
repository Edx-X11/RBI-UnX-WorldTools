// RBI Harborlight Loft: editor tools, by Maddie/Matta (E_DX). MIT licence: see LICENSE.md in the package.
// Rebuilds Harborlight Loft's harbour from scratch, in the original world's own layout, ported from the editor scripts that built
// it. Everything is also on the Harborlight Loft page of the RBI Hub (EDX Assets > RBI Hub).
//   Build Harborlight Loft          every part below under one "Harborlight Loft" object
//   Harbour Water                   one sea plane for the harbour and the open sea
//   Harbour Pier                    slate deck under the lobby and the two suites, walkways, coping, piles, amber bollards
//   Quay and Promenade              quay wall, promenade with railing, lamps and trees, the road and its kerbs, to the tunnels
//   Quay Steps                      two stone stairs from the pier walkways up to the promenade
//   Coastline                       the ledged left headland, the right headland, the northern shore, boulders, skerries, sea stacks, foam
//   Lighthouse Island               the island, the banded lighthouse with turning beams, the keeper's cottage
//   DJ Island and Causeway          the island for the rooftop DJ suite, its landing stage and the timber causeway
//   Hills and Road Tunnels          rolling ranges round the town and a road tunnel into each wing
//   Railway Bridge and Train        three Forth-style towers, the stone viaduct over the quay, the city portal and the train
//   Town Blocks                     the town's blocks behind the promenade, with roof plant and lit windows
//   Dusk Light and Fog              the original world's mauve fog and ambient light, a low sun, a dusk sky
// North is world -z (out to sea), the town is +z, map-left is +x. The water is at y -0.14.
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
using static RBI.Harborlight.HL;

namespace RBI.Harborlight
{
    public static partial class RBIHarborlightBuilder
    {
        public const string Folder = "Assets/EDX Assets/Harborlight Loft";
        public const string Gen = Folder + "/Generated";
        public const string Menu = "EDX Assets/Harborlight Loft/";
        public const string RootName = "Harborlight Loft";

        // The layout, from Harborlight Loft's scene.
        public const float DeckTop = -0.05f, LandY = 1.68f;           // pier deck, promenade pavement
        public const float QuayZ = QuayEdgeZ, SidewalkZ0 = 11.8f, PromenadeZ1 = 14.4f, RoadZ1 = 21.8f, FarPavementZ1 = 25f, LandZ1 = 60f;
        public const float RoadTop = 1.57f, CurbTop = 1.70f, QuayTop = 1.5f, QuayWallX = 58f, TownX = 125f;
        public const float PierLip = 1.6f, WalkWidth = 3f;
        // Pavilions: x and z centre, half sizes. The lobby, the Media Lounge, the Bedroom, the spawn foyer.
        public static readonly Vector4[] Pavilions =
        {
            new Vector4(0f, 0f, 3.6f, 4.1f), new Vector4(-35f, 0f, 3.6f, 4.1f), new Vector4(35f, 0f, 3.6f, 4.1f), new Vector4(15.6f, -15.6f, 2.6f, 2.6f),
        };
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
                "Builds the harbour round the origin of the open scene, in Harborlight Loft's own layout: the sea, the pier, the quay and " +
                "promenade, the steps, the coastline, both islands, the hills and road tunnels, the town, the railway bridge with its train, and the dusk light and fog. This " +
                "takes a minute. Parts you built before are rebuilt.", "Build", "Cancel")) return;
            Undo.SetCurrentGroupName("Build Harborlight Loft");
            int group = Undo.GetCurrentGroup();
            Dusk(); Water(); Pier(); Promenade(); Steps(); Coastline(); Lighthouse(); DJIslandAndCauseway(); Hills(); Town(); Railway();
            Undo.CollapseUndoOperations(group);
            Done(Root().gameObject, "Built the harbour. Next: add RBI Atmos's daylight and sky (EDX Assets > Atmos) for Harborlight's dusk, " +
                                    "then bake the lighting. The loft building comes in a later version of this package.");
        }

        // ------------------------------------------------------------ water

        [MenuItem(Menu + "Harbour Water", false, 20)]
        public static void Water()
        {
            var part = Part("Harbour Water");
            Mats m = Materials();
            var sea = new Multi();
            MeshBuilder mb = sea.Use(m.sea);
            const int nx = 11, nz = 9;                                       // a coarse grid: no seams, world-metre UVs
            for (int i = 0; i < nx; i++)
                for (int j = 0; j < nz; j++)
                {
                    float x0 = -220f + 440f * i / nx, x1 = -220f + 440f * (i + 1) / nx, z0 = -260f + 272f * j / nz, z1 = -260f + 272f * (j + 1) / nz;
                    mb.Quad(mb.Vert(new Vector3(x0, WaterY, z0), Vector3.up, new Vector2(x0, z0) * 0.35f), mb.Vert(new Vector3(x1, WaterY, z0), Vector3.up, new Vector2(x1, z0) * 0.35f),
                            mb.Vert(new Vector3(x1, WaterY, z1), Vector3.up, new Vector2(x1, z1) * 0.35f), mb.Vert(new Vector3(x0, WaterY, z1), Vector3.up, new Vector2(x0, z1) * 0.35f));
                }
            GameObject g = sea.Emit(part.transform, "HL_Sea", false);
            var r = g.GetComponent<MeshRenderer>();
            r.shadowCastingMode = ShadowCastingMode.Off; r.lightProbeUsage = LightProbeUsage.Off; r.reflectionProbeUsage = ReflectionProbeUsage.BlendProbes;
            Done(part, "Harbour Water: one sea plane for the harbour and the open sea (x ±220, z -260 to 12) at y " + WaterY +
                       ". Swap Mat_Harbour_Sea for your favourite water shader if you have one.");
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
            float rx = TunnelEnd, ry = TunnelPortalX;
            // The quay wall along the harbour (its ends go into the headlands), with overhanging copestones.
            b.Box(0, new Vector3(0, (QuayTop - 2.5f) * 0.5f, QuayZ + 0.5f), new Vector3(2f * QuayWallX, QuayTop + 2.5f, 1.0f), true);
            b.Box(0, new Vector3(0, (QuayTop + LandY) * 0.5f, (QuayZ - 0.08f + SidewalkZ0 + 0.1f) * 0.5f), new Vector3(2f * QuayWallX, LandY - QuayTop, SidewalkZ0 + 0.18f - QuayZ));
            // Fill under the promenade and the town, so nothing shows the void.
            b.Box(6, new Vector3(0, (QuayTop - 0.1f - 2.5f) * 0.5f, (QuayZ + 1.0f + LandZ1) * 0.5f), new Vector3(2f * ry, QuayTop - 0.1f + 2.5f, LandZ1 - QuayZ - 1.0f));
            // Promenade pavement, kerbs, the asphalt, the town-side pavement, and ground behind the town.
            b.Box(1, new Vector3(0, LandY - 0.08f, (SidewalkZ0 + PromenadeZ1) * 0.5f), new Vector3(2f * rx, 0.16f, PromenadeZ1 - SidewalkZ0));
            b.Box(2, new Vector3(0, RoadTop - 0.07f, (PromenadeZ1 + RoadZ1) * 0.5f), new Vector3(2f * rx, 0.14f, RoadZ1 - PromenadeZ1));
            foreach (float z in new[] { PromenadeZ1, RoadZ1 + 0.1f }) b.Box(3, new Vector3(0, CurbTop - 0.1f, z), new Vector3(2f * rx, 0.2f, 0.24f));
            b.Box(1, new Vector3(0, LandY - 0.08f, (RoadZ1 + 0.2f + FarPavementZ1) * 0.5f), new Vector3(2f * rx, 0.16f, FarPavementZ1 - RoadZ1 - 0.2f));
            b.Box(6, new Vector3(0, LandY - 0.15f, (FarPavementZ1 + LandZ1) * 0.5f), new Vector3(2f * TownX, 0.3f, LandZ1 - FarPavementZ1));
            // Yellow centre dashes, white edge lines.
            float mid = (PromenadeZ1 + RoadZ1) * 0.5f;
            for (float x = -rx + 1f; x < rx - 3f; x += 4.5f) b.Quad(4, new Vector3(x + 1.2f, RoadTop + 0.005f, mid), new Vector3(1.2f, 0, 0), new Vector3(0, 0, 0.07f), Vector3.up);
            foreach (float z in new[] { PromenadeZ1 + 0.45f, RoadZ1 - 0.45f })
                b.Quad(5, new Vector3(0, RoadTop + 0.005f, z), new Vector3(rx, 0, 0), new Vector3(0, 0, 0.05f), Vector3.up);
            // The railing along the quay edge (z 12), with gaps at the top of each stair.
            const float railZ = 12.0f;
            var gaps = new List<Vector2>();
            foreach (float sx in StepsX) gaps.Add(new Vector2(sx - 1.3f, sx + 1.3f));
            gaps.Add(new Vector2(ry, ry));
            float segStart = -ry;
            foreach (Vector2 g in gaps)
            {
                float a = segStart, e = g.x;
                if (e - a > 0.5f)
                {
                    b.Beam(5, new Vector3(a, 2.5f, railZ), new Vector3(e, 2.5f, railZ), 0.06f);
                    b.Beam(5, new Vector3(a, 2.1f, railZ), new Vector3(e, 2.1f, railZ), 0.04f);
                    for (float x = a; x <= e + 0.01f; x += Mathf.Max(1f, (e - a) / Mathf.Max(1, Mathf.Round((e - a) / 3.2f))))
                        b.Beam(5, new Vector3(x, LandY, railZ), new Vector3(x, 2.55f, railZ), 0.07f);
                }
                segStart = g.y;
            }
            var mats = new[]
            {
                Aged("Quay Stone", Stone, 0.6f), Plain("Paving", Paving, 0.2f), Plain("Asphalt", Asphalt, 0.35f), Plain("Kerb", SlateLight, 0.2f),
                Plain("Road Paint Yellow", new Color(0.9f, 0.75f, 0.2f), 0.3f), Plain("Railing Iron", Charcoal, 0.4f, 0.6f), Plain("Ground", new Color(0.16f, 0.17f, 0.15f), 0.1f),
            };
            Emit(part.transform, "Quay and Road", b, "HL Promenade", mats, true);

            // Lamps every 11 m along the promenade (z 13), trees between them (z 13.5) along the town's front.
            var lights = B.Child(part.transform, "Streetlights", Vector3.zero);
            var lb = new B.Builder(2);
            var lampHeads = new List<Vector3>();
            for (float x = 7.1f - 11f * 11; x < ry - 4f; x += 11f)
            {
                if (x < -ry + 4f || Mathf.Abs(x - BridgeX) < 4f) continue;
                Vector3 foot = new Vector3(x, LandY, 13.05f);
                lb.Cyl(0, foot + Vector3.up * 0.25f, Vector3.up, 0.16f, 0.25f, 10);
                lb.Cyl(0, foot + Vector3.up * 2.6f, Vector3.up, 0.07f, 2.4f, 10, false);
                lb.Beam(0, foot + new Vector3(0, 4.9f, 0), foot + new Vector3(0, 5.1f, -1.1f), 0.08f);
                Vector3 head = foot + new Vector3(0, 5f, -1.15f);
                lb.Box(0, head + Vector3.up * 0.08f, new Vector3(0.5f, 0.12f, 0.35f));
                lb.Quad(1, head, new Vector3(0.22f, 0, 0), new Vector3(0, 0, 0.15f), Vector3.down);
                lampHeads.Add(head);
            }
            Emit(lights.transform, "Posts", lb, "HL Streetlights", new[] { Plain("Lamp Post", Charcoal, 0.4f, 0.5f), Glow("Streetlight 2700K", new Color(1f, 0.78f, 0.52f), 2.4f) }, false);
            foreach (Vector3 h in lampHeads)
            {
                if (Mathf.Abs(h.x) > 92f) continue;                          // baked lights along the town's front only
                var lg = B.Child(lights.transform, "Lamp Light", h - Vector3.up * 0.2f);
                var l = lg.AddComponent<Light>();
                l.type = LightType.Point; l.color = new Color(1f, 0.78f, 0.52f); l.range = 9f; l.intensity = 1.4f;
                l.lightmapBakeType = LightmapBakeType.Baked; l.shadows = LightShadows.Soft;
            }
            var trees = B.Child(part.transform, "Trees", Vector3.zero);
            var tb = new B.Builder(2);
            int seed = 11;
            for (float x = 5.5f - 11f * 8; x <= 90f; x += 11f)
            {
                Vector3 foot = new Vector3(x, LandY, 13.5f);
                tb.Cyl(0, foot + Vector3.up * 1.4f, Vector3.up, 0.16f, 1.4f, 8, false);
                Rock(tb, 1, -1, foot + Vector3.up * 2.4f, new Vector3(1.6f, 2.3f, 1.6f), seed++, 8, 0.55f, true);
                Rock(tb, 1, -1, foot + new Vector3(0.6f, 2.9f, 0.3f), new Vector3(1.1f, 1.6f, 1.1f), seed++, 7, 0.55f, true);
            }
            Emit(trees.transform, "Promenade Trees", tb, "HL Promenade Trees", new[] { Plain("Bark", Bark, 0.1f), Plain("Leaves", LeafGreen, 0.15f) }, false);
            Done(part, "Quay and Promenade: the quay wall with its copestones, the promenade pavement with the railing, lamps every 11 m and " +
                       "trees, kerbs, a two-lane road with yellow centre dashes, the town-side pavement, all running to the road tunnels at x ±" +
                       TunnelPortalX + " and on into them. Walkable.");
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
    }
}
#endif
