// RBI UnX OS, by Maddie/Matta (E_DX). MIT licence: see LICENSE.md in the package.
// The rules behind the computer that runs inside VRChat and its apps, tested on every push: when the screensaver
// starts and which one, the clock's text, the photo slideshow, sticky notes packed into saved text, noughts and
// crosses, and the daily guess.
using UnityEngine;

namespace RBI.UnXOS
{
    public static class OSRules
    {
        // ------------------------------------------------------------ the computer

        public const int Off = 0, Booting = 1, Desktop = 2, Saver = 3;

        /// What the screen shows: off, the boot screen for its first few seconds, the desktop, or the screensaver after
        /// `idle` seconds with nobody touching it. Worked out from server times, so everyone sees the same screen.
        public static int Screen(bool on, int nowMs, int poweredMs, int lastTouchMs, float bootSeconds, float idleSeconds)
        {
            if (!on) return Off;
            if (Seconds(nowMs, poweredMs) < bootSeconds) return Booting;
            if (idleSeconds > 0f && Seconds(nowMs, lastTouchMs) >= idleSeconds) return Saver;
            return Desktop;
        }

        /// Seconds from `fromMs` to `nowMs` on the server clock, safe across the clock's int wrap.
        public static float Seconds(int nowMs, int fromMs) { return (int)((uint)nowMs - (uint)fromMs) / 1000f; }

        /// Which screensaver plays: it changes every `minutes`. Each round plays every screensaver once in a shuffled
        /// order, and the same one never plays twice in a row, even between rounds. Same for everyone.
        public static int SaverFor(int nowMs, int count, float minutes, int seed)
        {
            if (count <= 1) return 0;
            uint slot = (uint)nowMs / (uint)Mathf.Max(1000, Mathf.RoundToInt(minutes * 60000f));
            if (count == 2) return (int)(slot & 1u);
            uint n = (uint)count;
            int round = (int)(slot / n), at = (int)(slot - (slot / n) * n);   // Udon has no % for uint
            int[] order = new int[count];
            Round(seed, round, order);
            if (round > 0)
            {
                // The last of the previous round can't open this one. (Swapping the first two never changes a
                // round's last, so the previous round's last is just its shuffle's last.)
                int[] prev = new int[count];
                Round(seed, round - 1, prev);
                if (order[0] == prev[count - 1]) { int t = order[0]; order[0] = order[1]; order[1] = t; }
            }
            return order[at];
        }

        private static void Round(int seed, int round, int[] order)
        {
            int n = order.Length;
            for (int i = 0; i < n; i++) order[i] = i;
            for (int i = n - 1; i > 0; i--)
            {
                int j = Pick(seed, round * 64 + i, i + 1);
                int t = order[i]; order[i] = order[j]; order[j] = t;
            }
        }

        private static int Pick(int seed, int slot, int count)
        {
            uint h = (uint)seed * 2654435761u ^ (uint)slot * 2246822519u;
            h ^= h >> 15; h *= 2246822519u; h ^= h >> 13;
            uint n = (uint)count;
            return (int)(h - (h / n) * n);
        }

        // ------------------------------------------------------------ the clock

        /// "21:07" or "9:07 PM" for an hour 0..24.
        public static string ClockText(float hour, bool twelve)
        {
            hour = ((hour % 24f) + 24f) % 24f;
            // Whole minutes, with a hair of slack so 21.1 h reads 21:06 and not 21:05 from float rounding.
            int total = Mathf.FloorToInt(hour * 60f + 0.001f) % 1440;
            int h = total / 60, m = total % 60;
            string mm = (m < 10 ? "0" : "") + m;
            if (!twelve) return (h < 10 ? "0" : "") + h + ":" + mm;
            string ampm = h >= 12 ? " PM" : " AM";
            int h12 = h % 12;
            if (h12 == 0) h12 = 12;
            return h12 + ":" + mm + ampm;
        }

        // Names as switches, not static arrays: UdonSharp can't hold static fields.
        public static string DayName(int weekday)
        {
            switch (((weekday % 7) + 7) % 7)
            {
                case 0: return "Sunday"; case 1: return "Monday"; case 2: return "Tuesday"; case 3: return "Wednesday";
                case 4: return "Thursday"; case 5: return "Friday"; default: return "Saturday";
            }
        }

        public static string MonthName(int month)
        {
            switch (Mathf.Clamp(month, 1, 12))
            {
                case 1: return "January"; case 2: return "February"; case 3: return "March"; case 4: return "April";
                case 5: return "May"; case 6: return "June"; case 7: return "July"; case 8: return "August";
                case 9: return "September"; case 10: return "October"; case 11: return "November"; default: return "December";
            }
        }

        /// "Tuesday 15 December" for a weekday 0..6 (Sunday first), day of month and month 1..12.
        public static string DateText(int weekday, int day, int month)
        {
            return DayName(weekday) + " " + day + " " + MonthName(month);
        }

        // ------------------------------------------------------------ photos

        /// Which photo the slideshow shows: it moves on every `seconds`, from where someone last chose, for everyone.
        public static int Slide(int nowMs, int chosenMs, int chosen, int count, float seconds)
        {
            if (count <= 0) return 0;
            if (seconds <= 0f) return ((chosen % count) + count) % count;
            int steps = Mathf.FloorToInt(Seconds(nowMs, chosenMs) / seconds);
            if (steps < 0) steps = 0;
            return ((chosen + steps) % count + count) % count;
        }

        // ------------------------------------------------------------ sticky notes

