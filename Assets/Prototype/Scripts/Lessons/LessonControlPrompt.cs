using UnityEngine;

namespace Aberracion
{
    public sealed class LessonControlPrompt : MonoBehaviour
    {
        public StageProgression progression;

        public void RenderOverlay()
        {
            var lesson = progression.stages[progression.CurrentStage].lesson;
            if (!lesson || !lesson.IsActive || lesson.IsComplete || lesson.kind == StageLessonKind.Calm ||
                lesson.kind == StageLessonKind.Combination) return;
            Matrix4x4 previous = GUI.matrix;
            Color previousColor = GUI.color;
            float scale = Mathf.Clamp(Screen.width / 1280f, .7f, 1.5f);
            GUI.matrix = Matrix4x4.Scale(Vector3.one * scale);
            float bottom = Screen.height / scale - 80;
            bool byThought = progression.player.GetComponent<PrototypePlayer>().ExternalActionsOnly;
            if (lesson.kind == StageLessonKind.Mind) MovementKeys(bottom);
            else if (lesson.kind == StageLessonKind.CorridorTraversal)
            {
                MovementKeys(bottom);
                if (lesson.corridor.NearbyBlocker(progression.player.transform.position)) AttackKeys(bottom, 145, byThought);
                else if (byThought) ThoughtGesture(bottom, 145, progression.player.Phase == CharacterActionPhase.Drawn ? "Enfundar" : "Saltar");
                else
                {
                    Key(new Rect(145, bottom + 32, 100, 28), "");
                    for (int i = 0; i < 16; i++)
                    {
                        float a = i / 16f, b = (i + 1) / 16f;
                        Line(new Vector2(155 + a * 80, bottom + 20 - Mathf.Sin(a * Mathf.PI) * 22),
                            new Vector2(155 + b * 80, bottom + 20 - Mathf.Sin(b * Mathf.PI) * 22));
                    }
                    if (progression.player.Phase == CharacterActionPhase.Drawn) Key(new Rect(265, bottom + 24, 34, 34), "Q");
                }
            }
            else if (lesson.kind == StageLessonKind.SheatheAndRun)
            {
                MovementKeys(bottom);
                if (lesson.sheathingTrial.NeedsCombat) AttackKeys(bottom, 145, byThought);
                else if (!lesson.sheathingTrial.crossing.Started && progression.player.Phase != CharacterActionPhase.Sheathed)
                {
                    GUI.color = new Color(1, .75f, .3f);
                    if (byThought) ThoughtGesture(bottom, 145, "Enfundar");
                    else Key(new Rect(160, bottom + 20, 40, 36), "Q");
                }
            }
            else if (lesson.kind == StageLessonKind.Traversal)
            {
                MovementKeys(bottom);
                Key(new Rect(145, bottom + 32, 100, 28), "");
                for (int i = 0; i < 16; i++)
                {
                    float a = i / 16f, b = (i + 1) / 16f;
                    Line(new Vector2(155 + a * 80, bottom + 20 - Mathf.Sin(a * Mathf.PI) * 22),
                        new Vector2(155 + b * 80, bottom + 20 - Mathf.Sin(b * Mathf.PI) * 22));
                }
            }
            else
            {
                AttackKeys(bottom, 25, byThought);
            }
            GUI.color = previousColor;
            GUI.matrix = previous;
        }

        static void MovementKeys(float bottom)
        {
            Key(new Rect(55, bottom, 30, 28), "W");
            Key(new Rect(20, bottom + 32, 30, 28), "A");
            Key(new Rect(55, bottom + 32, 30, 28), "S");
            Key(new Rect(90, bottom + 32, 30, 28), "D");
        }

        static void ThoughtGesture(float bottom, float left, string thought)
        {
            GUI.Box(new Rect(left, bottom + 2, 38, 55), "");
            GUI.DrawTexture(new Rect(left + 4, bottom + 6, 13, 20), Texture2D.whiteTexture);
            Line(new Vector2(left + 46, bottom + 35), new Vector2(left + 74, bottom + 35));
            GUI.Label(new Rect(left + 68, bottom + 24, 14, 22), ">");
            Key(new Rect(left + 82, bottom + 20, 110, 30), thought);
        }

        static void AttackKeys(float bottom, float left, bool byThought)
        {
            if (byThought) { ThoughtGesture(bottom, left, "Atacar"); return; }
            GUI.Box(new Rect(left, bottom + 2, 38, 55), "");
            GUI.color = new Color(1, .72f, .2f);
            GUI.DrawTexture(new Rect(left + 4, bottom + 6, 13, 20), Texture2D.whiteTexture);
            GUI.color = Color.white;
            Key(new Rect(left + 55, bottom + 20, 32, 30), "K");
        }

        static void Key(Rect area, string key)
        {
            GUI.Box(area, key, new GUIStyle(GUI.skin.box) { alignment = TextAnchor.MiddleCenter, fontSize = 18 });
        }

        static void Line(Vector2 from, Vector2 to)
        {
            Matrix4x4 previous = GUI.matrix;
            GUIUtility.RotateAroundPivot(Mathf.Atan2(to.y - from.y, to.x - from.x) * Mathf.Rad2Deg, from);
            GUI.DrawTexture(new Rect(from.x, from.y, Vector2.Distance(from, to), 2), Texture2D.whiteTexture);
            GUI.matrix = previous;
        }
    }
}
