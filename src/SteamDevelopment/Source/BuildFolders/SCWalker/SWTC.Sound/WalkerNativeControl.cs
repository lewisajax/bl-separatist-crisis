using System;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace SWTC.Sound;

internal static class WalkerNativeControl
{
	public static bool AttackDown(Mission m)
	{
		if (m == null || m.MainAgent == null || m.IsOrderMenuOpen || !m.MainAgent.CombatActionsEnabled || m.MainAgent.IsAIControlled)
		{
			return false;
		}
		if (m.InputManager == null || !m.InputManager.IsGameKeyDown(9))
		{
			return Input.IsKeyDown(InputKey.LeftMouseButton);
		}
		return true;
	}

	public static bool CanDriveGun(Agent rider, ItemObject control)
	{
		if (rider == null || !rider.IsActive() || rider.IsAIControlled || !rider.CombatActionsEnabled || Mission.Current == null || Mission.Current.IsOrderMenuOpen)
		{
			return false;
		}
		MissionWeapon wieldedWeapon = rider.WieldedWeapon;
		if (wieldedWeapon.IsEmpty || wieldedWeapon.Item == control)
		{
			return true;
		}
		for (int i = 0; i < 4; i++)
		{
			MissionWeapon missionWeapon = rider.Equipment[(EquipmentIndex)i];
			if (!missionWeapon.IsEmpty && missionWeapon.Item == control)
			{
				rider.TryToWieldWeaponInSlot((EquipmentIndex)i, Agent.WeaponWieldActionType.InstantAfterPickUp, isWieldedOnSpawn: false);
				return true;
			}
		}
		return false;
	}

	public static void Release(ref Agent owner)
	{
		Agent agent = owner;
		owner = null;
		try
		{
			if (agent != null && agent.IsActive())
			{
				agent.DisableScriptedMovement();
			}
		}
		catch (Exception)
		{
		}
	}

	public static void Navigate(Mission m, Agent rider, Agent mount, Agent gunTarget, float range, float now, ref Agent owner, ref float next)
	{
		try
		{
			if (owner != null && owner != rider)
			{
				Release(ref owner);
			}
			if (m == null || rider == null || mount == null || !rider.IsActive() || !mount.IsActive() || !rider.IsAIControlled || rider.IsMainAgent || rider.IsRetreating() || rider.Team == null || rider.Formation == null)
			{
				Release(ref owner);
				return;
			}
			MovementOrder readonlyMovementOrderReference = rider.Formation.GetReadonlyMovementOrderReference();
			if ((readonlyMovementOrderReference.OrderEnum != MovementOrder.MovementOrderEnum.Charge && readonlyMovementOrderReference.OrderEnum != MovementOrder.MovementOrderEnum.ChargeToTarget) || rider.Formation.FiringOrder.OrderEnum == FiringOrder.RangedWeaponUsageOrderEnum.HoldYourFire)
			{
				Release(ref owner);
			}
			else
			{
				if (now < next)
				{
					return;
				}
				next = now + 0.9f;
				Vec3 position = mount.Position;
				Agent agent = gunTarget;
				if (agent == null || !agent.IsActive() || agent.Team == null || !agent.Team.IsEnemyOf(rider.Team) || (readonlyMovementOrderReference.TargetFormation != null && agent.Formation != readonlyMovementOrderReference.TargetFormation))
				{
					agent = null;
				}
				if (agent == null)
				{
					MBList<Agent> mBList = new MBList<Agent>();
					m.GetNearbyEnemyAgents(position.AsVec2, Math.Max(300f, range * 1.6f), rider.Team, mBList);
					float num = float.MaxValue;
					for (int i = 0; i < mBList.Count; i++)
					{
						Agent agent2 = mBList[i];
						if (agent2 != null && agent2.IsActive() && !agent2.IsMount && (readonlyMovementOrderReference.TargetFormation == null || agent2.Formation == readonlyMovementOrderReference.TargetFormation))
						{
							float num2 = agent2.Position.AsVec2.Distance(position.AsVec2);
							if (num2 < num)
							{
								num = num2;
								agent = agent2;
							}
						}
					}
				}
				if (agent == null)
				{
					Release(ref owner);
					return;
				}
				Vec2 vec = agent.Position.AsVec2 - position.AsVec2;
				float length = vec.Length;
				if (length < 0.5f)
				{
					Release(ref owner);
					return;
				}
				Vec2 vec2 = vec.Normalized();
				bool flag = gunTarget == agent;
				float num3 = (flag ? Math.Max(0f, length - range * 0.75f) : Math.Max(0f, length - range * 0.58f));
				if (!flag && num3 < 1f && length > 18f)
				{
					num3 = Math.Min(12f, length - 12f);
				}
				num3 = Math.Min(num3, 45f);
				Vec3 position2 = position;
				position2.x += vec2.x * num3;
				position2.y += vec2.y * num3;
				WorldPosition scriptedPosition = new WorldPosition(m.Scene, UIntPtr.Zero, position2, hasValidZ: false);
				if (scriptedPosition.GetNavMesh() == UIntPtr.Zero)
				{
					Release(ref owner);
					return;
				}
				if (num3 > 1f)
				{
					Vec3 point = scriptedPosition.GetNavMeshVec3();
					float pathDistanceToPoint = rider.GetPathDistanceToPoint(ref point);
					if (float.IsNaN(pathDistanceToPoint) || float.IsInfinity(pathDistanceToPoint) || pathDistanceToPoint < 0f || pathDistanceToPoint > num3 * 5f + 35f)
					{
						Release(ref owner);
						return;
					}
				}
				rider.SetScriptedPositionAndDirection(ref scriptedPosition, vec2.RotationInRadians, addHumanLikeDelay: false);
				owner = rider;
			}
		}
		catch (Exception)
		{
			Release(ref owner);
			next = now + 5f;
		}
	}

