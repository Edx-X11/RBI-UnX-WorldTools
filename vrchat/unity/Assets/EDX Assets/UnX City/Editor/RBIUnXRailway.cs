// RBI UnX City: the railway, by Maddie/Matta (E_DX). MIT licence: see LICENSE.md in the package.
// A city railway after the one in Harborlight Loft, remade for UnX City:
//   Create Viaduct with Train          a brick arched viaduct with rails, overhead wires and tunnel portals at both ends
//   Create Railway Bridge with Train   a red steel cantilever bridge (towers, arms, a truss span) on granite, portals at both ends
// Both run the same train: cab cars at each end with raked windscreens, lamps and a lit destination panel, rounded roofs,
// separate lit windows, a band along the side, bogies with round wheels and gangways between the cars. It runs on the
// server's clock (RBIViaductTrain), so everyone sees the same train, and it starts and ends its run inside the tunnels.
#if UNITY_EDITOR
using System.Collections.Generic;
using UdonSharpEditor;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using B = RBI.UnXCity.RBIUnXCityBuilder;

namespace RBI.UnXCity
{
    public static class RBIUnXRailway
    {
        // Rail top is the track height; the train's origin sits on it.
        public const float Gauge = 1.435f, CarLength = 20f, CarWidth = 2.8f, Gap = 0.5f, WireAboveRail = 5f, TunnelDepth = 30f;

        // ------------------------------------------------------------ materials

        public class Mats
        {
            public Material body, band, windows, steel, head, tail, glass;
            public Material ballast, sleeper, rail, wire, tunnel;
        }

        public static Mats Materials()
        {
            return new Mats
            {
                body = B.Plain("RBI City Train Body", B.Hex("#262b35"), 0.55f, 0.35f),
                band = B.Plain("RBI City Train Band", B.Rose, 0.45f),
                windows = B.Glow("Train Windows", B.Lamp, 1.4f),
                steel = B.Plain("RBI City Train Running Gear", B.Hex("#17171b"), 0.35f, 0.6f),
                head = B.Glow("Train Headlamps", B.Hex("#fff1d6"), 3f),
                tail = B.Glow("Train Tail Lamps", B.Hex("#ff2b3a"), 2.4f),
                glass = B.Plain("RBI City Train Glass", B.Hex("#0b1116"), 0.92f, 0.2f),
                ballast = B.Textured("RBI City Ballast (Textured)", B.Hex("#5a524c"), "gravel", 0.05f),
                sleeper = B.Textured("RBI City Sleepers (Textured)", B.Hex("#5e5048"), "wood", 0.1f),
                rail = B.Plain("RBI City Rails", B.Hex("#8c8a88"), 0.7f, 0.9f),
                wire = B.Plain("RBI City Wire", B.Night * 0.6f, 0.6f, 0.8f),
                tunnel = B.Plain("RBI City Tunnel Dark", B.Hex("#050304"), 0f),
            };
        }

        // ------------------------------------------------------------ the train

        public enum Car { Lead, Middle, Tail }

