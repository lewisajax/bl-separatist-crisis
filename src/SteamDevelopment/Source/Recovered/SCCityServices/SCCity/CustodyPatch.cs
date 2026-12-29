using System;
using System.Reflection;
using HarmonyLib;
using SeparatistCrisis.BountyHunting;
using TaleWorlds.CampaignSystem;

namespace SCCity;

public static class CustodyPatch
{
	public static void Install()
	{
		Harmony harmony = new Harmony("sc.bounty.ordinary.prisoners");
		Type typeFromHandle = typeof(BountyHunterBehavior);
		MethodInfo methodInfo = AccessTools.Method(typeFromHandle, "IsHeroInMainPartyPrisonRoster");
		MethodInfo methodInfo2 = AccessTools.Method(typeFromHandle, "TurnInBounty");
		if (methodInfo == null || methodInfo2 == null)
		{
			throw new InvalidOperationException("Native bounty methods unavailable.");
		}
		harmony.Patch(methodInfo, null, new HarmonyMethod(typeof(CustodyPatch), "AfterHeld"));
		harmony.Patch(methodInfo2, new HarmonyMethod(typeof(CustodyPatch), "BeforeTurnIn"));
	}

	public static void AfterHeld(Hero hero, ref bool __result)
	{
		if (!__result && Services.Instance != null)
		{
			__result = Services.Instance.HasProxy(hero);
		}
	}

	public static bool BeforeTurnIn(BountyTarget bounty)
	{
		if (Services.Instance != null)
		{
			return Services.Instance.RestoreForTurnIn(bounty);
		}
		return true;
	}
}
