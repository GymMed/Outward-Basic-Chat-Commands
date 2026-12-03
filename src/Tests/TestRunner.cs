#if DEBUG
using OutwardBasicChatCommands.Tests.Commands;
using OutwardBasicChatCommands.Tests.Helpers;
using OutwardBasicChatCommands.Tests.Utilities;
using System.Collections.Generic;
using System.Diagnostics;
using System.Reflection;

namespace OutwardBasicChatCommands.Tests
{
    public static class TestRunner
    {
        private static bool _hasRun = false;

        public static void RunAll()
        {
            if (_hasRun) return;
            _hasRun = true;

            OBCC.LogMessage("[Tests] Running tests...");

            var sw = Stopwatch.StartNew();

            List<TestResult> allResults = new();
            allResults.AddRange(RunTestsInClass(typeof(ChatArgumentParsingTests)));
            allResults.AddRange(RunTestsInClass(typeof(RecipeCommandsTests)));
            allResults.AddRange(RunTestsInClass(typeof(StatusEffectsCommandsTests)));
            allResults.AddRange(RunTestsInClass(typeof(StatusEffectListParserTests)));
            allResults.AddRange(RunTestsInClass(typeof(SkillCommandsTests)));
            allResults.AddRange(RunTestsInClass(typeof(CheatCommandsTests)));
            allResults.AddRange(RunTestsInClass(typeof(NoClipCameraRigTests)));
            allResults.AddRange(RunTestsInClass(typeof(NoClipPlayerStateTests)));
            allResults.AddRange(RunTestsInClass(typeof(ReflectionHelpersTests)));
            allResults.AddRange(RunTestsInClass(typeof(SceneEnemiesTests)));
            allResults.AddRange(RunTestsInClass(typeof(SceneEnemiesFormatterTests)));

            sw.Stop();

            int passed = 0;
            int failed = 0;

            foreach (TestResult result in allResults)
            {
                if (result.Passed)
                {
                    passed++;
                }
                else
                {
                    failed++;
                    OBCC.LogMessage($"[Tests] FAIL [{result.Category}]: {result.TestName} - {result.Message}");
                }
            }

            OBCC.LogMessage($"[Tests] Total: {passed} passed, {failed} failed ({allResults.Count} tests, {sw.ElapsedMilliseconds}ms)");
        }

        private static List<TestResult> RunTestsInClass(System.Type testClassType)
        {
            List<TestResult> results = new();

            string category = "Unknown";
            var categoryAttr = testClassType.GetCustomAttribute<CategoryAttribute>();
            if (categoryAttr != null)
            {
                category = categoryAttr.Name;
            }

            MethodInfo[] methods = testClassType.GetMethods(
                BindingFlags.Public | BindingFlags.Static | BindingFlags.DeclaredOnly);

            foreach (MethodInfo method in methods)
            {
                if (method.GetCustomAttribute<TestAttribute>() == null)
                    continue;

                try
                {
                    method.Invoke(null, null);
                    results.Add(new TestResult(method.Name, category, true));
                }
                catch (System.Reflection.TargetInvocationException ex)
                {
                    string message = ex.InnerException?.Message ?? ex.Message;
                    results.Add(new TestResult(method.Name, category, false, message));
                }
                catch (System.Exception ex)
                {
                    results.Add(new TestResult(method.Name, category, false, ex.Message));
                }
            }

            return results;
        }
    }
}
#endif