        // Submeshes: 0 body, 1 band, 2 windows, 3 running gear, 4 headlamps, 5 tail lamps, 6 glass.
        public static Mesh CarMesh(Car kind, bool pantograph, string name)
        {
            var b = new B.Builder(7);
            float hl = CarLength * 0.5f, hw = CarWidth * 0.5f;
            const float floor = 1.05f, eave = 3.5f, roofRise = 0.5f;
            bool cabFront = kind == Car.Lead, cabBack = kind == Car.Tail;
            // A cab end is raked: the windscreen leans back 0.7 m from the waist up.
            float zf = hl, zb = -hl;

            // Lower body (floor to waist) and upper body (waist to eave), the upper one set back at a cab end.
            const float waist = 2.15f, rake = 0.7f;
            b.Box(0, new Vector3(0, (floor + waist) * 0.5f, 0), new Vector3(CarWidth, waist - floor, CarLength), true);
            float uf = cabFront ? zf - rake : zf, ub = cabBack ? zb + rake : zb;
            b.Box(0, new Vector3(0, (waist + eave) * 0.5f, (uf + ub) * 0.5f), new Vector3(CarWidth, eave - waist, uf - ub));
            // Raked windscreens: glass between the waist and the eave, with the sides closed by triangles.
            if (cabFront) Rake(b, hw, zf, uf, waist, eave, +1f);
            if (cabBack) Rake(b, hw, zb, ub, waist, eave, -1f);

            // Rounded roof over the upper body, with its ends capped.
            const int seg = 8;
            const float amax = 70f * Mathf.Deg2Rad;
            var prof = new Vector3[seg + 1];
            for (int i = 0; i <= seg; i++)
            {
                float a = -amax + 2f * amax * i / seg;
                prof[i] = new Vector3(hw * Mathf.Sin(a) / Mathf.Sin(amax), eave + roofRise * (Mathf.Cos(a) - Mathf.Cos(amax)) / (1f - Mathf.Cos(amax)), 0);
            }
            for (int i = 0; i < seg; i++)
            {
                Vector3 p = prof[i], q = prof[i + 1], n = Vector3.Cross(Vector3.forward, q - p).normalized;
                if (n.y < 0) n = -n;
                b.Poly4(0, p + Vector3.forward * ub, q + Vector3.forward * ub, q + Vector3.forward * uf, p + Vector3.forward * uf, n);
            }
            var capF = new Vector3[seg + 1]; var capB = new Vector3[seg + 1];
            for (int i = 0; i <= seg; i++) { capF[i] = prof[i] + Vector3.forward * uf; capB[i] = prof[i] + Vector3.forward * ub; }
            b.Fan(0, new Vector3(0, eave, uf), capF, Vector3.forward);
            b.Fan(0, new Vector3(0, eave, ub), capB, Vector3.back);

            // Band under the windows, all the way round (the cab ends too).
            const float bandLo = 2.0f, bandHi = 2.13f, eps = 0.006f;
            foreach (float s in new[] { -1f, 1f })
                b.Poly4(1, new Vector3(s * (hw + eps), bandLo, zb + 0.05f), new Vector3(s * (hw + eps), bandLo, zf - 0.05f),
                        new Vector3(s * (hw + eps), bandHi, zf - 0.05f), new Vector3(s * (hw + eps), bandHi, zb + 0.05f), Vector3.right * s);
            b.Quad(1, new Vector3(0, (bandLo + bandHi) * 0.5f, zf + eps), new Vector3(hw - 0.05f, 0, 0), new Vector3(0, (bandHi - bandLo) * 0.5f, 0), Vector3.forward);
            b.Quad(1, new Vector3(0, (bandLo + bandHi) * 0.5f, zb - eps), new Vector3(hw - 0.05f, 0, 0), new Vector3(0, (bandHi - bandLo) * 0.5f, 0), Vector3.back);

            // Windows: separate lit panes with body between them, and a pair of doors near each end.
            const float winLo = 2.3f, winHi = 3.2f, paneLen = 1.45f;
            float doorZ = hl - 2.4f;
            float wz0 = -doorZ + 1.1f, wz1 = doorZ - 1.1f;
            int panes = Mathf.Max(3, Mathf.FloorToInt((wz1 - wz0) / (paneLen + 0.35f)));
            float pitch = (wz1 - wz0) / panes;
            foreach (float s in new[] { -1f, 1f })
            {
                for (int i = 0; i < panes; i++)
                {
                    float zc = wz0 + pitch * (i + 0.5f);
                    b.Quad(2, new Vector3(s * (hw + eps), (winLo + winHi) * 0.5f, zc), new Vector3(0, 0, paneLen * 0.5f), new Vector3(0, (winHi - winLo) * 0.5f, 0), Vector3.right * s);
                }
                foreach (float dz in new[] { -doorZ, doorZ })
                {
                    if ((dz > 0 && cabFront) || (dz < 0 && cabBack)) continue;   // the cab sits there instead
                    b.Quad(6, new Vector3(s * (hw + eps), (floor + 0.1f + winHi) * 0.5f, dz), new Vector3(0, 0, 0.62f), new Vector3(0, (winHi - floor - 0.1f) * 0.5f, 0), Vector3.right * s);
                    b.Quad(2, new Vector3(s * (hw + 2 * eps), 2.85f, dz), new Vector3(0, 0, 0.42f), new Vector3(0, 0.32f, 0), Vector3.right * s);
                }
                // Cab side windows.
                if (cabFront) b.Quad(6, new Vector3(s * (hw + eps), 2.75f, zf - rake - 0.9f), new Vector3(0, 0, 0.6f), new Vector3(0, 0.42f, 0), Vector3.right * s);
                if (cabBack) b.Quad(6, new Vector3(s * (hw + eps), 2.75f, zb + rake + 0.9f), new Vector3(0, 0, 0.6f), new Vector3(0, 0.42f, 0), Vector3.right * s);
            }

            // Cab fronts: headlamps (the lead car) or tail lamps (the last car), and a lit destination panel.
            if (cabFront) CabFace(b, zf, +1f, 4);
            if (cabBack) CabFace(b, zb, -1f, 5);

            // Running gear: underframe, equipment boxes, two bogies with two wheelsets each.
            b.Box(3, new Vector3(0, floor - 0.12f, 0), new Vector3(CarWidth - 0.3f, 0.24f, CarLength - 0.6f), true);
            b.Box(3, new Vector3(0, floor - 0.45f, 0), new Vector3(1.9f, 0.45f, 5f), true);
            foreach (float bz in new[] { -(hl - 3.2f), hl - 3.2f })
            {
                b.Box(3, new Vector3(0, 0.72f, bz), new Vector3(CarWidth - 0.7f, 0.42f, 2.7f), true);
                foreach (float wz in new[] { bz - 0.95f, bz + 0.95f })
                {
                    foreach (float s in new[] { -1f, 1f })
                        b.Cyl(3, new Vector3(s * Gauge * 0.5f, 0.42f, wz), Vector3.right, 0.42f, 0.07f, 14);
                    b.Beam(3, new Vector3(-Gauge * 0.5f, 0.42f, wz), new Vector3(Gauge * 0.5f, 0.42f, wz), 0.14f);
                }
            }

            // Gangway to the next car (every car but the last has one at its back).
            if (kind != Car.Tail) b.Box(3, new Vector3(0, (floor + 3.3f) * 0.5f, zb - Gap * 0.5f), new Vector3(1.5f, 3.3f - floor, Gap));

            // Roof: vents, and on an electric train a diamond pantograph that reaches the wire.
            foreach (float vz in new[] { -hl * 0.55f, 0f, hl * 0.55f })
                b.Box(3, new Vector3(0, eave + roofRise + 0.07f, vz), new Vector3(0.9f, 0.16f, 1.3f));
            if (pantograph)
            {
                float roofTop = eave + roofRise, pz = hl * 0.3f, knee = roofTop + (WireAboveRail - roofTop) * 0.55f;
                b.Box(3, new Vector3(0, roofTop + 0.1f, pz), new Vector3(1.2f, 0.18f, 2f));
                b.Beam(3, new Vector3(0, roofTop + 0.18f, pz - 0.8f), new Vector3(0, knee, pz), 0.07f);
                b.Beam(3, new Vector3(0, roofTop + 0.18f, pz + 0.8f), new Vector3(0, knee, pz), 0.07f);
                b.Beam(3, new Vector3(0, knee, pz), new Vector3(0, WireAboveRail - 0.03f, pz - 0.35f), 0.06f);
                b.Beam(3, new Vector3(0, knee, pz), new Vector3(0, WireAboveRail - 0.03f, pz + 0.35f), 0.06f);
                b.Beam(3, new Vector3(-0.9f, WireAboveRail - 0.03f, pz), new Vector3(0.9f, WireAboveRail - 0.03f, pz), 0.07f);
            }
            return B.Save(b.Build(name));
        }

