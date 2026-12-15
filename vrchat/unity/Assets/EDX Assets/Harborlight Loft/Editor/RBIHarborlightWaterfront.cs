// RBI Harborlight Loft: the quay, the promenade, the waterfront road and the town's streets, by Maddie/Matta (E_DX).
// MIT licence: see LICENSE.md in the package.
// Rebuilt to the original world's waterfront layout (its sizes and positions read from the world's scene; the base harbour
// asset it used is not included): a coursed granite quay wall the full width of the harbour with separate copestones, a weed
// band at the waterline, mooring rings, bollards and steel ladders; flagstone pavements, granite kerbs, the asphalt road with
// its yellow centre dashes; the railing; the 48 two-sided streetlights at their original spots; the original 18 promenade trees and
// four benches; and the town's streets (pavement round every block, asphalt between). Every texture is generated.
#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using B = RBI.UnXCity.RBIUnXCityBuilder;
using static RBI.Harborlight.HL;

namespace RBI.Harborlight
{
    public static partial class RBIHarborlightBuilder
    {
        const float QuayHalf = 130f, QuayFaceZ = 11.38f, KerbNear = 14.51f, KerbFar = 21.95f, CityPaveZ1 = 25.05f;

        // The original's streetlights (x, z, side: 0 waterfront facing the road, 1 town side facing the road).
        static readonly Vector3[] Streetlights =
        {
            new Vector3(-118.45f, 13.92f, 0), new Vector3(-107.45f, 13.92f, 0), new Vector3(-96.45f, 13.92f, 0), new Vector3(-85.45f, 13.91f, 0), new Vector3(-74.45f, 13.9f, 0),
            new Vector3(-63.45f, 13.9f, 0), new Vector3(-52.45f, 13.89f, 0), new Vector3(-41.45f, 13.88f, 0), new Vector3(-30.45f, 13.87f, 0), new Vector3(-25.91f, 13.09f, 0),
            new Vector3(-14.91f, 13.08f, 0), new Vector3(-3.91f, 13.07f, 0), new Vector3(7.09f, 13.07f, 0), new Vector3(18.09f, 13.06f, 0), new Vector3(29.09f, 13.05f, 0),
            new Vector3(40.09f, 13.04f, 0), new Vector3(48.02f, 13.09f, 0), new Vector3(59.02f, 13.08f, 0), new Vector3(70.02f, 13.07f, 0), new Vector3(81.02f, 13.07f, 0),
            new Vector3(92.02f, 13.06f, 0), new Vector3(103.02f, 13.05f, 0), new Vector3(114.02f, 13.04f, 0), new Vector3(125.02f, 13.04f, 0),
            new Vector3(-118.56f, 23.83f, 1), new Vector3(-107.56f, 23.83f, 1), new Vector3(-96.56f, 23.83f, 1), new Vector3(-85.57f, 23.63f, 1), new Vector3(-74.57f, 23.43f, 1),
            new Vector3(-63.57f, 23.24f, 1), new Vector3(-52.57f, 23.04f, 1), new Vector3(-41.57f, 22.85f, 1), new Vector3(-30.57f, 22.65f, 1), new Vector3(-26.02f, 23.0f, 1),
            new Vector3(-15.03f, 22.8f, 1), new Vector3(-4.03f, 22.6f, 1), new Vector3(6.97f, 22.41f, 1), new Vector3(17.97f, 22.21f, 1), new Vector3(28.97f, 22.02f, 1),
            new Vector3(39.97f, 21.82f, 1), new Vector3(47.91f, 23.0f, 1), new Vector3(58.9f, 22.8f, 1), new Vector3(69.9f, 22.6f, 1), new Vector3(80.9f, 22.41f, 1),
            new Vector3(91.9f, 22.21f, 1), new Vector3(102.9f, 22.02f, 1), new Vector3(113.9f, 21.82f, 1), new Vector3(124.9f, 21.82f, 1),
        };

