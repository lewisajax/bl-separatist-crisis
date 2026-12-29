using System;
using System.Collections.Generic;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace SCSiegeDefence;

internal sealed class DroidGroundStains : MissionLogic
{
	private const uint Black = 4278190080u;

	private const int MaxPending = 96;

	private const int MaxPerTick = 4;

	private readonly object _lock = new object();

	private readonly Queue<Vec3> _pending = new Queue<Vec3>();

	private readonly Material[] _materials = new Material[12];

	private readonly Random _random = new Random();

	private volatile bool _ended;

	private bool _materialLookupAttempted;

	public override void OnAgentHit(Agent affectedAgent, Agent affectorAgent, in MissionWeapon affectorWeapon, in Blow blow, in AttackCollisionData attackCollisionData)
	{
		if (_ended || !BannerlordConfig.ShowBlood || blow.InflictedDamage <= 0 || attackCollisionData.AttackBlockedWithShield || !DroidBloodEffects.IsDroid(affectedAgent))
		{
			return;
		}
		Vec3 globalPosition = blow.GlobalPosition;
		if (!Finite(globalPosition))
		{
			return;
		}
		lock (_lock)
		{
			if (_pending.Count < 96)
			{
				_pending.Enqueue(globalPosition);
			}
		}
	}

	public override void OnMissionTick(float dt)
	{
		if (_ended || !BannerlordConfig.ShowBlood)
		{
			ClearPending();
			return;
		}
		lock (_lock)
		{
			if (_pending.Count == 0)
			{
				return;
			}
		}
		if (Mission == null || Mission.Scene == null)
		{
			return;
		}
		if (!DroidBloodEffects.TryGetParticles())
		{
			ClearPending();
			return;
		}
		if (!Mission.Scene.HasDecalRenderer())
		{
			ClearPending();
			return;
		}
		try
		{
			if (!_materialLookupAttempted)
			{
				_materialLookupAttempted = true;
				for (int i = 0; i < _materials.Length; i++)
				{
					_materials[i] = Material.GetFromResource("blood_terrain_decal_" + i);
				}
			}
			for (int j = 0; j < 4; j++)
			{
				Vec3 hit;
				lock (_lock)
				{
					if (_pending.Count == 0)
					{
						break;
					}
					hit = _pending.Dequeue();
				}
				PlaceStain(hit);
			}
		}
		catch (Exception)
		{
			_ended = true;
			ClearPending();
		}
	}

	private void PlaceStain(Vec3 hit)
	{
		Scene scene = Mission.Scene;
		Vec3 sourcePoint = hit + new Vec3(0f, 0f, 0.05f);
		Vec3 targetPoint = hit - new Vec3(0f, 0f, 2.75f);
		if (!scene.RayCastForClosestEntityOrTerrain(sourcePoint, targetPoint, out float collisionDistance, out Vec3 closestPoint, 0.01f, BodyFlags.CommonFocusRayCastExcludeFlags) || !Finite(closestPoint) || collisionDistance < 0.02f || collisionDistance > 2.8f)
		{
			return;
		}
		Material material = _materials[_random.Next(_materials.Length)];
		if (!(material == null))
		{
			Decal decal = Decal.CreateDecal("sc_droid_ground_stain");
			if (!(decal == null) && decal.IsValid)
			{
				MatrixFrame identity = MatrixFrame.Identity;
				identity.origin = closestPoint + new Vec3(0f, 0f, 0.025f);
				identity.Rotate((float)(_random.NextDouble() * Math.PI * 2.0), in Vec3.Up);
				float num = 0.2f + (float)_random.NextDouble() * 0.4f;
				identity.Scale(new Vec3(num, num, 0.15f));
				decal.SetMaterial(material);
				decal.SetFactor1Linear(4278190080u);
				decal.SetAlpha(1f);
				decal.Frame = identity;
				scene.AddDecalInstance(decal, "blood_set", deletable: true);
			}
		}
	}

	internal static bool Finite(Vec3 v)
	{
		if (!float.IsNaN(v.x) && !float.IsInfinity(v.x) && !float.IsNaN(v.y) && !float.IsInfinity(v.y) && !float.IsNaN(v.z))
		{
			return !float.IsInfinity(v.z);
		}
		return false;
	}

	private void ClearPending()
	{
		lock (_lock)
		{
			_pending.Clear();
		}
	}

	protected override void OnEndMission()
	{
		_ended = true;
		ClearPending();
		base.OnEndMission();
	}

	public override void OnRemoveBehavior()
	{
		_ended = true;
		ClearPending();
		base.OnRemoveBehavior();
	}
}
