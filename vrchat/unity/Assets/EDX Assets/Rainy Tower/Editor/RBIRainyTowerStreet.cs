// RBI Rainy Tower Flat: the street, the riverside and the far bank, by Maddie/Matta (E_DX). MIT licence: see LICENSE.md.
// World space round the tower's foot: the winding road comes down the hill (x = RoadX(z)) to the riverside street that runs
// along x behind the shops, then the promenade, the embankment and the river; the far bank has warehouses and cranes.
// Every name on a sign here is made up, or one of E_DX's own projects.
#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using RBI.UnXCity;
using B = RBI.UnXCity.RBIUnXCityBuilder;

namespace RBI.RainyTower
{
    public static partial class RBIRainyTowerBuilder
    {
        // The street's materials.
        const int Asphalt = 0, Paving = 1, Kerb = 2, WhitePaint = 3, YellowPaint = 4, StreetMetal = 5, Embankment = 6, Cope = 7,
                  Weed = 8, Puddle = 9, CarRed = 10, CarBlue = 11, CarSilver = 12, CarGlass = 13, Tyre = 14, BinGreen = 15,
                  BinBlue = 16, BinGrey = 17, BenchWood = 18, Bark = 19, ShelterGlass = 20, PlayRed = 21, PlayYellow = 22,
                  RubberMat = 23, Hull = 24, Cabin = 25, BridgeSteel = 26, CraneSteel = 27, Concrete = 28, StreetSubs = 29;
        // Its glows.
        const int SSodium = 0, SWhite = 1, SRed = 2, STeal = 3, SRose = 4, SAmber = 5, SPanel = 6, SWindow = 7, SDark = 8, SGlowSubs = 9;

        // The riverside: the riverside street (along x), its pavements, the promenade, the embankment tops.
        const float ShopZ = -165f, RiverStreetZ = -176f, NearBankEdge = -196f, FarBankEdge = -244f, FlatGroundZ = -160f;

        static float RoadX(float z) { return -18f + 14f * Mathf.Sin(z * 0.03f); }

        static Material[] StreetMats()
        {
            return new[]
            {
                B.Textured("RBI Rainy Tower Wet Asphalt", new Color(0.13f, 0.12f, 0.14f), "gravel", 0.88f),
                B.Textured("RBI Rainy Tower Paving", new Color(0.42f, 0.41f, 0.42f), "concrete", 0.7f),
                B.Textured("RBI Rainy Tower Kerb", new Color(0.55f, 0.53f, 0.52f), "stone", 0.6f),
                B.Plain("RBI Rainy Tower White Paint", new Color(0.85f, 0.85f, 0.82f), 0.75f),
                B.Plain("RBI Rainy Tower Yellow Paint", new Color(0.95f, 0.75f, 0.15f), 0.75f),
                B.Plain("RBI City Mast", B.Hex("#3a3840"), 0.5f, 0.7f),
                B.Textured("RBI Rainy Tower Embankment", new Color(0.36f, 0.33f, 0.34f), "stone", 0.55f),
                B.Textured("RBI Rainy Tower Copestone", new Color(0.5f, 0.48f, 0.47f), "stone", 0.65f),
                B.Plain("RBI Rainy Tower Weed", new Color(0.08f, 0.14f, 0.08f), 0.6f),
                B.Plain("RBI Rainy Tower Puddle", new Color(0.14f, 0.14f, 0.18f), 0.96f, 0.1f),
                B.Plain("RBI Rainy Tower Car Red", new Color(0.55f, 0.07f, 0.1f), 0.85f, 0.4f),
                B.Plain("RBI Rainy Tower Car Blue", new Color(0.12f, 0.2f, 0.42f), 0.85f, 0.4f),
                B.Plain("RBI Rainy Tower Car Silver", new Color(0.6f, 0.6f, 0.62f), 0.85f, 0.6f),
                B.Plain("RBI Rainy Tower Car Glass", new Color(0.03f, 0.04f, 0.06f), 0.95f, 0.3f),
                B.Plain("RBI Rainy Tower Tyre", new Color(0.04f, 0.04f, 0.04f), 0.3f),
                B.Plain("RBI Rainy Tower Bin Green", new Color(0.1f, 0.3f, 0.15f), 0.5f),
                B.Plain("RBI Rainy Tower Bin Blue", new Color(0.1f, 0.2f, 0.45f), 0.5f),
                B.Plain("RBI Rainy Tower Bin Grey", new Color(0.3f, 0.3f, 0.32f), 0.5f),
                Laminate("Bench Wood", new Color(0.4f, 0.27f, 0.17f)),
                B.Textured("RBI Rainy Tower Bark", new Color(0.18f, 0.15f, 0.13f), "wood", 0.3f),
                B.Plain("RBI Rainy Tower Shelter Glass", new Color(0.35f, 0.45f, 0.5f), 0.95f, 0.1f),
                B.Plain("RBI Rainy Tower Play Red", new Color(0.7f, 0.15f, 0.15f), 0.6f),
                B.Plain("RBI Rainy Tower Play Yellow", new Color(0.9f, 0.7f, 0.15f), 0.6f),
                B.Plain("RBI Rainy Tower Rubber Mat", new Color(0.12f, 0.25f, 0.18f), 0.3f),
                B.Plain("RBI Rainy Tower Hull", new Color(0.08f, 0.12f, 0.22f), 0.6f, 0.2f),
                B.Plain("RBI Rainy Tower Cabin", new Color(0.85f, 0.8f, 0.7f), 0.5f),
                B.Plain("RBI Rainy Tower Bridge Steel", new Color(0.25f, 0.45f, 0.48f), 0.6f, 0.6f),
                B.Plain("RBI Rainy Tower Crane Steel", new Color(0.55f, 0.3f, 0.15f), 0.5f, 0.6f),
                B.Textured("RBI Rainy Tower Concrete", B.Concrete, "concrete", 0.5f),
            };
        }

        static Material[] StreetGlows()
        {
            return new[]
            {
                B.Glow("Rainy Tower Sodium", Sodium, 3.4f), B.Glow("Rainy Tower Street White", new Color(1f, 0.95f, 0.88f), 2.6f),
                B.Glow("Rainy Tower Street Red", new Color(1f, 0.12f, 0.15f), 2.6f), B.Glow("Rainy Tower Street Teal", Haze, 2.6f),
                B.Glow("Rainy Tower Street Rose", Neon, 2.8f), B.Glow("Rainy Tower Belisha Amber", new Color(1f, 0.55f, 0.1f), 3f),
                B.Glow("Rainy Tower Ad Panel", new Color(0.95f, 0.85f, 0.95f), 1.4f), B.Glow("Rainy Tower Boat Window", Lamp, 1.6f),
                B.Glow("Rainy Tower Sign Backing", Night * 1.5f, 1f),
            };
        }

        static Vector3 OnGround(float x, float z, float up = 0f) { return new Vector3(x, GroundY(x, z) + up, z); }

        // ------------------------------------------------------------------ the street

