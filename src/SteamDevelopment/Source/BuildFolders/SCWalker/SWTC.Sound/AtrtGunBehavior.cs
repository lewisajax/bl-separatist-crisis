using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.View.Screens;
using TaleWorlds.ObjectSystem;
using TaleWorlds.ScreenSystem;

namespace SWTC.Sound;

public class AtrtGunBehavior : MissionBehavior
{
	private class Walker
    {
        public float StepDistance, StepDelay;
        public float ReconLimit = -1f;
        public bool SeatLogged, SeatError;
		public Agent Mount;

		public string Id;

		public float Next;

		public float NextShot;

		public float Retarget;

		public int Left;

		public Agent Target;

		public int Shots;

		public int Bursts;

		public bool BoneBad;

		public Agent NativePathOwner;

		public float NativePathNext;
	}

	private class Burst
	{
		public Agent Shooter;

		public Walker W;

		public bool Rocket;

		public int Left;

		public float NextShot;

		public Vec3 Aim;
	}

	private class Own
	{
		public Agent Shooter;

		public bool Rocket;

		public bool Player;

		public float Time;
	}

	private class PooledLight
	{
		public GameEntity Entity;

		public Light Light;

		public float Until;

		public bool On;
	}

	private class Wreck
	{
		public int Agent;

		public Vec3 Pos;

		public Agent Owner;

		public Agent Rider;

		public float Due;
	}

	private class Prof
	{
		public string Id;

		public string Name;

		public string[] Match;

		public ItemObject Ammo;

		public Dictionary<string, ItemObject> AmmoByCulture = new Dictionary<string, ItemObject>(StringComparer.OrdinalIgnoreCase);

		public float Speed;

		public float Spread;

		public float ArcYaw;

		public float ArcUp;

		public float ArcDown;

		public float AiGap;

		public float AiCooldown;

		public float AiRange;

		public float AiMinRange;

		public float PlayerGap;

		public float MuzzleForward;

		public int AiBurst;

		public int PlayerBurst;

		public int SoundId;

		public int EchoId;

		public bool Rockets;

		public float Twin;

		public float PlayerCooldown;

		public string WreckLike;

		public float WreckRadius;

		public float WreckDamage;

		public float WreckMin;

		public float WreckKnockdown;

		public float WreckKnockback;

		public float WreckHeight;

		public float WreckDelay;

		public int Walkers;

		public int Shots;
	}

	private class ProfState
	{
		public Prof P;

		public float BurstStart = -100f;

		public float BurstEnd = -100f;
	}

	private const float Deg = 0.0174532924f;

	private readonly Dictionary<Agent, KeyValuePair<EquipmentIndex, MissionWeapon>> _stowedAtrtSidearms = new Dictionary<Agent, KeyValuePair<EquipmentIndex, MissionWeapon>>();
	private readonly Feature _f;

	private readonly Settings _s;

	private readonly Dictionary<Agent, Walker> _walkers = new Dictionary<Agent, Walker>();

	private readonly HashSet<Agent> _notWalker = new HashSet<Agent>();

	private readonly List<Walker> _list = new List<Walker>();

	private readonly List<Burst> _bursts = new List<Burst>();

	private readonly Dictionary<int, Own> _own = new Dictionary<int, Own>();

	private readonly Dictionary<string, ItemObject> _ammoByCulture = new Dictionary<string, ItemObject>(StringComparer.OrdinalIgnoreCase);

	private readonly MBList<Agent> _near = new MBList<Agent>();

	private readonly List<PooledLight> _lights = new List<PooledLight>();

	private int _nextLight;

	private bool _loaded;

	private bool _subscribed;

	private bool _cleaned;

	private float _time;

	private float _nextScan;

	private float _nextSummary = 60f;

	private int _debug = 1;

	private string[] _prefixes = new string[1] { "sw_atrt" };

	private string _muzzleMode = "bone";

	private sbyte _muzzleBone = 2;

	private Vec3 _muzzleLocal = new Vec3(1.474f, -0.152f);

	private Vec3 _muzzleModel = new Vec3(0f, 1.47f, 1.35f);

	private float _muzzleForward = 0.15f;

	private float _muzzleSanity = 0.6f;

	private float _arcYaw = 60f;

	private float _arcUp = 35f;

	private float _arcDown = 40f;

	private ItemObject _ammo;

	private ItemObject _rocketAmmo;

	private ItemObject _gunControl;

	private ItemObject _rocketControl;

	private string _ammoId = "sw_atrt_gun_bolt_blue";

	private string _rocketAmmoId = "sw_b2_wrist_rocket";

	private string _gunControlId = "sw_atrt_gun_control";

	private string _rocketControlId = "sw_atrt_rocket_control";

	private string _chargeId = "sw_atrt_gun_charge";

	private ItemObject _charge;

	private bool _refill = true;

	private short _refillAmount = 200;

	private string _inputFire = "auto";

	private float _inputWait = 0.3f;

	private float _inputCooldown = 0.35f;

	private float _lastEngineShotT = -10f;

	private float _releaseT = -10f;

	private float _lastInputT = -10f;

	private bool _attackWasDown;

	private readonly HashSet<Agent> _diagDone = new HashSet<Agent>();

	private float _speed = 160f;

	private float _spread = 0.8f;

	private int _soundId = -1;

	private int _echoId = -1;

	private int _rocketSoundId = -1;

	private string _soundName = "swtc/blaster/dc17m_repeater";

	private string _echoName = "swtc/blaster/dc17m_repeater_echo";

	private string _rocketSoundName = "";

	private float _echoDelay = 0.35f;

	private float _lastShotT = -1f;

	private Vec3 _lastShotPos;

	private bool _echoPending;

	private string _psysName = "psys_game_sparkle_a";

	private int _psysId = -1;

	private bool _lightOn = true;

	private float _lightRadius = 3f;

	private float _lightIntensity = 80f;

	private float _lightTime = 0.07f;

	private float _fxDistance = 120f;

	private Vec3 _lightRgbBlue = new Vec3(0.25f, 0.55f, 1f);

	private Vec3 _lightRgbRed = new Vec3(1f, 0.18f, 0.1f);

	private int _lightPool = 4;

	private int _maxFxPerFrame = 6;

	private int _fxThisFrame;

	private bool _aiFire = true;

	private bool _respectHoldFire = true;

	private bool _friendlyCheck = true;

	private bool _playerAutofire;

	private bool _turretWithControls;

	private float _aiRange = 90f;

	private float _aiMinRange = 4f;

	private float _aiGap = 0.12f;

	private float _aiCooldown = 1.8f;

	private float _aiRetarget = 0.5f;

	private int _aiBurst = 3;

	private int _playerBurst = 3;

	private float _playerGap = 0.1f;

	private float _aimRange = 220f;

	private float _sinkSpeed = 40f;

	private string _outOfArc = "clamp";

	private string _original = "sink";

	private bool _rocketsOn;

	private bool _aiRockets;

	private float _rocketSpeed = 70f;

	private float _rocketRadius = 4f;

	private float _rocketDamage = 80f;

	private float _rocketMin = 10f;

	private float _aiRocketCooldown = 9f;

	private string _rocketBlast = "sw_b2_wrist_rocket";

	private ExplosiveBehavior _expl;

	private readonly List<Wreck> _wrecks = new List<Wreck>();

	private bool _wreckOn = true;

	private bool _wreckFriendly = true;

	private bool _wreckSelf = true;

	private bool _wreckRiders = true;

	private string _wreckLike = "sw_b2_wrist_rocket";

	private float _wreckDelay = 0.6f;

	private float _wreckRadius = 3.5f;

	private float _wreckDamage = 25f;

	private float _wreckMin = 5f;

	private float _wreckKnockdown;

	private float _wreckKnockback = 2f;

	private float _wreckHeight = 0.8f;

	private int _sWrecks;

	private int _sWreckBlasts;

	private int _sWreckFailed;

	private bool _explLooked;

	private long _sDamage;

	private int _sWalkers;

	private int _sAiShots;

	private int _sPlayerShots;

	private int _sRockets;

	private int _sCharges;

	private int _sChargesSunk;

	private int _sChargesRemoved;

	private int _sHits;

	private int _sNoDamage;

	private int _sRefills;

	private int _sInputBursts;

	private int _sBlasts;

	private int _sNoTarget;

	private int _sBlocked;

	private int _sFriendBlocked;

	private int _sClamped;

	private int _sOutOfArcBlocked;

	private int _sBoneFallback;

	private int _sNullMissile;

	private int _sOffWalker;

	private const int MaxLineChecks = 4;

	private readonly List<KeyValuePair<float, Agent>> _cand = new List<KeyValuePair<float, Agent>>();

	private readonly List<Wreck> _dueW = new List<Wreck>();

	private readonly List<Prof> _profs = new List<Prof>();

	private readonly Dictionary<Agent, ProfState> _profByMount = new Dictionary<Agent, ProfState>();

	private readonly Dictionary<int, Prof> _profByWreck = new Dictionary<int, Prof>();

	private Prof _base;

	private Prof _cur;

	private bool _aiRocketsBase;

	private bool _profBroken;

	private int _sGated;

	public override MissionBehaviorType BehaviorType => MissionBehaviorType.Other;

	internal AtrtGunBehavior(Feature f, Settings s)
	{
		_f = f;
		_s = s;
	}

	private void Log(string t)
	{
		_f.Log(t);
	}

