// RBI Harborlight Loft: the town behind the promenade, and the dusk light and fog, by Maddie/Matta (E_DX). MIT licence: see
// LICENSE.md in the package. The town's blocks are laid out as in the original world (its skyline and horizon buildings); the
// windows are generated. The fog and ambient light are the original world's settings.
#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Object = UnityEngine.Object;
using UnityEngine.Rendering;
using static RBI.Harborlight.HL;

namespace RBI.Harborlight
{
    public static partial class RBIHarborlightBuilder
    {
        /// The town's blocks: the bottom centre and the size of each, from the original world.
        static readonly Vector3[] TownBlocks =
        {
            new Vector3(23.44f, -1.2f, 33.06f), new Vector3(5.4f, 9.18f, 4.53f),   // Skyline_Bldg_18
            new Vector3(-40.53f, -1.2f, 33.29f), new Vector3(6.35f, 7.04f, 3.25f),   // Skyline_Bldg_0
            new Vector3(-23.09f, -1.2f, 33.3f), new Vector3(3.36f, 19.54f, 6.39f),   // Skyline_Bldg_5
            new Vector3(6.35f, -1.2f, 34.51f), new Vector3(3.41f, 11.39f, 4.01f),   // Skyline_Bldg_13
            new Vector3(27.7f, -1.21f, 38.61f), new Vector3(5.64f, 19.05f, 5.68f),   // Skyline_Bldg_19
            new Vector3(19.77f, -1.2f, 39.16f), new Vector3(5.5f, 15.48f, 5.65f),   // Skyline_Bldg_17
            new Vector3(-28.34f, -1.2f, 39.2f), new Vector3(4.21f, 10.03f, 3.35f),   // Skyline_Bldg_4
            new Vector3(38.27f, -1.2f, 41.69f), new Vector3(5.04f, 12.8f, 5.92f),   // Skyline_Bldg_22
            new Vector3(38.27f, -1.2f, 41.69f), new Vector3(5.04f, 12.8f, 5.92f),   // Skyline_Bldg_22 (1)
            new Vector3(129.12f, 1.76f, 42.55f), new Vector3(7.57f, 11.32f, 4.75f),   // HorizonBldg_37 (1)
            new Vector3(-38.43f, -1.2f, 43.55f), new Vector3(5.54f, 12.22f, 3.37f),   // Skyline_Bldg_1
            new Vector3(-2.66f, -1.2f, 44.82f), new Vector3(6.26f, 17.9f, 6.54f),   // Skyline_Bldg_11
            new Vector3(8.87f, -1.19f, 45.75f), new Vector3(6.1f, 20.99f, 5.72f),   // Skyline_Bldg_14
            new Vector3(42.88f, -1.2f, 47.06f), new Vector3(3.99f, 19.36f, 6.8f),   // Skyline_Bldg_23
            new Vector3(42.88f, -1.2f, 47.06f), new Vector3(3.99f, 19.36f, 6.8f),   // Skyline_Bldg_23 (1)
            new Vector3(-12.86f, -1.2f, 48.25f), new Vector3(6.8f, 8.8f, 6.28f),   // Skyline_Bldg_8
            new Vector3(-9.32f, -1.21f, 49.59f), new Vector3(4.72f, 19.75f, 3.67f),   // Skyline_Bldg_9
            new Vector3(-31.61f, -1.21f, 49.61f), new Vector3(5.15f, 17.73f, 6.95f),   // Skyline_Bldg_3
            new Vector3(-19.82f, -1.2f, 50.55f), new Vector3(3.93f, 9.56f, 4.33f),   // Skyline_Bldg_6
            new Vector3(31.12f, -1.21f, 51.86f), new Vector3(4.76f, 20.65f, 5.69f),   // Skyline_Bldg_20
            new Vector3(64.77f, -1.5f, 52.06f), new Vector3(7.58f, 10.53f, 6.9f),   // HorizonBldg_29
            new Vector3(64.77f, -1.5f, 52.06f), new Vector3(7.58f, 10.53f, 6.9f),   // HorizonBldg_29 (1)
            new Vector3(90.12f, -1.5f, 52.49f), new Vector3(8.19f, 13.61f, 8.01f),   // HorizonBldg_33
            new Vector3(-31.58f, -1.5f, 53.27f), new Vector3(6.32f, 8.33f, 6.68f),   // HorizonBldg_14
            new Vector3(-84.39f, -1.5f, 53.78f), new Vector3(6.17f, 12.68f, 8.48f),   // HorizonBldg_10
            new Vector3(78.88f, -1.5f, 54.43f), new Vector3(7.55f, 5.86f, 9.63f),   // HorizonBldg_31
            new Vector3(-5.43f, -1.2f, 55.56f), new Vector3(4.14f, 16.3f, 6.57f),   // Skyline_Bldg_10
            new Vector3(1.05f, -1.21f, 55.61f), new Vector3(4.52f, 17.09f, 5.18f),   // Skyline_Bldg_12
            new Vector3(97.64f, -1.5f, 56.8f), new Vector3(8.02f, 9.51f, 6.29f),   // HorizonBldg_34
            new Vector3(-97.54f, -1.5f, 57.75f), new Vector3(9.8f, 11.61f, 6.66f),   // HorizonBldg_4
            new Vector3(-76.17f, -1.5f, 57.77f), new Vector3(7.74f, 8.58f, 10.88f),   // HorizonBldg_12
            new Vector3(-17.16f, -1.2f, 57.78f), new Vector3(3.91f, 14.84f, 4.32f),   // Skyline_Bldg_7
            new Vector3(15.47f, -1.2f, 57.99f), new Vector3(4.76f, 16.18f, 5.77f),   // Skyline_Bldg_16
            new Vector3(19.86f, -1.5f, 58.1f), new Vector3(9.05f, 13.51f, 7.87f),   // HorizonBldg_22
            new Vector3(-25.03f, -1.5f, 58.12f), new Vector3(6.03f, 8.53f, 9.58f),   // HorizonBldg_15
            new Vector3(-35.1f, -1.19f, 58.45f), new Vector3(5.43f, 7.27f, 5.99f),   // Skyline_Bldg_2
            new Vector3(-109.62f, -1.51f, 58.52f), new Vector3(8.31f, 8.73f, 6.49f),   // HorizonBldg_2
            new Vector3(-91.67f, -1.5f, 59.58f), new Vector3(6.6f, 13.38f, 7.42f),   // HorizonBldg_5
            new Vector3(12.56f, -1.2f, 59.82f), new Vector3(3.5f, 19.33f, 4.99f),   // Skyline_Bldg_15
            new Vector3(109.83f, -1.5f, 59.92f), new Vector3(9.11f, 11.3f, 7.43f),   // HorizonBldg_36
            new Vector3(-51.09f, -1.5f, 60.68f), new Vector3(5.99f, 10.4f, 10.1f),   // HorizonBldg_11
            new Vector3(34.6f, -1.2f, 60.76f), new Vector3(5.11f, 7.58f, 6.47f),   // Skyline_Bldg_21
            new Vector3(71.84f, -1.5f, 61.06f), new Vector3(8.71f, 13.74f, 9.09f),   // HorizonBldg_30
            new Vector3(-19.61f, -1.51f, 61.54f), new Vector3(8.87f, 15.05f, 7.9f),   // HorizonBldg_16
            new Vector3(104.44f, -1.5f, 61.63f), new Vector3(9.96f, 13.28f, 10.95f),   // HorizonBldg_35
            new Vector3(6.95f, -1.5f, 62.44f), new Vector3(8.34f, 10.0f, 10.46f),   // HorizonBldg_20
            new Vector3(-71.61f, -1.5f, 62.83f), new Vector3(9.92f, 14.22f, 7.4f),   // HorizonBldg_8
            new Vector3(-117.7f, -1.51f, 63.14f), new Vector3(6.66f, 11.71f, 10.83f),   // HorizonBldg_1
            new Vector3(25.74f, -1.5f, 63.28f), new Vector3(8.13f, 15.39f, 6.34f),   // HorizonBldg_23
            new Vector3(83.55f, -1.5f, 65.09f), new Vector3(5.92f, 11.69f, 8.59f),   // HorizonBldg_32
            new Vector3(46.48f, -1.51f, 65.66f), new Vector3(6.65f, 7.11f, 10.96f),   // HorizonBldg_26
            new Vector3(-12.18f, -1.5f, 66.07f), new Vector3(9.58f, 14.7f, 6.51f),   // HorizonBldg_17
            new Vector3(-39.7f, -1.51f, 67.2f), new Vector3(6.61f, 8.07f, 6.2f),   // HorizonBldg_13
            new Vector3(-65.17f, -1.5f, 67.86f), new Vector3(9.6f, 10.45f, 10.24f),   // HorizonBldg_9
            new Vector3(32.52f, -1.5f, 69.23f), new Vector3(7.14f, 6.94f, 7.88f),   // HorizonBldg_24
            new Vector3(-103.28f, -1.5f, 69.26f), new Vector3(9.45f, 12.23f, 8.9f),   // HorizonBldg_3
            new Vector3(-83.52f, -1.5f, 69.35f), new Vector3(8.22f, 9.16f, 6.3f),   // HorizonBldg_6
            new Vector3(-6.17f, -1.5f, 69.42f), new Vector3(6.56f, 14.64f, 8.75f),   // HorizonBldg_18
            new Vector3(57.52f, -1.5f, 69.46f), new Vector3(7.05f, 9.1f, 8.12f),   // HorizonBldg_28
            new Vector3(57.52f, -1.5f, 69.46f), new Vector3(7.05f, 9.1f, 8.12f),   // HorizonBldg_28 (1)
            new Vector3(52.94f, -1.5f, 69.64f), new Vector3(6.83f, 5.25f, 8.67f),   // HorizonBldg_27
            new Vector3(38.33f, -1.5f, 70.08f), new Vector3(6.87f, 13.28f, 10.77f),   // HorizonBldg_25
            new Vector3(13.69f, -1.5f, 71.8f), new Vector3(9.31f, 11.18f, 8.55f),   // HorizonBldg_21
            new Vector3(-78.88f, -1.5f, 71.83f), new Vector3(8.77f, 12.66f, 7.77f),   // HorizonBldg_7
            new Vector3(117.16f, -1.5f, 71.98f), new Vector3(7.57f, 11.32f, 6.24f),   // HorizonBldg_37
            new Vector3(-0.64f, -1.5f, 73.9f), new Vector3(8.46f, 14.48f, 6.64f),   // HorizonBldg_19
        };

