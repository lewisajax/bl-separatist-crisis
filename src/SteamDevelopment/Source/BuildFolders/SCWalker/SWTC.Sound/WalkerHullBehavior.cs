using System;
using System.Collections.Generic;
using System.Globalization;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace SWTC.Sound;

public class WalkerHullBehavior : MissionBehavior
{
	private class HullDef
	{
		public string Id;

		public string[] Match;

		public float ZLow = 2.7f;

		public float ZHigh = 4.2f;

		public float Radius = 0.9f;

		public float Forward = 0.15f;

		public float DamageMult = 1f;

		public float Armor = -1f;

		public int Hits;

		public long Damage;

		public bool Lying;

		public float YBack;

		public float YFront;

		public float Z;

		public float[] XOff = new float[1];
	}

	private class Hull
	{
		public Agent Mount;

		public HullDef D;
	}

	private readonly Feature _f;

	private readonly Settings _s;

	private readonly List<HullDef> _defs = new List<HullDef>();

	private readonly List<Hull> _hulls = new List<Hull>();

	private readonly HashSet<Agent> _seen = new HashSet<Agent>();

	private readonly Dictionary<int, float> _handled = new Dictionary<int, float>();

	private readonly List<int> _purge = new List<int>();

	private bool _loaded;

	private bool _friendly;

	private bool _selfTest;

	private int _debug = 1;

	private int _detailLeft = 30;

	private int _psysId = -1;

	private int _soundId = -1;

	private float _time;

	private float _nextScan;

	private float _nextSummary = 60f;

	private float _sinkSpeed = 3f;

	private float _lookahead = 1f;

	private float _minSpeed = 20f;

	private float _defaultDamage = 30f;

	private string[] _ammoPrefixes = new string[0];

	private int _sHits;

	private int _sFriendlySkipped;

	private int _sChecked;

	private long _sDamage;

	public override MissionBehaviorType BehaviorType => MissionBehaviorType.Other;

	internal WalkerHullBehavior(Feature f, Settings s)
	{
		_f = f;
		_s = s;
	}

	private void Log(string t)
	{
		_f.Log(t);
	}

	private static string F1(float v)
	{
		return v.ToString("0.0", CultureInfo.InvariantCulture);
	}

	private static string F2(float v)
	{
		return v.ToString("0.00", CultureInfo.InvariantCulture);
	}

	private static string V(Vec3 v)
	{
		return F1(v.x) + "," + F1(v.y) + "," + F1(v.z);
	}

