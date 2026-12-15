// RBI UnX OS, by Maddie/Matta (E_DX). MIT licence: see LICENSE.md in the package.
// Everything the computer's screen draws behind its windows: the E_DX Rose start-up screen, the desktop wallpaper
// and eight screensavers, each its own idea, all drawn here with no textures:
//   0 Window Rain      drops gathering and running down rose glass, the city's lights blurred behind
//   1 Neon Tunnel      rings of Neon and Haze rushing past as you fall down a tube
//   2 Wax Drift        lava-lamp blobs that meet, merge and part
//   3 Petal Storm      rose petals tumbling towards you out of the dark
//   4 Pipe Dream       Haze and Lamp pipes laying themselves across a grid
//   5 RBI Bounce       the RBI badge drifting and bouncing, changing colour on every wall it hits
//   6 Tower Lights     a tower block at night with its windows going on and off, rain falling past
//   7 Night Ribbons    slow aurora ribbons in Haze and Rose over a starry night
// The computer sets _Mode (8 = start-up, 9 = wallpaper) per screen with a property block.
Shader "RBI/UnX/OS Screen"
{
    Properties
    {
        _Mode ("Mode (0-7 savers, 8 start-up, 9 wallpaper)", Range(0, 9)) = 9
        _BootStart ("Start-up began (scripts set this)", Float) = 0
        _BootSeconds ("Start-up length", Float) = 4
        _Bright ("Brightness", Range(0, 2)) = 1
        _Aspect ("Screen width / height", Float) = 1.333
    }
    SubShader
    {
        Tags { "Queue"="Geometry" "RenderType"="Opaque" "VRCFallback"="Unlit" }
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing
            #include "UnityCG.cginc"

            UNITY_INSTANCING_BUFFER_START(Props)
                UNITY_DEFINE_INSTANCED_PROP(float, _Mode)
                UNITY_DEFINE_INSTANCED_PROP(float, _BootStart)
            UNITY_INSTANCING_BUFFER_END(Props)
            float _BootSeconds, _Bright, _Aspect;

            // The Rainy Tower / E_DX Rose palette.
            static const float3 NIGHT = float3(0.086, 0.047, 0.071);
            static const float3 ROSE = float3(0.906, 0.639, 0.678);
            static const float3 HAZE = float3(0.247, 0.651, 0.627);
            static const float3 NEON = float3(0.878, 0.251, 0.561);
            static const float3 SODIUM = float3(0.949, 0.604, 0.227);
            static const float3 LAMP = float3(0.949, 0.769, 0.416);

            struct appdata { float4 vertex : POSITION; float2 uv : TEXCOORD0; UNITY_VERTEX_INPUT_INSTANCE_ID };
            struct v2f { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; UNITY_VERTEX_INPUT_INSTANCE_ID UNITY_VERTEX_OUTPUT_STEREO };

            v2f vert(appdata v)
            {
                v2f o;
                UNITY_SETUP_INSTANCE_ID(v);
                UNITY_TRANSFER_INSTANCE_ID(v, o);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                return o;
            }

            float h21(float2 p) { p = frac(p * float2(233.34, 851.73)); p += dot(p, p + 23.45); return frac(p.x * p.y); }
            float2 h22(float2 p) { float n = h21(p); return float2(n, h21(p + n * 17.0)); }
            float noise(float2 p)
            {
                float2 i = floor(p), f = frac(p); f = f * f * (3.0 - 2.0 * f);
                return lerp(lerp(h21(i), h21(i + float2(1, 0)), f.x), lerp(h21(i + float2(0, 1)), h21(i + float2(1, 1)), f.x), f.y);
            }
            float fbm(float2 p) { float v = 0, a = 0.5; for (int i = 0; i < 4; i++) { v += a * noise(p); p *= 2.03; a *= 0.5; } return v; }

            // A rose drawn with a polar curve: five petals, used by the start-up screen and Petal Storm.
            float roseShape(float2 p, float petals, float turn)
            {
                float r = length(p), a = atan2(p.y, p.x) + turn;
                float edge = 0.55 + 0.45 * abs(cos(a * petals * 0.5));
                return r / max(edge, 0.001);
            }

            // ---------------------------------------------------------------- 0 Window Rain
            float3 windowRain(float2 uv, float t)
            {
                float3 col = NIGHT * 0.6;
                // The city behind the glass, out of focus: soft discs of light.
                for (int i = 0; i < 14; i++)
                {
                    float2 c = h22(float2(i, 3.7)) * float2(_Aspect, 0.6) + float2(0, 0.05);
                    float3 tint = i % 4 == 0 ? NEON : i % 4 == 1 ? SODIUM : i % 4 == 2 ? HAZE : LAMP;
                    float d = length(uv - c);
                    col += tint * 0.35 * smoothstep(0.09, 0.0, d) * (0.7 + 0.3 * sin(t * 0.6 + i));
                }
                col += ROSE * 0.05;   // the glass's rose tint
                // Drops: each cell has a drop that hangs, slides and leaves a trail.
                float2 g = float2(uv.x * 9.0, uv.y * 5.0);
                float drops = 0;
                for (int k = 0; k < 2; k++)
                {
                    float2 gg = g * (k == 0 ? 1.0 : 1.7) + k * 3.1;
                    float col_id = floor(gg.x);
                    float speed = 0.25 + h21(float2(col_id, k)) * 0.5;
                    float y = gg.y + t * speed + h21(float2(col_id, 9 + k)) * 10.0;
                    float2 cell = float2(frac(gg.x) - 0.5, frac(y) - 0.5);
                    float wob = sin(y * 3.0 + col_id) * 0.12;
                    float d = length((cell - float2(wob, 0)) * float2(1.0, 1.4));
                    drops += smoothstep(0.12, 0.05, d);
                    drops += smoothstep(0.03, 0.0, abs(cell.x - wob)) * smoothstep(-0.5, 0.5, cell.y) * 0.25;   // trail
                }
                return col + float3(0.85, 0.9, 1.0) * saturate(drops) * 0.35;
            }

            // ---------------------------------------------------------------- 1 Neon Tunnel
            float3 neonTunnel(float2 uv, float t)
            {
                float2 p = uv - float2(_Aspect * 0.5, 0.5);
                p += float2(sin(t * 0.4), cos(t * 0.31)) * 0.05;
                float r = length(p), a = atan2(p.y, p.x);
                float depth = 0.3 / max(r, 0.001) + t * 1.6;
                float rings = abs(frac(depth) - 0.5);
                float seams = abs(frac(a / 6.2831853 * 12.0 + depth * 0.1) - 0.5);
                float glow = smoothstep(0.06, 0.0, rings) + smoothstep(0.02, 0.0, seams) * 0.4;
                float3 c = lerp(HAZE, NEON, 0.5 + 0.5 * sin(floor(depth) * 1.7));
                return NIGHT * 0.5 + c * glow * smoothstep(0.0, 0.25, r) * 1.4;
            }

            // ---------------------------------------------------------------- 2 Wax Drift
            float3 waxDrift(float2 uv, float t)
            {
                float field = 0;
                for (int i = 0; i < 7; i++)
                {
                    float2 seed = float2(i, 1.3);
                    float2 c = float2(0.2 + 0.8 * h21(seed) * _Aspect * 0.9, 0.5 + 0.45 * sin(t * (0.12 + 0.08 * h21(seed + 2)) + i * 1.9));
                    c.x += sin(t * 0.07 + i) * 0.08;
                    float r = 0.07 + 0.06 * h21(seed + 5);
                    field += r * r / max(dot(uv - c, uv - c), 1e-4);
                }
                float wax = smoothstep(0.9, 1.1, field);
                float rim = smoothstep(0.7, 0.95, field) - wax;
                float3 back = lerp(NIGHT, NEON * 0.25, uv.y);
                float3 waxCol = lerp(SODIUM, ROSE, saturate(uv.y * 1.2));
                return back + waxCol * wax * (0.7 + 0.3 * saturate(field - 1.0)) + LAMP * rim * 0.4;
            }

            // ---------------------------------------------------------------- 3 Petal Storm
            float3 petalStorm(float2 uv, float t)
            {
                float2 p = uv - float2(_Aspect * 0.5, 0.5);
                float3 col = NIGHT * 0.7;
                for (int layer = 0; layer < 4; layer++)
                {
                    float z = frac(t * 0.08 + layer * 0.25);             // each layer flies towards you and loops
                    float scale = lerp(9.0, 1.2, z);
                    float2 q = p * scale + float2(layer * 7.1, layer * 3.3);
                    float2 cell = floor(q), f = frac(q) - 0.5;
                    float2 off = (h22(cell + layer) - 0.5) * 0.6;
                    float spin = t * (0.5 + h21(cell + 4.0)) + h21(cell) * 6.28;
                    float2 d = f - off;
                    float2 rd = float2(d.x * cos(spin) - d.y * sin(spin), d.x * sin(spin) + d.y * cos(spin));
                    float petal = smoothstep(0.22, 0.17, length(rd * float2(1.0, 2.2)) + abs(rd.x) * 0.3);
                    float fade = smoothstep(0.0, 0.2, z) * smoothstep(1.0, 0.8, z);
                    float3 tint = lerp(ROSE, NEON, h21(cell + 11.0) * 0.6);
                    col += tint * petal * fade * step(0.35, h21(cell + 2.0 + layer));
                }
                return col;
            }

            // ---------------------------------------------------------------- 4 Pipe Dream
            float3 pipeDream(float2 uv, float t)
            {
                float cells = 14.0;
                float2 g = uv * cells;
                float2 cell = floor(g), f = frac(g);
                float run = floor(t / 12.0);                                // a fresh maze every 12 s
                float born = h21(cell + run * 13.1) * 10.0;                  // when this cell's pipe appears
                float grow = saturate((frac(t / 12.0) * 12.0 - born) * 2.0);
                float horiz = step(0.5, h21(cell + run * 7.7));
                float along = horiz > 0.5 ? f.x : f.y;
                float across = horiz > 0.5 ? f.y : f.x;
                float pipe = smoothstep(0.16, 0.12, abs(across - 0.5)) * step(along, grow);
                float joint = smoothstep(0.24, 0.2, length(f - 0.5)) * step(0.01, grow);
                float shade = 0.6 + 0.4 * cos((across - 0.5) * 3.1416);     // a round pipe catches the light in the middle
                float3 c = h21(cell + run) > 0.5 ? HAZE : LAMP;
                return NIGHT * 0.6 + c * saturate(pipe + joint) * shade;
            }

            // ---------------------------------------------------------------- 5 RBI Bounce
            // Three letters drawn with rounded strokes: R, B, I.
            float seg(float2 p, float2 a, float2 b) { float2 pa = p - a, ba = b - a; float h = saturate(dot(pa, ba) / dot(ba, ba)); return length(pa - ba * h); }
            float letters(float2 p)
            {
                float d = 1e5;
                // R
                d = min(d, seg(p, float2(-0.9, -0.4), float2(-0.9, 0.4)));
                d = min(d, seg(p, float2(-0.9, 0.4), float2(-0.6, 0.4)));
                d = min(d, abs(length(p - float2(-0.6, 0.2)) - 0.2) + step(p.x, -0.6) * 1.0);
                d = min(d, seg(p, float2(-0.9, 0.0), float2(-0.6, 0.0)));
                d = min(d, seg(p, float2(-0.7, 0.0), float2(-0.45, -0.4)));
                // B
                d = min(d, seg(p, float2(-0.2, -0.4), float2(-0.2, 0.4)));
                d = min(d, seg(p, float2(-0.2, 0.4), float2(0.0, 0.4)));
                d = min(d, seg(p, float2(-0.2, 0.0), float2(0.05, 0.0)));
                d = min(d, seg(p, float2(-0.2, -0.4), float2(0.05, -0.4)));
                d = min(d, abs(length(p - float2(0.0, 0.2)) - 0.2) + step(p.x, 0.0) * 1.0);
                d = min(d, abs(length(p - float2(0.05, -0.2)) - 0.2) + step(p.x, 0.05) * 1.0);
                // I
                d = min(d, seg(p, float2(0.6, -0.4), float2(0.6, 0.4)));
                d = min(d, seg(p, float2(0.45, 0.4), float2(0.75, 0.4)));
                d = min(d, seg(p, float2(0.45, -0.4), float2(0.75, -0.4)));
                return d;
            }
            float tri(float x) { return abs(frac(x) * 2.0 - 1.0); }        // 0..1..0, a bounce between walls
            float3 rbiBounce(float2 uv, float t)
            {
                float2 size = float2(0.36, 0.18);
                float2 room = float2(_Aspect, 1.0) - size;
                float sx = 0.071, sy = 0.053;
                float2 pos = float2(tri(t * sx), tri(t * sy)) * room + size * 0.5;
                // Each wall hit moves to the next colour.
                float hits = floor(t * sx * 2.0) + floor(t * sy * 2.0);
                float k = fmod(hits, 4.0);
                float3 c = k < 1 ? ROSE : k < 2 ? HAZE : k < 3 ? LAMP : NEON;
                float2 p = (uv - pos) / size.y * 1.9;
                float badge = smoothstep(0.06, 0.0, length(max(abs(p) - float2(1.15, 0.6), 0.0)) - 0.12);
                float ink = smoothstep(0.11, 0.07, letters(p));
                float3 col = NIGHT * 0.6;
                col += c * badge * (1.0 - ink) * 0.9;
                col += NIGHT * badge * ink;
                col += c * 0.08 * smoothstep(0.6, 0.0, length(uv - pos));   // its glow on the dark
                return col;
            }

            // ---------------------------------------------------------------- 6 Tower Lights
            float3 towerLights(float2 uv, float t)
            {
                float3 col = lerp(NIGHT * 0.5, float3(0.12, 0.08, 0.14), uv.y);
                float cx = _Aspect * 0.5;
                float inTower = step(abs(uv.x - cx), 0.28) * step(uv.y, 0.92);
                float2 g = float2((uv.x - cx + 0.28) / 0.56 * 8.0, uv.y / 0.92 * 18.0);
                float2 cell = floor(g), f = frac(g);
                float pane = step(0.2, f.x) * step(f.x, 0.8) * step(0.25, f.y) * step(f.y, 0.75);
                float epoch = floor(t / 3.0 + h21(cell) * 9.0);
                float lit = step(0.62, h21(cell + epoch * 0.37));
                float3 win = h21(cell + 5.0) > 0.8 ? HAZE : LAMP;
                float deck = step(0.88, frac(g.y)) * 0.5;                    // the deck-access walkways
                col = lerp(col, float3(0.16, 0.15, 0.16) + deck * 0.06, inTower);
                col += win * pane * lit * inTower * 0.9;
                col += float3(1.0, 0.1, 0.08) * smoothstep(0.012, 0.0, length(uv - float2(cx, 0.95))) * step(0.5, frac(t * 0.42)); // beacon
                // Rain streaks.
                float2 r = float2(uv.x * 60.0, uv.y * 3.0 + t * 4.0);
                float streak = step(0.985, h21(floor(r))) * smoothstep(0.0, 0.5, frac(r.y));
                return col + float3(0.6, 0.7, 0.8) * streak * 0.25;
            }

            // ---------------------------------------------------------------- 7 Night Ribbons
            float3 nightRibbons(float2 uv, float t)
            {
                float3 col = NIGHT * 0.5;
                col += step(0.997, h21(floor(uv * 300.0))) * 0.6 * (0.6 + 0.4 * sin(t * 2.0 + h21(floor(uv * 300.0)) * 30.0));
                for (int i = 0; i < 3; i++)
                {
                    float y = 0.55 + 0.12 * i + 0.08 * sin(uv.x * (1.6 + i * 0.5) + t * (0.15 + i * 0.05)) + 0.05 * fbm(float2(uv.x * 2.0 + t * 0.05, i));
                    float d = uv.y - y;
                    float band = exp(-d * d * 900.0) + exp(-max(d, 0.0) * 18.0) * step(0.0, d) * 0.35 * (0.5 + 0.5 * fbm(float2(uv.x * 9.0, t * 0.2 + i)));
                    col += lerp(HAZE, ROSE, i / 2.0) * band * 0.7;
                }
                return col;
            }

            // ---------------------------------------------------------------- 8 start-up and 9 wallpaper
            float3 startUp(float2 uv, float t)
            {
                float2 p = (uv - float2(_Aspect * 0.5, 0.56)) * 4.0;
                float grow = saturate(t / 1.2);
                float r = roseShape(p / max(grow, 0.05), 5.0, t * 0.3);
                float flower = smoothstep(1.0, 0.92, r) * grow;
                float inner = smoothstep(0.45, 0.38, roseShape(p * 1.8 / max(grow, 0.05), 3.0, -t * 0.5)) * grow;
                float3 col = NIGHT;
                col = lerp(col, ROSE, flower);
                col = lerp(col, NEON, inner * 0.8);
                // Progress bar.
                float prog = saturate(t / max(_BootSeconds - 0.3, 0.5));
                float2 bar = uv - float2(_Aspect * 0.5, 0.2);
                float inBar = step(abs(bar.x), 0.3) * step(abs(bar.y), 0.008);
                float filled = step(bar.x + 0.3, prog * 0.6);
                col = lerp(col, lerp(ROSE * 0.25, HAZE, filled), inBar);
                return col;
            }

            float3 wallpaper(float2 uv, float t)
            {
                float3 col = lerp(NIGHT, float3(0.2, 0.09, 0.15), uv.y);
                float wave = fbm(float2(uv.x * 2.0 + t * 0.02, uv.y * 3.0));
                col += ROSE * smoothstep(0.55, 0.8, wave) * 0.12 + HAZE * smoothstep(0.6, 0.9, 1.0 - wave) * 0.06;
                float2 p = (uv - float2(_Aspect * 0.78, 0.38)) * 5.0;
                col += ROSE * 0.1 * smoothstep(1.0, 0.95, roseShape(p, 5.0, 0.3));   // a faint rose watermark
                return col;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                UNITY_SETUP_INSTANCE_ID(i);
                float mode = UNITY_ACCESS_INSTANCED_PROP(Props, _Mode);
                float boot = UNITY_ACCESS_INSTANCED_PROP(Props, _BootStart);
                float2 uv = float2(i.uv.x * _Aspect, i.uv.y);
                float t = _Time.y;
                float3 c;
                int m = (int)round(mode);
                if (m == 0) c = windowRain(uv, t);
                else if (m == 1) c = neonTunnel(uv, t);
                else if (m == 2) c = waxDrift(uv, t);
                else if (m == 3) c = petalStorm(uv, t);
                else if (m == 4) c = pipeDream(uv, t);
                else if (m == 5) c = rbiBounce(uv, t);
                else if (m == 6) c = towerLights(uv, t);
                else if (m == 7) c = nightRibbons(uv, t);
                else if (m == 8) c = startUp(uv, t - boot);
                else c = wallpaper(uv, t);
                // A touch of scanline so it reads as a screen.
                c *= 0.92 + 0.08 * sin(i.uv.y * 900.0);
                return fixed4(c * _Bright, 1);
            }
            ENDCG
        }
    }
    Fallback "Unlit/Color"
}
