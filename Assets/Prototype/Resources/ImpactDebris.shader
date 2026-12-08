Shader "MiddleSlash/ImpactDebris"
{
 Properties { _BaseMap("Texture",2D)="white"{} }
 SubShader
 {
  Tags { "Queue"="Transparent" "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" }
  Pass
  {
   Blend SrcAlpha OneMinusSrcAlpha ZWrite Off Cull Off
   HLSLPROGRAM
   #pragma vertex Vert
   #pragma fragment Frag
   #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
   TEXTURE2D(_BaseMap);SAMPLER(sampler_BaseMap);
   struct A { float4 positionOS:POSITION;float4 color:COLOR;float2 uv:TEXCOORD0; };
   struct V { float4 position:SV_POSITION;float4 color:COLOR;float2 uv:TEXCOORD0; };
   V Vert(A v){V o;o.position=TransformObjectToHClip(v.positionOS.xyz);o.color=v.color;o.uv=v.uv;return o;}
   half4 Frag(V i):SV_Target{return i.color*SAMPLE_TEXTURE2D(_BaseMap,sampler_BaseMap,i.uv);}
   ENDHLSL
  }
 }
}