        [MenuItem(Menu + "Town Blocks", false, 29)]
        public static void Town()
        {
            var part = Part("Town Blocks").transform;
            Mats m = Materials();
            var town = new Multi();
            Material render = Plain("Town Render", new Color(0.13f, 0.12f, 0.13f), 0.15f);
            Material roofMat = Plain("Town Roof", new Color(0.09f, 0.09f, 0.1f), 0.1f);
            Material tankMat = Plain("Town Water Tank", new Color(0.3f, 0.25f, 0.21f), 0.05f);
            var tw = new Multi();
            MeshBuilder twinkle = tw.Use(Glow("Town Window Twinkle", new Color(0.8f, 0.52f, 0.25f), 1.6f));
            int seed = 0, setbacks = 0, houses = 0, tanks = 0;
            for (int i = 0; i + 1 < TownBlocks.Length; i += 2)
            {
                Vector3 foot = TownBlocks[i], size = TownBlocks[i + 1];
                MeshBuilder wall = town.Use(render);
                wall.Box(foot + Vector3.up * size.y * 0.5f, size);
                float top = foot.y + size.y, hx = size.x * 0.5f, hz = size.z * 0.5f;
                MeshBuilder roof = town.Use(roofMat);
                foreach (float s in new[] { -1f, 1f })
                {
                    roof.Box(new Vector3(foot.x, top + 0.35f, foot.z + s * (hz - 0.1f)), new Vector3(size.x, 0.7f, 0.2f));
                    roof.Box(new Vector3(foot.x + s * (hx - 0.1f), top + 0.35f, foot.z), new Vector3(0.2f, 0.7f, size.z));
                }
                Windows(town.Use(m.light), twinkle, foot, size, ref seed);
                if (hx < 1.5f || hz < 1.5f) continue;

                // Roof variety, as in the original world's polish pass: setback storeys, stair and lift houses, water tanks on legs.
                float sbx = 0f, sbz = 0f;
                if (Hash(i, 11, 61) < 0.55f)
                {
                    float fx = 0.45f + 0.2f * Hash(i, 12, 61), fz = 0.45f + 0.2f * Hash(i, 13, 61), hh = 3f + 3f * Hash(i, 14, 61);
                    sbx = hx * (1f - fx) * (Hash(i, 15, 61) < 0.5f ? -1f : 1f); sbz = hz * (1f - fz) * (Hash(i, 16, 61) < 0.5f ? -1f : 1f);
                    Vector3 sFoot = new Vector3(foot.x + sbx, top, foot.z + sbz), sSize = new Vector3(2f * hx * fx, hh, 2f * hz * fz);
                    town.Use(render).Box(sFoot + Vector3.up * hh * 0.5f, sSize);
                    Windows(town.Use(m.light), twinkle, sFoot, sSize, ref seed);
                    setbacks++;
                    if (Hash(i, 17, 61) < 0.4f)
                    {
                        float h2 = 2f + 1.5f * Hash(i, 18, 61);
                        town.Use(render).Box(new Vector3(foot.x + sbx * 1.15f, top + hh + h2 * 0.5f, foot.z + sbz * 1.15f), new Vector3(sSize.x * 0.55f, h2, sSize.z * 0.55f));
                        setbacks++;
                    }
                }
                if (Hash(i, 19, 61) < 0.6f)
                {
                    float px = -Mathf.Sign(sbx == 0f ? 1f : sbx) * hx * 0.55f, pz = -Mathf.Sign(sbz == 0f ? 1f : sbz) * hz * 0.5f;
                    float bw = 1.6f + 0.8f * Hash(i, 20, 61), bh = 2.2f + 0.6f * Hash(i, 21, 61);
                    if (bw < hx && bw < hz) { town.Use(roofMat).Box(new Vector3(foot.x + px, top + bh * 0.5f, foot.z + pz), new Vector3(bw, bh, bw * 0.8f)); houses++; }
                }
                if (Hash(i, 22, 61) < 0.4f && hx > 2.2f && hz > 2.2f)
                {
                    float px = foot.x + (sbx == 0f ? 1f : -Mathf.Sign(sbx)) * hx * 0.45f, pz = foot.z + (sbz == 0f ? -1f : Mathf.Sign(sbz)) * hz * 0.45f;
                    MeshBuilder tk = town.Use(tankMat);
                    foreach (float lx in new[] { -0.55f, 0.55f })
                        foreach (float lz in new[] { -0.55f, 0.55f })
                            tk.Box(new Vector3(px + lx, top + 0.6f, pz + lz), new Vector3(0.12f, 1.2f, 0.12f));
                    tk.Push(Matrix4x4.Translate(new Vector3(px, top + 1.2f, pz)), () => tk.Cylinder(0.9f, 0.9f, 0f, 1.7f, 10, true));
                    tk.Push(Matrix4x4.Translate(new Vector3(px, top + 2.9f, pz)), () => tk.Cylinder(0.95f, 0.1f, 0f, 0.45f, 10, false));
                    tanks++;
                }
            }
            GameObject g = EmitFar(town, part, "HL_Town_Blocks");
            if (g != null) g.GetComponent<MeshRenderer>().shadowCastingMode = ShadowCastingMode.On;

            // A few windows switch on and off on a slow loop: one mesh and one Animator on its own material, no Udon.
            if (twinkle.v.Count > 0)
            {
                GameObject t = EmitFar(tw, part, "HL_Town_WindowTwinkle");
                if (t != null)
                {
                    t.GetComponent<MeshRenderer>().shadowCastingMode = ShadowCastingMode.Off;
                    t.AddComponent<Animator>().runtimeAnimatorController = TwinkleController();
                }
            }
            Done(part.gameObject, "Town Blocks: " + (TownBlocks.Length / 2) + " blocks behind the promenade, laid out as in the original world, with " +
                                  "parapets, " + setbacks + " setback storeys, " + houses + " stair and lift houses, " + tanks + " water tanks on legs, and windows " +
                                  "on every side, about a third of them lit; a few switch on and off over a slow 40 s loop.");
        }

