// RBI Harborlight Loft: Founders' Green, the harbour park, by Maddie/Matta (E_DX). MIT licence: see LICENSE.md in the package.
// Ported from the original world's park builder (CozySunParkWoodsPark): a small town park behind the promenade's town-side
// pavement (x 46.6..121.4, z 25.4..56) between the tall block on the left and the tunnel hill on the right. A lawn with three
// gentle rises, three curving gravel paths meeting at a plaza round an octagonal bandstand with a slate roof and a lit lantern,
// a clipped hedge along the road with a gate between stone piers, an oval pond with edge rocks, park lamps, benches, flower beds,
// a litter bin, trees screening the town's back walls, the sign, and a light-probe grid. Same layout as the original, raised
// to sit on this package's town slab (y 1.68, the original's was 1.42).
#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using B = RBI.UnXCity.RBIUnXCityBuilder;
using static RBI.Harborlight.HL;

namespace RBI.Harborlight
{
    public static partial class RBIHarborlightBuilder
    {
        const float PkX0 = 46.6f, PkX1 = 121.4f, PkZ0 = 25.35f, PkZ1 = 56f, PkHedgeZ0 = 25.5f, PkHedgeZ1 = 26.2f;
        const float PkPlazaR = 5.6f, PkPathW = 1.8f, PkGateW = 2.2f, PkPondRot = 12f;
        static float PkY => LandY + 0.05f;
        static readonly Vector3 PkC = new Vector3(84f, 0f, 37.5f);
        static readonly Vector2 PkPondC = new Vector2(60f, 40.5f), PkPondR = new Vector2(6.6f, 4.2f);
        static readonly Vector4[] PkMounds = { new Vector4(104f, 29.5f, 10f, 0.95f), new Vector4(52f, 52f, 7.5f, 0.7f), new Vector4(113f, 50f, 7f, 0.55f) };

        sealed class PkPath
        {
            public string name; public Vector2 a, b, c, d; public float w;
            public Vector2 P(float t) { float u = 1 - t; return u * u * u * a + 3 * u * u * t * b + 3 * u * t * t * c + t * t * t * d; }
            public Vector2 T(float t) { float u = 1 - t; Vector2 g = 3 * u * u * (b - a) + 6 * u * t * (c - b) + 3 * t * t * (d - c); return g.sqrMagnitude > 1e-8f ? g.normalized : Vector2.right; }
            public float Len() { float l = 0; Vector2 p = P(0); for (int i = 1; i <= 64; i++) { Vector2 q = P(i / 64f); l += (q - p).magnitude; p = q; } return l; }
        }

        static readonly PkPath[] PkPaths =
        {
            new PkPath { name = "Gate", a = new Vector2(78.6f, 24.6f), b = new Vector2(78.8f, 29.2f), c = new Vector2(81.2f, 31.6f), d = new Vector2(82.4f, 33.0f), w = PkGateW },
            new PkPath { name = "West", a = new Vector2(46.6f, 31.8f), b = new Vector2(58f, 28.8f), c = new Vector2(70f, 33.6f), d = new Vector2(79.0f, 36.0f), w = PkPathW },
            new PkPath { name = "East", a = new Vector2(121.4f, 38.6f), b = new Vector2(112f, 44.5f), c = new Vector2(98f, 41.5f), d = new Vector2(89.2f, 38.6f), w = PkPathW },
        };

        /// The park's ground height (world y): the base plus the three rises.
        static float PkH(float x, float z)
        {
            float h = PkY;
            foreach (Vector4 m in PkMounds) { float d = new Vector2(x - m.x, z - m.y).magnitude / m.z; if (d < 1f) h += m.w * (0.5f + 0.5f * Mathf.Cos(d * Mathf.PI)); }
            return h;
        }

        sealed class PkMats { public Material grass, rise, hedge, gravel, edge, paving, rim, pond, iron, bulb, bench, stone, slate, flower, warmFlower, planter, rock, signWood, brick, trim, glow, awning, chalk; }

