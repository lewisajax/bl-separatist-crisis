using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using HarmonyLib;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace SeparatistCrisis.Behaviors;

public class LightsaberBehavior : MissionBehavior
{
	private delegate void OnAgentShootMissileDelegate(Agent shooterAgent, EquipmentIndex weaponIndex, Vec3 position, Vec3 velocity, Mat3 orientation, bool hasRigidBody, bool isPrimaryWeaponShot, int forcedMissileIndex);

	[HarmonyPatch(typeof(MissionCombatMechanicsHelper))]
	[HarmonyPatch("GetAttackCollisionResults")]
	internal class GetAttackCollisionResultsPatch
	{
		private static void Postfix(in AttackInformation attackInformation, bool crushedThrough, float momentumRemaining, bool cancelDamage, ref AttackCollisionData attackCollisionData, ref CombatLogData combatLog, int speedBonus)
		{
			LightsaberSounds lightsaberSounds = new LightsaberSounds();
			Agent victimAgent = attackInformation.VictimAgent;
			if (victimAgent != null && victimAgent.IsHuman)
			{
				Agent victimAgent2 = attackInformation.VictimAgent;
				if (victimAgent2 != null && victimAgent2.WieldedWeapon.WeaponsCount > 0 && (attackInformation.VictimAgent.WieldedWeapon.Item.WeaponComponent.PrimaryWeapon.WeaponDescriptionId == "Lightsaber" || attackInformation.VictimAgent.WieldedWeapon.Item.WeaponComponent.PrimaryWeapon.WeaponDescriptionId == "LightsaberBastardSword" || attackInformation.VictimAgent.WieldedWeapon.Item.WeaponComponent.PrimaryWeapon.WeaponDescriptionId == "LightsaberTwoHanded") && IsAgentLookingAtShooter(attackInformation.VictimAgent, attackCollisionData) && Mission.Current.GetMissionBehavior<LightsaberBehavior>().AgentGuardCheck(attackInformation.VictimAgent, "GetAttackCollisionResults"))
				{
					attackCollisionData.BaseMagnitude = 0f;
					attackCollisionData.InflictedDamage = 0;
				}
			}
		}
	}

	[HarmonyPatch(typeof(Mission))]
	[HarmonyPatch("MissileHitCallback")]
	private class MissileHitCallbackPatch
	{
		private static void Postfix(ref int extraHitParticleIndex, ref AttackCollisionData collisionData, Vec3 missileStartingPosition, Vec3 missilePosition, Vec3 missileAngularVelocity, Vec3 movementVelocity, MatrixFrame attachGlobalFrame, MatrixFrame affectedShieldGlobalFrame, int numDamagedAgents, Agent attacker, Agent victim, GameEntity hitEntity)
		{
			LightsaberSounds lightsaberSounds = new LightsaberSounds();
			if (victim != null && victim.IsHuman && victim != null && victim.WieldedWeapon.WeaponsCount > 0 && (victim.WieldedWeapon.Item.WeaponComponent.PrimaryWeapon.WeaponDescriptionId == "Lightsaber" || victim.WieldedWeapon.Item.WeaponComponent.PrimaryWeapon.WeaponDescriptionId == "LightsaberBastardSword" || victim.WieldedWeapon.Item.WeaponComponent.PrimaryWeapon.WeaponDescriptionId == "LightsaberTwoHanded") && lightsaberSounds.Anim_CheckAgentCurrentAction(Mission.Current.GetMissionBehavior<LightsaberBehavior>().masterCurrentAgentsGuardDirection, "MissileHitCallbackPatch"))
			{
				extraHitParticleIndex = -1;
				collisionData.InflictedDamage = 0;
				collisionData.SelfInflictedDamage = 0;
				collisionData.DefenderStunPeriod = 0f;
				collisionData.BaseMagnitude = 0f;
				collisionData.MovementSpeedDamageModifier = 0f;
				collisionData.AbsorbedByArmor = 0;
			}
			Mission.Current.GetMissionBehavior<LightsaberBehavior>().Reset_AllMasterVariables();
		}
	}

	internal static readonly Color StdTextColor = Color.FromUint(15822118u);

	private bool calculateDeflectChance_Enabled = true;

	private bool calculateDeflectAccuracy_Enabled = true;

	public bool debugMode = true;

	private int debugOutputMode = 4;

	private bool isSwinging;

	private bool isIdleSaber;

	private string lastWeaponDescriptionID = "";

	public string masterCurrentAgentsGuardDirection = "";

	private float deflectHealth;

	public bool masterWasGuarding;

	public bool masterDeflectChanceResult;

	public MissionWeapon masterMissile;

