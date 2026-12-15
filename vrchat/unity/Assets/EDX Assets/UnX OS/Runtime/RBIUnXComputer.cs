// RBI UnX OS: the computer, by Maddie/Matta (E_DX). MIT licence: see LICENSE.md in the package.
// A computer that runs inside VRChat. Press the power button and it boots with the E_DX Rose start-up screen to a
// desktop of apps (Notes, Photos, Music, Weather, Clock, Sticky Notes and games). Left alone for a while it plays
// one of the E_DX Rose screensavers; touch it to wake it. Everyone sees the same screen, late joiners too.
// Apps are separate pieces: the same app can also stand in the world as its own panel, and an open app can be
// popped out of the screen to float beside it.
using UdonSharp;
using UnityEngine;
using UnityEngine.UI;
using VRC.SDKBase;

namespace RBI.UnXOS
{
    [UdonBehaviourSyncMode(BehaviourSyncMode.Manual)]
    public class RBIUnXComputer : UdonSharpBehaviour
    {
        [Header("Screen layers")]
        public GameObject offLayer;
        public GameObject bootLayer;
        public GameObject desktopLayer;
        public GameObject saverLayer;
        [Tooltip("The quad that draws the boot screen, wallpaper and screensavers (RBI/UnX/OS Screen).")]
        public Renderer screenArt;

        [Header("Apps")]
        [Tooltip("One window per app, in the same order as the desktop icons.")]
        public GameObject[] appWindows;
        public string[] appNames;
        public Text windowTitle;
        public GameObject windowFrame;
        [Tooltip("Where windows sit on the screen, and where a popped-out window floats.")]
        public Transform screenAnchor;
        public Transform popoutAnchor;

        [Header("Behaviour")]
        public bool startOn = true;
        public float bootSeconds = 4f;
        [Tooltip("Seconds untouched before the screensaver starts (0 = never).")]
        public float idleSeconds = 90f;
        [Tooltip("Minutes before the screensaver changes to another.")]
        public float saverMinutes = 2f;
        [Tooltip("How many screensavers to cycle through (the shader has 8).")]
        [Range(1, 8)] public int saverCount = 8;
        public Text taskbarClock;
        public AudioSource bootSound;

        [UdonSynced] private bool _on;
        [UdonSynced] private int _poweredMs;
        [UdonSynced] private int _touchMs;
        [UdonSynced] private int _app = -1;
        [UdonSynced] private bool _popped;
        [UdonSynced] private bool _set;

        private int _shownScreen = -1, _shownApp = -2, _shownSaver = -1;
        private bool _shownPopped;
        private float _check;
        private MaterialPropertyBlock _block;
        private int _idMode, _idBoot;

        private void Start()
        {
            _block = new MaterialPropertyBlock();
            _idMode = VRCShader.PropertyToID("_Mode");
            _idBoot = VRCShader.PropertyToID("_BootStart");
            if (!_set)
            {
                _on = startOn;
                // Already booted when the world loads.
                _poweredMs = Networking.GetServerTimeInMilliseconds() - Mathf.RoundToInt(bootSeconds * 1000f) - 1000;
                _touchMs = Networking.GetServerTimeInMilliseconds();
            }
        }

        private void Take()
        {
            if (!Networking.IsOwner(gameObject)) Networking.SetOwner(Networking.LocalPlayer, gameObject);
            _set = true;
        }

        public void _Power()
        {
            Take();
            _on = !_on;
            _poweredMs = Networking.GetServerTimeInMilliseconds();
            _touchMs = _poweredMs;
            _app = -1; _popped = false;
            RequestSerialization();
            if (_on && bootSound != null) bootSound.Play();
            Refresh();
        }

        /// Any press on the screen: wakes it from the screensaver and keeps it awake.
        public void _Touch()
        {
            Take();
            _touchMs = Networking.GetServerTimeInMilliseconds();
            RequestSerialization();
            Refresh();
        }

        public void _Open0() { Open(0); } public void _Open1() { Open(1); } public void _Open2() { Open(2); } public void _Open3() { Open(3); }
        public void _Open4() { Open(4); } public void _Open5() { Open(5); } public void _Open6() { Open(6); } public void _Open7() { Open(7); }

        public void _CloseApp() { Take(); _app = -1; _popped = false; _touchMs = Networking.GetServerTimeInMilliseconds(); RequestSerialization(); Refresh(); }

        public void _PopOut()
        {
            if (_app < 0 || popoutAnchor == null) return;
            Take();
            _popped = !_popped;
            _touchMs = Networking.GetServerTimeInMilliseconds();
            RequestSerialization();
            Refresh();
        }

        private void Open(int i)
        {
            if (appWindows == null || i >= appWindows.Length) return;
            Take();
            _app = i;
            _touchMs = Networking.GetServerTimeInMilliseconds();
            RequestSerialization();
            Refresh();
        }

        public override void OnDeserialization() { Refresh(); }

        private void Update()
        {
            _check -= Time.deltaTime;
            if (_check > 0f) return;
            _check = 0.25f;
            Refresh();
            if (taskbarClock != null)
            {
                System.DateTime now = Networking.GetNetworkDateTime().ToLocalTime();
                taskbarClock.text = OSRules.ClockText(now.Hour + now.Minute / 60f, false);
            }
        }

        private void Refresh()
        {
            int now = Networking.GetServerTimeInMilliseconds();
            int screen = OSRules.Screen(_on, now, _poweredMs, _touchMs, bootSeconds, idleSeconds);
            int saver = screen == OSRules.Saver ? OSRules.SaverFor(now, saverCount, saverMinutes, 5) : -1;
            if (screen != _shownScreen || saver != _shownSaver)
            {
                _shownScreen = screen; _shownSaver = saver;
                Show(offLayer, screen == OSRules.Off);
                Show(bootLayer, screen == OSRules.Booting);
                Show(desktopLayer, screen == OSRules.Desktop);
                Show(saverLayer, screen == OSRules.Saver);
                if (screenArt != null)
                {
                    screenArt.enabled = screen != OSRules.Off;
                    screenArt.GetPropertyBlock(_block);
                    // 0-7 screensavers, 8 boot screen, 9 wallpaper.
                    _block.SetFloat(_idMode, screen == OSRules.Saver ? saver : screen == OSRules.Booting ? 8 : 9);
                    _block.SetFloat(_idBoot, Time.timeSinceLevelLoad - OSRules.Seconds(now, _poweredMs));
                    screenArt.SetPropertyBlock(_block);
                }
            }
            int app = screen == OSRules.Desktop ? _app : -1;
            bool popped = app >= 0 && _popped;
            if (app != _shownApp || popped != _shownPopped)
            {
                _shownApp = app; _shownPopped = popped;
                if (appWindows != null) for (int i = 0; i < appWindows.Length; i++) Show(appWindows[i], i == app);
                Show(windowFrame, app >= 0);
                if (windowTitle != null) windowTitle.text = app >= 0 && appNames != null && app < appNames.Length ? appNames[app] : "";
                if (windowFrame != null && screenAnchor != null)
                {
                    Transform target = popped && popoutAnchor != null ? popoutAnchor : screenAnchor;
                    if (windowFrame.transform.parent != target) windowFrame.transform.SetParent(target, false);
                }
            }
        }

        private void Show(GameObject go, bool on) { if (go != null && go.activeSelf != on) go.SetActive(on); }
    }
}
