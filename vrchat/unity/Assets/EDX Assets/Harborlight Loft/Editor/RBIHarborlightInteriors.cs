// RBI Harborlight Loft: the loft's three rooms inside, by Maddie/Matta (E_DX). MIT licence: see LICENSE.md in the package.
// The layouts follow the original world's rooms (CozyRoomBuilder, CozySuiteKit, CozyLivedInOverhaul, the bedroom upgrade and the
// media lounge's cinema and bar): where each piece stood, its size and its colours. The furniture, prints, rugs and textures are
// generated here. Third-party props the original used (books, plushies, the bought sofa and armchair, the aquarium) are left as
// labelled slots, so you can drop your own in. The lounge's TV is a VideoRBI player when VideoRBI is in the project, and the fish
// tanks, lava lamp and clock come from RBI UnX Room, and the doors, seats and mirror from RBI World Kit.
#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using UdonSharpEditor;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using RBI.WorldKit;
using VRC.SDK3.Components;
using static RBI.Harborlight.HL;
using Object = UnityEngine.Object;

namespace RBI.Harborlight
{
    public static partial class RBIHarborlightBuilder
    {
        // ------------------------------------------------------------------ materials

        sealed class InMats
        {
            public Material walnut, oak, sage, rose, cream, rust, linen, brass, iron, ceramic, hearth, leaf, pot, bottle, rugA, rugB,
                            wainscot, mattress, screen, printA, printB, printC, books, glowShade, glowBulb, glowEmber, glowBias;
        }

        static InMats inMats;

        static InMats InteriorMats()
        {
            if (inMats != null && inMats.walnut != null) return inMats;
            var m = new InMats();
            m.walnut = InTex("Mat_Interior_Walnut", WoodTex("Tex_Interior_Walnut", new Color(0.30f, 0.18f, 0.11f), 401), 0.45f);
            m.oak = InTex("Mat_Interior_Oak", WoodTex("Tex_Interior_Oak", new Color(0.55f, 0.40f, 0.26f), 403), 0.4f);
            m.sage = InTex("Mat_Interior_FabricSage", WeaveTex("Tex_Interior_FabricSage", new Color(0.42f, 0.50f, 0.42f), 405), 0.08f);
            m.rose = InTex("Mat_Interior_FabricRose", WeaveTex("Tex_Interior_FabricRose", new Color(0.77f, 0.42f, 0.47f), 407), 0.08f);
            m.cream = InTex("Mat_Interior_FabricCream", WeaveTex("Tex_Interior_FabricCream", new Color(0.86f, 0.80f, 0.70f), 409), 0.06f);
            m.rust = InTex("Mat_Interior_FabricRust", WeaveTex("Tex_Interior_FabricRust", new Color(0.62f, 0.31f, 0.19f), 411), 0.08f);
            m.linen = InTex("Mat_Interior_Linen", WeaveTex("Tex_Interior_Linen", new Color(0.90f, 0.86f, 0.78f), 413), 0.05f);
            m.brass = Std("Mat_Interior_Brass", new Color(0.78f, 0.60f, 0.32f), 0.7f, 0.9f, null);
            m.iron = Std("Mat_Interior_BlackIron", new Color(0.07f, 0.07f, 0.08f), 0.45f, 0.6f, null);
            m.ceramic = Std("Mat_Interior_Ceramic", new Color(0.90f, 0.88f, 0.84f), 0.75f, 0f, null);
            m.hearth = InTex("Mat_Interior_HearthStone", StoneSpeckleTex("Tex_Interior_HearthStone", new Color(0.52f, 0.48f, 0.44f), 415), 0.2f);
            m.leaf = Std("Mat_Interior_Leaf", new Color(0.20f, 0.36f, 0.20f), 0.35f, 0f, null);
            m.pot = Std("Mat_Interior_Terracotta", new Color(0.62f, 0.34f, 0.22f), 0.15f, 0f, null);
            m.bottle = Std("Mat_Interior_BottleGlass", new Color(0.18f, 0.32f, 0.22f), 0.9f, 0f, null);
            m.rugA = InTex("Mat_Interior_RugJute", RugTex("Tex_Interior_RugJute", new Color(0.66f, 0.55f, 0.40f), new Color(0.45f, 0.36f, 0.25f), new Color(0.77f, 0.42f, 0.47f), 417), 0.03f, true);
            m.rugB = InTex("Mat_Interior_RugCreamSage", RugTex("Tex_Interior_RugCreamSage", new Color(0.86f, 0.80f, 0.70f), new Color(0.42f, 0.50f, 0.42f), new Color(0.62f, 0.31f, 0.19f), 419), 0.03f, true);
            m.wainscot = Std("Mat_Interior_Wainscot", new Color(0.80f, 0.76f, 0.68f), 0.35f, 0f, null);
            m.mattress = Std("Mat_Interior_Mattress", new Color(0.93f, 0.92f, 0.89f), 0.1f, 0f, null);
            m.screen = Std("Mat_Interior_ScreenOff", new Color(0.02f, 0.02f, 0.03f), 0.9f, 0f, null);
            m.printA = InTex("Mat_Interior_PrintHarbour", ArtTex("Tex_Interior_PrintHarbour", 0), 0.2f, true);
            m.printB = InTex("Mat_Interior_PrintLighthouse", ArtTex("Tex_Interior_PrintLighthouse", 1), 0.2f, true);
            m.printC = InTex("Mat_Interior_PrintRBI", ArtTex("Tex_Interior_PrintRBI", 2), 0.2f, true);
            m.books = InTex("Mat_Interior_BookSpines", SpineTex("Tex_Interior_BookSpines", 421), 0.2f, true);
            m.glowShade = Glow("Interior Lamp Shade", new Color(1f, 0.78f, 0.50f), 1.4f);
            m.glowBulb = Glow("Interior Fairy Bulb", new Color(1f, 0.72f, 0.42f), 3f);
            m.glowEmber = Glow("Interior Embers", new Color(1f, 0.40f, 0.12f), 2.4f);
            m.glowBias = Glow("Interior Bias Light", new Color(0.77f, 0.42f, 0.47f), 2f);
            inMats = m;
            return m;
        }

        static Material InTex(string name, Texture2D tex, float gloss, bool whole = false)
        {
            Material m = Std(name, Color.white, gloss, 0f, tex);
            m.mainTextureScale = whole ? Vector2.one : new Vector2(1f / 1.2f, 1f / 1.2f);
            EditorUtility.SetDirty(m);
            return m;
        }

        // ------------------------------------------------------------------ textures

        static Texture2D WoodTex(string name, Color c, int seed)
        {
            const int N = 256; var px = new Color[N * N];
            for (int y = 0; y < N; y++)
                for (int x = 0; x < N; x++)
                {
                    float u = x / (float)N, v = y / (float)N;
                    float warp = Fbm(u * 4f, v * 1.5f, 3, seed) * 3f;
                    float ring = Mathf.Sin((u * 18f + warp) * Mathf.PI * 2f) * 0.5f + 0.5f;
                    float plank = Mathf.Repeat(u * 4f, 1f) < 0.02f ? 0.65f : 1f;
                    float k = (0.82f + 0.18f * ring) * (0.9f + 0.1f * Fbm(u * 40f, v * 3f, 2, seed + 3)) * plank;
                    px[y * N + x] = new Color(c.r * k, c.g * k, c.b * k, 1f);
                }
            return SaveTex(name, N, N, px, TextureWrapMode.Repeat, false);
        }

        static Texture2D WeaveTex(string name, Color c, int seed)
        {
            const int N = 128; var px = new Color[N * N];
            for (int y = 0; y < N; y++)
                for (int x = 0; x < N; x++)
                {
                    float w = ((x / 2 + y / 2) % 2 == 0 ? 1f : 0.93f) * (0.94f + 0.06f * Hash(x, y, seed));
                    float slub = 0.96f + 0.04f * Mathf.Sin(y * 0.37f + Hash(0, y, seed) * 6f);
                    float k = w * slub;
                    px[y * N + x] = new Color(c.r * k, c.g * k, c.b * k, 1f);
                }
            return SaveTex(name, N, N, px, TextureWrapMode.Repeat, false);
        }

        static Texture2D RugTex(string name, Color field, Color band, Color accent, int seed)
        {
            const int N = 256; var px = new Color[N * N];
            for (int y = 0; y < N; y++)
                for (int x = 0; x < N; x++)
                {
                    float u = x / (float)(N - 1), v = y / (float)(N - 1);
                    float edge = Mathf.Min(Mathf.Min(u, 1f - u), Mathf.Min(v, 1f - v));
                    Color c = field;
                    if (edge < 0.06f) c = band;
                    else if (edge < 0.075f) c = accent;
                    else if (edge > 0.14f && edge < 0.16f) c = band;
                    else if (Mathf.Repeat(v * 9f, 1f) < 0.08f) c = Color.Lerp(field, band, 0.5f);
                    float k = ((x + y) % 2 == 0 ? 1f : 0.94f) * (0.92f + 0.08f * Hash(x / 2, y / 2, seed));
                    px[y * N + x] = new Color(c.r * k, c.g * k, c.b * k, 1f);
                }
            return SaveTex(name, N, N, px, TextureWrapMode.Clamp, false);
        }

        /// Three framed prints in the world's colours: the harbour at dusk, the lighthouse, and an RBI rose motif.
        static Texture2D ArtTex(string name, int kind)
        {
            const int W = 192, H = 256; var px = new Color[W * H];
            Color night = new Color(0.09f, 0.05f, 0.07f), dusk = new Color(0.77f, 0.42f, 0.47f), sun = new Color(1f, 0.74f, 0.42f),
                  sea = new Color(0.16f, 0.24f, 0.33f), paper = new Color(0.93f, 0.89f, 0.82f);
            for (int y = 0; y < H; y++)
                for (int x = 0; x < W; x++)
                {
                    float u = x / (float)(W - 1), v = y / (float)(H - 1);
                    Color c;
                    if (u < 0.06f || u > 0.94f || v < 0.05f || v > 0.95f) c = paper;
                    else if (kind == 0)
                    {
                        c = Color.Lerp(dusk, night, Mathf.Clamp01((v - 0.45f) / 0.5f));
                        if (Vector2.Distance(new Vector2(u, v), new Vector2(0.62f, 0.5f)) < 0.09f) c = sun;
                        if (v < 0.42f) c = Color.Lerp(sea, night, (0.42f - v) * 1.5f) * (0.9f + 0.1f * Mathf.Sin(v * 90f + u * 6f));
                        if (v < 0.5f && v > 0.42f && Mathf.Abs(u - 0.25f) < 0.12f + (0.5f - v)) c = night;   // the headland
                    }
                    else if (kind == 1)
                    {
                        c = Color.Lerp(sea, night, v);
                        float tower = 0.05f - (v - 0.25f) * 0.04f;
                        if (v > 0.25f && v < 0.75f && Mathf.Abs(u - 0.5f) < tower)
                            c = Mathf.Repeat(v * 8f, 1f) < 0.5f && v > 0.4f && v < 0.6f ? dusk : paper;
                        if (v > 0.75f && v < 0.8f && Mathf.Abs(u - 0.5f) < 0.045f) c = sun;
                        if (v > 0.74f && v < 0.82f && Mathf.Abs(v - 0.78f) < Mathf.Abs(u - 0.5f) * 0.3f && Mathf.Abs(u - 0.5f) > 0.05f) c = Color.Lerp(c, sun, 0.5f);
                        if (v < 0.25f) c = night;
                    }
                    else
                    {
                        c = night;
                        Vector2 p = new Vector2(u - 0.5f, v - 0.55f);
                        float r = p.magnitude, a = Mathf.Atan2(p.y, p.x);
                        float petal = 0.22f + 0.06f * Mathf.Cos(a * 5f + r * 18f);
                        if (r < petal) c = Color.Lerp(dusk, new Color(0.95f, 0.85f, 0.88f), Mathf.Repeat(r * 14f, 1f) * 0.6f);
                        if (v < 0.2f && v > 0.12f && Mathf.Abs(u - 0.5f) < 0.3f && Mathf.Repeat(u * 24f, 1f) < 0.6f) c = dusk;  // a line of type
                    }
                    px[y * W + x] = c;
                }
            return SaveTex(name, W, H, px, TextureWrapMode.Clamp, false);
        }

