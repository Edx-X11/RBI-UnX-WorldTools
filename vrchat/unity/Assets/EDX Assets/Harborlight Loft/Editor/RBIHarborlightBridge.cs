// RBI Harborlight Loft: the Forth-style railway bridge, its stone viaduct, the city portal and the train, by Maddie/Matta (E_DX).
// MIT licence: see LICENSE.md in the package. Ported from the scripts that built the original world (CozyHarbourLayoutBridge).
// The train runs on RBI UnX City's server-clock train, so everyone sees the same train in the same place, late joiners included.
#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using RBI.UnXCity;
using UdonSharpEditor;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using static RBI.Harborlight.HL;

namespace RBI.Harborlight
{
    public static partial class RBIHarborlightBuilder
    {
        public const float BridgeX = -58f, BridgeDeckY = 13.5f;                // the rail level
        static readonly float[] TowerZ = { -50f, -92f, -134f };                // three double-diamond towers over open water
        const float TowerHalf = 5f, ArmLen = 10f, TowerTopY = 40f, TowerBaseY = 2.5f, NorthEndZ = -205f;
        static readonly float[] ViaductPierZ = { -31f, -19f, -7f, 9f, 28.5f }; // stone viaduct over the headland, the quay and the road
        const float PierHalf = 1.1f, ViaductHalfW = 3.8f, PortalZ0 = 44f, PortalZ1 = 56f;
        public const float CarLen = 10.5f, CarGap = 0.3f;

        [MenuItem(Menu + "Railway Bridge and Train", false, 27)]
        public static void Railway()
        {
            var part = Part("Railway Bridge and Train", "Railway Bridge").transform;
            Mats m = Materials();
            Multi steel = new Multi(), stone = new Multi(), detail = new Multi(), nav = new Multi();
            MeshBuilder r = steel.Use(m.red), g = stone.Use(m.rock), d = detail.Use(m.light), n = nav.Use(m.light);
            foreach (float zc in TowerZ) Tower(r, g, n, zc);
            for (int i = 0; i + 1 < TowerZ.Length; i++) Suspended(r, TowerZ[i] - TowerHalf - ArmLen, TowerZ[i + 1] + TowerHalf + ArmLen);
            // The steel deck girder from the north end to the viaduct, with side plates.
            float zSteelEnd = ViaductPierZ[0] - PierHalf;
            Bx(r, new Vector3(BridgeX - 3.0f, BridgeDeckY - 1.2f, NorthEndZ), new Vector3(BridgeX + 3.0f, BridgeDeckY - 0.25f, zSteelEnd));
            foreach (float sx in new[] { -1f, 1f }) Bx(r, new Vector3(BridgeX + sx * 2.92f, BridgeDeckY - 0.25f, NorthEndZ), new Vector3(BridgeX + sx * 3.04f, BridgeDeckY + 0.75f, zSteelEnd));
            int d0 = d.v.Count;
            Bx(d, new Vector3(BridgeX - 2.9f, BridgeDeckY - 0.25f, NorthEndZ), new Vector3(BridgeX + 2.9f, BridgeDeckY - 0.2f, zSteelEnd));
            Paint(d, d0, Cell(LDarkGrey));
            // Granite approach piers beyond the last tower.
            int g0 = g.v.Count;
            for (float z = TowerZ[TowerZ.Length - 1] - TowerHalf - ArmLen - 15f; z > NorthEndZ; z -= 15f)
                Bx(g, new Vector3(BridgeX - 2.6f, -1.6f, z - 1.4f), new Vector3(BridgeX + 2.6f, BridgeDeckY - 1.2f, z + 1.4f));
            Abutment(g, zSteelEnd);
            MapUV(g, g0, GraniteUV);
            Viaduct(g, d);
            int d1 = d.v.Count;
            foreach (float sx in new[] { -0.72f, 0.72f }) Bx(d, new Vector3(BridgeX + sx - 0.04f, BridgeDeckY - 0.15f, NorthEndZ), new Vector3(BridgeX + sx + 0.04f, BridgeDeckY, PortalZ0 - 0.01f));
            Paint(d, d1, Cell(LDarkGrey));
            EmitFar(steel, part, "HL_Bridge_SteelRed");
            EmitFar(stone, part, "HL_Bridge_GranitePiersViaduct");
            EmitFar(detail, part, "HL_Bridge_DeckRailsTunnel");
            EmitGlow(nav, part, "HL_Bridge_NavLights");
            Train(part, m);
            Done(part.gameObject, "Railway Bridge and Train: three red double-diamond cantilever towers over the open water with suspended truss " +
                                  "spans, granite caissons and approach piers, a stone viaduct over the right headland, the quay and the road, a granite " +
                                  "portal behind the town, and a green three-car train crossing from the portal to the far end and back on the server clock.");
        }

