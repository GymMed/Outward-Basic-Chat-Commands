#if DEBUG
using System;

namespace OutwardBasicChatCommands.Tests.Utilities
{
    [AttributeUsage(AttributeTargets.Method)]
    public class TestAttribute : Attribute { }

    [AttributeUsage(AttributeTargets.Class)]
    public class CategoryAttribute : Attribute
    {
        public string Name { get; }

        public CategoryAttribute(string name)
        {
            Name = name;
        }
    }

    public static class Assert
    {
        public static void IsTrue(bool condition, string message = "")
        {
            if (!condition)
                throw new AssertionException($"Expected true but was false. {message}");
        }

        public static void IsFalse(bool condition, string message = "")
        {
            if (condition)
                throw new AssertionException($"Expected false but was true. {message}");
        }

        public static void IsNotNull(object value, string message = "")
        {
            if (value == null)
                throw new AssertionException($"Expected non-null but was null. {message}");
        }

        public static void IsNull(object value, string message = "")
        {
            if (value != null)
                throw new AssertionException($"Expected null but was {value.GetType().Name}. {message}");
        }

        public static void AreEqual(int expected, int actual, string message = "")
        {
            if (expected != actual)
                throw new AssertionException($"Expected {expected} but was {actual}. {message}");
        }

        public static void AreEqual(string expected, string actual, string message = "")
        {
            if (!string.Equals(expected, actual, StringComparison.Ordinal))
                throw new AssertionException($"Expected '{expected}' but was '{actual}'. {message}");
        }
    }

    public class AssertionException : Exception
    {
        public AssertionException(string message) : base(message) { }
    }
}
#endif
