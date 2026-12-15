// RBI Harborlight Loft, by Maddie/Matta (E_DX). MIT licence: see LICENSE.md in the package.
// The lighthouse beam: a soft additive cone that's brightest at the lamp and fades to nothing along its length and
// towards its edges, so it reads as light in the sea mist. Fog fades it too. Unlit, no textures, Quest-friendly.
Shader "RBI/Harborlight/Light Beam"
{
    Properties
    {
        [HDR] _Color ("Beam colour", Color) = (1.4, 1.2, 0.85, 1)
        _Length ("Fade length (metres)", Float) = 60
        _Edge ("Edge softness", Range(0.05, 1)) = 0.6
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "IgnoreProjector"="True" "VRCFallback"="Hidden" }
        Blend One One
        ZWrite Off
        Cull Off
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fog
            #pragma multi_compile_instancing
            #include "UnityCG.cginc"
            float4 _Color; float _Length; float _Edge;
            struct appdata { float4 vertex : POSITION; float3 normal : NORMAL; float2 uv : TEXCOORD0; UNITY_VERTEX_INPUT_INSTANCE_ID };
            struct v2f { float4 pos : SV_POSITION; float along : TEXCOORD0; float facing : TEXCOORD1; UNITY_FOG_COORDS(2) UNITY_VERTEX_OUTPUT_STEREO };
            v2f vert(appdata v)
            {
                v2f o;
                UNITY_SETUP_INSTANCE_ID(v);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
                o.pos = UnityObjectToClipPos(v.vertex);
                // The cone runs along local +z from the lamp; its distance from the lamp sets the fade.
                o.along = length(mul((float3x3)unity_ObjectToWorld, float3(0, 0, v.vertex.z)));
                float3 n = normalize(UnityObjectToWorldNormal(v.normal));
                float3 view = normalize(UnityWorldSpaceViewDir(mul(unity_ObjectToWorld, v.vertex).xyz));
                o.facing = abs(dot(n, view));
                UNITY_TRANSFER_FOG(o, o.pos);
                return o;
            }
            fixed4 frag(v2f i) : SV_Target
            {
                float fade = saturate(1 - i.along / max(_Length, 0.01));
                fade *= fade;
                float edge = smoothstep(0, _Edge, i.facing);
                fixed4 c = fixed4(_Color.rgb * fade * edge, 1);
                UNITY_APPLY_FOG_COLOR(i.fogCoord, c, fixed4(0, 0, 0, 0));
                return c;
            }
            ENDCG
        }
    }
    Fallback Off
}
