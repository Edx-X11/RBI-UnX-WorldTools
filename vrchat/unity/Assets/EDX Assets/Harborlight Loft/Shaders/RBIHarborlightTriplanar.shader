// RBI Harborlight Loft: triplanar rock, by Maddie/Matta (E_DX). MIT licence: see LICENSE.md in the package.
// Samples the texture three times in world space and blends by the surface normal, so cliffs, sea stacks and boulders never
// show stretched UVs. Lit like Standard (lightmaps, light probes, fog).
Shader "RBI/Harborlight/Triplanar Rock"
{
    Properties
    {
        _MainTex ("Rock (tileable)", 2D) = "grey" {}
        _Color ("Tint", Color) = (1,1,1,1)
        _Scale ("Tiles per metre", Float) = 0.11
        _Sharpness ("Blend sharpness", Range(1, 8)) = 4
        _Glossiness ("Smoothness", Range(0, 1)) = 0.12
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" }
        LOD 200
        CGPROGRAM
        #pragma surface surf Standard fullforwardshadows
        #pragma target 3.0
        #pragma multi_compile_instancing
        sampler2D _MainTex;
        fixed4 _Color;
        float _Scale, _Sharpness;
        half _Glossiness;
        struct Input { float3 worldPos; float3 worldNormal; };
        void surf (Input IN, inout SurfaceOutputStandard o)
        {
            float3 w = pow(abs(IN.worldNormal), _Sharpness);
            w /= max(w.x + w.y + w.z, 1e-4);
            float3 p = IN.worldPos * _Scale;
            fixed4 cx = tex2D(_MainTex, p.zy);
            fixed4 cy = tex2D(_MainTex, p.xz);
            fixed4 cz = tex2D(_MainTex, p.xy);
            fixed4 c = (cx * w.x + cy * w.y + cz * w.z) * _Color;
            o.Albedo = c.rgb;
            o.Metallic = 0;
            o.Smoothness = _Glossiness;
            o.Alpha = 1;
        }
        ENDCG
    }
    FallBack "Diffuse"
}