        [MenuItem(Menu + "Street Details", false, 31)]
        public static void Street()
        {
            var part = Part("Street Details").transform;
            var b = new B.Builder(StreetSubs);
            var g = new B.Builder(SGlowSubs);
            var lights = new GameObject("Street Lights (baked)").transform; lights.SetParent(part, false);

            // --- The winding road: a ribbon of wet asphalt with kerbs, pavements, double yellow lines and a dashed centre.
            const float half = 5f, pave = 2.6f, kerbH = 0.14f, lift = 0.08f;
            var cs = new List<Vector3>(); var ss = new List<Vector3>();
            for (float z = -14f; z >= RiverStreetZ + 4f; z -= 2f)
            {
                float x = RoadX(z), dxdz = 0.42f * Mathf.Cos(z * 0.03f);
                cs.Add(new Vector3(x, RoadY(z) + lift, z));
                ss.Add(new Vector3(1f, 0f, -dxdz).normalized);
            }
            for (int i = 0; i + 1 < cs.Count; i++)
            {
                Vector3 a = cs[i], c = cs[i + 1], sa = ss[i], sc = ss[i + 1];
                // Under the viaduct the pavements narrow to pass between its piers.
                float pw = Mathf.Abs((a.z + c.z) * 0.5f - ViaductZ) < 5f ? 1.1f : pave;
                b.Poly4(Asphalt, a - sa * half, a + sa * half, c + sc * half, c - sc * half, Vector3.up);
                foreach (float s in new[] { -1f, 1f })
                {
                    Vector3 ia = a + sa * s * half, ic = c + sc * s * half, oa = a + sa * s * (half + pw), oc = c + sc * s * (half + pw);
                    Vector3 k = Vector3.up * kerbH;
                    b.Poly4(Kerb, ia, ic, ic + k, ia + k, -sa * s);
                    b.Poly4(Paving, ia + k, ic + k, oc + k, oa + k, Vector3.up);
                    b.Poly4(Kerb, oa + k, oc + k, oc + Vector3.down * 0.6f, oa + Vector3.down * 0.6f, sa * s);
                    // Double yellows along both kerbs.
                    foreach (float off in new[] { 0.25f, 0.4f })
                    {
                        Vector3 la = a + sa * s * (half - off), lc = c + sc * s * (half - off);
                        b.Poly4(YellowPaint, la - sa * 0.05f + Vector3.up * 0.005f, lc - sc * 0.05f + Vector3.up * 0.005f, lc + sc * 0.05f + Vector3.up * 0.005f, la + sa * 0.05f + Vector3.up * 0.005f, Vector3.up);
                    }
                }
                if (i % 3 == 0) b.Poly4(WhitePaint, a - sa * 0.07f + Vector3.up * 0.006f, a + sa * 0.07f + Vector3.up * 0.006f, c + sc * 0.07f + Vector3.up * 0.006f, c - sc * 0.07f + Vector3.up * 0.006f, Vector3.up);
            }

            // --- The riverside street along x behind the shops, with pavements; the promenade is built with the Riverside.
            float ry = RiverY + 2f + lift;
            const float RX0 = -150f, RX1 = 150f;
            b.Poly4(Asphalt, new Vector3(RX0, ry, RiverStreetZ + 5f), new Vector3(RX1, ry, RiverStreetZ + 5f), new Vector3(RX1, ry, RiverStreetZ - 5f), new Vector3(RX0, ry, RiverStreetZ - 5f), Vector3.up);
            float jx = RoadX(RiverStreetZ + 4f);   // where the hill road joins: no kerb or pavement across its mouth
            foreach (float s in new[] { -1f, 1f })
            foreach (var run in s > 0f ? new[] { (RX0, jx - half), (jx + half, RX1) } : new[] { (RX0, RX1) })
            {
                float xa = run.Item1, xb = run.Item2;
                float zi = RiverStreetZ + s * 5f, zo = RiverStreetZ + s * (5f + pave);
                b.Poly4(Kerb, new Vector3(xa, ry, zi), new Vector3(xb, ry, zi), new Vector3(xb, ry + kerbH, zi), new Vector3(xa, ry + kerbH, zi), new Vector3(0, 0, -s));
                b.Poly4(Paving, new Vector3(xa, ry + kerbH, zi), new Vector3(xb, ry + kerbH, zi), new Vector3(xb, ry + kerbH, zo), new Vector3(xa, ry + kerbH, zo), Vector3.up);
                foreach (float off in new[] { 0.25f, 0.4f })
                    b.Poly4(YellowPaint, new Vector3(xa, ry + 0.005f, zi - s * off - 0.05f), new Vector3(xb, ry + 0.005f, zi - s * off - 0.05f), new Vector3(xb, ry + 0.005f, zi - s * off + 0.05f), new Vector3(xa, ry + 0.005f, zi - s * off + 0.05f), Vector3.up);
            }
            for (float x = RX0; x < RX1; x += 9f)
                b.Poly4(WhitePaint, new Vector3(x, ry + 0.006f, RiverStreetZ - 0.07f), new Vector3(x + 3f, ry + 0.006f, RiverStreetZ - 0.07f), new Vector3(x + 3f, ry + 0.006f, RiverStreetZ + 0.07f), new Vector3(x, ry + 0.006f, RiverStreetZ + 0.07f), Vector3.up);

            // --- A zebra crossing with Belisha beacons, and the bus stop beside it.
            float zz = -92f;
            {
                int i = ClosestIndex(cs, zz);
                Vector3 c = cs[i], s = ss[i], t = Vector3.Cross(s, Vector3.up).normalized;
                // The stripes follow the road down the slope (flat ones would half-sink into the tarmac).
                Vector3 down = (cs[Mathf.Min(cs.Count - 1, i + 1)] - cs[Mathf.Max(0, i - 1)]).normalized;
                if (Vector3.Dot(down, t) < 0f) down = -down;
                t = down;
                for (int k = -4; k <= 4; k++)
                {
                    Vector3 m = c + s * k * 1.0f + Vector3.up * 0.007f;
                    b.Poly4(WhitePaint, m - s * 0.25f - t * 1.5f, m + s * 0.25f - t * 1.5f, m + s * 0.25f + t * 1.5f, m - s * 0.25f + t * 1.5f, Vector3.up);
                }
                foreach (float sd in new[] { -1f, 1f })
                {
                    Vector3 p = c + s * sd * (half + 0.5f) + t * 2.1f + Vector3.up * kerbH;
                    for (int k = 0; k < 6; k++) b.Cyl(k % 2 == 0 ? WhitePaint : StreetMetal, p + Vector3.up * (0.25f + k * 0.5f), Vector3.up, 0.06f, 0.25f, 10, false);
                    Blob(g, SAmber, At(p + Vector3.up * 3.2f), Vector3.one * 0.2f, null, 14, 10);
                    PointLight(lights, "Belisha Beacon", p + Vector3.up * 3.2f, new Color(1f, 0.55f, 0.1f), 5f, 0.6f);
                }
                // The bus stop: a glass shelter with a lit ad panel, a bench, a flag pole and a timetable.
                Vector3 bs = c + s * (half + 1.6f) - t * 8f + Vector3.up * kerbH;
                Matrix4x4 bm = Matrix4x4.TRS(bs, Quaternion.LookRotation(s, Vector3.up), Vector3.one);
                foreach (float x in new[] { -1.9f, 1.9f }) foreach (float z in new[] { -0.6f, 0.6f }) b.Box(StreetMetal, bm.MultiplyPoint3x4(new Vector3(x, 1.25f, z)), new Vector3(0.08f, 2.5f, 0.08f));
                RoundBox(b, StreetMetal, Matrix4x4.TRS(bm.MultiplyPoint3x4(new Vector3(0, 2.55f, 0)), bm.rotation, Vector3.one), new Vector3(4.1f, 0.1f, 1.5f), 0.04f, 1);
                RoundBox(b, ShelterGlass, Matrix4x4.TRS(bm.MultiplyPoint3x4(new Vector3(0, 1.4f, 0.62f)), bm.rotation, Vector3.one), new Vector3(3.7f, 2.0f, 0.03f), 0.01f, 1);
                RoundBox(b, ShelterGlass, Matrix4x4.TRS(bm.MultiplyPoint3x4(new Vector3(-1.9f, 1.4f, 0f)), bm.rotation, Vector3.one), new Vector3(0.03f, 2.0f, 1.1f), 0.01f, 1);
                RoundBox(g, SPanel, Matrix4x4.TRS(bm.MultiplyPoint3x4(new Vector3(1.9f, 1.4f, 0f)), bm.rotation, Vector3.one), new Vector3(0.12f, 1.7f, 1.1f), 0.02f, 1);
                RoundBox(b, BenchWood, Matrix4x4.TRS(bm.MultiplyPoint3x4(new Vector3(0, 0.5f, 0.35f)), bm.rotation, Vector3.one), new Vector3(2.4f, 0.06f, 0.35f), 0.02f, 1);
                Vector3 flag = bm.MultiplyPoint3x4(new Vector3(2.6f, 0f, -0.9f));
                b.Cyl(StreetMetal, flag + Vector3.up * 1.4f, Vector3.up, 0.05f, 1.4f, 8);
                RoundBox(b, WhitePaint, Matrix4x4.TRS(flag + Vector3.up * 2.6f, bm.rotation, Vector3.one), new Vector3(0.5f, 0.6f, 0.04f), 0.02f, 1);
                RoundBox(b, YellowPaint, Matrix4x4.TRS(flag + Vector3.up * 2.75f + bm.MultiplyVector(Vector3.back) * 0.025f, bm.rotation, Vector3.one), new Vector3(0.42f, 0.18f, 0.01f), 0.01f, 1);
                Text(part, "Bus Stop Sign", "BUS STOP\n<size=60%>Rosehill Court</size>", flag + Vector3.up * 2.55f + bm.MultiplyVector(Vector3.back) * 0.03f, bm.rotation, new Vector2(0.48f, 0.5f), 3f, new Color(0.1f, 0.1f, 0.12f));
                Text(part, "Bus Shelter Ad", "UnX OS\n<size=55%>a computer inside VRChat</size>", bm.MultiplyPoint3x4(new Vector3(1.83f, 1.5f, 0f)), bm.rotation * Quaternion.Euler(0, 90f, 0), new Vector2(1.0f, 1.0f), 6f, Neon * 0.9f);
                PointLight(lights, "Bus Shelter Panel", bm.MultiplyPoint3x4(new Vector3(1.4f, 1.6f, 0f)), new Color(0.95f, 0.85f, 0.95f), 4f, 0.5f);
            }

            // --- Street lamps down the road and along the riverside street, each with a baked pool of sodium light.
            int lampN = 0;
            for (int i = 2; i < cs.Count; i += 11)
            {
                Vector3 c = cs[i], s = ss[i];
                float side = (lampN % 2 == 0) ? 1f : -1f;
                StreetLamp(b, g, lights, c + s * side * (half + 0.6f) + Vector3.up * kerbH, -s * side, lampN++);
            }
            for (float x = RX0 + 10f; x < RX1; x += 24f) StreetLamp(b, g, lights, new Vector3(x, ry + kerbH, RiverStreetZ + 5.6f), Vector3.back, lampN++);

            // --- Parked cars along the road's kerbs, lights on in a couple.
            int[] carCols = { CarRed, CarBlue, CarSilver, CarSilver, CarRed, CarBlue, CarSilver };
            for (int i = 0; i < 7; i++)
            {
                int k = 6 + i * 10; if (k >= cs.Count - 1) break;
                Vector3 c = cs[k], s = ss[k], t = (cs[k + 1] - cs[k]).normalized;
                float side = i % 2 == 0 ? -1f : 1f;
                Car(b, g, c + s * side * (half - 1.15f), Quaternion.LookRotation(side > 0 ? t : -t, Vector3.up), carCols[i], i == 2 || i == 5);
            }
            for (int i = 0; i < 6; i++) Car(b, g, new Vector3(RX0 + 25f + i * 47f, ry, RiverStreetZ + (i % 2 == 0 ? 3.85f : -3.85f)), Quaternion.LookRotation(i % 2 == 0 ? Vector3.left : Vector3.right), carCols[(i + 3) % 7], i == 3);

            // --- Puddles on the road and the pavements.
            for (int i = 0; i < 40; i++)
            {
                int k = (int)(H(71, i) * (cs.Count - 1));
                Vector3 c = cs[k], s = ss[k];
                float off = (H(72, i) - 0.5f) * 2f * (half - 0.8f);   // on the road, not the pavements
                Vector3 p = c + s * off + Vector3.up * (Mathf.Abs(off) > half ? kerbH + 0.006f : 0.006f);
                Vector3 along = (cs[Mathf.Min(cs.Count - 1, k + 1)] - cs[Mathf.Max(0, k - 1)]).normalized;
                Vector3 up = Vector3.Cross(along, s).normalized; if (up.y < 0f) up = -up;   // the road's own up, tilted with the slope
                Blob(b, Puddle, Matrix4x4.TRS(p, Quaternion.FromToRotation(Vector3.up, up) * Quaternion.Euler(0f, H(73, i) * 180f, 0f), Vector3.one), new Vector3(0.4f + 0.9f * H(74, i), 0.002f, 0.3f + 0.6f * H(75, i)), d => 0.15f * Mathf.Sin(Mathf.Atan2(d.z, d.x) * 3f + i), 16, 4);
            }

            // --- Bare street trees in grilles on the pavements.
            for (int i = 0; i < 8; i++)
            {
                int k = 8 + i * 9; if (k >= cs.Count) break;
                float side = i % 2 == 0 ? 1f : -1f;
                Vector3 p = cs[k] + ss[k] * side * (half + 1.6f) + Vector3.up * kerbH;
                if (Mathf.Abs(p.z - ViaductZ) < 9f) continue;   // not under the viaduct
                Tree(b, p, 7f + 2f * H(81, i), 81 + i);
                b.Box(StreetMetal, p + Vector3.up * 0.01f, new Vector3(1.2f, 0.02f, 1.2f));
            }

            // --- The tower's foot: the entrance canopy and lit lobby, the bin store, a play park, and its name.
            float front = TowerDepth * 0.5f;
            RoundBox(b, Concrete, At(new Vector3(-6f, 3.0f, front + 1.6f)), new Vector3(5f, 0.25f, 3.2f), 0.06f, 1);
            foreach (float x in new[] { -8.3f, -3.7f }) b.Cyl(StreetMetal, new Vector3(x, 1.45f, front + 3f), Vector3.up, 0.08f, 1.45f, 10);
            RoundBox(g, SWindow, At(new Vector3(-6f, 1.4f, front + 0.06f)), new Vector3(3.2f, 2.6f, 0.06f), 0.02f, 1);
            for (int i = 0; i < 4; i++) b.Box(StreetMetal, new Vector3(-7.6f + i * 1.07f, 1.4f, front + 0.1f), new Vector3(0.07f, 2.6f, 0.06f));
            Blob(g, SWhite, At(new Vector3(-6f, 2.86f, front + 1.6f)), new Vector3(1.6f, 0.02f, 0.3f), null, 12, 4);
            PointLight(lights, "Tower Entrance", new Vector3(-6f, 2.6f, front + 2f), new Color(1f, 0.9f, 0.75f), 8f, 0.9f);
            Text(part, "Tower Name", "ROSEHILL COURT", new Vector3(-6f, 3.45f, front + 3.22f), Quaternion.Euler(0, 180f, 0), new Vector2(5f, 0.6f), 20f, Lamp);
            // Bin store: a block wall round a row of wheelie bins.
            Vector3 bin0 = new Vector3(6f, 0f, front + 5f);
            b.Box(Concrete, bin0 + new Vector3(0, 0.75f, -1.2f), new Vector3(7f, 1.5f, 0.2f), true);
            foreach (float x in new[] { -3.5f, 3.5f }) b.Box(Concrete, bin0 + new Vector3(x, 0.75f, 0f), new Vector3(0.2f, 1.5f, 2.4f), true);
            for (int i = 0; i < 6; i++) Bin(b, bin0 + new Vector3(-2.8f + i * 1.1f, 0f, -0.4f), i % 3 == 0 ? BinGreen : i % 3 == 1 ? BinBlue : BinGrey, H(91, i) > 0.6f);
            // Play park: rubber mat, swings and a slide, a low fence.
            Vector3 pp = new Vector3(25f, 0f, -13f);
            b.Box(RubberMat, pp + new Vector3(0, 0.03f, 0), new Vector3(12f, 0.06f, 8f), false);
            foreach (float x in new[] { -4f, 0f })
            {
                foreach (float sz in new[] { -1f, 1f }) { b.Beam(PlayRed, pp + new Vector3(x - 1f, 0.05f, sz * 0.9f), pp + new Vector3(x, 2.4f, sz * 0.9f * 0.2f), 0.09f); b.Beam(PlayRed, pp + new Vector3(x + 1f, 0.05f, sz * 0.9f), pp + new Vector3(x, 2.4f, sz * 0.9f * 0.2f), 0.09f); }
            }
            b.Cyl(PlayRed, pp + new Vector3(-2f, 2.4f, 0f), Vector3.right, 0.06f, 2.2f, 10);
            for (int i = 0; i < 3; i++)
            {
                float x = -3.3f + i * 1.3f;
                foreach (float sz in new[] { -0.25f, 0.25f }) b.Cyl(StreetMetal, pp + new Vector3(x, 1.7f, sz), Vector3.up, 0.008f, 0.7f, 4, false);
                RoundBox(b, Tyre, At(pp + new Vector3(x, 0.98f, 0f)), new Vector3(0.25f, 0.05f, 0.6f), 0.02f, 1);
            }
            RoundBox(b, PlayYellow, At(pp + new Vector3(3.5f, 1.0f, -1f), 0f, 0f, 0f), new Vector3(1.4f, 0.1f, 1.4f), 0.04f, 1);
            for (int i = 0; i < 4; i++) b.Cyl(PlayRed, pp + new Vector3(3.5f + (i % 2 == 0 ? -0.6f : 0.6f), 0.5f, -1f + (i < 2 ? -0.6f : 0.6f)), Vector3.up, 0.05f, 0.5f, 8);
            Surface(b, PlayYellow, Matrix4x4.identity, 4, 12, (u, v) => pp + new Vector3(4.2f + v * 2.6f, 1.0f - v * 0.95f + 0.15f * Mathf.Sin(v * Mathf.PI), -1.35f + u * 0.7f), (u, v) => Vector3.up, Vector2.one);
            for (float x = -6f; x <= 6f; x += 0.25f) foreach (float z in new[] { -4f, 4f }) b.Box(StreetMetal, pp + new Vector3(x, 0.45f, z), new Vector3(0.03f, 0.9f, 0.03f));
            foreach (float z in new[] { -4f, 4f }) b.Cyl(StreetMetal, pp + new Vector3(0, 0.88f, z), Vector3.right, 0.025f, 6f, 6);

            // --- On the deck walkway outside the flat: a doormat, plant pots and a bike against the parapet.
            float fy = FlatY, dx = FlatX1 - 0.75f;
            b.Box(BinGreen, new Vector3(dx, fy + 0.012f, front + 0.5f), new Vector3(0.8f, 0.02f, 0.5f), false);
            foreach (float x in new[] { dx - 1.1f, dx + 0.9f })
            {
                Lathe(b, Concrete, At(new Vector3(x, fy, front + 0.35f)), new[] { new Vector2(0.15f, 0f), new Vector2(0.2f, 0.35f), new Vector2(0.21f, 0.37f) }, 14, false, true);
                for (int k = 0; k < 7; k++) Blob(b, Weed, At(new Vector3(x, fy + 0.45f + 0.05f * (k % 3), front + 0.35f), k * 51f, 0f, 30f), new Vector3(0.2f, 0.02f, 0.06f), null, 8, 4);
            }
            Bike(b, new Vector3(dx - 2.3f, fy, front + 1.35f));

            Emit(part, "Street", b, StreetMats(), false, false);
            GameObject glows = Emit(part, "Street Glows", g, StreetGlows(), false, false);
            glows.GetComponent<MeshRenderer>().shadowCastingMode = ShadowCastingMode.Off;
            Done(part.gameObject, "Street Details: the winding road with kerbs, pavements, double yellows and a dashed line; the riverside street; a zebra crossing with Belisha " +
                                  "beacons; a bus stop with a lit panel; " + lampN + " street lamps with baked sodium pools; parked cars; puddles; street trees; the tower's " +
                                  "lit entrance and name (Rosehill Court), a bin store and a play park; a doormat, plants and a bike on the deck by the flat.");
        }