        static PkMats ParkMaterials()
        {
            Mats hm = Materials();
            LoftMats lm = LoftMaterials();
            var m = new PkMats
            {
                pond = hm.sea,
                grass = Std("Mat_Park_Lawn", new Color(0.15f, 0.24f, 0.12f), 0.08f, 0f, null),
                rise = Std("Mat_Park_LawnRise", new Color(0.20f, 0.29f, 0.15f), 0.08f, 0f, null),
                edge = Std("Mat_Park_PathEdging", new Color(0.12f, 0.11f, 0.10f), 0.1f, 0f, null),
                paving = TexMat("Mat_Park_Paving", FlagstoneTex("Tex_Park_Paving", new Color(0.56f, 0.53f, 0.47f), 3, 141), 1f / 1.2f, 1f / 1.2f, 0.15f),
                rim = Std("Mat_Park_PondRim", new Color(0.62f, 0.60f, 0.55f), 0.15f, 0f, null),
                warmFlower = Std("Mat_Park_FlowersWarm", new Color(0.86f, 0.42f, 0.18f), 0.2f, 0f, null),
                brick = TexMat("Mat_Cafe_Brick", BrickTex("Tex_PierHouse_Brick"), 1f / 1.2f, 1f / 0.6f, 0.1f),
                trim = Std("Mat_Cafe_WalnutTrim", new Color(0.24f, 0.15f, 0.09f), 0.4f, 0f, null),
                glow = Std("Mat_Cafe_WindowGlow", new Color(1f, 0.82f, 0.56f), 0.6f, 0f, null),
                awning = TexMat("Mat_Cafe_AwningStripes", AwningTex(), 0.5f, 1f, 0.2f),
                chalk = Std("Mat_Cafe_Chalkboard", new Color(0.09f, 0.10f, 0.10f), 0.2f, 0f, null), iron = hm.castIron, bulb = hm.glow, stone = hm.quayStone, rock = hm.rock, slate = lm.slateCap,
                hedge = Std("Mat_Park_Hedge", new Color(0.16f, 0.21f, 0.15f), 0.08f, 0f, null),
                gravel = Std("Mat_Park_GravelCream", new Color(0.62f, 0.57f, 0.48f), 0.05f, 0f, null),
                bench = Std("Mat_Park_BenchWood", new Color(0.36f, 0.24f, 0.15f), 0.3f, 0f, null),
                flower = Std("Mat_Park_FlowerMix", new Color(0.62f, 0.30f, 0.38f), 0.2f, 0f, null),
                planter = Std("Mat_Park_Planter", new Color(0.24f, 0.23f, 0.22f), 0.2f, 0f, null),
                signWood = Std("Mat_Park_SignWood", new Color(0.18f, 0.11f, 0.07f), 0.4f, 0f, null),
            };
            Emissive(m.glow, new Color(1.9f, 1.25f, 0.66f), null);
            return m;
        }

        [MenuItem(Menu + "Founders' Green (Park)", false, 35)]
        public static void Park()
        {
            var part = Part("Founders' Green").transform;
            PkMats m = ParkMaterials();
            PkGround(part, m); PkPathsAndPlaza(part, m); PkHedge(part, m); PkPond(part, m); PkBandstand(part, m);
            PkLamps(part, m); PkBenches(part, m); PkDetails(part, m); PkTrees(part); PkSign(part, m); PkProbes(part);
            PkPolish(part, m); PkCafe(part, m);
            Done(part.gameObject, "Founders' Green: the park behind the town-side pavement, as in the original world. A lawn with three gentle " +
                                  "rises, three gravel paths meeting at a plaza round the bandstand, the hedge with its gate, the pond, lamps, benches, " +
                                  "flower beds, trees, the sign and the HARBORLIGHT ESPRESSO café at the back. The lamps are baked lights: bake the lighting to see their pools.");
        }

