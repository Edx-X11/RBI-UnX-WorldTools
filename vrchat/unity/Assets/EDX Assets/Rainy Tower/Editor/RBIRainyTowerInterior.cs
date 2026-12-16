// RBI Rainy Tower Flat: the flat's furniture and details, by Maddie/Matta (E_DX). MIT licence: see LICENSE.md in the package.
// Everything here is modelled with the mesh kit (rounded edges, soft cushions, turned lamps, sagging cables), in flat space:
// the floor at y 0, the window wall at z FlatZ0, the door wall at z FlatZ1, the bed's wall at x FlatX0, the desk's at FlatX1.
#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using UdonSharpEditor;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using RBI.WorldKit;
using B = RBI.UnXCity.RBIUnXCityBuilder;

namespace RBI.RainyTower
{
    public static partial class RBIRainyTowerBuilder
    {
        // The furniture mesh's materials.
        const int Lilac = 0, WhiteLam = 1, Chrome = 2, Duvet = 3, Sheet = 4, Teal = 5, DarkPlastic = 6, RosePlastic = 7, HazePlastic = 8,
                  SpineRose = 9, Paper = 10, Radiator = 11, DarkMetal = 12, Leaf = 13, Terracotta = 14, Ceramic = 15, RugMat = 16,
                  Oak = 17, Cushion = 18, Denim = 19, BlackFabric = 20, Cardboard = 21, YellowPaper = 22, SpineTeal = 23,
                  SpineLilac = 24, SpineCream = 25, Voile = 26, PhotoA = 27, PhotoB = 28, PhotoC = 29, FurnitureSubs = 30;
        // The glow mesh's materials.
        const int GWarm = 0, GPink = 1, GTeal = 2, GViolet = 3, GGreen = 4, GRed = 5, GStar = 6, GLantern = 7, GScreen = 8, GlowSubs = 9;

        static Material[] FurnitureMats()
        {
            return new[]
            {
                Laminate("Lilac", new Color(0.72f, 0.62f, 0.86f)), Laminate("White", new Color(0.93f, 0.92f, 0.9f)),
                B.Plain("RBI Rainy Tower Chrome", new Color(0.82f, 0.82f, 0.85f), 0.85f, 0.9f), Fabric("Duvet Rose", Rose),
                Fabric("Sheet", new Color(0.92f, 0.88f, 0.9f)), Fabric("Teal Vinyl", Haze), B.Plain("RBI Rainy Tower Dark Plastic", new Color(0.08f, 0.07f, 0.09f), 0.6f),
                B.Plain("RBI Rainy Tower Rose Plastic", Rose, 0.75f), B.Plain("RBI Rainy Tower Haze Plastic", Haze * 1.1f, 0.8f),
                Spines("Rose", Rose), Fabric("Paper", new Color(0.95f, 0.94f, 0.9f)), B.Plain("RBI Rainy Tower Radiator", new Color(0.95f, 0.95f, 0.93f), 0.7f),
                B.Plain("RBI Rainy Tower Dark Metal", new Color(0.18f, 0.18f, 0.2f), 0.5f, 0.7f), B.Plain("RBI Rainy Tower Leaf", new Color(0.18f, 0.42f, 0.22f), 0.45f),
                B.Plain("RBI Rainy Tower Terracotta", new Color(0.72f, 0.38f, 0.26f), 0.2f), B.Plain("RBI Rainy Tower Ceramic", new Color(0.96f, 0.92f, 0.84f), 0.8f),
                Texture("Shag Rug", new Color(0.9f, 0.55f, 0.7f), (x, y) => { float k = 0.75f + 0.3f * N(x, y, 1.2f, 9); return new Color(k, k, k, 1); }, 128, 0.0f),
                Laminate("Oak", new Color(0.66f, 0.47f, 0.3f)), Fabric("Cushion Lilac", new Color(0.78f, 0.66f, 0.92f)), Fabric("Denim", new Color(0.24f, 0.32f, 0.5f)),
                Fabric("Black", new Color(0.07f, 0.07f, 0.08f)), Texture("Cardboard", new Color(0.66f, 0.5f, 0.32f), (x, y) => { float k = 0.9f + 0.1f * Mathf.Sin(x * 0.8f); return new Color(k, k, k, 1); }, 64, 0.05f),
                B.Plain("RBI Rainy Tower Sticky Note", new Color(1f, 0.9f, 0.4f), 0.1f), Spines("Teal", Haze), Spines("Lilac", new Color(0.72f, 0.62f, 0.86f)),
                Spines("Cream", new Color(0.92f, 0.86f, 0.74f)), Fabric("Voile", new Color(0.96f, 0.84f, 0.9f)), Poster(0), Poster(1), Poster(2),
            };
        }

        static Material[] GlowMats()
        {
            return new[]
            {
                B.Glow("Rainy Tower Fairy Warm", new Color(1f, 0.62f, 0.25f), 1.5f), B.Glow("Rainy Tower Fairy Pink", Neon, 1.6f), B.Glow("Rainy Tower Fairy Teal", Haze, 1.6f),
                B.Glow("Rainy Tower LED Violet", new Color(0.55f, 0.3f, 1f), 1.8f), B.Glow("Rainy Tower LED Green", new Color(0.3f, 1f, 0.5f), 2.5f),
                B.Glow("Rainy Tower LED Red", new Color(1f, 0.15f, 0.2f), 2.5f), B.Glow("Rainy Tower Glow Stars", new Color(0.7f, 1f, 0.75f), 1.4f),
                B.Glow("Rainy Tower Lantern Paper", new Color(1f, 0.72f, 0.48f), 1.1f), B.Glow("Rainy Tower Phone Screen", new Color(0.6f, 0.8f, 1f), 1.5f),
            };
        }

        /// Book spines: bands of colour with a title strip and lettering marks.
        static Material Spines(string n, Color c)
        {
            return Texture("Spines " + n, c, (x, y) =>
            {
                float v = y / 127f, k = 1f;
                if (v > 0.12f && v < 0.16f) k = 1.35f;
                if (v > 0.84f && v < 0.88f) k = 1.35f;
                if (v > 0.45f && v < 0.62f && x > 40 && x < 88) k = (x / 6 + y / 4) % 3 == 0 ? 1.6f : 1.25f;
                k *= 0.92f + 0.08f * N(x, y, 0.3f, 11);
                return new Color(k * 0.75f, k * 0.75f, k * 0.75f, 1);
            }, 128, 0.25f);
        }

        static void Solid(Transform parent, string name, Vector3 centre, Vector3 size)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var c = go.AddComponent<BoxCollider>();
            c.center = centre; c.size = size;
        }

        // ------------------------------------------------------------------ the furniture

