namespace OutwardBasicChatCommands.Utility.Data
{
    public class SkillOperationResult
    {
        public int Requested { get; private set; }

        public int Succeeded { get; private set; }

        public int Skipped { get; private set; }

        public bool Cancelled { get; internal set; }

        public void Begin(int requested)
        {
            Requested = requested;
            Succeeded = 0;
            Skipped = 0;
            Cancelled = false;
        }

        public void Succeed()
        {
            Succeeded++;
        }

        public void Skip()
        {
            Skipped++;
        }

        public int Processed => Succeeded + Skipped;

        public string Describe(string verb)
        {
            if (Cancelled)
            {
                return $"{verb} {Succeeded} of {Requested} skills before the operation was cancelled!";
            }

            return $"{verb} {Succeeded} of {Requested} skills! ({Skipped} skipped)";
        }
    }
}