        static void PkGround(Transform root, PkMats m)
        {
            var g = new Multi(); MeshBuilder b = g.mb;
            const float st = 3.0f;
            int nx = Mathf.CeilToInt((PkX1 - PkX0) / st), nz = Mathf.CeilToInt((PkZ1 - PkZ0) / st);
            var idx = new int[nx + 1, nz + 1];
            for (int i = 0; i <= nx; i++)
                for (int j = 0; j <= nz; j++)
                {
                    float x = Mathf.Min(PkX1, PkX0 + i * st), z = Mathf.Min(PkZ1, PkZ0 + j * st), e = 0.12f;
                    Vector3 n = new Vector3(PkH(x - e, z) - PkH(x + e, z), 2f * e, PkH(x, z - e) - PkH(x, z + e)).normalized;
                    idx[i, j] = b.Vert(new Vector3(x, PkH(x, z), z), n, new Vector2(x, z) * 0.25f);
                }
            for (int i = 0; i < nx; i++)
                for (int j = 0; j < nz; j++)
                {
                    float avg = (b.v[idx[i, j]].y + b.v[idx[i, j + 1]].y + b.v[idx[i + 1, j + 1]].y + b.v[idx[i + 1, j]].y) * 0.25f - PkY;
                    g.Use(avg > 0.18f ? m.rise : m.grass);
                    b.Quad(idx[i, j], idx[i, j + 1], idx[i + 1, j + 1], idx[i + 1, j]);
                }
            GameObject go = EmitNear(g, root, "HL_Park_Ground", true);
            go.AddComponent<MeshCollider>().sharedMesh = go.GetComponent<MeshFilter>().sharedMesh;
        }

        static void PkPathsAndPlaza(Transform root, PkMats m)
        {
            var g = new Multi(); MeshBuilder b = g.Use(m.gravel);
            const float lift = 0.035f;
            Func<Vector2, float> y = q => q.y < 25.4f ? LandY + 0.005f : (q.y < 27f ? Mathf.Lerp(LandY + 0.005f, PkH(q.x, q.y) + lift, (q.y - 25.4f) / 1.6f) : PkH(q.x, q.y) + lift);
            foreach (PkPath p in PkPaths)
            {
                int n = Mathf.Max(4, Mathf.CeilToInt(p.Len() / 1.4f)), pl = -1, pr = -1;
                for (int i = 0; i <= n; i++)
                {
                    float t = i / (float)n; Vector2 c = p.P(t), tg = p.T(t), side = new Vector2(-tg.y, tg.x) * (p.w * 0.5f * (0.92f + 0.08f * Mathf.Sin(t * 17f)));
                    Vector2 l2 = c + side, r2 = c - side;
                    int a = b.Vert(new Vector3(l2.x, y(l2), l2.y), Vector3.up, l2 * 0.5f), bb = b.Vert(new Vector3(r2.x, y(r2), r2.y), Vector3.up, r2 * 0.5f);
                    if (pl >= 0) b.Quad(pl, a, bb, pr);
                    pl = a; pr = bb;
                }
            }
            g.Use(m.paving);
            const int seg = 20; float yc = PkH(PkC.x, PkC.z) + 0.04f;
            int c0 = b.Vert(new Vector3(PkC.x, yc, PkC.z), Vector3.up, Vector2.zero), prev = -1;
            for (int i = 0; i <= seg; i++)
            {
                float a = i * Mathf.PI * 2f / seg; Vector3 p = new Vector3(PkC.x + Mathf.Cos(a) * PkPlazaR, 0, PkC.z + Mathf.Sin(a) * PkPlazaR); p.y = Mathf.Max(yc, PkH(p.x, p.z) + 0.035f);
                int k = b.Vert(p, Vector3.up, new Vector2(p.x, p.z) * 0.5f); if (prev >= 0) b.Tri(c0, prev, k); prev = k;
            }
            EmitNear(g, root, "HL_Park_PathsAndPlaza", true);
        }

