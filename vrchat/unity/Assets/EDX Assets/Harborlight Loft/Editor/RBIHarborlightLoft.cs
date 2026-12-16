// RBI Harborlight Loft: the loft's three pavilions (the lobby, the Media Lounge, the Bedroom), by Maddie/Matta (E_DX). MIT licence:
// see LICENSE.md in the package. The shells have the original world's sizes; the outside is ported from the script that clad it
// (CozyExteriorMakeover): a slate plinth, walnut board siding, slate corner posts and window reveals, a slate parapet with a cap,
// walnut eaves with a warm strip light, and a dark roof membrane. Slate and walnut textures are generated.
#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using static RBI.Harborlight.HL;

namespace RBI.Harborlight
{
    public static partial class RBIHarborlightBuilder
    {
        /// One pavilion: its outer walls (x0..x1, z0..z1), wall height, and the front (+z) window's span and sill/head.
        public struct Pavilion
        {
            public string name; public float x0, x1, z0, z1, wallTop, roofTop, winX0, winX1, sill, head;
            public Pavilion(string n, float a, float b, float c, float d, float wt, float rt, float w0, float w1, float s, float h)
            { name = n; x0 = a; x1 = b; z0 = c; z1 = d; wallTop = wt; roofTop = rt; winX0 = w0; winX1 = w1; sill = s; head = h; }
            public float Cx { get { return (x0 + x1) * 0.5f; } }
            public float Cz { get { return (z0 + z1) * 0.5f; } }
        }

        /// The original world's three shells (walls 0.2 m thick, floor top at 0).
        public static readonly Pavilion[] LoftPavilions =
        {
            new Pavilion("Lobby", -3.7f, 3.7f, -4.2f, 4.2f, 3.2f, 3.4f, -1.7f, 1.7f, 0.8f, 2.5f),
            new Pavilion("Media Lounge", -38.8f, -31.2f, -3.3f, 3.3f, 3.2f, 3.3f, -37.4f, -32.6f, 0.84f, 2.6f),
            new Pavilion("Bedroom", 31.4f, 38.6f, -3.2f, 3.2f, 3.2f, 3.3f, 32.8f, 37.2f, 0.84f, 2.6f),
        };
        const float WallT = 0.2f, CladOff = 0.015f, Clad = 0.03f;

        sealed class LoftMats { public Material wall, floor, ceiling, glass, trim, slate, slateCap, siding, roof, walnut, eaveLed; }

        static LoftMats LoftMaterials()
        {
            var m = new LoftMats();
            m.slate = TexMat("Mat_Harbour_SlatePanel", SlateTiles(new Color(0.23f, 0.24f, 0.27f), 8, 4, "Tex_Harbour_SlatePanel"), 1f / 2.4f, 1f / 2.4f, 0.28f);
            m.siding = TexMat("Mat_Harbour_WalnutSiding", WalnutSiding("Tex_Harbour_WalnutSiding"), 1f / 1.2f, 1f / 2.4f, 0.35f);
            m.slateCap = Std("Mat_Harbour_SlateCap", new Color(0.33f, 0.34f, 0.37f), 0.35f, 0f, null);
            m.roof = Std("Mat_Harbour_RoofMembrane", new Color(0.11f, 0.115f, 0.125f), 0.15f, 0f, null);
            m.walnut = Std("Mat_Harbour_Walnut", new Color(0.33f, 0.21f, 0.13f), 0.4f, 0f, null);
            m.eaveLed = Std("Mat_Harbour_EaveStrip2600K", new Color(1f, 0.78f, 0.5f), 0.5f, 0f, null);
            Emissive(m.eaveLed, new Color(1.1f, 0.72f, 0.42f), null);
            m.wall = Std("Mat_Harbour_RoomWallpaper", new Color(0.78f, 0.70f, 0.60f), 0.1f, 0f, null);
            m.floor = Std("Mat_Harbour_RoomFloorOak", new Color(0.45f, 0.31f, 0.20f), 0.35f, 0f, null);
            m.ceiling = Std("Mat_Harbour_RoomCeiling", new Color(0.945f, 0.890f, 0.784f), 0.05f, 0f, null);
            m.trim = Std("Mat_Harbour_RoomTrim", new Color(0.357f, 0.227f, 0.141f), 0.2f, 0f, null);
            m.glass = Std("Mat_Harbour_WindowGlass", new Color(0.55f, 0.62f, 0.66f, 0.22f), 0.95f, 0f, null);
            m.glass.SetFloat("_Mode", 3f); m.glass.SetOverrideTag("RenderType", "Transparent");
            m.glass.SetInt("_SrcBlend", (int)BlendMode.One); m.glass.SetInt("_DstBlend", (int)BlendMode.OneMinusSrcAlpha); m.glass.SetInt("_ZWrite", 0);
            m.glass.EnableKeyword("_ALPHAPREMULTIPLY_ON"); m.glass.renderQueue = 3000;
            EditorUtility.SetDirty(m.glass);
            return m;
        }