	private void Load()
	{
		_loaded = true;
		Settings s = _s;
		_debug = (int)s.F("debug", _debug);
		_detailLeft = (int)s.F("detail_lines", _detailLeft);
		_friendly = s.B("friendly_fire", def: false);
		_sinkSpeed = Math.Abs(s.F("sink_speed", _sinkSpeed));
		_lookahead = Math.Max(0f, s.F("lookahead_frames", _lookahead));
		_minSpeed = s.F("min_speed", _minSpeed);
		_defaultDamage = s.F("damage_default", _defaultDamage);
		string text = s.Str("missiles", "*").Trim();
		_ammoPrefixes = ((text == "*" || text.Length == 0) ? new string[0] : AtrtGunBehavior.Names(text));
		for (int i = 0; i < _ammoPrefixes.Length; i++)
		{
			_ammoPrefixes[i] = _ammoPrefixes[i].TrimEnd(new char[1] { '*' });
		}
		string text2 = s.Str("hit_particle", "psys_game_missile_metal_coll");
		try
		{
			if (!string.IsNullOrEmpty(text2) && text2 != "-")
			{
				_psysId = ParticleSystemManager.GetRuntimeIdByName(text2);
			}
		}
		catch (Exception)
		{
			_psysId = -1;
		}
		string text3 = s.Str("hit_sound", "-");
		try
		{
			if (!string.IsNullOrEmpty(text3) && text3 != "-")
			{
				_soundId = SoundEvent.GetEventIdFromString(text3);
			}
		}
		catch (Exception)
		{
			_soundId = -1;
		}
		List<string> list = new List<string>();
		string[] array = AtrtGunBehavior.Names(s.Str("hulls", ""));
		for (int j = 0; j < array.Length; j++)
		{
			string text4 = array[j].Trim();
			if (text4.Length != 0)
			{
				string text5 = text4 + ".";
				HullDef hullDef = new HullDef();
				hullDef.Id = text4;
				hullDef.Match = AtrtGunBehavior.Names(s.Str(text5 + "match", ""));
				if (hullDef.Match.Length == 0)
				{
					Log("WARN hull '" + text4 + "': no " + text5 + "match line - ignored");
					continue;
				}
				hullDef.ZLow = s.F(text5 + "z_low", hullDef.ZLow);
				hullDef.ZHigh = Math.Max(hullDef.ZLow, s.F(text5 + "z_high", hullDef.ZHigh));
				hullDef.Radius = Math.Max(0.05f, s.F(text5 + "radius", hullDef.Radius));
				hullDef.Forward = s.F(text5 + "forward", hullDef.Forward);
				hullDef.DamageMult = s.F(text5 + "damage_mult", hullDef.DamageMult);
				HoverHullLoad(s, text5, hullDef);
				string text6 = s.Str(text5 + "armor", "auto").Trim().ToLowerInvariant();
				hullDef.Armor = ((text6 != "auto" && float.TryParse(text6, NumberStyles.Float, CultureInfo.InvariantCulture, out var result)) ? result : (-1f));
				_defs.Add(hullDef);
				list.Add(text4 + " (match " + string.Join("|", hullDef.Match) + ", capsule z " + F1(hullDef.ZLow) + "-" + F1(hullDef.ZHigh) + " m r " + F2(hullDef.Radius) + " m, forward " + F2(hullDef.Forward) + ", damage x" + F2(hullDef.DamageMult) + ", armour " + ((hullDef.Armor < 0f) ? "the mount's" : F1(hullDef.Armor)) + ")");
			}
		}
		bool flag = SegCapsule(new Vec3(-5f, 0f, 3f), new Vec3(5f, 0f, 3f), new Vec3(0f, 0f, 2f), new Vec3(0f, 0f, 4f), 1f, out var t, out var at);
		bool flag2 = SegCapsule(new Vec3(-5f, 1.5f, 3f), new Vec3(5f, 1.5f, 3f), new Vec3(0f, 0f, 2f), new Vec3(0f, 0f, 4f), 1f, out t, out at);
		_selfTest = flag && !flag2;
		Log("walker hull loaded: " + _defs.Count + " hull type(s): " + string.Join("; ", list.ToArray()) + " | missiles " + ((_ammoPrefixes.Length == 0) ? "all" : string.Join("|", _ammoPrefixes)) + " | friendly fire " + (_friendly ? "counts" : "passes through") + " | after a hit the missile is hidden and slowed to " + F1(_sinkSpeed) + " m/s | hit particle " + _psysId + " sound " + _soundId + " | geometry self-test " + (_selfTest ? "ok" : "FAILED - feature off") + ((s.Bad.Count > 0) ? (" | UNREADABLE LINES: " + string.Join(" / ", s.Bad.ToArray())) : ""));
		if (!_selfTest)
		{
			_f.SwitchOff("hull geometry self-test failed");
		}
	}

	public override void OnMissionTick(float dt)
	{
		if (_f.Off)
		{
			return;
		}
		try
		{
			if (!_loaded)
			{
				Load();
			}
			if (_defs.Count != 0 && !_f.Off)
			{
				_time += dt;
				if (_time >= _nextScan)
				{
					_nextScan = _time + 0.5f;
					Scan();
				}
				if (_hulls.Count > 0)
				{
					Check(dt);
				}
				if (_time >= _nextSummary)
				{
					_nextSummary = _time + 60f;
					Summary("t=" + (int)_time + "s");
				}
			}
		}
		catch (Exception e)
		{
			_f.Fail("WalkerHullBehavior.OnMissionTick", e);
		}
	}

	public override void OnEndMissionInternal()
	{
		try
		{
			if (_loaded && _defs.Count > 0)
			{
				Summary("mission end");
			}
		}
		catch (Exception)
		{
		}
	}

	private void Summary(string when)
	{
		Log("summary (" + when + "): hulls now " + _hulls.Count + ", hull hits " + _sHits + " (damage " + _sDamage + "), friendly missiles let through " + _sFriendlySkipped + ", missile checks " + _sChecked);
	}

