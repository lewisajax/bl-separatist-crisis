using System;
using System.Reflection;
using HarmonyLib;
using TaleWorlds.CampaignSystem.CampaignBehaviors;
using TaleWorlds.CampaignSystem.GameComponents;
using TaleWorlds.MountAndBlade;

namespace SeparatistCrisis.ForceTroops;

public sealed class Entry : MBSubModuleBase
{
	protected override void OnSubModuleLoad()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Expected Obj, but got Unknown
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Expected Obj, but got Unknown
		//IL_00b7: Expected Obj, but got Unknown
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Expected Obj, but got Unknown
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Expected Obj, but got Unknown
		base.OnSubModuleLoad();
		Harmony val = new Harmony("SeparatistCrisis.ForceTroops.v1");
		Assembly assembly = Assembly.Load("SeparatistCrisis");
		Recruitment.MarketCulture = AccessTools.Method(assembly.GetType("SeparatistCrisis.Behaviors.SCMarketStockBehavior", throwOnError: true), "MarketCulture", (Type[])null, (Type[])null);
		val.Patch((MethodBase)AccessTools.Method(assembly.GetType("SeparatistCrisis.Behaviors.SCRecruitmentPools", throwOnError: true), "IsManaged", (Type[])null, (Type[])null), new HarmonyMethod(typeof(Recruitment), "KeepForceTroops", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
		val.Patch((MethodBase)AccessTools.Method(typeof(RecruitmentCampaignBehavior), "UpdateVolunteersOfNotablesInSettlement", (Type[])null, (Type[])null), new HarmonyMethod(typeof(Recruitment), "Before", (Type[])null), new HarmonyMethod(typeof(Recruitment), "After", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null);
		val.Patch((MethodBase)AccessTools.Method(typeof(DefaultVolunteerModel), "GetDailyVolunteerProductionProbability", (Type[])null, (Type[])null), (HarmonyMethod)null, new HarmonyMethod(typeof(Recruitment), "Rate", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null);
		Type type = Assembly.Load("SeparatistCrisis.Force").GetType("SeparatistCrisis.Force.ForceRuntime", throwOnError: true);
		ForceAI.Cast = AccessTools.Method(type, "Cast", (Type[])null, (Type[])null);
		if (ForceAI.Cast == null)
		{
			throw new MissingMethodException("ForceRuntime.Cast");
		}
		val.Patch((MethodBase)AccessTools.Method(type, "AttachMissionBehaviors", (Type[])null, (Type[])null), (HarmonyMethod)null, new HarmonyMethod(typeof(ForceAI), "Attach", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null);
	}
}
