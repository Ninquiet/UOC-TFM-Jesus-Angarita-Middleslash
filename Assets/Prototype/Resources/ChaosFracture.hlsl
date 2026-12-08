#ifndef MIDDLESLASH_CHAOS_FRACTURE
#define MIDDLESLASH_CHAOS_FRACTURE
sampler2D _ChaosFractureField;
float4 _ChaosFractureState, _ChaosFractureWave;
float ChaosFractureReveal(float2 uv,float progress)
{
    if(progress<=0) return 0;
    if(progress>=.999) return 1;
    float aspect=_ScreenParams.x/_ScreenParams.y;
    float2 p=(uv-.5)*float2(aspect,1);
    float radius=length(p)/length(float2(aspect,1)*.5);
    float angle=atan2(p.y,p.x);
    float jagged=(sin(angle*17)*.018+sin(angle*31)*.012)*saturate(radius*8);
    float front=lerp(1.03,-.06,progress);
    return smoothstep(front-.065,front+.065,radius+jagged);
}
float2 ChaosFractureOffset(float2 uv)
{
    float aspect=_ScreenParams.x/_ScreenParams.y;
    float2 glassUV=(uv-.5)*float2(aspect,1)/max(aspect,1)+.5;
    float4 facet=tex2D(_ChaosFractureField,glassUV);
    float distanceFromWave=length((uv-_ChaosFractureWave.xy)*float2(aspect,1));
    float repaired=lerp(1,smoothstep(_ChaosFractureWave.z-.1,_ChaosFractureWave.z+.1,distanceFromWave),_ChaosFractureWave.w);
    float stress=_ChaosFractureState.x*_ChaosFractureState.x*repaired*
        ChaosFractureReveal(uv,_ChaosFractureState.x);
    float coverage=step(.01,facet.a)*stress*_ChaosFractureState.z;
    float drift=1+.08*sin(_Time.y*.55+facet.a*9);
    return (facet.rg*2-1)*_ChaosFractureState.y/_ScreenParams.xy*stress*drift*coverage;
}
#endif
