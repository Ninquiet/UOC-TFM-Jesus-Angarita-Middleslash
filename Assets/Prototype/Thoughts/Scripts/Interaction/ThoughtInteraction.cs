using UnityEngine;
using UnityEngine.InputSystem;

namespace Aberracion.Thoughts
{
    public sealed class ThoughtInteraction : MonoBehaviour
    {
        public ThoughtSession session;
        public Camera view;
        public PauseMenu pause;
        [Min(0)] public float interruptionGrace = .3f;
        float acceptsSelectionAt;
        public ThoughtUiLayout Layout { get; private set; }
        public ThoughtCharge Charge { get; private set; }
        ThoughtPlacement placement;
        public event System.Action<ThoughtToken, ThoughtToken, Vector2> MergeRefused;
        ThoughtPointerAssist assist;
        ThoughtToken dragged;
        public ThoughtToken Dragged
        {
            get => dragged;
            private set
            {
                if (dragged != null) dragged.Held = false;
                dragged = value;
                if (dragged != null) dragged.Held = true;
            }
        }
        public ThoughtToken Selected { get; private set; }
        public ThoughtToken Hovered => Reviewing && Dragged == null ? Layout.Hit(Pointer) : null;
        Vector2 reach;
        public Vector2 Pointer => Layout.Center + reach;
        public bool Pressing { get; private set; }
        public bool PointerActive => Selecting || Reviewing;
        public bool Selecting { get; private set; }
        public bool Reviewing { get; private set; }
        public bool DraggingToOblivion => Dragged != null && !Layout.InMind(Pointer) &&
            !Layout.Notebook.Contains(Pointer);
        void Awake()
        {
            Layout = new ThoughtUiLayout(session, view);
            Charge = new ThoughtCharge(session.settings);
            placement = new ThoughtPlacement(session, Layout, (target, token, pointer) => MergeRefused?.Invoke(target, token, pointer));
            assist = new ThoughtPointerAssist(session, Layout);
        }
        void OnEnable()
        {
            session.Reset += ExitReview;
            session.actor.ImpactReceived += OnImpact;
        }
        void OnDisable()
        {
            session.Reset -= ExitReview;
            session.actor.ImpactReceived -= OnImpact;
            ExitReview();
        }
        void OnImpact(float damage) { if (Reviewing) InterruptReview(); }
        void OnApplicationFocus(bool focused) { if (!focused) ExitReview(); }
        void Update()
        {
            var mouse = Mouse.current;
            if (mouse == null) return;
            Pressing = mouse.leftButton.isPressed && !(pause && pause.IsOpen);
            if (pause && pause.IsOpen) { Cancel(); return; }
            if (Reviewing && !session.CanOrganize) InterruptReview();
            var keyboard = Keyboard.current;
            if (keyboard != null && keyboard.eKey.wasPressedThisFrame) ToggleReview();
            if (mouse.leftButton.wasPressedThisFrame)
            {
                if (Reviewing) BeginOrganization();
                else Begin();
            }
            else Steer(mouse.delta.ReadValue());
            Charge.Tick(Selected, Time.deltaTime);
            if (mouse.rightButton.wasPressedThisFrame && Reviewing && Dragged == null) placement.Kick(Pointer);
            if (mouse.leftButton.wasReleasedThisFrame && (Selecting || Dragged != null)) Release();
        }
        void LateUpdate()
        {
            Layout.Opening = Mathf.MoveTowards(Layout.Opening, Reviewing ? 1 : 0, Time.unscaledDeltaTime / .28f);
        }
        void Steer(Vector2 movement)
        {
            Vector2 step = new Vector2(movement.x, -movement.y) * session.settings.pointerSensitivity * Layout.Scale;
            if (Reviewing) reach = Contain(assist.Guide(Pointer, step, Dragged) - Layout.Center);
            else if (Selecting) reach = Contain(reach + step);
            RefreshGesture();
        }
        Vector2 Contain(Vector2 offset)
        {
            if (Selecting) return Vector2.ClampMagnitude(offset, Layout.Radius);
            Vector2 center = Layout.Center;
            return new Vector2(Mathf.Clamp(offset.x, -center.x, Screen.width - center.x), Mathf.Clamp(offset.y, -center.y, Screen.height - center.y));
        }
        void RefreshGesture()
        {
            if (session.Blocked || (Dragged != null && Dragged.Location == ThoughtLocation.Gone)) Cancel();
            if (!Selecting) return;
            Selected = reach.magnitude >= session.settings.gestureDistance * Layout.Scale
                ? session.Inventory.Wheel.AtAngle(Mathf.Atan2(-reach.y, reach.x) * Mathf.Rad2Deg) : null;
        }
        void Begin()
        {
            Cancel();
            if (session.Blocked || Reviewing || Time.unscaledTime < acceptsSelectionAt) return;
            reach = Vector2.zero;
            Selecting = true;
        }
        void BeginOrganization()
        {
            Cancel();
            if (session.Blocked || !Reviewing) return;
            Dragged = Layout.Hit(Pointer);
        }
        void Release()
        {
            RefreshGesture();
            if (Dragged != null && session.CanOrganize) placement.Drop(Dragged, Pointer);
            else if (Selecting && Selected != null) session.Execute(Selected, Charge.Hits);
            Cancel();
        }
        public void Cancel()
        {
            Dragged = Selected = null;
            Selecting = false;
            Charge?.Clear();
        }
        public void ToggleReview()
        {
            if (Reviewing) { ExitReview(); return; }
            if (!session.CanOrganize) return;
            Cancel();
            session.BeginMeditation();
            reach = Vector2.zero;
            assist.Release();
            Reviewing = true;
        }
        void InterruptReview()
        {
            ExitReview();
            acceptsSelectionAt = Time.unscaledTime + interruptionGrace;
        }
        public void ExitReview()
        {
            Cancel();
            Reviewing = false;
            session.EndMeditation();
        }
    }
}
