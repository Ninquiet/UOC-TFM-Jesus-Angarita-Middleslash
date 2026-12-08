Shader "MiddleSlash/ChaosScreen"
{
 SubShader
 {
  Tags { "Queue"="Overlay" }
  Pass
  {
   Cull Off ZWrite Off ZTest Always Blend SrcAlpha OneMinusSrcAlpha
   HLSLPROGRAM
   #pragma vertex Vert
   #pragma fragment Frag
   #include "UnityCG.cginc"
   #include "ChaosLens.hlsl"
   #include "ChaosFracture.hlsl"
   sampler2D _Cracks, _FractureField, _CameraOpaqueTexture;
   float _Chaos,_Opacity,_Restoring,_Displacement,_ShardOpacity,_DepthPixels,_Reflection,_EdgeGlow;
   float4 _Wave;
   struct V { float4 position:SV_POSITION;float2 uv:TEXCOORD0; };
   V Vert(appdata_base v){V o;o.position=UnityObjectToClipPos(v.vertex);o.uv=v.texcoord.xy;return o;}
   float4 Frag(V i):SV_Target
   {
    float aspect=_ScreenParams.x/_ScreenParams.y;
    float2 glassUV=(i.uv-.5)*float2(aspect,1)/max(aspect,1)+.5;
    float inside=step(0,glassUV.x)*step(glassUV.x,1)*step(0,glassUV.y)*step(glassUV.y,1);
    float4 cracks=tex2D(_Cracks,glassUV);
    float4 facet=tex2D(_FractureField,glassUV);
    float covered=step(.01,facet.a)*inside;
    float2 tilt=facet.rg*2-1;
    float edgeDistance=facet.b*20*max(_ScreenParams.x,_ScreenParams.y)/2048;
    float bevel=(1-smoothstep(.3,max(.5,_DepthPixels),edgeDistance))*covered;
    float seam=(1-smoothstep(.15,.85,edgeDistance))*covered;
    float halo=exp(-edgeDistance*.55)*covered;

    float distanceFromWave=length((i.uv-_Wave.xy)*float2(aspect,1));
    float repaired=lerp(1,smoothstep(_Wave.z-.1,_Wave.z+.1,distanceFromWave),_Restoring);
    repaired*=ChaosFractureReveal(i.uv,_Chaos);
    float stress=_Chaos*_Chaos*repaired;
    float drift=1+.08*sin(_Time.y*.55+facet.a*9);
    float2 offset=tilt*_Displacement/_ScreenParams.xy*stress*drift;
    float2 sceneUV=ChaosLensUV(i.uv);
    float2 separation=normalize(tilt+float2(.001,.001))*(.7+bevel*3.5)*stress/_ScreenParams.xy;
    float3 transmission;
    transmission.r=tex2D(_CameraOpaqueTexture,saturate(sceneUV+offset+separation)).r;
    transmission.g=tex2D(_CameraOpaqueTexture,saturate(sceneUV+offset)).g;
    transmission.b=tex2D(_CameraOpaqueTexture,saturate(sceneUV+offset-separation)).b;
    transmission*=lerp(.78,1.12,facet.a);

    float2 light=float2(cos(_Time.y*.12),sin(_Time.y*.12));
    float reflection=pow(saturate(dot(tilt,light)*.5+.5),5);
    float3 spectrum=.5+.5*cos(facet.a*8+dot(tilt,light)*2+float3(0,2.1,4.2));
    float3 edgeLight=lerp(float3(.25,.72,.92),spectrum,.55);
    float3 reflected=lerp(float3(.07,.14,.24),float3(.3,.48,.6),reflection);
    transmission+=reflected*_Reflection*stress*(.3+reflection);
    transmission+=edgeLight*halo*_EdgeGlow*stress*.35;
    float faceAlpha=covered*stress*_ShardOpacity;

    float ink=max(cracks.r,seam)*_Chaos*repaired;
    float highlight=max(cracks.g*.65,bevel*reflection)*_Chaos*repaired;
    float lineAlpha=saturate(max(ink*.8,highlight)*_Opacity);
    float3 lineColor=lerp(float3(.008,.018,.035),float3(.78,.92,1)+edgeLight*.4,highlight);
    float alpha=lineAlpha+faceAlpha*(1-lineAlpha);
    float3 color=(lineColor*lineAlpha+transmission*faceAlpha*(1-lineAlpha))/max(alpha,.0001);
    color+=edgeLight*bevel*_EdgeGlow*stress*(.18+reflection*1.4);
    float wave=(1-smoothstep(.002,.018,abs(distanceFromWave-_Wave.z)))*_Wave.w*.14;
    return float4(lerp(color,float3(.65,.9,1),saturate(wave*10)),max(alpha,wave));
   }
   ENDHLSL
  }
 }
}

