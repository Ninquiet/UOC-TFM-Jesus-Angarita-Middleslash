Shader "MiddleSlash/CalmGround"
{
    Properties
    {
        _BaseColor ("Reposo", Color) = (.42, .88, 1, 1)
        _FullColor ("Calma completa", Color) = (1, .86, .52, 1)
        _Extent ("Radio total / radio del area", Float) = 1.7
        _Invitation ("Invitacion", Range(0, 1)) = 1
        _Presence ("Presencia", Range(0, 1)) = 0
        _Charge ("Calma", Range(0, 1)) = 0
        _Bloom ("Florecimiento", Range(0, 1)) = 0
        _Visibility ("Visibilidad", Range(0, 1)) = 1
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent" "RenderType"="Transparent" }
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
                float _Extent, _Invitation, _Presence, _Charge, _Bloom, _Visibility;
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
            float Stroke(float distance, float width)
            {
                float soft = fwidth(distance) + .004;
                return 1 - smoothstep(width - soft, width + soft, abs(distance));
            }
            float Lotus(float radius, float angle, float petals, float turn, float inner, float outer)
            {
                float edge = lerp(inner, outer, pow(abs(cos(angle * petals * .5 + turn)), .7));
                float body = (1 - smoothstep(edge - .02, edge + .02, radius)) * smoothstep(0, edge, radius);
                return saturate(Stroke(radius - edge, .022) + body * .38);
            }
            float Chevrons(float2 position, float travel)
            {
                float angle = atan2(position.y, position.x);
                float quarter = PI * .5;
                float local = angle - quarter * round(angle / quarter);
                float2 p = length(position) * float2(cos(local), sin(local));
                float tip = lerp(1.52, 1.16, travel);
                return Stroke(p.x - tip - abs(p.y) * .9, .034) * step(abs(p.y), .15) * sin(travel * PI);
            }
            half4 Frag(Varyings input) : SV_Target
            {
                float2 p = input.uv;
                float radius = length(p), angle = atan2(p.y, p.x), time = _Time.y;
                float breath = .5 + .5 * sin(time * 1.6);
                float inside = 1 - smoothstep(.97, 1, radius);
                float fill = inside * (.1 + .08 * breath * _Invitation + .06 * _Presence + .12 * _Charge) * (.6 + radius * .9);
                float grown = 1 + _Charge * .12;
                float flower = Lotus(radius / grown, angle, 8, time * .12, .34, .82) * .8 + Lotus(radius / grown, angle, 8, 1.57 - time * .12, .2, .55) * .6;
                flower = saturate(flower) * inside * (.4 + .5 * max(_Charge, _Presence * .5));
                float rim = Stroke(radius - 1, .018) * (.65 + .35 * breath);
                float turn = frac(.25 - angle / (2 * PI));
                float progress = Stroke(radius - 1.075, .034) * step(turn, _Charge) * _Presence;
                float track = Stroke(radius - 1.075, .034) * .22 * _Presence;
                float waves = 0;
                for (int i = 0; i < 3; i++)
                {
                    float travel = frac(time * .3 + i / 3.0);
                    waves += Stroke(radius - lerp(_Extent - .05, 1.02, travel), .012) * sin(travel * PI);
                }
                float call = (waves * .5 + Chevrons(p, frac(time * .55)) + Chevrons(p, frac(time * .55 + .5))) * _Invitation;
                float burst = Stroke(radius - lerp(.2, _Extent - .06, _Bloom), .05 * (1 - _Bloom)) * step(.001, _Bloom) * (1 - _Bloom);
                float alpha = saturate(max(fill + flower * (1 - fill), max(max(rim, max(progress, track)), max(call * .85, burst))));
                half3 color = lerp(_BaseColor.rgb, _FullColor.rgb, saturate(max(_Charge * _Charge, progress)));
                color = lerp(color, 1, saturate(burst + flower * .55 + rim * .25 + progress * .2));
                return half4(color, alpha * _Visibility);
            }
            ENDHLSL
        }
    }
}
