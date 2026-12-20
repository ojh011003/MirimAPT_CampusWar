Shader "Mirim/InkBurn" {
Properties { _Progress("Burn",Range(0,1))=0 _Warp("Warp",Float)=0 }
SubShader {
 Tags { "Queue"="AlphaTest" }
 Pass {
 Cull Off
 HLSLPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "UnityCG.cginc"
 float _Progress, _Warp;
 struct V { float4 pos:SV_POSITION; float3 p:TEXCOORD0; };
 V vert(appdata_base a) {
 V o; a.vertex.x+=_Warp*sin(45*a.vertex.y+_Time.y*26)*sin(_Time.y*9); o.pos=UnityObjectToClipPos(a.vertex); o.p=mul(unity_ObjectToWorld,a.vertex).xyz; return o;
 }
 float hash(float3 p) { return frac(sin(dot(p,float3(17,71,113)))*4375.2); }
 float noise(float3 p) {
 float3 a=floor(p), f=frac(p); f=f*f*(3-2*f);
 float3 x=float3(1,0,0), y=x.zxy,z=x.yzx;
 return lerp(lerp(lerp(hash(a),hash(a+x),f.x),lerp(hash(a+y),hash(a+y+x),f.x),f.y),
 lerp(lerp(hash(a+z),hash(a+z+x),f.x),lerp(hash(a+y+z),hash(a+y+z+x),f.x),f.y),f.z);
 }
 float4 frag(V i):SV_Target {
 float d=.68*noise(i.p*4)+.24*noise(i.p*17)+.08*noise(i.p*60)+.01-_Progress*1.03;
 clip(d);
 return float4(lerp(float3(.009,.005,.007),float3(4,.21,.015),1-smoothstep(0,.075,d)),1);
 }
 ENDHLSL
 }
}
}

