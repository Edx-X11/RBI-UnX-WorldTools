// RBI UnX OS: Daily Guess, by Maddie/Matta (E_DX). MIT licence: see LICENSE.md in the package.
// Guess today's number from 1 to 100: higher or lower until you get it. Everyone gets the same number all day (from
// E_DX Udon Core's daily seed), so you can compare how many tries it took. Each player plays their own game.
using UdonSharp;
using UnityEngine;
using UnityEngine.UI;
using RBI.Core;

namespace RBI.UnXOS
{
    [UdonBehaviourSyncMode(BehaviourSyncMode.None)]
    public class RBIOSDailyGuess : UdonSharpBehaviour
    {
        [Tooltip("Change this to give your world its own daily number.")]
        public string topic = "unxos:daily-guess";
        [Header("Views (filled in by the builder)")]
        public Text[] guessViews;
        public Text[] statusViews;

        private int _answer, _guess = 50, _tries;
        private bool _won;
        private int _day;

        private void Start() { NewDay(); }

        private void NewDay()
        {
            _day = EDXDaily.TodayKeyUtc();
            _answer = OSRules.DailyNumber(EDXDaily.SeedForKey(topic, _day));
            _guess = 50; _tries = 0; _won = false;
            Show("Today's number is between 1 and 100.");
        }

        public void _Up1() { Nudge(1); } public void _Down1() { Nudge(-1); }
        public void _Up10() { Nudge(10); } public void _Down10() { Nudge(-10); }

        private void Nudge(int by)
        {
            if (EDXDaily.TodayKeyUtc() != _day) { NewDay(); return; }
            if (_won) return;
            _guess = Mathf.Clamp(_guess + by, 1, 100);
            Show(null);
        }

        public void _Guess()
        {
            if (EDXDaily.TodayKeyUtc() != _day) { NewDay(); return; }
            if (_won) return;
            _tries++;
            int c = OSRules.Compare(_guess, _answer);
            if (c == 0) { _won = true; Show("Got it in " + _tries + (_tries == 1 ? " try!" : " tries!") + " Back tomorrow for a new one."); }
            else Show(c < 0 ? "Higher than " + _guess + "." : "Lower than " + _guess + ".");
        }

        private string _last = "";

        private void Show(string status)
        {
            if (status != null) _last = status;
            string g = _guess.ToString();
            if (guessViews != null) for (int v = 0; v < guessViews.Length; v++) if (guessViews[v] != null) guessViews[v].text = g;
            if (statusViews != null) for (int v = 0; v < statusViews.Length; v++) if (statusViews[v] != null) statusViews[v].text = _last;
        }
    }
}