        /// A column point of a tower at height y (tapering inward as it rises).
        static Vector3 TC(float zc, float sx, float sz, float y)
        {
            float t = Mathf.Clamp01((y - TowerBaseY) / (TowerTopY - TowerBaseY));
            return new Vector3(BridgeX + sx * Mathf.Lerp(9f, 3.5f, t), y, zc + sz * Mathf.Lerp(TowerHalf, 2.5f, t));
        }

        static void Tower(MeshBuilder r, MeshBuilder g, MeshBuilder n, float zc)
        {
            float[] lv = { TowerBaseY + 0.6f, BridgeDeckY - 1.3f, 27f, TowerTopY - 0.3f };
            float[] sgn = { -1f, 1f };
            foreach (float sx in sgn) foreach (float sz in sgn) Rod(r, TC(zc, sx, sz, TowerBaseY), TC(zc, sx, sz, TowerTopY + 0.6f), 0.6f, 8);
            foreach (float y in lv)
            {
                Bar(r, TC(zc, -1, -1, y), TC(zc, 1, -1, y), 0.4f); Bar(r, TC(zc, 1, -1, y), TC(zc, 1, 1, y), 0.4f);
                Bar(r, TC(zc, 1, 1, y), TC(zc, -1, 1, y), 0.4f); Bar(r, TC(zc, -1, 1, y), TC(zc, -1, -1, y), 0.4f);
            }
            for (int l = 0; l + 1 < lv.Length; l++)
            {
                float ya = lv[l], yb = lv[l + 1];
                foreach (float sx in sgn) { Bar(r, TC(zc, sx, -1, ya), TC(zc, sx, 1, yb), 0.3f); Bar(r, TC(zc, sx, 1, ya), TC(zc, sx, -1, yb), 0.3f); }
                if (l == 1) continue;                                           // the end faces stay open where the train passes
                foreach (float sz in sgn) { Bar(r, TC(zc, -1, sz, ya), TC(zc, 1, sz, yb), 0.3f); Bar(r, TC(zc, 1, sz, ya), TC(zc, -1, sz, yb), 0.3f); }
            }
            foreach (float sz in sgn)
            {
                Vector3[] bp = new Vector3[4], tp = new Vector3[4];
                foreach (float sx in sgn)
                {
                    Vector3 b0 = TC(zc, sx, sz, TowerBaseY), t0 = TC(zc, sx, sz, TowerTopY);
                    Vector3 tip = new Vector3(BridgeX + sx * 3.3f, BridgeDeckY - 1.2f, zc + sz * (TowerHalf + ArmLen));
                    Vector3 tipTop = new Vector3(BridgeX + sx * 3.3f, BridgeDeckY + 0.5f, zc + sz * (TowerHalf + ArmLen));
                    Vector3 ctrl = new Vector3(BridgeX + sx * 7.0f, TowerBaseY + 1.5f, zc + sz * (TowerHalf + ArmLen * 0.72f));
                    Func<float, Vector3> Bz = t => (1f - t) * (1f - t) * b0 + 2f * (1f - t) * t * ctrl + t * t * tip;
                    for (int k = 0; k < 6; k++) Rod(r, Bz(k / 6f), Bz((k + 1) / 6f), 0.55f, 8);     // the curved compression chord
                    Bar(r, t0, tipTop, 0.45f);                                                        // the top tie
                    Bar(r, TC(zc, sx, sz, BridgeDeckY - 1.3f), tip, 0.35f);
                    for (int j = 1; j <= 3; j++)
                    {
                        Vector3 bj = Bz(j / 3f), tt = Vector3.Lerp(t0, tipTop, j / 3f);
                        if (j < 3) Bar(r, bj, tt, 0.3f);
                        Bar(r, Bz((j - 1) / 3f), tt, 0.28f);
                        if (j < 3) { int idx = (sx < 0 ? 0 : 2) + (j - 1); bp[idx] = bj; tp[idx] = tt; }
                    }
                }
                for (int j = 0; j < 2; j++) { Bar(r, bp[j], bp[2 + j], 0.28f); Bar(r, tp[j], tp[2 + j], 0.28f); }
            }
            int g0 = g.v.Count;
            foreach (float sx in sgn)
                foreach (float sz in sgn)
                {
                    Vector3 c = TC(zc, sx, sz, TowerBaseY);
                    g.Push(Matrix4x4.Translate(new Vector3(c.x, 0f, c.z)), () => { g.Cylinder(2.0f, 2.0f, -1.6f, TowerBaseY - 0.3f, 12); g.Cylinder(2.25f, 2.25f, TowerBaseY - 0.3f, TowerBaseY + 0.1f, 12); });
                }
            MapUV(g, g0, GraniteUV);
            int n0 = n.v.Count;
            foreach (float sx in sgn) foreach (float sz in sgn) n.Box(TC(zc, sx, sz, TowerTopY + 0.6f) + Vector3.up * 0.3f, new Vector3(0.55f, 0.55f, 0.55f));
            Paint(n, n0, Cell(LNavRed));
            Rod(r, new Vector3(BridgeX, TowerTopY - 0.3f, zc), new Vector3(BridgeX, TowerTopY + 3.2f, zc), 0.12f, 6);
            n0 = n.v.Count;
            n.Box(new Vector3(BridgeX, TowerTopY + 3.45f, zc), new Vector3(0.5f, 0.5f, 0.5f));
            Paint(n, n0, Cell(LNavWhite));
        }

