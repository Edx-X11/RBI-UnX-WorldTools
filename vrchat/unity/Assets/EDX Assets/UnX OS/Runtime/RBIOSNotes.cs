// RBI UnX OS: Notes app, by Maddie/Matta (E_DX). MIT licence: see LICENSE.md in the package.
// Pages of text you write in the editor and bake into the world: a welcome, the world's story, rules, credits.
// Turning the page turns it for everyone. Works in the computer's window and on any number of world panels at once.
using UdonSharp;
using UnityEngine;
using UnityEngine.UI;
using VRC.SDKBase;

namespace RBI.UnXOS
{
    [UdonBehaviourSyncMode(BehaviourSyncMode.Manual)]
    public class RBIOSNotes : UdonSharpBehaviour
    {
        public string[] titles = { "Welcome" };
        [TextArea(4, 12)] public string[] pages = { "Write your notes in the Inspector." };
        [Header("Views (filled in by the builder; add more panels from the RBI Hub)")]
        public Text[] titleViews;
        public Text[] bodyViews;
        public Text[] pageViews;

        [UdonSynced, FieldChangeCallback(nameof(Page))] private int _page;
        public int Page { set { _page = value; Show(); } get { return _page; } }

        private void Start() { Show(); }

        public void _Next() { Go(_page + 1); }
        public void _Back() { Go(_page - 1); }

        private void Go(int p)
        {
            int n = pages == null ? 0 : pages.Length;
            if (n == 0) return;
            if (!Networking.IsOwner(gameObject)) Networking.SetOwner(Networking.LocalPlayer, gameObject);
            Page = ((p % n) + n) % n;
            RequestSerialization();
        }

        private void Show()
        {
            int n = pages == null ? 0 : pages.Length;
            int p = n == 0 ? 0 : ((_page % n) + n) % n;
            string title = titles != null && p < titles.Length ? titles[p] : "Notes";
            string body = n == 0 ? "" : pages[p];
            string count = n == 0 ? "" : (p + 1) + " / " + n;
            if (titleViews != null) for (int i = 0; i < titleViews.Length; i++) if (titleViews[i] != null) titleViews[i].text = title;
            if (bodyViews != null) for (int i = 0; i < bodyViews.Length; i++) if (bodyViews[i] != null) bodyViews[i].text = body;
            if (pageViews != null) for (int i = 0; i < pageViews.Length; i++) if (pageViews[i] != null) pageViews[i].text = count;
        }
    }
}
