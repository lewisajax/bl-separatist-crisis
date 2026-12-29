using System;
using System.Reflection;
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
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected Obj, but got Unknown
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Expected Obj, but got Unknown
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Expected Obj, but got Unknown
		if (!installed)
		{
			Harmony val = new Harmony("SeparatistCrisis.LAAT.PartyPreview");
			val.Patch((MethodBase)AccessTools.Method(typeof(PartyCharacterVM), "GetCharacterCode", (Type[])null, (Type[])null), (HarmonyMethod)null, new HarmonyMethod(typeof(PartyPreview).GetMethod("Portrait")), (HarmonyMethod)null, (HarmonyMethod)null);
			val.Patch((MethodBase)AccessTools.Method(typeof(PartyVM), "RefreshCurrentCharacterInformation", (Type[])null, (Type[])null), (HarmonyMethod)null, new HarmonyMethod(typeof(PartyPreview).GetMethod("Tableau")), (HarmonyMethod)null, (HarmonyMethod)null);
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
		Equipment equipment = new Equipment(original);
		equipment[EquipmentIndex.ArmorItemEndSlot] = default;
		equipment[EquipmentIndex.HorseHarness] = default;
		equipment[EquipmentIndex.WeaponItemBeginSlot] = default;
		equipment[EquipmentIndex.Weapon1] = default;
		return equipment;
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
