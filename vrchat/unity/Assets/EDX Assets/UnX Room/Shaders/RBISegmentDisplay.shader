// RBI UnX Room, by Maddie/Matta (E_DX). MIT licence: see LICENSE.md in the package.
//
// A 7-segment clock face, drawn by the shader (no font, no textures): up to 8 digits with a blinking colon, as a
// glowing LED (Rose, Haze, red) or a grey-green LCD with faint "ghost" segments and a backlight. RBI Segment Clock
// sets the digits (_Digits0 = digits 1-4, _Digits1 = 5-8, each a segment code from RoomRules.Segments).
Shader "RBI/UnX/Segment Display"
{
    Properties
    {
        [Toggle] _LCD ("LCD (off: LED)", Float) = 0
        [HDR] _On ("Lit segments", Color) = (2.6, 1.2, 1.4, 1)
        _Off ("Unlit segments", Color) = (0.12, 0.05, 0.08, 1)
        _Back ("Background", Color) = (0.03, 0.015, 0.02, 1)
        [IntRange] _Count ("Digits", Range(1, 8)) = 4
        _Slant ("Slant", Range(0, 0.3)) = 0.1
        _Thickness ("Segment thickness", Range(0.05, 0.25)) = 0.13
        _Digits0 ("Digits 1-4 (set by script)", Vector) = (6, 91, 79, 102)
        _Digits1 ("Digits 5-8 (set by script)", Vector) = (0, 0, 0, 0)
        _Colon ("Colon after digit (0 = none)", Float) = 2
        _ColonOn ("Colon lit", Range(0, 1)) = 1
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" "VRCFallback"="Unlit" }
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing
            #include "UnityCG.cginc"
            float4 _On, _Off, _Back, _Digits0, _Digits1;
            float _LCD, _Count, _Slant, _Thickness, _Colon, _ColonOn;
            struct appdata { float4 vertex : POSITION; float2 uv : TEXCOORD0; UNITY_VERTEX_INPUT_INSTANCE_ID };
            struct v2f { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; UNITY_VERTEX_OUTPUT_STEREO };
            v2f vert(appdata v)
            {
                v2f o;
                UNITY_SETUP_INSTANCE_ID(v);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                return o;
            }
            // Distance to a horizontal or vertical segment as a hexagon-ish bar, positive inside.
            float seg(float2 p, float2 a, float2 b, float w)
            {
                float2 pa = p - a, ba = b - a;
                float h = saturate(dot(pa, ba) / dot(ba, ba));
                return w - length(pa - ba * h);
            }
            float bit(float code, float n) { return fmod(floor(code / exp2(n)), 2.0); }
            // Returns (lit amount, unlit amount) for one digit cell in 0..1 space.
            float2 digit(float2 p, float code)
            {
                p.x += (p.y - 0.5) * _Slant;
                float w = _Thickness * 0.5;
                float2 A = float2(0.2, 0.9), B = float2(0.8, 0.9), C = float2(0.8, 0.5), D = float2(0.8, 0.1);
                float2 E = float2(0.2, 0.1), F = float2(0.2, 0.5);
                float g = 0.06;
                float s[7];
                s[0] = seg(p, A + float2(g, 0), B - float2(g, 0), w);
                s[1] = seg(p, B - float2(0, g), C + float2(0, g), w);
                s[2] = seg(p, C - float2(0, g), D + float2(0, g), w);
                s[3] = seg(p, E + float2(g, 0), D - float2(g, 0), w);
                s[4] = seg(p, F - float2(0, g), E + float2(0, g), w);
                s[5] = seg(p, A - float2(0, g), F + float2(0, g), w);
                s[6] = seg(p, F + float2(g, 0), C - float2(g, 0), w);
                float lit = 0, all_ = 0;
                [unroll] for (int k = 0; k < 7; k++)
                {
                    float m = smoothstep(0.0, 0.01, s[k]);
                    all_ = max(all_, m);
                    lit = max(lit, m * bit(code, k));
                }
                return float2(lit, all_);
            }
            fixed4 frag(v2f i) : SV_Target
            {
                float n = max(_Count, 1);
                float x = i.uv.x * n;
                float cell = floor(x);
                float2 p = float2(frac(x), i.uv.y);
                float code = 0;
                if (cell < 4) code = cell < 1 ? _Digits0.x : cell < 2 ? _Digits0.y : cell < 3 ? _Digits0.z : _Digits0.w;
                else code = cell < 5 ? _Digits1.x : cell < 6 ? _Digits1.y : cell < 7 ? _Digits1.z : _Digits1.w;
                float2 d = digit(float2(p.x * 1.15 - 0.075, p.y * 1.1 - 0.05), code);
                // The colon between digits.
                float colon = 0;
                if (_Colon > 0 && abs(x - _Colon) < 0.12)
                {
                    float2 q = float2((x - _Colon) * 4.0, i.uv.y);
                    colon = (step(length(q - float2(0, 0.32)), 0.11) + step(length(q - float2(0, 0.68)), 0.11)) * _ColonOn;
                }
                float lit = max(d.x, colon);
                float3 col = _Back.rgb;
                if (_LCD > 0.5)
                {
                    // LCD: a backlit grey-green panel with dark segments and faint ghosts of the unlit ones.
                    col = _Back.rgb + 0.02;
                    col = lerp(col, _Off.rgb, d.y * 0.25);
                    col = lerp(col, _On.rgb, lit);
                }
                else
                {
                    col = lerp(col, _Off.rgb, d.y);
                    col = lerp(col, _On.rgb, lit);
                    col += _On.rgb * 0.08 * lit;
                }
                return fixed4(col, 1);
            }
            ENDCG
        }
    }
}
