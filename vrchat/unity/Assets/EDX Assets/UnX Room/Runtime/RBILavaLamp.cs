// RBI UnX Room: lava lamp, by Maddie/Matta (E_DX). MIT licence: see LICENSE.md in the package.
// Switches the lamp for everyone. Like a real one, the wax takes a few minutes to warm up and start flowing, and
// cools slowly when it's off. Worked out from the server time it was switched, so late joiners see the same lamp.
using UdonSharp;
using UnityEngine;
using VRC.SDKBase;

namespace RBI.UnX
{
    [UdonBehaviourSyncMode(BehaviourSyncMode.Manual)]
    public class RBILavaLamp : UdonSharpBehaviour
    {
        public Renderer bottle;
        public Light bulb;
        public float bulbIntensity = 0.8f;
        [Tooltip("Minutes for the wax to get going (real lamps take much longer; 2 keeps it fun).")]
        public float warmMinutes = 2f;
        public bool startOn = true;
        [Tooltip("Start already warm when the world loads.")]
        public bool startWarm = true;

        [UdonSynced] [HideInInspector] public bool on;
        [UdonSynced] [HideInInspector] public float heatAtSwitch;
        [UdonSynced] [HideInInspector] public int switchedAt;
        [UdonSynced] [HideInInspector] public bool set;
        private MaterialPropertyBlock _block;
        private int _id;

        private void Start()
        {
            _block = new MaterialPropertyBlock();
            _id = VRCShader.PropertyToID("_Heat");
            if (!set)
            {
                on = startOn;
                heatAtSwitch = startWarm && startOn ? 1f : 0f;
                switchedAt = Networking.GetServerTimeInMilliseconds();
            }
        }

        public override void Interact() { _Toggle(); }

        public void _Toggle()
        {
            if (!Networking.IsOwner(gameObject)) Networking.SetOwner(Networking.LocalPlayer, gameObject);
            heatAtSwitch = Heat();
            on = !on;
            switchedAt = Networking.GetServerTimeInMilliseconds();
            set = true;
            RequestSerialization();
        }

        private float Heat()
        {
            float seconds = (Networking.GetServerTimeInMilliseconds() - switchedAt) / 1000f;
            return RoomRules.Heat(heatAtSwitch, on, seconds, warmMinutes);
        }

        private void Update()
        {
            float h = Heat();
            if (bottle != null)
            {
                bottle.GetPropertyBlock(_block);
                _block.SetFloat(_id, h);
                bottle.SetPropertyBlock(_block);
            }
            if (bulb != null)
            {
                bulb.enabled = on || h > 0.02f;
                bulb.intensity = bulbIntensity * (on ? 0.5f + 0.5f * h : h);
            }
        }
    }
}
