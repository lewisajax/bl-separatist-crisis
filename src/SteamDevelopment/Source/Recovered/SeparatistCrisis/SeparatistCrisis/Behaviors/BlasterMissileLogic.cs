using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using NetworkMessages.FromServer;
using SeparatistCrisis.Entities;
using SeparatistCrisis.ObjectTypes;
using TaleWorlds.Core;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace SeparatistCrisis.Behaviors;

public class BlasterMissileLogic : MissionLogic
{
	private delegate void OnAgentShootMissileDelegate(Agent shooterAgent, EquipmentIndex weaponIndex, Vec3 position, Vec3 velocity, Mat3 orientation, bool hasRigidBody, bool isPrimaryWeaponShot, int forcedMissileIndex);

	private MissionState? _state;

	private Dictionary<Agent, MissileAgent> _missileAgents;

	private OnAgentShootMissileDelegate AgentShootMissile;

	public override void EarlyStart()
	{
		_state = Game.Current.GameStateManager.ActiveState as MissionState;
		_missileAgents = new Dictionary<Agent, MissileAgent>();
		MethodInfo methodInfo = AccessTools.Method(typeof(Mission), "OnAgentShootMissile", new Type[8]
		{
			typeof(Agent),
			typeof(EquipmentIndex),
			typeof(Vec3),
			typeof(Vec3),
			typeof(Mat3),
			typeof(bool),
			typeof(bool),
			typeof(int)
		});
		AgentShootMissile = (OnAgentShootMissileDelegate)methodInfo.CreateDelegate(typeof(OnAgentShootMissileDelegate), Mission);
	}

	public override void OnMissionTick(float dt)
	{
		base.OnMissionTick(dt);
		for (int i = 0; i < Mission.Agents.Count; i++)
		{
			Agent agent = Mission.Agents[i];
			if (agent == null || !agent.IsActive() || !(agent.Health > 1f) || !agent.IsHuman || agent.WieldedWeapon.Item == null || !agent.WieldedWeapon.CurrentUsageItem.IsRangedWeapon)
			{
				continue;
			}
			if (!_missileAgents.ContainsKey(agent))
			{
				_missileAgents.Add(agent, new MissileAgent(agent));
			}
			MissileAgent missileAgent = _missileAgents[agent];
			if (missileAgent?.WeaponOptions?.WeaponId != agent.WieldedWeapon.Item.StringId)
			{
				missileAgent.WeaponOptions = Blaster.FindFirst((Blaster x) => x.WeaponId == agent?.WieldedWeapon.Item?.StringId);
			}
			if (missileAgent?.WeaponOptions == null)
			{
				continue;
			}
			if (agent.IsMainAgent && Mission.InputManager.IsKeyReleased(InputKey.V))
			{
				if (missileAgent.WeaponOptions.FiringModeFlags.Count > missileAgent.CurrentFiringModeIndex + 1)
				{
					missileAgent.CurrentFiringModeIndex++;
				}
				else
				{
					missileAgent.CurrentFiringModeIndex = 0;
				}
				InformationManager.DisplayMessage(new InformationMessage($"Switched to {missileAgent.CurrentFiringMode} firing mode!"));
			}
			if (missileAgent.CanFire && agent.GetCurrentActionType(1) == Agent.ActionCodeType.ReadyRanged && agent.GetCurrentActionStage(1) == Agent.ActionStage.AttackReady && agent.GetActionChannelCurrentActionWeight(1) >= 1f && Mission.Current.CurrentTime - missileAgent.LastShot > missileAgent.ShootInterval && !agent.WieldedWeapon.IsEmpty && agent.Equipment.GetAmmoAmount(agent.GetPrimaryWieldedItemIndex()) > 0)
			{
				if (missileAgent.CurrentFiringMode == FiringMode.FULLAUTO)
				{
					ShootFullAuto(agent);
				}
				if (missileAgent.CurrentFiringMode == FiringMode.SHOTGUN)
				{
					ShootShotgun(agent);
				}
			}
		}
	}

	private void ShootFullAuto(Agent agent)
	{
		MissileAgent missileAgent = _missileAgents[agent];
		missileAgent.CanFire = false;
		MissionWeapon wieldedWeapon = agent.WieldedWeapon;
		EquipmentIndex primaryWieldedItemIndex = agent.GetPrimaryWieldedItemIndex();
		if (primaryWieldedItemIndex != EquipmentIndex.None)
		{
			MatrixFrame m = agent.AgentVisuals.GetSkeleton().GetBoneEntitialFrameWithIndex(agent.Monster.MainHandItemBoneIndex);
			MatrixFrame matrixFrame = agent.AgentVisuals.GetGlobalFrame().TransformToParent(in m);
			Vec3 direction = agent.LookDirection;
			Vec3 origin = matrixFrame.origin;
			Mat3 orientation = Mat3.CreateMat3WithForward(in direction);
			float num = wieldedWeapon.GetModifiedMissileSpeedForCurrentUsage();
			SkillObject relevantSkillFromWeaponClass = WeaponComponentData.GetRelevantSkillFromWeaponClass(wieldedWeapon.CurrentUsageItem.WeaponClass);
			float num2 = num + (float)agent.Character.GetSkillValue(relevantSkillFromWeaponClass);
			Vec3 velocity = direction * num2;
			if (AgentShootMissile != null && agent.Equipment[primaryWieldedItemIndex].CurrentUsageItem.IsRangedWeapon)
			{
				AgentShootMissile(agent, primaryWieldedItemIndex, origin, velocity, orientation, hasRigidBody: true, isPrimaryWeaponShot: true, -1);
				ConsumeAmmo(agent, primaryWieldedItemIndex, 1);
				missileAgent.LastShot = Mission.Current.CurrentTime;
				agent.UpdateLastRangedAttackTimeDueToAnAttack(MBCommon.GetTotalMissionTime());
				agent.ResetAiWaitBeforeShootFactor();
			}
			missileAgent.CanFire = true;
		}
	}

