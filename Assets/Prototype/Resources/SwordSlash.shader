Shader "MiddleSlash/SwordSlash"
{
    Properties
    {
        _BaseColor ("Color", Color) = (.45, .9, 1, 1)
        _Head ("Avance del corte", Range(0, 1)) = 1
        _Fade ("Desvanecimiento", Range(0, 1)) = 0
    }
    SubShader
    {
        Tags { "Queue"="Transparent+5" "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" }
        Pass
        {
            Blend One OneMinusSrcAlpha
            ZWrite Off
            Cull Off
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            CBUFFER_START(UnityPerMaterial)
                half4 _BaseColor;
                float _Head, _Fade;
            CBUFFER_END
            struct Attributes { float4 positionOS : POSITION; float2 uv : TEXCOORD0; };
            struct Varyings { float4 positionCS : SV_POSITION; float2 uv : TEXCOORD0; };
            Varyings Vert(Attributes input)
            {
                Varyings output;
                output.positionCS = TransformObjectToHClip(input.positionOS.xyz);
                output.uv = input.uv;
                return output;
            }
            half4 Frag(Varyings input) : SV_Target
            {
                float along = input.uv.x, across = input.uv.y;
                float tail = lerp(.12, .8, _Fade * _Fade);
                float span = saturate((along - tail) / max(.001, _Head - tail));
                float inside = step(tail, along) * step(along, _Head);
                float thickness = pow(saturate(sin(pow(span, 1.35) * PI)), .7) * (1 - _Fade * .55);
                float depth = (1 - across) / max(.001, thickness);
                float soft = fwidth(depth) + .02;
                float crescent = inside * (1 - smoothstep(1 - soft - .25, 1, depth));
                float rim = 1 - smoothstep(.1, .34, depth);
                float strands = .72 + .28 * sin(across * 46 + sin(along * 9) * 1.4);
                float body = lerp(strands * (1 - depth * .6), 1, rim);
                float alpha = saturate(crescent * body * 1.3) * (1 - smoothstep(.35, 1, _Fade)) * _BaseColor.a;
                half3 color = lerp(_BaseColor.rgb, 1, saturate(rim + .3));
                return half4(color * alpha, alpha * .8);
            }
            ENDHLSL
        }
    }
}
