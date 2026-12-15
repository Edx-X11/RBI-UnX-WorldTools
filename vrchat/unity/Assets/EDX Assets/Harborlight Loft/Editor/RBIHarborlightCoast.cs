// RBI Harborlight Loft: the coast, the DJ island and causeway, and the lighthouse island, by Maddie/Matta (E_DX).
// MIT licence: see LICENSE.md in the package. Ported from the scripts that built the original world (CozyHarbourLayoutIslands).
// North is world -z (out to sea), map-left is +x. Everything is generated: no models or textures from anywhere else.
#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using UdonSharpEditor;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using static RBI.Harborlight.HL;

namespace RBI.Harborlight
{
    public static partial class RBIHarborlightBuilder
    {
        // ------------------------------------------------------------ layout
        public const float ChannelX0 = -38f, ChannelX1 = -6f;                 // a clear channel north to the open sea
        public static readonly Vector2 PierHouseXZ = new Vector2(15.6f, -15.6f);
        public static readonly Vector2 LighthouseIsleC = new Vector2(44f, -58f);
        public static readonly Vector2 LighthouseXZ = new Vector2(46.8f, -60.6f);
        public const float LighthouseBaseY = 3.0f;
        public const float QuayEdgeZ = 11.38f;
        // The rooftop DJ suite's footprint on its island (the tower itself is built by DJ Tower and Rooftop).
        public static readonly Bounds DJTower = new Bounds(new Vector3(0f, 5.7f, -48f), new Vector3(18.8f, 16f, 14.8f));
        public const float DoorX = 2.6f, DoorStepZ = 1.45f, DoorStepY = 0.52f;

        public static Poly LeftHeadland()
        {
            // The harbour shore stays at least 15 m from the pavilion walkway, decks and quay steps.
            Vector2[] p = { new Vector2(56.5f, 11.38f), new Vector2(57f, 1f), new Vector2(58f, -12f), new Vector2(59.5f, -24f), new Vector2(61.5f, -36f), new Vector2(63f, -48f),
                            new Vector2(64.5f, -62f), new Vector2(63.5f, -76f), new Vector2(68f, -88f), new Vector2(80f, -97f), new Vector2(105f, -101f), new Vector2(140f, -98f),
                            new Vector2(170f, -103f), new Vector2(170f, 11.38f) };
            var s = new bool[p.Length];
            for (int i = 0; i < p.Length; i++) s[i] = i <= 11;                // 12 = the map's edge, 13 = the quay (land)
            return new Poly(p, s);
        }

        public static Poly RightHeadland()
        {
            Vector2[] p = { new Vector2(-56.5f, 11.38f), new Vector2(-57f, 2f), new Vector2(-57.5f, -9f), new Vector2(-58.5f, -19f), new Vector2(-60f, -27.5f), new Vector2(-66f, -31f),
                            new Vector2(-78f, -27f), new Vector2(-92f, -33f), new Vector2(-110f, -28f), new Vector2(-130f, -36f), new Vector2(-170f, -32f), new Vector2(-170f, 11.38f) };
            var s = new bool[p.Length];
            for (int i = 0; i < p.Length; i++) s[i] = i <= 9;
            return new Poly(p, s);
        }

        /// The northern rocky shore on the map-left (west, +x) or map-right (east, -x) side of the channel.
        public static Poly NorthShore(bool west)
        {
            var pts = new List<Vector2>();
            float xa = west ? ChannelX1 : ChannelX0, xb = west ? 170f : -170f, zN = -142f;
            pts.Add(new Vector2(xa, zN));
            int n = Mathf.CeilToInt(Mathf.Abs(xb - xa) / 7f);
            for (int i = 0; i <= n; i++)
            {
                float x = Mathf.Lerp(xa, xb, i / (float)n);
                pts.Add(new Vector2(x, -101f - 5f * Mathf.Sin(x * 0.09f) - 7f * (VN(x * 0.11f, 3.3f, 301) - 0.5f) * 2f));
            }
            pts.Add(new Vector2(xb, zN));
            var s = new bool[pts.Count];
            for (int i = 0; i < s.Length; i++) s[i] = i != pts.Count - 2;
            return new Poly(pts.ToArray(), s);
        }

        /// Land within 7 m of the quay wall slopes down to the coping instead of ending in a cliff.
        static float QuayBlend(float h, float z) { float q = QuayEdgeZ - z; return q < 7f ? Mathf.Min(h, 1.5f + q * 0.9f) : h; }

        /// The big left headland: a low rocky foreshore, then a ledged cliff with buttresses rising to a 30-38 m plateau.
        public static float LeftH(Poly poly, float x, float z)
        {
            float d = poly.SD(x, z);
            if (d < -1f) return -2.5f;
            float n = Fbm(x * 0.05f, z * 0.05f, 3, 201), n2 = Fbm(x * 0.09f, z * 0.09f, 2, 202), n3 = Fbm(x * 0.03f, z * 0.03f, 2, 203);
            float n4 = Fbm(x * 0.022f, z * 0.022f, 2, 204), n5 = Fbm(x * 0.18f, z * 0.18f, 2, 205), n6 = Fbm(x * 0.075f, z * 0.075f, 2, 206);
            float dd = d + (n - 0.5f) * 4f;
            float fore = -1.8f + 1.05f * Mathf.Min(dd, 2.5f) + Mathf.Max(0f, dd - 2.5f) * 0.22f;
            float cliffAt = 4.5f + n4 * 13f + (n6 - 0.5f) * 9f;                                  // the cliff line wanders inland with bays and spurs
            float plateau = Mathf.Lerp(7f, 36f, Smooth01((-z + 2f) / 45f)) + (n3 - 0.5f) * 12f + (n6 - 0.5f) * 6f;
            float rise = Smooth01((dd - cliffAt) / (9f + n2 * 6f));
            float h = Mathf.Lerp(fore, plateau, rise);
            h += (n5 - 0.5f) * (0.8f + 5f * rise * (1f - rise) * 4f);                           // buttresses and gullies on the face
            if (rise > 0.08f && rise < 0.97f && h > 3f)                                          // ledges: partial terracing on the face
            {
                float st = 5f + n2 * 2f, q = h / st, fq = q - Mathf.Floor(q);
                h = Mathf.Lerp(h, (Mathf.Floor(q) + Smooth01((fq - 0.55f) / 0.45f)) * st, 0.55f);
            }
            float ridge = Mathf.Abs(Fbm(x * 0.045f + 7f, z * 0.045f, 2, 207) - 0.5f);          // a few ridges across the plateau
            h += rise * Mathf.Max(0f, 0.12f - ridge) * 40f;
            return WalkwayClear(QuayBlend(h, z), x, z);
        }

