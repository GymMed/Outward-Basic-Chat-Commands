using UnityEngine;

namespace OutwardBasicChatCommands.Utility.Data
{
    public sealed class NoClipCameraSnapshot
    {
        public CharacterCamera.CameraModes ViewMode { get; set; }

        public Transform LookAtTransform { get; set; }

        public Transform OverrideTransform { get; set; }

        public Vector3 Offset { get; set; }

        public Vector3 DialogueOffset { get; set; }

        public Vector3 HolderLocalEuler { get; set; }

        public Vector3 CameraChildLocalPosition { get; set; }
    }
}