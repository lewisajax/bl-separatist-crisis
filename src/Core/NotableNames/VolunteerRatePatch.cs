using System;
using System.Reflection;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.GameComponents;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Library;

namespace SeparatistCrisis.NotableNames
{
	public static class VolunteerRatePatch
	{
		private static bool installed;

		public static void Install()
		{
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Expected Obj, but got Unknown
			if (installed)
			{
				return;
			}
			try
			{
				MethodInfo methodInfo = AccessTools.Method(typeof(DefaultVolunteerModel), "GetDailyVolunteerProductionProbability", new Type[3]
				{
					typeof(Hero),
					typeof(int),
					typeof(Settlement)
				}, (Type[])null);
				if (methodInfo == null)
				{
					Debug.Print("[SC Volunteers] GetDailyVolunteerProductionProbability not found; unchanged.");
					return;
				}
				new Harmony("sc.volunteers.slowtier").Patch((MethodBase)methodInfo, (HarmonyMethod)null, new HarmonyMethod(typeof(VolunteerRatePatch), "AfterProb", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null);
				installed = true;
				Debug.Print("[SC Volunteers] Lightweight tier-cap patch installed: Tier 1 default, 5% -> T2, 2% -> T3.");
			}
			catch (Exception ex)
			{
				Debug.Print("[SC Volunteers] " + ex.Message);
			}
		}

		public static void AfterProb(Hero hero, int index, Settlement settlement, ref float __result)
		{
			if (index > 0)
			{
				switch (index)
				{
				case 1:
					__result = Math.Min(__result, 0.05f);
					break;
				case 2:
					__result = Math.Min(__result, 0.02f);
					break;
				default:
					__result = 0f;
					break;
				}
			}
		}
	}
}
