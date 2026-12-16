// RBI Rainy Tower Flat: the mesh kit, by Maddie/Matta (E_DX). MIT licence: see LICENSE.md in the package.
// Soft shapes for the flat and the street, added to UnX City's mesh builder: rounded boxes, blobs (cushions, beanbags,
// pillows), lathed shapes (lamps, pots, mugs, globes), tubes along a path (cables, flexes, rails, branches), sagging
// wires and a draped cloth. Every shape takes a transform (position and rotation, no scale) so it can sit at any angle.
#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using UnityEngine;
using B = RBI.UnXCity.RBIUnXCityBuilder;

namespace RBI.RainyTower
{
    public static partial class RBIRainyTowerBuilder
    {
        static Matrix4x4 At(Vector3 pos, float yaw = 0f, float pitch = 0f, float roll = 0f)
        {
            return Matrix4x4.TRS(pos, Quaternion.Euler(pitch, yaw, roll), Vector3.one);
        }

        static void Tri(B.Builder b, int sub, int i0, int i1, int i2)
        {
            Vector3 f = Vector3.Cross(b.V[i1] - b.V[i0], b.V[i2] - b.V[i0]);
            Vector3 n = b.N[i0] + b.N[i1] + b.N[i2];
            if (Vector3.Dot(f, n) >= 0f) { b.T[sub].Add(i0); b.T[sub].Add(i1); b.T[sub].Add(i2); }
            else { b.T[sub].Add(i0); b.T[sub].Add(i2); b.T[sub].Add(i1); }
        }

        /// A grid of points with smooth normals, front faces along the normals.
        static void Grid(B.Builder b, int sub, int nu, int nv, Func<int, int, Vector3> pos, Func<int, int, Vector3> nrm, Func<int, int, Vector2> uv, Matrix4x4 m)
        {
            int s = b.V.Count;
            for (int j = 0; j <= nv; j++)
                for (int i = 0; i <= nu; i++)
                {
                    b.V.Add(m.MultiplyPoint3x4(pos(i, j)));
                    Vector3 n = m.MultiplyVector(nrm(i, j));
                    b.N.Add(n.sqrMagnitude > 1e-10f ? n.normalized : Vector3.up);
                    b.UV.Add(uv(i, j)); b.UV2.Add(Vector2.zero); b.C.Add(Color.white);
                }
            // Both triangles of a quad face the same way, chosen from the whole quad (choosing per triangle near a sharp
            // profile corner could flip every other one: a sawtooth).
            for (int j = 0; j < nv; j++)
                for (int i = 0; i < nu; i++)
                {
                    int a = s + j * (nu + 1) + i, c = a + nu + 2, d = a + nu + 1;
                    Vector3 f = Vector3.Cross(b.V[a + 1] - b.V[a], b.V[c] - b.V[a]) + Vector3.Cross(b.V[c] - b.V[a], b.V[d] - b.V[a]);
                    Vector3 n = b.N[a] + b.N[a + 1] + b.N[c] + b.N[d];
                    if (Vector3.Dot(f, n) >= 0f) b.T[sub].AddRange(new[] { a, a + 1, c, a, c, d });
                    else b.T[sub].AddRange(new[] { a, c, a + 1, a, d, c });
                }
        }

        /// A parametric surface: pos(u, v) for u, v in 0..1. Normals come from the surface itself, turned to point the
        /// same way as `outward(u, v)`.
        static void Surface(B.Builder b, int sub, Matrix4x4 m, int nu, int nv, Func<float, float, Vector3> pos, Func<float, float, Vector3> outward, Vector2 uvScale)
        {
            const float e = 0.002f;
            Grid(b, sub, nu, nv,
                (i, j) => pos(i / (float)nu, j / (float)nv),
                (i, j) =>
                {
                    float u = i / (float)nu, v = j / (float)nv;
                    Vector3 du = pos(Mathf.Min(1f, u + e), v) - pos(Mathf.Max(0f, u - e), v);
                    Vector3 dv = pos(u, Mathf.Min(1f, v + e)) - pos(u, Mathf.Max(0f, v - e));
                    Vector3 n = Vector3.Cross(du, dv);
                    Vector3 o = outward(u, v);
                    if (n.sqrMagnitude < 1e-14f) return o;
                    return Vector3.Dot(n, o) < 0f ? -n : n;
                },
                (i, j) => new Vector2(i / (float)nu * uvScale.x, j / (float)nv * uvScale.y), m);
        }

