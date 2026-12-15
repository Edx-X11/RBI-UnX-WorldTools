// RBI Harborlight Loft: the hills round the town and the road tunnels, by Maddie/Matta (E_DX). MIT licence: see LICENSE.md in the
// package. Ported from the scripts that built the original world (CozyHarbourPolish): rolling ranges behind the town with wings
// coming forward past x ±125 to meet the headlands, and a granite-headed road tunnel into each wing at x ±130.
#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using static RBI.Harborlight.HL;

namespace RBI.Harborlight
{
    public static partial class RBIHarborlightBuilder
    {
        public const float TunnelPortalX = 130f, TunnelEnd = 146f;
        const float PortalT = 1.5f, OpenZ0 = 10.6f, OpenZ1 = 25.9f, Spring = 3.4f, WallTop = 18f;

        static float Bump(float d, float c, float w) { float k = (d - c) / w; return Mathf.Exp(-k * k); }

        /// The hills behind the town (beyond z 82), with wings coming forward at |x| > 125 to meet the headlands.
        public static float HillH(float x, float z)
        {
            float ax = Mathf.Abs(x);
            float n = Fbm(x * 0.02f, z * 0.02f, 3, 701), n2 = Fbm(x * 0.06f, z * 0.06f, 2, 702);
            float edgeB = 82f + (n - 0.5f) * 10f, edgeW = 125f + (n2 - 0.5f) * 6f;
            float dx = ax - edgeW, dz = z - edgeB;
            float d = (dx > 0f && dz > 0f) ? Mathf.Sqrt(dx * dx + dz * dz) : Mathf.Max(dx, dz);
            if (d < 0f) return (z > 58f && ax < edgeW) ? 1.0f + 0.25f * (z - 58f) + (n2 - 0.5f) * 1.5f : -3f;   // a gentle rise behind the town
            float dd = d + (Fbm(x * 0.03f, z * 0.03f, 2, 703) - 0.5f) * 18f;
            return 6.5f + 0.14f * dd + 12f * Bump(dd, 14f, 9f) + 22f * Bump(dd, 48f, 16f) + 36f * Bump(dd, 100f, 24f) + (n2 - 0.5f) * 4f;
        }

        static bool InPortalZone(float x, float z) { float ax = Mathf.Abs(x); return ax > 124f && ax < 162f && z > -7f && z < 45f; }

        [MenuItem(Menu + "Hills and Road Tunnels", false, 28)]
        public static void Hills()
        {
            var part = Part("Hills and Road Tunnels").transform;
            Mats m = Materials();
            Multi hm = new Multi();
            Terrain(hm, null, m, new TerrainSpec { x0 = -200f, x1 = 200f, z0 = 4f, z1 = 240f, step = 5f, h = HillH, grassThreshold = 0.22f, grassMinY = 2f, seed = 711, skip = InPortalZone });
            EmitFar(hm, part, "HL_Hills_Ranges");
            foreach (float s in new[] { -1f, 1f }) Tunnel(Child(part, s < 0 ? "Map-right Tunnel (east)" : "Map-left Tunnel (west)"), m, s);
            Done(part.gameObject, "Hills and Road Tunnels: three layered rolling ranges behind the town (up to about 50 m) with wings coming forward " +
                                  "past x ±125 to meet the headlands, so the town sits in a valley; and a road tunnel into each wing: a granite " +
                                  "headwall with an arched portal at x ±" + TunnelPortalX + ", a short tube fading to black with dim lamps, and a hill cap.");
        }

