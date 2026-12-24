Shader "MiddleSlash/SummonFlash"
{
    Properties
    {
        _BaseColor ("Color", Color) = (.7, .95, 1, 1)
        _Accent ("Acento", Color) = (.6, .5, 1, 1)
        _Progress ("Avance", Range(0, 1)) = 0
        _Visibility ("Visibilidad", Range(0, 1)) = 0
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent+7" "RenderType"="Transparent" }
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
                float radius = length(p), angle = atan2(p.y, p.x);
                float spread = 1 - pow(1 - _Progress, 3);
                float ring = exp(-abs(radius - spread * .92) * lerp(30, 60, _Progress));
                float rays = pow(abs(sin(angle * 5 + 1.3)), 24) + pow(abs(sin(angle * 3 - .4)), 40);
                float burst = rays * exp(-radius * 3.2) * (1 - _Progress);
                float slash = exp(-abs(p.x * .75 + p.y * .66) * 60) * smoothstep(1, .1, radius) * (1 - _Progress);
                float heart = exp(-radius * radius * 26) * (1 - _Progress);
                half3 color = lerp(_Accent.rgb, _BaseColor.rgb, saturate(1 - radius + slash));
                return half4(color * 1.5, saturate(ring * .8 + burst + slash + heart * .7) * _Visibility * smoothstep(1, .9, radius));
            }
            ENDHLSL
        }
    }
}
