using System.Linq;
using SeparatistCrisis.Entities;
using SeparatistCrisis.ObjectTypes;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace SeparatistCrisis.Abilities;

public abstract class ForcePulse : BaseAbility
{
	private float ready;

	private float next;

	protected ForcePulse(AbilityAgent agent, Ability options)
		: base(agent, options)
	{
	}

	internal static bool Live(Mission m, Agent? a)
	{
		if (m != null && Mission.Current == m && !m.MissionEnded && !m.IsMissionEnding && !m.MissionIsEnding && a != null && a.Index >= 0 && m.FindAgentWithIndex(a.Index) == a && a.IsHuman && a.IsActive() && a.Health >= 1f)
		{
			return !a.IsFadingOut();
		}
		return false;
	}

	public override void OnTick(float dt)
	{
		Mission m = Mission.Current;
		Agent caster = AbilityAgent?.Agent;
		if (caster == null || !Live(m, caster) || m.InputManager == null || dt <= 0f)
		{
			return;
		}
		bool flag = this is ForcePushAbility;
		bool flag2 = this is ForceChokeAbility;
		float currentTime = m.CurrentTime;
		bool flag3 = m.InputManager.IsKeyDown(InputKey.B);
		if (!flag && !flag3)
		{
			if (IsActive)
			{
				ready = currentTime + 4f;
			}
			IsActive = false;
		}
		else
		{
			if (currentTime < ready || currentTime < next || (flag && !m.InputManager.IsKeyReleased(InputKey.B)))
			{
				return;
			}
			if (!IsActive)
			{
				InformationManager.DisplayMessage(new InformationMessage(Options.Name));
			}
			IsActive = !flag;
			if (flag)
			{
				ready = currentTime + 4f;
			}
			next = currentTime + 0.8f;
			float num = (flag ? 15f : 8f);
			Vec3 start = caster.GetChestGlobalPosition();
			Vec3 lookDirection = caster.LookDirection;
			if (lookDirection.Normalize() < 0.001f)
			{
				return;
			}
			MBList<Agent> nearbyAgents = m.GetNearbyAgents(start.AsVec2, num, new MBList<Agent>());
			Agent[] array = (from a in nearbyAgents.Where((Agent a) => a != caster && Live(m, a) && a.Team != null && caster.Team != null && caster.IsEnemyOf(a)).Distinct()
				orderby a.Position.DistanceSquared(start)
				select a).ToArray();
			int num2 = 0;
			Agent[] array2 = array;
			foreach (Agent agent in array2)
			{
				if (!Live(m, caster))
				{
					break;
				}
				if (!Live(m, agent) || !caster.IsEnemyOf(agent))
				{
					continue;
				}
				Vec3 chestGlobalPosition = agent.GetChestGlobalPosition();
				Vec3 vec = chestGlobalPosition - start;
				float num4 = vec.Normalize();
				if (num4 < 0.01f || num4 > num)
				{
					continue;
				}
				float num5 = Vec3.DotProduct(lookDirection, vec);
				if (num5 < (flag ? 0.86f : 0.6f) || (!flag && num4 * num4 * (1f - num5 * num5) > 1f) || (m.Scene.RayCastForClosestEntityOrTerrainFixedPhysics(start, chestGlobalPosition, out var collisionDistance) && collisionDistance < num4 - 0.1f))
				{
					continue;
				}
				if (!flag2 && num2 == 0)
				{
					int runtimeIdByName = ParticleSystemManager.GetRuntimeIdByName(flag ? "psys_sc_force_push_a" : "psys_sc_force_lightning_a");
					if (runtimeIdByName >= 0)
					{
						m.Scene.CreateBurstParticle(runtimeIdByName, new MatrixFrame(caster.LookRotation, start + lookDirection * 0.45f));
					}
				}
				Apply(caster, agent, chestGlobalPosition, vec, flag, flag2);
				if (++num2 >= (flag2 ? 1 : (flag ? 8 : 4)))
				{
					break;
				}
			}
			Debug.Print("[SC Force] " + GetType().Name + " targets=" + num2);
		}
	}

	private static void Apply(Agent caster, Agent target, Vec3 end, Vec3 dir, bool push, bool choke)
	{
		sbyte pelvisBoneIndex = target.Monster.PelvisBoneIndex;
		if (pelvisBoneIndex >= 0 && caster.Monster.MainHandItemBoneIndex >= 0)
		{
			Blow blow = new Blow(caster.Index);
			blow.AttackType = AgentAttackType.Standard;
			blow.DamageType = DamageTypes.Blunt;
			blow.StrikeType = StrikeType.Thrust;
			blow.BlowFlag = ((push && !target.HasMount) ? BlowFlags.KnockDown : BlowFlags.None);
			blow.BoneIndex = pelvisBoneIndex;
			blow.VictimBodyPart = BoneBodyPartType.Abdomen;
			blow.GlobalPosition = end;
			blow.Direction = dir;
			blow.SwingDirection = dir;
			blow.BaseMagnitude = (push ? 30f : 12f);
			int inflictedDamage;
			if (push)
			{
				inflictedDamage = 10;
			}
			else
			{
				inflictedDamage = (choke ? 2 : 25);
			}
			blow.InflictedDamage = inflictedDamage;
			blow.DamageCalculated = true;
			Blow blow2 = blow;
			blow2.WeaponRecord.FillAsMeleeBlow(null, null, -1, -1);
			AttackCollisionData collisionData = AttackCollisionData.GetAttackCollisionDataForDebugPurpose(_attackBlockedWithShield: false, _correctSideShieldBlock: false, _isAlternativeAttack: false, _isColliderAgent: true, _collidedWithShieldOnBack: false, _isMissile: false, _isMissileBlockedWithWeapon: false, _missileHasPhysics: false, _entityExists: false, _thrustTipHit: false, _missileGoneUnderWater: false, _missileGoneOutOfBorder: false, CombatCollisionResult.StrikeAgent, -1, (int)blow2.StrikeType, (int)blow2.DamageType, pelvisBoneIndex, blow2.VictimBodyPart, caster.Monster.MainHandItemBoneIndex, Agent.UsageDirection.AttackUp, -1, CombatHitResultFlags.NormalHit, 1f, 0f, 0f, choke ? 0.85f : 0.25f, 0f, 0f, 0f, 0f, Vec3.Up, dir, end, Vec3.Zero, Vec3.Zero, target.Velocity, Vec3.Up);
			target.RegisterBlow(blow2, in collisionData);
		}
	}
}
