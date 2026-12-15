// RBI UnX Room: CRT power, by Maddie/Matta (E_DX). MIT licence: see LICENSE.md in the package.
// The TV's power button: switches the CRT Screen on (it warms up from a dot) or off (it collapses to a dot), for
// everyone, with the click and the high whine of an old set if you give it sounds. Late joiners see it as it is.
using UdonSharp;
using UnityEngine;
using VRC.SDKBase;

namespace RBI.UnX
{
    [UdonBehaviourSyncMode(BehaviourSyncMode.Manual)]
    public class RBICRTPower : UdonSharpBehaviour
    {
        public Renderer[] screens;
        public bool startOn = true;
        public float warmSeconds = 0.8f;
        public AudioSource click;
        public AudioSource whine;
        [Tooltip("Optional: the screen glow light dims with the set.")]
        public Light glowLight;

        [UdonSynced] [HideInInspector] public bool on;
        [UdonSynced] [HideInInspector] public bool set;
        private float _power;
        private MaterialPropertyBlock _block;
        private int _id;

        private void Start()
        {
            _block = new MaterialPropertyBlock();
            _id = VRCShader.PropertyToID("_Power");
            if (!set) on = startOn;
            _power = on ? 1f : 0f;
            Apply();
        }

        public override void Interact() { _Toggle(); }

        public void _Toggle()
        {
            if (!Networking.IsOwner(gameObject)) Networking.SetOwner(Networking.LocalPlayer, gameObject);
            on = !on;
            set = true;
            RequestSerialization();
            Changed();
        }

        public override void OnDeserialization() { Changed(); }

        private void Changed()
        {
            if (click != null) click.Play();
            if (whine != null) { if (on) whine.Play(); else whine.Stop(); }
        }

        private void Update()
        {
            float target = on ? 1f : 0f;
            if (Mathf.Approximately(_power, target)) return;
            _power = Mathf.MoveTowards(_power, target, Time.deltaTime / Mathf.Max(warmSeconds, 0.05f));
            Apply();
        }

        private void Apply()
        {
            if (screens == null) return;
            for (int i = 0; i < screens.Length; i++)
            {
                Renderer r = screens[i];
                if (r == null) continue;
                r.GetPropertyBlock(_block);
                _block.SetFloat(_id, _power);
                r.SetPropertyBlock(_block);
            }
            if (glowLight != null) glowLight.enabled = _power > 0.05f;
        }
    }
}