        static float RoadY(float z) { return BaseY(z); }

        static int ClosestIndex(List<Vector3> pts, float z)
        {
            int best = 0; float d = float.MaxValue;
            for (int i = 0; i < pts.Count; i++) { float e = Mathf.Abs(pts[i].z - z); if (e < d) { d = e; best = i; } }
            return best;
        }

        static void StreetLamp(B.Builder b, B.Builder g, Transform lights, Vector3 at, Vector3 facing, int n)
        {
            facing.y = 0f; facing.Normalize();
            Lathe(b, StreetMetal, At(at), new[] { new Vector2(0.14f, 0f), new Vector2(0.13f, 0.6f), new Vector2(0.08f, 0.7f), new Vector2(0.07f, 6.6f), new Vector2(0.05f, 7f) }, 10, true);
            var arm = new List<Vector3>();
            for (int i = 0; i <= 8; i++) { float t = i / 8f; arm.Add(at + Vector3.up * (6.8f + 0.5f * Mathf.Sin(t * Mathf.PI * 0.5f)) + facing * 1.4f * t); }
            Tube(b, StreetMetal, Matrix4x4.identity, arm, 0.05f, 6);
            Vector3 head = arm[arm.Count - 1] + facing * 0.2f;
            RoundBox(b, StreetMetal, Matrix4x4.TRS(head, Quaternion.LookRotation(facing), Vector3.one), new Vector3(0.35f, 0.12f, 0.7f), 0.05f, 2);
            RoundBox(g, SSodium, Matrix4x4.TRS(head + Vector3.down * 0.06f, Quaternion.LookRotation(facing), Vector3.one), new Vector3(0.26f, 0.03f, 0.5f), 0.012f, 1);
            PointLight(lights, "Street Lamp " + (n + 1), head + Vector3.down * 0.6f, Sodium, 12f, 1.2f);
        }

