using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.GameComponents;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.ObjectSystem;

namespace SCDroidEconomy;

public sealed class Entry : MBSubModuleBase
{
	private static readonly HashSet<string> DroidIds = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
	{
		"sc_b1_fresh_recruit", "sc_guard_separatist", "sc_separatist_militia_melee", "sc_separatist_militia_ranged", "sc_separatist_militia_elite_melee", "sc_separatist_militia_elite_ranged", "kalani", "separatist_droideka_test", "sw_bx_commando_droid", "sw_magnaguard",
		"swsc_b2_damaged", "swsc_b2_standard", "swsc_b2_super_battle_droid"
	};

	private static readonly object RaceLock = new object();

	private static MBObjectManager raceManager;

	private static HashSet<int> droidRaces = new HashSet<int>();

	private static bool DroidRace(CharacterObject c)
	{
		if (c == null)
		{
			return false;
		}
		MBObjectManager instance = MBObjectManager.Instance;
		if (instance == null)
		{
			return false;
		}
		HashSet<int> hashSet = droidRaces;
		if (raceManager != instance || hashSet.Count == 0)
		{
			lock (RaceLock)
			{
				if (raceManager != instance || droidRaces.Count == 0)
				{
					HashSet<int> hashSet2 = new HashSet<int>();
					string[] array = new string[5] { "sc_b1_fresh_recruit", "swsc_b2_standard", "sw_bx_commando_droid", "sw_magnaguard", "separatist_droideka_test" };
					foreach (string objectName in array)
					{
						CharacterObject characterObject = instance.GetObject<CharacterObject>(objectName);
						if (characterObject != null && characterObject.Race > 0)
						{
							hashSet2.Add(characterObject.Race);
						}
					}
					droidRaces = hashSet2;
					raceManager = instance;
				}
				hashSet = droidRaces;
			}
		}
		return hashSet.Contains(c.Race);
	}

	private static bool Droid(CharacterObject c)
	{
		if (c == null || string.IsNullOrEmpty(c.StringId))
		{
			return false;
		}
		string stringId = c.StringId;
		if (DroidIds.Contains(stringId) || stringId.StartsWith("separatist_b1_", StringComparison.OrdinalIgnoreCase) || stringId.StartsWith("separatist_b1a_", StringComparison.OrdinalIgnoreCase))
		{
			return true;
		}
		return DroidRace(c);
	}

	private static int Count(TroopRoster roster)
	{
		if (roster == null)
		{
			return 0;
		}
		int num = 0;
		int count = roster.Count;
		for (int i = 0; i < count; i++)
		{
			CharacterObject characterAtIndex = roster.GetCharacterAtIndex(i);
			if (characterAtIndex != null && Droid(characterAtIndex))
			{
				num += Math.Max(0, roster.GetElementNumber(i));
			}
		}
		return num;
	}

	private static bool GetOrganic(MobileParty party, out int organicMembers, out int organicPrisoners)
	{
		organicMembers = 0;
		organicPrisoners = 0;
		if (party == null || party.Party == null)
		{
			return false;
		}
		int num = Count(party.MemberRoster);
		int num2 = Count(party.PrisonRoster);
		if (num + num2 == 0)
		{
			return false;
		}
		organicMembers = Math.Max(0, party.Party.NumberOfAllMembers - num);
		organicPrisoners = Math.Max(0, party.Party.NumberOfPrisoners - num2);
		return true;
	}

	protected override void OnSubModuleLoad()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected Obj, but got Unknown
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Expected Obj, but got Unknown
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Expected Obj, but got Unknown
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Expected Obj, but got Unknown
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Expected Obj, but got Unknown
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Expected Obj, but got Unknown
		base.OnSubModuleLoad();
		Harmony val = new Harmony("sc.droid.economy");
		try
		{
			val.Patch((MethodBase)AccessTools.Method(typeof(DefaultMobilePartyFoodConsumptionModel), "CalculateDailyBaseFoodConsumptionf", (Type[])null, (Type[])null), (HarmonyMethod)null, new HarmonyMethod(typeof(Entry), "BaseFood", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null);
			val.Patch((MethodBase)AccessTools.Method(typeof(DefaultMobilePartyFoodConsumptionModel), "CalculateDailyFoodConsumptionf", (Type[])null, (Type[])null), new HarmonyMethod(typeof(Entry), "FinalFood", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
			val.Patch((MethodBase)AccessTools.Method(typeof(DefaultMobilePartyFoodConsumptionModel), "DoesPartyConsumeFood", (Type[])null, (Type[])null), (HarmonyMethod)null, new HarmonyMethod(typeof(Entry), "ConsumesFood", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null);
			val.Patch((MethodBase)AccessTools.Method(typeof(DefaultPartyWageModel), "GetCharacterWage", (Type[])null, (Type[])null), (HarmonyMethod)null, new HarmonyMethod(typeof(Entry), "Wage", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null);
			val.Patch((MethodBase)AccessTools.PropertyGetter(typeof(CharacterObject), "TroopWage"), (HarmonyMethod)null, new HarmonyMethod(typeof(Entry), "HeroWage", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null);
			Debug.Print("[SC Droid Economy] Installed droid food exemption and 50% wage premium (thread-safe)");
		}
		catch (Exception ex)
		{
			val.UnpatchAll(val.Id);
			Debug.Print("[SC Droid Economy] Installation rolled back: " + ex);
		}
	}

	private static void BaseFood(DefaultMobilePartyFoodConsumptionModel __instance, MobileParty party, ref ExplainedNumber __result)
	{
		try
		{
			if (__instance != null && GetOrganic(party, out var organicMembers, out var organicPrisoners))
			{
				int num = Math.Max(1, __instance.NumberOfMenOnMapToEatOneFood);
				float num2 = ((organicMembers + organicPrisoners == 0) ? 0f : ((0f - (float)Math.Max(1, organicMembers + organicPrisoners / 2)) / (float)num)) - __result.ResultNumber;
				if (!float.IsNaN(num2) && !float.IsInfinity(num2))
				{
					__result.Add(num2, new TextObject("Droid food exemption"));
				}
			}
		}
		catch
		{
		}
	}

	private static bool FinalFood(MobileParty party, ExplainedNumber baseConsumption, ref ExplainedNumber __result)
	{
		try
		{
			if (!GetOrganic(party, out var organicMembers, out var organicPrisoners) || organicMembers + organicPrisoners != 0)
			{
				return true;
			}
			__result = baseConsumption;
			return false;
		}
		catch
		{
			return true;
		}
	}

	private static void ConsumesFood(MobileParty mobileParty, ref bool __result)
	{
		try
		{
			if (__result && GetOrganic(mobileParty, out var organicMembers, out var organicPrisoners) && organicMembers + organicPrisoners == 0)
			{
				__result = false;
			}
		}
		catch
		{
		}
	}

	private static void HeroWage(CharacterObject __instance, ref int __result)
	{
		try
		{
			if (__instance != null && __instance.IsHero)
			{
				Wage(__instance, ref __result);
			}
		}
		catch
		{
		}
	}

	private static void Wage(CharacterObject character, ref int __result)
	{
		try
		{
			if (Droid(character) && __result > 0)
			{
				__result = (int)Math.Round((double)__result * 1.5, MidpointRounding.AwayFromZero);
			}
		}
		catch
		{
		}
	}
}
