using UnityEngine;
using UnityEngine.InputSystem;

namespace TopDownCombat
{
    /// <summary>A character controlled with the keyboard and mouse.</summary>
    public class Player : Character
    {
        private Camera mainCamera;
        private Vector2 moveInput;
        private Vector2 mouseScreenPosition;

        protected override string TargetTag => "Enemy";

        protected override void Awake()
        {
            base.Awake();
            mainCamera = Camera.main;
        }

        private void FixedUpdate() => Move(moveInput);

        // Converted every frame because the camera moves with the player.
        private void Update() => LookAt(mainCamera.ScreenToWorldPoint(mouseScreenPosition));

        // The methods below are called by the Player Input component.
        public void OnMove(InputAction.CallbackContext context) => moveInput = context.ReadValue<Vector2>();

        public void OnAim(InputAction.CallbackContext context)
        {
            if (context.performed) mouseScreenPosition = context.ReadValue<Vector2>();
        }

        public void OnShoot(InputAction.CallbackContext context)
        {
            if (context.performed) TryShoot();
        }
    }
}