        static void Car(B.Builder b, B.Builder g, Vector3 at, Quaternion rot, int paint, bool lightsOn)
        {
            Matrix4x4 m = Matrix4x4.TRS(at, rot, Vector3.one);
            Func<Vector3, Matrix4x4> P = p => Matrix4x4.TRS(m.MultiplyPoint3x4(p), rot, Vector3.one);
            RoundBox(b, paint, P(new Vector3(0, 0.62f, 0)), new Vector3(1.78f, 0.62f, 4.2f), 0.18f, 3);
            RoundBox(b, paint, P(new Vector3(0, 1.12f, -0.2f)), new Vector3(1.56f, 0.55f, 2.2f), 0.22f, 3);
            RoundBox(b, CarGlass, P(new Vector3(0, 1.14f, -0.2f)), new Vector3(1.6f, 0.42f, 2.05f), 0.15f, 2);
            foreach (float x in new[] { -0.8f, 0.8f }) foreach (float z in new[] { -1.35f, 1.35f })
            {
                b.Cyl(Tyre, m.MultiplyPoint3x4(new Vector3(x, 0.33f, z)), rot * Vector3.right, 0.33f, 0.11f, 14);
                b.Cyl(CarSilver, m.MultiplyPoint3x4(new Vector3(x * 1.07f, 0.33f, z)), rot * Vector3.right, 0.18f, 0.02f, 10);
            }
            foreach (float x in new[] { -0.62f, 0.62f })
            {
                RoundBox(g, lightsOn ? SWhite : SDark, P(new Vector3(x, 0.72f, 2.09f)), new Vector3(0.36f, 0.14f, 0.04f), 0.03f, 1);
                RoundBox(g, SRed, P(new Vector3(x, 0.78f, -2.09f)), new Vector3(0.34f, 0.12f, 0.04f), 0.03f, 1);
            }
            b.Box(CarSilver, m.MultiplyPoint3x4(new Vector3(0, 0.45f, 2.12f)), new Vector3(0.5f, 0.12f, 0.03f));
        }

