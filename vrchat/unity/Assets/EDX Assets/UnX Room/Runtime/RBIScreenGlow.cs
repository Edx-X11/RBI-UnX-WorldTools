// RBI UnX Room: screen glow, by Maddie/Matta (E_DX). MIT licence: see LICENSE.md in the package.
//
// Lets the video light the room: a few times a second it shrinks the picture to a tiny texture, reads its average
// colour back from the graphics card (VRChat's async readback, so no stall), and tints one realtime light with it
// (no shadows: cheap). It also shares the colour as _Udon_RBIScreenGlow for the projector beam and anything else.
// Point Source at VideoRBI's render texture (the builder finds VideoRBICRT for you).
using UdonSharp;
using UnityEngine;
using VRC.SDK3.Rendering;
using VRC.SDKBase;
using VRC.Udon.Common.Interfaces;

namespace RBI.UnX
{
    [UdonBehaviourSyncMode(BehaviourSyncMode.None)]
    public class RBIScreenGlow : UdonSharpBehaviour
    {
        [Tooltip("The video picture: VideoRBI's render texture (VideoRBICRT), or any texture.")]
        public Texture source;
        [Tooltip("A tiny render texture the picture is shrunk into (the builder makes a 16 x 16 one).")]
        public RenderTexture small;
        public Light glowLight;
        public float intensity = 2.2f;
        [Tooltip("A little light even in dark scenes, so the room never drops to black while something plays.")]
        public float floor = 0.08f;
        [Tooltip("Readings per second.")]
        public float rate = 6f;
        public Color idle = new Color(0.906f, 0.639f, 0.678f);

        private Color[] _px;
        private Color _target, _now;
        private float _level, _targetLevel, _next;
        private bool _waiting;
        private int _id;

        private void Start()
        {
            _id = VRCShader.PropertyToID("_Udon_RBIScreenGlow");
            _target = idle; _now = idle;
            if (small != null) _px = new Color[small.width * small.height];
        }

        private void Update()
        {
            if (source != null && small != null && !_waiting && Time.time >= _next)
            {
                _next = Time.time + 1f / Mathf.Max(rate, 0.5f);
                VRCGraphics.Blit(source, small);
                VRCAsyncGPUReadback.Request(small, 0, (IUdonEventReceiver)this);
                _waiting = true;
            }
            float dt = Time.deltaTime;
            _level = RoomRules.GlowFollow(_level, _targetLevel, dt, 12f, 4f);
            _now = Color.Lerp(_now, _target, 1f - Mathf.Exp(-6f * dt));
            if (glowLight != null)
            {
                glowLight.color = _now;
                glowLight.intensity = (floor + _level) * intensity;
            }
            VRCShader.SetGlobalVector(_id, new Vector4(_now.r * (floor + _level), _now.g * (floor + _level), _now.b * (floor + _level), 1f));
        }

        public override void OnAsyncGpuReadbackComplete(VRCAsyncGPUReadbackRequest request)
        {
            _waiting = false;
            if (request.hasError || _px == null) return;
            if (!request.TryGetData(_px)) return;
            float r = 0f, g = 0f, b = 0f;
            int n = _px.Length;
            for (int i = 0; i < n; i++) { Color c = _px[i]; r += c.r; g += c.g; b += c.b; }
            if (n == 0) return;
            r /= n; g /= n; b /= n;
            float luma = RoomRules.Luma(r, g, b);
            _targetLevel = luma;
            // Colour without its brightness, so dim scenes still tint the room their colour.
            float m = Mathf.Max(r, Mathf.Max(g, b));
            _target = m > 0.001f ? new Color(r / m, g / m, b / m) : _target;
        }
    }
}