        static Material TexMat(string name, Texture2D albedo, float tileU, float tileV, float gloss)
        {
            Material m = Std(name, Color.white, gloss, 0f, albedo);
            m.mainTextureScale = new Vector2(tileU, tileV);
            EditorUtility.SetDirty(m);
            return m;
        }

        /// Staggered slate slabs with fine cleft and thin dark joints.
        static Texture2D SlateTiles(Color baseCol, int rows, int cols, string name)
        {
            const int N = 512;
            var px = new Color[N * N];
            for (int y = 0; y < N; y++)
                for (int x = 0; x < N; x++)
                {
                    float v = (y + 0.5f) / N * rows, u = (x + 0.5f) / N * cols + ((Mathf.FloorToInt(v) % 2) * 0.5f);
                    float fu = u - Mathf.Floor(u), fv = v - Mathf.Floor(v);
                    bool joint = fu < 0.008f * cols || fv < 0.008f * rows;
                    float tint = Hash(((Mathf.FloorToInt(u) % cols) + cols) % cols, Mathf.FloorToInt(v), 17);
                    float cleft = TF((x + 0.5f) / N, (y + 0.5f) / N, 32, 4, 41);
                    Color c = joint ? baseCol * 0.45f : baseCol * (0.9f + 0.16f * tint) * (0.94f + 0.12f * cleft);
                    c.a = 1f;
                    px[y * N + x] = c;
                }
            return SaveTex(name, N, N, px, TextureWrapMode.Repeat, false);
        }

        /// Eight vertical walnut boards with V-grooves and long grain.
        static Texture2D WalnutSiding(string name)
        {
            const int N = 512, boards = 8;
            var px = new Color[N * N];
            for (int y = 0; y < N; y++)
                for (int x = 0; x < N; x++)
                {
                    float u = (x + 0.5f) / N * boards, fu = u - Mathf.Floor(u);
                    int board = Mathf.FloorToInt(u);
                    float tint = Hash(board, 3, 29), grain = TF((x + 0.5f) / N, (y + 0.5f) / N, 64, 3, 53 + board);
                    float streak = Mathf.Sin(fu * 40f + grain * 9f) * 0.5f + 0.5f, groove = Mathf.Min(fu, 1f - fu);
                    Color c = Color.Lerp(new Color(0.3f, 0.19f, 0.115f), new Color(0.42f, 0.27f, 0.16f), tint) * (0.88f + 0.12f * streak);
                    if (groove < 0.02f) c *= 0.45f;
                    c.a = 1f;
                    px[y * N + x] = c;
                }
            return SaveTex(name, N, N, px, TextureWrapMode.Repeat, false);
        }

        [MenuItem(Menu + "Loft Pavilions", false, 31)]
        public static void Loft()
        {
            var part = Part("Loft Pavilions").transform;
            LoftMats m = LoftMaterials();
            var glow = new Multi();
            foreach (Pavilion p in LoftPavilions)
            {
                Transform t = Child(part, p.name);
                Shell(t, m, p);
                CladPavilion(t, m, glow, p);
            }
            GameObject g = EmitGlow(glow, part, "HL_Loft_EaveStrips2600K");
            Done(part.gameObject, "Loft Pavilions: the lobby (at the origin), the Media Lounge (x -35) and the Bedroom (x +35), at the original " +
                                  "world's sizes, each with a big front window; outside, a slate plinth, walnut board siding, slate corner posts " +
                                  "and window reveals, a slate parapet with a cap, walnut eaves with a warm strip light and a roof membrane. The " +
                                  "floors are walkable. Furnish them with Interiors > Build All Three.");
        }