        // The original's promenade trees (x, scale, yaw) at z 13.52, and its benches (x) at z 12.64.
        static readonly Vector3[] PromTrees =
        {
            new Vector3(-90.19f, 0.9f, 0f), new Vector3(-79.19f, 1.02f, 67f), new Vector3(-68.19f, 1.14f, 134f), new Vector3(-57.19f, 0.9f, -159f), new Vector3(-46.19f, 1.02f, -92f), new Vector3(-35.19f, 1.14f, -25f),
            new Vector3(-27.5f, 0.9f, 0f), new Vector3(-16.5f, 1.02f, 67f), new Vector3(-5.5f, 1.14f, 134f), new Vector3(5.5f, 0.9f, -159f), new Vector3(16.5f, 1.02f, -92f), new Vector3(27.5f, 1.14f, -25f),
            new Vector3(34f, 0.9f, 0f), new Vector3(45f, 1.02f, 67f), new Vector3(56f, 1.14f, 134f), new Vector3(67f, 0.9f, -159f), new Vector3(78f, 1.02f, -92f), new Vector3(89f, 1.14f, -25f),
        };
        static readonly float[] PromBenches = { -14f, -2f, 11f, 24f };

        sealed class WfMats { public Material granite, cope, weed, flags, cityFlags, kerb, asphalt, paint, iron, glow, ground, bench; }

        static WfMats WaterfrontMaterials()
        {
            Mats hm = Materials();
            var m = new WfMats
            {
                granite = TexMat("Mat_HL_QuayGranite", QuayGraniteTex(), 1f / 4f, 1f / 2f, 0.12f),
                cope = TexMat("Mat_HL_Copestone", StoneSpeckleTex("Tex_HL_Copestone", new Color(0.40f, 0.38f, 0.36f), 91), 1f / 1.2f, 1f / 1.2f, 0.2f),
                weed = Std("Mat_HL_QuayWeedBand", new Color(0.05f, 0.07f, 0.05f), 0.75f, 0f, null),
                flags = TexMat("Mat_HL_Flagstones", FlagstoneTex("Tex_HL_Flagstones", new Color(0.40f, 0.39f, 0.37f), 2, 93), 1f / 1.2f, 1f / 1.2f, 0.18f),
                cityFlags = TexMat("Mat_HL_CityPaving", FlagstoneTex("Tex_HL_CityPaving", new Color(0.36f, 0.35f, 0.34f), 3, 95), 1f / 1.35f, 1f / 1.35f, 0.15f),
                kerb = TexMat("Mat_HL_GraniteKerb", StoneSpeckleTex("Tex_HL_GraniteKerb", new Color(0.46f, 0.45f, 0.44f), 97), 1f / 1.0f, 1f / 1.0f, 0.25f),
                asphalt = TexMat("Mat_HL_Asphalt", AsphaltTex(), 1f / 4f, 1f / 4f, 0.22f),
                paint = Std("Mat_HL_RoadPaintYellow", new Color(0.86f, 0.68f, 0.20f), 0.3f, 0f, null),
                iron = hm.castIron, glow = Std("Mat_HL_Streetlight2700K", new Color(1f, 0.86f, 0.66f), 0.6f, 0f, null),
                ground = Std("Mat_HL_FillGround", new Color(0.16f, 0.17f, 0.15f), 0.1f, 0f, null),
                bench = Std("Mat_HL_BenchTimber", new Color(0.36f, 0.24f, 0.15f), 0.3f, 0f, null),
            };
            Emissive(m.glow, new Color(1.6f, 1.15f, 0.68f), null);
            return m;
        }

        // ------------------------------------------------------------ generated textures

        /// Coursed granite ashlar: 0.5 m courses, blocks 0.8-1.5 m, each with its own tone, thin mortar, rain streaks.
        static Texture2D QuayGraniteTex()
        {
            const int W = 512, H = 256; const float mW = 4f, mH = 2f;   // the texture covers 4 m x 2 m
            var px = new Color[W * H];
            var edges = new List<float>[4];
            var rnd = new System.Random(81);
            for (int r = 0; r < 4; r++)
            {
                edges[r] = new List<float> { 0f };
                float x = (float)rnd.NextDouble() * 0.6f;
                while (x < mW - 0.6f) { edges[r].Add(x); x += 0.8f + (float)rnd.NextDouble() * 0.7f; }
                edges[r].Add(mW);
            }
            for (int y = 0; y < H; y++)
                for (int x = 0; x < W; x++)
                {
                    float mx = (x + 0.5f) / W * mW, my = (y + 0.5f) / H * mH;
                    int row = Mathf.Min(3, Mathf.FloorToInt(my / 0.5f)); float fy = my - row * 0.5f;
                    List<float> e = edges[row]; int k = 0; while (k + 1 < e.Count && e[k + 1] <= mx) k++;
                    float dx = Mathf.Min(mx - e[k], e[Mathf.Min(k + 1, e.Count - 1)] - mx);
                    bool mortar = fy < 0.015f || fy > 0.485f || (dx < 0.012f && e[k] > 0f);
                    float tone = Hash(k, row, 82), n = TF((x + 0.5f) / W, (y + 0.5f) / H, 32, 3, 83), streak = TF((x + 0.5f) / W, 0.3f, 64, 2, 84);
                    Color c = Color.Lerp(new Color(0.33f, 0.32f, 0.31f), new Color(0.47f, 0.45f, 0.42f), tone) * (0.85f + 0.25f * n) * (0.92f + 0.08f * streak);
                    if (mortar) c = new Color(0.22f, 0.21f, 0.2f);
                    c.a = 1f; px[y * W + x] = c;
                }
            return SaveTex("Tex_HL_QuayGranite", W, H, px, TextureWrapMode.Repeat, false);
        }

