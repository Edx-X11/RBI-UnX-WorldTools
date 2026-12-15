// RBI Harborlight Loft: the pavilion roofs, by Maddie/Matta (E_DX). MIT licence: see LICENSE.md in the package. Ported from the
// original world's roof builder (CozyHarbourLayoutStepsRoofs): a tar and gravel layer and galvanised flashing on each roof, an HVAC
// unit and vents on all three, the "HARBORLIGHT LOFT" sign and a hatch on the lobby, a satellite dish with its cable tray and a TV
// aerial on the Media Lounge, a skylight, plant pots and string lights on the Bedroom.
#if UNITY_EDITOR
using System;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using static RBI.Harborlight.HL;

namespace RBI.Harborlight
{
    public static partial class RBIHarborlightBuilder
    {
        sealed class RoofMats { public Material gravel, flashing, plant, steel, glass, terracotta, soil, leaf, glow; }
        sealed class RoofInfo { public float memY, capY; public Rect inner, cap; }

        static RoofMats RoofMaterials()
        {
            Mats hm = Materials();
            var rm = new RoofMats
            {
                gravel = Std("Mat_Roof_TarGravel", Color.white, 0.12f, 0f, GravelTex()),
                flashing = Std("Mat_Roof_GalvanisedFlashing", new Color(0.56f, 0.58f, 0.60f), 0.45f, 0.6f, null),
                plant = Std("Mat_Roof_PlantGrey", new Color(0.62f, 0.63f, 0.62f), 0.35f, 0.3f, null),
                steel = Std("Mat_Roof_DarkSteel", new Color(0.07f, 0.07f, 0.08f), 0.4f, 0.5f, null),
                glass = Std("Mat_Roof_SkylightDarkGlass", new Color(0.05f, 0.065f, 0.08f), 0.95f, 0.2f, null),
                terracotta = Std("Mat_Roof_Terracotta", new Color(0.56f, 0.29f, 0.19f), 0.25f, 0f, null),
                soil = Std("Mat_Roof_PotSoil", new Color(0.15f, 0.11f, 0.08f), 0.05f, 0f, null),
                leaf = Std("Mat_Roof_LeafSage", new Color(0.35f, 0.45f, 0.30f), 0.15f, 0f, null),
                glow = hm.glow,
            };
            foreach (Material x in new[] { rm.gravel, rm.flashing, rm.plant, rm.steel, rm.terracotta, rm.soil, rm.leaf }) { x.enableInstancing = true; EditorUtility.SetDirty(x); }
            return rm;
        }

        /// 256 tileable tar and gravel.
        static Texture2D GravelTex()
        {
            const int N = 256;
            var px = new Color[N * N];
            for (int y = 0; y < N; y++)
                for (int x = 0; x < N; x++)
                {
                    float u = x / (float)N, v = y / (float)N;
                    float n = TF(u, v, 8, 3, 81), g = TF(u, v, 64, 2, 82), s = Hash(x, y, 83);
                    float tone = 0.13f + 0.05f * n + (g > 0.55f ? (g - 0.55f) * 0.5f : 0f) + (s > 0.93f ? 0.08f : 0f) - (s < 0.05f ? 0.04f : 0f);
                    px[y * N + x] = new Color(tone, tone * 0.99f, tone * 1.03f, 1f);
                }
            return SaveTex("Tex_Roof_TarGravel", N, N, px, TextureWrapMode.Repeat, false);
        }

        /// A pavilion's roof, from its cladding: the membrane's top, the parapet cap's top, inside the parapet, and the cap's outline.
        static RoofInfo RoofOf(Pavilion p)
        {
            float o = CladOff + Clad, rx0 = p.x0 - o, rx1 = p.x1 + o, rz0 = p.z0 - o, rz1 = p.z1 + o;
            float px0 = rx0 - 0.01f, px1 = rx1 + 0.01f, pz0 = rz0 - 0.01f, pz1 = rz1 + 0.01f;
            const float pw = 0.16f;
            return new RoofInfo
            {
                memY = p.roofTop + 0.044f, capY = p.roofTop + 0.36f + 0.04f,
                inner = Rect.MinMaxRect(px0 + pw, pz0 + pw, px1 - pw, pz1 - pw),
                cap = Rect.MinMaxRect(px0 - 0.03f, pz0 - 0.03f, px1 + 0.03f, pz1 + 0.03f),
            };
        }

