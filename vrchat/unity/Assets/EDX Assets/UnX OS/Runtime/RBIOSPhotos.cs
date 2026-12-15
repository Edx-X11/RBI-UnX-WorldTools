// RBI UnX OS: Photos app, by Maddie/Matta (E_DX). MIT licence: see LICENSE.md in the package.
// A photo frame for pictures you add in the editor (your own, or ones you have the rights to). Flick through them,
// or let the slideshow run: either way everyone sees the same photo, late joiners too.
using UdonSharp;
using UnityEngine;
using UnityEngine.UI;
using VRC.SDKBase;

namespace RBI.UnXOS
{
    [UdonBehaviourSyncMode(BehaviourSyncMode.Manual)]
    public class RBIOSPhotos : UdonSharpBehaviour
    {
        public Texture[] photos;
        public string[] captions;
        [Tooltip("Seconds per photo in the slideshow.")]
        public float slideSeconds = 8f;
        public bool startSlideshow = true;
        [Header("Views (filled in by the builder; add more panels from the RBI Hub)")]
        public RawImage[] imageViews;
        public Text[] captionViews;

        [UdonSynced] private int _chosen;
        [UdonSynced] private int _chosenMs;
        [UdonSynced] private bool _slideshow;
        [UdonSynced] private bool _set;
        private int _shown = -1;
        private float _check;

        private void Start() { if (!_set) _slideshow = startSlideshow; }

        public void _Next() { Choose(Current() + 1, _slideshow); }
        public void _Back() { Choose(Current() - 1, _slideshow); }
        public void _Slideshow() { Choose(Current(), !_slideshow); }

        private int Count() { return photos == null ? 0 : photos.Length; }

        private int Current()
        {
            return OSRules.Slide(Networking.GetServerTimeInMilliseconds(), _chosenMs, _chosen, Count(), _slideshow ? slideSeconds : 0f);
        }

        private void Choose(int i, bool slideshow)
        {
            int n = Count();
            if (n == 0) return;
            if (!Networking.IsOwner(gameObject)) Networking.SetOwner(Networking.LocalPlayer, gameObject);
            _chosen = ((i % n) + n) % n;
            _chosenMs = Networking.GetServerTimeInMilliseconds();
            _slideshow = slideshow;
            _set = true;
            RequestSerialization();
            _shown = -1;
        }

        public override void OnDeserialization() { _shown = -1; }

        // Fits the photo inside its frame without stretching it (letterboxed).
        private void Fit(RectTransform r, float aspect)
        {
            RectTransform frame = (RectTransform)r.parent;
            if (frame == null) return;
            Vector2 box = frame.rect.size;
            if (box.x <= 0f || box.y <= 0f) return;
            Vector2 size = box.x / box.y > aspect ? new Vector2(box.y * aspect, box.y) : new Vector2(box.x, box.x / aspect);
            r.anchorMin = new Vector2(0.5f, 0.5f);
            r.anchorMax = new Vector2(0.5f, 0.5f);
            r.sizeDelta = size;
            r.anchoredPosition = Vector2.zero;
        }

        private void Update()
        {
            _check -= Time.deltaTime;
            if (_check > 0f && _shown >= 0) return;
            _check = 0.5f;
            int n = Count();
            if (n == 0) return;
            int i = Current();
            if (i == _shown) return;
            _shown = i;
            Texture t = photos[i];
            string cap = captions != null && i < captions.Length ? captions[i] : "";
            float aspect = t != null && t.height > 0 ? (float)t.width / t.height : 1f;
            if (imageViews != null) for (int v = 0; v < imageViews.Length; v++) if (imageViews[v] != null) imageViews[v].texture = t;
            if (imageViews != null) for (int v = 0; v < imageViews.Length; v++) if (imageViews[v] != null) Fit(imageViews[v].rectTransform, aspect);
            if (captionViews != null) for (int v = 0; v < captionViews.Length; v++) if (captionViews[v] != null) captionViews[v].text = cap;
        }
    }
}
