using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Text;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TaleWorlds.ObjectSystem;
using TaleWorlds.ScreenSystem;

namespace SWDroideka;

public class DroidekaBehavior : MissionBehavior
{
	private enum St
	{
		Deployed,
		Folding,
		Rolling,
		Spindown,
		Unfolding,
		Dead,
		Gone
	}

	private class Rig
	{
		public Agent A;

		public GameEntity Root;

		public GameEntity Shield;

		public GameEntity[] P;

		public St State;

		public float StateT;

		public float ClipT;

		public float Cycle;

		public float Spin;

		public float SpinFrom;

		public float SpinTo;

		public float Yaw;

		public float Pitch;

		public float[] Pose;

		public float[] Snap;

		public float[] Tmp;

		public float BlendT;

		public float BlendLen;

		public bool Walking;

		public bool DiedRolled;

		public bool WalkingBackward;

		public float WalkSpeedLogT;

		public int WalkSpeedLogs;

		public DkClip TurnClip;

		public int TurnDegrees;

		public float TurnStartYaw;

		public float TurnT;

		public float CheckT;

		public float EnemyDist = 999f;

		public float TargetDist;

		public bool PlayerRollRequested;

		public bool WasPlayer;

		public bool HoldForFire;

		public bool OrderedMove;

		public bool ScriptedRoll;

		public WorldPosition OrderedDestination;

		public float RollSpeedLogT;

		public bool WantFire;

		public float LastShotT = -10f;

		public float ShieldHp;

		public float ShieldMax;

		public float SinceShieldHit = 99f;

		public float ShieldDownT = -1f;

		public float ShieldScale;

		public float Flash;

		public bool ShieldUp;

		public float LastHealth;

		public float HitSoundT;

		public uint TintNow;

		public int TintBlocked;

		public float Glow;

		public Vec3 LastPos;

		public bool HasPos;

		public float Speed;

		public int PoseFrameSkip;

		public float RecoilL;

		public float RecoilR;

		public int NextBarrel;

		public SoundEvent RollLoop;

		public float StepPhase;

		public float SpeedFixT;

		public bool Mult;

		public int Shots;

		public int Blocked;

		public int ShieldBreaks;

		public bool Regen;

		public float RegenFrom;

		public float StallT;

		public float NoRollUntil;

		public bool WalkLogged;

		public int WalkLogs;

		public int Recharges;

		public float FxMoveT;

		public float FxEngineT = -100f;

		public float FxFallbackT = -100f;

		public float FxInRange;

		public Agent FxEnemy;

		public bool FxDiag;

		public int FxWields;
	}

	private class Burst
	{
		public Rig R;

		public int Left;

		public float Next;

		public Vec3 Aim;
	}

	private readonly DkFeature _f;

	private readonly DkSettings _s;

	private DkAnim _anim;

	private readonly List<Rig> _rigs = new List<Rig>();

	private readonly Dictionary<Agent, Rig> _byAgent = new Dictionary<Agent, Rig>();

	private readonly List<Burst> _bursts = new List<Burst>();

	private readonly HashSet<string> _troops = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

	private readonly HashSet<int> _handled = new HashSet<int>();

	private readonly HashSet<int> _own = new HashSet<int>();

	private readonly List<string> _boltPat = new List<string>();

	private readonly List<string> _neverPat = new List<string>();

	private readonly Dictionary<string, int> _boltCache = new Dictionary<string, int>();

	private readonly MBList<Agent> _near = new MBList<Agent>();

	private bool _loaded;

	private bool _subscribed;

	private bool _debug;

	private float _time;

	private Agent _hudAgent;

	private int _hudState = -1;

	private int _hudBucket = -1;

	private float _hudNext;

	private int _logLeft = 400;

	private int _frame;

	private ItemObject _gunItem;

	private ItemObject _boltItem;

	private ItemObject _chargeItem;

	private string _animFile = "dka_droideka_anim.txt";

	private string _meshPrefix = "sw_dk2_";

	private string _shieldMesh = "sw_dk_shield";

	private bool _hierarchy = true;

	private float _bodyScale = 1f;

	private float _lodNear = 35f;

	private float _lodMid = 90f;

	private float _lodCull = 250f;

	private float _hull = 150f;

	private float _shieldHp = 150f;

	private float _shieldDrain = 0.11f;

	private float _shieldRadius = 1.25f;

	private float _shieldHeight = 0.95f;

	private float _shieldScale = 1.04f;

	private float _regenDelay = 4f;

	private float _regenPerSec = 25f;

	private float _brokenDelay = 10f;

	private float _restartFraction = 0.25f;

	private float _flickerBelow = 0.25f;

	private bool _regenWhileRolled = true;

	private float _fireUnfoldDistance = 60f;

	private float _rollStallTime = 2.5f;

	private float _rollStallWait = 10f;

	private float _refoldAfterShot = 4f;

	private int _sRecharges;

	private float _shieldAlpha = -1f;

	private float _lookahead = 2f;

	private uint _shieldTint;

	private float _shieldHitBoost = 3f;

	private float _shieldHitTime = 0.3f;

	private string _missNames = "";

	private bool _hasTint;

	private bool _shieldOn = true;

	private bool _friendlyBolts;

	private bool _shieldWhileWalking = true;

	private bool _shieldNativeProjectiles = true;

	private float _walkSpeed = 1.1f;

	private float _rollMult = 1.5f;

	private float _rollMinDistance = 30f;

	private float _unfoldDistance = 35f;

	private float _arriveDistance = 5f;

	private float _modeMinTime = 2.5f;

	private float _turnRate = 2.6f;

	private float _rollTurnRate = 6f;

	private float _blend = 0.25f;

	private float _foldSpeed = 1f;

	private float _unfoldSpeed = 1f;

	private float _pitchMax = 0.6f;

	private bool _rolling = true;

	private bool _rootMotionUnfold;

	private int _burstBolts = 4;

	private float _boltGap = 0.07f;

	private float _boltSpeed = 190f;

	private float _spread = 1f;

	private float _aimRange = 200f;

	private float _sinkSpeed = 40f;

	private float _recoil = 0.05f;

	private int _sFire = -1;

	private int _sEcho = -1;

	private int _sShieldOn = -1;

	private int _sShieldOff = -1;

	private int _sShieldHit = -1;

	private int _sFold = -1;

	private int _sFoldLegs = -1;

	private int _sUnfold = -1;

	private int _sUnfoldLegs = -1;

	private int _sRoll = -1;

	private int _sStep = -1;

	private int _sHit = -1;

	private int _sDeath = -1;

	private int _sAim = -1;

	private int _sLand = -1;

	private float _echoAt = -1f;

	private Vec3 _echoPos;

	private int _maxRollLoops = 6;

	private int _rollLoops;

	private string _muzzlePsys = "psys_game_sparkle_a";

	private string _shieldPsys = "psys_game_missile_metal_coll";

	private string _deathPsys = "psys_game_sparkle_a";

	private int _muzzlePsysId = -1;

	private int _shieldPsysId = -1;

	private float _fxDistance = 120f;

	private int _sHitsBlocked;

	private int _sBolts;

	private int _sCharges;

	private int _sChargesSunk;

	private int _sDropped;

	private int _sBreaks;

	private int _sRolls;

	private int _sUnfolds;

	private float _nextSummary = 30f;

	private bool _fxOn;

	private bool _fxFire;

	private bool _fxFallback;

	private bool _fxAmmo;

	private bool _fxWield;

	private bool _fxRoll;

	private bool _fxShieldRolled;

	private int _fxRule = 2;

	private float _fxRollDistance = 80f;

	private float _fxDeployDistance = 55f;

	private float _fxMoveSpeed = 0.5f;

	private float _fxMoveTime = 1f;

	private float _fxFallbackAfter = 3f;

	private float _fxFallbackInterval = 1.7f;

	private float _fxFallbackRange = 90f;

	private float _fxWatchT;

	private float _fxNextSum = 60f;

	private bool _fxReady;

	private bool _fxFirstShot;

	private bool _fxFirstEngine;

	private bool _fxFirstRoll;

	private bool _fxFirstDeploy;

	private int _fxDiag;

	private int _fxRefills;

	private int _fxWieldsAll;

	private int _fxFallbackBursts;

	private int _fxEngineShots;

	private int _fxBlockedFriend;

	private int _fxBlockedScene;

	private string _fxLastSrc = "-";

	private object _cameraScreen;

	private FieldInfo _cameraDistanceField;

	private float _cameraOriginal;

	private float _cameraApplied;

	private Agent _cameraPlayer;

	private bool _cameraFailed;

	private const float CameraExtra = 3f;

	public override MissionBehaviorType BehaviorType => MissionBehaviorType.Other;

	internal DroidekaBehavior(DkFeature f, DkSettings s)
	{
		_f = f;
		_s = s;
	}

	private void Log(string t)
	{
		if (_debug && _logLeft > 0)
		{
			_logLeft--;
			_f.Log(t);
		}
	}

