using System.Collections;
using UnityEngine;

namespace OutwardBasicChatCommands.Utility.Helpers
{
    public sealed class CameraLockstepGuard : MonoBehaviour
    {
        private Coroutine _routine;

        public static void Start()
        {
            if (CoroutineRunner.Instance == null)
            {
                return;
            }

            if (CoroutineRunner.Instance.gameObject.GetComponent<CameraLockstepGuard>() != null)
            {
                return;
            }

            CoroutineRunner.Instance.gameObject.AddComponent<CameraLockstepGuard>();
        }

        private void OnEnable()
        {
            _routine = StartCoroutine(SyncShaker());
        }

        private void OnDisable()
        {
            if (_routine != null)
            {
                StopCoroutine(_routine);
                _routine = null;
            }
        }

        private IEnumerator SyncShaker()
        {
            WaitForEndOfFrame endOfFrame = new WaitForEndOfFrame();

            while (true)
            {
                yield return endOfFrame;

                CharacterCamera camera = ResolveCamera();

                if (camera == null || camera.CameraScript == null)
                {
                    continue;
                }

                NoClipCameraRig.RebaseShaker(camera.CameraScript);
            }
        }

        private static CharacterCamera ResolveCamera()
        {
            Character character = CharacterManager.Instance != null
                ? CharacterManager.Instance.GetFirstLocalCharacter()
                : null;

            return character == null ? null : character.CharacterCamera;
        }
    }
}