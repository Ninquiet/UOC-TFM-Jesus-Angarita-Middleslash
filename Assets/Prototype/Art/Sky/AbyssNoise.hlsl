#ifndef ABYSS_NOISE_INCLUDED
#define ABYSS_NOISE_INCLUDED

float AbyssHash(float2 cell)
{
    float3 seed = frac(cell.xyx * .1031);
    seed += dot(seed, seed.yzx + 33.33);
    return frac((seed.x + seed.y) * seed.z);
}

float AbyssValue(float2 position)
{
    float2 cell = floor(position), local = frac(position);
    local = local * local * (3 - 2 * local);
    float bottom = lerp(AbyssHash(cell), AbyssHash(cell + float2(1, 0)), local.x);
    float top = lerp(AbyssHash(cell + float2(0, 1)), AbyssHash(cell + float2(1, 1)), local.x);
    return lerp(bottom, top, local.y);
}

float AbyssClouds(float2 position, int octaves)
{
    float total = 0, weight = .5;
    for (int i = 0; i < octaves; i++)
    {
        total += AbyssValue(position) * weight;
        position = float2(position.x * 1.6 + position.y * 1.2, position.y * 1.6 - position.x * 1.2) + 17.3;
        weight *= .5;
    }
    return total / (1 - 2 * weight);
}
#endif