        /// A Warren-truss suspended span between two arm tips.
        static void Suspended(MeshBuilder r, float zs, float ze)
        {
            float yb = BridgeDeckY - 1.2f, yt = BridgeDeckY + 3.4f;
            const int panels = 4;
            foreach (float sx in new[] { -1f, 1f })
            {
                float x = BridgeX + sx * 3.3f;
                Bar(r, new Vector3(x, yb, zs), new Vector3(x, yb, ze), 0.35f);
                float zs1 = zs + (ze - zs) / (2f * panels), ze1 = ze - (ze - zs) / (2f * panels);
                Bar(r, new Vector3(x, yt, zs1), new Vector3(x, yt, ze1), 0.32f);
                for (int i = 0; i < panels; i++)
                {
                    float za = zs + (ze - zs) * i / panels, zm = zs + (ze - zs) * (i + 0.5f) / panels, zb = zs + (ze - zs) * (i + 1) / panels;
                    Bar(r, new Vector3(x, yb, za), new Vector3(x, yt, zm), 0.25f);
                    Bar(r, new Vector3(x, yt, zm), new Vector3(x, yb, zb), 0.25f);
                }
            }
            for (int i = 0; i < panels; i++)
            {
                float zm = zs + (ze - zs) * (i + 0.5f) / panels;
                Bar(r, new Vector3(BridgeX - 3.3f, yt, zm), new Vector3(BridgeX + 3.3f, yt, zm), 0.22f);
            }
        }

        /// The stone viaduct from the headland tip over the headland, the quay wall, the promenade and the road (one wide arch
        /// over the road), into a granite portal block with a dark arched mouth behind the town.
        /// The granite abutment where the steel deck meets the viaduct, as in the original world's polish pass: a body that
        /// overlaps the first viaduct pier, a bearing shelf the girder rests 6 cm into, a wider footing at the waterline and two
        /// end pylons beside the track.
        static void Abutment(MeshBuilder g, float zJ)
        {
            float gb = BridgeDeckY - 1.2f, zc = zJ - 2.4f, foot = WaterY + 0.9f;
            g.Box(new Vector3(BridgeX, (-3f + gb - 0.2f) * 0.5f, zc), new Vector3(9.4f, gb - 0.2f + 3f, 7.2f));
            g.Box(new Vector3(BridgeX, gb - 0.2f, zc), new Vector3(10.2f, 0.52f, 8.0f));
            g.Box(new Vector3(BridgeX, (-3f + foot) * 0.5f, zc), new Vector3(10.8f, foot + 3f, 8.6f));
            foreach (float s in new[] { -1f, 1f })
            {
                g.Box(new Vector3(BridgeX + s * 4.6f, (gb + 0.06f + BridgeDeckY + 1.9f) * 0.5f, zJ - 5.3f), new Vector3(0.9f, BridgeDeckY + 1.9f - gb - 0.06f, 1.2f));
                g.Box(new Vector3(BridgeX + s * 4.6f, BridgeDeckY + 2.02f, zJ - 5.3f), new Vector3(1.15f, 0.24f, 1.45f));
            }
        }

