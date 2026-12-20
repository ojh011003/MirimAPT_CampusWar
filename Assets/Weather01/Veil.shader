Shader "Mirim/Weather/Veil" {
SubShader {Tags {"RenderPipeline"="UniversalPipeline" "Queue"="Transparent+85"}
Pass {
ZTest Always ZWrite Off Cull Off Blend SrcAlpha OneMinusSrcAlpha
HLSLPROGRAM
#pragma vertex vert
#pragma fragment frag
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"
float4 _MistTone,_WatchEye;
struct V{float4 p:SV_POSITION;};
V vert(float3 pos:POSITION){
 V o;o.p=float4(pos.xy,0.5,1);if(distance(_WatchEye.xyz,_WorldSpaceCameraPos)>.035)o.p.xy+=5;return o;
}
float hash(float2 q){float3 p=frac(q.xyx*.1031);p+=dot(p,p.yzx+33.33);return frac((p.x+p.y)*p.z);}
float noise(float2 q){float2 i=floor(q),f=frac(q);f=f*f*(3-2*f);return lerp(lerp(hash(i),hash(i+float2(1,0)),f.x),lerp(hash(i+float2(0,1)),hash(i+1),f.x),f.y);}
half4 frag(V i):SV_Target{
 float2 uv=GetNormalizedScreenSpaceUV(i.p);
 float depth=SampleSceneDepth(uv);
 #if !UNITY_REVERSED_Z
 depth=lerp(UNITY_NEAR_CLIP_VALUE,1,depth);
 #endif
 float3 v=ComputeWorldSpacePosition(uv,depth,UNITY_MATRIX_I_VP)-_WorldSpaceCameraPos;
 float dist=length(v);float3 dir=v/max(.001,dist);
 float3 mid=_WorldSpaceCameraPos+dir*min(11,dist*.54);
 float2 q=mid.xz*.12+mid.y*.07+float2(.029,.013)*_Time.y;
 float wind=.70+.42*noise(q)+.21*noise(q*2.53);
 float optical=max(0,dist-1.95)*_MistTone.a*wind;
 float fog=1-exp2(-optical*(.74+saturate(dist*.046)));
 float horizon=saturate(.96-dir.y*.86);
 float farSky=smoothstep(54,84,dist);
 float3 tone=_MistTone.rgb*(.71+.31*horizon)*lerp(1,.36+.53*horizon,farSky);
 // Fade across the ramp and basement stair without a hard height cut.
 float veilWeight=lerp(.18,.70,smoothstep(-1.75,.05,_WorldSpaceCameraPos.y));
 return half4(tone, min(.969,fog)*veilWeight*_WatchEye.w);
}
ENDHLSL
}}}
