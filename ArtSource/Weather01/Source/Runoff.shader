Shader "Mirim/Weather/Runoff"
{
 Properties { _RainMirror("Courtyard",2D)="black"{} }
 SubShader {
 Tags { "Queue"="Transparent-50" "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" }
 Pass {
 Blend SrcAlpha OneMinusSrcAlpha
 ZWrite Off
 ZTest LEqual
 Offset -1,-1
 HLSLPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 TEXTURE2D(_RainMirror); SAMPLER(sampler_RainMirror);
 struct V { float4 clipPos:SV_POSITION; float3 world:TEXCOORD0; };
 V vert(float3 vertex:POSITION) {
   V o; o.world=TransformObjectToWorld(vertex); o.clipPos=TransformWorldToHClip(o.world); return o;
 }
 float _MirimRainWeight; float hash(float2 p) {
   float3 q=frac(p.xyx*float3(.1031,.1030,.0973));
   q+=dot(q,q.yzx+33.33);return frac((q.x+q.y)*q.z);
 }
 float noise(float2 p){
   float2 i=floor(p),f=frac(p);f=f*f*(3-2*f);
   return lerp(lerp(hash(i),hash(i+float2(1,0)),f.x),lerp(hash(i+float2(0,1)),hash(i+1),f.x),f.y);
 }
 half4 frag(V i):SV_Target {
   clip(i.world.y+.015);
   float2 p=i.world.xz;
   float grain=noise(p*41);
   float damp=.53*noise(p*.85)+.26*noise(p*2.65)+.14*noise(p*7)+.07*grain;
   float pool=smoothstep(.478,.555,damp);
   float2 uv=GetNormalizedScreenSpaceUV(i.clipPos);
   uv.y=1-uv.y;
   float2 shift=float2(noise(p*7),noise(p*9+24))-.5;
      float2 ripple=0;
   [unroll]for(int j=0;j<2;j++){
    float2 cell=p*2.1+j*.5;
    float2 id=floor(cell);
    float seed=hash(id+13*j);
    float age=frac(_Time.y*(.83+seed*.75)+seed*19);
    float2 delta=frac(cell)-.5+(float2(seed,hash(id+77))-.5)*.29;
    float r=length(delta);
    float wave=r-age*.4;
    ripple+=delta/(r+.001)*sin(wave*102)*exp(-abs(wave)*28)*(1-age);
   }
   uv+=ripple*_MirimRainWeight*(.003+.016*pool);
   uv+=shift*lerp(.035,.006,pool)+(grain-.5)*.004;
   half3 reflection=SAMPLE_TEXTURE2D(_RainMirror,sampler_RainMirror,saturate(uv)).rgb;
   float graze=1-saturate(normalize(_WorldSpaceCameraPos-i.world).y);
   float a=lerp(.13,.68,pool)*(.72+.28*graze);
   return half4(reflection*lerp(.19,1.12,pool)*(.4+.75*graze),a);
 }
 ENDHLSL
 }
 }
}
