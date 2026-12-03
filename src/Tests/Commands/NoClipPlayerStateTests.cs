#if DEBUG
using OutwardBasicChatCommands.Tests.Utilities;
using OutwardBasicChatCommands.Utility.Data;
using OutwardBasicChatCommands.Utility.Helpers;

namespace OutwardBasicChatCommands.Tests.Commands
{
    [Category("NoClip")]
    public static class NoClipPlayerStateTests
    {
        [Test]
        public static void NoClipPlayerState_PlaceAtCamera_NullContextIsSafe()
        {
            NoClipPlayerState.PlaceAtCamera(null);
            Assert.IsTrue(true);
        }

        [Test]
        public static void NoClipPlayerState_PlaceAtCamera_NullCharacterIsSafe()
        {
            NoClipContext context = new NoClipContext
            {
                Camera = null,
                Character = null
            };

            NoClipPlayerState.PlaceAtCamera(context);
            Assert.IsTrue(true);
        }
    }
}
#endif