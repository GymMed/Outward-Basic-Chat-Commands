using UnityEngine;

namespace OutwardBasicChatCommands.Utility.Helpers
{
    public static class NoClipCameraRig
    {
        public const string VerticalHolderName = "CameraVerticalHolder";

        public static Transform FindVerticalHolder(CharacterCamera camera)
        {
            if (camera == null)
            {
                return null;
            }

            return camera.transform.Find(VerticalHolderName);
        }

        public static void ReadPose(Transform camera, Transform holder, out float yaw, out float pitch)
        {
            yaw = camera.eulerAngles.y;

            pitch = holder == null
                ? Mathf.DeltaAngle(0f, camera.eulerAngles.x)
                : Mathf.DeltaAngle(0f, holder.localEulerAngles.x);
        }

        public static void WriteFlightPose(Transform camera, Transform holder, float yaw, float pitch)
        {
            if (holder != null)
            {
                holder.localRotation = Quaternion.identity;
            }

            camera.rotation = Quaternion.Euler(pitch, yaw, 0f);
        }

        public static void Translate(Transform camera, Vector3 worldDelta)
        {
            camera.position += worldDelta;
        }

        public static void Park(CharacterCamera camera)
        {
            if (camera == null)
            {
                return;
            }

            camera.enabled = false;
        }

        public static void Unpark(CharacterCamera camera)
        {
            if (camera == null)
            {
                return;
            }

            camera.enabled = true;
        }

        public static void Restore(CharacterCamera camera)
        {
            if (camera == null)
            {
                return;
            }

            camera.ResetCameraToPlayer();

            if (camera.CameraScript != null)
            {
                camera.LinkCamera(camera.CameraScript);
            }
        }

        public static void RebaseShaker(Camera childCamera)
        {
            if (childCamera == null)
            {
                return;
            }

            CameraShaker shaker = childCamera.GetComponent<CameraShaker>();

            if (shaker == null)
            {
                return;
            }

            shaker.RealPosition = childCamera.transform.localPosition;
            shaker.RealRotation = Quaternion.identity;
        }
    }
}