	private void ShootShotgun(Agent agent)
	{
		MissileAgent missileAgent = _missileAgents[agent];
		missileAgent.CanFire = false;
		MissionWeapon wieldedWeapon = agent.WieldedWeapon;
		EquipmentIndex primaryWieldedItemIndex = agent.GetPrimaryWieldedItemIndex();
		if (primaryWieldedItemIndex == EquipmentIndex.None)
		{
			return;
		}
		MatrixFrame m = agent.AgentVisuals.GetSkeleton().GetBoneEntitialFrameWithIndex(agent.Monster.MainHandItemBoneIndex);
		MatrixFrame matrixFrame = agent.AgentVisuals.GetGlobalFrame().TransformToParent(in m);
		Vec3 direction = agent.LookDirection;
		Vec3 origin = matrixFrame.origin;
		Mat3 mat = Mat3.CreateMat3WithForward(in direction);
		float num = wieldedWeapon.GetModifiedMissileSpeedForCurrentUsage();
		SkillObject relevantSkillFromWeaponClass = WeaponComponentData.GetRelevantSkillFromWeaponClass(wieldedWeapon.CurrentUsageItem.WeaponClass);
		float num2 = num + (float)agent.Character.GetSkillValue(relevantSkillFromWeaponClass);
		Vec3 vec = direction * num2;
		if (AgentShootMissile != null && agent.Equipment[primaryWieldedItemIndex].CurrentUsageItem.IsRangedWeapon)
		{
			int ammoAmount = agent.Equipment.GetAmmoAmount(primaryWieldedItemIndex);
			short num3 = 0;
			for (int num4 = 3; num4 > 0; num4--)
			{
				if (ammoAmount - num4 > 0)
				{
					Vec3 direction2 = new Vec3(direction.x, direction.y, direction.z, direction.w);
					direction2.RotateAboutX(MBRandom.RandomFloatRanged(-0.05f, 0.05f));
					direction2.RotateAboutY(MBRandom.RandomFloatRanged(-0.05f, 0.05f));
					direction2.RotateAboutZ(MBRandom.RandomFloatRanged(-0.05f, 0.05f));
					Mat3 orientation = Mat3.CreateMat3WithForward(in direction2);
					Mission.Current.AddCustomMissile(agent, wieldedWeapon.AmmoWeapon, origin, direction2, orientation, num / 4f, num2, addRigidBody: true, null);
					num3++;
				}
			}
			ConsumeAmmo(agent, primaryWieldedItemIndex, num3);
			missileAgent.LastShot = Mission.Current.CurrentTime;
			agent.UpdateLastRangedAttackTimeDueToAnAttack(MBCommon.GetTotalMissionTime());
			agent.ResetAiWaitBeforeShootFactor();
		}
		missileAgent.CanFire = true;
	}

	private void ConsumeAmmo(Agent agent, EquipmentIndex weaponSlot, short amount)
	{
		if (agent.Equipment[weaponSlot].CurrentUsageItem.IsRangedWeapon)
		{
			agent.Equipment.GetAmmoCountAndIndexOfType(agent.WieldedWeapon.Item.ItemType, out var _, out var eIndex);
			int amount2 = agent.Equipment[eIndex].Amount;
			if (eIndex == EquipmentIndex.None)
			{
				return;
			}
			agent.SetWeaponAmountInSlot(eIndex, (short)(amount2 - amount), enforcePrimaryItem: true);
			agent.Equipment[weaponSlot].ConsumeAmmo(0);
			if (GameNetwork.IsServerOrRecorder)
			{
				GameNetwork.BeginBroadcastModuleEvent();
				GameNetwork.WriteMessage(new SetWeaponAmmoData(agent.Index, weaponSlot, eIndex, amount));
				GameNetwork.EndBroadcastModuleEvent(GameNetwork.EventBroadcastFlags.AddToMissionRecord);
			}
			short reloadPhase = 0;
			agent.Equipment.SetReloadPhaseOfSlot(weaponSlot, reloadPhase);
			if (GameNetwork.IsServerOrRecorder)
			{
				GameNetwork.BeginBroadcastModuleEvent();
				GameNetwork.WriteMessage(new SetWeaponReloadPhase(agent.Index, weaponSlot, reloadPhase));
				GameNetwork.EndBroadcastModuleEvent(GameNetwork.EventBroadcastFlags.AddToMissionRecord);
			}
			if (agent.Equipment[weaponSlot].CurrentUsageItem.WeaponFlags.HasAnyFlag(WeaponFlags.HasString))
			{
				agent.AgentVisuals.UpdateQuiverMeshesWithoutAgent((int)eIndex, (short)(amount2 - amount));
			}
		}
		agent.UpdateAgentProperties();
	}
}
