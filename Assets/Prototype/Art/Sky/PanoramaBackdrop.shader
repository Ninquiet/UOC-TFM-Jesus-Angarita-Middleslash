Shader "MiddleSlash/Panorama Backdrop"
{
    Properties
    {
        [NoScaleOffset] _Panorama ("Panorama", 2D) = "black" {}
        _Exposure ("Exposure", Range(0, 2)) = 1
        _Rotation ("Rotation", Range(0, 360)) = 0
        _HorizonDrop ("Horizon drop", Range(0, .6)) = .17
        _BackdropExposure ("Exposure seen from above", Range(0, 2)) = .75
        _BackdropSpread ("Vertical spread seen from above", Range(.1, 1.5)) = .5
        _BackdropHorizon ("Horizon height seen from above", Range(-1, 1)) = .3
        _BackdropDrift ("Degrees per metre travelled", Range(0, 1)) = .2
        _SteepStart ("Pitch where the backdrop starts", Range(0, 90)) = 14
        _SteepEnd ("Pitch where the backdrop is complete", Range(0, 90)) = 38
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
            sampler2D _Panorama;
            float _Exposure, _Rotation, _HorizonDrop, _BackdropExposure, _BackdropSpread, _BackdropHorizon, _BackdropDrift, _SteepStart, _SteepEnd;
            struct Varyings { float4 position : SV_POSITION; float3 direction : TEXCOORD0; float4 screen : TEXCOORD1; };

            Varyings Vertex(float4 vertex : POSITION)
            {
                Varyings output;
                output.position = UnityObjectToClipPos(vertex);
                output.direction = vertex.xyz;
                output.screen = ComputeScreenPos(output.position);
                return output;
            }

            float3 Turn(float3 direction, float degrees)
            {
                float angle = radians(degrees), s = sin(angle), c = cos(angle);
                return float3(direction.x * c + direction.z * s, direction.y, direction.z * c - direction.x * s);
            }

            half4 Fragment(Varyings input) : SV_Target
            {
                float3 right = UNITY_MATRIX_V[0].xyz;
                float3 forward = -UNITY_MATRIX_V[2].xyz;
                float pitch = degrees(asin(clamp(-forward.y, -1, 1)));
                float steep = smoothstep(_SteepStart, _SteepEnd, pitch);

                float2 screen = input.screen.xy / input.screen.w * 2 - 1;
                float aspect = _ScreenParams.x / _ScreenParams.y;
                float3 level = normalize(float3(forward.x, 0, forward.z) + float3(.00001, 0, 0));
                float3 backdrop = level + right * screen.x * aspect * _BackdropSpread + float3(0, (screen.y - _BackdropHorizon) * _BackdropSpread, 0);
                backdrop = Turn(normalize(backdrop), dot(_WorldSpaceCameraPos, right) * _BackdropDrift);

                float3 natural = unity_OrthoParams.w > .5 ? backdrop : normalize(normalize(input.direction) + float3(0, _HorizonDrop, 0));
                float3 direction = Turn(normalize(lerp(natural, backdrop, steep)), _Rotation);
                float2 uv = float2(atan2(direction.x, direction.z) / (2 * UNITY_PI) + .5, asin(clamp(direction.y, -1, 1)) / UNITY_PI + .5);
                float3 color = tex2Dlod(_Panorama, float4(uv, 0, 0)).rgb;
                return half4(color * lerp(_Exposure, _BackdropExposure, steep), 1);
            }
            ENDHLSL
        }
    }
}
