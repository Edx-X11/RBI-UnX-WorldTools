// RBI Harborlight Loft: the lighthouse, by Maddie/Matta (E_DX). MIT licence: see LICENSE.md in the package.
// Turns the lighthouse's beams on the server clock, so everyone in the instance sees them pointing the same way,
// late joiners included, with nothing synced. No light is used: the beams are glowing cones.
using UdonSharp;
using UnityEngine;
using VRC.SDKBase;

namespace RBI.Harborlight
{
    [UdonBehaviourSyncMode(BehaviourSyncMode.None)]
    public class RBILighthouse : UdonSharpBehaviour
    {
        [Tooltip("The object holding the beams. It turns round its own up axis.")]
        public Transform beams;
        [Tooltip("Seconds for one full turn.")]
        public float secondsPerTurn = 12f;
        [Tooltip("Shifts the timing, so two lighthouses don't turn together.")]
        public float offsetSeconds = 0f;

        private void Update()
        {
            if (beams == null || secondsPerTurn <= 0.01f) return;
            uint ms = (uint)Networking.GetServerTimeInMilliseconds();
            // The last hour, in seconds: small enough to stay precise as a float.
            float t = (ms - (ms / 3600000u) * 3600000u) / 1000f + offsetSeconds;
            float turns = t / secondsPerTurn;
            beams.localRotation = Quaternion.Euler(0f, (turns - Mathf.Floor(turns)) * 360f, 0f);
        }
    }
}
