// RBI UnX Room, by Maddie/Matta (E_DX). MIT licence: see LICENSE.md in the package.
// A translucent holographic glass for world-space UI (the VideoRBI controls by the bed, menus, boards): a Rose to
// Haze tint, faint scanlines that drift, a glowing edge, and a soft flicker. Put it on UI Images (backgrounds and
// buttons); text stays crisp on top. Works with UI masks.
Shader "RBI/UnX/Holo Panel"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite", 2D) = "white" {}
        _Color ("Tint", Color) = (1, 1, 1, 1)
        _Top ("Top colour", Color) = (0.906, 0.639, 0.678, 0.35)
        _Bottom ("Bottom colour", Color) = (0.25, 0.65, 0.63, 0.35)
        [HDR] _Edge ("Edge glow", Color) = (1.6, 1.0, 1.1, 1)
        _EdgeWidth ("Edge width", Range(0.001, 0.1)) = 0.02
        _Lines ("Scanlines", Float) = 120
        _Flicker ("Flicker", Range(0, 1)) = 0.05
        [HideInInspector] _StencilComp ("Stencil Comparison", Float) = 8
        [HideInInspector] _Stencil ("Stencil ID", Float) = 0
        [HideInInspector] _StencilOp ("Stencil Operation", Float) = 0
        [HideInInspector] _StencilWriteMask ("Stencil Write Mask", Float) = 255
        [HideInInspector] _StencilReadMask ("Stencil Read Mask", Float) = 255
        [HideInInspector] _ColorMask ("Color Mask", Float) = 15
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "IgnoreProjector"="True" "PreviewType"="Plane" "CanUseSpriteAtlas"="True" "VRCFallback"="Unlit" }
        Stencil { Ref [_Stencil] Comp [_StencilComp] Pass [_StencilOp] ReadMask [_StencilReadMask] WriteMask [_StencilWriteMask] }
        Cull Off Lighting Off ZWrite Off ZTest [unity_GUIZTestMode]
        Blend SrcAlpha OneMinusSrcAlpha
        ColorMask [_ColorMask]
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            #include "UnityUI.cginc"
            sampler2D _MainTex;
            float4 _Color, _Top, _Bottom, _Edge, _ClipRect;
            float _EdgeWidth, _Lines, _Flicker;
            struct appdata { float4 vertex : POSITION; float4 color : COLOR; float2 uv : TEXCOORD0; };
            struct v2f { float4 pos : SV_POSITION; float4 color : COLOR; float2 uv : TEXCOORD0; float4 local : TEXCOORD1; };
            v2f vert(appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.local = v.vertex;
                o.color = v.color * _Color;
                o.uv = v.uv;
                return o;
            }
            fixed4 frag(v2f i) : SV_Target
            {
                float4 tex = tex2D(_MainTex, i.uv);
                float4 c = lerp(_Bottom, _Top, i.uv.y);
                float line = 0.85 + 0.15 * sin((i.uv.y + _Time.y * 0.03) * _Lines * 6.2831853);
                float2 e = min(i.uv, 1.0 - i.uv);
                float edge = 1.0 - smoothstep(0.0, _EdgeWidth, min(e.x, e.y));
                float flick = 1.0 - _Flicker * frac(sin(floor(_Time.y * 15.0) * 12.9898) * 43758.5453);
                c.rgb = c.rgb * line + _Edge.rgb * edge;
                c.a = saturate(c.a + edge * 0.6) * tex.a * i.color.a * flick;
                c.rgb *= i.color.rgb;
                c.a *= UnityGet2DClipping(i.local.xy, _ClipRect);
                return c;
            }
            ENDCG
        }
    }
}
