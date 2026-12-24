Shader "MiddleSlash/SummonRift"
{
    Properties
    {
        _BaseColor ("Color", Color) = (.45, .9, 1, 1)
        _Accent ("Acento", Color) = (.7, .5, 1, 1)
        _Progress ("Avance", Range(0, 1)) = 0
        _Visibility ("Visibilidad", Range(0, 1)) = 0
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent+6" "RenderType"="Transparent" }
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
                float time = _Time.y, open = _Progress;
                float reach = saturate(1 - abs(p.y) / max(.001, open));
                float wound = pow(reach, .55) * lerp(.006, .055, open);
                float x = abs(p.x);
                float core = reach > 0 ? saturate(1 - x / max(.0005, wound)) : 0;
                float halo = exp(-max(0, x - wound) * 9) * pow(reach, .7) * .6;
                float strands = 0;
                for (int i = 0; i < 9; i++)
                {
                    float seed = Hash(i + 1), height = (Hash(i + 20) * 1.6 - .8) * open;
                    float life = frac(time * (.8 + seed) + seed * 7);
                    float path = p.y - height - sin(p.x * 5 + seed * 20 + time * 3) * .05;
                    strands += exp(-abs(path) * 130) * smoothstep(1 - life, 1.05 - life, 1 - x) * smoothstep(1.35 - life, 1 - life, 1 - x) * reach;
                }
                float flicker = .88 + .12 * sin(time * 31) * sin(time * 17);
                float light = (core * 1.6 + halo + strands * .8) * flicker * smoothstep(1, .7, x);
                half3 color = lerp(lerp(_Accent.rgb, _BaseColor.rgb, saturate(halo * 1.6)), 1, saturate(core * 1.5));
                return half4(color * 1.6, saturate(light) * _Visibility);
            }
            ENDHLSL
        }
    }
}
