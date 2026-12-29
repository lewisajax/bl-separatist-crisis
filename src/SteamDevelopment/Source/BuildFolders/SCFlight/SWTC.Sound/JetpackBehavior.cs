using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Reflection;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Engine.GauntletUI;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TaleWorlds.ScreenSystem;

namespace SWTC.Sound;

internal sealed class JetpackBehavior : MissionBehavior
{
	private sealed class Jet
	{
		public Agent A;

		public float Aviation;

		public float AviationXpSeconds;

		public string Name;

		public string Act = "";

		public int Side;

		public bool Player;
        public bool PlayerAscending, ManualLanding;
        public float PlayerHoverHeight;
        public Agent AirCombatTarget, AirLook;
        public bool AirAttackOwned, AirTriggerHeld, AirLookOwned, AirInputAttached;
        public float NextAirTarget, NextAirWeapon, NextAirTrigger, AirTriggerStart, LastAirShotAt;
        public bool AirTargetVisible;

		public bool Air;

		public bool Thrust;

		public bool HasCmd;

		public bool LandCheck;

		public bool HasValid;

		public bool SpeedCapped;

		public bool ActionOn;

		public bool ForceDown;

		public bool Hero;

		public bool NoGravOn;

		public bool NeedNoGrav;

		public bool Test;

		public Vec3 P;

		public Vec3 LastValid;

		public Vec3 LastMeas;

		public Vec2 V;

		public Vec2 VMeas;

		public float Vz;

		public float Fuel;

		public float GroundT;

		public float AirT;

		public float NextThink;

		public float Cooldown;

		public float CmdZ;

		public float LandHp;

		public float MaxH;

		public float NoFootT;

		public float NextFx;

		public float TakeoffZ;

		public float IntH;

		public float VzMeas;

		public float MaxA;

		public float MaxV = -1f;

		public bool HasMeas;

		public float LandedAt = -100f;

		public int Plan;

		public Vec2 HopTo;

		public float HopLen;

		public float HopH;

		public float HoverLeft;

		public float HoverFloor;

		public float HopStartT;

		public int Route;

		public int FuelStep;

		public bool FullAnnounced = true;

		public SoundEvent Loop;

		public int LoopSoundId = -1;

		public int AirShots;

		public int Samples;

		public int Frames;

		public float DashT;

		public float DashCd;

		public float TelT;

		public float HSpdMax;

		public float LeanDeg;

		public float LastAirTap = -100f;

		public int PoseSets;

		public int PoseLost;

		public int Dashes;

		public int TelLines;

		public int Resyncs;

		public string PoseWant = "";

		public bool PoseWarned;

		public bool InputCleared;

		public bool Tracked;

		public bool HopHovered;

		public int MoveOn = -1;

		public bool DpSet;

		public bool TargetSet;

		public bool Scripted;

		public float DpMax;

		public float DpCombat;

		public float DpReach;

		public float DpAppliedMax;

		public float LimitSet = -1f;

		public float NextScript;

		public float LiftBadT;

		public float BaseLimit;

		public bool LimitMult;

		public int SpeedLogged;

		public float TopNow = -1f;

		public float WroteMax;

		public float WroteCombat;

		public float HopHoverLeft;

		public Exhaust Ex;

		public string Item = "";

		public bool Igniting;

		public bool Ignited;

		public bool PreRaised;

		public bool LowBeeped;

		public bool AirFixOn;

		public bool NozOk;

		public bool NozTried;

		public bool FlTried;

		public bool LandHard;

		public bool PreChecked;

		public float IgniteT;

		public float IgnTop0 = -1f;

		public float IgnTopLift = -1f;

		public float PreRaiseT = -100f;

		public float ThrustSince = -1f;

		public float LastCut = -100f;

		public float FlLen;

		public int IgniteFrames;

		public int AirFixFrames;

		public int Kind = -1;

		public string IgnAct = "";

		public Vec3 Noz;

		public GameEntity[] Fl;
	}

	private sealed class Exhaust
	{
		public GameEntity E;

		public readonly List<ParticleSystem> Ps = new List<ParticleSystem>();

		public bool On;

		public float Rate = -1f;
	}

	private const int R_TELEPORT = 1;

	private const int R_TARGETZ = 2;

	private const int R_ACCEL = 3;

	private const int R_ACCEL_NOGRAV = 4;

	private const int R_TELEPORT_FIXED = 5;

	private const int R_VISUAL = 6;

	private static JetpackBehavior _active;

	private static bool _patchTried;

	private static bool _patched;

	private static string _patchNote = "not tried";

	private readonly Feature _f;

	private readonly Settings _s;

	private readonly JetTuning _t = new JetTuning();

	private readonly Dictionary<int, Jet> _jets = new Dictionary<int, Jet>();

	private readonly List<string> _items;

	private readonly List<string> _troops;

	private readonly List<string> _named;

	private readonly List<string> _sceneBlock;

	private readonly List<string> _particleNames;

	private readonly List<string> _townBlock;

	private string _townFlight = "player";

	private string _siegeFlight = "off";

	private bool _townPackBattle = true;

	private bool _aiHere = true;

	private bool _peacefulOk;

	private readonly List<int> _particles = new List<int>();

	private readonly List<Agent> _enemyScratch = new List<Agent>();

	private InputKey _key = InputKey.R;

	private InputKey _key2 = InputKey.Invalid;

	private string _routeSetting;

	private string _playerSteer;

	private string _aiMode;

	private string _fallGuard;

	private string _airAction;

	private string _who;

	private string _activate;
    private bool _flightKeyWasDown, _flightKeyPressed;
    private bool HoldHoverFlight => _activate == "hold_hover";

	private bool _hud;

	private bool _fieldOnly;

	private bool _debug;

	private bool _fxWhenGliding;

	private bool _dbl;

	private bool _suppressJump;

	private bool _aiHeroes;

	private bool _namedPlayer;

	private float _airSpeedLimit;

	private float _maxAirTime;

	private float _guardSeconds;

	private float _dtWindow;

	private float _aiThink;

	private float _aiMinFuel;

	private float _aiHopMin;

	private float _aiHopMax;

	private float _aiHopHeight;

	private float _aiHopSpeed;

	private float _aiHopCooldown;

	private float _aiHopChance;

	private float _aiHoverMin;

	private float _aiHoverRange;

	private float _aiHoverHeight;

	private float _aiHoverTime;

	private float _aiHoverCooldown;

	private float _aiHoverChance;

	private float _aiShare;

	private int _aiMaxAir;

	private int _aiCap;

	private int _thinkBudget;

	private int _maxLoops;

	private int _fxMaxPerFrame;

	private float _fxInterval;

	private float _fxRange;

	private float _logEvery;

	private float _perfEvery;

	private int _sLoop = -1;

	private int _sGlide = -1;

	private int _sStart = -1;

	private int _sStop = -1;

	private readonly List<int> _order = new List<int>();

	private int _orderAt;

	private int _probeMinUp;

	private float _probeRatio;

	private float _probeMinH;

	private float _probeMaxT;

	private float _probeRatioI;

	private float _probeFloor;

	private bool _probeVisual;

	private bool _visualFallback;

	private float _gravity;

	private float _accGain;

	private float _accMax;

	private float _accMaxH;

	private float _accGainH;

	private readonly LiftProbe _probe = new LiftProbe();

	private readonly LiftProbe _watch = new LiftProbe();

	private int _probeJet = -1;

	private string _routeLog = "";

	private string _style = "battlefront";

	private string _airMoveSetting = "auto";

	private string _exMode = "attached";

	private string _airDash = "double_tap";

	private bool _bf;

	private const int M_NATIVE = 0;

	private const int M_TELEPORT = 1;

	private const int M_ACCEL = 2;

	private const int M_TARGET = 3;

	private const int M_SPEED = 4;

	private const int M_TPN = 5;

	private float _moveLead;

	private float _speedMult;

	private float _speedReach;

	private float _probeSettle;

	private float _probeLag;

	private const int RM_NONE = 0;

	private const int RM_CONSOLE = 1;

	private const int RM_LIMIT = 2;

	private const int RM_BOTH = 3;

	private string _raiseSetting = "auto";

	private string _raiseNote = "not probed";

	private string _moveOrderNote = "";

	private int _raiseMethod = 1;

	private int _speedLogFlights;

	private int _speedLogs;

	private bool _spOn;

	private bool _spDone;

	private bool _raiseWorks = true;

	private bool _routeHeldOnce;

	private readonly List<float> _spSteps = new List<float>();

	private int _spJet = -1;

	private int _spIdx;

	private int _spPhase;

	private int _spFrames;

	private float _spBaseTop;

	private float _spBaseMax;

	private float _spBaseCombat;

	private float _spBestTop;

	private float _spStartT = -1f;

	private float _moveGrace;

	private float _liftGraceUntil = -1f;

	private string _spResults = "";

	private readonly List<Vec2> _lagBuf = new List<Vec2>();

	private int _tpEvery;

	private bool _liftCheck;

	private bool _aiScripted;

	private readonly List<int> _moveOrder = new List<int>();

	private int _moveAt;

	private int _move = 1;

	private bool _moveDecided;

	private float _hpT;

	private float _hpModel;

	private float _hpMeas;

	private float _hpMinSpeed = 4f;

	private float _hpNeedT = 0.6f;

	private float _hpRatio = 0.5f;

	private float _resyncDist = 1.5f;

	private string _moveLog = "";

	private ActionIndexCache _actAir;

	private ActionIndexCache _actFast;

	private ActionIndexCache _actLand;

	private bool _actAirOk;

	private bool _actFastOk;

	private bool _actLandOk;

	private bool _quietInput;

	private int _actChannel;

	private float _actFastSpeed;

	private string _airActionFast;

	private string _landAction;

	private float _lean;

	private float _leanSpeed;

	private int _leanSets;

	private int _leanHeld;

	private int _leanChecks;

	private readonly List<int> _exIds = new List<int>();

	private readonly List<string> _exNames = new List<string>();

	private readonly List<Exhaust> _exFree = new List<Exhaust>();

	private int _exBurstId = -1;

	private int _exMax;

	private int _exAll;

	private int _exMade;

	private int _exDenied;

	private int _exFailed;

	private float _exThrust;

	private float _exGlide;

	private float _exDash;

	private float _exBack;

	private float _exUp;

	private float _exScale;

	private InputKey _dashKey = InputKey.Invalid;

	private bool _dashKeyPressed;

	private int _dashes;

	private int _poseSets;

	private int _poseLost;

	private int _resyncs;

	private int _telAI;

	private int _telMax;

	private int _telLines;

	private bool _telemetry;

	private float _hSpdMaxAll;

	private float _aiFireMin;

	private float _aiFireMax;

	private float _aiFireRange;

	private float _aiReposition;

	private float _aiHopHover;

	private int _barStyle = 1;

	private int _barIcon = 1;

	private bool _barFade;

	private bool _barTicks;

	private float _barFadeAfter;

	private float _barLow;

	private float _barFullT;

	private float _barShown = -1f;

	private float _barFlash = -1f;

	private const int AF_NONE = 0;

	private const int AF_UPDATE = 1;

	private const int AF_LIMIT = 2;

	private const int AF_GRAVITY = 3;

	private const int AF_REWRITE = 4;

	private float _igniteSec;

	private float _lowFuelAt;

	private float _landHardSpeed;

	private float _flameLen;

	private float _flameIdle;

	private float _flameWidth;

	private float _fallSpeed;

	private int _igniteFrames;

	private int _airFixMode = -1;

	private int _airFixEvery;

	private bool _ignitePreraise;

	private bool _igniteAI;

	private bool _preraiseOnTap;

	private bool _airProbeOn;

	private bool _aqDone;

	private bool _animKit;

	private bool _exNozzle;

	private string _airFixSetting = "auto";

	private string _aqNote = "not run";

	private string _animNote = "";

	private string _flameNote = "off";

	private string _nozNote = "";

	private int _sIgnite = -1;

	private int _sCutoff = -1;

	private int _sLow = -1;

	private int _sFail = -1;

	private int _sEmergency = -1;

	private int _sDash = -1;

	private int _nIgnite;

	private int _nLaunch;

	private int _nLoop;

	private int _nCutoff;

	private int _nLand;

	private int _nLow;

	private int _nFail;

	private int _nEmergency;

	private int _nDash;

	private int _nIgnAbort;

	private int _nPreHeld;

	private int _nPreLost;

	private int _nPreGround;

	private int _nPreGroundNo;

	private int _ignitions;

	private readonly List<string> _nozPat = new List<string>();

	private readonly List<Vec3> _nozPos = new List<Vec3>();

	private readonly List<string> _flPat = new List<string>();

	private readonly List<string> _flMesh = new List<string>();

	private List<string> _pistolPat;

	private List<string> _saberPat;

	private ActionIndexCache _kHovR;

	private ActionIndexCache _kHovP;

	private ActionIndexCache _kHovS;

	private ActionIndexCache _kFall;

	private ActionIndexCache _kTake;

	private ActionIndexCache _kLandS;

	private ActionIndexCache _kLandH;

	private bool _kOk;

	private bool _kTakeOk;

	private bool _kLandOk;

	private bool _kFallOk;

	private int _kSets;

	private int _kLost;

	private int _kTakeSets;

	private int _kLandSets;

	private int _kKinds0;

	private int _kKinds1;

	private int _kKinds2;

	private int _aqJet = -1;

	private int _aqIdx;

	private int _aqPhase;

	private int _aqFr;

	private int _aqOk = -1;

	private float _aqBaseTop;

	private float _aqBaseMax;

	private float _aqBaseCombat;

	private float _aqT0;

	private string _aqRes = "";

	private int _flMade;

	private int _flFail;

	private int _flFrames;

	private bool _selfTest;

	private int _selfJet = -1;

	private float _selfNext = -1f;

	private int _selfTrials;

	private bool _selfDone;

	private float _time;

	private float _nextLog;

	private float _nextEnemyScan;

	private float _nextPerf;

	private float _lastDt = 0.016f;

	private bool _gateDone;

	private bool _allowed;

	private bool _cleaned;

	private bool _helloShown;

	private string _gateNote = "not checked yet (waits for the battle phase)";

	private int _route = 1;

	private bool _routeDecided;

	private string _routeNote = "";

	private float _tapT = -100f;

	private string _jumpKeyName = "Space";

	private bool _jumpPressed;

	private bool _jumpDown;

	private readonly int[] _airSide = new int[2];

	private readonly int[] _capSide = new int[2];

	private readonly int[] _wearSide = new int[2];

	private int _mountedNow;

	private int _heroesNow;

	private int _takeoffP;

	private int _takeoffAI;

	private int _hops;

	private int _hovers;

	private int _landings;

	private int _landDamage;

	private int _fuelEmpty;

	private int _recharged;

	private int _rescues;

	private int _forcedDown;

	private int _diedAir;

	private int _airShotsP;

	private int _airShotsAI;

	private int _fallBlocked;

	private int _fallSeen;

	private int _hopRejected;

	private int _routeSwitches;

	private int _loopsNow;

	private int _dblTakeoffs;

	private int _jumpSuppressed;

	private float _maxHeightAll;

	private float _maxActualAll;

	private int _lastEvents;

	private int _inputSrcVec;

	private int _inputSrcFlags;

	private int _inputSrcKeys;

	private int _blockedWall;

	private int _blockedBoundary;

	private int _blockedUp;

	private bool _obstacleCheck;

	private float _strafeSign = 1f;

	private int _inputLogs;

	private readonly Stopwatch _sw = new Stopwatch();

	private long _perfTicks;

	private long _perfMaxTicks;

	private long _perfTicksAll;

	private long _perfMaxAll;

	private int _perfFrames;

	private int _perfFramesAll;

	private int _thinksWin;

	private int _deferredWin;

	private int _raysWin;

	private int _floorsWin;

	private int _airMaxWin;

	private int _fixedTicksWin;

	private int _thinksThisFrame;

	private bool _fuelBar;

	private int _hudState;

	private GauntletLayer _hudLayer;

	private JetFuelVM _hudVM;

	private ScreenBase _hudScreen;

	private string _hudNote = "not started";

	private int _tpCount;

	private int _speedReapplied;

	private int _speedWarn;

	private int _scriptCount;

	private int _targetCount;

	private bool _spOkConsole;

	private bool _spOkLimit;

	private int _autopilot;

	private bool _apActive;

	private bool _apDone;

	private bool _apPrevDown;

	private float _apStart = -1f;

	private Vec2 _apInput;

	private string _actNote = "";

	public override MissionBehaviorType BehaviorType => MissionBehaviorType.Other;