	public static void RestrictMountedWeapons(Agent mount, ItemObject control)
	{
		try
		{
			if (mount == null || !mount.IsActive() || mount.Monster == null)
			{
				return;
			}
			string stringId = mount.Monster.StringId;
			if (stringId != "sw_atrt_light" && stringId != "sw_atst")
			{
				return;
			}
			Agent riderAgent = mount.RiderAgent;
			if (riderAgent == null || !riderAgent.IsActive() || riderAgent.MountAgent != mount)
			{
				return;
			}
			// Recon pilot loadouts use only the cannon controls while mounted; do not fight native AI weapon selection.
			if (stringId == "sw_atrt_light" && riderAgent.IsAIControlled) return;
			if (!riderAgent.WieldedOffhandWeapon.IsEmpty)
			{
				riderAgent.TryToSheathWeaponInHand(Agent.HandIndex.OffHand, Agent.WeaponWieldActionType.Instant);
			}
			MissionWeapon wieldedWeapon = riderAgent.WieldedWeapon;
			if (!wieldedWeapon.IsEmpty && wieldedWeapon.Item == control)
			{
				return;
			}
			riderAgent.MovementFlags &= ~Agent.MovementControlFlag.AttackMask;
			if (control != null)
			{
				for (int i = 0; i < 4; i++)
				{
					MissionWeapon missionWeapon = riderAgent.Equipment[(EquipmentIndex)i];
					if (!missionWeapon.IsEmpty && missionWeapon.Item == control)
					{
						riderAgent.TryToWieldWeaponInSlot((EquipmentIndex)i, Agent.WeaponWieldActionType.Instant, isWieldedOnSpawn: false);
						if (riderAgent.WieldedWeapon.IsEmpty || riderAgent.WieldedWeapon.Item != control)
						{
							break;
						}
						return;
					}
				}
			}
			if (!riderAgent.WieldedWeapon.IsEmpty)
			{
				riderAgent.TryToSheathWeaponInHand(Agent.HandIndex.MainHand, Agent.WeaponWieldActionType.Instant);
			}
		}
		catch (Exception)
		{
		}
	}
}
