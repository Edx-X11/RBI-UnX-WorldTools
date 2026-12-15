// RBI UnX Room: blinds, by Maddie/Matta (E_DX). MIT licence: see LICENSE.md in the package.
// Venetian blinds everyone sees the same way: tilt the slats open and shut, or pull the whole blind up and down,
// smoothly. Optional: windows using RBI Atmos Window Light dim with the slats (the light between them).
using UdonSharp;
using UnityEngine;
using VRC.SDKBase;

namespace RBI.UnX
{
    [UdonBehaviourSyncMode(BehaviourSyncMode.Manual)]
    public class RBIBlinds : UdonSharpBehaviour
    {
        public Transform[] slats;
        [Tooltip("Scaled down from the top to pull the blind up (its pivot at the top).")]
        public Transform drop;
        [Range(0, 1)] public float startOpen = 0.6f;
        [Range(0, 1)] public float startDown = 1f;
        public float speed = 1.5f;
        [Tooltip("Optional: Window Light materials whose strength follows the light between the slats.")]
        public Material[] windowLights;

        [UdonSynced] [HideInInspector] public float open = -1f;
        [UdonSynced] [HideInInspector] public float down = -1f;
        private float _open, _down;
        private float[] _baseStrength;

        private void Start()
        {
            if (open < 0f) open = startOpen;
            if (down < 0f) down = startDown;
            _open = open; _down = down;
            if (windowLights != null)
            {
                _baseStrength = new float[windowLights.Length];
                for (int i = 0; i < windowLights.Length; i++) _baseStrength[i] = windowLights[i] != null && windowLights[i].HasProperty("_Strength") ? windowLights[i].GetFloat("_Strength") : 1f;
            }
            Apply();
        }

        private void Take() { if (!Networking.IsOwner(gameObject)) Networking.SetOwner(Networking.LocalPlayer, gameObject); }

        public void _Tilt()
        {
            Take();
            open = open > 0.5f ? 0f : 1f;
            RequestSerialization();
        }

        public void _UpDown()
        {
            Take();
            down = down > 0.5f ? 0.12f : 1f;
            RequestSerialization();
        }

        public override void Interact() { _Tilt(); }

        private void Update()
        {
            if (Mathf.Approximately(_open, open) && Mathf.Approximately(_down, down)) return;
            _open = RoomRules.Move(_open, open, speed, Time.deltaTime);
            _down = RoomRules.Move(_down, down, speed * 0.5f, Time.deltaTime);
            Apply();
        }

        private void Apply()
        {
            float angle = RoomRules.SlatAngle(_open);
            if (slats != null)
                for (int i = 0; i < slats.Length; i++) if (slats[i] != null) slats[i].localRotation = Quaternion.Euler(angle, 0f, 0f);
            if (drop != null) { Vector3 s = drop.localScale; drop.localScale = new Vector3(s.x, Mathf.Max(0.02f, _down), s.z); }
            if (windowLights == null || _baseStrength == null) return;
            float through = Mathf.Lerp(1f, RoomRules.LightThrough(angle, 0.1f), _down);
            for (int i = 0; i < windowLights.Length; i++)
                if (windowLights[i] != null && windowLights[i].HasProperty("_Strength")) windowLights[i].SetFloat("_Strength", _baseStrength[i] * through);
        }
    }
}
