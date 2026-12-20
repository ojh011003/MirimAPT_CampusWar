Shader "MirimAPT/Car Key Glow"
{
    Properties { _Focused ("Focused", Float) = 0 }
    SubShader
    {
        Tags { "RenderType"="Opaque" }
        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            float _Focused;
            struct Varyings
            {
                float4 position : SV_POSITION;
                float3 edges : TEXCOORD0;
                float shade : TEXCOORD1;
            };
            Varyings vert(appdata_full v)
            {
                Varyings o;
                o.position = UnityObjectToClipPos(v.vertex);
                o.edges = v.color.rgb;
                o.shade = saturate(dot(v.normal, normalize(float3(.4,.8,.25))));
                return o;
            }
            half4 frag(Varyings i) : SV_Target
            {
                float3 inner = smoothstep(0, max(fwidth(i.edges), .00001), i.edges);
                float edge = 1 - min(inner.x, min(inner.y, inner.z));
                float3 gold = float3(.48,.28,.065) * (.55 + .6 * i.shade);
                return half4(lerp(gold,float3(1.65,1.25,.58),edge * _Focused),1);
            }
            ENDHLSL
        }
    }
}
