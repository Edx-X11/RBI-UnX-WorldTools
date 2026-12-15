// Tests for the RBI UnX packages' rules, run as plain .NET in CI on every push.
using System;
using System.Collections.Generic;
using RBI.UnX;

internal static class Program
{
    private static int _checks, _failures;

    private static int Main(string[] args)
    {
        Run("CRT glass curve", Crt);
        Run("7-segment digits and clock times", Segments);
        Run("Lava lamp heat and wax", Lava);
        Run("Boombox: everyone in the same song at the same moment", Boombox);
        Run("Blinds and screen glow", BlindsAndGlow);
        Console.WriteLine();
        Console.WriteLine(_failures == 0 ? $"All {_checks} checks passed." : $"{_failures} of {_checks} checks FAILED.");
        return _failures == 0 ? 0 : 1;
    }

    private static void Run(string name, Action test)
    {
        int before = _checks, failedBefore = _failures;
        try { test(); }
        catch (Exception e) { Fail("crashed: " + e); }
        Console.WriteLine($"{(_failures == failedBefore ? "ok  " : "FAIL")} {name} ({_checks - before} checks)");
    }

    private static void Check(bool ok, string what) { _checks++; if (!ok) Fail(what); }

    private static void Fail(string what) { _failures++; if (_failures <= 40) Console.WriteLine("  " + what); }

    private static void Crt()
    {
        float bu, bv;
        RoomRules.Barrel(0.5f, 0.5f, 0.12f, out bu, out bv);
        Check(Math.Abs(bu - 0.5f) < 1e-6f && Math.Abs(bv - 0.5f) < 1e-6f, "the middle doesn't move");
        for (int i = 0; i <= 50; i++)
            for (int j = 0; j <= 50; j++)
            {
                float u = i / 50f, v = j / 50f;
                RoomRules.Barrel(u, v, 0f, out bu, out bv);
                Check(Math.Abs(bu - u) < 1e-5f && Math.Abs(bv - v) < 1e-5f, "no curve, no change");
                RoomRules.Barrel(u, v, 0.15f, out bu, out bv);
                Check(Math.Abs(bu - 0.5f) >= Math.Abs(u - 0.5f) - 1e-5f && Math.Abs(bv - 0.5f) >= Math.Abs(v - 0.5f) - 1e-5f, "the curve only pushes outwards");
                Check((Math.Sign(bu - 0.5f) == Math.Sign(u - 0.5f) || Math.Abs(u - 0.5f) < 1e-6f), "and never flips the picture");
            }
        RoomRules.Barrel(0.98f, 0.98f, 0.15f, out bu, out bv);
        Check(!RoomRules.OnPicture(bu, bv), "the corners curve off the picture (the tube's black edge)");
        RoomRules.Barrel(0.5f, 0.98f, 0.15f, out bu, out bv);
        Check(RoomRules.OnPicture(bu, bv), "the middle of an edge stays on");
    }

    private static void Segments()
    {
        // The classic 7-segment table (a..g = bits 0..6).
        int[] want = { 0x3F, 0x06, 0x5B, 0x4F, 0x66, 0x6D, 0x7D, 0x07, 0x7F, 0x6F };
        for (int d = 0; d <= 9; d++) Check(RoomRules.Segments((char)('0' + d)) == want[d], "digit " + d);
        Check(RoomRules.Segments(' ') == 0 && RoomRules.Segments('-') == 64 && RoomRules.Segments('%') == 0, "space, minus and the unknown");
        foreach (char c in "ABCDEFGHIJLNOPQRSTUYZabcdefghijlnopqrstuyz") Check(RoomRules.Segments(c) > 0 && RoomRules.Segments(c) < 128, "letter " + c);
        bool pm;
        Check(RoomRules.ClockDigits(9.5f, false, out pm) == "0930" && !pm, "09:30");
        Check(RoomRules.ClockDigits(21.75f, false, out pm) == "2145" && pm, "21:45");
        Check(RoomRules.ClockDigits(21.75f, true, out pm) == " 945" && pm, "9:45 pm");
        Check(RoomRules.ClockDigits(0.25f, true, out pm) == "1215" && !pm, "12:15 am");
        Check(RoomRules.ClockDigits(12f, true, out pm) == "1200" && pm, "noon");
        Check(RoomRules.ClockDigits(24f, false, out pm) == "0000" && RoomRules.ClockDigits(-1f, false, out pm) == "2300", "hours wrap");
        for (int m = 0; m < 24 * 60; m++)
        {
            string s = RoomRules.ClockDigits(m / 60f + 0.0001f, false, out pm);
            Check(s.Length == 4 && int.Parse(s.Substring(0, 2)) == m / 60 && int.Parse(s.Substring(2)) == m % 60, "every minute of the day");
        }
        Check(RoomRules.Fit("945", 4) == " 945" && RoomRules.Fit("123456", 4) == "3456" && RoomRules.Fit(null, 2) == "  ", "fitting text");
        Check(RoomRules.Marquee("RAIN", 4, 0f, 0.3f) == "RAIN", "short text doesn't scroll");
        string first = RoomRules.Marquee("HEAVY RAIN", 4, 0f, 0.3f);
        Check(first == "    ", "a long message scrolls in from the right");
        var seen = new HashSet<string>();
        for (int i = 0; i < 40; i++) { string m = RoomRules.Marquee("HEAVY RAIN", 4, i * 0.3f, 0.3f); Check(m.Length == 4, "always 4 digits"); seen.Add(m); }
        Check(seen.Contains("HEAV") && seen.Contains("RAIN"), "every part of it goes past");
    }

