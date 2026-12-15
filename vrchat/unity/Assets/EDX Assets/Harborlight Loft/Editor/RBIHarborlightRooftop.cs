// RBI Harborlight Loft: the DJ tower and its rooftop terrace, by Maddie/Matta (E_DX). MIT licence: see LICENSE.md in the package.
// Ported from the original world's rooftop builder (CozyRooftopDJBuilder): the dark tower on the DJ island with a scatter of warm
// windows, and on its roof (y 14) a covered pavilion of timber and charcoal steel (cedar slat ceiling, warm cove strips, glass
// windbreaks, battened back wall) two steps above an open terrace with frameless glass balustrades and a warm handrail glow.
// The booth, the cinema wall, the bar and the lounges come with the interiors; nothing here needs AudioLink or a video player.
#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using static RBI.Harborlight.HL;

namespace RBI.Harborlight
{
    public static partial class RBIHarborlightBuilder
    {
        public static readonly Vector3 RooftopAt = new Vector3(0f, 14f, -48f);
        const float RTHalfW = 10f, RTHalfD = 8f, RTPavFloor = 0.30f, RTPavFront = -1.3f, RTLandFront = -0.65f, RTBackWall = -7.8f, RTRoof = 3.6f;

        sealed class RoofMats { public Material deck, pavFloor, cedar, charcoal, roof, cove, glass, cladding, facade, winWarm, winAmber, steel, accent; }

        static RoofMats RooftopMaterials()
        {
            LoftMats lm = LoftMaterials();
            Texture2D walnut = WalnutSiding("Tex_Harbour_WalnutSiding");
            var m = new RoofMats
            {
                deck = TexMat("Mat_Rooftop_Decking", walnut, 1f / 1.2f, 1f / 1.2f, 0.25f),
                pavFloor = TexMat("Mat_Rooftop_PavilionFloor", walnut, 1f, 1f, 0.32f),
                cedar = TexMat("Mat_Rooftop_CedarSlats", walnut, 1.25f, 1.25f, 0.25f),
                cladding = TexMat("Mat_Rooftop_TimberCladding", walnut, 1f / 1.2f, 1f / 1.2f, 0.3f),
                charcoal = Std("Mat_Rooftop_SteelCharcoal", new Color(0.075f, 0.075f, 0.08f), 0.35f, 0.7f, null),
                roof = Std("Mat_Rooftop_RoofMembrane", new Color(0.12f, 0.12f, 0.13f), 0.15f, 0f, null),
                cove = Std("Mat_Rooftop_Cove2600K", new Color(1f, 0.8f, 0.55f), 0.4f, 0f, null),
                facade = Std("Mat_Rooftop_TowerFacade", new Color(0.14f, 0.14f, 0.16f), 0.15f, 0f, null),
                winWarm = Std("Mat_Rooftop_WindowWarm2700K", new Color(0.1f, 0.08f, 0.05f), 0.8f, 0f, null),
                winAmber = Std("Mat_Rooftop_WindowAmber3200K", new Color(0.1f, 0.08f, 0.06f), 0.8f, 0f, null),
                steel = Std("Mat_Rooftop_BrushedSteel", new Color(0.78f, 0.78f, 0.8f), 0.72f, 1f, null),
                accent = Std("Mat_Rooftop_StageAccent2600K", new Color(1f, 0.72f, 0.45f), 0.4f, 0f, null),
                glass = lm.glass,
            };
            m.deck.color = new Color(0.62f, 0.50f, 0.42f);
            m.pavFloor.color = new Color(0.85f, 0.70f, 0.58f);
            m.cedar.color = new Color(1f, 0.86f, 0.72f);
            m.cladding.color = new Color(0.52f, 0.42f, 0.36f);
            Emissive(m.cove, new Color(2.2f, 1.55f, 0.95f), null);
            Emissive(m.winWarm, new Color(1.4f, 1.0f, 0.62f), null);
            Emissive(m.winAmber, new Color(1.1f, 0.78f, 0.45f), null);
            Emissive(m.accent, new Color(2.0f, 1.3f, 0.72f), null);
            return m;
        }

        static void AddBox(GameObject go, Vector3 center, Vector3 size)
        {
            var b = go.AddComponent<BoxCollider>();
            b.center = center; b.size = size;
        }

        [MenuItem(Menu + "DJ Tower and Rooftop", false, 34)]
        public static void Rooftop()
        {
            var part = Part("DJ Tower and Rooftop").transform;
            part.position = RooftopAt;
            RoofMats m = RooftopMaterials();
            RTTower(part, m);
            RTPavilion(part, m);
            RTBalustrade(part, m);
            Done(part.gameObject, "DJ Tower and Rooftop: the tower on the DJ island with warm windows on every side, and on its roof (y 14) " +
                                  "the covered pavilion (cedar slat ceiling, charcoal steel, warm cove strips, glass windbreaks) two steps above an " +
                                  "open terrace with glass balustrades. The floors, walls and balustrades have colliders. The booth, cinema wall, bar " +
                                  "and lounges come with the interiors; add a way up (a door teleport, say) when you furnish it.");
        }