        /// The right headland: 6-13 m rocky land rising towards the edge, kept low under the railway viaduct.
        public static float RightH(Poly poly, float x, float z)
        {
            float d = poly.SD(x, z);
            if (d < -1f) return -2.5f;
            float n = Fbm(x * 0.05f, z * 0.05f, 3, 211), n2 = Fbm(x * 0.1f, z * 0.1f, 2, 212);
            float dd = d + (n - 0.5f) * 4f;
            float h = -1.8f + 1.1f * Mathf.Min(dd, 2.5f) + Mathf.Max(0f, dd - 2.5f) * 0.45f;
            float cap = 6f + 7f * Smooth01((-x - 62f) / 50f) + (n2 - 0.5f) * 3f;
            h = Mathf.Min(h, cap) + (n2 - 0.5f) * 0.6f;
            if (Mathf.Abs(x - BridgeX) < 7f) h = Mathf.Min(h, 7.5f);
            return WalkwayClear(QuayBlend(h, z), x, z);
        }

        public static float NorthH(Poly poly, float x, float z, int seed)
        {
            float d = poly.SD(x, z);
            if (d < -1f) return -2.5f;
            float n = Fbm(x * 0.07f, z * 0.07f, 3, seed), n2 = Fbm(x * 0.15f, z * 0.15f, 2, seed + 1);
            float dd = d + (n - 0.5f) * 5f;
            float h = -1.8f + 1.15f * Mathf.Min(dd, 2.5f) + Mathf.Max(0f, dd - 2.5f) * 0.32f;
            return Mathf.Min(h, 4.5f + (n2 - 0.5f) * 3.5f) + (n2 - 0.5f) * 0.9f;
        }

        /// No land above the water within 16 m of the pavilion walkway, decks and quay steps (blending back in by 19 m).
        static float WalkwayClear(float h, float x, float z)
        {
            float wd = WalkwayDist(new Vector2(x, z));
            return wd < 19f ? Mathf.Min(h, Mathf.Lerp(-1.2f, h, Smooth01((wd - 16f) / 3f))) : h;
        }

        /// Distance from the pavilion walkway, decks and quay steps (x -44.2 to 44.0, z -5.8 to 11.4).
        public static float WalkwayDist(Vector2 p)
        {
            float dx = Mathf.Max(0f, Mathf.Max(-44.2f - p.x, p.x - 44.0f)), dz = Mathf.Max(0f, Mathf.Max(-5.8f - p.y, p.y - 11.4f));
            return Mathf.Sqrt(dx * dx + dz * dz);
        }

        /// Where nothing may be placed: clear water round the pier house, the pavilions, the causeway, the channel, the islands and the bridge.
        public static bool Reserved(Vector2 p, float r)
        {
            if (Vector2.Distance(p, PierHouseXZ) < 14f + r) return true;
            if (WalkwayDist(p) < 15f + r) return true;
            if (Mathf.Abs(p.x) < 6f + r && p.y > -36f) return true;
            if (p.x > ChannelX0 - r && p.x < ChannelX1 + r && p.y < -60f) return true;
            if (Vector2.Distance(p, new Vector2(0f, -48f)) < 19f + r) return true;
            if (Vector2.Distance(p, LighthouseIsleC) < 13.5f + r) return true;
            if (Mathf.Abs(p.x - BridgeX) < 12f + r && p.y < -26f) return true;
            return false;
        }

        // ------------------------------------------------------------ coastline

