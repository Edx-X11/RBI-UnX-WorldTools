// RBI UnX City: beacon and tank lights, by Maddie/Matta (E_DX). MIT licence: see LICENSE.md in the package.
// The red aviation beacon on the tower's roof, flashing, or the slow breathing glow of the lit water tank. Runs on
// the server clock, so it blinks in time for everyone. Works on any material using RBI/UnX/City Glow.
using UdonSharp;
using UnityEngine;
using VRC.SDKBase;

namespace RBI.UnXCity
{
    [UdonBehaviourSyncMode(BehaviourSyncMode.None)]
    public class RBIBeacon : UdonSharpBehaviour
    {
        [Tooltip("Flash = the red aviation beacon. Pulse = the water tank's slow glow.")]
        public bool pulse = false;
        [Tooltip("Seconds between flashes (or one full breath for Pulse).")]
        public float period = 2.4f;
        public Renderer[] lamps;
        public Light lamp;
        public float lightIntensity = 2.5f;
        [Tooltip("Shifts the timing, so two beacons on different towers don't flash together.")]
        public float offsetSeconds = 0f;

        private MaterialPropertyBlock _block;
        private int _id;

        private void Start()
        {
            _block = new MaterialPropertyBlock();
            _id = VRCShader.PropertyToID("_Glow");
        }

        private void Update()
        {
            uint ms = (uint)Networking.GetServerTimeInMilliseconds();
            float t = (ms - (ms / 3600000u) * 3600000u) / 1000f + offsetSeconds;   // the last hour, in seconds
            float v = pulse ? CityRules.TankPulse(t, period) : CityRules.Beacon(t, period);
            if (lamps != null)
            {
                for (int i = 0; i < lamps.Length; i++)
                {
                    if (lamps[i] == null) continue;
                    lamps[i].GetPropertyBlock(_block);
                    _block.SetFloat(_id, v);
                    lamps[i].SetPropertyBlock(_block);
                }
            }
            if (lamp != null) lamp.intensity = v * lightIntensity;
        }
    }
}
