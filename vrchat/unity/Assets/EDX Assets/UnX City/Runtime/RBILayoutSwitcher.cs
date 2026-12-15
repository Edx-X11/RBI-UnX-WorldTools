// RBI UnX City: layout switcher, by Maddie/Matta (E_DX). MIT licence: see LICENSE.md in the package.
// Swaps what's outside the window: A the river, B the neon street canyon, C the hill (or any layouts you make).
// Everyone sees the same layout, late joiners too. Press it to go to the next one, or wire buttons to _ShowA/B/C.
// Tip: put each layout's own baked reflection probe inside its root, so the room's reflections change with it.
using UdonSharp;
using UnityEngine;
using UnityEngine.UI;
using VRC.SDKBase;

namespace RBI.UnXCity
{
    [UdonBehaviourSyncMode(BehaviourSyncMode.Manual)]
    public class RBILayoutSwitcher : UdonSharpBehaviour
    {
        [Tooltip("One root per layout. Only the chosen one is switched on.")]
        public GameObject[] layouts;
        [Tooltip("Optional: shows the layout's name.")]
        public Text label;
        public int startLayout = 0;
        [Tooltip("Only the instance owner can switch (handy for events). Off: anyone can.")]
        public bool ownerOnly = false;

        [UdonSynced, FieldChangeCallback(nameof(Layout))] private int _layout = -1;

        public int Layout
        {
            set { _layout = value; Apply(); }
            get { return _layout; }
        }

        private void Start()
        {
            if (_layout < 0) { _layout = Mathf.Clamp(startLayout, 0, Count() - 1); Apply(); }
        }

        public override void OnDeserialization() { Apply(); }

        public override void Interact() { _Next(); }

        public void _Next() { Set(CityRules.NextLayout(_layout < 0 ? 0 : _layout, Count())); }
        public void _ShowA() { Set(0); }
        public void _ShowB() { Set(1); }
        public void _ShowC() { Set(2); }

        private int Count() { return layouts == null || layouts.Length == 0 ? 1 : layouts.Length; }

        private void Set(int i)
        {
            if (layouts == null || i < 0 || i >= layouts.Length) return;
            if (ownerOnly && !Networking.LocalPlayer.isInstanceOwner) return;
            if (!Networking.IsOwner(gameObject)) Networking.SetOwner(Networking.LocalPlayer, gameObject);
            Layout = i;
            RequestSerialization();
        }

        private void Apply()
        {
            if (layouts == null) return;
            for (int i = 0; i < layouts.Length; i++)
                if (layouts[i] != null && layouts[i].activeSelf != (i == _layout)) layouts[i].SetActive(i == _layout);
            if (label != null) label.text = CityRules.LayoutName(_layout);
        }
    }
}
