Shader "Hidden/My Manga Publisher/Office Occlusion"
{
    SubShader
    {
        Cull Off ZWrite Off ZTest Always
        CGINCLUDE
        #include "UnityCG.cginc"
        UNITY_DECLARE_DEPTH_TEXTURE(_CameraDepthTexture);
        sampler2D _OfficeContactMask;

        float4 _WeekLens, _WeekCenter;

        float depthAt(float2 uv)
        {
            return LinearEyeDepth(SAMPLE_DEPTH_TEXTURE_LOD(_CameraDepthTexture,float4(uv,0,0)));
        }

        // Perspective view coordinates with positive distance along the camera axis.
        float3 viewPoint(float2 uv)
        {
            return float3((uv*2-1)/_WeekLens.xy,1)*depthAt(uv);
        }

        float4 contact(v2f_img i):SV_Target
        {
            float2 uv=i.uv;
            float3 p=viewPoint(uv);
            // Distant terrain is shaped for the viewing angle in the colour pass.
            // Limit small-scale contact shadows to the office and surrounding streets.
            float range=length(p-_WeekCenter.xyz)/_WeekCenter.w;
            if (range>=1.4 || p.z>=_ProjectionParams.z*.995) return float4(1,p.z,0,1);
            float2 px=1/_WeekLens.zw;
            float3 l=p-viewPoint(uv-float2(px.x,0)),r=viewPoint(uv+float2(px.x,0))-p;
            float3 b=p-viewPoint(uv-float2(0,px.y)),t=viewPoint(uv+float2(0,px.y))-p;
            // Use the shorter side so object silhouettes do not turn into dark outlines.
            float3 n=normalize(cross(abs(l.z)<abs(r.z)?l:r,abs(b.z)<abs(t.z)?b:t));
            if (dot(n,p)>0) n=-n;
            float radius=clamp(.55*abs(_WeekLens.y)*_WeekLens.w/(2*p.z),3,52);
            float angle=frac(52.982*frac(dot(floor(i.pos.xy),float2(.06711,.00584))))*6.283185;
            float2 dir=float2(cos(angle),sin(angle));
            float occ=0;
            [unroll] for(int j=0;j<12;j++)
            {
                float2 u=uv+dir*px*(1.5+radius*(j+.5)/12);
                float3 v=viewPoint(u)-p;
                float dist2=dot(v,v);
                float cosine=dot(n,v)*rsqrt(max(.000001,dist2));
                occ+=saturate(cosine-.085)*saturate(1-dist2/.42);
                dir=float2(-.73737*dir.x-.67549*dir.y,.67549*dir.x-.73737*dir.y);
            }
            float fade=smoothstep(2,7,radius)*(1-smoothstep(.85,1.4,range));
            return float4(1-fade*min(.31,occ*.125),p.z,0,1);
        }
        float4 composite(v2f_img i):SV_Target
        {
            float z=depthAt(i.uv);
            float2 total=0;
            [unroll] for(int y=-1;y<=1;y++)
            [unroll] for(int x=-1;x<=1;x++)
            {
                float2 sampleUV=i.uv+float2(x,y)*(2/_WeekLens.zw);
                float2 tap=tex2D(_OfficeContactMask,sampleUV).rg;
                float w=1/(1+abs(tap.y-z)*24);
                total+=float2(tap.r,1)*w;
            }
            return float4(lerp(1,total.x/max(.001,total.y),saturate(total.y*2)).xxx,1);
        }
        ENDCG
        Pass
        {
            CGPROGRAM
            #pragma target 3.0
            #pragma vertex vert_img
            #pragma fragment contact
            ENDCG
        }
        Pass
        {
            Blend DstColor Zero
            ColorMask RGB
            CGPROGRAM
            #pragma target 3.0
            #pragma vertex vert_img
            #pragma fragment composite
            ENDCG
        }
    }
}
