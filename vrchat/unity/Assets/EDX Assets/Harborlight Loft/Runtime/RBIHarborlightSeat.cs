// RBI Harborlight Loft: a seat on the loft's sofas, armchairs, stools and beds, by Maddie/Matta (E_DX). MIT licence: see
// LICENSE.md in the package. Click to sit; the VRC Station on the same object does the rest (jump or move to stand up).
using UdonSharp;
using UnityEngine;
using VRC.SDKBase;

namespace RBI.Harborlight
{
    [UdonBehaviourSyncMode(BehaviourSyncMode.None)]
    public class RBIHarborlightSeat : UdonSharpBehaviour
    {
        public VRC.SDK3.Components.VRCStation station;

        public override void Interact()
        {
            VRCPlayerApi me = Networking.LocalPlayer;
            if (station == null || !Utilities.IsValid(me)) return;
            station.UseStation(me);
        }
    }
}
