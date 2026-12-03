#if DEBUG
using OutwardBasicChatCommands.Tests.Utilities;
using OutwardBasicChatCommands.Utility.Helpers;

namespace OutwardBasicChatCommands.Tests.Commands
{
    [Category("SceneEnemies")]
    public static class SceneEnemiesFormatterTests
    {
        [Test]
        public static void BuildSummary_WithoutSceneName_OmitsLocation()
        {
            Assert.AreEqual("Total 3 enemies!", SceneEnemiesFormatter.BuildSummary(3, null));
            Assert.AreEqual("Total 3 enemies!", SceneEnemiesFormatter.BuildSummary(3, "   "));
        }

        [Test]
        public static void BuildSummary_WithSceneName_IncludesLocation()
        {
            Assert.AreEqual("Total 5 enemies in 'Cierzo'!", SceneEnemiesFormatter.BuildSummary(5, "Cierzo"));
        }
    }
}
#endif