	private void Load()
	{
		_loaded = true;
		Settings s = _s;
		_debug = (int)s.F("debug", _debug);
		_prefixes = Names(s.Str("prefix", "sw_atrt"));
		_muzzleMode = s.Str("muzzle_mode", _muzzleMode).ToLowerInvariant();
		_muzzleBone = (sbyte)s.F("muzzle_bone", _muzzleBone);
		_muzzleLocal = V3(s.Str("muzzle_local", null), _muzzleLocal);
		_muzzleModel = V3(s.Str("muzzle_model", null), _muzzleModel);
		_muzzleForward = s.F("muzzle_forward", _muzzleForward);
		_muzzleSanity = s.F("muzzle_sanity", _muzzleSanity);
		_arcYaw = s.F("arc_yaw", _arcYaw);
		_arcUp = s.F("arc_up", _arcUp);
		_arcDown = s.F("arc_down", _arcDown);
		_ammoId = s.Str("ammo", _ammoId);
		_speed = Math.Max(10f, s.F("speed", _speed));
		_spread = s.F("spread", _spread);
		_soundName = s.Str("sound", _soundName);
		_echoName = s.Str("echo", _echoName);
		_echoDelay = s.F("echo_delay", _echoDelay);
		_psysName = s.Str("muzzle_particle", _psysName);
		_lightOn = s.B("muzzle_light", _lightOn);
		Vec3 vec = V3(s.Str("muzzle_light_values", null), new Vec3(_lightRadius, _lightIntensity, _lightTime));
		_lightRadius = vec.x;
		_lightIntensity = vec.y;
		_lightTime = vec.z;
		_lightRgbBlue = V3(s.Str("light_blue", null), _lightRgbBlue);
		_lightRgbRed = V3(s.Str("light_red", null), _lightRgbRed);
		_lightPool = Math.Max(0, Math.Min(16, (int)s.F("light_pool", _lightPool)));
		_maxFxPerFrame = (int)s.F("max_fx_per_frame", _maxFxPerFrame);
		_fxDistance = s.F("fx_distance", _fxDistance);
		_aiFire = s.B("ai_fire", _aiFire);
		_respectHoldFire = s.B("respect_hold_fire", _respectHoldFire);
		_friendlyCheck = s.B("ai_friendly_check", _friendlyCheck);
		_playerAutofire = s.B("player_autofire", _playerAutofire);
		_turretWithControls = s.B("ai_turret_with_controls", _turretWithControls);
		_aiRange = s.F("ai_range", _aiRange);
		_aiMinRange = s.F("ai_min_range", _aiMinRange);
		_aiBurst = Math.Max(1, (int)s.F("ai_burst", _aiBurst));
		_aiGap = Math.Max(0.03f, s.F("ai_gap", _aiGap));
		_aiCooldown = Math.Max(0.1f, s.F("ai_cooldown", _aiCooldown));
		_aiRetarget = Math.Max(0.1f, s.F("ai_retarget", _aiRetarget));
		_gunControlId = s.Str("gun_control", _gunControlId);
		_rocketControlId = s.Str("rocket_control", _rocketControlId);
		_playerBurst = Math.Max(1, (int)s.F("player_burst", _playerBurst));
		_playerGap = Math.Max(0.03f, s.F("player_gap", _playerGap));
		_aimRange = s.F("aim_range", _aimRange);
		_sinkSpeed = s.F("sink_speed", _sinkSpeed);
		_outOfArc = s.Str("player_out_of_arc", _outOfArc).ToLowerInvariant();
		_original = s.Str("original", _original).ToLowerInvariant();
		_rocketsOn = s.B("rockets", _rocketsOn);
		_aiRockets = _rocketsOn && s.B("ai_rockets", _aiRockets);
		_wreckOn = s.B("explode_on_death", _wreckOn);
		_wreckLike = s.Str("explode_like", _wreckLike);
		_wreckDelay = Math.Max(0f, s.F("explode_delay", _wreckDelay));
		_wreckRadius = s.F("explode_radius", _wreckRadius);
		_wreckDamage = s.F("explode_damage", _wreckDamage);
		_wreckMin = s.F("explode_min_damage", _wreckMin);
		_wreckKnockdown = s.F("explode_knockdown_radius", _wreckKnockdown);
		_wreckKnockback = s.F("explode_knockback_radius", _wreckKnockback);
		_wreckRiders = s.B("explode_damage_riders", _wreckRiders);
		_wreckFriendly = s.B("explode_friendly_fire", _wreckFriendly);
		_wreckSelf = s.B("explode_self_damage", _wreckSelf);
		_wreckHeight = s.F("explode_height", _wreckHeight);
		_chargeId = s.Str("charge", _chargeId);
		_refill = s.B("ammo_refill", _refill);
		_refillAmount = (short)Math.Max(2, Math.Min(30000, (int)s.F("ammo_refill_amount", _refillAmount)));
		_inputFire = s.Str("player_input_fire", _inputFire).ToLowerInvariant();
		_inputWait = Math.Max(0.05f, s.F("player_input_wait", _inputWait));
		_inputCooldown = Math.Max(0.05f, s.F("player_input_cooldown", _inputCooldown));
		_rocketAmmoId = s.Str("rocket_ammo", _rocketAmmoId);
		_rocketSpeed = s.F("rocket_speed", _rocketSpeed);
		_rocketBlast = s.Str("rocket_blast", _rocketBlast);
		_rocketRadius = s.F("rocket_radius", _rocketRadius);
		_rocketDamage = s.F("rocket_damage", _rocketDamage);
		_rocketMin = s.F("rocket_min_damage", _rocketMin);
		_aiRocketCooldown = s.F("ai_rocket_cooldown", _aiRocketCooldown);
		_rocketSoundName = s.Str("rocket_sound", _rocketSoundName);
		_ammo = Item(_ammoId, "ammo");
		_rocketAmmo = (_rocketsOn ? Item(_rocketAmmoId, "rocket_ammo") : null);
		_gunControl = Item(_gunControlId, "gun_control");
		_charge = Item(_chargeId, "charge");
		_rocketControl = (_rocketsOn ? Item(_rocketControlId, "rocket_control") : null);
		string[] array = Names(s.Str("ammo_by_culture", ""));
		foreach (string text in array)
		{
			int num = text.IndexOf(':');
			if (num > 0)
			{
				ItemObject itemObject = Item(text.Substring(num + 1).Trim(), "ammo_by_culture");
				if (itemObject != null)
				{
					_ammoByCulture[text.Substring(0, num).Trim().Replace("Culture.", "")] = itemObject;
				}
			}
		}
		_soundId = Ev(_soundName);
		_echoId = Ev(_echoName);
		_rocketSoundId = Ev(_rocketSoundName);
		LoadProfiles(s);
		try
		{
			if (!string.IsNullOrEmpty(_psysName) && _psysName != "-")
			{
				_psysId = ParticleSystemManager.GetRuntimeIdByName(_psysName);
			}
		}
		catch (Exception)
		{
			_psysId = -1;
		}
		Log("AT-RT gun loaded: prefix " + string.Join("|", _prefixes) + " | muzzle " + _muzzleMode + " bone " + _muzzleBone + " local " + V(_muzzleLocal) + " model " + V(_muzzleModel) + " | arc yaw " + F0(_arcYaw) + " up " + F0(_arcUp) + " down " + F0(_arcDown) + " | ammo " + _ammoId + ((_ammo != null) ? "" : " (MISSING)") + ", by culture " + _ammoByCulture.Count + " | AI " + (_aiFire ? ("on: range " + F0(_aiRange) + " burst " + _aiBurst + " cooldown " + F1(_aiCooldown)) : "off") + " | player control " + _gunControlId + ((_gunControl != null) ? "" : " (MISSING)") + " charge " + _chargeId + ((_charge != null) ? "" : " (MISSING)") + " burst " + _playerBurst + " original=" + _original + " out_of_arc=" + _outOfArc + " refill=" + (_refill ? "on" : "off") + " input_fire=" + _inputFire + " | rockets " + (_rocketsOn ? (_rocketControlId + ((_rocketControl != null) ? "" : " (MISSING)") + " -> " + _rocketAmmoId + ((_rocketAmmo != null) ? "" : " (MISSING)") + " blast " + _rocketBlast) : "off") + " | wreck blast " + (_wreckOn ? (_wreckLike + " r " + F1(_wreckRadius) + " dmg " + F0(_wreckDamage) + "/" + F0(_wreckMin) + " delay " + F1(_wreckDelay)) : "off") + " | sound " + _soundName + " (" + _soundId + ") echo " + _echoId + " | muzzle particle " + _psysName + " (" + _psysId + ") light " + (_lightOn ? "on" : "off") + ((s.Bad.Count > 0) ? (" | UNREADABLE LINES: " + string.Join(" / ", s.Bad.ToArray())) : ""));
	}

	private ItemObject Item(string id, string what)
	{
		if (string.IsNullOrEmpty(id) || id == "-")
		{
			return null;
		}
		ItemObject itemObject = null;
		try
		{
			itemObject = MBObjectManager.Instance.GetObject<ItemObject>(id);
		}
		catch (Exception)
		{
		}
		if (itemObject == null)
		{
			Log("WARN " + what + " item '" + id + "' not found (sw_items.xml): that part is off");
		}
		return itemObject;
	}

	private static int Ev(string name)
	{
		if (string.IsNullOrEmpty(name) || name == "-")
		{
			return -1;
		}
		try
		{
			return SoundEvent.GetEventIdFromString(name);
		}
		catch (Exception)
		{
			return -1;
		}
	}

	// The chassis saddle spans y=-.30 to -.05, z~1.98 in the visual frame.
    public override void OnPreDisplayMissionTick(float dt)
    {
        if (_f.Off || Mission == null) return;
        foreach (var entry in _list)
        {
            var mount = entry.Mount;
            var state = entry;
            try {
                if (!mount.IsActive() || mount.Monster?.StringId != "sw_atrt_light") continue;
                var rider = mount.RiderAgent;
                if (rider == null || !rider.IsActive() || rider.MountAgent != mount) continue;
                var visual = rider.AgentVisuals;
                var sk = visual?.GetSkeleton();
                if (sk == null || mount.AgentVisuals == null) continue;
                var bone = rider.Monster.PelvisBoneIndex;
                if (bone < 0 || bone >= sk.GetBoneCount()) continue;
                var frame = visual.GetGlobalFrame();
                var hip = WkMath.ToWorld(frame,sk.GetBoneEntitialFrameWithIndex(bone).origin);
                var seat = WkMath.ToWorld(mount.AgentVisuals.GetGlobalFrame(), new Vec3(0f,-0.17f,1.82f));
                var shift = seat - hip;
                if (!(shift.LengthSquared < 6.25f)) continue;
                var action = rider.GetCurrentActionType(0);
                if (action == Agent.ActionCodeType.Mount || action == Agent.ActionCodeType.Dismount) continue;
                // Mounted visual origins are engine-owned. Translate the animated pelvis, preserving its rotation.
                var pelvis = sk.GetBoneEntitialFrameWithIndex(bone);
                pelvis.origin = frame.TransformToLocal(in seat);
                var parent = sk.GetParentBoneIndex(bone);
                var local = parent < 0 ? pelvis : sk.GetBoneEntitialFrameWithIndex(parent).TransformToLocal(in pelvis);
                sk.SetBoneLocalFrame(bone,local);
                sk.UpdateEntitialFramesFromLocalFrames();
                if (!state.SeatLogged) {
                    state.SeatLogged = true;
                    var actual=WkMath.ToWorld(frame,sk.GetBoneEntitialFrameWithIndex(bone).origin);
                    Log("AT-RT saddle " + mount.Index + " hip error before=" + shift.Length + " after=" + (seat-actual).Length);
                }
            } catch(Exception ex) {
                if (!state.SeatError) { state.SeatError = true; Log("AT-RT seat: " + ex.Message); }
            }
        }
    }