        static void Windows(MeshBuilder b, MeshBuilder twinkle, Vector3 foot, Vector3 size, ref int seed)
        {
            const float FloorH = 3f, Bay = 1.8f, W = 0.8f, H = 1.15f;
            float ground = Mathf.Max(foot.y, LandY);
            for (int face = 0; face < 4; face++)
            {
                bool alongX = face < 2;
                float sgn = face % 2 == 0 ? -1f : 1f, span = alongX ? size.x : size.z;
                Vector3 n = alongX ? new Vector3(0, 0, sgn) : new Vector3(sgn, 0, 0), along = alongX ? Vector3.right : Vector3.forward;
                Vector3 c = foot + (alongX ? new Vector3(0, 0, sgn * (size.z * 0.5f + 0.02f)) : new Vector3(sgn * (size.x * 0.5f + 0.02f), 0, 0));
                int bays = Mathf.FloorToInt((span - 1f) / Bay);
                for (float y = ground + 2.4f; y + H < foot.y + size.y - 0.6f; y += FloorH)
                    for (int k = 0; k < bays; k++)
                    {
                        float t = (k - (bays - 1) * 0.5f) * Bay;
                        Vector3 p = new Vector3(c.x, y, c.z) + along * t;
                        float roll = Hash(seed++, 7, 77);
                        bool lit = roll < 0.34f, flick = roll >= 0.34f && roll < 0.39f;
                        MeshBuilder to = flick ? twinkle : b;
                        int s0 = to.v.Count;
                        Vector3 r = along * (W * 0.5f), u = Vector3.up * (H * 0.5f);
                        to.Quad(to.Vert(p - r - u, n, Vector2.zero), to.Vert(p + r - u, n, Vector2.zero), to.Vert(p + r + u, n, Vector2.zero), to.Vert(p - r + u, n, Vector2.zero));
                        if (!flick) Paint(to, s0, Cell(lit ? LWindowGlow : LBlack));
                    }
            }
        }

