// RBI Harborlight Loft: parked cars on the waterfront road, by Maddie/Matta (E_DX). MIT licence: see LICENSE.md in the package.
// Ported from the original world's road cars (CozyRoadCarsAndChair, step 12): six low-poly cars (a saloon, a hatchback, a van
// and a taxi in navy, dark red, grey and cream) parked along both kerbs, parallel, with uneven gaps, an empty bay on each side
// and slight angles, clear of the quay steps. Warm head lights and red tail lights glow; the taxi has an amber roof sign.
// One static mesh, shadows off, no colliders.
#if UNITY_EDITOR
using System;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using static RBI.Harborlight.HL;

namespace RBI.Harborlight
{
    public static partial class RBIHarborlightBuilder
    {
        sealed class CarSpec { public float L, W, b0, b1, roof, cabRear, cabFront, topRear, topFront, wheelR; public bool van, taxi; }

        static readonly CarSpec[] CarSpecs =
        {
            new CarSpec { L = 4.55f, W = 1.80f, b0 = 0.24f, b1 = 0.80f, roof = 1.42f, cabRear = -1.05f, cabFront = 0.70f, topRear = -0.72f, topFront = 0.30f, wheelR = 0.31f },
            new CarSpec { L = 3.95f, W = 1.74f, b0 = 0.24f, b1 = 0.82f, roof = 1.47f, cabRear = -1.62f, cabFront = 0.55f, topRear = -1.50f, topFront = 0.12f, wheelR = 0.30f },
            new CarSpec { L = 4.90f, W = 1.95f, b0 = 0.26f, b1 = 1.02f, roof = 1.95f, cabRear = -2.40f, cabFront = 1.20f, topRear = -2.40f, topFront = 0.75f, wheelR = 0.33f, van = true },
            new CarSpec { L = 4.55f, W = 1.80f, b0 = 0.24f, b1 = 0.80f, roof = 1.42f, cabRear = -1.05f, cabFront = 0.70f, topRear = -0.72f, topFront = 0.30f, wheelR = 0.31f, taxi = true },
        };

        [MenuItem(Menu + "Parked Cars", false, 39)]
        public static void Cars()
        {
            var part = Part("Parked Cars").transform;
            Material glass = Std("Mat_Car_TintedGlass", new Color(0.035f, 0.045f, 0.055f), 0.9f, 0.1f, null);
            Material tyre = Std("Mat_Car_Tyre", new Color(0.025f, 0.025f, 0.025f), 0.15f, 0f, null);
            Material hub = Std("Mat_Car_Hub", new Color(0.42f, 0.43f, 0.45f), 0.6f, 0.8f, null);
            Material trim = Std("Mat_Car_BlackTrim", new Color(0.06f, 0.06f, 0.065f), 0.35f, 0f, null);
            Material head = Std("Mat_Car_Headlight", new Color(1f, 0.95f, 0.85f), 0.8f, 0f, null);
            Material tail = Std("Mat_Car_TailLight", new Color(0.6f, 0.04f, 0.03f), 0.7f, 0f, null);
            Material sign = Std("Mat_Car_TaxiSign", new Color(1f, 0.72f, 0.3f), 0.5f, 0f, null);
            Emissive(head, new Color(1f, 0.9f, 0.72f) * 1.6f, null);
            Emissive(tail, new Color(0.9f, 0.06f, 0.04f) * 1.2f, null);
            Emissive(sign, new Color(1f, 0.62f, 0.2f) * 1.5f, null);
            Material navy = Std("Mat_Car_Paint_Navy", new Color(0.09f, 0.12f, 0.22f), 0.62f, 0.35f, null);
            Material red = Std("Mat_Car_Paint_DarkRed", new Color(0.32f, 0.06f, 0.07f), 0.62f, 0.35f, null);
            Material grey = Std("Mat_Car_Paint_Grey", new Color(0.31f, 0.32f, 0.34f), 0.6f, 0.35f, null);
            Material cream = Std("Mat_Car_Paint_Cream", new Color(0.78f, 0.72f, 0.58f), 0.55f, 0.25f, null);

            // (x, kerb: 0 waterfront / 1 town, spec, paint) - uneven gaps, an empty bay on each side, as in the original.
            var plan = new[]
            {
                (-17.8f, 0, 0, navy), (-11.3f, 0, 1, red), (2.6f, 0, 2, grey),
                (9.2f, 1, 3, cream), (15.9f, 1, 1, navy), (27.4f, 1, 0, grey),
            };
            float nearFace = 14.6f, farFace = RoadZ1;
            var rng = new System.Random(8812);
            var g = new Multi(); MeshBuilder b = g.mb;
            foreach (var (x, side, spec, paint) in plan)
            {
                CarSpec s = CarSpecs[spec];
                float gap = 0.2f + (float)rng.NextDouble() * 0.15f, yaw = (side == 0 ? -90f : 90f) + (float)(rng.NextDouble() * 2.4 - 1.2);
                float z = side == 0 ? nearFace + gap + s.W * 0.5f : farFace - gap - s.W * 0.5f;
                b.Push(Matrix4x4.TRS(new Vector3(x, RoadTop, z), Quaternion.Euler(0f, yaw, 0f), Vector3.one), () => Car(g, s, paint, glass, tyre, hub, trim, head, tail, sign));
            }
            GameObject go = EmitNear(g, part, "HL_ParkedCars", false);
            MeshRenderer mr = go.GetComponent<MeshRenderer>();
            mr.shadowCastingMode = ShadowCastingMode.Off; mr.lightProbeUsage = LightProbeUsage.BlendProbes;
            Done(part.gameObject, "Parked Cars: six cars along both kerbs of the waterfront road, with glowing head and tail lights.");
        }