        /// Square flags (n x n per tile), each with its own tone and fine grain, dark joints.
        static Texture2D FlagstoneTex(string name, Color baseCol, int n, int seed)
        {
            const int N = 256;
            var px = new Color[N * N];
            for (int y = 0; y < N; y++)
                for (int x = 0; x < N; x++)
                {
                    float u = (x + 0.5f) / N * n, v = (y + 0.5f) / N * n;
                    int i = Mathf.FloorToInt(u), j = Mathf.FloorToInt(v); float fu = u - i, fv = v - j;
                    bool joint = fu < 0.02f || fv < 0.02f;
                    float tone = Hash(i, j, seed), grain = TF((x + 0.5f) / N, (y + 0.5f) / N, 48, 3, seed + 1);
                    Color c = baseCol * (0.82f + 0.3f * tone) * (0.88f + 0.22f * grain);
                    if (joint) c = baseCol * 0.45f;
                    c.a = 1f; px[y * N + x] = c;
                }
            return SaveTex(name, N, N, px, TextureWrapMode.Repeat, false);
        }

        static Texture2D StoneSpeckleTex(string name, Color baseCol, int seed)
        {
            const int N = 128;
            var px = new Color[N * N];
            for (int y = 0; y < N; y++)
                for (int x = 0; x < N; x++)
                {
                    float g = TF((x + 0.5f) / N, (y + 0.5f) / N, 24, 3, seed), s = Hash(x, y, seed + 1);
                    Color c = baseCol * (0.85f + 0.25f * g) * (s > 0.93f ? 1.25f : s < 0.06f ? 0.7f : 1f);
                    c.a = 1f; px[y * N + x] = c;
                }
            return SaveTex(name, N, N, px, TextureWrapMode.Repeat, false);
        }

        /// Worn asphalt: dark aggregate speckle, soft patches and a faint wheel polish.
        static Texture2D AsphaltTex()
        {
            const int N = 256;
            var px = new Color[N * N];
            for (int y = 0; y < N; y++)
                for (int x = 0; x < N; x++)
                {
                    float patch = TF((x + 0.5f) / N, (y + 0.5f) / N, 6, 3, 101), g = TF((x + 0.5f) / N, (y + 0.5f) / N, 96, 2, 102), s = Hash(x, y, 103);
                    float v = 0.085f * (0.85f + 0.3f * patch) * (0.9f + 0.2f * g) * (s > 0.9f ? 1.5f : 1f);
                    px[y * N + x] = new Color(v, v, v * 1.06f, 1f);
                }
            return SaveTex("Tex_HL_Asphalt", N, N, px, TextureWrapMode.Repeat, false);
        }

        // ------------------------------------------------------------ the part

