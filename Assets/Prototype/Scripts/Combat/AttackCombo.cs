using UnityEngine;

namespace Aberracion
{
    internal sealed class AttackCombo
    {
        readonly GreatswordMove[] moves;
        readonly AttackFlurry flurry = new AttackFlurry();
        bool queued;

        public AttackCombo(GreatswordMove[] sequence) => moves = sequence;

        public int Index { get; private set; }
        public bool IsDrawAttack { get; private set; }
        public bool IsEmpty => moves == null || moves.Length == 0;
        public bool HasFollowUp => moves != null && Index + 1 < moves.Length;
        public bool IsQueued => queued || flurry.HasPending;
        public bool IsFlurry => flurry.IsActive;
        public bool HasPendingHits => flurry.HasPending;
        public GreatswordMove Current => moves != null && Index < moves.Length ? moves[Index] : default;

        public float WindupDuration(float drawDuration) =>
            Mathf.Max(.01f, IsDrawAttack ? Mathf.Min(drawDuration, Current.windup) : Current.windup);

        public float LinkDelay(float flurryDelay) => !HasFollowUp ? 0 : Mathf.Clamp(flurry.IsActive && flurry.HasPending
            ? Mathf.Min(flurryDelay, Current.linkDelay) : Current.linkDelay, 0, Current.recovery);

        public void Load(int hits) => flurry.Load(hits);
        public void Queue() => queued |= HasFollowUp;
        public void ClearQueue() => queued = false;
        public void ClearFlurry() => flurry.Clear();

        public void Begin(bool drawing)
        {
            IsDrawAttack = drawing;
            Index = 0;
            flurry.BeginHit();
            queued = false;
        }

        public void Advance()
        {
            Index = flurry.MoveAfter(Index, moves.Length - 1);
            IsDrawAttack = false;
            queued = false;
        }
    }
}
