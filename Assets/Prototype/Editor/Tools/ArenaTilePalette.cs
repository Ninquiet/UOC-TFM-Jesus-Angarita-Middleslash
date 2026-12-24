using UnityEngine;

namespace Aberracion.Editor
{
    public static class ArenaTilePalette
    {
        const int Variants = 10;
        const int FirstMossVariant = 5;
        const int FirstPlantVariant = 8;

        public static GameObject PickBase(CollapsingArena arena)
        {
            int variant = Random.Range(0, Variants);
            if (variant >= FirstPlantVariant && arena.vegetationTilePrefab) return arena.vegetationTilePrefab;
            if (variant >= FirstMossVariant && arena.mossTilePrefab) return arena.mossTilePrefab;
            return arena.defaultTilePrefab;
        }
    }
}