        /// A box with rounded edges and corners (radius r), all six sides.
        static void RoundBox(B.Builder b, int sub, Matrix4x4 m, Vector3 size, float r, int seg = 3, bool bottom = true)
        {
            Vector3 H = size * 0.5f;
            r = Mathf.Min(r, Mathf.Min(H.x, Mathf.Min(H.y, H.z)) * 0.98f);
            Vector3 h = H - Vector3.one * r;
            Func<float, float, float[]> axis = (Hc, hc) =>
            {
                var l = new List<float>();
                for (int k = 0; k <= seg; k++) l.Add(Mathf.Lerp(-Hc, -hc, k / (float)seg));
                for (int k = 0; k <= seg; k++) l.Add(Mathf.Lerp(hc, Hc, k / (float)seg));
                return l.ToArray();
            };
            float[] ax = axis(H.x, h.x), ay = axis(H.y, h.y), az = axis(H.z, h.z);
            Func<Vector3, (Vector3, Vector3)> round = q =>
            {
                Vector3 p = new Vector3(Mathf.Clamp(q.x, -h.x, h.x), Mathf.Clamp(q.y, -h.y, h.y), Mathf.Clamp(q.z, -h.z, h.z));
                Vector3 d = q - p;
                Vector3 n = d.sqrMagnitude > 1e-12f ? d.normalized : Vector3.up;
                return (p + n * r, n);
            };
            // Each side: which axis it faces, its sign, and the two axes across it.
            for (int f = 0; f < 6; f++)
            {
                int k = f / 2; float sgn = f % 2 == 0 ? 1f : -1f;
                if (!bottom && k == 1 && sgn < 0f) continue;
                float[] A = k == 0 ? ay : ax, Bs = k == 2 ? ay : az;
                Func<int, int, Vector3> q = (i, j) =>
                {
                    float a = A[i], c = Bs[j];
                    if (k == 0) return new Vector3(sgn * H.x, a, c);
                    if (k == 1) return new Vector3(a, sgn * H.y, c);
                    return new Vector3(a, c, sgn * H.z);
                };
                Grid(b, sub, A.Length - 1, Bs.Length - 1, (i, j) => round(q(i, j)).Item1, (i, j) => round(q(i, j)).Item2,
                     (i, j) => new Vector2(A[i], Bs[j]), m);
            }
        }

        /// A soft blob: an ellipsoid (radii) pushed in and out by `shape(direction)` (0 = no change).
        static void Blob(B.Builder b, int sub, Matrix4x4 m, Vector3 radii, Func<Vector3, float> shape = null, int nu = 20, int nv = 12)
        {
            Func<float, float, Vector3> dir = (u, v) =>
            {
                float th = u * Mathf.PI * 2f, ph = v * Mathf.PI;
                return new Vector3(Mathf.Sin(ph) * Mathf.Cos(th), -Mathf.Cos(ph), Mathf.Sin(ph) * Mathf.Sin(th));
            };
            Surface(b, sub, m, nu, nv, (u, v) =>
            {
                Vector3 d = dir(u, v);
                float k = 1f + (shape != null ? shape(d) : 0f);
                return Vector3.Scale(d, radii) * k;
            }, (u, v) => dir(u, v), new Vector2(2f, 1f));
        }

        /// A turned shape round the y axis from a profile of (radius, height) points. Trace it with the visible side on the
        /// right: upwards for an outside, downwards for an inside.
        static void Lathe(B.Builder b, int sub, Matrix4x4 m, Vector2[] profile, int sides = 16, bool capTop = false, bool capBottom = false, bool twoSided = false)
        {
            // Each segment of the profile is its own band, so a sharp corner (a rim, a lip) stays sharp and every band's
            // normals face the right way.
            for (int k = 0; k + 1 < profile.Length; k++)
            {
                Vector2 p0 = profile[k], p1 = profile[k + 1], d = p1 - p0;
                if (d.sqrMagnitude < 1e-12f) continue;
                for (int side = 0; side < (twoSided ? 2 : 1); side++)
                {
                    float flip = side == 0 ? 1f : -1f;
                    Surface(b, sub, m, sides, 1, (u, v) =>
                    {
                        Vector2 p = Vector2.Lerp(p0, p1, v); float a = u * Mathf.PI * 2f;
                        return new Vector3(Mathf.Cos(a) * p.x, p.y, Mathf.Sin(a) * p.x);
                    }, (u, v) =>
                    {
                        // The profile's normal: to the right of the way it is traced (up an outside faces out).
                        float a = u * Mathf.PI * 2f;
                        return new Vector3(Mathf.Cos(a) * d.y, -d.x, Mathf.Sin(a) * d.y) * flip;
                    }, new Vector2(1f, 1f));
                }
            }
            int n = profile.Length - 1;
            if (capTop) Disc(b, sub, m, new Vector3(0, profile[n].y, 0), profile[n].x, Vector3.up, sides);
            if (capBottom) Disc(b, sub, m, new Vector3(0, profile[0].y, 0), profile[0].x, Vector3.down, sides);
        }

