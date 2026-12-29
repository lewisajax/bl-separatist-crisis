using System.Collections.Generic;
using System.Linq;
using SeparatistCrisis.Entities;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace SeparatistCrisis.ScriptComponents;

public class ForceLightningProjectile : ScriptComponentBehavior
{
	private float _creationTime;

	private Dictionary<Agent, float>? _hitAgents;

	public AbilityAgent? AbilityAgent { get; set; }

	public static string Name { get; } = typeof(ForceLightningProjectile).Name;

	public MBList<Agent> GetCollidedAgents(float radius)
	{
		MBList<Agent> nearbyAgents = Mission.Current.GetNearbyAgents(GameEntity.GetGlobalFrame().origin.AsVec2, radius, new MBList<Agent>());
		MBList<Agent> mBList = new MBList<Agent>();
		for (int i = 0; i < nearbyAgents.Count; i++)
		{
			Agent agent = nearbyAgents[i];
			Vec3 vec = Vec3.Abs(GameEntity.GlobalBoxMax) - Vec3.Abs(agent.Position);
			float z = GameEntity.GlobalBoxMin.z + GameEntity.GetBoundingBoxMax().z / 2f;
			if (GameEntity.CheckPointWithOrientedBoundingBox(new Vec3(agent.Position.AsVec2, z)))
			{
				mBList.Add(agent);
			}
		}
		return mBList;
	}

	protected override void OnTick(float dt)
	{
		base.OnTick(dt);
		MatrixFrame globalFrame = GameEntity.GetGlobalFrame();
		if (AbilityAgent?.Agent != null)
		{
			MatrixFrame matrixFrame = AbilityAgent.Agent.AgentVisuals.GetGlobalFrame().TransformToParent(AbilityAgent.Agent.AgentVisuals.GetSkeleton().GetBoneEntitialFrameWithIndex(AbilityAgent.Agent.Monster.MainHandItemBoneIndex));
			GameEntity.SetGlobalFrame(new MatrixFrame(AbilityAgent.Agent.LookRotation, in matrixFrame.origin));
			GameEntity.UpdateGlobalBounds();
			GameEntity.RecomputeBoundingBox();
		}
		float radius = GameEntity.GlobalBoxMax.AsVec2.Distance(GameEntity.GlobalBoxMin.AsVec2);
		MBList<Agent> collidedAgents = GetCollidedAgents(radius);
		if (_hitAgents == null)
		{
			_hitAgents = new Dictionary<Agent, float>();
		}
		float num = Mission.Current.CurrentTime + dt;
		Agent[] array = _hitAgents.Keys.ToArray();
		foreach (Agent agent in array)
		{
			if (_hitAgents[agent] < num && !collidedAgents.Contains(agent))
			{
				agent.SetActionChannel(0, in ActionIndexCache.act_none, ignorePriority: true, (AnimFlags)0uL);
				_hitAgents.Remove(agent);
			}
		}
		for (int j = 0; j < collidedAgents.Count; j++)
		{
			Agent agent2 = collidedAgents[j];
			if (AbilityAgent?.Agent == agent2 || (_hitAgents.TryGetValue(agent2, out var value) && value > num))
			{
				continue;
			}
			Blow? blow = CreateBlow(agent2);
			if (blow.HasValue)
			{
				MBActionSet actionSet = MBActionSet.GetActionSet("as_human_hideout_bandit");
				AnimationSystemData animationSystemData = agent2.Monster.FillAnimationSystemData(actionSet, agent2.Character.GetStepSize(), hasClippingPlane: false);
				agent2.SetActionSet(ref animationSystemData);
				ActionIndexCache actionIndexCache = ActionIndexCache.Create("act_scared_idle_1");
				Blow value2 = blow.Value;
				agent2.SetActionChannel(0, in actionIndexCache, ignorePriority: false, (AnimFlags)0uL);
				if (_hitAgents.ContainsKey(agent2))
				{
					_hitAgents[agent2] = Mission.Current.CurrentTime + 0.8f;
				}
				else
				{
					_hitAgents.Add(agent2, Mission.Current.CurrentTime + 0.8f);
				}
			}
		}
	}

	public Blow? CreateBlow(Agent victim)
	{
		if (AbilityAgent?.Agent != null && victim != null)
		{
			Blow value = new Blow(AbilityAgent.Agent.Index);
			value.DamageType = DamageTypes.Blunt;
			value.BlowFlag |= BlowFlags.KnockBack;
			value.BaseMagnitude = 0f;
			value.InflictedDamage = 25;
			value.DamageCalculated = true;
			value.WeaponRecord.FillAsMeleeBlow(null, null, -1, -1);
			value.GlobalPosition = victim.Position;
			value.BoneIndex = victim.Monster.PelvisBoneIndex;
			value.SwingDirection = GameEntity.GetLinearVelocity();
			value.Direction = value.SwingDirection;
			return value;
		}
		return null;
	}

	protected override void OnRemoved(int removeReason)
	{
		base.OnRemoved(removeReason);
		if (_hitAgents != null)
		{
			foreach (Agent key in _hitAgents.Keys)
			{
				key.SetActionChannel(0, in ActionIndexCache.act_none, ignorePriority: true, (AnimFlags)0uL);
			}
		}
		_hitAgents = null;
		AbilityAgent = null;
	}

	protected override void OnInit()
	{
		base.OnInit();
		SetScriptComponentToTick(GetTickRequirement());
		_creationTime = Mission.Current.CurrentTime;
		_hitAgents = new Dictionary<Agent, float>();
	}

	public override TickRequirement GetTickRequirement()
	{
		return TickRequirement.Tick;
	}
}
