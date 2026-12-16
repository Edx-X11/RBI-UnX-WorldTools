// RBI UnX OS: editor tools, by Maddie/Matta (E_DX). MIT licence: see LICENSE.md in the package.
// Everything is also on the UnX OS page of the RBI Hub (EDX Assets > RBI Hub).
//   Create UnX Computer       a Y2K monitor running UnX OS: start-up screen, desktop, apps, screensavers
//   App Panel...              any app on its own in the world (pinboard, photo frame, remote, clock...), optionally
//                             sharing its content with the computer's copy of the app
#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using UdonSharp;
using UdonSharpEditor;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using VRC.Udon;
using Object = UnityEngine.Object;

namespace RBI.UnXOS
{
    public static class RBIUnXOSBuilder
    {
        public const string Folder = "Assets/EDX Assets/UnX OS";
        public const string Gen = Folder + "/Generated";
        public const string Menu = "EDX Assets/UnX OS/";

        public static readonly Color Night = Hex("#160c12"), Rose = Hex("#e7a3ad"), Haze = Hex("#3fa6a0"), Neon = Hex("#e0408f"),
            Lamp = Hex("#f2c46a"), Panel = Hex("#24161d"), Raised = Hex("#33212a"), Ink = Hex("#f6e9ec"), Muted = Hex("#bfa6ad");

        public static Color Hex(string h) { Color c; ColorUtility.TryParseHtmlString(h, out c); return c; }

        // App ids, in desktop order.
        public const int Notes = 0, Photos = 1, Music = 2, Weather = 3, Clock = 4, Sticky = 5, Noughts = 6, Guess = 7;
        public static readonly string[] AppNames = { "Notes", "Photos", "Music", "Weather", "Clock", "Sticky Notes", "Noughts & Crosses", "Daily Guess" };
        private static readonly Color[] AppColours = { Hex("#e7a3ad"), Hex("#f2c46a"), Hex("#e0408f"), Hex("#3fa6a0"), Hex("#f6e9ec"), Hex("#f29a3a"), Hex("#b9a0f0"), Hex("#8fd6a5") };

        // ------------------------------------------------------------ small helpers

        private static void Folders() { if (!AssetDatabase.IsValidFolder(Gen)) AssetDatabase.CreateFolder(Folder, "Generated"); }

        /// Adds a box that tapers from a front face (fw × fh at z0) to a back face (bw × bh at z1), centred on (0, yc), to the
        /// lists: six faces wound outwards (Unity draws the clockwise side), flat-shaded, with lightmap-friendly separate faces.
        private static void Taper(List<Vector3> v, List<Vector3> n, List<int> t, float fw, float fh, float bw, float bh, float z0, float z1, float yc)
        {
            Vector3 F(float sx, float sy) { return new Vector3(sx * fw / 2, yc + sy * fh / 2, z0); }
            Vector3 B(float sx, float sy) { return new Vector3(sx * bw / 2, yc + sy * bh / 2, z1); }
            var quads = new[]
            {
                new[] { F(-1, -1), F(1, -1), F(1, 1), F(-1, 1) }, new[] { B(1, -1), B(-1, -1), B(-1, 1), B(1, 1) },
                new[] { F(-1, 1), F(1, 1), B(1, 1), B(-1, 1) }, new[] { B(-1, -1), B(1, -1), F(1, -1), F(-1, -1) },
                new[] { F(1, -1), B(1, -1), B(1, 1), F(1, 1) }, new[] { B(-1, -1), F(-1, -1), F(-1, 1), B(-1, 1) },
            };
            Vector3 centre = new Vector3(0f, yc, (z0 + z1) * 0.5f);
            foreach (var q in quads)
            {
                int s0 = v.Count;
                Vector3 fn = Vector3.Cross(q[1] - q[0], q[2] - q[0]).normalized;
                bool flip = Vector3.Dot(fn, (q[0] + q[2]) * 0.5f - centre) < 0f;
                if (flip) fn = -fn;
                foreach (Vector3 p in q) { v.Add(p); n.Add(fn); }
                if (!flip) t.AddRange(new[] { s0, s0 + 1, s0 + 2, s0, s0 + 2, s0 + 3 });
                else t.AddRange(new[] { s0, s0 + 2, s0 + 1, s0, s0 + 3, s0 + 2 });
            }
        }

        private static Mesh SaveMesh(string name, List<Vector3> v, List<Vector3> n, List<int> t)
        {
            Folders();
            string path = Gen + "/" + name + ".asset";
            var m = AssetDatabase.LoadAssetAtPath<Mesh>(path);
            bool fresh = m == null;
            if (fresh) m = new Mesh { name = name };
            m.Clear();
            m.SetVertices(v); m.SetNormals(n); m.SetTriangles(t, 0);
            var uv = new List<Vector2>(); foreach (Vector3 p in v) uv.Add(new Vector2(p.x + p.z, p.y));
            m.SetUVs(0, uv);
            m.RecalculateBounds();
            Unwrapping.GenerateSecondaryUVSet(m);
            if (fresh) AssetDatabase.CreateAsset(m, path); else EditorUtility.SetDirty(m);
            return m;
        }