        [MenuItem(Menu + "Pavilion Roofs", false, 32)]
        public static void Roofs()
        {
            var part = Part("Pavilion Roofs").transform;
            RoofMats rm = RoofMaterials();
            foreach (string n in new[] { "HL_Roof_HVAC", "HL_Roof_VentPipe", "HL_Roof_MushroomVent", "HL_Roof_PlantPot" })
                AssetDatabase.DeleteAsset(Gen + "/Meshes/" + n + ".asset");      // shared props are made afresh on every build
            var hv = new Multi(); Hvac(hv, rm); var vp = new Multi(); VentPipe(vp, rm); var mv = new Multi(); MushroomVent(mv, rm); var pt = new Multi(); Pot(pt, rm);
            for (int pi = 0; pi < LoftPavilions.Length; pi++)
            {
                Pavilion p = LoftPavilions[pi];
                RoofInfo roof = RoofOf(p);
                Transform rt = Child(part, p.name + " Roof");
                Vector2 c = roof.inner.center;
                float y = roof.memY + 0.03f;
                Func<float, float, Vector3> P = (x, z) => new Vector3(c.x + x, y, c.y + z);
                var rf = new Multi();
                BX(rf.Use(rm.gravel), roof.inner.xMin + 0.004f, roof.inner.xMax - 0.004f, roof.memY + 0.004f, y, roof.inner.yMin + 0.004f, roof.inner.yMax - 0.004f);
                EmitNear(rf, rt, "HL_Roof_" + pi + "_TarGravel", true);
                var fl = new Multi();
                MeshBuilder fb = fl.Use(rm.flashing);
                float o = 0.025f, i0 = 0.015f, y0 = roof.capY + 0.004f, y1 = roof.capY + 0.016f;
                Rect oc = roof.cap, ic = roof.inner;
                BX(fb, oc.xMin - o, oc.xMax + o, y0, y1, oc.yMin - o, ic.yMin + i0);
                BX(fb, oc.xMin - o, oc.xMax + o, y0, y1, ic.yMax - i0, oc.yMax + o);
                BX(fb, oc.xMin - o, ic.xMin + i0, y0, y1, ic.yMin + i0, ic.yMax - i0);
                BX(fb, ic.xMax - i0, oc.xMax + o, y0, y1, ic.yMin + i0, ic.yMax - i0);
                BX(fb, oc.xMin - o, oc.xMax + o, roof.capY - 0.07f, y1, oc.yMin - o - 0.01f, oc.yMin - o);
                BX(fb, oc.xMin - o, oc.xMax + o, roof.capY - 0.07f, y1, oc.yMax + o, oc.yMax + o + 0.01f);
                BX(fb, oc.xMin - o - 0.01f, oc.xMin - o, roof.capY - 0.07f, y1, oc.yMin - o, oc.yMax + o);
                BX(fb, oc.xMax + o, oc.xMax + o + 0.01f, roof.capY - 0.07f, y1, oc.yMin - o, oc.yMax + o);
                EmitNear(fl, rt, "HL_Roof_" + pi + "_Flashing", false);
                if (pi == 0)
                {
                    Inst(rt, "HVAC Unit", hv, P(1.9f, 2.3f), 0f, "HL_Roof_HVAC"); Inst(rt, "Vent Pipe", vp, P(-2.6f, 1.2f), 0f, "HL_Roof_VentPipe"); Inst(rt, "Mushroom Vent", mv, P(-1.4f, 2.9f), 0f, "HL_Roof_MushroomVent");
                    Sign(rt, rm, new Vector3(c.x, y, roof.inner.yMin + 0.4f));
                    Hatch(rt, rm, P(2.2f, -1.0f));
                }
                else if (pi == 1)
                {
                    Inst(rt, "HVAC Unit", hv, P(-1.9f, -1.0f), 90f, "HL_Roof_HVAC"); Inst(rt, "Vent Pipe", vp, P(2.6f, 2.1f), 0f, "HL_Roof_VentPipe"); Inst(rt, "Mushroom Vent", mv, P(1.3f, 2.4f), 0f, "HL_Roof_MushroomVent");
                    Dish(rt, rm, P(2.3f, -1.6f), roof);
                    Aerial(rt, rm, P(-2.7f, 2.0f));
                }
                else
                {
                    Inst(rt, "HVAC Unit", hv, P(2.2f, 1.8f), 180f, "HL_Roof_HVAC"); Inst(rt, "Vent Pipe", vp, P(-2.7f, 1.9f), 0f, "HL_Roof_VentPipe"); Inst(rt, "Mushroom Vent", mv, P(-1.6f, 2.4f), 0f, "HL_Roof_MushroomVent");
                    Skylight(rt, rm, P(-0.9f, 0.5f));
                    foreach (Vector3 pp in new[] { P(2.5f, -1.9f), P(1.75f, -2.35f), P(2.8f, -1.05f) }) Inst(rt, "Plant Pot", pt, pp, pp.x * 47f, "HL_Roof_PlantPot");
                    StringLights(rt, rm, P(-3.0f, -2.6f), P(3.0f, -2.6f));
                }
            }
            Done(part.gameObject, "Pavilion Roofs: tar and gravel with galvanised flashing on all three; an HVAC unit and two vents on each; the " +
                                  "lit HARBORLIGHT LOFT sign and a hatch on the lobby; a satellite dish with its cable tray and a TV aerial on the " +
                                  "Media Lounge; a skylight, three plant pots and string lights on the Bedroom.");
        }

