using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Aberracion
{
    public sealed class TitleScene : MonoBehaviour
    {
        public Camera view;
        public Transform hero;
        public ShaderEffect halo;
        public ShaderEffect motes;
        public TitleView menu;
        public CinematicFrame frame;
        public string campaign = "PrototypePEC2";
        float age;
        bool leaving;

        void Awake()
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            frame.Fade = 1;
        }

        IEnumerator Start()
        {
            menu.Show(this);
            yield return frame.FadeTo(0, .9f);
        }

        public void Play()
        {
            if (leaving) return;
            leaving = true;
            menu.Hide();
            StopAllCoroutines();
            StartCoroutine(EnterCampaign());
        }

        IEnumerator EnterCampaign()
        {
            yield return frame.FadeTo(1, .45f);
            yield return SceneManager.LoadSceneAsync(campaign);
        }

        void LateUpdate()
        {
            age += Time.deltaTime;
            var shot = new OpeningShot
            {
                azimuth = hero.eulerAngles.y + Mathf.Sin(age * .23f) * 4 - 4,
                elevation = 3 + Mathf.Sin(age * .31f),
                size = .86f, fieldOfView = 38, shift = .72f,
                focus = hero.position + Vector3.up * 1.02f
            };
            shot.Apply(view, Vector3.zero);
            halo.FaceCamera(view.transform, hero.position + Vector3.up * 1.15f - shot.Direction * 1.6f, Vector3.up);
            halo.Show(1, .5f * Mathf.Clamp01(age));
            motes.Show(.8f, Mathf.Clamp01(age));
        }
    }
}
