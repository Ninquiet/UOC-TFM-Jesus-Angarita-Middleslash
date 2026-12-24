using UnityEngine;

namespace Aberracion
{
    public sealed class EnemyStunIndicator : MonoBehaviour
    {
        public EnemyHitReaction reaction;
        public DamageableActor actor;
        public Transform symbol;
        public Transform spiral;
        public Transform[] stars;
        [Min(0)] public float rotationSpeed = 150;
        [Min(0)] public float orbitSpeed = 3.5f;
        Vector3 restingPosition;
        float age;

        void Awake() => restingPosition = symbol.localPosition;
        void LateUpdate()
        {
            bool visible = actor.IsAlive && reaction.IsStaggered;
            symbol.gameObject.SetActive(visible);
            if (!visible) { age = 0; return; }
            age += Time.deltaTime * (reaction.player ? reaction.player.EncounterTimeScale : 1f);
            symbol.localPosition = restingPosition + Vector3.up * (Mathf.Sin(age * 5) * .06f);
            if (Camera.main) symbol.rotation = Camera.main.transform.rotation;
            spiral.localRotation = Quaternion.Euler(0, 0, -age * rotationSpeed);
            for (int i = 0; i < stars.Length; i++)
            {
                float angle = age * orbitSpeed + i * Mathf.PI * 2 / stars.Length;
                stars[i].localPosition = new Vector3(Mathf.Cos(angle) * .45f, Mathf.Sin(angle) * .23f, -.03f);
                stars[i].localRotation = Quaternion.Euler(0, 0, age * rotationSpeed);
            }
        }
        void OnDisable()
        {
            if (symbol) symbol.gameObject.SetActive(false);
            age = 0;
        }
    }
}
