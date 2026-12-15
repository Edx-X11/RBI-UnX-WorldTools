// RBI Harborlight Loft: the woods, by Maddie/Matta (E_DX). MIT licence: see LICENSE.md in the package.
// Ported from the original world's woods builder (CozySunParkWoodsWoods): a cheap impression of forest on the hills.
//   Ridge treelines  flat silhouette cards (tiered conifers, round crowns) along the crests seen from the rooftop and the
//                    lobby, two staggered rows facing the loft, with natural gaps, bare on steep rock.
//   Clumps           very low-poly 3D trees in groups on the near slopes of the headlands, weighted to hollows, thinned on
//                    steep ground; none on the shore, the road, the lighthouse, the relay station or the DJ island.
// One material, three combined meshes, about 6,000 triangles. They stand on what is already built, so build the Coastline,
// the Lighthouse Island and the Hills first (Build Harborlight Loft does). No colliders, lights or animation.
#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using static RBI.Harborlight.HL;

namespace RBI.Harborlight
{
    public static partial class RBIHarborlightBuilder
    {
        static readonly Vector3 WoodsLoft = new Vector3(6f, 8f, -22f);   // the cards face this point
        static readonly Vector3[] WoodsEyes = { new Vector3(0f, 15.6f, -48f), new Vector3(0f, 1.6f, 2.4f) };   // the rooftop lounge, the lobby window
        const int WoodsBudget = 6000;

        struct WTree { public Vector3 p; public float h; public bool conifer, card; }

        /// The built ground on a 2 m grid (heights and how flat it is), sampled once.
        sealed class WGrid
        {
            public float x0, z0, cell; public int nx, nz; public float[] h;
            public bool Has(int i, int j) => i >= 0 && j >= 0 && i < nx && j < nz && !float.IsNaN(h[j * nx + i]);
            public float At(float x, float z)
            {
                float fx = (x - x0) / cell, fz = (z - z0) / cell; int i = Mathf.FloorToInt(fx), j = Mathf.FloorToInt(fz);
                if (!Has(i, j) || !Has(i + 1, j) || !Has(i, j + 1) || !Has(i + 1, j + 1)) return Has(i, j) ? h[j * nx + i] : float.NaN;
                float u = fx - i, v = fz - j;
                return Mathf.Lerp(Mathf.Lerp(h[j * nx + i], h[j * nx + i + 1], u), Mathf.Lerp(h[(j + 1) * nx + i], h[(j + 1) * nx + i + 1], u), v);
            }
            public float Ny(float x, float z)
            {
                float a = At(x - cell, z), b = At(x + cell, z), c = At(x, z - cell), d = At(x, z + cell);
                if (float.IsNaN(a) || float.IsNaN(b) || float.IsNaN(c) || float.IsNaN(d)) return 0f;
                return new Vector3(a - b, 4f * cell, c - d).normalized.y;
            }
        }

        static WGrid WoodsGround()
        {
            var meshes = new List<GameObject>();
            Transform root = Root();
            foreach (string part in new[] { "Coastline", "Hills and Road Tunnels", "Lighthouse Island" })
            {
                Transform t = root.Find(part);
                if (t != null) meshes.AddRange(t.GetComponentsInChildren<MeshFilter>(true).Select(f => f.gameObject).Where(go => !SkipForGround.Any(k => go.name.Contains(k)) && !go.name.Contains("Tunnel")));
            }
            var g = new WGrid { x0 = -220f, z0 = -260f, cell = 2f };
            g.nx = Mathf.CeilToInt(440f / g.cell); g.nz = Mathf.CeilToInt(500f / g.cell); g.h = new float[g.nx * g.nz];
            using (var probe = new GroundProbe(meshes.ToArray()))
                for (int j = 0; j < g.nz; j++)
                    for (int i = 0; i < g.nx; i++)
                    {
                        float y = probe.H(g.x0 + i * g.cell, g.z0 + j * g.cell, float.NaN);
                        g.h[j * g.nx + i] = !float.IsNaN(y) && y > 0.5f ? y : float.NaN;   // water and foam are not ground
                    }
            return g;
        }

