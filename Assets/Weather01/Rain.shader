Shader "Mirim/Weather/Rain" {
Properties { _Cover("Roof heights",2D)="black"{} }
SubShader {Tags {"RenderPipeline"="UniversalPipeline" "Queue"="Transparent+22"}
Pass {
Cull Off ZWrite Off Blend SrcAlpha OneMinusSrcAlpha
HLSLPROGRAM
#pragma vertex vert
#pragma fragment frag
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
TEXTURE2D(_Cover);SAMPLER(sampler_Cover);
float4 _WatchEye,_Squall;
struct V{float4 p:SV_POSITION;float2 uv:TEXCOORD0;float4 data:TEXCOORD1;};
float ground(float2 xz){return SAMPLE_TEXTURE2D_LOD(_Cover,sampler_Cover,xz/80+.5,0).r;}
V vert(float3 seed:POSITION,float2 uv:TEXCOORD0,float2 extra:TEXCOORD1){
 V o;float3 eye=_WorldSpaceCameraPos;float t=_Time.y;
 float2 xz=seed.xz;
 float mode=extra.x;
 float radius=mode<.5?13:8;
 if(mode<1.5)xz=eye.xz+(frac((xz-eye.xz)/(2*radius)+.5)-.5)*radius*2;
 float3 right=UNITY_MATRIX_V[0].xyz;
 float3 world;float alpha=0;float speed=extra.y;
 float floorY=0;
 if(mode<.5){
 float k=frac(seed.y-t*speed*.075);
 float top=eye.y+6;
 float y=top-13*frac((top/13)-k);
 float2 wind=float2(.082,.026)*(1+.42*sin(t*.66));
 xz-=wind*y;
 floorY=ground(xz);
 float len=lerp(.088,.29,frac(seed.y*33))*(1+_Squall.y*.4);
 world=float3(xz.x,y,xz.y)+float3(-wind.x,1,-wind.y)*uv.y*len+right*uv.x*.011;
 alpha=lerp(.20,.62,frac(seed.y*61))*smoothstep(0,.66,y-floorY);
 }else if(mode<1.5){
 float a=frac(t*(1.32+speed*.067)+seed.y);
 floorY=ground(xz);
 float r=.012+.078*a;
 world=float3(xz.x,floorY+.014,xz.y)+float3(uv.x,0,uv.y)*r;
 alpha=.27*(1-a);
 if(frac(seed.y*21)>.58){
 world=float3(xz.x,floorY+.021+.073*sin(a*3.14159),xz.y)+right*uv.x*r*.64+float3(0,uv.y*.032,0);
 mode=3;alpha=.42*(1-a);}
 }else{
 float y=seed.y-frac(t*speed*.15+extra.y)*3.3;
 world=float3(xz.x,y,xz.y)+right*uv.x*.01+float3(0,uv.y*.083,0);alpha=.53*smoothstep(.04,.18,y);}
 float dist=distance(eye,world);
 alpha*=smoothstep(.45,1.6,dist)*(1-smoothstep(radius*.61,radius,dist))*_Squall.x;
 o.p=TransformWorldToHClip(world);
 if(alpha<.001||distance(_WatchEye.xyz,eye)>.035)o.p=float4(3,3,3,1);
 o.data=float4(alpha,mode,world.y-floorY,dist);o.uv=uv;return o;
}
half4 frag(V i):SV_Target{
 float a=i.data.x;float mode=i.data.y;float r=length(i.uv);
 if(mode>.5&&mode<1.5)a*=1-smoothstep(.035,.18,abs(r-.78));
 else if(mode>2.5)a*=smoothstep(.32,.71,abs(i.uv.x))*(1-smoothstep(.7,1,r));
 else{clip(i.data.z);a*=saturate(1-r)*saturate(1-abs(i.uv.x));}
 return half4(.51,.66,.75,a);
}
ENDHLSL
}}}