        private static GameObject Modelled(Transform parent, string name, Mesh mesh, Material mat)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            go.AddComponent<MeshRenderer>().sharedMaterial = mat;
            return go;
        }

        private static Vector3 Here() { return SceneView.lastActiveSceneView != null ? SceneView.lastActiveSceneView.pivot : Vector3.zero; }

        private static Material Mat(string name, string shader, Action<Material> setup = null)
        {
            Folders();
            string path = Gen + "/" + name + ".mat";
            var m = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (m != null) return m;
            Shader s = Shader.Find(shader);
            if (s == null) { Debug.LogWarning("[RBI UnX OS] " + shader + " isn't available: check the Console."); s = Shader.Find("Standard"); }
            m = new Material(s) { enableInstancing = true };
            if (setup != null) setup(m);
            AssetDatabase.CreateAsset(m, path);
            return m;
        }

        private static Material Shell(Color c, string name)
        {
            // RBI UnX Room's see-through Y2K plastic when it's there, gloss Standard otherwise.
            if (Shader.Find("RBI/UnX/Y2K Plastic") != null)
                return Mat("RBI OS Shell " + name, "RBI/UnX/Y2K Plastic", m => m.SetColor("_Tint", new Color(c.r, c.g, c.b, 0.6f)));
            return Mat("RBI OS Shell " + name, "Standard", m => { m.color = c; m.SetFloat("_Glossiness", 0.75f); });
        }

        private static Font UIFont() { return Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf"); }

        private static GameObject Go(string name, Transform parent)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            go.layer = parent != null ? parent.gameObject.layer : 0;
            return go;
        }

        private static RectTransform Rect(GameObject go, Vector2 min, Vector2 max, Vector2 offMin = default(Vector2), Vector2 offMax = default(Vector2))
        {
            var r = (RectTransform)go.transform;
            r.anchorMin = min; r.anchorMax = max; r.offsetMin = offMin; r.offsetMax = offMax;
            return r;
        }

        public static RectTransform Area(Transform parent, string name, Vector2 min, Vector2 max)
        {
            return Rect(Go(name, parent), min, max);
        }

        public static Image Box(Transform parent, string name, Vector2 min, Vector2 max, Color c)
        {
            var go = Go(name, parent);
            Rect(go, min, max);
            var img = go.AddComponent<Image>();
            img.color = c;
            return img;
        }

        public static Text Label(Transform parent, string text, int size, Color c, Vector2 min, Vector2 max, TextAnchor align = TextAnchor.MiddleLeft, FontStyle style = FontStyle.Normal)
        {
            var go = Go("Text", parent);
            Rect(go, min, max, new Vector2(8, 4), new Vector2(-8, -4));
            var t = go.AddComponent<Text>();
            t.font = UIFont(); t.fontSize = size; t.color = c; t.alignment = align; t.fontStyle = style;
            t.text = text;
            t.supportRichText = false;   // players' names and notes show as typed, never as formatting
            t.horizontalOverflow = HorizontalWrapMode.Wrap;
            t.verticalOverflow = VerticalWrapMode.Truncate;
            t.raycastTarget = false;
            return t;
        }

        /// A button that sends Udon events: the app's own, and the computer's _Touch so the screen stays awake.
        public static Button Btn(Transform parent, string label, Vector2 min, Vector2 max, Color c, UdonSharpBehaviour target, string evt, UdonSharpBehaviour toucher, int size = 22)
        {
            var img = Box(parent, label + " Button", min, max, c);
            var b = img.gameObject.AddComponent<Button>();
            var colours = b.colors;
            colours.highlightedColor = new Color(1.15f, 1.15f, 1.15f, 1); colours.pressedColor = new Color(0.8f, 0.8f, 0.8f, 1);
            b.colors = colours;
            var text = Label(img.transform, label, size, Night, Vector2.zero, Vector2.one, TextAnchor.MiddleCenter, FontStyle.Bold);
            text.color = c.grayscale > 0.5f ? Night : Ink;
            Wire(b, target, evt);
            if (toucher != null) Wire(b, toucher, "_Touch");
            return b;
        }

        public static void Wire(Button b, UdonSharpBehaviour target, string evt)
        {
            if (target == null) return;
            UdonBehaviour ub = UdonSharpEditorUtility.GetBackingUdonBehaviour(target);
            if (ub == null) return;
            UnityEventTools.AddStringPersistentListener(b.onClick, new UnityAction<string>(ub.SendCustomEvent), evt);
        }