        [MenuItem(Menu + "Quay and Promenade", false, 22)]
        public static void Promenade()
        {
            var part = Part("Quay and Promenade").transform;
            WfMats m = WaterfrontMaterials();
            float rx = TunnelEnd, ry = TunnelPortalX;

            // ---- the quay wall, its copestones and the weed band
            var wall = new Multi(); MeshBuilder wb = wall.mb;
            wall.Use(m.granite); wb.Box(new Vector3(0, (QuayTop - 3.0f) * 0.5f, QuayFaceZ + 0.6f), new Vector3(2f * QuayHalf, QuayTop + 3.0f, 1.2f));
            wall.Use(m.cope);
            var rnd = new System.Random(4401);
            for (float x = -QuayHalf; x < QuayHalf - 0.01f; x += 1.2f)
            {
                float dy = ((float)rnd.NextDouble() - 0.5f) * 0.012f;
                wb.Box(new Vector3(x + 0.6f, QuayTop + 0.09f + dy, (QuayFaceZ - 0.16f + SidewalkZ0) * 0.5f), new Vector3(1.19f, 0.18f, SidewalkZ0 - (QuayFaceZ - 0.16f)));
            }
            wall.Use(m.weed);
            {
                int prevB = -1, prevT = -1; float z = QuayFaceZ - 0.003f;
                for (float x = -QuayHalf; x <= QuayHalf + 0.01f; x += 0.8f)
                {
                    float top = WaterY + 0.35f + 0.3f * Fbm(x * 0.15f, 3.7f, 3, 451);
                    int bv = wb.Vert(new Vector3(x, WaterY - 0.6f, z), Vector3.back, new Vector2(x, 0f)), tv = wb.Vert(new Vector3(x, top, z), Vector3.back, new Vector2(x, 1f));
                    if (prevB >= 0) wb.Quad(prevB, bv, tv, prevT);
                    prevB = bv; prevT = tv;
                }
            }
            GameObject wallGo = EmitNear(wall, part, "HL_QuayWall", true);
            wallGo.AddComponent<MeshCollider>().sharedMesh = wallGo.GetComponent<MeshFilter>().sharedMesh;

            // ---- mooring rings, bollards and ladders on the quay
            var fit = new Multi(); MeshBuilder fb = fit.Use(m.iron);
            System.Func<float, bool> clearOfSteps = x => { foreach (float sx in StepsX) if (Mathf.Abs(x - sx) < 4f) return false; return Mathf.Abs(x - BridgeX) > 4f; };
            for (float x = -QuayHalf + 6f; x < QuayHalf - 6f; x += 9f)
                if (clearOfSteps(x))
                {
                    fb.Box(new Vector3(x, QuayTop - 0.35f, QuayFaceZ - 0.02f), new Vector3(0.12f, 0.12f, 0.06f));
                    fb.Push(Matrix4x4.TRS(new Vector3(x, QuayTop - 0.52f, QuayFaceZ - 0.05f), Quaternion.Euler(0f, 0f, 0f), Vector3.one), () =>
                    {
                        const int seg = 12; const float R = 0.13f, r = 0.018f;
                        Vector3 prev = new Vector3(R, 0f, 0f);
                        for (int i = 1; i <= seg; i++) { float a = i * Mathf.PI * 2f / seg; Vector3 p = new Vector3(Mathf.Cos(a) * R, Mathf.Sin(a) * R, -0.02f * Mathf.Abs(Mathf.Sin(a))); Rod(fb, prev, p, r, 5); prev = p; }
                    });
                }
            for (float x = -QuayHalf + 10.5f; x < QuayHalf - 6f; x += 18f)
                if (clearOfSteps(x))
                    fb.Push(Matrix4x4.Translate(new Vector3(x, QuayTop + 0.18f, (QuayFaceZ + 11.8f) * 0.5f)), () =>
                        fb.Lathe(new[] { new Vector2(0.16f, 0f), new Vector2(0.15f, 0.08f), new Vector2(0.11f, 0.12f), new Vector2(0.10f, 0.42f), new Vector2(0.16f, 0.48f), new Vector2(0.15f, 0.56f), new Vector2(0f, 0.58f) }, 12));
            for (float x = -QuayHalf + 20f; x < QuayHalf - 10f; x += 40f)
            {
                float lx = clearOfSteps(x) ? x : x + 9f;
                float zL = QuayFaceZ - 0.12f, y0 = WaterY - 1.2f, y1 = QuayTop + 0.7f;
                foreach (float s in new[] { -0.22f, 0.22f })
                {
                    Rod(fb, new Vector3(lx + s, y0, zL), new Vector3(lx + s, QuayTop + 0.1f, zL), 0.022f, 6);
                    Rod(fb, new Vector3(lx + s, QuayTop + 0.1f, zL), new Vector3(lx + s, y1, (QuayFaceZ + 11.8f) * 0.5f), 0.022f, 6);   // the hoops over the copestone
                }
                for (float y = y0 + 0.2f; y < QuayTop; y += 0.3f) Rod(fb, new Vector3(lx - 0.22f, y, zL), new Vector3(lx + 0.22f, y, zL), 0.016f, 5);
            }
            EmitNear(fit, part, "HL_QuayFittings", false);

            // ---- the fill, pavements, kerbs, road and markings
            var road = new Multi(); MeshBuilder rb = road.mb;
            road.Use(m.ground);
            rb.Box(new Vector3(0, (QuayTop - 0.1f - 2.5f) * 0.5f, (QuayFaceZ + 1.2f + LandZ1) * 0.5f), new Vector3(2f * ry, QuayTop - 0.1f + 2.5f, LandZ1 - QuayFaceZ - 1.2f));
            road.Use(m.flags);
            rb.Box(new Vector3(0, LandY - 0.08f, (SidewalkZ0 + KerbNear - 0.12f) * 0.5f), new Vector3(2f * rx, 0.16f, KerbNear - 0.12f - SidewalkZ0));
            road.Use(m.cityFlags);
            rb.Box(new Vector3(0, LandY - 0.08f, (KerbFar + 0.12f + CityPaveZ1) * 0.5f), new Vector3(2f * rx, 0.16f, CityPaveZ1 - KerbFar - 0.12f));
            road.Use(m.kerb);
            foreach (float z in new[] { KerbNear, KerbFar }) rb.Box(new Vector3(0, CurbTop - 0.1f, z), new Vector3(2f * rx, 0.2f, 0.24f));
            road.Use(m.asphalt);
            rb.Box(new Vector3(0, RoadTop - 0.07f, (KerbNear + KerbFar) * 0.5f), new Vector3(2f * rx, 0.14f, KerbFar - KerbNear - 0.24f));
            road.Use(m.paint);
            float midZ = (KerbNear + KerbFar) * 0.5f;
            for (float x = -rx + 1f; x < rx - 3f; x += 4.5f) rb.Box(new Vector3(x + 0.95f, RoadTop + 0.003f, midZ), new Vector3(1.9f, 0.006f, 0.14f));
            GameObject roadGo = EmitNear(road, part, "HL_PromenadeAndRoad", true);
            roadGo.AddComponent<MeshCollider>().sharedMesh = roadGo.GetComponent<MeshFilter>().sharedMesh;

            // ---- the railing along the quay edge (z 12), with gaps at the top of each stair
            var rail = new Multi(); MeshBuilder lb = rail.Use(m.iron);
            const float railZ = 12.0f;
            var gaps = new List<Vector2>();
            foreach (float sx in StepsX) gaps.Add(new Vector2(sx - 0.66f, sx + 0.66f));
            gaps.Add(new Vector2(ry, ry));
            float segStart = -ry;
            foreach (Vector2 g in gaps)
            {
                float a = segStart, e = g.x;
                if (e - a > 0.5f)
                {
                    Rod(lb, new Vector3(a, 2.53f, railZ), new Vector3(e, 2.53f, railZ), 0.035f, 8);
                    Rod(lb, new Vector3(a, 2.11f, railZ), new Vector3(e, 2.11f, railZ), 0.022f, 6);
                    int n = Mathf.Max(1, Mathf.RoundToInt((e - a) / 3.2f));
                    for (int i = 0; i <= n; i++)
                    {
                        float x = Mathf.Lerp(a, e, i / (float)n);
                        lb.Push(Matrix4x4.Translate(new Vector3(x, LandY, railZ)), () => { lb.Cylinder(0.05f, 0.035f, 0f, 0.12f, 8, true); lb.Cylinder(0.035f, 0.035f, 0.12f, 0.88f, 8, false); });
                        lb.Sphere(new Vector3(x, 2.6f, railZ), 0.045f, 8);
                    }
                }
                segStart = g.y;
            }
            GameObject railGo = EmitNear(rail, part, "HL_QuayRailing", false);
            var rc = railGo.AddComponent<BoxCollider>(); rc.center = new Vector3(0f, 2.1f, railZ); rc.size = new Vector3(2f * ry, 0.9f, 0.1f);

            // ---- streetlights: the original's two-sided line, a slim lamp with an arm and a lantern
            var lamps = new Multi(); MeshBuilder pb = lamps.mb;
            var heads = new List<Vector3>();
            foreach (Vector3 s in Streetlights)
            {
                if (Mathf.Abs(s.x - BridgeX) < 3f) continue;
                Quaternion q = Quaternion.Euler(0f, s.z == 0 ? 0f : 180f, 0f);
                Matrix4x4 at = Matrix4x4.TRS(new Vector3(s.x, LandY, s.y), q, Vector3.one);
                pb.Push(at, () =>
                {
                    lamps.Use(m.iron);
                    pb.Cylinder(0.11f, 0.11f, 0f, 0.28f, 10, true);
                    pb.Cylinder(0.075f, 0.075f, 0.24f, 0.44f, 10, true);
                    pb.Cylinder(0.045f, 0.04f, 0.3f, 2.0f, 10, false);
                    pb.Cylinder(0.055f, 0.055f, 1.97f, 2.03f, 10, true);
                    pb.Cylinder(0.03f, 0.03f, 2.0f, 3.66f, 8, false);
                    pb.Sphere(new Vector3(0f, 3.7f, 0f), 0.045f, 8);
                    Rod(pb, new Vector3(0f, 3.37f, 0.03f), new Vector3(0f, 3.70f, 0.22f), 0.02f, 6);
                    Rod(pb, new Vector3(0f, 3.70f, 0.22f), new Vector3(0f, 3.70f, 0.78f), 0.015f, 6);
                    Rod(pb, new Vector3(0f, 3.30f, 0.03f), new Vector3(0f, 3.62f, 0.45f), 0.01f, 5);
                    pb.Box(new Vector3(0f, 3.68f, 0.78f), new Vector3(0.24f, 0.07f, 0.28f));
                    pb.Box(new Vector3(0f, 3.645f, 0.78f), new Vector3(0.25f, 0.01f, 0.29f));
                    lamps.Use(m.glow);
                    pb.Box(new Vector3(0f, 3.58f, 0.78f), new Vector3(0.17f, 0.11f, 0.2f));
                });
                heads.Add(at.MultiplyPoint3x4(new Vector3(0f, 3.5f, 0.78f)));
            }
            GameObject lampGo = EmitNear(lamps, part, "HL_Streetlights", false);
            foreach (Vector3 h in heads)
            {
                if (Mathf.Abs(h.x) > 95f) continue;   // baked lights along the town's front only
                var lg = new GameObject("Streetlight Light");
                lg.transform.SetParent(lampGo.transform, false); lg.transform.position = h;
                var l = lg.AddComponent<Light>();
                l.type = LightType.Point; l.color = new Color(1f, 0.78f, 0.52f); l.range = 8f; l.intensity = 1.2f;
                l.lightmapBakeType = LightmapBakeType.Baked; l.shadows = LightShadows.Soft;
            }

            // ---- the original's promenade trees, in round granite planters, and four benches facing the harbour
            var tb = new B.Builder(3);
            int seed = 11;
            foreach (Vector3 t in PromTrees)
            {
                Vector3 foot = new Vector3(t.x, LandY, 13.52f); float k = t.y;
                tb.Cyl(2, foot + Vector3.up * 0.15f, Vector3.up, 0.75f, 0.15f, 14);
                tb.Cyl(0, foot + Vector3.up * 1.4f * k, Vector3.up, 0.14f * k, 1.4f * k, 8, false);
                Rock(tb, 1, -1, foot + Vector3.up * 2.4f * k, new Vector3(1.6f, 2.3f, 1.6f) * k, seed++, 8, 0.55f, true);
                Rock(tb, 1, -1, foot + new Vector3(0.6f, 2.9f, 0.3f) * k, new Vector3(1.1f, 1.6f, 1.1f) * k, seed++, 7, 0.55f, true);
            }
            Emit(part, "HL_PromenadeTrees", tb, "HL Promenade Trees", new[] { Plain("Bark", Bark, 0.1f), Plain("Leaves", LeafGreen, 0.15f), m.kerb }, false);
            var bench = new Multi(); MeshBuilder bb = bench.mb;
            foreach (float x in PromBenches)
                bb.Push(Matrix4x4.TRS(new Vector3(x, LandY, 12.64f), Quaternion.Euler(0f, 180f, 0f), Vector3.one), () =>
                {
                    bench.Use(m.bench);
                    for (int i = 0; i < 3; i++) bb.Box(new Vector3(0, 0.45f, -0.12f + i * 0.13f), new Vector3(1.8f, 0.04f, 0.11f));
                    for (int i = 0; i < 3; i++) bb.Box(new Vector3(0, 0.62f + i * 0.13f, 0.25f), new Vector3(1.8f, 0.1f, 0.035f));
                    bench.Use(m.iron);
                    foreach (float sx in new[] { -0.75f, 0.75f })
                    {
                        bb.Box(new Vector3(sx, 0.22f, -0.15f), new Vector3(0.05f, 0.44f, 0.05f));
                        bb.Box(new Vector3(sx, 0.5f, 0.24f), new Vector3(0.05f, 1.0f, 0.05f));
                        bb.Box(new Vector3(sx, 0.43f, 0.03f), new Vector3(0.05f, 0.04f, 0.45f));
                        bb.Box(new Vector3(sx, 0.66f, -0.05f), new Vector3(0.04f, 0.04f, 0.35f));
                    }
                });
            EmitNear(bench, part, "HL_PromenadeBenches", false);

            // ---- the town's streets: asphalt between the blocks, a 1.8 m pavement round each (not under the park)
            TownStreets(part, m);

            Done(part.gameObject, "Quay and Promenade: the granite quay wall the full width of the harbour with copestones, a weed band, mooring " +
                                  "rings, bollards and ladders; flagstone pavements, granite kerbs and the asphalt road; the railing; " + heads.Count +
                                  " streetlights on both sides of the road; the promenade trees and benches; and the town's streets. Walkable.");
        }

