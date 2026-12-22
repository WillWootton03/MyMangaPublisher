#ifndef OFFICE_SURFACES_INCLUDED
#define OFFICE_SURFACES_INCLUDED

// Keep material response separate from the scene illumination. The workstation
// exports combine the original metal fittings and painted faces into one palette.
float2 _OfficeFinish; // base roughness, use workstation hardware palette
half2 SurfaceFinish(half3 palette)
{
    if (_OfficeFinish.y > .5)
    {
        // Silver, steel, aluminum and brass from the source desks and chairs (linear RGB).
        half3 rgb = round(palette * 255);
        if (all(rgb == half3(118,149,161)) || all(rgb == half3(30,45,60))) return half2(.42,.32);
        if (all(rgb == half3(90,115,122)) || all(rgb == half3(164,88,20))) return half2(.36,.38);
    }
    return half2(_OfficeFinish.x, 0);
}

half3 SoftFinish(half3 color, half3 normal, half2 finish)
{
    half roughness = finish.x;
    half metal = finish.y;
    half3 n = normalize(normal);
    // The long office camera is almost parallel across one piece of furniture.
    half3 view = UNITY_MATRIX_V[2].xyz;
    half facing = saturate(dot(n, view));
    half glancing = 1 - facing;
    half gloss = 1 - roughness;
    half3 reflection = reflect(-view, n);
    // Broad reflection across rolled surfaces. Higher roughness spreads it out
    // and lowers its peak. Scale by the lit color so shadows stay dark.
    half sky = saturate(.5 + .5 * reflection.y);
    half sheen = sky * lerp(sky * sky, 1, roughness);
    half falloff = glancing * glancing * glancing;
    half amount = (.045 + .18 * gloss) * sheen + (.10 + .32 * gloss) * falloff;
    amount += metal * (.42 * sheen + .28 * falloff);
    half3 glint = lerp(half3(1,.975,.935), saturate(color*1.5), metal);
    return color + amount * glint * sqrt(saturate(color)) * saturate(1 - color);
}

// Fine variation locked to the desktop. The two layers fade independently as
// their spacing approaches a pixel so the finish stays still during a zoom.
half3 DesktopFinish(half3 color, float3 local, float3 desktop)
{
    float2 p = local.xz;
    float2 edge = desktop.xy - abs(p);
    float inset = min(edge.x, edge.y);
    float top = smoothstep(desktop.z - .012, desktop.z - .002, local.y);
    float bend = sin(p.x * 3.3 + p.y * 9.0) + .35 * sin(p.x * 6.8 - p.y * 17.0);
    float phase = 118.0 * p.y + 1.3 * bend + .64 * sin(35.0 * p.y);
    float width = fwidth(phase);
    float grain = .013 * sin(phase) * (1 - smoothstep(.7, 2.8, width))
                + .008 * sin(phase * 3.21 + bend) * (1 - smoothstep(.2, .85, width));
    // A soft rolled edge, in model units rather than a constant screen-space outline.
    float lip = (1 - smoothstep(.0, .008, inset)) * (1 - smoothstep(.005, .02, fwidth(inset)));
    return color * (1 + top * (grain + .046 * lip));
}

#endif
