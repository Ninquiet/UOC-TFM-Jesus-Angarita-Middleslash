Shader "MiddleSlash/Abyss Skybox"
{
    Properties
    {
        [NoScaleOffset] _Far ("Air and farthest islands", 2D) = "black" {}
        [NoScaleOffset] _Middle ("Middle islands (lower hemisphere)", 2D) = "black" {}
        [NoScaleOffset] _Near ("Nearest islands (lower hemisphere)", 2D) = "black" {}
        _Exposure ("Exposure", Range(0, 2)) = 1
        _Lens ("Half view of an orthographic camera", Range(.1, 1.2)) = .52
        _JourneyCenter ("Point where the photo was taken", Vector) = (0, 0, 0, 0)
        _Parallax ("Shift per metre: far, middle, mist, near", Vector) = (.0011, .003, .0046, .0068)
        _Mist ("Mist", Color) = (.2, .125, .36, 1)
        _MistDensity ("Mist density", Range(0, 1)) = .42
        _MistDrift ("Mist drift per second", Vector) = (.006, .003, 0, 0)
        _Sway ("Slow sway of the islands", Range(0, .02)) = .0035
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
            sampler2D _Far, _Middle, _Near;
            float _Exposure, _Lens, _MistDensity, _Sway;
            float4 _JourneyCenter, _Parallax, _MistDrift;
            fixed4 _Mist;
            struct Varyings { float4 position : SV_POSITION; float4 screen : TEXCOORD0; };

            Varyings Vertex(float4 vertex : POSITION)
            {
                Varyings output;
                output.position = UnityObjectToClipPos(vertex);
                output.screen = ComputeScreenPos(output.position);
                return output;
            }

            float3 ViewRay(float2 screen)
            {
                float lens = unity_OrthoParams.w > .5 ? _Lens : max(_Lens, 1 / abs(UNITY_MATRIX_P[1][1]));
                float2 spread = screen * float2(_ScreenParams.x / _ScreenParams.y, 1) * lens;
                return normalize(-UNITY_MATRIX_V[2].xyz + UNITY_MATRIX_V[0].xyz * spread.x + UNITY_MATRIX_V[1].xyz * spread.y);
            }

            float2 Travelled(float shiftPerMetre) { return (_WorldSpaceCameraPos.xz - _JourneyCenter.xz) * shiftPerMetre; }

            float2 Sway(float phase) { return float2(sin(_Time.y * .21 + phase), cos(_Time.y * .17 + phase * 1.7)) * _Sway; }

            float2 Longitude(float3 direction) { return float2(atan2(direction.x, direction.z) / (2 * UNITY_PI) + .5, asin(clamp(direction.y, -1, 1)) / UNITY_PI + .5); }

            float3 Air(float3 ray)
            {
                float below = saturate(-ray.y * 2.5);
                float2 shift = Travelled(_Parallax.x) * max(-ray.y, 0) * below;
                return tex2Dlod(_Far, float4(Longitude(normalize(ray + float3(shift.x, 0, shift.y))), 0, 0)).rgb;
            }

            float4 Islands(sampler2D photo, float2 ground, float2 shift)
            {
                float2 position = Longitude(normalize(float3(ground.x + shift.x, -1, ground.y + shift.y)));
                return tex2Dlod(photo, float4(position.x, position.y * 2, 0, 0));
            }

            half4 Fragment(Varyings input) : SV_Target
            {
                float3 ray = ViewRay(input.screen.xy / input.screen.w * 2 - 1);
                float3 color = Air(ray);
                float visible = smoothstep(.06, .24, -ray.y);
                if (visible > 0)
                {
                    float2 ground = ray.xz / -ray.y;
                    float4 middle = Islands(_Middle, ground, Travelled(_Parallax.y) + Sway(1));
                    color = lerp(color, middle.rgb, middle.a * visible);
                    float2 drifting = (ground + Travelled(_Parallax.z)) * 1.7 + _Time.y * _MistDrift.xy;
                    float mist = smoothstep(.45, .85, AbyssClouds(drifting + AbyssValue(drifting * 1.9), 4));
                    color = lerp(color, _Mist.rgb, mist * _MistDensity * visible);
                    float4 near = Islands(_Near, ground, Travelled(_Parallax.w) + Sway(4));
                    color = lerp(color, near.rgb, near.a * visible);
                }
                return half4(color * _Exposure, 1);
            }
            ENDHLSL
        }
    }
}
