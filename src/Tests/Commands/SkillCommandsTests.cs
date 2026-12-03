#if DEBUG
using OutwardBasicChatCommands.Tests.Utilities;
using OutwardBasicChatCommands.Utility.Data;
using OutwardBasicChatCommands.Utility.Enums;
using OutwardBasicChatCommands.Utility.Helpers;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace OutwardBasicChatCommands.Tests.Commands
{
    [Category("SkillCommands")]
    public static class SkillCommandsTests
    {
        [Test]
        public static void GetSkillsData_ReturnsNonEmptyBuckets()
        {
            SkillsData data = SkillsHelpers.GetSkillsData();

            Assert.IsTrue(data.AllSkills.Count() > 0, "Expected at least one skill");
            Assert.IsTrue(data.ActiveSkills.Count() > 0, "Expected at least one active skill");
            Assert.IsTrue(data.PassiveSkills.Count() > 0, "Expected at least one passive skill");
            Assert.IsTrue(data.CosmeticSkills.Count() > 0, "Expected at least one cosmetic skill");
        }

        [Test]
        public static void GetSkillsData_CategoriesAreMutuallyExclusive()
        {
            SkillsData data = SkillsHelpers.GetSkillsData();

            HashSet<int> seen = new();
            int duplicates = 0;

            foreach (Skill skill in data.ActiveSkills.Concat(data.PassiveSkills).Concat(data.CosmeticSkills))
            {
                if (!seen.Add(skill.ItemID))
                {
                    duplicates++;
                }
            }

            Assert.AreEqual(0, duplicates, "A skill ItemID appeared in more than one category");

            HashSet<int> all = new(data.AllSkills.Select(skill => skill.ItemID));

            Assert.AreEqual(data.AllSkills.Count(), all.Count, "AllSkills contains duplicate ItemIDs");
            Assert.AreEqual(0, seen.Count(itemId => !all.Contains(itemId)), "A categorized skill is missing from AllSkills");
            Assert.AreEqual(all.Count, seen.Count, "Category union must cover AllSkills exactly");
        }

        [Test]
        public static void GetSkillsData_CategorySumMatchesTotal()
        {
            SkillsData data = SkillsHelpers.GetSkillsData();

            int sum = data.ActiveSkills.Count() + data.PassiveSkills.Count() + data.CosmeticSkills.Count();

            Assert.AreEqual(data.AllSkills.Count(), sum, "Active + passive + cosmetic should equal the total");
        }

        [Test]
        public static void GetSkillsByType_AllMatchesSkillsData()
        {
            SkillsData data = SkillsHelpers.GetSkillsData();

            Assert.AreEqual(data.AllSkills.Count(), SkillsHelpers.GetSkillsByType(SkillTypes.All).Count);
            Assert.AreEqual(data.ActiveSkills.Count(), SkillsHelpers.GetSkillsByType(SkillTypes.Active).Count);
            Assert.AreEqual(data.PassiveSkills.Count(), SkillsHelpers.GetSkillsByType(SkillTypes.Passive).Count);
            Assert.AreEqual(data.CosmeticSkills.Count(), SkillsHelpers.GetSkillsByType(SkillTypes.Cosmetic).Count);
        }

        [Test]
        public static void GetSkillsByType_ReturnsNewListEachCall()
        {
            List<Skill> first = SkillsHelpers.GetSkillsByType(SkillTypes.All);
            first.Clear();

            Assert.IsTrue(
                SkillsHelpers.GetSkillsByType(SkillTypes.All).Count > 0,
                "Callers must not be able to corrupt the shared skill lists");
        }

        [Test]
        public static void EverySkillHasANonEmptyName()
        {
            List<string> nameless = SkillsHelpers.GetAllSkills()
                .Where(skill => string.IsNullOrWhiteSpace(skill.Name))
                .Select(skill => skill.ItemID.ToString())
                .ToList();

            Assert.IsTrue(nameless.Count == 0, $"Skills without a name: {string.Join(", ", nameless)}");
        }

        [Test]
        public static void FindSkill_ById_ReturnsSameSkill()
        {
            Skill first = SkillsHelpers.GetAllSkills()[0];
            Skill found = SkillsHelpers.FindSkill(first.ItemID.ToString());

            Assert.IsNotNull(found, $"Should find skill by ItemID {first.ItemID}");
            Assert.AreEqual(first.ItemID, found.ItemID);
        }

        [Test]
        public static void FindSkill_ByName_IsCaseInsensitive()
        {
            Skill first = SkillsHelpers.GetAllSkills()[0];
            Skill found = SkillsHelpers.FindSkill(first.Name.ToUpperInvariant());

            Assert.IsNotNull(found, $"Should find skill by name '{first.Name}'");
            Assert.AreEqual(first.ItemID, found.ItemID);
        }

        [Test]
        public static void FindSkill_NullOrEmpty_ReturnsNull()
        {
            Assert.IsNull(SkillsHelpers.FindSkill(null), "null input");
            Assert.IsNull(SkillsHelpers.FindSkill(string.Empty), "empty input");
            Assert.IsNull(SkillsHelpers.FindSkill("   "), "whitespace input");
        }

        [Test]
        public static void FindSkill_Unknown_ReturnsNull()
        {
            Assert.IsNull(SkillsHelpers.FindSkill("NonExistentSkill_987654321"), "unknown name");
        }

        [Test]
        public static void IsLearned_NullCharacter_ReturnsFalse()
        {
            Assert.IsFalse(SkillsHelpers.IsLearned(null, SkillsHelpers.GetAllSkills()[0]));
        }

        [Test]
        public static void LearnSkill_NullCharacter_ReturnsNull()
        {
            Assert.IsNull(SkillsHelpers.LearnSkill(null, SkillsHelpers.GetAllSkills()[0]));
        }

        [Test]
        public static void ForgetSkill_NullCharacter_ReturnsNull()
        {
            Assert.IsNull(SkillsHelpers.ForgetSkill(null, SkillsHelpers.GetAllSkills()[0]));
        }

        [Test]
        public static void TryUseSkill_NullCharacter_ReturnsFalse()
        {
            bool used = SkillsHelpers.TryUseSkill(null, SkillsHelpers.GetAllSkills()[0], out string failure);

            Assert.IsFalse(used, "Should not use a skill without a character");
            Assert.IsNotNull(failure, "Should report a failure reason");
        }

        [Test]
        public static void TryUseSkill_NullSkill_ReturnsFalse()
        {
            Assert.IsFalse(SkillsHelpers.TryUseSkill(null, null, out string failure));
            Assert.IsNotNull(failure, "Should report a failure reason");
        }

        [Test]
        public static void BulkSnapshots_NullCharacter_ReturnEmpty()
        {
            Assert.AreEqual(0, SkillsHelpers.GetNotLearnedSkills(null).Count);
            Assert.AreEqual(0, SkillsHelpers.GetLearnedSkills(null).Count);
        }

        [Test]
        public static void AllSkillsSelector_IsCollisionFree()
        {
            Assert.AreEqual("*", SkillsHelpers.AllSkillsSelector);

            Assert.IsNull(
                SkillsHelpers.FindSkill(SkillsHelpers.AllSkillsSelector),
                "The bulk selector must not be a reachable skill name or ItemID");
        }

        [Test]
        public static void ForEachPerFrame_ProcessesEveryItemOnce()
        {
            List<int> source = Enumerable.Range(1, 10).ToList();
            List<int> processed = new();
            List<int> reported = new();

            IEnumerator routine = BatchProcessor.ForEachPerFrame<int>(
                source,
                processed.Add,
                itemsPerFrame: 3,
                onProgress: (done, total) => reported.Add(done));

            Drain(routine);

            Assert.AreEqual(10, processed.Count, "Every item should be processed");
            Assert.AreEqual(source.Count, processed.Distinct().Count(), "No item should be processed twice");
            Assert.AreEqual(10, reported.Count, "Progress should be reported per item");
            Assert.AreEqual(10, reported[9], "Last progress report should be the total");
        }

        [Test]
        public static void ForEachPerFrame_EmptyInput_DoesNothing()
        {
            List<int> processed = new();

            Drain(BatchProcessor.ForEachPerFrame<int>(new List<int>(), processed.Add));

            Assert.AreEqual(0, processed.Count);
        }

        [Test]
        public static void ForEachPerFrame_ShouldContinue_StopsEarly()
        {
            List<int> processed = new();
            List<int> source = Enumerable.Range(1, 10).ToList();

            IEnumerator routine = BatchProcessor.ForEachPerFrame<int>(
                source,
                processed.Add,
                itemsPerFrame: 2,
                shouldContinue: () => processed.Count < 4);

            Drain(routine);

            Assert.AreEqual(4, processed.Count, "Should stop once shouldContinue returns false");
        }

        [Test]
        public static void ForEachPerFrame_InvalidBatchSize_StillProcessesAll()
        {
            List<int> processed = new();

            Drain(BatchProcessor.ForEachPerFrame<int>(
                Enumerable.Range(1, 3).ToList(),
                processed.Add,
                itemsPerFrame: 0));

            Assert.AreEqual(3, processed.Count, "A non-positive batch size must not stall the operation");
        }

        [Test]
        public static void SkillOperationResult_Describe_ReportsCounts()
        {
            SkillOperationResult result = new();
            result.Begin(5);
            result.Succeed();
            result.Succeed();
            result.Skip();

            Assert.AreEqual(3, result.Processed);

            string completed = result.Describe("Learned");
            Assert.AreEqual("Learned 2 of 5 skills! (1 skipped)", completed);
        }

        [Test]
        public static void SkillOperationResult_Describe_ReportsCancellation()
        {
            SkillOperationResult result = new();
            result.Begin(5);
            result.Succeed();
            result.Cancelled = true;

            string cancelled = result.Describe("Forgot");

            Assert.IsTrue(cancelled.Contains("cancelled"), $"Unexpected summary: {cancelled}");
        }

        [Test]
        public static void SkillOperationResult_Begin_ResetsCounters()
        {
            SkillOperationResult result = new();
            result.Begin(5);
            result.Succeed();
            result.Skip();

            result.Begin(2);

            Assert.AreEqual(2, result.Requested);
            Assert.AreEqual(0, result.Succeeded);
            Assert.AreEqual(0, result.Skipped);
            Assert.IsFalse(result.Cancelled);
        }

        private static void Drain(IEnumerator routine)
        {
            while (routine.MoveNext())
            {
            }
        }
    }
}
#endif