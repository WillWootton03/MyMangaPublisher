Shader "My Manga Publisher/Wall Finish"
{
    Properties
    {
        [MainColor] _Color ("Wall color", Color) = (1,1,1,1)
        _GroutColor ("Grout color (tile only)", Color) = (0.9,0.89,0.84,1)
        _RepeatMetres ("Repeat width in metres", Range(0.1,8)) = 1.2
        [Toggle] _Rotate ("Quarter turn", Float) = 0
        [Enum(World,0,MeshUV,1)] _Mapping ("Texture coordinates", Float) = 0
        _Contrast ("Pattern contrast", Range(0,2)) = 1
        _Relief ("Surface relief", Range(0,2)) = 1
        _Sheen ("Sheen", Range(0,1)) = 0
        [NoScaleOffset] _MainTex ("Neutral texture", 2D) = "white" {}
        [NoScaleOffset] _DetailMap ("Relief RG and grout B", 2D) = "gray" {}
        _Offset ("Offset in repeats (X and Y)", Vector) = (0,0,0,0)
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" "Queue"="Geometry" }
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0
            #pragma multi_compile_instancing
            #pragma multi_compile_fog
            #include "UnityCG.cginc"
            #include "Assets/GameAssets/Environments/WeeklyLight.cginc"
            sampler2D _MainTex, _DetailMap;
            float _RepeatMetres, _Rotate, _Mapping, _Contrast, _Relief, _Sheen;
            float4 _Offset;
            UNITY_INSTANCING_BUFFER_START(Wall)
                UNITY_DEFINE_INSTANCED_PROP(float4, _Color)
                UNITY_DEFINE_INSTANCED_PROP(float4, _GroutColor)
            UNITY_INSTANCING_BUFFER_END(Wall)
            struct Varyings
            {
                float4 pos : SV_POSITION;
                float3 world : TEXCOORD0;
                float3 n : TEXCOORD1;
                float2 uv : TEXCOORD2;
                UNITY_FOG_COORDS(3)
                UNITY_VERTEX_INPUT_INSTANCE_ID
                UNITY_VERTEX_OUTPUT_STEREO
            };
            Varyings vert(appdata_base v)
            {
                Varyings o;
                UNITY_SETUP_INSTANCE_ID(v);
                UNITY_INITIALIZE_OUTPUT(Varyings,o);
                UNITY_TRANSFER_INSTANCE_ID(v,o);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
                o.pos = UnityObjectToClipPos(v.vertex);
                o.world = mul(unity_ObjectToWorld,v.vertex).xyz;
                o.n = UnityObjectToWorldNormal(v.normal);
                o.uv = v.texcoord.xy;
                UNITY_TRANSFER_FOG(o,o.pos);
                return o;
            }
            half4 frag(Varyings i) : SV_Target
            {
                UNITY_SETUP_INSTANCE_ID(i);
                float3 normal = normalize(i.n);
                float3 up = abs(normal.y) > .99 ? float3(0,0,1) : float3(0,1,0);
                float3 right = normalize(cross(normal, up));
                up = cross(right, normal);
                float2 metres = float2(dot(i.world, right),dot(i.world, up));
                float2 uv = (_Mapping > .5 ? i.uv : metres) / max(_RepeatMetres, .001);
                if (_Rotate > .5) { uv = float2(uv.y,-uv.x); }
                uv += _Offset.xy;
                float4 detail = tex2D(_DetailMap,uv);
                float neutral = tex2D(_MainTex,uv).r;
                float2 slope = (detail.rg*2-1)*_Relief;
                if (_Rotate > .5) slope = float2(-slope.y,slope.x);
                float3 n = normalize(normal + right*slope.x + up*slope.y);
                float3 tint = UNITY_ACCESS_INSTANCED_PROP(Wall,_Color).rgb;
                float3 grout = UNITY_ACCESS_INSTANCED_PROP(Wall,_GroutColor).rgb;
                float3 color = lerp(tint,grout,detail.b);
                #if !defined(UNITY_COLORSPACE_GAMMA)
                    color = LinearToGammaSpace(color);
                #endif
                // Keep the wall relief and glint aligned with the current light.
                float3 L = _WeekActive > .5 ? _WeekSun.xyz : normalize(float3(-.5,1,-.6));
                float light = .887 + .15*saturate(dot(n,L)) + .052*n.y;
                float3 view = unity_OrthoParams.w > .5 ? UNITY_MATRIX_V[2].xyz : normalize(_WorldSpaceCameraPos-i.world);
                float glint = pow(saturate(dot(n,normalize(L+view))),12.0);
                float pattern = max(.05,1.0 + (neutral-.86)*_Contrast);
                color *= pattern*light;
                if (_WeekActive > .5) color *= WeekIndoor(i.world,n);
                color += _Sheen*(1-detail.b)*(.018+.092*glint);
                #if !defined(UNITY_COLORSPACE_GAMMA)
                    color = GammaToLinearSpace(color);
                #endif
                half4 result = half4(color,1);
                UNITY_APPLY_FOG(i.fogCoord,result);
                return result;
            }
            ENDCG
        }
        UsePass "Hidden/My Manga Publisher/Office Sun Depth/CAMERADEPTH"
    }
    Fallback "Unlit/Texture"
}
