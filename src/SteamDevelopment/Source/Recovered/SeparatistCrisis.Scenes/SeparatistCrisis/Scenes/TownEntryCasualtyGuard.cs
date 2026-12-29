using System;
using System.Reflection;
using HarmonyLib;
using SandBox.Missions.MissionLogics;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;

namespace SeparatistCrisis.Scenes;

internal static class TownEntryCasualtyGuard
{
	internal static void Install()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Expected Obj, but got Unknown
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Expected Obj, but got Unknown
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Expected Obj, but got Unknown
		Harmony val = new Harmony("separatistcrisis.scenes.townentry.casualties");
		Type typeFromHandle = typeof(BattleObserverMissionLogic);
		val.Patch((MethodBase)AccessTools.Method(typeFromHandle, "OnAgentRemoved", (Type[])null, (Type[])null), new HarmonyMethod(typeof(TownEntryCasualtyGuard), "Removed", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
		val.Patch((MethodBase)AccessTools.Method(typeFromHandle, "OnMissionResultReady", (Type[])null, (Type[])null), new HarmonyMethod(typeof(TownEntryCasualtyGuard), "ResultReady", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
		val.Patch((MethodBase)AccessTools.Method(typeFromHandle, "OnAgentTeamChanged", (Type[])null, (Type[])null), new HarmonyMethod(typeof(TownEntryCasualtyGuard), "TeamChanged", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
	}

	private static bool IsSettlementEntry(BattleObserverMissionLogic observer)
	{
		if (observer.Mission != null)
		{
			return observer.Mission.GetMissionBehavior<WhileEnteringSettlementBattleMissionController>() != null;
		}
		return false;
	}

	private static bool HasScoreIdentity(Agent agent)
	{
		if (agent == null || agent.Team == null || agent.Team == Team.Invalid || agent.Origin == null || agent.Character == null)
		{
			return false;
		}
		BattleSideEnum side = agent.Team.Side;
		if (side == BattleSideEnum.Attacker || side == BattleSideEnum.Defender)
		{
			return agent.Origin.BattleCombatant != null;
		}
		return false;
	}

	private static bool Removed(BattleObserverMissionLogic __instance, Agent affectedAgent, ref Agent affectorAgent, AgentState agentState)
	{
		if (!IsSettlementEntry(__instance))
		{
			return true;
		}
		if (__instance.BattleObserver == null || affectedAgent == null)
		{
			return false;
		}
		if (!affectedAgent.IsHuman)
		{
			return true;
		}
		if (!HasScoreIdentity(affectedAgent))
		{
			return false;
		}
		if (affectorAgent != null && affectorAgent.IsHuman && !HasScoreIdentity(affectorAgent))
		{
			affectorAgent = null;
		}
		return true;
	}

	private static bool ResultReady(BattleObserverMissionLogic __instance)
	{
		if (IsSettlementEntry(__instance))
		{
			return __instance.BattleObserver != null;
		}
		return true;
	}

	private static bool TeamChanged(BattleObserverMissionLogic __instance, Team prevTeam, Team newTeam, Agent agent)
	{
		if (!IsSettlementEntry(__instance))
		{
			return true;
		}
		if (__instance.BattleObserver == null || agent == null)
		{
			return false;
		}
		if (prevTeam == Team.Invalid && agent.IsHuman && newTeam != null && newTeam != Team.Invalid)
		{
			return HasScoreIdentity(agent);
		}
		return true;
	}
}
