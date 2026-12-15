// RBI UnX Room, by Maddie/Matta (E_DX). MIT licence: see LICENSE.md in the package.
// The maths behind the retro room props, shared with their shaders and tested on every push:
// CRT glass curve, 7-segment digits, clock times, lava lamp wax, boombox playlist timing, blinds, screen glow.
using UnityEngine;

namespace RBI.UnX
{
    public static class RoomRules
    {
        // ------------------------------------------------------------ CRT (mirrors RBICRT.shader)

        /// Bends a screen point (0..1) the way curved CRT glass does: the picture bows out towards the corners.
        public static void Barrel(float u, float v, float curve, out float bu, out float bv)
        {
            float x = u * 2f - 1f, y = v * 2f - 1f;
            float ox = x * (1f + y * y * curve), oy = y * (1f + x * x * curve);
            bu = ox * 0.5f + 0.5f; bv = oy * 0.5f + 0.5f;
        }

        /// Is a bent point still on the picture (outside is the black border of the tube)?
        public static bool OnPicture(float bu, float bv) { return bu >= 0f && bu <= 1f && bv >= 0f && bv <= 1f; }

        // ------------------------------------------------------------ 7-segment digits (mirrors RBISegmentDisplay.shader)

        // Segments as bits: a=1 top, b=2 top right, c=4 bottom right, d=8 bottom, e=16 bottom left, f=32 top left, g=64 middle.
        public const int Blank = 0, Minus = 64;

        /// The segments that draw a character: 0-9, A-Z where a 7-segment display can (others blank), space, - and _.
        public static int Segments(char c)
        {
            switch (c)
            {
                case '0': return 63; case '1': return 6; case '2': return 91; case '3': return 79; case '4': return 102;
                case '5': return 109; case '6': return 125; case '7': return 7; case '8': return 127; case '9': return 111;
                case 'A': case 'a': return 119; case 'B': case 'b': return 124; case 'C': return 57; case 'c': return 88;
                case 'D': case 'd': return 94; case 'E': case 'e': return 121; case 'F': case 'f': return 113;
                case 'G': case 'g': return 61; case 'H': return 118; case 'h': return 116; case 'I': case 'i': return 6;
                case 'J': case 'j': return 30; case 'L': case 'l': return 56; case 'N': case 'n': return 84;
                case 'O': return 63; case 'o': return 92; case 'P': case 'p': return 115; case 'Q': case 'q': return 103;
                case 'R': case 'r': return 80; case 'S': case 's': return 109; case 'T': case 't': return 120;
                case 'U': return 62; case 'u': return 28; case 'Y': case 'y': return 110; case 'Z': case 'z': return 91;
                case '-': return 64; case '_': return 8; case '°': return 99;
            }
            return Blank;
        }

        /// Clock digits for an hour (0..24): "HHMM" in 24-hour or 12-hour time (12-hour drops the leading zero).
        public static string ClockDigits(float hour, bool twelve, out bool pm)
        {
            hour = ((hour % 24f) + 24f) % 24f;
            int h = Mathf.FloorToInt(hour), m = Mathf.FloorToInt((hour - h) * 60f);
            if (m > 59) m = 59;
            pm = h >= 12;
            if (twelve) { h %= 12; if (h == 0) h = 12; }
            string hh = h < 10 ? (twelve ? " " : "0") + h : h.ToString();
            return hh + (m < 10 ? "0" : "") + m;
        }

        private static string Spaces(int n)
        {
            string s = "";
            for (int i = 0; i < n; i++) s += " ";
            return s;
        }

        /// Fits text into a fixed number of digits: right-aligned, cut from the left when too long.
        public static string Fit(string text, int digits)
        {
            if (text == null) text = "";
            if (text.Length > digits) return text.Substring(text.Length - digits);
            return Spaces(digits - text.Length) + text;
        }