        static void PkHedge(Transform root, PkMats m)
        {
            var g = new Multi();
            float gx0 = 77.35f, gx1 = 79.85f, y0 = PkY - 0.05f, hh = 1.02f;
            foreach (var seg in new[] { new Vector2(PkX0 + 0.1f, gx0), new Vector2(gx1, PkX1 - 0.1f) })
            {
                int n = Mathf.Max(1, Mathf.RoundToInt((seg.y - seg.x) / 12f)); float w = (seg.y - seg.x) / n;
                for (int i = 0; i < n; i++)
                {
                    float x0 = seg.x + i * w, x1 = x0 + w - 0.06f, h = hh + 0.06f * Mathf.Sin(i * 2.3f + seg.x);
                    g.Use(m.hedge).Box(new Vector3((x0 + x1) * 0.5f, y0 + h * 0.5f, (PkHedgeZ0 + PkHedgeZ1) * 0.5f), new Vector3(x1 - x0, h, PkHedgeZ1 - PkHedgeZ0));
                }
            }
            foreach (float x in new[] { gx0 - 0.2f, gx1 + 0.2f })
            {
                g.Use(m.stone).Box(new Vector3(x, y0 + 0.7f, (PkHedgeZ0 + PkHedgeZ1) * 0.5f), new Vector3(0.38f, 1.4f, 0.38f));
                g.Use(m.stone).Box(new Vector3(x, y0 + 1.44f, (PkHedgeZ0 + PkHedgeZ1) * 0.5f), new Vector3(0.46f, 0.08f, 0.46f));
            }
            GameObject go = EmitNear(g, root, "HL_Park_Hedge", true);
            go.AddComponent<MeshCollider>().sharedMesh = go.GetComponent<MeshFilter>().sharedMesh;
        }

        static void PkPond(Transform root, PkMats m)
        {
            var w = new Multi(); MeshBuilder b = w.Use(m.pond);
            const int seg = 22; float y = PkY + 0.025f, a0 = PkPondRot * Mathf.Deg2Rad;
            int c = b.Vert(new Vector3(PkPondC.x, y, PkPondC.y), Vector3.up, PkPondC), prev = -1;
            for (int i = 0; i <= seg; i++)
            {
                float a = i * Mathf.PI * 2f / seg, u = Mathf.Cos(a) * PkPondR.x * 1.1f, v = Mathf.Sin(a) * PkPondR.y * 1.1f;
                Vector3 p = new Vector3(PkPondC.x + u * Mathf.Cos(a0) - v * Mathf.Sin(a0), y, PkPondC.y + u * Mathf.Sin(a0) + v * Mathf.Cos(a0));
                int k = b.Vert(p, Vector3.up, new Vector2(p.x, p.z)); if (prev >= 0) b.Tri(c, prev, k); prev = k;
            }
            GameObject water = EmitNear(w, root, "HL_Park_PondWater", false);
            water.GetComponent<MeshRenderer>().shadowCastingMode = ShadowCastingMode.Off;
            var r = new Multi(); MeshBuilder rb = r.Use(m.rock);
            var rnd = new System.Random(4711);
            int[,] f = { { 4, 0, 2 }, { 4, 2, 1 }, { 4, 1, 3 }, { 4, 3, 0 }, { 5, 2, 0 }, { 5, 1, 2 }, { 5, 3, 1 }, { 5, 0, 3 } };
            Vector3[] d = { Vector3.right, Vector3.left, Vector3.forward, Vector3.back, Vector3.up, Vector3.down };
            foreach (float deg in new[] { 15f, 62f, 140f, 196f, 250f, 318f })
            {
                float a = deg * Mathf.Deg2Rad, u = Mathf.Cos(a) * PkPondR.x * 1.08f, v = Mathf.Sin(a) * PkPondR.y * 1.08f;
                Vector3 p = new Vector3(PkPondC.x + u * Mathf.Cos(a0) - v * Mathf.Sin(a0), 0, PkPondC.y + u * Mathf.Sin(a0) + v * Mathf.Cos(a0)); p.y = PkH(p.x, p.z);
                float s = 0.35f + (float)rnd.NextDouble() * 0.35f;
                var q = new Vector3[6];
                for (int k = 0; k < 6; k++) { Vector3 o = d[k] * s * (0.75f + 0.5f * (float)rnd.NextDouble()); if (k == 4) o.y *= 0.7f; if (k == 5) o.y = -0.12f; o.x *= 1.3f; q[k] = p + Quaternion.Euler(0, deg * 1.7f, 0) * o; }
                for (int k = 0; k < 8; k++)
                {
                    Vector3 A = q[f[k, 0]], B = q[f[k, 1]], C = q[f[k, 2]], n = Vector3.Cross(B - A, C - A).normalized;   // flat-shaded: own vertices per face
                    rb.Tri(rb.Vert(A, n, Vector2.zero), rb.Vert(B, n, Vector2.zero), rb.Vert(C, n, Vector2.zero));
                }
            }
            EmitNear(r, root, "HL_Park_PondRocks", false);
        }

