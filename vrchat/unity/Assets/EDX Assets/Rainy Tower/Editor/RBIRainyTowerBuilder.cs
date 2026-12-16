// RBI Rainy Tower Flat: builds E_DX's Rainy Tower flat world, by Maddie/Matta (E_DX). MIT licence: see LICENSE.md in the package.
// A Y2K bedroom on the tenth floor of a deck-access tower on a rainy night, looking down the hill to a neon river (Layout A),
// with a viaduct train crossing the valley and the RBI Tower on the far bank. Built from the RBI packages: UnX City (towers,
// tenements, skyline cards, neon river, viaduct and train, beacons), UnX Room (CRT, lava lamp, boombox, clock, fish tank,
// blinds, rainy glass), UnX OS (the computer), World Kit (doors, seats, mirror), RBI Atmos (rain) and VideoRBI (the screen).
// Every part has its own button and rebuilds only itself; Build Rainy Tower Flat builds them all.
// Layout (tower space, metres): the tower stands at the origin, its deck walkway on +z; the flat is on floor 10 with its window
// on the tower's back face (-z), looking down the hill to the river at z -210.
#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using TMPro;
using UdonSharpEditor;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using RBI.UnXCity;
using RBI.WorldKit;
using VRC.SDK3.Components;
using B = RBI.UnXCity.RBIUnXCityBuilder;
using Object = UnityEngine.Object;

namespace RBI.RainyTower
{
    public static partial class RBIRainyTowerBuilder
    {
        const string Menu = "EDX Assets/Rainy Tower/";
        const string RootName = "Rainy Tower Flat";

        // The tower and the flat.
        const int TowerFloors = 14, FlatFloor = 10;
        const float TowerWidth = 32f, TowerDepth = 12f;
        static float FlatY => CityRules.FloorY(CityRules.DeckAccess, FlatFloor);
        const float FlatX0 = -1.2f, FlatX1 = 4.0f;                    // 5.2 m wide
        const float FlatZ0 = -TowerDepth * 0.5f + 0.25f, FlatZ1 = -1.2f; // window wall to door wall: about 4.55 m
        const float FlatH = 2.55f;
        const float WinX0 = -0.2f, WinX1 = 3.0f, WinSill = 0.85f, WinTop = 2.25f;

        // The view (Layout A): the hill falls away on -z to the river.
        const float ViaductZ = -118f, RiverZ = -210f, RiverY = -16f, FarBankZ = -260f;

        static readonly Color Night = B.Night, Rose = B.Rose, Haze = B.Haze, Neon = B.Neon, Sodium = B.Sodium, Lamp = B.Lamp;

        // ------------------------------------------------------------------ framework

        static Transform Root()
        {
            var r = GameObject.Find(RootName);
            if (r == null)
            {
                r = new GameObject(RootName);
                Undo.RegisterCreatedObjectUndo(r, RootName);
            }
            return r.transform;
        }

        /// A part of the world: replaces the old one of the same name, so each button rebuilds only itself.
        static GameObject Part(string name)
        {
            Transform root = Root();
            Vector3 pos = Vector3.zero; Quaternion rot = Quaternion.identity;
            bool kept = false;
            // Every older copy of this part goes, in every Rainy Tower Flat root in the scene (an older build or a duplicated
            // root would otherwise stay inside the new one: a second hill under the road, old furniture over the new).
            foreach (GameObject r in UnityEngine.SceneManagement.SceneManager.GetActiveScene().GetRootGameObjects())
            {
                if (r.name != RootName) continue;
                for (int i = r.transform.childCount - 1; i >= 0; i--)
                {
                    Transform old = r.transform.GetChild(i);
                    if (old.name != name) continue;
                    if (!kept && r.transform == root) { pos = old.localPosition; rot = old.localRotation; kept = true; }
                    Undo.DestroyObjectImmediate(old.gameObject);
                }
                if (r.transform != root && r.transform.childCount == 0) Undo.DestroyObjectImmediate(r);
            }
            var go = new GameObject(name);
            Undo.RegisterCreatedObjectUndo(go, name);
            go.transform.SetParent(root, false);
            go.transform.localPosition = pos; go.transform.localRotation = rot;
            return go;
        }

        static void Done(GameObject go, string message)
        {
            EditorSceneManager.MarkSceneDirty(go.scene);
            Selection.activeGameObject = go;
            Debug.Log("[RBI Rainy Tower Flat] " + message);
        }

        /// Saves a mesh as an asset, or writes it into the existing asset of the same name. The new data is copied in
        /// array by array (an existing mesh asset can't be replaced with EditorUtility.CopySerialized: when the new mesh
        /// is bigger, the old geometry stays).
        static Mesh SaveMesh(Mesh m)
        {
            B.Folders();
            string path = B.Gen + "/" + m.name + ".asset";
            var old = AssetDatabase.LoadAssetAtPath<Mesh>(path);
            if (old == null) { AssetDatabase.CreateAsset(m, path); return m; }
            old.Clear();
            old.indexFormat = m.indexFormat;
            old.SetVertices(m.vertices);
            old.SetNormals(m.normals);
            old.SetTangents(m.tangents);
            old.SetColors(m.colors);
            var uv = new List<Vector2>();
            for (int ch = 0; ch < 2; ch++) { m.GetUVs(ch, uv); old.SetUVs(ch, uv); }
            old.subMeshCount = m.subMeshCount;
            for (int i = 0; i < m.subMeshCount; i++) old.SetTriangles(m.GetTriangles(i), i, false);
            old.RecalculateBounds();
            EditorUtility.SetDirty(old);
            Object.DestroyImmediate(m);
            return old;
        }

        static GameObject Emit(Transform parent, string name, B.Builder b, Material[] mats, bool lightmapped, bool collide)
        {
            Mesh mesh = b.Build("RBI Rainy Tower " + name);
            if (lightmapped) Unwrapping.GenerateSecondaryUVSet(mesh);
            mesh = SaveMesh(mesh);
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            var r = go.AddComponent<MeshRenderer>();
            r.sharedMaterials = mats;
            var flags = StaticEditorFlags.BatchingStatic | StaticEditorFlags.OccluderStatic | StaticEditorFlags.OccludeeStatic;
            if (lightmapped) flags |= StaticEditorFlags.ContributeGI | StaticEditorFlags.ReflectionProbeStatic;
            GameObjectUtility.SetStaticEditorFlags(go, flags);
            if (collide) go.AddComponent<MeshCollider>().sharedMesh = mesh;
            return go;
        }