        [MenuItem(Menu + "Coastline", false, 24)]
        public static void Coastline()
        {
            var part = Part("Coastline").transform;
            Mats m = Materials();
            Multi foam = new Multi();
            Poly left = LeftHeadland(), right = RightHeadland(), nw = NorthShore(true), ne = NorthShore(false);
            Multi lm = new Multi();
            TerrainStats a = Terrain(lm, foam, m, new TerrainSpec { x0 = 54f, x1 = 170f, z0 = -105f, z1 = 11.38f, step = 3.0f, h = (x, z) => LeftH(left, x, z), grassThreshold = 0.36f, grassMinY = 1.2f, seed = 221 });
            GameObject gL = EmitFar(lm, part, "HL_Headland_Left");
            Multi rm = new Multi();
            Terrain(rm, foam, m, new TerrainSpec { x0 = -170f, x1 = -54f, z0 = -38f, z1 = 11.38f, step = 3.5f, h = (x, z) => RightH(right, x, z), grassThreshold = 0.38f, grassMinY = 1.2f, seed = 231 });
            GameObject gR = EmitFar(rm, part, "HL_Headland_Right");
            Multi nm = new Multi();
            Terrain(nm, foam, m, new TerrainSpec { x0 = ChannelX1 - 2f, x1 = 170f, z0 = -144f, z1 = -86f, step = 4f, h = (x, z) => NorthH(nw, x, z, 241), grassThreshold = 0.5f, grassMinY = 1.5f, seed = 241 });
            Terrain(nm, foam, m, new TerrainSpec { x0 = -170f, x1 = ChannelX0 + 2f, z0 = -144f, z1 = -86f, step = 4f, h = (x, z) => NorthH(ne, x, z, 251), grassThreshold = 0.5f, grassMinY = 1.5f, seed = 251 });
            GameObject gN = EmitFar(nm, part, "HL_NorthShore");

            // Waterline boulders (detailed shapes near the lobby, simpler ones further out), at least 15 m from the walkway.
            Multi bm = new Multi();
            MeshBuilder rb = bm.Use(m.rockTri);
            List<Proto> P = Protos();
            var rng = new System.Random(4242);
            Poly[] polys = { left, right, nw, ne };
            using (var gp = new GroundProbe(gL, gR, gN))
            {
                Func<float, float, float>[] hf = { (x, z) => LeftH(left, x, z), (x, z) => RightH(right, x, z), (x, z) => NorthH(nw, x, z, 241), (x, z) => NorthH(ne, x, z, 251) };
                for (int pi = 0; pi < polys.Length; pi++)
                    foreach (KeyValuePair<Vector2, Vector2> sp in polys[pi].ShorePoints(5.5f, pi + 7))
                    {
                        Vector2 q = sp.Key + sp.Value * (0.8f + (float)rng.NextDouble() * 1.2f);
                        if (q.y < -128f || Mathf.Abs(q.x) > 135f || q.y > 9.5f) continue;
                        if (Mathf.Abs(q.x - BridgeX) < 5f && q.y > -34f) continue;
                        Proto pr = q.magnitude < 60f ? P[rng.Next(0, 3)] : P[4 + rng.Next(0, 2)];
                        float s = 1.1f + (float)rng.NextDouble() * 1.6f;
                        if (WalkwayDist(q) < 15f + 1.6f * s) continue;
                        Quaternion rot = Quaternion.Euler((float)rng.NextDouble() * 20f - 10f, (float)rng.NextDouble() * 360f, (float)rng.NextDouble() * 20f - 10f);
                        float ground = Mathf.Max(WaterY, gp.MinFoot(q, s * 1.2f, hf[pi]));
                        AddRock(rb, pr, new Vector3(q.x, WaterY + ((float)rng.NextDouble() - 0.35f) * 0.6f, q.y), rot, new Vector3(s, s * (0.8f + (float)rng.NextDouble() * 0.5f), s), RockUV, ground);
                    }
                // Talus at the foot of the big left cliff and on its ledges.
                foreach (KeyValuePair<Vector2, Vector2> sp in left.ShorePoints(7f, 77))
                {
                    if (sp.Key.y > -18f || sp.Key.y < -100f) continue;
                    for (int k = 0; k < 2; k++)
                    {
                        Vector2 q = sp.Key + sp.Value * (5f + k * 6f + (float)rng.NextDouble() * 3f);
                        float s = 1.6f + (float)rng.NextDouble() * 2.2f;
                        float g = gp.MinFoot(q, s * 1.3f, (x, z) => LeftH(left, x, z)) - 0.3f;
                        if (g < 0.5f) continue;
                        AddRock(rb, P[4 + rng.Next(0, 2)], new Vector3(q.x, g, q.y), Quaternion.Euler((float)rng.NextDouble() * 30f - 15f, (float)rng.NextDouble() * 360f, (float)rng.NextDouble() * 30f - 15f), new Vector3(s, s * 0.7f, s * 0.9f), RockUV, g);
                    }
                }
            }
            EmitFar(bm, part, "HL_Coast_Boulders");

            // Skerries and sea stacks, each with foam round its real waterline.
            Multi sk = new Multi();
            MeshBuilder kf = foam.Use(m.foam);
            Vector2[] skerries = { new Vector2(27f, -74f), new Vector2(12f, -88f), new Vector2(-44f, -80f), new Vector2(-46f, -34f), new Vector2(49f, -26f), new Vector2(26f, -64f), new Vector2(-80f, -48f), new Vector2(40f, -92f) };
            Vector2[] stacks = { new Vector2(55.5f, -80f), new Vector2(-74f, -60f), new Vector2(-94f, -70f), new Vector2(34f, -82f) };
            float[] stackH = { 11f, 9f, 12f, 6.5f };
            Func<Vector2, float, bool> landNear = (q, gap) => left.SD(q.x, q.y) > -gap || right.SD(q.x, q.y) > -gap || nw.SD(q.x, q.y) > -gap || ne.SD(q.x, q.y) > -gap;
            foreach (Vector2 q in skerries)
            {
                if (Reserved(q, 3f) || landNear(q, 3f)) continue;
                int k = 3 + rng.Next(0, 3);
                MeshBuilder kb = sk.Use(m.rockTri);
                int st = kb.v.Count;
                for (int i = 0; i < k; i++)
                {
                    Vector2 o = q + new Vector2((float)rng.NextDouble() * 5f - 2.5f, (float)rng.NextDouble() * 5f - 2.5f);
                    float s = 1.0f + (float)rng.NextDouble() * 1.6f;
                    AddRock(kb, P[1 + rng.Next(0, 2)], new Vector3(o.x, WaterY - 0.2f + (float)rng.NextDouble() * 0.4f, o.y), Quaternion.Euler(0f, (float)rng.NextDouble() * 360f, (float)rng.NextDouble() * 14f - 7f), new Vector3(s * 1.4f, s * 0.6f, s), RockUV);
                }
                FoamAround(kf, q, kb, st, 2.5f, (int)(q.x * 7 + q.y));
            }
            for (int si = 0; si < stacks.Length; si++)
            {
                Vector2 q = stacks[si];
                if (Reserved(q, 3f) || landNear(q, 2f)) continue;
                MeshBuilder kb = sk.Use(m.rockTri);
                int st = kb.v.Count;
                SeaStack(sk, m.rockTri, m.grass, q, stackH[si], 2.4f + stackH[si] * 0.06f, 600 + si);
                FoamAround(kf, q, sk.mb, st, 3.0f, (int)(q.x * 3 + q.y));
            }
            EmitFar(sk, part, "HL_Coast_ReefsAndStacks");
            EmitFar(foam, part, "HL_Coast_Foam");
            Done(part.gameObject, "Coastline: the left headland's ledged cliff rising to a grass and heather plateau, the lower right headland, " +
                                  "the northern rocky shore either side of a channel to the open sea, " + a.tris + "+ terrain triangles, waterline boulders " +
                                  "and talus, skerries, sea stacks and foam. Clear water is kept round the walkway, the pier house, the islands, the causeway, " +
                                  "the channel and the bridge.");
        }

        // ------------------------------------------------------------ DJ island and causeway