        static Texture2D SpineTex(string name, int seed)
        {
            const int W = 256, H = 64; var px = new Color[W * H];
            Color[] pal = { new Color(0.45f, 0.14f, 0.16f), new Color(0.16f, 0.25f, 0.20f), new Color(0.18f, 0.20f, 0.33f), new Color(0.62f, 0.50f, 0.30f),
                            new Color(0.80f, 0.74f, 0.62f), new Color(0.40f, 0.26f, 0.18f), new Color(0.77f, 0.42f, 0.47f) };
            int x0 = 0, book = 0;
            while (x0 < W)
            {
                int w = 6 + (int)(Hash(book, 1, seed) * 9f), top = (int)(Hash(book, 2, seed) * 14f);
                Color c = pal[(int)(Hash(book, 3, seed) * pal.Length) % pal.Length];
                for (int x = x0; x < Mathf.Min(W, x0 + w); x++)
                    for (int y = 0; y < H; y++)
                    {
                        bool gap = y > H - 1 - top || x == x0;
                        bool band = (y > 10 && y < 13) || (y > H - 20 && y < H - 18);
                        px[y * W + x] = gap ? new Color(0.05f, 0.04f, 0.04f) : band ? new Color(0.85f, 0.70f, 0.40f) : c * (0.9f + 0.1f * Hash(x, y, seed));
                    }
                x0 += w; book++;
            }
            return SaveTex(name, W, H, px, TextureWrapMode.Repeat, false);
        }

        // ------------------------------------------------------------------ furniture (in a room's local frame: x right, z to the window)

        static void Sofa(Multi f, Matrix4x4 at, float len, Material fabric, Material legs, Material cushion)
        {
            MeshBuilder b = f.mb;
            b.Push(at, () =>
            {
                f.Use(fabric).Box(new Vector3(0f, 0.27f, 0f), new Vector3(len, 0.24f, 0.88f));                        // base
                f.Use(fabric).Box(new Vector3(0f, 0.6f, -0.36f), new Vector3(len, 0.5f, 0.18f));                      // back
                foreach (float s in new[] { -1f, 1f }) f.Use(fabric).Box(new Vector3(s * (len * 0.5f - 0.09f), 0.47f, 0f), new Vector3(0.18f, 0.2f, 0.88f));   // arms
                int seats = Mathf.Max(1, Mathf.RoundToInt((len - 0.36f) / 0.7f));
                float w = (len - 0.4f) / seats;
                for (int i = 0; i < seats; i++)
                {
                    float x = -len * 0.5f + 0.2f + w * (i + 0.5f);
                    f.Use(fabric).Box(new Vector3(x, 0.45f, 0.06f), new Vector3(w - 0.03f, 0.12f, 0.66f));            // seat cushions
                    f.Use(cushion).Box(new Vector3(x, 0.66f, -0.22f), new Vector3(w * 0.6f, 0.34f, 0.12f));           // scatter cushions
                }
                foreach (float sx in new[] { -1f, 1f }) foreach (float sz in new[] { -1f, 1f })
                    f.Use(legs).Box(new Vector3(sx * (len * 0.5f - 0.08f), 0.075f, sz * 0.36f), new Vector3(0.05f, 0.15f, 0.05f));
            });
        }

        static void Armchair(Multi f, Matrix4x4 at, Material fabric, Material legs)
        {
            f.mb.Push(at, () =>
            {
                f.Use(fabric).Box(new Vector3(0f, 0.3f, 0f), new Vector3(0.82f, 0.26f, 0.8f));
                f.Use(fabric).Box(new Vector3(0f, 0.68f, -0.33f), new Vector3(0.82f, 0.58f, 0.16f));
                foreach (float s in new[] { -1f, 1f }) f.Use(fabric).Box(new Vector3(s * 0.34f, 0.52f, 0.02f), new Vector3(0.14f, 0.22f, 0.76f));
                f.Use(fabric).Box(new Vector3(0f, 0.48f, 0.05f), new Vector3(0.54f, 0.1f, 0.62f));
                foreach (float sx in new[] { -1f, 1f }) foreach (float sz in new[] { -1f, 1f })
                    f.Use(legs).Box(new Vector3(sx * 0.33f, 0.085f, sz * 0.32f), new Vector3(0.05f, 0.17f, 0.05f));
            });
        }

        static void Table(Multi f, Matrix4x4 at, Vector3 size, Material top, Material legs, bool shelf = false)
        {
            f.mb.Push(at, () =>
            {
                f.Use(top).Box(new Vector3(0f, size.y - 0.02f, 0f), new Vector3(size.x, 0.04f, size.z));
                if (shelf) f.Use(top).Box(new Vector3(0f, 0.12f, 0f), new Vector3(size.x - 0.1f, 0.025f, size.z - 0.1f));
                foreach (float sx in new[] { -1f, 1f }) foreach (float sz in new[] { -1f, 1f })
                    f.Use(legs).Box(new Vector3(sx * (size.x * 0.5f - 0.05f), (size.y - 0.04f) * 0.5f, sz * (size.z * 0.5f - 0.05f)), new Vector3(0.045f, size.y - 0.04f, 0.045f));
            });
        }

        static void Cabinet(Multi f, Matrix4x4 at, Vector3 size, Material body, Material handles, int doors)
        {
            f.mb.Push(at, () =>
            {
                f.Use(body).Box(new Vector3(0f, size.y * 0.5f + 0.04f, 0f), new Vector3(size.x, size.y - 0.08f, size.z));
                f.Use(body).Box(new Vector3(0f, size.y - 0.015f, 0f), new Vector3(size.x + 0.03f, 0.03f, size.z + 0.03f));
                f.Use(handles).Box(new Vector3(0f, 0.02f, 0f), new Vector3(size.x - 0.06f, 0.04f, size.z - 0.06f));      // plinth
                float w = size.x / doors;
                for (int i = 0; i < doors; i++)
                {
                    float x = -size.x * 0.5f + w * (i + 0.5f);
                    f.Use(body).Box(new Vector3(x, size.y * 0.5f + 0.04f, size.z * 0.5f + 0.008f), new Vector3(w - 0.02f, size.y - 0.14f, 0.016f));
                    f.Use(handles).Box(new Vector3(x + (i % 2 == 0 ? w * 0.38f : -w * 0.38f), size.y * 0.62f, size.z * 0.5f + 0.025f), new Vector3(0.015f, 0.14f, 0.02f));
                }
            });
        }

        static void Shelves(Multi f, Matrix4x4 at, Vector3 size, int levels, Material wood, Material books)
        {
            f.mb.Push(at, () =>
            {
                foreach (float s in new[] { -1f, 1f }) f.Use(wood).Box(new Vector3(s * (size.x * 0.5f - 0.01f), size.y * 0.5f, 0f), new Vector3(0.02f, size.y, size.z));
                f.Use(wood).Box(new Vector3(0f, size.y * 0.5f, -size.z * 0.5f + 0.005f), new Vector3(size.x, size.y, 0.01f));
                float gap = size.y / levels;
                for (int i = 0; i <= levels; i++)
                {
                    float y = Mathf.Min(size.y - 0.01f, i * gap + 0.01f);
                    f.Use(wood).Box(new Vector3(0f, y, 0f), new Vector3(size.x, 0.02f, size.z));
                    if (books != null && i < levels && Hash(i, 9, (int)(size.x * 100f)) > 0.2f)
                    {
                        float bw = size.x * (0.45f + 0.4f * Hash(i, 10, 5)), bh = Mathf.Min(gap - 0.06f, 0.26f);
                        int s0 = f.mb.v.Count;
                        f.Use(books).Box(new Vector3(-size.x * 0.5f + 0.03f + bw * 0.5f, y + 0.01f + bh * 0.5f, 0.01f), new Vector3(bw, bh, size.z * 0.75f));
                        // The book box's front face carries the spine texture across its width.
                        for (int k = s0; k < f.mb.v.Count; k++) { Vector2 q = f.mb.uv[k]; f.mb.uv[k] = new Vector2(q.x / bw * (bw / 0.6f), q.y / bh); }
                    }
                }
            });
        }

        static void Rug(Multi f, Vector3 c, Vector2 size, Material rug)
        {
            MeshBuilder b = f.Use(rug);
            int s = b.v.Count;
            float hx = size.x * 0.5f, hz = size.y * 0.5f, y = c.y + 0.012f;
            b.Quad(b.Vert(new Vector3(c.x - hx, y, c.z - hz), Vector3.up, new Vector2(0, 0)), b.Vert(new Vector3(c.x + hx, y, c.z - hz), Vector3.up, new Vector2(1, 0)),
                   b.Vert(new Vector3(c.x + hx, y, c.z + hz), Vector3.up, new Vector2(1, 1)), b.Vert(new Vector3(c.x - hx, y, c.z + hz), Vector3.up, new Vector2(0, 1)));
        }

        /// A framed print hung on a wall. `n` is the way the wall faces (into the room).
        static void Print(Multi f, Vector3 c, Vector3 n, Vector2 size, Material frame, Material art)
        {
            Vector3 right = Vector3.Cross(Vector3.up, n).normalized;
            Matrix4x4 at = Matrix4x4.TRS(c, Quaternion.LookRotation(n, Vector3.up), Vector3.one);
            f.mb.Push(at, () =>
            {
                f.Use(frame).Box(new Vector3(0f, 0f, 0.015f), new Vector3(size.x + 0.08f, size.y + 0.08f, 0.03f));
                MeshBuilder b = f.Use(art);
                float hx = size.x * 0.5f, hy = size.y * 0.5f, z = 0.032f;
                b.Quad(b.Vert(new Vector3(-hx, -hy, z), Vector3.forward, new Vector2(1, 0)), b.Vert(new Vector3(hx, -hy, z), Vector3.forward, new Vector2(0, 0)),
                       b.Vert(new Vector3(hx, hy, z), Vector3.forward, new Vector2(0, 1)), b.Vert(new Vector3(-hx, hy, z), Vector3.forward, new Vector2(1, 1)));
            });
        }

