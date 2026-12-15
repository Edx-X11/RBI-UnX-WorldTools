// RBI Harborlight Loft: the relay station and its power line, by Maddie/Matta (E_DX). MIT licence: see LICENSE.md in the package.
// Ported from the original world's builders (CozyPass8RelayBuild, CozyPass9PowerLine).
//   Relay Station  on the summit of the map-left headland (about x 134, z -42): a 30 m tapering four-leg lattice mast in red and
//                  cream bands with a dish at two-thirds height and two whips, a concrete hut with a door, an amber window and the
//                  RBI RELAY 01 sign, and a red beacon on top that pulses every 3 s (an Animator on its own material; local, no Udon).
//   Power Line     nine wooden poles (crossarm, two insulators) from the hut down the headland's flank, across the road and the
//                  park's edge to the town, with two sagging cables per span and a service drop to the hut.
// Both keep the original x/z and find their ground on this package's coast and hills when they are built, so build the
// Coastline, the Hills and the Promenade first (Build Harborlight Loft does). Scenery only: no colliders, no lights, no sync.
#if UNITY_EDITOR
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;
using UnityEngine.Rendering;
using static RBI.Harborlight.HL;

namespace RBI.Harborlight
{
    public static partial class RBIHarborlightBuilder
    {
        static readonly Vector3 RelayNominal = new Vector3(134f, 39.85f, -42f);
        const float RelayYaw = -91.3f, MastH = 30f, MastBase = 1.5f, MastTop = 0.5f, MastLeg = 0.30f, MastRing = 0.16f, MastBrace = 0.12f, MastPole = 3.0f, BeaconR = 0.96f;
        const int MastBands = 9;
        static readonly Vector3 HutLocal = new Vector3(4.3f, 0f, 0f);

        // The original poles (x, z), from the hut to the town; pole 1 moves with the station if its site moves.
        static readonly Vector2[] PolesXZ =
        {
            new Vector2(128.24f, -34.37f), new Vector2(118.34f, -23.69f), new Vector2(112.09f, -16.43f), new Vector2(102.24f, -7.17f),
            new Vector2(93.12f, 1.42f), new Vector2(83.31f, 9.27f), new Vector2(89.0f, 23.0f), new Vector2(94.0f, 36.0f), new Vector2(97.71f, 48.43f),
        };
        static readonly float[] PolesFallbackY = { 39.96f, 20.9f, 18.82f, 14.11f, 9.26f, LandY, LandY, LandY + 0.05f, LandY + 0.05f };
        const float PoleH = 8f, PoleBury = 1.2f, ArmY = 7.35f, ArmHalf = 1.05f, InsX = 0.85f, InsH = 0.22f, PoleRBase = 0.17f, PoleRTop = 0.14f, CableR = 0.06f;

        static Color HexC(string h) { ColorUtility.TryParseHtmlString(h, out Color c); return c; }

        /// A ground probe over what is already built (coast, hills, promenade, park).
        static GroundProbe BuiltGround()
        {
            var meshes = new List<GameObject>();
            Transform root = Root();
            foreach (string part in new[] { "Coastline", "Hills and Road Tunnels", "Quay and Promenade", "Founders' Green", "Lighthouse Island" })
            {
                Transform t = root.Find(part);
                if (t != null) meshes.AddRange(t.GetComponentsInChildren<MeshFilter>(true).Select(f => f.gameObject).Where(go => !SkipForGround.Any(k => go.name.Contains(k))));
            }
            return new GroundProbe(meshes.ToArray());
        }

        // Things standing on the ground, not ground: never probed.
        static readonly string[] SkipForGround = { "Tree", "Lamp", "Light", "Bench", "Bandstand", "Sign", "Post", "Flower", "Rail", "Hedge", "Foam", "Beam" };

