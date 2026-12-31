using System;
using System.Reflection;
using HarmonyLib;
using SeparatistCrisis.BountyHunting;
using TaleWorlds.CampaignSystem;

namespace SeparatistCrisis.CityServices
{
	public static class CustodyPatch
	{
		public static void Install()
		{
			//IL_0005: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Expected Obj, but got Unknown
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Expected Obj, but got Unknown
			Harmony val = new Harmony("sc.bounty.ordinary.prisoners");
			Type typeFromHandle = typeof(BountyHunterBehavior);
			MethodInfo methodInfo = AccessTools.Method(typeFromHandle, "IsHeroInMainPartyPrisonRoster", (Type[])null, (Type[])null);
			MethodInfo methodInfo2 = AccessTools.Method(typeFromHandle, "TurnInBounty", (Type[])null, (Type[])null);
			if (methodInfo == null || methodInfo2 == null)
			{
				throw new InvalidOperationException("Native bounty methods unavailable.");
			}
			val.Patch((MethodBase)methodInfo, (HarmonyMethod)null, new HarmonyMethod(typeof(CustodyPatch), "AfterHeld", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null);
			val.Patch((MethodBase)methodInfo2, new HarmonyMethod(typeof(CustodyPatch), "BeforeTurnIn", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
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
}
