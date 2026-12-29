using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;

namespace SeparatistCrisis.JediSabers;

internal sealed class SaberLifetime : MissionLogic
{
	public override void OnEarlyAgentRemoved(Agent affectedAgent, Agent affectorAgent, AgentState agentState, KillingBlow blow)
	{
		SaberAudioSafety.RemoveAgent(Mission, affectedAgent);
		base.OnEarlyAgentRemoved(affectedAgent, affectorAgent, agentState, blow);
	}

	public override void OnEndMissionInternal()
	{
		SaberAudioSafety.End(Mission);
		base.OnEndMissionInternal();
	}

	public override void OnRemoveBehavior()
	{
		SaberAudioSafety.End(Mission);
		base.OnRemoveBehavior();
	}

	public override void OnMissionStateFinalized()
	{
		SaberAudioSafety.End(Mission);
		base.OnMissionStateFinalized();
	}
}
