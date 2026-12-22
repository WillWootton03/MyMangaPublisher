Shader "My Manga Publisher/Tier 1/Falling Leaf"
{
    SubShader
    {
        Tags { "RenderType"="Opaque" }
        Pass
        {
            Cull Off
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            struct Input { float4 vertex : POSITION; float3 normal : NORMAL; fixed4 color : COLOR; };
            struct Output { float4 pos : SV_POSITION; fixed3 color : COLOR; };
            Output vert(Input v)
            {
                Output o;
                o.pos = UnityObjectToClipPos(v.vertex);
                float light = abs(dot(UnityObjectToWorldNormal(v.normal), normalize(float3(-23,34,-20))));
                o.color = v.color.rgb * (.66 + .34 * light);
                return o;
            }
            fixed4 frag(Output i) : SV_Target { return fixed4(i.color, 1); }
            ENDCG
        }
    }
}