        [MenuItem(Menu + "DJ Island and Causeway", false, 26)]
        public static void DJIslandAndCauseway()
        {
            var part = Part("DJ Island and Causeway", "DJ Island Causeway").transform;
            Mats m = Materials();
            Bounds tb = DJTower;
            Vector2 c = new Vector2(tb.center.x, tb.center.z);
            float hx = tb.extents.x, hz = tb.extents.z;
            Poly isle = Blob(c, new Vector2(hx + 7.0f, hz + 6.2f), 32, 0.08f, 401);
            float southZ = c.y + hz + 6.2f;                                     // the island's south (city-side) edge
            Rect stage = Rect.MinMaxRect(c.x - 2.6f, southZ - 2.0f, c.x + 2.6f, southZ + 1.8f);
            const float StageTop = 0.30f;
            Transform ir = Child(part, "DJ Island"), cw = Child(part, "Causeway");
            float facadeZ = tb.max.z;
            Vector2 pathA = new Vector2(c.x + DoorX - 0.9f, stage.yMin + 0.3f), pathB = new Vector2(c.x + DoorX, facadeZ + DoorStepZ);
            Func<float, float, float> H = (x, z) =>
            {
                float d = isle.SD(x, z);
                if (d < -1f) return -2.5f;
                float n = Fbm(x * 0.12f, z * 0.12f, 3, 411), n2 = Fbm(x * 0.25f, z * 0.25f, 2, 412);
                float dd = d + (n - 0.5f) * 1.8f;
                float h = -1.5f + 0.62f * Mathf.Min(dd, 5.2f) + (n2 - 0.5f) * 0.55f;
                float dx = Mathf.Max(0f, Mathf.Abs(x - c.x) - hx), dz = Mathf.Max(0f, Mathf.Abs(z - c.y) - hz), dt = Mathf.Sqrt(dx * dx + dz * dz);
                if (dt < 2.2f) h = Mathf.Max(h, Mathf.Lerp(1.9f, h, dt / 2.2f));   // a rocky plinth for the DJ suite's foot
                float sx = Mathf.Max(0f, Mathf.Max(stage.xMin - 0.8f - x, x - stage.xMax - 0.8f)), sz = Mathf.Max(0f, Mathf.Max(stage.yMin - 0.8f - z, z - stage.yMax - 0.8f));
                float ds = Mathf.Sqrt(sx * sx + sz * sz);
                if (ds < 2.5f) h = Mathf.Min(h, Mathf.Lerp(StageTop - 0.12f, h, ds / 2.5f));
                Vector2 q = new Vector2(x, z), ab = pathB - pathA;
                float tq = Mathf.Clamp01(Vector2.Dot(q - pathA, ab) / ab.sqrMagnitude), dp = Vector2.Distance(q, pathA + ab * tq);
                if (dp < 3.4f) h = Mathf.Min(h, Mathf.Lerp(0.18f, h, Smooth01((dp - 1.7f) / 1.7f)));
                float px = Mathf.Max(0f, Mathf.Abs(x - (c.x + DoorX)) - 2.0f), pz = Mathf.Max(0f, z - (facadeZ + 1.9f)), dpl = Mathf.Sqrt(px * px + pz * pz);
                if (dpl < 3.0f && z > facadeZ - 0.5f) h = Mathf.Min(h, Mathf.Lerp(0.36f, h, Smooth01((dpl - 1.0f) / 2.0f)));
                return h;
            };
            Multi land = new Multi(), foam = new Multi();
            Terrain(land, foam, m, new TerrainSpec { x0 = c.x - hx - 10f, x1 = c.x + hx + 10f, z0 = c.y - hz - 10f, z1 = c.y + hz + 10f, step = 1.4f, h = H, grassThreshold = 0.5f, grassMinY = 0.75f, seed = 421 });
            GameObject islandG = EmitFar(land, ir, "HL_DJIsland_Ground");
            Multi rk = new Multi();
            MeshBuilder rb = rk.Use(m.rockTri);
            List<Proto> P = Protos();
            var rng = new System.Random(4343);
            using (var gpi = new GroundProbe(islandG))
            {
                foreach (KeyValuePair<Vector2, Vector2> sp in isle.ShorePoints(3.0f, 431))
                {
                    Vector2 q = sp.Key + sp.Value * (0.9f + (float)rng.NextDouble() * 0.9f);
                    if (q.x > stage.xMin - 1.8f && q.x < stage.xMax + 1.8f && q.y > stage.yMin - 2.5f) continue;
                    float s = 0.7f + (float)rng.NextDouble() * 1.1f;
                    AddRock(rb, P[rng.Next(0, 3)], new Vector3(q.x, WaterY + ((float)rng.NextDouble() - 0.3f) * 0.5f, q.y), Quaternion.Euler((float)rng.NextDouble() * 24f - 12f, (float)rng.NextDouble() * 360f, (float)rng.NextDouble() * 24f - 12f), new Vector3(s, s * 0.8f, s), RockUV, Mathf.Max(WaterY, gpi.MinFoot(q, s, H)));
                }
                for (int i = 0; i < 10; i++)
                {
                    float a = i * Mathf.PI * 2f / 10f + 0.3f;
                    Vector2 dir = new Vector2(Mathf.Cos(a), Mathf.Sin(a));
                    float tx = Mathf.Abs(dir.x) > 1e-3f ? (hx + 0.4f) / Mathf.Abs(dir.x) : 1e9f, tz = Mathf.Abs(dir.y) > 1e-3f ? (hz + 0.4f) / Mathf.Abs(dir.y) : 1e9f;
                    Vector2 q = c + dir * Mathf.Min(tx, tz);
                    if (q.x > stage.xMin - 2.5f && q.x < c.x + DoorX + 3.2f && q.y > c.y) continue;
                    float s = 1.1f + (float)rng.NextDouble() * 0.8f, g = gpi.MinFoot(q, s * 1.2f, H);
                    AddRock(rb, P[rng.Next(0, 3)], new Vector3(q.x, g - 0.2f, q.y), Quaternion.Euler(0f, (float)rng.NextDouble() * 360f, 0f), new Vector3(s, s * 0.7f, s), RockUV, Mathf.Max(WaterY, g));
                }
            }
            EmitFar(rk, ir, "HL_DJIsland_Rocks");
            EmitFar(foam, ir, "HL_DJIsland_Foam");

            // The stone landing stage, with steps to the water, two bollards and a flagstone path up to the suite's front door.
            Multi st = new Multi(), stFar = new Multi();
            Bx(st.Use(m.quayStone), new Vector3(stage.xMin, StageTop - 0.10f, stage.yMin), new Vector3(stage.xMax, StageTop, stage.yMax));
            MeshBuilder gw = stFar.Use(m.rock);
            int g0 = gw.v.Count;
            Bx(gw, new Vector3(stage.xMin + 0.03f, -1.3f, stage.yMin + 0.03f), new Vector3(stage.xMax - 0.03f, StageTop - 0.10f, stage.yMax - 0.03f));
            for (int i = 0; i < 3; i++)
                Bx(gw, new Vector3(stage.xMax + 0.36f * i, -1.0f, stage.yMax - 1.5f), new Vector3(stage.xMax + 0.36f * (i + 1), StageTop - 0.10f - (i + 1) * 0.13f, stage.yMax - 0.4f));
            MapUV(gw, g0, GraniteUV);
            Vector2 pd = pathB - pathA;
            int nps = Mathf.Max(2, Mathf.CeilToInt(pd.magnitude / 0.75f));
            MeshBuilder ps = st.Use(m.quayStone);
            for (int i = 0; i < nps; i++)
            {
                Vector2 pc = pathA + pd * ((i + 0.5f) / nps);
                float yy = Mathf.Lerp(StageTop - 0.02f, DoorStepY - 0.17f, (i + 0.5f) / nps), w = 1.15f + 0.15f * VN(i * 1.7f, 2f, 9);
                int ii = i;
                ps.Push(Matrix4x4.TRS(new Vector3(pc.x, yy - 0.05f, pc.y), Quaternion.LookRotation(new Vector3(pd.x, 0f, pd.y)) * Quaternion.Euler(0f, (VN(ii * 2.3f, 5f, 3) - 0.5f) * 10f, 0f), Vector3.one), () => ps.Box(Vector3.zero, new Vector3(w, 0.1f, pd.magnitude / nps - 0.06f)));
            }
            MeshBuilder ib = st.Use(m.castIron);
            foreach (float bx in new[] { stage.xMin + 0.35f, stage.xMax - 0.35f })
                ib.Push(Matrix4x4.Translate(new Vector3(bx, StageTop, stage.yMax - 0.35f)), () => { ib.Cylinder(0.12f, 0.10f, 0f, 0.45f, 10); ib.Sphere(new Vector3(0f, 0.47f, 0f), 0.13f, 10); });
            GameObject stageTop = EmitNear(st, cw, "HL_LandingStage_Top", true);
            if (stageTop != null) stageTop.AddComponent<MeshCollider>().sharedMesh = stageTop.GetComponent<MeshFilter>().sharedMesh;
            EmitFar(stFar, cw, "HL_LandingStage_Granite");
            Multi gr = new Multi();
            float gapX0 = Mathf.Clamp(pathA.x - 0.75f, stage.xMin + 0.3f, stage.xMax - 1.6f), gapX1 = gapX0 + 1.5f;
            RopeRail(gr, m, new List<Vector3> { new Vector3(stage.xMin + 1.3f, StageTop, stage.yMax - 0.05f), new Vector3(stage.xMin + 0.05f, StageTop, stage.yMax - 0.05f),
                                                new Vector3(stage.xMin + 0.05f, StageTop, stage.yMin + 0.05f), new Vector3(gapX0, StageTop, stage.yMin + 0.05f) });
            RopeRail(gr, m, new List<Vector3> { new Vector3(gapX1, StageTop, stage.yMin + 0.05f), new Vector3(stage.xMax - 0.05f, StageTop, stage.yMin + 0.05f),
                                                new Vector3(stage.xMax - 0.05f, StageTop, stage.yMax - 0.05f), new Vector3(stage.xMax - 1.3f, StageTop, stage.yMax - 0.05f) });
            EmitNear(gr, cw, "HL_LandingStage_Rail", false);
            // The causeway to the lobby's slate deck.
            float zL = Pavilions[0].y - Pavilions[0].w - PierLip;
            Causeway(cw, m, new Vector3(c.x, StageTop, stage.yMax), new Vector3(0f, DeckTop, zL));
            Done(part.gameObject, "DJ Island and Causeway: the island for the rooftop DJ suite with its rocky plinth, shingle, grass and edge rocks, " +
                                  "a stone landing stage with a rope rail and a flagstone path to the suite's front door, and a timber causeway on pile " +
                                  "bents with rope rails and four small lanterns, from the lobby deck. The landing stage and the causeway deck are walkable.");
        }

