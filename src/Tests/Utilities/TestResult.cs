#if DEBUG
namespace OutwardBasicChatCommands.Tests.Utilities
{
    public struct TestResult
    {
        public string TestName;
        public string Category;
        public bool Passed;
        public string Message;

        public TestResult(string testName, string category, bool passed, string message = "")
        {
            TestName = testName;
            Category = category;
            Passed = passed;
            Message = message;
        }
    }
}
#endif
