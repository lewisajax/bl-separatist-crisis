using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using HarmonyLib;
using SandBox.Tournaments.MissionLogics;
using SeparatistCrisis.Behaviors;
using SeparatistCrisis.Missions;
using SeparatistCrisis.ObjectTypes;
using SeparatistCrisis.ViewModels;
using SeparatistCrisis.Views;
using SeparatistCrisis.Views.Placeholders;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.View.MissionViews;

namespace SeparatistCrisis.Force;

public static class ForceRuntime
{
	private sealed class MissionState
	{
		internal readonly float[] Ready = new float[3];

		internal int LastSelected = -2;

		internal int TestIndex = -1;

		internal int LastWheelSlot = -2;

		internal List<int> Available;

		internal bool Error;
	}

	private static readonly ConditionalWeakTable<AbilitiesLogic, MissionState> States = new ConditionalWeakTable<AbilitiesLogic, MissionState>();

	private static readonly PropertyInfo CharacterProperty = AccessTools.Property(typeof(AbilityHero), "Character");

	private static readonly PropertyInfo AbilitiesProperty = AccessTools.Property(typeof(AbilityHero), "Abilities");

	private static readonly FieldInfo WheelVMField = AccessTools.Field(typeof(MissionGauntletMainAgentAbilityEquipView), "_dataSource");

	private static bool InCampaign => Campaign.Current != null;

	public static void AttachMissionBehaviors(string missionName, Mission mission, ref IEnumerable<MissionBehavior> __result)
	{
		if ((missionName != null && missionName.StartsWith("Tournament")) || TournamentForceDisabled(mission) || GameNetwork.IsMultiplayer || mission == null || __result == null)
		{
			return;
		}
		List<MissionBehavior> list = (__result as List<MissionBehavior>) ?? __result.ToList();
		if (mission.GetMissionBehavior<AgentHumanAILogic>() == null && !list.Any((MissionBehavior b) => b is AgentHumanAILogic) && (string.IsNullOrEmpty(missionName) || (missionName.IndexOf("Battle", StringComparison.OrdinalIgnoreCase) < 0 && missionName.IndexOf("Siege", StringComparison.OrdinalIgnoreCase) < 0 && missionName.IndexOf("Hideout", StringComparison.OrdinalIgnoreCase) < 0 && missionName.IndexOf("Alley", StringComparison.OrdinalIgnoreCase) < 0 && missionName.IndexOf("Ambush", StringComparison.OrdinalIgnoreCase) < 0 && missionName.IndexOf("LordsHall", StringComparison.OrdinalIgnoreCase) < 0)))
		{
			return;
		}
		bool flag = false;
		if (mission.GetMissionBehavior<AbilitiesLogic>() == null && !list.Any((MissionBehavior b) => b is AbilitiesLogic))
		{
			list.Add(new AbilitiesLogic());
			flag = true;
		}
		if (mission.GetMissionBehavior<AbilityControllerLeaveLogic>() == null && !list.Any((MissionBehavior b) => b is AbilityControllerLeaveLogic))
		{
			list.Add(new AbilityControllerLeaveLogic());
			flag = true;
		}
		if (mission.GetMissionBehavior<MissionGauntletMainAgentAbilityEquipView>() == null && !list.Any((MissionBehavior b) => b is MissionGauntletMainAgentAbilityEquipView || b is MissionMainAgentAbilityEquipView))
		{
			MissionView val = SCViewCreator.CreateMissionAbilityEquipView(mission);
			if (val != null)
			{
				list.Add((MissionBehavior)(object)val);
				flag = true;
			}
		}
		if (flag)
		{
			__result = list;
			Debug.Print("[SC Force v2.1] Attached Force powers and HUD to mission: " + (missionName ?? "<null>"));
		}
	}

	public static bool CoreGameEnd(Game game)
	{
		if (game != null && game.GameType is Campaign)
		{
			return true;
		}
		Debug.Print("[SC Force v2] Skipped campaign-only Core teardown for non-campaign game.");
		return false;
	}

	private static MainAgentAbilityEquipVM WheelVM(MissionGauntletMainAgentAbilityEquipView view)
	{
		if (view != null)
		{
			return WheelVMField.GetValue(view) as MainAgentAbilityEquipVM;
		}
		return null;
	}