        // A player's notes are saved in their own VRChat PlayerData as one string: notes split by U+001E, and in each
        // note its colour (0..3) and its text split by U+001F. Text is cleaned so it can't break the packing.
        public const char NoteSep = '\u001e', FieldSep = '\u001f';
        public const int MaxNoteLength = 140;

        /// The text a player typed, made safe to show and to save: control characters and the separators removed,
        /// whitespace tidied, cut to the length limit.
        public static string CleanNote(string text)
        {
            if (text == null) return "";
            string o = "";
            bool space = false;
            for (int i = 0; i < text.Length && o.Length < MaxNoteLength; i++)
            {
                char c = text[i];
                if (c == '\n' || c == '\r' || c == '\t' || c == ' ') { if (o.Length > 0) space = true; continue; }
                if (c < ' ' || c == '\u007f') continue;
                if (c == '<' || c == '>') continue;   // no rich-text tags in someone else's note
                if (space)
                {
                    if (o.Length >= MaxNoteLength - 1) break;   // no room for a word after the space: never end on one
                    o += " "; space = false;
                }
                o += c;
            }
            return o;
        }

        public static string PackNote(int colour, string text) { return (((colour % 4) + 4) % 4) + "" + FieldSep + CleanNote(text); }

        /// Adds a note to a player's saved list, keeping only the newest `max`.
        public static string AddNote(string saved, int colour, string text, int max)
        {
            string note = PackNote(colour, text);
            if (CleanNote(text).Length == 0) return saved ?? "";
            string all = string.IsNullOrEmpty(saved) ? note : saved + NoteSep + note;
            int count = CountNotes(all);
            while (count > max && max > 0)
            {
                int cut = all.IndexOf(NoteSep);
                all = cut < 0 ? "" : all.Substring(cut + 1);
                count--;
            }
            return all;
        }

        /// Removes the note at `index` from a player's saved list.
        public static string RemoveNote(string saved, int index)
        {
            if (string.IsNullOrEmpty(saved)) return "";
            string[] parts = saved.Split(NoteSep);
            string o = "";
            bool first = true;
            for (int i = 0; i < parts.Length; i++)
            {
                if (i == index) continue;
                o += (first ? "" : NoteSep.ToString()) + parts[i];
                first = false;
            }
            return o;
        }

        /// A short id for one note, the same on every client: who wrote it and a hash of its text. Used to hide a
        /// note for the instance without touching the writer's saved data.
        public static string NoteId(int playerId, string text)
        {
            uint h = 2166136261u;
            string t = CleanNote(text);
            for (int i = 0; i < t.Length; i++) { h ^= t[i]; h *= 16777619u; }
            return playerId + ":" + h;
        }

        /// Is this note id in the comma-separated hidden list?
        public static bool Hidden(string hiddenList, string id)
        {
            if (string.IsNullOrEmpty(hiddenList)) return false;
            return ("," + hiddenList + ",").IndexOf("," + id + ",") >= 0;
        }

        public static int CountNotes(string saved) { return string.IsNullOrEmpty(saved) ? 0 : saved.Split(NoteSep).Length; }

        /// The text of note `index` (cleaned again on the way out, in case the saved data was edited elsewhere).
        public static string NoteText(string saved, int index)
        {
            string p = Part(saved, index);
            int cut = p.IndexOf(FieldSep);
            return CleanNote(cut < 0 ? p : p.Substring(cut + 1));
        }

        public static int NoteColour(string saved, int index)
        {
            string p = Part(saved, index);
            if (p.Length == 0) return 0;
            int c = p[0] - '0';
            return c >= 0 && c <= 3 ? c : 0;
        }

        private static string Part(string saved, int index)
        {
            if (string.IsNullOrEmpty(saved) || index < 0) return "";
            string[] parts = saved.Split(NoteSep);
            return index < parts.Length ? parts[index] : "";
        }

        // ------------------------------------------------------------ noughts and crosses

        // The eight winning lines, three cells each.
        private const string Lines = "012345678036147258048246";

        /// The board is 9 cells: 0 empty, 1 X, 2 O. Returns 1 or 2 for a winner, 3 for a draw, 0 while playing.
        public static int Winner(int[] board)
        {
            for (int l = 0; l < 8; l++)
            {
                int a = board[Lines[l * 3] - '0'], b = board[Lines[l * 3 + 1] - '0'], c = board[Lines[l * 3 + 2] - '0'];
                if (a != 0 && a == b && b == c) return a;
            }
            for (int i = 0; i < 9; i++) if (board[i] == 0) return 0;
            return 3;
        }

        /// Whose turn it is: X goes first.
        public static int Turn(int[] board)
        {
            int x = 0, o = 0;
            for (int i = 0; i < 9; i++) { if (board[i] == 1) x++; else if (board[i] == 2) o++; }
            return x > o ? 2 : 1;
        }

        /// The board packed into one synced int (base 3) and back.
        public static int PackBoard(int[] board) { int v = 0; for (int i = 8; i >= 0; i--) v = v * 3 + board[i]; return v; }

        public static void UnpackBoard(int v, int[] board) { for (int i = 0; i < 9; i++) { board[i] = v % 3; v /= 3; } }

        // ------------------------------------------------------------ daily guess

        /// -1 if the guess is too low, 1 if too high, 0 if it's the number.
        public static int Compare(int guess, int answer) { return guess < answer ? -1 : guess > answer ? 1 : 0; }

        /// Today's number, 1..100, from the day's seed (the same for everyone, all day, in every world that uses it).
        public static int DailyNumber(long seed)
        {
            long v = seed - (seed / 100) * 100;   // Udon has no % for long
            if (v < 0) v += 100;
            return (int)v + 1;
        }
    }
}