        /// Iron posts with two sagging rope rails along a polyline (posts about every 2.2 m).
        static void RopeRail(Multi gr, Mats m, List<Vector3> pts, float spacing = 2.2f, float r0 = 0.55f, float r1 = 0.92f)
        {
            var posts = new List<Vector3>();
            for (int i = 0; i + 1 < pts.Count; i++)
            {
                float len = Vector3.Distance(pts[i], pts[i + 1]);
                int n = Mathf.Max(1, Mathf.CeilToInt(len / spacing));
                for (int k = 0; k < n; k++) posts.Add(Vector3.Lerp(pts[i], pts[i + 1], k / (float)n));
            }
            posts.Add(pts[pts.Count - 1]);
            MeshBuilder ib = gr.Use(m.castIron);
            foreach (Vector3 p in posts) ib.Push(Matrix4x4.Translate(p), () => { ib.Cylinder(0.045f, 0.04f, 0f, 1.0f, 6); ib.Box(new Vector3(0f, 1.02f, 0f), new Vector3(0.1f, 0.04f, 0.1f)); });
            MeshBuilder rp = gr.Use(m.rope);
            for (int i = 0; i + 1 < posts.Count; i++)
                foreach (float y in new[] { r0, r1 })
                {
                    Vector3 a = posts[i] + Vector3.up * y, b = posts[i + 1] + Vector3.up * y, mid = (a + b) * 0.5f + Vector3.down * 0.06f;
                    Bar(rp, a, mid, 0.035f); Bar(rp, mid, b, 0.035f);
                }
        }

