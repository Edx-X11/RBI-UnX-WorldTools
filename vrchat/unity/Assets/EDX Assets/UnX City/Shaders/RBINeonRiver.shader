// RBI UnX City, by Maddie/Matta (E_DX). MIT licence: see LICENSE.md in the package.
// A river at night that reflects the city's neon without reflection probes, mirrors or a second camera: each light
// you list paints a long broken streak down the water towards you, the way lights do on a real rippled river.
// Rain from RBI Atmos roughens it and adds rings. One pass, no grab pass: fine on Quest.
Shader "RBI/UnX/Neon River"
{
    Properties
    {
        _Deep ("Water colour", Color) = (0.035, 0.02, 0.03, 1)
        _Sky ("Sky glow on the water", Color) = (0.12, 0.2, 0.22, 1)
        _Ripple ("Ripples", Range(0, 1)) = 0.45
        _Flow ("Flow speed (m/s)", Float) = 0.6
        _FlowDir ("Flow direction (x, z)", Vector) = (1, 0, 0, 0)
        _Width ("Streak width (m at 10 m away)", Float) = 0.6
        _Length ("Streak length", Range(0.2, 3)) = 1.6
        [Header(Lights to reflect (world x y z, w brightness))]
        _L0 ("Light 1", Vector) = (0, 6, 40, 1)
        [HDR] _C0 ("Colour 1", Color) = (3.5, 0.9, 2.1, 1)
        _L1 ("Light 2", Vector) = (-12, 9, 60, 1)
        [HDR] _C1 ("Colour 2", Color) = (0.9, 2.6, 2.4, 1)
        _L2 ("Light 3", Vector) = (14, 5, 35, 1)
        [HDR] _C2 ("Colour 3", Color) = (3.2, 1.6, 0.6, 1)
        _L3 ("Light 4", Vector) = (25, 12, 80, 0)
        [HDR] _C3 ("Colour 4", Color) = (3.0, 2.2, 1.0, 1)
        _L4 ("Light 5", Vector) = (-30, 7, 70, 0)
        [HDR] _C4 ("Colour 5", Color) = (2.6, 1.3, 1.6, 1)
        _L5 ("Light 6", Vector) = (5, 20, 120, 0)
        [HDR] _C5 ("Colour 6", Color) = (2.0, 0.3, 0.3, 1)
    }
    SubShader
    {
        Tags { "Queue"="Geometry" "RenderType"="Opaque" "VRCFallback"="Unlit" }
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fog
            #pragma multi_compile_instancing
            #include "UnityCG.cginc"
            #include "RBICity.cginc"
            float4 _Deep, _Sky, _FlowDir;
            float _Ripple, _Flow, _Width, _Length;
            float4 _L0, _L1, _L2, _L3, _L4, _L5, _C0, _C1, _C2, _C3, _C4, _C5;
            struct appdata { float4 vertex : POSITION; UNITY_VERTEX_INPUT_INSTANCE_ID };
            struct v2f { float4 pos : SV_POSITION; float3 wp : TEXCOORD0; UNITY_FOG_COORDS(1) UNITY_VERTEX_OUTPUT_STEREO };
            v2f vert(appdata v)
            {
                v2f o;
                UNITY_SETUP_INSTANCE_ID(v);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
                o.pos = UnityObjectToClipPos(v.vertex);
                o.wp = mul(unity_ObjectToWorld, v.vertex).xyz;
                UNITY_TRANSFER_FOG(o, o.pos);
                return o;
            }

            // One light's streak at this point of the water.
            float3 streak(float3 wp, float3 cam, float rough, float4 L, float4 C, float breakup)
            {
                if (L.w <= 0) return 0;
                float2 toP = wp.xz - cam.xz, toL = L.xz - cam.xz;
                float dl = length(toL), dp = length(toP);
                float2 dirL = toL / max(dl, 0.001);
                // Sideways distance of this point from the line between you and the light, along the water.
                float side = abs(toP.x * dirL.y - toP.y * dirL.x);
                float width = _Width * (dp / 10.0) * (1.0 + rough * 1.5);
                float across = exp(-side * side / max(width * width, 1e-4));
                // Along the line: brightest under the light, stretching towards you.
                float along = dot(toP, dirL);
                float behind = (dl - along) / max(dl * 0.35 * _Length, 0.5);   // 0 under the light, 1 well in front
                float reach = along < dl ? saturate(1.0 - behind) : saturate(1.0 - (along - dl) / 2.0);
                float height = saturate(L.y / 4.0);                                // taller lights throw longer streaks
                return C.rgb * L.w * across * pow(reach, lerp(3.0, 1.0, height)) * breakup;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                float3 cam = _WorldSpaceCameraPos;
                float rain = saturate(_Udon_RBIRain);
                float rough = saturate(_Ripple + rain * 0.4 + _Udon_RBIWind * 0.2);
                float2 dir = normalize(_FlowDir.xz + 1e-4);
                float2 p = i.wp.xz + dir * _Time.y * _Flow;
                // Ripples break the streaks into the dashes you see on real water.
                float n = city_noise(float2(dot(p, dir) * 1.3, dot(p, float2(-dir.y, dir.x)) * 9.0));
                n = n * 0.6 + city_noise(p * 3.7 + 11.0) * 0.4;
                float breakup = smoothstep(0.35 - rough * 0.2, 0.75, n);
                float3 col = _Deep.rgb;
                col += streak(i.wp, cam, rough, _L0, _C0, breakup);
                col += streak(i.wp, cam, rough, _L1, _C1, breakup);
                col += streak(i.wp, cam, rough, _L2, _C2, breakup);
                col += streak(i.wp, cam, rough, _L3, _C3, breakup);
                col += streak(i.wp, cam, rough, _L4, _C4, breakup);
                col += streak(i.wp, cam, rough, _L5, _C5, breakup);
                // The sky's glow, stronger at a grazing angle (Fresnel).
                float3 v = normalize(cam - i.wp);
                float fres = pow(1.0 - saturate(v.y), 4.0);
                col += _Sky.rgb * fres * (0.6 + 0.4 * n);
                // Rain rings.
                if (rain > 0.01)
                {
                    float2 cell = floor(i.wp.xz * 2.0), f = frac(i.wp.xz * 2.0) - 0.5;
                    float t = frac(_Time.y * 0.9 + city_hash(cell));
                    float ring = abs(length(f) - t * 0.45);
                    col += _Sky.rgb * rain * (1.0 - t) * saturate(1.0 - ring * 40.0) * step(0.4, city_hash(cell + 3.1));
                }
                fixed4 c = fixed4(col, 1);
                UNITY_APPLY_FOG(i.fogCoord, c);
                return c;
            }
            ENDCG
        }
    }
    Fallback "Unlit/Color"
}
