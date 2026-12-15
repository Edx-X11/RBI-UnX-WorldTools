// RBI Harborlight Loft: the spawn pier house (the arrival foyer), by Maddie/Matta (E_DX). MIT licence: see LICENSE.md in the package.
// Ported from the original world's pier house builder (CozySpawnPierHouseBuilder): a small harbour house at (15.6, -15.6), turned
// 45° to face the lobby. Red brick to 1.45 m, a walnut band, dark stained timber above; a 28° slate gable roof with fascia, soffits,
// barge boards, zinc gutters and downpipes, a brick chimney and a harbour flag; the arched back window; a panelled door with a
// glowing transom, three fake windows and the ARRIVALS sign; a timber platform on ten piles; a boardwalk with rope rails to the
// lobby's deck; a moored rowboat, crates, a rope coil, a life ring and door lanterns.
#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using static RBI.Harborlight.HL;

namespace RBI.Harborlight
{
    public static partial class RBIHarborlightBuilder
    {
        public static readonly Vector3 PierHouseAt = new Vector3(15.56f, 0f, -15.56f);
        public const float PierHouseYaw = -45f;
        // The room box (room-local): outer wall faces, wall top, base.
        const float PHX = 3.55f, PHZ = 3.05f, PHTop = 3.5f, PHBase = -0.30f, PHWallT = 0.30f;
        const float PHOff = 0.004f, PHBrick = 0.034f, PHTim = 0.030f, PHTrimOut = 0.06f;
        const float PHPad = 0.5f, PHPitch = 28f, PHOver = 0.35f, PHGable = 0.25f, PHWater = WaterY;
        // The arched back window: centre x 0, sill at 1.0, springing at 1.8, 1.5 m wide.
        const float ArchHalf = 0.75f, ArchSill = 1.0f, ArchSpring = 1.8f;

        sealed class PHMats { public Material brick, timber, trim, slate, ridge, deck, pile, rope, iron, glow, lanternGlow, brass, darkWood, zinc, boatPaint, boatTrim, ringRed, ringWhite, flag, wall, floor, ceiling, glass; }

        static PHMats PierHouseMaterials()
        {
            LoftMats lm = LoftMaterials();
            Mats hm = Materials();
            var m = new PHMats
            {
                brick = TexMat("Mat_PierHouse_DarkRedBrick", BrickTex("Tex_PierHouse_Brick"), 1f / 1.2f, 1f / 0.6f, 0.15f),
                trim = Std("Mat_PierHouse_WalnutTrim", new Color(0.24f, 0.15f, 0.09f), 0.4f, 0f, null),
                ridge = lm.slateCap, pile = hm.pile, rope = hm.rope, iron = hm.castIron, lanternGlow = hm.glow,
                deck = Std("Mat_PierHouse_DeckTimber", new Color(0.32f, 0.22f, 0.15f), 0.2f, 0f, null),
                glow = Std("Mat_PierHouse_WindowGlow", new Color(1f, 0.80f, 0.55f), 0.6f, 0f, null),
                brass = Std("Mat_PierHouse_Brass", new Color(0.78f, 0.6f, 0.3f), 0.62f, 0.8f, null),
                darkWood = Std("Mat_PierHouse_DarkWood", new Color(0.18f, 0.11f, 0.07f), 0.4f, 0f, null),
                zinc = Std("Mat_PierHouse_ZincGutter", new Color(0.26f, 0.27f, 0.28f), 0.4f, 0.6f, null),
                boatPaint = Std("Mat_PierHouse_BoatTeal", new Color(0.10f, 0.30f, 0.32f), 0.45f, 0f, null),
                boatTrim = Std("Mat_PierHouse_BoatCream", new Color(0.92f, 0.88f, 0.78f), 0.4f, 0f, null),
                ringRed = Std("Mat_PierHouse_LifeRingRed", new Color(0.78f, 0.10f, 0.08f), 0.35f, 0f, null),
                ringWhite = Std("Mat_PierHouse_LifeRingWhite", new Color(0.93f, 0.91f, 0.87f), 0.35f, 0f, null),
                flag = Std("Mat_PierHouse_FlagNavy", new Color(0.10f, 0.15f, 0.30f), 0.15f, 0f, null),
                wall = Std("Mat_PierHouse_SagePlaster", new Color(0.62f, 0.66f, 0.56f), 0.1f, 0f, null),
                floor = lm.floor, ceiling = lm.ceiling, glass = lm.glass,
            };
            Emissive(m.glow, new Color(1.25f, 0.82f, 0.45f), null);
            m.timber = TexMat("Mat_PierHouse_StainedTimber", WalnutSiding("Tex_Harbour_WalnutSiding"), 1f / 1.2f, 1f / 2.4f, 0.25f);
            m.timber.color = new Color(0.62f, 0.58f, 0.56f);
            m.slate = TexMat("Mat_PierHouse_RoofSlate", SlateTiles(new Color(0.23f, 0.24f, 0.27f), 8, 4, "Tex_Harbour_SlatePanel"), 1.2f, 1.2f, 0.3f);
            m.slate.color = new Color(0.70f, 0.72f, 0.76f);
            return m;
        }

