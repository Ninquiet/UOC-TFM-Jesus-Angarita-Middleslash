#ifndef MIDDLESLASH_CHAOS_LENS
#define MIDDLESLASH_CHAOS_LENS
float4 _ChaosLens;
float2 ChaosLensUV(float2 uv)
{
    if (_ChaosLens.w < .0001) return uv;
    float2 delta = uv-.5;
    float radius = length(delta);
    float scale = tan(radius*_ChaosLens.x)/max(radius*_ChaosLens.y,.000061);
    return uv+delta*(scale-1);
}
#endif