        /// The room shell: floor, ceiling, four walls (the front one round the window), a framed window with mullions.
        static void Shell(Transform t, LoftMats m, Pavilion p)
        {
            var s = new Multi();
            float ix0 = p.x0 + WallT, ix1 = p.x1 - WallT, iz0 = p.z0 + WallT, iz1 = p.z1 - WallT, h = p.wallTop;
            Bx(s.Use(m.floor), new Vector3(p.x0, -0.2f, p.z0), new Vector3(p.x1, 0f, p.z1));
            Bx(s.Use(m.ceiling), new Vector3(p.x0, h, p.z0), new Vector3(p.x1, p.roofTop, p.z1));
            MeshBuilder w = s.Use(m.wall);
            Bx(w, new Vector3(p.x0, 0f, p.z0), new Vector3(p.x1, h, iz0));                               // back
            Bx(w, new Vector3(p.x0, 0f, iz0), new Vector3(ix0, h, iz1));                                 // left
            Bx(w, new Vector3(ix1, 0f, iz0), new Vector3(p.x1, h, iz1));                                 // right
            Bx(w, new Vector3(p.x0, 0f, iz1), new Vector3(p.x1, p.sill, p.z1));                          // front: under the window
            Bx(w, new Vector3(p.x0, p.head, iz1), new Vector3(p.x1, h, p.z1));                           //        over it
            Bx(w, new Vector3(p.x0, p.sill, iz1), new Vector3(p.winX0, p.head, p.z1));                   //        left of it
            Bx(w, new Vector3(p.winX1, p.sill, iz1), new Vector3(p.x1, p.head, p.z1));                   //        right of it
            MeshBuilder tr = s.Use(m.trim);
            float wz = (iz1 + p.z1) * 0.5f, ww = p.winX1 - p.winX0, wh = p.head - p.sill, wc = (p.winX0 + p.winX1) * 0.5f;
            Bx(tr, new Vector3(p.winX0 - 0.08f, p.sill, iz1 - 0.06f), new Vector3(p.winX1 + 0.08f, p.sill + 0.04f, p.z1 + 0.02f));  // sill board
            tr.Box(new Vector3(wc, p.head - 0.03f, wz), new Vector3(ww, 0.06f, 0.08f));
            tr.Box(new Vector3(p.winX0 + 0.03f, p.sill + wh * 0.5f, wz), new Vector3(0.06f, wh, 0.08f));
            tr.Box(new Vector3(p.winX1 - 0.03f, p.sill + wh * 0.5f, wz), new Vector3(0.06f, wh, 0.08f));
            foreach (float f in new[] { -1f / 6f, 1f / 6f }) tr.Box(new Vector3(wc + ww * f, p.sill + wh * 0.5f, wz), new Vector3(0.035f, wh, 0.05f));
            tr.Box(new Vector3(wc, p.sill + wh * 0.5f, wz), new Vector3(ww, 0.035f, 0.05f));
            // Skirting round the inside.
            Bx(tr, new Vector3(ix0, 0f, iz0), new Vector3(ix1, 0.12f, iz0 + 0.02f));
            Bx(tr, new Vector3(ix0, 0f, iz0), new Vector3(ix0 + 0.02f, 0.12f, iz1));
            Bx(tr, new Vector3(ix1 - 0.02f, 0f, iz0), new Vector3(ix1, 0.12f, iz1));
            GameObject shell = EmitNear(s, t, "HL_" + p.name.Replace(" ", "") + "_Shell", true);
            if (shell != null) shell.AddComponent<MeshCollider>().sharedMesh = shell.GetComponent<MeshFilter>().sharedMesh;
            var gl = new Multi();
            gl.Use(m.glass).Box(new Vector3(wc, p.sill + wh * 0.5f, wz), new Vector3(ww - 0.06f, wh - 0.06f, 0.01f));
            GameObject glass = EmitNear(gl, t, "HL_" + p.name.Replace(" ", "") + "_Glass", false);
            if (glass != null) glass.GetComponent<MeshRenderer>().shadowCastingMode = ShadowCastingMode.Off;
        }