	private void Load()
	{
		_loaded = true;
		DkSettings s = _s;
		_debug = s.F("debug", 1f) >= 0.5f;
		_troops.Clear();
		string[] array = s.Str("troops", "dka_droideka").Split(',');
		foreach (string text in array)
		{
			if (text.Trim().Length > 0)
			{
				_troops.Add(text.Trim());
			}
		}
		_animFile = s.Str("anim_file", _animFile);
		_meshPrefix = s.Str("mesh_prefix", _meshPrefix);
		_shieldMesh = s.Str("shield_mesh", _shieldMesh);
		_hierarchy = s.B("hierarchy", _hierarchy);
		_lodNear = s.F("lod_near", _lodNear);
		_lodMid = s.F("lod_mid", _lodMid);
		_lodCull = s.F("lod_cull", _lodCull);
		_hull = s.F("hull", _hull);
		_shieldHp = s.F("shield", _shieldHp);
		_shieldDrain = s.F("shield_drain", _shieldDrain);
		_shieldRadius = s.F("shield_radius", _shieldRadius);
		_shieldHeight = s.F("shield_height", _shieldHeight);
		_shieldScale = s.F("shield_scale", _shieldScale);
		_bodyScale = Math.Max(0.5f, Math.Min(3f, s.F("body_scale", 1f)));
		_shieldRadius *= _bodyScale;
		_shieldHeight *= _bodyScale;
		_shieldScale *= _bodyScale;
		_regenDelay = s.F("regen_delay", _regenDelay);
		_regenPerSec = s.F("regen_per_sec", _regenPerSec);
		_brokenDelay = s.F("regen_delay_broken", _brokenDelay);
		_restartFraction = s.F("shield_restart_fraction", _restartFraction);
		_flickerBelow = s.F("shield_flicker_below", _flickerBelow);
		_shieldAlpha = s.F("shield_alpha", _shieldAlpha);
		_lookahead = Math.Max(1f, s.F("lookahead_frames", _lookahead));
		string text2 = s.Str("shield_tint", "");
		if (text2.Length > 0)
		{
			try
			{
				_shieldTint = Convert.ToUInt32(text2.Replace("0x", ""), 16);
				_hasTint = true;
			}
			catch (Exception)
			{
			}
		}
		_shieldHitBoost = Math.Max(0f, s.F("shield_hit_boost", _shieldHitBoost));
		_shieldHitTime = Math.Max(0.02f, s.F("shield_hit_time", _shieldHitTime));
		_shieldOn = s.B("shield_on", _shieldOn);
		_friendlyBolts = s.B("friendly_bolts", _friendlyBolts);
		_shieldWhileWalking = s.B("shield_while_walking", _shieldWhileWalking);
		_walkSpeed = s.F("walk_speed", _walkSpeed);
		_rollMult = s.F("roll_speed_multiplier", _rollMult);
		_rollMinDistance = s.F("roll_min_distance", _rollMinDistance);
		_unfoldDistance = s.F("unfold_distance", _unfoldDistance);
		_arriveDistance = s.F("arrive_distance", _arriveDistance);
		_modeMinTime = s.F("mode_min_time", _modeMinTime);
		_turnRate = s.F("turn_rate", _turnRate);
		_rollTurnRate = s.F("roll_turn_rate", _rollTurnRate);
		_blend = Math.Max(0.01f, s.F("blend", _blend));
		_foldSpeed = Math.Max(0.1f, s.F("fold_speed", _foldSpeed));
		_unfoldSpeed = Math.Max(0.1f, s.F("unfold_speed", _unfoldSpeed));
		_pitchMax = s.F("aim_pitch_max", _pitchMax);
		_rolling = s.B("rolling", _rolling);
		_rootMotionUnfold = s.B("unfold_root_motion", _rootMotionUnfold);
		_regenWhileRolled = s.B("regen_while_rolled", _regenWhileRolled);
		_fireUnfoldDistance = s.F("fire_unfold_distance", _fireUnfoldDistance);
		_rollStallTime = s.F("roll_stall_time", _rollStallTime);
		_rollStallWait = s.F("roll_stall_wait", _rollStallWait);
		_refoldAfterShot = s.F("refold_after_shot", _refoldAfterShot);
		_burstBolts = Math.Max(1, (int)s.F("burst_bolts", _burstBolts));
		_boltGap = Math.Max(0.02f, s.F("bolt_gap", _boltGap));
		_boltSpeed = Math.Max(10f, s.F("bolt_speed", _boltSpeed));
		_spread = s.F("spread", _spread);
		_aimRange = s.F("aim_range", _aimRange);
		_recoil = s.F("recoil", _recoil);
		_maxRollLoops = (int)s.F("max_roll_loops", _maxRollLoops);
		_fxDistance = s.F("fx_distance", _fxDistance);
		_muzzlePsys = s.Str("muzzle_particle", _muzzlePsys);
		_shieldPsys = s.Str("shield_particle", _shieldPsys);
		_deathPsys = s.Str("death_particle", _deathPsys);
		_gunItem = Item(s.Str("gun_item", "dka_guns"));
		_boltItem = Item(s.Str("bolt_item", "dka_bolt"));
		_chargeItem = Item(s.Str("charge_item", "dka_charge"));
		FxLoad();
		AddPat(_boltPat, s.Str("shield_bolts", "blaster_bolt_*, sw_bolt_*, *_blaster_bolt*, dka_bolt"));
		AddPat(_neverPat, s.Str("shield_never", "dka_charge"));
		_shieldNativeProjectiles = s.B("shield_native_projectiles", def: true);
		_sFire = Ev(s.Str("sound_fire", "dka/droideka/fire"));
		_sEcho = Ev(s.Str("sound_echo", "dka/droideka/fire_echo"));
		_sShieldOn = Ev(s.Str("sound_shield_on", "dka/droideka/shield_on"));
		_sShieldOff = Ev(s.Str("sound_shield_off", "dka/droideka/shield_off"));
		_sShieldHit = Ev(s.Str("sound_shield_hit", "dka/droideka/shield_hit"));
		_sFold = Ev(s.Str("sound_fold", "dka/droideka/fold"));
		_sFoldLegs = Ev(s.Str("sound_fold_legs", "dka/droideka/fold_legs"));
		_sUnfold = Ev(s.Str("sound_unfold", "dka/droideka/unfold"));
		_sUnfoldLegs = Ev(s.Str("sound_unfold_legs", "dka/droideka/unfold_legs"));
		_sRoll = Ev(s.Str("sound_roll_loop", "dka/droideka/roll_loop"));
		_sStep = Ev(s.Str("sound_step", "dka/droideka/step"));
		_sHit = Ev(s.Str("sound_hit", "dka/droideka/hit"));
		_sDeath = Ev(s.Str("sound_death", "dka/droideka/death"));
		_sAim = Ev(s.Str("sound_aim", "dka/droideka/aim"));
		_sLand = Ev(s.Str("sound_land", "dka/droideka/land"));
		try
		{
			if (_muzzlePsys != "-")
			{
				_muzzlePsysId = ParticleSystemManager.GetRuntimeIdByName(_muzzlePsys);
			}
		}
		catch (Exception)
		{
			_muzzlePsysId = -1;
		}
		try
		{
			if (_shieldPsys != "-")
			{
				_shieldPsysId = ParticleSystemManager.GetRuntimeIdByName(_shieldPsys);
			}
		}
		catch (Exception)
		{
			_shieldPsysId = -1;
		}
		string error = null;
		string text3 = DkPaths.DataPath(_animFile);
		try
		{
			if (File.Exists(text3))
			{
				_anim = DkAnim.Load(text3, out error);
			}
			else
			{
				error = "file not found: " + text3;
			}
		}
		catch (Exception ex4)
		{
			error = ex4.Message;
			_anim = null;
		}
		if (_anim == null)
		{
			_f.SwitchOff("animation table " + _animFile + " could not be read (" + error + "); droidekas fight as invisible proxies");
			return;
		}
		_f.Log("battle start: troops " + string.Join(",", new List<string>(_troops).ToArray()) + " | anim " + _anim.Parts.Length + " parts, " + _anim.Clips.Count + " clips | body scale " + _bodyScale + " | hull " + _hull + " shield " + _shieldHp + " drain " + _shieldDrain + " radius " + _shieldRadius + " | recharge " + _regenPerSec + "/s after " + _regenDelay + " s without a shield hit, broken " + _brokenDelay + " s then back at " + _restartFraction + " | walk " + _walkSpeed + " m/s, rolling " + (_rolling ? ("on x" + _rollMult + " when the target is > " + _rollMinDistance + " m away (unfold: enemy within " + _unfoldDistance + " m, arrived " + _arriveDistance + " m)") : "off") + " | guns " + ((_gunItem != null) ? _gunItem.StringId : "MISSING") + " bolt " + ((_boltItem != null) ? _boltItem.StringId : "MISSING") + " charge " + ((_chargeItem != null) ? _chargeItem.StringId : "MISSING") + " | shield bolt patterns " + _boltPat.Count + " | sounds fire " + _sFire + " shield " + _sShieldOn + "/" + _sShieldHit + " roll " + _sRoll + " | hierarchy " + (_hierarchy ? 1 : 0) + ((s.Bad.Count > 0) ? (" | UNREADABLE LINES: " + string.Join(" / ", s.Bad.ToArray())) : ""));
	}

	private void FxSay(string t)
	{
		_f.Log("[Droideka] " + t);
	}

	private void FxLoad()
	{
		DkSettings s = _s;
		_fxOn = s.B("fix_enabled", def: true);
		if (!_fxOn)
		{
			FxSay("fix layer OFF (fix_enabled = 0): base rules only");
			return;
		}
		_fxFire = s.B("firing_fix", def: true);
		string text = s.Str("fire_fallback", "auto").Trim().ToLowerInvariant();
		_fxFallback = _fxFire && text != "off" && text != "0";
		_fxAmmo = _fxFire && s.B("ammo_watch", def: true);
		_fxWield = _fxFire && s.B("wield_watch", def: true);
		_fxFallbackAfter = Math.Max(0.5f, s.F("fallback_after", _fxFallbackAfter));
		_fxFallbackInterval = Math.Max(0.5f, s.F("fallback_interval", _fxFallbackInterval));
		_fxFallbackRange = Math.Max(5f, s.F("fallback_range", _fxFallbackRange));
		_fxRoll = s.B("rolling_fix", def: true);
		string text2 = s.Str("roll_rule", "both").Trim().ToLowerInvariant();
		_fxRule = ((!(text2 == "target")) ? ((text2 == "enemy") ? 1 : 2) : 0);
		_fxRollDistance = Math.Max(10f, s.F("roll_distance", _fxRollDistance));
		_fxDeployDistance = Math.Max(5f, s.F("deploy_distance", _fxDeployDistance));
		if (_fxDeployDistance > _fxRollDistance - 5f)
		{
			_fxDeployDistance = _fxRollDistance - 5f;
		}
		_fxMoveSpeed = Math.Max(0.05f, s.F("roll_move_speed", _fxMoveSpeed));
		_fxMoveTime = Math.Max(0f, s.F("roll_move_time", _fxMoveTime));
		_rollMult = Math.Max(1f, _rollMult);
		_fxShieldRolled = s.B("shield_while_rolling", def: false);
		int num = -1;
		try
		{
			if (_chargeItem != null && _chargeItem.PrimaryWeapon != null)
			{
				num = _chargeItem.PrimaryWeapon.ThrustDamage;
			}
		}
		catch (Exception)
		{
		}
		FxSay("fix settings: firing_fix " + (_fxFire ? 1 : 0) + " (fallback " + (_fxFallback ? ("auto after " + _fxFallbackAfter + " s, every " + _fxFallbackInterval + " s, range " + _fxFallbackRange + " m") : "off") + ", ammo_watch " + (_fxAmmo ? 1 : 0) + ", wield_watch " + (_fxWield ? 1 : 0) + ", charge " + ((_chargeItem != null) ? (_chargeItem.StringId + " damage " + num + ((num == 0) ? " = 0-damage charge: the stock AI may never fire it, see README" : "")) : "MISSING") + ") | rolling " + (_rolling ? 1 : 0) + " rolling_fix " + (_fxRoll ? 1 : 0) + " rule " + ((_fxRule == 0) ? "target" : ((_fxRule == 1) ? "enemy" : "both")) + " roll when enemy > " + _fxRollDistance + " m and moving > " + _fxMoveSpeed + " m/s for " + _fxMoveTime + " s, deploy when enemy <= " + _fxDeployDistance + " m | roll speed x" + _rollMult + " | shield_while_rolling " + (_fxShieldRolled ? 1 : 0));
	}

	private float FxNearest(Agent a, Rig r, float radius)
	{
		float result = NearestEnemy(a, radius);
		r.FxEnemy = null;
		float num = 999f;
		for (int i = 0; i < _near.Count; i++)
		{
			Agent agent = _near[i];
			if (agent != null && agent.IsActive() && !agent.IsMount)
			{
				float num2 = agent.Position.Distance(a.Position);
				if (num2 < num)
				{
					num = num2;
					r.FxEnemy = agent;
				}
			}
		}
		return result;
	}

	private float FxRadius()
	{
		return Math.Max(80f, Math.Max(Math.Max(_unfoldDistance, _fireUnfoldDistance), _fxOn ? Math.Max(_fxRollDistance, _fxFallbackRange) : 0f) + 10f);
	}

	private bool FxWantRoll(Rig r, bool player, bool retreat, bool enemyNear, float dt)
	{
		bool flag = _rolling && !player && ((r.TargetDist > _rollMinDistance && !enemyNear && !r.WantFire) || (retreat && r.EnemyDist > 8f));
		if (r.OrderedMove)
		{
			if (_rolling && !player)
			{
				return r.TargetDist >= _rollMinDistance;
			}
			return false;
		}
		if (!_fxOn || !_fxRoll || _fxRule == 0)
		{
			return flag;
		}
		if (r.State == St.Deployed)
		{
			if (r.Speed > _fxMoveSpeed)
			{
				r.FxMoveT += dt;
			}
			else
			{
				r.FxMoveT = 0f;
			}
		}
		bool flag2 = _rolling && !player && !r.WantFire && r.EnemyDist > _fxRollDistance && r.FxMoveT >= _fxMoveTime;
		bool flag3 = ((_rolling && !player) & retreat) && r.EnemyDist > 8f;
		if (_fxRule == 1)
		{
			return flag2 | flag3;
		}
		if (!(flag2 | flag3))
		{
			if (flag)
			{
				return r.EnemyDist > _fxDeployDistance;
			}
			return false;
		}
		return true;
	}

	private bool FxMoveOn(Rig r, bool enemyNear)
	{
		if (r.OrderedMove)
		{
			return r.TargetDist > _arriveDistance;
		}
		bool result = r.TargetDist >= _arriveDistance && !enemyNear && !r.WantFire;
		if (!_fxOn || !_fxRoll || _fxRule == 0)
		{
			return result;
		}
		bool flag = r.WantFire && r.EnemyDist <= _fireUnfoldDistance;
		if (r.EnemyDist > _fxDeployDistance && !enemyNear)
		{
			return !flag;
		}
		return false;
	}

	private bool FxRollShield(Rig r)
	{
		if (_fxOn && _fxShieldRolled)
		{
			if (r.State != St.Folding && r.State != St.Rolling)
			{
				return r.State == St.Spindown;
			}
			return true;
		}
		return false;
	}

