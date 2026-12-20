Shader "Mirim/BathMirror"
{
 Properties { _RoomReflection("Room",2D)="black"{} _Reflecting("Live",Float)=0 }
 SubShader {
 Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" }
 Pass {
 HLSLPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 TEXTURE2D(_RoomReflection); SAMPLER(sampler_RoomReflection);
 CBUFFER_START(UnityPerMaterial)
 float _Reflecting;
 CBUFFER_END
 float4 vert(float3 p:POSITION):SV_POSITION {return TransformObjectToHClip(p);}
 half4 frag(float4 screen:SV_POSITION):SV_Target {
 float2 uv=GetNormalizedScreenSpaceUV(screen);
 uv.x=1-uv.x;
 half3 c=SAMPLE_TEXTURE2D(_RoomReflection,sampler_RoomReflection,uv).rgb;
 return half4(lerp(half3(.071,.099,.096),c*half3(.87,.94,.92)+.008,_Reflecting),1);
 }
 ENDHLSL
 }
 }
}