        /// The tower the rooftop sits on (18.8 x 16 x 14.8 m, as in the original), with lit windows on all four faces.
        static void RTTower(Transform root, RoofMats m)
        {
            var t = new Multi();
            float h = RooftopAt.y + 2f, hx = RTHalfW - 0.6f, hz = RTHalfD - 0.6f;
            Bx(t.Use(m.facade), new Vector3(-hx, -0.3f - h, -hz), new Vector3(hx, -0.3f, hz));
            // A charcoal band under the deck edge, and floor lines every 3 m.
            Bx(t.Use(m.charcoal), new Vector3(-hx - 0.05f, -0.75f, -hz - 0.05f), new Vector3(hx + 0.05f, -0.3f, hz + 0.05f));
            for (float y = -3.4f; y > -h + 1f; y -= 3f)
                Bx(t.Use(m.charcoal), new Vector3(-hx - 0.02f, y - 0.06f, -hz - 0.02f), new Vector3(hx + 0.02f, y + 0.06f, hz + 0.02f));
            var rng = new System.Random(911);
            for (float y = -2.6f; y > -h + 2.5f; y -= 3.0f)
            {
                for (float x = -hx + 1.0f; x < hx - 0.8f; x += 2.2f)
                    foreach (float s in new[] { -1f, 1f })
                    {
                        if (rng.NextDouble() >= 0.4) continue;
                        Material w = rng.NextDouble() < 0.6 ? m.winWarm : m.winAmber;
                        Bx(t.Use(w), new Vector3(x - 0.5f, y - 0.7f, s * hz), new Vector3(x + 0.5f, y + 0.7f, s * (hz + 0.02f)));
                    }
                for (float z = -hz + 1.0f; z < hz - 0.8f; z += 2.2f)
                    foreach (float s in new[] { -1f, 1f })
                    {
                        if (rng.NextDouble() >= 0.4) continue;
                        Material w = rng.NextDouble() < 0.6 ? m.winWarm : m.winAmber;
                        Bx(t.Use(w), new Vector3(s * hx, y - 0.7f, z - 0.5f), new Vector3(s * (hx + 0.02f), y + 0.7f, z + 0.5f));
                    }
            }
            GameObject go = EmitFar(t, root, "HL_Rooftop_Tower");
            if (go != null) AddBox(go, new Vector3(0f, -0.3f - h * 0.5f, 0f), new Vector3(2f * hx, h, 2f * hz));
        }

