Shader "Hidden/My Manga Publisher/Floor Reveal"
{
    Properties
    {
        _MainTex ("Departing floor", 2D) = "white" {}
    }
    SubShader
    {
        Pass
        {
            ZWrite Off ZTest Always Cull Off
            Blend SrcAlpha OneMinusSrcAlpha
            CGPROGRAM
            #pragma vertex vert_img
            #pragma fragment frag
            #include "UnityCG.cginc"

            sampler2D _MainTex;
            float _Travel, _Direction;

            half4 frag(v2f_img i) : SV_Target
            {
                // Sweep a soft boundary past the camera. Only the narrow overlap
                // mixes rooms, so desks and walls stay legible through the move.
                const float feather = .14;
                float distance = _Direction > 0 ? 1 - i.uv.y : i.uv.y;
                float edge = lerp(-feather, 1 + feather, _Travel);
                half alpha = smoothstep(edge - feather, edge + feather, distance);
                return half4(tex2D(_MainTex, i.uv).rgb, alpha);
            }
            ENDCG
        }
    }
}