	private void Scan()
	{
		Mission mission = Mission;
		if (mission == null)
		{
			return;
		}
		for (int num = _hulls.Count - 1; num >= 0; num--)
		{
			if (_hulls[num].Mount == null || !_hulls[num].Mount.IsActive())
			{
				_hulls.RemoveAt(num);
			}
		}
		foreach (Agent agent in mission.Agents)
		{
			if (agent == null || !agent.IsMount || !agent.IsActive() || _seen.Contains(agent))
			{
				continue;
			}
			_seen.Add(agent);
			string text = null;
			string text2 = null;
			try
			{
				if (agent.Monster != null)
				{
					text = agent.Monster.StringId;
				}
			}
			catch (Exception)
			{
			}
			try
			{
				ItemObject itemObject = null;
				if (agent.SpawnEquipment != null)
				{
					itemObject = agent.SpawnEquipment[EquipmentIndex.ArmorItemEndSlot].Item;
				}
				if (itemObject == null && agent.RiderAgent != null && agent.RiderAgent.SpawnEquipment != null)
				{
					itemObject = agent.RiderAgent.SpawnEquipment[EquipmentIndex.ArmorItemEndSlot].Item;
				}
				if (itemObject != null)
				{
					text2 = itemObject.StringId;
				}
			}
			catch (Exception)
			{
			}
			for (int i = 0; i < _defs.Count; i++)
			{
				bool flag = false;
				for (int j = 0; j < _defs[i].Match.Length; j++)
				{
					if (flag)
					{
						break;
					}
					string value = _defs[i].Match[j];
					flag = (text != null && text.StartsWith(value, StringComparison.OrdinalIgnoreCase)) || (text2?.StartsWith(value, StringComparison.OrdinalIgnoreCase) ?? false);
				}
				if (flag)
				{
					Hull hull = new Hull();
					hull.Mount = agent;
					hull.D = _defs[i];
					_hulls.Add(hull);
					if (_detailLeft > 0)
					{
						_detailLeft--;
						Log("hull '" + hull.D.Id + "' on mount agent " + agent.Index + " (" + ((text2 != null) ? text2 : text) + ") at " + V(agent.Position));
					}
					break;
				}
			}
		}
		_purge.Clear();
		foreach (KeyValuePair<int, float> item in _handled)
		{
			if (_time - item.Value > 20f)
			{
				_purge.Add(item.Key);
			}
		}
		for (int k = 0; k < _purge.Count; k++)
		{
			_handled.Remove(_purge[k]);
		}
	}

	private void Check(float dt)
	{
		MBReadOnlyList<Mission.Missile> missilesList = Mission.MissilesList;
		if (missilesList == null || missilesList.Count == 0)
		{
			return;
		}
		for (int i = 0; i < missilesList.Count; i++)
		{
			Mission.Missile missile = missilesList[i];
			if (missile == null || _handled.ContainsKey(missile.Index))
			{
				continue;
			}
			MissionWeapon weapon = missile.Weapon;
			if (weapon.IsEmpty || weapon.Item == null)
			{
				continue;
			}
			if (_ammoPrefixes.Length != 0)
			{
				bool flag = false;
				string stringId = weapon.Item.StringId;
				for (int j = 0; j < _ammoPrefixes.Length; j++)
				{
					if (flag)
					{
						break;
					}
					flag = stringId.StartsWith(_ammoPrefixes[j], StringComparison.OrdinalIgnoreCase);
				}
				if (!flag)
				{
					continue;
				}
			}
			Vec3 position = missile.GetPosition();
			Vec3 velocity = missile.GetVelocity();
			float length = velocity.Length;
			if (length < _minSpeed)
			{
				continue;
			}
			Vec3 vec = position;
			Vec3 to = position + velocity * (dt * _lookahead);
			try
			{
				Vec3 oldPosition = missile.GetOldPosition();
				if (oldPosition.DistanceSquared(position) < 400f)
				{
					vec = oldPosition;
				}
			}
			catch (Exception)
			{
			}
			Agent shooterAgent = missile.ShooterAgent;
			for (int k = 0; k < _hulls.Count; k++)
			{
				Hull hull = _hulls[k];
				Agent mount = hull.Mount;
				if (!mount.IsActive())
				{
					continue;
				}
				Vec3 position2 = mount.Position;
				float num = AtstHooks.SizeOf(mount);
				float num2 = HullReach(hull.D) * num + length * dt * (1f + _lookahead) + 2f;
				if (position2.DistanceSquared(position) > num2 * num2)
				{
					continue;
				}
				_sChecked++;
				if (shooterAgent != null && (shooterAgent == mount || shooterAgent == mount.RiderAgent))
				{
					continue;
				}
				Vec3 fwd = mount.Frame.rotation.f;
				fwd.z = 0f;
				if (fwd.LengthSquared > 1E-05f)
				{
					fwd.Normalize();
				}
				else
				{
					fwd = Vec3.Zero;
				}
				if (HullCross(hull.D, mount, position2, fwd, num, vec, to, out var _, out var at))
				{
					if (!_friendly && shooterAgent != null && shooterAgent.IsActive() && Friendly(shooterAgent, mount))
					{
						_handled[missile.Index] = _time;
						_sFriendlySkipped++;
					}
					else
					{
						_handled[missile.Index] = _time;
						HullHit(hull, missile, shooterAgent, at, velocity, length);
					}
					break;
				}
			}
		}
	}