	public static bool WheelSelect(MissionGauntletMainAgentAbilityEquipView __instance, int __0)
	{
		MainAgentAbilityEquipVM mainAgentAbilityEquipVM = WheelVM(__instance);
		if (mainAgentAbilityEquipVM != null && __0 >= -1 && __0 < (((List<Ability>)(mainAgentAbilityEquipVM.AbilityHero?.Abilities))?.Count).GetValueOrDefault())
		{
			mainAgentAbilityEquipVM.WieldedIndex = __0;
			mainAgentAbilityEquipVM.OnAbilityEquippedAtIndex(__0);
		}
		return false;
	}

	internal static bool GetHud(Mission m, out int selected, out int remaining)
	{
		selected = -1;
		remaining = 0;
		if (m == null || m.Mode != MissionMode.Battle || !Live(m, m.MainAgent))
		{
			return false;
		}
		AbilitiesLogic missionBehavior = m.GetMissionBehavior<AbilitiesLogic>();
		if (missionBehavior == null || !States.TryGetValue(missionBehavior, out var value) || value.Error || value.Available == null || value.Available.Count == 0 || (InCampaign && !PlayerCharacter(m.MainAgent.Character)))
		{
			return false;
		}
		selected = value.LastSelected;
		if (selected >= 0 && selected < Powers.Id.Length)
		{
			remaining = Math.Max(0, (int)Math.Ceiling(value.Ready[selected] - m.CurrentTime));
		}
		return true;
	}

	private static bool PlayerCharacter(BasicCharacterObject character)
	{
		if (Hero.MainHero != null)
		{
			return character == Hero.MainHero.CharacterObject;
		}
		return false;
	}

	private static List<int> Available()
	{
		List<int> list = new List<int>(3);
		for (int i = 0; i < Powers.Id.Length; i++)
		{
			if (InCampaign)
			{
				ForceStudy current = ForceStudy.Current;
				if (current == null || !current.Knows(i))
				{
					continue;
				}
			}
			if (Ability.Find(Powers.Id[i]) != null)
			{
				list.Add(i);
			}
		}
		return list;
	}

	public static void SupplyWheel(BasicCharacterObject __0, ref AbilityHero __result)
	{
		if (TournamentForceDisabled(Mission.Current))
		{
			__result = null;
		}
		else
		{
			if (__0 == null)
			{
				return;
			}
			bool flag;
			if (!InCampaign)
			{
				if (Agent.Main == null)
				{
					return;
				}
				flag = Agent.Main.Character != __0;
			}
			else
			{
				flag = !PlayerCharacter(__0);
			}
			if (flag)
			{
				return;
			}
			MBReadOnlyList<Ability> mBReadOnlyList = new MBReadOnlyList<Ability>();
			foreach (int item in Available())
			{
				((List<Ability>)mBReadOnlyList).Add(Ability.Find(Powers.Id[item]));
			}
			if (((List<Ability>)mBReadOnlyList).Count == 0)
			{
				__result = null;
				return;
			}
			AbilityHero abilityHero = new AbilityHero();
			CharacterProperty.SetValue(abilityHero, __0);
			AbilitiesProperty.SetValue(abilityHero, mBReadOnlyList);
			__result = abilityHero;
		}
	}

	private static bool Live(Mission m, Agent a)
	{
		if (TournamentForceDisabled(m))
		{
			return false;
		}
		if (m != null && Mission.Current == m && !m.MissionEnded && !m.IsMissionEnding && !m.MissionIsEnding && a != null && a.Index >= 0 && m.FindAgentWithIndex(a.Index) == a && a.IsHuman && a.IsActive() && a.Health >= 1f)
		{
			return !a.IsFadingOut();
		}
		return false;
	}