        /// The outside, as CozyExteriorMakeover clad it: slate plinth, walnut siding, corner posts, window reveals, roof membrane,
        /// parapet with cap, walnut eaves with a 2600K strip.
        static void CladPavilion(Transform t, LoftMats m, Multi glow, Pavilion p)
        {
            var f = new Multi();
            float pierTop = DeckTop, plinthTop = 0.55f, o = CladOff + Clad, roofTop = p.roofTop;
            // The four outer faces (the front is clad round the window).
            CladFace(f, m, true, p.z0, -1, p.x0 - o, p.x1 + o, pierTop, plinthTop, p.wallTop, null);
            CladFace(f, m, true, p.z1, 1, p.x0 - o, p.x1 + o, pierTop, plinthTop, p.wallTop, new Vector4(p.winX0, p.winX1, p.sill, p.head));
            CladFace(f, m, false, p.x0, -1, p.z0 - CladOff, p.z1 + CladOff, pierTop, plinthTop, p.wallTop, null);
            CladFace(f, m, false, p.x1, 1, p.z0 - CladOff, p.z1 + CladOff, pierTop, plinthTop, p.wallTop, null);
            // Slate corner posts.
            float inset = Mathf.Min(0.15f, WallT * 0.6f), proud = o + 0.012f;
            foreach (int sx in new[] { -1, 1 })
                foreach (int sz in new[] { -1, 1 })
                {
                    float cx = sx > 0 ? p.x1 : p.x0, cz = sz > 0 ? p.z1 : p.z0;
                    Bx(f.Use(m.slate), new Vector3(cx - sx * inset, pierTop, cz - sz * inset), new Vector3(cx + sx * proud, roofTop - 0.2f, cz + sz * proud));
                }
            // Slate reveal round the window.
            {
                float d = o + 0.03f - CladOff, pc = p.z1 + (CladOff + d * 0.5f);
                const float bar = 0.07f;
                SlabZ(f, m.slate, pc, p.winX0 - bar, p.winX1 + bar, p.sill - bar, p.sill, d);
                SlabZ(f, m.slate, pc, p.winX0 - bar, p.winX1 + bar, p.head, p.head + bar, d);
                SlabZ(f, m.slate, pc, p.winX0 - bar, p.winX0, p.sill, p.head, d);
                SlabZ(f, m.slate, pc, p.winX1, p.winX1 + bar, p.sill, p.head, d);
            }
            float rx0 = p.x0 - o, rx1 = p.x1 + o, rz0 = p.z0 - o, rz1 = p.z1 + o, cxx = p.Cx, czz = p.Cz;
            f.Use(m.roof).Box(new Vector3(cxx, roofTop + 0.024f, czz), new Vector3(rx1 - rx0, 0.04f, rz1 - rz0));
            const float pw = 0.16f, ph = 0.36f;
            float py0 = roofTop - 0.2f, py1 = roofTop + ph, px0 = rx0 - 0.01f, px1 = rx1 + 0.01f, pz0 = rz0 - 0.01f, pz1 = rz1 + 0.01f;
            foreach (int sz in new[] { -1, 1 })
            {
                float zc = sz > 0 ? pz1 - pw * 0.5f : pz0 + pw * 0.5f;
                f.Use(m.slate).Box(new Vector3((px0 + px1) * 0.5f, (py0 + py1) * 0.5f, zc), new Vector3(px1 - px0, py1 - py0, pw));
                f.Use(m.slateCap).Box(new Vector3((px0 + px1) * 0.5f, py1 + 0.02f, zc + sz * 0.015f), new Vector3(px1 - px0 + 0.06f, 0.04f, pw + 0.03f));
            }
            foreach (int sx in new[] { -1, 1 })
            {
                float xc = sx > 0 ? px1 - pw * 0.5f : px0 + pw * 0.5f, zl = pz0 + pw, zh = pz1 - pw;
                f.Use(m.slate).Box(new Vector3(xc, (py0 + py1) * 0.5f, (zl + zh) * 0.5f), new Vector3(pw, py1 - py0, zh - zl));
                f.Use(m.slateCap).Box(new Vector3(xc + sx * 0.015f, py1 + 0.02f, (zl + zh) * 0.5f), new Vector3(pw + 0.03f, 0.04f, zh - zl));
            }
            const float eave = 0.26f, et = 0.06f;
            float ey = py0 - 0.01f - et * 0.5f;
            foreach (int sz in new[] { -1, 1 })
            {
                float zIn = sz > 0 ? pz1 - 0.005f : pz0 + 0.005f, zOut = zIn + sz * eave;
                f.Use(m.walnut).Box(new Vector3((px0 + px1) * 0.5f, ey, (zIn + zOut) * 0.5f), new Vector3(px1 - px0 + 2f * eave, et, eave));
                glow.Use(m.eaveLed).Box(new Vector3((px0 + px1) * 0.5f, ey - et * 0.5f - 0.008f, zOut - sz * 0.04f), new Vector3(px1 - px0 + 2f * eave - 0.1f, 0.012f, 0.02f));
            }
            foreach (int sx in new[] { -1, 1 })
            {
                float xIn = sx > 0 ? px1 - 0.005f : px0 + 0.005f, xOut = xIn + sx * eave, zl = pz0 + 0.005f, zh = pz1 - 0.005f;
                f.Use(m.walnut).Box(new Vector3((xIn + xOut) * 0.5f, ey, (zl + zh) * 0.5f), new Vector3(eave, et, zh - zl));
                glow.Use(m.eaveLed).Box(new Vector3(xOut - sx * 0.04f, ey - et * 0.5f - 0.008f, (zl + zh) * 0.5f), new Vector3(0.02f, 0.012f, zh - zl - 0.1f));
            }
            EmitNear(f, t, "HL_" + p.name.Replace(" ", "") + "_Cladding", true);
        }