        /// Runs another RBI package's builder (which makes its object at the scene view and selects it), then moves the
        /// result into place. False if it made nothing yet (its scripts still compiling, say).
        static bool Prop(Action make, Transform parent, string expect, Vector3 pos, float yaw, float scale = 1f)
        {
            GameObject before = Selection.activeGameObject;
            try { make(); }
            catch (Exception e) { Debug.LogWarning("[RBI Rainy Tower Flat] Couldn't make " + expect + ": " + e.Message); return false; }
            GameObject made = Selection.activeGameObject;
            if (made == null || made == before || !made.name.StartsWith(expect)) return false;
            made.transform.SetParent(parent, false);
            made.transform.localPosition = pos;
            made.transform.localRotation = Quaternion.Euler(0f, yaw, 0f);
            made.transform.localScale = Vector3.one * scale;
            return true;
        }

        static void Slot(Transform parent, string what, Vector3 pos, float yaw = 0f)
        {
            var go = new GameObject("Slot - " + what + " (drop your own here)");
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            go.transform.localRotation = Quaternion.Euler(0f, yaw, 0f);
        }

        static Light PointLight(Transform parent, string name, Vector3 pos, Color c, float range, float intensity, LightmapBakeType bake = LightmapBakeType.Baked)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            var l = go.AddComponent<Light>();
            l.type = LightType.Point; l.color = c; l.range = range; l.intensity = intensity; l.lightmapBakeType = bake;
            l.shadows = LightShadows.Soft;
            return l;
        }

        static Material Texture(string name, Color c, Func<int, int, Color> px, int size = 256, float gloss = 0.2f)
        {
            B.Folders();
            string path = B.Gen + "/RBI Rainy Tower " + name + ".png";
            var tex = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
            if (tex == null)
            {
                var t = new Texture2D(size, size, TextureFormat.RGBA32, true);
                for (int y = 0; y < size; y++) for (int x = 0; x < size; x++) t.SetPixel(x, y, px(x, y));
                t.Apply();
                System.IO.File.WriteAllBytes(path, t.EncodeToPNG());
                Object.DestroyImmediate(t);
                AssetDatabase.ImportAsset(path);
                var imp = (TextureImporter)AssetImporter.GetAtPath(path);
                imp.wrapMode = TextureWrapMode.Repeat; imp.anisoLevel = 4; imp.SaveAndReimport();
                tex = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
            }
            return B.Mat("RBI Rainy Tower " + name, "Standard", m => { m.color = c; m.mainTexture = tex; m.SetFloat("_Glossiness", gloss); });
        }

        static float N(float x, float y, float s, int seed) { return Mathf.PerlinNoise(x * s + seed * 13.1f, y * s + seed * 7.7f); }

        // The flat's surfaces: a woodchip wallpaper painted dusky rose, a deep-pile carpet, a popcorn ceiling, a gloss skirting.
        static Material WallPaper() => Texture("Woodchip Wallpaper", new Color(0.86f, 0.70f, 0.74f), (x, y) => { float k = 0.86f + 0.14f * N(x, y, 0.35f, 1) + (N(x, y, 0.9f, 2) > 0.72f ? 0.08f : 0f); return new Color(k, k, k, 1); });
        static Material Carpet() => Texture("Carpet", new Color(0.32f, 0.20f, 0.34f), (x, y) => { float k = 0.8f + 0.25f * N(x, y, 0.6f, 3) * N(x, y, 0.15f, 4); return new Color(k, k, k, 1); }, 256, 0.02f);
        static Material Ceiling() => Texture("Popcorn Ceiling", new Color(0.88f, 0.86f, 0.84f), (x, y) => { float k = 0.85f + 0.15f * N(x, y, 0.8f, 5); return new Color(k, k, k, 1); });
        static Material Gloss() => B.Plain("RBI Rainy Tower Gloss White", new Color(0.92f, 0.91f, 0.9f), 0.65f);
        static Material Frame() => B.Plain("RBI Rainy Tower Window Frame", new Color(0.93f, 0.93f, 0.92f), 0.5f);
        static Material Laminate(string n, Color c) => Texture("Laminate " + n, c, (x, y) => { float k = 0.9f + 0.1f * Mathf.Sin((y * 0.25f + N(x, y, 0.05f, 6) * 6f)); return new Color(k, k, k, 1); }, 128, 0.45f);
        static Material Fabric(string n, Color c) => Texture("Fabric " + n, c, (x, y) => { float k = ((x / 2 + y / 2) % 2 == 0 ? 1f : 0.92f) * (0.93f + 0.07f * N(x, y, 0.5f, 7)); return new Color(k, k, k, 1); }, 128, 0.05f);

        /// A poster: bold Y2K shapes in the world's palette, on a gloss print.
        static Material Poster(int kind)
        {
            return Texture("Poster " + kind, Color.white, (x, y) =>
            {
                float u = x / 255f, v = y / 255f;
                if (u < 0.04f || u > 0.96f || v < 0.03f || v > 0.97f) return new Color(0.95f, 0.93f, 0.9f, 1);
                Color bg = kind == 0 ? Night * 1.4f : kind == 1 ? new Color(0.12f, 0.2f, 0.26f) : new Color(0.3f, 0.08f, 0.2f);
                Color c = Color.Lerp(bg, bg * 1.8f, v);
                if (kind == 0) { float r = Vector2.Distance(new Vector2(u, v), new Vector2(0.5f, 0.6f)); if (r < 0.28f && Mathf.Repeat(r * 18f, 1f) < 0.5f) c = Neon; if (v < 0.22f && v > 0.14f && Mathf.Repeat(u * 22f, 1f) < 0.6f) c = Rose; }
                else if (kind == 1) { if (Mathf.Abs(v - 0.55f - 0.15f * Mathf.Sin(u * 12f)) < 0.04f) c = Haze; if (Mathf.Abs(v - 0.4f - 0.12f * Mathf.Sin(u * 9f + 1f)) < 0.03f) c = Lamp; }
                else { float a = Mathf.Atan2(v - 0.5f, u - 0.5f), r = Vector2.Distance(new Vector2(u, v), new Vector2(0.5f, 0.5f)); if (r < 0.3f + 0.05f * Mathf.Sin(a * 6f)) c = Mathf.Repeat(a * 3f, 1f) < 0.5f ? Rose : Neon * 0.9f; }
                c.a = 1; return c;
            }, 256, 0.6f);
        }

        // ------------------------------------------------------------------ build all

