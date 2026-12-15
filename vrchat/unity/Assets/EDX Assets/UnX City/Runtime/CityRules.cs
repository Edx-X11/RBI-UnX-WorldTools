// RBI UnX City, by Maddie/Matta (E_DX). MIT licence: see LICENSE.md in the package.
// The maths behind the city outside the window, shared with its shaders and editor tools and tested on every push:
// tower and tenement sizes, cables that sag like real ones, fairy light spacing, skyline haze by distance, the neon
// river's streaks, a train that runs on server time, the beacon's flash pattern and flickering signs.
using UnityEngine;

namespace RBI.UnXCity
{
    public static class CityRules
    {
        // ------------------------------------------------------------ buildings (the Tower Stacker)

        public const int DeckAccess = 0, Tenement = 1, LowRise = 2;

        /// Storey height in metres for a building style: concrete deck-access towers are low and even, tenements tall.
        public static float StoreyHeight(int style)
        {
            switch (style) { case Tenement: return 3.3f; case LowRise: return 3.0f; default: return 2.8f; }
        }

        /// Height of the ground floor, which is taller (shops, the close entrance, the lobby).
        public static float GroundHeight(int style) { return style == Tenement ? 3.8f : style == LowRise ? 4.2f : 3.4f; }

        /// Total height of a building with this many floors (ground floor included), roof parapet not included.
        public static float BuildingHeight(int style, int floors)
        {
            if (floors < 1) floors = 1;
            return GroundHeight(style) + (floors - 1) * StoreyHeight(style);
        }

        /// Height of floor n's floor slab (0 = ground).
        public static float FloorY(int style, int n)
        {
            if (n <= 0) return 0f;
            return GroundHeight(style) + (n - 1) * StoreyHeight(style);
        }

        /// How many window bays fit along a wall: bays at least minBay metres wide, with a pier at each end.
        public static int Bays(float wall, float minBay)
        {
            if (minBay <= 0.1f) minBay = 0.1f;
            int n = Mathf.FloorToInt((wall - 0.6f) / minBay);
            return n < 1 ? 1 : n;
        }

        /// Centre of bay i of n along a wall of this length, from the wall's middle.
        public static float BayCentre(float wall, int n, int i)
        {
            float usable = wall - 0.6f, w = usable / n;
            return -usable * 0.5f + w * (i + 0.5f);
        }

        /// A number 0..1 that is the same for one window in one building every time (seeded, not random per run).
        public static float Hash(int seed, int a, int b)
        {
            uint h = (uint)seed * 374761393u + (uint)a * 668265263u + (uint)b * 2246822519u;
            h = (h ^ (h >> 13)) * 1274126177u;
            h ^= h >> 16;
            return (h & 0xFFFFFF) / 16777216f;
        }

        /// Whether a window is lit, for a building where roughly `share` (0..1) of windows are lit.
        public static bool WindowLit(int seed, int floor, int bay, float share) { return Hash(seed, floor, bay) < share; }

        // ------------------------------------------------------------ cables and fairy lights

        /// How far below the straight line between two posts a hanging cable is at t (0..1 along it), for a cable that
        /// sags `sag` metres in the middle. A parabola: for the shallow cables between buildings it matches a catenary
        /// to within a few millimetres and stays exact at both ends.
        public static float Sag(float t, float sag) { return 4f * sag * t * (1f - t); }

        /// A point on a cable from a to b that sags `sag` metres in the middle.
        public static Vector3 CablePoint(Vector3 a, Vector3 b, float sag, float t)
        {
            Vector3 p = Vector3.Lerp(a, b, t);
            p.y -= Sag(t, sag);
            return p;
        }

        /// The length of that cable (it's longer than the straight line).
        public static float CableLength(Vector3 a, Vector3 b, float sag, int steps)
        {
            if (steps < 1) steps = 1;
            float len = 0f;
            Vector3 prev = a;
            for (int i = 1; i <= steps; i++)
            {
                Vector3 p = CablePoint(a, b, sag, (float)i / steps);
                len += Vector3.Distance(prev, p);
                prev = p;
            }
            return len;
        }

        /// How many fairy light bulbs hang along a cable of this length, one every `spacing` metres (at least 2).
        public static int Bulbs(float length, float spacing)
        {
            if (spacing <= 0.05f) spacing = 0.05f;
            int n = Mathf.FloorToInt(length / spacing) + 1;
            return n < 2 ? 2 : n;
        }

        /// A bulb's brightness 0..1 at time t: a slow warm twinkle, each bulb on its own phase, never fully out.
        public static float Twinkle(float phase, float t, float amount)
        {
            float w = 0.5f + 0.5f * Mathf.Sin(t * 1.7f + phase * 6.2831853f) * Mathf.Sin(t * 0.63f + phase * 17.0f);
            return 1f - Mathf.Clamp01(amount) * (1f - w);
        }

        /// The colour order along a string of fairy lights: 0 Lamp, 1 Rose, 2 Neon, 3 Haze, repeating, or all Lamp.
        public static int BulbColour(int i, bool mixed) { return mixed ? ((i % 4) + 4) % 4 : 0; }

        // ------------------------------------------------------------ the cut-out skyline

        /// How much of the Haze colour a skyline layer takes at this depth (0 nearest .. 1 furthest): far layers fade
        /// into the rainy night, the way the city looks through drizzle.
        public static float HazeAmount(float depth01, float fog)
        {
            depth01 = Mathf.Clamp01(depth01);
            return Mathf.Clamp01(depth01 * depth01 * (0.55f + 0.45f * Mathf.Clamp01(fog)) + 0.1f * depth01);
        }