        // A raked windscreen at a cab end: `zEnd` is the car's end at the waist, `zTop` where the screen meets the roof.
        static void Rake(B.Builder b, float hw, float zEnd, float zTop, float waist, float eave, float dir)
        {
            Vector3 n = new Vector3(0, Mathf.Abs(zEnd - zTop), dir * (eave - waist)).normalized;
            Vector3 a = new Vector3(-hw, waist, zEnd), c = new Vector3(hw, waist, zEnd), d = new Vector3(hw, eave, zTop), e = new Vector3(-hw, eave, zTop);
            // Body pillars at the corners, glass in the middle.
            const float pillar = 0.22f;
            Vector3 ai = a + Vector3.right * pillar, ci = c - Vector3.right * pillar, di = d - Vector3.right * pillar, ei = e + Vector3.right * pillar;
            b.Poly4(6, ai, ci, di, ei, n);
            b.Poly4(0, a, ai, ei, e, n);
            b.Poly4(0, ci, c, d, di, n);
            foreach (float s in new[] { -1f, 1f })
                b.Fan(0, new Vector3(s * hw, waist, zEnd), new[] { new Vector3(s * hw, waist, zTop), new Vector3(s * hw, eave, zTop) }, Vector3.right * s);
        }

        static void CabFace(B.Builder b, float z, float dir, int lampSub)
        {
            const float eps = 0.008f;
            Vector3 n = Vector3.forward * dir;
            foreach (float s in new[] { -1f, 1f })
            {
                b.Quad(lampSub, new Vector3(s * 0.95f, 1.55f, z + dir * eps), new Vector3(0.17f, 0, 0), new Vector3(0, 0.1f, 0), n);
                b.Quad(lampSub, new Vector3(s * 0.62f, 1.55f, z + dir * eps), new Vector3(0.08f, 0, 0), new Vector3(0, 0.1f, 0), n);
            }
            b.Quad(3, new Vector3(0, 1.32f, z + dir * eps), new Vector3(0.6f, 0, 0), new Vector3(0, 0.12f, 0), n);   // coupler plate
            b.Box(3, new Vector3(0, 0.95f, z + dir * 0.25f), new Vector3(0.35f, 0.25f, 0.5f));                     // coupler
            // Destination panel just under the roof line, a lit amber strip.
            b.Quad(2, new Vector3(0, 3.38f, z - dir * 0.62f + dir * 0.02f), new Vector3(0.75f, 0, 0), new Vector3(0, 0.07f, 0), n);
        }

        /// Builds the cars under `parent` and the Udon behaviour that runs them along `track`.
        public static RBIViaductTrain AddTrain(GameObject root, Transform[] track, int carCount, bool pantograph, Mats m, float runSeconds, float period)
        {
            string id = root.GetInstanceID().ToString();
            Mesh lead = CarMesh(Car.Lead, pantograph, "RBI City Train Lead " + id);
            Mesh middle = CarMesh(Car.Middle, false, "RBI City Train Middle " + id);
            Mesh tail = CarMesh(Car.Tail, pantograph && carCount <= 2, "RBI City Train Tail " + id);
            var mats = new[] { m.body, m.band, m.windows, m.steel, m.head, m.tail, m.glass };
            var trainRoot = B.Child(root.transform, "Train", Vector3.zero);
            var cars = new Transform[Mathf.Max(2, carCount)];
            for (int i = 0; i < cars.Length; i++)
            {
                Car kind = i == 0 ? Car.Lead : i == cars.Length - 1 ? Car.Tail : Car.Middle;
                var car = B.Child(trainRoot.transform, "Carriage " + (i + 1), track[0].localPosition);
                car.AddComponent<MeshFilter>().sharedMesh = kind == Car.Lead ? lead : kind == Car.Tail ? tail : middle;
                var r = car.AddComponent<MeshRenderer>();
                r.sharedMaterials = mats;
                r.shadowCastingMode = ShadowCastingMode.Off;
                r.reflectionProbeUsage = ReflectionProbeUsage.Off;
                cars[i] = car.transform;
            }
            var run = root.AddUdonSharpComponent<RBIViaductTrain>();
            run.track = track; run.cars = cars;
            run.carSpacing = CarLength + Gap;
            run.runSeconds = runSeconds; run.period = period;
            run.sparkOffset = new Vector3(0, WireAboveRail, CarLength * 0.15f);
            return run;
        }