        /// A granite headwall with an arched portal, a short tube (dark grey fading to black, four dim lamps getting smaller), a
        /// closed black end, a floor, and a hill cap over it with skirts, so nothing shows the void.
        static void Tunnel(Transform side, Mats m, float s)
        {
            Multi g = new Multi(), inside = new Multi(), lamps = new Multi(), cap = new Multi();
            MeshBuilder gr = g.Use(m.rock);
            float xf = s * TunnelPortalX, xb = s * (TunnelPortalX + PortalT), xe = s * TunnelEnd;
            float r = (OpenZ1 - OpenZ0) * 0.5f, zc = (OpenZ0 + OpenZ1) * 0.5f, crown = Spring + r;
            Func<float, float> X = dd => s * (TunnelPortalX + dd);
            Bx(gr, new Vector3(xf, -1f, -6f), new Vector3(xb, WallTop, OpenZ0));
            Bx(gr, new Vector3(xf, -1f, OpenZ1), new Vector3(xb, WallTop, 44f));
            const int N = 14;
            Vector3 fn = new Vector3(-s, 0f, 0f);
            for (int k = 0; k < N; k++)
            {
                float t0 = Mathf.PI * k / N, t1 = Mathf.PI * (k + 1) / N;
                Vector3 a = new Vector3(xf, Spring + r * Mathf.Sin(t0), zc - r * Mathf.Cos(t0)), b = new Vector3(xf, Spring + r * Mathf.Sin(t1), zc - r * Mathf.Cos(t1));
                gr.Quad(gr.Vert(a, fn, Vector2.zero), gr.Vert(b, fn, Vector2.zero), gr.Vert(new Vector3(xf, WallTop, b.z), fn, Vector2.zero), gr.Vert(new Vector3(xf, WallTop, a.z), fn, Vector2.zero));
                float xr = xf - s * 0.12f;                                                 // the voussoir ring, standing proud
                Vector3 a1 = new Vector3(xr, Spring + (r + 0.8f) * Mathf.Sin(t0), zc - (r + 0.8f) * Mathf.Cos(t0)), b1 = new Vector3(xr, Spring + (r + 0.8f) * Mathf.Sin(t1), zc - (r + 0.8f) * Mathf.Cos(t1));
                Vector3 a0 = new Vector3(xr, a.y, a.z), b0 = new Vector3(xr, b.y, b.z);
                gr.Quad(gr.Vert(a0, fn, Vector2.zero), gr.Vert(b0, fn, Vector2.zero), gr.Vert(b1, fn, Vector2.zero), gr.Vert(a1, fn, Vector2.zero));
                Vector3 on = new Vector3(0f, Mathf.Sin((t0 + t1) * 0.5f), -Mathf.Cos((t0 + t1) * 0.5f));
                gr.Quad(gr.Vert(a1, on, Vector2.zero), gr.Vert(b1, on, Vector2.zero), gr.Vert(new Vector3(xf, b1.y, b1.z), on, Vector2.zero), gr.Vert(new Vector3(xf, a1.y, a1.z), on, Vector2.zero));
            }
            Bx(gr, new Vector3(xf - s * 0.2f, WallTop, -6.2f), new Vector3(xb + s * 0.2f, WallTop + 0.35f, 44.2f));
            MapUV(gr, 0, GraniteUV);
            EmitFar(g, side, "HL_Tunnel_Headwall" + (s < 0 ? "_E" : "_W"));
            MeshBuilder ti = inside.Use(m.light);
            foreach (float[] seg in new[] { new[] { 0f, 4.5f, LDarkGrey }, new[] { 4.5f, TunnelEnd - TunnelPortalX, LTunnel } })
            {
                int st = ti.v.Count;
                float d0 = seg[0], d1 = seg[1];
                foreach (float wz in new[] { OpenZ0, OpenZ1 })
                {
                    Vector3 wn = new Vector3(0f, 0f, wz < zc ? 1f : -1f);
                    ti.Quad(ti.Vert(new Vector3(X(d0), 1.0f, wz), wn, Vector2.zero), ti.Vert(new Vector3(X(d1), 1.0f, wz), wn, Vector2.zero), ti.Vert(new Vector3(X(d1), Spring, wz), wn, Vector2.zero), ti.Vert(new Vector3(X(d0), Spring, wz), wn, Vector2.zero));
                }
                for (int k = 0; k < N; k++)
                {
                    float t0 = Mathf.PI * k / N, t1 = Mathf.PI * (k + 1) / N;
                    Vector3 n0 = new Vector3(0f, -Mathf.Sin(t0), Mathf.Cos(t0)), n1 = new Vector3(0f, -Mathf.Sin(t1), Mathf.Cos(t1));
                    float y0 = Spring + r * Mathf.Sin(t0), y1 = Spring + r * Mathf.Sin(t1), z0 = zc - r * Mathf.Cos(t0), z1 = zc - r * Mathf.Cos(t1);
                    ti.Quad(ti.Vert(new Vector3(X(d0), y0, z0), n0, Vector2.zero), ti.Vert(new Vector3(X(d1), y0, z0), n0, Vector2.zero), ti.Vert(new Vector3(X(d1), y1, z1), n1, Vector2.zero), ti.Vert(new Vector3(X(d0), y1, z1), n1, Vector2.zero));
                }
                Bx(ti, new Vector3(X(d0), 1.0f, OpenZ0), new Vector3(X(d1), 1.45f, OpenZ1));
                Paint(ti, st, Cell((int)seg[2]));
            }
            int ec = ti.v.Count;
            Vector3 en = new Vector3(-s, 0f, 0f);
            int ci = ti.Vert(new Vector3(xe, Spring, zc), en, Vector2.zero);
            var rim = new List<int> { ti.Vert(new Vector3(xe, 1.0f, OpenZ1), en, Vector2.zero), ti.Vert(new Vector3(xe, 1.0f, OpenZ0), en, Vector2.zero) };
            for (int k = 0; k <= N; k++) { float a = Mathf.PI * k / N; rim.Add(ti.Vert(new Vector3(xe, Spring + r * Mathf.Sin(a), zc - r * Mathf.Cos(a)), en, Vector2.zero)); }
            for (int k = 0; k + 1 < rim.Count; k++) ti.Tri(ci, rim[k], rim[k + 1]);
            ti.Tri(ci, rim[rim.Count - 1], rim[0]);
            Paint(ti, ec, Cell(LTunnel));
            EmitFar(inside, side, "HL_Tunnel_Interior" + (s < 0 ? "_E" : "_W"));
            MeshBuilder lb = lamps.Use(m.tunnelLamp);
            float[] ld = { 2.5f, 6f, 9.5f, 13f }, lsz = { 0.7f, 0.5f, 0.35f, 0.22f };
            for (int i = 0; i < ld.Length; i++) lb.Box(new Vector3(X(ld[i]), crown - 0.12f, zc), new Vector3(lsz[i], 0.08f, lsz[i] * 0.5f));
            GameObject lg = EmitGlow(lamps, side, "HL_Tunnel_DimLamps" + (s < 0 ? "_E" : "_W"));
            if (lg != null) Far(lg);
            float cx0 = Mathf.Min(xb, s * 162f), cx1 = Mathf.Max(xb, s * 162f);
            Func<float, float, float> CH = (x, z) => Mathf.Max(HillH(x, z), 16.5f + 3.5f * Fbm(x * 0.08f, z * 0.08f, 2, 731));
            Terrain(cap, null, m, new TerrainSpec { x0 = cx0, x1 = cx1, z0 = -6f, z1 = 45f, step = 3f, h = CH, grassThreshold = 0.25f, grassMinY = 2f, seed = 741 });
            MeshBuilder sk = cap.Use(m.rockTri);
            Action<Vector3, Vector3, Vector3> Skirt = (p0, p1, nrm) =>
            {
                int steps = Mathf.Max(1, Mathf.CeilToInt(Vector3.Distance(p0, p1) / 3f));
                for (int i = 0; i < steps; i++)
                {
                    Vector3 a = Vector3.Lerp(p0, p1, i / (float)steps), b = Vector3.Lerp(p0, p1, (i + 1) / (float)steps);
                    float ha = CH(a.x, a.z), hb = CH(b.x, b.z);
                    sk.Quad(sk.Vert(new Vector3(a.x, -1.5f, a.z), nrm, Vector2.zero), sk.Vert(new Vector3(b.x, -1.5f, b.z), nrm, Vector2.zero), sk.Vert(new Vector3(b.x, hb, b.z), nrm, Vector2.zero), sk.Vert(new Vector3(a.x, ha, a.z), nrm, Vector2.zero));
                }
            };
            Skirt(new Vector3(cx0, 0f, -6f), new Vector3(cx1, 0f, -6f), Vector3.back);
            Skirt(new Vector3(cx0, 0f, 45f), new Vector3(cx1, 0f, 45f), Vector3.forward);
            Skirt(new Vector3(s > 0 ? cx0 : cx1, 0f, -6f), new Vector3(s > 0 ? cx0 : cx1, 0f, 45f), new Vector3(-s, 0f, 0f));
            Skirt(new Vector3(s > 0 ? cx1 : cx0, 0f, -6f), new Vector3(s > 0 ? cx1 : cx0, 0f, 45f), new Vector3(s, 0f, 0f));
            EmitFar(cap, side, "HL_Tunnel_HillCap" + (s < 0 ? "_E" : "_W"));
        }
    }
}
#endif
