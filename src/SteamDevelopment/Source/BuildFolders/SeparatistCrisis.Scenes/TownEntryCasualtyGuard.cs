using HarmonyLib;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;
using SandBox.Missions.MissionLogics;

namespace SeparatistCrisis.Scenes
{
    internal static class TownEntryCasualtyGuard
    {
        internal static void Install()
        {
            var h = new Harmony("separatistcrisis.scenes.townentry.casualties");
            var t = typeof(BattleObserverMissionLogic);
            h.Patch(AccessTools.Method(t, nameof(BattleObserverMissionLogic.OnAgentRemoved)), prefix: new HarmonyMethod(typeof(TownEntryCasualtyGuard), nameof(Removed)));
            h.Patch(AccessTools.Method(t, nameof(BattleObserverMissionLogic.OnMissionResultReady)), prefix: new HarmonyMethod(typeof(TownEntryCasualtyGuard), nameof(ResultReady)));
            h.Patch(AccessTools.Method(t, nameof(BattleObserverMissionLogic.OnAgentTeamChanged)), prefix: new HarmonyMethod(typeof(TownEntryCasualtyGuard), nameof(TeamChanged)));
        }

        private static bool IsSettlementEntry(BattleObserverMissionLogic observer)
        {
            return observer.Mission != null && observer.Mission.GetMissionBehavior<WhileEnteringSettlementBattleMissionController>() != null;
        }
        private static bool HasScoreIdentity(Agent agent)
        {
            if (agent == null || agent.Team == null || agent.Team == Team.Invalid || agent.Origin == null || agent.Character == null)
                return false;
            var side = agent.Team.Side;
            return (side == BattleSideEnum.Attacker || side == BattleSideEnum.Defender) && agent.Origin.BattleCombatant != null;
        }

        // Only the optional battle scoreboard is guarded; Mission.OnAgentRemoved and other mission logic still receive the real casualty.
        private static bool Removed(BattleObserverMissionLogic __instance, Agent affectedAgent, ref Agent affectorAgent, AgentState agentState)
        {
            if (!IsSettlementEntry(__instance)) return true;
            if (__instance.BattleObserver == null || affectedAgent == null) return false;
            if (!affectedAgent.IsHuman) return true;
            if (!HasScoreIdentity(affectedAgent)) return false;
            if (affectorAgent != null && affectorAgent.IsHuman && !HasScoreIdentity(affectorAgent))
                affectorAgent = null;
            return true;
        }
        private static bool ResultReady(BattleObserverMissionLogic __instance)
        {
            return !IsSettlementEntry(__instance) || __instance.BattleObserver != null;
        }
        private static bool TeamChanged(BattleObserverMissionLogic __instance, Team prevTeam, Team newTeam, Agent agent)
        {
            if (!IsSettlementEntry(__instance)) return true;
            if (__instance.BattleObserver == null || agent == null) return false;
            if (prevTeam == Team.Invalid && agent.IsHuman && newTeam != null && newTeam != Team.Invalid)
                return HasScoreIdentity(agent);
            return true;
        }
    }
}
