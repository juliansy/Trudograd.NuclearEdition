using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

namespace Trudograd.NuclearEdition.Dialog
{
    public static class AnswerChanceFormatter
    {
        // Some languages (zh/cht/jp/ko) clear Localization.TagBeginBold/TagEndBold,
        // so the bold tags must come from Localization instead of being hard-coded.
        private static String ColorTagBegin => Localization.TagBeginBold + "<color=#ffffffff>[";
        private static String ColorTagEnd => "]</color>" + Localization.TagEndBold;

        public static void TryReplaceText(StateNode stateNode, ref String result)
        {
            DialogChanceRepresentation mode = Configuration.Dialog.DisplayChanceSuccess;
            if (mode == DialogChanceRepresentation.DoNotDisplay)
                return;

            var skillNode = GetSkillNodes(stateNode).FirstOrDefault();
            Single playerValue;
            Int32 requiredValue;
            Boolean isStat;
            Single probability = 0;
            Boolean isProbability = false;
            if (skillNode is not null)
            {
                playerValue = Game.World.Player.CharacterComponent.Character.Stats.GetSkill(skillNode.skill);
                requiredValue = skillNode.value;
                isStat = false;
            }
            else
            {
                var statNode = GetStatNodes(stateNode).FirstOrDefault();
                if (statNode is null)
                {
                    if (!TryGetDiceChance(stateNode, out probability))
                        return;

                    isProbability = true;
                    playerValue = 0;
                    requiredValue = 0;
                    isStat = false;
                }
                else
                {
                    playerValue = Game.World.Player.CharacterComponent.Character.Stats.GetPrimaryValue(statNode.stat, true);
                    requiredValue = statNode.value;
                    isStat = true;
                }
            }

            String ownerId = $"{stateNode.GetType().FullName}: {stateNode.gameObject.GetInstanceID()}";

            String text = GameUtils.ToStyleText(result);
            Int32 colorIndexBegin = text.IndexOf(ColorTagBegin, StringComparison.Ordinal);
            if (colorIndexBegin < 0)
            {
                Debug.LogWarning($"[{nameof(NuclearEdition)}] {nameof(EncounterAnswerNode_Prepare)}: Failed to process answer: {text}");
                return;
            }

            var sb = new StringBuilder(text);

            Color color;
            String suffix = ColorTagEnd;

            if (isProbability)
            {
                color = GetProbabilityThresholdColor(probability);
            }
            else if (mode == DialogChanceRepresentation.Value)
                FormatValue(playerValue, requiredValue, out color, out suffix);
            else if (mode == DialogChanceRepresentation.Segments)
                FormatSegments(playerValue, requiredValue, isStat, out color);
            else
                FormatChance(ownerId, playerValue, requiredValue, isStat, mode, out color, ref suffix);

            // Replace color
            Byte r = (Byte) (color.r * 255);
            Byte g = (Byte) (color.g * 255);
            Byte b = (Byte) (color.b * 255);
            Byte a = (Byte) (color.a * 255);
            String colorText = $"{Localization.TagBeginBold}<color=#{r:x2}{g:x2}{b:x2}{a:x2}>[";
            sb.Replace(ColorTagBegin, colorText, colorIndexBegin, ColorTagBegin.Length);

            // Add suffix
            if (suffix != ColorTagEnd)
            {
                Int32 endColorIndex = text.IndexOf(ColorTagEnd, colorIndexBegin, StringComparison.Ordinal);
                if (endColorIndex < 0)
                {
                    Debug.LogWarning($"[{nameof(NuclearEdition)}] {nameof(EncounterAnswerNode_Prepare)}: Failed to process answer: {text}");
                    return;
                }

                sb.Replace(ColorTagEnd, suffix, endColorIndex, ColorTagEnd.Length);
            }

            result = sb.ToString();
        }

        private static IEnumerable<HasSkillNode> GetSkillNodes(StateNode stateNode)
        {
            return GetConditionSubtree(stateNode).OfType<HasSkillNode>();
        }

        private static IEnumerable<HasStatNode> GetStatNodes(StateNode stateNode)
        {
            return GetConditionSubtree(stateNode).OfType<HasStatNode>();
        }

        private static Boolean TryGetDiceChance(StateNode stateNode, out Single probability)
        {
            probability = 0;
            foreach (StateNode node in GetConditionSubtree(stateNode))
            {
                if (node is DiceByValueNode diceNode)
                {
                    Entity entity = GetEntity(node) ?? GetEntity(stateNode);
                    if (entity == null)
                        continue;
                    if (String.IsNullOrEmpty(diceNode.key) || diceNode.max <= 0)
                        continue;
                    if (!Int32.TryParse(entity.GetValueOrZero(diceNode.key), out Int32 value))
                        continue;

                    probability = Mathf.Clamp01((Single) value / diceNode.max);
                    return true;
                }

                if (node is EncounterInitChanceNode chanceNode)
                {
                    Entity entity = GetEntity(node) ?? GetEntity(stateNode);
                    if (entity == null)
                        continue;
                    if (String.IsNullOrEmpty(chanceNode.key))
                        continue;
                    if (!Int32.TryParse(entity.GetValueOrZero(chanceNode.key), out Int32 percent))
                        continue;

                    probability = Mathf.Clamp01(percent / 100.0f);
                    return true;
                }
            }

            return false;
        }