        /// Dark red brick in stretcher bond with lighter mortar.
        static Texture2D BrickTex(string name)
        {
            const int N = 256, rows = 8, cols = 4;
            var px = new Color[N * N];
            for (int y = 0; y < N; y++)
                for (int x = 0; x < N; x++)
                {
                    float v = (y + 0.5f) / N * rows;
                    int row = Mathf.FloorToInt(v);
                    float u = (x + 0.5f) / N * cols + (row % 2) * 0.5f, fu = u - Mathf.Floor(u), fv = v - row;
                    bool mortar = fu < 0.04f || fv < 0.08f;
                    float tint = Hash(((Mathf.FloorToInt(u) % cols) + cols) % cols, row, 91), n = TF((x + 0.5f) / N, (y + 0.5f) / N, 32, 3, 92);
                    Color c = mortar ? new Color(0.32f, 0.29f, 0.26f) : Color.Lerp(new Color(0.36f, 0.13f, 0.10f), new Color(0.50f, 0.22f, 0.16f), tint) * (0.88f + 0.2f * n);
                    c.a = 1f;
                    px[y * N + x] = c;
                }
            return SaveTex(name, N, N, px, TextureWrapMode.Repeat, false);
        }

        [MenuItem(Menu + "Spawn Pier House", false, 33)]
        public static void PierHouse()
        {
            var part = Part("Spawn Pier House").transform;
            part.SetPositionAndRotation(PierHouseAt, Quaternion.Euler(0f, PierHouseYaw, 0f));
            PHMats m = PierHouseMaterials();
            FoyerShell(part, m);
            PHShell(part, m);
            PHPlatform(part, m);
            PHBoardwalk(part, m);
            PHDetails(part, m);
            Done(part.gameObject, "Spawn Pier House: the arrival foyer at (15.6, -15.6), turned to face the lobby, dressed as a little harbour " +
                                  "house: red brick, a walnut band and stained timber, a slate gable roof with gutters, a chimney and a flag, the arched " +
                                  "back window, a panelled door, fake windows and the ARRIVALS sign, a timber platform on piles, a boardwalk with rope " +
                                  "rails to the lobby's deck, a moored rowboat, crates, a rope coil, a life ring and door lanterns. Furnish the room inside with " +
                                  "Interiors > Spawn Pier House (Foyer).");
        }

        /// The arch of the back window, as a loop of 64 points (room-local x, y), clockwise from the top.
        static List<Vector2> PHArchLoop()
        {
            var pts = new List<Vector2>();
            Vector2 c = new Vector2(0f, ArchSpring);
            for (int i = 0; i < 64; i++)
            {
                float a = i * Mathf.PI * 2f / 64f;
                Vector2 d = new Vector2(Mathf.Sin(a), Mathf.Cos(a));
                if (d.y >= 0f) { pts.Add(c + d * ArchHalf); continue; }                       // the round top
                float tx = Mathf.Abs(d.x) > 1e-5f ? ArchHalf / Mathf.Abs(d.x) : float.MaxValue;   // the straight sides and the sill
                float ty = (ArchSpring - ArchSill) / -d.y;
                pts.Add(c + d * Mathf.Min(tx, ty));
            }
            return pts;
        }

        /// The room itself: floor, ceiling, four walls (the back one round the arched window), a pane of glass in the arch.
        static void FoyerShell(Transform root, PHMats m)
        {
            var s = new Multi();
            float ix = PHX - PHWallT, iz = PHZ - PHWallT;
            Bx(s.Use(m.floor), new Vector3(-PHX, PHBase, -PHZ), new Vector3(PHX, 0f, PHZ));
            Bx(s.Use(m.ceiling), new Vector3(-PHX, PHTop - 0.2f, -PHZ), new Vector3(PHX, PHTop, PHZ));
            MeshBuilder w = s.Use(m.wall);
            Bx(w, new Vector3(-PHX, 0f, iz), new Vector3(PHX, PHTop - 0.2f, PHZ));                // front
            Bx(w, new Vector3(-PHX, 0f, -iz), new Vector3(-ix, PHTop - 0.2f, iz));              // left
            Bx(w, new Vector3(ix, 0f, -iz), new Vector3(PHX, PHTop - 0.2f, iz));                // right
            // The back wall round the arch: sides, below the sill, and the spandrels above the round top.
            float top = PHTop - 0.2f, z0 = -PHZ, z1 = -iz;
            Bx(w, new Vector3(-PHX, 0f, z0), new Vector3(-ArchHalf, top, z1));
            Bx(w, new Vector3(ArchHalf, 0f, z0), new Vector3(PHX, top, z1));
            Bx(w, new Vector3(-ArchHalf, 0f, z0), new Vector3(ArchHalf, ArchSill, z1));
            const int N = 16;
            for (int k = 0; k < N; k++)
            {
                float t0 = Mathf.PI * k / N, t1 = Mathf.PI * (k + 1) / N;
                Vector2 a = new Vector2(-ArchHalf * Mathf.Cos(t0), ArchSpring + ArchHalf * Mathf.Sin(t0)), b = new Vector2(-ArchHalf * Mathf.Cos(t1), ArchSpring + ArchHalf * Mathf.Sin(t1));
                foreach (float z in new[] { z0, z1 })
                {
                    Vector3 n = z < -iz - 0.01f ? Vector3.back : Vector3.forward;
                    w.Quad(w.Vert(new Vector3(a.x, a.y, z), n, Vector2.zero), w.Vert(new Vector3(b.x, b.y, z), n, Vector2.zero), w.Vert(new Vector3(b.x, top, z), n, Vector2.zero), w.Vert(new Vector3(a.x, top, z), n, Vector2.zero));
                }
                Vector3 rn = new Vector3(Mathf.Cos((t0 + t1) * 0.5f), -Mathf.Sin((t0 + t1) * 0.5f), 0f);
                w.Quad(w.Vert(new Vector3(a.x, a.y, z0), rn, Vector2.zero), w.Vert(new Vector3(b.x, b.y, z0), rn, Vector2.zero), w.Vert(new Vector3(b.x, b.y, z1), rn, Vector2.zero), w.Vert(new Vector3(a.x, a.y, z1), rn, Vector2.zero));
            }
            Bx(w, new Vector3(-ArchHalf, ArchSill, z0), new Vector3(-ArchHalf + 0.001f, ArchSpring, z1));
            Bx(w, new Vector3(ArchHalf - 0.001f, ArchSill, z0), new Vector3(ArchHalf, ArchSpring, z1));
            GameObject shell = EmitNear(s, root, "HL_PierHouse_Room", true);
            if (shell != null) shell.AddComponent<MeshCollider>().sharedMesh = shell.GetComponent<MeshFilter>().sharedMesh;
            var gl = new Multi();
            MeshBuilder g = gl.Use(m.glass);
            List<Vector2> loop = PHArchLoop();
            Vector2 cc = new Vector2(0f, (ArchSill + ArchSpring + ArchHalf) * 0.5f);
            float gz = (z0 + z1) * 0.5f;
            int ci = g.Vert(new Vector3(cc.x, cc.y, gz), Vector3.back, Vector2.zero);
            for (int i = 0; i < loop.Count; i++)
            {
                Vector2 a = loop[i], b = loop[(i + 1) % loop.Count];
                g.Tri(ci, g.Vert(new Vector3(a.x, a.y, gz), Vector3.back, Vector2.zero), g.Vert(new Vector3(b.x, b.y, gz), Vector3.back, Vector2.zero));
                g.Tri(ci, g.Vert(new Vector3(b.x, b.y, gz), Vector3.forward, Vector2.zero), g.Vert(new Vector3(a.x, a.y, gz), Vector3.forward, Vector2.zero));
            }
            GameObject glass = EmitNear(gl, root, "HL_PierHouse_ArchGlass", false);
            if (glass != null) glass.GetComponent<MeshRenderer>().shadowCastingMode = ShadowCastingMode.Off;
        }