        static void Bin(B.Builder b, Vector3 at, int colour, bool lidOpen)
        {
            RoundBox(b, colour, At(at + new Vector3(0, 0.5f, 0)), new Vector3(0.6f, 1.0f, 0.72f), 0.05f, 2);
            RoundBox(b, colour, At(at + new Vector3(0, 1.04f, lidOpen ? -0.4f : 0.02f), 0f, lidOpen ? -100f : 0f), new Vector3(0.64f, 0.06f, 0.78f), 0.02f, 1);
            foreach (float x in new[] { -0.26f, 0.26f }) b.Cyl(Tyre, at + new Vector3(x, 0.1f, -0.36f), Vector3.right, 0.1f, 0.04f, 10);
        }

        static void Bike(B.Builder b, Vector3 at)
        {
            Vector3 f = Vector3.right;
            Vector3 rear = at + new Vector3(-0.5f, 0.34f, 0), front = at + new Vector3(0.52f, 0.34f, 0), crank = at + new Vector3(0f, 0.3f, 0), seat = at + new Vector3(-0.15f, 0.82f, 0), head = at + new Vector3(0.4f, 0.85f, 0);
            foreach (Vector3 w in new[] { rear, front })
            {
                var ring = new List<Vector3>();
                for (int i = 0; i <= 24; i++) { float a = i * Mathf.PI * 2f / 24f; ring.Add(w + new Vector3(Mathf.Cos(a) * 0.33f, Mathf.Sin(a) * 0.33f, 0)); }
                Tube(b, Tyre, Matrix4x4.identity, ring, 0.02f, 6);
                for (int i = 0; i < 8; i++) { float a = i * Mathf.PI / 4f; b.Beam(StreetMetal, w, w + new Vector3(Mathf.Cos(a) * 0.32f, Mathf.Sin(a) * 0.32f, 0), 0.004f); }
            }
            foreach (var seg in new[] { (rear, crank), (crank, seat), (seat, rear), (crank, head), (seat, head), (head, front) }) b.Beam(PlayRed, seg.Item1, seg.Item2, 0.03f);
            RoundBox(b, Tyre, At(seat + Vector3.up * 0.06f), new Vector3(0.24f, 0.05f, 0.1f), 0.02f, 1);
            b.Cyl(StreetMetal, head + Vector3.up * 0.12f, Vector3.forward, 0.015f, 0.25f, 6);
        }

        static void Tree(B.Builder b, Vector3 at, float height, int seed)
        {
            Branch(b, at, Vector3.up, height * 0.45f, 0.14f, 0, seed);
        }

        static void Branch(B.Builder b, Vector3 from, Vector3 dir, float len, float r, int depth, int seed)
        {
            Vector3 to = from + dir * len;
            Tube(b, Bark, Matrix4x4.identity, new[] { from, Vector3.Lerp(from, to, 0.5f) + Vector3.Cross(dir, Vector3.forward) * 0.05f * len, to }, r, depth > 2 ? 4 : 6, r * 0.65f);
            if (depth >= 4) return;
            int kids = depth == 0 ? 4 : 2;
            for (int i = 0; i < kids; i++)
            {
                float yaw = (i * 360f / kids) + 50f * H(seed + depth, i), tilt = 25f + 25f * H(seed + depth + 7, i);
                Vector3 nd = (Quaternion.AngleAxis(yaw, Vector3.up) * Quaternion.AngleAxis(tilt, Vector3.forward) * dir).normalized;
                nd = (nd + Vector3.up * 0.3f).normalized;
                Branch(b, to, nd, len * (0.62f + 0.15f * H(seed + 3, i + depth)), r * 0.6f, depth + 1, seed * 3 + i + 1);
            }
        }

        static TextMeshPro Text(Transform parent, string name, string text, Vector3 pos, Quaternion rot, Vector2 size, float fontSize, Color c)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var tmp = go.AddComponent<TextMeshPro>();
            tmp.rectTransform.localPosition = pos; tmp.rectTransform.localRotation = rot; tmp.rectTransform.sizeDelta = size;
            tmp.text = text; tmp.fontSize = fontSize; tmp.alignment = TextAlignmentOptions.Center; tmp.fontStyle = FontStyles.Bold;
            tmp.enableWordWrapping = false; tmp.color = c;
            // Fit the lettering to its board: up to fontSize, smaller if it would overflow.
            tmp.enableAutoSizing = true; tmp.fontSizeMin = 0.1f; tmp.fontSizeMax = fontSize;
            return tmp;
        }

