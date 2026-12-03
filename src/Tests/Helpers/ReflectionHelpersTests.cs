#if DEBUG
using OutwardBasicChatCommands.Tests.Utilities;
using OutwardBasicChatCommands.Utility.Enums;
using OutwardBasicChatCommands.Utility.Helpers;

namespace OutwardBasicChatCommands.Tests.Helpers
{
    [Category("ReflectionHelpers")]
    public static class ReflectionHelpersTests
    {
        [Test]
        public static void CharacterCameraStateFieldsResolvable()
        {
            Assert.IsNotNull(ReflectionHelpers.GetField(typeof(CharacterCamera), CharacterCameraFields.DialogueOffset));
            Assert.IsNotNull(ReflectionHelpers.GetField(typeof(CharacterCamera), CharacterCameraFields.CameraSmoothInput));
            Assert.IsNotNull(ReflectionHelpers.GetField(typeof(CharacterCamera), CharacterCameraFields.SmoothCameraInput));
            Assert.IsNotNull(ReflectionHelpers.GetField(typeof(CharacterCamera), CharacterCameraFields.CameraSmoothAutoInput));
            Assert.IsNotNull(ReflectionHelpers.GetField(typeof(CharacterCamera), CharacterCameraFields.Shaker));
        }
    }
}
#endif