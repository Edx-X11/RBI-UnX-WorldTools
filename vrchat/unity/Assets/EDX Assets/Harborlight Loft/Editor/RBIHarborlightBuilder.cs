// RBI Harborlight Loft: editor tools, by Maddie/Matta (E_DX). MIT licence: see LICENSE.md in the package.
// Rebuilds Harborlight Loft's harbour from scratch, in the original world's own layout, ported from the editor scripts that built
// it. Everything is also on the Harborlight Loft page of the RBI Hub (EDX Assets > RBI Hub).
//   Build Harborlight Loft          every part below under one "Harborlight Loft" object
//   Harbour Water                   one sea plane for the harbour and the open sea
//   Harbour Pier                    slate deck under the lobby and the two suites, walkways, coping, piles, amber bollards
//   Loft Pavilions                  the lobby and the two suites: shells at the original sizes, slate and walnut cladding
//   Pavilion Roofs                  gravel, flashing, plant, vents, the sign, a dish, an aerial, a skylight, string lights
//   Founders' Green (Park)          the park behind the town-side pavement: lawn, paths, bandstand, pond, lamps, benches, trees
//   RBIndustries HQ Tower           the tallest building in town, with its sign, roundel and beacon
//   Relay Station and Power Line    the lattice mast, hut and pulsing beacon on the headland, poles and cables down to the town
//   Woods                           treelines along the crests and clumps of low-poly trees on the near slopes
//   Parked Cars                     six low-poly cars along both kerbs of the waterfront road
//   Harborlight Central (Station)   the elevated station at the viaduct's town end: platforms, trainshed, building, sign, clock
//   Distant Mountains               two layered ranges round the land sides, behind the hills
//   Far Headland and Train Tunnel   the big headland at the bridge's far end and the portal the train runs into
//   DJ Tower and Rooftop            the tower on the DJ island and its covered pavilion and glass-railed terrace
//   Spawn Pier House                the arrival foyer as a brick and timber harbour house on piles, with a boardwalk to the lobby
//   Quay and Promenade              granite quay wall with copestones, rings, bollards and ladders; flagstone pavements, kerbs,
//                                   the road; railing; streetlights on both sides; trees, benches; the town's streets
//   Quay Steps                      a stone flight along the quay beside each suite, with a jetty, handrail, lamps, life ring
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
            new Vector4(0f, 0f, 3.7f, 4.2f), new Vector4(-35f, 0f, 3.8f, 3.3f), new Vector4(35f, 0f, 3.6f, 3.2f),
        };
        // The railing gaps at the top of the two quay stairs (the original's: beside the suites' decks).
        public static readonly float[] StepsX = { -43.52f, 43.32f };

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
                "Builds the harbour round the origin of the open scene, in Harborlight Loft's own layout: the sea, the pier, the loft pavilions and their roofs, the spawn pier house, the quay and " +
                "promenade, the steps, the coastline, both islands, the DJ tower and its rooftop, the hills and road tunnels, the distant mountains, the town with the RBIndustries tower, its park, the relay station and its power line, the woods, parked cars, the railway bridge with its train, the far headland it runs into and Harborlight Central station, and the dusk light and fog. This " +
                "takes a minute. Parts you built before are rebuilt.", "Build", "Cancel")) return;
            Undo.SetCurrentGroupName("Build Harborlight Loft");
            int group = Undo.GetCurrentGroup();
            // Each part is built on its own: if one fails, the rest are still built, and the failures are listed at the end.
            var steps = new (string name, Action build)[]
            {
                ("Dusk Light and Fog", Dusk), ("Harbour Water", Water), ("Harbour Pier", Pier), ("Loft Pavilions", Loft), ("Pavilion Roofs", Roofs),
                ("Spawn Pier House", PierHouse), ("Quay and Promenade", Promenade), ("Quay Steps", Steps), ("Coastline", Coastline),
                ("Lighthouse Island", Lighthouse), ("DJ Island and Causeway", DJIslandAndCauseway), ("DJ Tower and Rooftop", Rooftop),
                ("Hills and Road Tunnels", Hills), ("Distant Mountains", Mountains), ("Town Blocks", Town), ("RBIndustries HQ Tower", HQ),
                ("Founders' Green", Park), ("Relay Station and Power Line", Relay), ("Woods", Woods), ("Parked Cars", Cars),
                ("Railway Bridge and Train", Railway), ("Far Headland and Train Tunnel", FarHeadland), ("Harborlight Central", Station),
                ("Spawn Pier House Interior", PierHouseInterior), ("Lobby Interior", LobbyInterior), ("Media Lounge Interior", MediaLoungeInterior), ("Bedroom Interior", BedroomInterior), ("Connect the Doors", ConnectDoors),
            };
            var failed = new List<string>();
            for (int i = 0; i < steps.Length; i++)
            {
                EditorUtility.DisplayProgressBar("Build Harborlight Loft", steps[i].name, i / (float)steps.Length);
                try { steps[i].build(); }
                catch (Exception e) { failed.Add(steps[i].name); Debug.LogError("[RBI Harborlight Loft] " + steps[i].name + " failed; the other parts are still built.\n" + e); }
            }
            EditorUtility.ClearProgressBar();
            Undo.CollapseUndoOperations(group);
            if (failed.Count > 0)
                EditorUtility.DisplayDialog("Build Harborlight Loft", "These parts failed (the rest were built): " + string.Join(", ", failed) +
                                            ". The Console has the details; please send them to the package's issues page.", "OK");
            Done(Root().gameObject, "Built the harbour" + (failed.Count > 0 ? " except " + string.Join(", ", failed) : "") + ". Next: add RBI Atmos's daylight and sky (EDX Assets > Atmos) for Harborlight's dusk, " +
                                    "then bake the lighting.");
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
            // The far water: a ring from the sea's outline (corners included, so nothing overlaps) out to 1.5 km, so the world's
            // edge never shows; the fog takes it into the sky. As the original world's FarWater_Ring did.
            {
                const float X0 = -220f, X1 = 220f, Z0 = -260f, Z1 = 12f, Rout = 1500f;
                Vector3 c = new Vector3((X0 + X1) * 0.5f, WaterY, (Z0 + Z1) * 0.5f);
                var angs = new List<float>();
                for (int i = 0; i < 96; i++) angs.Add(i * 360f / 96f);
                foreach (Vector2 cc in new[] { new Vector2(X0, Z0), new Vector2(X1, Z0), new Vector2(X1, Z1), new Vector2(X0, Z1) })
                    angs.Add((Mathf.Atan2(cc.x - c.x, cc.y - c.z) * Mathf.Rad2Deg + 360f) % 360f);
                angs.Sort();
                var far = new Multi(); MeshBuilder fb = far.Use(Std("Mat_Harbour_FarWater", new Color(0.12f, 0.16f, 0.22f), 0.7f, 0f, null));
                float ex = (X1 - X0) * 0.5f, ez = (Z1 - Z0) * 0.5f;
                var inner = new List<int>(); var outer = new List<int>();
                foreach (float a in angs)
                {
                    Vector3 d = new Vector3(Mathf.Sin(a * Mathf.Deg2Rad), 0f, Mathf.Cos(a * Mathf.Deg2Rad));
                    float tx = Mathf.Abs(d.x) > 1e-5f ? ex / Mathf.Abs(d.x) : 1e9f, tz = Mathf.Abs(d.z) > 1e-5f ? ez / Mathf.Abs(d.z) : 1e9f;
                    Vector3 pi = c + d * Mathf.Min(tx, tz), po = c + d * Rout;
                    inner.Add(fb.Vert(pi, Vector3.up, new Vector2(pi.x, pi.z) * 0.01f)); outer.Add(fb.Vert(po, Vector3.up, new Vector2(po.x, po.z) * 0.01f));
                }
                for (int i = 0; i < angs.Count; i++) { int j = (i + 1) % angs.Count; fb.Quad(inner[i], outer[i], outer[j], inner[j]); }
                GameObject fg = EmitFar(far, part.transform, "HL_FarWater");
                if (fg != null) fg.GetComponent<MeshRenderer>().lightProbeUsage = LightProbeUsage.Off;
            }
            Done(part, "Harbour Water: one sea plane for the harbour and the open sea (x ±220, z -260 to 12) at y " + WaterY +
                       ", and the far water out to 1.5 km so the world's edge never shows. Swap Mat_Harbour_Sea for your favourite water shader if you have one.");
        }

        // ------------------------------------------------------------ pier

        struct Rect2 { public float x0, x1, z0, z1; public Rect2(float a, float b, float c, float d) { x0 = a; x1 = b; z0 = c; z1 = d; } }

        static List<Rect2> PierRects()
        {
            var r = new List<Rect2>();
            foreach (Vector4 p in Pavilions)
                r.Add(new Rect2(p.x - p.z - PierLip, p.x + p.z + PierLip, p.y - p.w - PierLip, p.y + p.w + PierLip));
            float hw = WalkWidth * 0.5f;
            Vector4 lobby = Pavilions[0], media = Pavilions[1], bed = Pavilions[2];
            r.Add(new Rect2(media.x + media.z + PierLip, lobby.x - lobby.z - PierLip, -hw, hw));          // lobby to the Media Lounge
            r.Add(new Rect2(lobby.x + lobby.z + PierLip, bed.x - bed.z - PierLip, -hw, hw));              // lobby to the Bedroom
            return r;
        }

        [MenuItem(Menu + "Harbour Pier", false, 21)]
        public static void Pier()
        {
            var part = Part("Harbour Pier");
            // Submeshes: 0 slate deck, 1 coping, 2 timber piles, 3 bollard metal, 4 bollard glow, 5 the deck's wet stone sides.
            var b = new B.Builder(6);
            var rects = PierRects();
            foreach (Rect2 r in rects)
            {
                float cx = (r.x0 + r.x1) * 0.5f, cz = (r.z0 + r.z1) * 0.5f, sx = r.x1 - r.x0, sz = r.z1 - r.z0;
                b.Box(0, new Vector3(cx, DeckTop - 0.2f, cz), new Vector3(sx, 0.4f, sz), true);
                // The deck's sides: a darker wet stone face down to the sea, just proud of the deck's own sides.
                float fy = (DeckTop - 0.06f + WaterY - 0.1f) * 0.5f, fh = DeckTop - 0.06f - (WaterY - 0.1f);
                b.Box(5, new Vector3(cx, fy, r.z0 - 0.01f), new Vector3(sx + 0.04f, fh, 0.02f));
                b.Box(5, new Vector3(cx, fy, r.z1 + 0.01f), new Vector3(sx + 0.04f, fh, 0.02f));
                b.Box(5, new Vector3(r.x0 - 0.01f, fy, cz), new Vector3(0.02f, fh, sz));
                b.Box(5, new Vector3(r.x1 + 0.01f, fy, cz), new Vector3(0.02f, fh, sz));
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
                TexMat("Mat_Pier_SlateFlags", FlagstoneTex("Tex_Pier_SlateFlags", new Color(0.40f, 0.40f, 0.41f), 2, 151), 1f / 1.2f, 1f / 1.2f, 0.3f),
                TexMat("Mat_Pier_CopingStone", StoneSpeckleTex("Tex_Pier_CopingStone", new Color(0.58f, 0.56f, 0.52f), 153), 1f, 1f, 0.2f), Aged("Pier Piles", Timber, 0.7f),
                Plain("Bollard Charcoal", Charcoal, 0.45f, 0.6f), Glow("Bollard Amber", Amber, 1.6f),
                Std("Mat_Pier_WetStoneSides", new Color(0.10f, 0.10f, 0.10f), 0.7f, 0f, null),
            }, true);
            Done(part, "Harbour Pier: slate deck under the lobby (at the origin), the Media Lounge (x -35) and the Bedroom (x +35), 1.6 m " +
                       "round each, with walkways between them, coping, timber piles and amber bollards. Walkable.");
        }

        // ------------------------------------------------------------ quay and promenade

        // Quay and Promenade lives in RBIHarborlightWaterfront.cs.

        // ------------------------------------------------------------ quay steps

        [MenuItem(Menu + "Quay Steps", false, 23)]
        public static void Steps()
        {
            var part = Part("Quay Steps").transform;
            Mats m = Materials();
            for (int i = 0; i < 2; i++)
            {
                float sgn = i == 0 ? -1f : 1f;
                Vector4 p = Pavilions[i == 0 ? 1 : 2];
                float outer = sgn < 0 ? p.x - p.z - PierLip : p.x + p.z + PierLip, deckZ1 = p.y + p.w + PierLip;
                Flight(part, m, sgn, StepsX[i], outer, deckZ1);
            }
            Done(part.gameObject, "Quay Steps: a stone flight along the quay wall beside each suite's deck, from a bottom landing joined to the " +
                                  "deck by a slate jetty up to a top landing flush with the coping and a gap in the railing; an iron handrail, a " +
                                  "lamp at the top, a lantern and a life ring at the bottom. Walkable.");
        }

        const float Tread = 0.28f, StepWidth = 1.2f, GapHalf = 0.6f, LandingLen = 1.6f;
        const int Risers = 10;

        /// One flight, as the original world's (CozyHarbourLayoutStepsRoofs): along the quay wall, rising away from the deck.
        static void Flight(Transform part, Mats m, float s, float g, float outer, float deckZ1)
        {
            Transform t = Child(part, s < 0 ? "Steps by the Media Lounge" : "Steps by the Bedroom");
            float y0 = DeckTop, yTop = LandY, zq = QuayZ;
            float r = (yTop - y0) / Risers, run = Tread * (Risers - 1);
            float xs = g - s * (GapHalf + run), xl = xs - s * LandingLen, xTopEnd = g + s * GapHalf;
            float zw = zq - 0.004f, zo = zq - StepWidth;
            Material brick = Plain("Quay Brick", new Color(0.36f, 0.22f, 0.18f), 0.15f);
            var st = new Multi();
            BX(st.Use(brick), xl, xs, -1.2f, y0 - 0.05f, zo, zw); BX(st.Use(m.quayStone), xl, xs, y0 - 0.05f, y0, zo, zw);
            for (int i = 1; i < Risers; i++)
            {
                float xa = xs + s * (i - 1) * Tread, xb = xs + s * i * Tread, yi = y0 + i * r;
                BX(st.Use(brick), xa, xb, -1.2f, yi - 0.05f, zo, zw);
                BX(st.Use(m.quayStone), xa - s * 0.025f, xb, yi - 0.05f, yi, zo - 0.025f, zw);
            }
            BX(st.Use(brick), xs + s * run, xTopEnd, -1.2f, yTop - 0.05f, zo, zw);
            BX(st.Use(m.quayStone), xs + s * run - s * 0.025f, xTopEnd, yTop - 0.05f, yTop, zo - 0.025f, zw);
            GameObject stone = EmitNear(st, t, "HL_QuaySteps_" + (s < 0 ? "Media" : "Bedroom") + "_Stone", true);
            if (stone != null) stone.AddComponent<MeshCollider>().sharedMesh = stone.GetComponent<MeshFilter>().sharedMesh;
            // The slate jetty from the deck to the bottom landing.
            float jx0 = Mathf.Min(xl, xs), jx1 = Mathf.Max(xl, xs);
            if (s > 0 && jx0 > outer - 1.3f) jx0 = outer - 1.4f;
            if (s < 0 && jx1 < outer + 1.3f) jx1 = outer + 1.4f;
            float jz0 = deckZ1 + 0.004f;
            var jt = new Multi();
            BX(jt.Use(Plain("Pier Slate", Slate, 0.32f)), jx0, jx1, y0 - 0.08f, y0, jz0, zo);
            BX(jt.Use(Plain("Pier Fascia", new Color(0.085f, 0.09f, 0.095f), 0.2f)), jx0 + 0.02f, jx1 - 0.02f, -0.75f, y0 - 0.08f, jz0, zo - 0.02f);
            Material coping = Plain("Pier Coping", SlateLight, 0.25f);
            BX(jt.Use(coping), jx0, jx0 + 0.12f, y0, y0 + 0.1f, jz0, zo); BX(jt.Use(coping), jx1 - 0.12f, jx1, y0, y0 + 0.1f, jz0, zo);
            GameObject jetty = EmitNear(jt, t, "HL_QuaySteps_" + (s < 0 ? "Media" : "Bedroom") + "_Jetty", true);
            if (jetty != null) jetty.AddComponent<MeshCollider>().sharedMesh = jetty.GetComponent<MeshFilter>().sharedMesh;
            // A black iron handrail on the water side, round the flight and the top landing.
            System.Func<float, float> Surf = x => { float d = s * (x - xs); if (d < 0f) return y0; if (d >= run) return yTop; return y0 + (Mathf.Floor(d / Tread) + 1) * r; };
            System.Func<float, float> Rail = x => { float d = s * (x - xs); if (d < 0f) return y0 + 0.9f; if (d >= run) return yTop + 0.9f; return y0 + r + d * (r / Tread) + 0.9f; };
            float zh = zo + 0.06f, xc = xTopEnd - s * 0.05f;
            var hr = new Multi();
            MeshBuilder ir = hr.Use(Plain("Railing Iron", Charcoal, 0.4f, 0.6f));
            float[] px = { xs - s * 0.25f, xs + s * 0.14f, xs + s * run * 0.5f, xs + s * (run + 0.12f), xc };
            foreach (float x in px) Rod(ir, new Vector3(x, Surf(x), zh), new Vector3(x, Rail(x) + 0.02f, zh), 0.022f, 6);
            Rod(ir, new Vector3(xc, yTop, zw - 0.06f), new Vector3(xc, yTop + 0.92f, zw - 0.06f), 0.022f, 6);
            foreach (float dy in new[] { 0f, -0.45f })
            {
                Vector3 a = new Vector3(px[0], Rail(px[0]) + dy, zh), b = new Vector3(xs, y0 + r + 0.9f + dy, zh), c = new Vector3(xs + s * run, Rail(xs + s * run) + dy, zh);
                Vector3 d = new Vector3(xc, yTop + 0.9f + dy, zh), e = new Vector3(xc, yTop + 0.9f + dy, zw - 0.06f);
                Rod(ir, a, b, 0.024f, 6); Rod(ir, b, c, 0.024f, 6); Rod(ir, c, d, 0.024f, 6); Rod(ir, d, e, 0.024f, 6);
            }
            EmitNear(hr, t, "HL_QuaySteps_" + (s < 0 ? "Media" : "Bedroom") + "_Handrail", false);
            // A lamp at the top beside the gap, a lantern and a red and white life ring at the bottom.
            var lp = new Multi(); var lr = new Multi();
            Vector3 lb = new Vector3(g + s * (GapHalf + 0.38f), yTop, zq + 0.3f);
            MeshBuilder ci = lp.Use(m.castIron);
            ci.Push(Matrix4x4.Translate(lb), () => { ci.Cylinder(0.11f, 0.09f, 0f, 0.16f, 10); ci.Cylinder(0.045f, 0.04f, 0.16f, 1.55f, 8); });
            Lamp(lp, m, lb + Vector3.up * 1.55f, -s);
            Lamp(lp, m, new Vector3(xl + s * 0.22f, y0, zw - 0.22f), s);
            EmitGlow(lp, t, "HL_QuaySteps_" + (s < 0 ? "Media" : "Bedroom") + "_Lamps");
            Vector3 rc = new Vector3(xs - s * 0.75f, y0 + 1.25f, zw - 0.075f);
            Material red = Plain("Life Ring Red", new Color(0.78f, 0.10f, 0.08f), 0.3f), white = Plain("Life Ring White", new Color(0.93f, 0.91f, 0.87f), 0.3f);
            for (int i = 0; i < 8; i++) ArcTorus(lr.Use(i % 2 == 0 ? red : white), rc, 0.30f, 0.06f, i * Mathf.PI / 4f, (i + 1) * Mathf.PI / 4f, 2, 6);
            BX(lr.Use(m.castIron), rc.x - 0.04f, rc.x + 0.04f, rc.y + 0.24f, rc.y + 0.40f, zw - 0.06f, zw);
            EmitNear(lr, t, "HL_QuaySteps_" + (s < 0 ? "Media" : "Bedroom") + "_LifeRing", false);
        }

        static void BX(MeshBuilder mb, float xa, float xb, float ya, float yb, float za, float zb) { Bx(mb, new Vector3(xa, ya, za), new Vector3(xb, yb, zb)); }

        /// A partial torus in the XY plane (a ring facing ±z) from angle a0 to a1.
        static void ArcTorus(MeshBuilder mb, Vector3 c, float R, float r, float a0, float a1, int seg, int prof)
        {
            int start = mb.v.Count;
            for (int i = 0; i <= seg; i++)
            {
                float a = Mathf.Lerp(a0, a1, i / (float)seg);
                Vector3 dir = new Vector3(Mathf.Cos(a), Mathf.Sin(a), 0f);
                for (int j = 0; j <= prof; j++)
                {
                    float b = j * Mathf.PI * 2f / prof;
                    Vector3 n = dir * Mathf.Cos(b) + Vector3.forward * Mathf.Sin(b);
                    mb.Vert(c + dir * R + n * r, n, new Vector2(i / (float)seg, j / (float)prof));
                }
            }
            for (int i = 0; i < seg; i++)
                for (int j = 0; j < prof; j++)
                {
                    int a = start + i * (prof + 1) + j;
                    mb.Quad(a, a + prof + 1, a + prof + 2, a + 1);
                }
        }

        /// A boardwalk lantern on a post at b: collar, slim pole, scroll arm, cap and a warm diffuser.
        public static void Lamp(Multi lp, Mats m, Vector3 b, float side)
        {
            MeshBuilder ir = lp.Use(m.castIron);
            ir.Push(Matrix4x4.Translate(b), () =>
            {
                ir.Cylinder(0.07f, 0.06f, 0f, 0.10f, 6);
                ir.Cylinder(0.028f, 0.024f, 0.10f, 1.05f, 6, false);
                ir.Box(new Vector3(0f, 1.07f, 0f), new Vector3(0.06f, 0.05f, 0.06f));
            });
            Vector3 armEnd = b + new Vector3(side * 0.28f, 0.98f, 0f);
            Rod(ir, b + new Vector3(0f, 0.98f, 0f), armEnd, 0.013f, 4);
            Rod(ir, b + new Vector3(0f, 0.82f, 0f), armEnd - new Vector3(side * 0.10f, 0f, 0f), 0.010f, 4);
            ir.Push(Matrix4x4.Translate(armEnd + Vector3.down * 0.02f), () => { ir.Cylinder(0.12f, 0.03f, 0f, 0.07f, 6); ir.Cylinder(0.115f, 0.115f, -0.02f, 0f, 6, false); });
            MeshBuilder gl = lp.Use(m.glow);
            gl.Push(Matrix4x4.Translate(armEnd + Vector3.down * 0.13f), () => gl.Cylinder(0.07f, 0.085f, 0f, 0.11f, 6));
        }
    }
}
#endif