        static void Viaduct(MeshBuilder g, MeshBuilder d)
        {
            float ytop = BridgeDeckY - 0.2f, crown = BridgeDeckY - 1.6f, x0 = BridgeX - ViaductHalfW, x1 = BridgeX + ViaductHalfW;
            int g0 = g.v.Count;
            foreach (float pz in ViaductPierZ) Bx(g, new Vector3(x0, -2.0f, pz - PierHalf), new Vector3(x1, ytop, pz + PierHalf));
            var faces = new List<float>();
            for (int i = 0; i + 1 < ViaductPierZ.Length; i++) { faces.Add(ViaductPierZ[i] + PierHalf); faces.Add(ViaductPierZ[i + 1] - PierHalf); }
            faces.Add(ViaductPierZ[ViaductPierZ.Length - 1] + PierHalf); faces.Add(PortalZ0);
            for (int i = 0; i < faces.Count; i += 2)
            {
                float za = faces[i], zb = faces[i + 1], rr = (zb - za) * 0.5f, zc = (za + zb) * 0.5f, ys = crown - rr;
                const int N = 12;
                foreach (float sx in new[] { -1f, 1f })
                {
                    float x = BridgeX + sx * ViaductHalfW;
                    for (int k = 0; k < N; k++)
                    {
                        float t0 = Mathf.PI * k / N, t1 = Mathf.PI * (k + 1) / N;
                        Vector3 a = new Vector3(x, ys + rr * Mathf.Sin(t0), zc - rr * Mathf.Cos(t0)), b = new Vector3(x, ys + rr * Mathf.Sin(t1), zc - rr * Mathf.Cos(t1));
                        Vector3 nn = new Vector3(sx, 0f, 0f);
                        g.Quad(g.Vert(a, nn, Vector2.zero), g.Vert(b, nn, Vector2.zero), g.Vert(new Vector3(x, ytop, b.z), nn, Vector2.zero), g.Vert(new Vector3(x, ytop, a.z), nn, Vector2.zero));
                    }
                }
                for (int k = 0; k < N; k++)
                {
                    float t0 = Mathf.PI * k / N, t1 = Mathf.PI * (k + 1) / N;
                    Vector3 n0 = new Vector3(0f, -Mathf.Sin(t0), Mathf.Cos(t0)), n1 = new Vector3(0f, -Mathf.Sin(t1), Mathf.Cos(t1));
                    float y0 = ys + rr * Mathf.Sin(t0), y1 = ys + rr * Mathf.Sin(t1), z0 = zc - rr * Mathf.Cos(t0), z1 = zc - rr * Mathf.Cos(t1);
                    g.Quad(g.Vert(new Vector3(x0, y0, z0), n0, Vector2.zero), g.Vert(new Vector3(x1, y0, z0), n0, Vector2.zero), g.Vert(new Vector3(x1, y1, z1), n1, Vector2.zero), g.Vert(new Vector3(x0, y1, z1), n1, Vector2.zero));
                }
            }
            float zA = ViaductPierZ[0] - PierHalf;
            foreach (float sx in new[] { -1f, 1f })
            {
                Bx(g, new Vector3(BridgeX + sx * (ViaductHalfW - 0.3f), ytop, zA), new Vector3(BridgeX + sx * ViaductHalfW, ytop + 1.0f, PortalZ0));                       // parapet
                Bx(g, new Vector3(BridgeX + sx * (ViaductHalfW - 0.38f), ytop + 1.0f, zA - 0.05f), new Vector3(BridgeX + sx * (ViaductHalfW + 0.08f), ytop + 1.12f, PortalZ0)); // coping
                Bx(g, new Vector3(BridgeX + sx * ViaductHalfW, ytop - 0.45f, zA), new Vector3(BridgeX + sx * (ViaductHalfW + 0.1f), ytop - 0.25f, PortalZ0));                  // string course
            }
            // The portal block, deep enough to hide a whole carriage, with a cornice.
            Bx(g, new Vector3(BridgeX - 5.5f, -1.0f, PortalZ0), new Vector3(BridgeX + 5.5f, BridgeDeckY + 5.6f, PortalZ1));
            Bx(g, new Vector3(BridgeX - 5.8f, BridgeDeckY + 5.6f, PortalZ0 - 0.25f), new Vector3(BridgeX + 5.8f, BridgeDeckY + 5.9f, PortalZ1 + 0.1f));
            MapUV(g, g0, GraniteUV);
            int t0i = d.v.Count;
            float zf = PortalZ0 - 0.004f, hw = 2.3f, ys2 = BridgeDeckY + 2.9f;
            Bx(d, new Vector3(BridgeX - 3.5f, ytop - 0.05f, ViaductPierZ[0] - PierHalf), new Vector3(BridgeX + 3.5f, ytop, PortalZ0 - 0.01f));   // ballast
            Paint(d, t0i, Cell(LDarkGrey));
            int m0 = d.v.Count;
            int cI = d.Vert(new Vector3(BridgeX, ys2, zf), Vector3.back, Vector2.zero);
            var rim = new List<int> { d.Vert(new Vector3(BridgeX - hw, ytop, zf), Vector3.back, Vector2.zero), d.Vert(new Vector3(BridgeX + hw, ytop, zf), Vector3.back, Vector2.zero) };
            for (int k = 0; k <= 10; k++) { float a = Mathf.PI * k / 10f; rim.Add(d.Vert(new Vector3(BridgeX + hw * Mathf.Cos(a), ys2 + hw * Mathf.Sin(a), zf), Vector3.back, Vector2.zero)); }
            for (int k = 0; k + 1 < rim.Count; k++) d.Tri(cI, rim[k], rim[k + 1]);
            d.Tri(cI, rim[rim.Count - 1], rim[0]);
            Paint(d, m0, Cell(LTunnel));
        }

