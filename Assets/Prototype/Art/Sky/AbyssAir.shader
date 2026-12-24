Shader "MiddleSlash/Abyss Air"
{
    Properties
    {
        _Night ("Night", Color) = (.004, .003, .012, 1)
        _Horizon ("Horizon", Color) = (.2, .1, .36, 1)
        _Haze ("Haze", Color) = (.105, .055, .2, 1)
        _Depths ("Depths", Color) = (.028, .014, .065, 1)
        _Cloud ("Cloud", Color) = (.2, .12, .36, 1)
        _StarDensity ("Star density", Range(20, 300)) = 120
    }
    SubShader
    {
        Tags { "Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox" }
        Cull Off ZWrite Off
        Pass
        {
            HLSLPROGRAM
            #pragma vertex Vertex
            #pragma fragment Fragment
            #pragma target 3.0
            #include "UnityCG.cginc"
            #include "AbyssNoise.hlsl"
            fixed4 _Night, _Horizon, _Haze, _Depths, _Cloud;
            float _StarDensity;
            struct Varyings { float4 position : SV_POSITION; float3 direction : TEXCOORD0; };

            Varyings Vertex(float4 vertex : POSITION)
            {
                Varyings output;
                output.position = UnityObjectToClipPos(vertex);
                output.direction = vertex.xyz;
                return output;
            }

            float Stars(float3 direction)
            {
                float3 scaled = direction * _StarDensity, cell = floor(scaled);
                float seed = AbyssHash(cell.xy + cell.z * 41.7), size = AbyssHash(cell.yz + cell.x * 13.1);
                return smoothstep(.12 + size * .16, 0, length(frac(scaled) - .5)) * step(.978, seed) * lerp(.2, 1, size);
            }

            half4 Fragment(Varyings input) : SV_Target
            {
                float3 direction = normalize(input.direction);
                if (direction.y > 0)
                {
                    float glow = exp(-direction.y * 9);
                    return half4(lerp(_Night.rgb, _Horizon.rgb, glow) + Stars(direction) * smoothstep(.03, .3, direction.y) * float3(.85, .86, 1), 1);
                }
                float depth = -direction.y;
                float2 ground = direction.xz / max(depth, .02);
                float broad = AbyssClouds(ground * 1.3 + 4, 6);
                float fine = AbyssClouds(ground * 4.1 + broad * 1.6 + 30, 6);
                float cloud = smoothstep(.42, .78, broad * .65 + fine * .35) * smoothstep(.05, .3, depth);
                float3 air = lerp(_Horizon.rgb, _Haze.rgb, smoothstep(0, .22, depth));
                air = lerp(air, _Depths.rgb, smoothstep(.2, .95, depth));
                return half4(lerp(air, _Cloud.rgb, cloud * .55), 1);
            }
            ENDHLSL
        }
    }
}