        [MenuItem(Menu + "Flat Furniture", false, 23)]
        public static void Furniture()
        {
            var part = Part("Flat Furniture").transform;
            part.localPosition = new Vector3(0f, FlatY, 0f);
            float x0 = FlatX0, x1 = FlatX1, z0 = FlatZ0, z1 = FlatZ1, cz = (z0 + z1) * 0.5f;
            var b = new B.Builder(FurnitureSubs);
            var g = new B.Builder(GlowSubs);
            var colliders = new GameObject("Colliders").transform; colliders.SetParent(part, false);

            // --- The bed: a lilac frame on chrome feet, a padded headboard, a mattress, a rose duvet hanging over the sides,
            // two pillows, a plush cushion and a teal throw folded over the foot.
            float bx = x0 + 0.5f, bz0 = z0 + 0.1f, bl = 2.0f, bzc = bz0 + bl * 0.5f;
            RoundBox(b, Lilac, At(new Vector3(bx, 0.2f, bzc)), new Vector3(0.98f, 0.24f, 2.02f), 0.04f);
            foreach (float sx in new[] { -0.42f, 0.42f }) foreach (float sz in new[] { -0.92f, 0.92f })
                Lathe(b, Chrome, At(new Vector3(bx + sx, 0f, bzc + sz)), new[] { new Vector2(0.025f, 0f), new Vector2(0.03f, 0.04f), new Vector2(0.022f, 0.08f) }, 10, true);
            RoundBox(b, Sheet, At(new Vector3(bx, 0.42f, bzc)), new Vector3(0.92f, 0.2f, 1.96f), 0.06f);
            RoundBox(b, Lilac, At(new Vector3(bx, 0.62f, bz0 - 0.02f)), new Vector3(1.0f, 0.88f, 0.07f), 0.035f);
            RoundBox(b, Cushion, At(new Vector3(bx, 0.72f, bz0 + 0.025f)), new Vector3(0.84f, 0.5f, 0.05f), 0.025f);
            for (int i = 0; i < 4; i++) // buttons on the padding
                for (int j = 0; j < 2; j++)
                    Blob(b, Lilac, At(new Vector3(bx - 0.3f + i * 0.2f, 0.62f + j * 0.2f, bz0 + 0.05f)), new Vector3(0.012f, 0.012f, 0.008f), null, 8, 5);
            Drape(b, Duvet, At(new Vector3(bx, 0f, bz0 + bl * 0.63f)), 0.92f, 1.42f, 0.52f, 0.24f, 0.04f, 3);
            foreach (float sx in new[] { -0.2f, 0.2f })
                Blob(b, Sheet, At(new Vector3(bx + sx, 0.6f, bz0 + 0.25f), sx * 20f), new Vector3(0.22f, 0.07f, 0.15f), d => -0.22f * Mathf.Abs(d.x * d.z) * 4f * (1f - Mathf.Abs(d.y)));
            Blob(b, Cushion, At(new Vector3(bx + 0.05f, 0.66f, bz0 + 0.45f), 15f, -20f), new Vector3(0.14f, 0.13f, 0.06f), d => -0.2f * Mathf.Abs(d.x * d.y) * 4f);
            RoundBox(b, Teal, At(new Vector3(bx, 0.6f, bz0 + bl - 0.22f)), new Vector3(1.04f, 0.05f, 0.34f), 0.02f);
            RoundBox(b, Teal, At(new Vector3(bx + 0.51f, 0.48f, bz0 + bl - 0.22f)), new Vector3(0.03f, 0.22f, 0.34f), 0.012f);
            Solid(colliders, "Bed", new Vector3(bx, 0.3f, bzc), new Vector3(0.98f, 0.6f, 2.02f));

            // --- The bedside cube with a drawer, the CRT on top.
            Vector3 cube = new Vector3(x0 + 0.35f, 0f, bz0 + bl + 0.4f);
            RoundBox(b, Lilac, At(cube + new Vector3(0f, 0.25f, 0f)), new Vector3(0.65f, 0.5f, 0.6f), 0.03f);
            RoundBox(b, WhiteLam, At(cube + new Vector3(0.33f, 0.36f, 0f)), new Vector3(0.02f, 0.16f, 0.52f), 0.008f);
            RoundBox(b, WhiteLam, At(cube + new Vector3(0.33f, 0.15f, 0f)), new Vector3(0.02f, 0.2f, 0.52f), 0.008f);
            foreach (float y in new[] { 0.36f, 0.15f }) Tube(b, Chrome, At(cube + new Vector3(0.355f, y, 0f)), new[] { new Vector3(-0.01f, 0, -0.08f), new Vector3(0.015f, 0, -0.06f), new Vector3(0.015f, 0, 0.06f), new Vector3(-0.01f, 0, 0.08f) }, 0.006f, 6);
            Solid(colliders, "Bedside Cube", cube + new Vector3(0f, 0.25f, 0f), new Vector3(0.65f, 0.5f, 0.6f));

            // --- The desk: white laminate on chrome legs, a drawer pedestal, the keyboard, mouse and mat, speakers, a desk lamp,
            // a mug, a pen pot, headphones on a stand, a CD stack and sticky notes on the wall.
            float dz = cz - 0.4f, dxx = x1 - 0.35f;
            RoundBox(b, WhiteLam, At(new Vector3(dxx, 0.74f, dz)), new Vector3(0.65f, 0.035f, 1.4f), 0.012f);
            foreach (float sz in new[] { -0.65f, 0.65f }) foreach (float sx in new[] { -0.28f, 0.28f }) b.Cyl(Chrome, new Vector3(dxx + sx, 0.36f, dz + sz), Vector3.up, 0.02f, 0.36f, 10, false);
            RoundBox(b, Lilac, At(new Vector3(dxx + 0.02f, 0.36f, dz + 0.42f)), new Vector3(0.55f, 0.66f, 0.42f), 0.02f);
            for (int i = 0; i < 3; i++)
            {
                RoundBox(b, WhiteLam, At(new Vector3(dxx - 0.26f, 0.15f + i * 0.21f, dz + 0.42f)), new Vector3(0.015f, 0.19f, 0.38f), 0.006f);
                b.Cyl(Chrome, new Vector3(dxx - 0.275f, 0.2f + i * 0.21f, dz + 0.42f), Vector3.forward, 0.007f, 0.06f, 6);
            }
            // Keyboard (long along z, keys facing up), mouse on a rose mat.
            Vector3 kb = new Vector3(dxx - 0.18f, 0.77f, dz + 0.08f);
            RoundBox(b, DarkPlastic, At(kb, 0f, 0f, 4f), new Vector3(0.15f, 0.022f, 0.44f), 0.008f, 2);
            for (int r = 0; r < 5; r++)
                for (int k = 0; k < 15; k++)
                {
                    float kz = -0.2f + k * 0.0285f;
                    if (r == 0 && (k < 3 || k > 11)) continue;
                    float w = r == 0 ? 0.0285f * 9f : 0.024f;
                    if (r == 0 && k != 7) continue;
                    b.Box(r == 4 && k == 0 ? RosePlastic : WhiteLam, kb + new Vector3(-0.055f + r * 0.026f, 0.014f + r * 0.0018f, r == 0 ? 0f : kz), new Vector3(0.022f, 0.009f, w));
                }
            RoundBox(b, RosePlastic, At(new Vector3(dxx - 0.15f, 0.759f, dz - 0.33f)), new Vector3(0.22f, 0.004f, 0.25f), 0.002f, 1);
            Blob(b, WhiteLam, At(new Vector3(dxx - 0.17f, 0.775f, dz - 0.33f)), new Vector3(0.032f, 0.017f, 0.05f), d => (d.y > 0f ? 0.12f * d.z : 0f) + (d.y < -0.5f ? -0.4f * (-d.y - 0.5f) : 0f), 14, 10);
            b.Cyl(DarkPlastic, new Vector3(dxx - 0.17f, 0.791f, dz - 0.345f), Vector3.right, 0.005f, 0.003f, 8);
            Tube(b, DarkPlastic, Matrix4x4.identity, new[] { new Vector3(dxx - 0.13f, 0.77f, dz - 0.33f), new Vector3(dxx - 0.05f, 0.765f, dz - 0.3f), new Vector3(dxx + 0.12f, 0.765f, dz - 0.1f) }, 0.0025f, 5);
            // Speakers either side of the monitor, cones facing the chair (-x).
            foreach (float sz in new[] { -0.32f, 0.52f })
            {
                Vector3 sp = new Vector3(dxx + 0.12f, 0.88f, dz + sz);
                RoundBox(b, DarkPlastic, At(sp), new Vector3(0.12f, 0.2f, 0.12f), 0.015f);
                Lathe(b, RosePlastic, At(sp + new Vector3(-0.062f, -0.03f, 0f), 0f, 0f, 90f), new[] { new Vector2(0.045f, 0f), new Vector2(0.03f, 0.008f), new Vector2(0.012f, 0.015f) }, 14, true);
                Lathe(b, RosePlastic, At(sp + new Vector3(-0.062f, 0.06f, 0f), 0f, 0f, 90f), new[] { new Vector2(0.018f, 0f), new Vector2(0.01f, 0.006f) }, 10, true);
                Blob(g, GTeal, At(sp + new Vector3(-0.062f, -0.085f, 0.04f)), Vector3.one * 0.004f, null, 6, 4);
            }
            // Desk lamp (anglepoise): weighted base, two arms, a rose shade, a warm bulb.
            Vector3 lb = new Vector3(dxx + 0.12f, 0.758f, dz - 0.6f);
            Lathe(b, RosePlastic, At(lb), new[] { new Vector2(0.075f, 0f), new Vector2(0.07f, 0.02f), new Vector2(0.02f, 0.03f) }, 16, true);
            Vector3 elbow = lb + new Vector3(-0.05f, 0.28f, 0.05f), head = elbow + new Vector3(-0.2f, 0.08f, 0.04f);
            Tube(b, Chrome, Matrix4x4.identity, new[] { lb + Vector3.up * 0.03f, elbow }, 0.008f, 6);
            Tube(b, Chrome, Matrix4x4.identity, new[] { elbow, head }, 0.008f, 6);
            Blob(b, Chrome, At(elbow), Vector3.one * 0.014f, null, 8, 6);
            Lathe(b, RosePlastic, At(head, 30f, 0f, 120f), new[] { new Vector2(0.07f, -0.09f), new Vector2(0.03f, 0.0f), new Vector2(0.02f, 0.03f) }, 16, true, false, true);
            Blob(g, GWarm, At(head + new Vector3(-0.05f, -0.035f, 0.01f)), Vector3.one * 0.022f, null, 10, 6);
            // Mug with a handle, pen pot with pens, sticky notes on the wall.
            Vector3 mug = new Vector3(dxx - 0.05f, 0.758f, dz + 0.35f);
            Lathe(b, Ceramic, At(mug), new[] { new Vector2(0.035f, 0f), new Vector2(0.04f, 0.005f), new Vector2(0.04f, 0.09f), new Vector2(0.036f, 0.09f), new Vector2(0.034f, 0.02f) }, 14, false, true);
            Disc(b, Ceramic, At(mug), new Vector3(0f, 0.02f, 0f), 0.034f, Vector3.up, 14);
            Disc(b, DarkMetal, At(mug), new Vector3(0f, 0.075f, 0f), 0.035f, Vector3.up, 14);
            Tube(b, Ceramic, At(mug), new[] { new Vector3(0.04f, 0.07f, 0f), new Vector3(0.065f, 0.065f, 0f), new Vector3(0.068f, 0.04f, 0f), new Vector3(0.06f, 0.02f, 0f), new Vector3(0.039f, 0.02f, 0f) }, 0.007f, 6);
            Vector3 pot = new Vector3(dxx + 0.2f, 0.758f, dz + 0.15f);
            Lathe(b, HazePlastic, At(pot), new[] { new Vector2(0.035f, 0f), new Vector2(0.037f, 0.11f) }, 12, false, true, true);
            for (int i = 0; i < 5; i++)
            {
                float a = i * 1.3f;
                b.Beam(i % 2 == 0 ? RosePlastic : DarkPlastic, pot + new Vector3(Mathf.Cos(a) * 0.012f, 0.02f, Mathf.Sin(a) * 0.012f), pot + new Vector3(Mathf.Cos(a) * 0.03f, 0.17f + i * 0.01f, Mathf.Sin(a) * 0.03f), 0.008f);
            }
            for (int i = 0; i < 5; i++)
                b.Quad(i % 2 == 0 ? YellowPaper : Paper, new Vector3(x1 - 0.003f, 1.05f + (i % 2) * 0.09f, dz - 0.45f + i * 0.085f), new Vector3(0, 0.0f, 0.036f), new Vector3(0, 0.036f, 0f) + new Vector3(0, 0, 0.004f * (i - 2)), Vector3.left);
            // Headphones on a stand, a CD stack.
            Vector3 hs = new Vector3(dxx + 0.18f, 0.758f, dz + 0.62f);
            Lathe(b, DarkPlastic, At(hs), new[] { new Vector2(0.05f, 0f), new Vector2(0.045f, 0.012f), new Vector2(0.008f, 0.015f), new Vector2(0.008f, 0.25f) }, 12, true);
            var band = new List<Vector3>();
            for (int i = 0; i <= 12; i++) { float a = Mathf.PI * i / 12f; band.Add(hs + new Vector3(0f, 0.2f + Mathf.Sin(a) * 0.07f, Mathf.Cos(a) * 0.08f)); }
            Tube(b, RosePlastic, Matrix4x4.identity, band, 0.008f, 6);
            foreach (float s in new[] { -1f, 1f }) Blob(b, DarkPlastic, At(hs + new Vector3(0f, 0.17f, s * 0.085f)), new Vector3(0.045f, 0.055f, 0.025f), null, 12, 8);
            for (int i = 0; i < 6; i++) RoundBox(b, i % 3 == 0 ? HazePlastic : i % 3 == 1 ? RosePlastic : Paper, At(new Vector3(dxx + 0.1f, 0.763f + i * 0.011f, dz + 0.32f), i * 7f), new Vector3(0.125f, 0.01f, 0.142f), 0.002f, 1);
            Solid(colliders, "Desk", new Vector3(dxx, 0.38f, dz), new Vector3(0.65f, 0.76f, 1.4f));

            // --- The gaming chair: a black seat and back with rose stripes, armrests, a gas lift and a five-star base.
            Vector3 ch = new Vector3(dxx - 0.62f, 0f, dz);
            RoundBox(b, BlackFabric, At(ch + new Vector3(0f, 0.47f, 0f)), new Vector3(0.5f, 0.1f, 0.5f), 0.04f);
            RoundBox(b, BlackFabric, At(ch + new Vector3(-0.27f, 0.88f, 0f), 0f, 0f, 8f), new Vector3(0.1f, 0.75f, 0.5f), 0.045f);
            foreach (float s in new[] { -0.12f, 0.12f }) RoundBox(b, RosePlastic, At(ch + new Vector3(-0.215f, 0.88f, s), 0f, 0f, 8f), new Vector3(0.012f, 0.65f, 0.05f), 0.005f, 1);
            RoundBox(b, Cushion, At(ch + new Vector3(-0.205f, 1.12f, 0f), 0f, 0f, 8f), new Vector3(0.08f, 0.12f, 0.28f), 0.04f);
            foreach (float s in new[] { -0.27f, 0.27f })
            {
                Tube(b, DarkPlastic, Matrix4x4.identity, new[] { ch + new Vector3(-0.15f, 0.5f, s), ch + new Vector3(-0.1f, 0.68f, s), ch + new Vector3(0.12f, 0.68f, s) }, 0.012f, 6);
                RoundBox(b, DarkPlastic, At(ch + new Vector3(0.02f, 0.695f, s)), new Vector3(0.24f, 0.025f, 0.07f), 0.01f);
            }
            b.Cyl(Chrome, ch + new Vector3(0f, 0.3f, 0f), Vector3.up, 0.025f, 0.13f, 10);
            b.Cyl(DarkPlastic, ch + new Vector3(0f, 0.12f, 0f), Vector3.up, 0.04f, 0.05f, 10);
            for (int i = 0; i < 5; i++)
            {
                float a = i * Mathf.PI * 2f / 5f;
                Vector3 tip = ch + new Vector3(Mathf.Cos(a) * 0.3f, 0.07f, Mathf.Sin(a) * 0.3f);
                b.Beam(DarkPlastic, ch + new Vector3(0f, 0.1f, 0f), tip, 0.035f);
                Blob(b, DarkPlastic, At(tip + Vector3.down * 0.035f), new Vector3(0.025f, 0.03f, 0.03f), null, 8, 6);
            }

            // --- Shelves above the desk on chrome brackets, with books, VHS boxes, CDs, a trailing plant, a photo frame.
            foreach (float y in new[] { 1.45f, 1.85f })
            {
                RoundBox(b, Lilac, At(new Vector3(x1 - 0.12f, y, dz)), new Vector3(0.24f, 0.025f, 1.3f), 0.008f);
                foreach (float s in new[] { -0.5f, 0.5f }) { b.Box(Chrome, new Vector3(x1 - 0.1f, y - 0.06f, dz + s), new Vector3(0.18f, 0.012f, 0.02f)); b.Box(Chrome, new Vector3(x1 - 0.01f, y - 0.06f, dz + s), new Vector3(0.012f, 0.12f, 0.02f)); }
            }
            Books(b, new Vector3(x1 - 0.12f, 1.4625f, dz - 0.62f), 0.52f, 11);
            Books(b, new Vector3(x1 - 0.12f, 1.8625f, dz - 0.08f), 0.66f, 23);
            Plant(b, new Vector3(x1 - 0.12f, 1.8625f, dz - 0.56f), 0.07f, 5, true);
            RoundBox(b, RosePlastic, At(new Vector3(x1 - 0.1f, 1.56f, dz - 0.05f), -90f, 0f, -10f), new Vector3(0.16f, 0.2f, 0.015f), 0.008f);
            b.Quad(PhotoB, new Vector3(x1 - 0.11f, 1.56f, dz - 0.05f) + new Vector3(-0.009f, 0f, 0f), new Vector3(0, 0, 0.06f), new Vector3(0.0017f, 0.08f, 0f), Vector3.left);

            // --- The wardrobe in the corner by the door, with stickers and a suitcase on top.
            Vector3 wd = new Vector3(x1 - 0.3f, 0f, -2.65f);
            RoundBox(b, Lilac, At(wd + new Vector3(0f, 0.975f, 0f)), new Vector3(0.55f, 1.95f, 0.8f), 0.025f);
            foreach (float s in new[] { -0.2f, 0.2f })
            {
                RoundBox(b, WhiteLam, At(wd + new Vector3(-0.28f, 0.99f, s)), new Vector3(0.02f, 1.82f, 0.38f), 0.008f);
                b.Cyl(Chrome, wd + new Vector3(-0.305f, 1.05f, s * 0.1f), Vector3.up, 0.008f, 0.12f, 6);
            }
            for (int i = 0; i < 5; i++)
                Disc(b, i % 3 == 0 ? RosePlastic : i % 3 == 1 ? HazePlastic : YellowPaper, Matrix4x4.identity, wd + new Vector3(-0.292f, 0.6f + H(5, i) * 1.0f, -0.35f + H(6, i) * 0.7f), 0.03f + 0.02f * H(7, i), Vector3.left, 12);
            RoundBox(b, Teal, At(wd + new Vector3(0f, 2.06f, 0.02f), 4f), new Vector3(0.42f, 0.22f, 0.66f), 0.04f);
            Tube(b, DarkPlastic, Matrix4x4.identity, new[] { wd + new Vector3(-0.05f, 2.17f, 0.02f), wd + new Vector3(-0.05f, 2.22f, 0.02f), wd + new Vector3(0.05f, 2.22f, 0.02f), wd + new Vector3(0.05f, 2.17f, 0.02f) }, 0.01f, 6);
            RoundBox(b, Cardboard, At(wd + new Vector3(0.02f, 2.25f, -0.15f), -8f), new Vector3(0.3f, 0.16f, 0.22f), 0.004f, 1);
            Solid(colliders, "Wardrobe", wd + new Vector3(0f, 0.975f, 0f), new Vector3(0.55f, 1.95f, 0.8f));

            // --- The TV unit: doors, a niche with the console and games, an LED strip behind, controllers on the rug.
            float tvx = 0.9f, tz = z1 - 0.24f;
            RoundBox(b, Lilac, At(new Vector3(tvx, 0.22f, tz)), new Vector3(1.7f, 0.44f, 0.44f), 0.025f);
            foreach (float s in new[] { -0.56f, 0.56f })
            {
                RoundBox(b, WhiteLam, At(new Vector3(tvx + s, 0.22f, tz - 0.225f)), new Vector3(0.52f, 0.34f, 0.015f), 0.007f);
                Tube(b, Chrome, Matrix4x4.identity, new[] { new Vector3(tvx + s - 0.06f, 0.36f, tz - 0.233f), new Vector3(tvx + s - 0.05f, 0.36f, tz - 0.245f), new Vector3(tvx + s + 0.05f, 0.36f, tz - 0.245f), new Vector3(tvx + s + 0.06f, 0.36f, tz - 0.233f) }, 0.005f, 6);
            }
            b.Quad(DarkPlastic, new Vector3(tvx, 0.22f, tz - 0.221f), new Vector3(0.28f, 0, 0), new Vector3(0, 0.17f, 0), Vector3.back);
            RoundBox(b, DarkPlastic, At(new Vector3(tvx - 0.05f, 0.1f, tz - 0.06f)), new Vector3(0.34f, 0.07f, 0.26f), 0.015f);
            b.Box(HazePlastic, new Vector3(tvx - 0.05f, 0.1f, tz - 0.19f), new Vector3(0.3f, 0.012f, 0.005f));
            Blob(g, GGreen, At(new Vector3(tvx + 0.1f, 0.12f, tz - 0.192f)), Vector3.one * 0.005f, null, 6, 4);
            for (int i = 0; i < 7; i++) b.Box(i % 2 == 0 ? HazePlastic : RosePlastic, new Vector3(tvx - 0.2f + i * 0.016f, 0.28f, tz - 0.08f), new Vector3(0.014f, 0.17f, 0.13f));
            Tube(g, GViolet, Matrix4x4.identity, new[] { new Vector3(tvx - 0.84f, 0.42f, z1 - 0.015f), new Vector3(tvx + 0.84f, 0.42f, z1 - 0.015f) }, 0.006f, 6);
            Solid(colliders, "TV Unit", new Vector3(tvx, 0.22f, tz), new Vector3(1.7f, 0.44f, 0.44f));
            for (int i = 0; i < 2; i++)
            {
                Vector3 c = new Vector3(tvx - 0.25f + i * 0.55f, 0.035f, cz + 0.75f - i * 0.15f);
                float yaw = i * 40f - 15f;
                Blob(b, i == 0 ? DarkPlastic : HazePlastic, At(c, yaw), new Vector3(0.075f, 0.022f, 0.045f), d => 0.35f * Mathf.Max(0f, Mathf.Abs(d.x) - 0.5f) * (d.z < 0f ? 1.6f : 0.2f), 14, 8);
                foreach (float s in new[] { -0.025f, 0.025f }) b.Cyl(DarkMetal, At(c, yaw).MultiplyPoint3x4(new Vector3(s, 0.022f, 0.01f)), Vector3.up, 0.007f, 0.006f, 8);
                Tube(b, i == 0 ? DarkPlastic : HazePlastic, Matrix4x4.identity, new[] { c + new Vector3(0, 0, -0.04f), c + new Vector3(0.1f, -0.03f, -0.3f), c + new Vector3(0.05f, -0.03f, -0.9f), new Vector3(tvx - 0.05f, 0.08f, tz - 0.2f) }, 0.003f, 5);
            }

            // --- The rug (rounded, with a thin edge), the beanbag (soft, dented where you sit), slippers, magazines, a pizza
            // box and a phone face down glowing at its edge.
            RoundBox(b, RugMat, At(new Vector3((x0 + x1) * 0.5f - 0.2f, 0.012f, cz)), new Vector3(2.0f, 0.024f, 1.5f), 0.012f, 2);
            Blob(b, Teal, At(new Vector3(tvx, 0.3f, cz + 0.2f)), new Vector3(0.46f, 0.32f, 0.46f), d =>
                -0.42f * Mathf.Max(0f, d.y) * Mathf.Clamp01(0.55f + d.z) + (d.y < -0.55f ? -0.6f * (-d.y - 0.55f) : 0f) + 0.035f * Mathf.Sin(Mathf.Atan2(d.z, d.x) * 7f) * (1f - d.y * d.y), 28, 16);
            foreach (float s in new[] { -0.07f, 0.07f })
                Blob(b, Cushion, At(new Vector3(0.0f + s, 0.035f, -4.25f + s * 0.3f), 10f + s * 60f), new Vector3(0.05f, 0.035f, 0.13f), d => d.y > 0.2f && d.z < 0.3f ? -0.4f * d.y : 0f, 12, 8);
            for (int i = 0; i < 3; i++) RoundBox(b, i == 1 ? PhotoA : Paper, At(new Vector3(1.75f + i * 0.04f, 0.03f + i * 0.004f, cz + 0.4f), 20f + i * 23f), new Vector3(0.21f, 0.004f, 0.28f), 0.001f, 1);
            RoundBox(b, Cardboard, At(new Vector3(0.25f, 0.045f, cz + 0.62f), -12f), new Vector3(0.33f, 0.04f, 0.33f), 0.004f, 1);
            RoundBox(b, DarkPlastic, At(new Vector3(1.45f, 0.03f, cz - 0.35f), 33f), new Vector3(0.07f, 0.008f, 0.15f), 0.006f, 1);
            Blob(g, GScreen, At(new Vector3(1.45f, 0.026f, cz - 0.35f), 33f), new Vector3(0.036f, 0.002f, 0.076f), null, 8, 4);
            Mug(b, new Vector3(1.25f, 0.024f, cz + 0.55f));

            // --- Clothes on the floor by the bed: jeans and a hoodie.
            Blob(b, Denim, At(new Vector3(0.1f, 0.06f, -3.6f), 40f), new Vector3(0.3f, 0.06f, 0.18f), d => 0.18f * Mathf.Sin(d.x * 9f) * Mathf.Cos(d.z * 5f), 18, 10);
            Blob(b, Cushion, At(new Vector3(0.0f, 0.09f, -3.4f), -25f), new Vector3(0.22f, 0.06f, 0.2f), d => 0.2f * Mathf.Sin(d.x * 7f + d.z * 4f), 18, 10);

            // --- The radiator under the window: a classic double panel, valves and pipes into the floor.
            float rx0 = 0.3f, rx1 = 2.5f, rz = z0 + 0.09f;
            for (float x = rx0; x <= rx1 + 0.001f; x += 0.05f)
                RoundBox(b, Radiator, At(new Vector3(x, 0.43f, rz)), new Vector3(0.042f, 0.52f, 0.07f), 0.012f, 1);
            foreach (float y in new[] { 0.18f, 0.68f }) b.Cyl(Radiator, new Vector3((rx0 + rx1) * 0.5f, y, rz), Vector3.right, 0.018f, (rx1 - rx0) * 0.5f + 0.03f, 8);
            foreach (float x in new[] { rx0 - 0.08f, rx1 + 0.08f })
            {
                Lathe(b, Chrome, At(new Vector3(x, 0.16f, rz)), new[] { new Vector2(0.018f, -0.03f), new Vector2(0.022f, 0.02f), new Vector2(0.012f, 0.05f), new Vector2(0.016f, 0.08f) }, 10, true);
                b.Cyl(Radiator, new Vector3(x, 0.07f, rz), Vector3.up, 0.011f, 0.08f, 8, false);
                b.Cyl(Radiator, new Vector3(x + (x < rx0 ? 0.04f : -0.04f), 0.18f, rz), Vector3.right, 0.011f, 0.04f, 8, false);
            }
            Solid(colliders, "Radiator", new Vector3((rx0 + rx1) * 0.5f, 0.43f, rz), new Vector3(rx1 - rx0 + 0.1f, 0.55f, 0.08f));

            // --- On the sill (between the glass and the blinds): a plant, candles, a snow globe.
            float sz0 = z0 - 0.08f, sy = WinSill;
            Plant(b, new Vector3(0.25f, sy, sz0), 0.06f, 9, false);
            for (int i = 0; i < 3; i++)
            {
                Vector3 cp = new Vector3(1.3f + i * 0.08f, sy, sz0 + (i % 2) * 0.03f);
                float hgt = 0.07f + 0.04f * i;
                Lathe(b, Ceramic, At(cp), new[] { new Vector2(0.025f, 0f), new Vector2(0.025f, hgt) }, 12, true);
                Blob(g, GWarm, At(cp + new Vector3(0, hgt + 0.018f, 0)), new Vector3(0.007f, 0.016f, 0.007f), d => d.y > 0f ? -0.5f * d.y * d.y : 0f, 8, 6);
            }
            Vector3 sg = new Vector3(2.45f, sy, sz0);
            Lathe(b, RosePlastic, At(sg), new[] { new Vector2(0.05f, 0f), new Vector2(0.045f, 0.04f), new Vector2(0.03f, 0.045f) }, 16, true);
            Blob(b, HazePlastic, At(sg + new Vector3(0, 0.09f, 0)), Vector3.one * 0.05f, null, 16, 10);

            // --- The curtain pole and sheer voile panels gathered at each side of the window.
            float py = 2.42f, pz = z0 + 0.13f;
            b.Cyl(Chrome, new Vector3((WinX0 + WinX1) * 0.5f, py, pz), Vector3.right, 0.014f, (WinX1 - WinX0) * 0.5f + 0.4f, 10);
            foreach (float s in new[] { -1f, 1f })
            {
                Blob(b, Chrome, At(new Vector3((WinX0 + WinX1) * 0.5f + s * ((WinX1 - WinX0) * 0.5f + 0.42f), py, pz)), Vector3.one * 0.028f, null, 10, 8);
                b.Box(Chrome, new Vector3((WinX0 + WinX1) * 0.5f + s * ((WinX1 - WinX0) * 0.5f + 0.3f), py + 0.03f, pz - 0.06f), new Vector3(0.02f, 0.06f, 0.12f));
                float px = s < 0 ? WinX0 - 0.05f : WinX1 + 0.05f, w = 0.45f;
                Surface(b, Voile, Matrix4x4.identity, 22, 14, (u, v) =>
                {
                    float y = Mathf.Lerp(py - 0.03f, 0.95f, v);
                    float gather = Mathf.Lerp(w, w * 0.6f, Mathf.Sin(v * Mathf.PI) * 0.8f);
                    float x = px - s * (u - 0.5f) * gather;
                    float z = pz + 0.035f * Mathf.Sin(u * Mathf.PI * 9f) + 0.01f * Mathf.Sin(v * 6f + u * 3f);
                    return new Vector3(x, y, z);
                }, (u, v) => Vector3.forward, new Vector2(2f, 3f));
                Surface(b, Voile, Matrix4x4.identity, 22, 14, (u, v) =>
                {
                    float y = Mathf.Lerp(py - 0.03f, 0.95f, v);
                    float gather = Mathf.Lerp(w, w * 0.6f, Mathf.Sin(v * Mathf.PI) * 0.8f);
                    float x = px - s * (u - 0.5f) * gather;
                    float z = pz - 0.004f + 0.035f * Mathf.Sin(u * Mathf.PI * 9f) + 0.01f * Mathf.Sin(v * 6f + u * 3f);
                    return new Vector3(x, y, z);
                }, (u, v) => Vector3.back, new Vector2(2f, 3f));
            }

            // --- Fairy lights: sagging cables with coloured bulbs across the window wall and over the bed.
            var runs = new List<List<Vector3>>();
            float[] hooks = { x0 + 0.15f, 0.5f, 1.4f, 2.3f, 3.2f, x1 - 0.15f };
            for (int i = 0; i + 1 < hooks.Length; i++) runs.Add(Sag(new Vector3(hooks[i], FlatH - 0.1f, z0 + 0.04f), new Vector3(hooks[i + 1], FlatH - 0.1f, z0 + 0.04f), 0.16f, 14));
            runs.Add(Sag(new Vector3(x0 + 0.04f, 1.75f, z0 + 0.3f), new Vector3(x0 + 0.04f, 1.75f, bz0 + bl - 0.1f), 0.22f, 20));
            int bulb = 0;
            foreach (var run in runs)
            {
                Tube(b, DarkPlastic, Matrix4x4.identity, run, 0.0025f, 4);
                for (int i = 1; i < run.Count; i++)
                {
                    Vector3 p = Vector3.Lerp(run[i - 1], run[i], 0.5f) + Vector3.down * 0.02f;
                    Blob(g, new[] { GWarm, GPink, GTeal, GWarm, GViolet }[bulb++ % 5], At(p), new Vector3(0.011f, 0.017f, 0.011f), null, 8, 6);
                }
            }

            // --- A photo string on the door wall with pegged polaroids.
            var ps = Sag(new Vector3(1.85f, 1.82f, z1 - 0.01f), new Vector3(2.75f, 1.82f, z1 - 0.01f), 0.07f, 10);
            Tube(b, Paper, Matrix4x4.identity, ps, 0.0015f, 4);
            for (int i = 0; i < 4; i++)
            {
                Vector3 p = ps[2 + i * 2] + new Vector3(0, -0.06f, -0.004f);
                float tilt = (H(31, i) - 0.5f) * 0.03f;
                b.Quad(Paper, p, new Vector3(0.042f, tilt, 0), new Vector3(-tilt, 0.05f, 0), Vector3.back);
                b.Quad(PhotoA + i % 3, p + new Vector3(0, 0.008f, -0.001f), new Vector3(0.035f, tilt, 0), new Vector3(-tilt, 0.035f, 0), Vector3.back);
                b.Box(i % 2 == 0 ? RosePlastic : HazePlastic, ps[2 + i * 2] + new Vector3(0, -0.012f, -0.006f), new Vector3(0.01f, 0.03f, 0.008f));
            }

            // --- By the door: a coat rail with a hoodie and a bag, a laundry basket, the door handle and chain.
            float dx = x1 - 0.75f;
            RoundBox(b, Oak, At(new Vector3(2.25f, 1.65f, z1 - 0.012f)), new Vector3(0.5f, 0.07f, 0.024f), 0.006f);
            for (int i = 0; i < 3; i++) Tube(b, Chrome, Matrix4x4.identity, new[] { new Vector3(2.07f + i * 0.18f, 1.65f, z1 - 0.025f), new Vector3(2.07f + i * 0.18f, 1.66f, z1 - 0.08f), new Vector3(2.07f + i * 0.18f, 1.7f, z1 - 0.09f) }, 0.006f, 6);
            // A hoodie hanging by its hood: body, pocket, cuffed sleeves down the sides, drawstrings.
            Vector3 hd = new Vector3(2.07f, 1.62f, z1 - 0.08f);
            Blob(b, Duvet, At(hd + new Vector3(0, -0.02f, 0.02f)), new Vector3(0.11f, 0.08f, 0.04f), null, 12, 8);
            RoundBox(b, Duvet, At(hd + new Vector3(0, -0.36f, 0f), 0f, 0f, 2f), new Vector3(0.44f, 0.6f, 0.07f), 0.035f, 2);
            RoundBox(b, Duvet, At(hd + new Vector3(0, -0.52f, -0.04f)), new Vector3(0.26f, 0.13f, 0.012f), 0.01f, 1);
            foreach (float sx in new[] { -1f, 1f })
            {
                Tube(b, Duvet, Matrix4x4.identity, new[] { hd + new Vector3(sx * 0.2f, -0.1f, 0f), hd + new Vector3(sx * 0.25f, -0.35f, -0.01f), hd + new Vector3(sx * 0.24f, -0.62f, -0.02f) }, 0.045f, 8, 0.04f);
                b.Cyl(Cushion, hd + new Vector3(sx * 0.24f, -0.66f, -0.02f), Vector3.up, 0.042f, 0.03f, 8);
                Tube(b, Paper, Matrix4x4.identity, new[] { hd + new Vector3(sx * 0.04f, -0.08f, -0.04f), hd + new Vector3(sx * 0.05f, -0.2f, -0.045f) }, 0.003f, 4);
            }
            // A tote bag on the next hook.
            Vector3 tb = new Vector3(2.43f, 1.38f, z1 - 0.06f);
            RoundBox(b, Teal, At(tb, 0f, 0f, -3f), new Vector3(0.3f, 0.34f, 0.05f), 0.02f, 2);
            b.Quad(PhotoB, tb + new Vector3(0, -0.02f, -0.026f), new Vector3(0.07f, 0, 0), new Vector3(0, 0.07f, 0), Vector3.back);
            Tube(b, Teal, Matrix4x4.identity, new[] { tb + new Vector3(-0.1f, 0.17f, 0f), new Vector3(2.43f, 1.68f, z1 - 0.09f), tb + new Vector3(0.1f, 0.17f, 0f) }, 0.008f, 5);
            Lathe(b, WhiteLam, At(new Vector3(2.35f, 0f, z1 - 0.4f)), new[] { new Vector2(0.17f, 0f), new Vector2(0.2f, 0.42f), new Vector2(0.21f, 0.44f) }, 16, false, true, true);
            Disc(b, WhiteLam, At(new Vector3(2.35f, 0f, z1 - 0.4f)), new Vector3(0f, 0.02f, 0f), 0.17f, Vector3.up, 16);
            Blob(b, Denim, At(new Vector3(2.35f, 0.42f, z1 - 0.4f)), new Vector3(0.17f, 0.07f, 0.17f), d => 0.2f * Mathf.Sin(d.x * 6f + d.z * 9f), 14, 8);
            Blob(b, Cushion, At(new Vector3(2.4f, 0.47f, z1 - 0.43f), 30f), new Vector3(0.1f, 0.05f, 0.08f), d => 0.2f * Mathf.Sin(d.z * 9f), 12, 8);
            RoundBox(b, RosePlastic, At(new Vector3(dx - 0.33f, 1.0f, z1 - 0.045f)), new Vector3(0.04f, 0.16f, 0.01f), 0.004f, 1);
            Tube(b, Chrome, Matrix4x4.identity, new[] { new Vector3(dx - 0.33f, 1.03f, z1 - 0.05f), new Vector3(dx - 0.33f, 1.03f, z1 - 0.09f), new Vector3(dx - 0.2f, 1.03f, z1 - 0.095f) }, 0.009f, 8);
            b.Box(Chrome, new Vector3(dx - 0.32f, 1.5f, z1 - 0.05f), new Vector3(0.025f, 0.06f, 0.015f));
            var chain = Sag(new Vector3(dx - 0.32f, 1.5f, z1 - 0.06f), new Vector3(dx - 0.5f, 1.52f, z1 - 0.06f), 0.06f, 10);
            for (int i = 0; i < chain.Count; i++) Blob(b, Chrome, At(chain[i], 0f, 0f, i * 90f), new Vector3(0.007f, 0.004f, 0.002f), null, 6, 4);
            Lathe(b, DarkMetal, At(new Vector3(dx, 1.55f, z1 - 0.045f), 0f, -90f), new[] { new Vector2(0.012f, -0.005f), new Vector2(0.008f, 0.005f) }, 10, true);

            // --- The pendant: a paper lantern on a flex from a ceiling rose; a smoke alarm; glow stars over the bed.
            Vector3 cr = new Vector3((x0 + x1) * 0.5f, FlatH, cz);
            Lathe(b, WhiteLam, At(cr), new[] { new Vector2(0.01f, -0.03f), new Vector2(0.05f, -0.02f), new Vector2(0.06f, 0f) }, 14, false, true);
            b.Cyl(Paper, cr + Vector3.down * 0.22f, Vector3.up, 0.004f, 0.2f, 5, false);
            var lantern = new List<Vector2>();
            for (int i = 0; i <= 12; i++) { float a = Mathf.PI * i / 12f; lantern.Add(new Vector2(Mathf.Sin(a) * 0.22f * (1f + 0.02f * (i % 2)) + 0.001f, -Mathf.Cos(a) * 0.2f)); }
            Lathe(g, GLantern, At(cr + Vector3.down * 0.62f), lantern.ToArray(), 22);
            // The lantern's wire ribs, so it reads as paper on a frame rather than a flat glowing ball.
            for (int i = 1; i < 12; i++)
            {
                float a = Mathf.PI * i / 12f, rr = Mathf.Sin(a) * 0.222f, yy = -Mathf.Cos(a) * 0.2f;
                var rib = new List<Vector3>();
                for (int k = 0; k <= 24; k++) { float t = k * Mathf.PI * 2f / 24f; rib.Add(cr + Vector3.down * 0.62f + new Vector3(Mathf.Cos(t) * rr, yy, Mathf.Sin(t) * rr)); }
                Tube(b, DarkMetal, Matrix4x4.identity, rib, 0.0018f, 4);
            }
            Vector3 sa = new Vector3(x1 - 1.2f, FlatH, z1 - 0.9f);
            Lathe(b, WhiteLam, At(sa), new[] { new Vector2(0.001f, -0.042f), new Vector2(0.045f, -0.042f), new Vector2(0.058f, -0.034f), new Vector2(0.062f, -0.012f), new Vector2(0.064f, 0f) }, 24);
            for (int k = 0; k < 12; k++) { float a = k * Mathf.PI / 6f; b.Box(DarkMetal, sa + new Vector3(Mathf.Cos(a) * 0.06f, -0.022f, Mathf.Sin(a) * 0.06f), new Vector3(0.008f, 0.012f, 0.008f)); }
            Lathe(b, Radiator, At(sa + Vector3.down * 0.042f), new[] { new Vector2(0.001f, -0.006f), new Vector2(0.014f, -0.006f), new Vector2(0.016f, 0f) }, 16);
            Blob(g, GRed, At(sa + new Vector3(0.03f, -0.043f, 0f)), Vector3.one * 0.003f, null, 6, 4);
            for (int i = 0; i < 16; i++)
            {
                Vector3 sp = new Vector3(Mathf.Lerp(x0 + 0.2f, x0 + 1.6f, H(41, i)), FlatH - 0.002f, Mathf.Lerp(z0 + 0.3f, z0 + 2.3f, H(42, i)));
                float rad = 0.025f + 0.03f * H(43, i), rot = H(44, i) * 72f;
                var ring = new Vector3[11];
                for (int k = 0; k <= 10; k++) { float a = (rot + k * 36f) * Mathf.Deg2Rad; float rr = k % 2 == 0 ? rad : rad * 0.45f; ring[k] = sp + new Vector3(Mathf.Cos(a) * rr, 0f, Mathf.Sin(a) * rr); }
                g.Fan(GStar, sp, ring, Vector3.down);
            }
            Blob(g, GStar, At(new Vector3(x0 + 0.9f, FlatH - 0.002f, z0 + 1.4f)), new Vector3(0.09f, 0.001f, 0.09f), d => d.x < -0.2f ? 0.3f * d.x : 0f, 16, 6);

            // --- Sockets with plugs and cables, a floor lamp in the corner by the mirror.
            foreach (Vector3 s in new[] { new Vector3(x1 - 0.008f, 0.3f, dz + 0.2f), new Vector3(tvx + 0.95f, 0.3f, z1 - 0.008f) })
            {
                bool side = s.x > x1 - 0.1f;
                Vector3 n = side ? Vector3.left : Vector3.back;
                Vector3 r = side ? new Vector3(0, 0, 0.07f) : new Vector3(0.07f, 0, 0);
                RoundBox(b, Radiator, At(s, side ? 90f : 0f), side ? new Vector3(0.01f, 0.085f, 0.15f) : new Vector3(0.15f, 0.085f, 0.01f), 0.004f, 1);
                foreach (float k in new[] { -0.035f, 0.035f })
                {
                    Vector3 plug = s + r * k / 0.07f * 1f + n * 0.025f;
                    RoundBox(b, DarkPlastic, At(plug, side ? 90f : 0f), side ? new Vector3(0.04f, 0.05f, 0.04f) : new Vector3(0.04f, 0.05f, 0.04f), 0.008f, 1);
                    Tube(b, DarkPlastic, Matrix4x4.identity, new[] { plug - Vector3.up * 0.025f, plug - Vector3.up * 0.2f + n * 0.02f, new Vector3(plug.x, 0.008f, plug.z) + n * 0.12f, new Vector3(plug.x, 0.008f, plug.z) + n * 0.12f + r * 3f }, 0.0035f, 5);
                }
            }
            Vector3 fl = new Vector3(x0 + 0.25f, 0f, z1 - 0.3f);
            Lathe(b, DarkMetal, At(fl), new[] { new Vector2(0.14f, 0f), new Vector2(0.13f, 0.02f), new Vector2(0.02f, 0.03f) }, 16, true);
            b.Cyl(Chrome, fl + Vector3.up * 0.78f, Vector3.up, 0.011f, 0.76f, 8, false);
            // A drum shade, open top and bottom, on a spider frame round the bulb.
            Lathe(b, RosePlastic, At(fl + Vector3.up * 1.42f), new[] { new Vector2(0.19f, 0f), new Vector2(0.15f, 0.26f) }, 24, false, false, true);
            for (int k = 0; k < 3; k++) { float a = k * Mathf.PI * 2f / 3f; b.Beam(Chrome, fl + Vector3.up * 1.62f, fl + new Vector3(Mathf.Cos(a) * 0.15f, 1.67f, Mathf.Sin(a) * 0.15f), 0.006f); }
            Blob(g, GWarm, At(fl + Vector3.up * 1.58f), new Vector3(0.035f, 0.05f, 0.035f), null, 10, 6);

            // --- Two more posters (left of the window and above the TV unit's end), taped at the corners.
            PosterAt(b, PhotoC, new Vector3(x0 + 0.004f, 1.55f, z1 - 0.75f) + new Vector3(0, 0.55f, 0), Vector3.right, new Vector3(0, 0, -0.2f), 0.28f);
            PosterAt(b, PhotoA, new Vector3(x1 - 0.004f, 1.6f, -2.0f), Vector3.left, new Vector3(0, 0, 0.18f), 0.25f);

            // --- Emit the meshes.
            Emit(part, "Furniture", b, FurnitureMats(), true, false);
            GameObject glow = Emit(part, "Glows (fairy lights, LEDs, lantern, stars)", g, GlowMats(), false, false);
            glow.GetComponent<MeshRenderer>().shadowCastingMode = ShadowCastingMode.Off;

            // Sittable: the bed, the beanbag and the desk chair (World Kit seats).
            Seat(part, "Bed (Lie Down)", new Vector3(bx, 0.5f, bz0 + 1.0f), 90f, new Vector3(0.7f, 0.4f, 1.6f), "Lie down");
            Seat(part, "Bed (Sit on the Edge)", new Vector3(bx + 0.3f, 0.5f, bz0 + 1.4f), 90f, new Vector3(0.5f, 0.4f, 0.5f));
            Seat(part, "Beanbag", new Vector3(tvx, 0.3f, cz + 0.2f), 0f, new Vector3(0.6f, 0.4f, 0.6f));
            Seat(part, "Desk Chair", ch + new Vector3(0f, 0.47f, 0f), 90f, new Vector3(0.5f, 0.45f, 0.5f));

            // Props from the RBI packages.
            Prop(RBI.UnXOS.RBIUnXOSBuilder.CreateComputer, part, "RBI UnX Computer", new Vector3(dxx + 0.08f, 0.76f, dz + 0.1f), 90f);
            if (!Prop(RBI.UnX.RBIUnXRoomBuilder.CrtTv, part, "RBI CRT TV", cube + new Vector3(0f, 0.5f, 0f), -90f)) Slot(part, "CRT TV", cube + new Vector3(0f, 0.5f, 0f), -90f);
            if (!Prop(RBI.UnX.RBIUnXRoomBuilder.LavaLamp, part, "RBI Lava Lamp", new Vector3(tvx + 0.68f, 0.44f, tz), 0f)) Slot(part, "Lava lamp", new Vector3(tvx + 0.68f, 0.44f, tz));
            if (!Prop(RBI.UnX.RBIUnXRoomBuilder.Boombox, part, "RBI Boombox", new Vector3(x1 - 0.14f, 1.47f, dz + 0.3f), 90f, 0.8f)) Slot(part, "Boombox", new Vector3(x1 - 0.14f, 1.47f, dz + 0.3f), 90f);
            if (!Prop(RBI.UnX.RBIUnXRoomBuilder.SegmentClock, part, "RBI Segment Clock", new Vector3(x1 - 0.14f, 1.87f, dz - 0.3f), -90f)) Slot(part, "Clock", new Vector3(x1 - 0.14f, 1.87f, dz - 0.3f), -90f);
            if (!Prop(RBI.UnX.RBIUnXRoomBuilder.FishTank, part, "RBI Fish Tank", new Vector3(tvx - 0.55f, 0.44f, tz), 0f, 0.8f)) Slot(part, "Fish tank", new Vector3(tvx - 0.55f, 0.44f, tz));
            if (!Prop(RBIWorldKitBuilder.Mirror, part, "RBI Mirror", new Vector3(x0 + 0.03f, 0.1f, z1 - 0.75f), -90f, 0.7f)) Slot(part, "Mirror", new Vector3(x0 + 0.03f, 1.3f, z1 - 0.75f), -90f);
            Slot(part, "Udon potato chips", new Vector3(dxx - 0.05f, 0.76f, dz - 0.15f), -90f);
            Slot(part, "Plushies on the bed", new Vector3(bx, 0.62f, bz0 + 0.4f), 90f);

            var lights = new GameObject("Lights").transform; lights.SetParent(part, false);
            PointLight(lights, "Fairy Lights 2600K", new Vector3((x0 + x1) * 0.5f, FlatH - 0.3f, z0 + 0.3f), new Color(1f, 0.7f, 0.42f), 3.5f, 0.6f);
            PointLight(lights, "Fairy Lights over the Bed", new Vector3(x0 + 0.3f, 1.6f, bzc), new Color(1f, 0.6f, 0.7f), 2.2f, 0.35f);
            PointLight(lights, "Desk Lamp", head + new Vector3(-0.05f, -0.08f, 0.01f), new Color(1f, 0.8f, 0.6f), 2.2f, 0.7f);
            PointLight(lights, "Floor Lamp", fl + Vector3.up * 1.5f, new Color(1f, 0.6f, 0.65f), 3f, 0.5f);
            PointLight(lights, "LED Strip behind the TV Unit", new Vector3(tvx, 0.5f, z1 - 0.1f), new Color(0.55f, 0.3f, 1f), 2.2f, 0.7f);
            PointLight(lights, "Desk Glow (Haze)", new Vector3(dxx - 0.2f, 1.1f, dz), Haze, 2.5f, 0.35f);

            Done(part.gameObject, "Flat Furniture: a modelled bed with a padded headboard, draped duvet, pillows and a throw; a bedside cube with drawers and the CRT; " +
                                  "a desk with keyboard, mouse, speakers, an anglepoise lamp, mug, pens, headphones and CDs; a gaming chair; shelves of books with a plant; " +
                                  "a wardrobe with a suitcase; the TV unit with a console, games, controllers and an LED strip; a rug, beanbag, clothes and clutter; " +
                                  "a radiator; sill candles, plant and snow globe; voile curtains; coloured fairy lights; a photo string; coats, a laundry basket, " +
                                  "the door handle and chain; a paper lantern, smoke alarm and glow stars; sockets with plugs; a floor lamp; posters. " +
                                  "The bed, beanbag and chair are sittable.");
        }

