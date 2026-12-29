using System;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace SCRapidFire;

internal sealed class RapidAIComponent : AgentComponent
{
	private readonly FireControl.Cadence cadence = new FireControl.Cadence();

	private bool failed;

	internal RapidAIComponent(Agent a)
		: base(a)
	{
	}

	public override void OnAIInputSet(ref Agent.EventControlFlag eventFlag, ref Agent.MovementControlFlag movementFlag, ref Vec2 inputVector)
	{
		if (failed)
		{
			return;
		}
		try
		{
			Mission current = Mission.Current;
			if (current == null || current.Mode != MissionMode.Battle || !Agent.IsAIControlled || !Agent.IsActive() || !Agent.CombatActionsEnabled)
			{
				cadence.Stop();
				return;
			}
			Agent targetAgent = Agent.GetTargetAgent();
			if (targetAgent != null && targetAgent.IsActive() && !((targetAgent.Position - Agent.Position).LengthSquared > 900f))
			{
				if ((movementFlag & FireControl.Attack) == 0)
				{
					cadence.Stop();
				}
				else if (cadence.Release(Agent, current.CurrentTime, holding: true))
				{
					movementFlag &= ~FireControl.Attack;
				}
			}
			else
			{
				cadence.Stop();
			}
		}
		catch (Exception)
		{
			failed = true;
		}
	}
}
