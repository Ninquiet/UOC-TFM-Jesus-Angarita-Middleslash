using UnityEngine;

namespace Aberracion
{
    public sealed class EnemyWeaknessIndicator : MonoBehaviour
    {
        public EnemyWeaknessWindow weakness;
        public Transform drop;
        Vector3 restingPosition;
        float age;
        void Awake() => restingPosition = drop.localPosition;
        void LateUpdate()
        {
            bool visible = weakness.IsOpen;
            drop.gameObject.SetActive(visible);
            if (!visible) { age = 0; return; }
            age += Time.deltaTime * (weakness.reaction.player ? weakness.reaction.player.EncounterTimeScale : 1f);
            drop.localPosition = restingPosition + Vector3.down * (Mathf.Repeat(age * 1.5f, 1) * .25f);
            if (Camera.main) drop.rotation = Camera.main.transform.rotation;
        }
        void OnDisable()
        {
            if (drop) drop.gameObject.SetActive(false);
        }
    }
}
