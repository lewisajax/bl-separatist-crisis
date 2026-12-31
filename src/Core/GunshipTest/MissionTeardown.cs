using System;
using System.Reflection;
using HarmonyLib;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace SeparatistCrisis.GunshipTest
{


public static class MissionTeardown
{
	private static bool installed;

	public static void Install()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected Obj, but got Unknown
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Expected Obj, but got Unknown
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Expected Obj, but got Unknown
		if (installed)
		{
			return;
		}
		Harmony val = new Harmony("SeparatistCrisis.LAAT.Teardown");
		string[] array = new string[2] { "EndMission", "EndMissionInternal" };
		foreach (string text in array)
		{
			MethodInfo methodInfo = AccessTools.Method(typeof(Mission), text, (Type[])null, (Type[])null);
			if (methodInfo != null)
			{
				val.Patch((MethodBase)methodInfo, new HarmonyMethod(typeof(MissionTeardown).GetMethod("BeforeEnd")), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
			}
		}
		MethodInfo methodInfo2 = AccessTools.PropertySetter(typeof(Mission), "MissionEnded");
		if (methodInfo2 != null)
		{
			val.Patch((MethodBase)methodInfo2, new HarmonyMethod(typeof(MissionTeardown).GetMethod("BeforeEndedFlag")), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
		}
		val.Patch(AccessTools.Method(typeof(BattleObserverMissionLogic), "OnAgentBuild"), prefix: new HarmonyMethod(typeof(MissionTeardown), nameof(ReportBuild)));
		val.Patch(AccessTools.Method(typeof(BattleObserverMissionLogic), "OnAgentTeamChanged"), prefix: new HarmonyMethod(typeof(MissionTeardown), nameof(ReportBuild)));
		val.Patch(AccessTools.Method(typeof(BattleObserverMissionLogic), "OnAgentRemoved"), prefix: new HarmonyMethod(typeof(MissionTeardown), nameof(ReportRemoval)));
		installed = true;
	}

	public static void BeforeEnd(Mission __instance)
	{
		try
		{
			__instance.GetMissionBehavior<GunshipLogic>()?.PrepareShutdown();
		}
		catch (Exception ex)
		{
			Debug.Print("[Gunships V11.7 Radio] teardown hook: " + ex);
		}
	}

	public static void BeforeEndedFlag(Mission __instance, bool __0)
	{
		if (__0 && !__instance.MissionEnded) BeforeEnd(__instance);
	}

	public static bool ReportBuild(Agent agent) => !(agent?.Origin is TestOrigin);

	public static bool ReportRemoval(Agent affectedAgent, ref Agent affectorAgent)
	{
		if (affectedAgent?.Origin is TestOrigin) return false;
		if (affectorAgent?.Origin is TestOrigin)
			affectorAgent = Mission.Current?.GetMissionBehavior<GunshipLogic>()?.GetReportPilot(affectorAgent);
		return true;
	}
}

}
