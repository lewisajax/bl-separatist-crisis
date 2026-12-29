using System;
using System.Collections.Generic;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace SCJediGuard;

public sealed class Guard : MissionLogic
{
	private sealed class Watch
	{
		public Agent a;

		public float start;

		public float end;

		public float next;

		public bool raised;
	}

	private readonly List<Watch> jedi = new List<Watch>();

	private int logs;

	private bool failed;

	public override void OnAgentBuild(Agent a, Banner b)
	{
		if (a == null || !a.IsHuman || a.Character == null)
		{
			return;
		}
		string stringId = a.Character.StringId;
		if (stringId != "sc_jedi_padawan" && stringId != "sc_jedi_knight" && stringId != "sc_jedi_guardian" && stringId != "sc_jedi_consular" && stringId != "sc_jedi_sentinel" && stringId != "sc_jedi_master")
		{
			return;
		}
		foreach (Watch item in jedi)
		{
			if (item.a == a)
			{
				return;
			}
		}
		jedi.Add(new Watch
		{
			a = a
		});
	}

	private void Drop(Agent a)
	{
		for (int num = jedi.Count - 1; num >= 0; num--)
		{
			if (jedi[num].a == a)
			{
				jedi.RemoveAt(num);
			}
		}
	}

	public override void OnAgentRemoved(Agent a, Agent killer, AgentState state, KillingBlow blow)
	{
		Drop(a);
	}

	public override void OnAgentDeleted(Agent a)
	{
		Drop(a);
	}

	public override void OnClearScene()
	{
		jedi.Clear();
		base.OnClearScene();
	}

	private static bool Saber(Agent a)
	{
		if (!a.IsActive() || !a.IsAIControlled || a.IsUsingGameObject)
		{
			return false;
		}
		return a.WieldedWeapon.Item?.StringId.StartsWith("sc_force_saber_", StringComparison.Ordinal) ?? false;
	}

	public static float Incoming(Vec3 delta, Vec3 speed, Vec3 look, Vec3 moving)
	{
		float lengthSquared = delta.LengthSquared;
		if (lengthSquared < 1f || lengthSquared > 90000f || speed.LengthSquared < 100f)
		{
			return -1f;
		}
		float num = 0f - Vec3.DotProduct(delta, look);
		if (num <= 0f || num * num < 0.41318f * lengthSquared)
		{
			return -1f;
		}
		Vec3 vec = speed - moving;
		float num2 = Vec3.DotProduct(delta, vec) / Math.Max(1f, vec.LengthSquared);
		if (num2 <= 0f || num2 > 1.6f)
		{
			return -1f;
		}
		Vec3 vec2 = delta - vec * num2;
		vec2.z += 4.9f * num2 * num2;
		return (vec2.x * vec2.x + vec2.y * vec2.y <= 1.44f && (Math.Abs(vec2.z) < 1.8f || Math.Abs(vec2.z - 4.9f * num2 * num2) < 1.8f)) ? num2 : (-1f);
	}

	public override void OnAgentShootMissile(Agent shooter, EquipmentIndex slot, Vec3 pos, Vec3 vel, Mat3 orientation, bool rigid, int index)
	{
		if (failed || jedi.Count == 0 || shooter == null || slot < EquipmentIndex.WeaponItemBeginSlot || slot >= EquipmentIndex.ExtraWeaponSlot)
		{
			return;
		}
		try
		{
			MissionWeapon missionWeapon = shooter.Equipment[slot];
			if (missionWeapon.Item == null)
			{
				return;
			}
			ItemObject item = missionWeapon.AmmoWeapon.Item;
			if (item == null || (!item.StringId.StartsWith("blaster_bolt_", StringComparison.Ordinal) && !(item.StringId == "swsc_test_red_bolts") && !(item.StringId == "swsc_test_blue_bolts")))
			{
				return;
			}
			float currentTime = Mission.CurrentTime;
			foreach (Watch item2 in jedi)
			{
				Agent a = item2.a;
				if (item2.next > currentTime || !a.IsActive() || !a.IsEnemyOf(shooter) || !Saber(a))
				{
					continue;
				}
				Vec3 delta = a.Position - pos;
				delta.z += 1.2f;
				float num = Incoming(delta, vel, a.LookDirection, a.Velocity);
				if (num < 0f)
				{
					continue;
				}
				float num2 = currentTime + Math.Max(0f, num - 0.24f);
				if (!(item2.end > currentTime) || !(item2.start <= num2))
				{
					item2.start = num2;
					item2.end = currentTime + num + 0.13f;
					item2.raised = false;
					if (num2 <= currentTime)
					{
						Raise(item2, currentTime);
					}
				}
			}
		}
		catch (Exception e)
		{
			Fail(e);
		}
	}

	private void Fail(Exception e)
	{
		failed = true;
		Debug.Print("[SC Jedi Guard] " + e.Message);
	}

	private void Raise(Watch w, float now)
	{
		Agent a = w.a;
		Agent.MovementControlFlag movementFlags = a.MovementFlags;
		if ((movementFlags & Agent.MovementControlFlag.AttackMask) != 0)
		{
			return;
		}
		if (!w.raised)
		{
			bool flag = a.SetActionChannel(1, ActionIndexCache.Create((a.WieldedWeapon.CurrentUsageItem.WeaponClass == WeaponClass.TwoHandedSword) ? "act_defend_up_2h_active" : "act_defend_up_1h_active"), ignorePriority: false, (AnimFlags)0uL);
			w.raised = true;
			w.next = w.end + 0.12f;
			if (logs++ < 6)
			{
				Debug.Print("[SC Jedi Guard] " + a.Character.StringId + " raise=" + flag);
			}
		}
		if ((movementFlags & Agent.MovementControlFlag.DefendMask) == 0)
		{
			a.MovementFlags = movementFlags | Agent.MovementControlFlag.DefendUp;
		}
	}

	public override void OnMissionTick(float dt)
	{
		if (failed || jedi.Count == 0 || dt <= 0f)
		{
			return;
		}
		try
		{
			float currentTime = Mission.CurrentTime;
			foreach (Watch item in jedi)
			{
				if (item.end > currentTime && item.start <= currentTime && Saber(item.a))
				{
					Raise(item, currentTime);
				}
			}
		}
		catch (Exception e)
		{
			Fail(e);
		}
	}
}
