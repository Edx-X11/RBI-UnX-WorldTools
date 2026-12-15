// RBI UnX Room, by Maddie/Matta (E_DX). MIT licence: see LICENSE.md in the package.
//
// A chunky CRT screen for your TV or monitor: the picture bows out with the curved glass, an RGB aperture grille
// and scanlines up close, a soft glow and dark corners, a rolling bar and a little flicker, snow when there's no
// signal, and the switch-off collapse to a dot. The glass reflects the room on top.
// Picture: your own texture (VideoRBI's VideoRBICRT render texture, a camera, an image), or tick "Use the video
// player" to show _Udon_VideoTex, so the same video plays on the wall projector and every CRT with no wiring.
Shader "RBI/UnX/CRT Screen"
{
    Properties
    {
        _MainTex ("Picture (VideoRBI render texture or any)", 2D) = "black" {}
        [Toggle] _UseGlobal ("Use the video player (_Udon_VideoTex)", Float) = 1
        _Brightness ("Brightness", Range(0.2, 4)) = 1.6
        _Curve ("Glass curve", Range(0, 0.4)) = 0.12
        _Grille ("Aperture grille", Range(0, 1)) = 0.35
        _Lines ("Scanlines (count)", Float) = 240
        _LineStrength ("Scanline strength", Range(0, 1)) = 0.3
        _Corners ("Dark corners", Range(0, 2)) = 0.8
        _Roll ("Rolling bar", Range(0, 1)) = 0.12
        _Flicker ("Flicker", Range(0, 1)) = 0.04
        _Snow ("Snow with no signal", Range(0, 1)) = 0.8
        _Power ("Power (0 off .. 1 on, the script animates it)", Range(0, 1)) = 1
        _Glass ("Glass reflection", Range(0, 1)) = 0.25
        _GlassTint ("Glass tint", Color) = (0.12, 0.14, 0.13, 1)
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" "VRCFallback"="Unlit" }
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fog
            #pragma multi_compile_instancing
            #include "UnityCG.cginc"
            #include "RBIUnX.cginc"
            sampler2D _MainTex;
            float4 _MainTex_TexelSize, _GlassTint;
            float _UseGlobal, _Brightness, _Curve, _Grille, _Lines, _LineStrength, _Corners, _Roll, _Flicker, _Snow, _Power, _Glass;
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

            // Matches RoomRules.Barrel (tested).
            float2 barrel(float2 uv)
            {
                float2 c = uv * 2.0 - 1.0;
                c *= 1.0 + c.yx * c.yx * _Curve;
                return c * 0.5 + 0.5;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                // Switching off: the picture squashes to a line, then a dot, then fades.
                float p = saturate(_Power);
                float2 squash = float2(saturate(p * 3.0), max(saturate(p * 1.5 - 0.5), 0.004));
                float2 uv = (i.uv - 0.5) / max(squash, 0.004) + 0.5;
                float2 b = barrel(uv);
                bool inside = all(b >= 0) && all(b <= 1);

                bool useGlobal = _UseGlobal > 0.5 && unx_hasGlobalVideo();
                float3 pic = useGlobal ? tex2D(_Udon_VideoTex, b).rgb : tex2D(_MainTex, b).rgb;
                float signal = saturate(dot(pic, 1.0) * 20.0);
                bool hasSource = useGlobal || _MainTex_TexelSize.z > 16;

                // Snow when nothing's on, a faint hiss even when it is.
                float t = _Time.y;
                float snow = unx_hash(floor(b * float2(320, 240)) + floor(t * 30.0) * 7.0);
                float noSignal = hasSource ? (1.0 - signal) * 0.15 : 1.0;
                pic = lerp(pic, snow.xxx * 0.7, noSignal * _Snow);
                pic += (snow - 0.5) * 0.02;

                // Scanlines and the RGB grille, which fade out with distance so they don't shimmer.
                float dist = distance(_WorldSpaceCameraPos, i.wp);
                float near = saturate(1.4 - dist * 0.6);
                float line = 1.0 - _LineStrength * near * (0.5 + 0.5 * cos(b.y * _Lines * 6.2831853));
                float3 grille = float3(1, 1, 1);
                float gx = frac(b.x * _Lines * 1.333);
                grille = lerp(grille, float3(gx < 0.333, gx >= 0.333 && gx < 0.666, gx >= 0.666) * 2.4, _Grille * near);
                pic *= line * grille;

                // Rolling bar, flicker, dark corners.
                float roll = 1.0 + _Roll * 0.25 * smoothstep(0.0, 0.12, frac(b.y * 0.5 - t * 0.08)) * smoothstep(0.24, 0.12, frac(b.y * 0.5 - t * 0.08));
                float flick = 1.0 - _Flicker * unx_hash(float2(floor(t * 24.0), 3.0));
                float2 cc = b * 2.0 - 1.0;
                float vign = saturate(1.0 - dot(cc * cc, cc * cc) * 0.5 * _Corners);
                float3 col = pic * _Brightness * roll * flick * vign;
                if (!inside) col = 0;
                col *= smoothstep(0.0, 0.15, p);
                // The last dot of light when it's switched off.
                col += (1.0 - smoothstep(0.0, 0.05, abs(p - 0.02))) * smoothstep(0.03, 0.0, length(i.uv - 0.5)) * 2.0;

                // Glass: the room reflected in the tube, strongest at angles.
                float3 v = normalize(_WorldSpaceCameraPos - i.wp);
                float3 n = normalize(i.wn);
                float fres = pow(1.0 - saturate(dot(v, n)), 3.0);
                float3 refl = unx_probe(reflect(-v, n), 0.15);
                col = col + _GlassTint.rgb * 0.15 + refl * (0.06 + fres * 0.6) * _Glass;
                fixed4 o = fixed4(col, 1);
                UNITY_APPLY_FOG(i.fogCoord, o);
                return o;
            }
            ENDCG
        }
    }
    FallBack "Unlit/Texture"
}
