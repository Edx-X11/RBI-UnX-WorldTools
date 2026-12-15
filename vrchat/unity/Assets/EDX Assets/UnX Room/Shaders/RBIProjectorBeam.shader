// RBI UnX Room, by Maddie/Matta (E_DX). MIT licence: see LICENSE.md in the package.
// The projector's beam through a dark room: a soft cone of light from the lens to the wall, coloured by what's
// on screen (RBI Screen Glow) and flickering with it, with dust drifting through. Additive; fades out up close.
Shader "RBI/UnX/Projector Beam"
{
    Properties
    {
        _Strength ("Strength", Range(0, 2)) = 0.35
        _Fallback ("Colour without Screen Glow", Color) = (0.7, 0.75, 0.9, 1)
        _Dust ("Dust", Range(0, 1)) = 0.5
        _Near ("Fade up close (m)", Float) = 0.6
    }
    SubShader
    {
        Tags { "Queue"="Transparent+5" "RenderType"="Transparent" "IgnoreProjector"="True" "VRCFallback"="Hidden" }
        Blend One One ZWrite Off Cull Off
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing
            #include "UnityCG.cginc"
            #include "RBIUnX.cginc"
            float4 _Fallback;
            float _Strength, _Dust, _Near;
            struct appdata { float4 vertex : POSITION; float3 normal : NORMAL; float2 uv : TEXCOORD0; UNITY_VERTEX_INPUT_INSTANCE_ID };
            struct v2f { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; float3 wp : TEXCOORD1; float3 wn : TEXCOORD2; UNITY_VERTEX_OUTPUT_STEREO };
            v2f vert(appdata v)
            {
                v2f o;
                UNITY_SETUP_INSTANCE_ID(v);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                o.wp = mul(unity_ObjectToWorld, v.vertex).xyz;
                o.wn = UnityObjectToWorldNormal(v.normal);
                return o;
            }
            fixed4 frag(v2f i) : SV_Target
            {
                float3 c = _Udon_RBIScreenGlow.a > 0 ? _Udon_RBIScreenGlow.rgb : _Fallback.rgb;
                float3 v = normalize(_WorldSpaceCameraPos - i.wp);
                float side = pow(saturate(abs(dot(v, normalize(i.wn)))), 1.5);   // softer at the cone's edges
                float along = i.uv.y;                                              // 0 at the lens, 1 at the wall
                float dust = step(0.985, unx_hash(floor(i.wp.xy * 70.0 + float2(0, _Time.y * 0.5)) + floor(i.wp.z * 70.0))) * _Dust * 3.0;
                float near = saturate(distance(_WorldSpaceCameraPos, i.wp) / max(_Near, 0.01));
                float a = side * (1.0 - along * 0.6) * near * _Strength;
                return fixed4(c * a * (1.0 + dust), 1);
            }
            ENDCG
        }
    }
}