        // ------------------------------------------------------------ the train

        /// Three green carriages (cab cars at both ends) on RBI UnX City's server-clock train: out from the portal to the far end,
        /// and back, every 160 s. Each carriage disappears inside the portal block or into the haze at the far end.
        static void Train(Transform part, Mats m)
        {
            Mesh cab = CarMesh(true), mid = CarMesh(false), head = LampMesh(true), tail = LampMesh(false);
            Transform rig = Child(part, "Train");
            // Track: from inside the portal block (so a carriage vanishes only once it is wholly inside) to past the far end.
            float zIn = PortalZ0 + CarLen * 0.5f + 0.5f, zOut = NorthEndZ - CarLen * 0.5f - 0.5f;
            Transform tr = Child(rig, "Track");
            var pts = new List<Transform>();
            for (int i = 0; i <= 6; i++)
            {
                var p = Child(tr, "Point " + (i + 1));
                p.position = new Vector3(BridgeX, BridgeDeckY, Mathf.Lerp(zIn, zOut, i / 6f));
                pts.Add(p);
            }
            string[] names = { "Car 1 (cab)", "Car 2", "Car 3 (cab)" };
            var cars = new Transform[3];
            for (int i = 0; i < 3; i++)
            {
                Transform car = Child(rig, names[i]);
                car.position = pts[0].position;
                // The driver's cab is at the mesh's -z end: turned round on the leading car so it faces the way the train runs.
                Transform body = Child(car, "Body");
                body.localRotation = i == 0 ? Quaternion.Euler(0f, 180f, 0f) : Quaternion.identity;
                MovingRenderer(body.gameObject, i == 1 ? mid : cab, m.light);
                if (i != 1)
                {
                    Transform lamps = Child(body, i == 0 ? "Head Lamps" : "Tail Lamps");
                    MovingRenderer(lamps.gameObject, i == 0 ? head : tail, m.light);
                }
                cars[i] = car;
            }
            var run = rig.gameObject.AddUdonSharpComponent<RBIViaductTrain>();
            run.track = pts.ToArray();
            run.cars = cars;
            run.carSpacing = CarLen + CarGap;
            run.period = 160f;
            run.runSeconds = 50f;
            run.wireJoints = 0;
            EditorUtility.SetDirty(run);
            foreach (Transform t in rig.GetComponentsInChildren<Transform>(true)) GameObjectUtility.SetStaticEditorFlags(t.gameObject, 0);
        }

