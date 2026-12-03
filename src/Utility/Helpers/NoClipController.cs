using OutwardBasicChatCommands.Utility.Data;
using UnityEngine;

namespace OutwardBasicChatCommands.Utility.Helpers
{
    public sealed class NoClipController : MonoBehaviour
    {
        private NoClipContext _context;

        public void Configure(NoClipContext context)
        {
            _context = context;
        }

        public void Detach()
        {
            _context = null;
        }

        private void Update()
        {
            if (!IsActive)
            {
                return;
            }

            CharacterUI characterUI = _context.Character.CharacterUI;

            if (characterUI != null && characterUI.IsMenuFocused)
            {
                return;
            }

            HandleLook();
            HandleMovement();
        }

        private void LateUpdate()
        {
            if (!IsActive)
            {
                return;
            }

            NoClipCameraRig.Park(_context.Camera);
            NoClipPlayerState.Apply(_context);
        }

        private bool IsActive => _context != null;

        private void HandleLook()
        {
            NoClipSettings settings = _context.Settings;

            _context.Yaw += Input.GetAxis("Mouse X") * settings.LookSensitivity;
            _context.Pitch = Mathf.Clamp(
                _context.Pitch - Input.GetAxis("Mouse Y") * settings.LookSensitivity,
                -89f,
                89f);

            NoClipCameraRig.WriteFlightPose(
                _context.Camera.transform,
                _context.VerticalHolder,
                _context.Yaw,
                _context.Pitch);
        }

        private void HandleMovement()
        {
            Transform cameraTransform = _context.Camera.transform;
            Vector3 direction = Vector3.zero;

            if (Input.GetKey(KeyCode.W)) direction += cameraTransform.forward;
            if (Input.GetKey(KeyCode.S)) direction -= cameraTransform.forward;
            if (Input.GetKey(KeyCode.D)) direction += cameraTransform.right;
            if (Input.GetKey(KeyCode.A)) direction -= cameraTransform.right;
            if (Input.GetKey(KeyCode.E)) direction += Vector3.up;
            if (Input.GetKey(KeyCode.Q)) direction -= Vector3.up;

            if (direction.sqrMagnitude <= 0f)
            {
                return;
            }

            direction.Normalize();

            NoClipSettings settings = _context.Settings;
            float speed = settings.MoveSpeed
                * (Input.GetKey(KeyCode.LeftShift) ? settings.FastMultiplier : 1f);

            NoClipCameraRig.Translate(cameraTransform, direction * speed * Time.deltaTime);
        }
    }
}
