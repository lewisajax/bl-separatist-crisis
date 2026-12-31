using System;
using System.Reflection;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.GameComponents;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace SeparatistCrisis.NotableNames
{
	public static class AutoResolveBalance
	{
		private static bool installed;

		public static void Install()
		{
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Expected Obj, but got Unknown
			if (installed)
			{
				return;
			}
			try
			{
				MethodInfo methodInfo = AccessTools.Method(typeof(DefaultCombatSimulationModel), "SimulateHit", new Type[9]
				{
					typeof(CharacterObject),
					typeof(CharacterObject),
					typeof(PartyBase),
					typeof(PartyBase),
					typeof(float),
					typeof(MapEvent),
					typeof(BattleEnvironment),
					typeof(float),
					typeof(float)
				}, (Type[])null);
				if (methodInfo == null)
				{
					throw new MissingMethodException("SimulateHit troop overload");
				}
				new Harmony("sc.autoresolve.bandits").Patch((MethodBase)methodInfo, (HarmonyMethod)null, new HarmonyMethod(typeof(AutoResolveBalance), "AfterHit", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null);
				installed = true;
				Debug.Print("[SC AutoResolve] Bandit simulated damage x0.70.");
			}
			catch (Exception ex)
			{
				Debug.Print("[SC AutoResolve] " + ex.Message);
			}
		}

		public static void AfterHit(PartyBase strikerParty, PartyBase struckParty, ref ExplainedNumber __result)
		{
			if (strikerParty != null && strikerParty.MobileParty?.IsBandit == true && (struckParty == null || struckParty.MobileParty?.IsBandit != true))
			{
				__result.AddFactor(-0.3f, new TextObject("Bandit coordination"));
			}
		}
	}
}
