using System.Collections.Generic;
using System.Linq;
using SeparatistCrisis.Entities;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace SeparatistCrisis.ScriptComponents;

public class ForceChokeProjectile : ScriptComponentBehavior
{
	private float _creationTime;

	private Dictionary<Agent, float>? _hitAgents;

	private Dictionary<Agent, GameEntity>? _platforms;

	private Dictionary<GameEntity, float>? _platformHeights;

	public AbilityAgent? AbilityAgent { get; set; }

	public static string Name { get; } = typeof(ForceChokeProjectile).Name;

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
			if (!(_hitAgents[agent] < num) || collidedAgents.Contains(agent))
			{
				continue;
			}
			agent.SetActionChannel(0, in ActionIndexCache.act_none, ignorePriority: true, (AnimFlags)0uL);
			_hitAgents.Remove(agent);
			if (_platforms != null && _platforms.TryGetValue(agent, out GameEntity value))
			{
				_platforms.Remove(agent);
				if (value != null)
				{
					_platformHeights?.Remove(value);
					value.Remove(0);
				}
			}
		}
		for (int j = 0; j < collidedAgents.Count; j++)
		{
			Agent agent2 = collidedAgents[j];
			if (AbilityAgent?.Agent == agent2)
			{
				continue;
			}
			if (_platforms != null && _platforms.ContainsKey(agent2))
			{
				if (_platformHeights != null)
				{
					GameEntity gameEntity = _platforms[agent2];
					if (_platformHeights[gameEntity] + dt < 1f)
					{
						_platformHeights[gameEntity] += dt;
						gameEntity.SetGlobalFrame(gameEntity.GetGlobalFrame().Elevate(dt));
					}
					else
					{
						_platformHeights[gameEntity] -= dt;
						gameEntity.SetGlobalFrame(gameEntity.GetGlobalFrame().Elevate(0f - dt));
					}
				}
			}
			else
			{
				GameEntity gameEntity2 = CreatePlatform(agent2);
				_platforms?.Add(agent2, gameEntity2);
				_platformHeights?.Add(gameEntity2, 0f);
			}
			if ((!_hitAgents.TryGetValue(agent2, out var value2) || !(value2 > num)) && CreateBlow(agent2).HasValue)
			{
				MBActionSet actionSet = MBActionSet.GetActionSet("as_human_hideout_bandit");
				AnimationSystemData animationSystemData = agent2.Monster.FillAnimationSystemData(actionSet, agent2.Character.GetStepSize(), hasClippingPlane: false);
				agent2.SetActionSet(ref animationSystemData);
				agent2.SetActionChannel(0, ActionIndexCache.Create("act_scared_idle_1"), ignorePriority: false, (AnimFlags)0uL);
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
			value.InflictedDamage = 2;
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

	private GameEntity CreatePlatform(Agent agent)
	{
		Mesh mesh = MeshBuilder.CreateUnitMesh();
		MatrixFrame localFrame = mesh.GetLocalFrame() * new MatrixFrame(Mat3.Identity, new Vec3(-0.5f, 0.5f));
		mesh.SetLocalFrame(localFrame);
		mesh.SetMaterial(Material.GetFromResource("editor_gizmo"));
		GameEntity gameEntity = TaleWorlds.Engine.GameEntity.CreateEmptyDynamic(Mission.Current.Scene);
		PhysicsShape fromResource = PhysicsShape.GetFromResource("bo_editor_cube");
		gameEntity.SetBodyShape(fromResource);
		gameEntity.AddPhysics(1f, gameEntity.CenterOfMass, gameEntity.GetBodyShape(), Vec3.Zero, Vec3.Zero, PhysicsMaterial.GetFromName("boulder_stone"), isStatic: true, 1);
		gameEntity.AddMesh(mesh);
		gameEntity.UpdateGlobalBounds();
		gameEntity.SetPhysicsState(isEnabled: true, setChildren: true);
		gameEntity.SetGlobalFrame(new MatrixFrame(Mat3.Identity, new Vec3(agent.Position.AsVec2, agent.AgentVisuals.GetEntity().GlobalBoxMin.Z)));
		return gameEntity;
	}

	protected override void OnRemoved(int removeReason)
	{
		base.OnRemoved(removeReason);
		if (_hitAgents != null)
		{
			foreach (Agent key in _hitAgents.Keys)
			{
				key.SetActionChannel(0, in ActionIndexCache.act_none, ignorePriority: true, (AnimFlags)0uL);
				if (_platforms != null && _platforms.TryGetValue(key, out GameEntity value))
				{
					_platforms.Remove(key);
					if (value != null)
					{
						_platformHeights?.Remove(value);
						value.Remove(0);
					}
				}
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
		_platforms = new Dictionary<Agent, GameEntity>();
		_platformHeights = new Dictionary<GameEntity, float>();
	}

	public override TickRequirement GetTickRequirement()
	{
		return TickRequirement.Tick;
	}
}