        /// A timber causeway on pile bents every 2.5 m, with rope rails on both sides and four small lanterns.
        static void Causeway(Transform cw, Mats m, Vector3 a, Vector3 b)
        {
            const float HalfW = 1.0f;
            float L = b.z - a.z;
            if (L < 2f) return;
            Func<float, float> Y = z => Mathf.Lerp(a.y, b.y, (z - a.z) / L);
            Multi dk = new Multi(), pr = new Multi(), rl = new Multi(), lp = new Multi();
            int nb = Mathf.Max(2, Mathf.RoundToInt(L / 2.5f));
            var bz = new List<float>();
            for (int i = 0; i <= nb; i++) bz.Add(a.z + L * i / nb);
            MeshBuilder pl = pr.Use(m.pile);
            foreach (float z in bz)
            {
                float under = Y(z) - 0.21f - 0.16f, zz = Mathf.Clamp(z, a.z + 0.15f, b.z - 0.15f);
                foreach (float x in new[] { -0.82f, 0.82f })
                {
                    Vector3 bp = new Vector3(x, WaterY - 1.0f, zz);
                    float hh = under - bp.y;
                    pl.Push(Matrix4x4.Translate(bp), () => pl.Cylinder(0.13f, 0.12f, 0f, hh, 8, false));
                }
                Bx(pl, new Vector3(-1.02f, under - 0.18f, zz - 0.11f), new Vector3(1.02f, under, zz + 0.11f));
                Bar(pl, new Vector3(-0.82f, WaterY + 0.05f, zz), new Vector3(0.82f, under - 0.2f, zz), 0.07f);
                Bar(pl, new Vector3(0.82f, WaterY + 0.05f, zz), new Vector3(-0.82f, under - 0.2f, zz), 0.07f);
            }
            MeshBuilder tbd = dk.Use(m.deck), be = pr.Use(m.pile);
            for (int i = 0; i + 1 < bz.Count; i++)
            {
                float z0 = bz[i] + 0.004f, z1 = bz[i + 1] - 0.004f;
                Vector3 A = new Vector3(0f, Y(z0), z0), B = new Vector3(0f, Y(z1), z1);
                for (int k = 0; k < 7; k++)
                {
                    float x0 = -HalfW + k * (2f * HalfW / 7f) + 0.007f, x1 = -HalfW + (k + 1) * (2f * HalfW / 7f) - 0.007f;
                    Slab(tbd, A + new Vector3((x0 + x1) * 0.5f, -0.025f, 0f), B + new Vector3((x0 + x1) * 0.5f, -0.025f, 0f), x1 - x0, 0.05f);
                }
                foreach (float x in new[] { -0.75f, 0.75f }) Slab(be, A + new Vector3(x, -0.13f, 0f), B + new Vector3(x, -0.13f, 0f), 0.14f, 0.16f);
            }
            GameObject deck = EmitNear(dk, cw, "HL_Causeway_Deck", true);
            if (deck != null) deck.AddComponent<MeshCollider>().sharedMesh = deck.GetComponent<MeshFilter>().sharedMesh;
            EmitNear(pr, cw, "HL_Causeway_PileBents", false);
            foreach (float s in new[] { -1f, 1f })
            {
                var line = new List<Vector3>();
                foreach (float z in bz) line.Add(new Vector3(s * (HalfW - 0.06f), Y(z), Mathf.Clamp(z, a.z + 0.1f, b.z - 0.1f)));
                RopeRail(rl, m, line, 99f, 0.5f, 0.95f);
            }
            int[] lanternAt = { Mathf.RoundToInt(nb * 0.2f), Mathf.RoundToInt(nb * 0.4f), Mathf.RoundToInt(nb * 0.6f), Mathf.RoundToInt(nb * 0.8f) };
            for (int i = 0; i < lanternAt.Length; i++)
            {
                float z = bz[lanternAt[i]], s = i % 2 == 0 ? -1f : 1f;
                SmallLantern(lp, m, new Vector3(s * (HalfW - 0.06f), Y(z) + 1.04f, z));
            }
            EmitNear(rl, cw, "HL_Causeway_Rails", false);
            EmitGlow(lp, cw, "HL_Causeway_Lanterns");
        }

        /// A small post-top lantern: iron base and cap, four corner bars, a warm glowing core.
        public static void SmallLantern(Multi lp, Mats m, Vector3 b)
        {
            MeshBuilder ir = lp.Use(m.castIron);
            ir.Box(b + new Vector3(0f, 0.02f, 0f), new Vector3(0.16f, 0.04f, 0.16f));
            ir.Box(b + new Vector3(0f, 0.27f, 0f), new Vector3(0.18f, 0.04f, 0.18f));
            ir.Push(Matrix4x4.Translate(b + new Vector3(0f, 0.29f, 0f)), () => ir.Cylinder(0.09f, 0.01f, 0f, 0.07f, 4));
            foreach (float x in new[] { -0.065f, 0.065f }) foreach (float z in new[] { -0.065f, 0.065f }) ir.Box(b + new Vector3(x, 0.145f, z), new Vector3(0.015f, 0.21f, 0.015f));
            lp.Use(m.glow).Box(b + new Vector3(0f, 0.145f, 0f), new Vector3(0.10f, 0.19f, 0.10f));
        }

        // ------------------------------------------------------------ lighthouse island

