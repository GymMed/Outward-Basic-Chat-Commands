using UnityEngine;

namespace OutwardBasicChatCommands.Utility.Data
{
    public sealed class NoClipContext
    {
        public Character Character { get; set; }

        public CharacterCamera Camera { get; set; }

        public Transform VerticalHolder { get; set; }

        public CharacterVisuals Visuals { get; set; }

        public NoClipSettings Settings { get; set; }

        public bool WasInputLocked { get; set; }

        public bool HideVisuals { get; set; }

        public float Yaw { get; set; }

        public float Pitch { get; set; }

        public NoClipCameraSnapshot CameraSnapshot { get; set; }
    }
}