        /// A neon sign: a dark backing board, a glowing tube round its edge and lettering, facing along `facing`.
        /// Returns the tube's object (the river reflects it).
        static GameObject NeonSign(Transform parent, string text, Vector3 centre, Vector3 facing, float w, float h, int glow, Color c)
        {
            facing.y = 0f; facing.Normalize();
            Quaternion rot = Quaternion.LookRotation(-facing, Vector3.up);   // TextMeshPro reads from its -z side
            var b = new B.Builder(1); var g = new B.Builder(1);
            Matrix4x4 m = Matrix4x4.TRS(centre, rot, Vector3.one);
            RoundBox(b, 0, m, new Vector3(w, h, 0.2f), 0.06f, 2);
            var frame = new List<Vector3>();
            float fw = w * 0.5f - 0.12f, fh = h * 0.5f - 0.12f;
            foreach (var p in new[] { new Vector3(-fw, -fh), new Vector3(fw, -fh), new Vector3(fw, fh), new Vector3(-fw, fh), new Vector3(-fw, -fh) }) frame.Add(m.MultiplyPoint3x4(p + new Vector3(0, 0, -0.13f)));
            Tube(g, 0, Matrix4x4.identity, frame, 0.04f, 6);
            var holder = new GameObject("Neon: " + text.Replace("\n", " "));
            holder.transform.SetParent(parent, false);
            Emit(holder.transform, "Board", b, new[] { B.Plain("RBI Rainy Tower Sign Board", Night * 1.4f, 0.6f, 0.3f) }, false, false);
            GameObject tube = Emit(holder.transform, "Tube", g, new[] { B.Glow("Rainy Tower Neon " + glow, c, 3f) }, false, false);
            tube.GetComponent<MeshRenderer>().shadowCastingMode = ShadowCastingMode.Off;
            Text(holder.transform, "Lettering", text, centre + facing * 0.12f, rot, new Vector2(w - 0.4f, h - 0.3f), h * 14f, Color.Lerp(c, Color.white, 0.55f));
            return tube;
        }

        // ------------------------------------------------------------------ the riverside