        // ------------------------------------------------------------ track, wires and tunnels (all along x)

        /// Ballast, sleepers and two rails from x0 to x1 with rail top at `y`. Submeshes: ballast, sleepers, rails.
        public static void Track(B.Builder b, int ballast, int sleepers, int rails, float x0, float x1, float y)
        {
            b.Box(ballast, new Vector3((x0 + x1) * 0.5f, y - 0.36f, 0), new Vector3(x1 - x0, 0.2f, 3.4f));
            for (float x = x0 + 0.3f; x < x1 - 0.2f; x += 0.65f)
                b.Box(sleepers, new Vector3(x, y - 0.21f, 0), new Vector3(0.26f, 0.12f, 2.6f));
            foreach (float s in new[] { -1f, 1f })
            {
                b.Box(rails, new Vector3((x0 + x1) * 0.5f, y - 0.08f, s * Gauge * 0.5f), new Vector3(x1 - x0, 0.16f, 0.07f));
                b.Box(rails, new Vector3((x0 + x1) * 0.5f, y - 0.135f, s * Gauge * 0.5f), new Vector3(x1 - x0, 0.03f, 0.15f));
            }
        }

        /// Masts on one side every `every` metres, with arms over the track, the contact wire and the catenary above it.
        public static void Wires(B.Builder b, int steel, float x0, float x1, float railY, float deckY, float sideZ, float every)
        {
            float contact = railY + WireAboveRail, cat = contact + 0.9f;
            for (float x = x0 + 2f; x <= x1 - 2f + 0.01f; x += every)
            {
                b.Beam(steel, new Vector3(x, deckY, sideZ), new Vector3(x, cat + 0.5f, sideZ), 0.22f);
                b.Beam(steel, new Vector3(x, cat + 0.3f, sideZ), new Vector3(x, cat + 0.3f, -0.4f * Mathf.Sign(sideZ)), 0.1f);
                b.Beam(steel, new Vector3(x, cat + 0.3f, 0), new Vector3(x, contact, 0), 0.04f);
            }
            b.Beam(steel, new Vector3(x0, contact, 0), new Vector3(x1, contact, 0), 0.03f);
            b.Beam(steel, new Vector3(x0, cat, 0), new Vector3(x1, cat, 0), 0.025f);
            for (float x = x0 + 4f; x < x1; x += 8f) b.Beam(steel, new Vector3(x, cat, 0), new Vector3(x, contact, 0), 0.015f);
        }

        /// A tunnel portal at `x`, facing back along -dir (so the train runs into it going +dir), with a dark tunnel behind
        /// it and a block of hillside or buildings round the tunnel. Submeshes: stone, dark.
        public static void Portal(B.Builder b, int stone, int dark, float x, float dir, float railY, float halfWidth, float height, float openHalf = 2.7f)
        {
            float bottom = -1f, top = railY + height, hw = openHalf, spring = railY + 3.9f, crown = spring + openHalf * 0.89f;
            float zIn = TunnelDepth + 6f;
            float xf = x, xb = x + dir * zIn;
            Vector3 face = Vector3.left * dir;
            // The face: either side of the opening, and above it round the arch.
            b.Poly4(stone, new Vector3(xf, bottom, -halfWidth), new Vector3(xf, bottom, -hw), new Vector3(xf, top, -hw), new Vector3(xf, top, -halfWidth), face);
            b.Poly4(stone, new Vector3(xf, bottom, hw), new Vector3(xf, bottom, halfWidth), new Vector3(xf, top, halfWidth), new Vector3(xf, top, hw), face);
            b.Poly4(stone, new Vector3(xf, bottom, -hw), new Vector3(xf, bottom, hw), new Vector3(xf, railY - 0.45f, hw), new Vector3(xf, railY - 0.45f, -hw), face);
            const int seg = 12;
            for (int i = 0; i < seg; i++)
            {
                float a0 = Mathf.PI * i / seg, a1 = Mathf.PI * (i + 1) / seg;
                Vector3 p0 = new Vector3(xf, spring + (crown - spring) * Mathf.Sin(a0), -hw * Mathf.Cos(a0));
                Vector3 p1 = new Vector3(xf, spring + (crown - spring) * Mathf.Sin(a1), -hw * Mathf.Cos(a1));
                b.Poly4(stone, p0, p1, new Vector3(xf, top, p1.z), new Vector3(xf, top, p0.z), face);
            }
            // Arch ring and a cornice, standing proud of the face.
            for (int i = 0; i < seg; i++)
            {
                float a0 = Mathf.PI * i / seg, a1 = Mathf.PI * (i + 1) / seg;
                Vector3 p0 = new Vector3(xf - dir * 0.15f, spring + (crown - spring + 0.45f) * Mathf.Sin(a0), -(hw + 0.45f) * Mathf.Cos(a0));
                Vector3 p1 = new Vector3(xf - dir * 0.15f, spring + (crown - spring + 0.45f) * Mathf.Sin(a1), -(hw + 0.45f) * Mathf.Cos(a1));
                b.Beam(stone, p0, p1, 0.5f);
            }
            b.Box(stone, new Vector3(xf - dir * 0.2f, top + 0.15f, 0), new Vector3(0.7f, 0.3f, halfWidth * 2f + 0.4f));
            // The block the tunnel goes into (no front face: the portal face is its front).
            float xm = (xf + xb) * 0.5f, len = Mathf.Abs(xb - xf);
            b.Quad(stone, new Vector3(xb, (bottom + top) * 0.5f, 0), new Vector3(0, 0, halfWidth), new Vector3(0, (top - bottom) * 0.5f, 0), Vector3.right * dir);
            b.Quad(stone, new Vector3(xm, top, 0), new Vector3(len * 0.5f, 0, 0), new Vector3(0, 0, halfWidth), Vector3.up);
            b.Quad(stone, new Vector3(xm, (bottom + top) * 0.5f, halfWidth), new Vector3(len * 0.5f, 0, 0), new Vector3(0, (top - bottom) * 0.5f, 0), Vector3.forward);
            b.Quad(stone, new Vector3(xm, (bottom + top) * 0.5f, -halfWidth), new Vector3(len * 0.5f, 0, 0), new Vector3(0, (top - bottom) * 0.5f, 0), Vector3.back);
            // The dark tunnel inside, facing inwards, so the train vanishes into blackness.
            float tl = TunnelDepth + 4f, tx = xf + dir * tl * 0.5f;
            b.Quad(dark, new Vector3(tx, crown, 0), new Vector3(tl * 0.5f, 0, 0), new Vector3(0, 0, hw), Vector3.down);
            b.Quad(dark, new Vector3(tx, railY - 0.45f, 0), new Vector3(tl * 0.5f, 0, 0), new Vector3(0, 0, hw), Vector3.up);
            b.Quad(dark, new Vector3(tx, (railY - 0.45f + crown) * 0.5f, hw), new Vector3(tl * 0.5f, 0, 0), new Vector3(0, (crown - railY + 0.45f) * 0.5f, 0), Vector3.back);
            b.Quad(dark, new Vector3(tx, (railY - 0.45f + crown) * 0.5f, -hw), new Vector3(tl * 0.5f, 0, 0), new Vector3(0, (crown - railY + 0.45f) * 0.5f, 0), Vector3.forward);
            b.Quad(dark, new Vector3(xf + dir * tl, (railY - 0.45f + crown) * 0.5f, 0), new Vector3(0, 0, hw), new Vector3(0, (crown - railY + 0.45f) * 0.5f, 0), Vector3.left * dir);
        }

