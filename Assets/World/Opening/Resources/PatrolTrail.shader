Shader "Mirim/Opening/PatrolTrail"
{
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent+25" "RenderType"="Transparent" }
        Pass
        {
            ZWrite Off
            ZTest LEqual
            Cull Off
            Blend SrcAlpha OneMinusSrcAlpha
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            struct Varyings {float4 position:SV_POSITION; float2 uv:TEXCOORD0;};
            Varyings Vert(float3 pos:POSITION, float2 uv:TEXCOORD0)
            {
                Varyings o;
                o.position=TransformObjectToHClip(pos);
                o.uv=uv;
                return o;
            }
            half4 Frag(Varyings i):SV_Target
            {
                float side=abs(i.uv.y-.5)*2;
                float along=i.uv.x;
                float aa=clamp(fwidth(side),.025,.22);
                float centre=1-smoothstep(.065,.095+aa,side);
                float offset=abs(frac((along+side*.22)/1.6)-.5)*1.6;
                float arrow=(1-smoothstep(.026,.046+min(.06,fwidth(along)),offset))*(1-smoothstep(.64,.79,side));
                float pulse=pow(saturate(.5+.5*cos(along*2.5-_Time.y*3.6)),4);
                float alpha=max(centre*.65,arrow)+.19*exp(-side*5);
                return half4(half3(1,.76,.32)*(.70+.38*pulse),saturate(alpha*(.8+.2*pulse)));
            }
            ENDHLSL
        }
    }
}
