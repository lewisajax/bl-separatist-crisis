using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CampaignBehaviors;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace SCNotableNames;

public static class FactionRules
{
	private static readonly HashSet<string> Republic = new HashSet<string>
	{
		"republic", "jedi", "kamino", "naboo", "212_battalion", "104_battalion", "501_legion", "327_star", "21_nova", "9_assault",
		"91_recon"
	};

	private static readonly HashSet<string> CIS = new HashSet<string> { "separatist", "geonosis", "zygerria", "nimbus" };

	private static bool installed;

	private static bool arenaInstalled;

	public static int Group(CultureObject c)
	{
		string text = c?.StringId ?? "";
		if (Republic.Contains(text))
		{
			return 1;
		}
		if (CIS.Contains(text))
		{
			return 2;
		}
		switch (text)
		{
		case "new_mandalorians":
		case "death_watch":
			return 3;
		default:
			if (!text.StartsWith("sith_", StringComparison.Ordinal))
			{
				return 0;
			}
			goto case "sith";
		case "sith":
			return 4;
		}
	}

	public static CultureObject PartyCulture(MobileParty p)
	{
		CultureObject cultureObject = p?.MapFaction?.Culture;
		CultureObject cultureObject2 = p?.ActualClan?.Culture ?? p?.LeaderHero?.Culture;
		if (cultureObject == null)
		{
			return cultureObject2;
		}
		if (Group(cultureObject) == 0 || Group(cultureObject) != Group(cultureObject2))
		{
			return cultureObject;
		}
		return cultureObject2;
	}

	public static bool Allowed(CultureObject c, CharacterObject t)
	{
		int num = Group(c);
		if (num != 0)
		{
			if (t != null)
			{
				return Group(t.Culture) == num;
			}
			return false;
		}
		return true;
	}

	public static void Install()
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Expected Obj, but got Unknown
		if (installed)
		{
			return;
		}
		MethodInfo methodInfo = AccessTools.Method(typeof(RecruitmentCampaignBehavior), "ApplyInternal", (Type[])null, (Type[])null);
		if (methodInfo != null)
		{
			try
			{
				new Harmony("sc.faction.recruitment").Patch((MethodBase)methodInfo, new HarmonyMethod(typeof(FactionRules), "BeforeRecruit", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
			}
			catch (Exception ex)
			{
				Debug.Print("[SC Faction] " + ex.Message);
				return;
			}
			installed = true;
		}
	}

	public static bool BeforeRecruit(MobileParty side1Party, CharacterObject troop)
	{
		if (side1Party == null || side1Party.IsMainParty || (!side1Party.IsLordParty && !side1Party.IsGarrison))
		{
			return true;
		}
		return Allowed(PartyCulture(side1Party), troop);
	}

	public static void InstallArena()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Expected Obj, but got Unknown
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Expected Obj, but got Unknown
		if (arenaInstalled)
		{
			return;
		}
		Type type = AccessTools.TypeByName("SandBox.Missions.MissionLogics.Arena.ArenaPracticeFightMissionController");
		if (type == null)
		{
			return;
		}
		try
		{
			Harmony val = new Harmony("sc.arena.droids");
			val.Patch((MethodBase)AccessTools.Method(type, "GetParticipantCharacters", (Type[])null, (Type[])null), (HarmonyMethod)null, new HarmonyMethod(typeof(FactionRules), "PracticeParticipants", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null);
			val.Patch((MethodBase)AccessTools.Method(type, "AddRandomClothes", (Type[])null, (Type[])null), (HarmonyMethod)null, new HarmonyMethod(typeof(FactionRules), "PracticeClothes", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null);
			arenaInstalled = true;
		}
		catch (Exception ex)
		{
			Debug.Print("[SC Arena] " + ex.Message);
		}
	}

	private static bool B2(CharacterObject c)
	{
		if (c != null)
		{
			if (c.StringId.IndexOf("b2_", StringComparison.OrdinalIgnoreCase) < 0)
			{
				return c.StringId.IndexOf("super_battle_droid", StringComparison.OrdinalIgnoreCase) >= 0;
			}
			return true;
		}
		return false;
	}

	private static bool B1(CharacterObject c)
	{
		if (c != null)
		{
			if (c.StringId.IndexOf("b1_", StringComparison.OrdinalIgnoreCase) < 0)
			{
				return c.StringId.IndexOf("b1a_", StringComparison.OrdinalIgnoreCase) >= 0;
			}
			return true;
		}
		return false;
	}

	public static void PracticeParticipants(ref List<CharacterObject> __result)
	{
		if (__result == null)
		{
			return;
		}
		CharacterObject characterObject = Game.Current.ObjectManager.GetObject<CharacterObject>("separatist_b1_battle_droid");
		if (characterObject == null)
		{
			return;
		}
		for (int i = 0; i < __result.Count; i++)
		{
			if (B2(__result[i]))
			{
				__result[i] = characterObject;
			}
		}
	}

	public static void PracticeClothes(CharacterObject troop, Equipment equipment)
	{
		if (!B1(troop) || equipment == null)
		{
			return;
		}
		Equipment equipment2 = troop.BattleEquipments.FirstOrDefault();
		if (equipment2 == null)
		{
			return;
		}
		EquipmentIndex[] array = new EquipmentIndex[5]
		{
			EquipmentIndex.NumAllWeaponSlots,
			EquipmentIndex.Body,
			EquipmentIndex.Leg,
			EquipmentIndex.Gloves,
			EquipmentIndex.Cape
		};
		foreach (EquipmentIndex equipmentIndex in array)
		{
			EquipmentElement itemRosterElement = equipment2[equipmentIndex];
			if (itemRosterElement.Item != null)
			{
				equipment.AddEquipmentToSlotWithoutAgent(equipmentIndex, itemRosterElement);
			}
		}
	}
}
