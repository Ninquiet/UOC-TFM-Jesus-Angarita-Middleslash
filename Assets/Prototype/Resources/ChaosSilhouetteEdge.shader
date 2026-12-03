Shader "MiddleSlash/ChaosSilhouetteEdge"
{
 SubShader
 {
  Pass
  {
   Cull Off ZWrite Off ZTest Always Blend SrcAlpha OneMinusSrcAlpha
   HLSLPROGRAM
   #pragma vertex Vert
   #pragma fragment Frag
   #include "UnityCG.cginc"
   #include "ChaosLens.hlsl"
   #include "ChaosFracture.hlsl"
   sampler2D _MainTex;float4 _MainTex_TexelSize;float _Width;
   struct V { float4 position:SV_POSITION;float2 uv:TEXCOORD0; };
   V Vert(appdata_base v){V o;o.position=UnityObjectToClipPos(v.vertex);o.uv=v.texcoord.xy;return o;}
   half4 Frag(V i):SV_Target
   {
    i.uv=ChaosLensUV(i.uv)+ChaosFractureOffset(i.uv);
    float4 center=tex2D(_MainTex,i.uv);
    float4 edge=0;float coverage=0;
    for(int n=0;n<12;n++)
    {
     float a=n*.5235988;
     float4 sample=tex2D(_MainTex,i.uv+float2(cos(a),sin(a))*_MainTex_TexelSize.xy*_Width);
     if(sample.a>edge.a)edge=sample;
     coverage+=sample.a;
    }
    float opacity=max(edge.r,max(edge.g,edge.b));
    return float4(edge.rgb/max(opacity,.0001),saturate(coverage*.3)*(1-center.a)*opacity);
   }
   ENDHLSL
  }
 }
}

