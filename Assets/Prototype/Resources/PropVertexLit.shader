Shader "MiddleSlash/PropVertexLit"
{
 Properties
 {
  _BaseMap("Color",2D)="white"{}
  _BaseColor("Tint",Color)=(1,1,1,1)
  _EmissionColor("Emission",Color)=(0,0,0,0)
  _Cutoff("Alpha cutoff",Range(0,1))=0
  _Cull("Cull",Float)=2
 }
 SubShader
 {
  Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" }
  Pass
  {
   Tags { "LightMode"="UniversalForward" }
   Cull [_Cull]
   HLSLPROGRAM
   #pragma vertex Vert
   #pragma fragment Frag
   #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
   #pragma multi_compile_fragment _ _SHADOWS_SOFT
   #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
   #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
   TEXTURE2D(_BaseMap);SAMPLER(sampler_BaseMap);
   CBUFFER_START(UnityPerMaterial)
   float4 _BaseColor,_EmissionColor,_BaseMap_ST;float _Cutoff;
   CBUFFER_END
   struct A { float4 positionOS:POSITION;float3 normalOS:NORMAL;float2 uv:TEXCOORD0;float4 color:COLOR; };
   struct V { float4 position:SV_POSITION;float3 normal:TEXCOORD0;float2 uv:TEXCOORD1;float4 color:COLOR;float3 world:TEXCOORD2; };
   V Vert(A v){V o;o.world=TransformObjectToWorld(v.positionOS.xyz);o.position=TransformWorldToHClip(o.world);o.normal=TransformObjectToWorldNormal(v.normalOS);o.uv=TRANSFORM_TEX(v.uv,_BaseMap);o.color=v.color;return o;}
   half4 Frag(V i):SV_Target
   {
    half4 color=SAMPLE_TEXTURE2D(_BaseMap,sampler_BaseMap,i.uv)*_BaseColor;
    color.rgb*=SRGBToLinear(i.color.rgb);
    color.a*=i.color.a;
    clip(color.a-_Cutoff);
    half3 normal=normalize(i.normal);
    Light light=GetMainLight(TransformWorldToShadowCoord(i.world));
    half3 lighting=SampleSH(normal)+light.color*(saturate(dot(normal,light.direction))*.8+.2)*light.shadowAttenuation;
    return half4(color.rgb*lighting+_EmissionColor.rgb,color.a);
   }
   ENDHLSL
  }
  UsePass "Universal Render Pipeline/Lit/ShadowCaster"
  UsePass "Universal Render Pipeline/Lit/DepthOnly"
 }
}
