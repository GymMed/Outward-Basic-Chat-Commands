namespace OutwardBasicChatCommands.Utility.Data
{
    public struct NoClipSettings
    {
        public float MoveSpeed;
        public float FastMultiplier;
        public float LookSensitivity;

        public NoClipSettings(float moveSpeed, float fastMultiplier, float lookSensitivity)
        {
            MoveSpeed = moveSpeed;
            FastMultiplier = fastMultiplier;
            LookSensitivity = lookSensitivity;
        }

        public static NoClipSettings Default => new NoClipSettings(20f, 3f, 2f);
    }
}