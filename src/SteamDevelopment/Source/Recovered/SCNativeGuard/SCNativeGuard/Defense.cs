using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;

namespace SCNativeGuard;

public sealed class Defense : MissionLogic
{
	public override void OnAgentBuild(Agent a, Banner banner)
	{
		if (a == null || !a.IsHuman || !a.IsAIControlled || a.Character == null)
		{
			return;
		}
		switch (a.Character.StringId)
		{
		case "sc_jedi_padawan":
		case "sc_jedi_knight":
		case "sc_jedi_guardian":
		case "sc_jedi_consular":
		case "sc_jedi_sentinel":
		case "sc_jedi_master":
		{
			AgentDrivenProperties agentDrivenProperties = a.AgentDrivenProperties;
			if (agentDrivenProperties != null)
			{
				agentDrivenProperties.AiUseShieldAgainstEnemyMissileProbability = 1f;
				agentDrivenProperties.AiRaiseShieldDelayTimeBase = 0.05f;
				agentDrivenProperties.AiDefendWithShieldDecisionChanceValue = 1f;
				a.UpdateCustomDrivenProperties();
			}
			break;
		}
		}
	}
}