        public static T[] Add<T>(T[] arr, T item)
        {
            var list = arr == null ? new List<T>() : new List<T>(arr);
            list.Add(item);
            return list.ToArray();
        }

        /// A world-space canvas players can point at in VRChat. px is its size in canvas pixels, width in metres.
        public static Canvas WorldCanvas(Transform parent, string name, Vector2 px, float width, Vector3 localPos)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            float s = width / px.x;
            go.transform.localScale = new Vector3(s, s, s);
            var c = go.AddComponent<Canvas>();
            c.renderMode = RenderMode.WorldSpace;
            ((RectTransform)go.transform).sizeDelta = px;
            go.AddComponent<CanvasScaler>().dynamicPixelsPerUnit = 2f;
            go.AddComponent<GraphicRaycaster>();
            go.AddComponent<VRC.SDK3.Components.VRCUiShape>();
            return c;
        }

        private static void Done(GameObject go, string message)
        {
            EditorSceneManager.MarkSceneDirty(go.scene);
            Selection.activeGameObject = go;
            EditorGUIUtility.PingObject(go);
            Debug.Log("[RBI UnX OS] " + message);
        }

        private static void Dirty(Object o) { EditorUtility.SetDirty(o); }

        // ------------------------------------------------------------ app components

        /// Makes the app's component (the shared state) under `parent`, wired to what's in the scene.
        public static UdonSharpBehaviour NewApp(int app, Transform parent)
        {
            var go = new GameObject("App: " + AppNames[app]);
            go.transform.SetParent(parent, false);
            switch (app)
            {
                case Notes:
                {
                    var a = go.AddUdonSharpComponent<RBIOSNotes>();
                    a.titles = new[] { "Welcome", "The flat", "Credits" };
                    a.pages = new[]
                    {
                        "Welcome in. Make yourself at home: the kettle's on, and the rain isn't stopping any time soon.",
                        "Write about your world here. Pages are set in the Inspector on App: Notes.",
                        "UnX OS by Maddie/Matta (E_DX). Made with E_DX Rose.",
                    };
                    return a;
                }
                case Photos: return go.AddUdonSharpComponent<RBIOSPhotos>();
                case Music:
                {
                    var a = go.AddUdonSharpComponent<RBIOSMusic>();
                    a.boombox = Object.FindObjectOfType<RBI.UnX.RBIBoombox>();
                    return a;
                }
                case Weather:
                {
                    var a = go.AddUdonSharpComponent<RBIOSWeather>();
                    a.weather = Object.FindObjectOfType<RBI.Atmos.RBIWeather>();
                    a.daylight = Object.FindObjectOfType<RBI.Atmos.RBIDaylight>();
                    return a;
                }
                case Clock:
                {
                    var a = go.AddUdonSharpComponent<RBIOSClock>();
                    a.daylight = Object.FindObjectOfType<RBI.Atmos.RBIDaylight>();
                    return a;
                }
                case Sticky: return go.AddUdonSharpComponent<RBIOSStickyNotes>();
                case Noughts: return go.AddUdonSharpComponent<RBIOSNoughts>();
                default: return go.AddUdonSharpComponent<RBIOSDailyGuess>();
            }
        }

        public static UdonSharpBehaviour FindApp(int app)
        {
            switch (app)
            {
                case Notes: return Object.FindObjectOfType<RBIOSNotes>();
                case Photos: return Object.FindObjectOfType<RBIOSPhotos>();
                case Music: return Object.FindObjectOfType<RBIOSMusic>();
                case Weather: return Object.FindObjectOfType<RBIOSWeather>();
                case Clock: return Object.FindObjectOfType<RBIOSClock>();
                case Sticky: return Object.FindObjectOfType<RBIOSStickyNotes>();
                case Noughts: return Object.FindObjectOfType<RBIOSNoughts>();
                default: return Object.FindObjectOfType<RBIOSDailyGuess>();
            }
        }

        // ------------------------------------------------------------ app views

        /// Builds one view of the app inside `area` and registers it with the app, so this view and every other
        /// view of the same app show the same thing.
        public static void View(int app, UdonSharpBehaviour behaviour, RectTransform area, UdonSharpBehaviour toucher)
        {
            Transform t = area;
            var V = Vector2.zero; var O = Vector2.one;
            switch (app)
            {
                case Notes:
                {
                    var a = (RBIOSNotes)behaviour;
                    a.titleViews = Add(a.titleViews, Label(t, "Notes", 34, Rose, new Vector2(0, 0.85f), O, TextAnchor.MiddleLeft, FontStyle.Bold));
                    var body = Label(t, "", 24, Ink, new Vector2(0, 0.14f), new Vector2(1, 0.85f), TextAnchor.UpperLeft);
                    body.verticalOverflow = VerticalWrapMode.Truncate;
                    a.bodyViews = Add(a.bodyViews, body);
                    a.pageViews = Add(a.pageViews, Label(t, "", 20, Muted, new Vector2(0.35f, 0), new Vector2(0.65f, 0.12f), TextAnchor.MiddleCenter));
                    Btn(t, "Back", V, new Vector2(0.3f, 0.12f), Raised, a, "_Back", toucher);
                    Btn(t, "Next", new Vector2(0.7f, 0), new Vector2(1, 0.12f), Rose, a, "_Next", toucher);
                    break;
                }
                case Photos:
                {
                    var a = (RBIOSPhotos)behaviour;
                    var frame = Box(t, "Photo Frame", new Vector2(0, 0.2f), O, Night);
                    var imgGo = Go("Photo", frame.transform);
                    Rect(imgGo, V, O);
                    var img = imgGo.AddComponent<RawImage>();
                    img.raycastTarget = false;
                    a.imageViews = Add(a.imageViews, img);
                    a.captionViews = Add(a.captionViews, Label(t, "", 20, Muted, new Vector2(0, 0.12f), new Vector2(1, 0.2f), TextAnchor.MiddleCenter));
                    Btn(t, "Back", V, new Vector2(0.3f, 0.11f), Raised, a, "_Back", toucher);
                    Btn(t, "Slideshow", new Vector2(0.35f, 0), new Vector2(0.65f, 0.11f), Raised, a, "_Slideshow", toucher);
                    Btn(t, "Next", new Vector2(0.7f, 0), new Vector2(1, 0.11f), Lamp, a, "_Next", toucher);
                    break;
                }
                case Music:
                {
                    var a = (RBIOSMusic)behaviour;
                    Box(t, "Disc", new Vector2(0.38f, 0.5f), new Vector2(0.62f, 0.95f), Neon).raycastTarget = false;
                    a.trackViews = Add(a.trackViews, Label(t, "", 30, Ink, new Vector2(0, 0.33f), new Vector2(1, 0.48f), TextAnchor.MiddleCenter, FontStyle.Bold));
                    a.stateViews = Add(a.stateViews, Label(t, "", 20, Muted, new Vector2(0, 0.22f), new Vector2(1, 0.33f), TextAnchor.MiddleCenter));
                    Btn(t, "Back", new Vector2(0, 0), new Vector2(0.19f, 0.14f), Raised, a, "_Back", toucher);
                    Btn(t, "Vol -", new Vector2(0.2f, 0), new Vector2(0.39f, 0.14f), Raised, a, "_Quieter", toucher);
                    Btn(t, "Play / Pause", new Vector2(0.4f, 0), new Vector2(0.6f, 0.14f), Neon, a, "_PlayPause", toucher, 18);
                    Btn(t, "Vol +", new Vector2(0.61f, 0), new Vector2(0.8f, 0.14f), Raised, a, "_Louder", toucher);
                    Btn(t, "Next", new Vector2(0.81f, 0), new Vector2(1, 0.14f), Raised, a, "_Next", toucher);
                    break;
                }
                case Weather:
                {
                    var a = (RBIOSWeather)behaviour;
                    var bar = Box(t, "Sky", new Vector2(0, 0.62f), O, Haze);
                    bar.raycastTarget = false;
                    a.tintViews = Add(a.tintViews, (Graphic)bar);
                    a.nameViews = Add(a.nameViews, Label(bar.transform, "", 44, Night, V, O, TextAnchor.MiddleCenter, FontStyle.Bold));
                    a.detailViews = Add(a.detailViews, Label(t, "", 26, Ink, new Vector2(0, 0.2f), new Vector2(1, 0.58f), TextAnchor.MiddleCenter));
                    break;
                }
                case Clock:
                {
                    var a = (RBIOSClock)behaviour;
                    a.timeViews = Add(a.timeViews, Label(t, "", 110, Rose, new Vector2(0, 0.35f), O, TextAnchor.MiddleCenter, FontStyle.Bold));
                    a.dateViews = Add(a.dateViews, Label(t, "", 28, Muted, new Vector2(0, 0.15f), new Vector2(1, 0.35f), TextAnchor.MiddleCenter));
                    break;
                }
                case Sticky: StickyView((RBIOSStickyNotes)behaviour, t, toucher); break;
                case Noughts:
                {
                    var a = (RBIOSNoughts)behaviour;
                    var grid = Area(t, "Board", new Vector2(0.2f, 0.18f), new Vector2(0.8f, 1f));
                    for (int i = 0; i < 9; i++)
                    {
                        int x = i % 3, y = 2 - i / 3;
                        var b = Btn(grid, "", new Vector2(x / 3f + 0.01f, y / 3f + 0.01f), new Vector2((x + 1) / 3f - 0.01f, (y + 1) / 3f - 0.01f), Raised, a, "_Cell" + i, toucher);
                        var txt = b.GetComponentInChildren<Text>();
                        txt.fontSize = 64;
                        a.cellViews = Add(a.cellViews, txt);
                    }
                    a.statusViews = Add(a.statusViews, Label(t, "", 22, Ink, new Vector2(0, 0.06f), new Vector2(0.7f, 0.16f)));
                    Btn(t, "New game", new Vector2(0.72f, 0.04f), new Vector2(1, 0.16f), Rose, a, "_NewGame", toucher);
                    break;
                }
                default:
                {
                    var a = (RBIOSDailyGuess)behaviour;
                    Label(t, "Today's number", 26, Muted, new Vector2(0, 0.82f), O, TextAnchor.MiddleCenter);
                    a.guessViews = Add(a.guessViews, Label(t, "50", 120, Rose, new Vector2(0.25f, 0.45f), new Vector2(0.75f, 0.82f), TextAnchor.MiddleCenter, FontStyle.Bold));
                    Btn(t, "-10", new Vector2(0, 0.5f), new Vector2(0.11f, 0.75f), Raised, a, "_Down10", toucher);
                    Btn(t, "-1", new Vector2(0.12f, 0.5f), new Vector2(0.23f, 0.75f), Raised, a, "_Down1", toucher);
                    Btn(t, "+1", new Vector2(0.77f, 0.5f), new Vector2(0.88f, 0.75f), Raised, a, "_Up1", toucher);
                    Btn(t, "+10", new Vector2(0.89f, 0.5f), new Vector2(1, 0.75f), Raised, a, "_Up10", toucher);
                    Btn(t, "Guess", new Vector2(0.35f, 0.3f), new Vector2(0.65f, 0.43f), Rose, a, "_Guess", toucher, 26);
                    a.statusViews = Add(a.statusViews, Label(t, "", 24, Ink, new Vector2(0, 0.05f), new Vector2(1, 0.28f), TextAnchor.MiddleCenter));
                    break;
                }
            }
            Dirty(behaviour);
        }

        private static void StickyView(RBIOSStickyNotes a, Transform t, UdonSharpBehaviour toucher)
        {
            int per = a.slotsPerView;
            var board = Box(t, "Cork", new Vector2(0, 0.24f), Vector2.one, Hex("#5a3b2e"));
            board.raycastTarget = false;
            for (int i = 0; i < per; i++)
            {
                int x = i % 4, y = 2 - (i / 4) % 3;
                var paper = Box(board.transform, "Note " + (i + 1), new Vector2(x / 4f + 0.015f, y / 3f + 0.03f), new Vector2((x + 1) / 4f - 0.015f, (y + 1) / 3f - 0.03f), Rose);
                paper.raycastTarget = false;
                paper.transform.localRotation = Quaternion.Euler(0, 0, (i * 37 % 7 - 3) * 1.2f);   // stuck on by hand
                var text = Label(paper.transform, "", 15, Night, new Vector2(0, 0.25f), Vector2.one, TextAnchor.UpperLeft);
                var who = Label(paper.transform, "", 12, Hex("#5b3d48"), Vector2.zero, new Vector2(0.8f, 0.25f), TextAnchor.LowerLeft, FontStyle.Italic);
                Btn(paper.transform, "x", new Vector2(0.82f, 0.02f), new Vector2(0.98f, 0.2f), new Color(0, 0, 0, 0.15f), a, "_Hide" + i, toucher, 12);
                a.slots = Add(a.slots, paper.gameObject);
                a.slotTexts = Add(a.slotTexts, text);
                a.slotAuthors = Add(a.slotAuthors, who);
                a.slotPapers = Add(a.slotPapers, (Graphic)paper);
            }
            // The writing strip: colours, the text box, stick it up, take mine down.
            string[] names = { "Rose", "Haze", "Lamp", "Neon" };
            for (int c = 0; c < 4; c++)
                Btn(t, "", new Vector2(c * 0.05f, 0.13f), new Vector2(c * 0.05f + 0.045f, 0.21f), a.paper[c], a, "_" + names[c], toucher);
            if (a.input == null) a.input = Input(t, new Vector2(0.21f, 0.12f), new Vector2(0.76f, 0.22f));
            else Label(t, "Write in the note box on the main board", 16, Muted, new Vector2(0.21f, 0.12f), new Vector2(0.76f, 0.22f));
            Btn(t, "Stick it up", new Vector2(0.77f, 0.12f), new Vector2(1, 0.22f), Rose, a, "_Post", toucher, 18);
            a.statusViews = Add(a.statusViews, Label(t, "Notes stay up while their writer is here, and come back when they visit again.", 15, Muted, new Vector2(0, 0), new Vector2(0.62f, 0.11f)));
            Btn(t, "Take mine down", new Vector2(0.63f, 0.01f), new Vector2(0.84f, 0.1f), Raised, a, "_RemoveMine", toucher, 14);
            Btn(t, "Show all", new Vector2(0.85f, 0.01f), new Vector2(1, 0.1f), Raised, a, "_ShowAll", toucher, 14);
        }

        private static InputField Input(Transform parent, Vector2 min, Vector2 max)
        {
            var bg = Box(parent, "Note Box", min, max, Ink);
            var field = bg.gameObject.AddComponent<InputField>();
            var text = Label(bg.transform, "", 18, Night, Vector2.zero, Vector2.one);
            text.raycastTarget = false;
            var hint = Label(bg.transform, "Write a note (140 letters)", 18, new Color(0.35f, 0.3f, 0.32f), Vector2.zero, Vector2.one, TextAnchor.MiddleLeft, FontStyle.Italic);
            field.textComponent = text;
            field.placeholder = hint;
            field.characterLimit = OSRules.MaxNoteLength;
            field.lineType = InputField.LineType.SingleLine;
            RBI.Core.EDXUIKit.HoldWhileTyping(field);   // you stand still while you write
            return field;
        }

        // ------------------------------------------------------------ the computer

        [MenuItem(Menu + "Create UnX Computer", false, 10)]
        public static void CreateComputer()
        {
            var root = new GameObject("RBI UnX Computer");
            Undo.RegisterCreatedObjectUndo(root, "UnX Computer");
            root.transform.position = Here();

            // A chunky Y2K monitor: see-through Rose shell, a dark bezel, the screen.
            const float W = 0.48f, H = 0.36f;
            // Modelled as in Harborlight Loft: a cabinet round the screen, the tube housing tapering back, a neck and a foot.
            var mv = new List<Vector3>(); var mn = new List<Vector3>(); var mt = new List<int>();
            Taper(mv, mn, mt, W + 0.08f, H + 0.08f, W + 0.08f, H + 0.08f, -0.01f, 0.09f, 0.3f);
            Taper(mv, mn, mt, W + 0.02f, H + 0.02f, W * 0.55f, H * 0.55f, 0.09f, 0.34f, 0.31f);
            Taper(mv, mn, mt, 0.1f, 0.12f, 0.1f, 0.12f, 0.1f, 0.2f, 0.1f);
            Taper(mv, mn, mt, 0.3f, 0.04f, 0.3f, 0.04f, 0.02f, 0.3f, 0.02f);
            var shell = Modelled(root.transform, "Monitor", SaveMesh("RBI OS Monitor", mv, mn, mt), Shell(Rose, "Rose"));
            var mc = shell.AddComponent<BoxCollider>();
            mc.center = new Vector3(0f, 0.3f, 0.16f); mc.size = new Vector3(W + 0.08f, H + 0.08f, 0.34f);

            var art = GameObject.CreatePrimitive(PrimitiveType.Quad);
            art.name = "Screen Art"; art.transform.SetParent(root.transform, false);
            art.transform.localPosition = new Vector3(0, 0.3f, -0.012f); art.transform.localRotation = Quaternion.Euler(0, 0, 0);
            art.transform.localScale = new Vector3(W, H, 1);
            Object.DestroyImmediate(art.GetComponent<Collider>());
            art.GetComponent<Renderer>().sharedMaterial = Mat("RBI OS Screen", "RBI/UnX/OS Screen", m => m.SetFloat("_Aspect", W / H));

            // The screen's UI, just in front of the art. 1024 x 768 canvas pixels.
            var canvas = WorldCanvas(root.transform, "Screen UI", new Vector2(1024, 768), W, new Vector3(0, 0.3f, -0.014f));
            Transform ui = canvas.transform;

            var appsRoot = new GameObject("Apps").transform;
            appsRoot.SetParent(root.transform, false);

            var pc = root.AddUdonSharpComponent<RBIUnXComputer>();
            pc.screenArt = art.GetComponent<Renderer>();

            // Off: a power button in the middle of the dark screen.
            var off = Box(ui, "Off", Vector2.zero, Vector2.one, Color.black);
            Btn(off.transform, "Power", new Vector2(0.4f, 0.42f), new Vector2(0.6f, 0.58f), Rose, pc, "_Power", null, 28);
            pc.offLayer = off.gameObject;

            var boot = Area(ui, "Start-up", Vector2.zero, Vector2.one);
            Label(boot, "UnX OS", 40, Rose, new Vector2(0, 0.08f), new Vector2(1, 0.17f), TextAnchor.MiddleCenter, FontStyle.Bold);
            pc.bootLayer = boot.gameObject;

            // The screensaver layer: one big invisible button that wakes it.
            var saver = Box(ui, "Screensaver", Vector2.zero, Vector2.one, new Color(0, 0, 0, 0));
            var wake = saver.gameObject.AddComponent<Button>();
            Wire(wake, pc, "_Touch");
            pc.saverLayer = saver.gameObject;

            // Desktop: icons, a taskbar with the clock and power, and the window area.
            var desk = Area(ui, "Desktop", Vector2.zero, Vector2.one);
            pc.desktopLayer = desk.gameObject;
            var icons = Area(desk, "Icons", new Vector2(0.02f, 0.1f), new Vector2(0.98f, 0.98f));
            for (int i = 0; i < AppNames.Length; i++)
            {
                int x = i % 4, y = 1 - i / 4;
                var cell = Area(icons, AppNames[i], new Vector2(x / 4f, 0.55f + y * 0.22f), new Vector2((x + 1) / 4f, 0.55f + (y + 1) * 0.22f));
                Btn(cell, AppNames[i].Substring(0, 1), new Vector2(0.3f, 0.3f), new Vector2(0.7f, 1f), AppColours[i], pc, "_Open" + i, null, 44);
                Label(cell, AppNames[i], 18, Ink, new Vector2(0, 0), new Vector2(1, 0.3f), TextAnchor.MiddleCenter);
            }
            var bar = Box(desk, "Taskbar", Vector2.zero, new Vector2(1, 0.07f), new Color(Night.r, Night.g, Night.b, 0.9f));
            Btn(bar.transform, "Power", new Vector2(0.005f, 0.12f), new Vector2(0.1f, 0.88f), Rose, pc, "_Power", null, 18);
            Label(bar.transform, "UnX OS", 20, Rose, new Vector2(0.11f, 0), new Vector2(0.4f, 1), TextAnchor.MiddleLeft, FontStyle.Bold);
            pc.taskbarClock = Label(bar.transform, "21:00", 22, Ink, new Vector2(0.8f, 0), new Vector2(0.995f, 1), TextAnchor.MiddleRight);

            var anchor = Area(desk, "Window Anchor", new Vector2(0.5f, 0.54f), new Vector2(0.5f, 0.54f));
            pc.screenAnchor = anchor;

            // The window: title bar with pop-out and close, then one content area per app.
            var frame = Box(anchor, "Window", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Panel);
            ((RectTransform)frame.transform).sizeDelta = new Vector2(820, 600);
            pc.windowFrame = frame.gameObject;
            var titleBar = Box(frame.transform, "Title Bar", new Vector2(0, 0.92f), Vector2.one, Raised);
            pc.windowTitle = Label(titleBar.transform, "", 24, Rose, Vector2.zero, new Vector2(0.7f, 1), TextAnchor.MiddleLeft, FontStyle.Bold);
            Btn(titleBar.transform, "Pop out", new Vector2(0.72f, 0.1f), new Vector2(0.88f, 0.9f), Haze, pc, "_PopOut", null, 18);
            Btn(titleBar.transform, "Close", new Vector2(0.89f, 0.1f), new Vector2(0.995f, 0.9f), Rose, pc, "_CloseApp", null, 18);
            var content = Area(frame.transform, "Content", new Vector2(0.02f, 0.03f), new Vector2(0.98f, 0.9f));

            var windows = new GameObject[AppNames.Length];
            for (int i = 0; i < AppNames.Length; i++)
            {
                var area = Area(content, AppNames[i], Vector2.zero, Vector2.one);
                var app = FindApp(i) ?? NewApp(i, appsRoot);   // share an app that's already in the scene
                View(i, app, area, pc);
                windows[i] = area.gameObject;
                area.gameObject.SetActive(false);
            }
            pc.appWindows = windows;
            pc.appNames = (string[])AppNames.Clone();
            frame.gameObject.SetActive(false);

            // Where a popped-out window floats: beside the monitor, facing the same way.
            var pop = WorldCanvas(root.transform, "Pop-out", new Vector2(900, 680), 0.6f, new Vector3(0.62f, 0.45f, -0.05f));
            pop.transform.localRotation = Quaternion.Euler(0, -18f, 0);
            pc.popoutAnchor = pop.transform;

            Dirty(pc);
            Done(root, "UnX Computer: press Power to start it. Apps: " + string.Join(", ", AppNames) + ". Put your own notes on " +
                       "App: Notes and pictures on App: Photos. Make standalone panels from UnX OS > App Panel....");
        }

        [MenuItem(Menu + "App Panel...", false, 11)]
        private static void OpenPanels() { EditorWindow.GetWindow<RBIAppPanelWindow>(false, "App Panel", true); }

        // ------------------------------------------------------------ standalone app panels

        public const int FramePlastic = 0, FrameHolo = 1, FrameCRT = 2, FrameBare = 3;

        public static GameObject CreatePanel(int app, int frame, bool share)
        {
            var root = new GameObject("RBI " + AppNames[app] + " Panel");
            Undo.RegisterCreatedObjectUndo(root, "App Panel");
            root.transform.position = Here();
            Vector2 px = app == Sticky ? new Vector2(1000, 760) : app == Clock ? new Vector2(700, 420) : new Vector2(820, 600);
            float width = app == Sticky ? 1.0f : app == Clock ? 0.42f : 0.55f;
            float height = width * px.y / px.x;

            if (frame == FramePlastic || frame == FrameCRT)
            {
                // A plastic frame, or for CRT a cabinet with the tube housing tapering back.
                var fv = new List<Vector3>(); var fnn = new List<Vector3>(); var ft = new List<int>();
                if (frame == FrameCRT)
                {
                    Taper(fv, fnn, ft, width + 0.05f, height + 0.05f, width + 0.05f, height + 0.05f, 0f, 0.07f, 0f);
                    Taper(fv, fnn, ft, width, height, width * 0.55f, height * 0.55f, 0.07f, 0.26f, 0f);
                }
                else Taper(fv, fnn, ft, width + 0.05f, height + 0.05f, width + 0.05f, height + 0.05f, 0.0025f, 0.0275f, 0f);
                var back = Modelled(root.transform, "Frame", SaveMesh("RBI OS Frame " + (frame == FrameCRT ? "CRT " : "") + width.ToString("0.00") + "x" + height.ToString("0.00"), fv, fnn, ft), null);
                var bc = back.AddComponent<BoxCollider>();
                bc.center = new Vector3(0, 0, frame == FrameCRT ? 0.12f : 0.015f);
                bc.size = new Vector3(width + 0.05f, height + 0.05f, frame == FrameCRT ? 0.24f : 0.025f);
                back.GetComponent<Renderer>().sharedMaterial = frame == FrameCRT
                    ? Mat("RBI OS CRT Bezel", "Standard", m => { m.color = Hex("#2a2730"); m.SetFloat("_Glossiness", 0.5f); })
                    : Shell(AppColours[app], AppNames[app]);
            }

            var canvas = WorldCanvas(root.transform, "Panel UI", px, width, new Vector3(0, 0, -0.002f));
            var bg = Box(canvas.transform, "Background", Vector2.zero, Vector2.one, frame == FrameBare ? new Color(0, 0, 0, 0) : Panel);
            if (frame == FrameHolo && Shader.Find("RBI/UnX/Holo Panel") != null)
                bg.material = Mat("RBI OS Holo Panel", "RBI/UnX/Holo Panel");
            Label(bg.transform, AppNames[app], 26, AppColours[app], new Vector2(0, 0.91f), Vector2.one, TextAnchor.MiddleLeft, FontStyle.Bold);
            var area = Area(bg.transform, "Content", new Vector2(0.03f, 0.04f), new Vector2(0.97f, 0.9f));

            UdonSharpBehaviour behaviour = share ? FindApp(app) : null;
            if (behaviour == null) behaviour = NewApp(app, root.transform);
            View(app, behaviour, area, null);
            Done(root, AppNames[app] + " panel" + (share && behaviour.transform.parent != root.transform ? ", sharing its content with the app already in the scene." : "."));
            return root;
        }
    }

    public class RBIAppPanelWindow : EditorWindow
    {
        private int _app, _frame;
        private bool _share = true;
        private static readonly string[] Frames = { "Y2K plastic", "Holo glass", "CRT bezel", "Bare" };

        private void OnGUI()
        {
            EditorGUILayout.LabelField("Put an app in the world on its own", EditorStyles.boldLabel);
            _app = EditorGUILayout.Popup("App", _app, RBIUnXOSBuilder.AppNames);
            _frame = GUILayout.Toolbar(_frame, Frames);
            _share = EditorGUILayout.Toggle(new GUIContent("Share with the computer", "Show the same content as the same app on a UnX Computer (or another panel) already in the scene"), _share);
            EditorGUILayout.HelpBox(Hint(_app), MessageType.None);
            if (GUILayout.Button("Create Panel", GUILayout.Height(28))) RBIUnXOSBuilder.CreatePanel(_app, _frame, _share);
        }

        private static string Hint(int app)
        {
            switch (app)
            {
                case RBIUnXOSBuilder.Notes: return "A noticeboard of pages you write in the Inspector.";
                case RBIUnXOSBuilder.Photos: return "A photo frame for the shelf: add your pictures on App: Photos.";
                case RBIUnXOSBuilder.Music: return "A remote for the UnX Room boombox, for beside the bed.";
                case RBIUnXOSBuilder.Weather: return "A bedside weather display, read from RBI Atmos.";
                case RBIUnXOSBuilder.Clock: return "A wall clock that agrees with the sky when RBI Daylight is in the scene.";
                case RBIUnXOSBuilder.Sticky: return "A pinboard (or the fridge) for everyone's sticky notes.";
                case RBIUnXOSBuilder.Noughts: return "A tabletop game for two.";
                default: return "Today's number to guess, the same for everyone.";
            }
        }
    }
}
#endif
