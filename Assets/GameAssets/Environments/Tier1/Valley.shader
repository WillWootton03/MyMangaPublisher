Shader "My Manga Publisher/Tier 1/Valley Daylight"
{
    Properties
    {
        [NoScaleOffset] _ValleySun ("Baked sun depth", 2D) = "black" {}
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
            struct inputData { float4 vertex:POSITION; float3 normal:NORMAL; float4 color:COLOR; };
            struct v2f { float4 pos:SV_POSITION; half3 rgb:COLOR0; half3 normal:TEXCOORD0; float3 local:TEXCOORD1; float3 light:TEXCOORD2; float3 world:TEXCOORD5; float3 wn:TEXCOORD6; };
            sampler2D _ValleySun;
            float4 _ValleySun_TexelSize;
            float _Haze, _Sun, _MovingVehicle;
            float4x4 _WorldToVillage;
            float _Backdrop;
            static const float3 sunDir = normalize(float3(-23,34,-20));
            v2f vert(inputData v)
            {
                v2f o;
                // Use Unity scene time so ripples keep moving while the weekly clock is paused.
                // Vertex alpha is a per-ripple phase. 255 leaves terrain and distant fields still.
                float tag = round(v.color.a * 255);
                if (tag < 128)
                {
                    // Travel towards -Z. Slip below the water before wrapping upstream.
                    float travel = frac(_Time.y * .35 + tag / 128);
                    float visible = smoothstep(.04, .26, min(travel, 1 - travel));
                    v.vertex.z -= (travel - .5) * 1.5;
                    v.color.rgb = lerp(float3(.46,.71,.69), v.color.rgb, visible);
                    v.vertex.y -= .022 * (1 - smoothstep(.04, .12, min(travel, 1 - travel)));
                }
                else if (tag < 255)
                {
                    // Only paddy highlights within 24 village units carry these tags.
                    v.vertex.x += .20 * sin(_Time.y * 1.45 + (tag - 128) * (6.283185 / 127));
                }
                // Both mountain and cedar meshes use the same elevation profile.
                // Leave the inner village alone and sample the original baked shadows.
                o.local=v.vertex.xyz;
                if (_Backdrop > .5)
                {
                    float ridge = smoothstep(43, 94, length(v.vertex.xz));
                    // Let the near slope fall away beyond the trees so it never
                    // rises into the office sightline at the widest zoom.
                    float towardCamera = dot(v.vertex.xz, UNITY_MATRIX_V[2].xz);
                    float height = lerp(.72, .30, ridge);
                    v.vertex.y *= lerp(height, .10, smoothstep(84,125,towardCamera));
                }
                o.world=mul(unity_ObjectToWorld,v.vertex).xyz;
                o.wn=UnityObjectToWorldNormal(v.normal);
                o.pos=UnityObjectToClipPos(v.vertex);
                o.normal=v.normal;
                if (_MovingVehicle > .5)
                {
                    o.local = mul(_WorldToVillage, mul(unity_ObjectToWorld, v.vertex)).xyz;
                    o.normal = normalize(mul((float3x3)_WorldToVillage, UnityObjectToWorldNormal(v.normal)));
                }
                o.rgb=v.color.rgb;
                float3 u=normalize(cross(float3(0,1,0),sunDir));
                float3 w=cross(sunDir,u);
                o.light=float3(dot(o.local,u)/96,dot(o.local,w)/96,dot(o.local,sunDir)/144)+0.5;
                return o;
            }
            half4 frag(v2f v):SV_Target
            {
                float3 uv=v.light;
                float facing=saturate(dot(v.normal,sunDir));
                float shade=0;
                float edge=1-smoothstep(.43,.49,max(abs(uv.x-.5),abs(uv.y-.5)));
                if(_WeekActive < .5 && edge>0 && facing>.001)
                {
                    float3 u=normalize(cross(float3(0,1,0),sunDir));
                    float3 w=cross(sunDir,u);
                    float2 slope=-float2(dot(v.normal,u),dot(v.normal,w))/max(.15,facing);
                    float2 pixel=uv.xy*_ValleySun_TexelSize.zw;
                    float2 center=floor(pixel)+.5;
                    float bias=.010/144;
                    [unroll] for(int a=-1;a<=1;a++)
                    [unroll] for(int b=-1;b<=1;b++)
                    {
                        float2 tap=center+float2(a,b);
                        float2 delta=(tap-pixel)*_ValleySun_TexelSize.xy;
                        float targetDepth=uv.z+dot(slope,delta)*(96.0/144.0);
                        float depth=tex2Dlod(_ValleySun,float4(tap*_ValleySun_TexelSize.xy,0,0)).r;
                        shade+=step(targetDepth+bias,depth)/9.0;
                    }
                }
                float3 lit=float3(.45,.49,.55)*(.86+.23*v.normal.y)+float3(.92,.775,.6)*facing*(1-shade*edge)*_Sun;
                if (_WeekActive > .5) lit=WeekDiffuse(v.world,normalize(v.wn));
                float3 color=pow(max(.001,v.rgb),2.2)*lit;
                color=color*(1.27+.22*color)/(1+.515*color);
                float foreground=smoothstep(8,75,dot(v.local.xz, UNITY_MATRIX_V[2].xz));
                float veil=smoothstep(12,135,length(v.local))*_Haze*lerp(.80,.25,foreground);
                color=lerp(color,(_WeekActive > .5 ? _WeekSky.rgb : float3(.611,.783,.828)),veil);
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
