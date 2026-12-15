// RBI UnX Room, by Maddie/Matta (E_DX). MIT licence: see LICENSE.md in the package.
//
// A real-feeling lava lamp: blobs of wax drawn inside the bottle (ray-marched metaballs, no extra geometry) that
// rise as they warm, stretch, merge and sink again, lit from the bulb below and glowing through coloured liquid.
// Switch it on with RBI Lava Lamp and the wax takes a couple of minutes to get going, like the real thing.
// Put it on the bottle mesh (the builder makes one); the blobs live inside the mesh's bounds.
Shader "RBI/UnX/Lava Lamp"
{
    Properties
    {
        _Wax ("Wax", Color) = (0.906, 0.25, 0.56, 1)
        _Liquid ("Liquid", Color) = (0.25, 0.65, 0.63, 0.55)
        [HDR] _Bulb ("Bulb glow", Color) = (2.4, 1.6, 0.9, 1)
        _Heat ("Heat (the script warms it)", Range(0, 1)) = 1
        [IntRange] _Blobs ("Blobs", Range(2, 7)) = 5
        _Size ("Blob size", Range(0.05, 0.4)) = 0.17
        _Radius ("Bottle radius (object units)", Float) = 0.5
        _Height ("Bottle height (object units)", Float) = 2
        _Speed ("Speed", Range(0.1, 3)) = 1
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "IgnoreProjector"="True" "VRCFallback"="Transparent" }
        Pass
        {
            Cull Back ZWrite Off Blend SrcAlpha OneMinusSrcAlpha
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing
            #include "UnityCG.cginc"
            #include "RBIUnX.cginc"
            float4 _Wax, _Liquid, _Bulb;
            float _Heat, _Blobs, _Size, _Radius, _Height, _Speed;
            struct appdata { float4 vertex : POSITION; UNITY_VERTEX_INPUT_INSTANCE_ID };
            struct v2f { float4 pos : SV_POSITION; float3 op : TEXCOORD0; float3 oc : TEXCOORD1; UNITY_VERTEX_OUTPUT_STEREO };
            v2f vert(appdata v)
            {
                v2f o;
                UNITY_SETUP_INSTANCE_ID(v);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
                o.pos = UnityObjectToClipPos(v.vertex);
                o.op = v.vertex.xyz;
                o.oc = mul(unity_WorldToObject, float4(_WorldSpaceCameraPos, 1)).xyz;
                return o;
            }
            // Matches RoomRules.BlobHeight (tested): heights 0..1 up the bottle.
            float blobH(int i, float t)
            {
                float speed = 0.05 + 0.025 * (i % 3);
                float wave = 0.5 - 0.5 * cos(t * speed * 6.2831853 + i * 1.618);
                return lerp(0.06, 0.06 + 0.84 * wave, _Heat * _Heat);
            }
            float field(float3 p, float t)
            {
                float f = 0;
                // A pool of wax always sits at the bottom.
                f += _Size * _Size * 1.6 / (dot(p.xz, p.xz) * 0.6 + (p.y - 0.02 * _Height) * (p.y - 0.02 * _Height) + 0.001);
                for (int i = 0; i < 7; i++)
                {
                    if (i >= (int)_Blobs) break;
                    float h = blobH(i, t) * _Height;
                    float2 xz = float2(sin(t * 0.13 + i * 2.1), cos(t * 0.11 + i * 1.3)) * _Radius * 0.35;
                    float3 c = float3(xz.x, h, xz.y);
                    float3 d = p - c;
                    d.y *= 0.75 + 0.25 * sin(t * 0.3 + i);     // blobs stretch as they move
                    float r = _Size * (0.7 + 0.3 * frac(i * 0.37)) * max(_Radius, 0.01) * 2.0;
                    f += r * r / (dot(d, d) + 0.0001);
                }
                return f;
            }
            fixed4 frag(v2f i) : SV_Target
            {
                float t = _Time.y * _Speed;
                float3 ro = i.op, rd = normalize(i.op - i.oc);
                // March through the bottle from where we enter it.
                float steps = 28, len = _Radius * 2.2 + _Height * 0.2;
                float dt = len / steps;
                float3 p = ro;
                float hit = 0; float3 hp = 0;
                [loop] for (int s = 0; s < 28; s++)
                {
                    p += rd * dt;
                    if (dot(p.xz, p.xz) > _Radius * _Radius * 1.05 || p.y < 0 || p.y > _Height) continue;
                    if (field(p, t) > 1.0) { hit = 1; hp = p; break; }
                }
                float y01 = saturate(i.op.y / max(_Height, 0.001));
                float3 bulb = _Bulb.rgb * (1.0 - y01 * 0.7);
                float3 liquid = _Liquid.rgb * (0.35 + bulb * 0.4);
                float4 col = float4(liquid, _Liquid.a);
                if (hit > 0.5)
                {
                    float e = 0.01;
                    float3 n = normalize(float3(field(hp - float3(e,0,0), t) - field(hp + float3(e,0,0), t),
                                                field(hp - float3(0,e,0), t) - field(hp + float3(0,e,0), t),
                                                field(hp - float3(0,0,e), t) - field(hp + float3(0,0,e), t)));
                    float under = saturate(-n.y * 0.5 + 0.5);                 // lit from the bulb below
                    float rim = pow(1.0 - saturate(dot(n, -rd)), 2.0);
                    float3 wax = _Wax.rgb * (0.35 + under * bulb * 0.6) + rim * _Wax.rgb * 0.8;
                    col = float4(wax, 0.97);
                }
                col.rgb *= 0.6 + 0.4 * _Heat + 0.2;
                // A glassy edge.
                float3 vd = normalize(i.oc - i.op);
                float edge = pow(1.0 - abs(dot(normalize(float3(i.op.x, 0, i.op.z) + 1e-5), vd)), 3.0);
                col.rgb += edge * 0.15;
                col.a = saturate(col.a + edge * 0.2);
                return col;
            }
            ENDCG
        }
    }
}
