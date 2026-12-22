Shader "My Manga Publisher/Sky/Puffs"
{
    Properties
    {
        [NoScaleOffset] _Puffs ("Cloud layers", 2D) = "black" {}
        _Horizon ("Horizon", Color) = (.94,.96,.88,1)
        _Middle ("Low sky", Color) = (.39,.80,.94,1)
        _Zenith ("High sky", Color) = (.13,.48,.87,1)
        _Cream ("Sunlit rim", Color) = (1,.97,.83,1)
        _Milk ("Puffs", Color) = (1,.99,.966,1)
        _Shade ("Underclouds", Color) = (.65,.84,.95,1)
        _Ink ("Smile", Color) = (.24,.36,.52,1)
        _Blush ("Cheeks", Color) = (.99,.67,.58,1)
        _Faces ("Smiles", Range(0,1)) = 1
        _Rotation ("Rotation in degrees", Range(-180,180)) = 0
        _Height ("Height in degrees", Range(-12,12)) = 0
        _Clouds ("Opacity", Range(0,1)) = 1
        [HideInInspector] _Dome ("Use environment mesh", Float) = 0
    }
    SubShader
    {
        Tags { "Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox" }
        Cull Off
        ZWrite [_Dome]
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0
            #include "UnityCG.cginc"
            #include "Assets/GameAssets/Environments/WeeklyLight.cginc"
            sampler2D _Puffs;
            half3 _Horizon, _Middle, _Zenith, _Cream, _Milk, _Shade, _Ink, _Blush;
            float _Rotation, _Height, _Dome;
            half _Clouds, _Faces;
            struct Output { float4 position:SV_POSITION; float3 ray:TEXCOORD0; };
            Output vert(float4 vertex:POSITION)
            {
                Output o;
                o.position=UnityObjectToClipPos(vertex);
                // The skybox supplies unit cube positions. The Tokyo backdrop is a mesh.
                o.ray=lerp(vertex.xyz, mul(unity_ObjectToWorld,vertex).xyz-_WorldSpaceCameraPos, _Dome);
                return o;
            }
            half4 frag(Output i):SV_Target
            {
                float3 d=normalize(i.ray);
                float angle=degrees(asin(clamp(d.y,-1.0,1.0)));
                float x=atan2(d.x,d.z+1e-7)*0.15915494309+.5+_Rotation/360.0;
                float2 uv=float2(x,.25+(angle-_Height)/80.0);
                // Use the short longitude difference when a pixel straddles the seam.
                float2 du=ddx(uv), dv=ddy(uv);
                du.x-=round(du.x); dv.x-=round(dv.x);
                half3 layer=tex2Dgrad(_Puffs,uv,du,dv).rgb;
                float band=lerp(angle+6,angle*1.64,_Dome);
                half3 sky=lerp(_Horizon,_Middle,smoothstep(-9,17,band));
                sky=lerp(sky,_Zenith,smoothstep(10,53,band));
                half cover=layer.r+layer.g+layer.b;
                half3 cloud=(_Shade*layer.r+_Milk*layer.g+_Cream*layer.b)/max(cover,.001h);
                half3 expressionColor=lerp(_Blush,_Ink,saturate(2*layer.b));
                half3 detail=lerp(_Milk,expressionColor,_Faces);
                cloud=lerp(cloud,detail,saturate(cover-1));
                half opacity=_Clouds*saturate(cover)*smoothstep(-19,-7,angle-_Height)*saturate((55-angle)*.15);
                if (_WeekActive > .5)
                {
                    float dawn=1-_WeekSky.w;
                    float align=saturate(dot(d,_WeekSun.xyz));
                    float horizon=smoothstep(-.04,.035,_WeekSun.y);
                    float disk=smoothstep(.9988,.99925,align)*horizon;
                    float halo=pow(align,22)*horizon;
                    half3 low=lerp(half3(1,.64,.38),half3(.95,.54,.52),smoothstep(0,15,angle));
                    half3 twilight=lerp(low,half3(.32,.36,.60),smoothstep(3,34,angle));
                    sky=lerp(sky,twilight,dawn);
                    cloud*=lerp(half3(1,.70,.62),1,_WeekSky.w);
                    sky+=half3(.29,.19,.07)*halo;
                    sky=lerp(sky,half3(1.5,1.28,.83),disk);
                }
                return half4(lerp(sky,cloud,opacity),1);
            }
            ENDCG
        }
    }
}
