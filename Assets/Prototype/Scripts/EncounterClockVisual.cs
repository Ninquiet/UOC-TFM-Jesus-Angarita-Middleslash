using UnityEngine;

namespace Aberracion
{
    public sealed class EncounterClockVisual : MonoBehaviour
    {
        public StageLesson lesson;
        public Transform rotor;
        [Min(0)] public float degreesPerSecond = 100;

        void Update()
        {
            if (lesson.IsActive)
                rotor.Rotate(Vector3.up, degreesPerSecond * Time.deltaTime * lesson.stage.progression.player.EncounterTimeScale);
        }
    }
}