        static Mesh SharedMesh(Multi k, string name)
        {
            string path = Gen + "/Meshes/" + name + ".asset";
            var have = AssetDatabase.LoadAssetAtPath<Mesh>(path);
            return have != null ? have : SaveMesh(k.mb.Build(name), name);
        }

        /// A repeated prop: one shared mesh, GPU-instanced, probe-lit.
        static GameObject Inst(Transform parent, string name, Multi k, Vector3 pos, float yaw, string mesh)
        {
            var g = new GameObject(name);
            g.transform.SetParent(parent, false);
            g.transform.SetPositionAndRotation(pos, Quaternion.Euler(0f, yaw, 0f));
            g.AddComponent<MeshFilter>().sharedMesh = SharedMesh(k, mesh);
            var r = g.AddComponent<MeshRenderer>();
            r.sharedMaterials = k.MaterialsArray();
            GameObjectUtility.SetStaticEditorFlags(g, StaticEditorFlags.OccludeeStatic | StaticEditorFlags.ReflectionProbeStatic);
            r.lightProbeUsage = LightProbeUsage.BlendProbes; r.receiveGI = ReceiveGI.LightProbes;
            return g;
        }

        static void Hvac(Multi k, RoofMats rm)
        {
            MeshBuilder b = k.Use(rm.plant);
            b.Box(new Vector3(0f, 0.545f, 0f), new Vector3(1.2f, 0.85f, 0.8f));
            MeshBuilder s = k.Use(rm.steel);
            foreach (float x in new[] { -0.5f, 0.5f }) s.Box(new Vector3(x, 0.06f, 0f), new Vector3(0.08f, 0.12f, 0.9f));
            for (int i = 0; i < 5; i++) s.Box(new Vector3(0f, 0.3f + i * 0.1f, 0.415f), new Vector3(1.0f, 0.03f, 0.03f));
            s.Push(Matrix4x4.Translate(new Vector3(0.12f, 0.97f, 0f)), () => { s.Cylinder(0.34f, 0.34f, 0f, 0.025f, 16); s.Cylinder(0.07f, 0.07f, 0.025f, 0.06f, 8); });
            foreach (float a in new[] { 0f, 45f, 90f, 135f }) s.Push(Matrix4x4.TRS(new Vector3(0.12f, 1.005f, 0f), Quaternion.Euler(0f, a, 0f), Vector3.one), () => s.Box(Vector3.zero, new Vector3(0.68f, 0.02f, 0.025f)));
        }