        static IEnumerable<Vector2> RelayFootprint()
        {
            for (float x = -1.8f; x <= 1.81f; x += 0.9f) for (float z = -1.8f; z <= 1.81f; z += 0.9f) yield return new Vector2(x, z);
            for (float x = 2.0f; x <= 6.61f; x += 0.92f) for (float z = -1.8f; z <= 1.81f; z += 0.9f) yield return new Vector2(x, z);
        }

        struct RelaySite { public Vector3 mast; public float range, legMax, legMin, hutMin; public bool ok; }

        /// The highest fairly flat spot (footprint range under 1.6 m) within 14 m of the original site; the original spot if none is found.
        static RelaySite FindRelaySite(GroundProbe g)
        {
            Quaternion q = Quaternion.Euler(0f, RelayYaw, 0f);
            RelaySite best = new RelaySite(); float bestMean = float.MinValue;
            for (float dx = -14f; dx <= 14f; dx += 1f)
                for (float dz = -14f; dz <= 14f; dz += 1f)
                {
                    Vector3 c = new Vector3(RelayNominal.x + dx, 0f, RelayNominal.z + dz);
                    float sum = 0f, mn = float.MaxValue, mx = float.MinValue, hutMin = float.MaxValue, legMax = float.MinValue, legMin = float.MaxValue; int n = 0; bool ok = true;
                    foreach (Vector2 p in RelayFootprint())
                    {
                        Vector3 w = c + q * new Vector3(p.x, 0f, p.y);
                        float y = g.H(w.x, w.z, float.NaN);
                        if (float.IsNaN(y) || y < 6f) { ok = false; break; }
                        sum += y; n++; mn = Mathf.Min(mn, y); mx = Mathf.Max(mx, y);
                        if (p.x >= 2.0f) hutMin = Mathf.Min(hutMin, y);
                        if (Mathf.Abs(Mathf.Abs(p.x) - 1.8f) < 0.01f && Mathf.Abs(Mathf.Abs(p.y) - 1.8f) < 0.01f) { legMax = Mathf.Max(legMax, y); legMin = Mathf.Min(legMin, y); }
                    }
                    if (!ok || mx - mn > 1.6f) continue;
                    float mean = sum / n - 0.05f * new Vector2(dx, dz).magnitude;   // prefer the original spot when heights are close
                    if (mean > bestMean) { bestMean = mean; best = new RelaySite { mast = new Vector3(c.x, legMax, c.z), range = mx - mn, legMax = legMax, legMin = legMin, hutMin = hutMin, ok = true }; }
                }
            if (!best.ok) best = new RelaySite { mast = RelayNominal, range = 0.6f, legMax = RelayNominal.y, legMin = RelayNominal.y - 0.6f, hutMin = RelayNominal.y - 0.96f, ok = false };
            return best;
        }

        static Vector3 MastCorner(int i, float y)
        {
            float w = Mathf.Lerp(MastBase, MastTop, Mathf.Clamp01(y / MastH)), sx = (i == 0 || i == 3) ? -1 : 1, sz = (i < 2) ? -1 : 1;
            return new Vector3(sx * w, y, sz * w);
        }

        static void SqBeam(MeshBuilder b, Vector3 a, Vector3 c, float w) => Rod(b, a, c, w * 0.7071f, 4);

