// RBI UnX Room, by Maddie/Matta (E_DX). MIT licence: see LICENSE.md in the package.
//
// Translucent coloured Y2K plastic (flip phones, see-through PC cases, game consoles, the clock shell, headsets):
// the colour deepens where the plastic is thicker (edges seen side-on), a bright rim, glossy reflections, a soft
// inner glow, and optionally what's inside (circuit boards, batteries) seen through the shell.
// Draws back faces first, then the front, so a shell looks right from any side.
Shader "RBI/UnX/Y2K Plastic"
{
    Properties
    {
        _Tint ("Plastic colour", Color) = (0.906, 0.639, 0.678, 0.45)
        _Thick ("Thicker at the edges", Range(0, 1)) = 0.6
        _Rim ("Rim", Color) = (1, 0.88, 0.9, 1)
        _RimPower ("Rim sharpness", Range(0.5, 8)) = 3
        _Gloss ("Gloss", Range(0, 1)) = 0.9
        [HDR] _Glow ("Inner glow", Color) = (0, 0, 0, 1)
        _Inside ("What's inside (optional)", 2D) = "black" {}
        _InsideDepth ("Inside depth", Range(0, 0.2)) = 0.04
        _Frost ("Frosted", Range(0, 1)) = 0
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "IgnoreProjector"="True" "VRCFallback"="Transparent" }
        CGINCLUDE
        #include "UnityCG.cginc"
        #include "Lighting.cginc"
        #include "RBIUnX.cginc"
        float4 _Tint, _Rim, _Glow;
        float _Thick, _RimPower, _Gloss, _InsideDepth, _Frost;
        sampler2D _Inside; float4 _Inside_ST;
        struct appdata { float4 vertex : POSITION; float3 normal : NORMAL; float4 tangent : TANGENT; float2 uv : TEXCOORD0; UNITY_VERTEX_INPUT_INSTANCE_ID };
        struct v2f { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; float3 wp : TEXCOORD1; float3 wn : TEXCOORD2; float3 tv : TEXCOORD3; UNITY_FOG_COORDS(4) UNITY_VERTEX_OUTPUT_STEREO };
        v2f vert(appdata v)
        {
            v2f o;
            UNITY_SETUP_INSTANCE_ID(v);
            UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
            o.pos = UnityObjectToClipPos(v.vertex);
            o.uv = TRANSFORM_TEX(v.uv, _Inside);
            o.wp = mul(unity_ObjectToWorld, v.vertex).xyz;
            o.wn = UnityObjectToWorldNormal(v.normal);
            TANGENT_SPACE_ROTATION;
            o.tv = mul(rotation, ObjSpaceViewDir(v.vertex));
            UNITY_TRANSFER_FOG(o, o.pos);
            return o;
        }
        fixed4 shade(v2f i, float side)
        {
            float3 n = normalize(i.wn) * side;
            float3 v = normalize(_WorldSpaceCameraPos - i.wp);
            float ndv = saturate(dot(n, v));
            float fres = pow(1.0 - ndv, _RimPower);
            float3 amb = ShadeSH9(float4(n, 1));
            float3 l = normalize(_WorldSpaceLightPos0.xyz);
            float diff = saturate(dot(n, l)) * 0.5 + 0.5;
            // Light passing through tinted plastic: deeper colour where it's thicker.
            float thick = lerp(1.0, 1.0 / max(ndv, 0.25), _Thick);
            float3 body = _Tint.rgb * (amb + _LightColor0.rgb * diff) * 0.8;
            float a = saturate(_Tint.a * thick);
            // What's inside, offset by depth so it sits behind the shell.
            float2 off = -i.tv.xy / max(i.tv.z, 0.2) * _InsideDepth;
            float4 inside = tex2D(_Inside, i.uv + off);
            body = lerp(body, inside.rgb * (amb + _LightColor0.rgb) * _Tint.rgb * 1.5, inside.a * (1.0 - _Frost) * side);
            a = max(a, inside.a * 0.85 * (side > 0 ? 1 : 0));
            float3 refl = unx_probe(reflect(-v, n), (1.0 - _Gloss) + _Frost * 0.4);
            float3 h = normalize(l + v);
            float spec = pow(saturate(dot(n, h)), lerp(16.0, 512.0, _Gloss)) * _Gloss;
            float3 col = body + refl * (0.04 + fres * 0.8) * _Gloss + _Rim.rgb * fres * 0.6 + spec * _LightColor0.rgb + _Glow.rgb;
            a = saturate(a + fres * 0.5 + spec + _Frost * 0.35 + dot(_Glow.rgb, 0.33) * 0.3);
            fixed4 o = fixed4(col, a);
            UNITY_APPLY_FOG(i.fogCoord, o);
            return o;
        }
        ENDCG
        Pass
        {
            Tags { "LightMode"="ForwardBase" }
            Cull Front ZWrite Off Blend SrcAlpha OneMinusSrcAlpha
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fog
            #pragma multi_compile_instancing
            fixed4 frag(v2f i) : SV_Target { fixed4 c = shade(i, -1); c.a *= 0.6; return c; }
            ENDCG
        }
        Pass
        {
            Tags { "LightMode"="ForwardBase" }
            Cull Back ZWrite Off Blend SrcAlpha OneMinusSrcAlpha
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fog
            #pragma multi_compile_instancing
            fixed4 frag(v2f i) : SV_Target { return shade(i, 1); }
            ENDCG
        }
    }
}