        /// Track points from deep inside one tunnel to deep inside the other, so the train appears and leaves in the dark.
        public static Transform[] TrackPoints(Transform root, float xStart, float xEnd, float railY, int inner)
        {
            var tr = B.Child(root, "Track", Vector3.zero).transform;
            var pts = new List<Transform>();
            float a = xStart - TunnelDepth, z = xEnd + TunnelDepth;
            pts.Add(B.Child(tr, "Point 1 (in the tunnel)", new Vector3(a, railY, 0)).transform);
            for (int i = 0; i <= inner; i++)
                pts.Add(B.Child(tr, "Point " + (pts.Count + 1), new Vector3(Mathf.Lerp(xStart, xEnd, i / (float)inner), railY, 0)).transform);
            pts.Add(B.Child(tr, "Point " + (pts.Count + 1) + " (in the tunnel)", new Vector3(z, railY, 0)).transform);
            return pts.ToArray();
        }

        static GameObject Emit(Transform parent, string name, B.Builder b, string meshName, Material[] mats, bool isStatic)
        {
            var go = B.Child(parent, name, Vector3.zero);
            go.AddComponent<MeshFilter>().sharedMesh = B.Save(b.Build(meshName));
            var r = go.AddComponent<MeshRenderer>();
            r.sharedMaterials = mats;
            if (isStatic) GameObjectUtility.SetStaticEditorFlags(go, StaticEditorFlags.BatchingStatic | StaticEditorFlags.ContributeGI | StaticEditorFlags.OccluderStatic | StaticEditorFlags.OccludeeStatic);
            return go;
        }

        static void SparkAndRumble(GameObject root, RBIViaductTrain run, Transform[] track, float railY, bool spark)
        {
            if (spark)
            {
                var sparkGo = B.Child(root.transform, "Wire Spark", new Vector3(0, railY + WireAboveRail, 0));
                var l = sparkGo.AddComponent<Light>();
                l.type = LightType.Point; l.color = B.Hex("#9fd8ff"); l.range = 14f; l.intensity = 0f; l.enabled = false;
                l.shadows = LightShadows.None;
                run.spark = l;
            }
            var rumbleGo = B.Child(root.transform, "Rumble", track[0].localPosition);
            var rumble = rumbleGo.AddComponent<AudioSource>();
            rumble.loop = true; rumble.playOnAwake = true; rumble.spatialBlend = 1f; rumble.volume = 0f;
            rumble.rolloffMode = AudioRolloffMode.Linear; rumble.minDistance = 10f; rumble.maxDistance = 260f; rumble.dopplerLevel = 0.6f;
            run.rumble = rumble;
            EditorUtility.SetDirty(run);
        }

        // ------------------------------------------------------------ the brick viaduct

        public static void CreateViaduct() { CreateViaduct(B.Here(), 0f); }

