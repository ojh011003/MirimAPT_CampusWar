Shader "Mirim/Weather/Pane" {
SubShader {Tags {"RenderPipeline"="UniversalPipeline" "Queue"="Transparent+10"}
Pass {
ZWrite Off Cull Off Blend SrcAlpha OneMinusSrcAlpha Offset -1,-1
HLSLPROGRAM
#pragma vertex vert
#pragma fragment frag
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
float4 _WatchEye;
struct V{float4 p:SV_POSITION;float3 world:TEXCOORD0;};
V vert(float3 p:POSITION){V o;o.world=TransformObjectToWorld(p);o.p=TransformWorldToHClip(o.world);return o;}
float hash(float v){return frac(sin(v)*43758.5453);}
half4 frag(V i):SV_Target{
 float dist=distance(i.world,_WorldSpaceCameraPos);clip(8-dist);
 float2 p=float2(i.world.x+i.world.z,i.world.y);
 float h=hash(floor(p.x*25));
 float x=frac(p.x*25)-.5;
 float y=frac(p.y*2+h*16+_Time.y*(.15+h*.35)+sin(_Time.y*1.7+h*6)*.04)-.5;
 x+=.065*sin(p.y*19+h*23);
 float trail=(1-smoothstep(.009,.074,abs(x)))*smoothstep(-.04,.03,y)*(1-smoothstep(.04,.45,y));
 float bead=1-smoothstep(.032,.14,length(float2(x,y*6)));
 float2 fine=frac(p*float2(68,57))-.5;
 float mist=(1-smoothstep(.01,.115,length(fine)))*hash(dot(floor(p*float2(68,57)),float2(1,33)));
 return half4(.49,.68,.74,(trail*.17+bead*.65+mist*.39)*(1-smoothstep(1,6,dist))*_WatchEye.w);
}
ENDHLSL
}}}