        /// One wall face (room-local). axis 0: the face at x = ±PHX (u along z); axis 2: the face at z = ±PHZ (u along x).
        static void PHLayer(MeshBuilder mb, int axis, float sign, float u0, float u1, float y0, float y1, float out0, float out1)
        {
            float plane = axis == 0 ? PHX : PHZ, a = sign * (plane + out0), b = sign * (plane + out1);
            if (axis == 0) Bx(mb, new Vector3(a, y0, u0), new Vector3(b, y1, u1));
            else Bx(mb, new Vector3(u0, y0, a), new Vector3(u1, y1, b));
        }

        /// Brick to 1.45 m, a walnut band to 1.57 m, stained timber above, leaving one optional hole (u0, u1, y0, y1).
        static void PHClad(Multi wall, PHMats m, int axis, float sign, float ua, float ub, Rect? hole)
        {
            var pieces = new List<Rect> { Rect.MinMaxRect(ua, PHBase, ub, PHTop) };
            if (hole.HasValue)
            {
                Rect h = hole.Value;
                pieces.Clear();
                pieces.Add(Rect.MinMaxRect(ua, PHBase, h.xMin, PHTop)); pieces.Add(Rect.MinMaxRect(h.xMax, PHBase, ub, PHTop));
                pieces.Add(Rect.MinMaxRect(h.xMin, PHBase, h.xMax, h.yMin)); pieces.Add(Rect.MinMaxRect(h.xMin, h.yMax, h.xMax, PHTop));
            }
            foreach (Rect p in pieces)
            {
                if (p.width < 0.001f || p.height < 0.001f) continue;
                float bTop = Mathf.Min(p.yMax, 1.45f), tBot = Mathf.Max(p.yMin, 1.57f);
                if (p.yMin < 1.45f) PHLayer(wall.Use(m.brick), axis, sign, p.xMin, p.xMax, p.yMin, bTop, PHOff, PHBrick);
                if (p.yMax > 1.57f) PHLayer(wall.Use(m.timber), axis, sign, p.xMin, p.xMax, tBot, p.yMax, PHOff, PHTim);
                float r0 = Mathf.Max(p.yMin, 1.45f), r1 = Mathf.Min(p.yMax, 1.57f);
                if (r1 > r0) PHLayer(wall.Use(m.trim), axis, sign, p.xMin, p.xMax, r0, r1, PHOff, PHTrimOut);
            }
        }

        static void PHRot(MeshBuilder mb, Vector3 c, Quaternion q, Vector3 size) { mb.Push(Matrix4x4.TRS(c, q, Vector3.one), () => mb.Box(Vector3.zero, size)); }

        static void PHTorus(MeshBuilder mb, Matrix4x4 at, float R, float r, int seg, int prof)
        {
            var p = new Vector2[prof + 1];
            for (int i = 0; i <= prof; i++) { float a = -Mathf.PI * 0.5f + i * Mathf.PI * 2f / prof; p[i] = new Vector2(R + Mathf.Cos(a) * r, Mathf.Sin(a) * r); }
            mb.Push(at, () => mb.Lathe(p, seg));
        }

        static Vector2 PHOnRect(Vector2 c, Vector2 p, Rect r)
        {
            Vector2 d = (p - c).normalized;
            float tx = d.x > 1e-5f ? (r.xMax - c.x) / d.x : d.x < -1e-5f ? (r.xMin - c.x) / d.x : float.MaxValue;
            float ty = d.y > 1e-5f ? (r.yMax - c.y) / d.y : d.y < -1e-5f ? (r.yMin - c.y) / d.y : float.MaxValue;
            return c + d * Mathf.Min(tx, ty);
        }

