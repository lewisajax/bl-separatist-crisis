using System.Collections.Generic;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;

namespace SeparatistCrisis.RegionalClones
{
	public sealed class ServiceCombatBehavior : MissionBehavior
	{
		private readonly HashSet<Agent> counted = new HashSet<Agent>();

		public override MissionBehaviorType BehaviorType => MissionBehaviorType.Other;

		public override void OnAgentRemoved(Agent affectedAgent, Agent affectorAgent, AgentState agentState, KillingBlow blow)
		{
			if (affectedAgent != null && affectorAgent != null && affectorAgent == Agent.Main && affectedAgent != affectorAgent && affectedAgent.IsHuman && affectedAgent.Team != null && affectorAgent.Team != null && affectorAgent.Team.IsEnemyOf(affectedAgent.Team) && (agentState == AgentState.Killed || agentState == AgentState.Unconscious) && counted.Add(affectedAgent))
			{
				Campaign.Current?.GetCampaignBehavior<CampaignLifeBehavior>()?.RecordDefeat(agentState == AgentState.Killed);
			}
		}
	}
}