	private bool FxKeepShieldOnFold()
	{
		if (_fxOn)
		{
			return _fxShieldRolled;
		}
		return false;
	}

	private void FxFirstRoll(Rig r)
	{
		if (_fxOn && !_fxFirstRoll)
		{
			_fxFirstRoll = true;
			FxSay("first roll: agent " + r.A.Index + " folds, enemy " + r.EnemyDist.ToString("0") + " m, place " + r.TargetDist.ToString("0") + " m, moving " + r.Speed.ToString("0.0") + " m/s, roll speed x" + _rollMult + ", shield " + (r.ShieldUp ? "kept up" : "down"));
		}
	}

	private void FxFirstDeploy(Rig r)
	{
		if (_fxOn && !_fxFirstDeploy)
		{
			_fxFirstDeploy = true;
			FxSay("first deploy: agent " + r.A.Index + " unfolded, enemy " + r.EnemyDist.ToString("0") + " m (deploy_distance " + _fxDeployDistance + "), shield " + r.ShieldHp.ToString("0") + "/" + r.ShieldMax.ToString("0") + (r.WantFire ? ", the AI wants to fire" : ""));
		}
	}

	private void FxEngineShot(Rig r)
	{
		if (_fxOn)
		{
			r.FxEngineT = _time;
			_fxEngineShots++;
			_fxLastSrc = "engine";
			if (!_fxFirstEngine)
			{
				_fxFirstEngine = true;
				FxSay("first engine shot: agent " + r.A.Index + " state " + r.State.ToString() + ", enemy " + r.EnemyDist.ToString("0") + " m (the stock AI fires the guns: the charge item works)");
			}
		}
	}

	private void FxTick(float dt)
	{
		if (!_fxOn)
		{
			return;
		}
		if (!_fxReady && _rigs.Count > 0)
		{
			_fxReady = true;
			FxSay("ready: " + _rigs.Count + " droideka(s) drawn | guns " + ((_gunItem != null) ? "ok" : "MISSING") + ", bolt " + ((_boltItem != null) ? "ok" : "MISSING") + ", charge " + ((_chargeItem != null) ? "ok" : "MISSING") + ", muzzles " + _anim.MuzzleL.Count + "+" + _anim.MuzzleR.Count + " | firing_fix " + (_fxFire ? 1 : 0) + " rolling_fix " + (_fxRoll ? 1 : 0));
		}
		_fxWatchT -= dt;
		bool flag = _fxWatchT <= 0f;
		if (flag)
		{
			_fxWatchT = 1f;
		}
		for (int i = 0; i < _rigs.Count; i++)
		{
			Rig rig = _rigs[i];
			if (rig.State != St.Dead && rig.State != St.Gone && rig.A != null && rig.A.IsActive())
			{
				if (rig.FxEnemy != null && rig.FxEnemy.IsActive() && rig.EnemyDist <= _fxFallbackRange)
				{
					rig.FxInRange += dt;
				}
				else
				{
					rig.FxInRange = 0f;
				}
				if (flag && (_fxAmmo || _fxWield || _fxDiag < 3))
				{
					FxWatch(rig);
				}
				if (_fxFallback)
				{
					FxFallback(rig);
				}
			}
		}
		if (!_fxFirstShot && _sBolts > 0)
		{
			_fxFirstShot = true;
			FxSay("first shot: " + _sBolts + " bolt(s) fired from the barrels, source " + _fxLastSrc);
		}
		if (_time >= _fxNextSum)
		{
			_fxNextSum = _time + 60f;
			FxSay("summary t=" + _time.ToString("0", CultureInfo.InvariantCulture) + ": engine shots " + _fxEngineShots + ", fallback bursts " + _fxFallbackBursts + " (held: friend in line " + _fxBlockedFriend + ", scene " + _fxBlockedScene + "), bolts " + _sBolts + ", ammo refills " + _fxRefills + ", wield nudges " + _fxWieldsAll + ", folds " + _sRolls + ", unfolds " + _sUnfolds);
		}
	}

	private void FxWatch(Rig r)
	{
		Agent a = r.A;
		int num = -1;
		int num2 = -1;
		int num3 = -1;
		for (int i = 0; i < 4; i++)
		{
			MissionWeapon missionWeapon = a.Equipment[(EquipmentIndex)i];
			if (missionWeapon.IsEmpty || missionWeapon.Item == null)
			{
				if (num3 < 0)
				{
					num3 = i;
				}
			}
			else if (_gunItem != null && missionWeapon.Item == _gunItem)
			{
				num = i;
			}
			else if (_chargeItem != null && missionWeapon.Item == _chargeItem && num2 < 0)
			{
				num2 = i;
			}
		}
		int num4 = -1;
		if (num >= 0)
		{
			try
			{
				num4 = a.Equipment.GetAmmoAmount((EquipmentIndex)num) + a.Equipment[(EquipmentIndex)num].Ammo;
			}
			catch (Exception)
			{
				num4 = -1;
			}
		}
		EquipmentIndex equipmentIndex = EquipmentIndex.None;
		try
		{
			equipmentIndex = a.GetPrimaryWieldedItemIndex();
		}
		catch (Exception)
		{
		}
		if (!r.FxDiag && _fxDiag < 3)
		{
			r.FxDiag = true;
			_fxDiag++;
			StringBuilder stringBuilder = new StringBuilder();
			for (int j = 0; j < 5; j++)
			{
				MissionWeapon missionWeapon2 = a.Equipment[(EquipmentIndex)j];
				stringBuilder.Append(j).Append(':');
				if (missionWeapon2.IsEmpty || missionWeapon2.Item == null)
				{
					stringBuilder.Append("empty  ");
					continue;
				}
				WeaponComponentData currentUsageItem = missionWeapon2.CurrentUsageItem;
				stringBuilder.Append(missionWeapon2.Item.StringId).Append(" (").Append((currentUsageItem != null) ? currentUsageItem.WeaponClass.ToString() : "?");
				if (currentUsageItem != null && currentUsageItem.IsRangedWeapon)
				{
					stringBuilder.Append(" ammo class ").Append(currentUsageItem.AmmoClass.ToString()).Append(" loaded ")
						.Append(missionWeapon2.Ammo);
				}
				stringBuilder.Append(" amount ").Append(missionWeapon2.Amount).Append('/')
					.Append(missionWeapon2.ModifiedMaxAmount)
					.Append(")  ");
			}
			string[] array = new string[12]
			{
				"DIAG agent ",
				a.Index.ToString(),
				" guns in slot ",
				num.ToString(),
				", ammo for them ",
				num4.ToString(),
				", wielding slot ",
				null,
				null,
				null,
				null,
				null
			};
			int num5 = (int)equipmentIndex;
			array[7] = num5.ToString();
			array[8] = ", state ";
			array[9] = r.State.ToString();
			array[10] = " | ";
			array[11] = stringBuilder.ToString();
			FxSay(string.Concat(array));
		}
		if (num < 0)
		{
			return;
		}
		if (_fxAmmo && num4 == 0 && _chargeItem != null)
		{
			try
			{
				if (num2 >= 0)
				{
					a.SetWeaponAmountInSlot((EquipmentIndex)num2, 200, enforcePrimaryItem: false);
				}
				else
				{
					if (num3 < 0)
					{
						return;
					}
					MissionWeapon weapon = new MissionWeapon(_chargeItem, null, null, 200);
					a.EquipWeaponWithNewEntity((EquipmentIndex)num3, ref weapon);
				}
				_fxRefills++;
				if (_fxRefills <= 3)
				{
					FxSay("ammo refill: agent " + a.Index + " had 0 charges for its guns -> 200 (" + ((num2 >= 0) ? ("slot " + num2) : ("new stack in slot " + num3)) + ")");
				}
			}
			catch (Exception ex3)
			{
				_fxAmmo = false;
				FxSay("WARN ammo refill failed (" + ex3.Message + "): ammo_watch off for this battle");
			}
		}
		if (!_fxWield || equipmentIndex == (EquipmentIndex)num || num4 == 0 || r.State != St.Deployed || !(r.EnemyDist <= _fxFallbackRange) || r.FxWields >= 5 || a.Controller == AgentControllerType.Player)
		{
			return;
		}
		try
		{
			a.TryToWieldWeaponInSlot((EquipmentIndex)num, Agent.WeaponWieldActionType.Instant, isWieldedOnSpawn: false);
			r.FxWields++;
			_fxWieldsAll++;
			if (_fxWieldsAll <= 3)
			{
				string[] array2 = new string[9]
				{
					"wield nudge: agent ",
					a.Index.ToString(),
					" held slot ",
					null,
					null,
					null,
					null,
					null,
					null
				};
				int num5 = (int)equipmentIndex;
				array2[3] = num5.ToString();
				array2[4] = " with an enemy ";
				array2[5] = r.EnemyDist.ToString("0");
				array2[6] = " m away -> guns (slot ";
				array2[7] = num.ToString();
				array2[8] = ")";
				FxSay(string.Concat(array2));
			}
		}
		catch (Exception ex4)
		{
			_fxWield = false;
			FxSay("WARN wield nudge failed (" + ex4.Message + "): wield_watch off for this battle");
		}
	}

	private void FxFallback(Rig r)
	{
		Agent a = r.A;
		if (a.Controller == AgentControllerType.Player || r.State != St.Deployed || r.StateT < 0.5f || _time - r.FxEngineT < _fxFallbackAfter || r.FxInRange < _fxFallbackAfter || _time - r.FxFallbackT < _fxFallbackInterval || _time - r.LastShotT < _fxFallbackInterval)
		{
			return;
		}
		Agent fxEnemy = r.FxEnemy;
		if (fxEnemy == null || !fxEnemy.IsActive())
		{
			return;
		}
		Vec3 vec = a.Position + new Vec3(0f, 0f, 1f);
		Vec3 vec2;
		try
		{
			vec2 = fxEnemy.GetChestGlobalPosition();
		}
		catch (Exception)
		{
			vec2 = fxEnemy.Position + new Vec3(0f, 0f, 1.2f);
		}
		Vec3 vec3 = vec2 - vec;
		float length = vec3.Length;
		if (length < 1.5f)
		{
			return;
		}
		vec3.Normalize();
		r.FxFallbackT = _time;
		try
		{
			Agent agent = Mission.RayCastForClosestAgent(vec + vec3 * 0.8f, vec2, a.Index, 0.3f, out var _);
			if (agent != null && agent != fxEnemy && !agent.IsEnemyOf(a))
			{
				_fxBlockedFriend++;
				return;
			}
		}
		catch (Exception)
		{
		}
		try
		{
			if (Mission.Scene.RayCastForClosestEntityOrTerrain(vec, vec2, out float collisionDistance2, out Vec3 _, 0.01f, BodyFlags.CommonCollisionExcludeFlagsForCombat) && collisionDistance2 < length - 1f)
			{
				_fxBlockedScene++;
				return;
			}
		}
		catch (Exception)
		{
		}
		Burst burst = new Burst();
		burst.R = r;
		burst.Left = _burstBolts;
		burst.Next = _time;
		burst.Aim = vec2;
		_bursts.Add(burst);
		r.LastShotT = _time;
		_fxFallbackBursts++;
		_fxLastSrc = "fallback (code)";
		if (_fxFallbackBursts == 1)
		{
			FxSay("first fallback burst: agent " + a.Index + " -> enemy agent " + fxEnemy.Index + " at " + length.ToString("0") + " m (no engine shot for " + _fxFallbackAfter + " s)");
		}
	}