        static void PHShell(Transform root, PHMats m)
        {
            List<Vector2> inner = PHArchLoop();
            Vector2 c = new Vector2(0f, ArchSpring);
            float ix0 = float.MaxValue, ix1 = float.MinValue, iy0 = float.MaxValue, iy1 = float.MinValue;
            foreach (Vector2 p in inner) { ix0 = Mathf.Min(ix0, p.x); ix1 = Mathf.Max(ix1, p.x); iy0 = Mathf.Min(iy0, p.y); iy1 = Mathf.Max(iy1, p.y); }
            Rect outerR = Rect.MinMaxRect(ix0 - 0.12f, iy0 - 0.10f, ix1 + 0.12f, iy1 + 0.12f);
            var wall = new Multi();
            float uz = PHX + PHBrick, ux = PHZ + PHOff;
            PHClad(wall, m, 2, 1f, -uz, uz, null);
            PHClad(wall, m, 2, -1f, -uz, uz, Rect.MinMaxRect(outerR.xMin + 0.03f, outerR.yMin + 0.03f, outerR.xMax - 0.03f, outerR.yMax - 0.03f));
            PHClad(wall, m, 0, 1f, -ux, ux, null);
            PHClad(wall, m, 0, -1f, -ux, ux, null);
            EmitNear(wall, root, "HL_PierHouse_Cladding_BrickTimber", true);
            // The arched window's outside frame and sill.
            var fw = new Multi();
            MeshBuilder fb = fw.Use(m.darkWood);
            float zf = -(PHZ + PHOff + PHBrick + 0.04f), zw = -(PHZ + PHOff);
            for (int i = 0; i < 64; i++)
            {
                Vector2 a0 = inner[i], a1 = inner[(i + 1) % 64], o0 = PHOnRect(c, a0, outerR), o1 = PHOnRect(c, a1, outerR);
                fb.Quad(fb.Vert(new Vector3(a0.x, a0.y, zf), Vector3.back, a0), fb.Vert(new Vector3(a1.x, a1.y, zf), Vector3.back, a1), fb.Vert(new Vector3(o1.x, o1.y, zf), Vector3.back, o1), fb.Vert(new Vector3(o0.x, o0.y, zf), Vector3.back, o0));
                Vector2 nIn = (c - (a0 + a1) * 0.5f).normalized;
                Vector3 nr = new Vector3(nIn.x, nIn.y, 0f);
                fb.Quad(fb.Vert(new Vector3(a0.x, a0.y, zf), nr, Vector2.zero), fb.Vert(new Vector3(a1.x, a1.y, zf), nr, Vector2.zero), fb.Vert(new Vector3(a1.x, a1.y, zw), nr, Vector2.zero), fb.Vert(new Vector3(a0.x, a0.y, zw), nr, Vector2.zero));
            }
            Bx(fb, new Vector3(outerR.xMin, outerR.yMin, zf), new Vector3(outerR.xMin + 0.001f, outerR.yMax, zw));
            Bx(fb, new Vector3(outerR.xMax - 0.001f, outerR.yMin, zf), new Vector3(outerR.xMax, outerR.yMax, zw));
            Bx(fb, new Vector3(outerR.xMin, outerR.yMax - 0.001f, zf), new Vector3(outerR.xMax, outerR.yMax, zw));
            Bx(fw.Use(m.trim), new Vector3(outerR.xMin - 0.08f, outerR.yMin - 0.07f, zf - 0.06f), new Vector3(outerR.xMax + 0.08f, outerR.yMin, zw));
            EmitNear(fw, root, "HL_PierHouse_ArchedWindowFrame", false);
            // The roof: timber gables, a slate slab each side, fascia, soffit, gutter, downpipe, barge boards, ridge, chimney.
            float t = Mathf.Tan(PHPitch * Mathf.Deg2Rad), zEave = PHZ + PHBrick + PHOver, wz = PHZ + PHBrick, ridgeY = PHTop + wz * t, xr = PHX + PHBrick + PHGable;
            var roof = new Multi(); var trim = new Multi();
            MeshBuilder gb = roof.Use(m.timber);
            foreach (float s in new[] { -1f, 1f })
            {
                float x = s * (PHX + PHOff + PHTim);
                gb.Tri(gb.Vert(new Vector3(x, PHTop, -wz), new Vector3(s, 0, 0), new Vector2(-wz, PHTop)), gb.Vert(new Vector3(x, PHTop, wz), new Vector3(s, 0, 0), new Vector2(wz, PHTop)), gb.Vert(new Vector3(x, ridgeY, 0f), new Vector3(s, 0, 0), new Vector2(0f, ridgeY)));
            }
            foreach (float s in new[] { -1f, 1f })
            {
                Vector3 A = new Vector3(0f, PHTop - (zEave - wz) * t, s * zEave), B = new Vector3(0f, ridgeY, 0f);
                Vector3 nrm = new Vector3(0f, Mathf.Cos(PHPitch * Mathf.Deg2Rad), s * Mathf.Sin(PHPitch * Mathf.Deg2Rad)), dir = (A - B).normalized;
                PHRot(roof.Use(m.slate), (A + B) * 0.5f + nrm * 0.04f, Quaternion.LookRotation(dir, nrm), new Vector3(2f * xr, 0.08f, (A - B).magnitude + 0.05f));
                Bx(trim.Use(m.trim), new Vector3(-xr, A.y - 0.14f, s * zEave - 0.0125f), new Vector3(xr, A.y + 0.02f, s * zEave + 0.0125f));
                Bx(trim.Use(m.trim), new Vector3(-xr, A.y - 0.14f, Mathf.Min(s * wz, s * zEave)), new Vector3(xr, A.y - 0.12f, Mathf.Max(s * wz, s * zEave)));
                MeshBuilder gu = trim.Use(m.zinc);
                Rod(gu, new Vector3(-xr, A.y - 0.10f, s * (zEave + 0.07f)), new Vector3(xr, A.y - 0.10f, s * (zEave + 0.07f)), 0.06f, 10);
                float px = -s * (PHX - 0.15f);
                Rod(gu, new Vector3(px, A.y - 0.10f, s * (zEave + 0.07f)), new Vector3(px, A.y - 0.32f, s * (wz + 0.06f)), 0.035f, 8);
                Rod(gu, new Vector3(px, A.y - 0.32f, s * (wz + 0.06f)), new Vector3(px, DeckTop + 0.05f, s * (wz + 0.06f)), 0.035f, 8);
                foreach (float gx in new[] { -xr, xr })
                    PHRot(trim.Use(m.trim), new Vector3(gx, 0f, 0f) + (A + B) * 0.5f - nrm * 0.03f, Quaternion.LookRotation(dir, nrm), new Vector3(0.03f, 0.18f, (A - B).magnitude + 0.05f));
            }
            Bx(roof.Use(m.ridge), new Vector3(-xr - 0.02f, ridgeY + 0.04f, -0.11f), new Vector3(xr + 0.02f, ridgeY + 0.14f, 0.11f));
            float chx = 2.1f, chz = -1.1f, chBase = PHTop + (wz - 1.4f) * t - 0.1f;
            Bx(roof.Use(m.brick), new Vector3(chx - 0.32f, chBase, chz - 0.32f), new Vector3(chx + 0.32f, ridgeY + 0.75f, chz + 0.32f));
            Bx(roof.Use(m.ridge), new Vector3(chx - 0.38f, ridgeY + 0.75f, chz - 0.38f), new Vector3(chx + 0.38f, ridgeY + 0.82f, chz + 0.38f));
            MeshBuilder pot = roof.Use(m.zinc);
            pot.Push(Matrix4x4.Translate(new Vector3(chx, ridgeY + 0.82f, chz)), () => pot.Cylinder(0.11f, 0.09f, 0f, 0.28f, 12));
            EmitNear(roof, root, "HL_PierHouse_Roof_SlateGablesChimney", true);
            EmitNear(trim, root, "HL_PierHouse_Roof_TrimGutters", false);
            // The harbour flag on the left gable apex.
            var fl = new Multi();
            Vector3 fp = new Vector3(-(xr - 0.05f), ridgeY + 0.05f, 0f);
            Rod(fl.Use(m.trim), fp, fp + Vector3.up * 1.6f, 0.025f, 8);
            fl.Use(m.brass).Sphere(fp + Vector3.up * 1.63f, 0.045f, 10);
            Bx(fl.Use(m.flag), fp + new Vector3(-0.006f, 1.12f, 0.03f), fp + new Vector3(0.006f, 1.52f, 0.68f));
            Bx(fl.Use(m.brass), fp + new Vector3(-0.007f, 1.30f, 0.03f), fp + new Vector3(0.007f, 1.34f, 0.68f));
            EmitNear(fl, root, "HL_PierHouse_HarbourFlag", false);
            // The entrance side (faces the lobby): a panelled door with a glowing transom, two fake windows; one more on the harbour side.
            var fr = new Multi();
            float zf0 = PHZ + PHOff + PHTim, zb0 = PHZ + PHOff + PHBrick;
            Bx(fr.Use(m.darkWood), new Vector3(-0.63f, DeckTop, zb0), new Vector3(0.63f, 2.30f, zb0 + 0.05f));
            Bx(fr.Use(m.trim), new Vector3(-0.55f, DeckTop, zb0 + 0.05f), new Vector3(0.55f, 1.98f, zb0 + 0.07f));
            Bx(fr.Use(m.glow), new Vector3(-0.50f, 2.03f, zb0 + 0.05f), new Vector3(0.50f, 2.24f, zb0 + 0.056f));
            for (int i = 0; i < 2; i++) Bx(fr.Use(m.darkWood), new Vector3(-0.47f, 0.25f + i * 0.85f, zb0 + 0.07f), new Vector3(0.47f, 0.83f + i * 0.85f, zb0 + 0.08f));
            fr.Use(m.brass).Sphere(new Vector3(0.40f, 1.02f, zb0 + 0.11f), 0.035f, 10);
            Bx(fr.Use(m.brass), new Vector3(0.38f, 0.98f, zb0 + 0.07f), new Vector3(0.42f, 1.06f, zb0 + 0.09f));
            foreach (float x in new[] { -2.25f, 2.25f }) PHFakeWindow(fr, m, 2, 1f, x, zf0);
            PHFakeWindow(fr, m, 0, 1f, 0.3f, PHX + PHOff + PHTim);
            EmitNear(fr, root, "HL_PierHouse_DoorAndWindows", false);
            // The name sign above the entrance.
            var sg = new Multi();
            Bx(sg.Use(m.darkWood), new Vector3(-1.35f, 2.42f, zf0), new Vector3(1.35f, 2.78f, zf0 + 0.035f));
            foreach (float y in new[] { 2.44f, 2.76f }) Bx(sg.Use(m.brass), new Vector3(-1.32f, y - 0.008f, zf0 + 0.035f), new Vector3(1.32f, y + 0.008f, zf0 + 0.04f));
            foreach (float x in new[] { -1.32f, 1.32f }) Bx(sg.Use(m.brass), new Vector3(x - 0.008f, 2.44f, zf0 + 0.035f), new Vector3(x + 0.008f, 2.76f, zf0 + 0.04f));
            GameObject sign = EmitNear(sg, root, "HL_PierHouse_NameSign", false);
            var tg = new GameObject("Text");
            tg.transform.SetParent(sign.transform, false);
            tg.transform.localPosition = new Vector3(0f, 2.60f, zf0 + 0.042f);
            tg.transform.localRotation = Quaternion.LookRotation(Vector3.back, Vector3.up);
            var tx = tg.AddComponent<TextMeshPro>();
            tx.text = "HARBORLIGHT LOFT · ARRIVALS";
            tx.alignment = TextAlignmentOptions.Center;
            tx.enableAutoSizing = true; tx.fontSizeMin = 0.2f; tx.fontSizeMax = 4f;
            tx.rectTransform.sizeDelta = new Vector2(2.5f, 0.24f);
            tx.color = new Color(0.88f, 0.70f, 0.38f);
        }

