using UnityEngine;

namespace Aberracion
{
    public sealed class FragileTileRun : MonoBehaviour
    {
        public StageLesson lesson;
        public ArenaTile[] tiles;
        [Min(1)] public int tilesPerRow = 2;
        public Bounds entryArea;
        public Bounds finishArea;
        public DefeatGate entryGate;
        public Vector3 startLine;
        public Vector3 direction = Vector3.right;
        [Min(0)] public float activationDistance = 2;
        [Min(.01f)] public float firstDropDelay = .5f;
        [Min(.01f)] public float rowInterval = .27f;
        public bool Started { get; private set; }
        public bool IsComplete { get; private set; }
        public float Age { get; private set; }
        public int RowCount => (tiles.Length + tilesPerRow - 1) / tilesPerRow;
        public float Deadline(int row) => firstDropDelay + row * rowInterval;
        public float Remaining(int row) => Started ? Mathf.Max(0, Deadline(row) - Age) : float.PositiveInfinity;

        public void ResetRun(bool completed)
        {
            Age = 0;
            Started = IsComplete = completed;
            if (completed) SealBehind();
            else foreach (var tile in tiles) if (tile) tile.Restore();
        }

        void Update() => Tick(Time.deltaTime);

        public void Tick(float delta)
        {
            if (!lesson.IsActive || IsComplete) return;
            var player = lesson.stage.progression.player;
            if (!Started)
            {
                if (entryGate && !entryGate.IsOpen) return;
                if (!entryArea.Contains(player.transform.position)) return;
                if (Vector3.Dot(player.transform.position - startLine, direction.normalized) < activationDistance) return;
                Started = true;
            }
            Age += delta * player.EncounterTimeScale;
            for (int row = 0; row < RowCount; row++)
                if (Age >= Deadline(row)) CollapseRow(row);
            if (finishArea.Contains(player.transform.position) && (!player.Jump || !player.Jump.IsAirborne))
            {
                IsComplete = true;
                SealBehind();
            }
        }

        void CollapseRow(int row)
        {
            int end = Mathf.Min(tiles.Length, (row + 1) * tilesPerRow);
            for (int i = row * tilesPerRow; i < end; i++) if (tiles[i]) tiles[i].Collapse(true);
        }

        void SealBehind()
        {
            for (int row = 0; row < RowCount; row++) CollapseRow(row);
        }
    }
}
