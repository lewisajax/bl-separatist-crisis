using System;
using System.Reflection;
using HarmonyLib;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace SeparatistCrisis.GunshipTest;

public static class MissionTeardown
{
	private static bool installed;

	public static void Install()
	{
		if (installed)
		{
			return;
		}
		Harmony harmony = new Harmony("SeparatistCrisis.LAAT.Teardown");
		string[] array = new string[2] { "EndMission", "EndMissionInternal" };
		foreach (string name in array)
		{
			MethodInfo methodInfo = AccessTools.Method(typeof(Mission), name);
			if (methodInfo != null)
			{
				harmony.Patch(methodInfo, new HarmonyMethod(typeof(MissionTeardown).GetMethod("BeforeEnd")));
			}
		}
		MethodInfo methodInfo2 = AccessTools.PropertySetter(typeof(Mission), "MissionEnded");
		if (methodInfo2 != null)
		{
			harmony.Patch(methodInfo2, new HarmonyMethod(typeof(MissionTeardown).GetMethod("BeforeEndedFlag")));
		}
		harmony.Patch(AccessTools.Method(typeof(BattleObserverMissionLogic), "OnAgentBuild"), new HarmonyMethod(typeof(MissionTeardown), "ReportBuild"));
		harmony.Patch(AccessTools.Method(typeof(BattleObserverMissionLogic), "OnAgentTeamChanged"), new HarmonyMethod(typeof(MissionTeardown), "ReportBuild"));
		harmony.Patch(AccessTools.Method(typeof(BattleObserverMissionLogic), "OnAgentRemoved"), new HarmonyMethod(typeof(MissionTeardown), "ReportRemoval"));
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
		if (__0 && !__instance.MissionEnded)
		{
			BeforeEnd(__instance);
		}
	}

	public static bool ReportBuild(Agent agent)
	{
		return !(agent?.Origin is TestOrigin);
	}

	public static bool ReportRemoval(Agent affectedAgent, ref Agent affectorAgent)
	{
		if (affectedAgent?.Origin is TestOrigin)
		{
			return false;
		}
		if (affectorAgent?.Origin is TestOrigin)
		{
			affectorAgent = Mission.Current?.GetMissionBehavior<GunshipLogic>()?.GetReportPilot(affectorAgent);
		}
		return true;
	}
}