        /// The covered pavilion: floors, the battened back wall, steel frame, roof slab, slat ceiling, coves, windbreaks, accents.
        static void RTPavilion(Transform root, RoofMats m)
        {
            float wallH = RTRoof - RTPavFloor, colZ = RTPavFront - 0.15f;
            var floor = new Multi();
            floor.Use(m.deck).Box(new Vector3(0f, -0.15f, 0f), new Vector3(2f * RTHalfW, 0.3f, 2f * RTHalfD));
            floor.Use(m.pavFloor).Box(new Vector3(0f, RTPavFloor * 0.5f, (RTBackWall - 0.2f + RTPavFront) * 0.5f), new Vector3(2f * RTHalfW, RTPavFloor, RTPavFront - (RTBackWall - 0.2f)));
            floor.Use(m.pavFloor).Box(new Vector3(0f, RTPavFloor * 0.25f, (RTPavFront + RTLandFront) * 0.5f), new Vector3(2f * RTHalfW, RTPavFloor * 0.5f, RTLandFront - RTPavFront));
            // Deck boards: thin dark joints across the terrace.
            for (float x = -RTHalfW + 0.14f; x < RTHalfW; x += 0.14f)
                floor.Use(m.charcoal).Box(new Vector3(x, 0.0005f, (RTLandFront + RTHalfD) * 0.5f), new Vector3(0.006f, 0.001f, RTHalfD - RTLandFront));
            GameObject fl = EmitNear(floor, root, "HL_Rooftop_Floors", true);
            AddBox(fl, new Vector3(0f, -0.15f, 0f), new Vector3(2f * RTHalfW, 0.3f, 2f * RTHalfD));
            AddBox(fl, new Vector3(0f, RTPavFloor * 0.5f, (RTBackWall - 0.2f + RTPavFront) * 0.5f), new Vector3(2f * RTHalfW, RTPavFloor, RTPavFront - (RTBackWall - 0.2f)));
            AddBox(fl, new Vector3(0f, RTPavFloor * 0.25f, (RTPavFront + RTLandFront) * 0.5f), new Vector3(2f * RTHalfW, RTPavFloor * 0.5f, RTLandFront - RTPavFront));

            var wall = new Multi();
            wall.Use(m.cladding).Box(new Vector3(0f, RTPavFloor + wallH * 0.5f, RTBackWall - 0.1f), new Vector3(2f * RTHalfW, wallH, 0.2f));
            for (float x = -RTHalfW + 0.15f; x < RTHalfW - 0.1f; x += 0.22f)
                wall.Use(m.cedar).Box(new Vector3(x, RTPavFloor + wallH * 0.5f, RTBackWall + 0.015f), new Vector3(0.06f, wallH, 0.03f));
            GameObject bw = EmitNear(wall, root, "HL_Rooftop_BackWall", true);
            AddBox(bw, new Vector3(0f, RTPavFloor + wallH * 0.5f, RTBackWall - 0.1f), new Vector3(2f * RTHalfW, wallH, 0.2f));

            var frame = new Multi();
            float[] colX = { -RTHalfW + 0.2f, -3.4f, 3.4f, RTHalfW - 0.2f };
            foreach (float x in colX) frame.Use(m.charcoal).Box(new Vector3(x, RTPavFloor + wallH * 0.5f, colZ), new Vector3(0.18f, wallH, 0.18f));
            frame.Use(m.charcoal).Box(new Vector3(0f, RTRoof - 0.15f, colZ), new Vector3(2f * RTHalfW + 0.2f, 0.3f, 0.22f));
            foreach (float x in colX) frame.Use(m.charcoal).Box(new Vector3(x, RTRoof - 0.15f, (RTBackWall + colZ) * 0.5f), new Vector3(0.2f, 0.3f, colZ - RTBackWall));
            frame.Use(m.roof).Box(new Vector3(0f, RTRoof + 0.15f, (RTBackWall - 0.4f + RTPavFront + 0.4f) * 0.5f), new Vector3(2f * RTHalfW + 0.4f, 0.3f, RTPavFront + 0.4f - (RTBackWall - 0.4f)));
            frame.Use(m.charcoal).Box(new Vector3(0f, RTRoof + 0.33f, RTPavFront + 0.38f), new Vector3(2f * RTHalfW + 0.44f, 0.06f, 0.06f));   // a slim fascia cap
            for (float z = RTBackWall + 0.3f; z < colZ - 0.2f; z += 0.12f)
                frame.Use(m.cedar).Box(new Vector3(0f, RTRoof - 0.06f, z), new Vector3(2f * RTHalfW - 1.2f, 0.05f, 0.06f));
            GameObject fr = EmitNear(frame, root, "HL_Rooftop_PavilionFrame", true);
            foreach (float x in colX) AddBox(fr, new Vector3(x, RTPavFloor + wallH * 0.5f, colZ), new Vector3(0.18f, wallH, 0.18f));

            var cove = new Multi();
            MeshBuilder cb = cove.Use(m.cove);
            cb.Box(new Vector3(0f, RTRoof - 0.02f, RTBackWall + 0.2f), new Vector3(2f * RTHalfW - 1.0f, 0.02f, 0.05f));
            cb.Box(new Vector3(0f, RTRoof - 0.02f, colZ - 0.25f), new Vector3(2f * RTHalfW - 1.0f, 0.02f, 0.05f));
            cb.Box(new Vector3(-RTHalfW + 0.5f, RTRoof - 0.02f, (RTBackWall + colZ) * 0.5f), new Vector3(0.05f, 0.02f, colZ - RTBackWall - 0.4f));
            cb.Box(new Vector3(RTHalfW - 0.5f, RTRoof - 0.02f, (RTBackWall + colZ) * 0.5f), new Vector3(0.05f, 0.02f, colZ - RTBackWall - 0.4f));
            EmitGlow(cove, root, "HL_Rooftop_CoveStrips");

            var wb = new Multi();
            foreach (int s in new[] { -1, 1 })
            {
                float x = s * (RTHalfW - 0.01f), z0 = RTBackWall, z1 = colZ - 0.1f;
                int panels = Mathf.Max(1, Mathf.CeilToInt((z1 - z0) / 1.6f));
                float pw = (z1 - z0) / panels;
                for (int i = 0; i < panels; i++)
                {
                    wb.Use(m.glass).Box(new Vector3(x, RTPavFloor + 1.2f, z0 + (i + 0.5f) * pw), new Vector3(0.02f, 2.4f, pw - 0.03f));
                    wb.Use(m.steel).Box(new Vector3(x, RTPavFloor + 1.2f, z0 + i * pw), new Vector3(0.04f, 2.4f, 0.04f));
                }
                wb.Use(m.steel).Box(new Vector3(x, RTPavFloor + 2.42f, (z0 + z1) * 0.5f), new Vector3(0.05f, 0.04f, z1 - z0));
            }
            GameObject wbGo = EmitNear(wb, root, "HL_Rooftop_Windbreaks", false);
            wbGo.GetComponent<MeshRenderer>().shadowCastingMode = ShadowCastingMode.Off;
            foreach (int s in new[] { -1, 1 })
                AddBox(wbGo, new Vector3(s * (RTHalfW - 0.01f), RTPavFloor + 1.2f, (RTBackWall + colZ - 0.1f) * 0.5f), new Vector3(0.02f, 2.4f, colZ - 0.1f - RTBackWall));

            var acc = new Multi();
            MeshBuilder ab = acc.Use(m.accent);
            ab.Box(new Vector3(0f, RTRoof - 0.31f, colZ + 0.115f), new Vector3(2f * RTHalfW, 0.03f, 0.01f));
            ab.Box(new Vector3(0f, RTPavFloor - 0.03f, RTPavFront + 0.005f), new Vector3(2f * RTHalfW - 0.4f, 0.02f, 0.01f));
            ab.Box(new Vector3(0f, RTPavFloor * 0.5f - 0.03f, RTLandFront + 0.005f), new Vector3(2f * RTHalfW - 0.4f, 0.02f, 0.01f));
            EmitGlow(acc, root, "HL_Rooftop_StageAccents");
        }

