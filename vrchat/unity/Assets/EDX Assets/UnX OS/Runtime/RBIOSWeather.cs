// RBI UnX OS: Weather app, by Maddie/Matta (E_DX). MIT licence: see LICENSE.md in the package.
// What the sky outside is doing, read from RBI Atmos: the weather, how wet and windy it is, and the time of day.
// Atmos already keeps the weather the same for everyone, so this only reads it.
using UdonSharp;
using UnityEngine;
using UnityEngine.UI;
using RBI.Atmos;

namespace RBI.UnXOS
{
    [UdonBehaviourSyncMode(BehaviourSyncMode.None)]
    public class RBIOSWeather : UdonSharpBehaviour
    {
        public RBIWeather weather;
        public RBIDaylight daylight;
        public bool twelveHour = false;
        [Header("Views (filled in by the builder; add more panels from the RBI Hub)")]
        public Text[] nameViews;
        public Text[] detailViews;
        [Tooltip("Optional: images tinted with the weather's colour.")]
        public Graphic[] tintViews;
        private float _check;

        private void Update()
        {
            _check -= Time.deltaTime;
            if (_check > 0f) return;
            _check = 1f;
            string name, detail;
            Color tint = new Color(0.906f, 0.639f, 0.678f);
            if (weather == null)
            {
                name = "No forecast";
                detail = "Add RBI Atmos weather and set it here";
            }
            else
            {
                int w = weather.weather;
                name = WeatherRules.Name(w);
                float[] a = weather.amounts;
                string rain = a != null && a.Length > WeatherRules.Precipitation ? Word(a[WeatherRules.Precipitation], "Dry", "Spitting", "Raining", "Pouring") : "";
                string wind = a != null && a.Length > WeatherRules.Wind ? Word(a[WeatherRules.Wind], "Still", "Breezy", "Windy", "Gale") : "";
                detail = rain + ", " + wind.ToLower();
                if (weather.indoors) detail += " (you're indoors)";
                tint = Tint(w);
            }
            if (daylight != null) detail = OSRules.ClockText(daylight._Hour(), twelveHour) + "   " + detail;
            if (nameViews != null) for (int v = 0; v < nameViews.Length; v++) if (nameViews[v] != null) nameViews[v].text = name;
            if (detailViews != null) for (int v = 0; v < detailViews.Length; v++) if (detailViews[v] != null) detailViews[v].text = detail;
            if (tintViews != null) for (int v = 0; v < tintViews.Length; v++) if (tintViews[v] != null) tintViews[v].color = tint;
        }

        private string Word(float x, string a, string b, string c, string d)
        {
            if (x < 0.05f) return a;
            if (x < 0.35f) return b;
            if (x < 0.7f) return c;
            return d;
        }

        private Color Tint(int w)
        {
            if (w == WeatherRules.Clear) return new Color(0.949f, 0.769f, 0.416f);       // Lamp
            if (w == WeatherRules.NeonRain) return new Color(0.878f, 0.251f, 0.561f);    // Neon
            if (w == WeatherRules.Snow) return new Color(0.85f, 0.9f, 0.95f);
            if (w == WeatherRules.Storm) return new Color(0.48f, 0.46f, 0.6f);
            if (w == WeatherRules.Fog || w == WeatherRules.Cloudy) return new Color(0.478f, 0.463f, 0.447f); // Concrete
            return new Color(0.247f, 0.651f, 0.627f);                                    // Haze, for rain
        }
    }
}
