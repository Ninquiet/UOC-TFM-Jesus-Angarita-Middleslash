using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

namespace Aberracion
{
    public sealed class FloatingDamageNumbers : MonoBehaviour
    {
        public DamageableActor actor;
        public Camera viewCamera;
        [Min(.1f)] public float lifetime = .85f;
        [Min(0)] public float height = 1.15f;
        [Min(0)] public float rise = .95f;
        [Min(1)] public float strongHitDamage = 100;
        [Min(.1f)] public float minimumScale = .85f;
        [Min(.1f)] public float maximumScale = 2.2f;
        [Range(0, 1)] public float impactPunch = .35f;
        public float ScaleFor(float damage) => Mathf.Lerp(minimumScale, maximumScale, EmphasisFor(damage));
        float EmphasisFor(float damage) => Mathf.Clamp01(damage / Mathf.Max(1, strongHitDamage));

        readonly List<Popup> popups = new List<Popup>();
        GUIStyle label;

        struct Popup
        {
            public Vector3 Origin;
            public float Started;
            public string Text;
            public float Emphasis;
            public float Duration;
        }

        void OnEnable()
        {
            actor.ImpactReceived += ShowDamage;
            actor.HitBlocked += ShowBlocked;
        }

        void OnDisable()
        {
            actor.ImpactReceived -= ShowDamage;
            actor.HitBlocked -= ShowBlocked;
            popups.Clear();
        }

        void ShowDamage(float damage) => ShowPopup(damage.ToString("0.#", CultureInfo.InvariantCulture), EmphasisFor(damage));

        void ShowBlocked() => ShowPopup("BLOQUEADO", 0);

        void ShowPopup(string text, float emphasis)
        {
            popups.Add(new Popup
            {
                Origin = transform.position + Vector3.up * height,
                Started = Time.time,
                Text = text,
                Emphasis = emphasis,
                Duration = lifetime * Mathf.Lerp(1, 1.25f, emphasis)
            });
        }

        void Update() => popups.RemoveAll(popup => Time.time - popup.Started >= popup.Duration);

        void OnGUI()
        {
            if (Event.current.type != EventType.Repaint || popups.Count == 0)
                return;

            label ??= new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontStyle = FontStyle.Bold };
            float baseSize = Mathf.Clamp(Screen.height / 32f, 16f, 32f);
            Color previousColor = GUI.color;

            foreach (var popup in popups)
            {
                float age = Time.time - popup.Started;
                float progress = Mathf.Clamp01(age / popup.Duration);
                float punch = Mathf.Sin(Mathf.Clamp01(age / .16f) * Mathf.PI) * impactPunch * popup.Emphasis;
                float scale = Mathf.Lerp(minimumScale, maximumScale, popup.Emphasis) * (1 + punch);
                label.fontSize = Mathf.RoundToInt(baseSize * scale);
                Vector3 screen = viewCamera.WorldToScreenPoint(popup.Origin + Vector3.up * (progress * rise * (1 + popup.Emphasis * .35f)));
                if (screen.z <= 0)
                    continue;

                float textHeight = label.fontSize * 1.6f;
                var rect = new Rect(screen.x - 180, Screen.height - screen.y - textHeight / 2, 360, textHeight);
                float opacity = 1 - Mathf.SmoothStep(0, 1, Mathf.InverseLerp(.4f, 1, progress));
                GUI.color = new Color(0, 0, 0, opacity);
                label.normal.textColor = Color.white;
                float shadow = Mathf.Lerp(1, 3, popup.Emphasis);
                GUI.Label(new Rect(rect.x + shadow, rect.y + shadow, rect.width, rect.height), popup.Text, label);
                Color color = Color.Lerp(new Color(1, .85f, .47f), new Color(1, .45f, .15f), popup.Emphasis);
                color.a = opacity;
                GUI.color = color;
                GUI.Label(rect, popup.Text, label);
            }

            GUI.color = previousColor;
        }
    }
}
