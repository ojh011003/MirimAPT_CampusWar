Shader "Mirim/NightMotes" {
SubShader {
 Tags { "Queue"="Transparent" "RenderType"="Transparent" }
 Pass {
 Blend SrcAlpha OneMinusSrcAlpha
 ZWrite Off Cull Off
 HLSLPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "UnityCG.cginc"
 struct V { float4 pos:SV_POSITION; float2 uv:TEXCOORD0; float4 color:COLOR; };
 V vert(appdata_full a) {
 V o; o.pos=UnityObjectToClipPos(a.vertex); o.uv=a.texcoord.xy*2-1; o.color=a.color; return o;
 }
 float4 frag(V i):SV_Target {
 float f=saturate(1-dot(i.uv,i.uv));
 return float4(i.color.rgb,i.color.a*f*f);
 }
 ENDHLSL
 }
}
}
