// Tests for the RBI UnX packages' rules, run as plain .NET in CI on every push.
using System;
using System.Collections.Generic;
using RBI.UnX;
using RBI.UnXCity;
using RBI.UnXOS;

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
        Run("City: buildings floor by floor", Buildings);
        Run("City: cables, fairy lights and the skyline", Cables);
        Run("City: the train, the beacon and the signs", Timetable);
        Run("OS: screen, screensavers, clock and photos", OsScreen);
        Run("OS: sticky notes packed and cleaned", OsNotes);
        Run("OS: noughts and crosses, daily guess", OsGames);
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

    private static void Buildings()
    {
        foreach (int style in new[] { CityRules.DeckAccess, CityRules.Tenement, CityRules.LowRise })
        {
            Check(Math.Abs(CityRules.BuildingHeight(style, 1) - CityRules.GroundHeight(style)) < 1e-4f, "one floor is the ground floor");
            for (int f = 1; f <= 30; f++)
            {
                Check(Math.Abs(CityRules.FloorY(style, f) + CityRules.StoreyHeight(style) - CityRules.BuildingHeight(style, f + 1)) < 1e-3f, "floors stack to the building's height");
                Check(CityRules.FloorY(style, f) > CityRules.FloorY(style, f - 1), "each floor is above the last");
            }
        }
        Check(CityRules.StoreyHeight(CityRules.Tenement) > CityRules.StoreyHeight(CityRules.DeckAccess), "tenements have taller ceilings");
        for (float wall = 2f; wall < 80f; wall += 0.37f)
            for (float bay = 1.6f; bay <= 5f; bay += 0.4f)
            {
                int n = CityRules.Bays(wall, bay);
                Check(n >= 1, "at least one window");
                if (n > 1) Check((wall - 0.6f) / n >= bay - 1e-3f, "bays are at least the asked width");
                float first = CityRules.BayCentre(wall, n, 0), last = CityRules.BayCentre(wall, n, n - 1);
                Check(Math.Abs(first + last) < 1e-3f && Math.Abs(first) <= wall * 0.5f, "windows centred on the wall");
            }
        // Lit share comes out close to what was asked, and is the same every time.
        foreach (float share in new[] { 0f, 0.2f, 0.5f, 0.9f, 1f })
        {
            int lit = 0, total = 0;
            for (int f = 0; f < 60; f++) for (int b = 0; b < 60; b++) { total++; if (CityRules.WindowLit(42, f, b, share)) lit++; }
            Check(Math.Abs(lit / (float)total - share) < 0.04f, "lit share near " + share + " (got " + lit / (float)total + ")");
        }
        Check(CityRules.WindowLit(7, 3, 4, 0.5f) == CityRules.WindowLit(7, 3, 4, 0.5f), "seeded, not random");
        for (int i = 0; i < 20000; i++) { float h = CityRules.Hash(i, i * 3, i * 7); Check(h >= 0f && h < 1f, "hash in 0..1"); }
    }

    private static void Cables()
    {
        var a = new UnityEngine.Vector3(0, 10, 0);
        var b = new UnityEngine.Vector3(12, 8, 3);
        Check(Math.Abs(CityRules.Sag(0f, 2f)) < 1e-6f && Math.Abs(CityRules.Sag(1f, 2f)) < 1e-6f, "cable fixed at both ends");
        Check(Math.Abs(CityRules.Sag(0.5f, 2f) - 2f) < 1e-5f, "sags the asked amount in the middle");
        for (float t = 0; t <= 0.5f; t += 0.01f) Check(Math.Abs(CityRules.Sag(t, 1f) - CityRules.Sag(1f - t, 1f)) < 1e-5f, "sag is symmetric");
        var mid = CityRules.CablePoint(a, b, 1.5f, 0.5f);
        Check(Math.Abs(mid.y - (9f - 1.5f)) < 1e-4f && Math.Abs(mid.x - 6f) < 1e-4f, "middle point hangs below the straight line");
        float straight = UnityEngine.Vector3.Distance(a, b);
        Check(Math.Abs(CityRules.CableLength(a, b, 0f, 16) - straight) < 1e-3f, "a tight cable is the straight line");
        Check(CityRules.CableLength(a, b, 1.5f, 64) > straight, "a sagging cable is longer");
        Check(CityRules.CableLength(a, b, 3f, 64) > CityRules.CableLength(a, b, 1.5f, 64), "more sag, longer cable");
        // Parabola vs a true catenary for a shallow cable: within a few millimetres.
        float span = 10f, sag = 0.4f, c = span * span / (8f * sag);
        for (float t = 0; t <= 1f; t += 0.05f)
        {
            float x = (t - 0.5f) * span;
            float cat = (float)(c * Math.Cosh(x / c) - c * Math.Cosh(span * 0.5 / c)) * -1f;   // drop below the ends
            Check(Math.Abs(CityRules.Sag(t, sag) - cat) < 0.006f, "close to a real catenary at t=" + t);
        }
        Check(CityRules.Bulbs(10f, 0.5f) == 21 && CityRules.Bulbs(0.1f, 0.5f) == 2, "bulb count");
        for (float t = 0; t < 100; t += 0.37f)
        {
            float w = CityRules.Twinkle(0.3f, t, 0.45f);
            Check(w >= 0.55f - 1e-5f && w <= 1f + 1e-5f, "twinkle never goes fully out");
        }
        Check(CityRules.Twinkle(0.3f, 12f, 0f) == 1f, "no twinkle, steady");
        Check(CityRules.BulbColour(5, false) == 0 && CityRules.BulbColour(5, true) == 1 && CityRules.BulbColour(-3, true) >= 0, "bulb colours");
        float prev = -1;
        for (int i = 0; i <= 100; i++) { float h = CityRules.HazeAmount(i / 100f, 0.5f); Check(h >= prev && h >= 0 && h <= 1, "further back, hazier"); prev = h; }
        Check(CityRules.HazeAmount(0.8f, 1f) > CityRules.HazeAmount(0.8f, 0f), "fog thickens the haze");
        Check(CityRules.HazeAmount(0f, 1f) == 0f, "nearest layer is clear");
        for (float x = 0; x <= 1f; x += 0.001f)
        {
            float h = CityRules.SkylineHeight(9, x, 18, 0.9f);
            Check(h > 0f && h <= 0.9f + 1e-5f, "skyline within the card");
            Check(h == CityRules.SkylineHeight(9, x, 18, 0.9f), "same seed, same skyline");
        }
        Check(CityRules.StreakLength(1f, 0f) > CityRules.StreakLength(0.2f, 0f) && CityRules.StreakLength(1f, 0f) > CityRules.StreakLength(1f, 1f), "streaks: long when grazing and calm");
        for (float t = 0; t < 1000; t += 3.3f) { float f = CityRules.Flow(t, 0.6f, 2f); Check(f >= 0f && f < 1f, "flow wraps"); }
    }

    private static void Timetable()
    {
        // Everyone sees the same train: the position depends only on the server time.
        int seen = 0;
        for (long ms = 0; ms < 600000; ms += 250)
        {
            float r = CityRules.TrainRun((int)ms, 75f, 18f, 0f);
            Check(r >= 0f && r < 75f / 18f + 1e-3f, "run within the period");
            if (r >= 0f && r <= 1f) seen++;
        }
        Check(Math.Abs(seen / 2400f - 18f / 75f) < 0.01f, "on screen for its run time each period");
        Check(Math.Abs(CityRules.TrainRun(9000, 75f, 18f, 0f) - 0.5f) < 1e-4f, "halfway after 9 s of an 18 s run");
        Check(CityRules.TrainReversed(0, 75f, 0f) != CityRules.TrainReversed(75000, 75f, 0f), "alternate runs go back the other way");
        // Server time is an int that wraps past 2^31 ms: the train must carry on smoothly through it.
        int before = int.MaxValue - 500, after = unchecked(int.MaxValue + 500);
        float rb = CityRules.TrainRun(before, 60f, 20f, 0f), ra = CityRules.TrainRun(after, 60f, 20f, 0f);
        Check(Math.Abs((ra - rb) * 20f - 1f) < 0.01f || ra < rb, "no jump when server time wraps");
        Check(CityRules.TrainRun(100000, 60f, 20f, 5f) != CityRules.TrainRun(100000, 60f, 20f, 0f), "offset shifts the timetable");
        int sparks = 0;
        for (float r = 0; r <= 1f; r += 0.0005f) { float s = CityRules.Spark(r, 14, 7); Check(s >= 0f && s <= 1f, "spark in 0..1"); if (s > 0.5f) sparks++; }
        Check(sparks > 0 && sparks < 200, "a few brief sparks per run, not constant");
        Check(CityRules.Spark(-0.2f, 14, 7) == 0f && CityRules.Spark(1.3f, 14, 7) == 0f, "no spark with no train");
        float peak = 0, low = 1;
        for (float t = 0; t < 10f; t += 0.01f) { float b = CityRules.Beacon(t, 2.4f); peak = Math.Max(peak, b); low = Math.Min(low, b); Check(b >= 0 && b <= 1, "beacon in 0..1"); }
        Check(peak > 0.99f && low < 0.01f, "beacon flashes fully and goes dark");
        Check(Math.Abs(CityRules.Beacon(1.0f, 2.4f) - CityRules.Beacon(3.4f, 2.4f)) < 1e-4f, "beacon repeats every period");
        for (float t = 0; t < 30f; t += 0.05f) { float p = CityRules.TankPulse(t, 6f); Check(p >= 0.4f - 1e-5f && p <= 1f + 1e-5f, "tank pulse range"); }
        for (float t = 0; t < 60f; t += 0.01f) Check(CityRules.Flicker(5, t, 0f) == 1f, "healthy signs never flicker");
        int dark = 0;
        for (float t = 0; t < 60f; t += 0.01f) { float f = CityRules.Flicker(5, t, 1f); Check(f >= 0 && f <= 1, "flicker in 0..1"); if (f < 0.1f) dark++; }
        Check(dark > 100, "failing signs drop out");
        Check(CityRules.LayoutName(0).StartsWith("A") && CityRules.LayoutName(2).StartsWith("C") && CityRules.LayoutName(3) == "Layout D", "layout names");
        Check(CityRules.NextLayout(2, 3) == 0 && CityRules.NextLayout(0, 3) == 1 && CityRules.NextLayout(0, 0) == 0, "next layout wraps");
    }

    private static void OsScreen()
    {
        int boot = 1000000;
        Check(OSRules.Screen(false, boot + 50000, boot, boot, 4, 90) == OSRules.Off, "off is off");
        Check(OSRules.Screen(true, boot + 1000, boot, boot, 4, 90) == OSRules.Booting, "boots first");
        Check(OSRules.Screen(true, boot + 5000, boot, boot, 4, 90) == OSRules.Desktop, "then the desktop");
        Check(OSRules.Screen(true, boot + 95000, boot, boot, 4, 90) == OSRules.Saver, "screensaver after the idle time");
        Check(OSRules.Screen(true, boot + 95000, boot, boot + 90000, 4, 90) == OSRules.Desktop, "a touch keeps it awake");
        Check(OSRules.Screen(true, boot + 999999, boot, boot, 4, 0) == OSRules.Desktop, "idle 0 means never");
        // Across the server clock's int wrap.
        int before = int.MaxValue - 2000, after = unchecked(int.MaxValue + 3000);
        Check(Math.Abs(OSRules.Seconds(after, before) - 5f) < 0.01f, "seconds across the wrap");
        Check(OSRules.Screen(true, after, before, before, 4, 90) == OSRules.Desktop, "no false screensaver at the wrap");
        int[] seen = new int[8];
        int last = -1;
        for (int ms = 0; ms < 8 * 60 * 60000; ms += 120000)
        {
            int s = OSRules.SaverFor(ms, 8, 2f, 5);
            Check(s >= 0 && s < 8, "saver in range");
            Check(s != last, "never the same screensaver twice in a row");
            last = s; seen[s]++;
        }
        for (int i = 0; i < 8; i++) Check(seen[i] > 10, "every screensaver gets its turn (" + i + ": " + seen[i] + ")");
        Check(OSRules.SaverFor(123456, 1, 2f, 5) == 0, "one saver");
        Check(OSRules.ClockText(21.1f, false) == "21:06" && OSRules.ClockText(9.5f, false) == "09:30", "24-hour clock");
        Check(OSRules.ClockText(0f, true) == "12:00 AM" && OSRules.ClockText(12.25f, true) == "12:15 PM" && OSRules.ClockText(23.99f, true) == "11:59 PM", "12-hour clock");
        Check(OSRules.ClockText(-1f, false) == "23:00" && OSRules.ClockText(25f, false) == "01:00", "hours wrap");
        Check(OSRules.DateText(2, 15, 12) == "Tuesday 15 December" && OSRules.DateText(0, 1, 1) == "Sunday 1 January", "date text");
        Check(OSRules.Slide(50000, 0, 2, 5, 0f) == 2, "no slideshow, stays put");
        Check(OSRules.Slide(16000, 0, 2, 5, 8f) == 4 && OSRules.Slide(24000, 0, 2, 5, 8f) == 0, "slideshow moves on and wraps");
        Check(OSRules.Slide(1000, 0, -1, 5, 0f) == 4 && OSRules.Slide(1000, 0, 3, 0, 8f) == 0, "slide edge cases");
    }

    private static void OsNotes()
    {
        Check(OSRules.CleanNote("  hello\n  there  ") == "hello there", "whitespace tidied");
        Check(OSRules.CleanNote("<b>hi</b>") == "bhi/b", "no rich-text tags");
        Check(OSRules.CleanNote("a\u001eb\u001fc\u0007d") == "abcd", "separators and controls removed");
        Check(OSRules.CleanNote(new string('x', 300)).Length == OSRules.MaxNoteLength, "length limit");
        Check(OSRules.CleanNote(null) == "", "null is empty");
        string s = "";
        s = OSRules.AddNote(s, 1, "first", 3);
        s = OSRules.AddNote(s, 2, "second", 3);
        s = OSRules.AddNote(s, 3, "third", 3);
        Check(OSRules.CountNotes(s) == 3 && OSRules.NoteText(s, 0) == "first" && OSRules.NoteColour(s, 2) == 3, "three notes");
        s = OSRules.AddNote(s, 0, "fourth", 3);
        Check(OSRules.CountNotes(s) == 3 && OSRules.NoteText(s, 0) == "second" && OSRules.NoteText(s, 2) == "fourth", "oldest comes down");
        Check(OSRules.AddNote(s, 0, "   ", 3) == s, "empty note isn't added");
        s = OSRules.RemoveNote(s, 2);
        Check(OSRules.CountNotes(s) == 2 && OSRules.NoteText(s, 1) == "third", "remove newest");
        Check(OSRules.RemoveNote(OSRules.RemoveNote(s, 0), 0) == "" && OSRules.CountNotes("") == 0, "remove all");
        Check(OSRules.NoteText("9\u001fhey", 0) == "hey" && OSRules.NoteColour("9\u001fhey", 0) == 0, "bad colour falls back");
        Check(OSRules.NoteText("only text", 0) == "only text" && OSRules.NoteText("a", 5) == "" && OSRules.NoteText(null, 0) == "", "odd data is safe");
        string id = OSRules.NoteId(4, "hi there");
        Check(id == OSRules.NoteId(4, " hi  there ") && id != OSRules.NoteId(5, "hi there") && id != OSRules.NoteId(4, "hi there!"), "note ids");
        Check(OSRules.Hidden("1:2," + id + ",3:4", id) && !OSRules.Hidden("1:2", id) && !OSRules.Hidden("", id) && !OSRules.Hidden(id + "0", id), "hidden list");
        for (int i = 0; i < 2000; i++)
        {
            string t = "";
            var r = new Random(i);
            int n = r.Next(0, 200);
            for (int k = 0; k < n; k++) t += (char)r.Next(0, 0x3000);
            string c = OSRules.CleanNote(t);
            Check(c.Length <= OSRules.MaxNoteLength && c.IndexOf(OSRules.NoteSep) < 0 && c.IndexOf(OSRules.FieldSep) < 0 && c.IndexOf('<') < 0, "cleaned text is always safe to pack");
            string packed = OSRules.AddNote("", 2, t, 3);
            if (c.Length > 0) Check(OSRules.NoteText(packed, 0) == c && OSRules.CountNotes(packed) == 1, "packs and unpacks");
        }
    }

    private static void OsGames()
    {
        var b = new int[9];
        Check(OSRules.Winner(b) == 0 && OSRules.Turn(b) == 1, "empty board, X first");
        b[0] = 1; b[4] = 2; b[1] = 1; b[5] = 2;
        Check(OSRules.Turn(b) == 1 && OSRules.Winner(b) == 0, "X again");
        b[2] = 1;
        Check(OSRules.Winner(b) == 1, "row wins");
        var d = new[] { 1, 2, 1, 1, 2, 2, 2, 1, 1 };
        Check(OSRules.Winner(d) == 3, "draw");
        var diag = new[] { 2, 1, 1, 1, 2, 0, 0, 1, 2 };
        Check(OSRules.Winner(diag) == 2, "diagonal");
        var u = new int[9];
        for (int v = 0; v < 19683; v++)
        {
            OSRules.UnpackBoard(v, u);
            Check(OSRules.PackBoard(u) == v, "board packs back");
        }
        for (int a = 1; a <= 100; a++)
        {
            Check(OSRules.Compare(a, 50) == (a < 50 ? -1 : a > 50 ? 1 : 0), "compare");
        }
        var counts = new int[101];
        for (long seed = -500000; seed < 500000; seed += 37)
        {
            int n = OSRules.DailyNumber(seed);
            Check(n >= 1 && n <= 100, "daily number 1..100");
            counts[n]++;
        }
        for (int i = 1; i <= 100; i++) Check(counts[i] > 150, "every number can come up");
        Check(OSRules.DailyNumber(123456789) == OSRules.DailyNumber(123456789), "same seed, same number");
    }
}
