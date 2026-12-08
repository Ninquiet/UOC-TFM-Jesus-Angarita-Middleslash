using UnityEngine;
using UnityEngine.InputSystem;

namespace Aberracion
{
    [RequireComponent(typeof(CharacterActionStateMachine))]
    public sealed class PrototypePlayer : MonoBehaviour
    {
        public InputActionAsset controls;
        public Camera viewCamera;

        public bool AcceptInput { get; set; } = true;

        InputActionAsset ownedControls;
        InputAction moveAction;
        InputAction attackAction;
        InputAction sheatheAction;
        InputAction jumpAction;
        CharacterActionStateMachine actions;

        void Awake()
        {
            actions = GetComponent<CharacterActionStateMachine>();
            ownedControls = Instantiate(controls);
            moveAction = ownedControls.FindAction("Player/Move", true);
            attackAction = ownedControls.FindAction("Player/Attack", true);
            sheatheAction = ownedControls.FindAction("Player/Sheathe", true);
            jumpAction = ownedControls.FindAction("Player/Jump", true);
        }

        void OnEnable() => moveAction.actionMap.Enable();
        void OnDisable() => moveAction.actionMap.Disable();
        void OnDestroy() => Destroy(ownedControls);

        void Update()
        {
            if (!AcceptInput)
                return;

            Vector2 input = moveAction.ReadValue<Vector2>();
            Vector3 right = Vector3.ProjectOnPlane(viewCamera.transform.right, Vector3.up).normalized;
            Vector3 forward = Vector3.Cross(right, Vector3.up);
            Vector3 direction = right * input.x + forward * input.y;
            var command = new CharacterActionInput(direction, transform.forward,
                attackAction.WasPressedThisFrame(), sheatheAction.WasPressedThisFrame(),
                jumpAction.WasPressedThisFrame(), jumpAction.IsPressed());
            actions.Tick(command, Time.deltaTime);
        }

    }
}
