using OutwardBasicChatCommands.Utility.Data;
using OutwardBasicChatCommands.Utility.Enums;
using UnityEngine;

namespace OutwardBasicChatCommands.Utility.Helpers
{
    public static class NoClipCameraState
    {
        public static NoClipCameraSnapshot Capture(CharacterCamera camera)
        {
            if (camera == null)
            {
                return null;
            }

            CharacterCamera.CameraModes view = CharacterCamera.CameraModes.Normal;

            if (camera.InZoomMode)
            {
                view = CharacterCamera.CameraModes.Zoom;
            }
            else if (camera.InDeployBuildingMode)
            {
                view = CharacterCamera.CameraModes.DeployBuilding;
            }

            Transform holder = NoClipCameraRig.FindVerticalHolder(camera);

            return new NoClipCameraSnapshot
            {
                ViewMode = view,
                LookAtTransform = camera.LookAtTransform,
                OverrideTransform = camera.OverrideTransform,
                Offset = camera.Offset,
                DialogueOffset = ReflectionHelpers.ReadVector3(camera, CharacterCameraFields.DialogueOffset),
                HolderLocalEuler = holder != null ? holder.localEulerAngles : Vector3.zero,
                CameraChildLocalPosition = camera.CameraScript != null
                    ? camera.CameraScript.transform.localPosition
                    : Vector3.zero
            };
        }

        public static void Restore(CharacterCamera camera, NoClipCameraSnapshot snapshot, float flightYaw, float flightPitch)
        {
            if (camera == null)
            {
                return;
            }

            NoClipCameraRig.Restore(camera);

            if (snapshot == null)
            {
                return;
            }

            camera.SetCameraMode(snapshot.ViewMode);
            camera.LookAtTransform = snapshot.LookAtTransform;
            camera.OverrideTransform = snapshot.OverrideTransform;
            camera.Offset = snapshot.Offset;

            ReflectionHelpers.WriteVector3(camera, CharacterCameraFields.DialogueOffset, snapshot.DialogueOffset);

            Transform holder = NoClipCameraRig.FindVerticalHolder(camera);

            if (holder != null)
            {
                holder.localEulerAngles = new Vector3(flightPitch, 0f, 0f);
            }

            camera.transform.rotation = holder == null
                ? Quaternion.Euler(flightPitch, flightYaw, 0f)
                : Quaternion.Euler(0f, flightYaw, 0f);

            if (camera.CameraScript != null)
            {
                camera.CameraScript.transform.localPosition = snapshot.CameraChildLocalPosition;
            }
        }

        public static void ZeroSmoothingInputs(CharacterCamera camera)
        {
            if (camera == null)
            {
                return;
            }

            ReflectionHelpers.WriteVector2(camera, CharacterCameraFields.SmoothCameraInput, Vector2.zero);
            ReflectionHelpers.WriteVector2(camera, CharacterCameraFields.CameraSmoothInput, Vector2.zero);
            ReflectionHelpers.WriteVector2(camera, CharacterCameraFields.CameraSmoothAutoInput, Vector2.zero);
        }
    }
}