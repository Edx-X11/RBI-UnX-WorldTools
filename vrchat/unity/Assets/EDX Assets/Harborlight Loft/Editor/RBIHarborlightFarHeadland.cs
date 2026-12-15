// RBI Harborlight Loft: the far headland and the train's tunnel, by Maddie/Matta (E_DX). MIT licence: see LICENSE.md in the package.
// Ported from the original world's far headland (CozyMegaPolishWorld, section 13g): the railway bridge no longer runs off into
// nothing - it lands on a big rocky headland (about 190 m wide, peaking near 40 m) with a ledged sea cliff, gullies and edges
// sinking into the sea, and the track enters a granite tunnel portal with a real arched opening, a short dark tunnel and the
// rails running in. The train disappears into it. Scenery only: no colliders, no shadows.
#if UNITY_EDITOR
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using static RBI.Harborlight.HL;

namespace RBI.Harborlight
{
    public static partial class RBIHarborlightBuilder
    {
        /// The headland's height at (x, z): a crest round the track with two shoulders, a cliff that wraps tight round the
        /// portal, ledges and gullies on the cliff, rock always over the tunnel, nothing in front of the portal.
        static float FarH(float x, float z, float cx, float face, float rail)
        {
            float u = x - cx;
            float crest = 30f * Mathf.Exp(-(u / 46f) * (u / 46f)) + 9f * Mathf.Exp(-((u + 38f) / 20f) * ((u + 38f) / 20f)) + 7f * Mathf.Exp(-((u - 34f) / 16f) * ((u - 34f) / 16f)) + (MFbm1(u * 0.035f + 5f, 951) - 0.5f) * 8f;
            float w = 1f - MSS(55f, 96f, Mathf.Abs(u)), rec = 0.0032f * u * u, nearP = 1f - MSS(10f, 20f, Mathf.Abs(u));
            float toe = Mathf.Lerp(face + 1.6f - rec, face + 0.6f, nearP), top = Mathf.Lerp(face - 3.6f - rec * 1.05f, face - 1.2f, nearP);
            float zc = face - 27f - rec * 0.6f + (MFbm1(u * 0.02f + 2f, 957) - 0.5f) * 10f, zb = face - 68f + (MFbm1(u * 0.03f + 7f, 959) - 0.5f) * 8f;
            float p = z >= toe ? 0f : z >= top ? 0.8f * MSS(toe, top, z) : z >= zc ? 0.8f + 0.2f * MSS(top, zc, z) : MSS(zb, zc, z);
            float h = -6f + (Mathf.Max(crest, 4f) + 6f) * p * w;
            float cliff = (z < toe && z > top - 2f) ? MSS(2f, 8f, h) : 0f;
            if (cliff > 0f)
            {
                float off = (Fbm(x * 0.06f, z * 0.06f, 4, 963) - 0.5f) * 3f, hn = h + off; const float T = 6.5f; float k = hn / T, fl = Mathf.Floor(k);
                h = Mathf.Lerp(h, (fl + MSS(0.5f, 0.92f, k - fl)) * T - off, 0.75f * cliff);
                h -= Mathf.Pow(1f - Mathf.Abs(2f * MFbm1(u * 0.05f, 967) - 1f), 8f) * 8f * cliff;
            }
            h += (Fbm(x * 0.08f, z * 0.08f, 4, 961) - 0.5f) * 3.5f * MSS(10f, 22f, h);
            if (Mathf.Abs(u) < 5f && z < face && z > face - 30f) h = Mathf.Max(h, rail + 5.5f);   // the tunnel stays under rock
            if (Mathf.Abs(u) < 9f && z > face) h = Mathf.Min(h, rail - 3f);                         // nothing in front of the portal or the deck
            return h;
        }