        static void PkBandstand(Transform root, PkMats m)
        {
            var g = new Multi(); MeshBuilder b = g.mb;
            float y0 = PkH(PkC.x, PkC.z) + 0.03f, fl = y0 + 0.5f, colH = 2.55f, rr = 3.0f;
            Matrix4x4 at = Matrix4x4.Translate(new Vector3(PkC.x, 0, PkC.z)), oct = at * Matrix4x4.Rotate(Quaternion.Euler(0, 22.5f, 0));
            g.Use(m.stone); b.Push(oct, () => b.Lathe(new[] { new Vector2(rr + 0.15f, y0 - 0.1f), new Vector2(rr, fl), new Vector2(0f, fl) }, 8));
            var cols = new List<Vector3>();
            for (int i = 0; i < 8; i++) { float a = (i * 45f) * Mathf.Deg2Rad; cols.Add(new Vector3(PkC.x + Mathf.Cos(a) * (rr - 0.25f), 0, PkC.z + Mathf.Sin(a) * (rr - 0.25f))); }
            g.Use(m.iron);
            foreach (Vector3 c in cols) b.Box(new Vector3(c.x, fl + colH * 0.5f, c.z), new Vector3(0.11f, colH, 0.11f));
            for (int i = 0; i < 8; i++)
            {
                Vector3 a = cols[i], c = cols[(i + 1) % 8], mid = (a + c) * 0.5f; if (mid.z < PkC.z - 2.2f) continue;   // open on the gate side
                float len = (c - a).magnitude;
                b.Push(Matrix4x4.TRS(new Vector3(mid.x, fl + 0.9f, mid.z), Quaternion.LookRotation(c - a), Vector3.one), () => b.Box(Vector3.zero, new Vector3(0.05f, 0.06f, len)));
            }
            g.Use(m.slate);
            b.Push(oct, () =>
            {
                b.Lathe(new[] { new Vector2(rr + 0.45f, fl + colH - 0.18f), new Vector2(rr + 0.45f, fl + colH), new Vector2(0.24f, fl + colH + 1.45f), new Vector2(0f, fl + colH + 1.5f) }, 8);
                b.Disc(rr + 0.45f, fl + colH - 0.18f, Vector3.down, 8);
            });
            float ly = fl + colH + 1.42f;
            g.Use(m.bulb); b.Push(at, () => b.Cylinder(0.2f, 0.2f, ly, ly + 0.42f, 6, false));
            g.Use(m.iron); b.Push(at, () => { b.Lathe(new[] { new Vector2(0.3f, ly + 0.42f), new Vector2(0.05f, ly + 0.72f), new Vector2(0f, ly + 0.8f) }, 6); b.Disc(0.3f, ly + 0.42f, Vector3.down, 6); });
            GameObject go = EmitNear(g, root, "HL_Park_Bandstand", true);
            PkLight(go.transform, "Lantern Light", new Vector3(PkC.x, ly + 0.26f, PkC.z), 1.4f, 7f);
            PkLight(go.transform, "Under-roof Light", new Vector3(PkC.x, fl + colH - 0.35f, PkC.z), 0.9f, 5f);
        }

