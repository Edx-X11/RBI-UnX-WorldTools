// RBI Harborlight Loft: Founders' Green's polish and the HARBORLIGHT ESPRESSO café, by Maddie/Matta (E_DX).
// MIT licence: see LICENSE.md in the package.
// Ported from the original world's park polish (CozyRBIBoardC): a café path down the west side of the pond, dark edging along
// every path and round the paved plaza, a pale stone rim round the pond, fourteen more trees, four more benches, three more
// lamps, warm flower beds; and the café at the back of the park - brick walls, a slate roof and a chimney, a glowing shopfront
// and glazed door under a cream-and-amber striped awning, the HARBORLIGHT ESPRESSO sign with a glowing cup, and a paved
// terrace with three tables and chairs, a chalkboard and two planters. Heights follow this package's town slab (26 cm higher
// than the original's).
#if UNITY_EDITOR
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering;
using static RBI.Harborlight.HL;

namespace RBI.Harborlight
{
    public static partial class RBIHarborlightBuilder
    {
        const float PkLift = LandY + 0.05f - 1.47f;   // the original park stood at y 1.47

        static readonly Vector3[] PkMoreTrees =
        {
            new Vector3(48.2f, 28.0f, 1.45f), new Vector3(51.0f, 27.4f, 1.30f), new Vector3(53.6f, 28.3f, 1.25f),
            new Vector3(47.8f, 50.5f, 1.50f), new Vector3(48.3f, 54.2f, 1.35f), new Vector3(47.6f, 46.6f, 1.30f),
            new Vector3(68.6f, 43.4f, 1.35f), new Vector3(69.6f, 39.4f, 1.25f), new Vector3(57.8f, 46.3f, 1.45f),
            new Vector3(84.0f, 46.8f, 1.40f), new Vector3(97.2f, 50.9f, 1.30f), new Vector3(104.0f, 53.6f, 1.45f),
            new Vector3(119.2f, 28.0f, 1.35f), new Vector3(113.4f, 27.6f, 1.25f),
        };

        static readonly PkPath PkCafePath = new PkPath { name = "Cafe", a = new Vector2(54.6f, 55.7f), b = new Vector2(52.5f, 44.0f), c = new Vector2(46.5f, 34.0f), d = new Vector2(51.7f, 30.9f), w = 1.6f };

        static Texture2D AwningTex()
        {
            const int W = 256, H = 16;
            var px = new Color[W * H];
            Color cream = new Color(0.95f, 0.90f, 0.83f), amber = new Color(0.88f, 0.64f, 0.35f);
            for (int y = 0; y < H; y++) for (int x = 0; x < W; x++) px[y * W + x] = (x / 32) % 2 == 0 ? cream : amber;
            return SaveTex("Tex_Cafe_AwningStripes", W, H, px, TextureWrapMode.Repeat, false);
        }

        static Vector3 PkOn(PkPath p, float t, float side, float off)
        {
            Vector2 c = p.P(t), tg = p.T(t), s = new Vector2(-tg.y, tg.x) * side, q = c + s * (p.w * 0.5f + off);
            return new Vector3(q.x, PkH(q.x, q.y), q.y);
        }