        /// Places a tree must keep clear of.
        static bool WoodsKeepClear(Vector3 p)
        {
            float ax = Mathf.Abs(p.x);
            if (p.z > 8f && p.z < 28f && ax > 95f) return true;                                   // the road and its tunnel mouths
            if (p.z > -4f && p.z < 60f && ax < 125f) return true;                                 // the town and the promenade
            if (Mathf.Abs(p.x) < 16f && p.z < -34f && p.z > -64f) return true;                    // the DJ island
            if (new Vector2(p.x - LighthouseXZ.x, p.z - LighthouseXZ.y).magnitude < 12f) return true;
            if (new Vector2(p.x - RelayNominal.x, p.z - RelayNominal.z).magnitude < 16f) return true;
            foreach (Vector2 q in PolesXZ) if (new Vector2(p.x - q.x, p.z - q.y).magnitude < 3.5f) return true;
            if (Mathf.Abs(p.x - BridgeX) < 10f && p.z < 0f) return true;                         // the railway bridge
            return false;
        }

        [MenuItem(Menu + "Woods", false, 38)]
        public static void Woods()
        {
            var part = Part("Woods").transform;
            Material mat = Std("Mat_Woods_DuskForest", new Color(0.10f, 0.14f, 0.11f), 0.05f, 0f, null);
            WGrid g = WoodsGround();
            var rnd = new System.Random(20261211);

            // ---- ridge treelines: the crest each eye sees along each bearing
            var crest = new List<Vector3>();
            foreach (Vector3 e in WoodsEyes)
                for (float az = -180f; az < 180f; az += 0.35f)
                {
                    Vector2 dir = new Vector2(Mathf.Sin(az * Mathf.Deg2Rad), Mathf.Cos(az * Mathf.Deg2Rad));
                    float best = -999f; Vector3 bp = Vector3.zero; bool found = false;
                    for (float r = 30f; r <= 420f; r += 1f)
                    {
                        float x = e.x + dir.x * r, z = e.z + dir.y * r, y = g.At(x, z);
                        if (float.IsNaN(y)) continue;
                        float el = (y - e.y) / r;
                        if (el > best) { best = el; bp = new Vector3(x, y, z); found = true; }
                    }
                    if (found && bp.y > 6f) crest.Add(bp);
                }
            var kept = new List<Vector3>();
            foreach (Vector3 p in crest.OrderByDescending(q => q.y))
            {
                float s = Mathf.Clamp(new Vector2(p.x - WoodsEyes[0].x, p.z - WoodsEyes[0].z).magnitude * 0.026f, 3.2f, 7.5f);
                if (kept.All(k => new Vector2(k.x - p.x, k.z - p.z).sqrMagnitude >= s * s)) kept.Add(p);
            }
            var ridge = new List<WTree>();
            foreach (Vector3 c in kept)
            {
                if (rnd.NextDouble() < 0.12 || WoodsKeepClear(c)) continue;                         // natural gaps
                if (g.Ny(c.x, c.z) < 0.8f && rnd.NextDouble() < 0.7) continue;                       // bare steep rock
                float d = new Vector2(c.x - WoodsEyes[0].x, c.z - WoodsEyes[0].z).magnitude, sc = 0.85f + Mathf.Clamp01((d - 120f) / 400f);
                Vector3 toEye = new Vector3(WoodsEyes[0].x - c.x, 0, WoodsEyes[0].z - c.z).normalized;
                for (int row = 0; row < 2; row++)
                {
                    if (row == 1 && rnd.NextDouble() < 0.45) continue;
                    Vector3 side = Vector3.Cross(Vector3.up, toEye) * (float)(rnd.NextDouble() - 0.5) * 3f;
                    Vector3 q = c + (row == 0 ? -toEye * (float)(rnd.NextDouble() * 1.5) : toEye * (float)(3 + rnd.NextDouble() * 4)) + side;
                    float y = g.At(q.x, q.z); if (float.IsNaN(y)) y = c.y;
                    q.y = Mathf.Min(y, c.y) - 1.0f;
                    bool con = rnd.NextDouble() < 0.7;
                    float h = (con ? 7f + (float)rnd.NextDouble() * 5f : 6f + (float)rnd.NextDouble() * 4f) * sc * (row == 1 ? 0.85f : 1f);
                    ridge.Add(new WTree { p = q, h = h, conifer = con, card = true });
                }
            }

            // ---- clumps on the near slopes
            var cands = new List<KeyValuePair<Vector3, float>>();
            for (int j = 2; j < g.nz - 2; j++)
                for (int i = 2; i < g.nx - 2; i++)
                {
                    if (!g.Has(i, j)) continue;
                    float y = g.h[j * g.nx + i]; if (y < 2.2f) continue;                               // above the shore
                    Vector3 p = new Vector3(g.x0 + i * g.cell, y, g.z0 + j * g.cell);
                    if (new Vector2(p.x - WoodsEyes[0].x, p.z - WoodsEyes[0].z).magnitude > 190f || WoodsKeepClear(p)) continue;
                    float sum = 0; int cnt = 0;
                    for (int dj = -4; dj <= 4; dj += 2) for (int di = -4; di <= 4; di += 2) if (g.Has(i + di, j + dj)) { sum += g.h[(j + dj) * g.nx + i + di]; cnt++; }
                    float hollow = Mathf.Clamp01(0.45f + (sum / Mathf.Max(1, cnt) - y) * 0.35f);
                    float slope = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.55f, 0.9f, g.Ny(p.x, p.z)));
                    float w = hollow * slope; if (w > 0.03f) cands.Add(new KeyValuePair<Vector3, float>(p, w));
                }
            var clumps = new List<WTree>(); var centres = new List<Vector3>(); int attempts = 0;
            while (centres.Count < 52 && attempts++ < 20000 && cands.Count > 0)
            {
                var c = cands[rnd.Next(cands.Count)]; if (rnd.NextDouble() > c.Value) continue;
                if (centres.Any(k => new Vector2(k.x - c.Key.x, k.z - c.Key.z).sqrMagnitude < 81f)) continue;
                var group = new List<WTree>(); int nT = 3 + (int)(c.Value * 6) + rnd.Next(2); float rad = 2.5f + (float)rnd.NextDouble() * 3.5f;
                for (int k = 0; k < nT; k++)
                {
                    float a = (float)rnd.NextDouble() * Mathf.PI * 2f, rr = rad * Mathf.Sqrt((float)rnd.NextDouble());
                    Vector3 q = c.Key + new Vector3(Mathf.Cos(a) * rr, 0, Mathf.Sin(a) * rr);
                    float y = g.At(q.x, q.z);
                    if (float.IsNaN(y) || y < 2f || g.Ny(q.x, q.z) < 0.5f || WoodsKeepClear(q)) continue;
                    q.y = y - 0.35f; bool con = rnd.NextDouble() < 0.58;
                    group.Add(new WTree { p = q, h = con ? 5.5f + (float)rnd.NextDouble() * 4.5f : 4.5f + (float)rnd.NextDouble() * 3.5f, conifer = con, card = false });
                }
                if (group.Count < 2) continue;
                centres.Add(c.Key); clumps.AddRange(group);
            }