    private int reconStep = -2;
    private void ReconAcceleration(float dt)
    {
        if (dt <= 0f) return;
        foreach (var entry in _list) {
            var a=entry.Mount; var w=entry;
            if (!a.IsActive() || a.Monster?.StringId!="sw_atrt_light") continue;
            if (a.RiderAgent==null) {
                if (w.ReconLimit>=0f) a.SetMaximumSpeedLimit(-1f,false);
                w.ReconLimit=-1f; continue;
            }
            float speed=a.Velocity.AsVec2.Length;
            // Keep the limit just ahead of actual speed and ramp through the first strides.
            float cap=Math.Min(speed+1.35f, Math.Max(1.35f,w.ReconLimit)+3.2f*Math.Min(dt,0.1f));
            w.ReconLimit=cap;
            a.SetMaximumSpeedLimit(cap,false);
            w.StepDelay -= dt;
            if (speed < 0.35f) { w.StepDistance=0f; continue; }
            w.StepDistance += speed*Math.Min(dt,0.1f);
            if (w.StepDistance >= 1.45f && w.StepDelay <= 0f) {
                w.StepDistance=0f; w.StepDelay=0.24f;
                if (reconStep == -2) reconStep = Ev("swtc/walker/atst_step");
                if (reconStep >= 0) Mission.MakeSound(reconStep,a.Position,false,false,-1,-1);
            }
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
			if (!_subscribed)
			{
				try
				{
					Mission.OnMissileRemovedEvent += MissileRemoved;
				}
				catch (Exception)
				{
				}
				_subscribed = true;
			}
			_time += dt;
			_fxThisFrame = 0;
			TickLights();
			if (_time >= _nextScan)
			{
				_nextScan = _time + 0.5f;
				Scan();
			}
			if (_echoPending && _time - _lastShotT >= _echoDelay)
			{
				_echoPending = false;
				if (_echoId >= 0)
				{
					Mission.MakeSound(_echoId, _lastShotPos, soundCanBePredicted: false, isReliable: true, -1, -1);
				}
			}
			for (int num = _list.Count - 1; num >= 0; num--)
			{
				Walker walker = _list[num];
				if (walker.Mount == null || !walker.Mount.IsActive())
				{
					WalkerNativeControl.Release(ref walker.NativePathOwner);
					_list.RemoveAt(num);
				}
				else
				{
					StowAtrtSidearm(walker.Mount);
					WalkerNativeControl.RestrictMountedWeapons(walker.Mount, _gunControl);
					if (_aiFire)
					{
						AiGun(walker);
					}
				}
			}
			ReconAcceleration(dt); if (_wrecks.Count > 0)
			{
				Wrecks();
			}
			if (_inputFire != "off")
			{
				PlayerInput();
			}
			for (int num2 = _bursts.Count - 1; num2 >= 0; num2--)
			{
				Burst burst = _bursts[num2];
				if (!(_time < burst.NextShot))
				{
					if (burst.Shooter == null || !burst.Shooter.IsActive() || burst.W.Mount == null || !burst.W.Mount.IsActive() || burst.Shooter.MountAgent != burst.W.Mount)
					{
						_bursts.RemoveAt(num2);
					}
					else
					{
						FireAt(burst.Shooter, burst.W, burst.Aim, burst.Rocket, player: true);
						burst.Left--;
						burst.NextShot = _time + _playerGap;
						if (burst.Left <= 0)
						{
							_bursts.RemoveAt(num2);
						}
					}
				}
			}
			if (_time >= _nextSummary)
			{
				_nextSummary = _time + 60f;
				Summary("t=" + F0(_time) + "s");
			}
		}
		catch (Exception e)
		{
			_f.Fail("AtrtGunBehavior.OnMissionTick", e);
			Cleanup();
		}
	}

