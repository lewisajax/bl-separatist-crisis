using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.ObjectSystem;

namespace SeparatistCrisis.Behaviors;

internal static class SCRecruitmentPools
{
	internal static readonly string[] Clones = new string[5] { "republic_clone_recruit", "republic_clone_trooper", "republic_clone_corporal", "republic_clone_sergeant", "republic_clone_veteran" };

	internal static readonly string[] Defence = new string[6] { "sc_republic_defence_volunteer", "sc_republic_defence_trooper", "sc_republic_defence_corporal", "sc_republic_defence_sergeant", "sc_republic_defence_veteran", "sc_republic_defence_officer" };

	internal static readonly string[] Droids = new string[5] { "separatist_b1_battle_droid", "separatist_b1_battle_droid_veteran", "separatist_b1_security_droid", "separatist_b1_security_droid_veteran", "separatist_b1_droid_commander" };

	internal static string SelectId(string culture, int slot, int tier)
	{
		string[] array;
		if (culture == "republic")
		{
			array = ((slot % 3 == 1) ? Defence : Clones);
		}
		else
		{
			array = ((culture == "separatist") ? Droids : null);
		}
		if (array != null)
		{
			return array[Math.Max(0, Math.Min(array.Length - 1, tier - 1))];
		}
		return null;
	}

	internal static bool IsManaged(CharacterObject troop)
	{
		if (troop == null || troop.IsHero)
		{
			return false;
		}
		string stringId = troop.StringId;
		string[][] array = new string[3][] { Clones, Defence, Droids };
		foreach (string[] array2 in array)
		{
			if (Array.IndexOf(array2, stringId) >= 0)
			{
				return true;
			}
		}
		switch (troop.Culture?.StringId)
		{
		case "aserai":
		case "empire":
		case "khuzait":
		case "sturgia":
		case "vlandia":
		case "battania":
		case "nord":
			return troop.Occupation == Occupation.Soldier;
		default:
			return false;
		}
	}

	internal static void RefreshSlots(string culture, int notableIndex, CharacterObject[] volunteers, Func<string, CharacterObject> lookup, Func<CharacterObject, int> tierOf)
	{
		if (volunteers == null || (culture != "republic" && culture != "separatist"))
		{
			return;
		}
		for (int i = 0; i < volunteers.Length; i++)
		{
			CharacterObject characterObject = volunteers[i];
			if (IsManaged(characterObject))
			{
				CharacterObject characterObject2 = lookup(SelectId(culture, i + notableIndex, tierOf(characterObject)));
				if (characterObject2 != null)
				{
					volunteers[i] = characterObject2;
				}
			}
		}
	}

	internal static CharacterObject Find(string id)
	{
		if (id != null)
		{
			return MBObjectManager.Instance.GetObject<CharacterObject>(id);
		}
		return null;
	}

	internal static int NotableIndex(Hero notable, Settlement settlement)
	{
		int valueOrDefault = (settlement?.Notables?.IndexOf(notable)).GetValueOrDefault();
		return Math.Max(0, valueOrDefault);
	}
}
