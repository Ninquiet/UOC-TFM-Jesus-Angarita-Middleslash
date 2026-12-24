Shader "MiddleSlash/CalmAura"
{
    Properties
    {
        _BaseColor ("Serenidad", Color) = (.42, .88, 1, 1)
        _FullColor ("Calma completa", Color) = (1, .86, .52, 1)
        _Extent ("Margen", Float) = 1.25
        _Flow ("Avance", Float) = 0
        _Calm ("Calma", Range(0, 1)) = 0
        _Settle ("Onda final", Range(0, 1)) = 0
        _Rest ("Reposo", Range(0, 1)) = 0
        _Petals ("Flor", Range(0, 1)) = 1
        _Visibility ("Visibilidad", Range(0, 1)) = 0
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent+3" "RenderType"="Transparent" }
        Pass
        {
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            Cull Off
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            CBUFFER_START(UnityPerMaterial)
                half4 _BaseColor;
                half4 _FullColor;
                float _Extent, _Flow, _Calm, _Settle, _Rest, _Petals, _Visibility;
            CBUFFER_END
            struct Attributes { float4 positionOS : POSITION; float2 uv : TEXCOORD0; };
            struct Varyings { float4 positionCS : SV_POSITION; float2 uv : TEXCOORD0; };
            Varyings Vert(Attributes input)
            {
                Varyings output;
                output.positionCS = TransformObjectToHClip(input.positionOS.xyz);
                output.uv = (input.uv - .5) * 2 * _Extent;
                return output;
            }
            float Stroke(float distance, float width, float feather)
            {
                float soft = fwidth(distance) + feather;
                return 1 - smoothstep(width, width + soft, abs(distance));
            }
            float Turbulence(float angle, float seed)
            {
                float folds = 1 - 4 * abs(frac(angle * 11 / (2 * PI) + seed * .31 + _Flow * .4) - .5);
                return folds * .5 + sin(angle * 17 - seed * 5 - _Flow * 6) * .3 + sin(angle * 5 + seed * 9 + _Flow * 3) * .35;
            }
            half4 Frag(Varyings input) : SV_Target
            {
                float2 p = input.uv;
                float radius = length(p), angle = atan2(p.y, p.x);
                float unrest = pow(1 - _Calm, 1.4);
                half3 prism = .62 + .38 * cos(angle * 2 + _Flow * 1.7 + float3(0, 2.1, 4.2));
                half3 tone = lerp(prism, _BaseColor.rgb, smoothstep(.1, .6, _Calm));
                tone = lerp(tone, _FullColor.rgb, max(smoothstep(.75, 1, _Calm), _Rest));
                float rings = 0;
                for (int i = 0; i < 4; i++)
                {
                    float travel = frac(_Flow * .5 + i * .25);
                    float target = lerp(1, .12, travel) + Turbulence(angle, i * 1.7) * unrest * .13 * (1 - travel * .6);
                    float width = lerp(.004, .012, _Calm);
                    float strength = smoothstep(0, .2, travel) * smoothstep(1, .65, travel);
                    float body = Stroke(radius - target, width, .008);
                    float wake = saturate(1 - abs(radius - target - .06) / .09) * .22 * _Calm;
                    rings = max(rings, (body + wake) * strength);
                }
                rings *= 1 - _Rest;
                float glow = exp(-radius * radius * 7) * lerp(.1, .5, _Calm);
                float edge = lerp(.12, .36, pow(abs(cos(angle * 3 + _Flow * .12)), .7)) * (.7 + .3 * _Rest);
                float petal = Stroke(radius - edge, .006, .01) + (1 - smoothstep(edge - .01, edge + .01, radius)) * smoothstep(0, edge, radius) * .4;
                petal = saturate(petal) * smoothstep(.55, 1, _Calm) * _Petals;
                float rest = Stroke(radius - .46 - .015 * sin(_Flow * 2), .005, .02) * _Rest * _Petals * .6;
                float release = Stroke(radius - lerp(.1, 1.18, 1 - pow(1 - _Settle, 2.2)), .012, .05) * step(.001, _Settle) * (1 - _Settle);
                float alpha = saturate(max(glow, max(rings * lerp(.75, .9, _Calm), max(petal * .8, max(rest, release)))));
                half3 color = lerp(tone, 1, saturate(petal * .45 + release * .6 + rings * .2 * _Calm));
                return half4(color, alpha * _Visibility);
            }
            ENDHLSL
        }
    }
}
