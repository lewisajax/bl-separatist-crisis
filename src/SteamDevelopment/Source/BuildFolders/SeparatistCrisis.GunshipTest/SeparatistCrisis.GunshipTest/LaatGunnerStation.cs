using TaleWorlds.Engine;
using TaleWorlds.MountAndBlade;

namespace SeparatistCrisis.GunshipTest;

public sealed class LaatGunnerStation : StandingPoint
{
	private Formation previous;

	private Agent scriptedOccupant;

	public Agent ScriptedOccupant => scriptedOccupant;

	protected override void OnInit()
	{
		base.OnInit();
		LockUserFrames = false;
		LockUserPositions = false;
	}

	public override bool IsUsableByAgent(Agent a)
	{
		if (ScriptedOccupant == null && a != null && a.Character != null && VehicleProfile.IsGunner(a.Character.StringId))
		{
			return base.IsUsableByAgent(a);
		}
		return false;
	}

	public override void OnUse(Agent a, sbyte boneIndex)
	{
		if (ScriptedOccupant == null && a != null)
		{
			LockUserPositions = false;
			LockUserFrames = false;
			SetAreUserPositionsUpdatedInTheMachineTick(value: true);
			AssignScriptedOccupant(a);
			a.IsLookDirectionLocked = false;
			previous = a.Formation;
			a.SetDetachableFromFormation(value: true);
			if (previous != null)
			{
				a.Formation = null;
			}
			a.SetWatchState(Agent.WatchState.Alarmed);
		}
	}

	public void Release()
	{
		Agent agent = ScriptedOccupant;
		if (agent != null)
		{
			if (agent.IsActive() && previous != null)
			{
				agent.Formation = previous;
			}
			if (agent.IsActive())
			{
				agent.SetForceAttachedEntity(WeakGameEntity.Invalid);
				agent.SetExcludedFromGravity(exclude: false, applyAverageGlobalVelocity: false);
				agent.ClearTargetFrame();
			}
			ClearScriptedOccupant(agent);
			LockUserPositions = false;
			LockUserFrames = false;
		}
	}

	public void ForgetOccupant()
	{
		Agent agent = ScriptedOccupant;
		if (agent != null)
		{
			ClearScriptedOccupant(agent);
		}
		previous = null;
		LockUserPositions = false;
		LockUserFrames = false;
	}

	public override void OnEndMission()
	{
		ForgetOccupant();
		base.OnEndMission();
	}

	private void AssignScriptedOccupant(Agent agent)
	{
		scriptedOccupant = agent;
	}

	private void ClearScriptedOccupant(Agent agent)
	{
		scriptedOccupant = null;
	}
}
