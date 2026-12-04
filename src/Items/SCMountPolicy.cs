using System;
using System.Linq;
using System.Collections.Generic;
using System.Reflection;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CampaignBehaviors;
using TaleWorlds.CampaignSystem.CharacterCreationContent;
using HarmonyLib;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.CampaignSystem.GameComponents;
using TaleWorlds.CampaignSystem.TournamentGames;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.ObjectSystem;

namespace SeparatistCrisis.Items
{
    // Keep DefaultItems' required mount objects registered, but never equip or trade them.
    // XML handles authored loadouts; these gates cover engine-created equipment and rewards.
    internal static class SCMountPolicy
    {
        private static Harmony? _harmony;
        internal static bool IsMount(ItemObject item) => item != null &&
            (item.ItemType == ItemObject.ItemTypeEnum.Horse || item.ItemType == ItemObject.ItemTypeEnum.HorseHarness);

        internal static void Install()
        {
            if (_harmony != null) return;
            _harmony = new Harmony("separatistcrisis.items.no-mounts");
            _harmony.Patch(AccessTools.Method(typeof(ItemRoster), "AddToCounts", new[] { typeof(EquipmentElement), typeof(int) }),
                prefix: new HarmonyMethod(typeof(SCMountPolicy), nameof(FilterStock)));
            _harmony.Patch(AccessTools.Method(typeof(ItemRoster), "AddNewElement", new[] { typeof(ItemRosterElement), typeof(bool) }),
                prefix: new HarmonyMethod(typeof(SCMountPolicy), nameof(FilterNewStock)));
            _harmony.Patch(AccessTools.Method(typeof(Equipment), "set_Item", new[] { typeof(int), typeof(EquipmentElement) }),
                prefix: new HarmonyMethod(typeof(SCMountPolicy), nameof(FilterEquipment)));
            _harmony.Patch(AccessTools.PropertyGetter(typeof(VillageType), "Productions"),
                postfix: new HarmonyMethod(typeof(SCMountPolicy), nameof(FilterProduction)));
            _harmony.Patch(AccessTools.PropertyGetter(typeof(VillageType), "PrimaryProduction"),
                postfix: new HarmonyMethod(typeof(SCMountPolicy), nameof(FilterPrimaryProduction)));
            foreach (string method in new[] { "GetRegularRewardItems", "GetEliteRewardItems" })
                _harmony.Patch(AccessTools.Method(typeof(DefaultTournamentModel), method),
                    postfix: new HarmonyMethod(typeof(SCMountPolicy), nameof(FilterRewards)));
            _harmony.Patch(AccessTools.Method(typeof(FightTournamentGame), "GetTournamentPrize"),
                postfix: new HarmonyMethod(typeof(SCMountPolicy), nameof(FilterPrize)));
            foreach (string stage in new[] { "Youth", "Adult", "AgeSelection" })
                _harmony.Patch(AccessTools.Method(typeof(CharacterCreationCampaignBehavior), "Get" + stage + "MenuNarrativeMenuCharacterArgs"),
                    prefix: new HarmonyMethod(typeof(SCMountPolicy), nameof(FootNarrativePreview)));
        }

        private static bool FootNarrativePreview(CharacterCreationCampaignBehavior __instance,
            CharacterCreationManager characterCreationManager, MethodBase __originalMethod, ref List<NarrativeMenuCharacterArgs> __result)
        {
            var content = characterCreationManager.CharacterCreationContent;
            if (string.IsNullOrEmpty(content.SelectedTitleType)) content.SelectedTitleType = "guard";
            var equipmentId = (string)AccessTools.Method(typeof(CharacterCreationCampaignBehavior), "GetPlayerEquipmentId")
                .Invoke(__instance, new object[] { characterCreationManager, content.SelectedTitleType,
                    content.SelectedCulture.StringId, Hero.MainHero.IsFemale });
            string stage = __originalMethod.Name.Replace("Get", "").Replace("MenuNarrativeMenuCharacterArgs", "");
            __result = FootNarrativeCharacters(equipmentId, CharacterObject.PlayerCharacter.IsFemale, stage, content.StartingAge);
            RemoveMountPreviewCharacters(characterCreationManager.CurrentMenu.Characters);
            // Native unconditionally dereferences Horse and HorseHarness here. Both
            // slots are intentionally empty; preserve its human preview only.
            return false;
        }