        static void VentPipe(Multi k, RoofMats rm)
        {
            MeshBuilder f = k.Use(rm.flashing);
            f.Cylinder(0.13f, 0.11f, 0f, 0.04f, 10);
            f.Cylinder(0.055f, 0.055f, 0.04f, 0.78f, 10, false);
            f.Push(Matrix4x4.Translate(new Vector3(0f, 0.78f, 0f)), () => f.Lathe(new[] { new Vector2(0.06f, 0.04f), new Vector2(0.15f, 0.06f), new Vector2(0.0f, 0.15f) }, 10, true));
            Rod(f, new Vector3(0.05f, 0.78f, 0f), new Vector3(0.05f, 0.84f, 0f), 0.008f, 4);
            Rod(f, new Vector3(-0.05f, 0.78f, 0f), new Vector3(-0.05f, 0.84f, 0f), 0.008f, 4);
        }

        static void MushroomVent(Multi k, RoofMats rm)
        {
            MeshBuilder f = k.Use(rm.flashing);
            f.Cylinder(0.17f, 0.14f, 0f, 0.26f, 12);
            f.Lathe(new[] { new Vector2(0.27f, 0.26f), new Vector2(0.28f, 0.30f), new Vector2(0.22f, 0.38f), new Vector2(0.1f, 0.43f), new Vector2(0f, 0.44f) }, 12, true);
        }

        static void Pot(Multi k, RoofMats rm)
        {
            MeshBuilder t = k.Use(rm.terracotta);
            t.Lathe(new[] { new Vector2(0.13f, 0f), new Vector2(0.19f, 0.34f), new Vector2(0.215f, 0.35f), new Vector2(0.215f, 0.40f), new Vector2(0.19f, 0.40f) }, 12, true);
            k.Use(rm.soil).Disc(0.185f, 0.37f, Vector3.up, 12);
            MeshBuilder l = k.Use(rm.leaf);
            var rnd = new System.Random(77);
            for (int i = 0; i < 9; i++)
            {
                Vector3 c = new Vector3(((float)rnd.NextDouble() - 0.5f) * 0.28f, 0.5f + (float)rnd.NextDouble() * 0.25f, ((float)rnd.NextDouble() - 0.5f) * 0.28f);
                l.Sphere(c, 0.07f + (float)rnd.NextDouble() * 0.05f, 6);
            }
        }