	private static bool Friendly(Agent shooter, Agent mount)
	{
		try
		{
			Agent riderAgent = mount.RiderAgent;
			Team team = ((riderAgent != null) ? riderAgent.Team : mount.Team);
			Team team2 = shooter.Team;
			if (team == null || team2 == null)
			{
				return false;
			}
			return !team2.IsEnemyOf(team);
		}
		catch (Exception)
		{
			return false;
		}
	}

	private void HullHit(Hull hu, Mission.Missile m, Agent shooter, Vec3 at, Vec3 vel, float speed)
	{
		Agent mount = hu.Mount;
		float num = 0f;
		float num2 = 0f;
		string text = "ammo";
		WeaponComponentData primaryWeapon = m.Weapon.Item.PrimaryWeapon;
		if (primaryWeapon != null)
		{
			num = Math.Max(primaryWeapon.MissileDamage, primaryWeapon.ThrustDamage);
			num2 = primaryWeapon.MissileSpeed;
		}
		try
		{
			if (shooter != null && shooter.IsActive())
			{
				EquipmentIndex primaryWieldedItemIndex = shooter.GetPrimaryWieldedItemIndex();
				if (primaryWieldedItemIndex != EquipmentIndex.None)
				{
					MissionWeapon missionWeapon = shooter.Equipment[primaryWieldedItemIndex];
					WeaponComponentData weaponComponentData = (missionWeapon.IsEmpty ? null : missionWeapon.CurrentUsageItem);
					if (weaponComponentData != null && weaponComponentData.IsRangedWeapon && !weaponComponentData.IsConsumable && Carries(shooter, m.Weapon.Item))
					{
						num += (float)missionWeapon.GetModifiedThrustDamageForCurrentUsage();
						num2 = missionWeapon.GetModifiedMissileSpeedForCurrentUsage();
						text = "ammo + " + missionWeapon.Item.StringId;
					}
				}
			}
		}
		catch (Exception)
		{
		}
		if (num <= 0f)
		{
			num = _defaultDamage;
			text = "default";
		}
		float num3 = ((num2 > 1f) ? Math.Max(0.3f, Math.Min(1.2f, speed / num2)) : 1f);
		float num4 = num * num3 * num3 * hu.D.DamageMult;
		float num5 = hu.D.Armor;
		if (num5 < 0f)
		{
			num5 = 0f;
			try
			{
				num5 = mount.GetBaseArmorEffectivenessForBodyPart(BoneBodyPartType.Chest);
			}
			catch (Exception)
			{
			}
		}
		float num6 = num4;
		try
		{
			num6 = MissionGameModels.Current.StrikeMagnitudeModel.ComputeRawDamage(DamageTypes.Pierce, num4, num5, 1f);
		}
		catch (Exception)
		{
		}
		int num7 = Math.Max(1, (int)Math.Round(num6 * AtstHooks.ArmourMult(mount, m.Weapon.Item, shooter)));
		Vec3 vec = vel;
		vec.Normalize();
		Blow blow = new Blow(shooter?.Index ?? (-1));
		blow.DamageCalculated = true;
		blow.BaseMagnitude = num4;
		blow.InflictedDamage = num7;
		blow.DamageType = DamageTypes.Pierce;
		blow.BoneIndex = 0;
		blow.VictimBodyPart = BoneBodyPartType.Chest;
		blow.BlowFlag = BlowFlags.None;
		blow.Direction = vec;
		blow.SwingDirection = vec;
		blow.GlobalPosition = at;
		blow.WeaponRecord.FillAsMeleeBlow(null, null, -1, 0);
		AttackCollisionData collisionData = AttackCollisionData.GetAttackCollisionDataForDebugPurpose(_attackBlockedWithShield: false, _correctSideShieldBlock: false, _isAlternativeAttack: false, _isColliderAgent: true, _collidedWithShieldOnBack: false, _isMissile: false, _isMissileBlockedWithWeapon: false, _missileHasPhysics: false, _entityExists: false, _thrustTipHit: false, _missileGoneUnderWater: false, _missileGoneOutOfBorder: false, CombatCollisionResult.StrikeAgent, -1, 0, 1, blow.BoneIndex, BoneBodyPartType.Chest, -1, Agent.UsageDirection.AttackLeft, -1, CombatHitResultFlags.NormalHit, 0.5f, 0.6f, 0f, 0f, 0f, 0f, 0f, 0f, Vec3.Up, blow.Direction, blow.GlobalPosition, Vec3.Zero, Vec3.Zero, mount.Velocity, Vec3.Up);
		float health = mount.Health;
		mount.RegisterBlow(blow, in collisionData);
		_sHits++;
		_sDamage += num7;
		hu.D.Hits++;
		hu.D.Damage += num7;
		try
		{
			m.Entity?.SetVisibilityExcludeParents(visible: false);
		}
		catch (Exception)
		{
		}
		m.SetVelocity(new Vec3(0f, 0f, 0f - _sinkSpeed));
		if (_psysId >= 0)
		{
			try
			{
				MatrixFrame identity = MatrixFrame.Identity;
				identity.origin = at;
				identity.rotation.f = -vec;
				identity.rotation.u = Vec3.Up;
				identity.rotation.Orthonormalize();
				Mission.Scene.CreateBurstParticle(_psysId, identity);
			}
			catch (Exception)
			{
				_psysId = -1;
			}
		}
		if (_soundId >= 0)
		{
			Mission.MakeSound(_soundId, at, soundCanBePredicted: false, isReliable: true, shooter?.Index ?? (-1), mount.Index);
		}
		if (_debug >= 1 && _detailLeft > 0)
		{
			_detailLeft--;
			Log("HULL HIT '" + hu.D.Id + "' mount " + mount.Index + " by " + ((shooter != null) ? (shooter.Name + "#" + shooter.Index) : "?") + " missile " + m.Index + " (" + m.Weapon.Item.StringId + ") at " + V(at) + " height " + F1(at.z - mount.Position.z) + " m | raw " + F1(num) + " (" + text + ") speed x" + F2(num3) + " armour " + F1(num5) + " -> damage " + num7 + AtstHooks.ArmourNote() + " | health " + F1(health) + " -> " + F1(mount.Health));
		}
	}