    private static void Lava()
    {
        Check(RoomRules.Heat(0f, true, 0f, 2f) == 0f && RoomRules.Heat(0f, true, 60f, 2f) == 0.5f && RoomRules.Heat(0f, true, 600f, 2f) == 1f, "warms up over the minutes set");
        Check(RoomRules.Heat(1f, false, 100f, 2f) == 0.5f && RoomRules.Heat(1f, false, 1000f, 2f) == 0f, "cools more slowly than it warms");
        Check(RoomRules.Heat(0.3f, true, -5f, 2f) <= 0.3f, "time before switching changes nothing up");
        for (int i = 0; i < 7; i++)
            for (float t = 0; t < 600; t += 0.7f)
            {
                float hot = RoomRules.BlobHeight(i, t, 1f), cold = RoomRules.BlobHeight(i, t, 0f);
                Check(hot >= 0.06f - 1e-5f && hot <= 0.9f + 1e-5f, "wax stays inside the bottle");
                Check(Math.Abs(cold - 0.06f) < 1e-5f, "cold wax rests at the bottom");
            }
        float lo = 1, hi = 0;
        for (float t = 0; t < 300; t += 0.5f) { float h = RoomRules.BlobHeight(0, t, 1f); lo = Math.Min(lo, h); hi = Math.Max(hi, h); }
        Check(hi > 0.8f && lo < 0.1f, "warm wax travels the whole bottle");
    }

    private static void Boombox()
    {
        float[] len = { 180f, 200f, 95.5f };
        float into;
        Check(RoomRules.Track(1000, 1000, len, out into) == 0 && into == 0f, "starts at the first song");
        Check(RoomRules.Track(1000 + 185000, 1000, len, out into) == 1 && Math.Abs(into - 5f) < 1e-3f, "into the second song");
        Check(RoomRules.Track(1000 + 475500 + 2000, 1000, len, out into) == 0 && Math.Abs(into - 2f) < 1e-3f, "loops round the playlist");
        Check(RoomRules.Track(0, 5000, len, out into) == 2, "started in the future still lands somewhere sensible");
        Check(RoomRules.Track(0, 0, new float[0], out into) == -1 && RoomRules.Track(0, 0, null, out into) == -1 && RoomRules.Track(0, 0, new[] { 0f }, out into) == -1, "no songs, no track");
        for (int k = 0; k < 3; k++)
        {
            long now = 123456789;
            long start = RoomRules.StartFor(now, len, k);
            Check(RoomRules.Track(now, start, len, out into) == k && into < 1e-3f, "skipping lands at the start of track " + k);
        }
        // Two players a second apart hear the same song, a second apart in it.
        for (long t = 0; t < 1000000; t += 7919)
        {
            float a, b;
            int ta = RoomRules.Track(t, 0, len, out a), tb = RoomRules.Track(t + 1000, 0, len, out b);
            if (ta == tb) Check(Math.Abs(b - a - 1f) < 1e-3f, "in step");
        }
    }

    private static void BlindsAndGlow()
    {
        Check(RoomRules.SlatAngle(0f) == 88f && RoomRules.SlatAngle(1f) == 0f && RoomRules.SlatAngle(2f) == 0f, "slats shut and open");
        float prev = -1;
        for (int i = 0; i <= 100; i++) { float l = RoomRules.LightThrough(RoomRules.SlatAngle(i / 100f), 0.1f); Check(l >= prev - 1e-6f && l >= 0 && l <= 1, "more open, more light"); prev = l; }
        Check(RoomRules.LightThrough(88f, 0.1f) == 0f && RoomRules.LightThrough(0f, 0.1f) == 1f, "shut is dark, open is light");
        Check(RoomRules.Move(0f, 1f, 1f, 0.25f) == 0.25f && RoomRules.Move(0.9f, 1f, 1f, 0.25f) == 1f && Math.Abs(RoomRules.Move(1f, 0f, 2f, 0.1f) - 0.8f) < 1e-5f, "moves at its speed and stops on target");
        float g = 0;
        for (int i = 0; i < 200; i++) g = RoomRules.GlowFollow(g, 1f, 1 / 60f, 12f, 4f);
        Check(g > 0.98f, "glow catches up with a bright scene");
        float up = RoomRules.GlowFollow(0, 1, 0.1f, 12f, 4f), down = 1 - RoomRules.GlowFollow(1, 0, 0.1f, 12f, 4f);
        Check(up > down, "rises fast for cuts, fades gently");
        Check(Math.Abs(RoomRules.Luma(1, 1, 1) - 1f) < 1e-5f && RoomRules.Luma(0, 1, 0) > RoomRules.Luma(1, 0, 0), "brightness weights green most");
    }
}
