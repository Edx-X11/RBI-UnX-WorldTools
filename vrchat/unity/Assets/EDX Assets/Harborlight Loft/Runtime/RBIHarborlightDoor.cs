// RBI Harborlight Loft: a door between the loft's rooms, by Maddie/Matta (E_DX). MIT licence: see LICENSE.md in the package.
// Click the door to step through: it moves only you, to the arrival point in the other room. Nothing is synced.
using UdonSharp;
using UnityEngine;
using VRC.SDKBase;

namespace RBI.Harborlight
{
    [UdonBehaviourSyncMode(BehaviourSyncMode.None)]
    public class RBIHarborlightDoor : UdonSharpBehaviour
    {
        [Tooltip("Where you arrive. You face the way its blue (forward) arrow points.")]
        public Transform arrival;

        public override void Interact()
        {
            VRCPlayerApi me = Networking.LocalPlayer;
            if (arrival == null || !Utilities.IsValid(me)) return;
            me.TeleportTo(arrival.position, arrival.rotation);
        }
    }
}
