using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Reflection;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TaleWorlds.ObjectSystem;

namespace SWTC.Sound;

public class ExplosiveBehavior : MissionBehavior
{
	private class ExplosiveDef
	{
		public string Id;

		public float Radius = 4f;

		public float Damage = 120f;

		public float MinDamage = 10f;

		public float Falloff = 1f;

		public float KnockdownRadius = 2.5f;

		public float KnockbackRadius = 4f;

		public bool Friendly = true;

		public bool Self = true;

		public bool LineOfSight = true;

		public bool DirectVictim;

		public List<string> Particles = new List<string>();

		public List<int> Sounds = new List<int>();

		public List<string> SoundNames = new List<string>();

		public float ShakeRadius = 25f;

		public bool Water;
	}

	private class CarrierDef
	{
		public string TroopId;

		public string AmmoId;

		public ItemObject Ammo;

		public int Rockets = 3;

		public float Cooldown = 8f;

		public float FirstDelay = 3f;

		public float Chance = 0.35f;

		public float MinRange = 12f;

		public float MaxRange = 70f;

		public float Speed = 45f;

		public float Spread = 1.5f;

		public float AimHeight = 0.4f;

		public float AllyClear = 4f;

		public bool Player;

		public int LaunchSound = -1;

		public string LaunchSoundName;
	}

	private class Tracked
	{
		public ExplosiveDef Def;

		public Agent Shooter;

		public float Time;
	}

	private class CarrierState
	{
		public int Left;

		public float Next;
	}

	private readonly Dictionary<string, ExplosiveDef> _explosives = new Dictionary<string, ExplosiveDef>();

	private readonly Dictionary<string, CarrierDef> _carriers = new Dictionary<string, CarrierDef>();

	private readonly Dictionary<int, Tracked> _tracked = new Dictionary<int, Tracked>();

	private readonly Dictionary<int, CarrierState> _state = new Dictionary<int, CarrierState>();

	private readonly MBList<Agent> _agents = new MBList<Agent>();

	private readonly List<int> _purge = new List<int>();

	private bool _loaded;

	private bool _debug = true;

	private int _logLines;

	private float _time;

	private string _module;

	private FieldInfo _shakeField;

	private bool _shakeLooked;

	public override MissionBehaviorType BehaviorType => MissionBehaviorType.Other;

	private static float F(string v, float d)
	{
		if (!float.TryParse(v, NumberStyles.Float, CultureInfo.InvariantCulture, out var result))
		{
			return d;
		}
		return result;
	}

	private static bool B(string v)
	{
		if (!(v == "1") && !string.Equals(v, "true", StringComparison.OrdinalIgnoreCase))
		{
			return string.Equals(v, "yes", StringComparison.OrdinalIgnoreCase);
		}
		return true;
	}

	private void Log(string text)
	{
		if (!_debug || _logLines > 600 || _module == null)
		{
			return;
		}
		_logLines++;
		try
		{
			SwtcLog.Append(System.IO.Path.Combine(_module, "sw_explosives.log"), DateTime.Now.ToString("HH:mm:ss") + " " + text + "\r\n");
		}
		catch (Exception)
		{
		}
	}

	private int SoundId(string name)
	{
		int eventIdFromString = SoundEvent.GetEventIdFromString(name);
		if (eventIdFromString < 0)
		{
			Log("WARN sound event not found: " + name);
		}
		return eventIdFromString;
	}