	public static bool Tick(AbilitiesLogic __instance, float dt)
	{
		Mission mission = __instance.Mission;
		if (GameNetwork.IsMultiplayer)
		{
			return true;
		}
		if (mission == null || mission != Mission.Current || mission.Mode != MissionMode.Battle || !Live(mission, mission.MainAgent))
		{
			return false;
		}
		MissionState value = States.GetValue(__instance, (AbilitiesLogic _) => new MissionState());
		if (value.Error)
		{
			return false;
		}
		try
		{
			Agent mainAgent = mission.MainAgent;
			if (InCampaign && !PlayerCharacter(mainAgent.Character))
			{
				return false;
			}
			IInputContext inputManager = mission.InputManager;
			if (inputManager == null)
			{
				return false;
			}
			List<int> list = value.Available ?? (value.Available = Available());
			if (list.Count == 0)
			{
				return false;
			}
			MissionGauntletMainAgentAbilityEquipView missionBehavior = mission.GetMissionBehavior<MissionGauntletMainAgentAbilityEquipView>();
			MainAgentAbilityEquipVM mainAgentAbilityEquipVM = WheelVM(missionBehavior);
			int num = missionBehavior?.WieldedIndex ?? (-1);
			if (value.LastWheelSlot == -2 && num < 0 && mainAgentAbilityEquipVM != null)
			{
				List<Ability> list2 = mainAgentAbilityEquipVM.AbilityHero?.Abilities;
				if (list2 != null && list2.Count > 0)
				{
					int num2 = (mainAgentAbilityEquipVM.WieldedIndex = 0);
					num = num2;
					mainAgentAbilityEquipVM.OnAbilityEquippedAtIndex(0);
				}
			}
			if (num != value.LastWheelSlot)
			{
				value.LastWheelSlot = num;
				value.TestIndex = -1;
			}
			if (!InCampaign && inputManager.IsKeyDown(InputKey.LeftControl) && inputManager.IsKeyDown(InputKey.LeftShift) && inputManager.IsKeyPressed(InputKey.J))
			{
				value.TestIndex = (value.TestIndex + 1) % list.Count;
			}
			ref int lastSelected = ref value.LastSelected;
			int num4;
			if (value.TestIndex < 0)
			{
				num4 = ((num >= 0 && num < list.Count) ? list[num] : (-1));
			}
			else
			{
				num4 = list[value.TestIndex];
			}
			int num5 = (lastSelected = num4);
			if ((mainAgentAbilityEquipVM != null && mainAgentAbilityEquipVM.IsActive) || !inputManager.IsKeyPressed(InputKey.B) || num5 < 0)
			{
				return false;
			}
			float currentTime = mission.CurrentTime;
			if (currentTime < value.Ready[num5])
			{
				return false;
			}
			Hero hero = (InCampaign ? Hero.MainHero : null);
			float num6 = Math.Max(2f, Powers.Cooldown[num5] - ForcePerks.Recovery(hero));
			value.Ready[num5] = currentTime + num6;
			int num7 = Cast(mission, mainAgent, num5, ForcePerks.DamageMultiplier(hero));
			if (hero != null && num7 > 0)
			{
				hero.AddSkillXp(DefaultSkills.Bow, 15f + 5f * (float)num7);
			}
		}
		catch (Exception ex)
		{
			value.Error = true;
			Debug.Print("[SC Force v1] Disabled Force for this battle after error: " + ex);
			Powers.Say("Force powers disabled for this battle: see game log.");
		}
		return false;
	}

	private static int Cast(Mission m, Agent caster, int power, float multiplier)
	{
		if (TournamentForceDisabled(m))
		{
			return 0;
		}
		Mission m2 = m;
		bool flag = power == 0;
		bool flag2 = power == 1;
		float num = (flag ? 15f : 8f);
		Vec3 start = caster.GetChestGlobalPosition();
		Vec3 lookDirection = caster.LookDirection;
		if (lookDirection.Normalize() < 0.001f)
		{
			return 0;
		}
		if (!flag2)
		{
			int runtimeIdByName = ParticleSystemManager.GetRuntimeIdByName(flag ? "psys_sc_force_push_a" : "psys_sc_force_lightning_a");
			if (runtimeIdByName >= 0)
			{
				m2.Scene.CreateBurstParticle(runtimeIdByName, new MatrixFrame(caster.LookRotation, start + lookDirection * 0.45f));
			}
		}
		Agent[] array = (from a in (from a in m2.GetNearbyAgents(start.AsVec2, num, new MBList<Agent>())
				where a != caster && Live(m2, a) && a.Team != null && caster.Team != null && caster.IsEnemyOf(a)
				select a).Distinct()
			orderby a.Position.DistanceSquared(start)
			select a).ToArray();
		int num2 = 0;
		float collisionDistance = 0f;
		Agent[] array2 = array;
		foreach (Agent agent in array2)
		{
			if (!Live(m2, caster))
			{
				break;
			}
			if (!Live(m2, agent) || !caster.IsEnemyOf(agent))
			{
				continue;
			}
			Vec3 chestGlobalPosition = agent.GetChestGlobalPosition();
			Vec3 vec = chestGlobalPosition - start;
			float num4 = vec.Normalize();
			if (!(num4 < 0.01f) && !(num4 > num))
			{
				float num5 = Vec3.DotProduct(lookDirection, vec);
				if (!(num5 < (flag ? 0.86f : 0.6f)) && (flag || !(num4 * num4 * (1f - num5 * num5) > 1f)) && (!m2.Scene.RayCastForClosestEntityOrTerrainFixedPhysics(start, chestGlobalPosition, out collisionDistance) || !(collisionDistance < num4 - 0.1f)) && Apply(caster, agent, chestGlobalPosition, vec, flag, flag2, (int)Math.Round((float)Powers.Damage[power] * multiplier, MidpointRounding.AwayFromZero)) && ++num2 >= (flag2 ? 1 : (flag ? 8 : 4)))
				{
					break;
				}
			}
		}
		Debug.Print("[SC Force v1] " + Powers.Name[power] + " targets=" + num2);
		return num2;
	}