        [MenuItem(Menu + "Build Rainy Tower Flat", false, 0)]
        public static void BuildAll()
        {
            var steps = new (string, Action)[]
            {
                ("Night Light and Fog", NightLight), ("The Tower", Tower), ("The Flat", Flat), ("Flat Furniture", Furniture),
                ("Screen (VideoRBI)", VideoScreen), ("The Hill", Hill), ("Street Details", Street), ("Neighbouring Blocks", Neighbours),
                ("The River", River), ("Riverside", Riverside), ("Viaduct and Train", Viaduct), ("RBI Tower", RBITower), ("Far Bank", FarBank),
                ("River Reflections", RiverReflections), ("Skyline", Skyline), ("Rain (RBI Atmos)", Rain),
            };
            var failed = new List<string>();
            try
            {
                for (int i = 0; i < steps.Length; i++)
                {
                    EditorUtility.DisplayProgressBar("Building Rainy Tower Flat", steps[i].Item1, i / (float)steps.Length);
                    try { steps[i].Item2(); }
                    catch (Exception e) { failed.Add(steps[i].Item1 + ": " + e.Message); Debug.LogException(e); }
                }
            }
            finally { EditorUtility.ClearProgressBar(); }
            if (failed.Count > 0) EditorUtility.DisplayDialog("Rainy Tower Flat", "Built, except:\n\n" + string.Join("\n", failed) + "\n\nRun those parts again on their own from the menu.", "OK");
            // Nothing selected: a selected world draws its orange outline through every wall.
            Selection.activeGameObject = null;
            int roots = 0;
            foreach (GameObject r in UnityEngine.SceneManagement.SceneManager.GetActiveScene().GetRootGameObjects()) if (r.name == RootName) roots++;
            if (roots > 1) Debug.LogWarning("[RBI Rainy Tower Flat] There are " + roots + " objects called " + RootName + " in the scene; the extra ones still hold parts this version doesn't build. Delete the ones you don't want.");
            Debug.Log("[RBI Rainy Tower Flat] Built the flat, the tower, the hill, the river, the viaduct, the RBI Tower and the rain. Bake the lighting next (Window > Rendering > Lighting).");
        }

        // ------------------------------------------------------------------ the parts

        [MenuItem(Menu + "Night Light and Fog", false, 20)]
        public static void NightLight()
        {
            var part = Part("Night Light and Fog").transform;
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = Night * 2.4f;
            RenderSettings.fog = true; RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogColor = new Color(0.16f, 0.1f, 0.16f); RenderSettings.fogDensity = 0.003f;
            var moon = new GameObject("Moon Through the Rain").AddComponent<Light>();
            moon.transform.SetParent(part, false);
            moon.transform.rotation = Quaternion.Euler(38f, 30f, 0f);
            moon.type = LightType.Directional; moon.color = new Color(0.45f, 0.5f, 0.72f); moon.intensity = 0.18f;
            moon.shadows = LightShadows.Soft; moon.shadowStrength = 0.55f;   // shadows, not black holes in the road moon.lightmapBakeType = LightmapBakeType.Mixed;
            RenderSettings.sun = moon;
            // Other directional lights in the scene would light the city like day: turn them off (with undo).
            foreach (Light l in Object.FindObjectsOfType<Light>())
                if (l != moon && l.type == LightType.Directional && l.enabled) { Undo.RecordObject(l, "Night"); l.enabled = false; Debug.Log("[RBI Rainy Tower Flat] Turned off " + l.name + " (another directional light)."); }
            Done(part.gameObject, "Night: a deep plum ambient (#160c12), wet violet fog and a dim blue moon through the cloud.");
        }

        [MenuItem(Menu + "The Tower", false, 21)]
        public static void Tower()
        {
            var part = Part("The Tower").transform;
            GameObject t = RBITowerStackerWindow.Stack(Vector3.zero, CityRules.DeckAccess, TowerFloors, TowerWidth, TowerDepth, 2.6f, 0.38f, 7, true, true, false, 0.55f);
            t.name = "Deck-access Tower (14 floors)";
            t.transform.SetParent(part, false);
            Selection.activeGameObject = t;
            Prop(B.CreateBeacon, part, "RBI Roof Beacon", new Vector3(TowerWidth * 0.35f, CityRules.BuildingHeight(CityRules.DeckAccess, TowerFloors), 0f), 0f);
            // The flat's own window would show the tower's lit and dark glass from outside: a dark pane over the real opening
            // hides the generated one there. The tower's faces point out, so from inside the flat they're not drawn.
            Done(part.gameObject, "The Tower: a 14-floor deck-access block with walkways on the front, lit windows and a red roof beacon. The flat is on floor 10, at the back.");
        }