        /// One outer face: a slate plinth to 0.55 m, walnut siding above, leaving an optional window hole (x0, x1, sill, head).
        static void CladFace(Multi f, LoftMats m, bool alongX, float plane, int sgn, float a0, float a1, float y0, float plinthTop, float y1, Vector4? hole)
        {
            float slateC = plane + sgn * (CladOff + (Clad + 0.012f) * 0.5f), sidingC = plane + sgn * (CladOff + Clad * 0.5f);
            var spans = new List<Vector4>();                    // (u0, u1, y0, y1)
            if (hole == null) { spans.Add(new Vector4(a0, a1, y0, y1)); }
            else
            {
                Vector4 h = hole.Value;
                spans.Add(new Vector4(a0, a1, y0, h.z)); spans.Add(new Vector4(a0, a1, h.w, y1));
                spans.Add(new Vector4(a0, h.x, h.z, h.w)); spans.Add(new Vector4(h.y, a1, h.z, h.w));
            }
            foreach (Vector4 s in spans)
            {
                if (s.z < plinthTop) CladSlab(f, m.slate, alongX, slateC, s.x, s.y, s.z, Mathf.Min(plinthTop, s.w), Clad + 0.012f);
                if (s.w > plinthTop) CladSlab(f, m.siding, alongX, sidingC, s.x, s.y, Mathf.Max(s.z, plinthTop), s.w, Clad);
            }
        }

        static void CladSlab(Multi f, Material mat, bool alongX, float planeCenter, float u0, float u1, float y0, float y1, float thick)
        {
            if (u1 - u0 < 0.005f || y1 - y0 < 0.005f) return;
            Vector3 cen = alongX ? new Vector3((u0 + u1) * 0.5f, (y0 + y1) * 0.5f, planeCenter) : new Vector3(planeCenter, (y0 + y1) * 0.5f, (u0 + u1) * 0.5f);
            Vector3 size = alongX ? new Vector3(u1 - u0, y1 - y0, thick) : new Vector3(thick, y1 - y0, u1 - u0);
            f.Use(mat).Box(cen, size);
        }

        static void SlabZ(Multi f, Material mat, float pc, float u0, float u1, float y0, float y1, float d) { CladSlab(f, mat, true, pc, u0, u1, y0, y1, d); }
    }
}
#endif
