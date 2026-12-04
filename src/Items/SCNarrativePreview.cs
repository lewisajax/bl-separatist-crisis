using System;
using System.Collections.Generic;
using System.Reflection;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CampaignBehaviors;
using TaleWorlds.CampaignSystem.CharacterCreationContent;
using HarmonyLib;
using TaleWorlds.Core;

namespace SeparatistCrisis.Items
{
    // Custom narrative outfits can have empty mount slots.
    internal static class SCNarrativePreview
    {
        private static Harmony? _harmony;
        internal static void Install()
        {
            if (_harmony != null) return;
            _harmony = new Harmony("separatistcrisis.items.foot-narrative-preview");
            foreach (string stage in new[] { "Youth", "Adult", "AgeSelection" })
                _harmony.Patch(AccessTools.Method(typeof(CharacterCreationCampaignBehavior), "Get" + stage + "MenuNarrativeMenuCharacterArgs"),
                    prefix: new HarmonyMethod(typeof(SCNarrativePreview), nameof(FootNarrativePreview)));
        }

        private static bool FootNarrativePreview(CharacterCreationCampaignBehavior __instance,
            CharacterCreationManager characterCreationManager, MethodBase __originalMethod, ref List<NarrativeMenuCharacterArgs> __result)
        {
            var content = characterCreationManager.CharacterCreationContent;
            if (string.IsNullOrEmpty(content.SelectedTitleType)) content.SelectedTitleType = "guard";
            var equipmentId = (string)AccessTools.Method(typeof(CharacterCreationCampaignBehavior), "GetPlayerEquipmentId")
                .Invoke(__instance, new object[] { characterCreationManager, content.SelectedTitleType,
                    content.SelectedCulture.StringId, Hero.MainHero.IsFemale });
            var roster = Game.Current.ObjectManager.GetObject<MBEquipmentRoster>(equipmentId);
            var equipment = roster?.DefaultEquipment;
            if (equipment != null &&
                equipment[EquipmentIndex.Horse].Item?.ItemType == ItemObject.ItemTypeEnum.Horse &&
                equipment[EquipmentIndex.HorseHarness].Item != null)
                return true;

            string stage = __originalMethod.Name.Replace("Get", "").Replace("MenuNarrativeMenuCharacterArgs", "");
            __result = FootNarrativeCharacters(equipmentId, CharacterObject.PlayerCharacter.IsFemale, stage, content.StartingAge);
            RemoveMountPreviewCharacters(characterCreationManager.CurrentMenu.Characters);
            // Native dereferences both mount slots unconditionally.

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
            _harmony?.UnpatchAll("separatistcrisis.items.foot-narrative-preview");
            _harmony = null;
        }

    }
}