        [MenuItem(Menu + "The Flat", false, 22)]
        public static void Flat()
        {
            var part = Part("The Flat").transform;
            part.localPosition = new Vector3(0f, FlatY, 0f);
            var b = new B.Builder(6);   // 0 wallpaper, 1 carpet, 2 ceiling, 3 gloss trim, 4 frame, 5 dark (door, outlets)
            float x0 = FlatX0, x1 = FlatX1, z0 = FlatZ0, z1 = FlatZ1, h = FlatH, cx = (x0 + x1) * 0.5f, cz = (z0 + z1) * 0.5f, w = x1 - x0, d = z1 - z0;
            // Floor and ceiling (facing in).
            b.Quad(1, new Vector3(cx, 0f, cz), new Vector3(w * 0.5f, 0, 0), new Vector3(0, 0, d * 0.5f), Vector3.up);
            b.Quad(2, new Vector3(cx, h, cz), new Vector3(w * 0.5f, 0, 0), new Vector3(0, 0, -d * 0.5f), Vector3.down);
            // Side walls and the door wall (facing in).
            b.Quad(0, new Vector3(x0, h * 0.5f, cz), new Vector3(0, 0, d * 0.5f), new Vector3(0, h * 0.5f, 0), Vector3.right);
            b.Quad(0, new Vector3(x1, h * 0.5f, cz), new Vector3(0, 0, -d * 0.5f), new Vector3(0, h * 0.5f, 0), Vector3.left);
            b.Quad(0, new Vector3(cx, h * 0.5f, z1), new Vector3(-w * 0.5f, 0, 0), new Vector3(0, h * 0.5f, 0), Vector3.back);
            // The window wall, round the opening: below the sill, above the head, and the two piers.
            b.Quad(0, new Vector3(cx, WinSill * 0.5f, z0), new Vector3(w * 0.5f, 0, 0), new Vector3(0, WinSill * 0.5f, 0), Vector3.forward);
            b.Quad(0, new Vector3(cx, (WinTop + h) * 0.5f, z0), new Vector3(w * 0.5f, 0, 0), new Vector3(0, (h - WinTop) * 0.5f, 0), Vector3.forward);
            b.Quad(0, new Vector3((x0 + WinX0) * 0.5f, (WinSill + WinTop) * 0.5f, z0), new Vector3((WinX0 - x0) * 0.5f, 0, 0), new Vector3(0, (WinTop - WinSill) * 0.5f, 0), Vector3.forward);
            b.Quad(0, new Vector3((WinX1 + x1) * 0.5f, (WinSill + WinTop) * 0.5f, z0), new Vector3((x1 - WinX1) * 0.5f, 0, 0), new Vector3(0, (WinTop - WinSill) * 0.5f, 0), Vector3.forward);
            // The reveal (the wall's thickness round the opening) out to the tower's back face.
            float zo = -TowerDepth * 0.5f;
            b.Box(4, new Vector3((WinX0 + WinX1) * 0.5f, WinSill - 0.03f, (z0 + zo) * 0.5f - 0.04f), new Vector3(WinX1 - WinX0 + 0.1f, 0.06f, z0 - zo + 0.18f));   // sill
            b.Box(4, new Vector3((WinX0 + WinX1) * 0.5f, WinTop + 0.03f, (z0 + zo) * 0.5f), new Vector3(WinX1 - WinX0 + 0.1f, 0.06f, z0 - zo));
            foreach (float x in new[] { WinX0 - 0.03f, WinX1 + 0.03f }) b.Box(4, new Vector3(x, (WinSill + WinTop) * 0.5f, (z0 + zo) * 0.5f), new Vector3(0.06f, WinTop - WinSill, z0 - zo));
            // Mullions and transom: a tall pane either side, an opening top light, white uPVC.
            float mz = zo + 0.08f;
            b.Box(4, new Vector3((WinX0 + WinX1) * 0.5f, (WinSill + WinTop) * 0.5f, mz), new Vector3(0.07f, WinTop - WinSill, 0.07f));
            b.Box(4, new Vector3((WinX0 + WinX1) * 0.5f, WinTop - 0.42f, mz), new Vector3(WinX1 - WinX0, 0.06f, 0.07f));
            // Skirting and a coving, gloss white.
            b.Box(3, new Vector3(cx, 0.05f, z1 - 0.01f), new Vector3(w, 0.1f, 0.02f));
            foreach (float x in new[] { x0 + 0.01f, x1 - 0.01f }) b.Box(3, new Vector3(x, 0.05f, cz), new Vector3(0.02f, 0.1f, d));
            b.Box(3, new Vector3(cx, h - 0.03f, z1 - 0.03f), new Vector3(w, 0.06f, 0.06f));
            foreach (float x in new[] { x0 + 0.03f, x1 - 0.03f }) b.Box(3, new Vector3(x, h - 0.03f, cz), new Vector3(0.06f, 0.06f, d));
            // The front door (to the deck), its frame, and a light switch and sockets.
            float dx = x1 - 0.75f;
            b.Box(5, new Vector3(dx, 1.0f, z1 - 0.02f), new Vector3(0.84f, 2.0f, 0.04f));
            b.Box(3, new Vector3(dx, 2.04f, z1 - 0.03f), new Vector3(1.0f, 0.08f, 0.06f));
            foreach (float s in new[] { -1f, 1f }) b.Box(3, new Vector3(dx + s * 0.46f, 1.02f, z1 - 0.03f), new Vector3(0.08f, 2.04f, 0.06f));
            b.Box(3, new Vector3(dx - 0.75f, 1.2f, z1 - 0.01f), new Vector3(0.08f, 0.08f, 0.012f));
            foreach (float x in new[] { x0 + 0.01f }) foreach (float z in new[] { cz - 1f, cz + 1f }) b.Box(3, new Vector3(x, 0.3f, z), new Vector3(0.012f, 0.08f, 0.14f));
            Emit(part, "Flat Shell", b, new[] { WallPaper(), Carpet(), Ceiling(), Gloss(), Frame(), B.Plain("RBI Rainy Tower Front Door", new Color(0.3f, 0.12f, 0.18f), 0.5f) }, true, true);

            // The glass: UnX Room's rainy window (it follows RBI Atmos rain), two tall panes and the top light.
            Material rain = B.Mat("RBI Rainy Tower Rainy Window", "RBI/UnX/Rainy Window", m => { m.SetColor("_Glow", Neon); m.SetColor("_Glow2", Sodium); });
            var gb = new B.Builder(1);
            float gz = zo + 0.1f, mid = (WinX0 + WinX1) * 0.5f;
            foreach (var r in new[] { new Vector4(WinX0, mid, WinSill, WinTop - 0.45f), new Vector4(mid, WinX1, WinSill, WinTop - 0.45f), new Vector4(WinX0, WinX1, WinTop - 0.39f, WinTop) })
                gb.Quad(0, new Vector3((r.x + r.y) * 0.5f, (r.z + r.w) * 0.5f, gz), new Vector3((r.y - r.x) * 0.5f, 0, 0), new Vector3(0, (r.w - r.z) * 0.5f, 0), Vector3.forward);
            GameObject glass = Emit(part, "Rainy Glass", gb, new[] { rain }, false, false);
            glass.GetComponent<MeshRenderer>().shadowCastingMode = ShadowCastingMode.Off;
            var gcol = glass.AddComponent<BoxCollider>();
            gcol.center = new Vector3(mid, (WinSill + WinTop) * 0.5f, gz); gcol.size = new Vector3(WinX1 - WinX0, WinTop - WinSill, 0.02f);

            // Blinds over the window (UnX Room): they need the window's size, so a placeholder stands in for it while they're made.
            var holder = new GameObject("Window Size");
            holder.transform.SetParent(part, false);
            holder.transform.localPosition = new Vector3(mid, (WinSill + WinTop) * 0.5f, z0 + 0.06f);   // UnX Room hangs blinds from the top of the size it's given, measured from its centre
            holder.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
            holder.transform.localScale = new Vector3(WinX1 - WinX0 - 0.1f, WinTop - WinSill, 1f);
            Selection.activeTransform = holder.transform;
            GameObject before = holder;
            try { RBI.UnX.RBIUnXRoomBuilder.Blinds(); } catch (Exception e) { Debug.LogWarning("[RBI Rainy Tower Flat] Blinds: " + e.Message); }
            GameObject blinds = Selection.activeGameObject;
            if (blinds != null && blinds != before && blinds.name.StartsWith("RBI Blinds")) blinds.transform.SetParent(part, true);
            Object.DestroyImmediate(holder);

            // Arrival points: in the flat by the door, and outside on the deck walkway. The door between them is World Kit's.
            var inside = new GameObject("Arrival (In the Flat)").transform;
            inside.SetParent(part, false); inside.localPosition = new Vector3(dx, 0.05f, z1 - 1.0f); inside.localRotation = Quaternion.Euler(0f, 180f, 0f);
            var outside = new GameObject("Arrival (On the Deck)").transform;
            outside.SetParent(part, false); outside.localPosition = new Vector3(dx, 0.05f, TowerDepth * 0.5f + 0.9f); outside.localRotation = Quaternion.Euler(0f, 90f, 0f);
            var door = new GameObject("Front Door (to the Deck)");
            door.transform.SetParent(part, false);
            door.transform.localPosition = new Vector3(dx, 1.0f, z1 - 0.06f);
            door.AddComponent<BoxCollider>().size = new Vector3(0.84f, 2.0f, 0.1f);
            WireDoor(door, outside, "the deck");
            // The deck's way back: the flat's door from outside, on the tower's front at the flat's bay.
            var back = new GameObject("Flat Door (from the Deck)");
            back.transform.SetParent(part, false);
            back.transform.localPosition = new Vector3(dx, 1.0f, TowerDepth * 0.5f + 0.05f);
            back.AddComponent<BoxCollider>().size = new Vector3(0.9f, 2.0f, 0.1f);
            var db = new B.Builder(2);
            db.Box(0, new Vector3(dx, 1.0f, TowerDepth * 0.5f + 0.03f), new Vector3(0.86f, 2.0f, 0.04f));
            db.Box(1, new Vector3(dx, 1.62f, TowerDepth * 0.5f + 0.06f), new Vector3(0.22f, 0.1f, 0.01f));
            Emit(part, "Flat Door (Outside)", db, new[] { B.Plain("RBI Rainy Tower Front Door", new Color(0.3f, 0.12f, 0.18f), 0.5f), B.Glow("Rainy Tower Door Number", Lamp, 1.6f) }, true, false);
            WireDoor(back, inside, "flat 10C");

            var lights = new GameObject("Lights").transform; lights.SetParent(part, false);
            PointLight(lights, "Paper Lantern 2700K", new Vector3(cx, h - 0.62f, cz), new Color(1f, 0.74f, 0.52f), 5f, 0.7f).shadows = LightShadows.None;   // inside the lantern: its ribs would cage the room in shadow
            PointLight(lights, "Neon Spill from the Street (Mixed)", new Vector3(mid, 1.5f, z0 + 0.4f), new Color(0.85f, 0.3f, 0.6f), 4.5f, 0.45f, LightmapBakeType.Mixed);
            var rp = new GameObject("Reflection Probe").AddComponent<ReflectionProbe>();
            rp.transform.SetParent(part, false); rp.transform.localPosition = new Vector3(cx, h * 0.5f, cz);
            rp.mode = ReflectionProbeMode.Baked; rp.size = new Vector3(w, h, d); rp.boxProjection = true;
            var lp = new GameObject("Light Probes").AddComponent<LightProbeGroup>();
            lp.transform.SetParent(part, false);
            var pts = new List<Vector3>();
            for (float x = x0 + 0.4f; x <= x1 - 0.39f; x += 1.1f) for (float z = z0 + 0.4f; z <= z1 - 0.39f; z += 1.1f) foreach (float y in new[] { 0.4f, 1.3f, 2.2f }) pts.Add(new Vector3(x, y, z));
            lp.probePositions = pts.ToArray();
            Done(part.gameObject, "The Flat: a 5.2 x 4.5 m room on floor 10 with woodchip wallpaper, a deep carpet, a popcorn ceiling, gloss skirting and coving, " +
                                  "a white uPVC window with UnX Room's rainy glass and blinds, and a front door to the deck walkway (World Kit door, both ways).");
        }

