using OutwardBasicChatCommands.Utility.Data;
using UnityEngine;

namespace OutwardBasicChatCommands.Utility.Helpers
{
    public static class NoClipSession
    {
        private static NoClipContext _context;
        private static NoClipController _controller;

        public static bool IsActive => _context != null;

        public static string LastError { get; private set; }

        public static bool Enable(NoClipSettings settings)
        {
            if (IsActive)
            {
                LastError = "Noclip is already enabled!";
                return false;
            }

            Character character = CharacterManager.Instance.GetFirstLocalCharacter();

            if (character == null)
            {
                LastError = "No local character found!";
                return false;
            }

            CharacterCamera camera = character.CharacterCamera;

            if (camera == null)
            {
                LastError = "Character camera not available!";
                return false;
            }

            if (character.CharacterControl == null)
            {
                LastError = "Character control not available!";
                return false;
            }

            NoClipContext context = new NoClipContext
            {
                Character = character,
                Camera = camera,
                Settings = settings
            };

            NoClipPlayerState.Capture(context);
            context.VerticalHolder = NoClipCameraRig.FindVerticalHolder(camera);

            float yaw;
            float pitch;
            NoClipCameraRig.ReadPose(camera.transform, context.VerticalHolder, out yaw, out pitch);
            context.Yaw = yaw;
            context.Pitch = pitch;

            context.CameraSnapshot = NoClipCameraState.Capture(camera);
            NoClipCameraRig.Park(camera);
            NoClipCameraRig.WriteFlightPose(camera.transform, context.VerticalHolder, yaw, pitch);
            NoClipPlayerState.Apply(context);

            _context = context;
            _controller = CoroutineRunner.Instance.gameObject.AddComponent<NoClipController>();
            _controller.Configure(context);

            LastError = null;
            return true;
        }

        public static bool Disable()
        {
            if (!IsActive)
            {
                LastError = "Noclip is not enabled!";
                return false;
            }

            NoClipContext context = _context;
            _context = null;

            if (_controller != null)
            {
                _controller.Detach();
                Object.Destroy(_controller);
                _controller = null;
            }

            bool restored = false;

            try
            {
                if (context != null && context.Character != null && context.Camera != null)
                {
                    NoClipPlayerState.PlaceAtCamera(context);
                    NoClipPlayerState.Release(context);
                    NoClipCameraState.Restore(context.Camera, context.CameraSnapshot, context.Yaw, context.Pitch);
                    restored = true;
                }
            }
            catch (System.Exception ex)
            {
                OBCC.LogMessage($"NoClipSession@Disable failed to restore state: {ex.Message}");
            }
            finally
            {
                NoClipCameraRig.Unpark(context?.Camera);
                NoClipCameraRig.RebaseShaker(context?.Camera?.CameraScript);
                CameraLockstepGuard.Start();
                CameraRestoreGrace.Start(context?.Camera);
            }

//#if DEBUG
            // Auto camera-trace disabled by request: noclip must not rely on /cameraDiag internals
            // or flood the log with [camDiag] lines after every disable. Manual debugging can spawn
            // a CameraTraceListener directly on CoroutineRunner.Instance.gameObject when needed.
            //if (context != null && context.Character != null && context.Camera != null)
            //{
            //    CameraTraceListener[] listeners = CoroutineRunner.Instance.gameObject.GetComponents<CameraTraceListener>();
            //
            //    foreach (CameraTraceListener listener in listeners)
            //    {
            //        Object.Destroy(listener);
            //    }
            //
            //    CoroutineRunner.Instance.gameObject.AddComponent<CameraTraceListener>().Configure(context.Character, 4f);
            //}
            //#endif

            LastError = restored ? null : "Could not fully restore the camera state.";
            return restored;
        }
    }
}
