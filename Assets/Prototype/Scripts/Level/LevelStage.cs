using UnityEngine;

namespace Aberracion
{
    public sealed class LevelStage : MonoBehaviour
    {
        public StageProgression progression;
        public Collider patrolFloor;
        public Bounds collapseArea;
        public Bounds checkpointArea;
        [Tooltip("Suelo del puente de entrada que se derrumba al entrar en la sala.")]
        public Bounds checkpointFloorArea;
        public Transform checkpoint;
        public DamageableActor[] enemies;
        public DestructibleProp[] props = new DestructibleProp[0];
        public KeyGate gate;
        public StageLesson lesson;
        public Bounds exitArea;
        [Tooltip("Segundos entre baldosas que caen; 0 usa el ritmo de la arena.")]
        [Min(0)] public float collapseInterval;

        public void SetEnemiesActive(bool active)
        {
            foreach (var enemy in enemies)
                enemy.gameObject.SetActive(active);
        }

        public void Reveal()
        {
            SetEnemiesActive(true);
            SetPropsActive(true);
            if (lesson && lesson.waves) lesson.waves.HoldReinforcements();
        }

        public void RestoreEnemies()
        {
            SetEnemiesActive(true);
            foreach (var enemy in enemies)
                enemy.RestoreHealth();
        }
        public void SetPropsActive(bool active)
        {
            foreach(var prop in props) if(prop) prop.actor.gameObject.SetActive(active);
        }
        public void RestoreProps()
        {
            SetPropsActive(true);
            foreach(var prop in props) if(prop) prop.actor.RestoreHealth();
        }
    }
}