        internal static List<NarrativeMenuCharacterArgs> FootYouthCharacters(string equipmentId, bool female)
            => FootNarrativeCharacters(equipmentId, female, "Youth", 20);

        internal static List<NarrativeMenuCharacterArgs> FootNarrativeCharacters(string equipmentId, bool female, string stage, int startingAge)
        {
            string characterId;
            int age;
            switch (stage)
            {
                case "Youth": characterId = "player_youth_character"; age = 17; break;
                case "Adult": characterId = "player_adulthood_character"; age = 20; break;
                case "AgeSelection": characterId = "player_age_selection_character"; age = startingAge; break;
                default: throw new ArgumentOutOfRangeException(nameof(stage));
            }
            return new List<NarrativeMenuCharacterArgs> {
                new NarrativeMenuCharacterArgs(characterId, age, equipmentId,
                    "act_childhood_schooled", "spawnpoint_player_1", "", "", null, true, female)
            };
        }

        internal static void RemoveMountPreviewCharacters(List<NarrativeMenuCharacter> characters)
            => characters.RemoveAll(character => !character.IsHuman);

        internal static void Uninstall()
        {
            _harmony?.UnpatchAll("separatistcrisis.items.no-mounts");
            _harmony = null;
        }

        private static ItemObject Supplies => MBObjectManager.Instance.GetObject<ItemObject>("sc_transport_supplies");

        private static bool FilterStock(ref EquipmentElement __0, ref int __result)
        {
            if (!IsMount(__0.Item)) return true;
            ItemObject replacement = Supplies;
            if (replacement == null) { __result = -1; return false; }
            __0 = new EquipmentElement(replacement);
            return true;
        }

        private static bool FilterNewStock(ref ItemRosterElement __0, ref int __result)
        {
            if (!IsMount(__0.EquipmentElement.Item)) return true;
            ItemObject replacement = Supplies;
            if (replacement == null) { __result = -1; return false; }
            __0 = new ItemRosterElement(new EquipmentElement(replacement), __0.Amount);
            return true;
        }

        private static void FilterEquipment(int __0, ref EquipmentElement __1)
        {
            // SpawnMonster uses the horse slot as the identity of non-rideable
            // livestock too. Removing it leaves native animal stat setup null.
            if (__0 == (int)EquipmentIndex.Horse && __1.Item?.ItemType == ItemObject.ItemTypeEnum.Animal)
                return;
            if (__0 == (int)EquipmentIndex.Horse || __0 == (int)EquipmentIndex.HorseHarness || IsMount(__1.Item))
                __1 = default;
        }

        private static void FilterProduction(VillageType __instance, ref MBReadOnlyList<(ItemObject, float)> __result)
        {
            if (__result == null || !__result.Any(p => IsMount(p.Item1))) return;
            ItemObject replacement = Supplies;
            if (replacement == null) return;
            var list = new MBList<(ItemObject, float)>();
            foreach (var production in __result)
                list.Add((IsMount(production.Item1) ? replacement : production.Item1, production.Item2));
            // Persist in the definition so all consumers, including PrimaryProduction, agree.
            AccessTools.Field(typeof(VillageType), "_productions").SetValue(__instance, list);
            __instance.ShortName = new TextObject("Transport depot");
            __result = list;
        }

        private static void FilterPrimaryProduction(VillageType __instance, ref ItemObject __result)
        {
            if (!IsMount(__result)) return;
            var production = __instance.Productions; // Normalize the backing list too.
            __result = Supplies ?? __result;
        }

        private static void FilterRewards(ref MBList<ItemObject> __result)
        {
            if (__result == null) return;
            for (int i = __result.Count - 1; i >= 0; --i)
                if (IsMount(__result[i])) __result.RemoveAt(i);
            if (__result.Count == 0)
            {
                ItemObject replacement = MBObjectManager.Instance.GetObject<ItemObject>("ancient_vibrosword");
                if (replacement != null) __result.Add(replacement);
            }
        }

        private static void FilterPrize(ref ItemObject __result)
        {
            if (IsMount(__result))
                __result = MBObjectManager.Instance.GetObject<ItemObject>("ancient_vibrosword") ?? Supplies;
        }
    }
}
