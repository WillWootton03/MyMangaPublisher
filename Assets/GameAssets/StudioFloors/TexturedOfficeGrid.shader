Shader "My Manga Publisher/Textured Office Grid"
{
    Properties
    {
        _MainTex ("Base color", 2D) = "white" {}
        _RepeatMetres ("Repeat width in metres", Range(0.25,8)) = 2
        _GuideOpacity ("Grid opacity", Range(0,1)) = 0.32
        _Tile ("Tint", Color) = (1,1,1,1)
        _Line ("Grid", Color) = (0.62, 0.66, 0.62, 1)
        _Major ("Five tile guides", Color) = (0.37, 0.48, 0.46, 1)
        _Cursor ("Hover", Color) = (0.08, 0.68, 0.61, 1)
        _Pin ("Selected", Color) = (0.95, 0.39, 0.16, 1)
        [HideInInspector] _Hover ("Hover cell", Vector) = (-1,-1,0,0)
        [HideInInspector] _Selection ("Pinned cell", Vector) = (-1,-1,0,0)
        [HideInInspector] _Blocked ("Placement blocked", Float) = 0
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" }
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0
            #include "UnityCG.cginc"

            float4 _Tile, _Line, _Major, _Cursor, _Pin;
            float4 _Hover, _Selection;
            sampler2D _MainTex;
            float _RepeatMetres, _GuideOpacity;
            float _Blocked;
            struct Varyings
            {
                float4 position : SV_POSITION;
                float3 local : TEXCOORD0;
                float2 size : TEXCOORD1;
                float3 normal : TEXCOORD2;
            };
            Varyings vert(appdata_base v)
            {
                Varyings o;
                o.position = UnityObjectToClipPos(v.vertex);
                o.local = v.vertex.xyz;
                o.size = float2(length(unity_ObjectToWorld._m00_m10_m20), length(unity_ObjectToWorld._m02_m12_m22));
                o.normal = v.normal;
                return o;
            }

            // Signed distance to the nearest grid line in screen pixels.
            float gridLine(float2 p, float period, float2 pixel, float thickness)
            {
                float2 d = abs(frac(p / period + 0.5) - 0.5) * period / pixel;
                return saturate(thickness + 0.5 - min(d.x, d.y));
            }
            float4 frag(Varyings i) : SV_Target
            {
                if (i.normal.y < 0.5)
                {
                    float3 side = lerp(float3(0.40,0.26,0.19),float3(0.76,0.53,0.34), i.local.y + 0.5);
                    return float4(side * (0.86 + 0.12 * i.normal.x), 1);
                }
                float2 p = (i.local.xz + 0.5) * i.size;
                float2 pixel = max(fwidth(p), 0.0001);
                float3 surface = tex2D(_MainTex, p / max(_RepeatMetres, 0.01)).rgb * _Tile.rgb;
                float3 color = surface;
                color = lerp(color, _Line.rgb, gridLine(p, 1, pixel, 0.52));
                color = lerp(color, _Major.rgb, gridLine(p, 5, pixel, 0.83));
                float2 edge = min(p, i.size - p) / pixel;
                color = lerp(color, _Major.rgb, saturate(2.5 - min(edge.x,edge.y)));

                color = lerp(surface, color, _GuideOpacity);
                float2 cell = floor(p);
                bool pinned = all(cell >= _Selection.xy) && all(cell < _Selection.xy + _Selection.zw);
                bool hovered = all(cell >= _Hover.xy) && all(cell < _Hover.xy + _Hover.zw);
                if (pinned || hovered)
                {
                    float4 area = pinned ? _Selection : _Hover;
                    float3 accent = pinned ? _Pin.rgb : lerp(_Cursor.rgb, float3(0.95,0.17,0.14), _Blocked);
                    float2 inset = min(p - area.xy, area.xy + area.zw - p) / pixel;
                    float border = saturate(2.5 - min(inset.x,inset.y));
                    color = lerp(color, accent, lerp(pinned ? 0.58 : 0.36, 1, border));
                }
                return float4(color, 1);
            }
            ENDCG
        }
    }
}