        static void Sign(Transform rt, RoofMats rm, Vector3 at)
        {
            var sf = new Multi();
            MeshBuilder s = sf.Use(rm.steel);
            const float half = 2.95f;
            foreach (float x in new[] { -half, half })
            {
                Rod(s, at + new Vector3(x, 0f, 0f), at + new Vector3(x, 1.75f, 0f), 0.05f, 8);
                Rod(s, at + new Vector3(x, 1.2f, 0f), at + new Vector3(x, 0f, 0.75f), 0.035f, 6);
                s.Box(at + new Vector3(x, 0.01f, 0.35f), new Vector3(0.16f, 0.02f, 0.9f));
            }
            foreach (float yy in new[] { 0.42f, 1.62f }) s.Box(at + new Vector3(0f, yy, 0f), new Vector3(2f * half + 0.1f, 0.07f, 0.07f));
            s.Box(at + new Vector3(0f, 1.02f, 0.06f), new Vector3(2f * half - 0.1f, 1.1f, 0.02f));
            GameObject frame = sf.Emit(rt, "HL_Roof_Sign_SteelFrame", false);
            // The letters: TextMeshPro, facing the harbour, warm and glowing. Swap the font for your own if you like.
            var lg = new GameObject("Letters");
            lg.transform.SetParent(frame.transform, false);
            lg.transform.SetPositionAndRotation(at + new Vector3(0f, 1.02f, 0.035f), Quaternion.LookRotation(Vector3.forward, Vector3.up));
            var tx = lg.AddComponent<TextMeshPro>();
            tx.text = "HARBORLIGHT LOFT";
            tx.alignment = TextAlignmentOptions.Center;
            tx.enableAutoSizing = true; tx.fontSizeMin = 1f; tx.fontSizeMax = 12f;
            tx.rectTransform.sizeDelta = new Vector2(5.6f, 0.95f);
            tx.color = new Color(1f, 0.80f, 0.52f);
            if (tx.font != null && tx.font.material != null)
            {
                string path = Gen + "/Materials/Mat_Roof_SignLetters_TMP.mat";
                var lm = AssetDatabase.LoadAssetAtPath<Material>(path);
                if (lm == null) { lm = new Material(tx.font.material); AssetDatabase.CreateAsset(lm, path); }
                else { lm.shader = tx.font.material.shader; lm.CopyPropertiesFromMaterial(tx.font.material); }
                if (lm.HasProperty("_FaceColor")) lm.SetColor("_FaceColor", new Color(2.0f, 1.5f, 0.85f, 1f));
                EditorUtility.SetDirty(lm);
                tx.fontSharedMaterial = lm;
            }
            else Debug.LogWarning("[RBI Harborlight Loft] TextMeshPro has no default font yet: import TMP Essential Resources (Window > TextMeshPro) for the roof sign's letters.");
            tx.GetComponent<MeshRenderer>().shadowCastingMode = ShadowCastingMode.Off;
        }

        static void Hatch(Transform rt, RoofMats rm, Vector3 at)
        {
            var h = new Multi();
            BX(h.Use(rm.flashing), at.x - 0.48f, at.x + 0.48f, at.y, at.y + 0.22f, at.z - 0.48f, at.z + 0.48f);
            BX(h.Use(rm.plant), at.x - 0.52f, at.x + 0.52f, at.y + 0.22f, at.y + 0.27f, at.z - 0.52f, at.z + 0.52f);
            MeshBuilder s = h.Use(rm.steel);
            foreach (float x in new[] { -0.3f, 0.3f }) BX(s, at.x + x - 0.05f, at.x + x + 0.05f, at.y + 0.18f, at.y + 0.29f, at.z + 0.5f, at.z + 0.54f);
            foreach (float x in new[] { -0.36f, 0.36f })
            {
                Rod(s, new Vector3(at.x + x, at.y + 0.22f, at.z - 0.5f), new Vector3(at.x + x, at.y + 1.15f, at.z - 0.5f), 0.022f, 6);
                Rod(s, new Vector3(at.x + x, at.y + 1.15f, at.z - 0.5f), new Vector3(at.x + x, at.y + 1.15f, at.z - 0.28f), 0.022f, 6);
                Rod(s, new Vector3(at.x + x, at.y + 1.15f, at.z - 0.28f), new Vector3(at.x + x, at.y + 0.27f, at.z - 0.28f), 0.022f, 6);
            }
            Rod(s, new Vector3(at.x - 0.36f, at.y + 0.75f, at.z - 0.5f), new Vector3(at.x + 0.36f, at.y + 0.75f, at.z - 0.5f), 0.018f, 6);
            EmitNear(h, rt, "HL_Roof_Hatch", false);
        }