        /// A fake window on a face: walnut frame 0.92 x 1.22, cross mullion, sill, warm glowing glass.
        static void PHFakeWindow(Multi fr, PHMats m, int axis, float sign, float u, float face)
        {
            Action<float, float, float, float, float, float, Material> box = (u0, u1, y0, y1, o0, o1, mat) =>
            {
                if (axis == 2) Bx(fr.Use(mat), new Vector3(u0, y0, sign * (face + o0)), new Vector3(u1, y1, sign * (face + o1)));
                else Bx(fr.Use(mat), new Vector3(sign * (face + o0), y0, u0), new Vector3(sign * (face + o1), y1, u1));
            };
            float wy0 = 1.70f, wy1 = 2.80f, hw = 0.40f;
            box(u - hw, u + hw, wy0, wy1, 0f, 0.006f, m.glow);
            box(u - hw - 0.06f, u - hw, wy0 - 0.06f, wy1 + 0.06f, 0f, 0.05f, m.darkWood);
            box(u + hw, u + hw + 0.06f, wy0 - 0.06f, wy1 + 0.06f, 0f, 0.05f, m.darkWood);
            box(u - hw, u + hw, wy0 - 0.06f, wy0, 0f, 0.05f, m.darkWood);
            box(u - hw, u + hw, wy1, wy1 + 0.06f, 0f, 0.05f, m.darkWood);
            box(u - 0.015f, u + 0.015f, wy0, wy1, 0.006f, 0.035f, m.darkWood);
            box(u - hw, u + hw, (wy0 + wy1) * 0.5f + 0.1f - 0.015f, (wy0 + wy1) * 0.5f + 0.1f + 0.015f, 0.006f, 0.035f, m.darkWood);
            box(u - hw - 0.1f, u + hw + 0.1f, wy0 - 0.12f, wy0 - 0.06f, 0f, 0.09f, m.trim);
        }

