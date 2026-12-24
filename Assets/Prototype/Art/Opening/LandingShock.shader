Shader "MiddleSlash/LandingShock"
{
    Properties
    {
        _BaseColor ("Color", Color) = (.45, .9, 1, 1)
        _Accent ("Acento", Color) = (.66, .4, 1, 1)
        _Progress ("Avance", Range(0, 1)) = 0
        _Visibility ("Visibilidad", Range(0, 1)) = 0
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent+1" "RenderType"="Transparent" }
        Pass
        {
            Blend SrcAlpha One
            ZWrite Off
            Cull Off
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            CBUFFER_START(UnityPerMaterial)
                half4 _BaseColor, _Accent;
                float _Progress, _Visibility;
            CBUFFER_END
            struct Attributes { float4 positionOS : POSITION; float2 uv : TEXCOORD0; };
            struct Varyings { float4 positionCS : SV_POSITION; float2 uv : TEXCOORD0; };
            Varyings Vert(Attributes input)
            {
                Varyings output;
                output.positionCS = TransformObjectToHClip(input.positionOS.xyz);
                output.uv = input.uv * 2 - 1;
                return output;
            }
            float Hash(float value) { return frac(sin(value * 127.1 + 3.7) * 43758.5453); }
            float Line(float distance, float width)
            {
                float soft = fwidth(distance) + .002;
                return 1 - smoothstep(width, width + soft, abs(distance));
            }
            half4 Frag(Varyings input) : SV_Target
            {
                float2 p = input.uv;
                float radius = length(p), angle = atan2(p.y, p.x) / (2 * PI) + .5;
                float spread = 1 - pow(1 - _Progress, 4);
                float ring = exp(-abs(radius - spread * .95) * lerp(16, 46, spread)) * (1 - _Progress);
                float second = exp(-abs(radius - spread * .6) * 40) * (1 - _Progress) * .6;
                float cracks = 0;
                for (int i = 0; i < 11; i++)
                {
                    float seed = Hash(i + 3);
                    float heading = (i + seed * .7) / 11;
                    float bend = (sin(radius * (13 + seed * 9) + seed * 30) * .012 + sin(radius * 41 + seed * 11) * .005) * smoothstep(0, .3, radius);
                    float away = abs(frac(angle - heading - bend + .5) - .5) * 2 * PI * radius;
                    float length01 = radius / ((.45 + seed * .5) * spread + .001);
                    cracks = max(cracks, (exp(-away * 24) * .35 + Line(away, .011 * saturate(1 - length01))) * step(length01, 1) * (1 - length01 * .6));
                }
                float heart = exp(-radius * radius * 18) * (1 - _Progress);
                half3 color = lerp(_Accent.rgb, _BaseColor.rgb, saturate(cracks * 1.2 + ring));
                return half4(color * 1.6, saturate(ring + second + cracks + heart) * _Visibility * smoothstep(1, .92, radius));
            }
            ENDHLSL
        }
    }
}
