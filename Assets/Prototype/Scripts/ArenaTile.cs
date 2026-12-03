using UnityEngine;

namespace Aberracion
{
    public sealed class ArenaTile : MonoBehaviour
    {
        public bool permanent;
        [Min(.1f)] public float fallSpeed = 2;
        public bool IsSolid { get; private set; } = true;
        public Vector3 OriginalPosition => origin;
        Vector3 origin;
        float age;
        Collider surface;
        CollapsingArena arena;

        void Awake()
        {
            origin = transform.position;
            surface = GetComponent<Collider>();
        }

        public void Initialize(CollapsingArena owner) => arena = owner;

        public void Collapse(bool includePermanent = false)
        {
            if ((permanent && !includePermanent) || !IsSolid)
                return;
            IsSolid = false;
            if (arena) arena.InvalidateForecast();
            surface.enabled = false;
        }

        void Update()
        {
            if (IsSolid)
                return;
            age += Time.deltaTime * arena.player.EncounterTimeScale * fallSpeed;
            transform.position = origin + Vector3.down * (4.9f * age * age);
            if (age > 3)
                gameObject.SetActive(false);
        }

        public void Restore()
        {
            if (arena) arena.InvalidateForecast();
            age = 0;
            IsSolid = true;
            surface.enabled = true;
            transform.position = origin;
            gameObject.SetActive(true);
        }
    }
}