        static void PkPolish(Transform root, PkMats m)
        {
            // The café path.
            var cp = new Multi(); MeshBuilder b = cp.Use(m.gravel);
            {
                PkPath p = PkCafePath; int n = Mathf.Max(4, Mathf.CeilToInt(p.Len() / 1.6f)), pl = -1, pr = -1;
                for (int i = 0; i <= n; i++)
                {
                    float t = i / (float)n; Vector2 c = p.P(t), tg = p.T(t), side = new Vector2(-tg.y, tg.x) * (p.w * 0.5f), l2 = c + side, r2 = c - side;
                    int a = b.Vert(new Vector3(l2.x, PkH(l2.x, l2.y) + 0.035f, l2.y), Vector3.up, l2 * 0.5f), bb = b.Vert(new Vector3(r2.x, PkH(r2.x, r2.y) + 0.035f, r2.y), Vector3.up, r2 * 0.5f);
                    if (pl >= 0) b.Quad(pl, a, bb, pr);
                    pl = a; pr = bb;
                }
            }
            EmitNear(cp, root, "HL_Park_CafePath", true);

            // Dark edging along both sides of every path, stopping at the plaza, and a ring round the plaza.
            var ed = new Multi(); MeshBuilder e = ed.Use(m.edge);
            var paths = new List<PkPath>(PkPaths) { PkCafePath };
            foreach (PkPath p in paths)
            {
                int n = Mathf.Max(3, Mathf.CeilToInt(p.Len() / 2.2f));
                foreach (float s in new[] { 1f, -1f })
                {
                    int pi = -1, po = -1;
                    for (int i = 0; i <= n; i++)
                    {
                        float t = i / (float)n; Vector2 c = p.P(t), tg = p.T(t), nrm = new Vector2(-tg.y, tg.x) * s;
                        if (p.name == "Gate" && c.y < 26.9f) { pi = po = -1; continue; }
                        if (p.name != "Cafe" && (c - new Vector2(PkC.x, PkC.z)).magnitude < PkPlazaR + 0.05f) { pi = po = -1; continue; }
                        Vector2 qi = c + nrm * (p.w * 0.5f * 0.84f), qo = c + nrm * (p.w * 0.5f + 0.12f);
                        int a = e.Vert(new Vector3(qi.x, PkH(qi.x, qi.y) + 0.045f, qi.y), Vector3.up, qi), b2 = e.Vert(new Vector3(qo.x, PkH(qo.x, qo.y) + 0.045f, qo.y), Vector3.up, qo);
                        if (pi >= 0) e.Quad(pi, a, b2, po);
                        pi = a; po = b2;
                    }
                }
            }
            {
                const int seg = 24; float yc = PkH(PkC.x, PkC.z) + 0.04f; int pi = -1, po = -1;
                for (int i = 0; i <= seg; i++)
                {
                    float a = i * Mathf.PI * 2f / seg; Vector2 d = new Vector2(Mathf.Cos(a), Mathf.Sin(a));
                    Vector2 qi = new Vector2(PkC.x, PkC.z) + d * (PkPlazaR - 0.12f), qo = new Vector2(PkC.x, PkC.z) + d * (PkPlazaR + 0.08f);
                    int ia = e.Vert(new Vector3(qi.x, Mathf.Max(yc, PkH(qi.x, qi.y) + 0.035f) + 0.012f, qi.y), Vector3.up, qi), ib = e.Vert(new Vector3(qo.x, Mathf.Max(yc, PkH(qo.x, qo.y) + 0.035f) + 0.012f, qo.y), Vector3.up, qo);
                    if (pi >= 0) e.Quad(pi, ia, ib, po);
                    pi = ia; po = ib;
                }
            }
            EmitNear(ed, root, "HL_Park_PathEdging", false);

            // A pale stone rim round the pond, with a face down to the lawn.
            var rm = new Multi(); MeshBuilder r = rm.Use(m.rim);
            {
                const int seg = 24; float a0 = PkPondRot * Mathf.Deg2Rad, top = PkY + 0.075f; int pi = -1, po = -1, pg = -1, pc = -1;
                System.Func<float, float, Vector3> pt = (ang, q) =>
                {
                    float u = Mathf.Cos(ang) * PkPondR.x * q, v = Mathf.Sin(ang) * PkPondR.y * q;
                    return new Vector3(PkPondC.x + u * Mathf.Cos(a0) - v * Mathf.Sin(a0), 0f, PkPondC.y + u * Mathf.Sin(a0) + v * Mathf.Cos(a0));
                };
                for (int i = 0; i <= seg; i++)
                {
                    float ang = i * Mathf.PI * 2f / seg;
                    Vector3 qi = pt(ang, 1.06f), qo = pt(ang, 1.24f); qi.y = top; qo.y = top; Vector3 gq = qo; gq.y = PkH(qo.x, qo.z) - 0.03f;
                    Vector3 outN = qo - new Vector3(PkPondC.x, top, PkPondC.y); outN.y = 0; outN.Normalize();
                    int ia = r.Vert(qi, Vector3.up, new Vector2(qi.x, qi.z)), ib = r.Vert(qo, Vector3.up, new Vector2(qo.x, qo.z)), ic = r.Vert(qo, outN, new Vector2(i * 0.6f, 0.1f)), id = r.Vert(gq, outN, new Vector2(i * 0.6f, 0f));
                    if (pi >= 0) { r.Quad(pi, ia, ib, po); r.Quad(pc, ic, id, pg); }
                    pi = ia; po = ib; pc = ic; pg = id;
                }
            }
            EmitNear(rm, root, "HL_Park_PondRim", false);

            // Four more benches, three more lamps, four warm flower beds.
            var more = new List<KeyValuePair<Vector3, Vector3>>();
            System.Func<PkPath, float, float, KeyValuePair<Vector3, Vector3>> along = (p, t, side) =>
            {
                Vector3 q = PkOn(p, t, side, 0.75f); Vector2 tg = p.T(t);
                return new KeyValuePair<Vector3, Vector3>(q, -new Vector3(-tg.y, 0, tg.x) * side);
            };
            Vector3 pz = PkOnPlaza(110f, PkPlazaR + 0.5f); more.Add(new KeyValuePair<Vector3, Vector3>(pz, (new Vector3(PkC.x, pz.y, PkC.z) - pz).normalized));
            more.Add(along(PkPaths[1], 0.86f, -1)); more.Add(along(PkPaths[2], 0.80f, 1)); more.Add(along(PkCafePath, 0.55f, 1));
            var bm = new Multi(); MeshBuilder bb2 = bm.mb;
            foreach (var kv in more)
                bb2.Push(Matrix4x4.TRS(kv.Key, Quaternion.LookRotation(new Vector3(kv.Value.x, 0, kv.Value.z)), Vector3.one), () =>
                {
                    bm.Use(m.bench); bb2.Box(new Vector3(0, 0.44f, 0.02f), new Vector3(1.55f, 0.06f, 0.42f)); bb2.Box(new Vector3(0, 0.74f, -0.2f), new Vector3(1.55f, 0.34f, 0.05f));
                    bm.Use(m.iron); foreach (float x in new[] { -0.68f, 0.68f }) bb2.Box(new Vector3(x, 0.4f, -0.02f), new Vector3(0.06f, 0.8f, 0.46f));
                });
            EmitNear(bm, root, "HL_Park_MoreBenches", false);
            var lamps = new Multi();
            var heads = new List<Vector3>();
            foreach (Vector3 p in new[] { PkOn(PkCafePath, 0.30f, -1, 0.55f), PkOn(PkCafePath, 0.80f, 1, 0.55f), PkOnPath(2, 0.44f, -1, 0.55f) })
                heads.Add(PkLampAt(lamps, m, p));
            GameObject lg = EmitNear(lamps, root, "HL_Park_MoreLamps", false);
            for (int i = 0; i < heads.Count; i++) PkLight(lg.transform, "Lamp Light " + (i + 8), heads[i], 0.75f, 4.2f);
            var fl = new Multi(); MeshBuilder f = fl.mb;
            foreach (Vector2 s in new[] { new Vector2(74.0f, 29.6f), new Vector2(84.8f, 29.2f), new Vector2(59.0f, 51.2f), new Vector2(94.6f, 33.2f) })
            {
                float y = PkH(s.x, s.y); Matrix4x4 at = Matrix4x4.Translate(new Vector3(s.x, 0, s.y));
                fl.Use(m.planter); f.Push(at, () => f.Lathe(new[] { new Vector2(1.05f, y - 0.05f), new Vector2(1.05f, y + 0.2f), new Vector2(0.94f, y + 0.2f) }, 8));
                fl.Use(m.warmFlower); f.Push(at, () => f.Lathe(new[] { new Vector2(0.96f, y + 0.18f), new Vector2(0.62f, y + 0.40f), new Vector2(0f, y + 0.48f) }, 8));
            }
            EmitNear(fl, root, "HL_Park_WarmFlowerBeds", false);
        }

