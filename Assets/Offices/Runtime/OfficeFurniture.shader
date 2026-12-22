Shader "My Manga Publisher/Office Furniture"
{
    Properties
    {
        [HideInInspector] _DisplayTex ("Computer screen", 2D) = "white" {}
        [HideInInspector] _UseDisplay ("Use screen", Float) = 0
        [HideInInspector] _SurfaceTint ("Base color", Color) = (1,1,1,1)
        _BlockedTint ("Invalid placement tint", Color) = (1, 0.35, 0.40, 0.40)
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" }
        CGINCLUDE
        #include "UnityCG.cginc"
        #include "Assets/GameAssets/Environments/WeeklyLight.cginc"
        float2 _OfficeOutlineOffset;
        half4 _OfficeOutlineColor;
        half4 _OpeningPreview;
        float _Blocked;

        // Pull both the preview and its rim in front of the wall or blocking item.
        // Moving along the viewing ray keeps them registered to the same footprint.
        float4 previewPosition(float4 vertex)
        {
            float3 view = UnityObjectToViewPos(vertex);
            float bias = 2.0 * _Blocked + .45 * step(.001, _OpeningPreview.a);
            view.xy *= 1.0 + (1.0 - unity_OrthoParams.w) * bias / view.z;
            view.z += bias;
            return mul(UNITY_MATRIX_P, float4(view, 1));
        }

        float4 maskVert(appdata_base v) : SV_POSITION
        {
            return UnityObjectToClipPos(v.vertex);
        }

        float4 rimVert(appdata_base v) : SV_POSITION
        {
            float4 clip = previewPosition(v.vertex);
            float pixels = clamp(_ScreenParams.y / 600.0, 1.25, 2.0);
            clip.xy += _OfficeOutlineOffset * (2 * pixels / _ScreenParams.xy) * clip.w;
            return clip;
        }

        half4 rimFrag() : SV_Target { return _OfficeOutlineColor; }
        #include "OfficeSurfaces.cginc"
            sampler2D _DisplayTex;
            // -1 = texture × vertex colors, 0 = vertex colors, 1 = texture, 2 = opening.
            float _UseDisplay;
            float3 _Desktop;
            half4 _BlockedTint, _SurfaceTint;
            struct Varyings
            {
                float4 position : SV_POSITION;
                half3 color : TEXCOORD0;
                float3 local : TEXCOORD1;
                float2 uv : TEXCOORD2;
                float3 world : TEXCOORD3;
                float3 wn : TEXCOORD4;
                half2 finish : TEXCOORD5;
            };

            // The optimized office GLBs carry their palette in linear COLOR_0.
            Varyings vert(appdata_full v)
            {
                Varyings o;
                o.position = previewPosition(v.vertex);
                o.local = v.vertex.xyz;
                o.uv = v.texcoord.xy;
                float3 n = UnityObjectToWorldNormal(v.normal);
                o.world = mul(unity_ObjectToWorld,v.vertex).xyz;
                o.wn = n;
                o.finish = SurfaceFinish(v.color.rgb);
                float light = 0.48 + 0.25 * n.y + 0.38 * saturate(dot(n, normalize(float3(-0.5, 1, -0.6))));
                if (_WeekActive > .5) light = .88;
                o.color = _UseDisplay > 1.5 ? (0.84 + .12 * n.y + .08 * n.x + .04 * n.z).xxx : v.color.rgb * _SurfaceTint.rgb * light;
                #ifdef UNITY_COLORSPACE_GAMMA
                    o.color = LinearToGammaSpace(o.color);
                #endif
                return o;
            }

            half4 frag(Varyings i) : SV_Target
            {
                if (_WeekActive > .5) i.color *= WeekIndoor(i.world,i.wn);
                if (_UseDisplay > 1.5)
                {
                    half3 paint = tex2D(_DisplayTex, i.uv).rgb * i.color;
                    half4 tint = _Blocked > 0 ? _BlockedTint : _OpeningPreview;
                    return half4(lerp(paint, tint.rgb, tint.a), 1);
                }
                if (_UseDisplay < 0) i.color *= tex2D(_DisplayTex, i.uv).rgb;
                else if (_UseDisplay > 0) i.color = tex2D(_DisplayTex, i.uv).rgb;
                half3 color = i.color;
                if (_Desktop.z > 0) color = DesktopFinish(color, i.local, _Desktop);
                if (i.finish.x > 0 && _UseDisplay <= 0)
                    color = SoftFinish(color, i.wn, i.finish);
                color = lerp(color, _BlockedTint.rgb, _BlockedTint.a * _Blocked);
                return half4(color, 1);
            }

        half4 carryFrag(Varyings i) : SV_Target
        {
            half3 base = frag(i).rgb;
            half3 blue = lerp(base, half3(.12,.43,.88), .46);
            return half4(lerp(blue, base, saturate(_Blocked)), .73);
        }
        ENDCG

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            ENDCG
        }
        // Pre-fill depth to tint only the nearest face, even on multipart kits.
        Pass
        {
            Name "CarryDepth"
            Tags { "LightMode"="CarryDepth" }
            ColorMask 0
            ZWrite On
            Stencil { Ref 1 WriteMask 1 Comp Always Pass Replace }
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            ENDCG
        }
        Pass
        {
            Name "CarryTint"
            Tags { "LightMode"="CarryTint" }
            ZWrite Off
            ZTest Equal
            Blend SrcAlpha OneMinusSrcAlpha
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment carryFrag
            ENDCG
        }

        // These passes run only for the renderer requested by OfficeGridPreview.
        // Mask its silhouette, then draw the shifted edges without painting over the material.
        Pass
        {
            Name "HoverMask"
            Tags { "LightMode"="HoverMask" }
            ColorMask 0
            ZWrite Off
            ZTest Always
            Stencil { Ref 1 WriteMask 1 Comp Always Pass Replace }
            CGPROGRAM
            #pragma vertex maskVert
            #pragma fragment rimFrag
            ENDCG
        }
        Pass
        {
            Name "HoverRim"
            Tags { "LightMode"="HoverRim" }
            ZWrite Off
            ZTest LEqual
            Stencil { Ref 1 ReadMask 1 Comp NotEqual }
            CGPROGRAM
            #pragma vertex rimVert
            #pragma fragment rimFrag
            ENDCG
        }
        UsePass "Hidden/My Manga Publisher/Office Sun Depth/CAMERADEPTH"
    }
}
