Shader "My Manga Publisher/Tier 5/Blue Hour"
{
    Properties {
        [NoScaleOffset] _MainTex ("Tokyo windows", 2D) = "white" {}
        _Brightness ("Brightness", Range(0.4,1.6)) = 1.0
    }
    SubShader {
        Tags { "RenderType"="Opaque" "Queue"="Geometry" }
        Pass {
            Cull Off
            ZWrite On
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0
            #include "UnityCG.cginc"
            #include "Assets/GameAssets/Environments/WeeklyLight.cginc"
            #include "Assets/Offices/Runtime/EmployeeOpenings.cginc"
            struct a {float4 vertex:POSITION; float3 normal:NORMAL; float2 uv:TEXCOORD0; half4 rgb:COLOR;};
            struct v {float4 p:SV_POSITION; float2 uv:TEXCOORD0; half3 rgb:COLOR0; float2 rail:TEXCOORD1; float3 world:TEXCOORD2; float3 n:TEXCOORD3;};
            sampler2D _MainTex;
            half _Brightness;
            float _TrainOffset;
            half4 _Foliage; // positive for the terrace, negative for the boulevard
            v vert(a i){
                v o;
                // Alpha zero marks rolling stock only, leaving the viaduct in place.
                bool carriage=i.rgb.a<.5;
                if(carriage) i.vertex.x+=_TrainOffset;
                o.rail=carriage ? float2(272-i.vertex.x,272+i.vertex.x) : float2(1,1);
                o.world=mul(unity_ObjectToWorld,i.vertex).xyz;
                o.n=UnityObjectToWorldNormal(i.normal);
                o.p=UnityObjectToClipPos(i.vertex);
                o.uv=i.uv;
                // Isolate the warm terrace crowns and cool leafy street vertices.
                // Preserve baked shading, trunks, lamps and the surrounding tower.
                if (_Foliage.w > 0 && i.vertex.y > 1.35 && abs(i.vertex.x) < 5.6 &&
                    i.vertex.z < -16.5 && i.rgb.r > .42 && i.rgb.g < .74 * i.rgb.r)
                    i.rgb.rgb = _Foliage.rgb * i.rgb.r;
                if (_Foliage.w < 0 && i.vertex.y > -109.6 &&
                    i.rgb.g > 1.15 * i.rgb.r && i.rgb.b < 1.25 * i.rgb.g)
                    i.rgb.rgb = _Foliage.rgb * i.rgb.g * 1.3;
                #if defined(UNITY_COLORSPACE_GAMMA)
                    o.rgb=i.rgb.rgb;
                #else
                    o.rgb=GammaToLinearSpace(i.rgb.rgb);
                #endif
                return o;
            }
            half4 frag(v i):SV_Target{
                StaffOpenings(i.world);
                clip(i.rail);
                float3 rgb=tex2D(_MainTex,i.uv).rgb*i.rgb*_Brightness;
                if (_WeekActive > .5) rgb *= lerp(1,WeekIndoor(i.world,i.n),.82);
                return half4(rgb,1);
            }
            ENDCG
        }
        UsePass "Hidden/My Manga Publisher/Office Sun Depth/CAMERADEPTH"
    }
}
