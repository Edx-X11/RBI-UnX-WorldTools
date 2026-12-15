// RBI UnX Room: segment clock, by Maddie/Matta (E_DX). MIT licence: see LICENSE.md in the package.
//
// Drives a Segment Display as a clock: the time (12 or 24 hour) with a blinking colon, and every so often the
// weather scrolling past ("RAIN", "SNOW", "FOG") and the date. Time comes from RBI Daylight when there is one, so
// the clock agrees with the sky (including real time shared by everyone); otherwise the player's own clock.
// Optional clock hands for an analogue desk clock (rotate around their local Z).
using UdonSharp;
using UnityEngine;
using VRC.SDKBase;
using RBI.Atmos;

namespace RBI.UnX
{
    [UdonBehaviourSyncMode(BehaviourSyncMode.None)]
    public class RBISegmentClock : UdonSharpBehaviour
    {
        public Renderer display;
        [Range(4, 8)] public int digits = 4;
        public bool twelveHour = false;
        public RBIDaylight daylight;
        public RBIWeather weather;
        [Tooltip("Seconds between showing the weather and date (0 = never).")]
        public float showExtrasEvery = 30f;

        [Header("Analogue hands (optional)")]
        public Transform hourHand;
        public Transform minuteHand;
        public Transform secondHand;

        private MaterialPropertyBlock _block;
        private int _id0, _id1, _idColon, _idColonOn;
        private float _nextExtra, _extraUntil;
        private string _extra = "";
        private float[] _codes = new float[8];

        private void Start()
        {
            _block = new MaterialPropertyBlock();
            _id0 = VRCShader.PropertyToID("_Digits0");
            _id1 = VRCShader.PropertyToID("_Digits1");
            _idColon = VRCShader.PropertyToID("_Colon");
            _idColonOn = VRCShader.PropertyToID("_ColonOn");
            _nextExtra = Time.time + 8f;
        }

        private float Hour()
        {
            if (daylight != null) return daylight._Hour();
            System.DateTime now = System.DateTime.Now;
            return now.Hour + now.Minute / 60f + now.Second / 3600f + now.Millisecond / 3600000f;
        }

        private void Update()
        {
            float h = Hour();
            if (hourHand != null) hourHand.localRotation = Quaternion.Euler(0f, 0f, -(h % 12f) * 30f);
            if (minuteHand != null) minuteHand.localRotation = Quaternion.Euler(0f, 0f, -(h * 60f % 60f) * 6f);
            if (secondHand != null) secondHand.localRotation = Quaternion.Euler(0f, 0f, -Mathf.Floor(h * 3600f % 60f) * 6f);
            if (display == null) return;

            if (showExtrasEvery > 0f && Time.time >= _nextExtra)
            {
                _nextExtra = Time.time + showExtrasEvery;
                System.DateTime d = System.DateTime.Now;
                string w = weather != null ? weather._Name().ToUpper() : "";
                _extra = (w.Length > 0 ? w + "  " : "") + (d.Day < 10 ? "0" : "") + d.Day + "-" + (d.Month < 10 ? "0" : "") + d.Month;
                _extraUntil = Time.time + (_extra.Length + digits) * 0.35f;
            }

            string text;
            bool colon;
            if (Time.time < _extraUntil)
            {
                text = RoomRules.Marquee(_extra, digits, _extraUntil - Time.time, 0.35f);
                colon = false;
            }
            else
            {
                bool pm;
                string hhmm = RoomRules.ClockDigits(h, twelveHour, out pm);
                text = RoomRules.Fit(hhmm, digits);
                colon = (h * 3600f % 1f) < 0.5f;
            }
            float[] c = _codes;
            for (int i = 0; i < 8; i++) c[i] = i < text.Length ? RoomRules.Segments(text[i]) : 0;
            display.GetPropertyBlock(_block);
            _block.SetVector(_id0, new Vector4(c[0], c[1], c[2], c[3]));
            _block.SetVector(_id1, new Vector4(c[4], c[5], c[6], c[7]));
            _block.SetFloat(_idColon, Time.time < _extraUntil ? 0f : digits - 2);
            _block.SetFloat(_idColonOn, colon ? 1f : 0.15f);
            display.SetPropertyBlock(_block);
        }
    }
}