        /// A warm baked point light (2700 K), no realtime shadows.
        static void PkLight(Transform parent, string name, Vector3 at, float intensity, float range)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.position = at;
            var l = go.AddComponent<Light>();
            l.type = LightType.Point; l.color = new Color(1f, 0.706f, 0.420f); l.intensity = intensity; l.range = range;
            l.lightmapBakeType = LightmapBakeType.Baked; l.shadows = LightShadows.None;
        }

        static Vector3 PkOnPath(int pi, float t, float side, float off)
        {
            PkPath p = PkPaths[pi]; Vector2 c = p.P(t), tg = p.T(t), s = new Vector2(-tg.y, tg.x) * side, q = c + s * (p.w * 0.5f + off);
            return new Vector3(q.x, PkH(q.x, q.y), q.y);
        }

        static Vector3 PkOnPlaza(float deg, float r) { float a = deg * Mathf.Deg2Rad, x = PkC.x + Mathf.Cos(a) * r, z = PkC.z + Mathf.Sin(a) * r; return new Vector3(x, PkH(x, z), z); }

        static void PkLamps(Transform root, PkMats m)
        {
            var g = new Multi(); MeshBuilder b = g.mb;
            var spots = new[] { PkOnPath(0, 0.38f, 1, 0.55f), PkOnPath(1, 0.28f, -1, 0.55f), PkOnPath(1, 0.72f, 1, 0.55f), PkOnPath(2, 0.22f, 1, 0.55f), PkOnPath(2, 0.66f, -1, 0.55f), PkOnPlaza(140f, PkPlazaR + 0.45f), PkOnPlaza(-40f, PkPlazaR + 0.45f) };
            const float s = 0.65f;   // 0.65 x the promenade lamp
            var heads = new List<Vector3>();
            foreach (Vector3 p in spots)
            {
                float y = p.y;
                Matrix4x4 at = Matrix4x4.Translate(new Vector3(p.x, 0, p.z));
                g.Use(m.iron);
                b.Push(at, () =>
                {
                    b.Lathe(new[] { new Vector2(0.17f * s, y), new Vector2(0.15f * s, y + 0.42f * s), new Vector2(0.06f * s, y + 0.48f * s) }, 6);
                    b.Cylinder(0.05f * s, 0.035f * s, y + 0.48f * s, y + 3.62f * s, 6, false);
                    b.Lathe(new[] { new Vector2(0.24f * s, y + 4.05f * s), new Vector2(0.05f * s, y + 4.32f * s), new Vector2(0f, y + 4.4f * s) }, 6); b.Disc(0.24f * s, y + 4.05f * s, Vector3.down, 6);
                    b.Lathe(new[] { new Vector2(0.06f * s, y + 3.6f * s), new Vector2(0.12f * s, y + 3.66f * s) }, 6);
                });
                g.Use(m.bulb); b.Push(at, () => b.Cylinder(0.12f * s, 0.15f * s, y + 3.66f * s, y + 4.05f * s, 6, false));
                heads.Add(new Vector3(p.x, y + 3.86f * s, p.z));
            }
            GameObject go = EmitNear(g, root, "HL_Park_Lamps", false);
            for (int i = 0; i < heads.Count; i++) PkLight(go.transform, "Lamp Light " + (i + 1), heads[i], 0.75f, 4.2f);
        }