        /// A timber platform 0.5 m beyond the walls on every side, on ten piles; the corner posts rise with two rope wraps.
        static void PHPlatform(Transform root, PHMats m)
        {
            var dk = new Multi(); var pl = new Multi();
            float PX = PHX + PHPad, PZ = PHZ + PHPad, inX = PHX + PHBrick, inZ = PHZ + PHBrick, y0 = DeckTop - 0.04f;
            for (int i = 0; i < 3; i++)
            {
                float a = inZ + i * (PZ - inZ) / 3f + 0.005f, b = inZ + (i + 1) * (PZ - inZ) / 3f - 0.005f;
                Bx(dk.Use(m.deck), new Vector3(-PX, y0, a), new Vector3(PX, DeckTop, b));
                Bx(dk.Use(m.deck), new Vector3(-PX, y0, -b), new Vector3(PX, DeckTop, -a));
                float c = inX + i * (PX - inX) / 3f + 0.005f, d = inX + (i + 1) * (PX - inX) / 3f - 0.005f;
                Bx(dk.Use(m.deck), new Vector3(c, y0, -inZ), new Vector3(d, DeckTop, inZ));
                Bx(dk.Use(m.deck), new Vector3(-d, y0, -inZ), new Vector3(-c, DeckTop, inZ));
            }
            Bx(dk.Use(m.pile), new Vector3(-PX - 0.04f, PHWater + 0.03f, PZ), new Vector3(PX + 0.04f, y0, PZ + 0.04f));
            Bx(dk.Use(m.pile), new Vector3(-PX - 0.04f, PHWater + 0.03f, -PZ - 0.04f), new Vector3(PX + 0.04f, y0, -PZ));
            Bx(dk.Use(m.pile), new Vector3(PX, PHWater + 0.03f, -PZ), new Vector3(PX + 0.04f, y0, PZ));
            Bx(dk.Use(m.pile), new Vector3(-PX - 0.04f, PHWater + 0.03f, -PZ), new Vector3(-PX, y0, PZ));
            GameObject deck = EmitNear(dk, root, "HL_PierHouse_Platform_Deck", true);
            if (deck != null) deck.AddComponent<MeshCollider>().sharedMesh = deck.GetComponent<MeshFilter>().sharedMesh;
            var piles = new List<Vector3> { new Vector3(-PX, 0, -PZ), new Vector3(PX, 0, -PZ), new Vector3(-PX, 0, PZ), new Vector3(PX, 0, PZ), new Vector3(-1.4f, 0, -PZ), new Vector3(1.4f, 0, -PZ), new Vector3(-1.4f, 0, PZ), new Vector3(1.4f, 0, PZ), new Vector3(-PX, 0, 0), new Vector3(PX, 0, 0) };
            for (int i = 0; i < piles.Count; i++)
            {
                bool corner = i < 4;
                Vector3 p = piles[i] + new Vector3(Mathf.Sign(piles[i].x) * (Mathf.Abs(piles[i].x) >= PX - 0.01f ? 0.10f : 0f), 0f, Mathf.Sign(piles[i].z) * (Mathf.Abs(piles[i].z) >= PZ - 0.01f ? 0.10f : 0f));
                float top = corner ? 1.05f : DeckTop + 0.12f;
                MeshBuilder w = pl.Use(m.pile);
                w.Push(Matrix4x4.Translate(new Vector3(p.x, -1.6f, p.z)), () => w.Cylinder(0.13f, 0.12f, 0f, top + 1.6f, 10));
                w.Push(Matrix4x4.Translate(new Vector3(p.x, top, p.z)), () => w.Cylinder(0.12f, 0.02f, 0f, 0.06f, 10, false));
                if (corner) foreach (float y in new[] { 0.42f, 0.80f }) PHTorus(pl.Use(m.rope), Matrix4x4.Translate(new Vector3(p.x, y, p.z)), 0.135f, 0.025f, 12, 6);
            }
            EmitNear(pl, root, "HL_PierHouse_Platform_Pilings", false);
        }