        /// The viaduct with its middle at `at`, running along x turned by `yaw` degrees. Returns its root.
        public static GameObject CreateViaduct(Vector3 at, float yaw)
        {
            var root = B.Root("RBI Viaduct", at);
            root.transform.rotation = Quaternion.Euler(0f, yaw, 0f);
            var m = Materials();
            const float Length = 180f, DeckY = 12f, Span = 15f, Width = 7.4f, PierHalf = 1.2f;
            float railY = DeckY + 0.45f, hl = Length * 0.5f, hw = Width * 0.5f;
            var brick = B.Wall("Viaduct Brick", B.Brick, 0.55f);
            var coping = B.Wall("Viaduct Coping", B.Concrete, 0.4f);
            var portalStone = B.Wall("Portal Stone", B.Hex("#5e5853"), 0.5f);

            // Submeshes: 0 brick, 1 coping, 2 ballast, 3 sleepers, 4 rails, 5 wires and masts, 6 portal stone, 7 tunnel.
            var b = new B.Builder(8);
            int arches = Mathf.RoundToInt(Length / Span);
            float rr = (Span - 2f * PierHalf) * 0.5f, spring = DeckY - 1.2f - rr;
            for (int i = 0; i <= arches; i++)
            {
                float x = -hl + i * Span;
                b.Box(0, new Vector3(x, (DeckY - 1f) * 0.5f, 0), new Vector3(2f * PierHalf, DeckY + 1f, Width));         // pier, ground to deck
                b.Box(1, new Vector3(x, spring - 0.15f, 0), new Vector3(2f * PierHalf + 0.3f, 0.3f, Width + 0.3f));    // impost band
            }
            for (int i = 0; i < arches; i++)
            {
                float xc = -hl + (i + 0.5f) * Span;
                const int seg = 14;
                for (int k = 0; k < seg; k++)
                {
                    float a0 = Mathf.PI * k / seg, a1 = Mathf.PI * (k + 1) / seg;
                    float x0 = xc - rr * Mathf.Cos(a0), y0 = spring + rr * Mathf.Sin(a0), x1 = xc - rr * Mathf.Cos(a1), y1 = spring + rr * Mathf.Sin(a1);
                    foreach (float s in new[] { -1f, 1f })   // spandrel walls, arch to deck
                        b.Poly4(0, new Vector3(x0, y0, s * hw), new Vector3(x1, y1, s * hw), new Vector3(x1, DeckY, s * hw), new Vector3(x0, DeckY, s * hw), Vector3.forward * s);
                    Vector3 n = new Vector3(xc - (x0 + x1) * 0.5f, spring - (y0 + y1) * 0.5f, 0).normalized;   // soffit, facing into the arch
                    b.Poly4(0, new Vector3(x0, y0, -hw), new Vector3(x1, y1, -hw), new Vector3(x1, y1, hw), new Vector3(x0, y0, hw), n);
                    // Voussoir ring standing a little proud of each face.
                    foreach (float s in new[] { -1f, 1f })
                        b.Beam(1, new Vector3(x0 - (x0 - xc) * 0.04f, y0 + (y0 - spring) * 0.04f, s * (hw + 0.06f)), new Vector3(x1 - (x1 - xc) * 0.04f, y1 + (y1 - spring) * 0.04f, s * (hw + 0.06f)), 0.4f);
                }
            }
            b.Quad(0, new Vector3(0, DeckY, 0), new Vector3(hl + PierHalf, 0, 0), new Vector3(0, 0, hw), Vector3.up);       // deck top
            foreach (float s in new[] { -1f, 1f })
            {
                b.Box(1, new Vector3(0, DeckY - 0.35f, s * (hw + 0.08f)), new Vector3(Length + 2f * PierHalf, 0.22f, 0.16f));   // string course
                b.Box(0, new Vector3(0, DeckY + 0.5f, s * (hw - 0.2f)), new Vector3(Length + 2f * PierHalf, 1f, 0.4f));        // parapet
                b.Box(1, new Vector3(0, DeckY + 1.06f, s * (hw - 0.2f)), new Vector3(Length + 2f * PierHalf, 0.12f, 0.56f));   // coping
            }
            Track(b, 2, 3, 4, -hl - PierHalf, hl + PierHalf, railY);
            Track(b, 2, 3, 4, -hl - PierHalf - TunnelDepth - 4f, -hl - PierHalf, railY);
            Track(b, 2, 3, 4, hl + PierHalf, hl + PierHalf + TunnelDepth + 4f, railY);
            Wires(b, 5, -hl - PierHalf, hl + PierHalf, railY, DeckY, hw - 0.5f, Span * 2f);
            Portal(b, 6, 7, -hl - PierHalf, -1f, railY, 12f, 9f);
            Portal(b, 6, 7, hl + PierHalf, 1f, railY, 12f, 9f);
            Emit(root.transform, "Viaduct", b, "RBI Viaduct " + root.GetInstanceID(),
                 new[] { brick, coping, m.ballast, m.sleeper, m.rail, m.wire, portalStone, m.tunnel }, true);

            var track = TrackPoints(root.transform, -hl - PierHalf, hl + PierHalf, railY, 4);
            var run = AddTrain(root, track, 3, true, m, 26f, 75f);
            SparkAndRumble(root, run, track, railY, true);
            B.Done(root, "Viaduct: 12 brick arches with parapets, rails and overhead wires, tunnel portals at both ends, and a three-car " +
                         "electric train every 75 s on the server clock (everyone sees the same train). It comes out of one tunnel and goes into " +
                         "the other. Give Rumble a looping train sound (your own or a CC0 one).");
            return root;
        }