        private static Entity GetEntity(StateNode node)
        {
            if (node == null || node.gameObject == null)
                return null;

            EntityComponent component = node.gameObject.GetComponent<EntityComponent>();
            return component != null ? component.Entity : null;
        }

        private static IEnumerable<StateNode> GetConditionSubtree(StateNode stateNode)
        {
            var visited = new HashSet<StateNode>();
            if (stateNode.SubStates == null)
                yield break;

            foreach (StateNode child in stateNode.SubStates)
            {
                foreach (StateNode node in WalkConditions(child, visited))
                    yield return node;
            }
        }

        private static IEnumerable<StateNode> WalkConditions(StateNode node, HashSet<StateNode> visited)
        {
            if (node == null || !visited.Add(node) || !IsConditionLike(node))
                yield break;

            yield return node;

            if (node.SubStates == null)
                yield break;

            foreach (StateNode child in node.SubStates)
            {
                foreach (StateNode descendant in WalkConditions(child, visited))
                    yield return descendant;
            }
        }

        private static Boolean IsConditionLike(StateNode node)
        {
            if (node is DummyNode)
                return true;

            String name = node.GetType().Name;
            return name.StartsWith("Has") ||
                   name.StartsWith("NotebookHas") ||
                   name.StartsWith("QuestStatus") ||
                   name.StartsWith("PlayerHas") ||
                   name.StartsWith("PlayerPerk") ||
                   name.StartsWith("PlayerStat") ||
                   name.StartsWith("PlayerGameDifficult") ||
                   name.StartsWith("CharacterHas") ||
                   name.StartsWith("CharacterIs") ||
                   name.StartsWith("InventoryHas") ||
                   name.StartsWith("Compare") ||
                   name.StartsWith("Encounter") ||
                   name.StartsWith("Math") ||
                   name.StartsWith("Random") ||
                   name.StartsWith("Dice") ||
                   name.StartsWith("ObjectCheck");
        }

        private static void FormatValue(Single playerValue, Int32 requiredValue, out Color color, out String suffix)
        {
            color = playerValue >= requiredValue
                ? Color.green
                : Color.red;

            suffix = $" {playerValue} / {requiredValue}{ColorTagEnd}";
        }

        private static Int32 GetInaccuracy(Int32 requiredValue, Boolean isStat)
        {
            if (isStat)
                return Configuration.Dialog.DisplayChanceStatInaccuracy;

            return Configuration.Dialog.DisplayChanceAbsoluteInaccuracy + Configuration.Dialog.DisplayChanceRelativeInaccuracy * requiredValue / 100;
        }

        private static void FormatSegments(Single playerValue, Int32 requiredValue, Boolean isStat, out Color color)
        {
            Int32 inaccuracy = GetInaccuracy(requiredValue, isStat);
            Int32 minValue = requiredValue - inaccuracy;
            Int32 maxValue = requiredValue + inaccuracy;

            if (playerValue < minValue)
                color = Color.red;
            else if (playerValue > maxValue)
                color = Color.green;
            else
                color = Color.yellow;
        }

        private static Color GetProbabilityGradientColor(Single probability)
        {
            probability = Mathf.Clamp01(probability);
            return probability < 0.5f
                ? new Color(1.0f, probability / 0.5f, 0.0f)
                : new Color(1.0f - (probability - 0.5f) / 0.75f, 1.0f, 0.0f);
        }

        private static Color GetProbabilityThresholdColor(Single probability)
        {
            Int32 percent = Mathf.RoundToInt(Mathf.Clamp01(probability) * 100.0f);
            Int32 low = Mathf.Clamp(Configuration.Dialog.ProbabilityLowThreshold, 0, 100);
            Int32 high = Mathf.Clamp(Configuration.Dialog.ProbabilityHighThreshold, 0, 100);
            if (low > high)
            {
                low = 50;
                high = 80;
            }

            if (percent >= high)
                return Color.green;
            if (percent >= low)
                return Color.yellow;
            return Color.red;
        }

        private static void FormatChance(String ownerId, Single playerValue, Int32 requiredValue, Boolean isStat, DialogChanceRepresentation displayChanceMode, out Color color, ref String suffix)
        {
            Int32 inaccuracy = GetInaccuracy(requiredValue, isStat);

            // Randomize
            requiredValue += PersistentRandom.Get(ownerId, -inaccuracy / 2, inaccuracy / 2 + 1);

            Single probability;
            if (inaccuracy <= 0)
            {
                probability = playerValue >= requiredValue ? 1.0f : 0.0f;
            }
            else
            {
                Int32 minValue = requiredValue - inaccuracy;
                Int32 maxValue = requiredValue + inaccuracy;
                probability = Mathf.Clamp((playerValue - minValue) / (maxValue - minValue), 0, 1);
            }

            color = GetProbabilityGradientColor(probability);

            if (displayChanceMode == DialogChanceRepresentation.Percent)
            {
                Int32 percent = (Int32) (probability * 100);
                suffix = $" {percent}%{ColorTagEnd}";
            }
        }
    }
}
