using System;

namespace Aberracion
{
    internal sealed class TimingGoal : LessonGoal
    {
        readonly EnemyHitReaction[] reactions;
        readonly EnemyWeaknessWindow[] weaknesses;

        public TimingGoal(StageLesson lesson) : base(lesson)
        {
            reactions = Array.ConvertAll(lesson.stage.enemies, enemy => enemy.GetComponentInChildren<EnemyHitReaction>(true));
            weaknesses = Array.ConvertAll(lesson.stage.enemies, enemy => enemy.GetComponentInChildren<EnemyWeaknessWindow>(true));
        }

        public override bool IsMet => Lesson.stage.gate.IsOpen || WeaknessExploited;

        bool WeaknessExploited
        {
            get
            {
                for (int i = 0; i < reactions.Length; i++)
                    if (reactions[i] && weaknesses[i] && reactions[i].IsStaggered &&
                        reactions[i].ActiveStaggerDuration >= weaknesses[i].stunDuration) return true;
                return false;
            }
        }
    }
}