        /// A park lamp (0.65 x the promenade lamp) into a shared mesh; returns where its light goes.
        static Vector3 PkLampAt(Multi g, PkMats m, Vector3 p)
        {
            MeshBuilder b = g.mb; float y = p.y; const float s = 0.65f;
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
            return new Vector3(p.x, y + 3.86f * s, p.z);
        }

        static void PkCafe(Transform root, PkMats m)
        {
            const float CxL = 50.2f, CxR = 59.6f, CzF = 58.4f, CzB = 64.0f;
            float CBase = 1.30f + PkLift;
            float tz0 = 55.3f, tx0 = 50.0f, tx1 = 59.8f, t = PkY;
            for (float x = tx0; x <= tx1; x += 0.5f) for (float z = tz0; z <= 56f; z += 0.35f) t = Mathf.Max(t, PkH(x, z));
            t += 0.03f;
            float wy0 = t + 0.50f, wy1 = t + 2.25f, dy1 = t + 2.20f, CEave = t + 3.35f, CRidge = CEave + 1.4f, signY = wy1 + 0.62f;
            const float wx0 = 51.0f, wx1 = 55.6f, dx0 = 56.4f, dx1 = 57.6f;
            var cafe = new GameObject("HARBORLIGHT ESPRESSO").transform; cafe.SetParent(root, false);
            var g = new Multi(); MeshBuilder b = g.mb;

            // Brick walls: the front round the shopfront and the door, the sides, the back, the gable ends, the chimney.
            g.Use(m.brick);
            System.Action<float, float, float, float> front = (x0, y0, x1, y1) =>
                b.Quad(b.Vert(new Vector3(x0, y0, CzF), Vector3.back, new Vector2(x0, y0)), b.Vert(new Vector3(x1, y0, CzF), Vector3.back, new Vector2(x1, y0)), b.Vert(new Vector3(x1, y1, CzF), Vector3.back, new Vector2(x1, y1)), b.Vert(new Vector3(x0, y1, CzF), Vector3.back, new Vector2(x0, y1)));
            front(CxL, CBase, wx0, CEave); front(wx1, CBase, dx0, CEave); front(dx1, CBase, CxR, CEave);
            front(wx0, CBase, wx1, wy0); front(wx0, wy1, wx1, CEave); front(dx0, dy1, dx1, CEave);
            System.Action<Vector3, Vector3, Vector3, Vector3, Vector3> quad = (p0, p1, p2, p3, n) =>
                b.Quad(b.Vert(p0, n, new Vector2(p0.x + p0.z, p0.y)), b.Vert(p1, n, new Vector2(p1.x + p1.z, p1.y)), b.Vert(p2, n, new Vector2(p2.x + p2.z, p2.y)), b.Vert(p3, n, new Vector2(p3.x + p3.z, p3.y)));
            quad(new Vector3(CxL, CBase, CzB), new Vector3(CxL, CBase, CzF), new Vector3(CxL, CEave, CzF), new Vector3(CxL, CEave, CzB), Vector3.left);
            quad(new Vector3(CxR, CBase, CzF), new Vector3(CxR, CBase, CzB), new Vector3(CxR, CEave, CzB), new Vector3(CxR, CEave, CzF), Vector3.right);
            quad(new Vector3(CxR, CBase, CzB), new Vector3(CxL, CBase, CzB), new Vector3(CxL, CEave, CzB), new Vector3(CxR, CEave, CzB), Vector3.forward);
            float zm = (CzF + CzB) * 0.5f;
            foreach (float x in new[] { CxL, CxR })
            {
                Vector3 n = x < 55f ? Vector3.left : Vector3.right;
                b.Tri(b.Vert(new Vector3(x, CEave, CzF), n, new Vector2(CzF, CEave)), b.Vert(new Vector3(x, CEave, CzB), n, new Vector2(CzB, CEave)), b.Vert(new Vector3(x, CRidge, zm), n, new Vector2(zm, CRidge)));
            }
            b.Box(new Vector3(57.9f, CRidge - 0.15f, 62.6f), new Vector3(0.62f, 1.6f, 0.62f));
            // Walnut trim: window frame and mullions, door frame and lower panel, sign board, chimney cap.
            g.Use(m.trim);
            float fz = CzF - 0.04f;
            b.Box(new Vector3((wx0 + wx1) * 0.5f, wy0 - 0.05f, fz), new Vector3(wx1 - wx0 + 0.2f, 0.12f, 0.12f));
            b.Box(new Vector3((wx0 + wx1) * 0.5f, wy1 + 0.04f, fz), new Vector3(wx1 - wx0 + 0.2f, 0.10f, 0.10f));
            b.Box(new Vector3(wx0 - 0.04f, (wy0 + wy1) * 0.5f, fz), new Vector3(0.10f, wy1 - wy0, 0.10f));
            b.Box(new Vector3(wx1 + 0.04f, (wy0 + wy1) * 0.5f, fz), new Vector3(0.10f, wy1 - wy0, 0.10f));
            foreach (float x in new[] { 52.53f, 54.07f }) b.Box(new Vector3(x, (wy0 + wy1) * 0.5f, fz + 0.02f), new Vector3(0.06f, wy1 - wy0, 0.06f));
            b.Box(new Vector3(dx0 - 0.04f, (t + dy1) * 0.5f, fz), new Vector3(0.10f, dy1 - t, 0.10f));
            b.Box(new Vector3(dx1 + 0.04f, (t + dy1) * 0.5f, fz), new Vector3(0.10f, dy1 - t, 0.10f));
            b.Box(new Vector3((dx0 + dx1) * 0.5f, dy1 + 0.04f, fz), new Vector3(dx1 - dx0 + 0.18f, 0.10f, 0.10f));
            b.Box(new Vector3((dx0 + dx1) * 0.5f, t + 0.45f, CzF + 0.02f), new Vector3(dx1 - dx0, 0.9f, 0.05f));
            b.Box(new Vector3(54.3f, signY, CzF - 0.05f), new Vector3(6.6f, 0.52f, 0.08f));
            b.Box(new Vector3(57.9f, CRidge + 0.70f, 62.6f), new Vector3(0.74f, 0.1f, 0.74f));
            // The warm glass of the shopfront and the door, set back a little.
            g.Use(m.glow);
            System.Action<float, float, float, float, float> glass = (x0, y0, x1, y1, dz) =>
                b.Quad(b.Vert(new Vector3(x0, y0, CzF + dz), Vector3.back, Vector2.zero), b.Vert(new Vector3(x1, y0, CzF + dz), Vector3.back, Vector2.zero), b.Vert(new Vector3(x1, y1, CzF + dz), Vector3.back, Vector2.zero), b.Vert(new Vector3(x0, y1, CzF + dz), Vector3.back, Vector2.zero));
            glass(wx0, wy0, wx1, wy1, 0.07f); glass(dx0, t + 0.9f, dx1, dy1, 0.05f);
            // The striped awning: a sloped canopy and a valance.
            g.Use(m.awning);
            b.Push(Matrix4x4.TRS(new Vector3((wx0 + wx1) * 0.5f, wy1 - 0.085f, CzF - 0.62f), Quaternion.Euler(-24f, 0f, 0f), Vector3.one), () => b.Box(Vector3.zero, new Vector3(wx1 - wx0 + 0.5f, 0.03f, 1.30f)));
            b.Box(new Vector3((wx0 + wx1) * 0.5f, wy1 - 0.45f, CzF - 1.21f), new Vector3(wx1 - wx0 + 0.5f, 0.2f, 0.02f));
            // The slate roof: two slabs with overhangs.
            g.Use(m.slate);
            foreach (float s in new[] { -1f, 1f })
            {
                float zE = s < 0 ? CzF - 0.35f : CzB + 0.35f;
                Vector3 e = new Vector3((CxL + CxR) * 0.5f, CEave - 0.12f, zE), r = new Vector3((CxL + CxR) * 0.5f, CRidge, zm), mid = (e + r) * 0.5f;
                float len = (r - e).magnitude + 0.05f;
                b.Push(Matrix4x4.TRS(mid, Quaternion.LookRotation(r - e), Vector3.one), () => b.Box(Vector3.zero, new Vector3(CxR - CxL + 0.6f, 0.08f, len)));
            }
            // The paved terrace, with skirts down to the slab.
            g.Use(m.paving);
            b.Box(new Vector3((tx0 + tx1) * 0.5f, (CBase + 0.06f + t) * 0.5f, (tz0 + CzF) * 0.5f), new Vector3(tx1 - tx0, t - CBase - 0.06f, CzF - tz0));
            GameObject bldg = EmitNear(g, cafe, "HL_Cafe_Building", true);

            // The glowing cup on the sign, the sign's lettering, and the terrace furniture.
            var fu = new Multi(); MeshBuilder f = fu.mb;
            Vector3 ec = new Vector3(51.6f, signY - 0.09f, CzF - 0.10f);
            fu.Use(m.glow); f.Push(Matrix4x4.Translate(ec), () => { f.Cylinder(0.10f, 0.13f, 0f, 0.17f, 8, false); f.Cylinder(0.19f, 0.19f, -0.02f, 0f, 8, true); f.Box(new Vector3(0.155f, 0.09f, 0f), new Vector3(0.05f, 0.09f, 0.03f)); });
            foreach (Vector2 tp in new[] { new Vector2(51.3f, 56.4f), new Vector2(53.5f, 56.6f), new Vector2(58.9f, 56.4f) })
            {
                fu.Use(m.iron); f.Push(Matrix4x4.Translate(new Vector3(tp.x, t, tp.y)), () => { f.Cylinder(0.32f, 0.32f, 0.72f, 0.75f, 8, true); f.Cylinder(0.03f, 0.03f, 0f, 0.72f, 4, false); });
                foreach (float s in new[] { -1f, 1f })
                {
                    fu.Use(m.bench); Vector3 c = new Vector3(tp.x + s * 0.58f, t, tp.y);
                    f.Box(c + new Vector3(0, 0.45f, 0), new Vector3(0.40f, 0.05f, 0.40f)); f.Box(c + new Vector3(s * 0.19f, 0.47f, 0), new Vector3(0.03f, 0.94f, 0.38f));
                }
            }
            Vector3 af = new Vector3(56.1f, t, 55.75f);
            fu.Use(m.chalk);
            foreach (float s in new[] { -1f, 1f }) f.Push(Matrix4x4.TRS(af + new Vector3(0, 0.40f, s * 0.09f), Quaternion.Euler(s * -11f, 0, 0), Vector3.one), () => f.Box(Vector3.zero, new Vector3(0.52f, 0.80f, 0.025f)));
            foreach (float x in new[] { 55.95f, 58.15f })
            {
                fu.Use(m.planter); f.Box(new Vector3(x, t + 0.24f, CzF - 0.32f), new Vector3(0.48f, 0.48f, 0.48f));
                fu.Use(m.warmFlower); f.Push(Matrix4x4.Translate(new Vector3(x, 0, CzF - 0.32f)), () => f.Lathe(new[] { new Vector2(0.24f, t + 0.47f), new Vector2(0.20f, t + 0.66f), new Vector2(0f, t + 0.74f) }, 6));
            }
            EmitNear(fu, cafe, "HL_Cafe_SignCupAndFurniture", false);
            PkCafeText(cafe, "Sign", "HARBORLIGHT ESPRESSO", new Vector3(54.65f, signY, CzF - 0.095f), Quaternion.identity, new Vector2(5.2f, 0.40f), new Color(1f, 0.80f, 0.50f));
            PkCafeText(cafe, "Chalkboard", "Fresh coffee\n& warm cakes", af + new Vector3(0, 0.45f, -0.115f), Quaternion.Euler(-11f, 0f, 0f), new Vector2(0.44f, 0.32f), new Color(0.93f, 0.90f, 0.84f));

            // The lamp by the door, a light spilling onto the terrace from under the awning, and probes for the furniture.
            var dl = new Multi(); Vector3 head = PkLampAt(dl, m, new Vector3(59.35f, t, 57.75f));
            GameObject dlg = EmitNear(dl, cafe, "HL_Cafe_DoorLamp", false);
            PkLight(dlg.transform, "Door Lamp Light", head, 0.75f, 4.2f);
            PkLight(cafe, "Terrace Light", new Vector3(53.3f, wy1 - 0.25f, CzF - 0.75f), 1.1f, 4.6f);
            var pg = new GameObject("Cafe Light Probes"); pg.transform.SetParent(cafe, false);
            var ps = new List<Vector3>(); foreach (float x in new[] { 51f, 55f, 59f }) foreach (float y in new[] { 0.6f, 2.2f }) ps.Add(new Vector3(x, t + y, 56.6f));
            pg.AddComponent<LightProbeGroup>().probePositions = ps.ToArray();
        }

        static void PkCafeText(Transform parent, string name, string text, Vector3 at, Quaternion rot, Vector2 size, Color c)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.SetPositionAndRotation(at, rot);
            var t = go.AddComponent<TextMeshPro>();
            t.text = text; t.alignment = TextAlignmentOptions.Center; t.color = c;
            t.enableAutoSizing = true; t.fontSizeMin = 0.1f; t.fontSizeMax = 6f; t.enableWordWrapping = true;
            t.rectTransform.sizeDelta = size;
            go.GetComponent<MeshRenderer>().shadowCastingMode = ShadowCastingMode.Off;
        }
    }
}
#endif
