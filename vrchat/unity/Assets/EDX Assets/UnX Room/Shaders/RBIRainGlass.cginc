// RBI UnX Room, by Maddie/Matta (E_DX). MIT licence: see LICENSE.md in the package.
// Rain on a window, shared by both Rainy Window shaders: still beads, drops that hang then run, the trails they
// leave, and fog that gathers at the bottom of the pane. Returns the drop "normal" (xy) and coverage (z).
#ifndef RBI_RAIN_GLASS_INCLUDED
#define RBI_RAIN_GLASS_INCLUDED
#include "RBIUnX.cginc"

float3 rg_layer(float2 uv, float t, float scale, float seed)
{
    float2 aspect = float2(2.0, 1.0);
    float2 g = uv * scale * aspect;
    g.y += t * 0.25;                                  // the grid slides down slowly so runs don't repeat in place
    float2 id = floor(g), f = frac(g) - 0.5;
    float n = unx_hash(id + seed);
    // Each cell's drop hangs, then runs down with a little wobble.
    float run = frac(t * (0.12 + n * 0.25) + n * 7.0);
    float y = -sin(run * 3.14159 * sin(run * 3.14159)) * 0.45 + 0.1 * n;
    float x = (n - 0.5) * 0.7 + sin(g.y * 4.0 + n * 20.0) * 0.06;
    float2 d = (f - float2(x, y)) / aspect;
    float drop = smoothstep(0.06, 0.03, length(d * float2(1, 0.8)));
    // Trail of little beads left above it.
    float2 tf = float2(f.x - x, frac((f.y - y) * 8.0) - 0.5);
    float trail = smoothstep(0.03, 0.015, length(tf / float2(aspect.x * 2.0, 8.0) * float2(1, 3)));
    trail *= step(y, f.y) * smoothstep(0.5, y, f.y) * 0.8;
    float m = max(drop, trail);
    return float3(d * drop * 25.0 + tf.x * trail * 3.0, m);
}

float3 rg_static(float2 uv, float scale, float t, float rain)
{
    float2 g = uv * scale;
    float2 id = floor(g), f = frac(g) - 0.5;
    float n = unx_hash(id * 3.1);
    float2 p = f - (float2(unx_hash(id + 1.3), unx_hash(id + 2.7)) - 0.5) * 0.6;
    float size = 0.08 + n * 0.12;
    // Beads appear and evaporate over time.
    float life = frac(t * 0.05 + n);
    float on = step(n, rain) * smoothstep(0.0, 0.1, life) * smoothstep(1.0, 0.8, life);
    float m = smoothstep(size, size * 0.5, length(p)) * on;
    return float3(p * m * 6.0, m);
}

// All the rain: xy bend, z how much of the pixel is water.
float3 rg_rain(float2 uv, float t, float rain, float scale)
{
    float3 s = rg_static(uv, 40.0 * scale, t, rain);
    float3 a = rg_layer(uv, t, 3.0 * scale, 1.0) * step(0.15, rain);
    float3 b = rg_layer(uv * 1.7 + 3.1, t * 1.1, 3.0 * scale, 9.0) * step(0.45, rain);
    float3 r = s;
    r.xy += a.xy + b.xy;
    r.z = saturate(max(max(s.z, a.z), b.z));
    return r;
}
#endif