        /// A sloped-sided solid between a bottom rect at y0 and a top rect at y1; rects = (half width, rear z, front z).
        static void CarFrustum(MeshBuilder mb, float y0, float y1, Vector3 bot, Vector3 top)
        {
            Vector3[] bo = { new Vector3(-bot.x, y0, bot.y), new Vector3(bot.x, y0, bot.y), new Vector3(bot.x, y0, bot.z), new Vector3(-bot.x, y0, bot.z) };
            Vector3[] t = { new Vector3(-top.x, y1, top.y), new Vector3(top.x, y1, top.y), new Vector3(top.x, y1, top.z), new Vector3(-top.x, y1, top.z) };
            Vector3 centre = new Vector3(0f, (y0 + y1) * 0.5f, (bot.y + bot.z) * 0.25f + (top.y + top.z) * 0.25f);
            Action<Vector3, Vector3, Vector3, Vector3> Face = (p0, p1, p2, p3) =>
            {
                Vector3 n = Vector3.Cross(p1 - p0, p2 - p0).normalized;
                if (Vector3.Dot(n, (p0 + p1 + p2 + p3) * 0.25f - centre) < 0f) n = -n;
                mb.Quad(mb.Vert(p0, n, Vector2.zero), mb.Vert(p1, n, Vector2.zero), mb.Vert(p2, n, Vector2.zero), mb.Vert(p3, n, Vector2.zero));
            };
            Face(t[0], t[1], t[2], t[3]); Face(bo[0], bo[1], t[1], t[0]); Face(bo[2], bo[3], t[3], t[2]); Face(bo[1], bo[2], t[2], t[1]); Face(bo[3], bo[0], t[0], t[3]);
        }

        /// One low-poly car (forward +z, origin on the ground at its centre).
        static void Car(Multi mm, CarSpec s, Material body, Material glass, Material tyre, Material hub, Material trim, Material head, Material tail, Material sign)
        {
            float hw = s.W * 0.5f, hl = s.L * 0.5f;
            MeshBuilder b = mm.Use(body);
            b.Box(new Vector3(0f, (s.b0 + s.b1) * 0.5f, 0f), new Vector3(s.W, s.b1 - s.b0, s.L));
            if (!s.van)
            {
                b.Box(new Vector3(0f, s.b1 + 0.02f, (s.cabFront + hl - 0.12f) * 0.5f), new Vector3(s.W - 0.10f, 0.06f, hl - 0.12f - s.cabFront));
                if (s.cabRear > -hl + 0.4f) b.Box(new Vector3(0f, s.b1 + 0.03f, (s.cabRear - hl + 0.12f) * 0.5f), new Vector3(s.W - 0.10f, 0.08f, s.cabRear + hl - 0.12f));
            }
            b.Box(new Vector3(0f, s.roof - 0.03f, (s.topRear + s.topFront) * 0.5f), new Vector3(s.W - 0.40f, 0.07f, s.topFront - s.topRear + 0.08f));
            foreach (float x in new[] { -1f, 1f }) b.Box(new Vector3(x * (hw - 0.16f), (s.b1 + s.roof) * 0.5f, (s.topRear + s.topFront) * 0.5f), new Vector3(0.06f, s.roof - s.b1, 0.10f));
            foreach (float x in new[] { -1f, 1f }) b.Box(new Vector3(x * (hw + 0.07f), s.b1 + 0.12f, s.cabFront - 0.05f), new Vector3(0.12f, 0.09f, 0.07f));
            mm.Use(glass); CarFrustum(b, s.b1 - 0.01f, s.roof - 0.05f, new Vector3(hw - 0.10f, s.cabRear, s.cabFront), new Vector3(hw - 0.22f, s.topRear, s.topFront));
            float wz = hl - (s.van ? 0.85f : 0.78f), wx = hw - 0.13f;
            foreach (float x in new[] { -wx, wx })
                foreach (float z in new[] { -wz, wz })
                {
                    mm.Use(tyre); b.Push(Matrix4x4.TRS(new Vector3(x, s.wheelR, z), Quaternion.Euler(0f, 0f, 90f), Vector3.one), () => b.Cylinder(s.wheelR, s.wheelR, -0.11f, 0.11f, 14, true));
                    float o = Mathf.Sign(x) * 0.005f;
                    mm.Use(hub); b.Push(Matrix4x4.TRS(new Vector3(x + o, s.wheelR, z), Quaternion.Euler(0f, 0f, 90f), Vector3.one), () => b.Cylinder(s.wheelR * 0.55f, s.wheelR * 0.55f, -0.115f, 0.115f, 10, true));
                }
            mm.Use(trim); foreach (float z in new[] { -hl - 0.03f, hl + 0.03f }) b.Box(new Vector3(0f, s.b0 + 0.12f, z), new Vector3(s.W - 0.06f, 0.16f, 0.12f));
            mm.Use(head); foreach (float x in new[] { -1f, 1f }) b.Box(new Vector3(x * (hw - 0.28f), s.b1 - 0.16f, hl + 0.005f), new Vector3(0.30f, 0.10f, 0.03f));
            mm.Use(tail); foreach (float x in new[] { -1f, 1f }) b.Box(new Vector3(x * (hw - 0.22f), s.b1 - 0.14f, -hl - 0.005f), new Vector3(0.24f, 0.10f, 0.03f));
            if (s.taxi) { mm.Use(sign); b.Box(new Vector3(0f, s.roof + 0.07f, (s.topRear + s.topFront) * 0.5f), new Vector3(0.46f, 0.13f, 0.18f)); }
        }
    }
}
#endif