	private ItemObject Item(string id)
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
			_f.Log("WARN item '" + id + "' not found (ModuleData/dka_items.xml)");
		}
		return itemObject;
	}

	private static int Ev(string n)
	{
		if (string.IsNullOrEmpty(n) || n == "-")
		{
			return -1;
		}
		try
		{
			return SoundEvent.GetEventIdFromString(n);
		}
		catch (Exception)
		{
			return -1;
		}
	}

	private static void AddPat(List<string> into, string csv)
	{
		string[] array = csv.Split(',');
		for (int i = 0; i < array.Length; i++)
		{
			string text = array[i].Trim();
			if (text.Length > 0 && !into.Contains(text))
			{
				into.Add(text);
			}
		}
	}

	private static bool Match(List<string> pats, string id)
	{
		string text = id.ToLowerInvariant();
		for (int i = 0; i < pats.Count; i++)
		{
			string text2 = pats[i].ToLowerInvariant();
			bool flag = text2.EndsWith("*");
			bool flag2 = text2.StartsWith("*");
			string text3 = text2.Trim('*');
			if (text3.Length == 0)
			{
				continue;
			}
			if (flag & flag2)
			{
				if (text.Contains(text3))
				{
					return true;
				}
			}
			else if (flag)
			{
				if (text.StartsWith(text3))
				{
					return true;
				}
			}
			else if (flag2)
			{
				if (text.EndsWith(text3))
				{
					return true;
				}
			}
			else if (text == text3)
			{
				return true;
			}
		}
		return false;
	}

	private bool IsBolt(MissionWeapon ammo)
	{
		string stringId = ammo.Item.StringId;
		if (_boltCache.TryGetValue(stringId, out var value))
		{
			return value == 1;
		}
		WeaponComponentData currentUsageItem = ammo.CurrentUsageItem;
		bool flag = DkShield.Eligible(Match(_neverPat, stringId), Match(_boltPat, stringId), ammo.Item.ItemType.ToString(), (currentUsageItem == null) ? "" : currentUsageItem.WeaponClass.ToString(), _shieldNativeProjectiles);
		_boltCache[stringId] = (flag ? 1 : 0);
		return flag;
	}

	public override void OnAgentBuild(Agent agent, Banner banner)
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
			if (!_f.Off && _anim != null && agent != null && agent.IsHuman && agent.Character != null && _troops.Contains(agent.Character.StringId))
			{
				Build(agent);
			}
		}
		catch (Exception e)
		{
			_f.Fail("Droideka.OnAgentBuild", e);
			HideAll();
		}
	}

	private GameEntity Part(Scene scene, string mesh, ref int missing)
	{
		GameEntity gameEntity = GameEntity.CreateEmpty(scene, isModifiableFromEditor: false, createPhysics: false, callScriptCallbacks: false);
		MetaMesh metaMesh = null;
		try
		{
			metaMesh = MetaMesh.GetCopy(mesh, showErrors: false, mayReturnNull: true);
		}
		catch (Exception)
		{
			metaMesh = null;
		}
		if (metaMesh != null)
		{
			gameEntity.AddMultiMesh(metaMesh);
		}
		else
		{
			missing++;
			_missNames = _missNames + ((_missNames.Length > 0) ? ", " : "") + mesh;
		}
		return gameEntity;
	}

	private void Build(Agent a)
	{
		Scene scene = Mission.Current.Scene;
		int num = _anim.Parts.Length;
		int missing = 0;
		_missNames = "";
		Rig rig = new Rig();
		rig.A = a;
		rig.Root = GameEntity.CreateEmpty(scene, isModifiableFromEditor: false, createPhysics: false, callScriptCallbacks: false);
		rig.P = new GameEntity[num];
		for (int i = 0; i < num; i++)
		{
			rig.P[i] = Part(scene, _meshPrefix + _anim.Parts[i], ref missing);
			if (_hierarchy)
			{
				rig.Root.AddChild(rig.P[i]);
			}
		}
		rig.Shield = Part(scene, _shieldMesh, ref missing);
		if (_hierarchy)
		{
			rig.Root.AddChild(rig.Shield);
		}
		rig.Shield.SetVisibilityExcludeParents(visible: false);
		if (_hasTint)
		{
			try
			{
				rig.Shield.SetFactorColor(_shieldTint);
			}
			catch (Exception)
			{
			}
		}
		rig.Pose = new float[num * 7];
		rig.Snap = new float[num * 7];
		rig.Tmp = new float[num * 7];
		_anim.Clips["idle"].Sample(MBRandom.RandomFloat * 4f, _anim.Fps, num, rig.Pose);
		rig.ClipT = MBRandom.RandomFloat * 4f;
		rig.State = St.Deployed;
		Vec3 lookDirection = a.LookDirection;
		rig.Yaw = (float)Math.Atan2(0f - lookDirection.x, lookDirection.y);
		rig.ShieldMax = _shieldHp;
		rig.ShieldHp = _shieldHp;
		rig.ShieldUp = _shieldOn && _shieldHp > 0f;
		rig.ShieldScale = 0f;
		rig.CheckT = MBRandom.RandomFloat * 0.5f;
		a.BaseHealthLimit = _hull;
		a.HealthLimit = _hull;
		a.Health = _hull;
		rig.LastHealth = _hull;
		_rigs.Add(rig);
		_byAgent[a] = rig;
		if (_rigs.Count <= 3 || missing > 0)
		{
			_f.Log("rig " + _rigs.Count + " built for agent " + a.Index + " (" + a.Character.StringId + ")" + ((missing > 0) ? (" - WARN " + missing + " mesh(es) not found: " + _missNames + " (no such mesh loaded: check Assets/ and RuntimeDataCache/ of the module, see ASSET_SPEC.md)") : "") + ((_rigs.Count == 3) ? "; further rigs only counted" : ""));
		}
	}

	public override void OnAgentRemoved(Agent affected, Agent affector, AgentState state, KillingBlow blow)
	{
		if (_f.Off || _rigs.Count == 0 || affected == null)
		{
			return;
		}
		try
		{
			if (!_byAgent.TryGetValue(affected, out var value) || value.State == St.Dead || value.State == St.Gone)
			{
				return;
			}
			StopLoop(value);
			if (state == AgentState.Killed || state == AgentState.Unconscious)
			{
				value.DiedRolled = value.State == St.Rolling || value.State == St.Spindown || (value.State == St.Folding && value.ClipT > 0.6f);
				Array.Copy(value.Pose, value.Snap, value.Pose.Length);
				value.BlendT = 0f;
				value.BlendLen = 0.6f;
				SetState(value, St.Dead);
				Sound(_sDeath, value.LastPos + new Vec3(0f, 0f, 0.6f));
				Sparks(_deathPsys, value.LastPos + new Vec3(0f, 0f, 0.9f), 3);
				if (value.ShieldUp)
				{
					value.ShieldUp = false;
					Sound(_sShieldOff, value.LastPos);
				}
			}
			else
			{
				SetState(value, St.Gone);
			}
			Log("agent " + affected.Index + " removed: " + state.ToString() + " (shots " + value.Shots + ", bolts stopped by its shield " + value.Blocked + ", shield breaks " + value.ShieldBreaks + ")");
		}
		catch (Exception e)
		{
			_f.Fail("Droideka.OnAgentRemoved", e);
			HideAll();
		}
	}

	private void SetState(Rig r, St s)
	{
		r.State = s;
		r.StateT = 0f;
		r.ClipT = 0f;
		r.TurnClip = null;
		r.TurnT = 0f;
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
			if (_f.Off || _anim == null || dt <= 0f)
			{
				return;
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
			_frame++;
			if (_rigs.Count != 0)
			{
				Vec3 cam = Vec3.Zero;
				bool hasCam = false;
				try
				{
					cam = Mission.Scene.LastFinalRenderCameraPosition;
					hasCam = true;
				}
				catch (Exception)
				{
				}
				_rollLoops = 0;
				for (int i = 0; i < _rigs.Count; i++)
				{
					Tick(_rigs[i], dt, cam, hasCam);
				}
				ShieldBolts(dt);
				PlayerCamera();
				FxTick(dt);
				Bursts();
				if (_echoAt >= 0f && _time >= _echoAt)
				{
					_echoAt = -1f;
					Sound(_sEcho, _echoPos);
				}
				if (_time >= _nextSummary)
				{
					_nextSummary = _time + 30f;
					Summary("t=" + _time.ToString("0", CultureInfo.InvariantCulture));
				}
			}
		}
		catch (Exception e)
		{
			_f.Fail("Droideka.OnMissionTick", e);
			HideAll();
		}
	}

	private void RestorePlayerCamera()
	{
		try
		{
			if (_cameraScreen != null && _cameraDistanceField != null && Math.Abs((float)_cameraDistanceField.GetValue(_cameraScreen) - _cameraApplied) < 0.001f)
			{
				_cameraDistanceField.SetValue(_cameraScreen, _cameraOriginal);
			}
		}
		catch (Exception)
		{
		}
		_cameraScreen = null;
		_cameraDistanceField = null;
		_cameraPlayer = null;
	}

	private void PlayerCamera()
	{
		if (_cameraFailed)
		{
			return;
		}
		try
		{
			Agent mainAgent = Mission.MainAgent;
			if (mainAgent == null || !mainAgent.IsActive() || !_byAgent.TryGetValue(mainAgent, out var value) || value.State == St.Dead || value.State == St.Gone)
			{
				RestorePlayerCamera();
				return;
			}
			object topScreen = ScreenManager.TopScreen;
			if (topScreen == null || topScreen.GetType().FullName != "TaleWorlds.MountAndBlade.View.Screens.MissionScreen")
			{
				return;
			}
			if (topScreen != _cameraScreen)
			{
				RestorePlayerCamera();
				Type type = topScreen.GetType();
				PropertyInfo property = type.GetProperty("Mission");
				if (property == null || property.GetValue(topScreen, null) != Mission)
				{
					return;
				}
				FieldInfo field = type.GetField("_cameraSpecialTargetDistanceToAdd", BindingFlags.Instance | BindingFlags.NonPublic);
				if (field == null || field.FieldType != typeof(float))
				{
					_cameraFailed = true;
					Log("player camera: unsupported camera API");
					return;
				}
				_cameraScreen = topScreen;
				_cameraDistanceField = field;
				_cameraOriginal = (float)field.GetValue(topScreen);
				_cameraApplied = _cameraOriginal + 3f;
			}
			if (_cameraPlayer != mainAgent)
			{
				_cameraPlayer = mainAgent;
				Mission.CameraIsFirstPerson = false;
				Log("player camera: Droideka " + mainAgent.Index + " third-person offset +" + 3f + " m");
			}
			if (Math.Abs((float)_cameraDistanceField.GetValue(topScreen) - _cameraApplied) > 0.001f)
			{
				_cameraDistanceField.SetValue(topScreen, _cameraApplied);
			}
		}
		catch (Exception ex)
		{
			RestorePlayerCamera();
			_cameraFailed = true;
			Log("player camera disabled: " + ex.Message);
		}
	}

	private void ShieldStatus()
	{
		try
		{
			Agent mainAgent = Mission.MainAgent;
			if (mainAgent == null || !mainAgent.IsActive() || !_byAgent.TryGetValue(mainAgent, out var value))
			{
				_hudAgent = null;
				_hudState = -1;
				_hudBucket = -1;
				return;
			}
			int num = (value.ShieldUp ? 1 : ((value.ShieldDownT >= 0f) ? 2 : 0));
			int val = ((value.ShieldMax > 0f) ? ((int)Math.Round(100f * value.ShieldHp / value.ShieldMax)) : 0);
			val = Math.Max(0, Math.Min(100, val));
			int num2 = val / 10;
			if (mainAgent != _hudAgent || num != _hudState || (!(_time < _hudNext) && num2 != _hudBucket))
			{
				_hudAgent = mainAgent;
				_hudState = num;
				_hudBucket = num2;
				_hudNext = _time + 2f;
				InformationManager.DisplayMessage(new InformationMessage("DROIDEKA SHIELD: " + num switch
				{
					2 => "BROKEN", 
					1 => "UP", 
					_ => "DOWN", 
				} + " | " + val + "% (" + Math.Round(value.ShieldHp) + "/" + Math.Round(value.ShieldMax) + ")"));
			}
		}
		catch (Exception)
		{
		}
	}

	private void Tick(Rig r, float dt, Vec3 cam, bool hasCam)
	{
		if (r.State == St.Gone)
		{
			if ((object)r.Root != null)
			{
				HideRig(r);
				r.Root = null;
			}
			return;
		}
		Agent a = r.A;
		bool flag = r.State != St.Dead && a.IsActive();
		Vec3 vec = (flag ? a.Position : r.LastPos);
		Vec3 v = (r.HasPos ? (vec - r.LastPos) : Vec3.Zero);
		v.z = 0f;
		float num = v.Length;
		if (num > 3f)
		{
			num = 0f;
		}
		r.Speed = r.Speed * 0.8f + num / dt * 0.2f;
		r.LastPos = vec;
		r.HasPos = true;
		r.StateT += dt;
		if (flag)
		{
			Brain(r, dt);
		}
		if (flag)
		{
			float num2 = r.Yaw;
			if (r.State == St.Rolling || r.State == St.Folding)
			{
				if (num > 0.01f)
				{
					num2 = (float)Math.Atan2(0f - v.x, v.y);
				}
			}
			else
			{
				Vec3 vec2 = a.LookDirection;
				if (r.State == St.Deployed && a.Controller != AgentControllerType.Player && r.FxEnemy != null && r.FxEnemy.IsActive() && r.EnemyDist <= _aimRange)
				{
					vec2 = r.FxEnemy.Position - a.Position;
				}
				if (vec2.AsVec2.LengthSquared > 0.0001f)
				{
					num2 = (float)Math.Atan2(0f - vec2.x, vec2.y);
				}
			}
			float num3 = ((r.State == St.Rolling) ? _rollTurnRate : _turnRate) * dt;
			float num4 = DkMath.Wrap(num2 - r.Yaw);
			if (r.State == St.Deployed && r.Speed <= 0.07f)
			{
				if (r.TurnClip != null && r.TurnT >= r.TurnClip.Length(_anim.Fps))
				{
					r.TurnClip = null;
					r.TurnT = 0f;
					StartBlend(r, 0.18f);
				}
				if (r.TurnClip == null)
				{
					int num5 = DkTurn.Choose(num4);
					if (num5 != 0 && _anim.Clips.TryGetValue(DkTurn.Name(num5), out var value))
					{
						r.TurnClip = value;
						r.TurnDegrees = num5;
						r.TurnStartYaw = r.Yaw;
						r.TurnT = 0f;
						r.Walking = false;
						StartBlend(r, 0.16f);
						Log("planted turn agent " + a.Index + " " + num5 + " deg");
					}
					else if (num5 != 0)
					{
						r.Yaw += ((num4 > num3) ? num3 : ((num4 < 0f - num3) ? (0f - num3) : num4));
					}
				}
				if (r.TurnClip != null)
				{
					float num6 = r.TurnClip.Length(_anim.Fps);
					r.TurnT = Math.Min(num6, r.TurnT + dt);
					r.Yaw = DkTurn.Heading(r.TurnStartYaw, r.TurnDegrees, r.TurnT, num6);
				}
			}
			else
			{
				if (r.TurnClip != null)
				{
					r.TurnClip = null;
					r.TurnT = 0f;
					StartBlend(r, 0.2f);
				}
				r.Yaw += ((num4 > num3) ? num3 : ((num4 < 0f - num3) ? (0f - num3) : num4));
			}
			r.Yaw = DkMath.Wrap(r.Yaw);
			float num7 = (float)Math.Asin(Math.Max(0f - _pitchMax, Math.Min(_pitchMax, a.LookDirection.z)));
			r.Pitch += (num7 - r.Pitch) * Math.Min(1f, dt * 6f);
		}
		Mat3 mat = DkMath.Axis(new Vec3(0f, 0f, 1f), r.Yaw);
		float num8 = Vec3.DotProduct(v, mat.f);
		int parts = _anim.Parts.Length;
		switch (r.State)
		{
		case St.Deployed:
		{
			if (r.TurnClip != null)
			{
				r.TurnClip.Sample(r.TurnT, _anim.Fps, parts, r.Tmp);
				break;
			}
			bool flag2 = r.Speed > 0.07f;
			if (flag2 != r.Walking)
			{
				r.Walking = flag2;
				StartBlend(r, _blend);
			}
			if (flag2)
			{
				if (num > 0.0001f)
				{
					bool flag3 = (r.WalkingBackward ? (num8 < num * 0.15f) : (num8 < (0f - num) * 0.15f));
					if (flag3 != r.WalkingBackward)
					{
						r.WalkingBackward = flag3;
						Log("walk direction agent " + a.Index + (flag3 ? " backward" : " forward"));
					}
				}
				r.Cycle += DkWalk.PhaseDelta(num, dt, _walkSpeed, _anim.V("walk_cycle", 0.94f) * _bodyScale, r.WalkingBackward);
				_anim.Clips["walk"].Sample(r.Cycle * _anim.Clips["walk"].Length(_anim.Fps), _anim.Fps, parts, r.Tmp);
				Steps(r, vec);
			}
			else
			{
				r.ClipT += dt;
				_anim.Clips["idle"].Sample(r.ClipT, _anim.Fps, parts, r.Tmp);
			}
			break;
		}
		case St.Folding:
		{
			r.ClipT += dt * _foldSpeed;
			DkClip dkClip3 = _anim.Clips["fold"];
			dkClip3.Sample(r.ClipT, _anim.Fps, parts, r.Tmp);
			if (r.ClipT >= dkClip3.Length(_anim.Fps))
			{
				SetState(r, St.Rolling);
				r.Spin = _anim.V("fold_end_spin", 0f);
				Sound(_sLand, vec);
			}
			break;
		}
		case St.Rolling:
			r.Spin -= num8 / Math.Max(0.2f, _anim.V("ball_radius", 0.5f) * _bodyScale);
			Ball(r.Spin, r.Tmp);
			break;
		case St.Spindown:
		{
			float num9 = Math.Min(1f, r.StateT / 0.4f);
			float num10 = 1f - (1f - num9) * (1f - num9);
			r.Spin = r.SpinFrom + (r.SpinTo - r.SpinFrom) * num10;
			Ball(r.Spin, r.Tmp);
			if (num9 >= 1f)
			{
				StartBlend(r, 0.25f);
				SetState(r, St.Unfolding);
				Sound(_sUnfold, vec);
				Sound(_sUnfoldLegs, vec);
			}
			break;
		}
		case St.Unfolding:
		{
			r.ClipT += dt * _unfoldSpeed;
			DkClip dkClip2 = _anim.Clips["unfold"];
			dkClip2.Sample(r.ClipT, _anim.Fps, parts, r.Tmp);
			if (r.ClipT >= dkClip2.Length(_anim.Fps))
			{
				StartBlend(r, _blend);
				SetState(r, St.Deployed);
				r.Walking = false;
				r.ClipT = 0f;
				_sUnfolds++;
				FxFirstDeploy(r);
				if (_shieldOn && r.ShieldHp > 0f && r.ShieldDownT < 0f)
				{
					RaiseShield(r);
				}
				if (r.WantFire)
				{
					Sound(_sAim, vec);
				}
			}
			break;
		}
		case St.Dead:
		{
			if (r.DiedRolled)
			{
				Ball(r.Spin, r.Tmp);
				break;
			}
			DkClip dkClip = _anim.Clips["brace"];
			dkClip.Sample(dkClip.Length(_anim.Fps), _anim.Fps, parts, r.Tmp);
			break;
		}
		}
		if (r.BlendT < r.BlendLen)
		{
			r.BlendT += dt;
			DkMath.Blend(r.Snap, 0, r.Tmp, 0, Math.Min(1f, r.BlendT / r.BlendLen), parts, r.Pose);
		}
		else
		{
			Array.Copy(r.Tmp, r.Pose, r.Pose.Length);
		}
		if (flag)
		{
			Health(r, dt, vec);
		}
		float num11 = 0f;
		float num12 = 0f;
		if (r.State == St.Dead && !r.DiedRolled)
		{
			float num13 = Math.Min(1f, r.StateT / 0.7f);
			num11 = 0.18f * num13;
			num12 = 0.22f * num13;
		}
		Vec3 o = vec;
		o.z -= num11 * _bodyScale;
		if (_rootMotionUnfold && r.State == St.Unfolding)
		{
			float num14 = Math.Max(0f, 1f - r.ClipT / Math.Max(0.1f, _anim.Clips["unfold"].Length(_anim.Fps) * 0.5f)) * 2.37f;
			o -= mat.f * (num14 * _bodyScale);
		}
		MatrixFrame frame = DkMath.MF((num12 > 0f) ? DkMath.Mul(mat, DkMath.Axis(new Vec3(1f), 0f - num12)) : mat, o);
		float num15 = (hasCam ? cam.Distance(vec) : 0f);
		bool flag4 = true;
		if (_hierarchy & hasCam)
		{
			if (num15 > _lodCull)
			{
				flag4 = r.PoseFrameSkip++ % 30 == 0;
			}
			else if (num15 > _lodMid)
			{
				flag4 = r.PoseFrameSkip++ % 4 == 0;
			}
			else if (num15 > _lodNear)
			{
				flag4 = r.PoseFrameSkip++ % 2 == 0;
			}
		}
		if ((object)r.Root != null)
		{
			r.Root.SetFrame(ref frame);
			if (flag4 || !_hierarchy)
			{
				ApplyPose(r, frame);
			}
			ShieldFrame(r, frame, dt);
		}
		RollSound(r, vec, num15);
		r.RecoilL = Math.Max(0f, r.RecoilL - dt * 0.6f);
		r.RecoilR = Math.Max(0f, r.RecoilR - dt * 0.6f);
	}

	private void StartBlend(Rig r, float len)
	{
		Array.Copy(r.Pose, r.Snap, r.Pose.Length);
		r.BlendT = 0f;
		r.BlendLen = len;
	}

	private void Ball(float spin, float[] o)
	{
		DkClip dkClip = _anim.Clips["roll"];
		int num = _anim.Parts.Length;
		Vec3 vec = _anim.V3("ball_ca", new Vec3(0f, 0.077f, 0.487f));
		Vec3 vec2 = _anim.V3("ball_cb", new Vec3(0f, 0.24f, 0.437f));
		Mat3 mat = DkMath.Axis(new Vec3(1f), spin);
		for (int i = 0; i < num; i++)
		{
			int num2 = i * 7;
			DkMath.MQ(DkMath.Mul(mat, DkMath.QM(dkClip.Data[num2], dkClip.Data[num2 + 1], dkClip.Data[num2 + 2], dkClip.Data[num2 + 3])), out var x, out var y, out var z, out var w);
			Vec3 vec3 = DkMath.Mul(mat, new Vec3(dkClip.Data[num2 + 4], dkClip.Data[num2 + 5], dkClip.Data[num2 + 6]) - vec) + vec2;
			o[num2] = x;
			o[num2 + 1] = y;
			o[num2 + 2] = z;
			o[num2 + 3] = w;
			o[num2 + 4] = vec3.x;
			o[num2 + 5] = vec3.y;
			o[num2 + 6] = vec3.z;
		}
	}

	private MatrixFrame PartLocal(Rig r, int p)
	{
		int num = p * 7;
		float[] pose = r.Pose;
		Mat3 m = DkMath.QM(pose[num], pose[num + 1], pose[num + 2], pose[num + 3]);
		Vec3 o = new Vec3(pose[num + 4], pose[num + 5], pose[num + 6]);
		return DkMath.MF(m, o);
	}

	private bool ArmsAim(Rig r)
	{
		return r.State == St.Deployed;
	}

	private MatrixFrame PartFrame(Rig r, int p)
	{
		MatrixFrame result = PartLocal(r, p);
		if (!ArmsAim(r))
		{
			return result;
		}
		bool flag = Array.IndexOf(_anim.ArmL, p) >= 0;
		bool flag2 = !flag && Array.IndexOf(_anim.ArmR, p) >= 0;
		if (!flag && !flag2)
		{
			return result;
		}
		MatrixFrame matrixFrame = PartLocal(r, flag ? _anim.UpperL : _anim.UpperR);
		Mat3 mat = DkMath.Axis(new Vec3(1f), r.Pitch);
		result = DkMath.MF(DkMath.Mul(mat, result.rotation), matrixFrame.origin + DkMath.Mul(mat, result.origin - matrixFrame.origin));
		float num = (flag ? r.RecoilL : r.RecoilR);
		if (num > 0f && p == (flag ? _anim.HandL : _anim.HandR))
		{
			result.origin -= result.rotation.f * (num / 0.1f * _recoil);
		}
		return result;
	}

	private void ApplyPose(Rig r, MatrixFrame root)
	{
		for (int i = 0; i < r.P.Length; i++)
		{
			MatrixFrame frame = PartFrame(r, i);
			frame.origin *= _bodyScale;
			frame.rotation.s = frame.rotation.s * _bodyScale;
			frame.rotation.f = frame.rotation.f * _bodyScale;
			frame.rotation.u = frame.rotation.u * _bodyScale;
			if (!_hierarchy)
			{
				frame = DkMath.Compose(root, frame);
			}
			r.P[i].SetFrame(ref frame);
		}
	}

	private void ShieldFrame(Rig r, MatrixFrame root, float dt)
	{
		float num = ((r.ShieldUp && (r.State == St.Deployed || FxRollShield(r))) ? 1f : 0f);
		r.ShieldScale += (num - r.ShieldScale) * Math.Min(1f, dt * 8f);
		if (r.ShieldScale < 0.02f)
		{
			if (r.Shield.GetVisibilityExcludeParents())
			{
				r.Shield.SetVisibilityExcludeParents(visible: false);
			}
			return;
		}
		bool flag = !(r.ShieldMax > 0f) || !(r.ShieldHp < r.ShieldMax * _flickerBelow) || (int)(_time * 14f) % 3 != 0;
		if (r.Shield.GetVisibilityExcludeParents() != flag)
		{
			r.Shield.SetVisibilityExcludeParents(flag);
		}
		r.Flash = Math.Max(0f, r.Flash - dt);
		float num2 = _shieldScale * r.ShieldScale * (1f + r.Flash * 0.3f);
		MatrixFrame frame = DkMath.MF(new Mat3(new Vec3(num2), new Vec3(0f, num2), new Vec3(0f, 0f, num2)), new Vec3(0f, 0f, _shieldHeight));
		if (!_hierarchy)
		{
			frame = DkMath.Compose(root, frame);
		}
		r.Shield.SetFrame(ref frame);
		if (_shieldAlpha >= 0f)
		{
			try
			{
				r.Shield.SetAlpha(_shieldAlpha);
			}
			catch (Exception)
			{
				_shieldAlpha = -1f;
			}
		}
		if (_hasTint)
		{
			ShieldTint(r, dt);
		}
	}

	private void ShieldTint(Rig r, float dt)
	{
		if (r.Blocked != r.TintBlocked)
		{
			r.TintBlocked = r.Blocked;
			r.Glow = _shieldHitTime;
		}
		else if (r.Glow > 0f)
		{
			r.Glow = Math.Max(0f, r.Glow - dt);
		}
		float k = 1f + _shieldHitBoost * (r.Glow / _shieldHitTime);
		uint num = (_shieldTint & 0xFF000000u) | (TintCh(_shieldTint >> 16, k) << 16) | (TintCh(_shieldTint >> 8, k) << 8) | TintCh(_shieldTint, k);
		if (num == r.TintNow)
		{
			return;
		}
		r.TintNow = num;
		try
		{
			r.Shield.SetFactorColor(num);
		}
		catch (Exception)
		{
			_hasTint = false;
		}
	}

	private static uint TintCh(uint v, float k)
	{
		float num = (float)(v & 0xFF) * k + 0.5f;
		if (!(num >= 255f))
		{
			return (uint)num;
		}
		return 255u;
	}

	private void RaiseShield(Rig r)
	{
		if (!r.ShieldUp)
		{
			r.ShieldUp = true;
			r.ShieldScale = 0f;
			Sound(_sShieldOn, r.LastPos + new Vec3(0f, 0f, 1f));
		}
	}

	private void DropShield(Rig r, bool broken)
	{
		if (r.ShieldUp)
		{
			r.ShieldUp = false;
			Sound(_sShieldOff, r.LastPos + new Vec3(0f, 0f, 1f));
			if (broken)
			{
				r.ShieldDownT = _time;
				r.ShieldBreaks++;
				_sBreaks++;
				Log("agent " + r.A.Index + " shield BROKEN after " + r.Blocked + " stopped bolts");
			}
		}
	}

	private void Health(Rig r, float dt, Vec3 pos)
	{
		float health = r.A.Health;
		if (health < r.LastHealth - 0.5f)
		{
			if (_time - r.HitSoundT > 0.35f)
			{
				r.HitSoundT = _time;
				Sound(_sHit, pos + new Vec3(0f, 0f, 1f));
			}
			Log("agent " + r.A.Index + " hull hit " + (r.LastHealth - health).ToString("0") + " -> " + health.ToString("0") + (r.ShieldUp ? " (through the shield: melee / blast / slug)" : ""));
		}
		r.LastHealth = health;
		r.SinceShieldHit += dt;
		if (!_shieldOn)
		{
			return;
		}
		if (r.ShieldDownT >= 0f)
		{
			if (_time - r.ShieldDownT >= _brokenDelay)
			{
				r.ShieldDownT = -1f;
				r.ShieldHp = Math.Max(r.ShieldHp, r.ShieldMax * _restartFraction);
				Log("agent " + r.A.Index + " shield BACK " + _brokenDelay.ToString("0.#", CultureInfo.InvariantCulture) + " s after it broke, at " + r.ShieldHp.ToString("0") + "/" + r.ShieldMax.ToString("0") + ((r.State == St.Deployed) ? "" : " (raised when it is deployed again)"));
				if (r.State == St.Deployed)
				{
					RaiseShield(r);
				}
			}
			return;
		}
		if (r.SinceShieldHit > _regenDelay && r.ShieldHp < r.ShieldMax && (_regenWhileRolled || r.State == St.Deployed))
		{
			if (!r.Regen)
			{
				r.Regen = true;
				r.RegenFrom = r.ShieldHp;
				Log("agent " + r.A.Index + " shield recharge starts at " + r.ShieldHp.ToString("0") + "/" + r.ShieldMax.ToString("0") + " (" + r.SinceShieldHit.ToString("0.0", CultureInfo.InvariantCulture) + " s since the last shield hit)");
			}
			r.ShieldHp = Math.Min(r.ShieldMax, r.ShieldHp + _regenPerSec * dt);
			if (r.ShieldHp >= r.ShieldMax)
			{
				r.Regen = false;
				r.Recharges++;
				_sRecharges++;
				Log("agent " + r.A.Index + " shield FULL again " + r.ShieldHp.ToString("0") + "/" + r.ShieldMax.ToString("0") + " (recharged from " + r.RegenFrom.ToString("0") + ")");
			}
		}
		int num;
		if (r.State != St.Deployed || (!_shieldWhileWalking && r.Walking))
		{
			num = (FxRollShield(r) ? 1 : 0);
			if (num == 0)
			{
				goto IL_0401;
			}
		}
		else
		{
			num = 1;
		}
		if (!r.ShieldUp && r.ShieldHp > 0f)
		{
			RaiseShield(r);
		}
		goto IL_0401;
		IL_0401:
		if (num == 0 && r.ShieldUp)
		{
			DropShield(r, broken: false);
		}
	}

	private void Brain(Rig r, float dt)
	{
		Agent a = r.A;
		r.CheckT -= dt;
		if (r.CheckT <= 0f)
		{
			r.CheckT = 0.5f;
			r.EnemyDist = FxNearest(a, r, FxRadius());
			r.TargetDist = 0f;
			r.OrderedMove = false;
			try
			{
				Vec2 vec = Vec2.Invalid;
				if (a.Formation != null && !a.IsDetachedFromFormation)
				{
					OrderType orderType = a.Formation.GetReadonlyMovementOrderReference().OrderType;
					r.OrderedMove = orderType == OrderType.Move || orderType == OrderType.MoveToLineSegment || orderType == OrderType.MoveToLineSegmentWithHorizontalLayout || orderType == OrderType.AdvanceTenPaces || orderType == OrderType.FallBackTenPaces;
					WorldPosition orderPositionOfUnit = a.Formation.GetOrderPositionOfUnit(a);
					if (orderPositionOfUnit.IsValid)
					{
						vec = orderPositionOfUnit.AsVec2;
						r.OrderedDestination = orderPositionOfUnit;
					}
					else if (r.OrderedMove && a.Formation.OrderPositionIsValid)
					{
						r.OrderedDestination = new WorldPosition(Mission.Scene, a.Formation.OrderGroundPosition);
						vec = r.OrderedDestination.AsVec2;
					}
					else
					{
						r.OrderedMove = false;
					}
				}
				if (!vec.IsValid)
				{
					vec = a.GetTargetPosition();
				}
				if (vec.IsValid && vec.LengthSquared > 0.0001f)
				{
					r.TargetDist = vec.Distance(a.Position.AsVec2);
				}
			}
			catch (Exception)
			{
				r.TargetDist = 0f;
				r.OrderedMove = false;
			}
			if (r.Mult && _time - r.SpeedFixT > 2f)
			{
				SpeedMode(r, roll: true);
			}
		}
		bool flag = a.Controller == AgentControllerType.Player;
		if (flag && !r.WasPlayer)
		{
			r.PlayerRollRequested = r.State == St.Folding || r.State == St.Rolling;
		}
		if (!flag)
		{
			r.PlayerRollRequested = false;
		}
		r.WasPlayer = flag;
		if (flag && Mission.MainAgent == a && _rolling && Mission.Mode == MissionMode.Battle && Mission.InputManager != null && Mission.InputManager.IsKeyPressed(InputKey.J))
		{
			r.PlayerRollRequested = !r.PlayerRollRequested;
			Log("player roll toggle agent " + a.Index + " -> " + (r.PlayerRollRequested ? "roll" : "deploy"));
		}
		bool flag2 = false;
		try
		{
			flag2 = a.IsRetreating();
		}
		catch (Exception)
		{
		}
		bool enemyNear = r.EnemyDist <= _unfoldDistance;
		bool flag3 = ((!flag) ? FxWantRoll(r, flag, flag2, enemyNear, dt) : (_rolling && r.PlayerRollRequested));
		if (r.ScriptedRoll && (flag || !r.OrderedMove || r.TargetDist <= _arriveDistance || r.State != St.Rolling))
		{
			a.DisableScriptedMovement();
			r.ScriptedRoll = false;
		}
		bool num;
		switch (r.State)
		{
		case St.Deployed:
		{
			bool flag4 = false;
			try
			{
				if (a.Formation != null)
				{
					OrderType orderType2 = a.Formation.GetReadonlyMovementOrderReference().OrderType;
					flag4 = orderType2 == OrderType.Charge || orderType2 == OrderType.ChargeWithTarget;
				}
			}
			catch (Exception)
			{
			}
			bool flag5 = ((!flag && !flag2) & flag4) && r.FxEnemy != null && r.FxEnemy.IsActive() && r.EnemyDist <= _aimRange;
			a.SetMaximumSpeedLimit(flag5 ? 0.01f : _walkSpeed, isMultiplier: false);
			if (r.Speed > 0.07f && r.WalkSpeedLogs < 12 && _time >= r.WalkSpeedLogT)
			{
				r.WalkSpeedLogs++;
				r.WalkSpeedLogT = _time + 2f;
				Log("walk speed agent " + a.Index + " actual=" + r.Speed.ToString("0.00") + " native limit=" + a.GetCurrentSpeedLimit().ToString("0.00") + " requested=" + _walkSpeed.ToString("0.00"));
			}
			if (flag5 != r.HoldForFire)
			{
				r.HoldForFire = flag5;
				Log("agent " + a.Index + (flag5 ? " holds firing position" : " resumes movement") + ", enemy " + r.EnemyDist.ToString("0") + " m");
			}
			if (r.Walking && !r.WalkLogged && r.WalkLogs < 3)
			{
				r.WalkLogged = true;
				r.WalkLogs++;
				Log("agent " + a.Index + " walks deployed, shield " + (r.ShieldUp ? "up" : "down") + ": target " + r.TargetDist.ToString("0") + " m, enemy " + r.EnemyDist.ToString("0") + " m (it rolls only when the target is > " + _rollMinDistance + " m away and no enemy is within " + _unfoldDistance + " m)");
			}
			if (!r.Walking)
			{
				r.WalkLogged = false;
			}
			if (flag3)
			{
				if (!flag)
				{
					if (r.StateT > (r.OrderedMove ? 0.35f : _modeMinTime))
					{
						if (r.OrderedMove)
						{
							goto IL_066d;
						}
						if (_time - r.LastShotT > _refoldAfterShot)
						{
							num = _time >= r.NoRollUntil;
							goto IL_0668;
						}
					}
				}
				else if (r.StateT > 0.35f)
				{
					num = _time - r.LastShotT > 0.35f;
					goto IL_0668;
				}
			}
			goto IL_0757;
		}
		case St.Folding:
			a.SetMaximumSpeedLimit(0.4f, isMultiplier: false);
			break;
		case St.Rolling:
		{
			if (!r.Mult)
			{
				SpeedMode(r, roll: true);
			}
			if (r.OrderedMove && r.TargetDist > _arriveDistance && !flag && (!r.ScriptedRoll || r.CheckT >= 0.49f))
			{
				WorldPosition position = r.OrderedDestination;
				a.SetScriptedPosition(ref position, addHumanLikeDelay: false, Agent.AIScriptedFrameFlags.GoToPosition | Agent.AIScriptedFrameFlags.NoAttack | Agent.AIScriptedFrameFlags.NeverSlowDown);
				r.ScriptedRoll = true;
			}
			a.SetMaximumSpeedLimit(-1f, isMultiplier: false);
			if (_time >= r.RollSpeedLogT)
			{
				r.RollSpeedLogT = _time + 2f;
				Log("roll speed agent " + a.Index + " actual=" + r.Speed.ToString("0.00") + " limit=" + a.GetCurrentSpeedLimit().ToString("0.00") + " target=" + r.TargetDist.ToString("0") + " ordered=" + r.OrderedMove);
			}
			if (r.Speed < 0.5f)
			{
				r.StallT += dt;
			}
			else
			{
				r.StallT = 0f;
			}
			bool flag6 = !flag && _rollStallTime > 0f && r.StallT > _rollStallTime;
			bool flag7 = FxMoveOn(r, enemyNear);
			bool flag8 = _rolling && (flag ? r.PlayerRollRequested : (flag7 || (flag2 && r.EnemyDist > 8f)));
			if ((!flag8 | flag6) && r.StateT > (flag ? 0.1f : (r.OrderedMove ? 0.1f : Math.Min(_modeMinTime, 1.5f))))
			{
				if (flag6 & flag8)
				{
					r.NoRollUntil = _time + _rollStallWait;
				}
				r.StallT = 0f;
				if (r.ScriptedRoll)
				{
					a.DisableScriptedMovement();
					r.ScriptedRoll = false;
				}
				SpeedMode(r, roll: false);
				r.SpinFrom = r.Spin;
				float num2 = _anim.V("unfold_start_spin", 0f);
				float num3 = (r.Spin - num2) % ((float)Math.PI * 2f);
				if (num3 < 0f)
				{
					num3 += (float)Math.PI * 2f;
				}
				r.SpinTo = r.Spin - num3;
				SetState(r, St.Spindown);
				Log("agent " + a.Index + " unfolds: target " + r.TargetDist.ToString("0") + " m, enemy " + r.EnemyDist.ToString("0") + " m" + (r.WantFire ? " (wants to fire)" : "") + (flag6 ? " (stood still as a ball)" : "") + ((r.TargetDist < _arriveDistance) ? " (arrived)" : ""));
			}
			break;
		}
		case St.Spindown:
		case St.Unfolding:
			{
				if (r.Mult)
				{
					SpeedMode(r, roll: false);
				}
				a.SetMaximumSpeedLimit((r.State == St.Spindown) ? 1.5f : 0.3f, isMultiplier: false);
				break;
			}
			IL_0668:
			if (num)
			{
				goto IL_066d;
			}
			goto IL_0757;
			IL_0757:
			r.WantFire = false;
			break;
			IL_066d:
			r.StallT = 0f;
			StartBlend(r, 0.15f);
			SetState(r, St.Folding);
			r.Walking = false;
			if (!FxKeepShieldOnFold())
			{
				DropShield(r, broken: false);
			}
			FxFirstRoll(r);
			Sound(_sFold, a.Position);
			Sound(_sFoldLegs, a.Position);
			_sRolls++;
			Log("agent " + a.Index + " folds: target " + r.TargetDist.ToString("0") + " m, enemy " + r.EnemyDist.ToString("0") + " m" + (flag2 ? " (retreating)" : ""));
			goto IL_0757;
		}
	}

	private void SpeedMode(Rig r, bool roll)
	{
		try
		{
			Agent a = r.A;
			if (roll)
			{
				a.AgentDrivenProperties.SetStat(DrivenProperty.MaxSpeedMultiplier, Math.Max(a.AgentDrivenProperties.GetStat(DrivenProperty.MaxSpeedMultiplier), _rollMult));
			}
			else
			{
				a.UpdateAgentProperties();
			}
			if (roll)
			{
				a.UpdateCustomDrivenProperties();
			}
			r.Mult = roll;
			r.SpeedFixT = _time;
		}
		catch (Exception ex)
		{
			_rollMult = 1f;
			_f.Log("WARN roll speed change failed (" + ex.Message + "); rolling keeps the normal run speed");
			r.Mult = false;
		}
	}

	private float NearestEnemy(Agent a, float radius)
	{
		float num = 999f;
		if (a.Team == null)
		{
			return num;
		}
		_near.Clear();
		Mission.GetNearbyEnemyAgents(a.Position.AsVec2, radius, a.Team, _near);
		for (int i = 0; i < _near.Count; i++)
		{
			Agent agent = _near[i];
			if (agent != null && agent.IsActive() && !agent.IsMount)
			{
				float num2 = agent.Position.Distance(a.Position);
				if (num2 < num)
				{
					num = num2;
				}
			}
		}
		return num;
	}

	public override void OnAgentShootMissile(Agent shooter, EquipmentIndex weaponIndex, Vec3 position, Vec3 velocity, Mat3 orientation, bool hasRigidBody, int forcedMissileIndex)
	{
		if (_f.Off || _rigs.Count == 0)
		{
			return;
		}
		try
		{
			if (shooter == null || !_byAgent.TryGetValue(shooter, out var value) || weaponIndex < EquipmentIndex.WeaponItemBeginSlot)
			{
				return;
			}
			MissionWeapon missionWeapon = shooter.Equipment[weaponIndex];
			if (missionWeapon.IsEmpty || missionWeapon.Item == null || (_gunItem != null && missionWeapon.Item != _gunItem))
			{
				return;
			}
			_sCharges++;
			FxEngineShot(value);
			Mission.Missile missile = null;
			MBReadOnlyList<Mission.Missile> missilesList = Mission.MissilesList;
			int num = missilesList.Count - 1;
			while (num >= 0 && num >= missilesList.Count - 4)
			{
				Mission.Missile missile2 = missilesList[num];
				if (missile2 != null && missile2.ShooterAgent == shooter)
				{
					missile = missile2;
					break;
				}
				num--;
			}
			if (missile != null)
			{
				_handled.Add(missile.Index);
				missile.SetVelocity(new Vec3(0f, 0f, 0f - _sinkSpeed));
				_sChargesSunk++;
			}
			if (value.State != St.Deployed || value.StateT < 0.2f)
			{
				if (value.State != St.Rolling || value.EnemyDist <= _fireUnfoldDistance)
				{
					value.WantFire = true;
				}
				_sDropped++;
			}
			else if (shooter.Controller == AgentControllerType.Player || !(value.EnemyDist > _aimRange))
			{
				Vec3 dir = velocity;
				if (dir.LengthSquared < 1E-06f)
				{
					dir = orientation.f;
				}
				dir.Normalize();
				Vec3 aim = AimPoint(shooter, position, dir);
				Burst burst = new Burst();
				burst.R = value;
				burst.Left = _burstBolts;
				burst.Next = _time;
				burst.Aim = aim;
				_bursts.Add(burst);
				value.LastShotT = _time;
			}
		}
		catch (Exception e)
		{
			_f.Fail("Droideka.OnAgentShootMissile", e);
			HideAll();
		}
	}

	private Vec3 AimPoint(Agent shooter, Vec3 from, Vec3 dir)
	{
		float num = _aimRange;
		Vec3 targetPoint = from + dir * _aimRange;
		try
		{
			if (Mission.RayCastForClosestAgent(from + dir * 0.5f, targetPoint, shooter.Index, 0.2f, out var collisionDistance) != null && collisionDistance + 0.5f < num)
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

	private void Bursts()
	{
		for (int num = _bursts.Count - 1; num >= 0; num--)
		{
			Burst burst = _bursts[num];
			if (!(_time < burst.Next))
			{
				Rig r = burst.R;
				if (r.State != St.Deployed || !r.A.IsActive() || (object)r.Root == null)
				{
					_bursts.RemoveAt(num);
				}
				else
				{
					FireBolt(r, burst.Aim);
					burst.Left--;
					burst.Next = _time + _boltGap;
					if (burst.Left <= 0)
					{
						_bursts.RemoveAt(num);
						_echoAt = _time + 0.35f;
						_echoPos = r.LastPos;
					}
				}
			}
		}
	}

	private void FireBolt(Rig r, Vec3 aim)
	{
		if (_boltItem == null)
		{
			return;
		}
		bool flag = r.NextBarrel % 2 == 0;
		List<Vec3> list = (flag ? _anim.MuzzleL : _anim.MuzzleR);
		if (list.Count == 0)
		{
			return;
		}
		Vec3 v = list[r.NextBarrel / 2 % list.Count];
		r.NextBarrel++;
		MatrixFrame frame = r.Root.GetFrame();
		MatrixFrame matrixFrame = PartFrame(r, flag ? _anim.HandL : _anim.HandR);
		Vec3 vec = frame.origin + DkMath.Mul(frame.rotation, (matrixFrame.origin + DkMath.Mul(matrixFrame.rotation, v)) * _bodyScale);
		Vec3 vec2 = DkMath.Mul(frame.rotation, DkMath.Mul(matrixFrame.rotation, new Vec3(0f, 1f)));
		float num = (aim - vec).Length / _boltSpeed;
		Vec3 vec3 = aim;
		vec3.z += 4.903f * num * num;
		Vec3 vec4 = vec3 - vec;
		if (vec4.LengthSquared < 0.0001f)
		{
			vec4 = vec2;
		}
		vec4.Normalize();
		if (_spread > 0f)
		{
			float num2 = _spread * 0.0174533f;
			Vec3 vec5 = Vec3.CrossProduct(vec4, Vec3.Up);
			if (vec5.LengthSquared < 0.0001f)
			{
				vec5 = new Vec3(1f);
			}
			else
			{
				vec5.Normalize();
			}
			Vec3 vec6 = Vec3.CrossProduct(vec5, vec4);
			vec4 = vec4 + vec5 * (num2 * (MBRandom.RandomFloat * 2f - 1f)) + vec6 * (num2 * (MBRandom.RandomFloat * 2f - 1f));
			vec4.Normalize();
		}
		Vec3 vec7 = vec + vec4 * 0.05f;
		Mat3 identity = Mat3.Identity;
		identity.f = vec4;
		identity.u = Vec3.Up;
		identity.Orthonormalize();
		Banner banner = null;
		try
		{
			if (r.A.Origin != null)
			{
				banner = r.A.Origin.Banner;
			}
		}
		catch (Exception)
		{
		}
		MissionWeapon missileWeapon = new MissionWeapon(_boltItem, null, banner, 1);
		Mission.Missile missile = Mission.AddCustomMissile(r.A, missileWeapon, vec7, vec4, identity, _boltSpeed, _boltSpeed, addRigidBody: false, null);
		if (missile == null)
		{
			return;
		}
		try
		{
			if (missile.Entity != null)
			{
				int multiMeshComponentCount = missile.Entity.MultiMeshComponentCount;
				if (multiMeshComponentCount == 0)
				{
					MetaMesh copy = MetaMesh.GetCopy("blaster_bolt_long_red", showErrors: false, mayReturnNull: true);
					if (copy != null)
					{
						missile.Entity.AddMultiMesh(copy);
					}
				}
				if (r.Shots < 2)
				{
					Log("custom bolt visual: item=" + _boltItem.StringId + " mesh components before=" + multiMeshComponentCount + " after=" + missile.Entity.MultiMeshComponentCount);
				}
			}
		}
		catch (Exception ex2)
		{
			if (r.Shots < 2)
			{
				Log("bolt visual check: " + ex2.Message);
			}
		}
		_own.Add(missile.Index);
		if (flag)
		{
			r.RecoilL = 0.1f;
		}
		else
		{
			r.RecoilR = 0.1f;
		}
		r.Shots++;
		_sBolts++;
		Sound(_sFire, vec7);
		if (_muzzlePsysId >= 0 && Near(vec7))
		{
			try
			{
				MatrixFrame identity2 = MatrixFrame.Identity;
				identity2.origin = vec7;
				identity2.rotation.f = vec4;
				identity2.rotation.u = Vec3.Up;
				identity2.rotation.Orthonormalize();
				Mission.Scene.CreateBurstParticle(_muzzlePsysId, identity2);
			}
			catch (Exception)
			{
				_muzzlePsysId = -1;
			}
		}
		if (r.Shots <= 2 && _debug)
		{
			Log("agent " + r.A.Index + " bolt from " + (flag ? "left" : "right") + " gun " + V(vec7) + " -> " + V(aim) + " missile " + missile.Index);
		}
	}

	private void ShieldBolts(float dt)
	{
		bool flag = false;
		for (int i = 0; i < _rigs.Count; i++)
		{
			if (_rigs[i].ShieldUp && (_rigs[i].State == St.Deployed || FxRollShield(_rigs[i])))
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			return;
		}
		MBReadOnlyList<Mission.Missile> missilesList = Mission.MissilesList;
		if (missilesList == null || missilesList.Count == 0)
		{
			return;
		}
		float shieldRadius = _shieldRadius;
		for (int j = 0; j < missilesList.Count; j++)
		{
			Mission.Missile missile = missilesList[j];
			if (missile == null || _handled.Contains(missile.Index))
			{
				continue;
			}
			MissionWeapon weapon = missile.Weapon;
			if (weapon.IsEmpty || weapon.Item == null || !IsBolt(weapon))
			{
				_handled.Add(missile.Index);
				continue;
			}
			Vec3 position = missile.GetPosition();
			Vec3 velocity = missile.GetVelocity();
			float length = velocity.Length;
			if (length < 1f)
			{
				continue;
			}
			Vec3 vec = velocity * (1f / length);
			float reach = length * dt * _lookahead + 0.3f;
			Agent shooterAgent = missile.ShooterAgent;
			Rig rig = null;
			float num = float.MaxValue;
			Vec3 entry = position;
			Vec3 oldPosition = missile.GetOldPosition();
			for (int k = 0; k < _rigs.Count; k++)
			{
				Rig rig2 = _rigs[k];
				if (!rig2.ShieldUp || (rig2.State != St.Deployed && !FxRollShield(rig2)) || rig2.A == shooterAgent || !rig2.A.IsActive() || (!_friendlyBolts && shooterAgent != null && !shooterAgent.IsEnemyOf(rig2.A)))
				{
					continue;
				}
				Vec3 lastPos = rig2.LastPos;
				lastPos.z += _shieldHeight;
				Vec3 vec2 = position - lastPos;
				float num2 = DkShield.Entry(vec2.x, vec2.y, vec2.z, vec.x, vec.y, vec.z, shieldRadius, reach);
				Vec3 vec3 = position;
				if (num2 >= 0f)
				{
					vec3 = position + vec * num2;
				}
				else
				{
					if (!(vec2.LengthSquared <= shieldRadius * shieldRadius))
					{
						continue;
					}
					Vec3 vec4 = position - oldPosition;
					float length2 = vec4.Length;
					if (length2 <= 0.0001f || length2 > Math.Max(5f, length * dt * 4f))
					{
						continue;
					}
					Vec3 vec5 = vec4 * (1f / length2);
					Vec3 vec6 = oldPosition - lastPos;
					float num3 = DkShield.Entry(vec6.x, vec6.y, vec6.z, vec5.x, vec5.y, vec5.z, shieldRadius, length2);
					if (num3 < 0f)
					{
						continue;
					}
					vec3 = oldPosition + vec5 * num3;
					num2 = num3 - length2;
				}
				if (!(vec3.z < rig2.LastPos.z - 0.1f) && num2 < num)
				{
					rig = rig2;
					num = num2;
					entry = vec3;
				}
			}
			if (rig != null)
			{
				Block(rig, missile, entry, vec, length, weapon);
			}
		}
	}

	private void Block(Rig r, Mission.Missile m, Vec3 entry, Vec3 dv, float speed, MissionWeapon mw)
	{
		_handled.Add(m.Index);
		Vec3 lastPos = r.LastPos;
		lastPos.z += _shieldHeight;
		Vec3 vec = entry - lastPos;
		vec.Normalize();
		Vec3 vec2 = vec - dv * 0.5f;
		vec2.Normalize();
		m.SetVelocity(vec2 * Math.Max(4f, Math.Min(12f, speed * 0.12f)));
		float num = BoltDamage(m, mw);
		float num2 = num * _shieldDrain;
		if (r.Regen)
		{
			r.Regen = false;
			Log("agent " + r.A.Index + " shield recharge interrupted at " + r.ShieldHp.ToString("0") + "/" + r.ShieldMax.ToString("0"));
		}
		r.ShieldHp -= num2;
		r.SinceShieldHit = 0f;
		r.Flash = 0.12f;
		r.Blocked++;
		_sHitsBlocked++;
		Sound(_sShieldHit, entry);
		if (_shieldPsysId >= 0 && Near(entry))
		{
			try
			{
				MatrixFrame identity = MatrixFrame.Identity;
				identity.origin = entry;
				Mission.Scene.CreateBurstParticle(_shieldPsysId, identity);
			}
			catch (Exception)
			{
				_shieldPsysId = -1;
			}
		}
		if (r.Blocked <= 12)
		{
			Log("agent " + r.A.Index + " shield stopped " + mw.Item.StringId + " (damage " + num.ToString("0") + ", drain " + num2.ToString("0.0") + ") shield now " + r.ShieldHp.ToString("0") + "/" + r.ShieldMax.ToString("0"));
		}
		if (r.ShieldHp <= 0f)
		{
			r.ShieldHp = 0f;
			DropShield(r, broken: true);
		}
	}

	private static float BoltDamage(Mission.Missile m, MissionWeapon ammo)
	{
		float num = 0f;
		try
		{
			WeaponComponentData currentUsageItem = ammo.CurrentUsageItem;
			if (currentUsageItem != null)
			{
				num += (float)currentUsageItem.ThrustDamage;
			}
		}
		catch (Exception)
		{
		}
		try
		{
			Agent shooterAgent = m.ShooterAgent;
			if (shooterAgent != null && shooterAgent.IsActive())
			{
				MissionWeapon wieldedWeapon = shooterAgent.WieldedWeapon;
				if (!wieldedWeapon.IsEmpty && wieldedWeapon.CurrentUsageItem != null && wieldedWeapon.CurrentUsageItem.IsRangedWeapon && wieldedWeapon.Item != ammo.Item)
				{
					num += (float)wieldedWeapon.CurrentUsageItem.ThrustDamage;
				}
			}
		}
		catch (Exception)
		{
		}
		if (!(num > 0f))
		{
			return 90f;
		}
		return num;
	}

	private void MissileRemoved(int index)
	{
		_handled.Remove(index);
		_own.Remove(index);
	}

	private bool Near(Vec3 p)
	{
		try
		{
			return Mission.Scene.LastFinalRenderCameraPosition.DistanceSquared(p) < _fxDistance * _fxDistance;
		}
		catch (Exception)
		{
			return true;
		}
	}

	private void Sound(int id, Vec3 pos)
	{
		if (id < 0)
		{
			return;
		}
		try
		{
			Mission.MakeSound(id, pos, soundCanBePredicted: false, isReliable: true, -1, -1);
		}
		catch (Exception)
		{
		}
	}

	private void Sparks(string psys, Vec3 pos, int count)
	{
		if (string.IsNullOrEmpty(psys) || psys == "-" || !Near(pos))
		{
			return;
		}
		MatrixFrame identity = MatrixFrame.Identity;
		identity.origin = pos;
		for (int i = 0; i < count; i++)
		{
			try
			{
				Mission.AddParticleSystemBurstByName(psys, identity, synchThroughNetwork: false);
			}
			catch (Exception)
			{
				break;
			}
		}
	}

	private void Steps(Rig r, Vec3 pos)
	{
		float num = r.Cycle * 3f;
		if (Math.Floor(num) != Math.Floor(r.StepPhase))
		{
			Sound(_sStep, pos);
		}
		r.StepPhase = num;
	}

	private void RollSound(Rig r, Vec3 pos, float camD)
	{
		if (r.State != St.Rolling || !(r.Speed > 1f) || _sRoll < 0 || !(camD < 80f) || _rollLoops >= _maxRollLoops)
		{
			StopLoop(r);
			return;
		}
		_rollLoops++;
		try
		{
			if (r.RollLoop == null)
			{
				r.RollLoop = SoundEvent.CreateEvent(_sRoll, Mission.Scene);
				r.RollLoop.SetPosition(pos);
				r.RollLoop.Play();
			}
			else if (!r.RollLoop.IsPlaying())
			{
				r.RollLoop.Stop();
				r.RollLoop = SoundEvent.CreateEvent(_sRoll, Mission.Scene);
				r.RollLoop.SetPosition(pos);
				r.RollLoop.Play();
			}
			else
			{
				r.RollLoop.SetPosition(pos);
			}
		}
		catch (Exception)
		{
			_sRoll = -1;
			StopLoop(r);
		}
	}

	private static void StopLoop(Rig r)
	{
		if (r.RollLoop != null)
		{
			try
			{
				r.RollLoop.Stop();
			}
			catch (Exception)
			{
			}
			r.RollLoop = null;
		}
	}

	private void HideRig(Rig r)
	{
		try
		{
			if (r.P != null)
			{
				for (int i = 0; i < r.P.Length; i++)
				{
					if ((object)r.P[i] != null)
					{
						r.P[i].SetVisibilityExcludeParents(visible: false);
					}
				}
			}
			if ((object)r.Shield != null)
			{
				r.Shield.SetVisibilityExcludeParents(visible: false);
			}
		}
		catch (Exception)
		{
		}
		StopLoop(r);
	}

	private void HideAll()
	{
		RestorePlayerCamera();
		foreach (Rig rig in _rigs)
		{
			HideRig(rig);
		}
		_rigs.Clear();
		_byAgent.Clear();
		_bursts.Clear();
	}

	private void Summary(string when)
	{
		if (_sBolts + _sHitsBlocked + _sCharges != 0 || _rigs.Count != 0)
		{
			_f.Log("summary (" + when + "): droidekas " + _rigs.Count + ", engine shots " + _sCharges + " (sunk " + _sChargesSunk + ", not deployed " + _sDropped + "), bolts fired " + _sBolts + ", enemy bolts stopped by shields " + _sHitsBlocked + ", shield breaks " + _sBreaks + ", shield recharges to full " + _sRecharges + ", folds " + _sRolls + ", unfolds " + _sUnfolds);
		}
	}

	protected override void OnEndMission()
	{
		RestorePlayerCamera();
		try
		{
			Summary("mission end");
		}
		catch (Exception)
		{
		}
		foreach (Rig rig in _rigs)
		{
			StopLoop(rig);
		}
		_rigs.Clear();
		_byAgent.Clear();
		_bursts.Clear();
		_handled.Clear();
		_own.Clear();
		base.OnEndMission();
	}

	public override void OnRemoveBehavior()
	{
		RestorePlayerCamera();
		try
		{
			if (_subscribed && Mission != null)
			{
				Mission.OnMissileRemovedEvent -= MissileRemoved;
			}
		}
		catch (Exception)
		{
		}
		_subscribed = false;
		foreach (Rig rig in _rigs)
		{
			StopLoop(rig);
		}
		_rigs.Clear();
		_byAgent.Clear();
		_bursts.Clear();
		base.OnRemoveBehavior();
	}

	private static string V(Vec3 v)
	{
		return v.x.ToString("0.0", CultureInfo.InvariantCulture) + "," + v.y.ToString("0.0", CultureInfo.InvariantCulture) + "," + v.z.ToString("0.0", CultureInfo.InvariantCulture);
	}
}