        /// A 1.5 m boardwalk from the entrance edge to the lobby's deck, on pile bents with two sagging rope rails a side.
        static void PHBoardwalk(Transform root, PHMats m)
        {
            // How far the lobby's deck is along the entrance axis (the lobby's deck is 1.6 m round its walls).
            Vector4 lobby = Pavilions[0];
            Rect deckR = Rect.MinMaxRect(lobby.x - lobby.z - PierLip, lobby.y - lobby.w - PierLip, lobby.x + lobby.z + PierLip, lobby.y + lobby.w + PierLip);
            Vector3 start = new Vector3(0f, DeckTop, PHZ + PHPad);
            Vector3 sw = root.TransformPoint(start), dw = root.TransformDirection(Vector3.forward);
            float L = 8f;
            for (float d = 0.5f; d < 40f; d += 0.05f)
            {
                Vector3 p = sw + dw * d;
                if (deckR.Contains(new Vector2(p.x, p.z))) { L = d + 0.45f; break; }
            }
            var bw = new Multi(); var rl = new Multi();
            float z0 = start.z, z1 = start.z + L, y0 = DeckTop - 0.04f;
            for (int i = 0; i < 9; i++)
            {
                float a = -0.75f + i * (1.5f / 9f) + 0.005f, b = -0.75f + (i + 1) * (1.5f / 9f) - 0.005f;
                Bx(bw.Use(m.deck), new Vector3(a, y0, z0), new Vector3(b, DeckTop, z1));
            }
            foreach (float x in new[] { -0.6f, 0.6f }) Bx(bw.Use(m.pile), new Vector3(x - 0.05f, PHWater + 0.03f, z0), new Vector3(x + 0.05f, y0, z1));
            GameObject walk = EmitNear(bw, root, "HL_PierHouse_Boardwalk_Deck", true);
            if (walk != null) walk.AddComponent<MeshCollider>().sharedMesh = walk.GetComponent<MeshFilter>().sharedMesh;
            int bents = Mathf.Max(2, Mathf.CeilToInt(L / 2.2f));
            float step = (L - 0.3f) / bents;
            var bz = new List<float>();
            for (int i = 0; i <= bents; i++) bz.Add(z0 + 0.15f + i * step);
            for (int i = 0; i < bz.Count; i++)
                foreach (float s in new[] { -1f, 1f })
                {
                    Vector3 p = new Vector3(s * 0.82f, 0f, bz[i]);
                    MeshBuilder w = rl.Use(m.pile);
                    w.Push(Matrix4x4.Translate(new Vector3(p.x, -1.6f, p.z)), () => w.Cylinder(0.10f, 0.09f, 0f, 1.6f + 0.95f, 8));
                    w.Push(Matrix4x4.Translate(new Vector3(p.x, 0.95f, p.z)), () => w.Cylinder(0.09f, 0.02f, 0f, 0.05f, 8, false));
                    if (i + 1 < bz.Count)
                        foreach (float y in new[] { 0.55f, 0.88f })
                        {
                            Vector3 a = new Vector3(p.x, y, bz[i]), b = new Vector3(p.x, y, bz[i + 1]), mid = (a + b) * 0.5f + Vector3.down * 0.06f;
                            Rod(rl.Use(m.rope), a, mid, 0.018f, 6); Rod(rl.Use(m.rope), mid, b, 0.018f, 6);
                        }
                }
            EmitNear(rl, root, "HL_PierHouse_Boardwalk_PilesAndRopeRail", false);
        }