        static void FloorLamp(Multi f, Multi g, Vector3 c, InMats m)
        {
            f.mb.Push(Matrix4x4.Translate(c), () =>
            {
                f.Use(m.iron).Cylinder(0.16f, 0.16f, 0f, 0.025f, 16, true);
                f.Use(m.brass).Cylinder(0.014f, 0.014f, 0.025f, 1.45f, 8, false);
            });
            g.mb.Push(Matrix4x4.Translate(c), () => g.Use(m.glowShade).Lathe(new[] { new Vector2(0.21f, 1.35f), new Vector2(0.15f, 1.62f) }, 18, true, true));
        }

        static void Pendant(Multi f, Multi g, Vector3 c, float ceiling, InMats m)
        {
            Rod(f.Use(m.iron), new Vector3(c.x, ceiling, c.z), new Vector3(c.x, c.y + 0.2f, c.z), 0.006f, 4);
            f.mb.Push(Matrix4x4.Translate(c), () => f.Use(m.brass).Lathe(new[] { new Vector2(0.04f, 0.22f), new Vector2(0.06f, 0.18f), new Vector2(0.2f, 0.02f), new Vector2(0.2f, 0f) }, 18));
            g.Use(m.glowBulb).Sphere(c + Vector3.up * 0.04f, 0.05f, 8);
        }

        static void TableLamp(Multi f, Multi g, Vector3 c, InMats m)
        {
            f.mb.Push(Matrix4x4.Translate(c), () => f.Use(m.ceramic).Lathe(new[] { new Vector2(0f, 0f), new Vector2(0.07f, 0.0f), new Vector2(0.09f, 0.1f), new Vector2(0.05f, 0.2f), new Vector2(0.015f, 0.26f), new Vector2(0f, 0.26f) }, 14));
            g.mb.Push(Matrix4x4.Translate(c), () => g.Use(m.glowShade).Lathe(new[] { new Vector2(0.15f, 0.24f), new Vector2(0.1f, 0.42f) }, 16, true, true));
        }

        static void Plant(Multi f, Vector3 c, float scale, InMats m, int seed)
        {
            f.mb.Push(Matrix4x4.TRS(c, Quaternion.identity, Vector3.one * scale), () =>
            {
                f.Use(m.pot).Lathe(new[] { new Vector2(0f, 0f), new Vector2(0.16f, 0f), new Vector2(0.22f, 0.42f), new Vector2(0.24f, 0.45f), new Vector2(0.2f, 0.45f), new Vector2(0.2f, 0.4f), new Vector2(0f, 0.4f) }, 16);
                for (int i = 0; i < 14; i++)
                {
                    float a = i * 2.4f + Hash(i, 1, seed), tilt = 25f + 40f * Hash(i, 2, seed), len = 0.5f + 0.5f * Hash(i, 3, seed);
                    Quaternion q = Quaternion.Euler(0f, a * Mathf.Rad2Deg, 0f) * Quaternion.Euler(tilt, 0f, 0f);
                    f.mb.Push(Matrix4x4.TRS(new Vector3(0f, 0.4f, 0f), q, Vector3.one), () =>
                    {
                        MeshBuilder b = f.Use(m.leaf);
                        // A leaf: a thin diamond along +y, both faces.
                        foreach (float side in new[] { 1f, -1f })
                        {
                            Vector3 nn = new Vector3(0f, 0f, side);
                            b.Quad(b.Vert(Vector3.zero, nn, Vector2.zero), b.Vert(new Vector3(0.07f, len * 0.5f, 0f), nn, Vector2.zero),
                                   b.Vert(new Vector3(0f, len, 0f), nn, Vector2.zero), b.Vert(new Vector3(-0.07f, len * 0.5f, 0f), nn, Vector2.zero));
                        }
                    });
                }
            });
        }

        static void Bed(Multi f, Matrix4x4 at, InMats m)
        {
            // Head at -x, 2.1 m long and 1.6 m wide (a double), as in the original bedroom.
            f.mb.Push(at, () =>
            {
                f.Use(m.walnut).Box(new Vector3(0f, 0.17f, 0f), new Vector3(2.1f, 0.22f, 1.68f));
                f.Use(m.walnut).Box(new Vector3(-1.07f, 0.62f, 0f), new Vector3(0.06f, 1.1f, 1.72f));                // headboard
                f.Use(m.sage).Box(new Vector3(-1.02f, 0.78f, 0f), new Vector3(0.06f, 0.7f, 1.6f));                   // upholstered panel
                f.Use(m.mattress).Box(new Vector3(0.02f, 0.38f, 0f), new Vector3(2.0f, 0.2f, 1.58f));
                f.Use(m.cream).Box(new Vector3(0.28f, 0.5f, 0f), new Vector3(1.5f, 0.06f, 1.64f));                   // duvet
                f.Use(m.rose).Box(new Vector3(0.62f, 0.535f, 0f), new Vector3(0.62f, 0.02f, 1.68f));                 // throw
                foreach (float s in new[] { -0.4f, 0.4f })
                    f.Use(m.linen).Box(new Vector3(-0.78f, 0.56f, s), new Vector3(0.36f, 0.14f, 0.66f));
                f.Use(m.rose).Box(new Vector3(-0.62f, 0.58f, 0f), new Vector3(0.14f, 0.24f, 0.42f));                 // a small cushion
                foreach (float sx in new[] { -1f, 1f }) foreach (float sz in new[] { -1f, 1f })
                    f.Use(m.walnut).Box(new Vector3(sx * 1.0f, 0.03f, sz * 0.78f), new Vector3(0.08f, 0.06f, 0.08f));
            });
        }

        static void Stool(Multi f, Vector3 c, InMats m)
        {
            f.mb.Push(Matrix4x4.Translate(c), () =>
            {
                f.Use(m.walnut).Cylinder(0.19f, 0.19f, 0.7f, 0.76f, 16, true);
                f.Use(m.iron).Cylinder(0.025f, 0.025f, 0.04f, 0.7f, 8, false);
                f.Use(m.iron).Cylinder(0.2f, 0.2f, 0f, 0.03f, 16, true);
                f.Use(m.brass).Lathe(new[] { new Vector2(0.14f, 0.3f), new Vector2(0.15f, 0.32f), new Vector2(0.14f, 0.34f) }, 16);
            });
        }

        // ------------------------------------------------------------------ seats, doors, lights, slots

        static void Seat(Transform parent, string name, Vector3 pos, float yaw, Vector3 colSize)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            go.transform.localRotation = Quaternion.Euler(0f, yaw, 0f);
            var col = go.AddComponent<BoxCollider>();
            col.isTrigger = true; col.size = colSize; col.center = new Vector3(0f, colSize.y * 0.5f, 0f);
            var st = go.AddComponent<VRCStation>();
            st.PlayerMobility = VRCStation.Mobility.Immobilize;
            st.disableStationExit = false;
            st.canUseStationFromStation = true;
            var enter = new GameObject("Sit Here");
            enter.transform.SetParent(go.transform, false);
            enter.transform.localPosition = new Vector3(0f, 0.02f, 0.05f);
            st.stationEnterPlayerLocation = enter.transform;
            st.stationExitPlayerLocation = enter.transform;
            var seat = go.AddUdonSharpComponent<RBISeat>();
            seat.station = st;
            seat.sitText = name.StartsWith("Bed (Lie") ? "Lie down" : "Sit";
            EditorUtility.SetDirty(seat);
        }