        [MenuItem(Menu + "Far Headland and Train Tunnel", false, 42)]
        public static void FarHeadland()
        {
            var part = Part("Far Headland and Train Tunnel").transform;
            Mats hm = Materials();
            Material grass = Std("Mat_FarHead_Grass", new Color(0.24f, 0.25f, 0.20f), 0.05f, 0f, null), rock = Std("Mat_FarHead_Rock", new Color(0.36f, 0.33f, 0.32f), 0.05f, 0f, null);
            Material seaFace = Std("Mat_FarHead_SeaFace", new Color(0.25f, 0.23f, 0.23f), 0.05f, 0f, null), shore = Std("Mat_FarHead_Shore", new Color(0.21f, 0.2f, 0.19f), 0.2f, 0f, null);
            Material stone = Std("Mat_FarHead_PortalStone", new Color(0.42f, 0.40f, 0.38f), 0.1f, 0f, null), dark = Std("Mat_FarHead_TunnelDark", new Color(0.02f, 0.02f, 0.025f), 0.05f, 0f, null);
            Material steel = hm.castIron;
            float cx = BridgeX, rail = BridgeDeckY, endZ = NorthEndZ, face = endZ - 0.1f, depth = 3.2f, ytop = rail - 0.2f;

            // The headland: a flat-shaded height grid, finer near the cliff.
            var xs = new List<float>(); for (float x = cx - 102f; x <= cx + 102.01f; x += 3f) xs.Add(x);
            float[] dz = { 9f, 6f, 4f, 2.6f, 1.6f, 0.8f, 0f, -0.9f, -1.8f, -2.8f, -3.8f, -5f, -6.5f, -8.5f, -11f, -14f, -18f, -23f, -29f, -36f, -44f, -53f, -63f, -75f };
            float[] zs = dz.Select(d => face + d).OrderBy(z => z).ToArray();
            var H = new float[xs.Count, zs.Length];
            for (int i = 0; i < xs.Count; i++) for (int j = 0; j < zs.Length; j++) H[i, j] = FarH(xs[i], zs[j], cx, face, rail);
            var land = new Multi();
            System.Action<Vector3, Vector3, Vector3> tri = (a, c, d) =>
            {
                Vector3 n = Vector3.Cross(c - a, d - a); if (n.sqrMagnitude < 1e-10f) return; n.Normalize(); if (n.y < 0f) n = -n;
                float y = (a.y + c.y + d.y) / 3f;
                Material mat = (y < WaterY + 1.1f && n.y > 0.45f) ? shore : n.y > 0.66f ? grass : (n.z > 0.3f ? seaFace : rock);   // the sea is towards +z
                MeshBuilder b = land.Use(mat);
                b.Tri(b.Vert(a, n, new Vector2(a.x, a.z) * 0.125f), b.Vert(c, n, new Vector2(c.x, c.z) * 0.125f), b.Vert(d, n, new Vector2(d.x, d.z) * 0.125f));
            };
            for (int i = 0; i + 1 < xs.Count; i++)
                for (int j = 0; j + 1 < zs.Length; j++)
                {
                    float a = H[i, j], bb = H[i + 1, j], c = H[i + 1, j + 1], d = H[i, j + 1], lim = WaterY - 1.8f;
                    if (a < lim && bb < lim && c < lim && d < lim) continue;
                    Vector3 p00 = new Vector3(xs[i], a, zs[j]), p10 = new Vector3(xs[i + 1], bb, zs[j]), p11 = new Vector3(xs[i + 1], c, zs[j + 1]), p01 = new Vector3(xs[i], d, zs[j + 1]);
                    if (((i + j) & 1) == 0) { tri(p00, p10, p11); tri(p00, p11, p01); } else { tri(p00, p10, p01); tri(p10, p11, p01); }
                }
            EmitFar(land, part, "HL_FarHeadland");

            // The portal: a stone facade with a real arched opening, a short dark vault, a closed end, ballast and rails running in.
            var po = new Multi(); MeshBuilder pb = po.mb;
            float fx0 = cx - 8f, fx1 = cx + 8f, fyB = -3f, fyT = rail + 8.2f, fzF = face, fzB = face - 2.2f, ow = 2.3f, ys = rail + 2.9f, zc0 = (fzF + fzB) * 0.5f, dzz = fzF - fzB, zb = face - depth;
            po.Use(stone);
            pb.Box(new Vector3((fx0 + cx - ow) * 0.5f, (fyB + fyT) * 0.5f, zc0), new Vector3(cx - ow - fx0, fyT - fyB, dzz));
            pb.Box(new Vector3((cx + ow + fx1) * 0.5f, (fyB + fyT) * 0.5f, zc0), new Vector3(fx1 - cx - ow, fyT - fyB, dzz));
            pb.Box(new Vector3(cx, (fyB + ytop) * 0.5f, zc0), new Vector3(2f * ow, ytop - fyB, dzz));
            const int N = 10;
            for (int k = 0; k < N; k++)
            {
                float t0 = Mathf.PI * k / N, t1 = Mathf.PI * (k + 1) / N;
                Vector3 a0 = new Vector3(cx + ow * Mathf.Cos(t0), ys + ow * Mathf.Sin(t0), fzF), a1 = new Vector3(cx + ow * Mathf.Cos(t1), ys + ow * Mathf.Sin(t1), fzF);
                Vector3 nIn = -new Vector3(Mathf.Cos((t0 + t1) * 0.5f), Mathf.Sin((t0 + t1) * 0.5f), 0f);
                po.Use(stone);
                pb.Quad(pb.Vert(a0, Vector3.forward, new Vector2(a0.x, a0.y)), pb.Vert(a1, Vector3.forward, new Vector2(a1.x, a1.y)), pb.Vert(new Vector3(a1.x, fyT, fzF), Vector3.forward, new Vector2(a1.x, fyT)), pb.Vert(new Vector3(a0.x, fyT, fzF), Vector3.forward, new Vector2(a0.x, fyT)));
                pb.Quad(pb.Vert(a0, nIn, new Vector2(t0 * ow, fzF)), pb.Vert(a1, nIn, new Vector2(t1 * ow, fzF)), pb.Vert(new Vector3(a1.x, a1.y, fzB), nIn, new Vector2(t1 * ow, fzB)), pb.Vert(new Vector3(a0.x, a0.y, fzB), nIn, new Vector2(t0 * ow, fzB)));
                po.Use(dark);
                pb.Quad(pb.Vert(new Vector3(a0.x, a0.y, fzB), nIn, Vector2.zero), pb.Vert(new Vector3(a1.x, a1.y, fzB), nIn, Vector2.zero), pb.Vert(new Vector3(a1.x, a1.y, zb), nIn, Vector2.zero), pb.Vert(new Vector3(a0.x, a0.y, zb), nIn, Vector2.zero));
            }
            po.Use(stone);
            pb.Box(new Vector3(cx, fyT + 0.3f, fzF - 1.0f), new Vector3(fx1 - fx0 + 0.8f, 0.6f, 2.6f));                     // cornice
            foreach (float px in new[] { fx0 + 0.6f, fx1 - 0.6f }) pb.Box(new Vector3(px, (fyB + fyT) * 0.5f, fzF + 0.15f), new Vector3(1.2f, fyT - fyB, 0.3f));   // pilasters
            pb.Box(new Vector3(cx, ys + ow + 0.35f, fzF + 0.1f), new Vector3(0.9f, 1.0f, 0.2f));                             // keystone
            po.Use(dark);
            foreach (float s in new[] { -1f, 1f })
            {
                Vector3 nn = new Vector3(-s, 0f, 0f);
                pb.Quad(pb.Vert(new Vector3(cx + s * ow, ytop, fzB), nn, Vector2.zero), pb.Vert(new Vector3(cx + s * ow, ytop, zb), nn, Vector2.zero), pb.Vert(new Vector3(cx + s * ow, ys, zb), nn, Vector2.zero), pb.Vert(new Vector3(cx + s * ow, ys, fzB), nn, Vector2.zero));
            }
            {
                int c = pb.Vert(new Vector3(cx, ys, zb), Vector3.forward, Vector2.zero);
                var rim = new List<int> { pb.Vert(new Vector3(cx - ow, ytop, zb), Vector3.forward, Vector2.zero), pb.Vert(new Vector3(cx + ow, ytop, zb), Vector3.forward, Vector2.zero) };
                for (int k = 0; k <= N; k++) { float a = Mathf.PI * k / N; rim.Add(pb.Vert(new Vector3(cx + ow * Mathf.Cos(a), ys + ow * Mathf.Sin(a), zb), Vector3.forward, Vector2.zero)); }
                for (int k = 0; k + 1 < rim.Count; k++) pb.Tri(c, rim[k], rim[k + 1]);
                pb.Tri(c, rim[rim.Count - 1], rim[0]);
            }
            pb.Box(new Vector3(cx, ytop - 0.025f, (endZ + zb) * 0.5f), new Vector3(2f * ow, 0.05f, endZ - zb));                // ballast in the tunnel
            po.Use(steel);
            foreach (float s in new[] { -0.72f, 0.72f }) pb.Box(new Vector3(cx + s, rail - 0.075f, (endZ + 0.05f + zb) * 0.5f), new Vector3(0.08f, 0.15f, endZ + 0.05f - zb));
            EmitFar(po, part, "HL_FarTunnelPortal");
            Done(part.gameObject, "Far Headland and Train Tunnel: the big rocky headland at the bridge's far end, with a ledged sea cliff, and the " +
                                  "granite tunnel portal the train runs into.");
        }
    }
}
#endif