        [MenuItem(Menu + "Relay Station and Power Line", false, 36)]
        public static void Relay()
        {
            var part = Part("Relay Station and Power Line").transform;
            Color red = HexC("#C8414B"), cream = HexC("#F3E6D3"), espresso = HexC("#241A17");
            Material mRed = Std("Mat_Relay_MastRed", red, 0.35f, 0.2f, null), mCream = Std("Mat_Relay_MastCream", cream, 0.35f, 0.2f, null);
            Material mSteel = Std("Mat_Relay_DarkSteel", new Color(0.16f, 0.16f, 0.17f), 0.4f, 0.6f, null), mDish = Std("Mat_Relay_DishGrey", new Color(0.72f, 0.73f, 0.74f), 0.2f, 0f, null);
            Material mConcrete = Std("Mat_Relay_Concrete", new Color(0.55f, 0.54f, 0.52f), 0.1f, 0f, null), mEsp = Std("Mat_Relay_Espresso", espresso, 0.3f, 0f, null);
            Material mWin = Std("Mat_Relay_AmberWindow", HexC("#E0A458"), 0.6f, 0f, null);
            Emissive(mWin, new Color(1.2f, 0.75f, 0.35f), null);
            Material mBeacon = Std("Mat_Relay_Beacon", new Color(0.6f, 0.04f, 0.04f), 0.5f, 0f, null);
            Emissive(mBeacon, new Color(40f, 0.12f, 0.12f), null);
            Material mWood = Std("Mat_PowerLine_WeatheredWood", HexC("#3B3129"), 0.08f, 0f, null), mIns = Std("Mat_PowerLine_Insulator", HexC("#A9B3AC"), 0.55f, 0f, null);
            Material mCable = Std("Mat_PowerLine_Cable", HexC("#151414"), 0.3f, 0f, null);

            RelaySite site; float[] poleY = new float[PolesXZ.Length];
            Vector2 shift;
            using (GroundProbe g = BuiltGround())
            {
                site = FindRelaySite(g);
                shift = new Vector2(site.mast.x - RelayNominal.x, site.mast.z - RelayNominal.z);
                for (int i = 0; i < PolesXZ.Length; i++)
                {
                    Vector2 p = PolesXZ[i] + (i == 0 ? shift : Vector2.zero);
                    poleY[i] = g.H(p.x, p.y, PolesFallbackY[i]);
                }
            }

            // ---- the station
            var st = new GameObject("Relay Station").transform;
            st.SetParent(part, false);
            st.SetPositionAndRotation(site.mast, Quaternion.Euler(0f, RelayYaw, 0f));
            float legExtra = (site.legMax - site.legMin) + 0.6f, bh = MastH / MastBands;
            var mast = new Multi(); MeshBuilder mb = mast.mb;
            mast.Use(mRed); for (int i = 0; i < 4; i++) { Vector3 top = MastCorner(i, 0f); SqBeam(mb, top + Vector3.down * legExtra, top, MastLeg + 0.02f); }
            for (int k = 0; k < MastBands; k++)
            {
                mast.Use(k % 2 == 0 ? mRed : mCream);
                float y0 = k * bh, y1 = (k + 1) * bh;
                for (int i = 0; i < 4; i++)
                {
                    int j = (i + 1) % 4;
                    SqBeam(mb, MastCorner(i, y0), MastCorner(i, y1), MastLeg);
                    SqBeam(mb, MastCorner(i, y1), MastCorner(j, y1), MastRing);
                    SqBeam(mb, MastCorner(i, y0), MastCorner(j, y1), MastBrace);
                    SqBeam(mb, MastCorner(j, y0), MastCorner(i, y1), MastBrace);
                }
            }
            mast.Use(mRed);
            for (int i = 0; i < 4; i++) SqBeam(mb, MastCorner(i, 0.35f), MastCorner((i + 1) % 4, 0.35f), MastRing);
            mb.Box(new Vector3(0, MastH + 0.05f, 0), new Vector3(MastTop * 2 + 0.3f, 0.1f, MastTop * 2 + 0.3f));
            mast.Use(mSteel);
            SqBeam(mb, new Vector3(0, MastH + 0.1f, 0), new Vector3(0, MastH + 0.1f + MastPole, 0), 0.12f);
            Vector3 c0 = MastCorner(0, MastH), c2 = MastCorner(2, MastH);
            SqBeam(mb, c0 + Vector3.up * 0.1f, c0 + new Vector3(-0.07f, 3.0f, -0.07f), 0.06f);
            SqBeam(mb, c2 + Vector3.up * 0.1f, c2 + new Vector3(0.07f, 3.0f, 0.07f), 0.06f);
            // The dish, at two-thirds height on the loft-facing side, aimed 35° aside so it reads as a dish.
            float dishY = MastH * 2f / 3f, dw = Mathf.Lerp(MastBase, MastTop, dishY / MastH);
            Quaternion aim = Quaternion.Euler(-8f, 35f, 0f);
            Vector3 mount = new Vector3(0, dishY, dw), centre = mount + aim * new Vector3(0, 0, 0.7f), fwd = aim * Vector3.forward;
            SqBeam(mb, mount, centre, 0.16f);
            SqBeam(mb, centre, centre + fwd * 0.95f, 0.06f);
            mast.Use(mDish);
            const int seg = 16; const float R = 1.15f, depth = 0.36f;
            var rim = new Vector3[seg]; var mid = new Vector3[seg];
            for (int i = 0; i < seg; i++)
            {
                float a = i * Mathf.PI * 2 / seg; Vector3 rad = aim * new Vector3(Mathf.Cos(a), Mathf.Sin(a), 0);
                rim[i] = centre + rad * R + fwd * depth; mid[i] = centre + rad * (R * 0.55f) + fwd * (depth * 0.3f);
            }
            for (int i = 0; i < seg; i++)
            {
                int j = (i + 1) % seg;
                foreach (Vector3 nrm in new[] { fwd, -fwd })   // both faces
                {
                    int cc = mb.Vert(centre, nrm, Vector2.zero), a1 = mb.Vert(mid[i], nrm, Vector2.zero), a2 = mb.Vert(mid[j], nrm, Vector2.zero);
                    int r1 = mb.Vert(rim[i], nrm, Vector2.zero), r2 = mb.Vert(rim[j], nrm, Vector2.zero);
                    mb.Tri(cc, a1, a2); mb.Quad(a1, r1, r2, a2);
                }
            }
            GameObject mastGo = EmitFar(mast, st, "HL_Relay_Mast");

            // The hut: floor set on the lowest ground under it, walls run down into the hill.
            float hutFloor = Mathf.Min(site.hutMin + 0.05f, site.legMax), sink = 0.6f + site.range;
            var hut = new Multi(); MeshBuilder hb = hut.mb;
            const float W = 4f, D = 3f, Hh = 2.5f, fz = D * 0.5f;
            var hutT = new GameObject("Relay Hut").transform;
            hutT.SetParent(st, false); hutT.localPosition = HutLocal + Vector3.up * (hutFloor - site.legMax);
            hut.Use(mConcrete); hb.Box(new Vector3(0, (Hh - sink) * 0.5f, 0), new Vector3(W, Hh + sink, D)); hb.Box(new Vector3(0, Hh + 0.09f, 0), new Vector3(W + 0.3f, 0.18f, D + 0.3f));
            hut.Use(mEsp); hb.Box(new Vector3(-1.0f, 1.0f, fz + 0.02f), new Vector3(0.9f, 2.0f, 0.04f)); hb.Box(new Vector3(1.05f, 1.2f, fz + 0.04f), new Vector3(0.7f, 0.05f, 0.08f));
            hb.Box(new Vector3(0.75f, 2.12f, fz + 0.025f), new Vector3(1.36f, 0.36f, 0.03f));
            hut.Use(mWin); hb.Box(new Vector3(1.05f, 1.45f, fz + 0.015f), new Vector3(0.6f, 0.45f, 0.03f));
            GameObject hutGo = EmitFar(hut, hutT, "HL_Relay_Hut");
            // Adding TextMeshPro swaps the Transform for a RectTransform, so keep the GameObject, not the Transform.
            var sign = new GameObject("RBI RELAY 01");
            sign.transform.SetParent(hutT, false); sign.transform.localPosition = new Vector3(0.75f, 2.12f, fz + 0.045f); sign.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
            var tmp = sign.AddComponent<TextMeshPro>();
            tmp.text = "RBI RELAY 01"; tmp.alignment = TextAlignmentOptions.Center; tmp.color = cream;
            tmp.enableAutoSizing = true; tmp.fontSizeMin = 0.1f; tmp.fontSizeMax = 3f; tmp.rectTransform.sizeDelta = new Vector2(1.22f, 0.24f);
            sign.GetComponent<MeshRenderer>().shadowCastingMode = ShadowCastingMode.Off;

            // The beacon: a sphere on the top pole whose emission pulses (fade up 0.3 s, on to 1.5 s, down 0.3 s, off to 3 s).
            var bc = new Multi(); bc.Use(mBeacon).Sphere(Vector3.zero, BeaconR, 10);
            var beaconT = new GameObject("Relay Beacon").transform;
            beaconT.SetParent(st, false); beaconT.localPosition = new Vector3(0, MastH + 0.1f + MastPole + BeaconR * 0.85f, 0);
            GameObject beacon = EmitGlow(bc, beaconT, "HL_Relay_Beacon");
            GameObjectUtility.SetStaticEditorFlags(beacon, 0);
            beacon.AddComponent<Animator>().runtimeAnimatorController = BeaconController();

            // ---- the power line
            var line = new GameObject("Power Line").transform;
            line.SetParent(part, false);
            var poles = new Multi(); MeshBuilder pb = poles.mb; var cables = new Multi(); MeshBuilder cb = cables.mb;
            var pos = new Vector3[PolesXZ.Length];
            for (int i = 0; i < pos.Length; i++) { Vector2 p = PolesXZ[i] + (i == 0 ? shift : Vector2.zero); pos[i] = new Vector3(p.x, poleY[i], p.y); }
            var tops = new Vector3[pos.Length, 2];
            for (int i = 0; i < pos.Length; i++)
            {
                Vector3 dir = (i == 0 ? pos[1] - pos[0] : i == pos.Length - 1 ? pos[i] - pos[i - 1] : (pos[i + 1] - pos[i - 1]));
                dir.y = 0f;
                Matrix4x4 at = Matrix4x4.TRS(pos[i], Quaternion.LookRotation(dir.normalized, Vector3.up), Vector3.one);   // crossarm across the line
                pb.Push(at, () =>
                {
                    poles.Use(mWood);
                    pb.Push(Matrix4x4.Translate(new Vector3(0, -PoleBury, 0)), () => pb.Cylinder(PoleRBase, PoleRTop, 0f, PoleH + PoleBury, 6, true));
                    pb.Box(new Vector3(0, ArmY, PoleRTop + 0.06f), new Vector3(ArmHalf * 2f, 0.12f, 0.12f));
                    SqBeam(pb, new Vector3(-0.62f, ArmY - 0.05f, PoleRTop + 0.06f), new Vector3(0, ArmY - 0.62f, PoleRTop + 0.03f), 0.06f);
                    SqBeam(pb, new Vector3(0.62f, ArmY - 0.05f, PoleRTop + 0.06f), new Vector3(0, ArmY - 0.62f, PoleRTop + 0.03f), 0.06f);
                    poles.Use(mIns);
                    foreach (int s in new[] { -1, 1 }) pb.Push(Matrix4x4.Translate(new Vector3(s * InsX, 0, PoleRTop + 0.06f)), () => pb.Cylinder(0.06f, 0.045f, ArmY + 0.06f, ArmY + 0.06f + InsH, 6, true));
                });
                for (int s = 0; s < 2; s++) tops[i, s] = at.MultiplyPoint3x4(new Vector3((s == 0 ? -1 : 1) * InsX, ArmY + 0.06f + InsH, PoleRTop + 0.06f));
            }
            cables.Use(mCable);
            for (int i = 0; i + 1 < pos.Length; i++)
                for (int s = 0; s < 2; s++) Cable(cb, tops[i, s], tops[i + 1, s], CableR);
            // The service drop: pole 1's nearer insulator to the hut's top corner.
            Vector3 hutCorner = hutT.TransformPoint(new Vector3(-W * 0.5f, Hh - 0.2f, -D * 0.5f + 0.3f));
            Vector3 from = (tops[0, 0] - hutCorner).sqrMagnitude < (tops[0, 1] - hutCorner).sqrMagnitude ? tops[0, 0] : tops[0, 1];
            Cable(cb, from, hutCorner, CableR * 0.8f);
            EmitFar(poles, line, "HL_PowerLine_Poles");
            EmitFar(cables, line, "HL_PowerLine_Cables");

            Done(part.gameObject, "Relay Station and Power Line: the red-and-cream lattice mast with its dish, hut and pulsing beacon " +
                                  (site.ok ? "at (" + site.mast.x.ToString("0") + ", " + site.mast.y.ToString("0.0") + ", " + site.mast.z.ToString("0") + ")" :
                                             "at the original spot - no built headland was found under it: build the Coastline and Hills first, then this again") +
                                  ", and nine power poles with sagging cables down to the town.");
        }