        static void WireDoor(GameObject door, Transform to, string name)
        {
            var d = door.AddUdonSharpComponent<RBIDoorTeleporter>();
            d.destination = to; d.destinationName = name; d.fadeSphere = DoorFade();
            EditorUtility.SetDirty(d);
        }

        static Renderer DoorFade()
        {
            const string name = "RBI Screen Fade (doors)";
            var existing = GameObject.Find(name);
            if (existing != null && existing.GetComponent<Renderer>() != null) return existing.GetComponent<Renderer>();
            var s = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            s.name = name;
            Undo.RegisterCreatedObjectUndo(s, "Fade sphere");
            Object.DestroyImmediate(s.GetComponent<Collider>());
            s.transform.SetParent(Root(), false);
            s.transform.localScale = Vector3.one * 0.6f;
            var r = s.GetComponent<Renderer>();
            r.sharedMaterial = B.Mat("RBI Screen Fade", "RBI/World Kit/Screen Fade", m => m.color = new Color(0, 0, 0, 0));
            r.shadowCastingMode = ShadowCastingMode.Off; r.receiveShadows = false; r.enabled = false;
            return r;
        }

        static void Seat(Transform parent, string name, Vector3 pos, float yaw, Vector3 size, string text = "Sit")
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos; go.transform.localRotation = Quaternion.Euler(0f, yaw, 0f);
            var col = go.AddComponent<BoxCollider>(); col.isTrigger = true; col.size = size; col.center = new Vector3(0f, size.y * 0.5f, 0f);
            var st = go.AddComponent<VRCStation>();
            st.PlayerMobility = VRCStation.Mobility.Immobilize; st.canUseStationFromStation = true;
            var enter = new GameObject("Sit Here").transform; enter.SetParent(go.transform, false); enter.localPosition = new Vector3(0f, 0.02f, 0.05f);
            st.stationEnterPlayerLocation = enter; st.stationExitPlayerLocation = enter;
            var seat = go.AddUdonSharpComponent<RBISeat>(); seat.station = st; seat.sitText = text;
            EditorUtility.SetDirty(seat);
        }

        [MenuItem(Menu + "Screen (VideoRBI)", false, 24)]
        public static void VideoScreen()
        {
            var part = Part("Screen (VideoRBI)").transform;
            part.localPosition = new Vector3(0f, FlatY, 0f);
            // The Lounge layout on the door wall, facing the beanbag: the CRT TV shows the same picture through VideoRBI's
            // VideoRBICRT texture.
            Type t = null;
            foreach (var asm in AppDomain.CurrentDomain.GetAssemblies()) { t = asm.GetType("RBI.VideoRbiEventPlayers"); if (t != null) break; }
            var add = t != null ? t.GetMethod("AddLounge", System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static) : null;
            GameObject p = null;
            if (add != null) { try { p = add.Invoke(null, null) as GameObject; } catch (Exception e) { Debug.LogWarning("[RBI Rainy Tower Flat] VideoRBI: " + e.Message); } }
            if (p != null)
            {
                p.transform.SetParent(part, false);
                // Against the door wall behind the TV unit, its screen above the unit, as in Harborlight's Media Lounge.
                p.transform.localPosition = new Vector3(0.9f, 0f, FlatZ1 - 0.08f);
                p.transform.localRotation = Quaternion.identity;
                p.transform.localScale = Vector3.one * 0.8f;   // the flat's ceiling is lower than Harborlight's lounge
                // VideoRBI's controls sit just under its screen, behind the unit's CRT here: lay them on the unit's front edge.
                foreach (MonoBehaviour mb in p.GetComponentsInChildren<MonoBehaviour>(true))
                {
                    if (mb == null || mb.GetType().Name != "PlayerControls") continue;
                    GameObject cr = PrefabUtility.GetNearestPrefabInstanceRoot(mb.gameObject);
                    Transform c = cr != null && cr != p ? cr.transform : mb.transform;
                    c.localPosition = new Vector3(0f, 0.45f, -0.3f) / 0.8f;
                    c.localRotation = Quaternion.Euler(40f, 0f, 0f);
                    break;
                }
            }
            else Slot(part, "VideoRBI player (install VideoRBI and run this again)", new Vector3(0.9f, 1.2f, FlatZ1 - 0.08f));
            Done(part.gameObject, p != null ? "Screen: a VideoRBI Lounge player on the door wall above the TV unit, facing the beanbag, its controls on the unit. The CRT TV shows its picture too."
                                            : "Screen: VideoRBI isn't in the project, so there's a labelled slot. Add VideoRBI and run this again.");
        }

        /// The hill: from the tower's foot down to the river, with a street of terraces and sodium lamps.
        /// The hill's height with no lumps: down to the flat riverside at FlatGroundZ, flat to the far bank's quay, then rising.
        static float BaseY(float z)
        {
            if (z > -20f) return 0f;
            if (z < -256f) return Mathf.Lerp(RiverY + 2f, RiverY + 8f, Mathf.InverseLerp(-256f, -330f, z));
            return Mathf.Lerp(0f, RiverY + 2f, Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(-20f, FlatGroundZ, z)));
        }

        public static float GroundY(float x, float z)
        {
            if (z > -20f) return 0f;
            float y = BaseY(z);
            // Lumps in the grass: none on the riverside flats or the quay.
            float amp = 1.6f * Mathf.Clamp01(-(z + 20f) / 30f);
            if (z < -150f) amp *= z > FlatGroundZ ? (z - FlatGroundZ) / 10f : z < -270f ? Mathf.Clamp01((-270f - z) / 20f) : 0f;
            y += (Mathf.PerlinNoise(x * 0.02f, z * 0.02f) - 0.5f) * amp;
            // Along the road the ground takes the road's own height across its whole width (the road crosses the slope at an
            // angle where it bends, so the plain hill would rise through one side of it and drop away from the other).
            if (z < -6f && z > RiverStreetZ - 12f)
            {
                float zp = z;
                for (int i = 0; i < 5; i++) zp = z + (x - RoadX(zp)) * 0.42f * Mathf.Cos(zp * 0.03f);   // nearest point on the road's centre line
                zp = Mathf.Clamp(zp, RiverStreetZ, -14f);
                float dd = new Vector2(x - RoadX(zp), z - zp).magnitude;
                float w = 1f - Mathf.SmoothStep(0f, 1f, (dd - 9f) / 7f);
                y = Mathf.Lerp(y, BaseY(zp) - 0.04f, w);
            }
            return y;
        }

        [MenuItem(Menu + "The Hill", false, 30)]
        public static void Hill()
        {
            var part = Part("The Hill").transform;
            var b = new B.Builder(1);
            const float X0 = -260f, X1 = 260f, Z0 = 60f, Z1 = -340f, S = 4f;
            for (float x = X0; x < X1; x += S)
                for (float z = Z0; z > Z1; z -= S)
                {
                    if (z <= NearBankEdge + 0.01f && z > FarBankEdge + 0.01f) continue;   // the river
                    Vector3 a = new Vector3(x, GroundY(x, z), z), bb = new Vector3(x + S, GroundY(x + S, z), z), c = new Vector3(x + S, GroundY(x + S, z - S), z - S), d = new Vector3(x, GroundY(x, z - S), z - S);
                    Vector3 n = Vector3.Cross(c - a, bb - a).normalized; if (n.y < 0) n = -n;
                    b.Poly4(0, a, bb, c, d, n);
                }
            Material grass = Texture("Wet Grass", new Color(0.2f, 0.26f, 0.17f), (px, py) =>
            {
                float k = 0.7f + 0.35f * N(px, py, 0.08f, 21) + 0.15f * N(px, py, 0.6f, 22);
                return new Color(k * (0.95f + 0.1f * N(px, py, 0.03f, 23)), k, k * 0.95f, 1);
            }, 256, 0.55f);
            Emit(part, "Hillside", b, new[] { grass }, false, true);
            Done(part.gameObject, "The Hill: 520 x 400 m of wet grass falling 14 m from the tower to the flat riverside, and the far bank rising behind its quay. " +
                                  "The road, pavements and lamps are the Street Details.");
        }

        [MenuItem(Menu + "Neighbouring Blocks", false, 32)]
        public static void Neighbours()
        {
            var part = Part("Neighbouring Blocks").transform;
            int n = 0;
            Action<int, Vector3, int, float, float, int, float> stack = (style, at, floors, w, d, seed, yaw) =>
            {
                GameObject g = RBITowerStackerWindow.Stack(Vector3.zero, style, floors, w, d, style == CityRules.Tenement ? 2.4f : 2.6f, 0.3f + 0.2f * CityRules.Hash(seed, 1, 1), seed, true, true, style != CityRules.DeckAccess, 0.6f);
                g.transform.SetParent(part, false);
                g.transform.localPosition = at; g.transform.localRotation = Quaternion.Euler(0f, yaw, 0f);
                g.name = (style == CityRules.Tenement ? "Tenement " : style == CityRules.DeckAccess ? "Tower " : "Shops ") + (++n);
            };
            var roofs = new B.Builder(StreetSubs);
            var glow = new B.Builder(SGlowSubs);
            // A twin tower to the east, and terraced tenements stepping down the hill either side of the road, with
            // chimney stacks, pots, TV aerials and satellite dishes on their roofs.
            stack(CityRules.DeckAccess, new Vector3(52f, 0f, 8f), 12, 30f, 12f, 21, 0f);
            int tn = 0;
            for (int i = 0; i < 6; i++)
            {
                float z = -36f - i * 22f;
                if (Mathf.Abs(z - ViaductZ) < 14f) continue;   // the viaduct crosses here
                foreach (var t in new[] { (-50f, 4, 90f, 20f), (22f, 4 - (i % 2), -90f, 19f), (-82f, 3 + (i % 2), 90f, 20f), (56f, 3, -90f, 20f) })
                {
                    float x = t.Item1, gy = GroundY(x, z) - 0.4f;
                    stack(CityRules.Tenement, new Vector3(x, gy, z), t.Item2, t.Item4, 12f, 40 + i * 4 + tn % 4, t.Item3);
                    // A stone plinth under it, down into the slope, so its downhill end doesn't float.
                    roofs.Box(Embankment, new Vector3(x, gy - 1.6f, z), new Vector3(12.3f, 3.4f, t.Item4 + 0.3f), false);
                    RoofClutter(roofs, glow, new Vector3(x, gy + CityRules.BuildingHeight(CityRules.Tenement, t.Item2), z), t.Item4, 40 + tn);
                    tn++;
                }
            }
            // Low-rise shops between the hill and the riverside street, their fronts to the river: lit shopfronts, neon
            // fascias, awnings and a half-down shutter; and rooftop signs facing up the hill to the flat (made-up names).
            string[] names = { "NEON ROLLS", "LATE TAKEAWAY", "HAIR \u00B7 NAILS", "MEGAMALL", "24HR VIDEO" };
            Color[] colours = { Neon, Sodium, Rose, Haze, Lamp };
            float[] xs = { -100f, -64f, 36f, 72f, 108f };
            float sy = RiverY + 2f;
            for (int i = 0; i < names.Length; i++)
            {
                float x = xs[i];
                stack(CityRules.LowRise, new Vector3(x, sy - 0.3f, ShopZ), 2, 20f, 10f, 80 + i, 180f);
                float h = CityRules.BuildingHeight(CityRules.LowRise, 2);
                NeonSign(part, names[i], new Vector3(x, sy + 3.75f, ShopZ - 5.15f), Vector3.back, 12f, 1.3f, i, colours[i]);
                NeonSign(part, names[i], new Vector3(x, sy + h + 3.2f, ShopZ + 2f), Vector3.forward, 13f, 3.2f, 20 + i, colours[i]);
                foreach (float k in new[] { -5f, 5f }) roofs.Beam(StreetMetal, new Vector3(x + k, sy + h, ShopZ + 2.2f), new Vector3(x + k, sy + h + 1.8f, ShopZ + 2.2f), 0.18f);
                // An awning in stripes over the shopfront.
                for (int k = 0; k < 10; k++)
                    roofs.Poly4(k % 2 == 0 ? CarRed + i % 3 : WhitePaint, new Vector3(x - 8f + k * 1.6f, sy + 3.0f, ShopZ - 5.05f), new Vector3(x - 6.4f + k * 1.6f, sy + 3.0f, ShopZ - 5.05f),
                                new Vector3(x - 6.4f + k * 1.6f, sy + 2.5f, ShopZ - 6.6f), new Vector3(x - 8f + k * 1.6f, sy + 2.5f, ShopZ - 6.6f), new Vector3(0, 0.95f, -0.3f).normalized);
                if (i == 3)
                    for (int k = 0; k < 14; k++) roofs.Box(BinGrey, new Vector3(x + 4f, sy + 2.3f - k * 0.08f, ShopZ - 5.08f), new Vector3(6f, 0.07f, 0.04f));
                RoofClutter(roofs, glow, new Vector3(x - 5f, sy + h, ShopZ - 1f), 6f, 120 + i);
            }
            Emit(part, "Roofs (chimneys, aerials, dishes, awnings)", roofs, StreetMats(), false, false);
            GameObject gl = Emit(part, "Roof Glows", glow, StreetGlows(), false, false);
            gl.GetComponent<MeshRenderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            Done(part.gameObject, "Neighbouring Blocks: a twin deck-access tower, " + tn + " tenements stepping down the hill with chimneys, aerials and dishes, and five " +
                                  "shops with neon fascias, awnings and rooftop signs facing the flat (" + string.Join(", ", names) + ").");
        }

        /// Chimney stacks with pots, a TV aerial and a satellite dish or two along a roof `length` long (along z here).
        static void RoofClutter(B.Builder b, B.Builder g, Vector3 roof, float length, int seed)
        {
            int stacks = Mathf.Max(1, Mathf.RoundToInt(length / 9f));
            for (int i = 0; i < stacks; i++)
            {
                Vector3 c = roof + new Vector3((H(seed, i) - 0.5f) * 3f, 0f, -length * 0.5f + (i + 0.5f) * length / stacks);
                b.Box(Embankment, c + Vector3.up * 0.8f, new Vector3(0.9f, 1.6f, 2.2f), false);
                b.Box(Cope, c + Vector3.up * 1.65f, new Vector3(1.0f, 0.1f, 2.3f), false);
                for (int k = 0; k < 4; k++) Lathe(b, PlayRed, At(c + new Vector3(0, 1.7f, -0.75f + k * 0.5f)), new[] { new Vector2(0.14f, 0f), new Vector2(0.11f, 0.35f), new Vector2(0.13f, 0.42f) }, 8);
            }
            Vector3 ae = roof + new Vector3(1f, 0f, length * 0.3f);
            b.Cyl(StreetMetal, ae + Vector3.up * 1.5f, Vector3.up, 0.03f, 1.5f, 5, false);
            b.Beam(StreetMetal, ae + new Vector3(-0.6f, 2.8f, 0f), ae + new Vector3(0.6f, 2.8f, 0f), 0.03f);
            for (int k = 0; k < 6; k++) b.Beam(StreetMetal, ae + new Vector3(-0.5f + k * 0.2f, 2.8f, -0.25f), ae + new Vector3(-0.5f + k * 0.2f, 2.8f, 0.25f), 0.015f);
            if (H(seed, 9) > 0.3f)
            {
                Vector3 dp = roof + new Vector3(-1.5f, 0.6f, -length * 0.2f);
                Lathe(b, BinGrey, At(dp, 30f + 60f * H(seed, 3), -60f), new[] { new Vector2(0.001f, 0.12f), new Vector2(0.25f, 0.08f), new Vector2(0.42f, 0f) }, 14);
                Lathe(b, BinGrey, At(dp, 30f + 60f * H(seed, 3), -60f), new[] { new Vector2(0.42f, 0f), new Vector2(0.25f, 0.08f), new Vector2(0.001f, 0.12f) }, 14);
                b.Cyl(StreetMetal, dp + Vector3.down * 0.3f, Vector3.up, 0.03f, 0.3f, 5, false);
            }
            if (H(seed, 4) > 0.75f) Blob(g, SRed, At(roof + new Vector3(0, 0.2f, length * 0.45f)), Vector3.one * 0.12f, null, 8, 6);
        }

        [MenuItem(Menu + "The River", false, 33)]
        public static void River()
        {
            var part = Part("The River").transform;
            Selection.activeGameObject = null;
            if (Prop(B.CreateRiver, part, "RBI Neon River", new Vector3(0f, RiverY, (NearBankEdge + FarBankEdge) * 0.5f), 90f, 1f))
            {
                Transform river = part.Find("RBI Neon River");
                if (river != null) river.localScale = new Vector3(1f, 1f, 1.8f);   // turned along the valley: 540 m long, 60 m across
            }
            Done(part.gameObject, "The River: UnX City's Neon River along the valley floor, with streaks of the city's light. Reflect the riverside signs with UnX City > Neon River: Reflect Selected Lights.");
        }

        [MenuItem(Menu + "Viaduct and Train", false, 35)]
        public static void Viaduct()
        {
            var part = Part("Viaduct and Train").transform;
            // UnX City's viaduct has piers every 15 m from its middle: shift it so the road passes under an arch, not into a pier.
            float z = ViaductZ, ax = RoadX(ViaductZ) - 7.5f, y = GroundY(ax, z) - 1f;
            GameObject v = RBIUnXRailway.CreateViaduct(new Vector3(ax, y, z), 0f);
            v.transform.SetParent(part, true);
            Done(part.gameObject, "Viaduct and Train: UnX City's brick viaduct across the valley at mid-distance, with its train on the server clock (everyone sees the same train).");
        }

        [MenuItem(Menu + "RBI Tower", false, 36)]
        public static void RBITower()
        {
            var part = Part("RBI Tower").transform;
            Vector3 at = new Vector3(70f, GroundY(70f, FarBankZ - 70f), FarBankZ - 70f);
            GameObject t = RBITowerStackerWindow.Stack(Vector3.zero, CityRules.DeckAccess, 30, 26f, 26f, 2.4f, 0.55f, 99, false, true, false, 0.3f);
            t.name = "RBIndustries Tower";
            t.transform.SetParent(part, false); t.transform.localPosition = at; t.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
            float top = CityRules.BuildingHeight(CityRules.DeckAccess, 30);
            Selection.activeGameObject = t;
            Prop(B.CreateBeacon, part, "RBI Roof Beacon", at + new Vector3(0f, top, 0f), 0f);
            // The RBI crown: the company's name on a neon board on all four faces, a rose band round the top, teal light strips
            // up the corners and red aircraft lights.
            var b = new B.Builder(1); var g = new B.Builder(SGlowSubs);
            for (int i = 0; i < 4; i++)
            {
                Quaternion q = Quaternion.Euler(0f, i * 90f, 0f);
                NeonSign(part, "RBINDUSTRIES", at + q * new Vector3(0f, top - 3.4f, -13.25f), q * Vector3.back, 22f, 4.2f, 30, Neon);
                Vector3 c0 = at + q * new Vector3(-13.1f, 0f, -13.1f);
                Tube(g, STeal, Matrix4x4.identity, new[] { c0 + Vector3.up * 4f, c0 + Vector3.up * (top - 7f) }, 0.12f, 6);
                Blob(g, SRed, At(c0 + Vector3.up * (top + 0.3f)), Vector3.one * 0.3f, null, 8, 6);
            }
            var band = new List<Vector3>();
            foreach (var k in new[] { new Vector3(-13.2f, 0, -13.2f), new Vector3(13.2f, 0, -13.2f), new Vector3(13.2f, 0, 13.2f), new Vector3(-13.2f, 0, 13.2f), new Vector3(-13.2f, 0, -13.2f) }) band.Add(at + k + Vector3.up * (top - 0.6f));
            Tube(g, SRose, Matrix4x4.identity, band, 0.15f, 6);
            b.Box(0, at + Vector3.up * (top + 4f), new Vector3(0.5f, 8f, 0.5f), false);
            Blob(g, SRed, At(at + Vector3.up * (top + 8.2f)), Vector3.one * 0.4f, null, 8, 6);
            Emit(part, "Mast", b, new[] { B.Plain("RBI City Mast", B.Hex("#3a3840"), 0.5f, 0.7f) }, false, false);
            GameObject gl = Emit(part, "Crown Glows", g, StreetGlows(), false, false);
            gl.GetComponent<MeshRenderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            Done(part.gameObject, "RBI Tower: a 30-floor tower on the far bank with RBINDUSTRIES neon boards on all four faces, a rose band round the top, teal corner strips, a mast and red aircraft lights.");
        }

        [MenuItem(Menu + "Skyline", false, 39)]
        public static void Skyline()
        {
            var part = Part("Skyline").transform;
            GameObject s = B.CreateSkyline(Vector3.zero, 11);
            s.transform.SetParent(part, false);
            s.transform.localPosition = new Vector3(0f, RiverY + 4f, FarBankZ - 30f);
            s.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
            Done(part.gameObject, "Skyline: UnX City's four cut-out layers beyond the far bank, from 70 m to 320 m away, hazed teal with neon strips.");
        }

        [MenuItem(Menu + "Rain (RBI Atmos)", false, 40)]
        public static void Rain()
        {
            var part = Part("Rain (RBI Atmos)").transform;
            bool ok = Prop(RBI.Atmos.RBIAtmosBuilder.CreateWeather, part, "RBI", new Vector3(0f, FlatY + 1.5f, -3f), 0f);
            if (!ok) Slot(part, "RBI Atmos weather (run EDX Assets > Atmos > Create Weather)", new Vector3(0f, FlatY, 0f));
            // The flat is indoors: inside it the rain stops falling on you and the weather sounds are muffled.
            var weather = Object.FindObjectOfType<RBI.Atmos.RBIWeather>();
            if (weather != null)
            {
                var zone = new GameObject("Indoor Zone (the Flat)");
                zone.transform.SetParent(part, false);
                zone.transform.localPosition = new Vector3((FlatX0 + FlatX1) * 0.5f, FlatY + FlatH * 0.5f, (FlatZ0 + FlatZ1) * 0.5f);
                var col = zone.AddComponent<BoxCollider>();
                col.isTrigger = true; col.size = new Vector3(FlatX1 - FlatX0, FlatH, FlatZ1 - FlatZ0);
                var z = zone.AddUdonSharpComponent<RBI.Atmos.RBIIndoorZone>();
                z.weather = weather;
                EditorUtility.SetDirty(z);
            }
            Done(part.gameObject, ok ? "Rain: RBI Atmos's weather. Set it to rain; the flat's glass streaks and the fog thicken with it."
                                     : "Rain: run EDX Assets > Atmos > Create Weather, then set it to rain.");
        }
    }
}
#endif
