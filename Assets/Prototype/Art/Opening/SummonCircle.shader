Shader "MiddleSlash/SummonCircle"
{
    Properties
    {
        _BaseColor ("Color", Color) = (.35, .85, 1, 1)
        _Accent ("Acento", Color) = (.62, .42, 1, 1)
        _Progress ("Avance", Range(0, 1)) = 0
        _Visibility ("Visibilidad", Range(0, 1)) = 0
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent+2" "RenderType"="Transparent" }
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
            float Ticks(float angle, float radius, float count, float inner, float outer, float turn)
            {
                float cell = frac(angle * count / (2 * PI) + turn) - .5;
                return Line(cell * 2 * PI * radius / count, .005) * step(inner, radius) * step(radius, outer);
            }
            float Keyholes(float2 p, float count, float distance, float turn)
            {
                float angle = atan2(p.y, p.x) + turn;
                float sector = 2 * PI / count;
                angle -= sector * round(angle / sector);
                float2 local = length(p) * float2(cos(angle), sin(angle)) - float2(distance, 0);
                float head = length(local - float2(.022, 0)) - .034;
                float stem = max(abs(local.y) - (.012 + (.02 - local.x) * .12), max(local.x - .02, -local.x - .062));
                return 1 - smoothstep(0, fwidth(local.x) + .004, min(head, stem));
            }
            half4 Frag(Varyings input) : SV_Target
            {
                float2 p = input.uv;
                float radius = length(p), angle = atan2(p.y, p.x), time = _Time.y;
                float drawn = step(frac(angle / (2 * PI) + .25), _Progress);
                float rings = max(Line(radius - .94, .008), max(Line(radius - .88, .003), max(Line(radius - .62, .006), Line(radius - .34, .004)))) * drawn;
                float ticks = max(Ticks(angle, radius, 72, .885, .935, time * .3), Ticks(angle, radius, 12, .34, .62, -time * .12) * .5) * drawn;
                float glyphs = Keyholes(p, 9, .76, time * .16) * drawn;
                float petal = lerp(.36, .6, pow(abs(cos(angle * 4 - time * .2)), .6));
                float flower = Line(radius - petal, .005) * smoothstep(.4, 1, _Progress);
                float glow = exp(-abs(radius - .9) * 14) * .3 * drawn + exp(-radius * radius * 7) * .3 * _Progress;
                float light = max(max(rings, ticks), max(glyphs, flower)) + glow;
                half3 color = lerp(_BaseColor.rgb, _Accent.rgb, saturate(glyphs + flower * .7 + (1 - radius) * .4));
                return half4(color * 1.5, saturate(light) * _Visibility * smoothstep(1, .96, radius));
            }
            ENDHLSL
        }
    }
}