        [MenuItem(Menu + "Lighthouse Island", false, 25)]
        public static void Lighthouse()
        {
            var part = Part("Lighthouse Island", "Lighthouse").transform;
            Mats m = Materials();
            Poly isle = Blob(LighthouseIsleC, new Vector2(11f, 10f), 26, 0.08f, 501);
            Vector2 plat = new Vector2(44.4f, -58.4f);
            Func<float, float, float> H = (x, z) =>
            {
                float d = isle.SD(x, z);
                if (d < -1f) return -2.5f;
                float n = Fbm(x * 0.13f, z * 0.13f, 3, 511), n2 = Fbm(x * 0.3f, z * 0.3f, 2, 512);
                float h = -1.6f + 1.05f * Mathf.Min(d + (n - 0.5f) * 1.8f, 4.4f) + (n2 - 0.5f) * 0.6f;
                float dp = Vector2.Distance(new Vector2(x, z), plat);
                return Mathf.Lerp(LighthouseBaseY + (n2 - 0.5f) * 0.12f, h, Smooth01((dp - 7.0f) / 1.8f));
            };
            Multi land = new Multi(), foam = new Multi();
            Terrain(land, foam, m, new TerrainSpec { x0 = LighthouseIsleC.x - 13f, x1 = LighthouseIsleC.x + 13f, z0 = LighthouseIsleC.y - 12f, z1 = LighthouseIsleC.y + 12f, step = 1.5f, h = H, grassThreshold = 0.34f, grassMinY = 1.4f, seed = 521 });
            GameObject lhG = EmitFar(land, part, "HL_LighthouseIsland_Ground");
            Multi rk = new Multi();
            MeshBuilder rb = rk.Use(m.rockTri);
            List<Proto> P = Protos();
            var rng = new System.Random(5151);
            using (var gpi = new GroundProbe(lhG))
                foreach (KeyValuePair<Vector2, Vector2> sp in isle.ShorePoints(3.4f, 531))
                {
                    Vector2 q = sp.Key + sp.Value * (0.9f + (float)rng.NextDouble());
                    float s = 0.9f + (float)rng.NextDouble() * 1.3f;
                    AddRock(rb, P[rng.Next(0, 3)], new Vector3(q.x, WaterY + ((float)rng.NextDouble() - 0.3f) * 0.6f, q.y), Quaternion.Euler((float)rng.NextDouble() * 20f - 10f, (float)rng.NextDouble() * 360f, 0f), new Vector3(s, s * 0.85f, s), RockUV, Mathf.Max(WaterY, gpi.MinFoot(q, s, H)));
                }
            EmitFar(rk, part, "HL_LighthouseIsland_Rocks");
            EmitFar(foam, part, "HL_LighthouseIsland_Foam");

            // The lighthouse: white with two red bands, a corbelled black gallery and railing, a glazed lantern and a domed cap.
            Vector3 T = new Vector3(LighthouseXZ.x, LighthouseBaseY, LighthouseXZ.y);
            Multi lh = new Multi(), glow = new Multi();
            MeshBuilder b = lh.Use(m.light);
            float y0 = T.y;
            Func<float, float> R = y => Mathf.Lerp(2.3f, 1.65f, Mathf.Clamp01((y - (y0 + 0.4f)) / 16.6f));
            int s0 = b.v.Count;
            b.Push(Matrix4x4.Translate(T), () => b.Cylinder(3.0f, 3.0f, -0.6f, 0.4f, 8));
            Paint(b, s0, Cell(LWhite));
            float[] bands = { 0.4f, 6.0f, 8.0f, 12.0f, 14.0f, 17.0f };
            for (int i = 0; i + 1 < bands.Length; i++)
            {
                int st = b.v.Count;
                float ya = y0 + bands[i], yb = y0 + bands[i + 1];
                b.Push(Matrix4x4.Translate(new Vector3(T.x, 0f, T.z)), () => b.Lathe(new[] { new Vector2(R(ya), ya), new Vector2(R(yb), yb) }, 18));
                Paint(b, st, Cell(i % 2 == 1 ? LRed : LWhite));
            }
            float yg = y0 + 17f;
            int s1 = b.v.Count;
            b.Push(Matrix4x4.Translate(new Vector3(T.x, 0f, T.z)), () =>
            {
                b.Lathe(new[] { new Vector2(R(yg), yg), new Vector2(2.45f, yg + 0.45f) }, 18);
                b.Cylinder(2.45f, 2.45f, yg + 0.45f, yg + 0.62f, 18);
                b.Cylinder(1.38f, 1.38f, yg + 0.62f, yg + 1.20f, 14);
                b.Cylinder(1.40f, 1.40f, yg + 3.05f, yg + 3.15f, 14);
                b.Lathe(new[] { new Vector2(1.55f, yg + 3.15f), new Vector2(1.35f, yg + 3.55f), new Vector2(0.9f, yg + 3.95f), new Vector2(0.3f, yg + 4.2f), new Vector2(0f, yg + 4.25f) }, 14);
                b.Sphere(new Vector3(0f, yg + 4.45f, 0f), 0.22f, 8);
            });
            Rod(b, new Vector3(T.x, yg + 4.6f, T.z), new Vector3(T.x, yg + 5.2f, T.z), 0.03f, 6);
            for (int i = 0; i < 10; i++)
            {
                float a0 = i * Mathf.PI * 2f / 10f, a1 = (i + 1) * Mathf.PI * 2f / 10f;
                Vector3 p0 = T + new Vector3(Mathf.Cos(a0) * 2.35f, 0f, Mathf.Sin(a0) * 2.35f), p1 = T + new Vector3(Mathf.Cos(a1) * 2.35f, 0f, Mathf.Sin(a1) * 2.35f);
                Bar(b, new Vector3(p0.x, yg + 0.62f, p0.z), new Vector3(p0.x, yg + 1.62f, p0.z), 0.05f);
                Bar(b, new Vector3(p0.x, yg + 1.62f, p0.z), new Vector3(p1.x, yg + 1.62f, p1.z), 0.05f);
            }
            for (int i = 0; i < 8; i++)
            {
                float a0 = i * Mathf.PI * 2f / 8f + 0.2f;
                Vector3 p = T + new Vector3(Mathf.Cos(a0) * 1.33f, 0f, Mathf.Sin(a0) * 1.33f);
                Bar(b, new Vector3(p.x, yg + 1.2f, p.z), new Vector3(p.x, yg + 3.05f, p.z), 0.06f);
            }
            Paint(b, s1, Cell(LBlack));
            Vector3 toC = new Vector3(-0.62f, 0f, 0.78f);
            int s2 = b.v.Count;
            b.Push(Matrix4x4.TRS(T + toC * (R(y0 + 1.4f) + 0.02f) + Vector3.up * 1.4f, Quaternion.LookRotation(toC), Vector3.one), () => b.Box(Vector3.zero, new Vector3(0.95f, 2.0f, 0.12f)));
            Paint(b, s2, Cell(LDoor));
            foreach (float wy in new[] { 5.0f, 9.8f, 15.2f })
            {
                Vector3 wd = Quaternion.Euler(0f, wy * 25f, 0f) * toC;
                int s3 = b.v.Count;
                b.Push(Matrix4x4.TRS(T + wd * (R(y0 + wy) + 0.01f) + Vector3.up * wy, Quaternion.LookRotation(wd), Vector3.one), () => b.Box(Vector3.zero, new Vector3(0.38f, 0.62f, 0.08f)));
                Paint(b, s3, Cell(wy > 14f ? LWindowGlow : LBlack));
            }
            MeshBuilder gl = glow.Use(m.light);
            int s4 = gl.v.Count;
            gl.Push(Matrix4x4.Translate(new Vector3(T.x, 0f, T.z)), () => gl.Cylinder(1.3f, 1.3f, yg + 1.2f, yg + 3.05f, 14, false));
            gl.Push(Matrix4x4.Translate(new Vector3(T.x, yg + 2.1f, T.z)), () => gl.Cylinder(0.32f, 0.32f, -0.35f, 0.35f, 10));
            Paint(gl, s4, Cell(LLampGlass));
            Cottage(lh, m, new Vector3(41.6f, LighthouseBaseY, -55.9f), 32f);
            EmitFar(lh, part, "HL_Lighthouse_TowerAndCottage");
            GameObject gg = EmitGlow(glow, part, "HL_Lighthouse_LampRoom");
            if (gg != null) { var grr = gg.GetComponent<MeshRenderer>(); grr.lightProbeUsage = LightProbeUsage.Off; grr.reflectionProbeUsage = ReflectionProbeUsage.Off; }

            // Two opposed soft beams, turning once every 10 s on the server clock (everyone sees the same sweep).
            Vector3 lampC = new Vector3(T.x, yg + 2.1f, T.z);
            var pivot = new GameObject("Lighthouse_BeamPivot");
            pivot.transform.SetParent(part, false);
            pivot.transform.position = lampC;
            var bm = new MeshBuilder();
            foreach (float dir in new[] { 1f, -1f })
            {
                const int seg = 12; const float r0 = 0.30f, r1 = 3.4f, len = 34f;
                int st = bm.v.Count;
                for (int i = 0; i <= seg; i++)
                {
                    float ang = i * Mathf.PI * 2f / seg;
                    Vector3 ring = new Vector3(Mathf.Cos(ang), Mathf.Sin(ang) * 0.75f, 0f);
                    bm.Vert(ring * r0 + new Vector3(0f, 0f, dir * 0.4f), ring, new Vector2(i / (float)seg, 0f));
                    bm.Vert(ring * r1 + new Vector3(0f, -0.9f, dir * len), ring, new Vector2(i / (float)seg, 1f));
                }
                for (int i = 0; i < seg; i++) { int q = st + i * 2; bm.Quad(q, q + 2, q + 3, q + 1); }
            }
            pivot.AddComponent<MeshFilter>().sharedMesh = SaveMesh(bm.Build("HL_Lighthouse_Beam"), "HL_Lighthouse_Beam");
            var br = pivot.AddComponent<MeshRenderer>();
            br.sharedMaterial = m.beam; br.shadowCastingMode = ShadowCastingMode.Off; br.receiveShadows = false;
            br.lightProbeUsage = LightProbeUsage.Off; br.reflectionProbeUsage = ReflectionProbeUsage.Off;
            var turn = part.gameObject.AddUdonSharpComponent<RBILighthouse>();
            turn.beams = pivot.transform;
            turn.secondsPerTurn = 10f;
            EditorUtility.SetDirty(turn);
            Done(part.gameObject, "Lighthouse Island: a rocky island with a flat top at y 3, edge rocks and foam; a Scottish-style lighthouse, white " +
                                  "with two red bands, a black gallery and lantern with a warm lamp, the keeper's cottage, and two soft beams turning once " +
                                  "every 10 s on the server clock.");
        }

