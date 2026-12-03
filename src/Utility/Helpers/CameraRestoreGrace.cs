using UnityEngine;

namespace OutwardBasicChatCommands.Utility.Helpers
{
    public sealed class CameraRestoreGrace : MonoBehaviour
    {
        public const int DefaultFrameCount = 15;

        private CharacterCamera _camera;
        private int _framesRemaining;

        public static void Start(CharacterCamera camera)
        {
            if (camera == null)
            {
                return;
            }

            CameraRestoreGrace[] existing = CoroutineRunner.Instance.gameObject.GetComponents<CameraRestoreGrace>();

            foreach (CameraRestoreGrace grace in existing)
            {
                Destroy(grace);
            }

            CoroutineRunner.Instance.gameObject.AddComponent<CameraRestoreGrace>().Configure(camera);
        }

        public void Configure(CharacterCamera camera)
        {
            _camera = camera;
            _framesRemaining = DefaultFrameCount;
        }

        private void LateUpdate()
        {
            if (_framesRemaining <= 0 || _camera == null)
            {
                Destroy(this);
                return;
            }

            NoClipCameraState.ZeroSmoothingInputs(_camera);
            _framesRemaining--;
        }
    }
}