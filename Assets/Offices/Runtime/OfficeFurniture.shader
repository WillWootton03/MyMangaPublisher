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
        float2 _OfficeOutlineOffset;
        half4 _OfficeOutlineColor;

        float4 maskVert(appdata_base v) : SV_POSITION
        {
            return UnityObjectToClipPos(v.vertex);
        }

        float4 rimVert(appdata_base v) : SV_POSITION
        {
            float4 clip = UnityObjectToClipPos(v.vertex);
            float pixels = clamp(_ScreenParams.y / 600.0, 1.25, 2.0);
            clip.xy += _OfficeOutlineOffset * (2 * pixels / _ScreenParams.xy) * clip.w;
            return clip;
        }

        half4 rimFrag() : SV_Target { return _OfficeOutlineColor; }
        ENDCG

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            sampler2D _DisplayTex;
            // -1 = texture × vertex colors, 0 = vertex colors, 1 = texture, 2 = opening.
            float _UseDisplay;
            half4 _OpeningPreview;
            float3 _Desktop;
            float _Blocked;
            half4 _BlockedTint, _SurfaceTint;
            struct Varyings
            {
                float4 position : SV_POSITION;
                half3 color : TEXCOORD0;
                float3 local : TEXCOORD1;
                float2 uv : TEXCOORD2;
            };

            // The optimized office GLBs carry their palette in linear COLOR_0.
            Varyings vert(appdata_full v)
            {
                Varyings o;
                // Draw the blocked preview in front of the occupied item, even on an exact overlap.
                // In perspective, move along the viewing ray so the preview stays registered
                // to its grid footprint when pulled forward.
                float3 view = UnityObjectToViewPos(v.vertex);
                // A preview must be visible over the wall before the opening is cut.
                float bias = 2.0 * _Blocked + .45 * step(.001, _OpeningPreview.a);
                view.xy *= 1.0 + (1.0 - unity_OrthoParams.w) * bias / view.z;
                view.z += bias;
                o.position = mul(UNITY_MATRIX_P, float4(view, 1));
                o.local = v.vertex.xyz;
                o.uv = v.texcoord.xy;
                float3 n = UnityObjectToWorldNormal(v.normal);
                float light = 0.48 + 0.25 * n.y + 0.38 * saturate(dot(n, normalize(float3(-0.5, 1, -0.6))));
                o.color = _UseDisplay > 1.5 ? (0.84 + .12 * n.y + .08 * n.x + .04 * n.z).xxx : v.color.rgb * _SurfaceTint.rgb * light;
                #ifdef UNITY_COLORSPACE_GAMMA
                    o.color = LinearToGammaSpace(o.color);
                #endif
                return o;
            }

            half4 frag(Varyings i) : SV_Target
            {
                if (_UseDisplay > 1.5)
                {
                    half3 paint = tex2D(_DisplayTex, i.uv).rgb * i.color;
                    return half4(lerp(paint, _OpeningPreview.rgb, _OpeningPreview.a), 1);
                }
                if (_UseDisplay < 0) i.color *= tex2D(_DisplayTex, i.uv).rgb;
                else if (_UseDisplay > 0) i.color = tex2D(_DisplayTex, i.uv).rgb;
                if (_Desktop.z <= 0)
                    return half4(lerp(i.color, _BlockedTint.rgb, _BlockedTint.a * _Blocked), 1);

                // Outline the desktop and mark the front edge so half turns are visible from above.
                float2 inset = _Desktop.xy - abs(i.local.xz);
                float2 pixels = inset / max(fwidth(i.local.xz), 0.0001);
                float rim = saturate(1.45 - min(pixels.x, pixels.y));
                float mark = step(abs(i.local.x), 0.15) * step(_Desktop.y - 0.12, i.local.z);
                float top = step(_Desktop.z - 0.02, i.local.y);
                // Keep the grain in desk space, including during rotation. Fade fine detail at a distance.
                float2 wood = i.local.xz;
                float layer = wood.y * 42.0 + 1.35 * sin(wood.x * 3.4 + wood.y * 8.0)
                              + 0.4 * sin(wood.x * 9.0 - wood.y * 6.0);
                float grain = 0.085 * sin(layer) + 0.045 * sin(layer * 2.21) * saturate(1 - fwidth(layer) / 2);
                half3 finish = i.color * (1 + top * grain * saturate(1 - fwidth(layer) / 4));
                half3 color = lerp(finish, half3(0.13, 0.24, 0.26), top * max(0.85 * rim, mark));
                color = lerp(color, _BlockedTint.rgb, _BlockedTint.a * _Blocked);
                return half4(color, 1);
            }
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
    }
}