        /// The moored rowboat, crates, a rope coil, a life ring and two door lanterns.
        static void PHDetails(Transform root, PHMats m)
        {
            float zb0 = PHZ + PHOff + PHBrick, xb0 = PHX + PHOff + PHBrick;
            var bt = new Multi();
            Vector2[] hull = { new Vector2(0f, 0f), new Vector2(0.24f, 0.03f), new Vector2(0.40f, 0.10f), new Vector2(0.48f, 0.22f), new Vector2(0.50f, 0.40f) };
            var inner = new Vector2[hull.Length];
            for (int i = 0; i < hull.Length; i++) inner[hull.Length - 1 - i] = new Vector2(Mathf.Max(0f, hull[i].x - 0.025f), hull[i].y + 0.02f);
            Vector3 bc = new Vector3(PHX + PHPad + 0.25f + 0.56f, PHWater - 0.16f, -0.70f);
            Matrix4x4 hs = Matrix4x4.TRS(bc, Quaternion.identity, new Vector3(1.10f, 1f, 2.80f));
            MeshBuilder ho = bt.Use(m.boatPaint); ho.Push(hs, () => ho.Lathe(hull, 18));
            MeshBuilder hi = bt.Use(m.deck); hi.Push(hs, () => hi.Lathe(inner, 18));
            MeshBuilder rim = bt.Use(m.boatTrim); rim.Push(hs, () => rim.Lathe(new[] { new Vector2(0.475f, 0.42f), new Vector2(0.51f, 0.40f), new Vector2(0.515f, 0.43f), new Vector2(0.475f, 0.44f) }, 18));
            foreach (float z in new[] { -0.45f, 0.35f }) Bx(bt.Use(m.deck), bc + new Vector3(-0.46f, 0.30f, z - 0.09f), bc + new Vector3(0.46f, 0.33f, z + 0.09f));
            foreach (float x in new[] { -0.18f, 0.18f })
            {
                Rod(bt.Use(m.deck), bc + new Vector3(x, 0.36f, -1.05f), bc + new Vector3(x * 0.6f, 0.36f, 0.90f), 0.018f, 6);
                Bx(bt.Use(m.boatTrim), bc + new Vector3(x * 0.6f - 0.06f, 0.35f, 0.70f), bc + new Vector3(x * 0.6f + 0.06f, 0.37f, 1.00f));
            }
            Rod(bt.Use(m.rope), bc + new Vector3(0f, 0.42f, 1.30f), new Vector3(PHX + PHPad + 0.10f, 0.20f, 0.05f), 0.015f, 6);
            EmitNear(bt, root, "HL_PierHouse_MooredRowboat", false);
            var cr = new Multi();
            Vector3[] cp = { new Vector3(2.95f, DeckTop, zb0 + 0.25f), new Vector3(3.40f, DeckTop, zb0 + 0.26f), new Vector3(2.97f, DeckTop + 0.401f, zb0 + 0.25f) };
            float[] cy = { 0f, 8f, -12f };
            for (int i = 0; i < 3; i++)
            {
                MeshBuilder c = cr.Use(m.deck);
                Vector3 p = cp[i]; float yaw = cy[i];
                c.Push(Matrix4x4.TRS(p, Quaternion.Euler(0f, yaw, 0f), Vector3.one), () =>
                {
                    cr.Use(m.deck).Box(new Vector3(0f, 0.20f, 0f), new Vector3(0.40f, 0.40f, 0.40f));
                    MeshBuilder f = cr.Use(m.trim);
                    foreach (float y in new[] { 0.025f, 0.375f }) f.Box(new Vector3(0f, y, 0f), new Vector3(0.42f, 0.05f, 0.42f));
                    f.Box(new Vector3(0f, 0.20f, 0.205f), new Vector3(0.05f, 0.30f, 0.012f));
                });
            }
            EmitNear(cr, root, "HL_PierHouse_Crates", false);
            var rc = new Multi();
            for (int i = 0; i < 3; i++) PHTorus(rc.Use(m.rope), Matrix4x4.Translate(new Vector3(3.05f - i * 0.01f, DeckTop + 0.03f + i * 0.055f, -(zb0 + 0.25f))), 0.20f - i * 0.03f, 0.028f, 14, 6);
            EmitNear(rc, root, "HL_PierHouse_RopeCoil", false);
            var lr = new Multi();
            PHTorus(lr.Use(m.ringRed), Matrix4x4.TRS(new Vector3(xb0 + 0.07f, 1.95f, -1.70f), Quaternion.Euler(0f, 0f, 90f), Vector3.one), 0.27f, 0.06f, 20, 8);
            MeshBuilder wh = lr.Use(m.ringWhite);
            for (int i = 0; i < 4; i++)
            {
                float a = (45f + i * 90f) * Mathf.Deg2Rad, deg = -(45f + i * 90f);
                Vector3 p = new Vector3(xb0 + 0.07f, 1.95f + Mathf.Cos(a) * 0.27f, -1.70f + Mathf.Sin(a) * 0.27f);
                wh.Push(Matrix4x4.TRS(p, Quaternion.Euler(deg, 0f, 0f), Vector3.one), () => wh.Box(Vector3.zero, new Vector3(0.135f, 0.135f, 0.09f)));
            }
            Rod(lr.Use(m.brass), new Vector3(xb0, 2.24f, -1.70f), new Vector3(xb0 + 0.07f, 2.24f, -1.70f), 0.015f, 6);
            EmitNear(lr, root, "HL_PierHouse_LifeRing", false);
            var dl = new Multi();
            foreach (float x in new[] { -0.88f, 0.88f })
            {
                MeshBuilder br = dl.Use(m.iron);
                Vector3 w0 = new Vector3(x, 2.10f, zb0), w1 = new Vector3(x, 2.10f, zb0 + 0.22f), lc = w1 + Vector3.down * 0.20f;
                Rod(br, w0, w1, 0.012f, 6);
                Rod(br, w1, w1 + Vector3.down * 0.08f, 0.006f, 6);
                br.Push(Matrix4x4.Translate(lc), () => { br.Cylinder(0.075f, 0.02f, 0.10f, 0.13f, 8); br.Cylinder(0.06f, 0.06f, -0.12f, -0.10f, 8); });
                MeshBuilder g = dl.Use(m.lanternGlow);
                g.Push(Matrix4x4.Translate(lc), () => g.Cylinder(0.055f, 0.055f, -0.10f, 0.10f, 8));
            }
            EmitGlow(dl, root, "HL_PierHouse_DoorLanterns");
        }
    }
}
#endif
