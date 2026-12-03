namespace OutwardBasicChatCommands.Utility.Data
{
    public readonly struct StatusEffectListEntry
    {
        public string Name { get; }
        public int? Level { get; }

        public StatusEffectListEntry(string name, int? level)
        {
            Name = name;
            Level = level;
        }
    }
}
