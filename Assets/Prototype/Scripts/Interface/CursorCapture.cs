using UnityEngine;

namespace Aberracion
{
    [RequireComponent(typeof(PauseMenu))]
    public sealed class CursorCapture : MonoBehaviour
    {
        PauseMenu menu;

        void Awake() => menu = GetComponent<PauseMenu>();
        void OnDisable() => Apply(CursorLockMode.None);
        void LateUpdate() => Apply(menu.IsOpen ? CursorLockMode.None : CursorLockMode.Locked);

        static void Apply(CursorLockMode mode)
        {
            if (Cursor.lockState != mode) Cursor.lockState = mode;
            bool visible = mode == CursorLockMode.None;
            if (Cursor.visible != visible) Cursor.visible = visible;
        }
    }
}