        static void Dish(Transform rt, RoofMats rm, Vector3 at, RoofInfo roof)
        {
            var dm = new Multi();
            BX(dm.Use(rm.steel), at.x - 0.25f, at.x + 0.25f, at.y, at.y + 0.03f, at.z - 0.25f, at.z + 0.25f);
            Rod(dm.Use(rm.steel), at, at + Vector3.up * 0.6f, 0.035f, 8);
            Vector3 axis = new Vector3(0f, Mathf.Sin(30f * Mathf.Deg2Rad), Mathf.Cos(30f * Mathf.Deg2Rad));
            Vector3 dc = at + Vector3.up * 0.72f + axis * 0.05f;
            Quaternion q = Quaternion.FromToRotation(Vector3.up, axis);
            var prof = new Vector2[5]; var back = new Vector2[5];
            for (int i = 0; i < 5; i++) { float r = 0.45f * i / 4f; prof[i] = new Vector2(r, r * r / (4f * 0.3f)); }
            for (int i = 0; i < 5; i++) back[i] = new Vector2(prof[4 - i].x, prof[4 - i].y - 0.012f);
            MeshBuilder w = dm.Use(rm.plant);
            w.Push(Matrix4x4.TRS(dc, q, Vector3.one), () => { w.Lathe(prof, 16); w.Lathe(back, 16); });
            Rod(dm.Use(rm.steel), at + Vector3.up * 0.6f, dc, 0.03f, 6);
            Vector3 focal = dc + axis * 0.3f;
            Rod(dm.Use(rm.steel), dc + q * new Vector3(0f, 0.17f, -0.45f), focal, 0.012f, 4);
            dm.Use(rm.steel).Box(focal + axis * 0.04f, new Vector3(0.06f, 0.06f, 0.12f));
            float ex = roof.inner.xMax, yT = at.y + 0.08f;
            BX(dm.Use(rm.flashing), at.x + 0.25f, ex - 0.02f, yT - 0.06f, yT - 0.05f, at.z - 0.075f, at.z + 0.075f);
            BX(dm.Use(rm.flashing), at.x + 0.25f, ex - 0.02f, yT - 0.06f, yT, at.z - 0.075f, at.z - 0.065f);
            BX(dm.Use(rm.flashing), at.x + 0.25f, ex - 0.02f, yT - 0.06f, yT, at.z + 0.065f, at.z + 0.075f);
            BX(dm.Use(rm.flashing), ex - 0.08f, ex - 0.02f, yT - 0.06f, roof.capY + 0.07f, at.z - 0.075f, at.z + 0.075f);
            BX(dm.Use(rm.flashing), ex - 0.08f, roof.cap.xMax + 0.06f, roof.capY + 0.02f, roof.capY + 0.07f, at.z - 0.075f, at.z + 0.075f);
            BX(dm.Use(rm.flashing), roof.cap.xMax + 0.04f, roof.cap.xMax + 0.06f, roof.capY - 0.25f, roof.capY + 0.07f, at.z - 0.075f, at.z + 0.075f);
            for (float x = at.x + 0.5f; x < ex - 0.2f; x += 0.6f) BX(dm.Use(rm.steel), x - 0.05f, x + 0.05f, at.y, yT - 0.06f, at.z - 0.1f, at.z + 0.1f);
            EmitNear(dm, rt, "HL_Roof_SatelliteDish_CableTray", false);
        }

        static void Aerial(Transform rt, RoofMats rm, Vector3 at)
        {
            var am = new Multi();
            BX(am.Use(rm.steel), at.x - 0.2f, at.x + 0.2f, at.y, at.y + 0.03f, at.z - 0.2f, at.z + 0.2f);
            foreach (float a in new[] { 0f, 120f, 240f }) Rod(am.Use(rm.steel), at + Quaternion.Euler(0f, a, 0f) * new Vector3(0.45f, 0f, 0f), at + Vector3.up * 0.9f, 0.012f, 4);
            Rod(am.Use(rm.flashing), at, at + Vector3.up * 2.2f, 0.025f, 8);
            Vector3 top = at + Vector3.up * 2.15f;
            Rod(am.Use(rm.flashing), top + new Vector3(-0.15f, 0f, 0f), top + new Vector3(1.15f, 0f, 0f), 0.012f, 5);
            for (int i = 0; i < 7; i++)
            {
                float x = -0.1f + i * 0.2f, half = Mathf.Lerp(0.27f, 0.16f, i / 6f);
                Rod(am.Use(rm.flashing), top + new Vector3(x, 0f, -half), top + new Vector3(x, 0f, half), 0.006f, 4);
            }
            am.Use(rm.steel).Box(top + new Vector3(0.05f, -0.04f, 0f), new Vector3(0.06f, 0.06f, 0.06f));
            EmitNear(am, rt, "HL_Roof_TVAerial", false);
        }

