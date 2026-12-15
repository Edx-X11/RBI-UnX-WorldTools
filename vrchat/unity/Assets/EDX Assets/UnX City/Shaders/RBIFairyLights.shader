// RBI UnX City, by Maddie/Matta (E_DX). MIT licence: see LICENSE.md in the package.
// Fairy light bulbs strung along a cable: each bulb is a soft round glow that always faces you, twinkling on its own
// phase (the editor's Cable tool bakes the phase into the mesh). Additive, so a whole string costs one draw.
Shader "RBI/UnX/Fairy Lights"
{
    Properties
    {
        _Size ("Bulb glow size (m)", Float) = 0.12
        _Strength ("Brightness", Range(0, 4)) = 1.4
        _Twinkle ("Twinkle", Range(0, 1)) = 0.45
        _Speed ("Twinkle speed", Range(0, 3)) = 1
    }
    SubShader
    {
        Tags { "Queue"="Transparent+10" "RenderType"="Transparent" "IgnoreProjector"="True" "VRCFallback"="Hidden" }
        Blend One One ZWrite Off Cull Off
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing
            #include "UnityCG.cginc"
            #include "RBICity.cginc"
            float _Size, _Strength, _Twinkle, _Speed;
            // Each bulb is four vertices at its centre; uv is the corner (-1..1) and uv2.x the bulb's twinkle phase.
            struct appdata { float4 vertex : POSITION; float4 color : COLOR; float2 uv : TEXCOORD0; float2 uv2 : TEXCOORD1; UNITY_VERTEX_INPUT_INSTANCE_ID };
            struct v2f { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; float4 color : COLOR; UNITY_VERTEX_OUTPUT_STEREO };
            v2f vert(appdata v)
            {
                v2f o;
                UNITY_SETUP_INSTANCE_ID(v);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
                float4 view = mul(UNITY_MATRIX_V, mul(unity_ObjectToWorld, float4(v.vertex.xyz, 1)));
                view.xy += v.uv * _Size;   // face the camera
                o.pos = mul(UNITY_MATRIX_P, view);
                o.uv = v.uv;
                float tw = city_twinkle(v.uv2.x, _Time.y * _Speed, _Twinkle);
                o.color = float4(v.color.rgb * tw * _Strength, 1);
                return o;
            }
            fixed4 frag(v2f i) : SV_Target
            {
                float r = length(i.uv);
                float core = saturate(1.0 - r * 3.0);
                float halo = pow(saturate(1.0 - r), 3.0) * 0.6;
                return fixed4(i.color.rgb * (core * 2.0 + halo), 1);
            }
            ENDCG
        }
    }
}
