using System;
using System.Collections.Generic;
using SeparatistCrisis.Entities;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace SeparatistCrisis.ScriptComponents;

public class ForcePushProjectile : ScriptComponentBehavior
{
	private float _creationTime;

	private List<Agent>? _hitAgents;

	public AbilityAgent? AbilityAgent { get; set; }

	public static string Name { get; } = typeof(ForcePushProjectile).Name;

	protected override void OnTick(float dt)
	{
		base.OnTick(dt);
		if (_creationTime + 0.5f < Mission.Current.CurrentTime + dt)
		{
			GameEntity.Remove(0);
			return;
		}
		MatrixFrame frame = GameEntity.GetGlobalFrame().Advance(30f * dt);
		GameEntity.SetGlobalFrame(in frame);
		float num = GameEntity.GlobalBoxMax.Distance(GameEntity.GlobalBoxMin);
		MBList<Agent> nearbyAgents = Mission.Current.GetNearbyAgents(GameEntity.GetGlobalFrame().origin.AsVec2, num, new MBList<Agent>());
		for (int i = 0; i < nearbyAgents.Count; i++)
		{
			Agent agent = nearbyAgents[i];
			if (AbilityAgent?.Agent == agent)
			{
				continue;
			}
			if (_hitAgents == null)
			{
				_hitAgents = new List<Agent>();
			}
			if (!_hitAgents.Contains(agent) && Math.Abs(GameEntity.GetGlobalFrame().origin.Z - agent.Position.Z) < num)
			{
				Blow? blow = CreateBlow(agent);
				if (blow.HasValue)
				{
					agent.RegisterBlow(blow.Value, default(AttackCollisionData));
					_hitAgents.Add(agent);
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
			value.BlowFlag |= BlowFlags.KnockDown;
			value.BaseMagnitude = 0f;
			value.InflictedDamage = 10;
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
		_hitAgents = null;
		AbilityAgent = null;
	}

	protected override void OnInit()
	{
		base.OnInit();
		SetScriptComponentToTick(GetTickRequirement());
		_creationTime = Mission.Current.CurrentTime;
		_hitAgents = new List<Agent>();
	}

	public override TickRequirement GetTickRequirement()
	{
		return TickRequirement.Tick;
	}
}
