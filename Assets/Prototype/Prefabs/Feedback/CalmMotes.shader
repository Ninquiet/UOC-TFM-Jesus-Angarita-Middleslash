Shader "MiddleSlash/CalmMotes"
{
    Properties
    {
        _BaseColor ("Serenidad", Color) = (.6, .94, 1, 1)
        _FullColor ("Calma completa", Color) = (1, .88, .58, 1)
        _Reach ("Radio", Float) = 2.4
        _Height ("Altura", Float) = 1.9
        _Size ("Tamano", Float) = .13
        _Flow ("Avance", Float) = 0
        _Calm ("Calma", Range(0, 1)) = 0
        _Visibility ("Visibilidad", Range(0, 1)) = 0
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent+4" "RenderType"="Transparent" }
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
                float _Reach, _Height, _Size, _Flow, _Calm, _Visibility;
            CBUFFER_END
            struct Attributes { float4 positionOS : POSITION; float2 corner : TEXCOORD0; float2 seed : TEXCOORD1; };
            struct Varyings { float4 positionCS : SV_POSITION; float2 corner : TEXCOORD0; half4 color : COLOR; };
            Varyings Vert(Attributes input)
            {
                float unrest = pow(1 - _Calm, 1.4);
                float life = frac(input.seed.x + _Flow * .22);
                float angle = input.seed.y * 2 * PI + _Flow * .45 + life * 2.6;
                float shake = sin(_Flow * 9 + input.seed.y * 40) * unrest * .3;
                float reach = lerp(_Reach, .35, smoothstep(0, 1, life)) + shake;
                float3 position = float3(cos(angle) * reach, .08 + _Height * life * life + shake * .4, sin(angle) * reach);
                float size = _Size * (.6 + .8 * input.seed.x) * sin(life * PI);
                float3 world = TransformObjectToWorld(position);
                world += (UNITY_MATRIX_V[0].xyz * input.corner.x + UNITY_MATRIX_V[1].xyz * input.corner.y) * size;
                half3 prism = .62 + .38 * cos(input.seed.y * 6.28 + float3(0, 2.1, 4.2));
                half3 tone = lerp(prism, _BaseColor.rgb, smoothstep(.1, .6, _Calm));
                Varyings output;
                output.positionCS = TransformWorldToHClip(world);
                output.corner = input.corner;
                output.color = half4(lerp(tone, _FullColor.rgb, smoothstep(.75, 1, _Calm)), _Visibility * lerp(.45, .9, _Calm));
                return output;
            }
            half4 Frag(Varyings input) : SV_Target
            {
                float distance = length(input.corner);
                float light = saturate(exp(-distance * distance * 9) + .25 * (1 - distance)) * step(distance, 1);
                return half4(input.color.rgb, input.color.a * light);
            }
            ENDHLSL
        }
    }
}
