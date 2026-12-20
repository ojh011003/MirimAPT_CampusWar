Shader "Mirim/MenuWindowRain"
{
    Properties { _MainTex ("Window", 2D) = "black" {} }
    SubShader
    {
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" }
        Pass
        {
            Cull Off ZWrite Off ZTest Always
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);
            float _Selected;

            struct Varyings { float4 position : SV_POSITION; float2 uv : TEXCOORD0; };
            Varyings Vert(float3 position : POSITION, float2 uv : TEXCOORD0)
            {
                Varyings o;
                o.position = TransformObjectToHClip(position);
                o.uv = float2(uv.x, 1-uv.y);
                return o;
            }

            half3 SampleWindow(float2 p)
            {
                float2 uv = p / float2(1672,941);
                return SAMPLE_TEXTURE2D_LOD(_MainTex, sampler_MainTex, float2(uv.x,1-uv.y),0).rgb;
            }

            float Hash(float2 p)
            {
                float3 q = frac(p.xyx * float3(.1031,.1030,.0973));
                q += dot(q, q.yzx + 33.33);
                return frac((q.x+q.y)*q.z);
            }

            float Rain(float2 p, float speed)
            {
                p.x += p.y * .038;
                float column = floor(p.x / 8);
                float fall = _Time.y * speed * (.8 + .4 * Hash(float2(column,12)));
                float2 cell = float2(column, floor((p.y-fall)/160));
                float x = frac(p.x/8)*8 - 1 - 6*Hash(cell);
                float y = frac((p.y-fall)/160) - .7*Hash(cell+7);
                float streak = saturate(1-abs(x)*1.3) * saturate(1-abs(y-.10)*10);
                return streak * pow(Hash(cell+21), 3);
            }

            half4 Frag(Varyings i) : SV_Target
            {
                float2 p = i.uv * float2(1672,941);
                half3 color = SampleWindow(p);
                // Reuse the supplied lettering and move its original marker and rule.
                if (p.x < 450 && p.y > 480 && p.y < 691 && _Selected != 0)
                {
                    float row = floor((p.y-485)/68);
                    float localY = p.y-68*row;
                    float end = row == 1 ? 226 : 306;
                    if (_Selected < 0)
                        color = SampleWindow(float2(p.x, 430 + (p.y-480)*.2));
                    else if (p.x > 98 && p.x < 132 && abs(localY-519)<16)
                        color = SampleWindow(float2(p.x, row==_Selected ? localY : localY+68));
                    else if (p.x >= end && p.x < end+124 && abs(localY-519)<6)
                        color = SampleWindow(float2(p.x-end+306, row==_Selected ? localY : localY+68));
                    else if (p.x >= 137 && p.x < end && abs(localY-519)<25)
                    {
                        if (row == 0) color *= .52;
                        if (row == _Selected) color *= half3(1.95,1.8,1.55);
                    }
                }

                // Limit the falling drops to the glass above the sloping sill.
                if (p.x > 510)
                {
                    float glass = smoothstep(512,555,p.x) * (1-smoothstep(862,881,p.y+.066*p.x));
                    glass *= 1-smoothstep(1400,1500,p.x)*smoothstep(575,690,p.y);
                    float drops = Rain(p,780)*.15 + Rain(p*1.7+37,930)*.085;
                    color += half3(.72,.85,1)*drops*glass;
                }
                return half4(color,1);
            }
            ENDHLSL
        }
    }
}