        /// A row of books, boxes and cases standing on a shelf along z, from `start` (the shelf top, its back-to-front centre).
        static void Books(B.Builder b, Vector3 start, float length, int seed)
        {
            float z = start.z;
            int i = 0;
            int[] mats = { SpineRose, SpineTeal, SpineLilac, SpineCream };
            while (z < start.z + length)
            {
                float t = 0.02f + 0.03f * H(seed, i), hgt = 0.14f + 0.1f * H(seed + 1, i), dep = 0.14f + 0.06f * H(seed + 2, i);
                if (z + t > start.z + length) break;
                bool lean = i > 0 && H(seed + 3, i) > 0.92f;
                b.Box(mats[(int)(H(seed + 4, i) * 4f) % 4], start + new Vector3(0.02f - dep * 0.5f + 0.06f, hgt * 0.5f, z - start.z + t * 0.5f) + Vector3.zero, new Vector3(dep, hgt, t));
                z += t + (lean ? 0.03f : 0.002f);
                i++;
            }
        }

        static void Plant(B.Builder b, Vector3 at, float r, int seed, bool trailing)
        {
            Lathe(b, Terracotta, At(at), new[] { new Vector2(r * 0.7f, 0f), new Vector2(r, r * 1.3f), new Vector2(r * 1.08f, r * 1.35f), new Vector2(r * 1.08f, r * 1.5f) }, 14, false, true);
            Disc(b, Cardboard, At(at), new Vector3(0, r * 1.38f, 0), r * 0.98f, Vector3.up, 14);
            int leaves = trailing ? 10 : 14;
            for (int i = 0; i < leaves; i++)
            {
                float a = i * 137.5f, up = trailing ? 10f + 50f * H(seed, i) : -40f - 30f * H(seed, i);
                Vector3 p = at + new Vector3(0, r * 1.45f, 0) + Quaternion.Euler(0, a, 0) * new Vector3(r * 0.4f, r * (trailing ? 0.2f : 0.8f + H(seed + 1, i)), 0);
                Blob(b, Leaf, At(p, a, 0f, up), new Vector3(r * 0.9f, r * 0.06f, r * 0.4f), d => d.x > 0 ? -0.4f * d.x * d.x : -0.2f * d.x * d.x, 10, 6);
            }
            if (!trailing) return;
            for (int k = 0; k < 3; k++)
            {
                var vine = new List<Vector3>();
                for (int i = 0; i <= 10; i++) vine.Add(at + new Vector3(-r * 0.6f - i * 0.004f, r * 1.4f - i * i * 0.004f, (k - 1) * r * 0.8f + 0.02f * Mathf.Sin(i * 0.9f + k)));
                Tube(b, Leaf, Matrix4x4.identity, vine, 0.003f, 4);
                for (int i = 2; i <= 10; i += 2) Blob(b, Leaf, At(vine[i], i * 70f + k * 40f, 0f, 30f), new Vector3(r * 0.35f, r * 0.04f, r * 0.25f), null, 8, 5);
            }
        }

