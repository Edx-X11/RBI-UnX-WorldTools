// RBI UnX City: sign flicker, by Maddie/Matta (E_DX). MIT licence: see LICENSE.md in the package.
// Makes neon signs hum, and the failing ones stutter and catch again, the way old tubes do on a wet night. Each sign
// has its own habit. Works on any material using RBI/UnX/City Glow (Make Selected Neon in the UnX City menu).
using UdonSharp;
using UnityEngine;
using VRC.SDKBase;

namespace RBI.UnXCity
{
    [UdonBehaviourSyncMode(BehaviourSyncMode.None)]
    public class RBISignFlicker : UdonSharpBehaviour
    {
        public Renderer[] signs;
        [Tooltip("0 = every sign is healthy; 1 = every sign is failing. Each sign gets a share of this around its own seed.")]
        [Range(0f, 1f)] public float fault = 0.25f;
        [Tooltip("Optional: lights that dim with the sign at the same index.")]
        public Light[] glows;
        [Tooltip("Optional: the tube's buzz, louder while it stutters.")]
        public AudioSource buzz;
        public int seed = 3;

        private MaterialPropertyBlock _block;
        private int _id;
        private float[] _base;

        private void Start()
        {
            _block = new MaterialPropertyBlock();
            _id = VRCShader.PropertyToID("_Glow");
            if (glows != null)
            {
                _base = new float[glows.Length];
                for (int i = 0; i < glows.Length; i++) if (glows[i] != null) _base[i] = glows[i].intensity;
            }
        }

        private void Update()
        {
            if (signs == null) return;
            float t = Time.time;
            float worst = 1f;
            for (int i = 0; i < signs.Length; i++)
            {
                if (signs[i] == null) continue;
                // About `fault` of the signs are the failing kind; the rest hum steadily.
                float own = CityRules.Hash(seed, i, 9) < fault ? Mathf.Lerp(0.3f, 0.9f, CityRules.Hash(seed, i, 4)) : 0f;
                float v = CityRules.Flicker(seed * 31 + i, t, own);
                if (v < worst) worst = v;
                signs[i].GetPropertyBlock(_block);
                _block.SetFloat(_id, v);
                signs[i].SetPropertyBlock(_block);
                if (glows != null && i < glows.Length && glows[i] != null) glows[i].intensity = _base[i] * v;
            }
            if (buzz != null) buzz.volume = Mathf.Lerp(0.15f, 0.5f, 1f - worst);
        }
    }
}
