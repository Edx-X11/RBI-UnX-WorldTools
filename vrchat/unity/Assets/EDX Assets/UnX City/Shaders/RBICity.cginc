// RBI UnX City, by Maddie/Matta (E_DX). MIT licence: see LICENSE.md in the package.
// Shared helpers and the globals the city shaders read from RBI Atmos (all optional: without Atmos they're 0):
//   _Udon_RBIRain, _Udon_RBIWetness, _Udon_RBIFog, _Udon_RBIWind
#ifndef RBI_CITY_INCLUDED
#define RBI_CITY_INCLUDED

float _Udon_RBIRain, _Udon_RBIWetness, _Udon_RBIFog, _Udon_RBIWind;

float city_hash(float2 p) { p = frac(p * float2(123.34, 456.21)); p += dot(p, p + 45.32); return frac(p.x * p.y); }

float city_noise(float2 p)
{
    float2 i = floor(p), f = frac(p);
    f = f * f * (3.0 - 2.0 * f);
    return lerp(lerp(city_hash(i), city_hash(i + float2(1, 0)), f.x), lerp(city_hash(i + float2(0, 1)), city_hash(i + float2(1, 1)), f.x), f.y);
}

// Mirrors CityRules.HazeAmount.
float city_haze(float depth01, float fog)
{
    depth01 = saturate(depth01);
    return saturate(depth01 * depth01 * (0.55 + 0.45 * saturate(fog)) + 0.1 * depth01);
}

// Mirrors CityRules.Twinkle.
float city_twinkle(float phase, float t, float amount)
{
    float w = 0.5 + 0.5 * sin(t * 1.7 + phase * 6.2831853) * sin(t * 0.63 + phase * 17.0);
    return 1.0 - saturate(amount) * (1.0 - w);
}
#endif