        static void PkBenches(Transform root, PkMats m)
        {
            var list = new List<KeyValuePair<Vector3, Vector3>>();
            Func<int, float, float, KeyValuePair<Vector3, Vector3>> along = (pi, t, side) =>
            {
                Vector3 p = PkOnPath(pi, t, side, 0.75f); Vector2 tg = PkPaths[pi].T(t);
                return new KeyValuePair<Vector3, Vector3>(p, -new Vector3(-tg.y, 0, tg.x) * side);
            };
            list.Add(along(1, 0.5f, 1)); list.Add(along(2, 0.46f, -1));
            foreach (float deg in new[] { 200f, 20f }) { Vector3 p = PkOnPlaza(deg, PkPlazaR + 0.5f); list.Add(new KeyValuePair<Vector3, Vector3>(p, (new Vector3(PkC.x, p.y, PkC.z) - p).normalized)); }
            foreach (float x in new[] { 63.5f, 96.5f }) list.Add(new KeyValuePair<Vector3, Vector3>(new Vector3(x, PkH(x, 27.5f), 27.5f), Vector3.back));
            var g = new Multi(); MeshBuilder b = g.mb;
            foreach (var kv in list)
            {
                Quaternion q = Quaternion.LookRotation(new Vector3(kv.Value.x, 0, kv.Value.z));
                b.Push(Matrix4x4.TRS(kv.Key, q, Vector3.one), () =>
                {
                    g.Use(m.bench); b.Box(new Vector3(0, 0.44f, 0.02f), new Vector3(1.55f, 0.06f, 0.42f)); b.Box(new Vector3(0, 0.74f, -0.2f), new Vector3(1.55f, 0.34f, 0.05f));
                    g.Use(m.iron); foreach (float x in new[] { -0.68f, 0.68f }) b.Box(new Vector3(x, 0.4f, -0.02f), new Vector3(0.06f, 0.8f, 0.46f));
                });
            }
            EmitNear(g, root, "HL_Park_Benches", false);
        }

        static void PkDetails(Transform root, PkMats m)
        {
            var g = new Multi(); MeshBuilder b = g.mb;
            foreach (float deg in new[] { 236f, 304f })
            {
                Vector3 c = PkOnPlaza(deg, PkPlazaR + 1.9f);
                Matrix4x4 at = Matrix4x4.Translate(new Vector3(c.x, 0, c.z));
                g.Use(m.planter); b.Push(at, () => b.Lathe(new[] { new Vector2(1.25f, c.y - 0.05f), new Vector2(1.25f, c.y + 0.22f), new Vector2(1.12f, c.y + 0.22f) }, 10));
                g.Use(m.flower); b.Push(at, () => b.Lathe(new[] { new Vector2(1.14f, c.y + 0.2f), new Vector2(0.75f, c.y + 0.42f), new Vector2(0f, c.y + 0.5f) }, 10));
            }
            Vector3 bp = PkOnPlaza(-62f, PkPlazaR + 0.35f);
            g.Use(m.iron); b.Push(Matrix4x4.Translate(new Vector3(bp.x, 0, bp.z)), () => { b.Cylinder(0.2f, 0.23f, bp.y, bp.y + 0.82f, 6, false); b.Disc(0.23f, bp.y + 0.82f, Vector3.up, 6); });
            EmitNear(g, root, "HL_Park_FlowerBedsAndBin", false);
        }