	private static bool Carries(Agent a, ItemObject ammo)
	{
		for (int i = 0; i < 4; i++)
		{
			MissionWeapon missionWeapon = a.Equipment[(EquipmentIndex)i];
			if (!missionWeapon.IsEmpty && missionWeapon.Item != null)
			{
				if (missionWeapon.Item == ammo)
				{
					return true;
				}
				if (!missionWeapon.AmmoWeapon.IsEmpty && missionWeapon.AmmoWeapon.Item == ammo)
				{
					return true;
				}
			}
		}
		return false;
	}

	internal static bool SegCapsule(Vec3 p0, Vec3 p1, Vec3 a, Vec3 b, float r, out float t, out Vec3 at)
	{
		Vec3 vec = p1 - p0;
		Vec3 vec2 = b - a;
		Vec3 v = p0 - a;
		float num = Vec3.DotProduct(vec, vec);
		float num2 = Vec3.DotProduct(vec2, vec2);
		float num3 = Vec3.DotProduct(vec2, v);
		float num4;
		float num5;
		if (num <= 1E-08f && num2 <= 1E-08f)
		{
			num4 = 0f;
			num5 = 0f;
		}
		else if (num <= 1E-08f)
		{
			num4 = 0f;
			num5 = Clamp01(num3 / num2);
		}
		else
		{
			float num6 = Vec3.DotProduct(vec, v);
			if (num2 <= 1E-08f)
			{
				num5 = 0f;
				num4 = Clamp01((0f - num6) / num);
			}
			else
			{
				float num7 = Vec3.DotProduct(vec, vec2);
				float num8 = num * num2 - num7 * num7;
				num4 = ((num8 > 1E-08f) ? Clamp01((num7 * num3 - num6 * num2) / num8) : 0f);
				num5 = (num7 * num4 + num3) / num2;
				if (num5 < 0f)
				{
					num5 = 0f;
					num4 = Clamp01((0f - num6) / num);
				}
				else if (num5 > 1f)
				{
					num5 = 1f;
					num4 = Clamp01((num7 - num6) / num);
				}
			}
		}
		Vec3 vec3 = p0 + vec * num4;
		Vec3 v2 = a + vec2 * num5;
		t = num4;
		at = vec3;
		float num9 = vec3.DistanceSquared(v2);
		if (num9 > r * r)
		{
			return false;
		}
		float num10 = (float)Math.Sqrt(num);
		if (num10 > 0.0001f)
		{
			t = Math.Max(0f, num4 - (float)Math.Sqrt(r * r - num9) / num10);
			at = p0 + vec * t;
		}
		return true;
	}

