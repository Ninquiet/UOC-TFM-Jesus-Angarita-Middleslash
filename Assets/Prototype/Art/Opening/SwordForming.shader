Shader "MiddleSlash/SwordForming"
{
    Properties
    {
        _BaseColor ("Color", Color) = (.5, .5, .6, 1)
        _Energy ("Energia", Range(0, 1)) = 1
        _Reveal ("Formacion", Range(0, 1)) = 0
        _AxisOrigin ("Centro", Vector) = (0, 0, 0, 0)
        _Axis ("Eje", Vector) = (0, 0, 1, 0)
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="AlphaTest" "RenderType"="TransparentCutout" }
        Pass
        {
            Cull Off
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            CBUFFER_START(UnityPerMaterial)
                half4 _BaseColor;
                float _Energy, _Reveal;
                float4 _AxisOrigin, _Axis;
            CBUFFER_END
            struct Attributes { float4 positionOS : POSITION; float3 normalOS : NORMAL; };
            struct Varyings { float4 positionCS : SV_POSITION; float3 positionWS : TEXCOORD0; float3 normalWS : TEXCOORD1; };
            Varyings Vert(Attributes input)
            {
                Varyings output;
                output.positionWS = TransformObjectToWorld(input.positionOS.xyz);
                output.positionCS = TransformWorldToHClip(output.positionWS);
                output.normalWS = TransformObjectToWorldNormal(input.normalOS);
                return output;
            }
            half4 Frag(Varyings input) : SV_Target
            {
                float3 offset = input.positionWS - _AxisOrigin.xyz;
                float along = abs(dot(offset, _Axis.xyz));
                float weave = sin(offset.x * 37 + _Time.y * 5) * sin(offset.y * 31 - _Time.y * 4) * sin(offset.z * 35) * .07;
                float remaining = _Reveal * 1.25 - along + weave;
                clip(remaining);
                float3 normal = normalize(input.normalWS);
                float3 toward = normalize(GetWorldSpaceViewDir(input.positionWS));
                Light sun = GetMainLight();
                float shade = .45 + .75 * saturate(abs(dot(normal, sun.direction)));
                float rim = pow(1 - saturate(abs(dot(normal, toward))), 2);
                float border = 1 - smoothstep(0, .16, remaining);
                half3 light = half3(.5, .92, 1);
                half3 color = lerp(_BaseColor.rgb * shade, light * 1.5, saturate(_Energy * (.55 + rim)));
                color = lerp(color + light * rim * .5, half3(1, 1, 1) * 1.9, border * step(_Reveal, .995));
                return half4(color, 1);
            }
            ENDHLSL
        }
    }
}