        static void Mug(B.Builder b, Vector3 at)
        {
            Lathe(b, Ceramic, At(at), new[] { new Vector2(0.035f, 0f), new Vector2(0.04f, 0.005f), new Vector2(0.04f, 0.09f), new Vector2(0.036f, 0.09f), new Vector2(0.034f, 0.02f) }, 14, false, true);
            Disc(b, Ceramic, At(at), new Vector3(0f, 0.02f, 0f), 0.034f, Vector3.up, 14);
            Disc(b, DarkMetal, At(at), new Vector3(0f, 0.07f, 0f), 0.035f, Vector3.up, 14);
            Tube(b, Ceramic, At(at), new[] { new Vector3(0.04f, 0.07f, 0f), new Vector3(0.065f, 0.065f, 0f), new Vector3(0.068f, 0.04f, 0f), new Vector3(0.06f, 0.02f, 0f), new Vector3(0.039f, 0.02f, 0f) }, 0.007f, 6);
        }

        /// A poster on a wall with tape at its corners. `n` is the wall's normal, `half` its half-width across the wall.
        static void PosterAt(B.Builder b, int sub, Vector3 c, Vector3 n, Vector3 half, float halfH)
        {
            Vector3 up = new Vector3(0, halfH, 0);
            b.Quad(sub, c, half, up, n);
            foreach (float sx in new[] { -1f, 1f }) foreach (float sy in new[] { -1f, 1f })
                b.Quad(YellowPaper, c + half * sx * 0.97f + up * sy * 0.97f + n * 0.001f, half.normalized * 0.018f + up.normalized * 0.01f * sx * sy, up.normalized * 0.012f - half.normalized * 0.006f * sx * sy, n);
        }
    }
}
#endif
