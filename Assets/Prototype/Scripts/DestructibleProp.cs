using UnityEngine;
namespace Aberracion
{
    public sealed class DestructibleProp : MonoBehaviour
    {
        public DamageableActor actor;
        public GameObject intact;
        public GameObject destroyed;
        public Collider obstacle;
        void OnEnable() { actor.Damaged+=OnDamage;actor.Restored+=Refresh; }
        void OnDisable() { actor.Damaged-=OnDamage;actor.Restored-=Refresh; }
        void Start() => Refresh();
        void OnDamage(float amount) => Refresh();
        void Refresh()
        {
            bool alive=actor.IsAlive;
            intact.SetActive(alive);
            destroyed.SetActive(!alive);
            obstacle.enabled=alive;
        }
    }
}