        /// Frameless glass balustrades round the open terrace (the two sides and the front), on a steel shoe with a handrail and a warm underglow.
        static void RTBalustrade(Transform root, RoofMats m)
        {
            var g = new Multi(); var glow = new Multi();
            const float H = 1.1f, T = 0.02f;
            float z0 = RTPavFront - 0.25f, e = 0.06f;
            // (start, end) along each edge, in deck space.
            var edges = new[]
            {
                (new Vector3(-RTHalfW + e, 0f, z0), new Vector3(-RTHalfW + e, 0f, RTHalfD - e)),
                (new Vector3(RTHalfW - e, 0f, z0), new Vector3(RTHalfW - e, 0f, RTHalfD - e)),
                (new Vector3(-RTHalfW + e, 0f, RTHalfD - e), new Vector3(RTHalfW - e, 0f, RTHalfD - e)),
            };
            GameObject hold = null;
            foreach (var (a, b) in edges)
            {
                Vector3 d = b - a; float len = d.magnitude; Vector3 dir = d / len;
                Quaternion q = Quaternion.LookRotation(dir, Vector3.up);
                Vector3 mid = (a + b) * 0.5f;
                int panels = Mathf.Max(1, Mathf.CeilToInt(len / 1.5f));
                float pw = len / panels;
                MeshBuilder mb = g.Use(m.glass);
                for (int i = 0; i < panels; i++)
                {
                    Vector3 c = a + dir * (pw * (i + 0.5f)) + Vector3.up * (0.08f + H * 0.5f);
                    mb.Push(Matrix4x4.TRS(c, q, Vector3.one), () => g.Use(m.glass).Box(Vector3.zero, new Vector3(T, H - 0.12f, pw - 0.02f)));
                }
                mb.Push(Matrix4x4.TRS(mid + Vector3.up * 0.04f, q, Vector3.one), () => g.Use(m.steel).Box(Vector3.zero, new Vector3(0.07f, 0.08f, len)));
                mb.Push(Matrix4x4.TRS(mid + Vector3.up * (H + 0.03f), q, Vector3.one), () => g.Use(m.steel).Box(Vector3.zero, new Vector3(0.06f, 0.04f, len + 0.06f)));
                MeshBuilder gb = glow.Use(m.cove);
                gb.Push(Matrix4x4.TRS(mid + Vector3.up * (H + 0.005f), q, Vector3.one), () => gb.Box(Vector3.zero, new Vector3(0.025f, 0.008f, len - 0.1f)));
            }
            hold = EmitNear(g, root, "HL_Rooftop_GlassBalustrades", false);
            hold.GetComponent<MeshRenderer>().shadowCastingMode = ShadowCastingMode.Off;
            foreach (var (a, b) in edges)
            {
                Vector3 c = (a + b) * 0.5f + Vector3.up * 0.65f, s = b - a;
                AddBox(hold, c, new Vector3(Mathf.Max(Mathf.Abs(s.x), 0.1f), 1.3f, Mathf.Max(Mathf.Abs(s.z), 0.1f)));
            }
            EmitGlow(glow, root, "HL_Rooftop_HandrailGlow");
        }
    }
}
#endif
