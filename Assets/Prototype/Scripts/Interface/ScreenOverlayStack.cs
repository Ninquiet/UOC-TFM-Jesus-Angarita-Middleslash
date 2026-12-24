using UnityEngine;

namespace Aberracion
{
    public sealed class ScreenOverlayStack : MonoBehaviour
    {
        public ChaosPresentation chaos;
        public ChaosOutlineRegistry outlines;
        public FocusCorridor focus;
        public PrototypeHud hud;
        public CheckpointTransition checkpoint;
        public LessonControlPrompt lessonControls;

        void OnGUI()
        {
            GUI.depth = 20;
            if(chaos && chaos.isActiveAndEnabled) chaos.RenderOverlay();
            if(outlines && outlines.isActiveAndEnabled) outlines.RenderOverlay();
            if(focus && focus.isActiveAndEnabled) focus.RenderOverlay();
            if(hud && hud.isActiveAndEnabled) hud.RenderOverlay();
            if(lessonControls && lessonControls.isActiveAndEnabled) lessonControls.RenderOverlay();
            if(checkpoint && checkpoint.isActiveAndEnabled) checkpoint.RenderOverlay();
        }
    }
}