	public JetpackBehavior(Feature f, Settings s)
	{
		_f = f;
		_s = s;
		_t.Climb = s.F("climb_speed", 5f);
		_t.VAccel = s.F("vertical_accel", 14f);
		_t.Glide = s.F("glide_descent", 2.5f);
		_t.EmptyDescent = s.F("empty_descent", 5f);
		_t.LandSpeed = s.F("land_speed", 1.5f);
		_t.MaxHeight = s.F("max_height", 12f);
		_t.FlySpeed = s.F("fly_speed", 9f);
		_t.Accel = s.F("air_accel", 10f);
		_t.Brake = s.F("air_brake", 6f);
		_t.FuelMax = Math.Max(0.5f, s.F("fuel_seconds", 6f));
		_t.GlideRate = s.F("glide_fuel_rate", 0.2f);
		_t.HoverRate = s.F("hover_fuel_rate", 0.6f);
		_t.MinTakeoff = s.F("min_takeoff_fuel", 1f);
		_t.RechargeDelay = s.F("recharge_delay", 1.5f);
		_t.RechargeRate = s.F("recharge_rate", 0.75f);
		_t.Kick = s.F("takeoff_kick", 3f);
		_activate = s.Str("activate", "double_jump").ToLowerInvariant();
		_dbl = _activate != "key" && !HoldHoverFlight;
		_dtWindow = Math.Max(0.1f, s.F("double_tap_window", 0.3f));
		_suppressJump = s.B("suppress_jump_in_flight", def: true);
		_key = Key(s.Str("key", "R"), InputKey.R);
		_key2 = Key(s.Str("key2", "-"), InputKey.Invalid);
		_who = s.Str("who", "test").ToLowerInvariant();
		if (_who != "named" && _who != "all_wearers")
		{
			_who = "test";
		}
		_namedPlayer = s.B("named_includes_player", def: true);
		_aiHeroes = s.B("ai_heroes", def: true);
		_routeSetting = s.Str("lift_route", "auto").ToLowerInvariant();
		_playerSteer = s.Str("player_steer", "code").ToLowerInvariant();
		_aiMode = s.Str("ai_mode", "mixed").ToLowerInvariant();
		_fallGuard = s.Str("fall_guard", "block").ToLowerInvariant();
		_airAction = s.Str("air_action", "act_jump_loop").Trim();
		_hud = s.B("hud", def: true);
		_fuelBar = s.B("fuel_bar", def: true);
		_fieldOnly = s.B("field_only", def: true);
		_townFlight = FlightRule(s.Str("town_flight", "player"));
		_siegeFlight = FlightRule(s.Str("siege_flight", "off"));
		_townPackBattle = s.B("town_pack_from_battle_set", def: true);
		_debug = s.B("debug", def: false);
		_fxWhenGliding = s.B("exhaust_when_gliding", def: true);
		_airSpeedLimit = s.F("air_native_speed_limit", 0.3f);
		_obstacleCheck = s.B("obstacle_check", def: true);
		_autopilot = (int)s.F("player_autopilot", 0f);
		_selfTest = s.B("self_test", def: false);
		_strafeSign = ((s.F("strafe_sign", 1f) < 0f) ? (-1f) : 1f);
		_maxAirTime = s.F("max_air_time", 30f);
		_guardSeconds = s.F("fall_guard_seconds", 2f);
		_aiThink = Math.Max(0.1f, s.F("ai_think", 0.5f));
		_aiMinFuel = s.F("ai_min_fuel", 3f);
		_aiHopMin = s.F("ai_hop_min", 12f);
		_aiHopMax = s.F("ai_hop_max", 40f);
		_aiHopHeight = s.F("ai_hop_height", 6f);
		_aiHopSpeed = s.F("ai_hop_speed", 9f);
		_aiHopCooldown = s.F("ai_hop_cooldown", 8f);
		_aiHopChance = s.F("ai_hop_chance", 0.5f);
		_aiHoverMin = s.F("ai_hover_min", 10f);
		_aiHoverRange = s.F("ai_hover_range", 70f);
		_aiHoverHeight = s.F("ai_hover_height", 5f);
		_aiHoverTime = s.F("ai_hover_time", 3.5f);
		_aiHoverCooldown = s.F("ai_hover_cooldown", 10f);
		_aiHoverChance = s.F("ai_hover_chance", 0.35f);
		_aiMaxAir = (int)s.F("ai_max_airborne", 6f);
		_aiShare = s.F("ai_airborne_share", 0.25f);
		_aiCap = (int)s.F("ai_max_airborne_cap", 16f);
		_thinkBudget = Math.Max(1, (int)s.F("ai_think_per_frame", 6f));
		_maxLoops = (int)s.F("max_loops", 6f);
		_fxMaxPerFrame = (int)s.F("exhaust_max_per_frame", 10f);
		_fxInterval = Math.Max(0.02f, s.F("exhaust_interval", 0.07f));
		_fxRange = s.F("exhaust_range", 120f);
		_logEvery = Math.Max(2f, s.F("log_every", 10f));
		_perfEvery = Math.Max(5f, s.F("perf_every", 30f));
		_probeMinUp = Math.Max(6, (int)s.F("probe_min_up_frames", 40f));
		_probeRatio = s.F("probe_held_ratio", 0.85f);
		_probeMinH = s.F("probe_min_height", 1.5f);
		_probeMaxT = s.F("probe_max_seconds", 4f);
		_probeRatioI = s.F("probe_ratio_of_intended", 0.6f);
		_probeFloor = s.F("probe_floor", 0.8f);
		_probeVisual = s.B("probe_visual", def: true);
		_visualFallback = s.B("visual_fallback", def: false);
		_gravity = s.F("gravity", 9.81f);
		_accGain = s.F("accel_gain", 6f);
		_accGainH = s.F("accel_gain_h", 3f);
		_accMax = s.F("accel_max", 30f);
		_accMaxH = s.F("accel_max_h", 12f);
		_style = s.Str("flight_style", "battlefront").Trim().ToLowerInvariant();
		if (_style != "classic")
		{
			_style = "battlefront";
		}
		_bf = _style == "battlefront";
		_t.GlideSpeed = _t.FlySpeed;
		_t.Drag = _t.Brake;
		_t.KickFwd = 0f;
		_t.DashSpeed = 0f;
		if (_bf)
		{
			_t.Kick = s.F("bf_boost_up", 8f);
			_t.KickFwd = s.F("bf_boost_forward", 8f);
			_t.Climb = s.F("bf_climb_speed", 6f);
			_t.VAccel = s.F("bf_vertical_accel", 20f);
			_t.Glide = s.F("bf_glide_descent", 4.5f);
			_t.EmptyDescent = s.F("bf_empty_descent", 7f);
			_t.LandSpeed = s.F("bf_land_speed", 2.5f);
			_t.MaxHeight = s.F("bf_max_height", 14f);
			_t.FlySpeed = s.F("bf_air_speed", 14f);
			_t.GlideSpeed = s.F("bf_glide_speed", 9f);
			_t.Accel = s.F("bf_air_accel", 16f);
			_t.Drag = s.F("bf_air_drag", 3f);
			_t.DashSpeed = s.F("bf_dash_speed", 20f);
			_t.DashTime = s.F("bf_dash_time", 0.35f);
			_t.DashFuel = s.F("bf_dash_fuel", 1f);
			_t.DashCooldown = s.F("bf_dash_cooldown", 1.2f);
			_t.FuelMax = Math.Max(0.5f, s.F("bf_fuel_seconds", 4f));
			_t.GlideRate = s.F("bf_glide_fuel_rate", 0f);
			_t.HoverRate = s.F("bf_hover_fuel_rate", 0.8f);
			_t.MinTakeoff = s.F("bf_min_takeoff_fuel", 1f);
			_t.RechargeDelay = s.F("bf_recharge_delay", 1f);
			_t.RechargeRate = s.F("bf_recharge_rate", 1f);
			_aiHopSpeed = s.F("bf_ai_hop_speed", 13f);
			_aiHopMax = s.F("bf_ai_hop_max", 45f);
			_aiHopCooldown = s.F("bf_ai_hop_cooldown", 4f);
			_aiHopChance = s.F("bf_ai_hop_chance", 0.6f);
			_aiMinFuel = s.F("bf_ai_min_fuel", 2.5f);
		}
		_aiMinFuel = Math.Min(_aiMinFuel, _t.FuelMax * 0.9f);
		_aiFireMin = s.F("ai_fire_min", 12f);
		_aiFireMax = s.F("ai_fire_max", 55f);
		_aiFireRange = s.F("ai_fire_range", 30f);
		_aiReposition = s.F("ai_reposition", 12f);
		_aiHopHover = s.F("ai_hop_hover", 0.4f);
		_airDash = s.Str("air_dash", "double_tap").Trim().ToLowerInvariant();
		_dashKey = Key(s.Str("dash_key", "-"), InputKey.Invalid);
		_airMoveSetting = s.Str("air_move", "auto").Trim().ToLowerInvariant();
		if (_airMoveSetting == "auto")
		{
			foreach (string item in JetMath.List(s.Str("air_move_order", "target, speed, native")))
			{
				int num = MoveId(item);
				if (num == 5 || num == 1)
				{
					_moveOrderNote += "teleport_n left out of auto (it lost the lift in the v2_fix1 test); ";
				}
				else if (num >= 0 && !_moveOrder.Contains(num))
				{
					_moveOrder.Add(num);
				}
			}
			if (_moveOrder.Count == 0)
			{
				_moveOrder.Add(0);
			}
		}
		else
		{
			int num2 = MoveId(_airMoveSetting);
			_moveOrder.Add((num2 >= 0) ? num2 : 0);
			_moveDecided = true;
		}
		_move = _moveOrder[0];
		_hpMinSpeed = s.F("air_move_probe_speed", 4f);
		_hpNeedT = s.F("air_move_probe_seconds", 0.6f);
		_hpRatio = s.F("air_move_probe_ratio", 0.5f);
		_resyncDist = s.F("air_move_resync", 1.5f);
		_moveLead = Math.Max(0.05f, s.F("air_move_target_lead", 0.25f));
		_speedMult = Math.Max(1f, s.F("air_speed_multiplier", 3.5f));
		_speedReach = Math.Max(0.05f, s.F("air_speed_reach", 0.3f));
		_tpEvery = Math.Max(1, (int)s.F("air_move_teleport_every", 3f));
		_liftCheck = s.B("air_move_lift_check", def: true);
		_aiScripted = s.B("air_move_ai_scripted", def: true);
		_probeSettle = Math.Max(0f, s.F("probe_settle_seconds", 0.4f));
		_raiseSetting = s.Str("air_speed_method", "auto").Trim().ToLowerInvariant();
		_raiseMethod = RaiseId(_raiseSetting);
		if (_raiseMethod < 0)
		{
			_raiseMethod = 1;
		}
		_spOn = s.B("speed_probe", def: true);
		foreach (string item2 in JetMath.List(s.Str("speed_probe_steps", "1.3, 2, 3.5")))
		{
			if (float.TryParse(item2, NumberStyles.Float, CultureInfo.InvariantCulture, out var result) && result > 1f)
			{
				_spSteps.Add(result);
			}
		}
		if (_spSteps.Count == 0)
		{
			_spSteps.Add(2f);
		}
		_moveGrace = Math.Max(0f, s.F("air_move_switch_grace", 2.5f));
		_speedLogFlights = (int)s.F("speed_log_flights", 6f);
		_probeLag = Math.Max(0f, s.F("probe_lag_seconds", 0.35f));
		_quietInput = s.B("air_quiet_input", def: true);
		_airActionFast = s.Str("air_action_fast", "act_jump_forward_loop").Trim();
		_actFastSpeed = s.F("air_action_fast_speed", 7f);
		_actChannel = (int)s.F("air_action_channel", 0f);
		_landAction = s.Str("land_action", "-").Trim();
		_lean = s.F("air_lean", 0f);
		_leanSpeed = Math.Max(1f, s.F("air_lean_speed", 12f));
		_exMode = s.Str("exhaust_mode", "attached").Trim().ToLowerInvariant();
		if (_exMode != "burst")
		{
			_exMode = "attached";
		}
		_exNames.AddRange(JetMath.List(s.Str("exhaust_attached", "psys_game_missile_flame, psys_game_burning_jar_trail, psys_game_missile_trail")));
		_exThrust = s.F("exhaust_thrust_rate", 1f);
		_exGlide = s.F("exhaust_glide_rate", 0.35f);
		_exDash = s.F("exhaust_dash_rate", 1.8f);
		_exBack = s.F("exhaust_offset_back", 0.28f);
		_exUp = s.F("exhaust_offset_up", 1.05f);
		_exScale = s.F("exhaust_scale", 1f);
		_exMax = Math.Max(0, (int)s.F("exhaust_max_emitters", 12f));
		_telemetry = s.B("telemetry", def: true);
		_telAI = (int)s.F("telemetry_ai", 2f);
		_telMax = (int)s.F("telemetry_max_lines", 400f);
		_barStyle = (int)s.F("fuel_bar_style", 1f);
		if (_barStyle < 1 || _barStyle > 3)
		{
			_barStyle = 1;
		}
		_barIcon = (int)s.F("fuel_bar_icon", 1f);
		_barTicks = s.B("fuel_bar_ticks", def: true);
		_barFade = s.B("fuel_bar_fade", def: false);
		_barFadeAfter = s.F("fuel_bar_fade_after", 3f);
		_barLow = s.F("fuel_bar_low", 0.3f);
		_igniteSec = Math.Max(0f, s.F("ignite_seconds", 0.15f));
		_igniteFrames = Math.Max(0, (int)s.F("ignite_min_frames", 8f));
		_ignitePreraise = s.B("ignite_preraise", def: true);
		_igniteAI = s.B("ignite_ai", def: true);
		_preraiseOnTap = s.B("preraise_on_tap", def: true);
		_airProbeOn = s.B("speed_probe_air", def: true);
		_airFixSetting = s.Str("air_speed_fix", "auto").Trim().ToLowerInvariant();
		_airFixMode = AirFixId(_airFixSetting);
		_airFixEvery = Math.Max(1, (int)s.F("air_speed_fix_every", 1f));
		_animKit = s.Str("air_anim", "stock").Trim().ToLowerInvariant() == "kit";
		_pistolPat = JetMath.List(s.Str("kit_pistol_items", "*pistol*, *dl44*, *se14*, *dh17*"));
		_saberPat = JetMath.List(s.Str("kit_saber_items", "*saber*, *vibro*"));
		_fallSpeed = s.F("kit_fall_speed", 3.5f);
		_landHardSpeed = s.F("land_hard_speed", 4f);
		_lowFuelAt = s.F("low_fuel_beep_at", 0.25f);
		_exNozzle = s.B("exhaust_at_nozzles", def: true);
		string[] array = s.Str("nozzles", "sw_jet_mando 0.142 -0.249 0.996; sw_jet_clone 0.179 -0.283 1.044; sw_mcl_kervis_* 0.145 -0.249 1.134; sw_mcl_fett_* 0.145 -0.223 1.134").Split(new char[1] { ';' });
		foreach (string text in array)
		{
			string[] array2 = text.Trim().Split(new char[2] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
			if (array2.Length == 4 && float.TryParse(array2[1], NumberStyles.Float, CultureInfo.InvariantCulture, out var result2) && float.TryParse(array2[2], NumberStyles.Float, CultureInfo.InvariantCulture, out var result3) && float.TryParse(array2[3], NumberStyles.Float, CultureInfo.InvariantCulture, out var result4))
			{
				_nozPat.Add(array2[0]);
				_nozPos.Add(new Vec3(Math.Abs(result2), result3, result4));
			}
			else if (text.Trim().Length > 0 && text.Trim() != "-")
			{
				_nozNote = _nozNote + "unreadable nozzle entry '" + text.Trim() + "'; ";
			}
		}
		array = s.Str("flame_meshes", "-").Split(new char[1] { ';' });
		for (int i = 0; i < array.Length; i++)
		{
			string[] array3 = array[i].Trim().Split(new char[2] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
			if (array3.Length == 2)
			{
				_flPat.Add(array3[0]);
				_flMesh.Add(array3[1]);
			}
		}
		_flameLen = s.F("flame_length", 0.45f);
		_flameIdle = s.F("flame_idle_length", 0.15f);
		_flameWidth = s.F("flame_width", 1f);
		_probe.MinIntended = 1f;
		_probe.Floor = _probeFloor;
		_probe.Ratio = _probeRatioI;
		_watch.MinIntended = 1.5f;
		_watch.Floor = _probeFloor;
		_watch.Ratio = 0.5f;
		_items = JetMath.List(s.Str("items", "sw_jet_mando, sw_jet_clone, sw_mcl_*_jetpack"));
		_troops = JetMath.List(s.Str("troops", "sw_test_jet_*"));
		_named = JetMath.List(s.Str("named_troops", "*_jet_trooper, *_jet_warrior, sw_test_jet_*, sw_test_mcl_jettrooper"));
		_townBlock = JetMath.List(s.Str("town_scene_block", "*naval*, *ship*, *_sv, *conversation*, *interior*, *tavern*, *dungeon*, *prison*, *stealth*"));
		_sceneBlock = JetMath.List(s.Str("scene_block", "*town*, *castle*, *interior*, *arena*, *hideout*, *tavern*, *village_center*, *naval*, *ship*"));
		_particleNames = JetMath.List(s.Str("exhaust_particles", "psys_game_burning_jar_trail, psys_smoke"));
		if (_routeSetting == "auto")
		{
			foreach (string item3 in JetMath.List(s.Str("lift_order", "accel, accel_nograv, targetz, teleport_fixed, teleport")))
			{
				int num3 = RouteId(item3);
				if (num3 > 0 && num3 != 6 && !_order.Contains(num3))
				{
					_order.Add(num3);
				}
			}
			if (_visualFallback)
			{
				_order.Add(6);
			}
			if (_order.Count == 0)
			{
				_order.Add(3);
			}
		}
		else
		{
			int num4 = RouteId(_routeSetting);
			_order.Add((num4 > 0) ? num4 : 3);
		}
		_route = _order[0];
	}

	private static string FlightRule(string v)
	{
		switch ((v ?? "").Trim().ToLowerInvariant())
		{
		case "off":
		case "0":
		case "none":
			return "off";
		case "all":
		case "ai":
			return "all";
		default:
			return "player";
		}
	}

	private bool ModeOk()
	{
		MissionMode mode = Mission.Mode;
		if (mode != MissionMode.Battle)
		{
			if (_peacefulOk)
			{
				return mode == MissionMode.StartUp;
			}
			return false;
		}
		return true;
	}

	private static int RouteId(string n)
	{
		return (n ?? "").Trim().ToLowerInvariant() switch
		{
			"teleport" => 1, 
			"targetz" => 2, 
			"accel" => 3, 
			"accel_nograv" => 4, 
			"teleport_fixed" => 5, 
			"visual" => 6, 
			_ => 0, 
		};
	}

	private static string RouteName(int r)
	{
		return r switch
		{
			1 => "teleport", 
			2 => "targetz", 
			3 => "accel", 
			4 => "accel_nograv", 
			5 => "teleport_fixed", 
			6 => "visual", 
			_ => "none", 
		};
	}

	private static bool IsForce(int r)
	{
		if (r != 3)
		{
			return r == 4;
		}
		return true;
	}

	private static int MoveId(string n)
	{
		return (n ?? "").Trim().ToLowerInvariant() switch
		{
			"native" => 0, 
			"teleport" => 5, 
			"teleport_n" => 5, 
			"accel" => 2, 
			"target" => 3, 
			"speed" => 4, 
			_ => -1, 
		};
	}

	private static int RaiseId(string n)
	{
		return (n ?? "").Trim().ToLowerInvariant() switch
		{
			"none" => 0, 
			"console" => 1, 
			"limit_multiplier" => 2, 
			"both" => 3, 
			_ => -1, 
		};
	}

	private static string RaiseName(int m)
	{
		return m switch
		{
			3 => "both", 
			2 => "limit_multiplier", 
			0 => "none", 
			_ => "console", 
		};
	}

	private static string MoveName(int m)
	{
		return m switch
		{
			1 => "teleport", 
			2 => "accel", 
			3 => "target", 
			4 => "speed", 
			5 => "teleport_n", 
			_ => "native", 
		};
	}

	private static InputKey Key(string name, InputKey def)
	{
		if (string.IsNullOrEmpty(name) || name.Trim() == "-")
		{
			return InputKey.Invalid;
		}
		try
		{
			return (InputKey)Enum.Parse(typeof(InputKey), name.Trim(), ignoreCase: true);
		}
		catch (Exception)
		{
			return def;
		}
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

	private static string F3(double v)
	{
		return v.ToString("0.000", CultureInfo.InvariantCulture);
	}

	private static string FV(float v)
	{
		if (!float.IsNaN(v))
		{
			return F2(v);
		}
		return "n/a";
	}

	public override void AfterStart()
	{
		base.AfterStart();
		try
		{
			_active = this;
			for (int i = 0; i < _particleNames.Count; i++)
			{
				int num = -1;
				try
				{
					num = ParticleSystemManager.GetRuntimeIdByName(_particleNames[i]);
				}
				catch (Exception)
				{
					num = -1;
				}
				if (num >= 0)
				{
					_particles.Add(num);
				}
				else
				{
					Log("WARN exhaust particle '" + _particleNames[i] + "' not found (skipped)");
				}
			}
			for (int j = 0; j < _exNames.Count; j++)
			{
				int num2 = -1;
				try
				{
					num2 = ParticleSystemManager.GetRuntimeIdByName(_exNames[j]);
				}
				catch (Exception)
				{
					num2 = -1;
				}
				if (num2 >= 0)
				{
					_exIds.Add(num2);
				}
				else
				{
					Log("WARN exhaust_attached particle '" + _exNames[j] + "' not found (skipped)");
				}
			}
			string text = _s.Str("exhaust_burst", "psys_smoke").Trim();
			if (text.Length > 0 && text != "-")
			{
				try
				{
					_exBurstId = ParticleSystemManager.GetRuntimeIdByName(text);
				}
				catch (Exception)
				{
					_exBurstId = -1;
				}
				if (_exBurstId < 0)
				{
					Log("WARN exhaust_burst particle '" + text + "' not found (no puff)");
				}
			}
			_sLoop = SoundId(_s.Str("sound_loop", "swtc/jetpack/loop"));
			_sGlide = SoundId(_s.Str("sound_glide", "scflight/glide"));
			_sStart = SoundId(_s.Str("sound_start", "swtc/jetpack/start"));
			_sStop = SoundId(_s.Str("sound_stop", "swtc/jetpack/stop"));
			_sIgnite = SoundId(_s.Str("sound_ignite", "-"));
			_sCutoff = SoundId(_s.Str("sound_cutoff", "-"));
			_sLow = SoundId(_s.Str("sound_lowfuel", "-"));
			_sFail = SoundId(_s.Str("sound_fail", "-"));
			_sEmergency = SoundId(_s.Str("sound_emergency", "-"));
			_sDash = SoundId(_s.Str("sound_dash", "-"));
			CheckFlames();
			try
			{
				GameKey gameKey = HotKeyManager.GetCategory("CombatHotKeyCategory").GetGameKey(14);
				if (gameKey != null && (object)gameKey.KeyboardKey != null)
				{
					_jumpKeyName = gameKey.KeyboardKey.InputKey.ToString();
				}
			}
			catch (Exception)
			{
			}
			string text2 = "off";
			if (_fallGuard == "block" || _fallGuard == "observe")
			{
				text2 = _fallGuard + " (" + (TryPatch() ? "" : "NOT ACTIVE: ") + _patchNote + ")";
			}
			PrepareAction();
			PrepareKit();
			List<string> list = new List<string>();
			foreach (int item in _order)
			{
				list.Add(RouteName(item));
			}
			Log("battle start (jetpack_v3): settings " + _s.Path + ((_s.Bad.Count > 0) ? (" | UNREADABLE line(s): " + string.Join(" / ", _s.Bad.ToArray())) : "") + ((_autopilot > 0) ? (" | PLAYER AUTOPILOT " + _autopilot + " ON (test)") : "") + (_selfTest ? " | SELF TEST ON" : "") + " | activation " + (_dbl ? ("double_jump (Jump game key = " + _jumpKeyName + ", window " + F2(_dtWindow) + " s" + ((_key != InputKey.Invalid) ? (", also hold " + _key) : "") + ")") : ("key " + _key.ToString() + ((_key2 != InputKey.Invalid) ? (" + " + _key2) : ""))) + " | who " + _who + ((_who == "test") ? (" (" + string.Join(",", _troops.ToArray()) + ")") : ((_who == "named") ? (" (" + string.Join(",", _troops.ToArray()) + "," + string.Join(",", _named.ToArray()) + ")") : "")) + ", ai heroes " + (_aiHeroes ? "yes" : "no") + " | town_flight " + _townFlight + ", siege_flight " + _siegeFlight + ", town pack from battle set " + (_townPackBattle ? "yes" : "no") + " | lift route " + _routeSetting + " order " + string.Join(">", list.ToArray()) + " (strict probe: " + _probeMinUp + " up-frames, held >= " + F2(_probeRatio) + ", actual max >= " + F1(_probeMinH) + " m, body >= max(" + F1(_probeFloor) + " m, " + F2(_probeRatioI) + " x intended), visuals " + (_probeVisual ? "checked" : "not checked") + ") | player steer " + _playerSteer + " | climb " + F1(_t.Climb) + " m/s, glide " + F1(_t.Glide) + ", empty " + F1(_t.EmptyDescent) + ", land " + F1(_t.LandSpeed) + ", max height " + F1(_t.MaxHeight) + " m, fly " + F1(_t.FlySpeed) + " m/s | fuel " + F1(_t.FuelMax) + " s (glide " + F2(_t.GlideRate) + "/s, hover " + F2(_t.HoverRate) + "/s), takeoff >= " + F1(_t.MinTakeoff) + ", recharge after " + F1(_t.RechargeDelay) + " s at " + F2(_t.RechargeRate) + "/s | ai " + _aiMode + " (hop " + F1(_aiHopMin) + "-" + F1(_aiHopMax) + " m h " + F1(_aiHopHeight) + ", hover " + F1(_aiHoverHeight) + " m " + F1(_aiHoverTime) + " s, max airborne per side " + _aiMaxAir + ".." + _aiCap + " (share " + F2(_aiShare) + "), decisions/frame " + _thinkBudget + ") | items " + string.Join(",", _items.ToArray()) + " | fall guard " + text2 + " | flight style " + _style + (_bf ? (" (boost up " + F1(_t.Kick) + " + forward " + F1(_t.KickFwd) + " m/s, air " + F1(_t.FlySpeed) + " / glide " + F1(_t.GlideSpeed) + " m/s, drag " + F1(_t.Drag) + ", dash " + F1(_t.DashSpeed) + " m/s " + F2(_t.DashTime) + " s for " + F1(_t.DashFuel) + " fuel, " + _airDash + ((_dashKey != InputKey.Invalid) ? (" + key " + _dashKey) : "") + ")") : "") + " | air move " + _airMoveSetting + " (" + MoveOrderText() + ", quiet input " + (_quietInput ? "on" : "off") + ", speed x" + F1(_speedMult) + ", reach x" + F2(_speedReach) + ", target lead " + F2(_moveLead) + " s, teleport_n every " + _tpEvery + " frames, lift check " + (_liftCheck ? "on" : "off") + ", probe settle " + F2(_probeSettle) + " s, raise method " + _raiseSetting + (_spOn ? (" (ground SPEEDPROBE x" + JoinF(_spSteps) + ")") : "") + ", switch grace " + F1(_moveGrace) + " s" + ((_moveOrderNote.Length > 0) ? ("; " + _moveOrderNote) : "") + ") | pose " + PoseText() + " | lean " + F1(_lean) + " deg | exhaust " + _exMode + ((_exMode == "attached") ? (" " + _exIds.Count + "/" + _exNames.Count + " systems (" + string.Join(",", _exNames.ToArray()) + "), rates " + F2(_exThrust) + "/" + F2(_exGlide) + "/" + F2(_exDash) + ", max emitters " + _exMax) : "") + ", puff " + ((_exBurstId >= 0) ? "ok" : "off") + " | burst particles " + _particles.Count + "/" + _particleNames.Count + " | sounds loop " + ((_sLoop >= 0) ? "ok" : "MISSING") + ", start " + ((_sStart >= 0) ? "ok" : "MISSING") + ", stop " + ((_sStop >= 0) ? "ok" : "MISSING") + " | fuel bar " + (_fuelBar ? ("on, style " + _barStyle + ", icon " + _barIcon + ", ticks " + (_barTicks ? "on" : "off") + ", fade " + (_barFade ? ("after " + F1(_barFadeAfter) + " s") : "off")) : "off") + " | telemetry " + (_telemetry ? ("on (player + " + _telAI + " AI, max " + _telMax + " lines)") : "off") + " | v3: ignite " + ((_igniteSec > 0f) ? (F2(_igniteSec) + " s / >= " + _igniteFrames + " frames on the ground" + (_igniteAI ? " (player + AI)" : " (player)") + ", raise written " + ((!_ignitePreraise) ? "at lift (fix2)" : (_preraiseOnTap ? "at the 1st tap + ignition" : "at ignition"))) : "off (immediate lift as fix2)") + ", air SPEEDPROBE " + (_airProbeOn ? "on" : "off") + ", air speed fix " + _airFixSetting + ((_airFixMode > 0) ? (" (" + AirFixName(_airFixMode) + " every " + _airFixEvery + " frames)") : "") + " | anim " + _animNote + " | sounds ignite " + SndOk(_sIgnite) + ", launch " + SndOk(_sStart) + ", loop " + SndOk(_sLoop) + ", cut-off " + SndOk(_sCutoff) + ", land " + SndOk(_sStop) + ", low fuel " + SndOk(_sLow) + ", fail " + SndOk(_sFail) + ", emergency " + SndOk(_sEmergency) + ", dash " + SndOk(_sDash) + " | exhaust at nozzles " + (_exNozzle ? ("on (" + _nozPat.Count + " pack entries" + ((_nozNote.Length > 0) ? ("; " + _nozNote) : "") + ")") : "off") + " | flames " + _flameNote);
			foreach (Agent agent in Mission.Agents)
			{
				Consider(agent);
			}
		}
		catch (Exception e)
		{
			_f.Fail("AfterStart", e);
		}
	}

	private static int SoundId(string name)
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

	public override void OnAgentBuild(Agent agent, Banner banner)
	{
		if (_f.Off)
		{
			return;
		}
		try
		{
			Consider(agent);
		}
		catch (Exception e)
		{
			_f.Fail("OnAgentBuild", e);
		}
	}

	private static float FlightSkill(Agent a)
	{
		try
		{
			return Math.Max(0f, Math.Min(1f, (float)a.Character.GetSkillValue(DefaultSkills.Crafting) / 300f));
		}
		catch
		{
			return 0f;
		}
	}

	private static float FlightSeconds(Jet j)
	{
		return 10f + 12f * j.Aviation;
	}

	private static float FuelScale(Jet j)
	{
		return 10f / FlightSeconds(j);
	}

	private static float ControlScale(Jet j)
	{
		return 1f + 0.3f * j.Aviation;
	}

	private static float AiDurationScale(Jet j)
	{
		return FlightSeconds(j) / 10f;
	}

	private static void CreditAviation(Jet j, float dt, float height)
	{
		if (j.Test || !j.Hero || j.ForceDown || height < 0.5f || Campaign.Current == null || Mission.Current == null || Mission.Current.Mode != MissionMode.Battle || (!j.Thrust && j.VMeas.LengthSquared < 1f))
		{
			return;
		}
		j.AviationXpSeconds += dt;
		if (j.AviationXpSeconds < 5f)
		{
			return;
		}
		j.AviationXpSeconds -= 5f;
		try
		{
			Hero hero = ((!(j.A.Character is CharacterObject characterObject)) ? null : characterObject.HeroObject);
			if (hero != null && !hero.IsDead)
			{
				hero.AddSkillXp(DefaultSkills.Crafting, 8f);
			}
		}
		catch (Exception e)
		{
			Packs.Error(e);
		}
	}

	internal static void ApplyAirAim(Agent agent, AgentDrivenProperties props)
	{
		JetpackBehavior jetpackBehavior = Mission.Current?.GetMissionBehavior<JetpackBehavior>();
		if (jetpackBehavior != null && agent != null && props != null && jetpackBehavior._jets.TryGetValue(agent.Index, out var value) && value.A == agent && value.Air && !value.ForceDown)
		{
			float num = 1f - 0.3f * value.Aviation;
			props.WeaponInaccuracy *= num;
			props.WeaponMaxMovementAccuracyPenalty *= num;
			props.WeaponMaxUnsteadyAccuracyPenalty *= num;
		}
	}

	private void Consider(Agent a)
	{
		if (a == null || !a.IsHuman || _jets.ContainsKey(a.Index))
		{
			return;
		}
		BasicCharacterObject character = a.Character;
		string text = ((character != null) ? character.StringId : "");
		bool flag = false;
		bool flag2 = false;
		try
		{
			flag = character?.IsHero ?? false;
			flag2 = character?.IsPlayerCharacter ?? false;
		}
		catch (Exception)
		{
		}
		bool flag3;
		if (_who == "all_wearers")
		{
			flag3 = true;
		}
		else
		{
			flag3 = JetMath.Any(_troops, text);
			if (!flag3 && _who == "named")
			{
				flag3 = JetMath.Any(_named, text) || (_namedPlayer && (flag2 || a.IsMainAgent));
			}
		}
		if (!flag3)
		{
			return;
		}
		string text2 = null;
		Equipment spawnEquipment = a.SpawnEquipment;
		if (spawnEquipment == null)
		{
			return;
		}
		for (int i = 5; i <= 9; i++)
		{
			if (text2 != null)
			{
				break;
			}
			EquipmentElement equipmentElement = spawnEquipment[(EquipmentIndex)i];
			if (!equipmentElement.IsEmpty && equipmentElement.Item != null && JetMath.Any(_items, equipmentElement.Item.StringId))
			{
				text2 = equipmentElement.Item.StringId;
			}
		}
		if (text2 == null)
		{
			text2 = Packs.ForAgent(a, spawnEquipment);
		}
		bool flag4 = false;
		bool flag5 = false;
		try
		{
			flag5 = spawnEquipment.IsCivilian;
		}
		catch (Exception)
		{
		}
		if (((text2 == null && _townPackBattle) & flag5) && (flag2 || a.IsMainAgent))
		{
			text2 = BattleSetPack(character);
			flag4 = text2 != null;
		}
		if (text2 != null)
		{
			Jet jet = new Jet();
			jet.A = a;
			jet.Aviation = FlightSkill(a);
			jet.Fuel = _t.FuelMax;
			jet.Name = text + "#" + a.Index;
			jet.FuelStep = 4;
			jet.Hero = flag;
			jet.Item = text2;
			_jets[a.Index] = jet;
			if (_jets.Count <= 40 || _debug)
			{
				Log("jetpack agent " + jet.Name + " (" + text2 + (flag4 ? ", from the battle set: this mission was built from the civilian set" : "") + ")" + ((a.IsMainAgent | flag2) ? " = PLAYER" : "") + (flag ? " [hero]" : ""));
			}
			else if (_jets.Count == 41)
			{
				Log("(more jetpack agents: not listed one by one; the perf line counts them)");
			}
		}
	}

	private string BattleSetPack(BasicCharacterObject c)
	{
		try
		{
			if (Campaign.Current == null)
			{
				return null;
			}
			if (!(c is CharacterObject { IsHero: not false, HeroObject: not null } characterObject))
			{
				return null;
			}
			Equipment battleEquipment = characterObject.HeroObject.BattleEquipment;
			if (battleEquipment == null)
			{
				return null;
			}
			for (int i = 5; i <= 9; i++)
			{
				EquipmentElement equipmentElement = battleEquipment[(EquipmentIndex)i];
				if (!equipmentElement.IsEmpty && equipmentElement.Item != null && JetMath.Any(_items, equipmentElement.Item.StringId))
				{
					return equipmentElement.Item.StringId;
				}
			}
		}
		catch (Exception)
		{
		}
		return null;
	}

	private void Gate()
	{
		if (_gateDone)
		{
			return;
		}
		MissionMode mode = Mission.Mode;
		switch (mode)
		{
		case MissionMode.StartUp:
			if (!(_townFlight != "off"))
			{
				return;
			}
			break;
		default:
			return;
		case MissionMode.Battle:
			break;
		}
		_gateDone = true;
		string text = "?";
		try
		{
			text = Mission.SceneName ?? "?";
		}
		catch (Exception)
		{
		}
		bool flag = false;
		bool flag2 = false;
		try
		{
			flag = Mission.IsFieldBattle;
			flag2 = Mission.IsSiegeBattle || Mission.IsSallyOutBattle;
		}
		catch (Exception)
		{
		}
		string text2 = null;
		for (int i = 0; i < _sceneBlock.Count; i++)
		{
			if (JetMath.Glob(_sceneBlock[i], text))
			{
				text2 = _sceneBlock[i];
				break;
			}
		}
		string text3 = SafeTeamAi();
		bool flag3 = text3 == "NavalBattle";
		_aiHere = true;
		_peacefulOk = false;
		if (flag2)
		{
			if (_siegeFlight == "off")
			{
				_allowed = false;
				_gateNote = "OFF: siege battle (siege_flight = off)";
			}
			else
			{
				_allowed = true;
				_aiHere = _siegeFlight == "all";
				_gateNote = "ON: siege battle (siege_flight = " + _siegeFlight + "), scene " + text;
			}
		}
		else if (!flag && !flag3 && _townFlight != "off")
		{
			string text4 = null;
			for (int j = 0; j < _townBlock.Count; j++)
			{
				if (JetMath.Glob(_townBlock[j], text))
				{
					text4 = _townBlock[j];
					break;
				}
			}
			if (text4 != null)
			{
				_allowed = false;
				_gateNote = "OFF: scene " + text + " matches town_scene_block " + text4;
			}
			else
			{
				_allowed = true;
				_aiHere = _townFlight == "all";
				_peacefulOk = true;
				_gateNote = "ON: non-field mission (town_flight = " + _townFlight + ", mode " + mode.ToString() + ", team AI " + text3 + "), scene " + text;
			}
		}
		else if (text2 != null)
		{
			_allowed = false;
			_gateNote = "OFF: scene " + text + " matches scene_block " + text2;
		}
		else if (_fieldOnly && !flag)
		{
			_allowed = false;
			_gateNote = "OFF: not a field battle (team AI " + text3 + "; field_only = 1" + (flag3 ? ", naval" : "") + ")";
		}
		else
		{
			_allowed = true;
			_gateNote = "ON: " + (flag ? "field battle" : "battle (field_only = 0)") + ", scene " + text;
		}
		CountSides();
		Log("flight " + _gateNote + " | jetpack agents " + _jets.Count + " (defender " + _wearSide[0] + ", attacker " + _wearSide[1] + ", heroes " + _heroesNow + ") | AI air cap defender " + _capSide[0] + ", attacker " + _capSide[1]);
		if (_selfTest && _allowed)
		{
			_selfNext = _time + 3f;
			Log("SELFTEST: starts in 3 s - each lift route in order gets one 2.5 s test climb to 3 m, measured; the first route that really holds the body up is kept");
		}
	}

	private string SafeTeamAi()
	{
		try
		{
			return Mission.MissionTeamAIType.ToString();
		}
		catch (Exception)
		{
			return "?";
		}
	}

	private static int SideOf(Agent a)
	{
		try
		{
			if (a.Team != null && a.Team.Side == BattleSideEnum.Attacker)
			{
				return 1;
			}
		}
		catch (Exception)
		{
		}
		return 0;
	}

	private void CountSides()
	{
		_wearSide[0] = (_wearSide[1] = 0);
		_mountedNow = 0;
		_heroesNow = 0;
		foreach (Jet value in _jets.Values)
		{
			if (value.A != null && value.A.IsActive())
			{
				value.Side = SideOf(value.A);
				if (!value.Player)
				{
					_wearSide[value.Side]++;
				}
				if (value.A.MountAgent != null)
				{
					_mountedNow++;
				}
				if (value.Hero)
				{
					_heroesNow++;
				}
			}
		}
		for (int i = 0; i < 2; i++)
		{
			_capSide[i] = JetMath.SideCap(_wearSide[i], _aiMaxAir, _aiShare, _aiCap);
		}
	}

	public override void OnMissionTick(float dt)
	{
		if (_f.Off || _cleaned)
		{
			return;
		}
		_sw.Reset();
		_sw.Start();
		try
		{
			if (dt <= 0f)
			{
				return;
			}
			if (dt > 0.1f)
			{
				dt = 0.1f;
			}
			_time += dt;
			_lastDt = dt;
			Gate();
			Agent mainAgent = Mission.MainAgent;
			bool flag = false;
			try
			{
				flag = (_key != InputKey.Invalid && Input.IsKeyDown(_key)) || (_key2 != InputKey.Invalid && Input.IsKeyDown(_key2));
			}
			catch (Exception)
			{
			}
            _flightKeyPressed = flag && !_flightKeyWasDown && !Mission.IsOrderMenuOpen;
            _flightKeyWasDown = flag;
            ReadJump();
			_dashKeyPressed = false;
			try
			{
				if (_dashKey != InputKey.Invalid && !Mission.IsOrderMenuOpen)
				{
					_dashKeyPressed = Input.IsKeyPressed(_dashKey);
				}
			}
			catch (Exception)
			{
			}
			if (_autopilot > 0)
			{
				flag = Autopilot(flag, mainAgent);
			}
			if (_time >= _nextEnemyScan)
			{
				_nextEnemyScan = _time + 1f;
				ScanEnemies();
				CountSides();
			}
			if (_selfTest && !_selfDone)
			{
				SelfTestTick();
			}
			SpeedProbeTick();
			AirProbeTick();
			int fxThisFrame = 0;
			Vec3 cam = Vec3.Zero;
			try
			{
				cam = Mission.Scene.LastFinalRenderCameraPosition;
			}
			catch (Exception)
			{
				if (mainAgent != null)
				{
					cam = mainAgent.Position;
				}
			}
			_airSide[0] = (_airSide[1] = 0);
			foreach (Jet value2 in _jets.Values)
			{
				if ((value2.Air || value2.Igniting) && !value2.Player)
				{
					_airSide[value2.Side]++;
				}
			}
			int num = _airSide[0] + _airSide[1];
			if (num > _airMaxWin)
			{
				_airMaxWin = num;
			}
			_thinksThisFrame = 0;
			List<int> list = null;
			_loopsNow = 0;
			Jet pj = null;
			foreach (Jet value3 in _jets.Values)
			{
				Agent a = value3.A;
				if (a == null || !a.IsActive())
				{
					if (list == null)
					{
						list = new List<int>();
					}
					list.Add((value3.A != null) ? value3.A.Index : (-1));
					continue;
				}
				value3.Player = a.IsMainAgent && a == mainAgent && !a.IsAIControlled;
				if (value3.Player)
				{
					pj = value3;
				}
				if (value3.Player && !_helloShown && _allowed && _route != 0)
				{
					_helloShown = true;
					Hud(HoldHoverFlight ? "Jetpack: hold R to rise, release to hover, press R again to land. WASD to steer." : _dbl ? ("Jetpack ready: double-tap " + _jumpKeyName + " to ignite, hold " + _jumpKeyName + " to climb, let go to glide." + ((_t.DashSpeed > 0f && _airDash == "double_tap") ? (" Double-tap " + _jumpKeyName + " in the air to dash.") : "") + ((_key != InputKey.Invalid) ? (" (Holding " + _key.ToString() + " works too.)") : "")) : ("Jetpack ready: hold " + _key.ToString() + " to fly. Fuel " + F1(_t.FuelMax) + " s, recharges on the ground."));
				}
				if (!value3.Air)
				{
					Ground(value3, dt, flag);
				}
				else
				{
					Fly(value3, dt, flag, cam, ref fxThisFrame);
				}
			}
			if (list != null)
			{
				foreach (int item in list)
				{
					if (_jets.TryGetValue(item, out var value))
					{
						ReleaseAirCombat(value); value.AirCombatTarget = null;
                        FlamesOff(value, remove: true);
						if (value.Igniting)
						{
							value.Igniting = false;
							_nIgnAbort++;
						}
					}
					_jets.Remove(item);
				}
			}
			FuelBarTick(pj);
			if (_debug && _time >= _nextLog)
			{
				_nextLog = _time + _logEvery;
				Summary(final: false);
			}
			if (_debug && _time >= _nextPerf)
			{
				if (_nextPerf > 0f && _jets.Count > 0)
				{
					PerfLine(final: false);
				}
				_nextPerf = _time + _perfEvery;
			}
		}
		catch (Exception e)
		{
			_f.Fail("OnMissionTick", e);
			ReleaseAll("error");
		}
		finally
		{
			_sw.Stop();
			long elapsedTicks = _sw.ElapsedTicks;
			_perfTicks += elapsedTicks;
			_perfTicksAll += elapsedTicks;
			_perfFrames++;
			_perfFramesAll++;
			if (elapsedTicks > _perfMaxTicks)
			{
				_perfMaxTicks = elapsedTicks;
			}
			if (elapsedTicks > _perfMaxAll)
			{
				_perfMaxAll = elapsedTicks;
			}
		}
	}

	public override void OnFixedMissionTick(float fixedDt)
	{
		if (_f.Off || _cleaned)
		{
			return;
		}
		try
		{
			_fixedTicksWin++;
			foreach (Jet value in _jets.Values)
			{
				if (value.Air && value.HasCmd && value.A != null && value.A.IsActive())
				{
					if (value.Route == 5)
					{
						value.A.TeleportToPosition(value.P);
					}
					else if (value.Route == 6)
					{
						SetVisualZ(value);
					}
				}
			}
		}
		catch (Exception e)
		{
			_f.Fail("OnFixedMissionTick", e);
			ReleaseAll("error");
		}
	}

	public override void OnPreDisplayMissionTick(float dt)
	{
		if (_f.Off || _cleaned || Math.Abs(_lean) < 0.1f)
		{
			return;
		}
		try
		{
			foreach (Jet value in _jets.Values)
			{
				if (!value.Air || value.A == null || !value.A.IsActive())
				{
					continue;
				}
				Vec2 v = value.V;
				float target = ((v.Length < 0.5f) ? 0f : (_lean * Math.Min(1f, v.Length / _leanSpeed)));
				value.LeanDeg = JetMath.Towards(value.LeanDeg, target, 45f * Math.Max(dt, 0.001f));
				if (Math.Abs(value.LeanDeg) < 0.5f || v.Length < 0.5f)
				{
					continue;
				}
				MBAgentVisuals agentVisuals = value.A.AgentVisuals;
				if ((object)agentVisuals != null)
				{
					MatrixFrame globalFrame = agentVisuals.GetGlobalFrame();
					_leanChecks++;
					if (globalFrame.rotation.u.z < 0.9995f)
					{
						_leanHeld++;
					}
					Vec3 scaleAmountXYZ = globalFrame.rotation.GetScaleVector();
					Vec2 asVec = globalFrame.rotation.f.AsVec2;
					if (asVec.LengthSquared < 0.0001f)
					{
						asVec = value.A.LookDirection.AsVec2;
					}
					if (!(asVec.LengthSquared < 0.0001f))
					{
						asVec.Normalize();
						Vec2 vec = v;
						vec.Normalize();
						MatrixFrame frame = MatrixFrame.Identity;
						frame.rotation.f = new Vec3(asVec.x, asVec.y);
						frame.rotation.u = new Vec3(0f, 0f, 1f);
						frame.rotation.s = Vec3.CrossProduct(frame.rotation.f, frame.rotation.u);
						frame.rotation.Orthonormalize();
						Vec3 v2 = new Vec3(vec.y, 0f - vec.x);
						float a = (0f - value.LeanDeg) * (float)System.Math.PI / 180f;
						frame.rotation.RotateAboutAnArbitraryVector(in v2, a);
						frame.rotation.ApplyScaleLocal(in scaleAmountXYZ);
						Vec3 vec2 = new Vec3(0f, 0f, 1f);
						Vec3 position = value.A.Position;
						frame.origin = position + vec2 - frame.rotation.u * (1f / Math.Max(0.01f, scaleAmountXYZ.z));
						agentVisuals.SetFrame(ref frame);
						_leanSets++;
					}
				}
			}
		}
		catch (Exception ex)
		{
			Log("WARN air_lean off for this battle (" + ex.GetType().Name + " " + ex.Message + ")");
			_lean = 0f;
		}
	}

	private void ReadJump()
	{
		_jumpPressed = false;
		_jumpDown = false;
		if (!_dbl)
		{
			return;
		}
		try
		{
			IInputContext inputManager = Mission.InputManager;
			if (inputManager != null && !Mission.IsOrderMenuOpen)
			{
				_jumpPressed = inputManager.IsGameKeyPressed(14);
				_jumpDown = inputManager.IsGameKeyDown(14);
			}
		}
		catch (Exception)
		{
		}
	}

	private void SuppressJump(Agent a)
	{
		try
		{
			Agent.EventControlFlag eventControlFlags = a.EventControlFlags;
			if ((eventControlFlags & Agent.EventControlFlag.Jump) != 0)
			{
				a.EventControlFlags = eventControlFlags & ~Agent.EventControlFlag.Jump;
				_jumpSuppressed++;
			}
		}
		catch (Exception)
		{
		}
	}

	private static void StockJump(Agent a)
	{
		try
		{
			a.EventControlFlags |= Agent.EventControlFlag.Jump;
		}
		catch (Exception)
		{
		}
	}

	private void Ground(Jet j, float dt, bool keyDown)
	{
		Agent a = j.A;
		if (j.Igniting)
		{
			IgniteTick(j, dt);
			return;
		}
		if (j.PreRaised && _time - j.PreRaiseT > _dtWindow + 0.5f)
		{
			RestoreSpeed(j);
		}
		j.GroundT += dt;
		if (j.LandCheck && _time - j.LandedAt >= 1f)
		{
			j.LandCheck = false;
			float num = j.LandHp - a.Health;
			if (num > 0.5f)
			{
				_landDamage++;
			}
			if (_debug || num > 0.5f)
			{
				Log("landing check " + j.Name + ": health " + F1(j.LandHp) + " -> " + F1(a.Health) + ((num > 0.5f) ? (" (LOST " + F1(num) + " within 1 s of landing - fall damage or a hit; see 'fall damage' counts)") : " (no damage)"));
			}
		}
		if (j.GroundT >= _t.RechargeDelay && j.Fuel < _t.FuelMax)
		{
			j.Fuel = Math.Min(_t.FuelMax, j.Fuel + _t.RechargeRate * dt);
			if (j.Fuel >= _t.FuelMax && !j.FullAnnounced)
			{
				j.FullAnnounced = true;
				j.FuelStep = 4;
				_recharged++;
				Log("RECHARGED " + j.Name + " (fuel full " + F1(_t.FuelMax) + " s, " + F1(j.GroundT) + " s on the ground)");
				if (j.Player && _hudState != 1)
				{
					Hud("Jetpack recharged.");
				}
			}
		}
		if (j.GroundT > 0.3f)
		{
			j.LastValid = a.Position;
			j.HasValid = true;
		}
		if (!_allowed || _route == 0 || !ModeOk() || a.MountAgent != null || a.IsUsingGameObject || j.Test)
		{
			return;
		}
		if (j.Player)
		{
			if (_dbl && _jumpPressed)
			{
				float tapT = _tapT;
				if (JetMath.SecondTap(ref _tapT, _time, _dtWindow))
				{
					if (j.Fuel >= _t.MinTakeoff)
					{
						float num2 = HeightNow(a);
						j.Act = "double jump (2nd tap " + F2(_time - tapT) + " s after the 1st, " + ((num2 > 0.15f) ? ("in the jump at " + F2(num2) + " m") : "on the ground") + ")";
						if (_suppressJump)
						{
							SuppressJump(a);
						}
						j.Plan = 0;
						TakeOff(j);
						_takeoffP++;
						_dblTakeoffs++;
					}
					else
					{
						Hud("Jetpack fuel too low (" + Pct(j.Fuel) + ").");
						PlaySnd(_sFail, a, ref _nFail);
					}
					return;
				}
				if (_preraiseOnTap)
				{
					PreRaise(j, "1st tap");
				}
			}
			if ((HoldHoverFlight ? _flightKeyPressed : keyDown) && !Mission.IsOrderMenuOpen && j.GroundT > 0.25f)
			{
				if (j.Fuel >= _t.MinTakeoff)
				{
					j.Act = ((_autopilot == 1) ? "autopilot (key programme)" : ("key " + _key));
					j.Plan = 0;
					TakeOff(j);
					_takeoffP++;
				}
				else if (_time - j.NextThink > 3f)
				{
					j.NextThink = _time;
					Hud("Jetpack fuel too low (" + Pct(j.Fuel) + ").");
					PlaySnd(_sFail, a, ref _nFail);
				}
			}
		}
		else
		{
			if (_aiMode == "off" || !a.IsAIControlled || !_aiHere || (j.Hero && !_aiHeroes) || _time < j.NextThink
                || a.IsRunningAway || a.IsRetreating() || !a.CombatActionsEnabled)
			{
				return;
			}
			if (_time < j.Cooldown || j.Fuel < _aiMinFuel || _airSide[j.Side] >= _capSide[j.Side] || j.GroundT < 1f)
			{
				j.NextThink = _time + _aiThink;
				return;
			}
			if (_thinksThisFrame >= _thinkBudget)
			{
				_deferredWin++;
				return;
			}
			_thinksThisFrame++;
			_thinksWin++;
			j.NextThink = _time + _aiThink * (0.8f + 0.4f * MBRandom.RandomFloat);
			j.Act = "AI";
			if (_bf ? ThinkBf(j) : Think(j))
			{
				_airSide[j.Side]++;
			}
		}
	}

	private float HeightNow(Agent a)
	{
		Vec3 position = a.Position;
		Floor(position.AsVec2, position.z + 1f, out var z);
		return position.z - z;
	}

	private void SelfTestTick()
	{
		if (!_allowed || _selfNext < 0f || _time < _selfNext)
		{
			return;
		}
		if (_routeDecided || _route == 0)
		{
			_selfDone = true;
			Log("SELFTEST RESULT: " + ((_route == 0) ? "LIFT FAILED - no route held the body up" : ("route " + RouteName(_route) + " kept (" + _routeNote + ")")));
			return;
		}
		Jet value = null;
		if (_selfJet >= 0)
		{
			_jets.TryGetValue(_selfJet, out value);
		}
		if (value == null || value.A == null || !value.A.IsActive())
		{
			value = null;
			foreach (Jet value2 in _jets.Values)
			{
				if (value2.A != null && value2.A.IsActive() && value2.Player)
				{
					value = value2;
					break;
				}
			}
			if (value == null)
			{
				foreach (Jet value3 in _jets.Values)
				{
					if (value3.A != null && value3.A.IsActive() && value3.A.MountAgent == null)
					{
						value = value3;
						break;
					}
				}
			}
			if (value == null)
			{
				_selfNext = _time + 2f;
				return;
			}
			_selfJet = value.A.Index;
			Log("SELFTEST agent " + value.Name + (value.Player ? " (player: keys are ignored during the test)" : ""));
		}
		if (!value.Air && value.A.MountAgent == null)
		{
			if (_selfTrials > _order.Count * 2 + 2)
			{
				_selfDone = true;
				Log("SELFTEST stopped: too many trials without a verdict");
				return;
			}
			_selfTrials++;
			value.Fuel = _t.FuelMax;
			value.Test = true;
			value.Plan = 4;
			value.Act = "self test (" + RouteName(_route) + ")";
			TakeOff(value);
			_selfNext = _time + 1.5f;
		}
	}

	private void ScanEnemies()
	{
		_enemyScratch.Clear();
		foreach (Agent agent in Mission.Agents)
		{
			if (agent != null && agent.IsHuman && agent.IsActive() && agent.Team != null)
			{
				_enemyScratch.Add(agent);
			}
		}
	}

	private Agent NearestEnemy(Agent me, float maxDist)
	{
		Agent result = null;
		float num = maxDist * maxDist;
		Vec2 asVec = me.Position.AsVec2;
		for (int i = 0; i < _enemyScratch.Count; i++)
		{
			Agent agent = _enemyScratch[i];
			if (agent.IsActive() && agent.Team != null && me.Team != null && me.Team.IsEnemyOf(agent.Team))
			{
				float lengthSquared = (agent.Position.AsVec2 - asVec).LengthSquared;
				if (lengthSquared < num)
				{
					num = lengthSquared;
					result = agent;
				}
			}
		}
		return result;
	}

	private bool Think(Jet j)
	{
		Agent a = j.A;
		Agent agent = null;
		try
		{
			agent = a.GetTargetAgent();
		}
		catch (Exception)
		{
		}
		if (agent == null || !agent.IsActive())
		{
			agent = NearestEnemy(a, Math.Max(_aiHoverRange, _aiHopMax) + 10f);
		}
		bool flag = false;
		try
		{
			flag = a.HasRangedWeapon(checkHasAmmo: true);
		}
		catch (Exception)
		{
		}
		Vec2 asVec = a.Position.AsVec2;
		float num = ((agent != null) ? (agent.Position.AsVec2 - asVec).Length : 1E+09f);
		bool num2 = flag && (_aiMode == "hover" || _aiMode == "mixed");
		bool flag2 = _aiMode == "hop" || (_aiMode == "mixed" && !flag);
		if (num2 && agent != null && num >= _aiHoverMin && num <= _aiHoverRange && MBRandom.RandomFloat < _aiHoverChance)
		{
			if (Blocked(a.Position + new Vec3(0f, 0f, 1.6f), a.Position + new Vec3(0f, 0f, 2.1f + _aiHoverHeight)))
			{
				_hopRejected++;
				return false;
			}
			j.Plan = 2;
			j.HopLen = 0f;
			j.HoverLeft = _aiHoverTime * AiDurationScale(j);
			j.HoverFloor = a.Position.z;
			TakeOff(j);
			_takeoffAI++;
			_hovers++;
			Log("AI HOVER " + j.Name + ": target " + ((agent.Character != null) ? agent.Character.StringId : "?") + " at " + F1(num) + " m, rise to " + F1(_aiHoverHeight) + " m for " + F1(_aiHoverTime) + " s, fuel " + F1(j.Fuel));
			return true;
		}
		if (!flag2 || MBRandom.RandomFloat >= _aiHopChance)
		{
			return false;
		}
		Vec2 vec = Vec2.Zero;
		bool flag3 = false;
		string text = "";
		if (!flag && agent != null && num >= _aiHopMin && num <= _aiHopMax)
		{
			Vec2 vec2 = agent.Position.AsVec2 - asVec;
			vec2.Normalize();
			vec = agent.Position.AsVec2 - vec2 * 1.5f;
			flag3 = true;
			text = "to melee target " + ((agent.Character != null) ? agent.Character.StringId : "?");
		}
		else
		{
			try
			{
				if (!a.IsAIAtMoveDestination())
				{
					Vec2 asVec2 = a.GetAIMoveDestination().AsVec2;
					float length = (asVec2 - asVec).Length;
					if (length >= _aiHopMin && length < 1000f)
					{
						Vec2 vec3 = asVec2 - asVec;
						vec3.Normalize();
						vec = asVec + vec3 * Math.Min(length, _aiHopMax);
						flag3 = true;
						text = "along its move order (" + F1(length) + " m to go)";
					}
				}
			}
			catch (Exception)
			{
			}
		}
		if (!flag3)
		{
			return false;
		}
		string text2 = CheckHop(a, vec);
		if (text2 != null)
		{
			_hopRejected++;
			if (_debug)
			{
				Log("hop rejected " + j.Name + ": " + text2);
			}
			return false;
		}
		j.Plan = 1;
		j.HopTo = vec;
		j.HopLen = (vec - asVec).Length;
		j.HopH = Math.Min(_aiHopHeight, _t.MaxHeight);
		j.HopStartT = _time;
		TakeOff(j);
		_takeoffAI++;
		_hops++;
		Log("AI HOP " + j.Name + " " + text + ": " + F1(j.HopLen) + " m, peak " + F1(j.HopH) + " m, fuel " + F1(j.Fuel));
		return true;
	}

	private bool ThinkBf(Jet j)
	{
		Agent a = j.A;
		Agent agent = null;
		try
		{
			agent = a.GetTargetAgent();
		}
		catch (Exception)
		{
		}
		if (!AirEnemy(a, agent, Math.Max(_aiFireMax, _aiHopMax) + 15f))
		{
			agent = NearestEnemy(a, Math.Max(_aiFireMax, _aiHopMax) + 15f);
		}
		bool flag = false;
		try
		{
			flag = a.HasRangedWeapon(checkHasAmmo: true);
		}
		catch (Exception)
		{
		}
		if (flag && !AirFireAllowed(a)) return false;
        bool num = flag && (_aiMode == "hover" || _aiMode == "mixed");
        // During a siege look for a target visible from the proposed hover height,
        // not merely the nearest enemy on the other side of a wall.
        if (num && Mission.IsSiegeBattle)
        {
            var elevatedEye = a.GetEyeGlobalPosition() + new Vec3(0f,0f,Math.Min(_aiHoverHeight,_t.MaxHeight));
            agent = FindAirTarget(a,elevatedEye,agent);
            if (agent == null) return false; // continue native siege movement
        }
		Vec2 asVec = a.Position.AsVec2;
		bool flag2 = agent != null;
		Vec2 vec = (flag2 ? agent.Position.AsVec2 : asVec);
		float num2 = (flag2 ? (vec - asVec).Length : 1E+09f);
		Vec2 vec2 = vec - asVec;
		if (vec2.LengthSquared > 0.0001f)
		{
			vec2.Normalize();
		}
		else
		{
			vec2 = new Vec2(0f, 1f);
		}
		string text = ((flag2 && agent.Character != null) ? agent.Character.StringId : "?");
		if ((num & flag2) && num2 >= _aiHoverMin && num2 <= _aiHoverRange && MBRandom.RandomFloat < _aiHoverChance)
		{
			if (Blocked(a.Position + new Vec3(0f, 0f, 1.6f), a.Position + new Vec3(0f, 0f, 2.1f + _aiHoverHeight)))
			{
				_hopRejected++;
				return false;
			}
			j.Plan = 2;
			j.HopLen = 0f;
			j.HoverLeft = _aiHoverTime * AiDurationScale(j);
			j.HoverFloor = a.Position.z;
            j.AirCombatTarget = agent;
            TakeOff(j);
			_takeoffAI++;
			_hovers++;
			Log("AI HOVER " + j.Name + ": target " + text + " at " + F1(num2) + " m, boost to " + F1(_aiHoverHeight) + " m for " + F1(_aiHoverTime) + " s, fuel " + F1(j.Fuel));
			return true;
		}
		if (flag && (Mission.IsSiegeBattle || (!(_aiMode == "hop") && !(_aiMode == "mixed"))))
		{
			return false;
		}
		Vec2 vec3 = Vec2.Zero;
		bool flag3 = false;
		string text2 = "";
		if (flag2 && !flag && num2 >= _aiHopMin * 0.6f && num2 <= _aiHopMax + 10f)
		{
			vec3 = vec - vec2 * 1.5f;
			if ((vec3 - asVec).Length > _aiHopMax)
			{
				vec3 = asVec + vec2 * _aiHopMax;
			}
			flag3 = true;
			text2 = "onto melee target " + text + " (" + F1(num2) + " m)";
		}
		else if ((flag2 & flag) && num2 > _aiFireMax && num2 < _aiFireMax + _aiHopMax)
		{
			float num3 = Math.Min(_aiHopMax, num2 - _aiFireRange);
			Vec2 vec4 = new Vec2(vec2.y, 0f - vec2.x) * ((MBRandom.RandomFloat - 0.5f) * 8f);
			vec3 = asVec + vec2 * num3 + vec4;
			flag3 = true;
			text2 = "to a firing position " + F1(_aiFireRange) + " m from " + text + " (" + F1(num2) + " m away)";
		}
		else if ((flag2 & flag) && num2 < _aiFireMin)
		{
			Vec2 vec5 = new Vec2(vec2.y, 0f - vec2.x) * ((MBRandom.RandomFloat - 0.5f) * 6f);
			vec3 = asVec - vec2 * _aiReposition + vec5;
			flag3 = true;
			text2 = "backing off from " + text + " (" + F1(num2) + " m)";
		}
		else if ((flag2 & flag) && num2 <= _aiFireMax && MBRandom.RandomFloat < 0.20f)
		{
			Vec2 vec6 = new Vec2(vec2.y, 0f - vec2.x) * ((MBRandom.RandomFloat < 0.5f) ? (-1f) : 1f);
			vec3 = asVec + vec6 * _aiReposition + vec2 * ((num2 > _aiFireRange) ? 4f : (-4f));
			flag3 = true;
			text2 = "repositioning sideways (" + text + " at " + F1(num2) + " m)";
		}
		if (!flag3)
		{
			try
			{
				if (!a.IsAIAtMoveDestination())
				{
					Vec2 asVec2 = a.GetAIMoveDestination().AsVec2;
					float length = (asVec2 - asVec).Length;
					if (length >= _aiHopMin && length < 1000f)
					{
						Vec2 vec7 = asVec2 - asVec;
						vec7.Normalize();
						vec3 = asVec + vec7 * Math.Min(length, _aiHopMax);
						flag3 = true;
						text2 = "along its move order (" + F1(length) + " m to go)";
					}
				}
			}
			catch (Exception)
			{
			}
		}
		if (!flag3)
		{
			return false;
		}
		float length2 = (vec3 - asVec).Length;
		Vec3 p = a.Position + new Vec3(0f, 0f, 1f);
		Vec3 q = new Vec3(vec3.x, vec3.y, a.Position.z + 1f);
		bool flag4 = length2 > 2f && Blocked(p, q);
		if (length2 < _aiHopMin * 0.6f && !flag4)
		{
			return false;
		}
		if (!flag4 && MBRandom.RandomFloat >= _aiHopChance)
		{
			return false;
		}
		string text3 = CheckHop(a, vec3);
		if (text3 != null)
		{
			_hopRejected++;
			if (_debug)
			{
				Log("leap rejected " + j.Name + ": " + text3);
			}
			return false;
		}
		j.Plan = 1;
		j.HopTo = vec3;
		j.HopLen = length2;
		j.HopH = Math.Min(_aiHopHeight, _t.MaxHeight);
		j.HopStartT = _time;
		j.HopHovered = false;
		j.HopHoverLeft = (flag ? (_aiHopHover * AiDurationScale(j)) : 0f);
		TakeOff(j);
		_takeoffAI++;
		_hops++;
		Log("AI LEAP " + j.Name + " " + text2 + (flag4 ? " - over an obstacle on the ground path" : "") + ": " + F1(length2) + " m at up to " + F1(_aiHopSpeed) + " m/s, peak " + F1(j.HopH) + " m" + ((j.HopHoverLeft > 0f) ? (", hover " + F1(j.HopHoverLeft) + " s at the top") : "") + ", fuel " + F1(j.Fuel));
		return true;
	}

	private string CheckHop(Agent a, Vec2 dest)
	{
		if (!Mission.IsPositionInsideBoundaries(dest))
		{
			return "landing outside the battle boundary";
		}
		if (!Floor(dest, a.Position.z + _aiHopHeight + 2f, out var z))
		{
			return "no navmesh at the landing point";
		}
		Vec3 p = a.Position + new Vec3(0f, 0f, 1.6f);
		Vec3 vec = a.Position + new Vec3(0f, 0f, _aiHopHeight + 1f);
		Vec3 vec2 = new Vec3(dest.x, dest.y, z + _aiHopHeight + 1f);
		if (Blocked(p, vec))
		{
			return "something above";
		}
		if (Blocked(vec, vec2))
		{
			return "something in the way at hop height";
		}
		if (z - a.Position.z > _aiHopHeight - 1f)
		{
			return "ledge above reachable arc";
		}
		Vec3 q = new Vec3(dest.x, dest.y, z + 0.35f);
		if (Blocked(vec2, q))
		{
			return "blocked descent";
		}
		for (int i = 0; i < 4; i++)
		{
			Vec2 vec3 = dest + new Vec2(i switch
			{
				1 => -0.45f, 
				0 => 0.45f, 
				_ => 0f, 
			}, i switch
			{
				3 => -0.45f, 
				2 => 0.45f, 
				_ => 0f, 
			});
			if (!Mission.IsPositionInsideBoundaries(vec3) || !Floor(vec3, z + 1f, out var z2) || Math.Abs(z2 - z) > 0.55f)
			{
				return "unsafe landing edge";
			}
		}
		return null;
	}

	private bool Blocked(Vec3 p, Vec3 q)
	{
		_raysWin++;
		try
		{
			float collisionDistance;
			WeakGameEntity collidedEntity;
			return Mission.Scene.RayCastForClosestEntityOrTerrain(p, q, out collisionDistance, out collidedEntity, 0.1f, BodyFlags.CommonCollisionExcludeFlags);
		}
		catch (Exception)
		{
			return false;
		}
	}

	private bool Floor(Vec2 xy, float fromZ, out float z)
	{
		bool solid;
		return Floor(xy, fromZ, out z, out solid);
	}

	private bool Floor(Vec2 xy, float fromZ, out float z, out bool solid)
	{
		_floorsWin++;
		Scene scene = Mission.Scene;
		float num = fromZ - 50f;
		solid = false;
		try
		{
			num = scene.GetGroundHeightAtPosition(new Vec3(xy.x, xy.y, fromZ));
			solid = !float.IsNaN(num) && !float.IsInfinity(num) && num <= fromZ + 0.5f && num >= fromZ - 400f;
		}
		catch (Exception)
		{
		}
		if (float.IsNaN(num) || float.IsInfinity(num) || num > fromZ + 0.5f || num < fromZ - 400f)
		{
			try
			{
				num = scene.GetTerrainHeight(xy);
				solid = !float.IsNaN(num) && !float.IsInfinity(num) && num <= fromZ + 0.5f && num >= fromZ - 400f;
			}
			catch (Exception)
			{
				solid = false;
			}
		}
		z = num;
		try
		{
			WorldPosition worldPosition = new WorldPosition(scene, new Vec3(xy.x, xy.y, num + 0.5f));
			if (worldPosition.GetNavMesh() != UIntPtr.Zero)
			{
				float navMeshZ = worldPosition.GetNavMeshZ();
				if (Math.Abs(navMeshZ - num) < 1.5f)
				{
					z = Math.Max(num, navMeshZ);
					return true;
				}
			}
		}
		catch (Exception)
		{
		}
		return false;
	}

	private void TakeOff(Jet j)
	{
		Agent a = j.A;
		if (!j.Ignited && _igniteSec > 0f && (j.Player || _igniteAI) && j.Plan != 4 && HeightNow(a) < 0.25f)
		{
			StartIgnite(j);
			return;
		}
		j.Ignited = false;
		j.AirFixFrames = 0;
		j.AirFixOn = false;
		j.LowBeeped = false;
		j.ThrustSince = -1f;
		j.PreChecked = false;
		j.LandHard = false;
		if (!j.NozTried)
		{
			j.NozTried = true;
			NozzleFor(j);
		}
		j.Air = true;
        j.ManualLanding = false;
        j.PlayerAscending = j.Player && HoldHoverFlight;
        j.PlayerHoverHeight = 0f;
        j.NextAirTarget = j.NextAirWeapon = j.NextAirTrigger = _time;
        j.LastAirShotAt = -100f;
        j.AirTargetVisible = false;
        j.Aviation = FlightSkill(a);
		try
		{
			a.UpdateAgentProperties();
		}
		catch
		{
		}
		j.AirT = 0f;
		j.GroundT = 0f;
		j.P = a.Position;
		j.TakeoffZ = a.Position.z;
		j.MaxH = 0f;
		j.NoFootT = 0f;
		j.ForceDown = false;
		j.MaxA = 0f;
		j.MaxV = -1f;
		j.Samples = 0;
		j.Frames = 0;
		j.HasMeas = false;
		j.VzMeas = 0f;
		j.VMeas = Vec2.Zero;
		j.NoGravOn = false;
		j.NeedNoGrav = false;
		j.V = Vec2.Zero;
		try
		{
			j.V = a.GetCurrentVelocity();
		}
		catch (Exception)
		{
		}
		j.Vz = _t.Kick;
		j.Route = _route;
		j.HasCmd = false;
		j.FullAnnounced = false;
		j.AirShots = 0;
		j.DashT = 0f;
		j.TelT = 0f;
		j.HSpdMax = 0f;
		j.LeanDeg = 0f;
		j.PoseLost = 0;
		j.PoseSets = 0;
		j.InputCleared = false;
		j.LastAirTap = -100f;
		j.Tracked = false;
		j.Tracked = _telemetry && (j.Player || TrackedAI() < _telAI);
		if (_t.KickFwd > 0f && j.Plan != 2 && j.Plan != 4 && !(j.Player && HoldHoverFlight))
		{
			Vec2 vec = KickDir(j);
			if (vec.LengthSquared > 0.01f)
			{
				j.V += vec * _t.KickFwd;
			}
		}
		float num = HeightNow(a);
		j.IntH = Math.Max(0f, num);
		if (IsForce(j.Route))
		{
			if (num < 0.15f)
			{
				StockJump(a);
			}
			if (j.Route == 4)
			{
				j.NeedNoGrav = true;
			}
		}
		else if (j.Route != 6)
		{
			a.SetExcludedFromGravity(exclude: true, applyAverageGlobalVelocity: false);
			bool flag = j.Route == 1 || j.Route == 5;
			if (((_airSpeedLimit >= 0f) & flag) && (!j.Player || _playerSteer != "native"))
			{
				try
				{
					a.SetMaximumSpeedLimit(_airSpeedLimit, isMultiplier: false);
					j.SpeedCapped = true;
				}
				catch (Exception)
				{
				}
			}
			if (j.Route == 2)
			{
				MoveStart(j);
			}
		}
		if (!_routeDecided && _probeJet < 0)
		{
			_probeJet = a.Index;
			_probe.Reset();
		}
		Pose(j, j.V.Length);
		Puff(j);
		PlaySnd(_sStart, a, ref _nLaunch);
		Log("TAKEOFF " + (j.Player ? "PLAYER " : (j.Test ? "TEST " : "AI ")) + j.Name + " route " + RouteName(j.Route) + (_routeDecided ? "" : " (probing)") + ", air move " + MoveName(_move) + (_moveDecided ? "" : " (measuring)") + ((j.Route == 2) ? (" (engine top speed before " + F1(j.BaseLimit) + " m/s" + (j.DpSet ? (", raised x" + F1(_speedMult)) : "") + ")") : "") + " fuel " + F1(j.Fuel) + " at " + V(a.Position) + ", height " + F2(num) + " m, kick up " + F1(j.Vz) + " m/s, start speed " + F1(j.V.Length) + " m/s | activation: " + j.Act + ((j.IgnAct.Length > 0) ? (" | " + j.IgnAct) : ""));
		j.IgnAct = "";
		if (j.Player && _hudState != 1)
		{
			Hud("Jetpack: " + Bar(j.Fuel));
		}
	}

	private void PlaySnd(int id, Agent a, ref int counter)
	{
		if (id < 0 || a == null)
		{
			return;
		}
		try
		{
			Mission.MakeSound(id, a.Position, soundCanBePredicted: false, isReliable: true, a.Index, -1);
			counter++;
		}
		catch (Exception)
		{
		}
	}

	private static string SndOk(int id)
	{
		if (id < 0)
		{
			return "-";
		}
		return "ok";
	}

	private void PreRaise(Jet j, string why)
	{
		Agent a = j.A;
		if (!j.PreRaised && _ignitePreraise && _route == 2 && (_move == 3 || _move == 4) && _raiseMethod != 0 && !(j.Fuel < _t.MinTakeoff) && a.MountAgent == null && !a.IsUsingGameObject && !j.Test)
		{
			j.IgnTop0 = NativeTop(a);
			RaiseSpeed(j);
			j.PreRaised = j.DpSet || j.LimitMult;
			j.PreRaiseT = _time;
			if (j.PreRaised && _debug)
			{
				Log("pre-raise " + j.Name + " (" + why + "): engine top speed " + F2(j.IgnTop0) + " m/s, written x" + F1(_speedMult));
			}
		}
	}

	private void StartIgnite(Jet j)
	{
		Agent a = j.A;
		j.Igniting = true;
		j.IgniteT = 0f;
		j.IgniteFrames = 0;
		_ignitions++;
		if (!j.PreRaised)
		{
			PreRaise(j, "ignition");
		}
		if (j.Player && _suppressJump)
		{
			SuppressJump(a);
		}
		PlaySnd(_sIgnite, a, ref _nIgnite);
		if (_animKit && _kTakeOk)
		{
			try
			{
				a.SetActionChannel(_actChannel, in _kTake, ignorePriority: true, (AnimFlags)0uL);
				j.ActionOn = true;
				_kTakeSets++;
			}
			catch (Exception)
			{
			}
		}
		Puff(j);
	}

	private void IgniteTick(Jet j, float dt)
	{
		Agent a = j.A;
		j.IgniteT += dt;
		j.IgniteFrames++;
		if (j.Player && _suppressJump)
		{
			SuppressJump(a);
		}
		if (a.MountAgent != null || a.IsUsingGameObject || !_allowed || _route == 0 || !ModeOk()
            || (j.Player && HoldHoverFlight && (!_flightKeyWasDown || Mission.IsOrderMenuOpen)))
		{
			j.Igniting = false;
			_nIgnAbort++;
			RestoreSpeed(j);
			PoseOff(j);
			Log("IGNITE aborted " + j.Name + " (mounted / using an object / flight off)");
		}
		else
		{
			if (j.IgniteT < _igniteSec || j.IgniteFrames < _igniteFrames)
			{
				return;
			}
			j.IgnTopLift = NativeTop(a);
			j.Igniting = false;
			j.Ignited = true;
			float v = HeightNow(a);
			bool flag = j.PreRaised && j.IgnTop0 > 0.5f && j.IgnTopLift >= j.IgnTop0 * 1.15f;
			if (j.PreRaised)
			{
				if (flag)
				{
					_nPreGround++;
				}
				else
				{
					_nPreGroundNo++;
				}
			}
			j.IgnAct = "ignite " + F2(j.IgniteT) + " s / " + j.IgniteFrames + " frames on the ground (height at lift " + F2(v) + " m)" + (j.PreRaised ? (", pre-raise: engine top speed " + F2(j.IgnTop0) + " -> " + F2(j.IgnTopLift) + " m/s " + (flag ? "RAISED ON THE GROUND" : "NOT raised on the ground")) : (", no pre-raise (air move " + MoveName(_move) + ")"));
			TakeOff(j);
		}
	}

	private static int AirFixId(string n)
	{
		return (n ?? "").Trim().ToLowerInvariant() switch
		{
			"none" => 0, 
			"update" => 1, 
			"limit" => 2, 
			"gravity" => 3, 
			"rewrite" => 4, 
			_ => -1, 
		};
	}

	private static string AirFixName(int m)
	{
		return m switch
		{
			0 => "console", 
			4 => "rewrite", 
			3 => "gravity", 
			2 => "limit", 
			1 => "update", 
			_ => "auto", 
		};
	}

	private void AirFix(Jet j)
	{
		if (_airFixMode <= 0 || !j.DpSet || (!_aqDone && _aqJet == j.A.Index))
		{
			return;
		}
		j.AirFixFrames++;
		Agent a = j.A;
		try
		{
			if (_airFixMode == 1)
			{
				if (j.AirFixFrames % _airFixEvery == 0)
				{
					a.UpdateCustomDrivenProperties();
				}
			}
			else if (_airFixMode == 4)
			{
				if (j.AirFixFrames % _airFixEvery == 0)
				{
					ApplySpeed(j);
				}
			}
			else if (_airFixMode == 2)
			{
				if (!j.AirFixOn && j.MoveOn == 3)
				{
					a.SetMaximumSpeedLimit(Math.Max(1f, j.BaseLimit) * _speedMult, isMultiplier: false);
					j.AirFixOn = true;
					j.SpeedCapped = true;
				}
			}
			else if (_airFixMode == 3)
			{
				if (j.AirFixFrames == 2)
				{
					a.SetExcludedFromGravity(exclude: false, applyAverageGlobalVelocity: false);
				}
				else if (j.AirFixFrames == 3)
				{
					a.SetExcludedFromGravity(exclude: true, applyAverageGlobalVelocity: false);
				}
			}
		}
		catch (Exception)
		{
		}
	}

	private void AirProbeWrite(Agent a, float k)
	{
		a.SetAgentDrivenPropertyValueFromConsole(DrivenProperty.MaxSpeedMultiplier, _aqBaseMax * k);
		a.SetAgentDrivenPropertyValueFromConsole(DrivenProperty.CombatMaxSpeedMultiplier, _aqBaseCombat * k);
		a.UpdateCustomDrivenProperties();
	}

	private void AirProbeTick()
	{
		if (!_airProbeOn || _aqDone || !_allowed || _route != 2)
		{
			return;
		}
		Jet value = null;
		if (_aqJet >= 0)
		{
			_jets.TryGetValue(_aqJet, out value);
			if (value == null || !value.Air || value.A == null || !value.A.IsActive())
			{
				_aqJet = -1;
				AirProbeFinish("interrupted (the flyer landed or left after " + _aqIdx + " of 5 variants: " + _aqRes + ") - tried again on the next flight", value, final: false);
				return;
			}
		}
		else
		{
			foreach (Jet value2 in _jets.Values)
			{
				if (value2.Air && value2.Player && !value2.Test && value2.Route == 2 && value2.MoveOn != 4 && value2.AirT > 1f && value2.A != null && value2.A.IsActive() && HeightNow(value2.A) >= 2.5f)
				{
					value = value2;
					break;
				}
			}
			if (value == null)
			{
				return;
			}
			_aqJet = value.A.Index;
			_aqIdx = 0;
			_aqPhase = 0;
			_aqFr = 0;
			_aqRes = "";
			Agent a = value.A;
			try
			{
				_aqBaseMax = (value.DpSet ? value.DpMax : a.GetAgentDrivenPropertyValue(DrivenProperty.MaxSpeedMultiplier));
				_aqBaseCombat = (value.DpSet ? value.DpCombat : a.GetAgentDrivenPropertyValue(DrivenProperty.CombatMaxSpeedMultiplier));
			}
			catch (Exception)
			{
			}
			ref float aqBaseTop = ref _aqBaseTop;
			float num;
			if (value.BaseLimit > 0.5f)
			{
				num = value.BaseLimit;
			}
			else
			{
				num = ((_spBaseTop > 0.5f) ? _spBaseTop : NativeTop(a));
			}
			aqBaseTop = num;
			Log("AIRPROBE start on " + value.Name + " (airborne " + F2(value.AirT) + " s, " + F1(HeightNow(a)) + " m up, air move " + MoveName(value.MoveOn) + "): engine top speed now " + F2(NativeTop(a)) + " m/s, ground base " + F2(_aqBaseTop) + " m/s, MaxSpeedMultiplier base " + F3(_aqBaseMax) + ", Combat " + F3(_aqBaseCombat) + " | 5 variants, each: back to the base, 6 frames, write x2, 6 frames, read: console | console + UpdateCustomDrivenProperties every frame | console + SetMaximumSpeedLimit(base top x2, false) | console + gravity on for 1 frame | console rewritten every frame");
		}
		Agent a2 = value.A;
		if (_aqIdx >= 5)
		{
			AirProbeFinish(null, value, final: true);
			return;
		}
		try
		{
			if (_aqPhase == 0)
			{
				AirProbeWrite(a2, 1f);
				a2.SetMaximumSpeedLimit(-1f, isMultiplier: false);
				_aqPhase = 1;
				_aqFr = 0;
				return;
			}
			_aqFr++;
			if (_aqPhase == 1)
			{
				if (_aqFr >= 6)
				{
					_aqT0 = NativeTop(a2);
					AirProbeWrite(a2, 2f);
					if (_aqIdx == 2)
					{
						a2.SetMaximumSpeedLimit(_aqBaseTop * 2f, isMultiplier: false);
					}
					if (_aqIdx == 3)
					{
						a2.SetExcludedFromGravity(exclude: false, applyAverageGlobalVelocity: false);
					}
					_aqPhase = 2;
					_aqFr = 0;
				}
				return;
			}
			if (_aqIdx == 3 && _aqFr == 1)
			{
				a2.SetExcludedFromGravity(exclude: true, applyAverageGlobalVelocity: false);
			}
			if (_aqIdx == 1)
			{
				a2.UpdateCustomDrivenProperties();
			}
			if (_aqIdx == 4)
			{
				AirProbeWrite(a2, 2f);
			}
			if (_aqFr >= 6)
			{
				float num2 = NativeTop(a2);
				bool flag = num2 >= Math.Max(_aqT0, _aqBaseTop) * 1.15f;
				Log("AIRPROBE " + AirFixName(_aqIdx) + " x2 (in the air, " + F1(HeightNow(a2)) + " m): wrote MaxSpeedMultiplier " + F3(_aqBaseMax) + " -> " + F3(_aqBaseMax * 2f) + ((_aqIdx == 2) ? (" + SetMaximumSpeedLimit(" + F2(_aqBaseTop * 2f) + ", false)") : ((_aqIdx == 3) ? " + gravity on for 1 frame" : ((_aqIdx == 1) ? " + UpdateCustomDrivenProperties x6" : ((_aqIdx == 4) ? " rewritten x6" : "")))) + " | engine top speed before " + F2(_aqT0) + " m/s | " + SpeedReadBack(a2) + " | " + (flag ? ("RAISED IN THE AIR (" + F2(_aqT0) + " -> " + F2(num2) + " m/s)") : "NOT raised"));
				_aqRes = _aqRes + ((_aqRes.Length > 0) ? ", " : "") + AirFixName(_aqIdx) + " " + F2(num2);
				if (flag && _aqOk < 0)
				{
					_aqOk = _aqIdx;
				}
				_aqIdx++;
				_aqPhase = 0;
				_aqFr = 0;
			}
		}
		catch (Exception ex2)
		{
			AirProbeFinish("failed (" + ex2.GetType().Name + " " + ex2.Message + ")", value, final: true);
		}
	}

	private void AirProbeFinish(string interrupted, Jet j, bool final)
	{
		if (j != null && j.A != null && j.A.IsActive())
		{
			try
			{
				j.A.SetMaximumSpeedLimit(-1f, isMultiplier: false);
				if (j.Air && j.DpSet)
				{
					ApplySpeed(j);
				}
				else if (j.Air || !j.DpSet)
				{
					AirProbeWrite(j.A, 1f);
				}
				if (j.Air)
				{
					j.A.SetExcludedFromGravity(exclude: true, applyAverageGlobalVelocity: false);
				}
			}
			catch (Exception)
			{
			}
		}
		_aqJet = -1;
		if (interrupted != null)
		{
			Log("AIRPROBE " + interrupted);
			if (!final)
			{
				return;
			}
		}
		_aqDone = true;
		if (_airFixMode < 0)
		{
			if (_aqOk >= 0)
			{
				_airFixMode = _aqOk;
			}
			_aqNote = ((_aqOk >= 0) ? ("air speed fix " + AirFixName(_aqOk) + " (raised the top speed of a lifted agent)") : ("NO variant raised the top speed of a lifted agent (" + _aqRes + ")"));
		}
		else
		{
			_aqNote = "air speed fix " + AirFixName(_airFixMode) + " (set in sw_jetpack.txt); probe: " + ((_aqOk >= 0) ? (AirFixName(_aqOk) + " raised it") : "nothing raised it") + " (" + _aqRes + ")";
		}
		Log("AIRPROBE RESULT: " + _aqNote + ((_aqOk < 0) ? " - the ground pre-raise at ignition is then the only way (see AIR RAISE HELD / LOST); flights without it are capped to the engine's measured air speed" : ""));
	}

	private void PrepareKit()
	{
		if (!_animKit)
		{
			_animNote = "stock pose (air_anim = stock)";
			return;
		}
		bool flag = TryAct("act_sw_jet_hover_rifle", out _kHovR);
		bool flag2 = TryAct("act_sw_jet_hover_pistol", out _kHovP);
		bool flag3 = TryAct("act_sw_jet_hover_saber", out _kHovS);
		_kFallOk = TryAct("act_sw_jet_fall", out _kFall);
		_kTakeOk = TryAct("act_sw_jet_takeoff", out _kTake);
		bool flag4 = TryAct("act_sw_jet_land_soft", out _kLandS);
		bool flag5 = TryAct("act_sw_jet_land_hard", out _kLandH);
		_kLandOk = flag4 & flag5;
		_kOk = flag & flag2 & flag3;
		if (!_kOk)
		{
			_animNote = "air_anim = kit but act_sw_jet_hover_rifle/pistol/saber " + (flag ? "" : "rifle ") + (flag2 ? "" : "pistol ") + (flag3 ? "" : "saber ") + "NOT FOUND (anim layer not installed?) - stock pose " + PoseText();
		}
		else
		{
			_animNote = "KIT clips: hover rifle / pistol / saber" + (_kFallOk ? (", fall from " + F1(_fallSpeed) + " m/s down") : ", fall MISSING") + (_kTakeOk ? ", take-off at ignition" : ", take-off MISSING") + (_kLandOk ? (", land soft / hard (hard from " + F1(_landHardSpeed) + " m/s or empty)") : ", landing MISSING") + " on channel " + _actChannel;
		}
	}

	private int WeaponKind(Agent a)
	{
		try
		{
			EquipmentIndex primaryWieldedItemIndex = a.GetPrimaryWieldedItemIndex();
			if (primaryWieldedItemIndex == EquipmentIndex.None)
			{
				return 0;
			}
			MissionWeapon missionWeapon = a.Equipment[primaryWieldedItemIndex];
			if (missionWeapon.IsEmpty || missionWeapon.Item == null)
			{
				return 0;
			}
			string stringId = missionWeapon.Item.StringId;
			if (JetMath.Any(_saberPat, stringId))
			{
				return 2;
			}
			if (JetMath.Any(_pistolPat, stringId))
			{
				return 1;
			}
		}
		catch (Exception)
		{
		}
		return 0;
	}

	private void NozzleFor(Jet j)
	{
		j.NozOk = false;
		for (int i = 0; i < _nozPat.Count; i++)
		{
			if (JetMath.Glob(_nozPat[i], j.Item))
			{
				j.Noz = _nozPos[i];
				j.NozOk = true;
				break;
			}
		}
	}

	private bool NozzleFrame(Jet j, float side, bool flip, out MatrixFrame fr)
	{
		fr = MatrixFrame.Identity;
		if (!j.NozOk)
		{
			return false;
		}
		try
		{
			MBAgentVisuals agentVisuals = j.A.AgentVisuals;
			if ((object)agentVisuals == null)
			{
				return false;
			}
			MatrixFrame globalFrame = agentVisuals.GetGlobalFrame();
			Vec3 origin = globalFrame.origin + globalFrame.rotation.s * (side * j.Noz.x) + globalFrame.rotation.f * j.Noz.y + globalFrame.rotation.u * j.Noz.z;
			Vec3 f = globalFrame.rotation.f;
			f.z = 0f;
			if (f.LengthSquared < 1E-06f)
			{
				return false;
			}
			f.Normalize();
			fr.origin = origin;
			fr.rotation.f = f;
			fr.rotation.u = new Vec3(0f, 0f, flip ? 1f : (-1f));
			fr.rotation.s = Vec3.CrossProduct(fr.rotation.f, fr.rotation.u);
			fr.rotation.Orthonormalize();
			return true;
		}
		catch (Exception)
		{
			return false;
		}
	}

	private MatrixFrame PackFrameJ(Jet j)
	{
		if (_exNozzle && NozzleFrame(j, 0f, flip: false, out var fr))
		{
			return fr;
		}
		return PackFrame(j.A);
	}

	private void CheckFlames()
	{
		if (_flMesh.Count == 0)
		{
			_flameNote = "off (flame_meshes = -)";
			return;
		}
		List<string> list = new List<string>();
		for (int i = 0; i < _flMesh.Count; i++)
		{
			MetaMesh metaMesh = null;
			try
			{
				metaMesh = MetaMesh.GetCopy(_flMesh[i], showErrors: false, mayReturnNull: true);
			}
			catch (Exception)
			{
				metaMesh = null;
			}
			list.Add(_flPat[i] + " -> " + _flMesh[i] + (((object)metaMesh != null) ? " ok" : " MISSING (flame layer not imported?)"));
		}
		_flameNote = string.Join(", ", list.ToArray()) + ", length " + F2(_flameLen) + " m thrusting / " + F2(_flameIdle) + " m gliding";
	}

	private void FlameTick(Jet j, bool on, float camD)
	{
		if (_flMesh.Count == 0)
		{
			return;
		}
		if (!j.FlTried)
		{
			j.FlTried = true;
			if (!j.NozTried)
			{
				j.NozTried = true;
				NozzleFor(j);
			}
			string text = null;
			for (int i = 0; i < _flPat.Count; i++)
			{
				if (text != null)
				{
					break;
				}
				if (JetMath.Glob(_flPat[i], j.Item))
				{
					text = _flMesh[i];
				}
			}
			if (text != null && j.NozOk)
			{
				MakeFlames(j, text);
			}
		}
		if (j.Fl == null)
		{
			return;
		}
		float target;
		if (!on || camD > _fxRange)
		{
			target = 0f;
		}
		else if (j.DashT > 0f)
		{
			target = _flameLen * 1.3f;
		}
		else
		{
			target = (j.Thrust ? _flameLen : _flameIdle);
		}
		j.FlLen = JetMath.Towards(j.FlLen, target, 3f * Math.Max(_lastDt, 0.001f));
		for (int k = 0; k < 2; k++)
		{
			GameEntity gameEntity = j.Fl[k];
			if ((object)gameEntity == null)
			{
				continue;
			}
			try
			{
				if (j.FlLen < 0.02f || !NozzleFrame(j, (k == 0) ? (-1f) : 1f, flip: true, out var frame))
				{
					gameEntity.SetVisibilityExcludeParents(visible: false);
					continue;
				}
				float num = 1f + 0.08f * (float)Math.Sin(_time * 47f + (float)k * 1.7f);
				Vec3 scaleAmountXYZ = new Vec3(j.FlLen * _flameWidth, j.FlLen * _flameWidth, j.FlLen * num);
				frame.rotation.ApplyScaleLocal(in scaleAmountXYZ);
				gameEntity.SetGlobalFrame(in frame);
				gameEntity.SetVisibilityExcludeParents(visible: true);
				_flFrames++;
			}
			catch (Exception)
			{
			}
		}
	}

	private void MakeFlames(Jet j, string mesh)
	{
		try
		{
			GameEntity[] array = new GameEntity[2];
			for (int i = 0; i < 2; i++)
			{
				MetaMesh copy = MetaMesh.GetCopy(mesh, showErrors: false, mayReturnNull: true);
				if ((object)copy == null)
				{
					throw new Exception("mesh '" + mesh + "' not found");
				}
				GameEntity gameEntity = GameEntity.CreateEmpty(Mission.Scene, isModifiableFromEditor: false, createPhysics: false, callScriptCallbacks: false);
				gameEntity.AddMultiMesh(copy);
				gameEntity.SetVisibilityExcludeParents(visible: false);
				array[i] = gameEntity;
			}
			j.Fl = array;
			_flMade++;
			if (_flMade == 1)
			{
				Log("flames: first pair made (" + mesh + " at the nozzles of " + j.Item + ", +-" + F3(j.Noz.x) + " m, back " + F3(0f - j.Noz.y) + " m, up " + F3(j.Noz.z) + " m)");
			}
		}
		catch (Exception ex)
		{
			_flFail++;
			if (_flFail <= 3)
			{
				Log("WARN flames not made for " + j.Name + " (" + ex.GetType().Name + " " + ex.Message + ")");
			}
			j.Fl = null;
		}
	}

	private void FlamesOff(Jet j, bool remove)
	{
		if (j.Fl == null)
		{
			return;
		}
		for (int i = 0; i < j.Fl.Length; i++)
		{
			GameEntity gameEntity = j.Fl[i];
			if ((object)gameEntity == null)
			{
				continue;
			}
			try
			{
				if (remove)
				{
					gameEntity.Remove(0);
				}
				else
				{
					gameEntity.SetVisibilityExcludeParents(visible: false);
				}
			}
			catch (Exception)
			{
			}
		}
		j.FlLen = 0f;
		if (remove)
		{
			j.Fl = null;
			j.FlTried = false;
		}
	}

	private int TrackedAI()
	{
		int num = 0;
		foreach (Jet value in _jets.Values)
		{
			if (value.Air && value.Tracked && !value.Player)
			{
				num++;
			}
		}
		return num;
	}

	private string MoveOrderText()
	{
		List<string> list = new List<string>();
		foreach (int item in _moveOrder)
		{
			list.Add(MoveName(item));
		}
		return string.Join(">", list.ToArray());
	}

	private Vec2 KickDir(Jet j)
	{
		Agent a = j.A;
		Vec2 vec = a.LookDirection.AsVec2;
		if (vec.LengthSquared < 0.0001f)
		{
			vec = new Vec2(0f, 1f);
		}
		vec.Normalize();
		if (j.Player && !j.Test)
		{
			Vec2 vec2 = PlayerInput(a);
			if (vec2.LengthSquared < 0.01f)
			{
				if (!_s.B("bf_kick_without_keys", def: true))
				{
					return Vec2.Zero;
				}
				return vec;
			}
			Vec2 vec3 = new Vec2(vec.y, 0f - vec.x);
			Vec2 result = vec * vec2.y + vec3 * vec2.x;
			if (result.LengthSquared > 0.0001f)
			{
				result.Normalize();
			}
			return result;
		}
		if (j.Plan == 1)
		{
			Vec2 result2 = j.HopTo - a.Position.AsVec2;
			if (result2.LengthSquared > 0.01f)
			{
				result2.Normalize();
				return result2;
			}
		}
		return Vec2.Zero;
	}

	private MatrixFrame PackFrame(Agent a)
	{
		Vec2 vec = Vec2.Zero;
		try
		{
			vec = a.GetMovementDirection();
		}
		catch (Exception)
		{
		}
		if (vec.LengthSquared < 0.0001f)
		{
			vec = a.LookDirection.AsVec2;
		}
		if (vec.LengthSquared < 0.0001f)
		{
			vec = new Vec2(0f, 1f);
		}
		vec.Normalize();
		MatrixFrame identity = MatrixFrame.Identity;
		identity.origin = a.Position + new Vec3((0f - vec.x) * _exBack, (0f - vec.y) * _exBack, _exUp);
		identity.rotation.u = new Vec3(0f, 0f, -1f);
		identity.rotation.f = new Vec3(vec.x, vec.y);
		identity.rotation.s = Vec3.CrossProduct(identity.rotation.f, identity.rotation.u);
		identity.rotation.Orthonormalize();
		return identity;
	}

	private void Puff(Jet j)
	{
		if (_exBurstId < 0)
		{
			return;
		}
		try
		{
			MatrixFrame frame = PackFrameJ(j);
			Mission.Scene.CreateBurstParticle(_exBurstId, frame);
		}
		catch (Exception)
		{
		}
	}

	private float VisualZ(Agent a)
	{
		try
		{
			if ((object)a.AgentVisuals != null)
			{
				return a.AgentVisuals.GetGlobalFrame().origin.z;
			}
		}
		catch (Exception)
		{
		}
		return float.NaN;
	}

	private void SetVisualZ(Jet j)
	{
		try
		{
			if ((object)j.A.AgentVisuals != null)
			{
				MatrixFrame frame = j.A.AgentVisuals.GetGlobalFrame();
				frame.origin.z = j.P.z;
				j.A.AgentVisuals.SetFrame(ref frame);
			}
		}
		catch (Exception)
		{
		}
	}

	private void Fly(Jet j, float dt, bool keyDown, Vec3 cam, ref int fxThisFrame)
	{
		Agent a = j.A;
		j.AirT += dt;
        if (j.Player && HoldHoverFlight && _flightKeyPressed)
        { j.ManualLanding = true; j.PlayerAscending = false; j.DashT = 0f; }
        if (j.Player && (a.MountAgent != null || a.IsUsingGameObject || !ModeOk()))
        { j.ManualLanding = true; j.PlayerAscending = false; j.DashT = 0f; }
        Vec3 position = a.Position;
		bool flag = Floor(position.AsVec2, position.z + 1f, out var z, out var solid);
		float num = position.z - z;
		if (j.HasMeas)
		{
			float num2 = (position.z - j.LastMeas.z) / dt;
			Vec2 vec = (position.AsVec2 - j.LastMeas.AsVec2) * (1f / dt);
			j.VzMeas = j.VzMeas * 0.4f + num2 * 0.6f;
			j.VMeas = j.VMeas * 0.4f + vec * 0.6f;
		}
		j.LastMeas = position;
		j.HasMeas = true;
		bool flag2 = !_routeDecided && _probeJet == a.Index;
		float num3 = float.NaN;
		j.Frames++;
		if (_probeVisual && (flag2 || j.Route == 6 || j.Frames % 6 == 0))
		{
			float num4 = VisualZ(a);
			if (!float.IsNaN(num4))
			{
				num3 = num4 - z;
			}
		}
		if (num > j.MaxA)
		{
			j.MaxA = num;
		}
		if (!float.IsNaN(num3) && num3 > j.MaxV)
		{
			j.MaxV = num3;
		}
		if (num > _maxActualAll)
		{
			_maxActualAll = num;
		}
		bool flag3 = IsForce(j.Route);
		if (flag3 && j.NeedNoGrav && !j.NoGravOn && (num > 0.2f || j.AirT > 0.25f))
		{
			try
			{
				a.SetExcludedFromGravity(exclude: true, applyAverageGlobalVelocity: true);
				j.NoGravOn = true;
			}
			catch (Exception)
			{
			}
		}
		if (j.DashT > 0f)
		{
			j.DashT -= dt;
		}
		int num5 = ((j.Route != 2) ? 1 : _move);
		bool flag4 = (j.Route == 2 && num5 == 0) || (j.Player && _playerSteer == "native");
		if ((flag3 | flag4) || (j.Route == 2 && (num5 == 2 || num5 == 3 || num5 == 4)))
		{
			j.P.x = position.x;
			j.P.y = position.y;
		}
		else if (j.Route == 2 && (position.AsVec2 - j.P.AsVec2).Length > _resyncDist)
		{
			j.P.x = position.x;
			j.P.y = position.y;
			j.Resyncs++;
			_resyncs++;
		}
		if (flag3)
		{
			j.P.z = position.z;
		}
		bool flag5;
		bool solid2;
		float num7;
		if (flag3)
		{
			float num6 = z;
			flag5 = flag;
			solid2 = solid;
			num7 = j.IntH;
		}
		else
		{
			flag5 = Floor(j.P.AsVec2, j.P.z + 1f, out var num6, out solid2);
			num7 = j.P.z - num6;
		}
		float num8 = (flag3 ? num : num7);
		if (flag2)
		{
			if (j.Frames <= 1 || (_lagBuf.Count > 0 && _lagBuf[_lagBuf.Count - 1].x > j.AirT))
			{
				_lagBuf.Clear();
			}
			_lagBuf.Add(new Vec2(j.AirT, num7));
			float num9 = num7;
			if (_probeLag > 0f)
			{
				float num10 = j.AirT - _probeLag;
				num9 = 0f;
				while (_lagBuf.Count > 1 && _lagBuf[1].x <= num10)
				{
					_lagBuf.RemoveAt(0);
				}
				if (_lagBuf[0].x <= num10)
				{
					num9 = _lagBuf[0].y;
				}
			}
			if (j.AirT >= _probeSettle && _time >= _liftGraceUntil)
			{
				LiftProbe probe = _probe;
				float hI = num9;
				float hA;
				if (j.Route != 6)
				{
					hA = num;
				}
				else
				{
					hA = (float.IsNaN(num3) ? 0f : num3);
				}
				probe.Add(hI, hA, num3, dt);
			}
			if (j.Samples < 16 && (_probe.N <= 3 || _probe.N % 5 == 0))
			{
				j.Samples++;
				float v = float.NaN;
				try
				{
					v = a.GetEyeGlobalPosition().z - z;
				}
				catch (Exception)
				{
				}
				Log("probe " + RouteName(j.Route) + " " + j.Name + " t=" + F2(j.AirT) + " s: intended " + F2(num7) + " m | actual (Agent.Position) " + F2(num) + " m | drawn body (AgentVisuals) " + FV(num3) + " m | eye " + FV(v) + " m | agent z " + F2(position.z) + ", ground z " + F2(z) + ", vz " + F2(j.VzMeas) + " m/s");
			}
			switch (_probe.Verdict(_probeMinUp, _probeRatio, _probeMinH, _probeMaxT, _probeVisual))
			{
			case 1:
				RouteHeld(j);
				break;
			case -1:
				if (!BlameMove(j, "the lift probe failed while it was tried (" + ProbeStats(_probe) + ")"))
				{
					RouteFailed(j, "probe");
					return;
				}
				break;
			case 2:
				Log("probe " + RouteName(j.Route) + " inconclusive (the flight model did not ask for >= 1 m long enough: " + _probe.Up + " up-frames) - measured again on the next flight");
				_probeJet = -1;
				break;
			}
		}
		else if (_routeDecided && j.Route == _route)
		{
			if (_time >= _liftGraceUntil)
			{
				LiftProbe watch = _watch;
				float hI2 = num7;
				float hA2;
				if (j.Route != 6)
				{
					hA2 = num;
				}
				else
				{
					hA2 = (float.IsNaN(num3) ? 0f : num3);
				}
				watch.Add(hI2, hA2, num3, dt);
			}
			if (_watch.Up >= 90)
			{
				if ((float)_watch.Held / (float)_watch.Up < 0.5f)
				{
					string text = "only " + _watch.Held + "/" + _watch.Up + " frames really up (actual max " + F2(_watch.MaxA) + " m vs intended max " + F2(_watch.MaxI) + " m)";
					if (!BlameMove(j, "LIFT LOST while it was tried: " + text))
					{
						if (_routeHeldOnce && (!j.Player || _routeSetting != "auto"))
						{
							Log("LIFT LOST on previously proven route " + RouteName(_route) + ": " + text + " - flight stays ON (HELD before); " + j.Name + " is set down");
							_watch.Reset();
							Floor(position.AsVec2, position.z + 1f, out var z2);
							j.P = new Vec3(position.x, position.y, z2);
							Land(j, z2, "lift lost, proven route kept");
						}
						else
						{
							Log("LIFT LOST on route " + RouteName(_route) + ": " + text);
							_routeDecided = false;
							RouteFailed(j, "watchdog");
						}
						return;
					}
				}
				_watch.Reset();
			}
		}
		Vec2 vec2 = Vec2.Zero;
		bool flag6 = false;
		float num11 = float.NaN;
		bool hover = false;
		float top = 0f;
		if (j.Player && !j.Test)
		{
			if (_dbl && _jumpPressed && _suppressJump)
			{
				SuppressJump(a);
			}
			flag6 = (HoldHoverFlight ? !j.ManualLanding : (keyDown || (_dbl && _jumpDown))) && !j.ForceDown;
            if (!flag4 && !j.ManualLanding && !j.ForceDown)
			{
				Vec2 vec3 = PlayerInput(a);
				if (vec3.LengthSquared > 0.01f)
				{
					Vec2 vec4 = a.LookDirection.AsVec2;
					if (vec4.LengthSquared < 0.0001f)
					{
						vec4 = new Vec2(0f, 1f);
					}
					vec4.Normalize();
					Vec2 vec5 = new Vec2(vec4.y, 0f - vec4.x);
					Vec2 vec6 = vec4 * vec3.y + vec5 * vec3.x;
					if (vec6.LengthSquared > 1f)
					{
						vec6.Normalize();
					}
					vec2 = vec6 * _t.FlySpeed;
				}
			}
            if (flag6 && HoldHoverFlight)
            {
                if (j.PlayerAscending && (!keyDown || Mission.IsOrderMenuOpen))
                {
                    j.PlayerAscending = false;
                    j.PlayerHoverHeight = Math.Max(.25f, Math.Min(_t.MaxHeight, num));
                    j.Vz = 0f;
                }
                if (!j.PlayerAscending || num8 >= _t.MaxHeight - .05f)
                {
                    hover = true;
                    float wanted = j.PlayerAscending ? _t.MaxHeight : j.PlayerHoverHeight;
                    num11 = Math.Max(-_t.Glide, Math.Min(_t.Climb, (wanted - num8) * 3f));
                }
            }
            else if (flag6 && num8 >= _t.MaxHeight - .5f)
            {
                hover = true;
                num11 = Math.Max(-_t.Glide, Math.Min(_t.Climb, (_t.MaxHeight - num8) * 3f));
            }
			if (_quietInput && !flag4)
			{
				QuietInput(j);
			}
			if (_t.DashSpeed > 0f && _airDash != "off" && !j.ForceDown && !j.ManualLanding)
			{
				bool flag7 = _dashKeyPressed;
				if (!flag7 && _airDash != "key" && _dbl && _jumpPressed && JetMath.SecondTap(ref j.LastAirTap, _time, _dtWindow))
				{
					flag7 = true;
				}
				if (flag7)
				{
					TryDash(j, vec2);
				}
			}
		}
		else if (j.Plan == 4)
		{
			if (j.Player && _jumpPressed)
			{
				SuppressJump(a);
			}
			float num13 = 3f;
			num11 = ((j.AirT < 2.5f) ? Math.Max(0f - _t.Glide, Math.Min(_t.Climb, (num13 - num8) * 2.5f)) : (0f - _t.Glide));
			flag6 = num11 > 0.05f;
			hover = j.AirT >= 1f;
		}
		else if (j.Plan == 1)
		{
			Vec2 vec7 = j.HopTo - j.P.AsVec2;
			float length = vec7.Length;
			float num14 = Math.Max(0f, j.HopLen - length);
			float num15 = ((j.HopLen > 0.1f) ? (num14 / j.HopLen) : 1f);
			bool flag8 = !_bf && _time - j.HopStartT < 0.35f;
			top = _aiHopSpeed;
			if (length > 0.6f && !flag8)
			{
				vec7.Normalize();
				vec2 = vec7 * Math.Min(_aiHopSpeed, length / Math.Max(dt, 0.02f));
			}
			float num16 = ((num15 < 0.92f) ? Math.Max(1.2f, j.HopH * (float)Math.Sin(Math.PI * (double)Math.Min(1f, num15 + 0.08f))) : 0f);
			if (length <= 0.6f)
			{
				num16 = 0f;
			}
			num11 = Math.Max((0f - _t.Glide) * 1.6f, Math.Min(_t.Climb, (num16 - num8) * 3f));
			flag6 = num11 > 0.05f;
			if (!j.HopHovered && j.HopHoverLeft > 0f && num15 >= 0.45f)
			{
				j.HopHovered = true;
			}
			if (j.HopHovered && j.HopHoverLeft > 0f)
			{
				j.HopHoverLeft -= dt;
				num11 = 0f;
				flag6 = true;
				hover = true;
				top = 3f;
				vec2 = ((vec2.LengthSquared > 9f) ? (vec2 * (3f / vec2.Length)) : vec2);
			}
			if (j.AirT > 3f + j.HopLen / Math.Max(1f, _aiHopSpeed) * 2f)
			{
				j.Plan = 3;
			}
		}
		else if (j.Plan == 2)
		{
			float num17 = j.HoverFloor + Math.Min(_aiHoverHeight, _t.MaxHeight);
			float num18 = (flag3 ? position.z : j.P.z);
			num11 = Math.Max(0f - _t.Glide, Math.Min(_t.Climb, (num17 - num18) * 2.5f));
			flag6 = true;
			hover = true;
			if (Math.Abs(num17 - num18) < 0.7f)
			{
				j.HoverLeft -= dt;
			}
			if (j.HoverLeft <= 0f || j.Fuel <= 0.5f || j.AirT > _aiHoverTime * AiDurationScale(j) + 6f)
			{
				j.Plan = 3;
			}
		}
		if ((!j.Player && j.Plan == 3) || j.ManualLanding)
        {
            vec2 = Vec2.Zero;
            flag6 = false;
			num11 = 0f - _t.Glide;
		}
		if (j.ForceDown)
		{
			flag6 = false;
			num11 = float.NaN;
			if (j.Fuel > 0f)
			{
				j.Fuel = 0f;
			}
		}
		bool flag9 = j.Player && !j.Test;
		bool flag10 = flag5 || ((flag9 & solid2) && Mission.IsPositionInsideBoundaries(j.P.AsVec2));
		if ((flag9 & flag6) && j.Fuel > 0f)
		{
			j.NoFootT = 0f;
		}
		bool flag11 = !flag6 && num8 < 2.5f;
		if (!flag10 && j.HasValid && (flag11 || j.NoFootT > 0f) && (!(flag9 & flag6) || !(j.Fuel > 0f)))
		{
			j.NoFootT += dt;
			Vec2 vec8 = j.LastValid.AsVec2 - j.P.AsVec2;
			float length2 = vec8.Length;
			if (length2 > 0.3f)
			{
				vec8.Normalize();
				vec2 = vec8 * Math.Min(_t.FlySpeed, length2 / Math.Max(dt, 0.02f));
			}
			if (num8 < 1.5f)
			{
				num11 = Math.Max(0f, (1.5f - num8) * 3f);
			}
			if (j.NoFootT > 0f && j.NoFootT - dt <= 0f)
			{
				Log("no footing below " + j.Name + " at " + V(j.P) + ": steering back to " + V(j.LastValid));
			}
			if (j.NoFootT > 6f)
			{
				Rescue(j, "no footing for 6 s");
				return;
			}
		}
		else if (flag10)
		{
			j.NoFootT = 0f;
		}
		if (j.AirT >= Math.Min(_maxAirTime, FlightSeconds(j)) && !j.ForceDown)
		{
			j.ForceDown = true;
			j.DashT = 0f;
			_forcedDown++;
			Log("FORCED DOWN " + j.Name + " after " + F1(j.AirT) + " s in the air (max_air_time)");
		}
		if (j.AirT > Math.Min(_maxAirTime, FlightSeconds(j)) + 20f)
		{
			Rescue(j, "still airborne " + F1(j.AirT) + " s");
			return;
		}
		FlyStep s = new FlyStep
		{
			Vz = (flag3 ? j.Vz : j.Vz),
			Height = num8,
			Fuel = j.Fuel,
			V = (flag3 ? j.VMeas : j.V),
			FuelUseScale = FuelScale(j),
			ControlScale = ControlScale(j),
			Dash = (j.DashT > 0f),
			Top = top
		};
		float fuel = j.Fuel;
		JetMath.Step(_t, ref s, dt, flag6, vec2, num11, hover);
		j.Vz = s.Vz;
		j.Fuel = s.Fuel;
		j.V = s.V;
		j.Thrust = s.Thrust;
		CreditAviation(j, dt, num);
		if (j.Thrust)
		{
			if (j.ThrustSince < 0f)
			{
				j.ThrustSince = _time;
			}
		}
		else if (j.ThrustSince >= 0f)
		{
			if (_time - j.ThrustSince >= 0.3f && _time - j.LastCut > 0.8f && j.Fuel > 0f)
			{
				j.LastCut = _time;
				PlaySnd(_sCutoff, a, ref _nCutoff);
			}
			j.ThrustSince = -1f;
		}
		if (!j.LowBeeped && j.Player && j.Fuel > 0f && j.Fuel <= _lowFuelAt * _t.FuelMax && fuel > j.Fuel)
		{
			j.LowBeeped = true;
			PlaySnd(_sLow, a, ref _nLow);
		}
		if (s.Empty && fuel > 0f)
		{
			PlaySnd(_sEmergency, a, ref _nEmergency);
		}
		if (s.Empty && fuel > 0f)
		{
			_fuelEmpty++;
			Log("FUEL EMPTY " + j.Name + " at " + F1(num) + " m measured (" + F1(num7) + " m intended) after " + F1(j.AirT) + " s - coming down at " + F1(_t.EmptyDescent) + " m/s, last metre " + F1(_t.LandSpeed) + " m/s");
			if (j.Player)
			{
				Hud("Jetpack fuel EMPTY - coming down.");
			}
		}
		if (j.Player)
		{
			FuelHud(j);
		}
		if (flag3)
		{
			j.IntH = Math.Max(0f, Math.Min(_t.MaxHeight, j.IntH + j.Vz * dt));
			if (j.IntH > j.MaxH)
			{
				j.MaxH = j.IntH;
				if (j.IntH > _maxHeightAll)
				{
					_maxHeightAll = j.IntH;
				}
			}
			if (num > _t.MaxHeight + 4f || j.VzMeas > _t.Climb + 8f)
			{
				Log("RUNAWAY on route " + RouteName(j.Route) + " " + j.Name + ": measured " + F2(num) + " m, vz " + F2(j.VzMeas) + " m/s - acceleration does not behave as a per-frame input");
				RouteFailed(j, "runaway");
				return;
			}
			if (j.AirT > 0.35f && num < 0.12f && j.VzMeas <= 0.3f && j.Vz <= 0.05f && (!flag6 || j.Fuel <= 0f))
			{
				Land(j, z, "touchdown");
				return;
			}
			Vec2 vec9;
			if (j.Player && !j.Test)
			{
				vec9 = vec2;
			}
			else
			{
				vec9 = ((j.Plan == 1) ? vec2 : Vec2.Zero);
			}
			if (j.Player && !j.Test && vec2.LengthSquared < 0.01f)
			{
				vec9 = j.VMeas * 0.9f;
			}
			float num19 = ((j.Route == 3 || !j.NoGravOn) ? _gravity : 0f);
			float val = num19 + _accGain * (j.Vz - j.VzMeas);
			val = Math.Max(0f - _accMax, Math.Min(_accMax + num19, val));
			Vec2 vec10 = (vec9 - j.VMeas) * _accGainH;
			float length3 = vec10.Length;
			if (length3 > _accMaxH)
			{
				vec10 *= _accMaxH / length3;
			}
			a.AddAcceleration(new Vec3(vec10.x, vec10.y, val));
			j.HasCmd = true;
			j.CmdZ = position.z;
			AfterStep(j, dt, num, num7, flag6);
			Effects(j, dt, cam, ref fxThisFrame);
			return;
		}
		if (!flag4 && (j.Route != 2 || (num5 != 2 && num5 != 3 && num5 != 4)))
		{
			Vec2 vec11 = j.V * dt;
			if (vec11.LengthSquared > 1E-06f)
			{
				Vec2 position2 = j.P.AsVec2 + vec11;
				Vec3 vec12 = j.P + new Vec3(0f, 0f, 1.2f);
				Vec2 vec13 = vec11;
				vec13.Normalize();
				Vec3 q = vec12 + new Vec3(vec13.x * (vec11.Length + 0.5f), vec13.y * (vec11.Length + 0.5f));
				bool flag12 = !Mission.IsPositionInsideBoundaries(position2);
				bool flag13 = !flag12 && _obstacleCheck && Blocked(vec12, q);
				if (flag12)
				{
					_blockedBoundary++;
				}
				if (flag13)
				{
					_blockedWall++;
				}
				if (flag12 | flag13)
				{
					j.V = Vec2.Zero;
				}
				else
				{
					j.P.x = position2.x;
					j.P.y = position2.y;
				}
			}
		}
		float num20 = j.Vz * dt;
		if (num20 > 0f && _obstacleCheck && Blocked(j.P + new Vec3(0f, 0f, 1.95f), j.P + new Vec3(0f, 0f, 2f + num20 + 0.2f)))
		{
			j.Vz = 0f;
			num20 = 0f;
			_blockedUp++;
		}
		float num21 = j.P.z + num20;
		bool flag14 = Floor(j.P.AsVec2, Math.Max(num21, j.P.z) + 1f, out var z3, out var solid3);
		if (num21 - z3 > _t.MaxHeight)
		{
			num21 = z3 + _t.MaxHeight;
		}
		j.P.z = num21;
		float num22 = j.P.z - z3;
		if (num22 > j.MaxH)
		{
			j.MaxH = num22;
			if (num22 > _maxHeightAll)
			{
				_maxHeightAll = num22;
			}
		}
		if (j.P.z <= z3 + 0.03f && j.Vz <= 0f)
		{
			if (flag14 || ((flag9 & solid3) && Mission.IsPositionInsideBoundaries(j.P.AsVec2)) || !j.HasValid)
			{
				Land(j, z3, "touchdown");
				return;
			}
			j.P.z = z3 + 0.03f;
		}
		if (j.Route == 1)
		{
			a.TeleportToPosition(j.P);
		}
		else if (j.Route == 2)
		{
			if (j.MoveOn != num5)
			{
				MoveEnd(j);
				MoveStart(j);
			}
			switch (num5)
			{
			case 5:
				if (j.Frames % _tpEvery == 0)
				{
					a.TeleportToPosition(new Vec3(j.P.x, j.P.y, position.z));
					a.SetExcludedFromGravity(exclude: true, applyAverageGlobalVelocity: false);
					_tpCount++;
				}
				break;
			case 3:
				TargetDrive(j, position);
				break;
			case 4:
				SpeedDrive(j, position);
				break;
			case 2:
			{
				Vec2 vec14 = (j.V - j.VMeas) * _accGainH;
				float length4 = vec14.Length;
				if (length4 > _accMaxH)
				{
					vec14 *= _accMaxH / length4;
				}
				a.AddAcceleration(new Vec3(vec14.x, vec14.y));
				break;
			}
			default:
				if (j.Player && _apActive && !j.Test)
				{
					InjectInput(a, new Vec2(_apInput.x * _strafeSign, _apInput.y));
				}
				break;
			}
			a.SetTargetZ(j.P.z);
		}
		else if (j.Route == 6)
		{
			a.TeleportToPosition(new Vec3(j.P.x, j.P.y, z3));
			SetVisualZ(j);
		}
		j.HasCmd = true;
		j.CmdZ = j.P.z;
		AfterStep(j, dt, num, num7, flag6);
		Effects(j, dt, cam, ref fxThisFrame);
	}

	private void AfterStep(Jet j, float dt, float hA, float hI, bool thrust)
	{
		if (j.Route == 2 && (j.MoveOn == 3 || j.MoveOn == 4))
		{
			j.TopNow = NativeTop(j.A);
			AirFix(j);
			bool flag = j.AirT > 0.1f && j.BaseLimit > 0.5f && j.TopNow < j.BaseLimit * 1.15f;
			if ((!_raiseWorks | flag) && j.TopNow > 0.5f)
			{
				float length = j.V.Length;
				float num = j.TopNow * 1.05f;
				if (length > num)
				{
					j.V *= num / length;
				}
			}
			if (!j.PreChecked && j.AirT >= 0.5f && (j.DpSet || j.LimitMult))
			{
				j.PreChecked = true;
				bool flag2 = j.TopNow >= Math.Max(0.5f, j.BaseLimit) * 1.15f;
				if (flag2)
				{
					_nPreHeld++;
				}
				else
				{
					_nPreLost++;
				}
				if (_speedLogs < _speedLogFlights * 2 + 4)
				{
					Log("AIR RAISE " + (flag2 ? "HELD" : "LOST") + " " + j.Name + " at t=" + F2(j.AirT) + " s: engine top speed " + F2(j.TopNow) + " m/s (ground base " + F2(j.BaseLimit) + ", raise written " + (j.PreRaised ? "on the ground before the lift" : "at the lift") + ((_airFixMode > 0) ? (", air fix " + AirFixName(_airFixMode)) : "") + ")" + (flag2 ? "" : (" - air speed capped to " + F1(j.TopNow * 1.05f) + " m/s for this flight")));
				}
			}
			if ((j.SpeedLogged == 0 && j.Frames >= 3) || (j.SpeedLogged == 1 && j.AirT >= 0.5f))
			{
				j.SpeedLogged++;
				if (_speedLogs < _speedLogFlights * 2)
				{
					_speedLogs++;
					Log("SPEED " + j.Name + " t=" + F2(j.AirT) + " s, air move " + MoveName(j.MoveOn) + ", raise " + RaiseName(_raiseMethod) + (j.DpSet ? (" wrote MaxSpeedMultiplier " + F3(j.DpMax) + " -> " + F3(j.WroteMax) + ", Combat " + F3(j.DpCombat) + " -> " + F3(j.WroteCombat)) : "") + (j.LimitMult ? (" SetMaximumSpeedLimit(" + F2(_speedMult) + ", true)") : "") + " | " + SpeedReadBack(j.A) + " (before take-off " + F2(j.BaseLimit) + ") | MEASURED horizontal " + F1(j.VMeas.Length) + " m/s, model " + F1(j.V.Length));
				}
			}
		}
		if (_liftCheck && !_moveDecided && j.Route == 2 && _move != 0 && j.MoveOn == _move && !j.Test && j.AirT > _probeSettle + 0.3f && _time >= _liftGraceUntil)
		{
			if (hI >= 1.5f && hA < Math.Max(0.3f, 0.35f * hI))
			{
				j.LiftBadT += dt;
			}
			else
			{
				j.LiftBadT = 0f;
			}
			if (j.LiftBadT > 0.4f)
			{
				j.LiftBadT = 0f;
				AirMoveFailed("lift lost under it (measured " + F2(hA) + " m vs intended " + F2(hI) + " m, agent " + j.Name + ") - the lift route targetz is kept");
			}
		}
		float length2 = j.VMeas.Length;
		if (length2 > j.HSpdMax)
		{
			j.HSpdMax = length2;
		}
		if (length2 > _hSpdMaxAll && j.AirT > 0.3f)
		{
			_hSpdMaxAll = length2;
		}
		AirCombat(j,hA);
        Pose(j, Math.Max(length2, j.V.Length));
        MoveProbe(j, dt);
		string mode;
		if (j.DashT > 0f)
		{
			mode = "DASH";
		}
		else
		{
			mode = (thrust ? "thrust" : "glide");
		}
		Telemetry(j, dt, hA, mode);
	}

	private void QuietInput(Jet j)
	{
		try
		{
			Agent.MovementControlFlag movementFlags = j.A.MovementFlags;
			Agent.MovementControlFlag movementControlFlag = Agent.MovementControlFlag.Forward | Agent.MovementControlFlag.Backward | Agent.MovementControlFlag.StrafeRight | Agent.MovementControlFlag.StrafeLeft;
			if ((movementFlags & movementControlFlag) != 0)
			{
				j.A.MovementFlags = movementFlags & ~movementControlFlag;
			}
			j.A.MovementInputVector = Vec2.Zero;
			j.InputCleared = true;
		}
		catch (Exception)
		{
		}
	}

	private bool TryDash(Jet j, Vec2 wish)
	{
		if (j.DashT > 0f || _time < j.DashCd)
		{
			return false;
		}
		if (j.Fuel < _t.DashFuel * FuelScale(j))
		{
			if (j.Player && _hudState != 1)
			{
				Hud("Jetpack: not enough fuel to dash.");
			}
			return false;
		}
		Vec2 vec = wish;
		if (vec.LengthSquared < 0.01f)
		{
			vec = j.A.LookDirection.AsVec2;
		}
		if (vec.LengthSquared < 0.0001f)
		{
			return false;
		}
		vec.Normalize();
		j.V = vec * Math.Max(_t.DashSpeed, j.V.Length);
		if (j.Vz < 0f)
		{
			j.Vz = 0f;
		}
		j.Fuel = Math.Max(0f, j.Fuel - _t.DashFuel * FuelScale(j));
		j.DashT = _t.DashTime;
		j.DashCd = _time + _t.DashCooldown;
		j.Dashes++;
		_dashes++;
		Puff(j);
		PlaySnd((_sDash >= 0) ? _sDash : _sStart, j.A, ref _nDash);
		Log("DASH " + (j.Player ? "PLAYER " : "AI ") + j.Name + " at t=" + F1(j.AirT) + " s: " + F1(_t.DashSpeed) + " m/s for " + F2(_t.DashTime) + " s, fuel left " + F1(j.Fuel));
		return true;
	}

	private void MoveProbe(Jet j, float dt)
	{
		if (_moveDecided || j.Route != 2 || j.Test || j.AirT < 0.25f || j.MoveOn != _move)
		{
			return;
		}
		float length = j.V.Length;
		if (length < _hpMinSpeed)
		{
			return;
		}
		_hpT += dt;
		_hpModel += length * dt;
		_hpMeas += j.VMeas.Length * dt;
		if (!(_hpT < _hpNeedT))
		{
			float num = ((_hpModel > 0.01f) ? (_hpMeas / _hpModel) : 0f);
			string text = "measured mean " + F1(_hpMeas / _hpT) + " m/s vs flight model " + F1(_hpModel / _hpT) + " m/s over " + F2(_hpT) + " s (ratio " + F2(num) + ", need " + F2(_hpRatio) + "), agent " + j.Name;
			_hpT = 0f;
			_hpModel = 0f;
			_hpMeas = 0f;
			if (num >= _hpRatio)
			{
				_moveDecided = true;
				_moveLog = _moveLog + ((_moveLog.Length > 0) ? "; " : "") + MoveName(_move) + " HELD";
				Log("AIRMOVE " + MoveName(_move) + " HELD: " + text);
			}
			else
			{
				AirMoveFailed(text);
			}
		}
	}

	private bool BlameMove(Jet j, string why)
	{
		if (_moveDecided || _move == 0 || j.Route != 2)
		{
			return false;
		}
		Log("ROUTE targetz NOT blamed: " + why + " - air move " + MoveName(_move) + " was being tried, so the air move is dropped and the lift route stays");
		_probeJet = -1;
		_probe.Reset();
		_watch.Reset();
		AirMoveFailed("the lift did not hold while it was tried (" + why + ")");
		return true;
	}

	private void AirMoveFailed(string why)
	{
		_moveLog = _moveLog + ((_moveLog.Length > 0) ? "; " : "") + MoveName(_move) + " FAILED";
		Log("AIRMOVE " + MoveName(_move) + " FAILED: " + why);
		_moveAt++;
		_move = ((_moveAt < _moveOrder.Count) ? _moveOrder[_moveAt] : 0);
		if (_move == 0)
		{
			_moveDecided = true;
		}
		_hpT = 0f;
		_hpModel = 0f;
		_hpMeas = 0f;
		_liftGraceUntil = _time + _moveGrace;
		_watch.Reset();
		Log("AIRMOVE now " + MoveName(_move) + ((_move == 0) ? " (the engine's own walking at its own speed; legs may run)" : " (measured on the next fast flight)"));
		foreach (Jet value in _jets.Values)
		{
			if (!value.Air || value.A == null || !value.A.IsActive() || value.Route != 2)
			{
				continue;
			}
			MoveEnd(value);
			if (value.SpeedCapped)
			{
				try
				{
					value.A.SetMaximumSpeedLimit(-1f, isMultiplier: false);
				}
				catch (Exception)
				{
				}
				value.SpeedCapped = false;
			}
			value.P.x = value.A.Position.x;
			value.P.y = value.A.Position.y;
			value.LiftBadT = 0f;
			MoveStart(value);
		}
	}

	private void MoveStart(Jet j)
	{
		Agent a = j.A;
		j.MoveOn = _move;
		j.LiftBadT = 0f;
		j.NextScript = 0f;
		j.LimitSet = -1f;
		try
		{
			j.BaseLimit = a.GetMaximumForwardUnlimitedSpeed();
		}
		catch (Exception)
		{
			j.BaseLimit = -1f;
		}
		if (_move == 3 || _move == 4)
		{
			if (j.PreRaised && (j.DpSet || j.LimitMult))
			{
				j.BaseLimit = j.IgnTop0;
				j.SpeedLogged = 0;
			}
			else
			{
				RaiseSpeed(j);
			}
		}
		if ((_move == 5 || _move == 2) && _airSpeedLimit >= 0f && (!j.Player || _playerSteer != "native"))
		{
			try
			{
				a.SetMaximumSpeedLimit(_airSpeedLimit, isMultiplier: false);
				j.SpeedCapped = true;
			}
			catch (Exception)
			{
			}
		}
	}

	private void MoveEnd(Jet j)
	{
		Agent a = j.A;
		if (j.TargetSet)
		{
			try
			{
				a.ClearTargetFrame();
			}
			catch (Exception)
			{
			}
			j.TargetSet = false;
		}
		if (j.Scripted)
		{
			try
			{
				a.DisableScriptedMovement();
			}
			catch (Exception)
			{
			}
			j.Scripted = false;
		}
		RestoreSpeed(j);
		j.MoveOn = -1;
	}

	private void RaiseSpeed(Jet j)
	{
		Agent a = j.A;
		j.SpeedLogged = 0;
		try
		{
			if (_raiseMethod == 1 || _raiseMethod == 3)
			{
				j.DpMax = a.GetAgentDrivenPropertyValue(DrivenProperty.MaxSpeedMultiplier);
				j.DpCombat = a.GetAgentDrivenPropertyValue(DrivenProperty.CombatMaxSpeedMultiplier);
				j.DpReach = a.GetAgentDrivenPropertyValue(DrivenProperty.TopSpeedReachDuration);
				ApplySpeed(j);
				j.DpSet = true;
			}
			if (_raiseMethod == 2 || _raiseMethod == 3)
			{
				a.SetMaximumSpeedLimit(_speedMult, isMultiplier: true);
				j.LimitMult = true;
			}
		}
		catch (Exception ex)
		{
			if (_speedWarn++ < 3)
			{
				Log("WARN raised air speed not applied (" + ex.GetType().Name + " " + ex.Message + ")");
			}
		}
	}

	private void ApplySpeed(Jet j)
	{
		Agent a = j.A;
		j.WroteMax = j.DpMax * _speedMult;
		j.WroteCombat = j.DpCombat * _speedMult;
		a.SetAgentDrivenPropertyValueFromConsole(DrivenProperty.MaxSpeedMultiplier, j.WroteMax);
		a.SetAgentDrivenPropertyValueFromConsole(DrivenProperty.CombatMaxSpeedMultiplier, j.WroteCombat);
		a.SetAgentDrivenPropertyValueFromConsole(DrivenProperty.TopSpeedReachDuration, j.DpReach * _speedReach);
		a.UpdateCustomDrivenProperties();
		j.DpAppliedMax = j.WroteMax;
	}

	private void KeepSpeed(Jet j)
	{
		if (!j.DpSet || (!_aqDone && _aqJet == j.A.Index))
		{
			return;
		}
		try
		{
			float agentDrivenPropertyValue = j.A.GetAgentDrivenPropertyValue(DrivenProperty.MaxSpeedMultiplier);
			if (Math.Abs(agentDrivenPropertyValue - j.DpAppliedMax) > 0.0001f)
			{
				j.DpMax = agentDrivenPropertyValue;
				j.DpCombat = j.A.GetAgentDrivenPropertyValue(DrivenProperty.CombatMaxSpeedMultiplier);
				j.DpReach = j.A.GetAgentDrivenPropertyValue(DrivenProperty.TopSpeedReachDuration);
				ApplySpeed(j);
				_speedReapplied++;
			}
		}
		catch (Exception)
		{
		}
	}

	private void RestoreSpeed(Jet j)
	{
		j.PreRaised = false;
		if (j.LimitMult)
		{
			j.LimitMult = false;
			try
			{
				j.A.SetMaximumSpeedLimit(-1f, isMultiplier: false);
			}
			catch (Exception)
			{
			}
		}
		if (!j.DpSet)
		{
			return;
		}
		j.DpSet = false;
		try
		{
			Agent a = j.A;
			a.SetAgentDrivenPropertyValueFromConsole(DrivenProperty.MaxSpeedMultiplier, j.DpMax);
			a.SetAgentDrivenPropertyValueFromConsole(DrivenProperty.CombatMaxSpeedMultiplier, j.DpCombat);
			a.SetAgentDrivenPropertyValueFromConsole(DrivenProperty.TopSpeedReachDuration, j.DpReach);
			a.UpdateCustomDrivenProperties();
		}
		catch (Exception)
		{
		}
	}

	private static float NativeTop(Agent a)
	{
		try
		{
			return a.GetMaximumForwardUnlimitedSpeed();
		}
		catch (Exception)
		{
			return -1f;
		}
	}

	private string SpeedReadBack(Agent a)
	{
		float num = -1f;
		float num2 = -1f;
		float v = -1f;
		float v2 = -1f;
		try
		{
			num = a.GetAgentDrivenPropertyValue(DrivenProperty.MaxSpeedMultiplier);
			num2 = a.GetAgentDrivenPropertyValue(DrivenProperty.CombatMaxSpeedMultiplier);
		}
		catch (Exception)
		{
		}
		try
		{
			v = a.GetCurrentSpeedLimit();
			v2 = a.GetMaximumSpeedLimit();
		}
		catch (Exception)
		{
		}
		return "read back: managed MaxSpeedMultiplier " + F3(num) + ", CombatMaxSpeedMultiplier " + F3(num2) + " | engine top speed (GetMaximumForwardUnlimitedSpeed) " + F2(NativeTop(a)) + " m/s, GetCurrentSpeedLimit " + F2(v) + ", GetMaximumSpeedLimit " + F2(v2);
	}

	private static string JoinF(List<float> l)
	{
		List<string> list = new List<string>();
		foreach (float item in l)
		{
			list.Add(item.ToString("0.0##", CultureInfo.InvariantCulture));
		}
		return string.Join("/", list.ToArray());
	}

	private void SpeedProbeTick()
	{
		if (!_spOn || _spDone || !_allowed || _route == 0)
		{
			return;
		}
		if (_spStartT < 0f)
		{
			_spStartT = _time + 0.5f;
		}
		else
		{
			if (_time < _spStartT)
			{
				return;
			}
			Jet value = null;
			if (_spJet >= 0)
			{
				_jets.TryGetValue(_spJet, out value);
			}
			if (value == null)
			{
				foreach (Jet value2 in _jets.Values)
				{
					if (value2.A != null && value2.A.IsActive() && value2.Player && !value2.Air && value2.A.MountAgent == null)
					{
						value = value2;
						break;
					}
				}
				if (value == null)
				{
					foreach (Jet value3 in _jets.Values)
					{
						if (value3.A != null && value3.A.IsActive() && !value3.Air && value3.A.MountAgent == null)
						{
							value = value3;
							break;
						}
					}
				}
				if (value == null)
				{
					return;
				}
				_spJet = value.A.Index;
				_spIdx = 0;
				_spPhase = 0;
				_spFrames = 0;
				_spBestTop = 0f;
				_spBaseTop = NativeTop(value.A);
				try
				{
					_spBaseMax = value.A.GetAgentDrivenPropertyValue(DrivenProperty.MaxSpeedMultiplier);
					_spBaseCombat = value.A.GetAgentDrivenPropertyValue(DrivenProperty.CombatMaxSpeedMultiplier);
				}
				catch (Exception)
				{
				}
				Log("SPEEDPROBE start on " + value.Name + " (on the ground): engine top speed " + F2(_spBaseTop) + " m/s, MaxSpeedMultiplier " + F3(_spBaseMax) + ", CombatMaxSpeedMultiplier " + F3(_spBaseCombat) + " | steps x" + JoinF(_spSteps) + " with console, then limit_multiplier; each read back 6 frames later, then undone");
			}
			Agent a = value.A;
			if (!a.IsActive() || value.Air)
			{
				SpeedProbeUndo(a, _spIdx);
				SpeedProbeFinish("interrupted (" + value.Name + " took off or left)");
				return;
			}
			int num = _spSteps.Count * 2;
			if (_spIdx >= num)
			{
				SpeedProbeFinish(null);
				return;
			}
			int num2 = ((_spIdx < _spSteps.Count) ? 1 : 2);
			float num3 = _spSteps[_spIdx % _spSteps.Count];
			if (_spPhase == 0)
			{
				try
				{
					if (num2 == 1)
					{
						a.SetAgentDrivenPropertyValueFromConsole(DrivenProperty.MaxSpeedMultiplier, _spBaseMax * num3);
						a.SetAgentDrivenPropertyValueFromConsole(DrivenProperty.CombatMaxSpeedMultiplier, _spBaseCombat * num3);
						a.UpdateCustomDrivenProperties();
					}
					else
					{
						a.SetMaximumSpeedLimit(num3, isMultiplier: true);
					}
				}
				catch (Exception ex2)
				{
					Log("SPEEDPROBE " + RaiseName(num2) + " x" + F2(num3) + ": write failed (" + ex2.GetType().Name + " " + ex2.Message + ")");
				}
				_spPhase = 1;
				_spFrames = 0;
				return;
			}
			_spFrames++;
			if (_spPhase == 1 && _spFrames >= 6)
			{
				float num4 = NativeTop(a);
				float num5 = -1f;
				try
				{
					num5 = a.GetCurrentSpeedLimit();
				}
				catch (Exception)
				{
				}
				bool flag = num4 >= _spBaseTop * 1.15f || (num2 == 2 && num5 >= _spBaseTop * 1.15f);
				Log("SPEEDPROBE " + RaiseName(num2) + " x" + F2(num3) + ": wrote " + ((num2 == 1) ? ("MaxSpeedMultiplier " + F3(_spBaseMax) + " -> " + F3(_spBaseMax * num3) + ", CombatMaxSpeedMultiplier " + F3(_spBaseCombat) + " -> " + F3(_spBaseCombat * num3) + " + UpdateCustomDrivenProperties") : ("SetMaximumSpeedLimit(" + F2(num3) + ", isMultiplier true)")) + " | " + SpeedReadBack(a) + " | " + (flag ? ("RAISED (" + F2(_spBaseTop) + " -> " + F2(Math.Max(num4, num5)) + " m/s)") : "NOT raised"));
				_spResults = _spResults + ((_spResults.Length > 0) ? ", " : "") + RaiseName(num2) + " x" + F2(num3) + " " + F2(Math.Max(num4, (num2 == 2) ? num5 : (-1f)));
				if (flag)
				{
					if (num2 == 1)
					{
						_spOkConsole = true;
					}
					else
					{
						_spOkLimit = true;
					}
					if (num4 > _spBestTop)
					{
						_spBestTop = num4;
					}
				}
				SpeedProbeUndo(a, _spIdx);
				_spPhase = 2;
				_spFrames = 0;
			}
			else if (_spPhase == 2 && _spFrames >= 6)
			{
				float num6 = NativeTop(a);
				if (Math.Abs(num6 - _spBaseTop) > 0.05f)
				{
					Log("SPEEDPROBE note: after undoing, engine top speed reads " + F2(num6) + " m/s (was " + F2(_spBaseTop) + ")");
				}
				_spIdx++;
				_spPhase = 0;
				_spFrames = 0;
			}
		}
	}

	private void SpeedProbeUndo(Agent a, int idx)
	{
		try
		{
			if (idx < _spSteps.Count)
			{
				a.SetAgentDrivenPropertyValueFromConsole(DrivenProperty.MaxSpeedMultiplier, _spBaseMax);
				a.SetAgentDrivenPropertyValueFromConsole(DrivenProperty.CombatMaxSpeedMultiplier, _spBaseCombat);
				a.UpdateCustomDrivenProperties();
			}
			else
			{
				a.SetMaximumSpeedLimit(-1f, isMultiplier: false);
			}
		}
		catch (Exception)
		{
		}
	}

	private void SpeedProbeFinish(string interrupted)
	{
		_spDone = true;
		if (interrupted != null)
		{
			Log("SPEEDPROBE " + interrupted + " - raise method stays " + RaiseName(_raiseMethod) + " (results so far: " + _spResults + ")");
			return;
		}
		if (RaiseId(_raiseSetting) < 0)
		{
			if (_spOkConsole)
			{
				_raiseMethod = 1;
			}
			else if (_spOkLimit)
			{
				_raiseMethod = 2;
			}
			else
			{
				_raiseMethod = 0;
				_raiseWorks = false;
			}
		}
		else
		{
			_raiseWorks = (_raiseMethod == 1 && _spOkConsole) || (_raiseMethod == 2 && _spOkLimit) || (_raiseMethod == 3 && (_spOkConsole || _spOkLimit));
		}
		_raiseNote = (_raiseWorks ? ("raise method " + RaiseName(_raiseMethod) + " (engine top speed up to " + F2(_spBestTop) + " m/s)") : ("NO method raised the engine's top speed (" + _spResults + ")"));
		Log("SPEEDPROBE RESULT: " + _raiseNote + (_raiseWorks ? "" : " - target / speed routes are judged against the engine's own top speed and the flight model's air speed is capped to it for them"));
	}

	private void TargetDrive(Jet j, Vec3 meas)
	{
		Agent a = j.A;
		KeepSpeed(j);
		Vec2 vec = j.V * _moveLead;
		Vec2 vec2 = meas.AsVec2 + vec;
		if (vec.LengthSquared > 0.0001f)
		{
			Vec3 vec3 = meas + new Vec3(0f, 0f, 1.2f);
			Vec2 vec4 = vec;
			float num = vec4.Normalize();
			Vec3 q = vec3 + new Vec3(vec4.x * (num + 0.5f), vec4.y * (num + 0.5f));
			bool flag = !Mission.IsPositionInsideBoundaries(vec2);
			bool flag2 = !flag && _obstacleCheck && Blocked(vec3, q);
			if (flag)
			{
				_blockedBoundary++;
			}
			if (flag2)
			{
				_blockedWall++;
			}
			if (flag | flag2)
			{
				j.V = Vec2.Zero;
				vec2 = meas.AsVec2;
			}
		}
		a.SetTargetPosition(vec2);
		j.TargetSet = true;
		_targetCount++;
	}

	private void SpeedDrive(Jet j, Vec3 meas)
	{
		Agent a = j.A;
		KeepSpeed(j);
		float length = j.V.Length;
		float num = Math.Max(0.3f, length);
		if (!j.LimitMult && Math.Abs(num - j.LimitSet) > 0.2f)
		{
			try
			{
				a.SetMaximumSpeedLimit(num, isMultiplier: false);
				j.LimitSet = num;
				j.SpeedCapped = true;
			}
			catch (Exception)
			{
			}
		}
		if (length < 0.3f)
		{
			if (j.Player)
			{
				InjectInput(a, Vec2.Zero);
			}
			return;
		}
		Vec2 vec = j.V * (1f / length);
		if (j.Player)
		{
			Vec2 vec2 = a.LookDirection.AsVec2;
			if (vec2.LengthSquared < 0.0001f)
			{
				vec2 = new Vec2(0f, 1f);
			}
			vec2.Normalize();
			Vec2 vec3 = new Vec2(vec2.y, 0f - vec2.x);
			InjectInput(a, new Vec2((vec.x * vec3.x + vec.y * vec3.y) * _strafeSign, vec.x * vec2.x + vec.y * vec2.y));
		}
		else if (_aiScripted && _time >= j.NextScript)
		{
			j.NextScript = _time + 0.25f;
			Vec2 xy = meas.AsVec2 + vec * 30f;
			Floor(xy, meas.z + 1f, out var z);
			try
			{
				WorldPosition position = new WorldPosition(Mission.Scene, new Vec3(xy.x, xy.y, z));
				a.SetScriptedPosition(ref position, addHumanLikeDelay: false, Agent.AIScriptedFrameFlags.NeverSlowDown);
				j.Scripted = true;
				_scriptCount++;
			}
			catch (Exception)
			{
			}
		}
	}

	private void InjectInput(Agent a, Vec2 local)
	{
		try
		{
			Agent.MovementControlFlag movementControlFlag = Agent.MovementControlFlag.Forward | Agent.MovementControlFlag.Backward | Agent.MovementControlFlag.StrafeRight | Agent.MovementControlFlag.StrafeLeft;
			Agent.MovementControlFlag movementControlFlag2 = a.MovementFlags & ~movementControlFlag;
			if (local.y > 0.3f)
			{
				movementControlFlag2 |= Agent.MovementControlFlag.Forward;
			}
			if (local.y < -0.3f)
			{
				movementControlFlag2 |= Agent.MovementControlFlag.Backward;
			}
			if (local.x * _strafeSign > 0.3f)
			{
				movementControlFlag2 |= Agent.MovementControlFlag.StrafeRight;
			}
			if (local.x * _strafeSign < -0.3f)
			{
				movementControlFlag2 |= Agent.MovementControlFlag.StrafeLeft;
			}
			a.MovementFlags = movementControlFlag2;
			if (local.LengthSquared > 1f)
			{
				local.Normalize();
			}
			a.MovementInputVector = local;
		}
		catch (Exception)
		{
		}
	}

	private string MoveDetail(Jet j)
	{
		string text = "";
		if (j.MoveOn == 3 || j.MoveOn == 4)
		{
			float v = -1f;
			float v2 = -1f;
			try
			{
				v = j.A.GetMaximumForwardUnlimitedSpeed();
				v2 = j.A.GetMaximumSpeedLimit();
			}
			catch (Exception)
			{
			}
			text = ", engine top speed " + F1(v) + " m/s (" + F1(j.BaseLimit) + " before x" + F1(_speedMult) + "), speed limit " + F1(v2);
		}
		if (j.MoveOn == 3)
		{
			text = text + ", target lead " + F2(_moveLead) + " s";
		}
		if (j.Scripted)
		{
			text += ", AI scripted position";
		}
		return text;
	}

	private void Telemetry(Jet j, float dt, float hA, string mode)
	{
		if (!j.Tracked || _telLines >= _telMax)
		{
			return;
		}
		j.TelT += dt;
		if (j.TelT < 1f)
		{
			return;
		}
		j.TelT--;
		_telLines++;
		j.TelLines++;
		int num = 0;
		int num2 = 0;
		if (j.Ex != null)
		{
			foreach (ParticleSystem p in j.Ex.Ps)
			{
				num2++;
				try
				{
					if (p.HasAliveParticles())
					{
						num++;
					}
				}
				catch (Exception)
				{
				}
			}
		}
		string text;
		if (_exMode != "attached")
		{
			text = "burst mode";
		}
		else
		{
			text = ((j.Ex == null) ? ("none (" + ((_exIds.Count == 0) ? "no systems found" : ((_exAll >= _exMax) ? ("emitter cap " + _exMax + " reached") : "off")) + ")") : ((j.Ex.On ? ("ON rate " + F2(j.Ex.Rate)) : "off") + ", systems with live particles " + num + "/" + num2));
		}
		Log("AIR " + (j.Player ? "PLAYER " : (j.Test ? "TEST " : "AI ")) + j.Name + " t=" + F1(j.AirT) + " s: height " + F2(hA) + " m, horizontal speed MEASURED " + F1(j.VMeas.Length) + " m/s (model " + F1(j.V.Length) + "), vz " + F1(j.VzMeas) + " m/s | " + mode + ", fuel " + F1(j.Fuel) + " | ch0 " + ActName(j.A, 0) + ", ch1 " + ActName(j.A, 1) + " (pose " + (_actAirOk ? (j.PoseWant + " set " + j.PoseSets + "x, engine took it back " + j.PoseLost + "x") : "off") + ") | exhaust " + text + " | air move " + MoveName((j.MoveOn >= 0) ? j.MoveOn : _move) + MoveDetail(j) + ((j.Resyncs > 0) ? (" (resynced " + j.Resyncs + "x)") : "") + (j.InputCleared ? ", input quieted" : ""));
	}

	private string ProbeStats(LiftProbe p)
	{
		return p.Held + "/" + p.Up + " frames with intended >= 1 m really up, actual max " + F2(p.MaxA) + " m vs intended max " + F2(p.MaxI) + " m, drawn body max " + ((p.MaxV < 0f) ? "n/a" : F2(p.MaxV)) + " m" + ((p.Up > 0) ? (", mean actual " + F2(p.SumA / (float)p.Up) + " m vs mean intended " + F2(p.SumI / (float)p.Up) + " m") : "") + ", " + p.N + " frames / " + F2(p.T) + " s";
	}

	private void RouteHeld(Jet j)
	{
		_routeDecided = true;
		_routeHeldOnce = true;
		_probeJet = -1;
		_watch.Reset();
		_routeNote = "route " + RouteName(_route) + " HELD (" + ProbeStats(_probe) + ")" + ((_route == 6) ? " - VISUAL ONLY: the body is drawn up, the agent's capsule, hit points and aim stay on the ground" : "");
		_routeLog = _routeLog + ((_routeLog.Length > 0) ? "; " : "") + RouteName(_route) + " HELD";
		Log("ROUTE " + _routeNote);
		if (j.Test)
		{
			Log("SELFTEST " + RouteName(_route) + ": HELD - actual max " + F2(_probe.MaxA) + " m, drawn body max " + ((_probe.MaxV < 0f) ? "n/a" : F2(_probe.MaxV)) + " m (test climb to 3.0 m)");
		}
	}

	private void RouteFailed(Jet j, string why)
	{
		string text = RouteName(j.Route);
		Log("ROUTE " + text + " FAILED (" + why + ": " + ProbeStats((why == "watchdog") ? _watch : _probe) + ")");
		if (j.Test || j.Plan == 4)
		{
			Log("SELFTEST " + text + ": FAILED - actual max " + F2(_probe.MaxA) + " m, drawn body max " + ((_probe.MaxV < 0f) ? "n/a" : F2(_probe.MaxV)) + " m (test climb to 3.0 m)");
		}
		_routeLog = _routeLog + ((_routeLog.Length > 0) ? "; " : "") + text + " FAILED";
		_routeSwitches++;
		_probeJet = -1;
		_probe.Reset();
		_watch.Reset();
		_routeDecided = false;
		List<Jet> list = new List<Jet>();
		foreach (Jet value in _jets.Values)
		{
			if (value.Air && value.Route == j.Route)
			{
				list.Add(value);
			}
		}
		foreach (Jet item in list)
		{
			Vec3 position = item.A.Position;
			Floor(position.AsVec2, position.z + 1f, out var z);
			item.P = new Vec3(position.x, position.y, z);
			Land(item, z, "route " + text + " failed");
			item.Fuel = Math.Max(item.Fuel, _t.MinTakeoff);
		}
		_orderAt++;
		if (_orderAt < _order.Count && _routeSetting == "auto")
		{
			_route = _order[_orderAt];
			Log("ROUTE switching to " + RouteName(_route) + " (next take-off is measured again)");
			return;
		}
		_route = 0;
		_routeNote = "LIFT FAILED: no route held the body up (" + _routeLog + "); flight off for this battle";
		Log(_routeNote);
		Hud("Jetpack: lift failed on this game version (see sw_jetpack.log).");
	}

	private void Land(Jet j, float z, string why)
	{
		Agent a = j.A;
		bool flag = IsForce(j.Route);
		j.P.z = z;
		if (!flag && j.Route != 6)
		{
			try
			{
				a.TeleportToPosition(j.P);
			}
			catch (Exception)
			{
			}
		}
		else if (why != "touchdown" && why != "mission end" && why != "behaviour removed")
		{
			try
			{
				a.TeleportToPosition(new Vec3(a.Position.x, a.Position.y, z));
			}
			catch (Exception)
			{
			}
		}
		ReleaseAirCombat(j);
        j.AirCombatTarget = null;
        j.LandHard = Math.Max(0f - j.Vz, 0f - j.VzMeas) > _landHardSpeed || j.Fuel <= 0f;
		FlamesOff(j, remove: false);
		MoveEnd(j);
		try
		{
			if (j.Route == 2)
			{
				a.ClearTargetZ();
			}
		}
		catch (Exception)
		{
		}
		try
		{
			a.SetExcludedFromGravity(exclude: false, applyAverageGlobalVelocity: false);
		}
		catch (Exception)
		{
		}
		if (j.SpeedCapped)
		{
			try
			{
				a.SetMaximumSpeedLimit(-1f, isMultiplier: false);
			}
			catch (Exception)
			{
			}
			j.SpeedCapped = false;
		}
		PoseOff(j);
		ExhaustOff(j, release: true);
		j.DashT = 0f;
		j.HopHovered = false;
		j.HopHoverLeft = 0f;
		StopLoop(j);
		PlaySnd(_sStop, a, ref _nLand);
		j.Air = false;
        j.ManualLanding = false;
        j.PlayerAscending = false;
        j.PlayerHoverHeight = 0f;
        try
        {
            a.UpdateAgentProperties();
		}
		catch
		{
		}
		j.GroundT = 0f;
		j.NoFootT = 0f;
		j.LandedAt = _time;
		j.LandHp = a.Health;
		j.LandCheck = true;
		j.HasCmd = false;
		j.NoGravOn = false;
		j.NeedNoGrav = false;
		float num = (flag ? j.VzMeas : j.Vz);
		j.Vz = 0f;
		j.V = Vec2.Zero;
		if (!j.Player && !j.Test)
		{
			j.Cooldown = _time + ((j.HopLen > 0f) ? _aiHopCooldown : _aiHoverCooldown);
		}
		string text;
		if (j.Test)
		{
			text = "TEST";
		}
		else if (j.Player)
		{
			text = "PLAYER";
		}
		else
		{
			text = ((j.HopLen > 0f) ? "AI hop" : "AI hover");
		}
		j.HopLen = 0f;
		_landings++;
		float v = (j.HasValid ? (a.Position.AsVec2 - j.LastValid.AsVec2).Length : 0f);
		Log("LAND " + text + " " + j.Name + " (" + why + ") after " + F1(j.AirT) + " s, route " + RouteName(j.Route) + ", air move " + MoveName(_move) + ": MEASURED max height " + F2(j.MaxA) + " m, drawn body max " + ((j.MaxV < 0f) ? "n/a" : F2(j.MaxV)) + " m, intended max " + F2(j.MaxH) + " m, MEASURED top horizontal speed " + F1(j.HSpdMax) + " m/s, " + F1(v) + " m from the take-off spot, dashes " + j.Dashes + ", pose set " + j.PoseSets + "x / taken back " + j.PoseLost + "x, touchdown " + F2(0f - num) + " m/s, fuel " + F1(j.Fuel) + ", shots in the air " + j.AirShots + ", health " + F1(a.Health));
		j.Dashes = 0;
		if (_probeJet == a.Index && !_routeDecided)
		{
			switch (_probe.Verdict(_probeMinUp, _probeRatio, _probeMinH, 0f, _probeVisual))
			{
			case 1:
				RouteHeld(j);
				break;
			case -1:
				if (!BlameMove(j, "the lift probe failed at landing (" + ProbeStats(_probe) + ")"))
				{
					RouteFailedAfterLanding(j);
				}
				break;
			default:
				Log("probe " + RouteName(j.Route) + " inconclusive at landing (" + ProbeStats(_probe) + ") - measured again on the next flight");
				_probeJet = -1;
				_probe.Reset();
				break;
			}
		}
		if (j.Test)
		{
			j.Test = false;
			_selfNext = _time + 1.5f;
		}
		j.Plan = 0;
	}

	private void RouteFailedAfterLanding(Jet j)
	{
		string text = RouteName(j.Route);
		Log("ROUTE " + text + " FAILED (probe at landing: " + ProbeStats(_probe) + ")");
		if (j.Test)
		{
			Log("SELFTEST " + text + ": FAILED - actual max " + F2(_probe.MaxA) + " m, drawn body max " + ((_probe.MaxV < 0f) ? "n/a" : F2(_probe.MaxV)) + " m (test climb to 3.0 m)");
		}
		_routeLog = _routeLog + ((_routeLog.Length > 0) ? "; " : "") + text + " FAILED";
		_routeSwitches++;
		_probeJet = -1;
		_probe.Reset();
		_watch.Reset();
		_orderAt++;
		if (_orderAt < _order.Count && _routeSetting == "auto")
		{
			_route = _order[_orderAt];
			Log("ROUTE switching to " + RouteName(_route) + " (next take-off is measured again)");
			return;
		}
		_route = 0;
		_routeNote = "LIFT FAILED: no route held the body up (" + _routeLog + "); flight off for this battle";
		Log(_routeNote);
		Hud("Jetpack: lift failed on this game version (see sw_jetpack.log).");
	}

	private void Rescue(Jet j, string why)
	{
		_rescues++;
		Vec3 vec = (j.HasValid ? j.LastValid : j.A.Position);
		Floor(vec.AsVec2, vec.z + 2f, out var z);
		j.P = new Vec3(vec.x, vec.y, z);
		Log("RESCUE " + j.Name + ": " + why + " - set down at " + V(j.P));
		try
		{
			j.A.TeleportToPosition(j.P);
		}
		catch (Exception)
		{
		}
		Land(j, z, "rescue");
	}

	private bool Autopilot(bool real, Agent main)
	{
		_apActive = false;
		_apInput = Vec2.Zero;
		if (!_allowed || _route == 0)
		{
			return real;
		}
		if (_selfTest && !_selfDone)
		{
			return real;
		}
		if (_apStart < 0f)
		{
			_apStart = _time + 3f;
			string text = _autopilot.ToString();
			string text2;
			if (_autopilot == 4)
			{
				text2 = " - v3 SELF-CHECK programme: leap, climb, hold ~5 m with W (AIRPROBE runs there), glide down; 2nd leap at 15 s strafing right, dash at 17.6 s";
			}
			else if (_autopilot == 3)
			{
				text2 = " - BATTLEFRONT programme: double-tap leap forward (hold 1.85 s), glide, air dash at 2.4 s; 2nd leap at 12 s strafing right, dash at 14 s";
			}
			else
			{
				text2 = ((_autopilot == 2) ? " - double-tap path (synthetic Jump key taps, the 1st one a real stock jump)" : " - key path");
			}
			Log("AUTOPILOT " + text + " (player_autopilot): player flight programme starts in 3 s, 2 cycles of 30 s" + text2);
		}
		float num = _time - _apStart;
		if (num < 0f || num >= 60f)
		{
			if (num >= 60f && !_apDone)
			{
				_apDone = true;
				Log("AUTOPILOT finished");
			}
			return real;
		}
		float num2 = num % 30f;
		_apActive = true;
		if ((num2 >= 3f && num2 < 6f) || (num2 >= 18f && num2 < 21f))
		{
			_apInput = new Vec2(0f, 1f);
		}
		bool flag2;
		int num4;
		int num5;
		if (_autopilot == 4)
		{
			_apInput = Vec2.Zero;
			float num3 = ((main != null && main.IsActive()) ? HeightNow(main) : 0f);
			if (num2 >= 1.6f && num2 < 6.5f)
			{
				_apInput = new Vec2(0f, 1f);
			}
			if (num2 >= 15.15f && num2 < 19f)
			{
				_apInput = new Vec2(0.8f, 0.6f);
			}
			bool flag = (num2 >= 0.15f && num2 < 1.55f) || (num2 >= 1.55f && num2 < 6.5f && num3 < 5.3f);
			flag2 = ((num2 < 0.08f) | flag) || (num2 >= 15f && num2 < 15.08f) || (num2 >= 15.15f && num2 < 16.35f) || (num2 >= 17.6f && num2 < 17.68f) || (num2 >= 17.76f && num2 < 17.84f);
			if (flag2)
			{
				num4 = ((!_apPrevDown) ? 1 : 0);
				if (num4 != 0)
				{
					num5 = ((num2 < 0.1f || (num2 >= 15f && num2 < 15.1f)) ? 1 : 0);
					goto IL_0262;
				}
			}
			else
			{
				num4 = 0;
			}
			num5 = 0;
			goto IL_0262;
		}
		bool flag3;
		int num6;
		int num7;
		if (_autopilot == 3)
		{
			_apInput = Vec2.Zero;
			if (num2 >= 0.15f && num2 < 6f)
			{
				_apInput = new Vec2(0f, 1f);
			}
			if (num2 >= 12.15f && num2 < 16f)
			{
				_apInput = new Vec2(1f, 0f);
			}
			flag3 = num2 < 0.08f || (num2 >= 0.15f && num2 < 2f) || (num2 >= 2.4f && num2 < 2.48f) || (num2 >= 2.56f && num2 < 2.64f) || (num2 >= 12f && num2 < 12.08f) || (num2 >= 12.15f && num2 < 13.2f) || (num2 >= 14f && num2 < 14.08f) || (num2 >= 14.16f && num2 < 14.24f);
			if (flag3)
			{
				num6 = ((!_apPrevDown) ? 1 : 0);
				if (num6 != 0)
				{
					num7 = ((num2 < 0.1f || (num2 >= 12f && num2 < 12.1f)) ? 1 : 0);
					goto IL_03ab;
				}
			}
			else
			{
				num6 = 0;
			}
			num7 = 0;
			goto IL_03ab;
		}
		bool flag4;
		int num8;
		int num9;
		if (_autopilot == 2)
		{
			flag4 = num2 < 0.08f || (num2 >= 0.15f && num2 < 6f) || (num2 >= 15f && num2 < 15.08f) || (num2 >= 15.15f && num2 < 27f);
			if (flag4)
			{
				num8 = ((!_apPrevDown) ? 1 : 0);
				if (num8 != 0)
				{
					num9 = ((num2 < 0.1f || (num2 >= 15f && num2 < 15.1f)) ? 1 : 0);
					goto IL_045f;
				}
			}
			else
			{
				num8 = 0;
			}
			num9 = 0;
			goto IL_045f;
		}
		return (num2 < 6f || (num2 >= 15f && num2 < 27f)) | real;
		IL_0262:
		bool flag5 = (byte)num5 != 0;
		_apPrevDown = flag2;
		_dbl = true;
		if (num4 != 0)
		{
			_jumpPressed = true;
		}
		if (flag2)
		{
			_jumpDown = true;
		}
		if (flag5 && main != null)
		{
			StockJump(main);
		}
		return real;
		IL_03ab:
		bool flag6 = (byte)num7 != 0;
		_apPrevDown = flag3;
		_dbl = true;
		if (num6 != 0)
		{
			_jumpPressed = true;
		}
		if (flag3)
		{
			_jumpDown = true;
		}
		if (flag6 && main != null)
		{
			StockJump(main);
		}
		return real;
		IL_045f:
		bool flag7 = (byte)num9 != 0;
		_apPrevDown = flag4;
		_dbl = true;
		if (num8 != 0)
		{
			_jumpPressed = true;
		}
		if (flag4)
		{
			_jumpDown = true;
		}
		if (flag7 && main != null)
		{
			StockJump(main);
		}
		return real;
	}

	private Vec2 PlayerInput(Agent a)
	{
		if (_apActive)
		{
			return _apInput;
		}
		Vec2 vec = Vec2.Zero;
		try
		{
			vec = a.MovementInputVector;
		}
		catch (Exception)
		{
		}
		if (vec.LengthSquared > 0.01f)
		{
			_inputSrcVec++;
			if (_inputLogs < 3)
			{
				_inputLogs++;
				Agent.MovementControlFlag movementControlFlag = Agent.MovementControlFlag.None;
				try
				{
					movementControlFlag = a.MovementFlags;
				}
				catch (Exception)
				{
				}
				Log("player input sample: MovementInputVector (" + F2(vec.x) + ", " + F2(vec.y) + "), MovementFlags " + movementControlFlag.ToString() + " (check: D/right should give x > 0; else set strafe_sign = -1)");
			}
			return new Vec2(vec.x * _strafeSign, vec.y);
		}
		Agent.MovementControlFlag movementControlFlag2 = Agent.MovementControlFlag.None;
		try
		{
			movementControlFlag2 = a.MovementFlags;
		}
		catch (Exception)
		{
		}
		float num = 0f;
		float num2 = 0f;
		if ((movementControlFlag2 & Agent.MovementControlFlag.Forward) != 0)
		{
			num2++;
		}
		if ((movementControlFlag2 & Agent.MovementControlFlag.Backward) != 0)
		{
			num2--;
		}
		if ((movementControlFlag2 & Agent.MovementControlFlag.StrafeRight) != 0)
		{
			num++;
		}
		if ((movementControlFlag2 & Agent.MovementControlFlag.StrafeLeft) != 0)
		{
			num--;
		}
		if (num != 0f || num2 != 0f)
		{
			_inputSrcFlags++;
			return new Vec2(num, num2);
		}
		try
		{
			if (Input.IsKeyDown(InputKey.W))
			{
				num2++;
			}
			if (Input.IsKeyDown(InputKey.S))
			{
				num2--;
			}
			if (Input.IsKeyDown(InputKey.D))
			{
				num++;
			}
			if (Input.IsKeyDown(InputKey.A))
			{
				num--;
			}
		}
		catch (Exception)
		{
		}
		if (num != 0f || num2 != 0f)
		{
			_inputSrcKeys++;
		}
		return new Vec2(num, num2);
	}

	private void Effects(Jet j, float dt, Vec3 cam, ref int fxThisFrame)
	{
		Vec3 position = j.A.Position;
		float length = (position - cam).Length;
		bool flag = j.Thrust || j.DashT > 0f || (_fxWhenGliding && j.Fuel > 0f);
		FlameTick(j, flag, length);
		if (_exMode == "attached")
		{
			ExhaustTick(j, length, flag);
		}
		else if (_particles.Count > 0 && (j.Thrust || _fxWhenGliding) && _time >= j.NextFx && fxThisFrame < _fxMaxPerFrame && length <= _fxRange)
		{
			j.NextFx = _time + (j.Thrust ? _fxInterval : (_fxInterval * 2.5f));
			MatrixFrame frame = PackFrameJ(j);
			for (int i = 0; i < _particles.Count && (j.Thrust || i == 0); i++)
			{
				try
				{
					Mission.Scene.CreateBurstParticle(_particles[i], frame);
					fxThisFrame++;
				}
				catch (Exception)
				{
				}
			}
		}
		if (_sLoop < 0)
		{
			return;
		}
		int num = ((!j.Thrust && j.DashT <= 0f && _sGlide >= 0) ? _sGlide : _sLoop);
		if (j.Loop != null && j.LoopSoundId != num)
		{
			StopLoop(j);
		}
		if (!flag)
		{
			StopLoop(j);
			return;
		}
		if (j.Loop == null && _loopsNow < _maxLoops && length <= 90f)
		{
			try
			{
				j.Loop = SoundEvent.CreateEvent(num, Mission.Scene);
				if (j.Loop != null)
				{
					j.LoopSoundId = num;
					j.Loop.SetPosition(position);
					j.Loop.Play();
					_nLoop++;
				}
			}
			catch (Exception)
			{
				j.Loop = null;
			}
		}
		else if (j.Loop != null)
		{
			if (length > 110f)
			{
				StopLoop(j);
			}
			else
			{
				try
				{
					if (!j.Loop.IsPlaying())
					{
						j.Loop.Stop();
						j.Loop = SoundEvent.CreateEvent(num, Mission.Scene);
						if (j.Loop != null)
						{
							j.LoopSoundId = num;
							j.Loop.SetPosition(position);
							j.Loop.Play();
						}
					}
					if (j.Loop != null)
					{
						j.Loop.SetPosition(position);
					}
				}
				catch (Exception)
				{
					j.Loop = null;
				}
			}
		}
		if (j.Loop != null)
		{
			_loopsNow++;
		}
	}

	private void ExhaustTick(Jet j, float camD, bool burning)
	{
		if (!burning || _exIds.Count <= 0 || !(camD <= _fxRange))
		{
			ExhaustOff(j, release: false);
			return;
		}
		if (j.Ex == null)
		{
			if (_exFree.Count > 0)
			{
				j.Ex = _exFree[_exFree.Count - 1];
				_exFree.RemoveAt(_exFree.Count - 1);
			}
			else
			{
				if (_exAll >= _exMax)
				{
					_exDenied++;
					return;
				}
				j.Ex = MakeExhaust(j.A);
				if (j.Ex == null)
				{
					return;
				}
			}
		}
		MatrixFrame frame = PackFrameJ(j);
		if (_exScale > 0f && Math.Abs(_exScale - 1f) > 0.01f)
		{
			frame.rotation.ApplyScaleLocal(_exScale);
		}
		bool flag = !j.Ex.On;
		try
		{
			j.Ex.E.SetGlobalFrame(in frame, flag);
		}
		catch (Exception)
		{
		}
		float num;
		if (j.DashT > 0f)
		{
			num = _exDash;
		}
		else
		{
			num = (j.Thrust ? _exThrust : _exGlide);
		}
		if (flag)
		{
			for (int i = 0; i < j.Ex.Ps.Count; i++)
			{
				try
				{
					j.Ex.Ps[i].SetEnable(enable: true);
				}
				catch (Exception)
				{
				}
			}
			j.Ex.On = true;
			j.Ex.Rate = -1f;
		}
		if (!(Math.Abs(num - j.Ex.Rate) > 0.01f))
		{
			return;
		}
		for (int k = 0; k < j.Ex.Ps.Count; k++)
		{
			try
			{
				j.Ex.Ps[k].SetRuntimeEmissionRateMultiplier(num);
			}
			catch (Exception)
			{
			}
		}
		j.Ex.Rate = num;
	}

	private Exhaust MakeExhaust(Agent a)
	{
		Exhaust exhaust = new Exhaust();
		try
		{
			exhaust.E = GameEntity.CreateEmpty(Mission.Scene, isModifiableFromEditor: false, createPhysics: false, callScriptCallbacks: false);
			MatrixFrame frame = PackFrame(a);
			exhaust.E.SetGlobalFrame(in frame);
			for (int i = -1; i <= 1; i += 2)
			{
				MatrixFrame boneLocalFrame = MatrixFrame.Identity;
				boneLocalFrame.origin.x = (float)i * 0.142f;
				for (int j = 0; j < _exIds.Count; j++)
				{
					ParticleSystem particleSystem = null;
					try
					{
						particleSystem = ParticleSystem.CreateParticleSystemAttachedToEntity(_exIds[j], exhaust.E, ref boneLocalFrame);
					}
					catch (Exception)
					{
						particleSystem = null;
					}
					if ((object)particleSystem != null)
					{
						exhaust.Ps.Add(particleSystem);
						try
						{
							particleSystem.SetEnable(enable: false);
						}
						catch (Exception)
						{
						}
					}
				}
			}
		}
		catch (Exception ex3)
		{
			_exFailed++;
			if (_exFailed <= 3)
			{
				Log("WARN exhaust entity not made (" + ex3.GetType().Name + " " + ex3.Message + ")");
			}
			exhaust.Ps.Clear();
		}
		if (exhaust.Ps.Count == 0)
		{
			_exFailed++;
			try
			{
				if ((object)exhaust.E != null)
				{
					exhaust.E.Remove(0);
				}
			}
			catch (Exception)
			{
			}
			if (_exMade == 0 && _exFailed >= 3)
			{
				_exMode = "burst";
				Log("WARN exhaust: no particle system could be attached to an entity (3 tries) - exhaust_mode burst (fix1) for this battle");
			}
			return null;
		}
		_exAll++;
		_exMade++;
		if (_exMade == 1)
		{
			Log("exhaust: first emitter entity made, " + exhaust.Ps.Count + "/" + _exIds.Count + " systems attached (CreateParticleSystemAttachedToEntity)");
		}
		return exhaust;
	}

	private void ExhaustOff(Jet j, bool release)
	{
		if (j.Ex == null)
		{
			return;
		}
		if (j.Ex.On)
		{
			for (int i = 0; i < j.Ex.Ps.Count; i++)
			{
				try
				{
					j.Ex.Ps[i].SetEnable(enable: false);
				}
				catch (Exception)
				{
				}
			}
			j.Ex.On = false;
		}
		if (release)
		{
			_exFree.Add(j.Ex);
			j.Ex = null;
		}
	}

	private void RemoveExhausts()
	{
		List<Exhaust> list = new List<Exhaust>(_exFree);
		foreach (Jet value in _jets.Values)
		{
			if (value.Ex != null)
			{
				list.Add(value.Ex);
				value.Ex = null;
			}
		}
		_exFree.Clear();
		foreach (Exhaust item in list)
		{
			try
			{
				if ((object)item.E != null)
				{
					item.E.Remove(0);
				}
			}
			catch (Exception)
			{
			}
		}
		_exAll = 0;
	}

	private static void StopLoop(Jet j)
	{
		if (j.Loop != null)
		{
			try
			{
				j.Loop.Stop();
			}
			catch (Exception)
			{
			}
			j.Loop = null;
		}
	}

	private void FuelHud(Jet j)
	{
		int num = (int)Math.Ceiling(j.Fuel / _t.FuelMax * 4f - 0.001f);
		if (num < j.FuelStep && num > 0)
		{
			j.FuelStep = num;
			if (_hudState != 1)
			{
				Hud("Jetpack: " + Bar(j.Fuel));
			}
		}
		else if (num > j.FuelStep)
		{
			j.FuelStep = num;
		}
	}

	private string Bar(float fuel)
	{
		int num = (int)Math.Round(fuel / _t.FuelMax * 10f);
		if (num < 0)
		{
			num = 0;
		}
		if (num > 10)
		{
			num = 10;
		}
		return "fuel [" + new string('#', num) + new string('-', 10 - num) + "] " + Pct(fuel);
	}

	private string Pct(float fuel)
	{
		return ((int)Math.Round(fuel / _t.FuelMax * 100f)).ToString(CultureInfo.InvariantCulture) + "%";
	}

	private void Hud(string text)
	{
		if (!_hud)
		{
			return;
		}
		try
		{
			InformationManager.DisplayMessage(new InformationMessage(text, Color.FromUint(4294947655u)));
		}
		catch (Exception)
		{
		}
	}

	private void FuelBarTick(Jet pj)
	{
		if (!_fuelBar || _hudState < 0)
		{
			return;
		}
		try
		{
			if (_hudState == 0)
			{
				if (pj == null || !_gateDone)
				{
					return;
				}
				ScreenBase topScreen = ScreenManager.TopScreen;
				if (topScreen == null)
				{
					return;
				}
				_hudVM = new JetFuelVM();
				_hudLayer = new GauntletLayer("SWTC_JetFuel", 150);
				if (_hudLayer.LoadMovie("SWTC_JetFuel", _hudVM) == null)
				{
					_hudState = -1;
					_hudNote = "OFF: prefab SWTC_JetFuel not loaded (GUI/Prefabs/SWTC/SWTC_JetFuel.xml; restart the game after installing)";
					Log("fuel bar " + _hudNote + " - feed messages are used instead");
					_hudLayer = null;
					return;
				}
				topScreen.AddLayer(_hudLayer);
				_hudScreen = topScreen;
				_hudState = 1;
				_hudNote = "ON (layer on " + topScreen.GetType().Name + ")";
				Log("fuel bar " + _hudNote);
			}
			if (_hudState == 1 && _hudVM != null)
			{
				if (pj != null && _allowed && _route != 0)
				{
					BarTick(pj);
				}
				else
				{
					_hudVM.IsBarVisible = false;
				}
			}
		}
		catch (Exception ex)
		{
			_hudState = -1;
			_hudNote = "OFF: " + ex.GetType().Name + " " + ex.Message;
			Log("fuel bar " + _hudNote + " - feed messages are used instead");
			RemoveBar();
		}
	}

	private void BarTick(Jet pj)
	{
		JetFuelVM hudVM = _hudVM;
		float num = Math.Max(0.001f, Math.Min(0.1f, _lastDt));
		hudVM.ShowStyle1 = _barStyle == 1;
		hudVM.ShowStyle2 = _barStyle == 2;
		hudVM.ShowStyle3 = _barStyle == 3;
		hudVM.ShowIcon1 = _barIcon == 1;
		hudVM.ShowIcon2 = _barIcon == 2;
		hudVM.ShowIcon3 = _barIcon == 3;
		hudVM.ShowTicks = _barTicks;
		hudVM.FuelMax = _t.FuelMax;
		hudVM.Mark = Math.Min(_t.FuelMax, _t.MinTakeoff);
		if (_barShown < 0f)
		{
			_barShown = pj.Fuel;
		}
		_barShown = JetMath.Towards(_barShown, pj.Fuel, Math.Max(_t.FuelMax * 1.5f * num, Math.Abs(pj.Fuel - _barShown) * 10f * num));
		hudVM.Fuel = _barShown;
		float num2 = ((_t.FuelMax > 0f) ? (pj.Fuel / _t.FuelMax) : 0f);
		bool flag = pj.Fuel <= 0.01f;
		hudVM.IsLow = num2 < _barLow;
		hudVM.IsEmpty = flag;
		hudVM.IsThrusting = pj.Air && (pj.Thrust || pj.DashT > 0f);
		hudVM.SetSegments(_barShown / Math.Max(0.01f, _t.FuelMax));
		hudVM.PercentText = ((int)Math.Round(num2 * 100f)).ToString(CultureInfo.InvariantCulture) + "%";
		hudVM.PulseAlpha = ((flag || (hudVM.IsLow && pj.Air)) ? (0.35f + 0.65f * (0.5f + 0.5f * (float)Math.Sin(_time * (flag ? 9f : 5f)))) : 0f);
		if (num2 >= 0.999f && pj.FullAnnounced && _barFlash < 0f)
		{
			_barFlash = 1f;
		}
		if (num2 < 0.99f)
		{
			_barFlash = -1f;
		}
		if (_barFlash > 0f)
		{
			_barFlash = Math.Max(0f, _barFlash - num * 1.5f);
		}
		hudVM.FullFlash = Math.Max(0f, _barFlash);
		float num3 = 1f;
		if (_barFade)
		{
			if (num2 >= 0.999f && !pj.Air)
			{
				_barFullT += num;
			}
			else
			{
				_barFullT = 0f;
			}
			num3 = ((_barFullT <= _barFadeAfter) ? 1f : Math.Max(0f, 1f - (_barFullT - _barFadeAfter) * 2f));
		}
		hudVM.BarAlpha = num3;
		hudVM.IsBarVisible = num3 > 0.02f;
	}

	private void RemoveBar()
	{
		try
		{
			if (_hudScreen != null && _hudLayer != null)
			{
				_hudScreen.RemoveLayer(_hudLayer);
			}
		}
		catch (Exception)
		{
		}
		_hudLayer = null;
		_hudScreen = null;
		_hudVM = null;
	}

	private static bool TryAct(string name, out ActionIndexCache c)
	{
		c = ActionIndexCache.act_none;
		if (string.IsNullOrEmpty(name) || name.Trim() == "-")
		{
			return false;
		}
		try
		{
			c = ActionIndexCache.Create(name.Trim());
			return c.Index >= 0;
		}
		catch (Exception)
		{
			return false;
		}
	}

	private void PrepareAction()
	{
		_actAirOk = TryAct(_airAction, out _actAir);
		_actFastOk = _actAirOk && TryAct(_airActionFast, out _actFast);
		_actLandOk = TryAct(_landAction, out _actLand);
		if (!_actAirOk && _airAction != "-")
		{
			_actNote = "air_action '" + _airAction + "' not found";
		}
		else if (_airActionFast != "-" && _airActionFast.Length > 0 && !_actFastOk && _actAirOk)
		{
			_actNote = "air_action_fast '" + _airActionFast + "' not found (air_action used at every speed)";
		}
		if (_landAction != "-" && _landAction.Length > 0 && !_actLandOk)
		{
			_actNote = _actNote + ((_actNote.Length > 0) ? "; " : "") + "land_action '" + _landAction + "' not found (act_none used)";
		}
	}

	private string PoseText()
	{
		if (!_actAirOk)
		{
			if (!(_airAction == "-"))
			{
				return "OFF (" + _actNote + ")";
			}
			return "off (engine's own)";
		}
		return _airAction + (_actFastOk ? (" / " + _airActionFast + " from " + F1(_actFastSpeed) + " m/s") : "") + " on channel " + _actChannel + ", landing " + (_actLandOk ? _landAction : "act_none") + ((_actNote.Length > 0) ? (" (" + _actNote + ")") : "");
	}

	private static string ActName(Agent a, int ch)
	{
		try
		{
			return a.GetCurrentAction(ch).GetName();
		}
		catch (Exception)
		{
			return "?";
		}
	}

    private static bool AirEnemy(Agent a, Agent target, float range)
    {
        return a != null && a.Team != null && target != null && target.IsActive() && !target.IsRunningAway
            && target.Team != null && a.Team.IsEnemyOf(target.Team)
            && (target.Position - a.Position).LengthSquared <= range*range;
    }

    private bool AirFireAllowed(Agent a)
    {
        return a != null && a.IsActive() && a.IsAIControlled && a.CombatActionsEnabled
            && !a.IsRunningAway && !a.IsRetreating() && a.MountAgent == null && !a.IsUsingGameObject
            && Mission.Mode == MissionMode.Battle
            && (a.AIStateFlags & Agent.AIStateFlag.Paused) == 0
            && a.GetFiringOrder() == (int)FiringOrder.RangedWeaponUsageOrderEnum.FireAtWill
            && (a.Formation == null || a.Formation.FiringOrder.OrderEnum != FiringOrder.RangedWeaponUsageOrderEnum.HoldYourFire)
            && (a.GetScriptedFlags() & Agent.AIScriptedFrameFlags.NoAttack) == 0;
    }

    private static bool AirGun(Agent a, EquipmentIndex i, bool requireAmmo = true)
    {
        try { if (a == null || i < EquipmentIndex.WeaponItemBeginSlot || i >= EquipmentIndex.NumAllWeaponSlots) return false;
        var w = a.Equipment[i];
        if (w.IsEmpty) return false;
        int u = w.GetRangedUsageIndex();
        if (u < 0) return false;
        var data = w.GetWeaponComponentDataForUsage(u);
        if (data == null) return false;
        var wc = data.WeaponClass;
        return (wc == WeaponClass.Crossbow || wc == WeaponClass.Bow || wc == WeaponClass.Pistol || wc == WeaponClass.Musket)
            && (!requireAmmo || a.Equipment.HasAmmo(i, out _, out _, out _)); 
        } catch (Exception) { return false; }
    }

    private bool AirSight(Vec3 eye, Agent target)
    {
        Vec3 d = target.Position + new Vec3(0f,0f,1.25f) - eye;
        float len = d.Length;
        if (len < 2f || len > _aiHoverRange) return false;
        try
        {
            _raysWin++;
            return !Mission.Scene.RayCastForClosestEntityOrTerrain(eye, eye + d*((len-.6f)/len),
                out float collisionDistance, out WeakGameEntity hit, .06f, BodyFlags.CommonCollisionExcludeFlags);
        }
        catch (Exception) { return false; }
    }

    private Agent FindAirTarget(Agent a, Vec3 eye, Agent preferred)
    {
        if (AirEnemy(a, preferred, _aiHoverRange) && AirSight(eye, preferred)) return preferred;
        Agent native = a.GetTargetAgent();
        if (native != preferred && AirEnemy(a, native, _aiHoverRange) && AirSight(eye,native)) return native;
        // Retest only four closest possible targets. This is called on a staggered timer,
        // not every frame, and never bypasses terrain/fortification line of sight.
        Agent[] best = new Agent[4];
        float[] distances = {float.MaxValue,float.MaxValue,float.MaxValue,float.MaxValue};
        foreach (Agent candidate in _enemyScratch)
        {
            if (candidate == preferred || candidate == native || !AirEnemy(a,candidate,_aiHoverRange)) continue;
            float d = (candidate.Position - eye).LengthSquared;
            for (int k=0;k<best.Length;k++)
            {
                if (d >= distances[k]) continue;
                for (int h=best.Length-1;h>k;h--) {best[h]=best[h-1];distances[h]=distances[h-1];}
                best[k]=candidate;distances[k]=d;break;
            }
        }
        foreach (Agent candidate in best)
            if (candidate != null && AirSight(eye,candidate)) return candidate;
        return null;
    }

    private sealed class AirWeaponInput : AgentComponent
    {
        private readonly JetpackBehavior _owner;
        private readonly Jet _jet;
        internal AirWeaponInput(JetpackBehavior owner, Jet jet) : base(jet.A) { _owner=owner;_jet=jet; }
        public override void OnAIInputSet(ref Agent.EventControlFlag eventFlag, ref Agent.MovementControlFlag movementFlag, ref Vec2 inputVector)
        {
            // Never touch locomotion, position, gravity, reload event flags or other agents.
            if (_owner._cleaned || _owner._f.Off || !_jet.Air || !_jet.AirAttackOwned || !Agent.IsAIControlled) return;
            movementFlag &= ~Agent.MovementControlFlag.AttackMask;
            if (_jet.AirTriggerHeld && _jet.AirTargetVisible) movementFlag |= Agent.MovementControlFlag.AttackDown;
        }
    }

    private static bool WeaponAction(Agent.ActionStage s)
    {
        return s == Agent.ActionStage.AttackReady || s == Agent.ActionStage.AttackQuickReady
            || s == Agent.ActionStage.AttackRelease || s == Agent.ActionStage.ReloadMidPhase
            || s == Agent.ActionStage.ReloadLastPhase;
    }

    private void ReleaseAirCombat(Jet j)
    {
        if (j.AirAttackOwned || j.AirLookOwned)
        {
            try
            {
                if (j.AirAttackOwned && j.A != null) j.A.MovementFlags &= ~Agent.MovementControlFlag.AttackMask;
                if (j.AirLookOwned && j.A != null && j.A.GetLookAgent() == j.AirLook) j.A.ResetLookAgent();
            }
            catch (Exception) {}
        }
        j.AirAttackOwned = j.AirTriggerHeld = j.AirTargetVisible = j.AirLookOwned = false;
        j.AirLook = null;
    }

    private void AirCombat(Jet j,float actualHeight)
    {
        Agent a = j.A;
        try
        {
            if (!j.Air || j.Player || j.Test || j.ForceDown || j.Plan == 3 || actualHeight < 1.0f
                || (j.Plan != 2 && !(j.Plan == 1 && j.HopHovered && j.HopHoverLeft > 0f))
                || !AirFireAllowed(a))
            { ReleaseAirCombat(j); return; }
            if (_time >= j.NextAirTarget || !AirEnemy(a,j.AirCombatTarget,_aiHoverRange))
            {
                if (_time < j.NextAirTarget) { ReleaseAirCombat(j); return; }
                j.NextAirTarget = _time + .35f + .15f * MBRandom.RandomFloat;
                j.AirCombatTarget = FindAirTarget(a,a.GetEyeGlobalPosition(),j.AirCombatTarget);
                j.AirTargetVisible = j.AirCombatTarget != null;
            }
            if (!j.AirTargetVisible || !AirEnemy(a,j.AirCombatTarget,_aiHoverRange))
            { ReleaseAirCombat(j); return; }
            if (!AirGun(a,a.GetPrimaryWieldedItemIndex()))
            {
                ReleaseAirCombat(j);
                if (_time >= j.NextAirWeapon)
                {
                    j.NextAirWeapon = _time + .8f;
                    for (var i=EquipmentIndex.WeaponItemBeginSlot;i<EquipmentIndex.NumAllWeaponSlots;i++)
                    {
                        if (!AirGun(a,i)) continue;
                        a.TryToWieldWeaponInSlot(i,Agent.WeaponWieldActionType.Instant,false);
                        break;
                    }
                }
                return;
            }
            if (!j.AirInputAttached)
            {
                a.AddComponent(new AirWeaponInput(this,j));
                j.AirInputAttached=true;
                a.SetHasOnAiInputSetCallback(true);
            }
            Agent target=j.AirCombatTarget;
            if (a.GetTargetAgent()!=target) a.SetTargetAgent(target);
            Vec3 direction=target.Position+new Vec3(0f,0f,1.25f)-a.GetEyeGlobalPosition();
            float len=direction.Length;
            if (len<2f||len>_aiHoverRange){ReleaseAirCombat(j);return;}
            if (a.GetLookAgent()!=target)
            {
                a.SetLookAgent(target);j.AirLook=target;j.AirLookOwned=true;
            }
            a.LookDirection=direction/len;

            int channel=1;
            var stage=a.GetCurrentActionStage(channel);
            if (!WeaponAction(stage))
            {
                var lower=a.GetCurrentActionStage(0);
                if (WeaponAction(lower)){channel=0;stage=lower;}
            }
            // Native AI might already be firing correctly; let it continue if it just fired
            // without our trigger. When silent, service a normal aim/hold/release cycle.
            if (!j.AirAttackOwned && _time-j.LastAirShotAt < .75f) return;
            j.AirAttackOwned=true;
            if (stage==Agent.ActionStage.ReloadMidPhase || stage==Agent.ActionStage.ReloadLastPhase || stage==Agent.ActionStage.AttackRelease)
            { j.AirTriggerHeld=false;j.NextAirTrigger=_time+.15f; }
            else if (j.AirTriggerHeld)
            {
                bool ready=stage==Agent.ActionStage.AttackReady || stage==Agent.ActionStage.AttackQuickReady;
                float held=_time-j.AirTriggerStart;
                if ((ready && held>=.22f && a.GetCurrentActionProgress(channel)>=.78f) || held>=1.35f)
                {j.AirTriggerHeld=false;j.NextAirTrigger=_time+.22f;}
            }
            else if (_time>=j.NextAirTrigger)
            { j.AirTriggerHeld=true;j.AirTriggerStart=_time;a.ResetAiWaitBeforeShootFactor(); }
            // The component delivers these same attack bits at native input time;
            // release is essential for a real engine missile and real reload.
            a.MovementFlags = (a.MovementFlags & ~Agent.MovementControlFlag.AttackMask)
                | (j.AirTriggerHeld ? Agent.MovementControlFlag.AttackDown : Agent.MovementControlFlag.None);
        }
        catch (Exception) { ReleaseAirCombat(j); j.NextAirTarget=_time+.5f; }
    }

	private void Pose(Jet j, float hSpeed)
    {
        Agent a = j.A;
        // Leave native weapon actions on their own channel. Aim on 1 can layer over hover on 0.
        if (j.Air && AirGun(a,a.GetPrimaryWieldedItemIndex(),false))
        {
            if (WeaponAction(a.GetCurrentActionStage(_actChannel)))
            {
                j.ActionOn = false;
                return;
            }
        }
        if (_animKit && _kOk)
		{
			if (j.Kind < 0 || j.Frames % 30 == 0)
			{
				int num = WeaponKind(a);
				if (num != j.Kind)
				{
					switch (num)
					{
					case 1:
						_kKinds1++;
						break;
					case 2:
						_kKinds2++;
						break;
					default:
						_kKinds0++;
						break;
					}
				}
				j.Kind = num;
			}
			ActionIndexCache actionIndexCache;
			if (_kFallOk && !j.Thrust && j.DashT <= 0f && j.Vz < 0f - _fallSpeed)
			{
				actionIndexCache = _kFall;
			}
			else if (j.Kind == 1)
			{
				actionIndexCache = _kHovP;
			}
			else
			{
				actionIndexCache = ((j.Kind == 2) ? _kHovS : _kHovR);
			}
			int num2 = -2;
			try
			{
				num2 = a.GetCurrentAction(_actChannel).Index;
			}
			catch (Exception)
			{
			}
			if (num2 != actionIndexCache.Index)
			{
				if (j.ActionOn)
				{
					j.PoseLost++;
					_poseLost++;
					_kLost++;
				}
				try
				{
					a.SetActionChannel(_actChannel, in actionIndexCache, ignorePriority: true, (AnimFlags)0uL);
					j.ActionOn = true;
					j.PoseSets++;
					_poseSets++;
					_kSets++;
					j.PoseWant = "kit";
				}
				catch (Exception ex2)
				{
					Log("WARN kit pose not set (" + ex2.GetType().Name + " " + ex2.Message + "): stock pose for this battle");
					_kOk = false;
				}
			}
		}
		else
		{
			if (!_actAirOk)
			{
				return;
			}
			bool flag = _actFastOk && hSpeed >= _actFastSpeed;
			ActionIndexCache actionIndexCache2 = (flag ? _actFast : _actAir);
			int num3 = -2;
			try
			{
				num3 = a.GetCurrentAction(_actChannel).Index;
			}
			catch (Exception)
			{
			}
			if (num3 != actionIndexCache2.Index)
			{
				if (j.ActionOn)
				{
					j.PoseLost++;
					_poseLost++;
				}
				try
				{
					a.SetActionChannel(_actChannel, in actionIndexCache2, ignorePriority: true, (AnimFlags)0uL);
					j.ActionOn = true;
					j.PoseSets++;
					_poseSets++;
					j.PoseWant = (flag ? _airActionFast : _airAction);
				}
				catch (Exception ex4)
				{
					Log("WARN flight pose not set (" + ex4.GetType().Name + " " + ex4.Message + "): pose off for this battle");
					_actAirOk = false;
				}
			}
		}
	}

	private void PoseOff(Jet j)
	{
		if (!j.ActionOn)
		{
			return;
		}
		j.ActionOn = false;
		try
		{
			ActionIndexCache actionIndexCache = (_actLandOk ? _actLand : ActionIndexCache.act_none);
			if (_animKit && _kLandOk && j.Air)
			{
				actionIndexCache = (j.LandHard ? _kLandH : _kLandS);
				_kLandSets++;
			}
			j.A.SetActionChannel(_actChannel, in actionIndexCache, ignorePriority: true, (AnimFlags)0uL);
		}
		catch (Exception)
		{
		}
	}

	private static bool TryPatch()
	{
		if (_patchTried)
		{
			return _patched;
		}
		_patchTried = true;
		try
		{
			MethodInfo method = typeof(Mission).GetMethod("FallDamageCallback", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			if (method == null)
			{
				_patchNote = "Mission.FallDamageCallback not found";
				return false;
			}
			bool flag = false;
			ParameterInfo[] parameters = method.GetParameters();
			foreach (ParameterInfo parameterInfo in parameters)
			{
				if (parameterInfo.Name == "victim" && parameterInfo.ParameterType == typeof(Agent))
				{
					flag = true;
				}
			}
			if (!flag)
			{
				_patchNote = "Mission.FallDamageCallback has no 'victim' parameter on this version";
				return false;
			}
			Assembly assembly = null;
			Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
			for (int j = 0; j < assemblies.Length; j++)
			{
				string text = null;
				try
				{
					text = assemblies[j].GetName().Name;
				}
				catch (Exception)
				{
				}
				if (text == "0Harmony")
				{
					assembly = assemblies[j];
					break;
				}
			}
			if (assembly == null)
			{
				_patchNote = "0Harmony is not loaded (Bannerlord.Harmony not in the mod list?)";
				return false;
			}
			Type type = assembly.GetType("HarmonyLib.Harmony");
			Type type2 = assembly.GetType("HarmonyLib.HarmonyMethod");
			if (type == null || type2 == null)
			{
				_patchNote = "HarmonyLib types not found";
				return false;
			}
			MethodInfo method2 = typeof(JetpackBehavior).GetMethod("FallPrefix", BindingFlags.Static | BindingFlags.Public);
			ConstructorInfo constructor = type2.GetConstructor(new Type[1] { typeof(MethodInfo) });
			MethodInfo methodInfo = null;
			MethodInfo[] methods = type.GetMethods(BindingFlags.Instance | BindingFlags.Public);
			foreach (MethodInfo methodInfo2 in methods)
			{
				if (!(methodInfo2.Name != "Patch"))
				{
					ParameterInfo[] parameters2 = methodInfo2.GetParameters();
					if (parameters2.Length >= 2 && parameters2[0].ParameterType == typeof(MethodBase) && parameters2[1].ParameterType == type2)
					{
						methodInfo = methodInfo2;
						break;
					}
				}
			}
			if (method2 == null || constructor == null || methodInfo == null)
			{
				_patchNote = "Harmony.Patch / HarmonyMethod(MethodInfo) not found";
				return false;
			}
			object obj = Activator.CreateInstance(type, "swtc.sound.jetpack");
			object obj2 = constructor.Invoke(new object[1] { method2 });
			object[] array = new object[methodInfo.GetParameters().Length];
			array[0] = method;
			array[1] = obj2;
			methodInfo.Invoke(obj, array);
			_patched = true;
			_patchNote = "prefix on Mission.FallDamageCallback applied (0Harmony " + assembly.GetName().Version?.ToString() + ")";
		}
		catch (Exception ex2)
		{
			Exception ex3 = ((ex2.InnerException != null) ? ex2.InnerException : ex2);
			_patchNote = "patch failed: " + ex3.GetType().Name + " " + ex3.Message;
		}
		return _patched;
	}

	public static bool FallPrefix(Agent victim)
	{
		JetpackBehavior active = _active;
		if (active == null || active._f.Off || active._cleaned || victim == null)
		{
			return true;
		}
		try
		{
			if (!active._jets.TryGetValue(victim.Index, out var value) || value.A != victim)
			{
				return true;
			}
			if (!value.Air && !(active._time - value.LandedAt <= active._guardSeconds))
			{
				return true;
			}
			active._fallSeen++;
			if (active._fallGuard != "block")
			{
				active.Log("fall damage call for " + value.Name + " (" + (value.Air ? "in the air" : "just landed") + ") - observed, not blocked");
				return true;
			}
			active._fallBlocked++;
			if (active._fallBlocked <= 20)
			{
				active.Log("fall damage BLOCKED for " + value.Name + " (" + (value.Air ? "in the air" : (F1(active._time - value.LandedAt) + " s after landing")) + ")");
			}
			return false;
		}
		catch (Exception)
		{
			return true;
		}
	}

	public override void OnAgentShootMissile(Agent shooterAgent, EquipmentIndex weaponIndex, Vec3 position, Vec3 velocity, Mat3 orientation, bool hasRigidBody, int forcedMissileIndex)
	{
		if (_f.Off || shooterAgent == null)
		{
			return;
		}
		try
		{
			if (!_jets.TryGetValue(shooterAgent.Index, out var value) || !value.Air)
			{
				return;
			}
			float v = HeightNow(shooterAgent);
            if (v < 1f) return;
            value.AirShots++;
            value.LastAirShotAt = _time;
			if (value.Player)
			{
				_airShotsP++;
				if (_airShotsP == 1)
				{
					Log("first shot IN THE AIR by the PLAYER " + value.Name + " at " + F2(v) + " m measured above the ground - the engine allows firing while airborne");
				}
			}
			else
			{
				_airShotsAI++;
				if (_airShotsAI == 1)
				{
					Log("first shot IN THE AIR by an AI jet trooper " + value.Name + " at " + F2(v) + " m measured");
				}
			}
		}
		catch (Exception e)
		{
			_f.Fail("OnAgentShootMissile", e);
		}
	}

	public override void OnEarlyAgentRemoved(Agent affectedAgent, Agent affectorAgent, AgentState agentState, KillingBlow blow)
	{
		if (_f.Off || affectedAgent == null)
		{
			return;
		}
		try
		{
			if (!_jets.TryGetValue(affectedAgent.Index, out var value))
			{
				return;
			}
			ReleaseAirCombat(value);
            value.AirCombatTarget = null;
            if (value.Air)
            {
                _diedAir++;
				Log("DOWN IN THE AIR " + value.Name + " (" + agentState.ToString() + ") at " + F2(HeightNow(affectedAgent)) + " m measured - released to the engine (ragdoll falls)");
				MoveEnd(value);
				try
				{
					if (value.Route == 2)
					{
						affectedAgent.ClearTargetZ();
					}
				}
				catch (Exception)
				{
				}
				try
				{
					affectedAgent.SetExcludedFromGravity(exclude: false, applyAverageGlobalVelocity: false);
				}
				catch (Exception)
				{
				}
				value.Air = false;
				value.ActionOn = false;
				if (_probeJet == affectedAgent.Index)
				{
					_probeJet = -1;
					_probe.Reset();
				}
			}
			StopLoop(value);
			ExhaustOff(value, release: true);
			_jets.Remove(affectedAgent.Index);
		}
		catch (Exception e)
		{
			_f.Fail("OnEarlyAgentRemoved", e);
		}
	}

	public override void OnEndMissionInternal()
	{
		base.OnEndMissionInternal();
		Cleanup("mission end");
	}

	public override void OnRemoveBehavior()
	{
		base.OnRemoveBehavior();
		Cleanup("behaviour removed");
	}

	private void Cleanup(string why)
	{
		if (_cleaned)
		{
			return;
		}
		int num = 0;
		foreach (Jet value in _jets.Values)
		{
			if (value.Air)
			{
				num++;
			}
		}
		ReleaseAll(why);
		RemoveExhausts();
		foreach (Jet value2 in _jets.Values)
		{
			FlamesOff(value2, remove: true);
		}
		RemoveBar();
		if (_debug)
		{
			Summary(final: true);
		}
		if (_debug)
		{
			PerfLine(final: true);
		}
		Log("battle end (" + why + "): airborne at end " + num + ((num > 0) ? " (set down / released now)" : "") + ", stuck rescues " + _rescues + ", forced down " + _forcedDown + " | routes: " + ((_routeLog.Length > 0) ? _routeLog : "none measured") + " | speed raise: " + _raiseNote + " | air probe: " + _aqNote + " | air move: " + ((_moveLog.Length > 0) ? _moveLog : (MoveName(_move) + (_moveDecided ? " (set)" : " (not measured)"))) + " | fuel bar " + _hudNote);
		_cleaned = true;
		if (_active == this)
		{
			_active = null;
		}
		SwtcLog.FlushNow();
	}

	private void ReleaseAll(string why)
    {
        foreach (Jet value in _jets.Values)
        {
            ReleaseAirCombat(value);
            value.AirCombatTarget=null;
			if (!value.Air)
			{
				StopLoop(value);
				continue;
			}
			try
			{
				if (value.A != null && value.A.IsActive())
				{
					Vec3 position = value.A.Position;
					Floor(position.AsVec2, position.z + 1f, out var z);
					value.P = new Vec3(position.x, position.y, z);
					Land(value, z, why);
				}
			}
			catch (Exception)
			{
			}
			value.Air = false;
			StopLoop(value);
		}
	}

	private void Summary(bool final)
	{
		int num = _takeoffP + _takeoffAI + _landings + _fuelEmpty + _recharged + _rescues + _diedAir + _routeSwitches;
		if (!final && num == _lastEvents)
		{
			return;
		}
		_lastEvents = num;
		int num2 = 0;
		foreach (Jet value in _jets.Values)
		{
			if (value.Air)
			{
				num2++;
			}
		}
		Log((final ? "FINAL " : "") + "summary t=" + F1(_time) + " s: " + _gateNote + " | route " + ((_route == 0) ? "NONE" : RouteName(_route)) + (_routeDecided ? (" (" + _routeNote + ")") : ((_route == 0) ? (" (" + _routeNote + ")") : " (not yet proven)")) + " | take-offs player " + _takeoffP + " (double jump " + _dblTakeoffs + ", stock jumps suppressed " + _jumpSuppressed + "), AI " + _takeoffAI + " (hops " + _hops + ", hovers " + _hovers + ", hops rejected " + _hopRejected + ") | landings " + _landings + " (with damage " + _landDamage + "), fall damage calls blocked " + _fallBlocked + " / seen " + _fallSeen + " | MEASURED max height " + F2(_maxActualAll) + " m (intended max " + F2(_maxHeightAll) + " m) | fuel empty " + _fuelEmpty + ", recharged " + _recharged + " | shots in the air player " + _airShotsP + ", AI " + _airShotsAI + " | died in the air " + _diedAir + " | rescues " + _rescues + ", forced down " + _forcedDown + " | stopped by wall " + _blockedWall + ", boundary " + _blockedBoundary + ", ceiling " + _blockedUp + " frames | airborne now " + num2 + " of " + _jets.Count + " jetpack agents (mounted " + _mountedNow + ") | player input vector/flags/keys " + _inputSrcVec + "/" + _inputSrcFlags + "/" + _inputSrcKeys + " | v2: style " + _style + ", air move " + MoveName(_move) + (_moveDecided ? "" : " (not yet measured)") + ", MEASURED top horizontal speed " + F1(_hSpdMaxAll) + " m/s, dashes " + _dashes + ", pose set " + _poseSets + "x / taken back by the engine " + _poseLost + "x, x/y resyncs " + _resyncs + ", x/y route frames: target " + _targetCount + ", teleport_n " + _tpCount + ", AI scripted " + _scriptCount + ", raised speed re-applied " + _speedReapplied + ", exhaust emitters made " + _exMade + " (live " + _exAll + ", denied by cap " + _exDenied + ", failed " + _exFailed + "), lean frames " + _leanSets + ((_leanChecks > 0) ? (" (tilt still there next frame " + _leanHeld + "/" + _leanChecks + ")") : "") + " | v3: ignitions " + _ignitions + " (aborted " + _nIgnAbort + "), pre-raise on the ground raised " + _nPreGround + " / not " + _nPreGroundNo + ", AIR RAISE held " + _nPreHeld + " / lost " + _nPreLost + ", air probe " + (_aqDone ? _aqNote : ((_aqJet >= 0) ? "running" : "not run yet")) + ((_airFixMode > 0) ? (", air fix " + AirFixName(_airFixMode)) : "") + " | anim " + ((_animKit && _kOk) ? ("kit: hover set " + _kSets + "x / taken back " + _kLost + "x, take-off " + _kTakeSets + "x, landing " + _kLandSets + "x, weapon kinds rifle/pistol/saber " + _kKinds0 + "/" + _kKinds1 + "/" + _kKinds2) : "stock") + " | sounds played: ignite " + _nIgnite + ", launch " + _nLaunch + ", loop starts " + _nLoop + ", cut-off " + _nCutoff + ", land " + _nLand + ", low fuel " + _nLow + ", emergency " + _nEmergency + ", fail " + _nFail + ", dash " + _nDash + " | flames " + ((_flMesh.Count == 0) ? "off" : ("pairs made " + _flMade + ", failed " + _flFail + ", visible flame frames " + _flFrames)));
	}

	private void PerfLine(bool final)
	{
		double num = 1000.0 / (double)Stopwatch.Frequency;
		long num2 = (final ? _perfTicksAll : _perfTicks);
		long num3 = (final ? _perfMaxAll : _perfMaxTicks);
		int num4 = (final ? _perfFramesAll : _perfFrames);
		if (num4 != 0)
		{
			Log((final ? "FINAL " : "") + "perf: jetpack tick avg " + F3((double)num2 * num / (double)num4) + " ms, max " + F3((double)num3 * num) + " ms over " + num4 + " frames | jetpack agents " + _jets.Count + " (defender " + _wearSide[0] + ", attacker " + _wearSide[1] + ", heroes " + _heroesNow + ", mounted " + _mountedNow + ") | AI air cap defender " + _capSide[0] + ", attacker " + _capSide[1] + " | window: AI airborne max " + _airMaxWin + ", AI decisions " + _thinksWin + " (deferred " + _deferredWin + "), ray tests " + _raysWin + ", floor queries " + _floorsWin + ", fixed ticks " + _fixedTicksWin);
			_perfTicks = 0L;
			_perfMaxTicks = 0L;
			_perfFrames = 0;
			_thinksWin = 0;
			_deferredWin = 0;
			_raysWin = 0;
			_floorsWin = 0;
			_airMaxWin = 0;
			_fixedTicksWin = 0;
		}
	}

	private static string V(Vec3 p)
	{
		return "(" + F1(p.x) + ", " + F1(p.y) + ", " + F1(p.z) + ")";
	}
}