        /// A scrolling window into a longer message (for weather on a 4-digit clock), stepping one digit at a time.
        public static string Marquee(string text, int digits, float seconds, float perStep)
        {
            if (text == null || text.Length <= digits) return Fit(text, digits);
            string pad = Spaces(digits), padded = pad + text + pad;
            int span = padded.Length - digits + 1;
            int step = Mathf.FloorToInt(seconds / Mathf.Max(perStep, 0.05f)) % span;
            if (step < 0) step += span;
            return padded.Substring(step, digits);
        }

        // ------------------------------------------------------------ lava lamp (mirrors RBILavaLamp.shader)

        /// How warm the wax is (0 cold .. 1 flowing) after 'seconds' switched on or off; it takes minutes, like a real one.
        public static float Heat(float start, bool on, float seconds, float warmMinutes)
        {
            float rate = seconds / Mathf.Max(warmMinutes * 60f, 1f);
            return on ? Mathf.Clamp01(start + rate) : Mathf.Clamp01(start - rate * 0.6f);
        }

        /// Height (0 bottom .. 1 top) of blob i at time t: warm wax rises and sinks; cold wax rests at the bottom.
        public static float BlobHeight(int i, float t, float heat)
        {
            float speed = 0.05f + 0.025f * (i % 3);
            float phase = i * 1.618f;
            float wave = 0.5f - 0.5f * Mathf.Cos(t * speed * 6.2831853f + phase);
            return Mathf.Lerp(0.06f, 0.06f + 0.84f * wave, heat * heat);
        }

        // ------------------------------------------------------------ boombox (everyone hears the same song, same place)

        /// Which track is playing and how far in, from when the tape started (server ms) and each track's length.
        /// Loops the playlist. Returns -1 with an empty or silent playlist.
        public static int Track(long nowMs, long startedMs, float[] lengths, out float into)
        {
            into = 0f;
            if (lengths == null || lengths.Length == 0) return -1;
            double total = 0;
            for (int i = 0; i < lengths.Length; i++) total += Mathf.Max(lengths[i], 0f);
            if (total <= 0.01) return -1;
            double t = (nowMs - startedMs) / 1000.0 % total;
            if (t < 0) t += total;
            for (int i = 0; i < lengths.Length; i++)
            {
                float len = Mathf.Max(lengths[i], 0f);
                if (t < len) { into = (float)t; return i; }
                t -= len;
            }
            into = 0f;
            return lengths.Length - 1;
        }

        /// The server time a playlist would have started at so that track 'index' begins now.
        public static long StartFor(long nowMs, float[] lengths, int index)
        {
            double before = 0;
            for (int i = 0; i < index && lengths != null && i < lengths.Length; i++) before += Mathf.Max(lengths[i], 0f);
            return nowMs - (long)(before * 1000.0);
        }

        // ------------------------------------------------------------ blinds

        /// Slat tilt in degrees for an openness 0 (shut) .. 1 (open, slats flat to the light).
        public static float SlatAngle(float open) { return Mathf.Lerp(88f, 0f, Mathf.Clamp01(open)); }

        /// How much light gets between slats at an angle (0 shut .. 1 flat): the gap's projected width.
        public static float LightThrough(float angle, float overlap)
        {
            float gap = Mathf.Cos(Mathf.Clamp(angle, 0f, 90f) * Mathf.Deg2Rad);
            return Mathf.Clamp01((gap - overlap) / Mathf.Max(1f - overlap, 0.001f));
        }

        /// The blind's drop (0 rolled up .. 1 fully down) moving towards a target at a set speed.
        public static float Move(float now, float target, float speed, float dt)
        {
            float d = target - now, step = speed * dt;
            if (Mathf.Abs(d) <= step) return target;
            return now + Mathf.Sign(d) * step;
        }

        // ------------------------------------------------------------ screen glow

        /// The light a screen throws: brightness of its average colour with a floor and a lift so dark scenes
        /// still glow a little, and fast changes (cuts) followed quickly but flicker smoothed.
        public static float GlowFollow(float now, float target, float dt, float rise, float fall)
        {
            float k = 1f - Mathf.Exp(-(target > now ? rise : fall) * dt);
            return now + (target - now) * k;
        }

        public static float Luma(float r, float g, float b) { return 0.2126f * r + 0.7152f * g + 0.0722f * b; }
    }
}