        /// Trees in loose groups: by the pond, a row screening the town's back walls, two by the tunnel hill. Same recipe as the promenade trees.
        static void PkTrees(Transform root)
        {
            var spots = new[]
            {
                new Vector3(51.2f, 35.6f, 1.10f), new Vector3(49.6f, 42.4f, 1.22f),
                new Vector3(63.6f, 47.1f, 1.18f), new Vector3(72.8f, 46.9f, 1.05f), new Vector3(79.6f, 47.3f, 1.20f),
                new Vector3(91.0f, 46.4f, 1.12f), new Vector3(100.6f, 49.2f, 1.25f), new Vector3(108.6f, 52.0f, 0.88f),
                new Vector3(117.6f, 45.6f, 1.15f), new Vector3(116.4f, 31.8f, 0.82f),
            };
            var tb = new B.Builder(2);
            int seed = 301;
            var all = new List<Vector3>();
            foreach (Vector3 s in spots) all.Add(new Vector3(s.x, s.y, 1.2f + (s.z - 0.82f) / 0.43f * 0.4f));
            all.AddRange(PkMoreTrees);
            foreach (Vector3 s in all)
            {
                Vector3 foot = new Vector3(s.x, PkH(s.x, s.y) - 0.05f, s.y); float k = s.z;
                tb.Cyl(0, foot + Vector3.up * 1.4f * k, Vector3.up, 0.16f * k, 1.4f * k, 8, false);
                Rock(tb, 1, -1, foot + Vector3.up * 2.4f * k, new Vector3(1.6f, 2.3f, 1.6f) * k, seed++, 8, 0.55f, true);
                Rock(tb, 1, -1, foot + new Vector3(0.6f, 2.9f, 0.3f) * k, new Vector3(1.1f, 1.6f, 1.1f) * k, seed++, 7, 0.55f, true);
            }
            Emit(root, "HL_Park_Trees", tb, "HL Park Trees", new[] { Plain("Bark", Bark, 0.1f), Plain("Leaves", LeafGreen, 0.15f) }, false);
        }

        static void PkSign(Transform root, PkMats m)
        {
            float x = 75.7f, z = 26.65f, y = PkH(x, z);
            var g = new Multi();
            foreach (float dx in new[] { -0.55f, 0.55f }) g.Use(m.signWood).Box(new Vector3(x + dx, y + 0.7f, z + 0.03f), new Vector3(0.07f, 1.4f, 0.07f));
            g.Use(m.signWood).Box(new Vector3(x, y + 1.2f, z), new Vector3(1.32f, 0.56f, 0.05f));
            GameObject board = EmitNear(g, root, "HL_Park_Sign", false);
            Color cream = new Color(0.86f, 0.78f, 0.6f);
            PkText(board.transform, "Title", "FOUNDERS' GREEN", new Vector3(x, y + 1.3f, z - 0.03f), new Vector2(1.14f, 0.22f), cream);
            PkText(board.transform, "Gift", "Gifted to the town by RBIndustries", new Vector3(x, y + 1.06f, z - 0.03f), new Vector2(1.1f, 0.1f), cream * 0.9f);
        }

        static void PkText(Transform parent, string name, string text, Vector3 at, Vector2 size, Color c)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.position = at;
            go.transform.rotation = Quaternion.identity;   // faces -z, towards the road
            var t = go.AddComponent<TextMeshPro>();
            t.text = text; t.alignment = TextAlignmentOptions.Center; t.color = new Color(c.r, c.g, c.b, 1f);
            t.enableAutoSizing = true; t.fontSizeMin = 0.1f; t.fontSizeMax = 4f;
            t.rectTransform.sizeDelta = size;
            go.GetComponent<MeshRenderer>().shadowCastingMode = ShadowCastingMode.Off;
        }

        /// A sparse 6 x 3 x 2 light-probe grid over the park, so its trees, lamps and benches get outdoor light after the bake.
        static void PkProbes(Transform root)
        {
            var go = new GameObject("Park Light Probes");
            go.transform.SetParent(root, false);
            var ps = new List<Vector3>();
            for (int i = 0; i < 6; i++)
                for (int j = 0; j < 3; j++)
                    foreach (float dy in new[] { 0.8f, 5.5f })
                    {
                        float x = Mathf.Lerp(PkX0 + 2f, PkX1 - 2f, i / 5f), z = Mathf.Lerp(PkZ0 + 2.5f, 49f, j / 2f);
                        ps.Add(new Vector3(x, PkH(x, z) + dy, z));
                    }
            go.AddComponent<LightProbeGroup>().probePositions = ps.ToArray();
        }
    }
}
#endif
