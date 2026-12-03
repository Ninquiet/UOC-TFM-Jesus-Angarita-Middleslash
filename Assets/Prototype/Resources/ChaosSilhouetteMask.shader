Shader "MiddleSlash/ChaosSilhouetteMask"
{
 SubShader
 {
  Tags { "RenderPipeline"="UniversalPipeline" }
  Pass
  {
   Cull Back ZWrite On ZTest LEqual
   HLSLPROGRAM
   #pragma vertex Vert
   #pragma fragment Frag
   #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
   #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"
   float4 _OutlineColor;
   TEXTURE2D(_OutlineBaseMap);SAMPLER(sampler_OutlineBaseMap);float _OutlineCutoff;
   struct A { float4 positionOS:POSITION;float2 uv:TEXCOORD0; };
   struct V { float4 position:SV_POSITION; float eye:TEXCOORD0;float2 uv:TEXCOORD1; };
   V Vert(A v) { V o;float3 w=TransformObjectToWorld(v.positionOS.xyz);o.position=TransformWorldToHClip(w);o.eye=-TransformWorldToView(w).z;o.uv=v.uv;return o; }
   half4 Frag(V i):SV_Target
   {
    float raw=SampleSceneDepth(i.position.xy/_ScreenParams.xy);
    float depth=unity_OrthoParams.w>.5 ? lerp(_ProjectionParams.y,_ProjectionParams.z,
     #if UNITY_REVERSED_Z
      1-raw
     #else
      raw
     #endif
    ) : LinearEyeDepth(raw,_ZBufferParams);
    clip(depth+.08-i.eye);
    clip(SAMPLE_TEXTURE2D(_OutlineBaseMap,sampler_OutlineBaseMap,i.uv).a-_OutlineCutoff);
    return float4(_OutlineColor.rgb*_OutlineColor.a,1);
   }
   ENDHLSL
  }
 }
}