        static void Solid(Transform parent, string name, Vector3 centre, Vector3 size)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var c = go.AddComponent<BoxCollider>();
            c.center = centre; c.size = size;
            GameObjectUtility.SetStaticEditorFlags(go, StaticEditorFlags.BatchingStatic);
        }

        static Transform Arrival(Transform parent, string name, Vector3 pos, float yaw)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            go.transform.localRotation = Quaternion.Euler(0f, yaw, 0f);
            return go.transform;
        }

        /// A door on the back wall (at local z = back, facing +z into the room).
        static GameObject Door(Multi f, Transform parent, string label, float x, float back, InMats m)
        {
            return DoorAt(f, parent, label, Matrix4x4.Translate(new Vector3(x, 0f, back)), m);
        }

        /// A door on any wall: `at` puts the wall's face at local z = 0, with +z into the room. Frame, panels, a brass handle and
        /// plaque; the clickable door object carries the plaque's text and, once connected, World Kit's teleporter.
        static GameObject DoorAt(Multi f, Transform parent, string label, Matrix4x4 at, InMats m)
        {
            f.mb.Push(at, () =>
            {
                f.Use(m.walnut).Box(new Vector3(0f, 1.04f, 0.03f), new Vector3(0.94f, 2.08f, 0.05f));
                foreach (float s in new[] { -1f, 1f }) f.Use(m.wainscot).Box(new Vector3(s * 0.51f, 1.06f, 0.04f), new Vector3(0.08f, 2.12f, 0.08f));
                f.Use(m.wainscot).Box(new Vector3(0f, 2.14f, 0.04f), new Vector3(1.1f, 0.08f, 0.08f));
                foreach (float py in new[] { 0.55f, 1.5f }) f.Use(m.walnut).Box(new Vector3(0f, py, 0.062f), new Vector3(0.66f, 0.7f, 0.012f));
                f.Use(m.brass).Box(new Vector3(0.36f, 1.02f, 0.09f), new Vector3(0.1f, 0.025f, 0.05f));
                f.Use(m.brass).Box(new Vector3(0f, 1.95f, 0.065f), new Vector3(0.36f, 0.08f, 0.01f));
            });
            var go = new GameObject("Door to " + label);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = at.MultiplyPoint3x4(new Vector3(0f, 1.04f, 0.08f));
            go.transform.localRotation = at.rotation;
            var col = go.AddComponent<BoxCollider>();
            col.size = new Vector3(0.94f, 2.08f, 0.1f);
            var sign = new GameObject("Plaque");
            sign.transform.SetParent(go.transform, false);
            var tmp = sign.AddComponent<TMPro.TextMeshPro>();
            tmp.rectTransform.localPosition = new Vector3(0f, 0.91f, -0.006f);
            tmp.rectTransform.localRotation = Quaternion.Euler(0f, 180f, 0f);
            tmp.text = label.ToUpperInvariant(); tmp.fontSize = 0.55f; tmp.alignment = TMPro.TextAlignmentOptions.Center;
            tmp.color = new Color(0.16f, 0.1f, 0.06f);
            tmp.rectTransform.sizeDelta = new Vector2(0.34f, 0.07f);
            return go;
        }

        /// World Kit's door: fade to black, step through, fade back in (only you move).
        static void WireDoor(GameObject door, Transform arrival, string roomName)
        {
            if (door == null || arrival == null) return;
            var d = door.GetComponent<RBIDoorTeleporter>();
            if (d == null) d = door.AddUdonSharpComponent<RBIDoorTeleporter>();
            d.destination = arrival;
            d.destinationName = "the " + roomName;
            d.fadeSphere = DoorFade();
            EditorUtility.SetDirty(d);
        }

        /// The shared fade sphere World Kit's doors use (the same one World Kit's own Door Pair makes).
        static Renderer DoorFade()
        {
            const string name = "RBI Screen Fade (doors)";
            var existing = GameObject.Find(name);
            if (existing != null && existing.GetComponent<Renderer>() != null) return existing.GetComponent<Renderer>();
            var s = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            s.name = name;
            Undo.RegisterCreatedObjectUndo(s, "Fade sphere");
            Object.DestroyImmediate(s.GetComponent<Collider>());
            s.transform.SetParent(Root(), false);
            s.transform.localScale = Vector3.one * 0.6f;
            var r = s.GetComponent<Renderer>();
            r.sharedMaterial = Mat("RBI Screen Fade", "RBI/World Kit/Screen Fade", m => m.color = new Color(0, 0, 0, 0));
            r.shadowCastingMode = ShadowCastingMode.Off; r.receiveShadows = false; r.enabled = false;
            return r;
        }

        static Light Lamp(Transform parent, string name, Vector3 pos, Color col, float range, float intensity, LightmapBakeType bake = LightmapBakeType.Baked)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            var l = go.AddComponent<Light>();
            l.type = LightType.Point; l.color = col; l.range = range; l.intensity = intensity; l.lightmapBakeType = bake;
            l.shadows = LightShadows.Soft;
            return l;
        }

        static void Probes(Transform parent, string name, Vector3 half, float ceiling)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var rp = go.AddComponent<ReflectionProbe>();
            rp.mode = ReflectionProbeMode.Baked; rp.size = new Vector3(half.x * 2f, ceiling, half.z * 2f); rp.center = new Vector3(0f, ceiling * 0.5f, 0f);
            rp.boxProjection = true; rp.importance = 2;
            var lp = new GameObject("Light Probes");
            lp.transform.SetParent(go.transform, false);
            var g = lp.AddComponent<LightProbeGroup>();
            var pts = new List<Vector3>();
            for (float x = -half.x + 0.4f; x <= half.x - 0.39f; x += Mathf.Max(0.8f, (half.x * 2f - 0.8f) / 4f))
                for (float z = -half.z + 0.4f; z <= half.z - 0.39f; z += Mathf.Max(0.8f, (half.z * 2f - 0.8f) / 4f))
                    foreach (float y in new[] { 0.4f, 1.3f, 2.4f }) pts.Add(new Vector3(x, y, z));
            g.probePositions = pts.ToArray();
        }

        /// An empty, named marker where the original world had a third-party prop: drop your own one in.
        static void Slot(Transform parent, string what, Vector3 pos, float yaw = 0f)
        {
            var go = new GameObject("Slot - " + what + " (drop your own here)");
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            go.transform.localRotation = Quaternion.Euler(0f, yaw, 0f);
        }

        /// Runs one of RBI UnX Room's or World Kit's builders and moves what it made into the room. False if it made nothing yet.
        static bool UnXRoomProp(Action make, Transform parent, string expectName, Vector3 pos, float yaw, float scale = 1f)
        {
            GameObject before = Selection.activeGameObject;
            try { make(); }
            catch (Exception e) { Debug.LogWarning("[RBI Harborlight Loft] Couldn't make " + expectName + ": " + e.Message); return false; }
            GameObject made = Selection.activeGameObject;
            if (made == null || made == before || !made.name.StartsWith(expectName)) return false;
            made.transform.SetParent(parent, false);
            made.transform.localPosition = pos;
            made.transform.localRotation = Quaternion.Euler(0f, yaw, 0f);
            made.transform.localScale = Vector3.one * scale;
            return true;
        }

        /// Adds VideoRBI's Lounge player (when VideoRBI is in the project) with its screen on a wall. Null without VideoRBI.
        static GameObject VideoRBILounge(Transform parent, Vector3 pos, float yaw)
        {
            Type t = null;
            foreach (var asm in AppDomain.CurrentDomain.GetAssemblies())
            {
                t = asm.GetType("RBI.VideoRbiEventPlayers");
                if (t != null) break;
            }
            var add = t != null ? t.GetMethod("AddLounge", System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static) : null;
            if (add == null) return null;
            GameObject p = null;
            try { p = add.Invoke(null, null) as GameObject; }
            catch (Exception e) { Debug.LogWarning("[RBI Harborlight Loft] VideoRBI couldn't add its Lounge player: " + e.Message); }
            if (p == null) return null;
            p.transform.SetParent(parent, false);
            p.transform.localPosition = pos;
            p.transform.localRotation = Quaternion.Euler(0f, yaw, 0f);
            // VideoRBI puts the Lounge's controls just under the screen, which here is inside the credenza: lay them on its
            // top instead, near the front edge and tipped well back, so they stay below the screen and read from the sofa.
            foreach (MonoBehaviour mb in p.GetComponentsInChildren<MonoBehaviour>(true))
            {
                if (mb == null || mb.GetType().Name != "PlayerControls") continue;
                GameObject root = PrefabUtility.GetNearestPrefabInstanceRoot(mb.gameObject);
                Transform c = root != null && root != p ? root.transform : mb.transform;
                c.localPosition = new Vector3(0f, LoungeConsoleTop + 0.01f, -0.3f);
                c.localRotation = Quaternion.Euler(40f, 0f, 0f);
                break;
            }
            return p;
        }

        /// The Media Lounge credenza's height: the TV's controls stand on it.
        const float LoungeConsoleTop = 0.5f;

        static Pavilion Pav(string name) { foreach (Pavilion p in LoftPavilions) if (p.name == name) return p; return LoftPavilions[0]; }

        static Transform RoomRoot(string partName, Pavilion p, out Multi f, out Multi g)
        {
            var part = Part(partName).transform;
            part.localPosition = new Vector3(p.Cx, 0f, p.Cz);
            f = new Multi(); g = new Multi();
            return part;
        }

        static void Finish(Transform part, string room, Multi f, Multi g)
        {
            GameObject fm = EmitNear(f, part, "HL_" + room + "_Furniture", true);
            if (fm != null) fm.GetComponent<MeshRenderer>().shadowCastingMode = ShadowCastingMode.On;
            EmitGlow(g, part, "HL_" + room + "_Glow");
        }

        /// The wainscot: a painted panel to 0.9 m with a moulded rail, round the room's walls (not over the window or doors).
        static void Wainscot(Multi f, float hx, float hz, InMats m, float[] doorXs, float[] leftDoorZs = null, float[] frontDoorXs = null)
        {
            MeshBuilder b = f.Use(m.wainscot);
            const float H = 0.9f, T = 0.025f;
            foreach (float s in new[] { -1f, 1f })
            {
                var zc = new List<float> { -hz };
                if (s < 0f && leftDoorZs != null) foreach (float dz in leftDoorZs) { zc.Add(dz - 0.56f); zc.Add(dz + 0.56f); }
                zc.Add(hz);
                for (int i = 0; i + 1 < zc.Count; i += 2)
                {
                    float a = zc[i], c = zc[i + 1];
                    if (c - a < 0.05f) continue;
                    b.Box(new Vector3(s * (hx - T * 0.5f), H * 0.5f, (a + c) * 0.5f), new Vector3(T, H, c - a));
                    b.Box(new Vector3(s * (hx - 0.03f), H, (a + c) * 0.5f), new Vector3(0.06f, 0.05f, c - a));
                }
            }
            // Back wall, round the doors.
            var cuts = new List<float> { -hx };
            foreach (float dx in doorXs) { cuts.Add(dx - 0.56f); cuts.Add(dx + 0.56f); }
            cuts.Add(hx);
            for (int i = 0; i + 1 < cuts.Count; i += 2)
            {
                float a = cuts[i], c = cuts[i + 1];
                if (c - a < 0.05f) continue;
                b.Box(new Vector3((a + c) * 0.5f, H * 0.5f, -hz + T * 0.5f), new Vector3(c - a, H, T));
                b.Box(new Vector3((a + c) * 0.5f, H, -hz + 0.03f), new Vector3(c - a, 0.05f, 0.06f));
            }
            // Front wall, under and beside the window (the sill wall is below the window anyway).
            var fc = new List<float> { -hx };
            if (frontDoorXs != null) foreach (float dx in frontDoorXs) { fc.Add(dx - 0.56f); fc.Add(dx + 0.56f); }
            fc.Add(hx);
            for (int i = 0; i + 1 < fc.Count; i += 2)
                if (fc[i + 1] - fc[i] > 0.05f) b.Box(new Vector3((fc[i] + fc[i + 1]) * 0.5f, Mathf.Min(H, 0.8f) * 0.5f, hz - T * 0.5f), new Vector3(fc[i + 1] - fc[i], Mathf.Min(H, 0.8f), T));
            // Skirting.
            foreach (float s in new[] { -1f, 1f }) b.Box(new Vector3(s * (hx - 0.012f), 0.06f, 0f), new Vector3(0.024f, 0.12f, hz * 2f));
        }

        // ------------------------------------------------------------------ the rooms

        [MenuItem(Menu + "Interiors/Media Lounge", false, 40)]
        public static void MediaLoungeInterior()
        {
            Pavilion p = Pav("Media Lounge");
            InMats m = InteriorMats();
            Multi f, g;
            Transform part = RoomRoot("Media Lounge Interior", p, out f, out g);
            float hx = (p.x1 - p.x0) * 0.5f - WallT, hz = (p.z1 - p.z0) * 0.5f - WallT, ceil = p.wallTop;
            Wainscot(f, hx, hz, m, new[] { -1.35f, 1.35f }, new[] { 0.4f - 0.66f, 0.4f, 0.4f + 0.66f });
            GameObject toLobby = Door(f, part, "Lobby", -1.35f, -hz, m), toBed = Door(f, part, "Bedroom", 1.35f, -hz, m);
            Arrival(part, "Arrival Point", new Vector3(0f, 0.05f, -hz + 1.1f), 0f);

            // The cinema wall (left): a walnut credenza under the TV, floor speakers either side, a bias light behind the screen.
            Cabinet(f, Matrix4x4.TRS(new Vector3(-hx + 0.25f, 0f, 0.4f), Quaternion.Euler(0f, 90f, 0f), Vector3.one), new Vector3(2.3f, LoungeConsoleTop, 0.45f), m.walnut, m.brass, 4);
            foreach (float sz in new[] { -1.15f, 1.95f })
                f.mb.Push(Matrix4x4.Translate(new Vector3(-hx + 0.2f, 0f, sz)), () =>
                {
                    f.Use(m.walnut).Box(new Vector3(0f, 0.5f, 0f), new Vector3(0.26f, 1.0f, 0.24f));
                    f.Use(m.iron).Box(new Vector3(0.131f, 0.55f, 0f), new Vector3(0.004f, 0.8f, 0.2f));
                });
            // The TV hangs 12 cm off the wall, clear of the wainscot rail; its rose bias light is a lamp behind it, not a panel.
            GameObject tv = VideoRBILounge(part, new Vector3(-hx + 0.12f, 0f, 0.4f), -90f);
            if (tv == null)
            {
                f.Use(m.iron).Box(new Vector3(-hx + 0.05f, 1.42f, 0.4f), new Vector3(0.06f, 1.34f, 2.36f));
                f.Use(m.screen).Box(new Vector3(-hx + 0.081f, 1.42f, 0.4f), new Vector3(0.004f, 1.28f, 2.3f));
                Slot(part, "VideoRBI player (install VideoRBI and rebuild)", new Vector3(-hx + 0.1f, 1.42f, 0.4f), 90f);
            }

            // The seating: a three-seat sage sofa facing the TV, a rust armchair, two beanbags, a walnut coffee table on a jute rug.
            Rug(f, new Vector3(-0.55f, 0f, 0.4f), new Vector2(2.8f, 2.2f), m.rugA);
            Sofa(f, Matrix4x4.TRS(new Vector3(0.95f, 0f, 0.4f), Quaternion.Euler(0f, -90f, 0f), Vector3.one), 2.2f, m.sage, m.walnut, m.rose);
            Armchair(f, Matrix4x4.TRS(new Vector3(-0.6f, 0f, 2.15f), Quaternion.Euler(0f, 200f, 0f), Vector3.one), m.rust, m.walnut);
            Table(f, Matrix4x4.Translate(new Vector3(-0.75f, 0f, 0.4f)), new Vector3(1.1f, 0.4f, 0.6f), m.walnut, m.walnut, true);
            foreach (Vector3 bb in new[] { new Vector3(-0.7f, 0f, -0.9f), new Vector3(-1.85f, 0f, 1.75f) })
                f.mb.Push(Matrix4x4.Translate(bb), () => f.Use(m.rose).Lathe(new[] { new Vector2(0f, 0f), new Vector2(0.34f, 0f), new Vector2(0.4f, 0.14f), new Vector2(0.36f, 0.3f), new Vector2(0.2f, 0.4f), new Vector2(0f, 0.42f) }, 16));
            Seat(part, "Sofa Seat (Left)", new Vector3(0.75f, 0.42f, -0.25f), -90f, new Vector3(0.6f, 0.5f, 0.6f));
            Seat(part, "Sofa Seat (Middle)", new Vector3(0.75f, 0.42f, 0.4f), -90f, new Vector3(0.6f, 0.5f, 0.6f));
            Seat(part, "Sofa Seat (Right)", new Vector3(0.75f, 0.42f, 1.05f), -90f, new Vector3(0.6f, 0.5f, 0.6f));
            Seat(part, "Armchair Seat", new Vector3(-0.58f, 0.45f, 2.1f), 200f, new Vector3(0.6f, 0.5f, 0.6f));
            Seat(part, "Beanbag Seat (Front)", new Vector3(-0.7f, 0.3f, -0.9f), -60f, new Vector3(0.6f, 0.4f, 0.6f));
            Seat(part, "Beanbag Seat (Window)", new Vector3(-1.85f, 0.3f, 1.75f), -120f, new Vector3(0.6f, 0.4f, 0.6f));
            Solid(part, "Sofa Collider", new Vector3(0.95f, 0.4f, 0.4f), new Vector3(0.88f, 0.8f, 2.2f));
            Solid(part, "Credenza Collider", new Vector3(-hx + 0.25f, LoungeConsoleTop * 0.5f, 0.4f), new Vector3(0.45f, LoungeConsoleTop, 2.3f));

            // The bar (right wall): a walnut counter with a brass rail, three stools, a back shelf with bottles and glasses.
            float bx = hx - 0.35f;
            f.Use(m.walnut).Box(new Vector3(bx - 0.25f, 0.52f, -1.3f), new Vector3(0.5f, 1.04f, 2.0f));
            f.Use(m.oak).Box(new Vector3(bx - 0.3f, 1.06f, -1.3f), new Vector3(0.66f, 0.05f, 2.1f));
            Rod(f.Use(m.brass), new Vector3(bx - 0.62f, 0.2f, -2.3f), new Vector3(bx - 0.62f, 0.2f, -0.3f), 0.018f, 8);
            Shelves(f, Matrix4x4.TRS(new Vector3(hx - 0.13f, 1.3f, -1.3f), Quaternion.Euler(0f, -90f, 0f), Vector3.one), new Vector3(1.8f, 1.2f, 0.22f), 3, m.walnut, null);
            for (int i = 0; i < 14; i++)
            {
                float z = -2.1f + i * 0.12f, y = 1.31f + (i % 2) * 0.4f;
                float hgt = 0.18f + 0.08f * Hash(i, 3, 91);
                f.mb.Push(Matrix4x4.Translate(new Vector3(hx - 0.13f, y, z)), () =>
                    f.Use(i % 3 == 0 ? m.ceramic : m.bottle).Lathe(new[] { new Vector2(0f, 0f), new Vector2(0.035f, 0f), new Vector2(0.035f, hgt * 0.65f), new Vector2(0.012f, hgt * 0.85f), new Vector2(0.012f, hgt), new Vector2(0f, hgt) }, 10));
            }
            foreach (float sz in new[] { -2.0f, -1.3f, -0.6f }) { Stool(f, new Vector3(bx - 0.95f, 0f, sz), m); Seat(part, "Bar Stool", new Vector3(bx - 0.95f, 0.72f, sz), 90f, new Vector3(0.4f, 0.4f, 0.4f)); }
            Solid(part, "Bar Collider", new Vector3(bx - 0.25f, 0.55f, -1.3f), new Vector3(0.55f, 1.1f, 2.1f));

            // Lamps, pendants, a sconce between the doors, a plant, prints, the fish tank.
            FloorLamp(f, g, new Vector3(1.6f, 0f, 2.0f), m);
            Pendant(f, g, new Vector3(-0.75f, 2.35f, 0.4f), ceil, m);
            Pendant(f, g, new Vector3(-0.6f, 2.35f, 2.1f), ceil, m);
            Pendant(f, g, new Vector3(bx - 0.3f, 2.2f, -1.3f), ceil, m);
            f.Use(m.brass).Box(new Vector3(0f, 1.9f, -hz + 0.04f), new Vector3(0.14f, 0.2f, 0.06f));
            g.Use(m.glowShade).Box(new Vector3(0f, 2.02f, -hz + 0.09f), new Vector3(0.2f, 0.14f, 0.1f));
            Plant(f, new Vector3(-hx + 0.38f, 0f, hz - 0.38f), 1.1f, m, 7);
            Print(f, new Vector3(hx - 0.02f, 1.75f, 1.2f), Vector3.left, new Vector2(0.6f, 0.8f), m.walnut, m.printA);
            Print(f, new Vector3(-2.6f, 1.7f, -hz + 0.02f), Vector3.forward, new Vector2(0.5f, 0.66f), m.walnut, m.printB);
            Cabinet(f, Matrix4x4.TRS(new Vector3(-hx + 0.25f, 0f, 2.45f), Quaternion.Euler(0f, 90f, 0f), Vector3.one), new Vector3(0.8f, 0.72f, 0.4f), m.walnut, m.brass, 2);
            // UnX Room's tank shows its water on its -z face: turn that to the room (+x here).
            if (!UnXRoomProp(RBI.UnX.RBIUnXRoomBuilder.FishTank, part, "RBI Fish Tank", new Vector3(-hx + 0.25f, 0.72f, 2.45f), -90f))
                Slot(part, "Fish tank", new Vector3(-hx + 0.25f, 0.72f, 2.45f), 90f);
            Slot(part, "Books on the coffee table", new Vector3(-0.75f, 0.41f, 0.4f));
            Slot(part, "Plushies on the sofa", new Vector3(0.86f, 0.51f, 0.4f), -90f);

            // Light: warm practicals (baked), the TV's rose bias (mixed, so it stays when the bake is done), a cool fill from the window.
            Transform lights = new GameObject("Lights").transform; lights.SetParent(part, false);
            Lamp(lights, "Pendant (Coffee Table) 2700K", new Vector3(-0.75f, 2.2f, 0.4f), new Color(1f, 0.76f, 0.5f), 4.5f, 1.1f);
            Lamp(lights, "Pendant (Bar) 2700K", new Vector3(bx - 0.3f, 2.05f, -1.3f), new Color(1f, 0.76f, 0.5f), 3.5f, 0.9f);
            Lamp(lights, "Floor Lamp 2700K", new Vector3(1.6f, 1.5f, 2.0f), new Color(1f, 0.74f, 0.48f), 3.5f, 0.9f);
            Lamp(lights, "TV Bias Rose", new Vector3(-hx + 0.3f, 1.42f, 0.4f), new Color(0.9f, 0.5f, 0.56f), 3f, 0.6f, LightmapBakeType.Mixed);
            Lamp(lights, "Window Fill (Twilight)", new Vector3(0f, 1.75f, hz - 0.15f), new Color(0.55f, 0.62f, 0.85f), 5f, 0.5f);
            Probes(part, "Reflection and Light Probes", new Vector3(hx, 0f, hz), ceil);

            Finish(part, "MediaLounge", f, g);
            Done(part.gameObject, "Media Lounge Interior: the cinema wall with " + (tv != null ? "a VideoRBI Lounge player" : "a TV (install VideoRBI and rebuild for a working player)") +
                                  ", a walnut credenza and floor speakers; a sage three-seat sofa, a rust armchair and two beanbags (all sittable) round a walnut " +
                                  "coffee table on a jute rug; a walnut bar with three stools and a bottle shelf; pendants, a floor lamp, a sconce, prints, a plant, " +
                                  "a fish tank, wainscot and two doors (to the lobby and the bedroom; wire them with Interiors > Connect the Doors).");
        }

        [MenuItem(Menu + "Interiors/Bedroom", false, 41)]
        public static void BedroomInterior()
        {
            Pavilion p = Pav("Bedroom");
            InMats m = InteriorMats();
            Multi f, g;
            Transform part = RoomRoot("Bedroom Interior", p, out f, out g);
            float hx = (p.x1 - p.x0) * 0.5f - WallT, hz = (p.z1 - p.z0) * 0.5f - WallT, ceil = p.wallTop;
            Wainscot(f, hx, hz, m, new[] { -1.35f, 1.35f });
            Door(f, part, "Lobby", -1.35f, -hz, m); Door(f, part, "Media Lounge", 1.35f, -hz, m);
            Arrival(part, "Arrival Point", new Vector3(0f, 0.05f, -hz + 1.1f), 0f);

            // The bed against the left wall, nightstands with lamps, a cream and sage rug.
            Rug(f, new Vector3(-2.05f, 0f, 0.6f), new Vector2(2.4f, 2.6f), m.rugB);
            Bed(f, Matrix4x4.Translate(new Vector3(-hx + 1.1f, 0f, 0.55f)), m);
            foreach (float sz in new[] { -0.6f, 1.7f })
            {
                Cabinet(f, Matrix4x4.TRS(new Vector3(-hx + 0.25f, 0f, sz), Quaternion.Euler(0f, 90f, 0f), Vector3.one), new Vector3(0.48f, 0.55f, 0.4f), m.walnut, m.brass, 1);
                TableLamp(f, g, new Vector3(-hx + 0.25f, 0.55f, sz), m);
            }
            Seat(part, "Bed (Lie Down)", new Vector3(-hx + 1.0f, 0.5f, 0.3f), 90f, new Vector3(0.7f, 0.4f, 1.6f));
            Seat(part, "Bed (Sit on the Edge)", new Vector3(-hx + 1.4f, 0.48f, 1.35f), 0f, new Vector3(0.6f, 0.4f, 0.4f));
            Solid(part, "Bed Collider", new Vector3(-hx + 1.1f, 0.27f, 0.55f), new Vector3(2.1f, 0.54f, 1.68f));

            // Posters above the bed, fairy lights along the wall top, curtains at the window.
            Print(f, new Vector3(-hx + 0.02f, 1.9f, 0.05f), Vector3.right, new Vector2(0.42f, 0.56f), m.oak, m.printC);
            Print(f, new Vector3(-hx + 0.02f, 2.05f, 1.0f), Vector3.right, new Vector2(0.36f, 0.48f), m.oak, m.printB);
            Print(f, new Vector3(hx - 0.02f, 1.75f, -1.6f), Vector3.left, new Vector2(0.5f, 0.66f), m.oak, m.printA);
            for (int i = 0; i <= 24; i++)
            {
                float t = i / 24f, z = Mathf.Lerp(-hz + 0.4f, hz - 0.4f, t), y = 2.82f - 0.18f * Mathf.Sin(Mathf.Repeat(t * 3f, 1f) * Mathf.PI);
                g.Use(m.glowBulb).Sphere(new Vector3(-hx + 0.05f, y, z), 0.022f, 6);
                if (i < 24)
                {
                    float t1 = (i + 1) / 24f, z1 = Mathf.Lerp(-hz + 0.4f, hz - 0.4f, t1), y1 = 2.82f - 0.18f * Mathf.Sin(Mathf.Repeat(t1 * 3f, 1f) * Mathf.PI);
                    Rod(f.Use(m.iron), new Vector3(-hx + 0.05f, y + 0.02f, z), new Vector3(-hx + 0.05f, y1 + 0.02f, z1), 0.003f, 3);
                }
            }
            foreach (float s in new[] { -1f, 1f })
                f.mb.Push(Matrix4x4.Translate(new Vector3(s * ((p.winX1 - p.winX0) * 0.5f + 0.3f), 0f, hz - 0.08f)), () =>
                {
                    MeshBuilder b = f.Use(m.cream);
                    for (int k = 0; k < 6; k++) b.Box(new Vector3(-0.25f + k * 0.1f, 1.42f, Mathf.Sin(k * 1.7f) * 0.025f), new Vector3(0.11f, 2.6f, 0.03f));
                });
            Rod(f.Use(m.brass), new Vector3(-(p.winX1 - p.winX0) * 0.5f - 0.7f, 2.78f, hz - 0.08f), new Vector3((p.winX1 - p.winX0) * 0.5f + 0.7f, 2.78f, hz - 0.08f), 0.015f, 8);

            // The gaming desk by the window (right), a chair, a bookcase on the right wall.
            Table(f, Matrix4x4.Translate(new Vector3(hx - 0.4f, 0f, 1.6f)), new Vector3(0.7f, 0.75f, 1.4f), m.oak, m.iron);
            f.mb.Push(Matrix4x4.TRS(new Vector3(hx - 1.1f, 0f, 1.6f), Quaternion.Euler(0f, 90f, 0f), Vector3.one), () =>
            {
                f.Use(m.iron).Cylinder(0.3f, 0.3f, 0.05f, 0.07f, 10, true);
                f.Use(m.iron).Cylinder(0.03f, 0.03f, 0.07f, 0.45f, 8, false);
                f.Use(m.rose).Box(new Vector3(0f, 0.5f, 0f), new Vector3(0.5f, 0.08f, 0.48f));
                f.Use(m.rose).Box(new Vector3(0f, 0.85f, -0.23f), new Vector3(0.46f, 0.62f, 0.07f));
            });
            Seat(part, "Desk Chair", new Vector3(hx - 1.1f, 0.47f, 1.6f), 90f, new Vector3(0.5f, 0.5f, 0.5f));
            f.Use(m.iron).Box(new Vector3(hx - 0.55f, 0.765f, 1.6f), new Vector3(0.16f, 0.02f, 0.45f));                         // keyboard
            Shelves(f, Matrix4x4.TRS(new Vector3(hx - 0.17f, 0f, -0.9f), Quaternion.Euler(0f, -90f, 0f), Vector3.one), new Vector3(0.9f, 1.8f, 0.32f), 5, m.walnut, m.books);
            Solid(part, "Desk Collider", new Vector3(hx - 0.4f, 0.38f, 1.6f), new Vector3(0.7f, 0.76f, 1.4f));
            Solid(part, "Bookcase Collider", new Vector3(hx - 0.17f, 0.9f, -0.9f), new Vector3(0.34f, 1.8f, 0.9f));
            bool monitor = UnXRoomProp(RBI.UnX.RBIUnXRoomBuilder.CrtMonitor, part, "RBI CRT Monitor", new Vector3(hx - 0.3f, 0.75f, 1.6f), -90f);
            if (!monitor) Slot(part, "Monitor", new Vector3(hx - 0.3f, 0.75f, 1.6f), -90f);
            if (!UnXRoomProp(RBI.UnX.RBIUnXRoomBuilder.LavaLamp, part, "RBI Lava Lamp", new Vector3(hx - 0.3f, 0.75f, 2.15f), 0f))
                Slot(part, "Lava lamp", new Vector3(hx - 0.3f, 0.75f, 2.15f));
            if (!UnXRoomProp(RBI.UnX.RBIUnXRoomBuilder.SegmentClock, part, "RBI Segment Clock", new Vector3(-hx + 0.25f, 0.55f, -0.45f), 90f))
                Slot(part, "Clock", new Vector3(-hx + 0.25f, 0.55f, -0.45f), 90f);
            Plant(f, new Vector3(hx - 0.35f, 0f, -hz + 0.35f), 0.9f, m, 13);
            if (!UnXRoomProp(RBIWorldKitBuilder.Mirror, part, "RBI Mirror", new Vector3(hx - 0.03f, 0.35f, 0.2f), 90f, 0.75f))
                Slot(part, "Mirror", new Vector3(hx - 0.03f, 1.5f, 0.2f), 90f);
            Slot(part, "Plushies on the bed", new Vector3(-hx + 0.5f, 0.6f, 0.55f), 90f);
            Slot(part, "Book on the nightstand", new Vector3(-hx + 0.25f, 0.56f, 1.55f), 90f);

            Transform lights = new GameObject("Lights").transform; lights.SetParent(part, false);
            Lamp(lights, "Bedside Lamp (Window) 2700K", new Vector3(-hx + 0.25f, 0.85f, 1.7f), new Color(1f, 0.74f, 0.48f), 3f, 0.8f);
            Lamp(lights, "Bedside Lamp (Door) 2700K", new Vector3(-hx + 0.25f, 0.85f, -0.6f), new Color(1f, 0.74f, 0.48f), 3f, 0.8f);
            Lamp(lights, "Fairy Lights 2600K", new Vector3(-hx + 0.3f, 2.6f, 0f), new Color(1f, 0.7f, 0.42f), 4f, 0.7f);
            Lamp(lights, "Window Fill (Twilight)", new Vector3(0f, 1.75f, hz - 0.15f), new Color(0.55f, 0.62f, 0.85f), 5f, 0.5f);
            Probes(part, "Reflection and Light Probes", new Vector3(hx, 0f, hz), ceil);

            Finish(part, "Bedroom", f, g);
            Done(part.gameObject, "Bedroom Interior: a double bed with a sage headboard, cream duvet and rose throw (lie down or sit on it), walnut " +
                                  "nightstands with lamps, a cream and sage rug, posters, fairy lights, curtains, a gaming desk with " +
                                  (monitor ? "an RBI CRT monitor" : "a monitor slot") + " and chair, a bookcase, a mirror, a plant, wainscot and two doors.");
        }

        [MenuItem(Menu + "Interiors/Lobby", false, 42)]
        public static void LobbyInterior()
        {
            Pavilion p = Pav("Lobby");
            InMats m = InteriorMats();
            Multi f, g;
            Transform part = RoomRoot("Lobby Interior", p, out f, out g);
            float hx = (p.x1 - p.x0) * 0.5f - WallT, hz = (p.z1 - p.z0) * 0.5f - WallT, ceil = p.wallTop;
            Wainscot(f, hx, hz, m, new[] { -2.3f, 2.3f }, new[] { -1.66f });
            DoorAt(f, part, "Pier House", Matrix4x4.TRS(new Vector3(-hx, 0f, -1.66f), Quaternion.Euler(0f, 90f, 0f), Vector3.one), m);
            Door(f, part, "Media Lounge", -2.3f, -hz, m); Door(f, part, "Bedroom", 2.3f, -hz, m);
            Arrival(part, "Arrival Point", new Vector3(0f, 0.05f, -hz + 1.2f), 0f);
            Arrival(part, "Arrival from the Pier House", new Vector3(-hx + 1.1f, 0.05f, -1.66f), 90f);

            // The hearth (left wall): a stone surround and hearth slab, a walnut mantel, glowing embers behind a black grate.
            f.mb.Push(Matrix4x4.Translate(new Vector3(-hx, 0f, 0f)), () =>
            {
                f.Use(m.hearth).Box(new Vector3(0.22f, 0.65f, -0.62f), new Vector3(0.44f, 1.3f, 0.34f));
                f.Use(m.hearth).Box(new Vector3(0.22f, 0.65f, 0.62f), new Vector3(0.44f, 1.3f, 0.34f));
                f.Use(m.hearth).Box(new Vector3(0.22f, 1.18f, 0f), new Vector3(0.44f, 0.26f, 0.9f));
                f.Use(m.hearth).Box(new Vector3(0.45f, 0.04f, 0f), new Vector3(0.9f, 0.08f, 1.9f));
                f.Use(m.iron).Box(new Vector3(0.03f, 0.55f, 0f), new Vector3(0.06f, 1.0f, 0.9f));
                f.Use(m.walnut).Box(new Vector3(0.26f, 1.35f, 0f), new Vector3(0.52f, 0.08f, 1.85f));
                for (int i = 0; i < 6; i++) f.Use(m.iron).Box(new Vector3(0.4f, 0.3f, -0.36f + i * 0.144f), new Vector3(0.02f, 0.44f, 0.02f));
            });
            g.mb.Push(Matrix4x4.Translate(new Vector3(-hx + 0.2f, 0.12f, 0f)), () =>
            {
                for (int i = 0; i < 5; i++) g.Use(m.glowEmber).Box(new Vector3(0.02f * i, 0.05f + 0.03f * (i % 2), -0.25f + i * 0.12f), new Vector3(0.24f, 0.08f, 0.1f));
            });
            Light fire = Lamp(part, "Hearth Glow", new Vector3(-hx + 0.6f, 0.4f, 0f), new Color(1f, 0.5f, 0.2f), 4.5f, 1.2f, LightmapBakeType.Mixed);
            fire.gameObject.AddComponent<Animator>().runtimeAnimatorController = FlickerController();
            Print(f, new Vector3(-hx + 0.02f, 1.95f, 0f), Vector3.right, new Vector2(0.56f, 0.74f), m.walnut, m.printA);
            Solid(part, "Hearth Collider", new Vector3(-hx + 0.22f, 0.7f, 0f), new Vector3(0.44f, 1.4f, 1.9f));

            // Sofa facing the hearth, a coffee table, rug, an armchair.
            Rug(f, new Vector3(-1.5f, 0f, 0f), new Vector2(2.4f, 2.6f), m.rugB);
            Sofa(f, Matrix4x4.TRS(new Vector3(-0.2f, 0f, 0f), Quaternion.Euler(0f, -90f, 0f), Vector3.one), 2.2f, m.rose, m.walnut, m.sage);
            Table(f, Matrix4x4.Translate(new Vector3(-1.5f, 0f, 0f)), new Vector3(0.6f, 0.42f, 1.0f), m.walnut, m.walnut, true);
            Armchair(f, Matrix4x4.TRS(new Vector3(-1.2f, 0f, -1.9f), Quaternion.Euler(0f, 20f, 0f), Vector3.one), m.sage, m.walnut);
            Seat(part, "Sofa Seat (Left)", new Vector3(-0.4f, 0.42f, -0.65f), -90f, new Vector3(0.6f, 0.5f, 0.6f));
            Seat(part, "Sofa Seat (Middle)", new Vector3(-0.4f, 0.42f, 0f), -90f, new Vector3(0.6f, 0.5f, 0.6f));
            Seat(part, "Sofa Seat (Right)", new Vector3(-0.4f, 0.42f, 0.65f), -90f, new Vector3(0.6f, 0.5f, 0.6f));
            Seat(part, "Armchair Seat", new Vector3(-1.19f, 0.45f, -1.87f), 20f, new Vector3(0.6f, 0.5f, 0.6f));
            Solid(part, "Sofa Collider", new Vector3(-0.2f, 0.4f, 0f), new Vector3(0.88f, 0.8f, 2.2f));

            // The kitchen (right wall): base cabinets with an oak worktop, a sink, open shelves with mugs, a kettle.
            Cabinet(f, Matrix4x4.TRS(new Vector3(hx - 0.3f, 0f, -0.6f), Quaternion.Euler(0f, -90f, 0f), Vector3.one), new Vector3(2.6f, 0.88f, 0.6f), m.sage, m.brass, 4);
            f.Use(m.oak).Box(new Vector3(hx - 0.31f, 0.91f, -0.6f), new Vector3(0.64f, 0.05f, 2.66f));
            f.Use(m.ceramic).Box(new Vector3(hx - 0.32f, 0.86f, -1.2f), new Vector3(0.42f, 0.1f, 0.5f));
            Rod(f.Use(m.brass), new Vector3(hx - 0.08f, 0.94f, -1.2f), new Vector3(hx - 0.08f, 1.22f, -1.2f), 0.012f, 8);
            Rod(f.Use(m.brass), new Vector3(hx - 0.08f, 1.22f, -1.2f), new Vector3(hx - 0.25f, 1.22f, -1.2f), 0.012f, 8);
            foreach (float sy in new[] { 1.5f, 1.9f })
            {
                f.Use(m.oak).Box(new Vector3(hx - 0.14f, sy, -0.6f), new Vector3(0.28f, 0.035f, 2.2f));
                for (int i = 0; i < 7; i++)
                {
                    float z = -1.5f + i * 0.3f;
                    f.mb.Push(Matrix4x4.Translate(new Vector3(hx - 0.14f, sy + 0.018f, z)), () =>
                        f.Use(i % 2 == 0 ? m.ceramic : m.rose).Lathe(new[] { new Vector2(0f, 0f), new Vector2(0.04f, 0f), new Vector2(0.045f, 0.1f), new Vector2(0.04f, 0.1f), new Vector2(0.036f, 0.008f), new Vector2(0f, 0.008f) }, 12));
                }
            }
            f.mb.Push(Matrix4x4.Translate(new Vector3(hx - 0.3f, 0.935f, 0.2f)), () => f.Use(m.iron).Lathe(new[] { new Vector2(0f, 0f), new Vector2(0.09f, 0f), new Vector2(0.1f, 0.12f), new Vector2(0.06f, 0.2f), new Vector2(0f, 0.21f) }, 14));
            Solid(part, "Kitchen Collider", new Vector3(hx - 0.3f, 0.47f, -0.6f), new Vector3(0.62f, 0.94f, 2.66f));

            // A table for two by the window, with two chairs.
            Table(f, Matrix4x4.Translate(new Vector3(1.8f, 0f, 2.6f)), new Vector3(0.9f, 0.74f, 0.9f), m.oak, m.iron);
            foreach (float s in new[] { -1f, 1f })
            {
                Vector3 c = new Vector3(1.8f + s * 0.65f, 0f, 2.6f);
                f.mb.Push(Matrix4x4.TRS(c, Quaternion.Euler(0f, s > 0 ? -90f : 90f, 0f), Vector3.one), () =>
                {
                    f.Use(m.walnut).Box(new Vector3(0f, 0.45f, 0f), new Vector3(0.44f, 0.04f, 0.44f));
                    f.Use(m.walnut).Box(new Vector3(0f, 0.72f, -0.2f), new Vector3(0.42f, 0.5f, 0.03f));
                    foreach (float sx in new[] { -1f, 1f }) foreach (float sz in new[] { -1f, 1f })
                        f.Use(m.walnut).Box(new Vector3(sx * 0.19f, 0.22f, sz * 0.19f), new Vector3(0.035f, 0.44f, 0.035f));
                });
                Seat(part, "Table Chair", c + Vector3.up * 0.45f, s > 0 ? -90f : 90f, new Vector3(0.44f, 0.4f, 0.44f));
            }
            TableLamp(f, g, new Vector3(1.8f, 0.74f, 2.6f), m);

            // The aquarium on a stand against the back wall between the doors; pendants; plants.
            Cabinet(f, Matrix4x4.Translate(new Vector3(0f, 0f, -hz + 0.25f)), new Vector3(1.3f, 0.75f, 0.45f), m.walnut, m.brass, 2);
            // Its water face (-z) turned to the room (+z here).
            if (!UnXRoomProp(RBI.UnX.RBIUnXRoomBuilder.FishTank, part, "RBI Fish Tank", new Vector3(0f, 0.75f, -hz + 0.25f), 180f, 2f))
                Slot(part, "Aquarium", new Vector3(0f, 0.75f, -hz + 0.25f));
            Pendant(f, g, new Vector3(-1.5f, 2.3f, 0f), ceil, m);
            Pendant(f, g, new Vector3(1.8f, 2.1f, 2.6f), ceil, m);
            Plant(f, new Vector3(-hx + 0.38f, 0f, hz - 0.38f), 1.15f, m, 3);
            Plant(f, new Vector3(hx - 0.38f, 0f, -hz + 0.38f), 0.8f, m, 5);
            Slot(part, "Plushies on the sofa", new Vector3(-0.3f, 0.51f, 0f), -90f);

            Transform lights = new GameObject("Lights").transform; lights.SetParent(part, false);
            Lamp(lights, "Pendant (Sofa) 2700K", new Vector3(-1.5f, 2.15f, 0f), new Color(1f, 0.76f, 0.5f), 4.5f, 1.0f);
            Lamp(lights, "Pendant (Table) 2700K", new Vector3(1.8f, 1.95f, 2.6f), new Color(1f, 0.76f, 0.5f), 3.5f, 0.9f);
            Lamp(lights, "Kitchen Shelf 3000K", new Vector3(hx - 0.4f, 2.1f, -0.6f), new Color(1f, 0.82f, 0.6f), 3f, 0.6f);
            Lamp(lights, "Window Fill (Twilight)", new Vector3(0f, 1.75f, hz - 0.15f), new Color(0.55f, 0.62f, 0.85f), 5f, 0.5f);
            Probes(part, "Reflection and Light Probes", new Vector3(hx, 0f, hz), ceil);

            Finish(part, "Lobby", f, g);
            Done(part.gameObject, "Lobby Interior: a stone hearth with a walnut mantel and flickering embers, a rose sofa and sage armchair (sittable) " +
                                  "round a coffee table on a rug, a sage kitchen with an oak worktop, sink, shelves of mugs and a kettle, a table for two by the " +
                                  "window, an aquarium between the doors, pendants, plants, wainscot and two doors.");
        }

        [MenuItem(Menu + "Interiors/Connect the Doors", false, 60)]
        public static void ConnectDoors()
        {
            Transform root = Root();
            Transform lobby = root.Find("Lobby Interior"), media = root.Find("Media Lounge Interior"), bed = root.Find("Bedroom Interior"), foyer = root.Find("Spawn Pier House Interior");
            Func<Transform, Transform> arrive = t => t != null ? t.Find("Arrival Point") : null;
            Func<Transform, string, GameObject> door = (t, to) => { Transform d = t != null ? t.Find("Door to " + to) : null; return d != null ? d.gameObject : null; };
            int n = 0;
            var links = new (GameObject door, Transform to, string room)[] {
                (door(lobby, "Media Lounge"), arrive(media), "Media Lounge"), (door(lobby, "Bedroom"), arrive(bed), "Bedroom"),
                (door(media, "Lobby"), arrive(lobby), "lobby"), (door(media, "Bedroom"), arrive(bed), "Bedroom"),
                (door(bed, "Lobby"), arrive(lobby), "lobby"), (door(bed, "Media Lounge"), arrive(media), "Media Lounge"),
                (door(lobby, "Pier House"), arrive(foyer), "pier house"), (door(foyer, "Lobby"), foyer != null && lobby != null ? lobby.Find("Arrival from the Pier House") : null, "lobby") };
            foreach (var l in links)
            {
                if (l.door == null || l.to == null) continue;
                WireDoor(l.door, l.to, l.room); n++;
            }
            Debug.Log("[RBI Harborlight Loft] Connected " + n + " of 8 doors between the pier house, the lobby, the Media Lounge and the Bedroom." +
                      (n < 8 ? " Build all four interiors, then run this again." : ""));
        }

        [MenuItem(Menu + "Interiors/Build All Four", false, 50)]
        public static void BuildInteriors()
        {
            PierHouseInterior(); LobbyInterior(); MediaLoungeInterior(); BedroomInterior(); ConnectDoors();
        }

        [MenuItem(Menu + "Interiors/Spawn Pier House (Foyer)", false, 39)]
        public static void PierHouseInterior()
        {
            InMats m = InteriorMats();
            var part = Part("Spawn Pier House Interior").transform;
            part.SetPositionAndRotation(PierHouseAt, Quaternion.Euler(0f, PierHouseYaw, 0f));
            var f = new Multi(); var g = new Multi();
            float hx = PHX - PHWallT, hz = PHZ - PHWallT, ceil = PHTop - 0.2f;
            // Wainscot on the side walls and the front (the back wall has the arched window).
            Wainscot(f, hx, hz, m, new float[0], new[] { -0.4f }, new[] { 0f });
            DoorAt(f, part, "Lobby", Matrix4x4.TRS(new Vector3(0f, 0f, hz), Quaternion.Euler(0f, 180f, 0f), Vector3.one), m);
            Arrival(part, "Arrival Point", new Vector3(0f, 0.05f, 1.45f), 180f);
            var spawn = Arrival(part, "Spawn Point (put it in the scene descriptor's Spawns)", new Vector3(0f, 0.05f, -1.3f), 0f);

            // The spawn pad: a brass ring and compass inlay in the floor; a coir welcome mat at the door.
            f.mb.Push(Matrix4x4.Translate(new Vector3(0f, 0.004f, -1.3f)), () =>
            {
                f.Use(m.brass).Lathe(new[] { new Vector2(0.42f, 0f), new Vector2(0.46f, 0f) }, 32);
                MeshBuilder b = f.Use(m.brass);
                for (int i = 0; i < 4; i++)
                {
                    float a = i * Mathf.PI * 0.5f;
                    Vector3 d = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)), sd = new Vector3(-d.z, 0f, d.x);
                    b.Quad(b.Vert(sd * 0.05f, Vector3.up, Vector2.zero), b.Vert(d * 0.38f, Vector3.up, Vector2.zero), b.Vert(-sd * 0.05f, Vector3.up, Vector2.zero), b.Vert(Vector3.zero, Vector3.up, Vector2.zero));
                }
            });
            Rug(f, new Vector3(0f, 0f, hz - 0.6f), new Vector2(1.2f, 0.7f), CoirMat());

            // A walnut console with a lamp (right), an umbrella stand and the world directory by the door, a bench under the window.
            Table(f, Matrix4x4.TRS(new Vector3(hx - 0.22f, 0f, 1.2f), Quaternion.Euler(0f, 90f, 0f), Vector3.one), new Vector3(1.1f, 0.8f, 0.36f), m.walnut, m.walnut);
            TableLamp(f, g, new Vector3(hx - 0.22f, 0.8f, 1.45f), m);
            f.mb.Push(Matrix4x4.Translate(new Vector3(-1.05f, 0f, hz - 0.28f)), () =>
            {
                f.Use(m.brass).Lathe(new[] { new Vector2(0f, 0f), new Vector2(0.13f, 0f), new Vector2(0.13f, 0.55f), new Vector2(0.12f, 0.55f), new Vector2(0.12f, 0.02f), new Vector2(0f, 0.02f) }, 16);
                foreach (float a in new[] { 0.3f, 2.4f })
                    Rod(f.Use(m.iron), new Vector3(Mathf.Cos(a) * 0.05f, 0.02f, Mathf.Sin(a) * 0.05f), new Vector3(Mathf.Cos(a) * 0.08f, 0.85f, Mathf.Sin(a) * 0.08f), 0.012f, 6);
            });
            Print(f, new Vector3(-2.0f, 1.55f, hz - 0.02f), Vector3.back, new Vector2(0.7f, 0.9f), m.walnut, DirectoryMat());
            f.Use(m.walnut).Box(new Vector3(0f, 0.42f, -hz + 0.25f), new Vector3(1.4f, 0.06f, 0.42f));
            foreach (float s in new[] { -0.62f, 0.62f }) f.Use(m.walnut).Box(new Vector3(s, 0.2f, -hz + 0.25f), new Vector3(0.06f, 0.4f, 0.38f));
            f.Use(m.sage).Box(new Vector3(0f, 0.49f, -hz + 0.25f), new Vector3(1.32f, 0.08f, 0.4f));
            Seat(part, "Window Bench (Left)", new Vector3(-0.35f, 0.45f, -hz + 0.3f), 0f, new Vector3(0.6f, 0.4f, 0.42f));
            Seat(part, "Window Bench (Right)", new Vector3(0.35f, 0.45f, -hz + 0.3f), 0f, new Vector3(0.6f, 0.4f, 0.42f));
            Solid(part, "Console Collider", new Vector3(hx - 0.22f, 0.4f, 1.2f), new Vector3(0.36f, 0.8f, 1.1f));
            Plant(f, new Vector3(-hx + 0.35f, 0f, hz - 0.35f), 0.8f, m, 21);

            // World Kit: the mirror (left), the guestbook by the door, the Welcome Guide with Night Mode (right).
            if (!UnXRoomProp(RBIWorldKitBuilder.Mirror, part, "RBI Mirror", new Vector3(-hx + 0.03f, 0.25f, -0.4f), -90f, 0.75f)) Slot(part, "Mirror", new Vector3(-hx + 0.03f, 1.4f, -0.4f), -90f);
            if (!UnXRoomProp(RBIWorldKitBuilder.Guestbook, part, "RBI Guestbook", new Vector3(1.95f, 0.1f, hz - 0.03f), 0f, 0.8f)) Slot(part, "Guestbook", new Vector3(1.95f, 1.5f, hz - 0.03f), 0f);
            if (!UnXRoomProp(RBIWorldKitBuilder.WelcomeGuide, part, "RBI Welcome Guide", new Vector3(hx - 0.03f, 0f, -0.9f), 90f)) Slot(part, "Welcome Guide", new Vector3(hx - 0.03f, 1.4f, -0.9f), 90f);

            Transform lights = new GameObject("Lights").transform; lights.SetParent(part, false);
            Lamp(lights, "Sconce (Left) 2600K", new Vector3(-hx + 0.3f, 2.2f, 1.2f), new Color(1f, 0.72f, 0.45f), 3.5f, 0.8f);
            Lamp(lights, "Sconce (Right) 2600K", new Vector3(hx - 0.3f, 2.2f, -1.2f), new Color(1f, 0.72f, 0.45f), 3.5f, 0.8f);
            Lamp(lights, "Console Lamp 2700K", new Vector3(hx - 0.25f, 1.1f, 1.45f), new Color(1f, 0.74f, 0.48f), 2.5f, 0.6f);
            Lamp(lights, "Fill 3500K", new Vector3(0f, ceil - 0.4f, 0f), new Color(1f, 0.86f, 0.7f), 5f, 0.35f);
            foreach (float s in new[] { -1f, 1f })
            {
                f.Use(m.brass).Box(new Vector3(s * (hx - 0.03f), 2.1f, -s * 1.2f), new Vector3(0.06f, 0.2f, 0.14f));
                g.Use(m.glowShade).Box(new Vector3(s * (hx - 0.09f), 2.22f, -s * 1.2f), new Vector3(0.12f, 0.14f, 0.2f));
            }
            Probes(part, "Reflection and Light Probes", new Vector3(hx, 0f, hz), ceil);

            Finish(part, "PierHouseFoyer", f, g);
            Done(part.gameObject, "Spawn Pier House Interior: the arrival foyer, with a brass spawn inlay (set its Spawn Point in your scene " +
                                  "descriptor), a coir mat, a walnut console and lamp, an umbrella stand, the world directory, a window bench, " +
                                  "World Kit's mirror, guestbook and Welcome Guide with Night Mode, sconces and a door to the lobby.");
        }

        static Material CoirMat()
        {
            return InTex("Mat_Interior_CoirMat", RugTex("Tex_Interior_CoirMat", new Color(0.55f, 0.42f, 0.26f), new Color(0.30f, 0.22f, 0.14f), new Color(0.30f, 0.22f, 0.14f), 431), 0.02f, true);
        }

        /// The world directory: the rooms and where they are, in walnut and brass colours, on cream paper.
        static Material DirectoryMat()
        {
            const int W = 192, H = 256; var px = new Color[W * H];
            Color paper = new Color(0.93f, 0.89f, 0.82f), ink = new Color(0.24f, 0.14f, 0.09f), rose = new Color(0.77f, 0.42f, 0.47f);
            for (int y = 0; y < H; y++)
                for (int x = 0; x < W; x++)
                {
                    float u = x / (float)(W - 1), v = y / (float)(H - 1);
                    Color c = paper;
                    if (u < 0.05f || u > 0.95f || v < 0.04f || v > 0.96f) c = ink;
                    else if (v > 0.82f && v < 0.9f && Mathf.Abs(u - 0.5f) < 0.32f) c = Mathf.Repeat(u * 30f, 1f) < 0.6f ? rose : paper;   // a heading
                    else
                        for (int r = 0; r < 5; r++)
                        {
                            float row = 0.7f - r * 0.13f;
                            if (Mathf.Abs(v - row) < 0.02f && u > 0.12f && u < 0.55f + 0.1f * Hash(r, 1, 7) && Mathf.Repeat(u * 40f, 1f) < 0.7f) c = ink;
                            if (Mathf.Abs(v - row) < 0.025f && Mathf.Abs(u - 0.82f) < 0.04f) c = rose;
                        }
                    px[y * W + x] = c;
                }
            return InTex("Mat_Interior_Directory", SaveTex("Tex_Interior_Directory", W, H, px, TextureWrapMode.Clamp, false), 0.2f, true);
        }

        /// The hearth's light: a gentle, uneven flicker over 3.7 s (an Animator on the light; local, no Udon).
        static RuntimeAnimatorController FlickerController()
        {
            string dir = Gen + "/Animations";
            EnsureFolder(dir);
            string cp = dir + "/HL_Hearth_Flicker.anim", ap = dir + "/HL_Hearth_Flicker.controller";
            var clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(cp);
            if (clip == null) { clip = new AnimationClip { name = "HL_Hearth_Flicker" }; AssetDatabase.CreateAsset(clip, cp); }
            clip.ClearCurves();
            var curve = new AnimationCurve();
            float[] t = { 0f, 0.3f, 0.55f, 0.9f, 1.3f, 1.6f, 2.1f, 2.4f, 2.9f, 3.3f, 3.7f }, a = { 1.2f, 1.0f, 1.35f, 1.1f, 0.95f, 1.3f, 1.15f, 1.0f, 1.4f, 1.05f, 1.2f };
            for (int i = 0; i < t.Length; i++) curve.AddKey(t[i], a[i]);
            clip.SetCurve("", typeof(Light), "m_Intensity", curve);
            var settings = AnimationUtility.GetAnimationClipSettings(clip); settings.loopTime = true; AnimationUtility.SetAnimationClipSettings(clip, settings);
            EditorUtility.SetDirty(clip);
            var ctrl = AssetDatabase.LoadAssetAtPath<UnityEditor.Animations.AnimatorController>(ap) ?? UnityEditor.Animations.AnimatorController.CreateAnimatorControllerAtPath(ap);
            var sm = ctrl.layers[0].stateMachine;
            UnityEditor.Animations.AnimatorState state = null;
            foreach (var cs in sm.states) if (cs.state.name == "Flicker") state = cs.state;
            if (state == null) state = sm.AddState("Flicker");
            state.motion = clip; sm.defaultState = state;
            EditorUtility.SetDirty(ctrl);
            AssetDatabase.SaveAssets();
            return ctrl;
        }
    }
}
#endif
