// RBI Harborlight Loft: the distant mountains, by Maddie/Matta (E_DX). MIT licence: see LICENSE.md in the package.
// Ported from the original world's mountain ring (CozyMegaPolishWorld, section 13): two layered low-poly ranges round the land
// sides, seen from the rooftop (bearing -82° through behind the town to 128°), behind the hills. The nearer range is darker,
// the farther one taller and paler in the haze; peaks and saddles, two sky gaps lined up with the hills' gaps, both ends sinking
// into the sea, and the sunset side over the bridge left open. Scenery only: no colliders, no shadows.
#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using static RBI.Harborlight.HL;

namespace RBI.Harborlight
{
    public static partial class RBIHarborlightBuilder
    {
        static readonly Vector3 MtnEye = new Vector3(0f, 15.6f, -48f);   // the rooftop lounge: the view the ridgelines are tuned for
        static readonly float[] MtnGaps = { -12f, 34f };                 // sky gaps (degrees from +z, seen from the rooftop)

        static float MSS(float a, float b, float x) => Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(a, b, x));
        static float MVN1(float x, int seed) { int i = Mathf.FloorToInt(x); float f = x - i; f = f * f * (3f - 2f * f); return Mathf.Lerp(Hash(i, 17, seed), Hash(i + 1, 17, seed), f); }
        static float MFbm1(float x, int seed, int oct = 4) { float s = 0f, a = 0.5f, n = 0f; for (int o = 0; o < oct; o++) { s += a * MVN1(x, seed + o * 131); n += a; x *= 2.07f; a *= 0.5f; } return s / n; }
        static float MGap(float az, float width, float floor) { float f = 1f; foreach (float g in MtnGaps) f *= Mathf.Lerp(floor, 1f, MSS(0f, width, Mathf.Abs(Mathf.DeltaAngle(az, g)))); return f; }

        [MenuItem(Menu + "Distant Mountains", false, 41)]
        public static void Mountains()
        {
            var part = Part("Distant Mountains").transform;
            Material midG = Std("Mat_Mtn_MidGrass", new Color(0.20f, 0.21f, 0.17f), 0.05f, 0f, null), midR = Std("Mat_Mtn_MidRock", new Color(0.26f, 0.23f, 0.22f), 0.05f, 0f, null);
            Material farG = Std("Mat_Mtn_FarGrass", new Color(0.36f, 0.31f, 0.32f), 0.05f, 0f, null), farR = Std("Mat_Mtn_FarRock", new Color(0.42f, 0.35f, 0.36f), 0.05f, 0f, null);
            const float az0 = -82f, az1 = 128f;
            var layers = new[]
            {
                (name: "HL_Mountains_Mid", R: 330f, inW: 115f, outW: 95f, baseA: 3.0f, amp: 0.9f, step: 1.5f, nr: 9, seed: 901, g: midG, r: midR),
                (name: "HL_Mountains_Far", R: 505f, inW: 150f, outW: 120f, baseA: 3.6f, amp: 1.0f, step: 2.0f, nr: 9, seed: 931, g: farG, r: farR),
            };
            foreach (var L in layers)
            {
                int na = Mathf.CeilToInt((az1 - az0) / L.step);
                var P = new Vector3[na + 1, L.nr + 1];
                for (int i = 0; i <= na; i++)
                {
                    float az = az0 + (az1 - az0) * i / na, end = MSS(0f, 22f, Mathf.Min(az - az0, az1 - az));
                    float Rc = L.R + (MFbm1(az * 0.03f, L.seed + 5) - 0.5f) * 60f;
                    float ang = L.baseA + L.amp * (2f * MFbm1(az * 0.045f, L.seed) - 1f) + 1.2f * Mathf.Pow(MFbm1(az * 0.13f, L.seed + 9), 3f);
                    ang = Mathf.Lerp(1.0f, ang, MGap(az, 6f, 0f));
                    float Hc = Mathf.Lerp(-8f, MtnEye.y + Rc * Mathf.Tan(ang * Mathf.Deg2Rad), end);
                    Vector2 dir = new Vector2(Mathf.Sin(az * Mathf.Deg2Rad), Mathf.Cos(az * Mathf.Deg2Rad));
                    float tc = L.inW / (L.inW + L.outW);
                    for (int j = 0; j <= L.nr; j++)
                    {
                        float tt = j / (float)L.nr, r = Rc - L.inW + tt * (L.inW + L.outW);
                        float prof = tt < tc ? Mathf.Pow(Mathf.Sin(0.5f * Mathf.PI * tt / tc), 1.6f) : Mathf.Pow(Mathf.Cos(0.5f * Mathf.PI * (tt - tc) / (1f - tc)), 1.3f);
                        Vector2 xz = new Vector2(MtnEye.x, MtnEye.z) + dir * r;
                        float h = (j == 0 || j == L.nr) ? -8f : -8f + (Hc + 8f) * prof * (0.82f + 0.36f * Fbm(xz.x * 0.012f, xz.y * 0.012f, 4, L.seed + 21));
                        P[i, j] = new Vector3(xz.x, h, xz.y);
                    }
                }
                var m = new Multi(); MeshBuilder b = m.mb;
                for (int i = 0; i < na; i++)
                    for (int j = 0; j < L.nr; j++)
                    {
                        Vector3 p00 = P[i, j], p10 = P[i + 1, j], p11 = P[i + 1, j + 1], p01 = P[i, j + 1];
                        if (p00.y < -6f && p10.y < -6f && p11.y < -6f && p01.y < -6f) continue;
                        MtnTri(m, L.g, L.r, p00, p10, p11); MtnTri(m, L.g, L.r, p00, p11, p01);
                    }
                EmitFar(m, part, L.name);
            }
            Done(part.gameObject, "Distant Mountains: two layered ranges round the land sides behind the hills, the farther one paler in the haze; " +
                                  "the sunset side over the bridge stays open.");
        }

        /// One flat-shaded triangle: grass where it is fairly flat, rock where it is steep.
        static void MtnTri(Multi m, Material grass, Material rock, Vector3 a, Vector3 c, Vector3 d)
        {
            Vector3 n = Vector3.Cross(c - a, d - a); if (n.sqrMagnitude < 1e-8f) return; n.Normalize(); if (n.y < 0f) n = -n;
            MeshBuilder b = m.Use(n.y < 0.72f ? rock : grass);
            b.Tri(b.Vert(a, n, new Vector2(a.x, a.z) * 0.05f), b.Vert(c, n, new Vector2(c.x, c.z) * 0.05f), b.Vert(d, n, new Vector2(d.x, d.z) * 0.05f));
        }
    }
}
#endif