	public MissionWeapon masterBow;

	public WeaponFlags originalWeaponFlags = WeaponFlags.Consumable;

	private WeaponFlags masterNewFlags = WeaponFlags.Consumable | WeaponFlags.NoBlood | WeaponFlags.AmmoCanBreakOnBounceBack;

	private OnAgentShootMissileDelegate AgentShootMissile;

	private Dictionary<Agent, SoundEvent> idleSaberSoundsAgents = new Dictionary<Agent, SoundEvent>();

	private LightsaberSounds ls = new LightsaberSounds();

	public override MissionBehaviorType BehaviorType => MissionBehaviorType.Other;

	public override void EarlyStart()
	{
		base.EarlyStart();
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

	private Vec3 CalculateDeflectAccuracy(bool enabled, Agent deflectingAgent, Vec3 direction, SkillObject relevantSkill)
	{
		if (enabled)
		{
			float num = 150f;
			float num2 = -0.5f;
			float num3 = 0.5f;
			float num4 = num2;
			float num5 = num3;
			if ((float)deflectingAgent.Character.GetSkillValue(relevantSkill) > num)
			{
				num4 = 0f;
				num5 = 0f;
			}
			else
			{
				num4 = num2 * ((100f - (float)deflectingAgent.Character.GetSkillValue(relevantSkill) / num * 100f) / 100f);
				num5 = num3 * ((100f - (float)deflectingAgent.Character.GetSkillValue(relevantSkill) / num * 100f) / 100f);
			}
			direction.RotateAboutX(MBRandom.RandomFloatRanged(num4, num5));
			direction.RotateAboutY(MBRandom.RandomFloatRanged(num4, num5));
			direction.RotateAboutZ(MBRandom.RandomFloatRanged(num4, num5));
		}
		return direction;
	}

	private bool CalculateDeflectChance(bool enabled, Agent deflectingAgent)
	{
		bool flag = false;
		string text = "";
		if (enabled)
		{
			text = "\n\n\n     [CalculateDeflectChance] - ";
			int num = 0;
			SkillObject relevantSkill = deflectingAgent.WieldedWeapon.CurrentUsageItem.RelevantSkill;
			float num2 = deflectingAgent.Character.GetSkillValue(relevantSkill);
			num = (int)(num2 / 250f * 100f) + 25;
			Random random = new Random();
			int num3 = random.Next(0, 101);
			if (num3 < num)
			{
				flag = true;
			}
			text = text + "\n     [CalculateDeflectChance] - result = " + flag + "\n\n\n";
			DebugMessage(text, text, debugOutputMode, debugMode);
		}
		else
		{
			flag = true;
		}
		if (!flag)
		{
			DebugMessage("[CalculateDeflectChance] - Accuracy failed.", "", debugOutputMode, debugMode);
		}
		return flag;
	}

	public static bool IsAgentLookingAtShooter(Agent victim, AttackCollisionData attackCollisionData)
	{
		bool result = false;
		Vec3 lookDirection = victim.LookDirection;
		Vec3 missileStartingPosition = attackCollisionData.MissileStartingPosition;
		Vec3 v = attackCollisionData.MissileStartingPosition - victim.Position;
		float f = Vec3.AngleBetweenTwoVectors(lookDirection, v);
		float num = 50f;
		if (f.ToDegrees() < num)
		{
			result = true;
		}
		return result;
	}

	public void DeflectProjectile(Agent deflectingAgent, Agent missileSourceAgent, MissionWeapon originalMissileWeapon, string source)
	{
		string text = "\n[DeflectProjectile()] Begin:  \nSource = " + source + "\n";
		MissionWeapon weapon = masterBow;
		weapon.SetAmmo(masterMissile);
		EquipmentIndex primaryWieldedItemIndex = missileSourceAgent.GetPrimaryWieldedItemIndex();
		if (primaryWieldedItemIndex == EquipmentIndex.None)
		{
			return;
		}
		MatrixFrame m = deflectingAgent.AgentVisuals.GetSkeleton().GetBoneEntitialFrameWithIndex(deflectingAgent.Monster.MainHandItemBoneIndex);
		MatrixFrame matrixFrame = deflectingAgent.AgentVisuals.GetGlobalFrame().TransformToParent(in m);
		SkillObject relevantSkillFromWeaponClass = WeaponComponentData.GetRelevantSkillFromWeaponClass(weapon.CurrentUsageItem.WeaponClass);
		Vec3 lookDirection = deflectingAgent.LookDirection;
		lookDirection = CalculateDeflectAccuracy(calculateDeflectAccuracy_Enabled, deflectingAgent, lookDirection, relevantSkillFromWeaponClass);
		Vec3 origin = matrixFrame.origin;
		Mat3 orientation = Mat3.CreateMat3WithForward(in lookDirection);
		float num = weapon.GetModifiedMissileSpeedForCurrentUsage();
		float num2 = num + (float)deflectingAgent.Character.GetSkillValue(relevantSkillFromWeaponClass);
		Vec3 velocity = lookDirection * num2;
		if (AgentShootMissile != null && weapon.CurrentUsageItem.IsRangedWeapon)
		{
			if (originalMissileWeapon.AmmoWeapon.Equals(default(MissionWeapon)))
			{
				return;
			}
			deflectingAgent.EquipWeaponWithNewEntity(EquipmentIndex.ExtraWeaponSlot, ref weapon);
			AgentShootMissile(deflectingAgent, EquipmentIndex.ExtraWeaponSlot, origin, velocity, orientation, hasRigidBody: true, isPrimaryWeaponShot: true, -1);
			if (originalMissileWeapon.AmmoWeapon.CurrentUsageItem == null && weapon.AmmoWeapon.CurrentUsageItem == null)
			{
				text += "\n  [DeflectProjectile] - invoking AgentShootMissile FAILED, originalMissileWeapon.AmmoWeapon.CurrentUsageItem is null ";
				DebugMessage(text, text, debugOutputMode, debugMode);
			}
			ls.ChangeGuardDirection(deflectingAgent, masterCurrentAgentsGuardDirection);
			text = "\n[DeflectProjectile] - New GetCurrentActionDirection = " + deflectingAgent.GetDefendMovementFlag();
			Get_LightsaberSounds_CheckAgentActions(deflectingAgent, "Deflect");
			deflectingAgent.RemoveEquippedWeapon(EquipmentIndex.ExtraWeaponSlot);
			deflectingAgent.UpdateLastRangedAttackTimeDueToAnAttack(MBCommon.GetTotalMissionTime());
			deflectingAgent.ResetAiWaitBeforeShootFactor();
		}
		else
		{
			text += "\n[DeflectMethod] - DEFLECT FAILED TO EXECUTE";
		}
		DebugMessage(text, text, debugOutputMode, debugMode);
	}

	public override void OnMissileHit(Agent attacker, Agent victim, bool isCanceled, AttackCollisionData collisionData)
	{
		string text = "";
		AttackCollisionData attackCollisionData = default;
		if (victim != null && victim.IsHuman)
		{
			MissionWeapon missionWeapon = default;
			if (victim.WieldedWeapon.Item != null && IsWieldingLightsaber(victim) && !IsUsingShield(victim))
			{
				if (collisionData.IsMissile)
				{
					if (AgentGuardCheck(victim, "OnMissileHit"))
					{
						text = text + "\n[OnMissileHit] - " + victim.Name + " is in Guard Mode: " + victim.GetCurrentActionType(1).ToString() + " [3]";
						MissionWeapon ammoWeapon = attacker.WieldedWeapon.AmmoWeapon;
						deflectHealth = collisionData.InflictedDamage;
						collisionData.InflictedDamage = 0;
						collisionData.SelfInflictedDamage = 0;
						collisionData.DefenderStunPeriod = 0f;
						collisionData.AbsorbedByArmor = 0;
						Blow blow = default;
						blow = GenerateNewDummyMeleeBlow(victim, "Melee", null, attackCollisionData);
						attackCollisionData.InflictedDamage = 0;
						attackCollisionData.SelfInflictedDamage = 0;
						attackCollisionData.DefenderStunPeriod = 0f;
						attackCollisionData.AbsorbedByArmor = 0;
						isCanceled = true;
						victim.Health += deflectHealth;
						text = text + "\nVictim Health Post Deflect = " + victim.Health;
					}
					text = text + "\n\n[OnMissileHit]  - FINAL damageInflicted = " + attackCollisionData.InflictedDamage + " || MissileTotalDamage = " + attackCollisionData.MissileTotalDamage + "\n\n";
				}
				DebugMessage(text, text, debugOutputMode, debugMode);
			}
		}
		if (victim != null && victim.IsHuman && IsWieldingLightsaber(victim) && !IsUsingShield(victim) && AgentGuardCheck(victim, "DebugOnMissileHit"))
		{
			text = "";
			base.OnMissileHit(attacker, victim, isCanceled, attackCollisionData);
			try
			{
				masterMissile.Item.PrimaryWeapon.WeaponFlags = originalWeaponFlags;
				text += "\n        [OnMissileHit] - reset mastermissile flags to originalWeaponFlags";
			}
			catch (Exception ex)
			{
				text = text + "\n        [OnMissileHit] - <ERROR>      could NOT set masterMissile.Item.PrimaryWeapon.WeaponFlags = originalWeaponFlags    <ERROR> \n         [OnMissileHitERROR] - msg = " + ex.Message.ToString();
			}
			DebugMessage(text, text, debugOutputMode, debugMode);
		}
		else
		{
			base.OnMissileHit(attacker, victim, isCanceled, collisionData);
		}
	}

	public override void OnRegisterBlow(Agent attacker, Agent victim, WeakGameEntity realHitEntity, Blow b, ref AttackCollisionData collisionData, in MissionWeapon attackerWeapon)
	{
		string text = "";
		AttackCollisionData collisionData2 = collisionData;
		if (victim != null && victim.IsHuman)
		{
			MissionWeapon missionWeapon = default;
			if (victim.WieldedWeapon.Item != null)
			{
				if (IsWieldingLightsaber(victim) && !IsUsingShield(victim))
				{
					if (collisionData.IsMissile)
					{
						if (AgentGuardCheck(victim, "OnRegisterBlow"))
						{
							if (!masterDeflectChanceResult)
							{
								DebugMessage("DEFLECT CHANCE FAILED (OnRegisterBlow)", text, debugOutputMode, debugMode);
								return;
							}
							AssignMasterBowAndMissile(attacker, attackerWeapon);
							b.BaseMagnitude = 0f;
							b.MovementSpeedDamageModifier = 0f;
							b.InflictedDamage = 0;
							b.SelfInflictedDamage = 0;
							b.AbsorbedByArmor = 0f;
							b.VictimBodyPart = BoneBodyPartType.None;
							b.InflictedDamage = 0;
							b.DamagedPercentage = 0f;
							b.DefenderStunPeriod = 0f;
							b.BlowFlag = BlowFlags.ShrugOff;
							collisionData.InflictedDamage = 0;
							collisionData.SelfInflictedDamage = 0;
							collisionData.DefenderStunPeriod = 0f;
							collisionData.BaseMagnitude = 0f;
							collisionData.MovementSpeedDamageModifier = 0f;
							collisionData.AbsorbedByArmor = 0;
							b.WeaponRecord.WeaponFlags = masterNewFlags;
							collisionData2 = AttackCollisionData.GetAttackCollisionDataForDebugPurpose(_attackBlockedWithShield: false, _correctSideShieldBlock: false, _isAlternativeAttack: false, _isColliderAgent: true, _collidedWithShieldOnBack: false, _isMissile: true, _isMissileBlockedWithWeapon: true, _missileHasPhysics: true, _entityExists: false, _thrustTipHit: false, _missileGoneUnderWater: false, _missileGoneOutOfBorder: false, (CombatCollisionResult)7, collisionData.AffectorWeaponSlotOrMissileIndex, collisionData.StrikeType, collisionData.DamageType, collisionData.CollisionBoneIndex, collisionData.VictimHitBodyPart, collisionData.AttackBoneIndex, collisionData.AttackDirection, collisionData.PhysicsMaterialIndex, CombatHitResultFlags.NormalHit, collisionData.AttackProgress, collisionData.CollisionDistanceOnWeapon, collisionData.AttackerStunPeriod, 0f, 0f, collisionData.MissileStartingBaseSpeed, collisionData.ChargeVelocity, collisionData.FallSpeed, collisionData.WeaponRotUp, collisionData.WeaponBlowDir, collisionData.CollisionGlobalPosition, collisionData.MissileVelocity, collisionData.MissileStartingPosition, collisionData.VictimAgentCurVelocity, victim.Position.ToWorldPosition().GetGroundVec3());
							collisionData2.InflictedDamage = 0;
							collisionData2.SelfInflictedDamage = 0;
							collisionData2.DefenderStunPeriod = 0f;
							collisionData2.BaseMagnitude = 0f;
							collisionData2.MovementSpeedDamageModifier = 0f;
							collisionData2.AbsorbedByArmor = 0;
							b = GenerateNewDummyMeleeBlow(victim, "Melee", null, collisionData2);
							b.WeaponRecord.WeaponFlags = masterNewFlags;
							base.OnRegisterBlow(attacker, victim, realHitEntity, b, ref collisionData2, in attackerWeapon);
							DebugMessage(text, text, debugOutputMode, debugMode);
						}
						else
						{
							base.OnRegisterBlow(attacker, victim, realHitEntity, b, ref collisionData2, in attackerWeapon);
						}
					}
					else
					{
						base.OnRegisterBlow(attacker, victim, realHitEntity, b, ref collisionData2, in attackerWeapon);
					}
				}
				else
				{
					base.OnRegisterBlow(attacker, victim, realHitEntity, b, ref collisionData2, in attackerWeapon);
				}
			}
			else
			{
				base.OnRegisterBlow(attacker, victim, realHitEntity, b, ref collisionData2, in attackerWeapon);
			}
		}
		else
		{
			base.OnRegisterBlow(attacker, victim, realHitEntity, b, ref collisionData2, in attackerWeapon);
		}
	}

	public bool AgentGuardCheck(Agent agent, string source)
	{
		bool flag = false;
		if (source == "GetAttackCollisionResults")
		{
			string text = "";
			if (ls.Anim_CheckAgentCurrentAction(agent.GetCurrentAction(1).GetName().ToString(), "AgentGuardCheck(GetAttackCollisionResults)"))
			{
				masterDeflectChanceResult = CalculateDeflectChance(calculateDeflectChance_Enabled, agent);
				if (!masterDeflectChanceResult)
				{
					text += "\n\n    [AgentGuardCheck]  - DEFLECT CHANCE FAILED (GetAttackCollisionResults)  \n\n";
					masterWasGuarding = false;
				}
				else
				{
					masterWasGuarding = true;
					masterCurrentAgentsGuardDirection = agent.GetCurrentAction(1).GetName().ToString();
					text += "\n\n    [AgentGuardCheck]  - DEFLECT CHANCE SUCCEEDED (GetAttackCollisionResults)  \n\n";
				}
			}
			else
			{
				masterWasGuarding = false;
				text += "\n\n    [AgentGuardCheck]  - Agent was NOT Doing Defend Action (GetAttackCollisionResults)  \n\n";
			}
			DebugMessage(text, text, debugOutputMode, debugMode);
		}
		else if (source == "OnMeleeHit")
		{
			masterWasGuarding = ls.Anim_CheckAgentCurrentAction(agent.GetCurrentAction(1).GetName().ToString(), "AgentGuardCheck(OnMeleeHit)");
			masterCurrentAgentsGuardDirection = agent.GetCurrentAction(1).GetName().ToString();
		}
		return masterWasGuarding;
	}

	public override void OnMissileCollisionReaction(Mission.MissileCollisionReaction collisionReaction, Agent attackerAgent, Agent attachedAgent, sbyte attachedBoneIndex)
	{
		if (attachedAgent != null && attachedAgent.IsHuman)
		{
			MissionWeapon missionWeapon = default;
			if (attachedAgent.WieldedWeapon.Item != null && IsWieldingLightsaber(attachedAgent) && !IsUsingShield(attachedAgent) && AgentGuardCheck(attachedAgent, "OnMissileCollisionReaction"))
			{
				string text = "";
				collisionReaction = Mission.MissileCollisionReaction.BounceBack;
				try
				{
					DeflectProjectile(attachedAgent, attackerAgent, masterBow, "OnMissileCollisionReaction()");
				}
				catch (Exception ex)
				{
					text += "     [OnMissileCollisionReaction] - <ERROR> FAILED TO FIRE THE DEFLECTED PROJECTILE  <ERROR>";
					text = text + "        StackTrace: " + ex.StackTrace;
					text = text + "        Error Msg:  " + ex.Message.ToString();
				}
				try
				{
					text += "\n[OnMissileCollisionReaction] - Try to set the Bone Index to -1";
					attachedBoneIndex = -1;
				}
				catch (Exception)
				{
				}
				Get_LightsaberSounds_CheckAgentActions(attachedAgent, "Deflect");
				DebugMessage(text, text, debugOutputMode, debugMode);
			}
		}
		base.OnMissileCollisionReaction(collisionReaction, attackerAgent, attachedAgent, attachedBoneIndex);
	}

	public bool AgentExistsInSaberList(Agent agent)
	{
		bool flag = false;
		try
		{
			return idleSaberSoundsAgents.ContainsKey(agent);
		}
		catch (Exception)
		{
			return false;
		}
	}

	public void SaberIdleHumHandler()
	{
		Dictionary<Agent, SoundEvent> dictionary = new Dictionary<Agent, SoundEvent>(idleSaberSoundsAgents);
		List<Agent> list = new List<Agent>();
		list = idleSaberSoundsAgents.Keys.ToList();
		foreach (KeyValuePair<Agent, SoundEvent> item in dictionary)
		{
			if (IsWieldingLightsaber(item.Key))
			{
				SoundEvent_UpdatePosition(item.Key, idleSaberSoundsAgents[item.Key]);
			}
			if (IsWieldingLightsaber(item.Key) && !item.Value.IsValid)
			{
				idleSaberSoundsAgents[item.Key] = SoundEvent.CreateEvent(SoundEvent.GetEventIdFromString(ls.saberHum), Mission.Scene);
			}
			if (IsWieldingLightsaber(item.Key) && idleSaberSoundsAgents[item.Key].IsValid && (!idleSaberSoundsAgents[item.Key].IsPlaying() || idleSaberSoundsAgents[item.Key].IsPaused()))
			{
				PlaySoundFromList(ls.saberHum, item.Key, idleSaberSoundsAgents[item.Key]);
			}
			else if (!IsWieldingLightsaber(item.Key) || !item.Value.IsPlaying())
			{
				idleSaberSoundsAgents[item.Key].Stop();
			}
		}
	}

	public override void OnAgentBuild(Agent agent, Banner banner)
	{
		base.OnAgentBuild(agent, banner);
		string dbg = "";
		Agent agent2 = agent;
		agent2.OnAgentWieldedItemChange = (Action)Delegate.Combine(agent2.OnAgentWieldedItemChange, (Action)(() =>
		{
			Get_LightsaberSounds_CheckAgentActions(agent, "Switch");
			if (IsWieldingLightsaber(agent))
			{
				if (idleSaberSoundsAgents.ContainsKey(agent))
				{
					idleSaberSoundsAgents[agent].Stop();
					idleSaberSoundsAgents[agent].Release();
					idleSaberSoundsAgents.Remove(agent);
				}
				idleSaberSoundsAgents.Add(agent, SoundEvent.CreateEvent(SoundEvent.GetEventIdFromString(ls.saberHum), Mission.Scene));
				dbg += "    [WeaponSwitch] - AgentWieldingSaber. Adding to list";
			}
			else if (idleSaberSoundsAgents.ContainsKey(agent))
			{
				idleSaberSoundsAgents[agent].Stop();
				idleSaberSoundsAgents[agent].Release();
				idleSaberSoundsAgents.Remove(agent);
				dbg += "\n  [WeaponSwitch] - removing agent from list ";
			}
			try
			{
				Agent agent3 = agent;
				if (agent3 != null && agent3.WieldedWeapon.WeaponsCount > 0)
				{
					if (agent.WieldedWeapon.Item.WeaponComponent.PrimaryWeapon.WeaponDescriptionId != null)
					{
						lastWeaponDescriptionID = agent.WieldedWeapon.Item.WeaponComponent.PrimaryWeapon.WeaponDescriptionId.ToString();
					}
					else
					{
						lastWeaponDescriptionID = "";
					}
				}
				else
				{
					lastWeaponDescriptionID = "";
				}
			}
			catch (Exception)
			{
			}
			DebugMessage(dbg, dbg, debugOutputMode, debugMode);
		}));
	}

	public override void OnMeleeHit(Agent attacker, Agent victim, bool isCanceled, AttackCollisionData collisionData)
	{
		if (victim != null && victim.IsHuman && !IsUsingShield(victim) && IsWieldingLightsaber(victim) && AgentGuardCheck(victim, "OnMeleeHit"))
		{
			Get_LightsaberSounds_CheckAgentActions(victim, "Block");
		}
		else if (attacker != null && attacker.IsHuman && IsWieldingLightsaber(attacker) && !collisionData.IsAlternativeAttack)
		{
			Get_LightsaberSounds_CheckAgentActions(attacker, "Melee");
		}
		base.OnMeleeHit(attacker, victim, isCanceled, collisionData);
	}

	public void Get_LightsaberSounds_CheckAgentActions(Agent agent, string source)
	{
		string text = "";
		if (agent == null || !agent.IsHuman)
		{
			return;
		}
		if (agent.WieldedWeapon.WeaponsCount > 0)
		{
			if (agent.WieldedWeapon.Item.WeaponComponent.PrimaryWeapon.WeaponDescriptionId == "Lightsaber" || agent.WieldedWeapon.Item.WeaponComponent.PrimaryWeapon.WeaponDescriptionId == "LightsaberBastardSword" || agent.WieldedWeapon.Item.WeaponComponent.PrimaryWeapon.WeaponDescriptionId == "LightsaberTwoHanded")
			{
				if (source == "Switch")
				{
					PlaySound(ls.saberOn, Mission, agent);
				}
				if (source == "Melee")
				{
					PlaySound(ls.RandomSaberSound(ls.saberHitList), Mission, agent);
				}
				if (source == "Swing" && !isSwinging)
				{
					isSwinging = true;
					PlaySoundWithDelay(ls.RandomSaberSound(ls.saberSwingList), Mission, agent, 1, isSwinging);
				}
				if (source == "Idle" && !isIdleSaber)
				{
					isIdleSaber = true;
					PlaySoundWithDelay(ls.saberHum, Mission, agent, 10, isIdleSaber);
				}
				if (source == "Block")
				{
					PlaySound(ls.RandomSaberSound(ls.saberHitList), Mission, agent);
				}
				if (source == "Deflect")
				{
					PlaySound(ls.RandomSaberSound(ls.saberDeflectList), Mission, agent);
				}
			}
			return;
		}
		agent.GetOldWieldedItemInfo(out var rightHandSlotIndex, out var _, out var _, out var _);
		if (source == "Switch" && agent.WieldedWeapon.WeaponsCount == 0 && rightHandSlotIndex != -1)
		{
			EquipmentIndex equipmentIndex = EquipmentIndex.None;
			equipmentIndex = (EquipmentIndex)rightHandSlotIndex;
			string text2 = "";
			try
			{
				text2 = agent.Equipment[rightHandSlotIndex].Item.WeaponComponent.PrimaryWeapon.WeaponDescriptionId;
				DebugMessage("     [SaberOffCheck] - lastWeaponDesc = " + text2, "", debugOutputMode, debugMode);
			}
			catch (Exception)
			{
				DebugMessage("     [SaberOffCheck] - lastWeaponDesc = <ERROR>", "", debugOutputMode, debugMode);
				text2 = lastWeaponDescriptionID;
			}
			switch (text2)
			{
			case "Lightsaber":
			case "LightsaberBastardSword":
			case "LightsaberTwoHanded":
				PlaySound(ls.saberOff, Mission, agent);
				text = "Agent sheathed lightsaber";
				text = text + ":  " + agent.Name + "  |  lastWeaponDescriptionID = " + lastWeaponDescriptionID;
				DebugMessage(text, text, 3, debugMode);
				break;
			}
		}
	}

	public void GetAgentAction_OnTick(Agent agent)
	{
		if (agent.GetCurrentActionType(1) == Agent.ActionCodeType.ReleaseMelee)
		{
			Get_LightsaberSounds_CheckAgentActions(agent, "Swing");
		}
		SaberIdleHumHandler();
	}

	public Blow GenerateNewDummyMeleeBlow(Agent victim, string meleeOrMissile, MissionWeapon? missileWeapon, AttackCollisionData attackCollisionData)
	{
		Blow result = new Blow(victim.Index);
		if (meleeOrMissile == "Melee" || !missileWeapon.HasValue)
		{
			result.DamageType = DamageTypes.Blunt;
			result.BoneIndex = victim.Monster.HeadLookDirectionBoneIndex;
			result.BaseMagnitude = 0f;
			result.GlobalPosition = victim.Position;
			result.GlobalPosition.z += victim.GetEyeGlobalHeight();
			result.DamagedPercentage = 0f;
			result.WeaponRecord.FillAsMeleeBlow(null, null, -1, -1);
			result.SwingDirection = victim.LookDirection;
			result.Direction = result.SwingDirection;
			result.InflictedDamage = 0;
			result.DamageCalculated = true;
			sbyte mainHandItemBoneIndex = victim.Monster.MainHandItemBoneIndex;
			result.WeaponRecord.WeaponFlags = masterNewFlags;
			result.VictimBodyPart = BoneBodyPartType.None;
			result.BoneIndex = victim.Monster.MainHandItemBoneIndex;
			AttackCollisionData attackCollisionDataForDebugPurpose = AttackCollisionData.GetAttackCollisionDataForDebugPurpose(_attackBlockedWithShield: true, _correctSideShieldBlock: true, _isAlternativeAttack: false, _isColliderAgent: true, _collidedWithShieldOnBack: false, _isMissile: true, _isMissileBlockedWithWeapon: true, _missileHasPhysics: true, _entityExists: false, _thrustTipHit: false, _missileGoneUnderWater: false, _missileGoneOutOfBorder: false, CombatCollisionResult.None, -1, 0, 2, -1, result.VictimBodyPart, mainHandItemBoneIndex, Agent.UsageDirection.AttackLeft, -1, CombatHitResultFlags.NormalHit, 0.5f, 1f, 0f, 0f, 0f, 0f, 0f, 0f, Vec3.Up, result.Direction, result.GlobalPosition, Vec3.Zero, Vec3.Zero, victim.Velocity, Vec3.Up);
			attackCollisionData = attackCollisionDataForDebugPurpose;
			if (victim.Controller == AgentControllerType.AI)
			{
				victim.AddAcceleration(new Vec3(0f, 0f, -20f));
			}
		}
		return result;
	}

	public override void OnMissionTick(float dt)
	{
		base.OnMissionTick(dt);
		if (Mission.MainAgent != null)
		{
			GetAgentAction_OnTick(Mission.MainAgent);
		}
	}

	public bool IsWieldingLightsaber(Agent agent)
	{
		bool result = false;
		try
		{
			if (agent != null && agent.IsHuman && agent != null)
			{
				_ = agent.WieldedWeapon;
				if (agent != null && agent.WieldedWeapon.WeaponsCount > 0)
				{
					result = ((agent.WieldedWeapon.Item.WeaponComponent.PrimaryWeapon.WeaponDescriptionId == "Lightsaber" || agent.WieldedWeapon.Item.WeaponComponent.PrimaryWeapon.WeaponDescriptionId == "LightsaberBastardSword" || agent.WieldedWeapon.Item.WeaponComponent.PrimaryWeapon.WeaponDescriptionId == "LightsaberTwoHanded") ? true : false);
				}
			}
		}
		catch (Exception ex)
		{
			string message = ex.Message;
			result = false;
		}
		return result;
	}

	public bool IsUsingShield(Agent agent)
	{
		bool result = false;
		if (agent != null && agent.IsHuman && agent != null && agent.WieldedOffhandWeapon.WeaponsCount > 0)
		{
			try
			{
				result = (agent.WieldedOffhandWeapon.IsShield() ? true : false);
			}
			catch (Exception)
			{
				result = false;
			}
		}
		return result;
	}

	public void AssignMasterBowAndMissile(Agent affectorAgent, MissionWeapon affectorWeapon)
	{
		MissionWeapon missionWeapon = default;
		missionWeapon = affectorWeapon;
		masterMissile = default;
		masterMissile = missionWeapon;
		originalWeaponFlags = masterMissile.Item.PrimaryWeapon.WeaponFlags;
		masterMissile.Item.PrimaryWeapon.WeaponFlags = masterNewFlags;
		masterBow = default;
		masterBow = affectorAgent.WieldedWeapon;
		DebugMessage("\n       [AssignMasterBowAndMissile] - Assigned Master Bow and Missile", "", debugOutputMode, debugMode);
	}

	public void Reset_AllMasterVariables()
	{
		masterWasGuarding = false;
		masterCurrentAgentsGuardDirection = "";
		originalWeaponFlags = WeaponFlags.Consumable;
		masterBow = default;
		masterMissile = default;
	}

	public void SoundEvent_UpdatePosition(Agent targetAgent, SoundEvent soundEvent)
	{
		soundEvent.SetPosition(targetAgent.Position);
	}

	public void PlaySoundFromList(string soundID, Agent targetAgent, SoundEvent soundEvent)
	{
		soundEvent.SetPosition(targetAgent.Position);
		soundEvent.Play();
		DelayedStop(soundEvent);
	}

	public void PlaySound(string soundID, Mission m, Agent targetAgent)
	{
		int eventIdFromString = SoundEvent.GetEventIdFromString(soundID);
		SoundEvent soundEvent = SoundEvent.CreateEvent(eventIdFromString, m.Scene);
		soundEvent.SetPosition(targetAgent.Position);
		soundEvent.Play();
		DelayedStop(soundEvent);
	}

	public void PlaySoundWithDelay(string soundID, Mission m, Agent targetAgent, int delaySeconds, bool saberState)
	{
		int eventIdFromString = SoundEvent.GetEventIdFromString(soundID);
		SoundEvent soundEvent = SoundEvent.CreateEvent(eventIdFromString, m.Scene);
		soundEvent.SetPosition(targetAgent.Position);
		soundEvent.Play();
		DelayedStop2(delaySeconds, saberState);
	}

	private async void DelayedStop(SoundEvent eventRef)
	{
		TimeSpan delay = new TimeSpan(0, 0, 10);
		await Task.Delay(delay);
		eventRef.Stop();
	}

	private async void DelayedStop2(int sec, bool saberStateTest)
	{
		TimeSpan delay = new TimeSpan(0, 0, sec);
		await Task.Delay(delay);
		saberStateTest = false;
		isSwinging = false;
	}

	private async void DelayedStop3(int mSec)
	{
		TimeSpan delay = new TimeSpan(0, 0, 0, mSec);
		await Task.Delay(delay);
	}

	public void DebugMessage(string msg, string head, int outputMode, bool debug)
	{
		if (debugMode)
		{
			switch (outputMode)
			{
			case 1:
				Debug.ShowMessageBox(msg, head, 1u);
				break;
			case 2:
				Debug.ShowMessageBox(msg, head, 1u);
				break;
			case 3:
				InformationManager.DisplayMessage(new InformationMessage(msg, StdTextColor));
				break;
			case 4:
				Debug.Print(msg);
				break;
			}
		}
	}
}