        /// The keeper's cottage: white single storey, slate gable roof, two chimneys with pots, a door and warm windows.
        static void Cottage(Multi lh, Mats m, Vector3 at, float yaw)
        {
            MeshBuilder b = lh.Use(m.light);
            const float L = 7.0f, W = 4.4f, Hw = 2.7f, pitch = 36f;
            float ridge = Hw + (W * 0.5f) * Mathf.Tan(pitch * Mathf.Deg2Rad);
            b.Push(Matrix4x4.TRS(at, Quaternion.Euler(0f, yaw, 0f), Vector3.one), () =>
            {
                int s = b.v.Count;
                b.Box(new Vector3(0f, (Hw - 1.2f) * 0.5f, 0f), new Vector3(L, Hw + 1.2f, W));
                foreach (float sx in new[] { -1f, 1f })
                {
                    int a = b.Vert(new Vector3(sx * L * 0.5f, Hw, -W * 0.5f), new Vector3(sx, 0, 0), Vector2.zero);
                    int c = b.Vert(new Vector3(sx * L * 0.5f, Hw, W * 0.5f), new Vector3(sx, 0, 0), Vector2.zero);
                    int d = b.Vert(new Vector3(sx * L * 0.5f, ridge, 0f), new Vector3(sx, 0, 0), Vector2.zero);
                    b.Tri(a, c, d);
                }
                foreach (float sx in new[] { -1f, 1f }) b.Box(new Vector3(sx * (L * 0.5f - 0.3f), ridge + 0.25f, 0f), new Vector3(0.55f, 1.3f, 0.8f));
                Paint(b, s, Cell(LWhite));
                s = b.v.Count;
                foreach (float sz in new[] { -1f, 1f })
                {
                    float run = W * 0.5f + 0.3f, slope = run / Mathf.Cos(pitch * Mathf.Deg2Rad);
                    Vector3 mid = new Vector3(0f, ridge - (run * 0.5f) * Mathf.Tan(pitch * Mathf.Deg2Rad) + 0.06f, sz * run * 0.5f);
                    b.Push(Matrix4x4.TRS(mid, Quaternion.Euler(sz * pitch, 0f, 0f), Vector3.one), () => b.Box(Vector3.zero, new Vector3(L + 0.4f, 0.1f, slope)));
                }
                Paint(b, s, Cell(LSlate));
                s = b.v.Count;
                foreach (float sx in new[] { -1f, 1f })
                    foreach (float px in new[] { -0.13f, 0.13f })
                        b.Push(Matrix4x4.Translate(new Vector3(sx * (L * 0.5f - 0.3f) + px, ridge + 0.9f, 0f)), () => b.Cylinder(0.08f, 0.07f, 0f, 0.3f, 6));
                Paint(b, s, Cell(LChimney));
                s = b.v.Count;
                b.Box(new Vector3(0.6f, 1.0f, W * 0.5f + 0.03f), new Vector3(0.95f, 2.0f, 0.06f));
                Paint(b, s, Cell(LDoor));
                s = b.v.Count;
                foreach (float wx in new[] { -2.2f, -0.9f, 2.1f }) b.Box(new Vector3(wx, 1.45f, W * 0.5f + 0.03f), new Vector3(0.8f, 1.0f, 0.06f));
                foreach (float wx in new[] { -1.6f, 1.6f }) b.Box(new Vector3(wx, 1.45f, -W * 0.5f - 0.03f), new Vector3(0.8f, 1.0f, 0.06f));
                Paint(b, s, Cell(LWindowGlow));
            });
        }
    }
}
#endif
