using OutwardBasicChatCommands.Utility.Data;
using UnityEngine;

namespace OutwardBasicChatCommands.Utility.Helpers
{
    public static class NoClipPlayerState
    {
        public static void Capture(NoClipContext context)
        {
            if (context == null || context.Character == null)
            {
                return;
            }

            CharacterControl control = context.Character.CharacterControl;
            context.WasInputLocked = control != null && control.InputLocked;

            context.Visuals = context.Character.Visuals;
            context.HideVisuals = context.Visuals != null && context.Visuals.gameObject.activeSelf;
        }

        public static void Apply(NoClipContext context)
        {
            if (context == null || context.Character == null)
            {
                return;
            }

            CharacterControl control = context.Character.CharacterControl;
            if (control != null)
            {
                control.InputLocked = true;
            }

            if (context.HideVisuals && context.Visuals != null)
            {
                context.Visuals.gameObject.SetActive(false);
            }
        }

        public static void PlaceAtCamera(NoClipContext context)
        {
            if (context == null || context.Character == null || context.Camera == null)
            {
                return;
            }

            Vector3 targetPosition = context.Camera.transform.position;
            context.Character.Teleport(targetPosition, context.Character.transform.rotation);

#if DEBUG
            Vector3 actualPosition = context.Character.transform.position;
            float distance = Vector3.Distance(actualPosition, targetPosition);

            if (distance > 1f)
            {
                OBCC.LogMessage($"NoClipPlayerState@PlaceAtCamera: teleport did not stick (target {targetPosition}, actual {actualPosition}, delta {distance:F3}).");
            }
            else
            {
                OBCC.LogMessage($"NoClipPlayerState@PlaceAtCamera: teleported to {targetPosition} (actual {actualPosition}, delta {distance:F3}).");
            }
#endif
        }

        public static void Release(NoClipContext context)
        {
            if (context == null || context.Character == null)
            {
                return;
            }

            CharacterControl control = context.Character.CharacterControl;
            if (control != null)
            {
                control.InputLocked = context.WasInputLocked;
            }

            if (context.HideVisuals && context.Visuals != null)
            {
                context.Visuals.gameObject.SetActive(true);
            }
        }
    }
}
