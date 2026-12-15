// RBI UnX City, by Maddie/Matta (E_DX). MIT licence: see LICENSE.md in the package.
// Plain bright glow for neon tubes, shop-sign letters, the tower beacon and the tank lights. _Glow is the dimmer
// that RBI Sign Flicker and RBI Beacon drive; an optional mask texture cuts the shape (letters, a logo you made).
Shader "RBI/UnX/City Glow"
{
    Properties
    {
        [HDR] _Color ("Glow colour", Color) = (3.5, 0.9, 2.1, 1)
        _MainTex ("Mask (optional, alpha cuts)", 2D) = "white" {}
        _Cutoff ("Mask cut-off", Range(0, 1)) = 0.5
        _Glow ("Brightness (scripts drive this)", Range(0, 1)) = 1
        _Off ("Colour when off", Color) = (0.08, 0.05, 0.07, 1)
    }
    SubShader
    {
        Tags { "Queue"="AlphaTest" "RenderType"="TransparentCutout" "VRCFallback"="Unlit" }
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fog
            #pragma multi_compile_instancing
            #include "UnityCG.cginc"
            sampler2D _MainTex; float4 _MainTex_ST;
            float4 _Color, _Off;
            float _Cutoff;
            UNITY_INSTANCING_BUFFER_START(Props)
                UNITY_DEFINE_INSTANCED_PROP(float, _Glow)
            UNITY_INSTANCING_BUFFER_END(Props)
            struct appdata { float4 vertex : POSITION; float2 uv : TEXCOORD0; UNITY_VERTEX_INPUT_INSTANCE_ID };
            struct v2f { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; UNITY_FOG_COORDS(1) UNITY_VERTEX_INPUT_INSTANCE_ID UNITY_VERTEX_OUTPUT_STEREO };
            v2f vert(appdata v)
            {
                v2f o;
                UNITY_SETUP_INSTANCE_ID(v);
                UNITY_TRANSFER_INSTANCE_ID(v, o);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = TRANSFORM_TEX(v.uv, _MainTex);
                UNITY_TRANSFER_FOG(o, o.pos);
                return o;
            }
            fixed4 frag(v2f i) : SV_Target
            {
                UNITY_SETUP_INSTANCE_ID(i);
                fixed4 m = tex2D(_MainTex, i.uv);
                clip(m.a - _Cutoff);
                float g = UNITY_ACCESS_INSTANCED_PROP(Props, _Glow);
                fixed4 c = fixed4(lerp(_Off.rgb, _Color.rgb * m.rgb, g), 1);
                UNITY_APPLY_FOG(i.fogCoord, c);
                return c;
            }
            ENDCG
        }
    }
    Fallback "Unlit/Color"
}
