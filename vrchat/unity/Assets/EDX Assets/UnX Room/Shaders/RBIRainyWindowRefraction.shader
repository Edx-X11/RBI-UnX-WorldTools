// RBI UnX Room, by Maddie/Matta (E_DX). MIT licence: see LICENSE.md in the package.
//
// The rainy window for PC: the same rain as "RBI/UnX/Rainy Window", but every drop bends and blurs the real view
// behind the glass (the city, the neon), and the fog blurs it too. Uses a grab pass, so keep it to the main window,
// and give Quest builds the plain Rainy Window (it falls back to it automatically).
Shader "RBI/UnX/Rainy Window (Refraction)"
{
    Properties
    {
        _Tint ("Glass tint", Color) = (0.08, 0.14, 0.16, 0.18)
        _Rain ("Rain (without RBI Atmos)", Range(0, 1)) = 0.7
        [Toggle] _UseAtmos ("Follow RBI Atmos rain", Float) = 1
        _Scale ("Drop size (smaller = bigger drops)", Range(0.3, 3)) = 1
        _Bend ("Bending through drops", Range(0, 0.1)) = 0.035
        _Blur ("Blur in drops and fog", Range(0, 1)) = 0.6
        _Fog ("Fog on the glass", Range(0, 1)) = 0.35
        _FogHeight ("Fog height (0..1 up the pane)", Range(0, 1)) = 0.3
        _Glow ("City glow in the drops", Color) = (0.88, 0.25, 0.56, 1)
        _Glow2 ("Second city glow", Color) = (0.95, 0.6, 0.23, 1)
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "IgnoreProjector"="True" "VRCFallback"="Transparent" }
        GrabPass { "_RBIRainGrab" }
        Pass
        {
            ZWrite Off
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fog
            #pragma multi_compile_instancing
            #include "UnityCG.cginc"
            #include "RBIRainGlass.cginc"
            UNITY_DECLARE_SCREENSPACE_TEXTURE(_RBIRainGrab);
            float4 _RBIRainGrab_TexelSize;
            float4 _Tint, _Glow, _Glow2;
            float _Rain, _UseAtmos, _Scale, _Bend, _Blur, _Fog, _FogHeight;
            struct appdata { float4 vertex : POSITION; float3 normal : NORMAL; float2 uv : TEXCOORD0; UNITY_VERTEX_INPUT_INSTANCE_ID };
            struct v2f { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; float3 wp : TEXCOORD1; float3 wn : TEXCOORD2; float4 grab : TEXCOORD3; UNITY_FOG_COORDS(4) UNITY_VERTEX_OUTPUT_STEREO };
            v2f vert(appdata v)
            {
                v2f o;
                UNITY_SETUP_INSTANCE_ID(v);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                o.wp = mul(unity_ObjectToWorld, v.vertex).xyz;
                o.wn = UnityObjectToWorldNormal(v.normal);
                o.grab = ComputeGrabScreenPos(o.pos);
                UNITY_TRANSFER_FOG(o, o.pos);
                return o;
            }
            float3 behind(float2 suv, float blur)
            {
                float3 c = 0;
                float2 px = _RBIRainGrab_TexelSize.xy * blur * 6.0;
                [unroll] for (int k = 0; k < 6; k++)
                {
                    float a = k * 1.0472;
                    c += UNITY_SAMPLE_SCREENSPACE_TEXTURE(_RBIRainGrab, suv + float2(cos(a), sin(a)) * px).rgb;
                }
                return c / 6.0;
            }
            fixed4 frag(v2f i) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
                float rain = _UseAtmos > 0.5 ? max(_Udon_RBIRain, _Udon_RBIWetness * 0.4) : _Rain;
                float2 uv = float2(dot(i.wp, normalize(cross(float3(0, 1, 0), i.wn) + 1e-5)), i.wp.y);
                float3 r = rg_rain(uv, _Time.y, rain, _Scale);
                float fog = _Fog * smoothstep(_FogHeight, 0.0, frac(i.uv.y)) * (0.4 + 0.6 * unx_noise(uv * 3.0));
                float2 suv = i.grab.xy / i.grab.w + r.xy * _Bend;
                float blur = saturate(r.z * _Blur + fog * 1.5);
                float3 view = behind(suv, blur * 1.5 + 0.2);
                float3 v = normalize(_WorldSpaceCameraPos - i.wp);
                float3 n = normalize(i.wn + float3(r.x, r.y, 0) * 0.6);
                float3 refl = unx_probe(reflect(-v, n), 0.1);
                float3 col = lerp(view, view * _Tint.rgb * 4.0, _Tint.a);
                col += refl * (0.08 + r.z * 0.2);
                col += lerp(_Glow.rgb, _Glow2.rgb, unx_noise(uv * 0.7)) * r.z * 0.08;
                col = lerp(col, float3(0.75, 0.78, 0.8) * (ShadeSH9(float4(0, 1, 0, 1)) + 0.2), fog * 0.6 * (1.0 - r.z));
                fixed4 o = fixed4(col, 1);
                UNITY_APPLY_FOG(i.fogCoord, o);
                return o;
            }
            ENDCG
        }
    }
    FallBack "RBI/UnX/Rainy Window"
}