        [MenuItem(Menu + "Riverside", false, 33)]
        public static void Riverside()
        {
            var part = Part("Riverside").transform;
            var b = new B.Builder(StreetSubs);
            var g = new B.Builder(SGlowSubs);
            var lights = new GameObject("Riverside Lights (baked)").transform; lights.SetParent(part, false);
            const float X0 = -260f, X1 = 260f;
            float top = RiverY + 2f + 0.14f, water = RiverY;

            // The promenade on the near bank, from the riverside street's pavement to the embankment.
            float pz0 = RiverStreetZ - 7.6f;
            b.Poly4(Paving, new Vector3(X0, top, pz0), new Vector3(X1, top, pz0), new Vector3(X1, top, NearBankEdge), new Vector3(X0, top, NearBankEdge), Vector3.up);
            for (float x = X0; x < X1; x += 6f) b.Poly4(Kerb, new Vector3(x, top + 0.004f, pz0 - 0.4f), new Vector3(x + 6f, top + 0.004f, pz0 - 0.4f), new Vector3(x + 6f, top + 0.004f, pz0 - 0.9f), new Vector3(x, top + 0.004f, pz0 - 0.9f), Vector3.up);

            // The embankments: stone walls down to the water, a weed band at the waterline, copestones, mooring rings, ladders.
            foreach (var bank in new[] { (NearBankEdge, -1f), (FarBankEdge, 1f) })
            {
                float z = bank.Item1, f = bank.Item2;   // f: which way the wall faces (+z on the far bank)
                b.Poly4(Embankment, new Vector3(X0, water - 2f, z), new Vector3(X1, water - 2f, z), new Vector3(X1, top, z), new Vector3(X0, top, z), new Vector3(0, 0, f));
                b.Poly4(Weed, new Vector3(X0, water - 0.1f, z + f * 0.01f), new Vector3(X1, water - 0.1f, z + f * 0.01f), new Vector3(X1, water + 0.5f, z + f * 0.01f), new Vector3(X0, water + 0.5f, z + f * 0.01f), new Vector3(0, 0, f));
                b.Box(Cope, new Vector3(0, top + 0.12f, z - f * 0.25f), new Vector3(X1 - X0, 0.24f, 0.7f));
                for (float x = X0 + 10f; x < X1; x += 20f)
                {
                    var ring = new List<Vector3>();
                    for (int i = 0; i <= 12; i++) { float a = i * Mathf.PI * 2f / 12f; ring.Add(new Vector3(x + Mathf.Cos(a) * 0.15f, water + 1.2f + Mathf.Sin(a) * 0.15f - 0.15f, z + f * 0.05f)); }
                    Tube(b, StreetMetal, Matrix4x4.identity, ring, 0.02f, 5);
                }
                for (float x = X0 + 35f; x < X1; x += 70f)
                {
                    foreach (float s in new[] { -0.25f, 0.25f }) b.Box(StreetMetal, new Vector3(x + s, (water - 1f + top) * 0.5f, z + f * 0.12f), new Vector3(0.05f, top - water + 1f, 0.05f));
                    for (float y = water - 1f; y < top; y += 0.3f) b.Cyl(StreetMetal, new Vector3(x, y, z + f * 0.12f), Vector3.right, 0.02f, 0.25f, 5, false);
                }
            }

            // Railings along the near bank: a rounded handrail on posts with balusters.
            float rz = NearBankEdge + 0.35f, ry = top + 0.24f;
            b.Cyl(StreetMetal, new Vector3(0, ry + 1.0f, rz), Vector3.right, 0.035f, (X1 - X0) * 0.5f, 8);
            b.Cyl(StreetMetal, new Vector3(0, ry + 0.15f, rz), Vector3.right, 0.02f, (X1 - X0) * 0.5f, 6);
            for (float x = X0; x <= X1; x += 0.18f) b.Box(StreetMetal, new Vector3(x, ry + 0.57f, rz), new Vector3(0.022f, 0.86f, 0.022f));
            for (float x = X0; x <= X1; x += 2.5f) b.Box(StreetMetal, new Vector3(x, ry + 0.5f, rz), new Vector3(0.07f, 1.0f, 0.07f));

            // Promenade lamps (heritage columns with lanterns), benches and young trees.
            int n = 0;
            for (float x = X0 + 12f; x < X1; x += 18f, n++)
            {
                Vector3 p = new Vector3(x, top, NearBankEdge + 1.6f);
                Lathe(b, StreetMetal, At(p), new[] { new Vector2(0.22f, 0f), new Vector2(0.2f, 0.3f), new Vector2(0.1f, 0.5f), new Vector2(0.08f, 3.4f), new Vector2(0.12f, 3.5f), new Vector2(0.06f, 3.6f) }, 12, true);
                Lathe(b, StreetMetal, At(p + Vector3.up * 3.6f), new[] { new Vector2(0.06f, 0f), new Vector2(0.24f, 0.05f), new Vector2(0.26f, 0.1f) }, 8, true, true);
                Lathe(g, SWhite, At(p + Vector3.up * 3.7f), new[] { new Vector2(0.24f, 0f), new Vector2(0.28f, 0.45f), new Vector2(0.2f, 0.5f) }, 8, true);
                Lathe(b, StreetMetal, At(p + Vector3.up * 4.2f), new[] { new Vector2(0.3f, 0f), new Vector2(0.18f, 0.18f), new Vector2(0.02f, 0.3f) }, 8, false, true);
                if (n % 2 == 0) PointLight(lights, "Promenade Lamp " + (n + 1), p + Vector3.up * 3.8f, new Color(1f, 0.88f, 0.7f), 10f, 1f);
                if (n % 3 == 1)
                {
                    Vector3 bp = p + new Vector3(9f, 0f, 2.2f);
                    RoundBox(b, BenchWood, At(bp + Vector3.up * 0.45f), new Vector3(1.8f, 0.06f, 0.45f), 0.02f, 1);
                    RoundBox(b, BenchWood, At(bp + new Vector3(0, 0.75f, 0.22f), 0f, -12f), new Vector3(1.8f, 0.3f, 0.05f), 0.02f, 1);
                    foreach (float s in new[] { -0.8f, 0.8f }) b.Box(StreetMetal, bp + new Vector3(s, 0.35f, 0.05f), new Vector3(0.06f, 0.7f, 0.5f));
                }
                if (n % 3 == 2) Tree(b, p + new Vector3(9f, 0f, 3.8f), 6f, 300 + n);
            }

            // A footbridge across the river: a teal steel arch, hangers, a deck with glowing lights in its edge.
            float bx = 60f, dy = top + 0.3f;
            b.Box(Concrete, new Vector3(bx, dy, (NearBankEdge + FarBankEdge) * 0.5f), new Vector3(4f, 0.35f, NearBankEdge - FarBankEdge + 2f), true);
            foreach (float s in new[] { -1.9f, 1.9f })
            {
                var arch = new List<Vector3>();
                for (int i = 0; i <= 24; i++) { float t = i / 24f; arch.Add(new Vector3(bx + s, dy + 9f * Mathf.Sin(t * Mathf.PI), Mathf.Lerp(NearBankEdge, FarBankEdge, t))); }
                Tube(b, BridgeSteel, Matrix4x4.identity, arch, 0.2f, 8);
                for (int i = 2; i <= 22; i += 2) b.Cyl(StreetMetal, (arch[i] + new Vector3(arch[i].x, dy, arch[i].z)) * 0.5f, Vector3.up, 0.025f, (arch[i].y - dy) * 0.5f, 5, false);
                b.Cyl(StreetMetal, new Vector3(bx + s, dy + 1.1f, (NearBankEdge + FarBankEdge) * 0.5f), Vector3.forward, 0.03f, (NearBankEdge - FarBankEdge) * 0.5f, 6);
                for (float z = FarBankEdge; z <= NearBankEdge; z += 2f)
                {
                    b.Box(StreetMetal, new Vector3(bx + s, dy + 0.65f, z), new Vector3(0.04f, 0.9f, 0.04f));
                    b.Box(StreetMetal, new Vector3(bx + s * 0.97f, dy + 0.18f, z), new Vector3(0.1f, 0.02f, 0.3f));
                    g.Quad(STeal, new Vector3(bx + s * 0.97f, dy + 0.17f, z), new Vector3(0.04f, 0, 0), new Vector3(0, 0, 0.12f), Vector3.down);
                }
            }
            for (float z = FarBankEdge + 1f; z < NearBankEdge; z += 1f) b.Box(StreetMetal, new Vector3(bx, dy + 9f * Mathf.Sin(Mathf.InverseLerp(NearBankEdge, FarBankEdge, z) * Mathf.PI), z), new Vector3(3.8f, 0.06f, 0.06f));
            g.Quad(STeal, new Vector3(bx, dy - 0.18f, (NearBankEdge + FarBankEdge) * 0.5f), new Vector3(1.9f, 0, 0), new Vector3(0, 0, (NearBankEdge - FarBankEdge) * 0.5f), Vector3.down);
            PointLight(lights, "Footbridge Underlight", new Vector3(bx, water + 1f, (NearBankEdge + FarBankEdge) * 0.5f), Haze, 18f, 1.2f);
            var deck = new GameObject("Footbridge Deck (walkable)"); deck.transform.SetParent(part, false);
            var dc = deck.AddComponent<BoxCollider>(); dc.center = new Vector3(bx, dy, (NearBankEdge + FarBankEdge) * 0.5f); dc.size = new Vector3(4f, 0.35f, NearBankEdge - FarBankEdge + 2f);

            // Moored boats: two barges with lit cabin windows, rope lines to the rings.
            foreach (var boat in new[] { (-40f, NearBankEdge - 2.4f, 0f), (130f, FarBankEdge + 2.4f, 180f) })
            {
                Matrix4x4 m = Matrix4x4.TRS(new Vector3(boat.Item1, water, boat.Item2), Quaternion.Euler(0, 90f + boat.Item3, 0), Vector3.one);
                Func<Vector3, Matrix4x4> P = p => Matrix4x4.TRS(m.MultiplyPoint3x4(p), m.rotation, Vector3.one);
                RoundBox(b, Hull, P(new Vector3(0, 0.3f, 0)), new Vector3(2.1f, 1.0f, 18f), 0.35f, 3);
                RoundBox(b, Cabin, P(new Vector3(0, 1.15f, -1.5f)), new Vector3(1.8f, 0.9f, 11f), 0.12f, 2);
                RoundBox(b, Hull, P(new Vector3(0, 1.62f, -1.5f)), new Vector3(1.95f, 0.08f, 11.2f), 0.04f, 1);
                for (int i = 0; i < 7; i++) foreach (float s in new[] { -0.91f, 0.91f })
                    RoundBox(g, SWindow, P(new Vector3(s, 1.2f, -6.2f + i * 1.55f)), new Vector3(0.03f, 0.3f, 0.6f), 0.01f, 1);
                b.Cyl(StreetMetal, m.MultiplyPoint3x4(new Vector3(0, 1.9f, 3.6f)), Vector3.up, 0.06f, 0.3f, 8);
                PointLight(lights, "Boat Cabin", m.MultiplyPoint3x4(new Vector3(0, 2.2f, -1.5f)), new Color(1f, 0.8f, 0.55f), 6f, 0.6f);
            }

            Emit(part, "Riverside", b, StreetMats(), false, true);
            GameObject glows = Emit(part, "Riverside Glows", g, StreetGlows(), false, false);
            glows.GetComponent<MeshRenderer>().shadowCastingMode = ShadowCastingMode.Off;
            Done(part.gameObject, "Riverside: the promenade, stone embankments on both banks with weed, copestones, mooring rings and ladders, railings, " +
                                  "heritage lamps, benches and trees, a teal arch footbridge you can walk across, and two moored barges with lit cabins.");
        }

        // ------------------------------------------------------------------ the far bank

