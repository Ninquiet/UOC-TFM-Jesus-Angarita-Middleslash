Shader "MiddleSlash/CalmLight"
{
    Properties
    {
        _BaseColor ("Reposo", Color) = (.42, .88, 1, 1)
        _FullColor ("Calma completa", Color) = (1, .86, .52, 1)
        _Strength ("Intensidad", Range(0, 1)) = .3
        _Charge ("Calma", Range(0, 1)) = 0
        _Visibility ("Visibilidad", Range(0, 1)) = 1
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
                half4 _BaseColor;
                half4 _FullColor;
                float _Strength, _Charge, _Visibility;
            CBUFFER_END
            struct Attributes { float4 positionOS : POSITION; };
            struct Varyings { float4 positionCS : SV_POSITION; float3 positionOS : TEXCOORD0; };
            Varyings Vert(Attributes input)
            {
                Varyings output;
                output.positionCS = TransformObjectToHClip(input.positionOS.xyz);
                output.positionOS = input.positionOS.xyz;
                return output;
            }
            half4 Frag(Varyings input) : SV_Target
            {
                clip(.49 - length(input.positionOS.xz) < 0 ? 1 : -1);
                float height = saturate(input.positionOS.y * .5 + .5);
                float angle = atan2(input.positionOS.z, input.positionOS.x);
                float shafts = .6 + .25 * sin(angle * 7 + _Time.y * .5) + .15 * sin(angle * 13 - _Time.y * .8);
                float fade = pow(1 - height, 2.2);
                half3 color = lerp(_BaseColor.rgb, _FullColor.rgb, _Charge * _Charge);
                return half4(color, fade * shafts * _Strength * (1 + _Charge * .8) * _Visibility);
            }
            ENDHLSL
        }
    }
}
