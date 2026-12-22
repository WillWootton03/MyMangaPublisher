Shader "My Manga Publisher/Tier 2/Shopping street"
{
    Properties
    {
        [NoScaleOffset] _AsahiSun ("Baked sun depth", 2D) = "black" {}
        _Haze ("Distant mist",Range(0,1)) = 0.81
        _Sun ("Warm sunlight",Range(0,1.5)) = 1
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" "Queue"="Geometry" "DisableBatching"="True" }
        Pass
        {
            Cull Off
            ZWrite On
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0
            #include "UnityCG.cginc"
            #include "Assets/GameAssets/Environments/WeeklyLight.cginc"
            struct inputData { float4 vertex:POSITION; float3 normal:NORMAL; float4 color:COLOR; float2 plot:TEXCOORD1; };
            struct v2f { float4 pos:SV_POSITION; half3 rgb:COLOR0; half3 normal:TEXCOORD0; float3 local:TEXCOORD1; float3 light:TEXCOORD2; float3 world:TEXCOORD5; float3 wn:TEXCOORD6; float backdrop:TEXCOORD3; };
            sampler2D _AsahiSun;
            float4 _AsahiSun_TexelSize;
            float _Haze, _Sun, _Backdrop;
            
            static const float3 sunDir = normalize(float3(-23,34,-20));
            v2f vert(inputData v)
            {
                v2f o;
                // The game marks the middle row as 1 and the landscape as 2.
                // At grazing angles hide a near-side house as a whole, including the eaves.
                // The second UV channel holds the same plot centre for all its triangles.
                float3 eye=normalize(UNITY_MATRIX_MV[2].xyz);
                o.backdrop = _Backdrop == 1 && abs(eye.y)<.36 ? -dot(v.plot,eye.xz) : 1;
                if (_Backdrop == 2)
                {
                    // The near-side ridge falls below the ground without moving roads,
                    // farms or houses that now occupy the same mesh as the mountains.
                    float depth = dot(v.vertex.xz,eye.xz);
                    float front = smoothstep(0, 14, depth);
                    float rim = smoothstep(175,184,length(v.vertex.xz))*step(-3.0,v.vertex.y);
                    float hills = lerp(v.vertex.y, -4.17, .20*rim);
                    v.vertex.y=lerp(hills,-4.17,front*rim);
                }
                o.world=mul(unity_ObjectToWorld,v.vertex).xyz;
                o.wn=UnityObjectToWorldNormal(v.normal);
                o.pos=UnityObjectToClipPos(v.vertex);
                o.local=v.vertex.xyz;
                o.normal=v.normal;
                o.rgb=v.color.rgb;
                float3 u=normalize(cross(float3(0,1,0),sunDir));
                float3 w=cross(sunDir,u);
                o.light=float3(dot(o.local,u)/96,dot(o.local,w)/96,dot(o.local,sunDir)/144)+0.5;
                return o;
            }
            half4 frag(v2f v):SV_Target
            {
                clip(v.backdrop);
                float3 uv=v.light;
                float facing=saturate(dot(v.normal,sunDir));
                float shade=0;
                float edge=1-smoothstep(.43,.49,max(abs(uv.x-.5),abs(uv.y-.5)));
                if(_WeekActive < .5 && edge>0 && facing>.001)
                {
                    float3 u=normalize(cross(float3(0,1,0),sunDir));
                    float3 w=cross(sunDir,u);
                    float2 slope=-float2(dot(v.normal,u),dot(v.normal,w))/max(.15,facing);
                    float2 pixel=uv.xy*_AsahiSun_TexelSize.zw;
                    float2 center=floor(pixel)+.5;
                    float bias=.010/144;
                    [unroll] for(int a=-1;a<=1;a++)
                    [unroll] for(int b=-1;b<=1;b++)
                    {
                        float2 tap=center+float2(a,b);
                        float2 delta=(tap-pixel)*_AsahiSun_TexelSize.xy;
                        float targetDepth=uv.z+dot(slope,delta)*(96.0/144.0);
                        float depth=tex2Dlod(_AsahiSun,float4(tap*_AsahiSun_TexelSize.xy,0,0)).r;
                        shade+=step(targetDepth+bias,depth)/9.0;
                    }
                }
                float3 lit=float3(.45,.49,.55)*(.86+.23*v.normal.y)+float3(.92,.775,.6)*facing*(1-shade*edge)*_Sun;
                if (_WeekActive > .5) lit=WeekDiffuse(v.world,normalize(v.wn));
                float3 color=pow(max(.001,v.rgb),2.2)*lit;
                color=color*(1.27+.22*color)/(1+.515*color);
                // Local distance keeps the horizon stable as the player pans around the office.
                float r=length(v.local.xz);
                float highland=smoothstep(163,202,r)*smoothstep(-1,11,v.local.y);
                float veil=.45*smoothstep(25,106,r)+1.59*smoothstep(84,194,r)-.60*highland;
                color=lerp(color,(_WeekActive > .5 ? _WeekSky.rgb : float3(.635,.806,.871)),saturate(veil*_Haze));
                #ifdef UNITY_COLORSPACE_GAMMA
                    color=pow(max(color,0),.471);
                #endif
                return half4(color,1);
            }
            ENDCG
        }
        UsePass "Hidden/My Manga Publisher/Office Sun Depth/CAMERADEPTH"
    }
}