        // ------------------------------------------------------------ the cantilever bridge

        [MenuItem(B.Menu + "Create Railway Bridge with Train", false, 23)]
        public static void CreateBridge() { CreateBridge(B.Here(), 0f); }

        /// The bridge with its middle at `at`, running along x turned by `yaw` degrees. Returns its root.
        public static GameObject CreateBridge(Vector3 at, float yaw)
        {
            var root = B.Root("RBI Railway Bridge", at);
            root.transform.rotation = Quaternion.Euler(0f, yaw, 0f);
            var m = Materials();
            const float DeckY = 14f, TowerHalf = 5f, ArmLen = 24f, TowerTop = 36f, TowerBase = 1.5f;
            float railY = DeckY + 0.45f;
            float[] towers = { -42f, 42f };
            float armEnd = 42f + TowerHalf + ArmLen;         // 71: the outer arm tips
            const float approach = 40f;                      // granite-pier girder approach either side
            float end = armEnd + approach;
            var red = B.Plain("RBI City Bridge Red", B.Hex("#a3302a"), 0.4f, 0.3f);
            var granite = B.Wall("Bridge Granite", B.Hex("#6c6763"), 0.45f);
            var navRed = B.Glow("Nav Red", B.Hex("#ff2a2a"), 3f);
            var portalStone = B.Wall("Portal Stone", B.Hex("#5e5853"), 0.5f);

            // Submeshes: 0 red steel, 1 granite, 2 ballast, 3 sleepers, 4 rails, 5 nav lamps, 6 portal stone, 7 tunnel.
            var b = new B.Builder(8);
            foreach (float xc in towers) Tower(b, xc, DeckY, TowerHalf, ArmLen, TowerTop, TowerBase);
            // The suspended truss span between the two inner arm tips.
            Truss(b, -(42f - TowerHalf - ArmLen), 42f - TowerHalf - ArmLen, DeckY);
            // Deck girder end to end, with side plates.
            b.Box(0, new Vector3(0, DeckY - 0.5f, 0), new Vector3(2f * end, 1f, 6f), true);
            foreach (float s in new[] { -1f, 1f }) b.Box(0, new Vector3(0, DeckY + 0.2f, s * 2.98f), new Vector3(2f * end, 1f, 0.12f));
            // Granite approach piers.
            for (float x = armEnd + approach / 3f; x < end - 1f; x += approach / 3f)
                foreach (float s in new[] { -1f, 1f })
                    b.Box(1, new Vector3(s * x, (DeckY - 1f - 1.6f) * 0.5f, 0), new Vector3(2.4f, DeckY - 1f + 1.6f, 5.4f), true);
            // Nav lamps on the tower heads.
            foreach (float xc in towers)
                foreach (float sx in new[] { -1f, 1f }) foreach (float sz in new[] { -1f, 1f })
                    b.Box(5, TowerCol(xc, sx, sz, TowerTop + 0.9f, DeckY, TowerHalf, TowerTop, TowerBase), new Vector3(0.5f, 0.5f, 0.5f));
            Track(b, 2, 3, 4, -end, end, railY);
            Track(b, 2, 3, 4, -end - TunnelDepth - 4f, -end, railY);
            Track(b, 2, 3, 4, end, end + TunnelDepth + 4f, railY);
            Portal(b, 6, 7, -end, -1f, railY, 14f, 12f);
            Portal(b, 6, 7, end, 1f, railY, 14f, 12f);
            Emit(root.transform, "Bridge", b, "RBI Railway Bridge " + root.GetInstanceID(),
                 new[] { red, granite, m.ballast, m.sleeper, m.rail, navRed, portalStone, m.tunnel }, true);

            var track = TrackPoints(root.transform, -end, end, railY, 6);
            var run = AddTrain(root, track, 3, false, m, 38f, 160f);
            SparkAndRumble(root, run, track, railY, false);
            B.Done(root, "Railway bridge: two red steel cantilever towers with curved arms, a truss span between them, granite approach " +
                         "piers and tunnel portals at both ends, after Harborlight Loft's bridge. A three-car train crosses every 160 s on the " +
                         "server clock. Put your water at y 0; the caissons stand in it. Give Rumble a looping train sound.");
            return root;
        }

        // A tower column point at height y, tapering in as it rises. sx: along the bridge (x), sz: across it (z).
        static Vector3 TowerCol(float xc, float sx, float sz, float y, float deckY, float half, float top, float baseY)
        {
            float t = Mathf.Clamp01((y - baseY) / (top - baseY));
            return new Vector3(xc + sx * Mathf.Lerp(half, 2.5f, t), y, sz * Mathf.Lerp(9f, 3.5f, t));
        }