        /// A sagging cable (a triangular tube), about 0.5 m of droop on a 13 m span.
        static void Cable(MeshBuilder b, Vector3 a, Vector3 c, float r)
        {
            float L = (c - a).magnitude, sag = 0.022f * L + 0.22f;
            const int n = 6;
            Vector3 prev = a;
            for (int i = 1; i <= n; i++)
            {
                float t = i / (float)n;
                Vector3 p = Vector3.Lerp(a, c, t) + Vector3.down * (4f * sag * t * (1f - t));
                Rod(b, prev, p, r, 3);
                prev = p;
            }
        }

        static RuntimeAnimatorController BeaconController()
        {
            string dir = Gen + "/Animations";
            EnsureFolder(dir);
            string cp = dir + "/HL_Relay_BeaconPulse.anim", ap = dir + "/HL_Relay_BeaconPulse.controller";
            var clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(cp);
            if (clip == null) { clip = new AnimationClip { name = "HL_Relay_BeaconPulse" }; AssetDatabase.CreateAsset(clip, cp); }
            clip.ClearCurves();
            float[] t = { 0f, 0.3f, 1.5f, 1.8f, 3f }, a = { 0f, 1f, 1f, 0f, 0f };
            string[] ch = { "r", "g", "b", "a" };
            Color peak = new Color(40f, 0.12f, 0.12f, 1f);
            for (int c = 0; c < 4; c++)
            {
                var curve = new AnimationCurve();
                for (int i = 0; i < t.Length; i++) curve.AddKey(new Keyframe(t[i], c == 3 ? 1f : peak[c] * a[i]));
                for (int i = 0; i < curve.length; i++) { AnimationUtility.SetKeyLeftTangentMode(curve, i, AnimationUtility.TangentMode.Linear); AnimationUtility.SetKeyRightTangentMode(curve, i, AnimationUtility.TangentMode.Linear); }
                clip.SetCurve("", typeof(MeshRenderer), "material._EmissionColor." + ch[c], curve);
            }
            var settings = AnimationUtility.GetAnimationClipSettings(clip); settings.loopTime = true; AnimationUtility.SetAnimationClipSettings(clip, settings);
            EditorUtility.SetDirty(clip);
            var ctrl = AssetDatabase.LoadAssetAtPath<AnimatorController>(ap) ?? AnimatorController.CreateAnimatorControllerAtPath(ap);
            AnimatorStateMachine sm = ctrl.layers[0].stateMachine;
            AnimatorState state = sm.states.Select(s => s.state).FirstOrDefault(s => s.name == "Pulse") ?? sm.AddState("Pulse");
            state.motion = clip; sm.defaultState = state;
            EditorUtility.SetDirty(ctrl);
            AssetDatabase.SaveAssets();
            return ctrl;
        }
    }
}
#endif
