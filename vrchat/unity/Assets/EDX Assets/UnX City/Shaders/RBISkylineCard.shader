// RBI UnX City, by Maddie/Matta (E_DX). MIT licence: see LICENSE.md in the package.
// A 2.5D cut-out of distant buildings: a flat card whose alpha is the skyline, with windows drawn in by the shader,
// a few crisp lit strips (stairwells, a hotel sign line) and the night haze laid over it by how far back the layer
// is. Stack three or four at different depths and the city has depth for the cost of a few quads.
Shader "RBI/UnX/Skyline Card"
{
    Properties
    {
        _MainTex ("Skyline (alpha = buildings)", 2D) = "white" {}
        _Cutoff ("Cut-off", Range(0, 1)) = 0.5
        _Body ("Building colour", Color) = (0.06, 0.04, 0.055, 1)
        _Haze ("Haze colour", Color) = (0.247, 0.651, 0.627, 1)
        _Depth ("Layer depth (0 near, 1 far)", Range(0, 1)) = 0.3
        [Header(Windows)]
        _Grid ("Windows across, floors up", Vector) = (90, 30, 0, 0)
        _Lit ("Share lit", Range(0, 1)) = 0.28
        [HDR] _Warm ("Window colour", Color) = (1.9, 1.5, 0.75, 1)
        [HDR] _Cool ("Second window colour", Color) = (0.7, 1.4, 1.5, 1)
        _Change ("Windows switching (per minute)", Range(0, 4)) = 0.5
        [Header(Lit strips)]
        [HDR] _Strip ("Strip colour", Color) = (3.4, 0.9, 2.1, 1)
        _Strips ("Strips", Range(0, 1)) = 0.35
        _Seed ("Seed", Float) = 1
    }
    SubShader
    {
        Tags { "Queue"="AlphaTest" "RenderType"="TransparentCutout" "IgnoreProjector"="True" "VRCFallback"="UnlitCutout" }
        Cull Off
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fog
            #pragma multi_compile_instancing
            #include "UnityCG.cginc"
            #include "RBICity.cginc"
            sampler2D _MainTex; float4 _MainTex_ST;
            float4 _Body, _Haze, _Grid, _Warm, _Cool, _Strip;
            float _Cutoff, _Depth, _Lit, _Change, _Strips, _Seed;
            struct appdata { float4 vertex : POSITION; float2 uv : TEXCOORD0; UNITY_VERTEX_INPUT_INSTANCE_ID };
            struct v2f { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; UNITY_FOG_COORDS(1) UNITY_VERTEX_OUTPUT_STEREO };
            v2f vert(appdata v)
            {
                v2f o;
                UNITY_SETUP_INSTANCE_ID(v);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = TRANSFORM_TEX(v.uv, _MainTex);
                UNITY_TRANSFER_FOG(o, o.pos);
                return o;
            }
            fixed4 frag(v2f i) : SV_Target
            {
                fixed4 m = tex2D(_MainTex, i.uv);
                clip(m.a - _Cutoff);
                float3 col = _Body.rgb;
                // Windows: a grid of panes, some lit, a few switching on and off over the evening.
                float2 g = i.uv * _Grid.xy;
                float2 cell = floor(g), f = frac(g);
                float pane = step(0.22, f.x) * step(f.x, 0.78) * step(0.25, f.y) * step(f.y, 0.75);
                float epoch = floor(_Time.y * _Change / 60.0 + city_hash(cell + _Seed) * 7.0);
                float lit = step(city_hash(cell * 1.37 + _Seed + epoch * 0.013), _Lit);
                float3 win = lerp(_Warm.rgb, _Cool.rgb, step(0.8, city_hash(cell + 9.1 + _Seed)));
                // Only inside the building, and not right at its edge.
                float inside = saturate((m.a - _Cutoff) * 8.0);
                col += win * pane * lit * inside * (0.7 + 0.3 * city_hash(cell + 2.2));
                // Lit strips: a few buildings carry a sharp neon line along one floor.
                float column = floor(i.uv.x * _Grid.x / 6.0);
                float hasStrip = step(1.0 - _Strips, city_hash(float2(column, _Seed)));
                float stripY = city_hash(float2(column, _Seed + 4.0)) * 0.6 + 0.1;
                float strip = hasStrip * step(abs(i.uv.y - stripY), 0.5 / _Grid.y * 0.35) * inside;
                col = lerp(col, _Strip.rgb, strip);
                // Night haze over the far layers (and more of it in RBI Atmos fog). Lit things keep a little punch.
                float h = city_haze(_Depth, _Udon_RBIFog);
                col = lerp(col, _Haze.rgb * 0.35, h * 0.85) + (win * pane * lit + _Strip.rgb * strip) * h * 0.15;
                fixed4 c = fixed4(col, 1);
                UNITY_APPLY_FOG(i.fogCoord, c);
                return c;
            }
            ENDCG
        }
    }
    Fallback "Unlit/Transparent Cutout"
}