        /// The twinkle loop: the window glow fades between full and off at staggered times over 40 s.
        static RuntimeAnimatorController TwinkleController()
        {
            string dir = Gen + "/Animations";
            EnsureFolder(dir);
            string cp = dir + "/HL_Town_WindowTwinkle.anim", ap = dir + "/HL_Town_WindowTwinkle.controller";
            var clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(cp);
            if (clip == null) { clip = new AnimationClip { name = "HL_Town_WindowTwinkle" }; AssetDatabase.CreateAsset(clip, cp); }
            clip.ClearCurves();
            float[] t = { 0f, 9f, 10.5f, 22f, 23f, 31f, 32.5f, 40f }, a = { 1f, 1f, 0.05f, 0.05f, 1f, 1f, 0.35f, 1f };
            Color on = new Color(0.8f * 1.6f, 0.52f * 1.6f, 0.25f * 1.6f, 1f);
            string[] ch = { "r", "g", "b", "a" };
            for (int c = 0; c < 4; c++)
            {
                var curve = new AnimationCurve();
                for (int i = 0; i < t.Length; i++) curve.AddKey(new Keyframe(t[i], c == 3 ? 1f : on[c] * a[i]));
                for (int i = 0; i < curve.length; i++) { AnimationUtility.SetKeyLeftTangentMode(curve, i, AnimationUtility.TangentMode.Linear); AnimationUtility.SetKeyRightTangentMode(curve, i, AnimationUtility.TangentMode.Linear); }
                clip.SetCurve("", typeof(MeshRenderer), "material._Color." + ch[c], curve);
            }
            var settings = AnimationUtility.GetAnimationClipSettings(clip); settings.loopTime = true; AnimationUtility.SetAnimationClipSettings(clip, settings);
            EditorUtility.SetDirty(clip);
            var ctrl = AssetDatabase.LoadAssetAtPath<UnityEditor.Animations.AnimatorController>(ap) ?? UnityEditor.Animations.AnimatorController.CreateAnimatorControllerAtPath(ap);
            var sm = ctrl.layers[0].stateMachine;
            UnityEditor.Animations.AnimatorState state = null;
            foreach (var cs in sm.states) if (cs.state.name == "Twinkle") state = cs.state;
            if (state == null) state = sm.AddState("Twinkle");
            state.motion = clip; sm.defaultState = state;
            EditorUtility.SetDirty(ctrl);
            AssetDatabase.SaveAssets();
            return ctrl;
        }

