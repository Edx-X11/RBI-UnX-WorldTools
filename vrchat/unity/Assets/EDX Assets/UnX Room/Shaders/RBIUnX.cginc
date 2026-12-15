// RBI UnX Room, by Maddie/Matta (E_DX). MIT licence: see LICENSE.md in the package.
// Shared helpers and the globals UnX props read:
//   _Udon_VideoTex           the video player's picture (VideoRBI sets it when "Set Global VideoTex" is on)
//   _Udon_RBIScreenGlow      the screen's average colour (RBI Screen Glow), for beams and room glow
//   _Udon_RBIRain            rain from RBI Atmos (window glass)
#ifndef RBI_UNX_INCLUDED
#define RBI_UNX_INCLUDED

sampler2D _Udon_VideoTex;
float4 _Udon_VideoTex_TexelSize;
float4 _Udon_RBIScreenGlow;
float _Udon_RBIRain, _Udon_RBIWetness;

float unx_hash(float2 p) { p = frac(p * float2(123.34, 456.21)); p += dot(p, p + 45.32); return frac(p.x * p.y); }
float unx_hash3(float3 p) { p = frac(p * 0.3183099 + 0.1); p *= 17.0; return frac(p.x * p.y * p.z * (p.x + p.y + p.z)); }

float unx_noise(float2 p)
{
    float2 i = floor(p), f = frac(p);
    f = f * f * (3.0 - 2.0 * f);
    return lerp(lerp(unx_hash(i), unx_hash(i + float2(1, 0)), f.x), lerp(unx_hash(i + float2(0, 1)), unx_hash(i + float2(1, 1)), f.x), f.y);
}

// Is the global video texture set (a 1x1 or missing texture reads as not playing)?
bool unx_hasGlobalVideo() { return _Udon_VideoTex_TexelSize.z > 16; }

float3 unx_probe(float3 dir, float rough)
{
    return DecodeHDR(UNITY_SAMPLE_TEXCUBE_LOD(unity_SpecCube0, dir, rough * 6.0), unity_SpecCube0_HDR);
}
#endif
