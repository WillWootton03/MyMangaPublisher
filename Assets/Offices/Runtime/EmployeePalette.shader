Shader "My Manga Publisher/Employee Palette"
{
    Properties
    {
        _Opacity ("Arrival and departure", Range(0,1)) = 1
        _MainTex ("Crowd palette", 2D) = "white" {}
        _RowsA ("Skin hair shirt trim", Vector) = (0,0,0,0)
        _RowsB ("Pants shoes accents eyes", Vector) = (0,0,0,0)
    }
    SubShader
    {
        // Draw after the opaque floor and walls, retaining depth for other staff.
        Tags { "RenderType"="Opaque" "Queue"="Geometry+499" }
        Blend SrcAlpha OneMinusSrcAlpha, One OneMinusSrcAlpha
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            #include "Assets/GameAssets/Environments/WeeklyLight.cginc"

            sampler2D _MainTex;
            half _Opacity;
            float4 _RowsA, _RowsB;
            struct Varyings
            {
                float4 pos : SV_POSITION;
                float2 uv : TEXCOORD0;
                float3 world : TEXCOORD1;
                float3 normal : TEXCOORD2;
            };
            Varyings vert(appdata_base v)
            {
                Varyings o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.world = mul(unity_ObjectToWorld, v.vertex).xyz;
                o.normal = UnityObjectToWorldNormal(v.normal);
                int slot = clamp((int)floor(v.texcoord.x * 8), 0, 7);
                float row = slot < 4 ? _RowsA[slot] : _RowsB[slot - 4];
                o.uv = float2((slot + .5) / 8, 1 - (row + .5) / 8);
                return o;
            }
            half4 frag(Varyings i) : SV_Target
            {
                half3 color = tex2D(_MainTex, i.uv).rgb;
                float3 n = normalize(i.normal);
                if (_WeekActive > .5) color *= .88 * WeekIndoor(i.world, n);
                else color *= .6 + .4 * saturate(dot(n, normalize(float3(-.5, 1, -.6))));
                return half4(color, _Opacity);
            }
            ENDCG
        }
    }
}
