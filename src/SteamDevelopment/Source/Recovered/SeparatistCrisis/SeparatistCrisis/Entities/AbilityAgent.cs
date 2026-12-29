using SeparatistCrisis.ObjectTypes;
using TaleWorlds.MountAndBlade;

namespace SeparatistCrisis.Entities;

public class AbilityAgent
{
	public Agent Agent { get; private set; }

	public AbilityHero? Hero { get; private set; }

	public AbilityAgent(Agent agent)
	{
		Agent = agent;
		if (agent != null)
		{
			Hero = AbilityHero.Find(agent.Character);
		}
	}
}
