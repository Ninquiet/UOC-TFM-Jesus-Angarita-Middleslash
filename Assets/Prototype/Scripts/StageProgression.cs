using UnityEngine;

namespace Aberracion
{
    public sealed class StageProgression : MonoBehaviour
    {
        public LevelStage[] stages;
        public CharacterActionStateMachine player;
        public CollapsingArena arena;
        public CheckpointTransition transition;
        public FocusState focus;
        public Chaos chaos;
        public int CurrentStage { get; private set; }
        public bool Completed { get; private set; }
        public bool CalmIntroduced { get; private set; }
        public void IntroduceCalm() => CalmIntroduced = true;
        public bool IsTransitioning => transition.IsRunning;
        public bool CheckpointClosed { get; private set; }

        void Start()
        {
            for (int i = 0; i < stages.Length; i++)
            {
                stages[i].SetEnemiesActive(i == 0);
                stages[i].SetPropsActive(i==0);
            }
            Activate(0);
        }
        void Update()
        {
            if (IsTransitioning || Completed)
                return;
            var current=stages[CurrentStage];
            Vector3 position=player.transform.position;
            if(!CheckpointClosed && !current.checkpointArea.Contains(position) && current.collapseArea.Contains(position))
            {
                arena.CollapseArea(current.checkpointFloorArea);
                CheckpointClosed=true;
            }
            if (CurrentStage + 1 >= stages.Length)
            {
                if (stages[CurrentStage].gate.IsOpen && stages[CurrentStage].exitArea.Contains(player.transform.position))
                {
                    Completed = true;
                    player.GetComponent<PrototypePlayer>().AcceptInput = false;
                    arena.enabled = false;
                    transition.ShowCompletion();
                }
                return;
            }
            if (stages[CurrentStage].gate.IsOpen &&
                stages[CurrentStage + 1].checkpointArea.Contains(player.transform.position))
            {
                stages[CurrentStage].SetEnemiesActive(false);
                stages[CurrentStage].SetPropsActive(false);
                Activate(CurrentStage + 1);
            }
        }
        void Activate(int index)
        {
            CurrentStage = index;
            CheckpointClosed=false;
            var stage = stages[index];
            stage.SetEnemiesActive(true);
            stage.SetPropsActive(true);
            player.GetComponent<ArenaFall>().SetSpawn(stage.checkpoint.position);
            arena.ActivateArea(stage.collapseArea);
            if (stage.lesson) stage.lesson.BeginAttempt();
        }
        public void LostKey(DamageableActor enemy)
        {
            if (!IsTransitioning)
                transition.Begin(this, enemy, false);
        }
        public void PlayerFell()
        {
            if (chaos) chaos.ResetProgress();
            if (!IsTransitioning)
                transition.Begin(this, null, true);
        }
        public void PlayerDied() => PlayerFell();
        public void RestoreCheckpoint()
        {
            if (chaos) chaos.ResetProgress();
            Completed = false;
            transition.ClearCompletion();
            arena.enabled = true;
            var stage = stages[CurrentStage];
            arena.RestoreAreas(stage.collapseArea,stage.checkpointFloorArea);
            CheckpointClosed=false;
            focus.ResetState();
            stage.gate.ResetGate();
            stage.RestoreEnemies();
            stage.RestoreProps();
            player.GetComponent<DamageableActor>().RestoreHealth();
            arena.ActivateArea(stage.collapseArea);
            if (stage.lesson) stage.lesson.BeginAttempt();
        }
    }
}
