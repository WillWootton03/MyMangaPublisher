Shader "My Manga Publisher/Office Grid"
{
    Properties
    {
        _Tile ("Floor", Color) = (0.94, 0.92, 0.85, 1)
        _Line ("Grid", Color) = (0.62, 0.66, 0.62, 1)
        _Major ("Five tile guides", Color) = (0.37, 0.48, 0.46, 1)
        _Cursor ("Hover", Color) = (0.08, 0.68, 0.61, 1)
        _Pin ("Selected", Color) = (0.95, 0.39, 0.16, 1)
        [HideInInspector] _FloorPatterns ("Floor patterns", 2DArray) = "" {}
        [HideInInspector] _ZoneMap ("Room colours", 2D) = "black" {}
        [HideInInspector] _RemoveZone ("Room under removal tool", Float) = 0
        [HideInInspector] _RoomMask ("Room preview", 2D) = "black" {}
        [HideInInspector] _Openings ("Stair openings", 2D) = "black" {}
        [HideInInspector] _FloorMap ("Floor finishes", 2D) = "black" {}
        [HideInInspector] _StairDrop ("Distance to floor below", Float) = 0
        [HideInInspector] _StairGrid ("Lower floor size and origin", Vector) = (0,0,0,0)
        [HideInInspector] _Wall ("Wall display", Float) = 0
        [HideInInspector] _ShowGrid ("Show build guides", Float) = 0
        [HideInInspector] _Hover ("Hover cell", Vector) = (-1,-1,0,0)
        [HideInInspector] _Selection ("Pinned cell", Vector) = (-1,-1,0,0)
        [HideInInspector] _HoverSeats ("Hovered chair rows", Vector) = (0,0,0,0)
        [HideInInspector] _SelectionSeats ("Selected chair rows", Vector) = (0,0,0,0)
        [HideInInspector] _ChairFacing ("Chair center and facing", Vector) = (0,0,0,0)
        [HideInInspector] _Blocked ("Placement blocked", Float) = 0
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" }
        Pass
        {
            // Mark the office silhouette for weather even behind furniture. Hover uses bit 0.
            Stencil { Ref 2 WriteMask 2 Comp Always Pass Replace ZFail Replace }
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.5
            #include "UnityCG.cginc"
            #include "Assets/GameAssets/Environments/WeeklyLight.cginc"

            float4 _Tile, _Line, _Major, _Cursor, _Pin;
            float4 _Hover, _Selection, _ChairFacing;
            float4 _HoverSeats, _SelectionSeats;
            float _Blocked, _Wall, _StairDrop, _ShowGrid;
            float4 _StairGrid;
            UNITY_DECLARE_TEX2DARRAY(_FloorPatterns);
            sampler2D _FloorMap, _RoomMask, _Openings, _ZoneMap;
            float _RemoveZone;
            float4 _FloorSettings; // repeat in metres, guide opacity, painting, room wall inset
            float4 _FloorBrush;
            struct Varyings
            {
                float4 position : SV_POSITION;
                float3 local : TEXCOORD0;
                float2 size : TEXCOORD1;
                float3 normal : TEXCOORD2;
                float3 world : TEXCOORD3;
                float3 wn : TEXCOORD4;
            };
            Varyings vert(appdata_base v)
            {
                Varyings o;
                o.position = UnityObjectToClipPos(v.vertex);
                o.local = v.vertex.xyz;
                o.world = mul(unity_ObjectToWorld,v.vertex).xyz;
                o.wn = UnityObjectToWorldNormal(v.normal);
                o.size = float2(length(unity_ObjectToWorld._m00_m10_m20), length(unity_ObjectToWorld._m02_m12_m22));
                o.normal = v.normal;
                if (_StairDrop > 0)
                {
                    // Keep the opening's screen outline, but draw at the depth and
                    // grid coordinates of the floor below, behind the stair treads.
                    float3 world = mul(unity_ObjectToWorld, v.vertex).xyz;
                    float3 toEye = lerp(_WorldSpaceCameraPos - world, UNITY_MATRIX_V[2].xyz, unity_OrthoParams.w);
                    world -= toEye * (_StairDrop / max(toEye.y, 0.0001));
                    o.position = UnityWorldToClipPos(world);
                    o.size = _StairGrid.xy;
                    o.local.xz = (world.xz - _StairGrid.zw) / o.size - 0.5;
                    o.normal = float3(0, 1, 0);
                }
                return o;
            }

            // Signed distance to the nearest grid line in screen pixels.
            float gridLine(float2 p, float period, float2 pixel, float thickness)
            {
                float2 d = abs(frac(p / period + 0.5) - 0.5) * period / pixel;
                return saturate(thickness + 0.5 - min(d.x, d.y));
            }
            // Only extend a side within the table's original span. The four
            // diagonal corners stay free, and shared edges get no inner border.
            float4 withSeatRows(float2 cell, float4 area, float4 rows)
            {
                if (!any(rows)) return area;
                float2 span = step(area.xy, cell) * (1 - step(area.xy + area.zw, cell));
                return float4(area.xy - rows.xy * span.yx, area.zw + (rows.xy + rows.zw) * span.yx);
            }

            float4 frag(Varyings i) : SV_Target
            {
                // Shared grid palette. The top cap remains visible in plan view.
                if (_Wall > 0)
                {
                    float3 paint = _Tile.rgb;
                    if (_WeekActive > .5) paint *= WeekIndoor(i.world,i.wn);
                    if (_Wall > 1) paint = _Wall == 2 ? _Cursor.rgb :
                        (_Wall == 3 ? float3(0.95, 0.17, 0.14) : _Pin.rgb);
                    if (i.normal.y > 0.5)
                        return float4(_Wall == 1 ? _Major.rgb * .68 : paint, 1);
                    float shade = .84 + .09 * i.normal.x + .03 * i.normal.z;
                    if (_Wall == 1 && (i.local.y < .065 || i.local.y > .94)) paint = _Major.rgb;
                    return float4(paint * shade, 1);
                }
                if (i.normal.y < 0.5)
                {
                    float3 side = lerp(float3(0.40,0.26,0.19),float3(0.76,0.53,0.34), i.local.y + 0.5);
                    return float4(side * (0.86 + 0.12 * i.normal.x), 1);
                }
                float2 p = (i.local.xz + 0.5) * i.size;
                float2 pixel = max(fwidth(p), 0.0001);
                float2 cell = floor(p);
                float4 hoverArea = withSeatRows(cell, _Hover, _HoverSeats);
                bool hovered = all(cell >= hoverArea.xy) && all(cell < hoverArea.xy + hoverArea.zw);
                bool painting = _FloorSettings.z > 0;
                bool room = _FloorSettings.w > 0;
                float4 tileUV = float4((cell + 0.5) / i.size, 0, 0);
                // Preserve the finish under the stairwell for a move or undo.
                clip(0.5 - tex2Dlod(_Openings, tileUV).r);
                float4 edges = 0;
                if (room)
                {
                    edges = tex2Dlod(_RoomMask, tileUV);
                    hovered = edges.r > 0;
                }
                float3 surface = _Tile.rgb;
                float opacity = 1;
                if (_FloorSettings.x > 0)
                {
                    float4 finish = tex2Dlod(_FloorMap, tileUV);
                    if (painting && hovered) finish = _FloorBrush;
                    // Use continuous floor coordinates so patterns line up across strokes.
                    float slice = round(finish.a * 255) - 1;
                    if (slice >= 0)
                    {
                        float2 uv = p / _FloorSettings.x;
                        surface = UNITY_SAMPLE_TEX2DARRAY(_FloorPatterns, float3(uv, slice)).rgb;
                        if (any(finish.rgb < 0.999))
                        {
                            float light = dot(surface, float3(0.299, 0.587, 0.114));
                            surface = lerp(surface, saturate(finish.rgb * (0.38 + 0.9 * light)), 0.88);
                        }
                        opacity = _FloorSettings.y;
                    }
                }
                if (_WeekActive > .5 && _StairDrop <= 0) surface *= WeekIndoor(i.world,float3(0,1,0));
                // Keep painted finishes and stair cutouts even when guides are hidden.
                if (_ShowGrid < 0.5 && _StairDrop <= 0) return float4(surface, 1);
                if (_ShowGrid > .5 && !painting && _StairDrop <= 0)
                {
                    float4 zone = tex2Dlod(_ZoneMap, tileUV);
                    if (zone.a > 0)
                    {
                        bool removing = _RemoveZone > 0 && abs(zone.a * 255 - _RemoveZone) < .5;
                        surface = lerp(surface, removing ? float3(.95,.08,.06) : zone.rgb, removing ? .78 : .57);
                        opacity = max(opacity, .52);
                    }
                }
                float3 color = surface;
                color = lerp(color, _Line.rgb, gridLine(p, 1, pixel, 0.52));
                color = lerp(color, _Major.rgb, gridLine(p, 5, pixel, 0.83));
                float2 edge = min(p, i.size - p) / pixel;
                color = lerp(color, _Major.rgb, saturate(2.5 - min(edge.x,edge.y)));

                color = lerp(surface, color, opacity * _ShowGrid);
                if (_StairDrop > 0)
                {
                    // Dim the lower level and fade the far boundary in shallow views.
                    float inside = saturate(min(min(p.x, p.y), min(i.size.x - p.x, i.size.y - p.y)) + 0.5);
                    return float4(lerp(_Major.rgb * .45, color * .54, inside), 1);
                }
                float4 selectedArea = withSeatRows(cell, _Selection, _SelectionSeats);
                bool pinned = all(cell >= selectedArea.xy) && all(cell < selectedArea.xy + selectedArea.zw);
                if (pinned || hovered)
                {
                    float4 area = pinned ? selectedArea : hoverArea;
                    float3 accent = pinned ? _Pin.rgb : lerp(_Cursor.rgb, float3(0.95,0.17,0.14), _Blocked);
                    float2 inset = min(p - area.xy, area.xy + area.zw - p) / pixel;
                    float border = saturate(2.5 - min(inset.x,inset.y));
                    if (room)
                    {
                        // Follow the room's actual outline, including interior cutouts.
                        float4 distances = float4(frac(p), 1 - frac(p)) - _FloorSettings.w;
                        float4 rim = step(0.5, edges) * saturate(2.5 - distances / pixel.xyxy);
                        border = max(max(rim.x, rim.y), max(rim.z, rim.w));
                    }
                    color = lerp(color, accent, painting ? border : lerp(pinned ? 0.58 : 0.36, 1, border));
                }
                // Draw a small triangle on the forward edge of the active chair's cell.
                float2 direction = _ChairFacing.zw;
                float2 delta = p - _ChairFacing.xy;
                float front = dot(delta, direction);
                float side = abs(dot(delta, float2(-direction.y, direction.x)));
                float d = min(front - 0.285, 0.46 - front - side);
                float arrow = saturate(0.5 + d / max(pixel.x, pixel.y));
                color = lerp(color, float3(0.06, 0.16, 0.18), arrow);
                return float4(color, 1);
            }
            ENDCG
        }
        UsePass "Hidden/My Manga Publisher/Office Sun Depth/CAMERADEPTH"
    }
}