        static void Skylight(Transform rt, RoofMats rm, Vector3 at)
        {
            var sk = new Multi();
            const float hx = 0.7f, hz = 0.5f, ch = 0.22f, w = 0.08f;
            BX(sk.Use(rm.flashing), at.x - hx, at.x + hx, at.y, at.y + ch + 0.06f, at.z - hz, at.z - hz + w);
            BX(sk.Use(rm.flashing), at.x - hx, at.x + hx, at.y, at.y + ch, at.z + hz - w, at.z + hz);
            BX(sk.Use(rm.flashing), at.x - hx, at.x - hx + w, at.y, at.y + ch + 0.03f, at.z - hz + w, at.z + hz - w);
            BX(sk.Use(rm.flashing), at.x + hx - w, at.x + hx, at.y, at.y + ch + 0.03f, at.z - hz + w, at.z + hz - w);
            BX(sk.Use(rm.glass), at.x - hx + w, at.x + hx - w, at.y, at.y + 0.02f, at.z - hz + w, at.z + hz - w);
            Quaternion tilt = Quaternion.Euler(-4f, 0f, 0f);
            Vector3 gc = at + new Vector3(0f, ch + 0.05f, 0f);
            MeshBuilder g = sk.Use(rm.glass);
            g.Push(Matrix4x4.TRS(gc, tilt, Vector3.one), () => g.Box(Vector3.zero, new Vector3(2f * hx - 0.04f, 0.025f, 2f * hz - 0.04f)));
            MeshBuilder f = sk.Use(rm.flashing);
            f.Push(Matrix4x4.TRS(gc + Vector3.up * 0.02f, tilt, Vector3.one), () =>
            {
                f.Box(new Vector3(0f, 0f, -hz + 0.03f), new Vector3(2f * hx, 0.035f, 0.05f)); f.Box(new Vector3(0f, 0f, hz - 0.03f), new Vector3(2f * hx, 0.035f, 0.05f));
                f.Box(new Vector3(-hx + 0.03f, 0f, 0f), new Vector3(0.05f, 0.035f, 2f * hz)); f.Box(new Vector3(hx - 0.03f, 0f, 0f), new Vector3(0.05f, 0.035f, 2f * hz));
                f.Box(Vector3.zero, new Vector3(0.035f, 0.03f, 2f * hz));
            });
            EmitNear(sk, rt, "HL_Roof_Skylight", false);
        }

        static void StringLights(Transform rt, RoofMats rm, Vector3 a, Vector3 b)
        {
            var pm = new Multi(); var gm = new Multi();
            MeshBuilder s = pm.Use(rm.steel), gl = gm.Use(rm.glow);
            const float H = 1.85f;
            foreach (Vector3 p in new[] { a, b })
            {
                BX(s, p.x - 0.14f, p.x + 0.14f, p.y, p.y + 0.03f, p.z - 0.14f, p.z + 0.14f);
                Rod(s, p, p + Vector3.up * H, 0.035f, 8);
                s.Sphere(p + Vector3.up * (H + 0.03f), 0.045f, 8);
            }
            const int N = 12; const float sag = 0.32f;
            Vector3 prev = a + Vector3.up * (H - 0.06f);
            for (int i = 1; i <= N; i++)
            {
                float t = i / (float)N;
                Vector3 p = Vector3.Lerp(a, b, t) + Vector3.up * (H - 0.06f - sag * 4f * t * (1f - t));
                Rod(s, prev, p, 0.006f, 4);
                if (i < N) { Rod(s, p, p + Vector3.down * 0.05f, 0.004f, 3); gl.Sphere(p + Vector3.down * 0.09f, 0.042f, 6); }
                prev = p;
            }
            EmitNear(pm, rt, "HL_Roof_StringLight_Poles", false);
            EmitGlow(gm, rt, "HL_Roof_StringLight_Bulbs");
        }
    }
}
#endif
