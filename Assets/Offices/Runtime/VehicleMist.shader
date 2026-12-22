Shader "My Manga Publisher/Vehicle Mist"
{
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" }
        Pass
        {
            Cull Off ZWrite Off
            Blend SrcAlpha OneMinusSrcAlpha
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            struct Particle { float4 position : POSITION; fixed4 color : COLOR; float2 uv : TEXCOORD0; };
            struct Output { float4 pos : SV_POSITION; fixed4 color : COLOR; float2 uv : TEXCOORD0; };
            Output vert(Particle v)
            {
                Output o;
                o.pos = UnityObjectToClipPos(v.position);
                o.color = v.color;
                o.uv = v.uv * 2 - 1;
                return o;
            }
            fixed4 frag(Output i) : SV_Target
            {
                fixed opacity = saturate(1 - dot(i.uv, i.uv));
                return fixed4(i.color.rgb, i.color.a * opacity * opacity);
            }
            ENDCG
        }
    }
}
