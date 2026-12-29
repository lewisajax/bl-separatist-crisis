using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using SandBox.View.Map.Navigation;
using SeparatistCrisis.Models;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;

namespace SCCity;

public static class AchievementNavPatch
{
	public static void Install()
	{
		MethodInfo methodInfo = AccessTools.Method(typeof(MapNavigationHandler), "OnCreateElements");
		Harmony harmony = new Harmony("sc.galactic.achievements");
		try
		{
			MethodInfo methodInfo2 = AccessTools.DeclaredMethod(typeof(SCPartySizeLimitModel), "GetPartyMemberSizeLimit", new Type[3]
			{
				typeof(PartyBase),
				typeof(bool),
				typeof(bool)
			});
			if (methodInfo2 != null)
			{
				harmony.Patch(methodInfo2, null, new HarmonyMethod(typeof(AchievementNavPatch), "AfterPartySize"));
			}
		}
		catch (Exception ex)
		{
			Debug.Print("[SC Achievements] Party capacity hook: " + ex.Message);
		}
		if (methodInfo != null)
		{
			harmony.Patch(methodInfo, null, new HarmonyMethod(typeof(AchievementNavPatch), "AfterCreate"));
		}
		try
		{
			Type type = AccessTools.TypeByName("SeparatistCrisis.Force.ForceRuntime");
			MethodInfo methodInfo3 = ((type == null) ? null : AccessTools.Method(type, "Cast", new Type[4]
			{
				typeof(Mission),
				typeof(Agent),
				typeof(int),
				typeof(float)
			}));
			if (methodInfo3 != null)
			{
				harmony.Patch(methodInfo3, null, new HarmonyMethod(typeof(AchievementNavPatch), "AfterForceCast"));
			}
		}
		catch (Exception ex2)
		{
			Debug.Print("[SC Achievements] Force hook: " + ex2.Message);
		}
	}

	public static void AfterPartySize(PartyBase party, ref ExplainedNumber __result)
	{
		try
		{
			if (party != null && MobileParty.MainParty != null && party.MobileParty == MobileParty.MainParty)
			{
				int num = GalacticAchievements.Current?.PartyCapacityBonus ?? 0;
				if (num > 0)
				{
					__result.Add(num, new TextObject("Galactic Achievements"));
				}
			}
		}
		catch (Exception ex)
		{
			Debug.Print("[SC Achievements] Party capacity: " + ex.Message);
		}
	}

	public static void AfterForceCast(Agent __1, int __result)
	{
		try
		{
			if (__result > 0 && __1 == Agent.Main && MobileParty.MainParty?.MapEvent != null)
			{
				GalacticAchievements.Current?.Add("forcehits", __result);
			}
		}
		catch (Exception ex)
		{
			Debug.Print("[SC Achievements] Force hit: " + ex.Message);
		}
	}

	public static void AfterCreate(MapNavigationHandler __instance, ref INavigationElement[] __result)
	{
		if (__result != null && !__result.Any((INavigationElement x) => x.StringId == "sc_achievements"))
		{
			List<INavigationElement> list = __result.ToList();
			int num = list.FindIndex((INavigationElement x) => x.StringId == "kingdom");
			list.Insert((num < 0) ? list.Count : num, new AchievementNavigation(__instance));
			__result = list.ToArray();
		}
	}
}