	private static bool Apply(Agent caster, Agent target, Vec3 end, Vec3 dir, bool push, bool choke, int damage)
	{
		sbyte pelvisBoneIndex = target.Monster.PelvisBoneIndex;
		if (pelvisBoneIndex < 0 || caster.Monster.MainHandItemBoneIndex < 0)
		{
			return false;
		}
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
		blow.InflictedDamage = damage;
		blow.DamageCalculated = true;
		Blow blow2 = blow;
		blow2.WeaponRecord.FillAsMeleeBlow(null, null, -1, -1);
		AttackCollisionData collisionData = AttackCollisionData.GetAttackCollisionDataForDebugPurpose(_attackBlockedWithShield: false, _correctSideShieldBlock: false, _isAlternativeAttack: false, _isColliderAgent: true, _collidedWithShieldOnBack: false, _isMissile: false, _isMissileBlockedWithWeapon: false, _missileHasPhysics: false, _entityExists: false, _thrustTipHit: false, _missileGoneUnderWater: false, _missileGoneOutOfBorder: false, CombatCollisionResult.StrikeAgent, -1, (int)blow2.StrikeType, (int)blow2.DamageType, pelvisBoneIndex, blow2.VictimBodyPart, caster.Monster.MainHandItemBoneIndex, Agent.UsageDirection.AttackUp, -1, CombatHitResultFlags.NormalHit, 1f, 0f, 0f, choke ? 0.85f : 0.25f, 0f, 0f, 0f, 0f, Vec3.Up, dir, end, Vec3.Zero, Vec3.Zero, target.Velocity, Vec3.Up);
		bool isHuman = caster.IsHuman;
		bool isMine = caster.IsMine;
		bool isHuman2 = target.IsHuman;
		bool isMine2 = target.IsMine;
		bool isVictimAgentDead = target.Health - (float)damage < 1f;
		CombatLogData logData = new CombatLogData(isVictimAgentSameAsAttackerAgent: false, isHuman, isMine, doesAttackerAgentHaveRiderAgent: false, isAttackerAgentRiderAgentMine: false, isAttackerAgentMount: false, isHuman2, isMine2, isVictimAgentDead, doesVictimAgentHaveRiderAgent: false, isVictimAgentRiderAgentIsMine: false, isVictimAgentMount: false, null, isVictimRiderAgentSameAsAttackerAgent: false, crushedThrough: false, chamber: false, (float)Math.Sqrt(caster.Position.DistanceSquared(target.Position)));
		logData.SetVictimAgent(target);
		logData.InflictedDamage = damage;
		logData.BodyPartHit = blow2.VictimBodyPart;
		logData.DamageType = blow2.DamageType;
		target.RegisterBlow(blow2, in collisionData);
		CombatLogManager.GenerateCombatLog(logData);
		return true;
	}

	private static bool TournamentForceDisabled(Mission mission)
	{
		if (mission == null)
		{
			return false;
		}
		return mission.GetMissionBehavior<TournamentBehavior>() != null;
	}
}
