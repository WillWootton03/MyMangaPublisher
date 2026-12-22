Shader "Hidden/My Manga Publisher/Office Sun Depth"
{
    SubShader
    {
        Tags { "RenderType"="Opaque" }
        Cull Off
        CGINCLUDE
        #include "UnityCG.cginc"
        float _TrainOffset, _StairDrop;
        struct Varying { float4 pos:SV_POSITION; float distance:TEXCOORD0; };
        Varying vert(appdata_full v)
        {
            Varying o;
            if(v.color.a < .001) v.vertex.x += _TrainOffset;
            o.pos = UnityObjectToClipPos(v.vertex);
            o.distance = -UnityObjectToViewPos(v.vertex).z / _ProjectionParams.z;
            return o;
        }
        float frag(Varying i):SV_Target { clip(.001-_StairDrop); return i.distance; }
        ENDCG
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment sunDepth
            // Decorative surfaces still contribute to the player's CAMERADEPTH pass.
            float _SkipSunDepth;
            float sunDepth(Varying i):SV_Target
            {
                clip(.001 - _SkipSunDepth);
                return frag(i);
            }
            ENDCG
        }
        Pass
        {
            Name "CAMERADEPTH"
            Tags { "LightMode"="ShadowCaster" }
            ZWrite On
            ColorMask 0
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            ENDCG
        }
    }
}
