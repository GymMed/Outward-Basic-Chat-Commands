using OutwardBasicChatCommands.Utility.Data;
using OutwardBasicChatCommands.Utility.Enums;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace OutwardBasicChatCommands.Utility.Helpers
{
    public static class SkillsHelpers
    {
        public const string AllSkillsSelector = ChatHelpers.AllSelector;

        private const string LearnedMarker = " [learned]";

        public static SkillsData GetSkillsData()
        {
            List<Skill> allSkills = new();
            List<Skill> activeSkills = new();
            List<Skill> passiveSkills = new();
            List<Skill> cosmeticSkills = new();

            foreach (KeyValuePair<string, Item> itemPair in ResourcesPrefabManager.ITEM_PREFABS)
            {
                if (!(itemPair.Value is Skill skill))
                {
                    continue;
                }

                allSkills.Add(skill);

                if (skill.IsPassive)
                {
                    passiveSkills.Add(skill);
                }
                else if (skill.IsCosmetic)
                {
                    cosmeticSkills.Add(skill);
                }
                else
                {
                    activeSkills.Add(skill);
                }
            }

            return new SkillsData(allSkills, activeSkills, passiveSkills, cosmeticSkills);
        }

        public static List<Skill> GetAllSkills()
        {
            return new List<Skill>(GetSkillsData().AllSkills);
        }

        public static List<Skill> GetSkillsByType(SkillTypes type)
        {
            return SelectSkills(GetSkillsData(), type);
        }

        public static Skill FindSkill(string nameOrId)
        {
            if (string.IsNullOrWhiteSpace(nameOrId))
            {
                return null;
            }

            SkillsData data = GetSkillsData();

            if (int.TryParse(nameOrId, out int itemId))
            {
                foreach (Skill skill in data.AllSkills)
                {
                    if (skill.ItemID == itemId)
                    {
                        return skill;
                    }
                }
            }

            foreach (Skill skill in data.AllSkills)
            {
                if (string.Equals(skill.Name, nameOrId, StringComparison.OrdinalIgnoreCase))
                {
                    return skill;
                }
            }

            return null;
        }

        public static bool IsLearned(Character character, Skill skill)
        {
            return IsLearnedBy(GetKnowledge(character), skill);
        }

        private static bool IsLearnedBy(CharacterSkillKnowledge knowledge, Skill skill)
        {
            return knowledge != null && skill != null && knowledge.IsItemLearned(skill);
        }

        public static void LogSkillsData(ChatPanel panel, SkillTypes category, Character character = null, bool isShort = false)
        {
            SkillsData data = GetSkillsData();
            List<Skill> skills = SelectSkills(data, category);

            if (category == SkillTypes.All)
            {
                ChatHelpers.SendChatLog(panel,
                    $"Total {data.ActiveSkills.Count()} active, {data.PassiveSkills.Count()} passive, {data.CosmeticSkills.Count()} cosmetic!",
                    ChatLogStatus.Success);
            }

            ChatHelpers.PrintList(
                panel,
                isShort,
                () => skills.Select(skill => $"{skill.Name} {skill.ItemID}{(IsLearnedBy(GetKnowledge(character), skill) ? LearnedMarker : string.Empty)}!"),
                $"Total {skills.Count} {GetCategoryName(category)} skills!");
        }

        public static Skill LearnSkill(Character character, Skill skill)
        {
            CharacterSkillKnowledge knowledge = GetKnowledge(character);

            if (knowledge == null || skill == null || knowledge.IsItemLearned(skill))
            {
                return null;
            }

            character.Inventory.TryUnlockSkill(skill);

            return GetLearnedInstance(knowledge, skill);
        }

        public static Skill ForgetSkill(Character character, Skill skill)
        {
            CharacterSkillKnowledge knowledge = GetKnowledge(character);

            if (knowledge == null || skill == null || !knowledge.IsItemLearned(skill))
            {
                return null;
            }

            Skill instance = GetLearnedInstance(knowledge, skill);
            knowledge.RemoveItem(skill.ItemID);

            if (skill.IsCosmetic && instance != null)
            {
                knowledge.GetLearnedCosmeticSkillUIDs().Remove(instance.UID);
            }

            return instance ?? skill;
        }

        public static bool TryUseSkill(Character character, Skill skill, out string failure)
        {
            failure = null;
            CharacterSkillKnowledge knowledge = GetKnowledge(character);

            if (knowledge == null)
            {
                failure = "Skill knowledge not available!";
                return false;
            }

            if (skill == null)
            {
                failure = "Skill not found!";
                return false;
            }

            if (!knowledge.IsItemLearned(skill))
            {
                failure = $"Skill '{skill.Name}' is not learned!";
                return false;
            }

            Skill instance = GetLearnedInstance(knowledge, skill);

            if (instance == null)
            {
                failure = $"Skill '{skill.Name}' has no usable instance!";
                return false;
            }

            if (instance.InCooldown())
            {
                failure = $"Skill '{skill.Name}' is on cooldown!";
                return false;
            }

            if (!instance.HasAllRequirements(true))
            {
                failure = $"Skill '{skill.Name}' requirements are not met!";
                return false;
            }

            instance.TryQuickSlotUse();
            return true;
        }

        public static List<Skill> GetNotLearnedSkills(Character character)
        {
            List<Skill> pending = new();
            CharacterSkillKnowledge knowledge = GetKnowledge(character);

            if (knowledge == null)
            {
                return pending;
            }

            foreach (Skill skill in GetAllSkills())
            {
                if (!knowledge.IsItemLearned(skill))
                {
                    pending.Add(skill);
                }
            }

            pending.Sort(CompareByItemId);
            return pending;
        }

        public static List<Skill> GetLearnedSkills(Character character)
        {
            List<Skill> learned = new();
            CharacterSkillKnowledge knowledge = GetKnowledge(character);

            if (knowledge == null)
            {
                return learned;
            }

            foreach (Item item in knowledge.GetLearnedItems())
            {
                if (item is Skill skill)
                {
                    learned.Add(skill);
                }
            }

            learned.Sort(CompareByItemId);
            return learned;
        }

        public static IEnumerator RunSkills(
            Character character,
            IList<Skill> skills,
            SkillOperationResult result,
            Action<int, int> onProgress = null,
            Func<bool> shouldContinue = null,
            Func<Character, Skill, Skill> operation = null)
        {
            Func<Character, Skill, Skill> run = operation ?? LearnSkill;

            if (skills == null || skills.Count == 0)
            {
                yield break;
            }

            if (result == null)
            {
                result = new SkillOperationResult();
            }

            result.Begin(skills.Count);

            yield return BatchProcessor.ForEachPerFrame<Skill>(
                skills,
                skill =>
                {
                    if (run(character, skill) != null)
                    {
                        result.Succeed();
                    }
                    else
                    {
                        result.Skip();
                    }
                },
                BatchProcessor.DefaultItemsPerFrame,
                onProgress,
                shouldContinue);

            result.Cancelled = result.Processed < result.Requested;
        }

        private static List<Skill> SelectSkills(SkillsData data, SkillTypes type)
        {
            switch (type)
            {
                case SkillTypes.Active:
                    return new List<Skill>(data.ActiveSkills);
                case SkillTypes.Passive:
                    return new List<Skill>(data.PassiveSkills);
                case SkillTypes.Cosmetic:
                    return new List<Skill>(data.CosmeticSkills);
                case SkillTypes.All:
                default:
                    return new List<Skill>(data.AllSkills);
            }
        }

        private static string GetCategoryName(SkillTypes type)
        {
            switch (type)
            {
                case SkillTypes.Active:
                    return "active";
                case SkillTypes.Passive:
                    return "passive";
                case SkillTypes.Cosmetic:
                    return "cosmetic";
                case SkillTypes.All:
                default:
                    return "available";
            }
        }

        private static int CompareByItemId(Skill left, Skill right)
        {
            return left.ItemID.CompareTo(right.ItemID);
        }

        private static CharacterSkillKnowledge GetKnowledge(Character character)
        {
            return character?.Inventory?.SkillKnowledge;
        }

        private static Skill GetLearnedInstance(CharacterSkillKnowledge knowledge, Skill skill)
        {
            return knowledge.GetItemFromItemID(skill.ItemID) as Skill;
        }
    }
}