            // ---- the budget: the clumps first, then the ridge cards thinned evenly
            Func<WTree, int> cost = t => t.card ? (t.conifer ? 3 : 10) : (t.conifer ? 10 : 12);
            int room = WoodsBudget - clumps.Sum(cost), ridgeTris = ridge.Sum(cost);
            if (ridgeTris > room && room > 0) { float keep = room / (float)ridgeTris; ridge = ridge.Where(t => rnd.NextDouble() < keep).ToList(); }
            var near = ridge.Where(t => new Vector2(t.p.x - WoodsEyes[0].x, t.p.z - WoodsEyes[0].z).magnitude < 200f).ToList();
            var far = ridge.Except(near).ToList();

            int n = 0;
            foreach (var (name, list) in new[] { ("HL_Woods_Ridge_01", near), ("HL_Woods_Ridge_02", far), ("HL_Woods_Clumps_01", clumps) })
            {
                if (list.Count == 0) continue;
                var m = new Multi(); MeshBuilder b = m.Use(mat);
                foreach (WTree t in list) { if (t.card) WCard(b, t, rnd); else WTree3D(b, t, rnd); n++; }
                EmitFar(m, part, name);
            }
            Done(part.gameObject, "Woods: " + n + " trees - ridge treelines along the crests seen from the rooftop and the lobby, and " + centres.Count +
                                  " clumps on the near slopes. Rebuild them after you change the Coastline or the Hills.");
        }

        static Vector3 WFace(Vector3 p) { Vector3 d = WoodsLoft - p; d.y = 0f; return d.sqrMagnitude > 1e-4f ? d.normalized : Vector3.back; }

        /// A flat silhouette card facing the loft: a conifer of three jagged tiers, or a round crown on a stocky trunk.
        static void WCard(MeshBuilder b, WTree t, System.Random rnd)
        {
            Vector3 p = t.p, f = WFace(p), right = Vector3.Cross(Vector3.up, f).normalized, n = (f + Vector3.up * 0.25f).normalized;
            float h = t.h;
            Func<float, float, int> V = (x, y) => b.Vert(p + right * x + Vector3.up * y, n, Vector2.zero);
            if (t.conifer)
            {
                float w = h * (0.36f + 0.1f * (float)rnd.NextDouble()), lean = (float)(rnd.NextDouble() - 0.5) * 0.06f * h;
                float[,] tiers = { { 0.02f, 0.62f, 1.0f }, { 0.36f, 0.86f, 0.74f }, { 0.62f, 1.0f, 0.48f } };
                for (int k = 0; k < 3; k++)
                {
                    float y0 = tiers[k, 0] * h, y1 = tiers[k, 1] * h, hw = w * 0.5f * tiers[k, 2], lx = lean * tiers[k, 1];
                    b.Tri(V(-hw + lx * 0.3f, y0), V(hw + lx * 0.3f, y0), V(lx, y1));
                }
                return;
            }
            float rad = h * (0.42f + 0.08f * (float)rnd.NextDouble()), cy = h - rad * 0.95f;
            int c = V(0f, cy), first = -1, prev = -1;
            for (int k = 0; k <= 8; k++)
            {
                int kk = k % 8; float a = kk * Mathf.PI / 4f + 0.2f, rr = rad * (0.82f + 0.3f * ((rnd.Next(1000) + kk * 37) % 100) / 100f);
                int v = k < 8 ? V(Mathf.Cos(a) * rr * 1.08f, cy + Mathf.Sin(a) * rr) : first;
                if (k == 0) first = v; else b.Tri(c, prev, v);
                prev = v;
            }
            float tw = h * 0.07f;
            b.Quad(V(-tw, 0f), V(tw, 0f), V(tw * 0.8f, cy), V(-tw * 0.8f, cy));
        }

        /// A very low-poly 3D tree: two stacked five-sided cones, or a six-sided double-cone crown.
        static void WTree3D(MeshBuilder b, WTree t, System.Random rnd)
        {
            Vector3 p = t.p; float h = t.h;
            Quaternion rot = Quaternion.Euler(0, (float)rnd.NextDouble() * 360f, 0);
            Func<Vector3, Vector3, int> V = (q, nn) => b.Vert(p + rot * q, rot * nn, Vector2.zero);
            if (t.conifer)
            {
                foreach (var tier in new[] { new Vector3(0.04f, 0.7f, 0.34f), new Vector3(0.42f, 1.0f, 0.24f) })
                {
                    float y0 = tier.x * h, y1 = tier.y * h, r = tier.z * h;
                    int top = V(new Vector3(0, y1, 0), Vector3.up); var ring = new int[5];
                    for (int k = 0; k < 5; k++) { float a = k * Mathf.PI * 2f / 5f; Vector3 o = new Vector3(Mathf.Cos(a) * r, y0, Mathf.Sin(a) * r); ring[k] = V(o, new Vector3(o.x, r * 0.6f, o.z).normalized); }
                    for (int k = 0; k < 5; k++) b.Tri(top, ring[(k + 1) % 5], ring[k]);
                }
                return;
            }
            float rad = h * 0.38f, cy = h * 0.6f;
            int up = V(new Vector3(0, h, 0), Vector3.up), dn = V(new Vector3(0, h * 0.18f, 0), Vector3.down); var rg = new int[6];
            for (int k = 0; k < 6; k++)
            {
                float a = k * Mathf.PI / 3f, rr = rad * (0.85f + 0.3f * (float)rnd.NextDouble());
                Vector3 o = new Vector3(Mathf.Cos(a) * rr, cy + (float)(rnd.NextDouble() - 0.5) * 0.12f * h, Mathf.Sin(a) * rr);
                rg[k] = V(o, new Vector3(o.x, 0f, o.z).normalized);
            }
            for (int k = 0; k < 6; k++) { b.Tri(up, rg[(k + 1) % 6], rg[k]); b.Tri(dn, rg[k], rg[(k + 1) % 6]); }
        }
    }
}
#endif