	private void Load()
	{
		_loaded = true;
		try
		{
			string location = Assembly.GetExecutingAssembly().Location;
			_module = System.IO.Path.GetFullPath(System.IO.Path.Combine(System.IO.Path.GetDirectoryName(location), "..", ".."));
			string text = System.IO.Path.Combine(_module, "ModuleData", "sw_explosives.txt");
			if (!File.Exists(text))
			{
				Log("no ModuleData/sw_explosives.txt - explosives off");
				return;
			}
			string[] array = File.ReadAllLines(text);
			for (int i = 0; i < array.Length; i++)
			{
				string text2 = array[i].Trim();
				int num = text2.IndexOf('#');
				if (num >= 0)
				{
					text2 = text2.Substring(0, num).Trim();
				}
				if (text2.Length == 0)
				{
					continue;
				}
				string[] array2 = text2.Split(new char[2] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
				if (array2[0] == "debug" && array2.Length > 1)
				{
					_debug = B(array2[1]);
				}
				else
				{
					if (array2.Length < 2)
					{
						continue;
					}
					Dictionary<string, string> dictionary = new Dictionary<string, string>();
					for (int j = 2; j < array2.Length; j++)
					{
						int num2 = array2[j].IndexOf('=');
						if (num2 > 0)
						{
							dictionary[array2[j].Substring(0, num2).ToLowerInvariant()] = array2[j].Substring(num2 + 1);
						}
					}
					if (array2[0] == "explosive")
					{
						ParseExplosive(array2[1], dictionary);
					}
					else if (array2[0] == "carrier")
					{
						ParseCarrier(array2[1], dictionary);
					}
					else
					{
						Log("WARN unknown line: " + text2);
					}
				}
			}
			Log("loaded " + _explosives.Count + " explosive(s), " + _carriers.Count + " carrier(s) from " + text);
		}
		catch (Exception ex)
		{
			Log("ERROR loading settings: " + ex.Message);
		}
	}

	private void ParseExplosive(string id, Dictionary<string, string> kv)
	{
		ExplosiveDef explosiveDef = new ExplosiveDef();
		explosiveDef.Id = id;
		if (kv.TryGetValue("radius", out var value))
		{
			explosiveDef.Radius = F(value, explosiveDef.Radius);
		}
		if (kv.TryGetValue("damage", out value))
		{
			explosiveDef.Damage = F(value, explosiveDef.Damage);
		}
		if (kv.TryGetValue("min_damage", out value))
		{
			explosiveDef.MinDamage = F(value, explosiveDef.MinDamage);
		}
		if (kv.TryGetValue("falloff", out value))
		{
			explosiveDef.Falloff = F(value, explosiveDef.Falloff);
		}
		if (kv.TryGetValue("knockdown_radius", out value))
		{
			explosiveDef.KnockdownRadius = F(value, explosiveDef.KnockdownRadius);
		}
		if (kv.TryGetValue("knockback_radius", out value))
		{
			explosiveDef.KnockbackRadius = F(value, explosiveDef.KnockbackRadius);
		}
		if (kv.TryGetValue("friendly", out value))
		{
			explosiveDef.Friendly = B(value);
		}
		if (kv.TryGetValue("self", out value))
		{
			explosiveDef.Self = B(value);
		}
		if (kv.TryGetValue("los", out value))
		{
			explosiveDef.LineOfSight = B(value);
		}
		if (kv.TryGetValue("direct_victim", out value))
		{
			explosiveDef.DirectVictim = B(value);
		}
		if (kv.TryGetValue("shake", out value))
		{
			explosiveDef.ShakeRadius = F(value, explosiveDef.ShakeRadius);
		}
		if (kv.TryGetValue("water", out value))
		{
			explosiveDef.Water = B(value);
		}
		if (kv.TryGetValue("particles", out value))
		{
			string[] array = value.Split(new char[1] { ',' });
			foreach (string text in array)
			{
				if (text.Trim().Length > 0)
				{
					explosiveDef.Particles.Add(text.Trim());
				}
			}
		}
		if (kv.TryGetValue("sound", out value))
		{
			string[] array = value.Split(new char[1] { ',' });
			foreach (string text2 in array)
			{
				if (text2.Trim().Length != 0)
				{
					int num = SoundId(text2.Trim());
					if (num >= 0)
					{
						explosiveDef.Sounds.Add(num);
						explosiveDef.SoundNames.Add(text2.Trim());
					}
				}
			}
		}
		if (MBObjectManager.Instance.GetObject<ItemObject>(id) == null)
		{
			Log("WARN explosive item not in the game's items: " + id);
		}
		_explosives[id] = explosiveDef;
		Log("explosive " + id + " radius=" + explosiveDef.Radius + " damage=" + explosiveDef.Damage + ".." + explosiveDef.MinDamage + " knockdown<=" + explosiveDef.KnockdownRadius + " particles=" + string.Join(",", explosiveDef.Particles.ToArray()) + " sounds=" + string.Join(",", explosiveDef.SoundNames.ToArray()));
	}

	private void ParseCarrier(string troop, Dictionary<string, string> kv)
	{
		CarrierDef carrierDef = new CarrierDef();
		carrierDef.TroopId = troop;
		if (!kv.TryGetValue("ammo", out carrierDef.AmmoId))
		{
			Log("WARN carrier " + troop + " has no ammo=");
			return;
		}
		carrierDef.Ammo = MBObjectManager.Instance.GetObject<ItemObject>(carrierDef.AmmoId);
		if (carrierDef.Ammo == null || carrierDef.Ammo.PrimaryWeapon == null)
		{
			Log("ERROR carrier " + troop + ": ammo item " + carrierDef.AmmoId + " not found or not a weapon");
			return;
		}
		if (!_explosives.ContainsKey(carrierDef.AmmoId))
		{
			Log("WARN carrier " + troop + ": ammo " + carrierDef.AmmoId + " has no explosive line above it (rockets will not explode)");
		}
		if (kv.TryGetValue("rockets", out var value))
		{
			carrierDef.Rockets = (int)F(value, carrierDef.Rockets);
		}
		if (kv.TryGetValue("cooldown", out value))
		{
			carrierDef.Cooldown = F(value, carrierDef.Cooldown);
		}
		if (kv.TryGetValue("first_delay", out value))
		{
			carrierDef.FirstDelay = F(value, carrierDef.FirstDelay);
		}
		if (kv.TryGetValue("chance", out value))
		{
			carrierDef.Chance = F(value, carrierDef.Chance);
		}
		if (kv.TryGetValue("min_range", out value))
		{
			carrierDef.MinRange = F(value, carrierDef.MinRange);
		}
		if (kv.TryGetValue("max_range", out value))
		{
			carrierDef.MaxRange = F(value, carrierDef.MaxRange);
		}
		if (kv.TryGetValue("speed", out value))
		{
			carrierDef.Speed = F(value, carrierDef.Speed);
		}
		if (kv.TryGetValue("spread", out value))
		{
			carrierDef.Spread = F(value, carrierDef.Spread);
		}
		if (kv.TryGetValue("aim_height", out value))
		{
			carrierDef.AimHeight = F(value, carrierDef.AimHeight);
		}
		if (kv.TryGetValue("ally_clear", out value))
		{
			carrierDef.AllyClear = F(value, carrierDef.AllyClear);
		}
		if (kv.TryGetValue("player", out value))
		{
			carrierDef.Player = B(value);
		}
		if (kv.TryGetValue("launch_sound", out value))
		{
			carrierDef.LaunchSoundName = value;
			carrierDef.LaunchSound = SoundId(value);
		}
		_carriers[troop] = carrierDef;
		Log("carrier " + troop + " ammo=" + carrierDef.AmmoId + " rockets=" + carrierDef.Rockets + " cooldown=" + carrierDef.Cooldown + " range=" + carrierDef.MinRange + ".." + carrierDef.MaxRange + " speed=" + carrierDef.Speed + " launch_sound=" + carrierDef.LaunchSoundName);
	}

	public override void OnAgentShootMissile(Agent shooterAgent, EquipmentIndex weaponIndex, Vec3 position, Vec3 velocity, Mat3 orientation, bool hasRigidBody, int forcedMissileIndex)
	{
		try
		{
			if (!_loaded)
			{
				Load();
			}
			if (shooterAgent == null)
			{
				return;
			}
			if (_explosives.Count > 0)
			{
				MBReadOnlyList<Mission.Missile> missilesList = Mission.MissilesList;
				if (missilesList != null && missilesList.Count > 0)
				{
					Mission.Missile missile = missilesList[missilesList.Count - 1];
					if (missile != null && missile.ShooterAgent == shooterAgent && !missile.Weapon.IsEmpty && missile.Weapon.Item != null && _explosives.TryGetValue(missile.Weapon.Item.StringId, out var value) && (value.Id != "sc_b2_rocket_charge" || (shooterAgent.Character != null && shooterAgent.Character.Race == TaleWorlds.Core.FaceGen.GetRaceOrDefault("b2_droid") && !shooterAgent.Equipment[weaponIndex].IsEmpty && shooterAgent.Equipment[weaponIndex].Item.StringId == "sc_b2_wrist_rocket_launcher")))
					{
						Track(missile.Index, value, shooterAgent);
						Log("shot " + value.Id + " by " + shooterAgent.Name + " missile " + missile.Index);
					}
				}
			}
			if (_carriers.Count > 0)
			{
				TryCarrierRocket(shooterAgent, position, velocity);
			}
		}
		catch (Exception ex)
		{
			Log("ERROR OnAgentShootMissile: " + ex.Message);
		}
	}

	public override void OnMissileHit(Agent attacker, Agent victim, bool isCanceled, AttackCollisionData collisionData)
	{
		try
		{
			if (_tracked.Count == 0)
			{
				return;
			}
			int affectorWeaponSlotOrMissileIndex = collisionData.AffectorWeaponSlotOrMissileIndex;
			if (!_tracked.TryGetValue(affectorWeaponSlotOrMissileIndex, out var value))
			{
				return;
			}
			_tracked.Remove(affectorWeaponSlotOrMissileIndex);
			if (isCanceled)
			{
				return;
			}
			if (collisionData.MissileGoneOutOfBorder)
			{
				Log("missile " + affectorWeaponSlotOrMissileIndex + " left the map - no blast");
				return;
			}
			if (collisionData.MissileGoneUnderWater && !value.Def.Water)
			{
				Log("missile " + affectorWeaponSlotOrMissileIndex + " went under water - no blast");
				return;
			}
			Vec3 incoming = collisionData.MissileVelocity;
			if (incoming.LengthSquared > 0.0001f)
			{
				incoming.Normalize();
			}
			else
			{
				incoming = new Vec3(0f, 0f, -1f);
			}
			if (!collisionData.IsMissile)
			{
				Log("note: missile " + affectorWeaponSlotOrMissileIndex + " hit reported with IsMissile=false");
			}
			Explode(value.Def, collisionData.CollisionGlobalPosition, incoming, value.Shooter ?? attacker, victim, isCanceled);
		}
		catch (Exception ex)
		{
			Log("ERROR OnMissileHit: " + ex.Message);
		}
	}

	public override void OnMissionTick(float dt)
	{
		_time += dt;
		if (!_loaded)
		{
			try
			{
				Load();
			}
			catch (Exception)
			{
			}
		}
		if (_tracked.Count == 0)
		{
			return;
		}
		_purge.Clear();
		foreach (KeyValuePair<int, Tracked> item in _tracked)
		{
			if (_time - item.Value.Time > 30f)
			{
				_purge.Add(item.Key);
			}
		}
		for (int i = 0; i < _purge.Count; i++)
		{
			_tracked.Remove(_purge[i]);
		}
	}

	private void Track(int index, ExplosiveDef d, Agent shooter)
	{
		Tracked tracked = new Tracked();
		tracked.Def = d;
		tracked.Shooter = shooter;
		tracked.Time = _time;
		_tracked[index] = tracked;
	}

	private void TryCarrierRocket(Agent shooter, Vec3 position, Vec3 velocity)
	{
		if (!shooter.IsActive() || shooter.Character == null || !_carriers.TryGetValue(shooter.Character.StringId, out var value) || (!value.Player && shooter.IsMainAgent))
		{
			return;
		}
		if (!_state.TryGetValue(shooter.Index, out var value2))
		{
			value2 = new CarrierState();
			value2.Left = value.Rockets;
			value2.Next = _time + value.FirstDelay * MBRandom.RandomFloat;
			_state[shooter.Index] = value2;
		}
		if (value2.Left <= 0 || _time < value2.Next || MBRandom.RandomFloat > value.Chance)
		{
			return;
		}
		Vec3 vec = velocity;
		if (vec.LengthSquared < 0.0001f)
		{
			return;
		}
		vec.Normalize();
		Agent agent = shooter.GetTargetAgent();
		if (agent == null || !agent.IsActive() || !agent.IsEnemyOf(shooter))
		{
			agent = Mission.RayCastForClosestAgent(position + vec * 0.5f, position + vec * value.MaxRange, shooter.Index, 0.4f, out var _);
			if (agent == null || !agent.IsActive() || !agent.IsEnemyOf(shooter))
			{
				return;
			}
		}
		Vec3 position2 = agent.Position;
		position2.z += value.AimHeight;
		Vec3 vec2 = position2 - position;
		vec2.z = 0f;
		float length = vec2.Length;
		if (length < value.MinRange || length > value.MaxRange)
		{
			return;
		}
		if (value.AllyClear > 0f && shooter.Team != null)
		{
			_agents.Clear();
			Mission.GetNearbyAllyAgents(position2.AsVec2, value.AllyClear, shooter.Team, _agents);
			for (int i = 0; i < _agents.Count; i++)
			{
				if (_agents[i] != shooter && _agents[i].IsActive() && !_agents[i].IsMount)
				{
					return;
				}
			}
		}
		if (!Ballistic(position, position2, value, out var dir))
		{
			return;
		}
		if (value.Spread > 0f)
		{
			float num = value.Spread * 3.14159274f / 180f;
			Vec3 vec3 = Vec3.CrossProduct(dir, Vec3.Up);
			if (vec3.LengthSquared < 0.0001f)
			{
				vec3 = Vec3.Side;
			}
			else
			{
				vec3.Normalize();
			}
			Vec3 vec4 = Vec3.CrossProduct(vec3, dir);
			dir = dir + vec3 * (num * (MBRandom.RandomFloat * 2f - 1f)) + vec4 * (num * (MBRandom.RandomFloat * 2f - 1f));
			dir.Normalize();
		}
		Vec3 position3 = position + dir * 0.3f;
		Mat3 identity = Mat3.Identity;
		identity.f = dir;
		identity.u = Vec3.Up;
		identity.Orthonormalize();
		Banner banner = null;
		if (shooter.Origin != null)
		{
			banner = shooter.Origin.Banner;
		}
		MissionWeapon missileWeapon = new MissionWeapon(value.Ammo, null, banner, 1);
		Mission.Missile missile = Mission.AddCustomMissile(shooter, missileWeapon, position3, dir, identity, value.Speed, value.Speed, addRigidBody: false, null);
		if (missile == null)
		{
			Log("WARN AddCustomMissile returned null");
			return;
		}
		value2.Left--;
		value2.Next = _time + value.Cooldown * (0.8f + 0.4f * MBRandom.RandomFloat);
		if (_explosives.TryGetValue(value.AmmoId, out var value3))
		{
			Track(missile.Index, value3, shooter);
		}
		if (value.LaunchSound >= 0)
		{
			Mission.MakeSound(value.LaunchSound, position3, soundCanBePredicted: false, isReliable: true, shooter.Index, -1);
		}
		Log("rocket " + value.AmmoId + " missile " + missile.Index + " from " + shooter.Name + "#" + shooter.Index + " at " + agent.Name + "#" + agent.Index + " range " + length.ToString("0.0") + " m, " + value2.Left + " left");
	}

	private bool Ballistic(Vec3 from, Vec3 to, CarrierDef c, out Vec3 dir)
	{
		dir = Vec3.Zero;
		Vec3 vec = to - from;
		Vec2 vec2 = new Vec2(vec.x, vec.y);
		float length = vec2.Length;
		if (length < 0.5f)
		{
			return false;
		}
		vec2 *= 1f / length;
		float num = 0f;
		try
		{
			num = ItemObject.GetAirFrictionConstant(c.Ammo.PrimaryWeapon.WeaponClass, c.Ammo.PrimaryWeapon.WeaponFlags);
		}
		catch (Exception)
		{
			num = 0f;
		}
		float num2 = -0.6f;
		float num3 = 0.9f;
		float num4 = float.NaN;
		for (int i = 0; i < 22; i++)
		{
			float num5 = 0.5f * (num2 + num3);
			float num6 = HeightAtRange(num5, length, c.Speed, num);
			if (float.IsNaN(num6))
			{
				num3 = num5;
				continue;
			}
			if (num6 < vec.z)
			{
				num2 = num5;
			}
			else
			{
				num3 = num5;
			}
			num4 = num5;
		}
		if (float.IsNaN(num4))
		{
			return false;
		}
		float num7 = HeightAtRange(num4, length, c.Speed, num);
		if (float.IsNaN(num7) || Math.Abs(num7 - vec.z) > 1.5f)
		{
			return false;
		}
		float num8 = (float)Math.Cos(num4);
		float z = (float)Math.Sin(num4);
		dir = new Vec3(vec2.x * num8, vec2.y * num8, z);
		return true;
	}

	private static float HeightAtRange(float angle, float range, float speed, float k)
	{
		float num = speed * (float)Math.Cos(angle);
		float num2 = speed * (float)Math.Sin(angle);
		float num3 = 0f;
		float num4 = 0f;
		float num5 = 0.01f;
		for (int i = 0; i < 1500; i++)
		{
			float num6 = (float)Math.Sqrt(num * num + num2 * num2);
			num += (0f - k) * num6 * num * num5;
			num2 += (-9.806f - k * num6 * num2) * num5;
			float num7 = num3 + num * num5;
			float num8 = num4 + num2 * num5;
			if (num7 >= range)
			{
				float num9 = (range - num3) / Math.Max(num7 - num3, 1E-05f);
				return num4 + (num8 - num4) * num9;
			}
			num3 = num7;
			num4 = num8;
			if (num <= 0.01f)
			{
				break;
			}
		}
		return float.NaN;
	}

	private void Explode(ExplosiveDef d, Vec3 pos, Vec3 incoming, Agent shooter, Agent directVictim, bool canceled)
	{
		Mission mission = Mission;
		if (mission == null)
		{
			return;
		}
		MatrixFrame identity = MatrixFrame.Identity;
		identity.origin = pos;
		for (int i = 0; i < d.Particles.Count; i++)
		{
			try
			{
				mission.AddParticleSystemBurstByName(d.Particles[i], identity, synchThroughNetwork: false);
			}
			catch (Exception ex)
			{
				Log("ERROR particle " + d.Particles[i] + ": " + ex.Message);
			}
		}
		for (int j = 0; j < d.Sounds.Count; j++)
		{
			mission.MakeSound(d.Sounds[j], pos, soundCanBePredicted: false, isReliable: true, -1, -1);
		}
		if (d.ShakeRadius > 0f)
		{
			Shake(pos, d.ShakeRadius);
		}
		Vec3 vec = pos - incoming * 0.25f;
		vec.z += 0.3f;
		_agents.Clear();
		mission.GetNearbyAgents(pos.AsVec2, d.Radius + 1.5f, _agents);
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		List<Agent> list = new List<Agent>(_agents);
		for (int k = 0; k < list.Count; k++)
		{
			Agent agent = list[k];
			if (agent == null || !agent.IsActive() || (agent == shooter && !d.Self) || (!d.Friendly && shooter != null && agent != shooter && !agent.IsEnemyOf(shooter)))
			{
				continue;
			}
			Vec3 position = agent.Position;
			float num4 = 1f;
			try
			{
				num4 = Math.Max(0.5f, agent.GetEyeGlobalHeight() - position.z);
			}
			catch (Exception)
			{
			}
			Vec3 vec2 = position;
			vec2.z += num4 * 0.6f;
			Vec3 v = position;
			v.z += 0.25f;
			float num5 = Math.Min(pos.Distance(vec2), pos.Distance(v));
			if (num5 > d.Radius)
			{
				continue;
			}
			if (d.LineOfSight && Blocked(mission, vec, vec2))
			{
				num3++;
				continue;
			}
			float num6 = ((d.Radius > 0.01f) ? Math.Min(1f, num5 / d.Radius) : 0f);
			float num7 = d.Damage + (d.MinDamage - d.Damage) * (float)Math.Pow(num6, Math.Max(0.1f, d.Falloff));
			if (agent == directVictim && !d.DirectVictim)
			{
				num7 = 0f;
			}
			BlowFlags blowFlags = BlowFlags.None;
			if (num5 <= d.KnockdownRadius)
			{
				blowFlags = BlowFlags.KnockBack | BlowFlags.KnockDown;
			}
			else if (num5 <= d.KnockbackRadius)
			{
				blowFlags = BlowFlags.KnockBack;
			}
			if (!(num7 < 1f) || blowFlags != BlowFlags.None)
			{
				float health = agent.Health;
				ApplyBlow(agent, shooter, (int)Math.Round(num7), blowFlags, pos);
				num++;
				if (!agent.IsActive() || agent.Health <= 0f)
				{
					num2++;
				}
				Log("  " + agent.Name + "#" + agent.Index + " dist " + num5.ToString("0.0") + " dmg " + (int)Math.Round(num7) + " hp " + health.ToString("0") + "->" + agent.Health.ToString("0") + " " + blowFlags.ToString() + ((agent == directVictim) ? " (direct hit)" : ""));
			}
		}
		Log("BLAST " + d.Id + " at " + pos.x.ToString("0.0") + "," + pos.y.ToString("0.0") + "," + pos.z.ToString("0.0") + " by " + ((shooter != null) ? (shooter.Name + "#" + shooter.Index) : "?") + " direct=" + ((directVictim != null) ? directVictim.Name : "-") + (canceled ? " (hit canceled)" : "") + " agents hit " + num + ", killed " + num2 + ", behind cover " + num3);
	}

	internal bool ExplodeLike(string likeId, string tag, Vec3 pos, Agent owner, Agent noDamage, float radius, float damage, float minDamage, float knockdownRadius, float knockbackRadius, bool friendly, bool self, out string why)
	{
		why = null;
		try
		{
			if (!_loaded)
			{
				Load();
			}
			if (Mission == null || Mission.Scene == null)
			{
				why = "no mission or scene";
				return false;
			}
			if (likeId == null || !_explosives.TryGetValue(likeId, out var value))
			{
				why = "no 'explosive " + likeId + "' line in ModuleData/sw_explosives.txt";
				return false;
			}
			ExplosiveDef explosiveDef = new ExplosiveDef();
			explosiveDef.Id = tag;
			explosiveDef.Radius = radius;
			explosiveDef.Damage = damage;
			explosiveDef.MinDamage = minDamage;
			explosiveDef.Falloff = value.Falloff;
			explosiveDef.KnockdownRadius = knockdownRadius;
			explosiveDef.KnockbackRadius = knockbackRadius;
			explosiveDef.Friendly = friendly;
			explosiveDef.Self = self;
			explosiveDef.LineOfSight = value.LineOfSight;
			explosiveDef.DirectVictim = false;
			explosiveDef.Particles = value.Particles;
			explosiveDef.Sounds = value.Sounds;
			explosiveDef.SoundNames = value.SoundNames;
			explosiveDef.ShakeRadius = value.ShakeRadius;
			explosiveDef.Water = value.Water;
			Explode(explosiveDef, pos, new Vec3(0f, 0f, -1f), owner, noDamage, canceled: false);
			return true;
		}
		catch (Exception ex)
		{
			why = "exception: " + ex.Message;
			Log("ERROR ExplodeLike: " + ex.Message);
			return false;
		}
	}

	private static bool Blocked(Mission mission, Vec3 from, Vec3 to)
	{
		try
		{
			float num = from.Distance(to);
			if (num < 0.3f)
			{
				return false;
			}
			if (mission.Scene.RayCastForClosestEntityOrTerrain(from, to, out float collisionDistance, out Vec3 _, 0.01f, BodyFlags.CommonCollisionExcludeFlagsForCombat))
			{
				return collisionDistance < num - 0.35f;
			}
		}
		catch (Exception)
		{
		}
		return false;
	}

	private void ApplyBlow(Agent victim, Agent shooter, int damage, BlowFlags flags, Vec3 center)
	{
		Blow blow = new Blow(shooter?.Index ?? (-1));
		blow.DamageCalculated = true;
		blow.BaseMagnitude = damage;
		blow.InflictedDamage = damage;
		blow.DamageType = DamageTypes.Blunt;
		blow.BoneIndex = 0;
		blow.VictimBodyPart = BoneBodyPartType.Chest;
		blow.BlowFlag = flags;
		Vec3 vec = victim.Position - center;
		vec.z = 0f;
		if (vec.LengthSquared < 0.0001f)
		{
			vec = new Vec3(0f, 1f);
		}
		else
		{
			vec.Normalize();
		}
		blow.Direction = vec;
		blow.SwingDirection = vec;
		blow.GlobalPosition = victim.Position;
		blow.WeaponRecord.FillAsMeleeBlow(null, null, -1, 0);
		sbyte attackBoneIndex = -1;
		if (shooter != null && shooter.Monster != null)
		{
			attackBoneIndex = shooter.Monster.MainHandItemBoneIndex;
		}
		AttackCollisionData collisionData = AttackCollisionData.GetAttackCollisionDataForDebugPurpose(_attackBlockedWithShield: false, _correctSideShieldBlock: false, _isAlternativeAttack: false, _isColliderAgent: true, _collidedWithShieldOnBack: false, _isMissile: false, _isMissileBlockedWithWeapon: false, _missileHasPhysics: false, _entityExists: false, _thrustTipHit: false, _missileGoneUnderWater: false, _missileGoneOutOfBorder: false, CombatCollisionResult.StrikeAgent, -1, 0, 2, blow.BoneIndex, BoneBodyPartType.Abdomen, attackBoneIndex, Agent.UsageDirection.AttackLeft, -1, CombatHitResultFlags.NormalHit, 0.5f, 1f, 0f, 0f, 0f, 0f, 0f, 0f, Vec3.Up, blow.Direction, blow.GlobalPosition, Vec3.Zero, Vec3.Zero, victim.Velocity, Vec3.Up);
		victim.RegisterBlow(blow, in collisionData);
	}

	private void Shake(Vec3 pos, float radius)
	{
		try
		{
			if (!_shakeLooked)
			{
				_shakeLooked = true;
				_shakeField = typeof(Mission).GetField("OnCameraShakeTriggered", BindingFlags.Instance | BindingFlags.NonPublic);
				if (_shakeField == null)
				{
					Log("camera shake: event field not found - no shake");
				}
			}
			if (!(_shakeField == null) && _shakeField.GetValue(Mission) is Delegate obj)
			{
				obj.DynamicInvoke(pos, radius);
			}
		}
		catch (Exception ex)
		{
			_shakeField = null;
			Log("camera shake failed, switched off: " + ex.Message);
		}
	}
}
