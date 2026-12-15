// RBI UnX OS: Clock app, by Maddie/Matta (E_DX). MIT licence: see LICENSE.md in the package.
// The time and date. With RBI Daylight in the scene it shows the sky's time, so it agrees with the sun and the
// UnX Room clocks; without it, each player's own local time.
using System;
using UdonSharp;
using UnityEngine;
using UnityEngine.UI;
using VRC.SDKBase;
using RBI.Atmos;

namespace RBI.UnXOS
{
    [UdonBehaviourSyncMode(BehaviourSyncMode.None)]
    public class RBIOSClock : UdonSharpBehaviour
    {
        public RBIDaylight daylight;
        public bool twelveHour = false;
        [Header("Views (filled in by the builder; add more panels from the RBI Hub)")]
        public Text[] timeViews;
        public Text[] dateViews;
        private float _check;

        private void Update()
        {
            _check -= Time.deltaTime;
            if (_check > 0f) return;
            _check = 0.5f;
            DateTime now = Networking.GetNetworkDateTime().ToLocalTime();
            float hour = daylight != null ? daylight._Hour() : now.Hour + now.Minute / 60f + now.Second / 3600f;
            string time = OSRules.ClockText(hour, twelveHour);
            string date = OSRules.DateText((int)now.DayOfWeek, now.Day, now.Month);
            if (timeViews != null) for (int v = 0; v < timeViews.Length; v++) if (timeViews[v] != null) timeViews[v].text = time;
            if (dateViews != null) for (int v = 0; v < dateViews.Length; v++) if (dateViews[v] != null) dateViews[v].text = date;
        }
    }
}
