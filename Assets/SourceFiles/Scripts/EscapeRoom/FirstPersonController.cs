using UnityEngine;
using UnityEngine.InputSystem;

namespace EscapeRoom
{
    // Minimal first-person controller for the escape room: WASD move via a
    // CharacterController, mouse look (yaw on the body, pitch on the camera).
    // Look can be frozen by the PlayerInteractor during a drag.
    [RequireComponent(typeof(CharacterController))]
    public class FirstPersonController : MonoBehaviour
    {
        [SerializeField] private Transform cameraPivot;
        [SerializeField] private float moveSpeed = 2.5f;
        [SerializeField] private float lookSensitivity = 0.1f;
        [SerializeField] private float pitchClamp = 85f;
        [SerializeField] private float gravity = -9.81f;

        public bool LookEnabled { get; set; } = true;

        private CharacterController _cc;
        private float _pitch;
        private float _verticalVelocity;

        private void Awake()
        {
            _cc = GetComponent<CharacterController>();
            LockCursor();
        }

        private void OnApplicationFocus(bool hasFocus)
        {
            if (hasFocus) LockCursor();
        }

        private static void LockCursor()
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        private void Update()
        {
            Look();
            Move();
        }

        private void Look()
        {
            Mouse mouse = Mouse.current;
            if (!LookEnabled || mouse == null) return;

            Vector2 d = mouse.delta.ReadValue() * lookSensitivity;
            transform.Rotate(Vector3.up, d.x);
            _pitch = Mathf.Clamp(_pitch - d.y, -pitchClamp, pitchClamp);
            if (cameraPivot != null)
                cameraPivot.localRotation = Quaternion.Euler(_pitch, 0f, 0f);
        }

        private void Move()
        {
            Keyboard kb = Keyboard.current;
            Vector2 input = Vector2.zero;
            if (kb != null)
            {
                if (kb.wKey.isPressed) input.y += 1f;
                if (kb.sKey.isPressed) input.y -= 1f;
                if (kb.dKey.isPressed) input.x += 1f;
                if (kb.aKey.isPressed) input.x -= 1f;
            }

            Vector3 move = transform.right * input.x + transform.forward * input.y;
            move = Vector3.ClampMagnitude(move, 1f) * moveSpeed;

            if (_cc.isGrounded && _verticalVelocity < 0f) _verticalVelocity = -2f;
            _verticalVelocity += gravity * Time.deltaTime;
            move.y = _verticalVelocity;

            _cc.Move(move * Time.deltaTime);
        }
    }
}
