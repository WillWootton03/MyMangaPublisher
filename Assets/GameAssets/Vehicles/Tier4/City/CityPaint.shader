Shader "My Manga Publisher/Traffic/City paint"
{
    Properties { _Paint ("Body paint", Color) = (1,1,1,1) }
    SubShader
    {
        Tags { "RenderType"="Opaque" "Queue"="Geometry+8" }
        Pass
        {
            Cull Off
            Blend SrcAlpha OneMinusSrcAlpha
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            #include "Assets/GameAssets/Environments/WeeklyLight.cginc"
            float4 _Paint;
            struct app {float4 pos:POSITION; float3 normal:NORMAL; float4 col:COLOR;};
            struct v2f { float4 pos:SV_POSITION; half3 rgb:COLOR; float3 ground:TEXCOORD0; float3 world:TEXCOORD1; float3 wn:TEXCOORD2; };
            v2f vert(app v)
            {
                v2f o;
                o.pos=UnityObjectToClipPos(v.pos);
                float3 n=UnityObjectToWorldNormal(v.normal);
                o.world=mul(unity_ObjectToWorld,v.pos).xyz;
                o.wn=n;
                float key=saturate(dot(n,normalize(float3(-23,34,-20))));
                float3 light=float3(.48,.53,.59)*(.91+.23*n.y)+float3(.92,.775,.60)*key;
                float3 tint=_Paint.rgb;
                #ifdef UNITY_COLORSPACE_GAMMA
                    tint=pow(max(tint,.001),2.2);
                #endif
                if(_WeekActive > .5) light=.90;
                float3 rgb=(v.col.a<.75?tint:pow(max(v.col.rgb,.001),2.2))*light;
                rgb=rgb*(1.27+.22*rgb)/(1.+.515*rgb);
                #ifdef UNITY_COLORSPACE_GAMMA
                    rgb=pow(max(rgb,.001),.471);
                #endif
                o.rgb=rgb;
                o.ground=float3(v.pos.xz,v.col.a);
                return o;
            }
            half4 frag(v2f i):SV_Target
            {
                if(i.ground.z<0.1)
                {
                    float2 d=abs(i.ground.xy)-float2(.57,1.32);
                    float opacity=.43*(1.-smoothstep(.02,.43,length(max(0,d))));
                    clip(opacity-.008);
                    return half4(.085,.10,.14,opacity);
                }
                if (_WeekActive > .5) i.rgb*=WeekIndoor(i.world,i.wn);
                return half4(i.rgb,1);
            }
            ENDCG
        }
        UsePass "Hidden/My Manga Publisher/Office Sun Depth/CAMERADEPTH"
    }
}
