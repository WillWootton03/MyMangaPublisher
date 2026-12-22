Shader "My Manga Publisher/Camera Weather"
{
    SubShader
    {
        Pass
        {
            Cull Off ZTest Always ZWrite Off
            Blend SrcAlpha OneMinusSrcAlpha
            Stencil { Ref 2 ReadMask 2 Comp NotEqual }
            CGPROGRAM
            #pragma target 3.5
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            float _Snow;
            struct Output
            {
                float4 position : SV_POSITION;
                float2 uv : TEXCOORD0;
                float opacity : TEXCOORD1;
            };

            float hash(float index)
            {
                float t = frac(index * .1031);
                t *= t + 33.33;
                return frac(t * (t + t));
            }

            Output vert(uint id : SV_VertexID)
            {
                // Two triangles per flake or drop. Only populate the visible frame.
                float seed = (id / 6) + 1;
                uint corner = id % 6;
                float2 uv = float2(corner == 1 || corner == 2 || corner == 4 ? 1 : -1,
                                   corner == 2 || corner == 4 || corner == 5 ? 1 : -1);
                float depth = hash(seed + 1703);
                float speed = lerp(.65, 1.35, depth);
                float cycle = hash(seed + 401) + _Time.y * speed * (_Snow > .5 ? .14 : 1.12);
                float fall = frac(cycle);
                float x = hash(seed) + .12 * fall;
                if (_Snow > .5)
                    x += .025 * sin(_Time.y * speed * 1.7 + seed) + .018 * sin(fall * 9 + seed);
                float2 center = float2(frac(x) * 2 - 1, 1.06 - 2.12 * fall);
                float2 size = _Snow > .5 ? float2(.005, .005) : float2(.0027, .029);
                float2 offset = uv * size * speed;
                offset.x *= _ScreenParams.y / _ScreenParams.x;
                if (_Snow < .5) offset.x -= offset.y * (.24 / 2.12);
                Output o;
                o.position = float4(center + offset, 0, 1);
                o.position.y *= _ProjectionParams.x;
                o.uv = uv;
                o.opacity = lerp(.42, .95, depth);
                return o;
            }

            fixed4 frag(Output i) : SV_Target
            {
                if (_Snow > .5)
                    return fixed4(1, 1, 1, i.opacity * (1 - smoothstep(.35, 1, dot(i.uv, i.uv))));
                float taper = (1 - abs(i.uv.x)) * (1 - i.uv.y * .8);
                return fixed4(.74, .87, 1, .62 * i.opacity * taper);
            }
            ENDCG
        }
    }
}