        static void TownStreets(Transform part, WfMats m)
        {
            float x0 = -TownX, x1 = TownX, z0 = CityPaveZ1, z1 = LandZ1;
            var foot = new List<Rect>();
            for (int i = 0; i + 1 < TownBlocks.Length; i += 2)
            {
                Vector3 c = TownBlocks[i], s = TownBlocks[i + 1];
                foot.Add(Rect.MinMaxRect(c.x - s.x * 0.5f, c.z - s.z * 0.5f, c.x + s.x * 0.5f, c.z + s.z * 0.5f));
            }
            Rect park = Rect.MinMaxRect(PkX0, PkZ0, PkX1, PkZ1);
            var g = new Multi(); MeshBuilder b = g.mb;
            g.Use(m.asphalt);
            b.Box(new Vector3(0f, LandY - 0.15f, (z0 + z1) * 0.5f), new Vector3(x1 - x0, 0.3f, z1 - z0));
            g.Use(m.cityFlags);
            const float cell = 0.9f, w = 1.8f, yp = 0.07f;
            int gx = Mathf.CeilToInt((x1 - x0) / cell), gz = Mathf.CeilToInt((z1 - z0) / cell);
            var occ = new bool[gx, gz];
            for (int i = 0; i < gx; i++)
                for (int j = 0; j < gz; j++)
                {
                    float px = x0 + (i + 0.5f) * cell, pz = z0 + (j + 0.5f) * cell;
                    if (park.Contains(new Vector2(px, pz))) continue;
                    float dmin = 1e9f; bool inside = false;
                    foreach (Rect f in foot)
                    {
                        float dx = Mathf.Max(0f, Mathf.Max(f.xMin - px, px - f.xMax)), dz = Mathf.Max(0f, Mathf.Max(f.yMin - pz, pz - f.yMax));
                        if (dx == 0f && dz == 0f) { inside = true; break; }
                        dmin = Mathf.Min(dmin, Mathf.Sqrt(dx * dx + dz * dz));
                    }
                    occ[i, j] = inside || dmin <= w;
                }
            // Merge runs of pavement cells into slabs (one per run per row), each a shallow box with a kerb edge.
            for (int j = 0; j < gz; j++)
            {
                int i = 0;
                while (i < gx)
                {
                    if (!occ[i, j]) { i++; continue; }
                    int s = i; while (i < gx && occ[i, j]) i++;
                    float rx0 = x0 + s * cell, rx1 = x0 + i * cell, rz0 = z0 + j * cell, rz1 = rz0 + cell;
                    b.Box(new Vector3((rx0 + rx1) * 0.5f, LandY + yp * 0.5f, (rz0 + rz1) * 0.5f), new Vector3(rx1 - rx0, yp, rz1 - rz0));
                }
            }
            GameObject go = EmitNear(g, part, "HL_TownStreets", true);
            go.AddComponent<MeshCollider>().sharedMesh = go.GetComponent<MeshFilter>().sharedMesh;
        }
    }
}
#endif