        [MenuItem(Menu + "Far Bank", false, 35)]
        public static void FarBank()
        {
            var part = Part("Far Bank").transform;
            var b = new B.Builder(StreetSubs);
            var g = new B.Builder(SGlowSubs);
            float y = RiverY + 2.14f;
            // Quay paving along the far bank.
            b.Poly4(Paving, new Vector3(-260f, y, FarBankEdge), new Vector3(260f, y, FarBankEdge), new Vector3(260f, y, FarBankEdge - 12f), new Vector3(-260f, y, FarBankEdge - 12f), Vector3.up);
            // Converted warehouses: brick, four to six storeys, facing the river; rooftop signs on a few.
            string[] signs = { "BAABUCKS", "RBI CRATE", "ETWORKS", "UNX OS" };
            Color[] cols = { Lamp, Neon, Haze, new Color(0.65f, 0.4f, 1f) };
            int s = 0;
            for (int i = 0; i < 13; i++)
            {
                float x = -204f + i * 34f;
                if (Mathf.Abs(x - 70f) < 20f) continue;   // the RBI Tower's plot
                int floors = 4 + (int)(H(101, i) * 3f);
                GameObject w = RBITowerStackerWindow.Stack(Vector3.zero, CityRules.Tenement, floors, 30f, 16f, 3.2f, 0.25f + 0.25f * H(102, i), 200 + i, false, true, i % 3 == 0, 0.7f);
                w.name = "Warehouse " + (i + 1);
                w.transform.SetParent(part, false);
                w.transform.localPosition = new Vector3(x, y - 0.2f, FarBankEdge - 22f);
                float height = CityRules.BuildingHeight(CityRules.Tenement, floors);
                if (i % 3 == 1 && s < signs.Length)
                {
                    Vector3 c = new Vector3(x, y + height + 3.2f, FarBankEdge - 16f);
                    foreach (float k in new[] { -6f, 6f }) b.Beam(StreetMetal, new Vector3(x + k, y + height, FarBankEdge - 17f), c + new Vector3(k, 1.5f, 0), 0.2f);
                    NeonSign(part, signs[s], c, Vector3.forward, 14f, 4f, 10 + s, cols[s]);
                    s++;
                }
            }
            // Two dockside cranes, their jibs over the water, red warning lights on top.
            foreach (float cx in new[] { -150f, 160f })
            {
                Vector3 bse = new Vector3(cx, y, FarBankEdge - 6f);
                for (int k = 0; k < 4; k++)
                {
                    Vector3 leg = bse + new Vector3(k % 2 == 0 ? -3f : 3f, 0, k < 2 ? -3f : 3f);
                    b.Beam(CraneSteel, leg, bse + new Vector3((k % 2 == 0 ? -1f : 1f), 26f, (k < 2 ? -1f : 1f)), 0.5f);
                }
                for (float h = 4f; h < 26f; h += 4f) foreach (var e in new[] { (new Vector3(-1, 0, -1), new Vector3(1, 0, -1)), (new Vector3(1, 0, -1), new Vector3(1, 0, 1)), (new Vector3(1, 0, 1), new Vector3(-1, 0, 1)), (new Vector3(-1, 0, 1), new Vector3(-1, 0, -1)) })
                {
                    float sc = Mathf.Lerp(3f, 1f, h / 26f);
                    b.Beam(CraneSteel, bse + e.Item1 * sc + Vector3.up * h, bse + e.Item2 * sc + Vector3.up * h, 0.22f);
                    b.Beam(CraneSteel, bse + e.Item1 * sc + Vector3.up * h, bse + e.Item2 * Mathf.Lerp(3f, 1f, (h + 4f) / 26f) + Vector3.up * (h + 4f), 0.14f);
                }
                RoundBox(b, CraneSteel, At(bse + new Vector3(0, 28f, -4f)), new Vector3(3.6f, 3.2f, 14f), 0.2f, 1);
                RoundBox(b, Cabin, At(bse + new Vector3(0, 27.5f, 4.5f)), new Vector3(2.6f, 2.2f, 2.4f), 0.15f, 1);
                RoundBox(g, SWindow, At(bse + new Vector3(0, 27.8f, 5.72f)), new Vector3(2.2f, 1.0f, 0.04f), 0.02f, 1);
                for (int k = 0; k < 2; k++)
                {
                    float sx = k == 0 ? -1.2f : 1.2f;
                    b.Beam(CraneSteel, bse + new Vector3(sx, 29.6f, 3f), bse + new Vector3(sx * 0.3f, 28.8f, 46f), 0.35f);
                    b.Beam(CraneSteel, bse + new Vector3(sx, 29.6f, -10f), bse + new Vector3(sx * 0.3f, 28.8f, -20f), 0.35f);
                }
                b.Beam(CraneSteel, bse + new Vector3(0, 36f, -2f), bse + new Vector3(0, 29f, 46f), 0.12f);
                b.Beam(CraneSteel, bse + new Vector3(0, 36f, -2f), bse + new Vector3(0, 29f, -20f), 0.12f);
                b.Beam(CraneSteel, bse + new Vector3(0, 29.6f, -2f), bse + new Vector3(0, 36f, -2f), 0.4f);
                RoundBox(b, Concrete, At(bse + new Vector3(0, 28f, -17f)), new Vector3(3f, 3f, 4f), 0.1f, 1);
                b.Cyl(StreetMetal, bse + new Vector3(0, 21f, 38f), Vector3.up, 0.02f, 7.5f, 4, false);
                b.Box(Tyre, bse + new Vector3(0, 13.3f, 38f), new Vector3(0.6f, 0.4f, 0.6f));
                foreach (var p in new[] { new Vector3(0, 36.3f, -2f), new Vector3(0, 29.3f, 46f), new Vector3(0, 29.3f, -20f) }) Blob(g, SRed, At(bse + p), Vector3.one * 0.35f, null, 10, 6);
            }
            Emit(part, "Far Bank", b, StreetMats(), false, true);
            GameObject glows = Emit(part, "Far Bank Glows", g, StreetGlows(), false, false);
            glows.GetComponent<MeshRenderer>().shadowCastingMode = ShadowCastingMode.Off;
            Done(part.gameObject, "Far Bank: quayside paving, a row of converted brick warehouses with lit windows, rooftop neon signs (" + string.Join(", ", signs) +
                                  "), and two dockside cranes with their jibs over the water and red warning lights.");
        }

        // ------------------------------------------------------------------ reflections in the river

        [MenuItem(Menu + "River Reflections", false, 36)]
        public static void RiverReflections()
        {
            var picks = new List<GameObject>();
            Transform root = Root();
            foreach (Transform t in root.GetComponentsInChildren<Transform>(true))
                if (t.name == "Tube" && t.parent != null && t.parent.name.StartsWith("Neon: ")) picks.Add(t.gameObject);
            picks.Sort((a, c) => Mathf.Abs(a.transform.position.x).CompareTo(Mathf.Abs(c.transform.position.x)));
            if (picks.Count > 6) picks.RemoveRange(6, picks.Count - 6);
            if (picks.Count == 0) { Debug.Log("[RBI Rainy Tower Flat] River Reflections: build the Neighbouring Blocks and the Far Bank first (their neon signs are what the river reflects)."); return; }
            var before = Selection.objects;
            Selection.objects = picks.ToArray();
            try { B.ReflectSelected(); }
            finally { Selection.objects = before; }
            Debug.Log("[RBI Rainy Tower Flat] The river reflects " + picks.Count + " neon signs.");
        }
    }
}
#endif
