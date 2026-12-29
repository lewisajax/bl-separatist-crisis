using System;
using SeparatistCrisis.Abilities;
using SeparatistCrisis.Entities;
using SeparatistCrisis.ObjectTypes;
using SeparatistCrisis.Views;
using TaleWorlds.Core;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace SeparatistCrisis.Behaviors;

public class AbilitiesLogic : MissionLogic
{
	private Agent? owner;

	private AbilityAgent? user;

	private BaseAbility? active;

	private int testSlot = -1;

	private int lastSlot = -1;

	private static readonly string[] TestIds = new string[3] { "abi_force_push", "abi_force_choke", "abi_force_lightning" };

	private void ResetCast()
	{
		BaseAbility baseAbility = active;
		active = null;
		baseAbility?.Dispose();
	}

	private void ResetOwner()
	{
		ResetCast();
		owner = null;
		user = null;
		lastSlot = (testSlot = -1);
	}

	public override void OnAgentRemoved(Agent agent, Agent killerAgent, AgentState agentState, KillingBlow killingBlow)
	{
		if (owner == agent)
		{
			ResetOwner();
		}
		base.OnAgentRemoved(agent, killerAgent, agentState, killingBlow);
	}

	public override void OnClearScene()
	{
		ResetOwner();
		base.OnClearScene();
	}

	protected override void OnEndMission()
	{
		ResetOwner();
		base.OnEndMission();
	}

	public override void OnMissionTick(float dt)
	{
		base.OnMissionTick(dt);
		if (GameNetwork.IsMultiplayer || Mission != Mission.Current || Mission.Mode != MissionMode.Battle || !ForcePulse.Live(Mission, Mission.MainAgent))
		{
			if (owner != null)
			{
				ResetOwner();
			}
			return;
		}
		Agent mainAgent = Mission.MainAgent;
		if (owner != mainAgent)
		{
			ResetOwner();
			owner = mainAgent;
			user = new AbilityAgent(mainAgent);
		}
		int num = Mission.GetMissionBehavior<MissionGauntletMainAgentAbilityEquipView>()?.WieldedIndex ?? (-1);
		bool flag = num != lastSlot;
		if (flag)
		{
			lastSlot = num;
			testSlot = -1;
		}
		IInputContext inputManager = Mission.InputManager;
		if (inputManager == null)
		{
			return;
		}
		if (inputManager.IsKeyDown(InputKey.LeftControl) && inputManager.IsKeyDown(InputKey.LeftShift) && inputManager.IsKeyPressed(InputKey.J))
		{
			testSlot = ((testSlot == TestIds.Length - 1) ? (-1) : (testSlot + 1));
			flag = true;
			if (testSlot == -1)
			{
				InformationManager.DisplayMessage(new InformationMessage("Force test off"));
			}
		}
		if (flag)
		{
			ResetCast();
			MBReadOnlyList<Ability> mBReadOnlyList = user?.Hero?.Abilities;
			Ability ability;
			if (testSlot >= 0)
			{
				ability = Ability.Find(TestIds[testSlot]);
			}
			else
			{
				ability = ((mBReadOnlyList != null && num >= 0 && num < mBReadOnlyList.Count) ? mBReadOnlyList[num] : null);
			}
			if (ability?.Action != null && user != null)
			{
				active = Activator.CreateInstance(ability.Action, user, ability) as BaseAbility;
			}
			if (testSlot >= 0)
			{
				InformationManager.DisplayMessage(new InformationMessage((active == null) ? ("Force test unavailable " + TestIds[testSlot]) : ("Force test " + ability.Name + " (B)")));
			}
		}
		active?.OnTick(dt);
	}
}