        static void Disc(B.Builder b, int sub, Matrix4x4 m, Vector3 c, float radius, Vector3 normal, int sides = 16)
        {
            Vector3 e1 = Vector3.Cross(normal, Mathf.Abs(normal.y) > 0.9f ? Vector3.right : Vector3.up).normalized, e2 = Vector3.Cross(normal, e1);
            var ring = new Vector3[sides + 1];
            for (int i = 0; i <= sides; i++) { float a = i * Mathf.PI * 2f / sides; ring[i] = m.MultiplyPoint3x4(c + (e1 * Mathf.Cos(a) + e2 * Mathf.Sin(a)) * radius); }
            b.Fan(sub, m.MultiplyPoint3x4(c), ring, m.MultiplyVector(normal).normalized);
        }

        /// A round tube along a path of points (cables, flexes, rails, branches). Radius can taper along it.
        static void Tube(B.Builder b, int sub, Matrix4x4 m, IList<Vector3> path, float radius, int sides = 6, float endRadius = -1f)
        {
            int n = path.Count;
            if (n < 2) return;
            if (endRadius < 0f) endRadius = radius;
            var frames = new Vector3[n, 2];
            Vector3 prevSide = Vector3.zero;
            for (int i = 0; i < n; i++)
            {
                Vector3 t = (path[Mathf.Min(n - 1, i + 1)] - path[Mathf.Max(0, i - 1)]).normalized;
                Vector3 side = Vector3.Cross(t, Mathf.Abs(t.y) > 0.95f ? Vector3.right : Vector3.up).normalized;
                if (i > 0 && Vector3.Dot(side, prevSide) < 0f) side = -side;
                prevSide = side;
                frames[i, 0] = side; frames[i, 1] = Vector3.Cross(side, t).normalized;
            }
            Grid(b, sub, sides, n - 1,
                (i, j) =>
                {
                    float a = i * Mathf.PI * 2f / sides, r = Mathf.Lerp(radius, endRadius, j / (float)(n - 1));
                    return path[j] + (frames[j, 0] * Mathf.Cos(a) + frames[j, 1] * Mathf.Sin(a)) * r;
                },
                (i, j) => { float a = i * Mathf.PI * 2f / sides; return frames[j, 0] * Mathf.Cos(a) + frames[j, 1] * Mathf.Sin(a); },
                (i, j) => new Vector2(i / (float)sides, j * 0.2f), m);
        }

        /// Points along a wire hanging between a and b, sagging `sag` metres in the middle.
        static List<Vector3> Sag(Vector3 a, Vector3 c, float sag, int steps = 12)
        {
            var l = new List<Vector3>();
            for (int i = 0; i <= steps; i++)
            {
                float t = i / (float)steps;
                l.Add(Vector3.Lerp(a, c, t) + Vector3.down * sag * 4f * t * (1f - t));
            }
            return l;
        }

        /// A cloth lying over a box top (width x, length z, at height top), hanging `drop` down three sides and the front,
        /// with soft folds. Used for duvets and throws.
        static void Drape(B.Builder b, int sub, Matrix4x4 m, float w, float len, float top, float drop, float thick, int seed)
        {
            int nu = 18, nv = 16;
            float over = drop;
            // u runs across (with the hanging sides), v along the length.
            Func<float, float, Vector3> p = (u, v) =>
            {
                float across = Mathf.Lerp(-w * 0.5f - over, w * 0.5f + over, u);
                float z = Mathf.Lerp(-len * 0.5f, len * 0.5f, v);
                float x = Mathf.Clamp(across, -w * 0.5f, w * 0.5f);
                float hang = Mathf.Abs(across) - w * 0.5f;
                float y = top + thick;
                if (hang > 0f) { y -= hang; x += Mathf.Sign(across) * 0.02f * Mathf.Sin(hang / over * Mathf.PI * 0.5f); }
                float fold = 0.025f * Mathf.Sin(z * 7f + seed) * Mathf.Sin(across * 5f + seed * 0.7f) + 0.012f * Mathf.Sin(z * 19f + across * 3f);
                y += hang > 0f ? 0f : fold;
                x += hang > 0f ? fold : 0f;
                // Puffiness in the middle, flattening to the edges.
                if (hang <= 0f) y += thick * 0.8f * Mathf.Cos(across / w * Mathf.PI) * Mathf.Clamp01(Mathf.Sin(v * Mathf.PI) * 3f);
                return new Vector3(x, y, z);
            };
            Surface(b, sub, m, nu, nv, p, (u, v) => { float a = Mathf.Lerp(-1f, 1f, u); return new Vector3(Mathf.Abs(a) > 0.8f ? Mathf.Sign(a) : 0f, Mathf.Abs(a) > 0.8f ? 0f : 1f, 0f); }, new Vector2(3f, 4f));
        }

        /// A deterministic 0..1 value from a seed and an index.
        static float H(int seed, int i) { return RBI.UnXCity.CityRules.Hash(seed, i, 7); }
    }
}
#endif
