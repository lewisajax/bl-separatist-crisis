using System;
using System.Reflection;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.GameComponents;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Library;

namespace SeparatistCrisis.NotableNames
{
	public static class VolunteerTierBalance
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
					Debug.Print("[SC Volunteer] GetDailyVolunteerProductionProbability not found.");
					return;
				}
				new Harmony("sc.volunteer.tiers").Patch((MethodBase)methodInfo, (HarmonyMethod)null, new HarmonyMethod(typeof(VolunteerTierBalance), "AfterProb", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null);
				installed = true;
				Debug.Print("[SC Volunteer] Tier caps active: all factions start T1, 5% T2, 2% T3.");
			}
			catch (Exception ex)
			{
				Debug.Print("[SC Volunteer] " + ex.Message);
			}
		}

		public static void AfterProb(Hero hero, int index, ref float __result)
		{
			if (hero == null || hero.VolunteerTypes == null || index < 0 || index >= hero.VolunteerTypes.Length)
			{
				return;
			}
			CharacterObject characterObject = hero.VolunteerTypes[index];
			if (characterObject != null)
			{
				int tier = characterObject.Tier;
				if (tier <= 1)
				{
					__result = 0.05f;
				}
				else if (tier == 2)
				{
					__result = 0.02f;
				}
				else
				{
					__result = 0f;
				}
			}
		}

		public static void ResetAllSettlementVolsToTier1()
		{
			int num = 0;
			foreach (Settlement item in Settlement.All)
			{
				if (item == null || item.Notables == null)
				{
					continue;
				}
				CharacterObject characterObject = item.Culture?.BasicTroop;
				if (characterObject == null)
				{
					continue;
				}
				foreach (Hero notable in item.Notables)
				{
					if (notable == null || !notable.IsNotable || !notable.IsAlive || notable.VolunteerTypes == null)
					{
						continue;
					}
					for (int i = 0; i < notable.VolunteerTypes.Length; i++)
					{
						CharacterObject characterObject2 = notable.VolunteerTypes[i];
						if (characterObject2 != null && characterObject2.Tier > 1)
						{
							notable.VolunteerTypes[i] = characterObject;
							num++;
						}
					}
				}
			}
			if (num > 0)
			{
				Debug.Print("[SC Volunteer] Reset " + num + " high-tier settlement recruits to Tier 1 across all factions.");
			}
		}
	}
}