        static void Tower(B.Builder b, float xc, float deckY, float half, float armLen, float top, float baseY)
        {
            float[] s2 = { -1f, 1f };
            float[] lv = { baseY + 0.6f, deckY - 1.3f, (deckY + top) * 0.5f, top - 0.3f };
            System.Func<float, float, float, Vector3> P = (sx, sz, y) => TowerCol(xc, sx, sz, y, deckY, half, top, baseY);
            foreach (float sx in s2) foreach (float sz in s2) b.Cyl(0, (P(sx, sz, baseY) + P(sx, sz, top + 0.6f)) * 0.5f, P(sx, sz, top + 0.6f) - P(sx, sz, baseY), 0.32f, Vector3.Distance(P(sx, sz, baseY), P(sx, sz, top + 0.6f)) * 0.5f, 8, false);
            foreach (float y in lv)
            {
                b.Beam(0, P(-1, -1, y), P(1, -1, y), 0.4f); b.Beam(0, P(1, -1, y), P(1, 1, y), 0.4f);
                b.Beam(0, P(1, 1, y), P(-1, 1, y), 0.4f); b.Beam(0, P(-1, 1, y), P(-1, -1, y), 0.4f);
            }
            for (int l = 0; l + 1 < lv.Length; l++)
            {
                float ya = lv[l], yb = lv[l + 1];
                foreach (float sz in s2) { b.Beam(0, P(-1, sz, ya), P(1, sz, yb), 0.3f); b.Beam(0, P(1, sz, ya), P(-1, sz, yb), 0.3f); }   // side faces
                if (l == 1) continue;                                                                                                   // the train runs through here
                foreach (float sx in s2) { b.Beam(0, P(sx, -1, ya), P(sx, 1, yb), 0.3f); b.Beam(0, P(sx, 1, ya), P(sx, -1, yb), 0.3f); }
            }
            // Cantilever arms both ways: a curved compression chord up to the deck tip, a top tie, posts and diagonals.
            foreach (float sx in s2)
            {
                var low = new Vector3[2]; var high = new Vector3[2];
                for (int k = 0; k < 2; k++)
                {
                    float sz = k == 0 ? -1f : 1f;
                    Vector3 b0 = P(sx, sz, baseY), t0 = P(sx, sz, top);
                    Vector3 tip = new Vector3(xc + sx * (half + armLen), deckY - 1.2f, sz * 3.3f), tipTop = new Vector3(tip.x, deckY + 0.5f, tip.z);
                    // Long arms that narrow towards the tip, with a gentle sweep up to it, as on the Forth Bridge.
                    Vector3 ctrl = new Vector3(xc + sx * (half + armLen * 0.55f), baseY + 2.5f, sz * 6.2f);
                    System.Func<float, Vector3> Bz = t => (1f - t) * (1f - t) * b0 + 2f * (1f - t) * t * ctrl + t * t * tip;
                    for (int j = 0; j < 6; j++) b.Beam(0, Bz(j / 6f), Bz((j + 1) / 6f), 0.55f);
                    b.Beam(0, t0, tipTop, 0.45f);
                    b.Beam(0, P(sx, sz, deckY - 1.3f), tip, 0.35f);
                    const int panels = 4;
                    for (int j = 1; j <= panels; j++)
                    {
                        Vector3 bj = Bz(j / (float)panels), tj = Vector3.Lerp(t0, tipTop, j / (float)panels);
                        if (j < panels) b.Beam(0, bj, tj, 0.3f);
                        b.Beam(0, Bz((j - 1) / (float)panels), tj, 0.28f);
                    }
                    low[k] = Bz(1f / panels); high[k] = Vector3.Lerp(t0, tipTop, 1f / panels);
                }
                b.Beam(0, low[0], low[1], 0.28f); b.Beam(0, high[0], high[1], 0.28f);   // bracing across, below the deck and above the train
            }
            // Granite caissons under the columns.
            foreach (float sx in s2) foreach (float sz in s2)
            {
                Vector3 c = P(sx, sz, baseY);
                b.Cyl(1, new Vector3(c.x, (baseY - 0.3f - 1.6f) * 0.5f, c.z), Vector3.up, 2f, (baseY - 0.3f + 1.6f) * 0.5f, 12);
                b.Cyl(1, new Vector3(c.x, baseY - 0.1f, c.z), Vector3.up, 2.25f, 0.2f, 12);
            }
            // A short mast with a lamp on top of the tower.
            b.Beam(0, new Vector3(xc, top - 0.3f, 0), new Vector3(xc, top + 3.2f, 0), 0.12f);
            b.Box(5, new Vector3(xc, top + 3.45f, 0), new Vector3(0.45f, 0.45f, 0.45f));
        }

        // A Warren truss: bottom chord at deck level, top chord above the train, diagonals between them.
        static void Truss(B.Builder b, float xs, float xe, float deckY)
        {
            float yb = deckY - 1.2f, yt = deckY + 5.6f;
            const int panels = 5;
            foreach (float sz in new[] { -1f, 1f })
            {
                float z = sz * 3.3f;
                b.Beam(0, new Vector3(xs, yb, z), new Vector3(xe, yb, z), 0.35f);
                float p = (xe - xs) / panels;
                b.Beam(0, new Vector3(xs + p * 0.5f, yt, z), new Vector3(xe - p * 0.5f, yt, z), 0.32f);
                for (int i = 0; i < panels; i++)
                {
                    float xa = xs + p * i, xm = xa + p * 0.5f, xb = xa + p;
                    b.Beam(0, new Vector3(xa, yb, z), new Vector3(xm, yt, z), 0.25f);
                    b.Beam(0, new Vector3(xm, yt, z), new Vector3(xb, yb, z), 0.25f);
                }
            }
            for (int i = 0; i < panels; i++)
            {
                float xm = xs + (xe - xs) * (i + 0.5f) / panels;
                b.Beam(0, new Vector3(xm, yt, -3.3f), new Vector3(xm, yt, 3.3f), 0.22f);
            }
        }
    }
}
#endif
