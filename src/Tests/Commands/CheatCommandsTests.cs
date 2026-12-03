#if DEBUG
using OutwardBasicChatCommands.Tests.Utilities;
using OutwardBasicChatCommands.Utility.Helpers;

namespace OutwardBasicChatCommands.Tests.Commands
{
    [Category("CheatCommands")]
    public static class CheatCommandsTests
    {
        [Test]
        public static void NoClip_EnableWithoutCharacter_IsRejected()
        {
            var character = CharacterManager.Instance?.GetFirstLocalCharacter();
            if (character != null)
                return;

            Assert.IsFalse(NoClipSession.Enable(Utility.Data.NoClipSettings.Default), "Enable must fail without a local character");
            Assert.IsNotNull(NoClipSession.LastError, "A rejection reason should be reported");
            Assert.IsFalse(NoClipSession.IsActive, "Session must not be marked active after a failed enable");
        }

        [Test]
        public static void NoClip_DisableWhenInactive_IsRejected()
        {
            if (NoClipSession.IsActive)
                return;

            Assert.IsFalse(NoClipSession.Disable(), "Disable must fail when not enabled");
            Assert.IsNotNull(NoClipSession.LastError, "A rejection reason should be reported");
        }

        [Test]
        public static void NoClip_DefaultSettings_AreSane()
        {
            var settings = Utility.Data.NoClipSettings.Default;

            Assert.IsTrue(settings.MoveSpeed > 0f, "Move speed must be positive");
            Assert.IsTrue(settings.FastMultiplier > 1f, "Boost multiplier must exceed 1");
            Assert.IsTrue(settings.LookSensitivity > 0f, "Look sensitivity must be positive");
        }
    }
}
#endif