	private static float Clamp01(float x)
	{
		if (!(x < 0f))
		{
			if (!(x > 1f))
			{
				return x;
			}
			return 1f;
		}
		return 0f;
	}

	private void HoverHullLoad(Settings s, string k, HullDef d)
	{
		d.Lying = s.B(k + "lying", def: false);
		if (!d.Lying)
		{
			return;
		}
		d.YBack = s.F(k + "y_back", -2f);
		d.YFront = Math.Max(d.YBack, s.F(k + "y_front", 2f));
		d.Z = s.F(k + "z", 1.5f);
		List<float> list = new List<float>();
		string[] array = AtrtGunBehavior.Names(s.Str(k + "x_offsets", "0"));
		for (int i = 0; i < array.Length; i++)
		{
			if (float.TryParse(array[i].Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out var result))
			{
				list.Add(result);
			}
		}
		if (list.Count == 0)
		{
			list.Add(0f);
		}
		d.XOff = list.ToArray();
		string text = "";
		for (int j = 0; j < d.XOff.Length; j++)
		{
			text = text + ((j > 0) ? ", " : "") + F2(d.XOff[j]);
		}
		Log("hover_tank_v1 hull '" + d.Id + "': LYING capsule(s) along the mount's forward from y " + F2(d.YBack) + " to " + F2(d.YFront) + " m at height " + F2(d.Z) + " m, radius " + F2(d.Radius) + " m, sideways offsets " + text + " m (covers about " + F2(d.YFront - d.YBack + 2f * d.Radius) + " m long, " + F2(2f * d.Radius + (d.XOff[d.XOff.Length - 1] - d.XOff[0])) + " m wide, " + F2(Math.Max(0f, d.Z - d.Radius)) + ".." + F2(d.Z + d.Radius) + " m high)");
	}

	private static float HullReach(HullDef d)
	{
		if (!d.Lying)
		{
			return d.ZHigh + d.Radius;
		}
		float num = 0f;
		for (int i = 0; i < d.XOff.Length; i++)
		{
			num = Math.Max(num, Math.Abs(d.XOff[i]));
		}
		float num2 = Math.Max(Math.Abs(d.YBack), Math.Abs(d.YFront));
		return (float)Math.Sqrt(num * num + num2 * num2 + d.Z * d.Z) + d.Radius;
	}

	private static bool HullCross(HullDef d, Agent mount, Vec3 feet, Vec3 fwd, float hs, Vec3 from, Vec3 to, out float t, out Vec3 at)
	{
		if (!d.Lying)
		{
			Vec3 a = feet + fwd * (d.Forward * hs) + new Vec3(0f, 0f, d.ZLow * hs);
			Vec3 b = feet + fwd * (d.Forward * hs) + new Vec3(0f, 0f, d.ZHigh * hs);
			return SegCapsule(from, to, a, b, d.Radius * hs, out t, out at);
		}
		Vec3 vec = fwd;
		if (vec.LengthSquared < 1E-06f)
		{
			vec = new Vec3(0f, 1f);
		}
		Vec3 vec2 = Vec3.CrossProduct(vec, Vec3.Up);
		if (vec2.LengthSquared > 1E-06f)
		{
			vec2.Normalize();
		}
		Vec3 vec3 = new Vec3(0f, 0f, d.Z * hs);
		float num = 2f;
		Vec3 vec4 = Vec3.Zero;
		bool flag = false;
		for (int i = 0; i < d.XOff.Length; i++)
		{
			Vec3 vec5 = feet + vec3 + vec2 * (d.XOff[i] * hs);
			if (SegCapsule(from, to, vec5 + vec * (d.YBack * hs), vec5 + vec * (d.YFront * hs), d.Radius * hs, out var t2, out var at2) && t2 < num)
			{
				num = t2;
				vec4 = at2;
				flag = true;
			}
		}
		t = (flag ? num : 0f);
		at = vec4;
		return flag;
	}
}
