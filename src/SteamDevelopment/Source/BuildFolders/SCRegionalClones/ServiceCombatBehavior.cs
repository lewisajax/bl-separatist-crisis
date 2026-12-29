using TaleWorlds.Core;
using System.Collections.Generic;
using TaleWorlds.CampaignSystem;
using TaleWorlds.MountAndBlade;
namespace SCRegionalClones {
 public sealed class ServiceCombatBehavior : MissionBehavior {
  readonly HashSet<Agent> counted=new HashSet<Agent>();
  public override MissionBehaviorType BehaviorType=>MissionBehaviorType.Other;
  public override void OnAgentRemoved(Agent affectedAgent, Agent affectorAgent, AgentState agentState, KillingBlow blow){
   if(affectedAgent==null||affectorAgent==null||affectorAgent!=Agent.Main||affectedAgent==affectorAgent||!affectedAgent.IsHuman||affectedAgent.Team==null||affectorAgent.Team==null||!affectorAgent.Team.IsEnemyOf(affectedAgent.Team))return;
   if(agentState!=AgentState.Killed&&agentState!=AgentState.Unconscious)return;
   if(!counted.Add(affectedAgent))return;
   Campaign.Current?.GetCampaignBehavior<CampaignLifeBehavior>()?.RecordDefeat(agentState==AgentState.Killed);
  }
 }
}