        static void MovingRenderer(GameObject g, Mesh mesh, Material mat)
        {
            g.AddComponent<MeshFilter>().sharedMesh = mesh;
            var r = g.AddComponent<MeshRenderer>();
            r.sharedMaterial = mat;
            r.shadowCastingMode = ShadowCastingMode.Off; r.receiveShadows = false;
            r.lightProbeUsage = LightProbeUsage.Off; r.reflectionProbeUsage = ReflectionProbeUsage.Off;
        }

        /// A carriage (origin at rail level, 10.5 m along z). cab: a sloped driving cab at the -z end.
        static Mesh CarMesh(bool cab)
        {
            var b = new MeshBuilder();
            const float hw = 1.4f, yb = 0.7f, yt = 2.75f, half = CarLen * 0.5f;
            float z0 = cab ? -half + 1.5f : -half, z1 = half;
            int s = b.v.Count;
            b.Box(new Vector3(0f, (yb + yt) * 0.5f, (z0 + z1) * 0.5f), new Vector3(2f * hw, yt - yb, z1 - z0));
            if (cab)
            {
                b.Box(new Vector3(0f, (yb + 1.6f) * 0.5f, (-half + z0) * 0.5f), new Vector3(2f * hw, 1.6f - yb, z0 + half));
                Vector3 nrm = new Vector3(0f, 1.5f, -1.15f).normalized;
                b.Quad(b.Vert(new Vector3(-hw, 1.6f, -half), nrm, Vector2.zero), b.Vert(new Vector3(hw, 1.6f, -half), nrm, Vector2.zero), b.Vert(new Vector3(hw, yt, z0), nrm, Vector2.zero), b.Vert(new Vector3(-hw, yt, z0), nrm, Vector2.zero));
                foreach (float sx in new[] { -1f, 1f })
                {
                    Vector3 sn = new Vector3(sx, 0f, 0f);
                    b.Tri(b.Vert(new Vector3(sx * hw, 1.6f, -half), sn, Vector2.zero), b.Vert(new Vector3(sx * hw, yt, z0), sn, Vector2.zero), b.Vert(new Vector3(sx * hw, 1.6f, z0), sn, Vector2.zero));
                }
            }
            Paint(b, s, Cell(LTrainGreen));
            s = b.v.Count;
            b.Box(new Vector3(0f, 1.95f, (z0 + z1) * 0.5f), new Vector3(2f * hw + 0.01f, 0.2f, z1 - z0 - 0.02f));               // cream waist band
            if (cab)
            {
                Vector3 pn = Vector3.back;
                b.Quad(b.Vert(new Vector3(-1.2f, 0.85f, -half - 0.005f), pn, Vector2.zero), b.Vert(new Vector3(1.2f, 0.85f, -half - 0.005f), pn, Vector2.zero), b.Vert(new Vector3(1.2f, 1.5f, -half - 0.005f), pn, Vector2.zero), b.Vert(new Vector3(-1.2f, 1.5f, -half - 0.005f), pn, Vector2.zero));
            }
            Paint(b, s, Cell(LCream));
            s = b.v.Count;
            int panes = cab ? 6 : 8;
            float pz0 = z0 + 0.5f, pz1 = z1 - 0.5f, step = (pz1 - pz0) / panes;
            foreach (float sx in new[] { -1f, 1f })
                for (int i = 0; i < panes; i++)
                {
                    float za = pz0 + i * step + 0.12f, zb = pz0 + (i + 1) * step - 0.12f, x = sx * (hw + 0.008f);
                    Vector3 nn = new Vector3(sx, 0f, 0f);
                    b.Quad(b.Vert(new Vector3(x, 2.15f, za), nn, Vector2.zero), b.Vert(new Vector3(x, 2.15f, zb), nn, Vector2.zero), b.Vert(new Vector3(x, 2.6f, zb), nn, Vector2.zero), b.Vert(new Vector3(x, 2.6f, za), nn, Vector2.zero));
                }
            Paint(b, s, Cell(LTrainWindow));
            if (cab)
            {
                s = b.v.Count;
                Vector3 nrm = new Vector3(0f, 1.5f, -1.15f).normalized;
                Func<float, float, Vector3> SP = (x, t) => Vector3.Lerp(new Vector3(x, 1.6f, -half), new Vector3(x, yt, z0), t) + nrm * 0.01f;
                b.Quad(b.Vert(SP(-1.15f, 0.3f), nrm, Vector2.zero), b.Vert(SP(1.15f, 0.3f), nrm, Vector2.zero), b.Vert(SP(1.15f, 0.88f), nrm, Vector2.zero), b.Vert(SP(-1.15f, 0.88f), nrm, Vector2.zero));
                Paint(b, s, Cell(LTunnel));
            }
            s = b.v.Count;
            const int seg = 8;
            for (int i = 0; i < seg; i++)
            {
                float a0 = Mathf.PI * i / seg, a1 = Mathf.PI * (i + 1) / seg;
                Vector3 p0 = new Vector3(hw * Mathf.Cos(a0), yt + 0.38f * Mathf.Sin(a0), 0f), p1 = new Vector3(hw * Mathf.Cos(a1), yt + 0.38f * Mathf.Sin(a1), 0f);
                Vector3 n0 = new Vector3(Mathf.Cos(a0), Mathf.Sin(a0) * 2f, 0f).normalized, n1 = new Vector3(Mathf.Cos(a1), Mathf.Sin(a1) * 2f, 0f).normalized;
                b.Quad(b.Vert(p0 + Vector3.forward * z0, n0, Vector2.zero), b.Vert(p0 + Vector3.forward * z1, n0, Vector2.zero), b.Vert(p1 + Vector3.forward * z1, n1, Vector2.zero), b.Vert(p1 + Vector3.forward * z0, n1, Vector2.zero));
                foreach (float zz in new[] { z0, z1 })
                {
                    Vector3 en = new Vector3(0f, 0f, zz < 0f ? -1f : 1f);
                    b.Tri(b.Vert(new Vector3(0f, yt, zz), en, Vector2.zero), b.Vert(p0 + Vector3.forward * zz, en, Vector2.zero), b.Vert(p1 + Vector3.forward * zz, en, Vector2.zero));
                }
            }
            Paint(b, s, Cell(LDarkGrey));
            s = b.v.Count;
            foreach (float bz in new[] { -3.5f, 3.5f })
            {
                b.Box(new Vector3(0f, 0.55f, bz), new Vector3(2.0f, 0.3f, 2.4f));
                foreach (float wz in new[] { -0.75f, 0.75f })
                    b.Push(Matrix4x4.TRS(new Vector3(-0.95f, 0.4f, bz + wz), Quaternion.Euler(0f, 0f, -90f), Vector3.one), () => b.Cylinder(0.4f, 0.4f, 0f, 1.9f, 8, true));
            }
            b.Box(new Vector3(0f, 0.62f, half - 0.05f), new Vector3(0.3f, 0.2f, 0.4f));                                         // coupler
            Paint(b, s, Cell(LBlack));
            string name = cab ? "HL_Train_CabCar" : "HL_Train_MiddleCar";
            return SaveMesh(b.Build(name), name);
        }

        /// The lamps at a cab's -z nose: warm-white headlights or red tail lights.
        static Mesh LampMesh(bool head)
        {
            var b = new MeshBuilder();
            float z = -CarLen * 0.5f - 0.03f;
            if (head) foreach (float x in new[] { -0.85f, 0.85f }) b.Box(new Vector3(x, 1.25f, z), new Vector3(0.26f, 0.18f, 0.05f));
            else foreach (float x in new[] { -1.15f, 1.15f }) b.Box(new Vector3(x, 0.95f, z), new Vector3(0.14f, 0.14f, 0.05f));
            Paint(b, 0, Cell(head ? LNavWhite : LNavRed));
            string name = head ? "HL_Train_HeadLamps" : "HL_Train_TailLamps";
            return SaveMesh(b.Build(name), name);
        }
    }
}
#endif
