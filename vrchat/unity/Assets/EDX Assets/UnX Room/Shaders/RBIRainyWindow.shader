// RBI UnX Room, by Maddie/Matta (E_DX). MIT licence: see LICENSE.md in the package.
//
// The long rainy window (Quest-friendly): a tinted pane with beads that gather, drops that hang then run, trails,
// and fog creeping up from the sill. Each drop lights up with the room's reflection probe and smears the light
// behind, so neon and sodium streetlights bleed through in soft colour. Rain amount follows RBI Atmos, or the slider.
// For bending the actual view behind the glass on PC, use "RBI/UnX/Rainy Window (Refraction)".
Shader "RBI/UnX/Rainy Window"
{
    Properties
    {
        _Tint ("Glass tint", Color) = (0.08, 0.14, 0.16, 0.18)
        _Rain ("Rain (without RBI Atmos)", Range(0, 1)) = 0.7
        [Toggle] _UseAtmos ("Follow RBI Atmos rain", Float) = 1
        _Scale ("Drop size (smaller = bigger drops)", Range(0.3, 3)) = 1
        _Fog ("Fog on the glass", Range(0, 1)) = 0.35
        _FogHeight ("Fog height (0..1 up the pane)", Range(0, 1)) = 0.3
        _Glow ("City glow in the drops", Color) = (0.88, 0.25, 0.56, 1)
        _Glow2 ("Second city glow", Color) = (0.95, 0.6, 0.23, 1)
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "IgnoreProjector"="True" "VRCFallback"="Transparent" }
        Blend SrcAlpha OneMinusSrcAlpha
        ZWrite Off
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fog
            #pragma multi_compile_instancing
            #include "UnityCG.cginc"
            #include "RBIRainGlass.cginc"
            float4 _Tint, _Glow, _Glow2;
            float _Rain, _UseAtmos, _Scale, _Fog, _FogHeight;
            struct appdata { float4 vertex : POSITION; float3 normal : NORMAL; float2 uv : TEXCOORD0; UNITY_VERTEX_INPUT_INSTANCE_ID };
            struct v2f { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; float3 wp : TEXCOORD1; float3 wn : TEXCOORD2; UNITY_FOG_COORDS(3) UNITY_VERTEX_OUTPUT_STEREO };
            v2f vert(appdata v)
            {
                v2f o;
                UNITY_SETUP_INSTANCE_ID(v);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                o.wp = mul(unity_ObjectToWorld, v.vertex).xyz;
                o.wn = UnityObjectToWorldNormal(v.normal);
                UNITY_TRANSFER_FOG(o, o.pos);
                return o;
            }
            fixed4 frag(v2f i) : SV_Target
            {
                float rain = _UseAtmos > 0.5 ? max(_Udon_RBIRain, _Udon_RBIWetness * 0.4) : _Rain;
                // Pane size from the world (so drops stay the same size on a long window).
                float2 uv = float2(dot(i.wp, normalize(cross(float3(0, 1, 0), i.wn) + 1e-5)), i.wp.y);
                float3 r = rg_rain(uv, _Time.y, rain, _Scale);
                float3 v = normalize(_WorldSpaceCameraPos - i.wp);
                float3 n = normalize(i.wn + float3(r.x, r.y, 0) * 0.6);
                float3 refl = unx_probe(reflect(-v, n), 0.1);
                // What a drop shows: a lens of the city's lights behind (blurred), brighter at its edge.
                float glowMix = unx_noise(uv * 0.7 + _Time.y * 0.02);
                float3 city = lerp(_Glow.rgb, _Glow2.rgb, glowMix) * 0.35;
                float fog = _Fog * smoothstep(_FogHeight, 0.0, frac(i.uv.y)) * (0.4 + 0.6 * unx_noise(uv * 3.0));
                float4 c = _Tint;
                c.rgb += refl * 0.25 * (1.0 - fog);
                c.rgb = lerp(c.rgb, city + refl * 0.6, r.z);
                c.a = saturate(c.a + r.z * 0.55 + fog * 0.5);
                c.rgb = lerp(c.rgb, float3(0.75, 0.78, 0.8) * (ShadeSH9(float4(0, 1, 0, 1)) + 0.2), fog * (1.0 - r.z));
                UNITY_APPLY_FOG(i.fogCoord, c);
                return c;
            }
            ENDCG
        }
    }
}
