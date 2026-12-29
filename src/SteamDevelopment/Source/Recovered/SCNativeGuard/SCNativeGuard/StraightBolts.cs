using System;
using System.Collections.Generic;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace SCNativeGuard;

public sealed class StraightBolts : MissionLogic
{
	private struct Flight
	{
		public Vec3 direction;

		public float speed;
	}

	private readonly Dictionary<int, Flight> flights = new Dictionary<int, Flight>();

	private readonly HashSet<int> retired = new HashSet<int>();

	private bool reported;

	private static bool IsBolt(Mission.Missile m)
	{
		string text = m?.Weapon.Item?.StringId;
		if (m != null && m.ShooterAgent?.IsMainAgent == true && text != null)
		{
			if (!text.StartsWith("blaster_bolt_", StringComparison.Ordinal) && !(text == "swsc_test_blue_bolts"))
			{
				return text == "dka_bolt";
			}
			return true;
		}
		return false;
	}

	public override void OnAgentShootMissile(Agent a, EquipmentIndex w, Vec3 pos, Vec3 v, Mat3 o, bool rb, int forced)
	{
		MBReadOnlyList<Mission.Missile> missilesList = Mission.MissilesList;
		if (missilesList.Count != 0 && v.IsValid && !(v.LengthSquared < 100f))
		{
			Mission.Missile missile = missilesList[missilesList.Count - 1];
			if (missile?.ShooterAgent == a && IsBolt(missile))
			{
				retired.Remove(missile.Index);
				flights[missile.Index] = new Flight
				{
					direction = v.NormalizedCopy(),
					speed = v.Length
				};
			}
		}
	}

	public override void OnMissionTick(float dt)
	{
		if (dt <= 0f || dt > 0.25f || Mission.Mode == MissionMode.Deployment)
		{
			return;
		}
		MBReadOnlyList<Mission.Missile> missilesList = Mission.MissilesList;
		for (int i = 0; i < missilesList.Count; i++)
		{
			Mission.Missile missile = missilesList[i];
			if (!IsBolt(missile) || retired.Contains(missile.Index))
			{
				continue;
			}
			Vec3 velocity = missile.GetVelocity();
			if (!velocity.IsValid || velocity.LengthSquared < 100f)
			{
				flights.Remove(missile.Index);
				retired.Add(missile.Index);
				continue;
			}
			float length = velocity.Length;
			if (!flights.TryGetValue(missile.Index, out var value))
			{
				flights[missile.Index] = new Flight
				{
					direction = velocity.NormalizedCopy(),
					speed = length
				};
			}
			else if (length < value.speed * 0.25f || Vec3.DotProduct(velocity.NormalizedCopy(), value.direction) < 0.985f)
			{
				flights.Remove(missile.Index);
				retired.Add(missile.Index);
			}
			else if (Vec3.DotProduct(velocity.NormalizedCopy(), value.direction) < 0.9999999f)
			{
				missile.SetVelocity(value.direction * length);
				if (!reported)
				{
					reported = true;
					Debug.Print("[SC Native Guard] Player laser trajectory correction active, ammo=" + missile.Weapon.Item.StringId);
				}
			}
		}
	}

	public override void OnMissileRemoved(int index)
	{
		flights.Remove(index);
		retired.Remove(index);
	}
}