        /// The height of a skyline silhouette at x (0..1 across the card), made of building blocks of varied widths and
        /// heights. Same seed, same skyline.
        public static float SkylineHeight(int seed, float x, int buildings, float tallest)
        {
            if (buildings < 1) buildings = 1;
            x = Mathf.Clamp01(x);
            // Uneven widths: walk the edges until x is inside one.
            float total = 0f;
            for (int i = 0; i < buildings; i++) total += 0.5f + Hash(seed, i, 7);
            float edge = 0f;
            for (int i = 0; i < buildings; i++)
            {
                float w = (0.5f + Hash(seed, i, 7)) / total;
                if (x <= edge + w || i == buildings - 1)
                {
                    float h = 0.25f + 0.75f * Hash(seed, i, 3);
                    if (Hash(seed, i, 11) > 0.85f) h = 1f;  // the odd tower
                    return h * tallest;
                }
                edge += w;
            }
            return tallest;
        }

        // ------------------------------------------------------------ the neon river (mirrors RBINeonRiver.shader)

        /// The vertical stretch of a light's reflection on rippled water: longer when the water is calmer and the
        /// viewer looks along it at a low angle (grazing = 1), as streaks on a real river at night do.
        public static float StreakLength(float grazing, float ripple)
        {
            return Mathf.Lerp(0.2f, 3.0f, Mathf.Clamp01(grazing)) / (1f + 4f * Mathf.Clamp01(ripple));
        }

        /// The flow offset of the water pattern after t seconds at this speed (metres a second), wrapped to 0..1.
        public static float Flow(float t, float speed, float scale)
        {
            float v = t * speed / Mathf.Max(0.01f, scale);
            return v - Mathf.Floor(v);
        }

        // ------------------------------------------------------------ the viaduct train

        /// Where the train is on its run (0..1) at a server time, for a run every `period` seconds that takes `run`
        /// seconds to cross: below 0 or above 1 it's out of sight. Everyone's clock agrees, so everyone sees the same
        /// train at the same place.
        public static float TrainRun(int serverMs, float period, float run, float offset)
        {
            if (period < 1f) period = 1f;
            if (run < 0.1f) run = 0.1f;
            // Whole milliseconds, so the answer stays exact however long the server has been up (a float of seconds
            // would lose half a second after a few weeks).
            uint p = (uint)Mathf.RoundToInt(period * 1000f);
            uint t = (uint)serverMs + (uint)Mathf.RoundToInt(offset * 1000f);
            uint into = t - (t / p) * p;   // Udon has no % for uint: a - (a / b) * b is the same
            return (into / 1000f) / run;
        }

        /// The train's direction on a run: alternate runs go back the other way.
        public static bool TrainReversed(int serverMs, float period, float offset)
        {
            uint p = (uint)Mathf.RoundToInt(Mathf.Max(1f, period) * 1000f);
            uint n = ((uint)serverMs + (uint)Mathf.RoundToInt(offset * 1000f)) / p;
            return (n & 1u) == 1u;
        }

        /// Is the pantograph sparking? Brief blue flashes where the wire has a joint (every `joint` along the run),
        /// a little uneven so it doesn't look mechanical.
        public static float Spark(float run, int joints, int seed)
        {
            if (run < 0f || run > 1f || joints < 1) return 0f;
            float x = run * joints;
            int j = Mathf.FloorToInt(x);
            float d = x - j;
            if (Hash(seed, j, 5) > 0.6f) return 0f;   // not every joint sparks
            return d < 0.03f ? 1f - d / 0.03f : 0f;
        }

        // ------------------------------------------------------------ the beacon and tank lights

        /// The aviation beacon on the tower roof: a red flash every `period` seconds (a short bright pulse with a
        /// soft tail), 0..1.
        public static float Beacon(float t, float period)
        {
            if (period < 0.2f) period = 0.2f;
            float p = (t / period) - Mathf.Floor(t / period);
            if (p < 0.08f) return p / 0.08f;
            float tail = 1f - (p - 0.08f) / 0.35f;
            return Mathf.Clamp01(tail) * Mathf.Clamp01(tail);
        }

        /// The water tank's slow breathing glow, 0.4..1.
        public static float TankPulse(float t, float period)
        {
            return 0.7f + 0.3f * Mathf.Sin(t * 6.2831853f / Mathf.Max(0.5f, period));
        }

        // ------------------------------------------------------------ signs

        /// A neon sign's brightness 0..1 at time t. Healthy signs (fault 0) hum steadily; failing ones stutter off in
        /// short bursts and catch again. Seeded, so each sign has its own habit.
        public static float Flicker(int seed, float t, float fault)
        {
            fault = Mathf.Clamp01(fault);
            if (fault <= 0f) return 1f;
            int slot = Mathf.FloorToInt(t * 12f);
            float r = Hash(seed, slot, 1);
            int burst = Mathf.FloorToInt(t * 0.5f);
            bool bad = Hash(seed, burst, 2) < fault;    // this couple of seconds is a bad patch
            if (!bad) return 0.95f + 0.05f * r;
            if (r < 0.45f) return 0.05f;
            return r < 0.6f ? 0.5f : 1f;
        }

        // ------------------------------------------------------------ layouts

        /// The layout names Rainy Tower flat ships with.
        public static string LayoutName(int i)
        {
            switch (i) { case 0: return "A: River"; case 1: return "B: Neon canyon"; case 2: return "C: The hill"; }
            return "Layout " + (char)('A' + Mathf.Clamp(i, 0, 25));
        }

        /// The next layout when the switch is pressed (wraps).
        public static int NextLayout(int current, int count) { return count < 1 ? 0 : ((current + 1) % count + count) % count; }
    }
}