        [MenuItem(Menu + "Dusk Light and Fog", false, 30)]
        public static void Dusk()
        {
            var part = Part("Dusk Light and Fog").transform;
            // The original world's fog and ambient light.
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogColor = new Color(0.592f, 0.447f, 0.460f);
            RenderSettings.fogDensity = 0.011f;
            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = new Color(0.212f, 0.227f, 0.259f);
            RenderSettings.ambientEquatorColor = new Color(0.114f, 0.125f, 0.133f);
            RenderSettings.ambientGroundColor = new Color(0.047f, 0.043f, 0.035f);
            // A low warm sun, setting over the open sea.
            var sun = new GameObject("Harbour Sun");
            sun.transform.SetParent(part, false);
            sun.transform.rotation = Quaternion.Euler(7f, 98.8f, 0f);
            var l = sun.AddComponent<Light>();
            l.type = LightType.Directional; l.color = new Color(1f, 0.64f, 0.46f); l.intensity = 0.85f; l.shadows = LightShadows.Soft;
            l.lightmapBakeType = LightmapBakeType.Mixed;
            RenderSettings.sun = l;
            // Any other directional light (the scene's default, say) would put a midday sun and its glint on the sea: switch it off.
            var off = new List<string>();
            foreach (Light o in Object.FindObjectsOfType<Light>())
                if (o != l && o.type == LightType.Directional && o.enabled && o.gameObject.activeInHierarchy && o.gameObject.scene == part.gameObject.scene)
                {
                    Undo.RecordObject(o.gameObject, "Dusk Light and Fog");
                    o.gameObject.SetActive(false);
                    off.Add(o.name);
                }
            // A dusk sky, unless the scene already has one of its own (RBI Atmos's, say).
            Material sky = RenderSettings.skybox;
            if (sky == null || sky.name == "Default-Skybox")
            {
                EnsureFolder(Gen + "/Materials");
                string path = Gen + "/Materials/Mat_Harbour_DuskSky.mat";
                sky = AssetDatabase.LoadAssetAtPath<Material>(path);
                if (sky == null) { sky = new Material(Shader.Find("Skybox/Procedural")); AssetDatabase.CreateAsset(sky, path); }
                sky.SetColor("_SkyTint", new Color(0.62f, 0.44f, 0.48f));
                sky.SetColor("_GroundColor", new Color(0.30f, 0.23f, 0.25f));
                sky.SetFloat("_AtmosphereThickness", 1.6f);
                sky.SetFloat("_Exposure", 0.85f);
                sky.SetFloat("_SunSize", 0.035f);
                EditorUtility.SetDirty(sky);
                RenderSettings.skybox = sky;
            }
            DynamicGI.UpdateEnvironment();
            ResetMaterials();                                                  // the generated textures follow the new fog colour
            EditorSceneManager.MarkSceneDirty(part.gameObject.scene);
            Done(part.gameObject, "Dusk Light and Fog: the original world's mauve fog (exponential squared, density 0.011) and ambient light, " +
                                  "a low warm sun over the open sea, and a dusk sky if the scene had none" +
                                  (off.Count > 0 ? "; switched off the scene's other directional light (" + string.Join(", ", off) + ") so only the dusk sun lights the harbour" : "") +
                                  ". These are scene settings " +
                                  "(Window > Rendering > Lighting).");
        }
    }
}
#endif
