using System;
using System.Collections.Generic;
using HarmonyLib;
using SeparatistCrisis.Character;
using TaleWorlds.CampaignSystem.CampaignBehaviors;
using TaleWorlds.CampaignSystem.CharacterCreationContent;
using TaleWorlds.Library;

namespace SeparatistCrisis.Patches;

internal static class SCCampaignSpawnCompatibility
{
	private static bool installed;

	internal static void Install()
	{
		if (!installed)
		{
			Harmony harmony = new Harmony("separatistcrisis.charactercreation.preview");
			Type typeFromHandle = typeof(CharacterCreationCampaignBehavior);
			string[] array = new string[2] { "GetYouthMenuNarrativeMenuCharacterArgs", "GetAdultMenuNarrativeMenuCharacterArgs" };
			string[] array2 = array;
			foreach (string name in array2)
			{
				harmony.Patch(AccessTools.Method(typeFromHandle, name), null, new HarmonyMethod(typeof(SCCampaignSpawnCompatibility), "PreviewRifle"));
			}
			installed = true;
			Debug.Print("[SC Bandits] Native spawning enabled; no custom spawn or density hooks installed.");
		}
	}

	private static void PreviewRifle(ref List<NarrativeMenuCharacterArgs> __result, CharacterCreationManager __2)
	{
		if (__result == null || !SCNarrativeInjector.IsCustomCulture(__2?.CharacterCreationContent?.SelectedCulture?.StringId))
		{
			return;
		}
		for (int i = 0; i < __result.Count; i++)
		{
			NarrativeMenuCharacterArgs narrativeMenuCharacterArgs = __result[i];
			if (narrativeMenuCharacterArgs.IsHuman && (!(narrativeMenuCharacterArgs.CharacterId != "player_youth_character") || !(narrativeMenuCharacterArgs.CharacterId != "player_adulthood_character")))
			{
				__result[i] = new NarrativeMenuCharacterArgs(narrativeMenuCharacterArgs.CharacterId, narrativeMenuCharacterArgs.Age, narrativeMenuCharacterArgs.EquipmentId, "act_swsc_tripo_worn_galactic_pistol_idle", narrativeMenuCharacterArgs.SpawnPointEntityId, narrativeMenuCharacterArgs.LeftHandItemId, narrativeMenuCharacterArgs.RightHandItemId, narrativeMenuCharacterArgs.MountCreationKey, narrativeMenuCharacterArgs.IsHuman, narrativeMenuCharacterArgs.IsFemale);
			}
		}
	}
}
