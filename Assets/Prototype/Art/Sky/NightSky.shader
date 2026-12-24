Shader "MiddleSlash/Night Sky"
{
    Properties
    {
        _Sky ("Sky", Color) = (.002, .002, .006, 1)
        _Haze ("Horizon haze", Color) = (.16, .05, .27, 1)
        _HazeHeight ("Haze height", Range(.01, .5)) = .12
        _StarDensity ("Star density", Range(20, 300)) = 110
        _MoonDirection ("Moon direction", Vector) = (-.5, .42, .75, 0)
        _MoonSize ("Moon size", Range(.005, .2)) = .055
        _MoonColor ("Moon color", Color) = (.93, .87, 1, 1)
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
            #include "UnityCG.cginc"
            fixed4 _Sky, _Haze, _MoonColor;
            float _HazeHeight, _StarDensity, _MoonSize;
            float4 _MoonDirection;
            struct Varyings { float4 position : SV_POSITION; float3 direction : TEXCOORD0; };

            Varyings Vertex(float4 vertex : POSITION)
            {
                Varyings output;
                output.position = UnityObjectToClipPos(vertex);
                output.direction = vertex.xyz;
                return output;
            }

            float3 Random(float3 cell)
            {
                cell = frac(cell * float3(.1031, .1030, .0973));
                cell += dot(cell, cell.yxz + 33.33);
                return frac((cell.xxy + cell.yxx) * cell.zyx);
            }

            float Stars(float3 direction, float density, float rarity)
            {
                float3 scaled = direction * density;
                float3 cell = floor(scaled);
                float3 seed = Random(cell);
                float distance = length(frac(scaled) - .5 - (seed - .5) * .5);
                return smoothstep(.16 + seed.x * .1, 0, distance) * step(rarity, seed.y) * lerp(.25, 1, seed.z);
            }

            half4 Fragment(Varyings input) : SV_Target
            {
                float3 direction = normalize(input.direction);
                float height = saturate(direction.y);
                float3 color = _Sky.rgb + _Haze.rgb * exp(-height / _HazeHeight);
                float stars = Stars(direction, _StarDensity, .975) + .5 * Stars(direction.zxy, _StarDensity * 1.7, .97);
                color += stars * smoothstep(.02, .25, height) * float3(.86, .84, 1);
                float3 moon = normalize(_MoonDirection.xyz);
                float separation = acos(clamp(dot(direction, moon), -1, 1));
                float bite = acos(clamp(dot(direction, normalize(moon + float3(.028, .016, .012))), -1, 1));
                float disc = smoothstep(_MoonSize, _MoonSize * .94, separation) * smoothstep(_MoonSize * .86, _MoonSize * .93, bite);
                color += _MoonColor.rgb * (disc + .05 * exp(-separation * 9));
                return half4(color, 1);
            }
            ENDHLSL
        }
    }
}
