// RBI UnX Room, by Maddie/Matta (E_DX). MIT licence: see LICENSE.md in the package.
//
// The water in a fish tank, drawn on the tank's glass: a glowing teal depth, rippling light (caustics) dancing on
// the back and the gravel, columns of bubbles from the airstone, and little fish of your colours drifting at
// different depths, all seen in parallax as you walk round. No extra geometry; one material for the whole tank.
Shader "RBI/UnX/Fish Tank"
{
    Properties
    {
        _Water ("Water", Color) = (0.25, 0.65, 0.63, 1)
        _Deep ("Deep water", Color) = (0.04, 0.16, 0.2, 1)
        [HDR] _Light ("Tank light", Color) = (0.6, 1.3, 1.25, 1)
        _FishA ("Fish colour", Color) = (0.95, 0.55, 0.3, 1)
        _FishB ("Fish colour 2", Color) = (0.906, 0.639, 0.678, 1)
        [IntRange] _Fish ("Fish", Range(0, 8)) = 5
        _Depth ("Tank depth", Range(0.1, 2)) = 0.6
        _Glass ("Glass reflection", Range(0, 1)) = 0.3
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
            float4 _Water, _Deep, _Light, _FishA, _FishB;
            float _Fish, _Depth, _Glass;
            struct appdata { float4 vertex : POSITION; float3 normal : NORMAL; float4 tangent : TANGENT; float2 uv : TEXCOORD0; UNITY_VERTEX_INPUT_INSTANCE_ID };
            struct v2f { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; float3 tv : TEXCOORD1; float3 wp : TEXCOORD2; float3 wn : TEXCOORD3; UNITY_FOG_COORDS(4) UNITY_VERTEX_OUTPUT_STEREO };
            v2f vert(appdata v)
            {
                v2f o;
                UNITY_SETUP_INSTANCE_ID(v);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                TANGENT_SPACE_ROTATION;
                o.tv = mul(rotation, ObjSpaceViewDir(v.vertex));
                o.wp = mul(unity_ObjectToWorld, v.vertex).xyz;
                o.wn = UnityObjectToWorldNormal(v.normal);
                UNITY_TRANSFER_FOG(o, o.pos);
                return o;
            }
            float caustic(float2 p, float t)
            {
                float c = 0;
                [unroll] for (int k = 0; k < 3; k++)
                {
                    float2 q = p * (3.0 + k) + float2(t * 0.3 * (k + 1), -t * 0.21 * (k + 1));
                    c += pow(abs(sin(q.x + sin(q.y * 1.3)) * sin(q.y + sin(q.x * 1.1))), 6.0);
                }
                return c / 3.0;
            }
            // A simple fish: an oval body and a triangle tail, facing its swimming direction.
            float fish(float2 p, float dir)
            {
                p.x *= dir;
                float body = step(dot(p / float2(0.07, 0.03), p / float2(0.07, 0.03)), 1.0);
                float2 q = p - float2(-0.075, 0);
                float tail = step(abs(q.y), -q.x * 0.9) * step(q.x, 0) * step(-0.045, q.x);
                return max(body, tail);
            }
            fixed4 frag(v2f i) : SV_Target
            {
                float t = _Time.y;
                float3 v = normalize(i.tv);
                float2 par = -v.xy / max(v.z, 0.25);
                // The back of the tank, seen through the water.
                float2 back = i.uv + par * _Depth;
                float3 col = lerp(_Water.rgb, _Deep.rgb, saturate(1.0 - back.y * 0.9));
                col += _Light.rgb * caustic(back, t) * 0.35 * saturate(back.y + 0.3);
                // Gravel along the bottom.
                float gravel = step(back.y, 0.12 + 0.02 * sin(back.x * 20.0));
                col = lerp(col, (0.3 + 0.4 * unx_hash(floor(back * 90.0))) * float3(0.85, 0.75, 0.62) * (1.0 + caustic(back * 2.0, t)), gravel);
                // Bubbles rising in two columns.
                [unroll] for (int b = 0; b < 2; b++)
                {
                    float2 bp = i.uv + par * _Depth * (0.4 + b * 0.3);
                    float x = 0.18 + b * 0.62;
                    float y = frac(bp.y * 6.0 - t * (0.9 + b * 0.3));
                    float2 d = float2((bp.x - x - sin(bp.y * 30.0 + t) * 0.006) * 6.0, y - 0.5);
                    col += step(length(d), 0.08) * step(0.12, bp.y) * 0.5;
                }
                // Fish at different depths.
                for (int f = 0; f < 8; f++)
                {
                    if (f >= (int)_Fish) break;
                    float depth = 0.2 + 0.7 * frac(f * 0.618);
                    float2 fp = i.uv + par * _Depth * depth;
                    float speed = 0.04 + 0.03 * frac(f * 0.31);
                    float dir = (f % 2 == 0) ? 1 : -1;
                    float x = frac(t * speed * dir + f * 0.37) * 1.3 - 0.15;
                    float y = 0.3 + 0.5 * frac(f * 0.43) + sin(t * 0.7 + f) * 0.03;
                    float m = fish(fp - float2(x, y), dir);
                    col = lerp(col, lerp(_FishA.rgb, _FishB.rgb, f % 2) * (0.5 + _Light.rgb * 0.4) * (1.0 - depth * 0.4), m);
                }
                // Glass.
                float3 vw = normalize(_WorldSpaceCameraPos - i.wp);
                float3 n = normalize(i.wn);
                float fres = pow(1.0 - saturate(dot(vw, n)), 3.0);
                col += unx_probe(reflect(-vw, n), 0.05) * (0.05 + fres * 0.6) * _Glass;
                fixed4 o = fixed4(col, 1);
                UNITY_APPLY_FOG(i.fogCoord, o);
                return o;
            }
            ENDCG
        }
    }
}
