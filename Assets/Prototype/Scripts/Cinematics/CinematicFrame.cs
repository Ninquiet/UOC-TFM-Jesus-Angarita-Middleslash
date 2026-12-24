using System.Collections;
using UnityEngine;

namespace Aberracion
{
    public sealed class CinematicFrame : MonoBehaviour
    {
        [Range(0, .2f)] public float barHeight = .09f;
        public float Fade { get; set; }
        float bars;
        bool wanted;
        GUIStyle hint;

        public void ShowBars(bool show) => wanted = show;
        void Update() => bars = Mathf.MoveTowards(bars, wanted ? 1 : 0, Time.unscaledDeltaTime * 2);

        public IEnumerator FadeTo(float target, float duration)
        {
            float initial = Fade;
            for (float time = 0; time < duration; time += Time.unscaledDeltaTime)
            {
                Fade = Mathf.Lerp(initial, target, time / duration);
                yield return null;
            }
            Fade = target;
        }

        void OnGUI()
        {
            GUI.depth = -90;
            if (Event.current.type != EventType.Repaint || (bars <= 0 && Fade <= 0)) return;
            float height = Screen.height * barHeight * Mathf.SmoothStep(0, 1, bars);
            GUI.color = Color.black;
            GUI.DrawTexture(new Rect(0, 0, Screen.width, height), Texture2D.whiteTexture);
            GUI.DrawTexture(new Rect(0, Screen.height - height, Screen.width, height), Texture2D.whiteTexture);
            hint ??= new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleRight };
            hint.fontSize = Mathf.RoundToInt(Screen.height * .018f);
            GUI.color = new Color(1, 1, 1, .5f * bars);
            GUI.Label(new Rect(0, Screen.height - height, Screen.width - Screen.height * .04f, height), "Espacio: saltar", hint);
            GUI.color = new Color(0, 0, 0, Fade);
            GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), Texture2D.whiteTexture);
            GUI.color = Color.white;
        }
    }
}
