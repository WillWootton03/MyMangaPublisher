#ifndef OFFICE_WEEKLY_LIGHT
#define OFFICE_WEEKLY_LIGHT
float _WeekActive, _WeekShadows;
float4 _WeekSun, _WeekDirect, _WeekAmbient, _WeekSky;
// x = inverse span, y = inverse resolution, z = texel size in metres, w = depth range
float4 _WeekMap;
float4x4 _WeekView;
sampler2D _WeekDepth;

float WeekVisibility(float3 world, float3 n)
{
    if (_WeekShadows < .5) return 1;
    float3 viewPoint = mul(_WeekView,float4(world,1)).xyz;
    float2 uv = .5 + viewPoint.xy * _WeekMap.x;
    float edge = max(abs(uv.x-.5),abs(uv.y-.5));
    if (edge > .5) return 1;
    float3 normal = mul((float3x3)_WeekView,n);
    float2 slope = normal.xy / max(.18,abs(normal.z)) * sign(normal.z);
    float2 pixel = uv / _WeekMap.y;
    float2 center = floor(pixel)+.5;
    float sum = 0;
    // A separable tent gives continuous penumbra weights as the sun crosses a texel.
    [unroll] for(int y=-1;y<=1;y++)
    [unroll] for(int x=-1;x<=1;x++)
    {
        float2 tap = center + float2(x,y);
        float2 delta = tap-pixel;
        float2 weight = saturate(1.5-abs(delta));
        float receiver = -viewPoint.z + dot(slope,delta)*_WeekMap.z;
        float z = tex2Dlod(_WeekDepth,float4(tap*_WeekMap.y,0,0)).r * _WeekMap.w;
        sum += weight.x*weight.y*smoothstep(.012,.039,receiver-z);
    }
    return 1 - sum*.25*(1-smoothstep(.41,.49,edge));
}
float3 WeekDiffuse(float3 world, float3 n)
{
    float facing = saturate(dot(n,_WeekSun.xyz));
    float visibility = facing > .001 ? WeekVisibility(world,n) : 1;
    return _WeekAmbient.rgb * (.86+.23*n.y) + _WeekDirect.rgb * (_WeekSun.w*facing*visibility);
}
float3 WeekIndoor(float3 world, float3 normal)
{
    // Gentle indirect fill keeps the work surface legible at both ends of the week.
    float3 value = .26 + .67 * WeekDiffuse(world,normal);
    #ifdef UNITY_COLORSPACE_GAMMA
        value = sqrt(value);
    #endif
    return value;
}
#endif
