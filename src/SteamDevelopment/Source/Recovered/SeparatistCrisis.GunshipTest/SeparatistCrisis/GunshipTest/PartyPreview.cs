using System;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ViewModelCollection.Party;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace SeparatistCrisis.GunshipTest;

public static class PartyPreview
{
	private static bool installed;

	public static void Install()
	{
		if (!installed)
		{
			Harmony harmony = new Harmony("SeparatistCrisis.LAAT.PartyPreview");
			harmony.Patch(AccessTools.Method(typeof(PartyCharacterVM), "GetCharacterCode"), null, new HarmonyMethod(typeof(PartyPreview).GetMethod("Portrait")));
			harmony.Patch(AccessTools.Method(typeof(PartyVM), "RefreshCurrentCharacterInformation"), null, new HarmonyMethod(typeof(PartyPreview).GetMethod("Tableau")));
			installed = true;
		}
	}

	private static bool IsLaat(BasicCharacterObject c)
	{
		if (c != null)
		{
			return VehicleProfile.IsPilot(c.StringId);
		}
		return false;
	}

	private static Equipment PreviewEquipment(Equipment original)
	{
		return new Equipment(original)
		{
			[EquipmentIndex.ArmorItemEndSlot] = default,
			[EquipmentIndex.HorseHarness] = default,
			[EquipmentIndex.WeaponItemBeginSlot] = default,
			[EquipmentIndex.Weapon1] = default
		};
	}

	public static void Portrait(CharacterObject __0, ref CharacterCode __result)
	{
		if (!IsLaat(__0))
		{
			return;
		}
		try
		{
			Equipment equipment = PreviewEquipment(__0.Equipment);
			__result = CharacterCode.CreateFrom(equipment.CalculateEquipmentCode(), __result.BodyProperties, __result.IsFemale, __result.IsHero, __result.Color1, __result.Color2, __result.FormationClass, __result.Race);
		}
		catch (Exception ex)
		{
			Debug.Print("[Gunships V11.7 Radio] portrait: " + ex.Message);
		}
	}

	public static void Tableau(PartyVM __instance)
	{
		try
		{
			PartyCharacterVM currentCharacter = __instance.CurrentCharacter;
			if (currentCharacter != null && currentCharacter.Character != null && __instance.SelectedCharacter != null)
			{
				MiniaturePreview.Install();
				__instance.SelectedCharacter.CharStringId = currentCharacter.Character.StringId;
				if (IsLaat(currentCharacter.Character))
				{
					__instance.SelectedCharacter.SetEquipment(PreviewEquipment(currentCharacter.Character.Equipment));
					__instance.SelectedCharacter.CharStringId = currentCharacter.Character.StringId;
				}
			}
		}
		catch (Exception ex)
		{
			Debug.Print("[Gunships V11.7 Radio] tableau: " + ex.Message);
		}
	}
}