	public override void OnAgentShootMissile(Agent shooterAgent, EquipmentIndex weaponIndex, Vec3 position, Vec3 velocity, Mat3 orientation, bool hasRigidBody, int forcedMissileIndex)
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
			if (shooterAgent == null || weaponIndex < EquipmentIndex.WeaponItemBeginSlot || (_gunControl == null && _rocketControl == null))
			{
				return;
			}
			MissionWeapon missionWeapon = shooterAgent.Equipment[weaponIndex];
			if (missionWeapon.IsEmpty || missionWeapon.Item == null)
			{
				return;
			}
			int num;
			if (_gunControl != null)
			{
				num = ((missionWeapon.Item == _gunControl) ? 1 : 0);
				if (num != 0)
				{
					goto IL_00ba;
				}
			}
			else
			{
				num = 0;
			}
			if (_rocketControl == null)
			{
				goto IL_00ba;
			}
			int num2 = ((missionWeapon.Item == _rocketControl) ? 1 : 0);
			goto IL_00bb;
			IL_00bb:
			bool flag = (byte)num2 != 0;
			if (num == 0 && !flag)
			{
				return;
			}
			_sCharges++;
			if (shooterAgent.IsMainAgent)
			{
				_lastEngineShotT = _time;
			}
			Mission.Missile charge = null;
			MBReadOnlyList<Mission.Missile> missilesList = Mission.MissilesList;
			int num3 = missilesList.Count - 1;
			while (num3 >= 0 && num3 >= missilesList.Count - 4)
			{
				Mission.Missile missile = missilesList[num3];
				if (missile != null && missile.ShooterAgent == shooterAgent)
				{
					charge = missile;
					break;
				}
				num3--;
			}
			Agent mountAgent = shooterAgent.MountAgent;
			Walker value = null;
			if (mountAgent != null)
			{
				_walkers.TryGetValue(mountAgent, out value);
			}
			if (value == null && mountAgent != null && !_notWalker.Contains(mountAgent))
			{
				value = Track(mountAgent);
			}
			Vec3 dir = velocity;
			if (dir.LengthSquared < 1E-06f)
			{
				dir = orientation.f;
			}
			dir.Normalize();
			Vec3 vec = AimPoint(shooterAgent, mountAgent, position, dir);
			HandleCharge(charge);
			if ((_aiFire && _turretWithControls && shooterAgent.IsAIControlled && value != null) || (shooterAgent.IsMainAgent && _inputFire == "always"))
			{
				return;
			}
			if (value == null)
			{
				_sOffWalker++;
				if (_sOffWalker <= 3)
				{
					Log("gun control fired by " + shooterAgent.Name + "#" + shooterAgent.Index + " who is not on an AT-RT: harmless charge only");
				}
			}
			else
			{
				if (flag && _rocketAmmo == null)
				{
					return;
				}
				if (flag)
				{
					FireAt(shooterAgent, value, vec, rocket: true, player: true);
					return;
				}
				FireAt(shooterAgent, value, vec, rocket: false, player: true);
				if (_playerBurst > 1)
				{
					Burst burst = new Burst();
					burst.Shooter = shooterAgent;
					burst.W = value;
					burst.Rocket = false;
					burst.Left = _playerBurst - 1;
					burst.NextShot = _time + _playerGap;
					burst.Aim = vec;
					_bursts.Add(burst);
				}
			}
			return;
			IL_00ba:
			num2 = 0;
			goto IL_00bb;
		}
		catch (Exception e)
		{
			_f.Fail("AtrtGunBehavior.OnAgentShootMissile", e);
			Cleanup();
		}
	}

	public override void OnMissileHit(Agent attacker, Agent victim, bool isCanceled, AttackCollisionData collisionData)
	{
		if (_f.Off || _own.Count == 0)
		{
			return;
		}
		try
		{
			int affectorWeaponSlotOrMissileIndex = collisionData.AffectorWeaponSlotOrMissileIndex;
			if (!_own.TryGetValue(affectorWeaponSlotOrMissileIndex, out var value))
			{
				return;
			}
			if (victim != null)
			{
				_sHits++;
				int inflictedDamage = collisionData.InflictedDamage;
				if (inflictedDamage >= 0 && inflictedDamage <= 100000)
				{
					_sDamage += inflictedDamage;
				}
				else
				{
					_sNoDamage++;
				}
			}
			if (_debug >= 2)
			{
				Log("hit by own missile " + affectorWeaponSlotOrMissileIndex + (value.Rocket ? " (rocket)" : "") + " victim " + ((victim != null) ? (victim.Name + "#" + victim.Index) : "-") + " damage " + collisionData.InflictedDamage + " at " + V(collisionData.CollisionGlobalPosition));
			}
			if (value.Rocket && !collisionData.MissileGoneOutOfBorder)
			{
				RocketBlast(value, collisionData.CollisionGlobalPosition);
			}
			_own.Remove(affectorWeaponSlotOrMissileIndex);
		}
		catch (Exception e)
		{
			_f.Fail("AtrtGunBehavior.OnMissileHit", e);
			Cleanup();
		}
	}

	private void StowAtrtSidearm(Agent mount)
    {
        Agent rider = mount?.RiderAgent;
        if (mount?.Monster?.StringId != "sw_atrt_light" || rider == null || !rider.IsAIControlled || !rider.IsActive() || _stowedAtrtSidearms.ContainsKey(rider))
            return;
        try
        {
            for (int i = 0; i < 4; i++)
            {
                EquipmentIndex slot = (EquipmentIndex)i;
                MissionWeapon weapon = rider.Equipment[slot];
                if (weapon.IsEmpty || weapon.Item?.StringId != "swept_vibrodagger") continue;
                rider.RemoveEquippedWeapon(slot);
                if (rider.Equipment[slot].IsEmpty)
                    _stowedAtrtSidearms[rider] = new KeyValuePair<EquipmentIndex, MissionWeapon>(slot, weapon);
                break;
            }
        }
        catch (Exception) { }
    }

    private void RestoreAtrtSidearm(Agent rider)
    {
        if (rider == null || !_stowedAtrtSidearms.TryGetValue(rider, out var stored)) return;
        _stowedAtrtSidearms.Remove(rider);
        if (!rider.IsActive()) return;
        try
        {
            EquipmentIndex slot = stored.Key;
            if (!rider.Equipment[slot].IsEmpty)
            {
                bool found = false;
                for (int i = 0; i < 4; i++)
                {
                    if (rider.Equipment[(EquipmentIndex)i].IsEmpty)
                    { slot = (EquipmentIndex)i; found = true; break; }
                }
                if (!found) return;
            }
            MissionWeapon weapon = stored.Value;
            rider.EquipWeaponWithNewEntity(slot, ref weapon);
        }
        catch (Exception) { }
    }
    public override void OnAgentDismount(Agent agent) { RestoreAtrtSidearm(agent); }
    public override void OnAgentMount(Agent agent) { StowAtrtSidearm(agent?.MountAgent); }

    public override void OnAgentRemoved(Agent affectedAgent, Agent affectorAgent, AgentState agentState, KillingBlow blow)
	{
		if (_f.Off)
		{
			return;
		}
		try
		{
			if (affectedAgent == null)
			{
				return;
			}
			_stowedAtrtSidearms.Remove(affectedAgent);
			bool flag = _walkers.TryGetValue(affectedAgent, out var value);
			if (!flag && affectedAgent.IsMount && !_notWalker.Contains(affectedAgent))
			{
				if (!_loaded)
				{
					Load();
				}
				flag = Match(affectedAgent) != null;
			}
			if (flag && (agentState == AgentState.Killed || agentState == AgentState.Unconscious))
			{
				QueueWreck(affectedAgent, affectorAgent);
			}
			if (value != null)
			{
				WalkerNativeControl.Release(ref value.NativePathOwner);
				_walkers.Remove(affectedAgent);
				_list.Remove(value);
			}
			_notWalker.Remove(affectedAgent);
		}
		catch (Exception e)
		{
			_f.Fail("AtrtGunBehavior.OnAgentRemoved", e);
			Cleanup();
		}
	}

	public override void OnEndMissionInternal()
	{
		try
		{
			if (_loaded && !_cleaned)
			{
				Summary("mission end");
				Cleanup();
			}
		}
		catch (Exception)
		{
		}
		Unsubscribe();
	}

	public override void OnRemoveBehavior()
	{
		try
		{
			if (_loaded && !_cleaned)
			{
				Summary("behaviour removed");
				Cleanup();
			}
		}
		catch (Exception)
		{
		}
		Unsubscribe();
		base.OnRemoveBehavior();
	}

	private void MissileRemoved(int missileIndex)
	{
		_own.Remove(missileIndex);
	}

	private void Unsubscribe()
	{
		if (!_subscribed)
		{
			return;
		}
		try
		{
			if (Mission != null)
			{
				Mission.OnMissileRemovedEvent -= MissileRemoved;
			}
		}
		catch (Exception)
		{
		}
		_subscribed = false;
	}

	private void Cleanup()
	{
		if (_cleaned)
		{
			return;
		}
		_cleaned = true;
		foreach (Agent rider in new List<Agent>(_stowedAtrtSidearms.Keys)) RestoreAtrtSidearm(rider);
		for (int i = 0; i < _lights.Count; i++)
		{
			try
			{
				if (_lights[i].Light != null)
				{
					_lights[i].Light.SetVisibility(value: false);
				}
			}
			catch (Exception)
			{
			}
		}
		_bursts.Clear();
		_own.Clear();
		for (int j = 0; j < _list.Count; j++)
		{
			WalkerNativeControl.Release(ref _list[j].NativePathOwner);
		}
		_list.Clear();
		_walkers.Clear();
		_notWalker.Clear();
	}

	private void Scan()
	{
		Mission mission = Mission;
		if (mission == null)
		{
			return;
		}
		foreach (Agent agent2 in mission.Agents)
		{
			if (agent2 != null && agent2.IsMount && !_walkers.ContainsKey(agent2) && !_notWalker.Contains(agent2))
			{
				Track(agent2);
			}
		}
		if (_gunControl == null)
		{
			return;
		}
		for (int i = 0; i < _list.Count; i++)
		{
			Agent agent = ((_list[i].Mount != null) ? _list[i].Mount.RiderAgent : null);
			if (agent != null && agent.IsActive())
			{
				AmmoWatch(agent);
			}
		}
	}

	private Walker Track(Agent a)
	{
		string text = Match(a);
		if (text == null)
		{
			_notWalker.Add(a);
			return null;
		}
		Walker walker = new Walker();
		walker.Mount = a;
		walker.Id = text;
		walker.Next = _time + 1f + 0.5f * MBRandom.RandomFloat;
		_walkers[a] = walker;
		_list.Add(walker);
		_sWalkers++;
		if (_sWalkers <= 3 || _debug >= 2)
		{
			Log("AT-RT found: agent " + a.Index + " (" + text + ")" + ((a.RiderAgent != null) ? (" rider " + a.RiderAgent.Name + "#" + a.RiderAgent.Index) : " no rider"));
		}
		return walker;
	}

	private string Match(Agent a)
	{
		string text = null;
		string text2 = null;
		string text3 = null;
		try
		{
			if (a.Monster != null)
			{
				text = a.Monster.StringId;
			}
		}
		catch (Exception)
		{
		}
		try
		{
			ItemObject itemObject = null;
			if (a.SpawnEquipment != null)
			{
				itemObject = a.SpawnEquipment[EquipmentIndex.ArmorItemEndSlot].Item;
			}
			if (itemObject == null && a.RiderAgent != null && a.RiderAgent.SpawnEquipment != null)
			{
				itemObject = a.RiderAgent.SpawnEquipment[EquipmentIndex.ArmorItemEndSlot].Item;
			}
			if (itemObject != null)
			{
				text2 = itemObject.StringId;
				text3 = itemObject.MultiMeshName;
			}
		}
		catch (Exception)
		{
		}
		for (int i = 0; i < _prefixes.Length; i++)
		{
			string value = _prefixes[i];
			if (text != null && text.StartsWith(value, StringComparison.OrdinalIgnoreCase))
			{
				return "monster " + text;
			}
			if (text2 != null && text2.StartsWith(value, StringComparison.OrdinalIgnoreCase))
			{
				return "item " + text2;
			}
			if (text3 != null && text3.StartsWith(value, StringComparison.OrdinalIgnoreCase))
			{
				return "mesh " + text3;
			}
		}
		return null;
	}

	private Vec3 Muzzle(Walker w, out Vec3 nose)
	{
		Agent mount = w.Mount;
		MatrixFrame frame = mount.Frame;
		nose = frame.rotation.f;
		// Native recon walker: calibrate the muzzle on its own model, not the shared AT-ST bone fallback.
		if (mount.Monster?.StringId == "sw_atrt_light")
			return ToWorld(frame, V3(_s.Str("atrt.muzzle_model", null), new Vec3(0f, 1.52f, 1.68f)));
		if (WalkerRigBehavior.TryMuzzle(mount, out var pos, out var nose2))
		{
			nose = nose2;
			return pos;
		}
		Vec3 vec = ToWorld(frame, _muzzleModel);
		if (_muzzleMode != "bone" || w.BoneBad)
		{
			return vec;
		}
		try
		{
			MatrixFrame boneEntitialFrame = mount.GetBoneEntitialFrame(_muzzleBone, useBoneMapping: false);
			Vec3 local = boneEntitialFrame.origin + boneEntitialFrame.rotation.s * _muzzleLocal.x + boneEntitialFrame.rotation.f * _muzzleLocal.y + boneEntitialFrame.rotation.u * _muzzleLocal.z;
			Vec3 vec2 = ToWorld(frame, local);
			if (vec2.Distance(vec) <= _muzzleSanity)
			{
				return vec2;
			}
			w.BoneBad = true;
			_sBoneFallback++;
			Log("WARN AT-RT " + mount.Index + ": bone muzzle " + V(vec2) + " is " + F1(vec2.Distance(vec)) + " m from the frame estimate " + V(vec) + " - using the mount frame + muzzle_model for this walker (report this line: muzzle_local / muzzle_bone need fixing)");
		}
		catch (Exception ex)
		{
			w.BoneBad = true;
			_sBoneFallback++;
			Log("WARN AT-RT " + mount.Index + ": GetBoneEntitialFrame failed (" + ex.Message + "): mount frame used");
		}
		return vec;
	}

	internal static bool InArc(Vec3 nose, Vec3 d, float arcYaw, float arcUp, float arcDown)
	{
		Vec2 asVec = nose.AsVec2;
		if (asVec.LengthSquared < 1E-06f)
		{
			return true;
		}
		asVec.Normalize();
		Vec2 asVec2 = d.AsVec2;
		float length = asVec2.Length;
		if (length < 0.0001f)
		{
			return false;
		}
		asVec2 *= 1f / length;
		float num = (float)Math.Acos(Math.Max(-1f, Math.Min(1f, Vec2.DotProduct(asVec, asVec2)))) / (0.0174532924f);
		float num2 = (float)Math.Atan2(d.z, length) / (0.0174532924f);
		if (num <= arcYaw && num2 <= arcUp)
		{
			return num2 >= 0f - arcDown;
		}
		return false;
	}

	internal static Vec3 ClampToArc(Vec3 nose, Vec3 d, float arcYaw, float arcUp, float arcDown)
	{
		Vec2 asVec = nose.AsVec2;
		if (asVec.LengthSquared < 1E-06f)
		{
			return d;
		}
		asVec.Normalize();
		if (d.Length < 1E-05f)
		{
			return new Vec3(asVec.x, asVec.y);
		}
		Vec2 asVec2 = d.AsVec2;
		float length = asVec2.Length;
		float val = (float)Math.Atan2(d.z, Math.Max(length, 1E-05f)) / (0.0174532924f);
		float num = 0f;
		if (length > 0.0001f)
		{
			asVec2 *= 1f / length;
			float num2 = asVec.x * asVec2.y - asVec.y * asVec2.x;
			num = (float)Math.Acos(Math.Max(-1f, Math.Min(1f, Vec2.DotProduct(asVec, asVec2)))) / (0.0174532924f);
			if (num2 < 0f)
			{
				num = 0f - num;
			}
		}
		num = Math.Max(0f - arcYaw, Math.Min(arcYaw, num));
		val = Math.Max(0f - arcDown, Math.Min(arcUp, val));
		float num3 = (float)Math.Cos(num * (0.0174532924f));
		float num4 = (float)Math.Sin(num * (0.0174532924f));
		Vec2 vec = new Vec2(asVec.x * num3 - asVec.y * num4, asVec.x * num4 + asVec.y * num3);
		float num5 = (float)Math.Cos(val * (0.0174532924f));
		float z = (float)Math.Sin(val * (0.0174532924f));
		Vec3 result = new Vec3(vec.x * num5, vec.y * num5, z);
		result.Normalize();
		return result;
	}

	internal static Vec3 Lead(Vec3 muzzle, Vec3 target, Vec3 vel, float spd, float gravity)
	{
		float num = (target - muzzle).Length / Math.Max(1f, spd);
		Vec3 result = target + vel * num;
		result.z += 0.5f * gravity * num * num;
		return result;
	}

	private void AiGun(Walker w)
	{
		Agent mount = w.Mount;
		Agent riderAgent = mount.RiderAgent;
		Use(w);
		// Keep AT-RT locomotion entirely native; the cannon remains script driven.
		if (mount.Monster?.StringId == "sw_atrt_light") WalkerNativeControl.Release(ref w.NativePathOwner);
		else WalkerNativeControl.Navigate(Mission, riderAgent, mount, w.Target, _aiRange, _time, ref w.NativePathOwner, ref w.NativePathNext);
		if (riderAgent == null || !riderAgent.IsActive())
		{
			w.Left = 0;
			return;
		}
		bool flag = HoverHooks.AutoTurret(mount);
		if (riderAgent.IsMainAgent && !_playerAutofire && !flag)
		{
			w.Left = 0;
		}
		else if (riderAgent.Controller == AgentControllerType.Player && !_playerAutofire && !flag)
		{
			w.Left = 0;
		}
		else
		{
			if (_ammo == null && AmmoFor(riderAgent) == null)
			{
				return;
			}
			if (!_turretWithControls && w.Left <= 0 && _time >= w.Next && HoldsControls(riderAgent))
			{
				w.Next = _time + 2f;
				return;
			}
			if (_respectHoldFire && riderAgent.Formation != null && riderAgent.Formation.FiringOrder.OrderEnum == FiringOrder.RangedWeaponUsageOrderEnum.HoldYourFire)
			{
				w.Left = 0;
				return;
			}
			if (w.Left <= 0)
			{
				if (_time < w.Next)
				{
					return;
				}
				if (_time >= w.Retarget || w.Target == null || !w.Target.IsActive())
				{
					w.Retarget = _time + _aiRetarget;
					w.Target = PickTarget(w, riderAgent);
				}
				AtstHooks.NoteTarget(mount, w.Target);
				if (w.Target == null)
				{
					w.Next = _time + _aiRetarget;
					_sNoTarget++;
					return;
				}
				w.Left = _aiBurst;
				w.NextShot = _time;
				w.Bursts++;
			}
			if (_time < w.NextShot)
			{
				return;
			}
			Agent target = w.Target;
			if (target == null || !target.IsActive())
			{
				w.Left = 0;
				w.Next = _time + 0.3f;
				return;
			}
			Vec3 vec = Muzzle(w, out var nose);
			Vec3 vec2 = Lead(vec, Chest(target), target.Velocity, _speed, 9.806f);
			if (!InArc(nose, vec2 - vec, _arcYaw + 3f, _arcUp + 3f, _arcDown + 3f))
			{
				w.Left = 0;
				w.Next = _time + 0.3f;
				w.Target = null;
				AtstHooks.NoteTarget(mount, null);
				return;
			}
			bool rocket = _aiRockets && _rocketAmmo != null && w.Left == _aiBurst && w.Bursts % Math.Max(1, (int)(_aiRocketCooldown / Math.Max(0.1f, _aiCooldown))) == 0;
			if (!AtstHooks.HeadOn(mount, vec2))
			{
				w.NextShot = _time + 0.1f;
				return;
			}
			AtstHooks.NoteTarget(mount, target);
			FireAt(riderAgent, w, vec2, rocket, player: false);
			w.Left--;
			w.NextShot = _time + _aiGap;
			if (w.Left <= 0)
			{
				w.Next = _time + _aiCooldown * (0.85f + 0.3f * MBRandom.RandomFloat);
			}
		}
	}

	private Agent PickTarget(Walker w, Agent rider)
	{
		Mission mission = Mission;
		Vec3 vec = Muzzle(w, out var nose);
		_near.Clear();
		mission.GetNearbyEnemyAgents(w.Mount.Position.AsVec2, _aiRange, rider.Team, _near);
		_cand.Clear();
		for (int i = 0; i < _near.Count; i++)
		{
			Agent agent = _near[i];
			if (agent != null && agent.IsActive() && !agent.IsMount)
			{
				Vec3 d = Chest(agent) - vec;
				float length = d.Length;
				if (!(length > _aiRange) && !(length < _aiMinRange) && InArc(nose, d, _arcYaw, _arcUp, _arcDown))
				{
					_cand.Add(new KeyValuePair<float, Agent>(length, agent));
				}
			}
		}
		if (_cand.Count == 0)
		{
			return null;
		}
		_cand.Sort(CompareDist);
		for (int j = 0; j < _cand.Count && j < 10; j++)
		{
			Agent value = _cand[j].Value;
			Vec3 vec2 = Chest(value);
			if (Blocked(mission, vec + Dir(vec2 - vec) * 0.6f, vec2))
			{
				_sBlocked++;
				continue;
			}
			if (_friendlyCheck && FriendInWay(mission, rider, vec, vec2, value))
			{
				_sFriendBlocked++;
				continue;
			}
			return value;
		}
		return null;
	}

	private static int CompareDist(KeyValuePair<float, Agent> a, KeyValuePair<float, Agent> b)
	{
		return a.Key.CompareTo(b.Key);
	}

	private bool HoldsControls(Agent rider)
	{
		if (_gunControl == null)
		{
			return false;
		}
		try
		{
			for (int i = 0; i < 4; i++)
			{
				MissionWeapon missionWeapon = rider.Equipment[(EquipmentIndex)i];
				if (!missionWeapon.IsEmpty && missionWeapon.Item == _gunControl)
				{
					return true;
				}
			}
		}
		catch (Exception)
		{
		}
		return false;
	}

	private bool FriendInWay(Mission m, Agent rider, Vec3 from, Vec3 to, Agent target)
	{
		try
		{
			Vec3 sourcePoint = from + Dir(to - from) * 0.4f;
			Agent agent = m.RayCastForClosestAgent(sourcePoint, to, rider.Index, 0.35f, out var _);
			if (agent == null || agent == target || (target.MountAgent != null && agent == target.MountAgent))
			{
				return false;
			}
			if (agent.Team != null && rider.Team != null && agent.Team.IsEnemyOf(rider.Team))
			{
				return false;
			}
			return true;
		}
		catch (Exception)
		{
			return false;
		}
	}

	private Vec3 AimPoint(Agent shooter, Agent mount, Vec3 from, Vec3 dir)
	{
		Vec3 targetPoint = from + dir * _aimRange;
		float num = _aimRange;
		try
		{
			Agent agent = Mission.RayCastForClosestAgent(from + dir * 0.5f, targetPoint, shooter.Index, 0.2f, out var collisionDistance);
			if (agent != null && agent != mount && collisionDistance + 0.5f < num)
			{
				num = collisionDistance + 0.5f;
			}
		}
		catch (Exception)
		{
		}
		try
		{
			if (Mission.Scene.RayCastForClosestEntityOrTerrain(from, targetPoint, out float collisionDistance2, out Vec3 _, 0.01f, BodyFlags.CommonCollisionExcludeFlagsForCombat) && collisionDistance2 < num)
			{
				num = collisionDistance2;
			}
		}
		catch (Exception)
		{
		}
		return from + dir * num;
	}

	private void QueueWreck(Agent dead, Agent killer)
	{
		_sWrecks++;
		if (_wreckOn)
		{
			UseMount(dead);
			Wreck wreck = new Wreck();
			wreck.Agent = dead.Index;
			Vec3 position = dead.Position;
			position.z += _wreckHeight * AtstHooks.SizeOf(dead);
			wreck.Pos = position;
			Agent agent = ((killer == dead) ? null : killer);
			if (agent != null && agent.IsMount && agent.RiderAgent != null)
			{
				agent = agent.RiderAgent;
			}
			wreck.Owner = agent;
			wreck.Rider = dead.RiderAgent;
			wreck.Due = _time + _wreckDelay;
			_wrecks.Add(wreck);
			if (_sWrecks <= 5 || _debug >= 2)
			{
				Log("AT-RT " + dead.Index + " destroyed, killer " + ((killer != null) ? (killer.Name + "#" + killer.Index) : "-") + ": wreck blast in " + F1(_wreckDelay) + " s at " + V(position));
			}
		}
	}

	private void Wrecks()
	{
		_dueW.Clear();
		for (int num = _wrecks.Count - 1; num >= 0; num--)
		{
			if (_wrecks[num].Due <= _time)
			{
				_dueW.Add(_wrecks[num]);
				_wrecks.RemoveAt(num);
			}
		}
		for (int i = 0; i < _dueW.Count; i++)
		{
			Wreck wreck = _dueW[i];
			UseWreck(wreck.Agent);
			try
			{
				if (!_explLooked)
				{
					_explLooked = true;
					_expl = Mission.GetMissionBehavior<ExplosiveBehavior>();
					if (_expl == null)
					{
						Log("WARN ExplosiveBehavior is not in this mission: no wreck blasts");
					}
				}
				if (_expl == null)
				{
					_sWreckFailed++;
					continue;
				}
				Agent agent = wreck.Owner;
				bool flag = false;
				try
				{
					flag = agent?.IsActive() ?? false;
				}
				catch (Exception)
				{
				}
				if (!flag)
				{
					agent = null;
				}
				Agent noDamage = null;
				if (!_wreckRiders && wreck.Rider != null)
				{
					try
					{
						if (wreck.Rider.IsActive())
						{
							noDamage = wreck.Rider;
						}
					}
					catch (Exception)
					{
					}
				}
				if (_expl.ExplodeLike(_wreckLike, "atrt_wreck(" + _wreckLike + ")", wreck.Pos, agent, noDamage, _wreckRadius, _wreckDamage, _wreckMin, _wreckKnockdown, _wreckKnockback, _wreckFriendly, _wreckSelf, out var why))
				{
					_sWreckBlasts++;
					if (_sWreckBlasts <= 5 || _debug >= 2)
					{
						Log("EXPLOSION AT-RT " + wreck.Agent + " at " + V(wreck.Pos) + ", owner " + ((agent != null) ? (agent.Name + "#" + agent.Index) : "-") + " (victims: BLAST atrt_wreck line in sw_explosives.log)");
					}
				}
				else
				{
					_sWreckFailed++;
					if (_sWreckFailed <= 5)
					{
						Log("wreck blast for AT-RT " + wreck.Agent + " NOT fired: " + why);
					}
				}
			}
			catch (Exception ex3)
			{
				_sWreckFailed++;
				if (_sWreckFailed <= 5)
				{
					Log("wreck blast error: " + ex3.Message);
				}
			}
		}
		_dueW.Clear();
	}

	private void AmmoWatch(Agent r)
	{
		int num = -1;
		int num2 = -1;
		int num3 = -1;
		for (int i = 0; i < 4; i++)
		{
			MissionWeapon missionWeapon = r.Equipment[(EquipmentIndex)i];
			if (missionWeapon.IsEmpty)
			{
				if (num3 < 0)
				{
					num3 = i;
				}
			}
			else if (missionWeapon.Item == _gunControl)
			{
				num = i;
			}
			else if (_charge != null && missionWeapon.Item == _charge)
			{
				num2 = i;
			}
		}
		if (num < 0)
		{
			return;
		}
		int num4 = 0;
		try
		{
			num4 = r.Equipment.GetAmmoAmount((EquipmentIndex)num) + r.Equipment[(EquipmentIndex)num].Ammo;
		}
		catch (Exception)
		{
		}
		if (!_diagDone.Contains(r) && _debug >= 1)
		{
			_diagDone.Add(r);
			Log("DIAG " + (r.IsMainAgent ? "PLAYER " : "") + r.Name + "#" + r.Index + " controls in slot " + num + ", ammo for them " + num4 + " | " + Slots(r));
		}
		if (num4 > 0 || !_refill || _charge == null)
		{
			return;
		}
		try
		{
			if (num2 >= 0)
			{
				r.SetWeaponAmountInSlot((EquipmentIndex)num2, _refillAmount, enforcePrimaryItem: false);
			}
			else
			{
				if (num3 < 0)
				{
					return;
				}
				MissionWeapon weapon = new MissionWeapon(_charge, null, null, _refillAmount);
				r.EquipWeaponWithNewEntity((EquipmentIndex)num3, ref weapon);
			}
			_sRefills++;
			int num5 = r.Equipment.GetAmmoAmount((EquipmentIndex)num) + r.Equipment[(EquipmentIndex)num].Ammo;
			if (_sRefills <= 4 || _debug >= 2)
			{
				Log("ammo refill for " + r.Name + "#" + r.Index + ": charge " + ((num2 >= 0) ? ("slot " + num2 + " set to ") : ("added to free slot " + num3 + ", ")) + _refillAmount + " -> ammo for the controls now " + num5);
			}
		}
		catch (Exception ex2)
		{
			_refill = false;
			Log("WARN ammo refill failed (" + ex2.Message + "): refill off for this battle");
		}
	}

	private static string Slots(Agent r)
	{
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < 5; i++)
		{
			MissionWeapon missionWeapon = r.Equipment[(EquipmentIndex)i];
			stringBuilder.Append(i).Append(':');
			if (missionWeapon.IsEmpty || missionWeapon.Item == null)
			{
				stringBuilder.Append("empty  ");
				continue;
			}
			WeaponComponentData currentUsageItem = missionWeapon.CurrentUsageItem;
			stringBuilder.Append(missionWeapon.Item.StringId).Append(" (").Append((currentUsageItem != null) ? currentUsageItem.WeaponClass.ToString() : "?");
			if (currentUsageItem != null && currentUsageItem.IsRangedWeapon)
			{
				stringBuilder.Append(" ammo class ").Append(currentUsageItem.AmmoClass.ToString()).Append(" loaded ")
					.Append(missionWeapon.Ammo);
			}
			stringBuilder.Append(" amount ").Append(missionWeapon.Amount).Append('/')
				.Append(missionWeapon.ModifiedMaxAmount)
				.Append(")  ");
		}
		return stringBuilder.ToString();
	}

	private void PlayerInput()
	{
		Mission mission = Mission;
		Agent agent = mission?.MainAgent;
		bool flag = false;
		try
		{
			flag = WalkerNativeControl.AttackDown(mission);
		}
		catch (Exception)
		{
		}
		bool flag2 = _attackWasDown && !flag;
		_attackWasDown = flag;
		if (agent == null || !agent.IsActive() || agent.IsAIControlled || agent.MountAgent == null || _gunControl == null)
		{
			_releaseT = -10f;
			return;
		}
		if (!_walkers.TryGetValue(agent.MountAgent, out var value))
		{
			_releaseT = -10f;
			return;
		}
		Use(value);
		if (!WalkerNativeControl.CanDriveGun(agent, _gunControl))
		{
			_releaseT = -10f;
			return;
		}
		if (flag2)
		{
			_releaseT = _time;
		}
		if (_releaseT < 0f)
		{
			return;
		}
		bool flag3 = _lastEngineShotT >= _releaseT - 0.05f;
		if ((_inputFire == "auto") & flag3)
		{
			_releaseT = -10f;
		}
		else
		{
			if (_inputFire == "auto" && _time - _releaseT < _inputWait)
			{
				return;
			}
			_releaseT = -10f;
			if (!(_time - _lastInputT < _inputCooldown))
			{
				_lastInputT = _time;
				CameraRay(agent, out var from, out var dir);
				Vec3 vec = AimPoint(agent, agent.MountAgent, from, dir);
				FireAt(agent, value, vec, rocket: false, player: true);
				_sInputBursts++;
				if (_playerBurst > 1)
				{
					Burst burst = new Burst();
					burst.Shooter = agent;
					burst.W = value;
					burst.Rocket = false;
					burst.Left = _playerBurst - 1;
					burst.NextShot = _time + _playerGap;
					burst.Aim = vec;
					_bursts.Add(burst);
				}
				if (_sInputBursts <= 2 || _debug >= 2)
				{
					Log("player input burst (" + ((_inputFire == "always") ? "always" : ("no engine shot within " + F1(_inputWait) + " s")) + ") from AT-RT " + value.Mount.Index + " -> " + V(vec));
				}
			}
		}
	}

	private static void CameraRay(Agent p, out Vec3 from, out Vec3 dir)
	{
		try
		{
			if (ScreenManager.TopScreen is MissionScreen missionScreen && missionScreen.CombatCamera != null)
			{
				from = missionScreen.CombatCamera.Position;
				dir = missionScreen.CombatCamera.Direction;
				if (dir.LengthSquared > 1E-06f)
				{
					dir.Normalize();
					from += dir * 1f;
					return;
				}
			}
		}
		catch (Exception)
		{
		}
		from = p.GetEyeGlobalPosition();
		dir = p.LookDirection;
		if (dir.LengthSquared < 1E-06f)
		{
			dir = ((p.MountAgent != null) ? p.MountAgent.Frame.rotation.f : new Vec3(0f, 1f));
		}
		dir.Normalize();
	}

	private void HandleCharge(Mission.Missile charge)
	{
		if (charge == null)
		{
			_sNullMissile++;
		}
		else
		{
			if (_original == "keep")
			{
				return;
			}
			if (_original == "remove")
			{
				try
				{
					int index = charge.Index;
					Mission.RemoveMissileAsClient(index);
					_sChargesRemoved++;
					return;
				}
				catch (Exception ex)
				{
					Log("WARN RemoveMissileAsClient failed (" + ex.Message + "): falling back to sink for this session");
					_original = "sink";
				}
			}
			charge.SetVelocity(new Vec3(0f, 0f, 0f - Math.Abs(_sinkSpeed)));
			_sChargesSunk++;
		}
	}

	private void FireAt(Agent shooter, Walker w, Vec3 aimPoint, bool rocket, bool player)
	{
		Mission mission = Mission;
		Use(w);
		if (Gate(w, rocket, player))
		{
			return;
		}
		ItemObject itemObject = (rocket ? _rocketAmmo : AmmoFor(shooter));
		if (itemObject == null)
		{
			return;
		}
		Vec3 pos = Muzzle(w, out var nose);
		float num = (rocket ? _rocketSpeed : _speed);
		bool num2 = player && !rocket && HoverHooks.SideGuns(w.Mount, w.Shots, ref pos, ref nose);
		float yaw = _arcYaw;
		float up = _arcUp;
		float down = _arcDown;
		if (num2)
		{
			HoverHooks.SideArc(w.Mount, ref yaw, ref up, ref down);
		}
		if (player)
		{
			aimPoint = Lead(pos, aimPoint, Vec3.Zero, num, 9.806f);
		}
		Vec3 vec = aimPoint - pos;
		if (vec.LengthSquared < 0.0001f)
		{
			vec = nose;
		}
		vec.Normalize();
		if (!InArc(nose, vec, yaw, up, down))
		{
			if (player && _outOfArc == "block")
			{
				_sOutOfArcBlocked++;
				return;
			}
			if (!player || _outOfArc == "clamp")
			{
				vec = ClampToArc(nose, vec, yaw, up, down);
				_sClamped++;
			}
		}
		if (!rocket && _spread > 0f)
		{
			vec = Spread(vec, player && w.Mount.Monster?.StringId == "sw_atrt_light" ? 0.15f : _spread);
		}
		Vec3 vec2 = pos + vec * (_muzzleForward * AtstHooks.SizeOf(w.Mount)) + TwinShift(w, vec);
		Mat3 identity = Mat3.Identity;
		identity.f = vec;
		identity.u = Vec3.Up;
		identity.Orthonormalize();
		Banner banner = null;
		try
		{
			if (shooter.Origin != null)
			{
				banner = shooter.Origin.Banner;
			}
		}
		catch (Exception)
		{
		}
		MissionWeapon missileWeapon = new MissionWeapon(itemObject, null, banner, 1);
		Mission.Missile missile = mission.AddCustomMissile(shooter, missileWeapon, vec2, vec, identity, num, num, addRigidBody: false, null);
		if (missile == null)
		{
			Log("WARN AddCustomMissile returned null (AT-RT " + w.Mount.Index + ")");
			return;
		}
		Own own = new Own();
		own.Shooter = shooter;
		own.Rocket = rocket;
		own.Player = player;
		own.Time = _time;
		_own[missile.Index] = own;
		w.Shots++;
		if (rocket)
		{
			_sRockets++;
		}
		else if (player)
		{
			_sPlayerShots++;
		}
		else
		{
			_sAiShots++;
		}
		int num3 = ((rocket && _rocketSoundId >= 0) ? _rocketSoundId : _soundId);
		if (num3 >= 0)
		{
			mission.MakeSound(num3, vec2, soundCanBePredicted: false, isReliable: true, -1, -1);
		}
		if (!rocket)
		{
			_lastShotT = _time;
			_lastShotPos = vec2;
			_echoPending = _echoId >= 0;
		}
		MuzzleFx(vec2, vec, itemObject);
		if (_debug >= 2 || (w.Shots <= 2 && _debug >= 1))
		{
			Log((player ? "player" : "AI") + " " + (rocket ? "rocket" : "bolt") + " from AT-RT " + w.Mount.Index + " by " + shooter.Name + "#" + shooter.Index + " muzzle " + V(vec2) + " dir " + V(vec) + " -> " + V(aimPoint) + " (" + F1((aimPoint - vec2).Length) + " m) missile " + missile.Index + ((w.Shots == 2 && _debug < 2) ? "  (further shots counted in the summary)" : ""));
		}
	}

	private ItemObject AmmoFor(Agent shooter)
	{
		if (_ammoByCulture.Count > 0)
		{
			try
			{
				BasicCharacterObject character = shooter.Character;
				if (character != null && character.Culture != null && _ammoByCulture.TryGetValue(character.Culture.StringId, out var value))
				{
					return value;
				}
			}
			catch (Exception)
			{
			}
		}
		return _ammo;
	}

	private void RocketBlast(Own o, Vec3 pos)
	{
		if (!_explLooked)
		{
			_explLooked = true;
			_expl = Mission.GetMissionBehavior<ExplosiveBehavior>();
			if (_expl == null)
			{
				Log("WARN ExplosiveBehavior is not in this mission: rockets cannot explode");
			}
		}
		if (_expl != null && !string.IsNullOrEmpty(_rocketBlast) && !(_rocketBlast == "-"))
		{
			Agent owner = ((o.Shooter != null && o.Shooter.IsActive()) ? o.Shooter : null);
			if (_expl.ExplodeLike(_rocketBlast, "atrt_rocket", pos, owner, null, _rocketRadius, _rocketDamage, _rocketMin, 0f, _rocketRadius * 0.6f, friendly: false, self: false, out var why))
			{
				_sBlasts++;
			}
			else
			{
				Log("WARN rocket blast failed: " + why);
			}
		}
	}

	private void MuzzleFx(Vec3 pos, Vec3 dir, ItemObject ammo)
	{
		if (_fxThisFrame >= _maxFxPerFrame)
		{
			return;
		}
		Scene scene = Mission.Scene;
		if (scene == null)
		{
			return;
		}
		try
		{
			if (scene.LastFinalRenderCameraPosition.DistanceSquared(pos) > _fxDistance * _fxDistance)
			{
				return;
			}
		}
		catch (Exception)
		{
		}
		_fxThisFrame++;
		MatrixFrame identity = MatrixFrame.Identity;
		identity.origin = pos;
		identity.rotation.f = dir;
		identity.rotation.u = Vec3.Up;
		identity.rotation.Orthonormalize();
		if (_psysId >= 0)
		{
			try
			{
				scene.CreateBurstParticle(_psysId, identity);
			}
			catch (Exception)
			{
				_psysId = -1;
			}
		}
		if (!_lightOn || _lightPool <= 0)
		{
			return;
		}
		PooledLight pooledLight;
		if (_lights.Count < _lightPool)
		{
			pooledLight = new PooledLight();
			pooledLight.Entity = GameEntity.CreateEmpty(scene, isModifiableFromEditor: false, createPhysics: false, callScriptCallbacks: false);
			pooledLight.Light = Light.CreatePointLight(_lightRadius);
			if (pooledLight.Entity == null || pooledLight.Light == null)
			{
				_lightPool = _lights.Count;
				return;
			}
			pooledLight.Light.SetShadowType(Light.ShadowType.NoShadow);
			pooledLight.Entity.AddLight(pooledLight.Light);
			_lights.Add(pooledLight);
		}
		else
		{
			pooledLight = _lights[_nextLight];
			_nextLight = (_nextLight + 1) % _lights.Count;
		}
		MatrixFrame frame = MatrixFrame.Identity;
		frame.origin = pos;
		pooledLight.Entity.SetGlobalFrame(in frame);
		pooledLight.Light.Radius = _lightRadius;
		pooledLight.Light.LightColor = ((ammo != null && ammo.StringId.IndexOf("red", StringComparison.OrdinalIgnoreCase) >= 0) ? _lightRgbRed : _lightRgbBlue);
		pooledLight.Light.Intensity = _lightIntensity;
		pooledLight.Light.SetVisibility(value: true);
		pooledLight.Until = _time + _lightTime;
		pooledLight.On = true;
	}

	private void TickLights()
	{
		for (int i = 0; i < _lights.Count; i++)
		{
			PooledLight pooledLight = _lights[i];
			if (pooledLight.On && _time >= pooledLight.Until)
			{
				pooledLight.On = false;
				try
				{
					pooledLight.Light.SetVisibility(value: false);
				}
				catch (Exception)
				{
				}
			}
		}
	}

	private void Summary(string when)
	{
		Log("summary (" + when + "): AT-RTs " + _sWalkers + " (now " + _list.Count + "), AI bolts " + _sAiShots + ", player bolts " + _sPlayerShots + ", rockets " + _sRockets + ", blasts " + _sBlasts + ", own hits on agents " + _sHits + " (damage " + _sDamage + ", per hit " + ((_sHits - _sNoDamage > 0) ? F1((float)_sDamage / (float)(_sHits - _sNoDamage)) : "-") + ", no damage value " + _sNoDamage + "), wrecks " + _sWrecks + " (blasts " + _sWreckBlasts + ", failed " + _sWreckFailed + "), player input bursts " + _sInputBursts + ", ammo refills " + _sRefills + ", gun-control charges " + _sCharges + " (sunk " + _sChargesSunk + ", removed " + _sChargesRemoved + ", not found " + _sNullMissile + ", not on an AT-RT " + _sOffWalker + "), no-target waits " + _sNoTarget + ", blocked lines " + _sBlocked + ", friend in the way " + _sFriendBlocked + ", clamped to arc " + _sClamped + ", out-of-arc blocked " + _sOutOfArcBlocked + ", bone fallbacks " + _sBoneFallback);
	}

	private static Vec3 Chest(Agent a)
	{
		try
		{
			return a.GetChestGlobalPosition();
		}
		catch (Exception)
		{
			Vec3 position = a.Position;
			position.z += 1.2f;
			return position;
		}
	}

	private static bool Blocked(Mission m, Vec3 from, Vec3 to)
	{
		try
		{
			float num = from.Distance(to);
			if (num < 0.5f)
			{
				return false;
			}
			if (m.Scene.RayCastForClosestEntityOrTerrain(from, to, out float collisionDistance, out Vec3 _, 0.01f, BodyFlags.CommonCollisionExcludeFlags))
			{
				return collisionDistance < num - 1f;
			}
		}
		catch (Exception)
		{
		}
		return false;
	}

	internal static Vec3 ToWorld(MatrixFrame fr, Vec3 local)
	{
		return fr.origin + fr.rotation.s * local.x + fr.rotation.f * local.y + fr.rotation.u * local.z;
	}

	private static Vec3 Dir(Vec3 d)
	{
		if (d.LengthSquared < 1E-08f)
		{
			return new Vec3(0f, 1f);
		}
		d.Normalize();
		return d;
	}

	private static Vec3 Spread(Vec3 dir, float deg)
	{
		float num = deg * (0.0174532924f);
		Vec3 vec = Vec3.CrossProduct(dir, Vec3.Up);
		if (vec.LengthSquared < 0.0001f)
		{
			vec = new Vec3(1f);
		}
		else
		{
			vec.Normalize();
		}
		Vec3 vec2 = Vec3.CrossProduct(vec, dir);
		Vec3 result = dir + vec * (num * (MBRandom.RandomFloat * 2f - 1f)) + vec2 * (num * (MBRandom.RandomFloat * 2f - 1f));
		result.Normalize();
		return result;
	}

	internal static string[] Names(string v)
	{
		if (string.IsNullOrEmpty(v))
		{
			return new string[0];
		}
		List<string> list = new List<string>();
		string[] array = v.Split(new char[3] { ',', ';', '|' }, StringSplitOptions.RemoveEmptyEntries);
		for (int i = 0; i < array.Length; i++)
		{
			string text = array[i].Trim();
			if (text.Length > 0)
			{
				list.Add(text);
			}
		}
		return list.ToArray();
	}

	internal static Vec3 V3(string v, Vec3 d)
	{
		if (string.IsNullOrEmpty(v))
		{
			return d;
		}
		string[] array = v.Split(new char[1] { ',' });
		if (array.Length < 3)
		{
			return d;
		}
		if (!float.TryParse(array[0].Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out var result))
		{
			return d;
		}
		if (!float.TryParse(array[1].Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out var result2))
		{
			return d;
		}
		if (!float.TryParse(array[2].Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out var result3))
		{
			return d;
		}
		return new Vec3(result, result2, result3);
	}

	private static string F0(float v)
	{
		return v.ToString("0", CultureInfo.InvariantCulture);
	}

	private static string F1(float v)
	{
		return v.ToString("0.0", CultureInfo.InvariantCulture);
	}

	private static string V(Vec3 v)
	{
		return F1(v.x) + "," + F1(v.y) + "," + F1(v.z);
	}

	private void LoadProfiles(Settings s)
	{
		try
		{
			_base = Snapshot();
			_aiRocketsBase = _aiRockets;
			_cur = null;
			string[] array = Names(s.Str("profiles", ""));
			for (int i = 0; i < array.Length; i++)
			{
				string text = array[i].Trim();
				if (text.Length == 0)
				{
					continue;
				}
				string text2 = text + ".";
				Prof prof = Snapshot();
				prof.Id = text;
				prof.Name = s.Str(text2 + "name", text);
				prof.Match = Names(s.Str(text2 + "match", ""));
				if (prof.Match.Length == 0)
				{
					Log("WARN profile '" + text + "': no " + text2 + "match line - ignored");
					continue;
				}
				string text3 = s.Str(text2 + "ammo", null);
				if (text3 != null)
				{
					ItemObject itemObject = Item(text3, text2 + "ammo");
					if (itemObject != null)
					{
						prof.Ammo = itemObject;
					}
				}
				string text4 = s.Str(text2 + "ammo_by_culture", null);
				if (text4 != null)
				{
					prof.AmmoByCulture = new Dictionary<string, ItemObject>(StringComparer.OrdinalIgnoreCase);
					string[] array2 = Names(text4);
					foreach (string text5 in array2)
					{
						int num = text5.IndexOf(':');
						if (num > 0)
						{
							ItemObject itemObject2 = Item(text5.Substring(num + 1).Trim(), text2 + "ammo_by_culture");
							if (itemObject2 != null)
							{
								prof.AmmoByCulture[text5.Substring(0, num).Trim().Replace("Culture.", "")] = itemObject2;
							}
						}
					}
				}
				prof.Speed = Math.Max(10f, s.F(text2 + "speed", prof.Speed));
				prof.Spread = s.F(text2 + "spread", prof.Spread);
				prof.ArcYaw = s.F(text2 + "arc_yaw", prof.ArcYaw);
				prof.ArcUp = s.F(text2 + "arc_up", prof.ArcUp);
				prof.ArcDown = s.F(text2 + "arc_down", prof.ArcDown);
				prof.AiBurst = Math.Max(1, (int)s.F(text2 + "ai_burst", prof.AiBurst));
				prof.AiGap = Math.Max(0.03f, s.F(text2 + "ai_gap", prof.AiGap));
				prof.AiCooldown = Math.Max(0.1f, s.F(text2 + "ai_cooldown", prof.AiCooldown));
				prof.AiRange = s.F(text2 + "ai_range", prof.AiRange);
				prof.AiMinRange = s.F(text2 + "ai_min_range", prof.AiMinRange);
				prof.PlayerBurst = Math.Max(1, (int)s.F(text2 + "player_burst", prof.PlayerBurst));
				prof.PlayerGap = Math.Max(0.03f, s.F(text2 + "player_gap", prof.PlayerGap));
				prof.PlayerCooldown = Math.Max(0f, s.F(text2 + "player_cooldown", 0f));
				prof.MuzzleForward = s.F(text2 + "muzzle_forward", prof.MuzzleForward);
				prof.Twin = s.F(text2 + "twin", 0f);
				prof.Rockets = s.B(text2 + "rockets", def: false);
				string text6 = s.Str(text2 + "sound", null);
				string text7 = s.Str(text2 + "echo", null);
				if (text6 != null)
				{
					prof.SoundId = Ev(text6);
				}
				if (text7 != null)
				{
					prof.EchoId = Ev(text7);
				}
				prof.WreckLike = s.Str(text2 + "explode_like", prof.WreckLike);
				prof.WreckDelay = Math.Max(0f, s.F(text2 + "explode_delay", prof.WreckDelay));
				prof.WreckRadius = s.F(text2 + "explode_radius", prof.WreckRadius);
				prof.WreckDamage = s.F(text2 + "explode_damage", prof.WreckDamage);
				prof.WreckMin = s.F(text2 + "explode_min_damage", prof.WreckMin);
				prof.WreckKnockdown = s.F(text2 + "explode_knockdown_radius", prof.WreckKnockdown);
				prof.WreckKnockback = s.F(text2 + "explode_knockback_radius", prof.WreckKnockback);
				prof.WreckHeight = s.F(text2 + "explode_height", prof.WreckHeight);
				_profs.Add(prof);
				Log("gun profile '" + text + "' (" + prof.Name + "): match " + string.Join("|", prof.Match) + " | ammo " + ((prof.Ammo != null) ? prof.Ammo.StringId : "MISSING") + ", by culture " + prof.AmmoByCulture.Count + " | speed " + F0(prof.Speed) + " spread " + F1(prof.Spread) + " | twin " + ((prof.Twin > 0f) ? (prof.Twin.ToString("0.00", CultureInfo.InvariantCulture) + " m") : "no") + " | AI burst " + prof.AiBurst + " gap " + prof.AiGap.ToString("0.00", CultureInfo.InvariantCulture) + " cooldown " + F1(prof.AiCooldown) + " range " + F0(prof.AiMinRange) + "-" + F0(prof.AiRange) + " | player burst " + prof.PlayerBurst + " gap " + prof.PlayerGap.ToString("0.00", CultureInfo.InvariantCulture) + " cooldown " + F1(prof.PlayerCooldown) + " | arc yaw " + F0(prof.ArcYaw) + " up " + F0(prof.ArcUp) + " down " + F0(prof.ArcDown) + " | sound " + prof.SoundId + " echo " + prof.EchoId + " | rockets " + (prof.Rockets ? "as the file says" : "OFF") + " | wreck r " + F1(prof.WreckRadius) + " dmg " + F0(prof.WreckDamage) + "/" + F0(prof.WreckMin));
			}
		}
		catch (Exception ex)
		{
			_profBroken = true;
			_profs.Clear();
			Log("WARN gun profiles not read (" + ex.GetType().Name + " " + ex.Message + "): every walker uses the general numbers");
		}
	}

	private Prof Snapshot()
	{
		Prof prof = new Prof();
		prof.Ammo = _ammo;
		foreach (KeyValuePair<string, ItemObject> item in _ammoByCulture)
		{
			prof.AmmoByCulture[item.Key] = item.Value;
		}
		prof.Speed = _speed;
		prof.Spread = _spread;
		prof.ArcYaw = _arcYaw;
		prof.ArcUp = _arcUp;
		prof.ArcDown = _arcDown;
		prof.AiBurst = _aiBurst;
		prof.AiGap = _aiGap;
		prof.AiCooldown = _aiCooldown;
		prof.AiRange = _aiRange;
		prof.AiMinRange = _aiMinRange;
		prof.PlayerBurst = _playerBurst;
		prof.PlayerGap = _playerGap;
		prof.MuzzleForward = _muzzleForward;
		prof.SoundId = _soundId;
		prof.EchoId = _echoId;
		prof.Rockets = true;
		prof.WreckLike = _wreckLike;
		prof.WreckRadius = _wreckRadius;
		prof.WreckDamage = _wreckDamage;
		prof.WreckMin = _wreckMin;
		prof.WreckKnockdown = _wreckKnockdown;
		prof.WreckKnockback = _wreckKnockback;
		prof.WreckHeight = _wreckHeight;
		prof.WreckDelay = _wreckDelay;
		return prof;
	}

	private void Apply(Prof p)
	{
		Prof prof = ((p != null) ? p : _base);
		if (prof == null)
		{
			return;
		}
		_ammo = prof.Ammo;
		_ammoByCulture.Clear();
		foreach (KeyValuePair<string, ItemObject> item in prof.AmmoByCulture)
		{
			_ammoByCulture[item.Key] = item.Value;
		}
		_speed = prof.Speed;
		_spread = prof.Spread;
		_arcYaw = prof.ArcYaw;
		_arcUp = prof.ArcUp;
		_arcDown = prof.ArcDown;
		_aiBurst = prof.AiBurst;
		_aiGap = prof.AiGap;
		_aiCooldown = prof.AiCooldown;
		_aiRange = prof.AiRange;
		_aiMinRange = prof.AiMinRange;
		_playerBurst = prof.PlayerBurst;
		_playerGap = prof.PlayerGap;
		_muzzleForward = prof.MuzzleForward;
		_soundId = prof.SoundId;
		_echoId = prof.EchoId;
		_aiRockets = _aiRocketsBase && prof.Rockets;
		_wreckLike = prof.WreckLike;
		_wreckRadius = prof.WreckRadius;
		_wreckDamage = prof.WreckDamage;
		_wreckMin = prof.WreckMin;
		_wreckKnockdown = prof.WreckKnockdown;
		_wreckKnockback = prof.WreckKnockback;
		_wreckHeight = prof.WreckHeight;
		_wreckDelay = prof.WreckDelay;
		_cur = p;
	}

	private ProfState StateOf(Agent mount)
	{
		if (mount == null)
		{
			return null;
		}
		if (_profByMount.TryGetValue(mount, out var value))
		{
			return value;
		}
		value = new ProfState();
		string text = null;
		string text2 = null;
		try
		{
			if (mount.Monster != null)
			{
				text = mount.Monster.StringId;
			}
		}
		catch (Exception)
		{
		}
		try
		{
			ItemObject itemObject = null;
			if (mount.SpawnEquipment != null)
			{
				itemObject = mount.SpawnEquipment[EquipmentIndex.ArmorItemEndSlot].Item;
			}
			if (itemObject == null && mount.RiderAgent != null && mount.RiderAgent.SpawnEquipment != null)
			{
				itemObject = mount.RiderAgent.SpawnEquipment[EquipmentIndex.ArmorItemEndSlot].Item;
			}
			if (itemObject != null)
			{
				text2 = itemObject.StringId;
			}
		}
		catch (Exception)
		{
		}
		for (int i = 0; i < _profs.Count; i++)
		{
			if (value.P != null)
			{
				break;
			}
			Prof prof = _profs[i];
			for (int j = 0; j < prof.Match.Length; j++)
			{
				string value2 = prof.Match[j];
				if ((text != null && text.StartsWith(value2, StringComparison.OrdinalIgnoreCase)) || (text2 != null && text2.StartsWith(value2, StringComparison.OrdinalIgnoreCase)))
				{
					value.P = prof;
					break;
				}
			}
		}
		_profByMount[mount] = value;
		if (value.P != null)
		{
			value.P.Walkers++;
			if (value.P.Walkers <= 3 || _debug >= 2)
			{
				Log("walker agent " + mount.Index + " (" + ((text2 != null) ? text2 : text) + ") uses gun profile '" + value.P.Id + "' (" + value.P.Name + ")");
			}
		}
		return value;
	}

	private void Use(Walker w)
	{
		if (_profs.Count == 0 || _profBroken)
		{
			return;
		}
		try
		{
			Prof prof = StateOf(w?.Mount)?.P;
			if (prof != _cur)
			{
				Apply(prof);
			}
		}
		catch (Exception ex)
		{
			_profBroken = true;
			try
			{
				Apply(null);
			}
			catch (Exception)
			{
			}
			Log("WARN gun profiles switched off (" + ex.GetType().Name + " " + ex.Message + ")");
		}
	}

	private bool Gate(Walker w, bool rocket, bool player)
	{
		if (_profs.Count == 0 || _profBroken || _cur == null)
		{
			return false;
		}
		if (rocket && !_cur.Rockets)
		{
			_sGated++;
			return true;
		}
		if ((!player | rocket) || _cur.PlayerCooldown <= 0f)
		{
			return false;
		}
		ProfState profState = StateOf(w.Mount);
		if (profState == null)
		{
			return false;
		}
		if (_time <= profState.BurstEnd)
		{
			return false;
		}
		if (_time - profState.BurstStart < _cur.PlayerCooldown)
		{
			_sGated++;
			return true;
		}
		profState.BurstStart = _time;
		profState.BurstEnd = _time + (float)(_playerBurst - 1) * (_playerGap + 0.06f) + 0.05f;
		return false;
	}

	private Vec3 TwinShift(Walker w, Vec3 dir)
	{
		if (_cur == null || _cur.Twin <= 0f)
		{
			return Vec3.Zero;
		}
		Vec3 vec = Vec3.CrossProduct(dir, Vec3.Up);
		if (vec.LengthSquared < 1E-05f)
		{
			return Vec3.Zero;
		}
		vec.Normalize();
		_cur.Shots++;
		return vec * (((w.Shots & 1) == 0) ? (-0.5f * _cur.Twin) : (0.5f * _cur.Twin)) * AtstHooks.SizeOf(w.Mount);
	}

	private void UseMount(Agent mount)
	{
		if (_profs.Count == 0 || _profBroken)
		{
			return;
		}
		try
		{
			Prof prof = StateOf(mount)?.P;
			if (prof != _cur)
			{
				Apply(prof);
			}
			if (mount != null)
			{
				_profByWreck[mount.Index] = prof;
			}
		}
		catch (Exception)
		{
		}
	}

	private void UseWreck(int agentIndex)
	{
		if (_profs.Count == 0 || _profBroken)
		{
			return;
		}
		try
		{
			if (!_profByWreck.TryGetValue(agentIndex, out var value))
			{
				value = null;
			}
			_profByWreck.Remove(agentIndex);
			if (value != _cur)
			{
				Apply(value);
			}
		}
		catch (Exception)
		{
		}
	}
}
