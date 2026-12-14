// SWDroideka - DroidekaBehavior: draws a droideka over an invisible human "proxy" soldier and gives it a shield, twin guns and a
// fold-and-roll mode. Bannerlord v1.5.7, C# 5, .NET Framework 4.7.2. No Harmony.
//
// HOW IT WORKS
//   * The soldier is an ordinary troop of race "dka_droideka" (ModuleData/skins.xml): every body mesh is the empty mesh sw_empty, the head
//     is covered, and it carries an invisible crossbow-class item (dka_guns) with invisible ammo (dka_charge). The engine does what it already
//     does for crossbowmen: AI, formation, targeting, aiming, firing, being hit, dying, casualty counts.
//   * This behaviour draws the droideka on top: 36 rigid parts (static meshes <mesh_prefix><part>, default sw_dk2_*) posed every frame
//     from the clip table ModuleData/dka_droideka_anim.txt (idle, walk, fold, roll, unfold, brace; per-part keyframes, no skeleton, no
//     animation import), plus the shield bubble mesh (sw_dk_shield).
//   * States: DEPLOYED (idle / walk, shield up) -> FOLDING -> ROLLING (ball) -> SPINDOWN -> UNFOLDING -> DEPLOYED, and DEAD.
//   * Fire: the engine's own shot (the charge) is caught in OnAgentShootMissile and sunk into the ground (Missile.SetVelocity); the code
//     then fires a burst of real bolts (dka_bolt) from the four barrels at the point the charge was aimed at (Mission.AddCustomMissile,
//     shooter = the droideka, so kill credit, friendly fire and morale stay stock). Only while deployed. A fallback fires the same burst
//     when the stock AI does not shoot although an enemy is in range (fix layer, see the settings file).
//   * Shield: a sphere of shield_radius. Every tick, enemy missiles whose item id matches shield_bolts and that are about to enter the
//     sphere are turned into the ground at its wall and drain the shield by (bolt damage x shield_drain). Melee, explosions and other
//     missiles are not stopped: they hit the hull (= the agent's health). Breaks at 0, comes back after a pause, recharges when left alone.
// Fail-soft: any exception in an entry point is logged and switches the feature off for the rest of the session (DkFeature.Fail); the
// drawn droidekas are hidden and the proxies keep fighting as invisible crossbowmen.
// Engine notes: every GameEntity null test is "(object)x != null" (a plain ==/!= on GameEntity makes the old .NET Framework csc load
// operator overloads that need System.ValueTuple and stall). Settings are read lazily on the first agent build / first tick, not in
// OnBehaviorInitialize (see README "Engine lessons").
using System;
using System.Collections.Generic;
using System.Globalization;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TaleWorlds.ObjectSystem;

namespace SWDroideka
{
    // ------------------------------------------------------------------ the behaviour
    public class DroidekaBehavior : MissionBehavior
    {
        private enum St { Deployed, Folding, Rolling, Spindown, Unfolding, Dead, Gone }

        private class Rig
        {
            public Agent A; public GameEntity Root, Shield; public GameEntity[] P;
            public St State; public float StateT, ClipT, Cycle, Spin, SpinFrom, SpinTo, Yaw, Pitch;
            public float[] Pose, Snap, Tmp; public float BlendT, BlendLen;
            public bool Walking, DiedRolled, WalkingBackward; public float WalkSpeedLogT; public int WalkSpeedLogs; public DkClip TurnClip; public int TurnDegrees; public float TurnStartYaw, TurnT; public float CheckT, EnemyDist = 999f, TargetDist;
            public bool PlayerRollRequested, WasPlayer; public bool HoldForFire, OrderedMove, ScriptedRoll; public WorldPosition OrderedDestination; public float RollSpeedLogT; public bool WantFire; public float LastShotT = -10f;
            public float ShieldHp, ShieldMax, SinceShieldHit = 99f, ShieldDownT = -1f, ShieldScale, Flash; public bool ShieldUp;
            public float LastHealth; public float HitSoundT;
            public uint TintNow; public int TintBlocked; public float Glow;
            public Vec3 LastPos; public bool HasPos; public float Speed;
            public int PoseFrameSkip; public float RecoilL, RecoilR; public int NextBarrel;
            public SoundEvent RollLoop; public float StepPhase;
            public float SpeedFixT; public bool Mult;
            public int Shots, Blocked, ShieldBreaks;
            public bool Regen; public float RegenFrom, StallT, NoRollUntil; public bool WalkLogged; public int WalkLogs, Recharges;
            public float FxMoveT, FxEngineT = -100f, FxFallbackT = -100f, FxInRange; public Agent FxEnemy; public bool FxDiag; public int FxWields;
        }

        private class Burst { public Rig R; public int Left; public float Next; public Vec3 Aim; }

        private readonly DkFeature _f;
        private readonly DkSettings _s;
        private DkAnim _anim;
        private readonly List<Rig> _rigs = new List<Rig>();
        private readonly Dictionary<Agent, Rig> _byAgent = new Dictionary<Agent, Rig>();
        private readonly List<Burst> _bursts = new List<Burst>();
        private readonly HashSet<string> _troops = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        private readonly HashSet<int> _handled = new HashSet<int>();
        private readonly HashSet<int> _own = new HashSet<int>();
        private readonly List<string> _boltPat = new List<string>(), _neverPat = new List<string>();
        private readonly Dictionary<string, int> _boltCache = new Dictionary<string, int>();
        private readonly MBList<Agent> _near = new MBList<Agent>();
        private bool _loaded, _subscribed, _debug;
        private float _time; private Agent _hudAgent; private int _hudState = -1, _hudBucket = -1; private float _hudNext;
        private int _logLeft = 400, _frame;
        private ItemObject _gunItem, _boltItem, _chargeItem;

        // settings (defaults = the shipped ModuleData/dka_droideka.txt)
        private string _animFile = "dka_droideka_anim.txt", _meshPrefix = "sw_dk2_", _shieldMesh = "sw_dk_shield";
        private bool _hierarchy = true;
        private float _bodyScale = 1f; private float _lodNear = 35f, _lodMid = 90f, _lodCull = 250f;
        private float _hull = 150f, _shieldHp = 150f, _shieldDrain = 0.11f, _shieldRadius = 1.25f, _shieldHeight = 0.95f, _shieldScale = 1.04f;
        private float _regenDelay = 4f, _regenPerSec = 25f, _brokenDelay = 10f, _restartFraction = 0.25f, _flickerBelow = 0.25f;
                private bool _regenWhileRolled = true;
        private float _fireUnfoldDistance = 60f, _rollStallTime = 2.5f, _rollStallWait = 10f, _refoldAfterShot = 4f;
        private int _sRecharges;
        private float _shieldAlpha = -1f, _lookahead = 2f;
        private uint _shieldTint;
        private float _shieldHitBoost = 3f, _shieldHitTime = 0.3f; private string _missNames = "";
        private bool _hasTint, _shieldOn = true, _friendlyBolts, _shieldWhileWalking = true, _shieldNativeProjectiles = true;
        private float _walkSpeed = 1.1f, _rollMult = 1.5f, _rollMinDistance = 30f, _unfoldDistance = 35f, _arriveDistance = 5f, _modeMinTime = 2.5f;
        private float _turnRate = 2.6f, _rollTurnRate = 6f, _blend = 0.25f, _foldSpeed = 1f, _unfoldSpeed = 1f, _pitchMax = 0.6f;
        private bool _rolling = true, _rootMotionUnfold;
        private int _burstBolts = 4;
        private float _boltGap = 0.07f, _boltSpeed = 190f, _spread = 1.0f, _aimRange = 200f, _sinkSpeed = 40f, _recoil = 0.05f;
        private int _sFire = -1, _sEcho = -1, _sShieldOn = -1, _sShieldOff = -1, _sShieldHit = -1, _sFold = -1, _sFoldLegs = -1, _sUnfold = -1, _sUnfoldLegs = -1;
        private int _sRoll = -1, _sStep = -1, _sHit = -1, _sDeath = -1, _sAim = -1, _sLand = -1;
        private float _echoAt = -1f; private Vec3 _echoPos;
        private int _maxRollLoops = 6, _rollLoops;
        private string _muzzlePsys = "psys_game_sparkle_a", _shieldPsys = "psys_game_missile_metal_coll", _deathPsys = "psys_game_sparkle_a";
        private int _muzzlePsysId = -1, _shieldPsysId = -1;
        private float _fxDistance = 120f;
        private int _sHitsBlocked, _sBolts, _sCharges, _sChargesSunk, _sDropped, _sBreaks, _sRolls, _sUnfolds;
        private float _nextSummary = 30f;

        internal DroidekaBehavior(DkFeature f, DkSettings s) { _f = f; _s = s; }

        public override MissionBehaviorType BehaviorType { get { return MissionBehaviorType.Other; } }

        private void Log(string t) { if (!_debug || _logLeft <= 0) return; _logLeft--; _f.Log(t); }

        // ------------------------------------------------------------------ settings
        private void Load()
        {
            _loaded = true;
            DkSettings s = _s;
            _debug = s.F("debug", 1f) >= 0.5f;
            _troops.Clear();
            foreach (string t in s.Str("troops", "dka_droideka").Split(',')) if (t.Trim().Length > 0) _troops.Add(t.Trim());
            _animFile = s.Str("anim_file", _animFile); _meshPrefix = s.Str("mesh_prefix", _meshPrefix); _shieldMesh = s.Str("shield_mesh", _shieldMesh);
            _hierarchy = s.B("hierarchy", _hierarchy);
            _lodNear = s.F("lod_near", _lodNear); _lodMid = s.F("lod_mid", _lodMid); _lodCull = s.F("lod_cull", _lodCull);
            _hull = s.F("hull", _hull); _shieldHp = s.F("shield", _shieldHp); _shieldDrain = s.F("shield_drain", _shieldDrain);
            _shieldRadius = s.F("shield_radius", _shieldRadius); _shieldHeight = s.F("shield_height", _shieldHeight); _shieldScale = s.F("shield_scale", _shieldScale); _bodyScale = Math.Max(0.5f, Math.Min(3f, s.F("body_scale", 1f))); _shieldRadius *= _bodyScale; _shieldHeight *= _bodyScale; _shieldScale *= _bodyScale;
            _regenDelay = s.F("regen_delay", _regenDelay); _regenPerSec = s.F("regen_per_sec", _regenPerSec); _brokenDelay = s.F("regen_delay_broken", _brokenDelay);
            _restartFraction = s.F("shield_restart_fraction", _restartFraction); _flickerBelow = s.F("shield_flicker_below", _flickerBelow);
            _shieldAlpha = s.F("shield_alpha", _shieldAlpha); _lookahead = Math.Max(1f, s.F("lookahead_frames", _lookahead));
            string tint = s.Str("shield_tint", "");
            if (tint.Length > 0) { try { _shieldTint = Convert.ToUInt32(tint.Replace("0x", ""), 16); _hasTint = true; } catch (Exception) { } }
            _shieldHitBoost = Math.Max(0f, s.F("shield_hit_boost", _shieldHitBoost)); _shieldHitTime = Math.Max(0.02f, s.F("shield_hit_time", _shieldHitTime));
            _shieldOn = s.B("shield_on", _shieldOn); _friendlyBolts = s.B("friendly_bolts", _friendlyBolts); _shieldWhileWalking = s.B("shield_while_walking", _shieldWhileWalking);
            _walkSpeed = s.F("walk_speed", _walkSpeed); _rollMult = s.F("roll_speed_multiplier", _rollMult); _rollMinDistance = s.F("roll_min_distance", _rollMinDistance);
            _unfoldDistance = s.F("unfold_distance", _unfoldDistance); _arriveDistance = s.F("arrive_distance", _arriveDistance); _modeMinTime = s.F("mode_min_time", _modeMinTime);
            _turnRate = s.F("turn_rate", _turnRate); _rollTurnRate = s.F("roll_turn_rate", _rollTurnRate); _blend = Math.Max(0.01f, s.F("blend", _blend));
            _foldSpeed = Math.Max(0.1f, s.F("fold_speed", _foldSpeed)); _unfoldSpeed = Math.Max(0.1f, s.F("unfold_speed", _unfoldSpeed)); _pitchMax = s.F("aim_pitch_max", _pitchMax);
            _rolling = s.B("rolling", _rolling); _rootMotionUnfold = s.B("unfold_root_motion", _rootMotionUnfold);
            _regenWhileRolled = s.B("regen_while_rolled", _regenWhileRolled); _fireUnfoldDistance = s.F("fire_unfold_distance", _fireUnfoldDistance);
            _rollStallTime = s.F("roll_stall_time", _rollStallTime); _rollStallWait = s.F("roll_stall_wait", _rollStallWait); _refoldAfterShot = s.F("refold_after_shot", _refoldAfterShot);
            _burstBolts = Math.Max(1, (int)s.F("burst_bolts", _burstBolts)); _boltGap = Math.Max(0.02f, s.F("bolt_gap", _boltGap));
            _boltSpeed = Math.Max(10f, s.F("bolt_speed", _boltSpeed)); _spread = s.F("spread", _spread); _aimRange = s.F("aim_range", _aimRange); _recoil = s.F("recoil", _recoil);
            _maxRollLoops = (int)s.F("max_roll_loops", _maxRollLoops); _fxDistance = s.F("fx_distance", _fxDistance);
            _muzzlePsys = s.Str("muzzle_particle", _muzzlePsys); _shieldPsys = s.Str("shield_particle", _shieldPsys); _deathPsys = s.Str("death_particle", _deathPsys);
            _gunItem = Item(s.Str("gun_item", "dka_guns"));
            _boltItem = Item(s.Str("bolt_item", "dka_bolt"));
            _chargeItem = Item(s.Str("charge_item", "dka_charge"));
            FxLoad();
            AddPat(_boltPat, s.Str("shield_bolts", "blaster_bolt_*, sw_bolt_*, *_blaster_bolt*, dka_bolt"));
            AddPat(_neverPat, s.Str("shield_never", "dka_charge")); _shieldNativeProjectiles = s.B("shield_native_projectiles", true);
            _sFire = Ev(s.Str("sound_fire", "dka/droideka/fire")); _sEcho = Ev(s.Str("sound_echo", "dka/droideka/fire_echo"));
            _sShieldOn = Ev(s.Str("sound_shield_on", "dka/droideka/shield_on")); _sShieldOff = Ev(s.Str("sound_shield_off", "dka/droideka/shield_off"));
            _sShieldHit = Ev(s.Str("sound_shield_hit", "dka/droideka/shield_hit"));
            _sFold = Ev(s.Str("sound_fold", "dka/droideka/fold")); _sFoldLegs = Ev(s.Str("sound_fold_legs", "dka/droideka/fold_legs"));
            _sUnfold = Ev(s.Str("sound_unfold", "dka/droideka/unfold")); _sUnfoldLegs = Ev(s.Str("sound_unfold_legs", "dka/droideka/unfold_legs"));
            _sRoll = Ev(s.Str("sound_roll_loop", "dka/droideka/roll_loop")); _sStep = Ev(s.Str("sound_step", "dka/droideka/step"));
            _sHit = Ev(s.Str("sound_hit", "dka/droideka/hit")); _sDeath = Ev(s.Str("sound_death", "dka/droideka/death"));
            _sAim = Ev(s.Str("sound_aim", "dka/droideka/aim")); _sLand = Ev(s.Str("sound_land", "dka/droideka/land"));
            try { if (_muzzlePsys != "-") _muzzlePsysId = ParticleSystemManager.GetRuntimeIdByName(_muzzlePsys); } catch (Exception) { _muzzlePsysId = -1; }
            try { if (_shieldPsys != "-") _shieldPsysId = ParticleSystemManager.GetRuntimeIdByName(_shieldPsys); } catch (Exception) { _shieldPsysId = -1; }
            string err = null;
            string path = DkPaths.DataPath(_animFile);
            try { if (System.IO.File.Exists(path)) _anim = DkAnim.Load(path, out err); else err = "file not found: " + path; }
            catch (Exception e) { err = e.Message; _anim = null; }
            if (_anim == null) { _f.SwitchOff("animation table " + _animFile + " could not be read (" + err + "); droidekas fight as invisible proxies"); return; }
            _f.Log("battle start: troops " + string.Join(",", new List<string>(_troops).ToArray()) + " | anim " + _anim.Parts.Length + " parts, " + _anim.Clips.Count + " clips"
                + " | body scale " + _bodyScale + " | hull " + _hull + " shield " + _shieldHp + " drain " + _shieldDrain + " radius " + _shieldRadius
                + " | recharge " + _regenPerSec + "/s after " + _regenDelay + " s without a shield hit, broken " + _brokenDelay + " s then back at " + _restartFraction
                + " | walk " + _walkSpeed + " m/s, rolling " + (_rolling ? "on x" + _rollMult + " when the target is > " + _rollMinDistance + " m away (unfold: enemy within " + _unfoldDistance + " m, arrived " + _arriveDistance + " m)" : "off")
                + " | guns " + (_gunItem != null ? _gunItem.StringId : "MISSING") + " bolt " + (_boltItem != null ? _boltItem.StringId : "MISSING") + " charge " + (_chargeItem != null ? _chargeItem.StringId : "MISSING")
                + " | shield bolt patterns " + _boltPat.Count + " | sounds fire " + _sFire + " shield " + _sShieldOn + "/" + _sShieldHit + " roll " + _sRoll
                + " | hierarchy " + (_hierarchy ? 1 : 0) + (s.Bad.Count > 0 ? " | UNREADABLE LINES: " + string.Join(" / ", s.Bad.ToArray()) : ""));
        }

        // ================================================================== firing and rolling rules ("fix" layer)
        // Keys in the same settings file (fix_enabled, firing_fix, ammo_watch, wield_watch, fire_fallback, fallback_*, rolling_fix, roll_rule,
        // roll_distance, deploy_distance, roll_move_*, shield_while_rolling). fix_enabled = 0: only the base rules below apply.
        // Self-check lines start with "[Droideka]" in the log (settings, ready, DIAG, first engine shot, first shot, first roll, first deploy,
        // summary every 60 s).
        private bool _fxOn, _fxFire, _fxFallback, _fxAmmo, _fxWield, _fxRoll, _fxShieldRolled;
        private int _fxRule = 2;   // 0 = target (base rule only), 1 = enemy distance only, 2 = both
        private float _fxRollDistance = 80f, _fxDeployDistance = 55f, _fxMoveSpeed = 0.5f, _fxMoveTime = 1f;
        private float _fxFallbackAfter = 3f, _fxFallbackInterval = 1.7f, _fxFallbackRange = 90f, _fxWatchT, _fxNextSum = 60f;
        private bool _fxReady, _fxFirstShot, _fxFirstEngine, _fxFirstRoll, _fxFirstDeploy;
        private int _fxDiag, _fxRefills, _fxWieldsAll, _fxFallbackBursts, _fxEngineShots, _fxBlockedFriend, _fxBlockedScene;
        private string _fxLastSrc = "-";

        private void FxSay(string t) { _f.Log("[Droideka] " + t); }

        private void FxLoad()
        {
            DkSettings x = _s;
            _fxOn = x.B("fix_enabled", true);
            if (!_fxOn) { FxSay("fix layer OFF (fix_enabled = 0): base rules only"); return; }
            _fxFire = x.B("firing_fix", true);
            string fb = x.Str("fire_fallback", "auto").Trim().ToLowerInvariant();
            _fxFallback = _fxFire && fb != "off" && fb != "0";
            _fxAmmo = _fxFire && x.B("ammo_watch", true); _fxWield = _fxFire && x.B("wield_watch", true);
            _fxFallbackAfter = Math.Max(0.5f, x.F("fallback_after", _fxFallbackAfter)); _fxFallbackInterval = Math.Max(0.5f, x.F("fallback_interval", _fxFallbackInterval));
            _fxFallbackRange = Math.Max(5f, x.F("fallback_range", _fxFallbackRange));
            _fxRoll = x.B("rolling_fix", true);
            string rule = x.Str("roll_rule", "both").Trim().ToLowerInvariant(); _fxRule = rule == "target" ? 0 : (rule == "enemy" ? 1 : 2);
            _fxRollDistance = Math.Max(10f, x.F("roll_distance", _fxRollDistance)); _fxDeployDistance = Math.Max(5f, x.F("deploy_distance", _fxDeployDistance));
            if (_fxDeployDistance > _fxRollDistance - 5f) _fxDeployDistance = _fxRollDistance - 5f;   // keep a gap so it does not fold/unfold on one line
            _fxMoveSpeed = Math.Max(0.05f, x.F("roll_move_speed", _fxMoveSpeed)); _fxMoveTime = Math.Max(0f, x.F("roll_move_time", _fxMoveTime));
            _rollMult = Math.Max(1f, _rollMult);
            _fxShieldRolled = x.B("shield_while_rolling", false);
            int chargeDmg = -1; try { if (_chargeItem != null && _chargeItem.PrimaryWeapon != null) chargeDmg = _chargeItem.PrimaryWeapon.ThrustDamage; } catch (Exception) { }
            FxSay("fix settings: firing_fix " + (_fxFire ? 1 : 0) + " (fallback " + (_fxFallback ? "auto after " + _fxFallbackAfter + " s, every " + _fxFallbackInterval + " s, range " + _fxFallbackRange + " m" : "off")
                + ", ammo_watch " + (_fxAmmo ? 1 : 0) + ", wield_watch " + (_fxWield ? 1 : 0) + ", charge " + (_chargeItem != null ? _chargeItem.StringId + " damage " + chargeDmg + (chargeDmg == 0 ? " = 0-damage charge: the stock AI may never fire it, see README" : "") : "MISSING") + ")"
                + " | rolling " + (_rolling ? 1 : 0) + " rolling_fix " + (_fxRoll ? 1 : 0) + " rule " + (_fxRule == 0 ? "target" : (_fxRule == 1 ? "enemy" : "both")) + " roll when enemy > " + _fxRollDistance + " m and moving > " + _fxMoveSpeed + " m/s for " + _fxMoveTime + " s, deploy when enemy <= " + _fxDeployDistance + " m"
                + " | roll speed x" + _rollMult + " | shield_while_rolling " + (_fxShieldRolled ? 1 : 0) + "");
        }

        private float FxNearest(Agent a, Rig r, float radius)
        {
            float d = NearestEnemy(a, radius);   // fills _near
            r.FxEnemy = null; float best = 999f;
            for (int i = 0; i < _near.Count; i++)
            {
                Agent o = _near[i];
                if (o == null || !o.IsActive() || o.IsMount) continue;
                float dd = o.Position.Distance(a.Position);
                if (dd < best) { best = dd; r.FxEnemy = o; }
            }
            return d;
        }

        private float FxRadius() { return Math.Max(80f, Math.Max(Math.Max(_unfoldDistance, _fireUnfoldDistance), _fxOn ? Math.Max(_fxRollDistance, _fxFallbackRange) : 0f) + 10f); }

        // fold decision. Base rule: the unit's formation place is > roll_min_distance away (only true after a long move order; in AI-led
        // battles it reads 0 m, see README). Fix-layer enemy rule: no enemy within roll_distance and the droid has been moving for roll_move_time s.
        private bool FxWantRoll(Rig r, bool player, bool retreat, bool enemyNear, float dt)
        {
            bool baseRule = _rolling && !player && ((r.TargetDist > _rollMinDistance && !enemyNear && !r.WantFire) || (retreat && r.EnemyDist > 8f));
            if (r.OrderedMove) return _rolling && !player && r.TargetDist >= _rollMinDistance;
            if (!_fxOn || !_fxRoll || _fxRule == 0) return baseRule;
            if (r.State == St.Deployed) { if (r.Speed > _fxMoveSpeed) r.FxMoveT += dt; else r.FxMoveT = 0f; }
            bool byEnemy = _rolling && !player && !r.WantFire && r.EnemyDist > _fxRollDistance && r.FxMoveT >= _fxMoveTime;
            bool flee = _rolling && !player && retreat && r.EnemyDist > 8f;
            if (_fxRule == 1) return byEnemy || flee;
            return byEnemy || flee || (baseRule && r.EnemyDist > _fxDeployDistance);
        }

        // keep-rolling decision (base rule: formation place >= arrive_distance away, which is 0 m in AI-led battles = unfolds at once)
        private bool FxMoveOn(Rig r, bool enemyNear)
        {
            if (r.OrderedMove) return r.TargetDist > _arriveDistance;
            bool baseRule = r.TargetDist >= _arriveDistance && !enemyNear && !r.WantFire;
            
            if (!_fxOn || !_fxRoll || _fxRule == 0) return baseRule;
            bool wantShot = r.WantFire && r.EnemyDist <= _fireUnfoldDistance;
            return r.EnemyDist > _fxDeployDistance && !enemyNear && !wantShot;   // arrived = the ball stands still: roll_stall_time unfolds it
        }

        private bool FxRollShield(Rig r) { return _fxOn && _fxShieldRolled && (r.State == St.Folding || r.State == St.Rolling || r.State == St.Spindown); }
        private bool FxKeepShieldOnFold() { return _fxOn && _fxShieldRolled; }

        private void FxFirstRoll(Rig r)
        {
            if (!_fxOn || _fxFirstRoll) return; _fxFirstRoll = true;
            FxSay("first roll: agent " + r.A.Index + " folds, enemy " + r.EnemyDist.ToString("0") + " m, place " + r.TargetDist.ToString("0") + " m, moving " + r.Speed.ToString("0.0") + " m/s, roll speed x" + _rollMult + ", shield " + (r.ShieldUp ? "kept up" : "down"));
        }

        private void FxFirstDeploy(Rig r)
        {
            if (!_fxOn || _fxFirstDeploy) return; _fxFirstDeploy = true;
            FxSay("first deploy: agent " + r.A.Index + " unfolded, enemy " + r.EnemyDist.ToString("0") + " m (deploy_distance " + _fxDeployDistance + "), shield " + r.ShieldHp.ToString("0") + "/" + r.ShieldMax.ToString("0") + (r.WantFire ? ", the AI wants to fire" : ""));
        }

        private void FxEngineShot(Rig r)
        {
            if (!_fxOn) return;
            r.FxEngineT = _time; _fxEngineShots++; _fxLastSrc = "engine";
            if (!_fxFirstEngine) { _fxFirstEngine = true; FxSay("first engine shot: agent " + r.A.Index + " state " + r.State + ", enemy " + r.EnemyDist.ToString("0") + " m (the stock AI fires the guns: the charge item works)"); }
        }

        private void FxTick(float dt)
        {
            if (!_fxOn) return;
            if (!_fxReady && _rigs.Count > 0)
            {
                _fxReady = true;
                FxSay("ready: " + _rigs.Count + " droideka(s) drawn | guns " + (_gunItem != null ? "ok" : "MISSING") + ", bolt " + (_boltItem != null ? "ok" : "MISSING") + ", charge " + (_chargeItem != null ? "ok" : "MISSING") + ", muzzles " + _anim.MuzzleL.Count + "+" + _anim.MuzzleR.Count + " | firing_fix " + (_fxFire ? 1 : 0) + " rolling_fix " + (_fxRoll ? 1 : 0));
            }
            _fxWatchT -= dt; bool watch = _fxWatchT <= 0f; if (watch) _fxWatchT = 1f;
            for (int i = 0; i < _rigs.Count; i++)
            {
                Rig r = _rigs[i];
                if (r.State == St.Dead || r.State == St.Gone || r.A == null || !r.A.IsActive()) continue;
                if (r.FxEnemy != null && r.FxEnemy.IsActive() && r.EnemyDist <= _fxFallbackRange) r.FxInRange += dt; else r.FxInRange = 0f;
                if (watch && (_fxAmmo || _fxWield || _fxDiag < 3)) FxWatch(r);
                if (_fxFallback) FxFallback(r);
            }
            if (!_fxFirstShot && _sBolts > 0) { _fxFirstShot = true; FxSay("first shot: " + _sBolts + " bolt(s) fired from the barrels, source " + _fxLastSrc); }
            if (_time >= _fxNextSum)
            {
                _fxNextSum = _time + 60f;
                FxSay("summary t=" + _time.ToString("0", CultureInfo.InvariantCulture) + ": engine shots " + _fxEngineShots + ", fallback bursts " + _fxFallbackBursts + " (held: friend in line " + _fxBlockedFriend + ", scene " + _fxBlockedScene + "), bolts " + _sBolts + ", ammo refills " + _fxRefills + ", wield nudges " + _fxWieldsAll + ", folds " + _sRolls + ", unfolds " + _sUnfolds);
            }
        }

        // once per second: DIAG of the first 3 droidekas' weapon slots , ammo top-up, wield the guns when an enemy is in range
        private void FxWatch(Rig r)
        {
            Agent a = r.A; int gun = -1, chargeSlot = -1, free = -1;
            for (int i = 0; i < 4; i++)
            {
                MissionWeapon mw = a.Equipment[(EquipmentIndex)i];
                if (mw.IsEmpty || mw.Item == null) { if (free < 0) free = i; continue; }
                if (_gunItem != null && mw.Item == _gunItem) gun = i; else if (_chargeItem != null && mw.Item == _chargeItem && chargeSlot < 0) chargeSlot = i;
            }
            int total = -1;
            if (gun >= 0) { try { total = a.Equipment.GetAmmoAmount((EquipmentIndex)gun) + a.Equipment[(EquipmentIndex)gun].Ammo; } catch (Exception) { total = -1; } }
            EquipmentIndex wi = EquipmentIndex.None; try { wi = a.GetPrimaryWieldedItemIndex(); } catch (Exception) { }
            if (!r.FxDiag && _fxDiag < 3)
            {
                r.FxDiag = true; _fxDiag++;
                System.Text.StringBuilder sb = new System.Text.StringBuilder();
                for (int i = 0; i < 5; i++)
                {
                    MissionWeapon mw = a.Equipment[(EquipmentIndex)i];
                    sb.Append(i).Append(':');
                    if (mw.IsEmpty || mw.Item == null) { sb.Append("empty  "); continue; }
                    WeaponComponentData u = mw.CurrentUsageItem;
                    sb.Append(mw.Item.StringId).Append(" (").Append(u != null ? u.WeaponClass.ToString() : "?");
                    if (u != null && u.IsRangedWeapon) sb.Append(" ammo class ").Append(u.AmmoClass.ToString()).Append(" loaded ").Append(mw.Ammo);
                    sb.Append(" amount ").Append(mw.Amount).Append('/').Append(mw.ModifiedMaxAmount).Append(")  ");
                }
                FxSay("DIAG agent " + a.Index + " guns in slot " + gun + ", ammo for them " + total + ", wielding slot " + (int)wi + ", state " + r.State + " | " + sb.ToString());
            }
            if (gun < 0) return;
            if (_fxAmmo && total == 0 && _chargeItem != null)
            {
                try
                {
                    if (chargeSlot >= 0) a.SetWeaponAmountInSlot((EquipmentIndex)chargeSlot, (short)200, false);
                    else if (free >= 0) { MissionWeapon w = new MissionWeapon(_chargeItem, null, null, (short)200); a.EquipWeaponWithNewEntity((EquipmentIndex)free, ref w); }
                    else return;
                    _fxRefills++;
                    if (_fxRefills <= 3) FxSay("ammo refill: agent " + a.Index + " had 0 charges for its guns -> 200 (" + (chargeSlot >= 0 ? "slot " + chargeSlot : "new stack in slot " + free) + ")");
                }
                catch (Exception e) { _fxAmmo = false; FxSay("WARN ammo refill failed (" + e.Message + "): ammo_watch off for this battle"); }
            }
            if (_fxWield && (int)wi != gun && total != 0 && r.State == St.Deployed && r.EnemyDist <= _fxFallbackRange && r.FxWields < 5 && a.Controller != AgentControllerType.Player)
            {
                try { a.TryToWieldWeaponInSlot((EquipmentIndex)gun, Agent.WeaponWieldActionType.Instant, false); r.FxWields++; _fxWieldsAll++; if (_fxWieldsAll <= 3) FxSay("wield nudge: agent " + a.Index + " held slot " + (int)wi + " with an enemy " + r.EnemyDist.ToString("0") + " m away -> guns (slot " + gun + ")"); }
                catch (Exception e) { _fxWield = false; FxSay("WARN wield nudge failed (" + e.Message + "): wield_watch off for this battle"); }
            }
        }

        // fire_fallback = auto: a DEPLOYED AI droideka with an enemy within fallback_range for fallback_after s, whose engine has not fired
        // for fallback_after s, fires the normal 4-bolt burst itself at that enemy's chest (same FireBolt path: barrels, sounds, kill credit).
        // Held when a friendly agent or the scene is in the line. Quiet whenever the engine fires (then the engine path does the bursts).
        private void FxFallback(Rig r)
        {
            Agent a = r.A;
            if (a.Controller == AgentControllerType.Player || r.State != St.Deployed || r.StateT < 0.5f) return;
            if (_time - r.FxEngineT < _fxFallbackAfter || r.FxInRange < _fxFallbackAfter) return;
            if (_time - r.FxFallbackT < _fxFallbackInterval || _time - r.LastShotT < _fxFallbackInterval) return;
            Agent t = r.FxEnemy;
            if (t == null || !t.IsActive()) return;
            Vec3 from = a.Position + new Vec3(0f, 0f, 1.0f, -1f);
            Vec3 to; try { to = t.GetChestGlobalPosition(); } catch (Exception) { to = t.Position + new Vec3(0f, 0f, 1.2f, -1f); }
            Vec3 dir = to - from; float len = dir.Length; if (len < 1.5f) return; dir.Normalize();
            r.FxFallbackT = _time;   // also the retry gap when the line is blocked
            try { float d; Agent hit = Mission.RayCastForClosestAgent(from + dir * 0.8f, to, a.Index, 0.3f, out d); if (hit != null && hit != t && !hit.IsEnemyOf(a)) { _fxBlockedFriend++; return; } } catch (Exception) { }
            try { float c; Vec3 p; if (Mission.Scene.RayCastForClosestEntityOrTerrain(from, to, out c, out p, 0.01f, BodyFlags.CommonCollisionExcludeFlagsForCombat) && c < len - 1f) { _fxBlockedScene++; return; } } catch (Exception) { }
            Burst b = new Burst(); b.R = r; b.Left = _burstBolts; b.Next = _time; b.Aim = to;
            _bursts.Add(b); r.LastShotT = _time; _fxFallbackBursts++; _fxLastSrc = "fallback (code)";
            if (_fxFallbackBursts == 1) FxSay("first fallback burst: agent " + a.Index + " -> enemy agent " + t.Index + " at " + len.ToString("0") + " m (no engine shot for " + _fxFallbackAfter + " s)");
        }
        // ================================================================== fix layer end

        private ItemObject Item(string id)
        {
            if (string.IsNullOrEmpty(id) || id == "-") return null;
            ItemObject it = null;
            try { it = MBObjectManager.Instance.GetObject<ItemObject>(id); } catch (Exception) { }
            if (it == null) _f.Log("WARN item '" + id + "' not found (ModuleData/dka_items.xml)");
            return it;
        }

        private static int Ev(string n)
        {
            if (string.IsNullOrEmpty(n) || n == "-") return -1;
            try { return SoundEvent.GetEventIdFromString(n); } catch (Exception) { return -1; }
        }

        private static void AddPat(List<string> into, string csv)
        {
            foreach (string p in csv.Split(',')) { string t = p.Trim(); if (t.Length > 0 && !into.Contains(t)) into.Add(t); }
        }

        private static bool Match(List<string> pats, string id)
        {
            string low = id.ToLowerInvariant();
            for (int i = 0; i < pats.Count; i++)
            {
                string p = pats[i].ToLowerInvariant(); bool pre = p.EndsWith("*"), suf = p.StartsWith("*"); string core = p.Trim('*');
                if (core.Length == 0) continue;
                if (pre && suf) { if (low.Contains(core)) return true; }
                else if (pre) { if (low.StartsWith(core)) return true; }
                else if (suf) { if (low.EndsWith(core)) return true; }
                else if (low == core) return true;
            }
            return false;
        }

        private bool IsBolt(MissionWeapon ammo)
        {
            string id = ammo.Item.StringId;
            int v;
            if (_boltCache.TryGetValue(id, out v)) return v == 1;
            WeaponComponentData u = ammo.CurrentUsageItem;
            bool b = DkShield.Eligible(Match(_neverPat, id), Match(_boltPat, id), ammo.Item.ItemType.ToString(), u == null ? "" : u.WeaponClass.ToString(), _shieldNativeProjectiles);
            _boltCache[id] = b ? 1 : 0;
            return b;
        }

        // ------------------------------------------------------------------ rigs
        public override void OnAgentBuild(Agent agent, Banner banner)
        {
            if (_f.Off) return;
            try
            {
                if (!_loaded) Load();
                if (_f.Off || _anim == null || agent == null || !agent.IsHuman || agent.Character == null || !_troops.Contains(agent.Character.StringId)) return;
                Build(agent);
            }
            catch (Exception e) { _f.Fail("Droideka.OnAgentBuild", e); HideAll(); }
        }

        private GameEntity Part(Scene scene, string mesh, ref int missing)
        {
            GameEntity e = GameEntity.CreateEmpty(scene, false, false, false);
            MetaMesh mm = null;
            try { mm = MetaMesh.GetCopy(mesh, false, true); } catch (Exception) { mm = null; }
            if (mm != null) e.AddMultiMesh(mm, true); else { missing++; _missNames += (_missNames.Length > 0 ? ", " : "") + mesh; }
            return e;
        }

        private void Build(Agent a)
        {
            Scene scene = Mission.Current.Scene;
            int n = _anim.Parts.Length, missing = 0;
            _missNames = "";
            Rig r = new Rig();
            r.A = a;
            r.Root = GameEntity.CreateEmpty(scene, false, false, false);
            r.P = new GameEntity[n];
            for (int i = 0; i < n; i++)
            {
                r.P[i] = Part(scene, _meshPrefix + _anim.Parts[i], ref missing);
                if (_hierarchy) r.Root.AddChild(r.P[i], false);
            }
            r.Shield = Part(scene, _shieldMesh, ref missing);
            if (_hierarchy) r.Root.AddChild(r.Shield, false);
            r.Shield.SetVisibilityExcludeParents(false);
            if (_hasTint) { try { r.Shield.SetFactorColor(_shieldTint); } catch (Exception) { } }
            r.Pose = new float[n * 7]; r.Snap = new float[n * 7]; r.Tmp = new float[n * 7];
            _anim.Clips["idle"].Sample(MBRandom.RandomFloat * 4f, _anim.Fps, n, r.Pose);
            r.ClipT = MBRandom.RandomFloat * 4f;
            r.State = St.Deployed;
            Vec3 look = a.LookDirection; r.Yaw = (float)Math.Atan2(-look.x, look.y);
            r.ShieldMax = _shieldHp; r.ShieldHp = _shieldHp; r.ShieldUp = _shieldOn && _shieldHp > 0f; r.ShieldScale = 0f;
            r.CheckT = MBRandom.RandomFloat * 0.5f;
            a.BaseHealthLimit = _hull; a.HealthLimit = _hull; a.Health = _hull; r.LastHealth = _hull;
            _rigs.Add(r); _byAgent[a] = r;
            if (_rigs.Count <= 3 || missing > 0)
                _f.Log("rig " + _rigs.Count + " built for agent " + a.Index + " (" + a.Character.StringId + ")" + (missing > 0 ? " - WARN " + missing + " mesh(es) not found: " + _missNames + " (no such mesh loaded: check Assets/ and RuntimeDataCache/ of the module, see ASSET_SPEC.md)" : "")
                    + (_rigs.Count == 3 ? "; further rigs only counted" : ""));
        }

        public override void OnAgentRemoved(Agent affected, Agent affector, AgentState state, KillingBlow blow)
        {
            if (_f.Off || _rigs.Count == 0 || affected == null) return;
            try
            {
                Rig r;
                if (!_byAgent.TryGetValue(affected, out r) || r.State == St.Dead || r.State == St.Gone) return;
                StopLoop(r);
                if (state == AgentState.Killed || state == AgentState.Unconscious)
                {
                    r.DiedRolled = r.State == St.Rolling || r.State == St.Spindown || (r.State == St.Folding && r.ClipT > 0.6f);
                    Array.Copy(r.Pose, r.Snap, r.Pose.Length); r.BlendT = 0f; r.BlendLen = 0.6f;
                    SetState(r, St.Dead);
                    Sound(_sDeath, r.LastPos + new Vec3(0f, 0f, 0.6f, -1f));
                    Sparks(_deathPsys, r.LastPos + new Vec3(0f, 0f, 0.9f, -1f), 3);
                    if (r.ShieldUp) { r.ShieldUp = false; Sound(_sShieldOff, r.LastPos); }
                }
                else SetState(r, St.Gone);
                Log("agent " + affected.Index + " removed: " + state + " (shots " + r.Shots + ", bolts stopped by its shield " + r.Blocked + ", shield breaks " + r.ShieldBreaks + ")");
            }
            catch (Exception e) { _f.Fail("Droideka.OnAgentRemoved", e); HideAll(); }
        }

        private void SetState(Rig r, St s)
        {
            r.State = s; r.StateT = 0f; r.ClipT = 0f; r.TurnClip = null; r.TurnT = 0f;
        }

        // ------------------------------------------------------------------ tick
        public override void OnMissionTick(float dt)
        {
            if (_f.Off) return;
            try
            {
                if (!_loaded) Load();
                if (_f.Off || _anim == null || dt <= 0f) return;
                if (!_subscribed) { try { Mission.OnMissileRemovedEvent += MissileRemoved; } catch (Exception) { } _subscribed = true; }
                _time += dt; _frame++;
                if (_rigs.Count == 0) return;
                Vec3 cam = Vec3.Zero; bool hasCam = false;
                try { cam = Mission.Scene.LastFinalRenderCameraPosition; hasCam = true; } catch (Exception) { }
                _rollLoops = 0;
                for (int i = 0; i < _rigs.Count; i++) Tick(_rigs[i], dt, cam, hasCam);
                ShieldBolts(dt);
                PlayerCamera();
                FxTick(dt);
                Bursts();
                if (_echoAt >= 0f && _time >= _echoAt) { _echoAt = -1f; Sound(_sEcho, _echoPos); }
                if (_time >= _nextSummary) { _nextSummary = _time + 30f; Summary("t=" + _time.ToString("0", CultureInfo.InvariantCulture)); }
            }
            catch (Exception e) { _f.Fail("Droideka.OnMissionTick", e); HideAll(); }
        }

        // Camera only. Keep native follow, aiming, collision and zoom behavior.
        private object _cameraScreen;
        private System.Reflection.FieldInfo _cameraDistanceField;
        private float _cameraOriginal, _cameraApplied;
        private Agent _cameraPlayer;
        private bool _cameraFailed;
        private const float CameraExtra = 3.0f;
        private void RestorePlayerCamera()
        {
            try {
                if (_cameraScreen != null && _cameraDistanceField != null) {
                    float current = (float)_cameraDistanceField.GetValue(_cameraScreen);
                    if (Math.Abs(current - _cameraApplied) < 0.001f)
                        _cameraDistanceField.SetValue(_cameraScreen, _cameraOriginal);
                }
            } catch (Exception) {}
            _cameraScreen = null; _cameraDistanceField = null; _cameraPlayer = null;
        }
        private void PlayerCamera()
        {
            if (_cameraFailed) return;
            try {
                Agent player = Mission.MainAgent; Rig rig;
                if (player == null || !player.IsActive() ||
                    !_byAgent.TryGetValue(player, out rig) ||
                    rig.State == St.Dead || rig.State == St.Gone) {
                    RestorePlayerCamera(); return;
                }
                object screen = TaleWorlds.ScreenSystem.ScreenManager.TopScreen;
                if (screen == null || screen.GetType().FullName !=
                    "TaleWorlds.MountAndBlade.View.Screens.MissionScreen") return;
                if (!Object.ReferenceEquals(screen, _cameraScreen)) {
                    RestorePlayerCamera();
                    var t = screen.GetType();
                    var prop = t.GetProperty("Mission");
                    if (prop == null || !Object.ReferenceEquals(prop.GetValue(screen, null), Mission)) return;
                    var field = t.GetField("_cameraSpecialTargetDistanceToAdd",
                        System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
                    if (field == null || field.FieldType != typeof(float)) {
                        _cameraFailed = true; Log("player camera: unsupported camera API"); return;
                    }
                    _cameraScreen = screen; _cameraDistanceField = field;
                    _cameraOriginal = (float)field.GetValue(screen);
                    _cameraApplied = _cameraOriginal + CameraExtra;
                }
                if (_cameraPlayer != player) {
                    _cameraPlayer = player;
                    Mission.CameraIsFirstPerson = false;
                    Log("player camera: Droideka " + player.Index + " third-person offset +" + CameraExtra + " m");
                }
                if (Math.Abs((float)_cameraDistanceField.GetValue(screen) - _cameraApplied) > 0.001f)
                    _cameraDistanceField.SetValue(screen, _cameraApplied);
            } catch (Exception e) {
                RestorePlayerCamera(); _cameraFailed = true;
                Log("player camera disabled: " + e.Message);
            }
        }

        // Status messages reflect the actual shield, not visual opacity.
        private void ShieldStatus()
        {
            try {
                Agent player = Mission.MainAgent; Rig r;
                if (player == null || !player.IsActive() || !_byAgent.TryGetValue(player, out r)) {
                    _hudAgent = null; _hudState = -1; _hudBucket = -1; return;
                }
                int state = r.ShieldUp ? 1 : (r.ShieldDownT >= 0f ? 2 : 0);
                int pct = r.ShieldMax > 0f ? (int)Math.Round(100f * r.ShieldHp / r.ShieldMax) : 0;
                pct = Math.Max(0, Math.Min(100, pct));
                int bucket = pct / 10;
                bool changed = player != _hudAgent || state != _hudState;
                if (!changed && (_time < _hudNext || bucket == _hudBucket)) return;
                _hudAgent = player; _hudState = state; _hudBucket = bucket; _hudNext = _time + 2f;
                InformationManager.DisplayMessage(new InformationMessage(
                    "DROIDEKA SHIELD: " + (state == 1 ? "UP" : state == 2 ? "BROKEN" : "DOWN") +
                    " | " + pct + "% (" + Math.Round(r.ShieldHp) + "/" + Math.Round(r.ShieldMax) + ")"));
            } catch (Exception) { }
        }
        private void Tick(Rig r, float dt, Vec3 cam, bool hasCam)
        {
            if (r.State == St.Gone)
            {
                if ((object)r.Root != null) { HideRig(r); r.Root = null; }
                return;
            }
            Agent a = r.A;
            bool alive = r.State != St.Dead && a.IsActive();
            Vec3 pos = alive ? a.Position : r.LastPos;
            Vec3 move = r.HasPos ? pos - r.LastPos : Vec3.Zero;
            move.z = 0f;
            float dist = move.Length; if (dist > 3f) dist = 0f;
            r.Speed = r.Speed * 0.8f + (dist / dt) * 0.2f;
            r.LastPos = pos; r.HasPos = true;
            r.StateT += dt;

            if (alive) Brain(r, dt);

            // facing
            if (alive)
            {
                float want = r.Yaw;
                if (r.State == St.Rolling || r.State == St.Folding)
                {
                    if (dist > 0.01f) want = (float)Math.Atan2(-move.x, move.y);
                }
                else { Vec3 look = a.LookDirection; if (r.State == St.Deployed && a.Controller != AgentControllerType.Player && r.FxEnemy != null && r.FxEnemy.IsActive() && r.EnemyDist <= _aimRange) { look = r.FxEnemy.Position - a.Position; } if (look.AsVec2.LengthSquared > 1e-4f) want = (float)Math.Atan2(-look.x, look.y); }
                float rate = (r.State == St.Rolling ? _rollTurnRate : _turnRate) * dt;
                float d = DkMath.Wrap(want - r.Yaw);
                                // The turn table contains root-relative joint poses. Its yaw curve must match the authored world-space stepping arc.
                // Normal locomotion keeps the original distance-driven walk. Only stationary deployed heading changes get pivot steps.
                if (r.State == St.Deployed && r.Speed <= 0.07f)
                {
                    if (r.TurnClip != null && r.TurnT >= r.TurnClip.Length(_anim.Fps))
                    {
                        r.TurnClip = null; r.TurnT = 0f; StartBlend(r, 0.18f);
                    }
                    if (r.TurnClip == null)
                    {
                        int turn = DkTurn.Choose(d);
                        DkClip clip;
                        if (turn != 0 && _anim.Clips.TryGetValue(DkTurn.Name(turn), out clip))
                        {
                            r.TurnClip = clip; r.TurnDegrees = turn; r.TurnStartYaw = r.Yaw; r.TurnT = 0f;
                            r.Walking = false; StartBlend(r, 0.16f);
                            Log("planted turn agent " + a.Index + " " + turn + " deg");
                        }
                        else if (turn != 0) r.Yaw += d > rate ? rate : (d < -rate ? -rate : d);
                    }
                    if (r.TurnClip != null)
                    {
                        float duration = r.TurnClip.Length(_anim.Fps);
                        r.TurnT = Math.Min(duration, r.TurnT + dt);
                        r.Yaw = DkTurn.Heading(r.TurnStartYaw, r.TurnDegrees, r.TurnT, duration);
                    }
                }
                else
                {
                    if (r.TurnClip != null) { r.TurnClip = null; r.TurnT = 0f; StartBlend(r, 0.2f); }
                    r.Yaw += d > rate ? rate : (d < -rate ? -rate : d);
                }
                r.Yaw = DkMath.Wrap(r.Yaw);
                float wp = (float)Math.Asin(Math.Max(-_pitchMax, Math.Min(_pitchMax, a.LookDirection.z)));
                r.Pitch += (wp - r.Pitch) * Math.Min(1f, dt * 6f);
            }
            Mat3 yawM = DkMath.Axis(new Vec3(0f, 0f, 1f, -1f), r.Yaw);
            float fwd = Vec3.DotProduct(move, yawM.f);

            // pose
            int n = _anim.Parts.Length;
            switch (r.State)
            {
                case St.Deployed:
                    {
                        if (r.TurnClip != null) { r.TurnClip.Sample(r.TurnT, _anim.Fps, n, r.Tmp); break; }
                        bool walk = r.Speed > 0.07f;
                        if (walk != r.Walking) { r.Walking = walk; StartBlend(r, _blend); }
                        if (walk) { if (dist > 0.0001f) { bool back = r.WalkingBackward ? fwd < dist * 0.15f : fwd < -dist * 0.15f; if (back != r.WalkingBackward) { r.WalkingBackward = back; Log("walk direction agent " + a.Index + (back ? " backward" : " forward")); } } r.Cycle += DkWalk.PhaseDelta(dist, dt, _walkSpeed, _anim.V("walk_cycle", 0.94f) * _bodyScale, r.WalkingBackward); _anim.Clips["walk"].Sample(r.Cycle * _anim.Clips["walk"].Length(_anim.Fps), _anim.Fps, n, r.Tmp); Steps(r, pos); }
                        else { r.ClipT += dt; _anim.Clips["idle"].Sample(r.ClipT, _anim.Fps, n, r.Tmp); }
                        break;
                    }
                case St.Folding:
                    {
                        r.ClipT += dt * _foldSpeed;
                        DkClip c = _anim.Clips["fold"];
                        c.Sample(r.ClipT, _anim.Fps, n, r.Tmp);
                        if (r.ClipT >= c.Length(_anim.Fps)) { SetState(r, St.Rolling); r.Spin = _anim.V("fold_end_spin", 0f); Sound(_sLand, pos); }
                        break;
                    }
                case St.Rolling:
                    r.Spin -= fwd / Math.Max(0.2f, _anim.V("ball_radius", 0.5f) * _bodyScale);
                    Ball(r.Spin, r.Tmp);
                    break;
                case St.Spindown:
                    {
                        float u = Math.Min(1f, r.StateT / 0.4f); float e = 1f - (1f - u) * (1f - u);
                        r.Spin = r.SpinFrom + (r.SpinTo - r.SpinFrom) * e;
                        Ball(r.Spin, r.Tmp);
                        if (u >= 1f) { StartBlend(r, 0.25f); SetState(r, St.Unfolding); Sound(_sUnfold, pos); Sound(_sUnfoldLegs, pos); }
                        break;
                    }
                case St.Unfolding:
                    {
                        r.ClipT += dt * _unfoldSpeed;
                        DkClip c = _anim.Clips["unfold"];
                        c.Sample(r.ClipT, _anim.Fps, n, r.Tmp);
                        if (r.ClipT >= c.Length(_anim.Fps))
                        {
                            StartBlend(r, _blend); SetState(r, St.Deployed); r.Walking = false; r.ClipT = 0f; _sUnfolds++; FxFirstDeploy(r);
                            if (_shieldOn && r.ShieldHp > 0f && r.ShieldDownT < 0f) RaiseShield(r);
                            if (r.WantFire) Sound(_sAim, pos);
                        }
                        break;
                    }
                case St.Dead:
                    {
                        if (r.DiedRolled) { Ball(r.Spin, r.Tmp); break; }   // killed while rolled up: the ball stops where it is
                        DkClip c = _anim.Clips["brace"];
                        c.Sample(c.Length(_anim.Fps), _anim.Fps, n, r.Tmp);
                        break;
                    }
            }
            if (r.BlendT < r.BlendLen)
            {
                r.BlendT += dt;
                DkMath.Blend(r.Snap, 0, r.Tmp, 0, Math.Min(1f, r.BlendT / r.BlendLen), n, r.Pose);
            }
            else Array.Copy(r.Tmp, r.Pose, r.Pose.Length);

            // shield + hull bookkeeping
            if (alive) Health(r, dt, pos);

            // root frame
            float drop = 0f, tilt = 0f;
            if (r.State == St.Dead && !r.DiedRolled) { float k = Math.Min(1f, r.StateT / 0.7f); drop = 0.18f * k; tilt = 0.22f * k; }
            Vec3 rootPos = pos; rootPos.z -= drop * _bodyScale;
            if (_rootMotionUnfold && r.State == St.Unfolding)
            {
                // the clip rolls in from behind and stops at the agent's position (unfold_root_motion = 1)
                float back = Math.Max(0f, 1f - r.ClipT / Math.Max(0.1f, _anim.Clips["unfold"].Length(_anim.Fps) * 0.5f)) * 2.37f;
                rootPos -= yawM.f * (back * _bodyScale);
            }
            Mat3 rootM = tilt > 0f ? DkMath.Mul(yawM, DkMath.Axis(new Vec3(1f, 0f, 0f, -1f), -tilt)) : yawM;
            MatrixFrame root = DkMath.MF(rootM, rootPos);

            // LOD: pose every frame near the camera, every 2nd / 4th frame further out, never beyond lod_cull (hierarchy only)
            float camD = hasCam ? cam.Distance(pos) : 0f;
            bool posePass = true;
            if (_hierarchy && hasCam)
            {
                if (camD > _lodCull) posePass = r.PoseFrameSkip++ % 30 == 0;
                else if (camD > _lodMid) posePass = r.PoseFrameSkip++ % 4 == 0;
                else if (camD > _lodNear) posePass = r.PoseFrameSkip++ % 2 == 0;
            }
            if ((object)r.Root != null)
            {
                r.Root.SetFrame(ref root);
                if (posePass || !_hierarchy) ApplyPose(r, root);
                ShieldFrame(r, root, dt);
            }
            RollSound(r, pos, camD);
            r.RecoilL = Math.Max(0f, r.RecoilL - dt * 0.6f); r.RecoilR = Math.Max(0f, r.RecoilR - dt * 0.6f);
        }

        private void StartBlend(Rig r, float len)
        {
            Array.Copy(r.Pose, r.Snap, r.Pose.Length); r.BlendT = 0f; r.BlendLen = len;
        }

        // the rolled ball: the roll pose spun about the ball's side axis (spin < 0 = rolling forward)
        private void Ball(float spin, float[] o)
        {
            DkClip c = _anim.Clips["roll"]; int n = _anim.Parts.Length;
            Vec3 ca = _anim.V3("ball_ca", new Vec3(0f, 0.077f, 0.487f, -1f)), cb = _anim.V3("ball_cb", new Vec3(0f, 0.24f, 0.437f, -1f));
            Mat3 S = DkMath.Axis(new Vec3(1f, 0f, 0f, -1f), spin);
            for (int p = 0; p < n; p++)
            {
                int i = p * 7;
                Mat3 R = DkMath.Mul(S, DkMath.QM(c.Data[i], c.Data[i + 1], c.Data[i + 2], c.Data[i + 3]));
                float x, y, z, w; DkMath.MQ(R, out x, out y, out z, out w);
                Vec3 og = DkMath.Mul(S, new Vec3(c.Data[i + 4], c.Data[i + 5], c.Data[i + 6], -1f) - ca) + cb;
                o[i] = x; o[i + 1] = y; o[i + 2] = z; o[i + 3] = w; o[i + 4] = og.x; o[i + 5] = og.y; o[i + 6] = og.z;
            }
        }

        private MatrixFrame PartLocal(Rig r, int p)
        {
            int i = p * 7; float[] q = r.Pose;
            Mat3 m = DkMath.QM(q[i], q[i + 1], q[i + 2], q[i + 3]);
            Vec3 o = new Vec3(q[i + 4], q[i + 5], q[i + 6], -1f);
            return DkMath.MF(m, o);
        }

        private bool ArmsAim(Rig r) { return r.State == St.Deployed; }

        // part frame in droideka space incl. the aim pitch of the gun arms and the recoil of the hands
        private MatrixFrame PartFrame(Rig r, int p)
        {
            MatrixFrame f = PartLocal(r, p);
            if (!ArmsAim(r)) return f;
            bool left = Array.IndexOf(_anim.ArmL, p) >= 0, right = !left && Array.IndexOf(_anim.ArmR, p) >= 0;
            if (!left && !right) return f;
            MatrixFrame up = PartLocal(r, left ? _anim.UpperL : _anim.UpperR);
            Mat3 pm = DkMath.Axis(new Vec3(1f, 0f, 0f, -1f), r.Pitch);
            f = DkMath.MF(DkMath.Mul(pm, f.rotation), up.origin + DkMath.Mul(pm, f.origin - up.origin));
            float rc = left ? r.RecoilL : r.RecoilR;
            if (rc > 0f && p == (left ? _anim.HandL : _anim.HandR)) f.origin = f.origin - f.rotation.f * (rc / 0.1f * _recoil);
            return f;
        }

        private void ApplyPose(Rig r, MatrixFrame root)
        {
            for (int p = 0; p < r.P.Length; p++)
            {
                MatrixFrame f = PartFrame(r, p); f.origin = f.origin * _bodyScale; f.rotation.s = f.rotation.s * _bodyScale; f.rotation.f = f.rotation.f * _bodyScale; f.rotation.u = f.rotation.u * _bodyScale;
                if (!_hierarchy) f = DkMath.Compose(root, f);
                r.P[p].SetFrame(ref f);
            }
        }

        private void ShieldFrame(Rig r, MatrixFrame root, float dt)
        {
            bool show = r.ShieldUp && (r.State == St.Deployed || FxRollShield(r));
            float target = show ? 1f : 0f;
            r.ShieldScale += (target - r.ShieldScale) * Math.Min(1f, dt * 8f);
            if (r.ShieldScale < 0.02f) { if (r.Shield.GetVisibilityExcludeParents()) r.Shield.SetVisibilityExcludeParents(false); return; }
            bool flick = r.ShieldMax > 0f && r.ShieldHp < r.ShieldMax * _flickerBelow && ((int)(_time * 14f) % 3 == 0);
            bool vis = !flick;
            if (r.Shield.GetVisibilityExcludeParents() != vis) r.Shield.SetVisibilityExcludeParents(vis);
            r.Flash = Math.Max(0f, r.Flash - dt);
            float sc = _shieldScale * r.ShieldScale * (1f + r.Flash * 0.3f);
            Vec3 s = new Vec3(sc, 0f, 0f, -1f), f = new Vec3(0f, sc, 0f, -1f), u = new Vec3(0f, 0f, sc, -1f);
            Mat3 m = new Mat3(in s, in f, in u);
            MatrixFrame sf = DkMath.MF(m, new Vec3(0f, 0f, _shieldHeight, -1f));
            if (!_hierarchy) sf = DkMath.Compose(root, sf);
            r.Shield.SetFrame(ref sf);
            if (_shieldAlpha >= 0f) { try { r.Shield.SetAlpha(_shieldAlpha); } catch (Exception) { _shieldAlpha = -1f; } }
            if (_hasTint) ShieldTint(r, dt);
        }

        private void ShieldTint(Rig r, float dt)   // droideka_fix1: the bubble brightness = shield_tint, brighter for shield_hit_time after a stopped bolt
        {
            if (r.Blocked != r.TintBlocked) { r.TintBlocked = r.Blocked; r.Glow = _shieldHitTime; }
            else if (r.Glow > 0f) r.Glow = Math.Max(0f, r.Glow - dt);
            float k = 1f + _shieldHitBoost * (r.Glow / _shieldHitTime);
            uint c = (_shieldTint & 0xFF000000u) | (TintCh(_shieldTint >> 16, k) << 16) | (TintCh(_shieldTint >> 8, k) << 8) | TintCh(_shieldTint, k);
            if (c == r.TintNow) return;
            r.TintNow = c;
            try { r.Shield.SetFactorColor(c); } catch (Exception) { _hasTint = false; }
        }
        private static uint TintCh(uint v, float k) { float x = (v & 0xFFu) * k + 0.5f; return x >= 255f ? 255u : (uint)x; }

        private void RaiseShield(Rig r)
        {
            if (r.ShieldUp) return;
            r.ShieldUp = true; r.ShieldScale = 0f;
            Sound(_sShieldOn, r.LastPos + new Vec3(0f, 0f, 1f, -1f));
        }

        private void DropShield(Rig r, bool broken)
        {
            if (!r.ShieldUp) return;
            r.ShieldUp = false;
            Sound(_sShieldOff, r.LastPos + new Vec3(0f, 0f, 1f, -1f));
            if (broken) { r.ShieldDownT = _time; r.ShieldBreaks++; _sBreaks++; Log("agent " + r.A.Index + " shield BROKEN after " + r.Blocked + " stopped bolts"); }
        }

        private void Health(Rig r, float dt, Vec3 pos)
        {
            float h = r.A.Health;
            if (h < r.LastHealth - 0.5f)
            {
                if (_time - r.HitSoundT > 0.35f) { r.HitSoundT = _time; Sound(_sHit, pos + new Vec3(0f, 0f, 1f, -1f)); }
                Log("agent " + r.A.Index + " hull hit " + (r.LastHealth - h).ToString("0") + " -> " + h.ToString("0") + (r.ShieldUp ? " (through the shield: melee / blast / slug)" : ""));
            }
            r.LastHealth = h;
            r.SinceShieldHit += dt;
            if (!_shieldOn) return;
            if (r.ShieldDownT >= 0f)
            {
                if (_time - r.ShieldDownT >= _brokenDelay)
                {
                    r.ShieldDownT = -1f; r.ShieldHp = Math.Max(r.ShieldHp, r.ShieldMax * _restartFraction);
                    Log("agent " + r.A.Index + " shield BACK " + _brokenDelay.ToString("0.#", CultureInfo.InvariantCulture) + " s after it broke, at " + r.ShieldHp.ToString("0") + "/" + r.ShieldMax.ToString("0") + (r.State == St.Deployed ? "" : " (raised when it is deployed again)"));
                    if (r.State == St.Deployed) RaiseShield(r);
                }
                return;
            }
            // recharge: starts regen_delay s after the last SHIELD hit (hull hits do not matter), refills regen_per_sec per second
            if (r.SinceShieldHit > _regenDelay && r.ShieldHp < r.ShieldMax && (_regenWhileRolled || r.State == St.Deployed))
            {
                if (!r.Regen) { r.Regen = true; r.RegenFrom = r.ShieldHp; Log("agent " + r.A.Index + " shield recharge starts at " + r.ShieldHp.ToString("0") + "/" + r.ShieldMax.ToString("0") + " (" + r.SinceShieldHit.ToString("0.0", CultureInfo.InvariantCulture) + " s since the last shield hit)"); }
                r.ShieldHp = Math.Min(r.ShieldMax, r.ShieldHp + _regenPerSec * dt);
                if (r.ShieldHp >= r.ShieldMax) { r.Regen = false; r.Recharges++; _sRecharges++; Log("agent " + r.A.Index + " shield FULL again " + r.ShieldHp.ToString("0") + "/" + r.ShieldMax.ToString("0") + " (recharged from " + r.RegenFrom.ToString("0") + ")"); }
            }
            bool canHave = (r.State == St.Deployed && (_shieldWhileWalking || !r.Walking)) || FxRollShield(r);
            if (canHave && !r.ShieldUp && r.ShieldHp > 0f) RaiseShield(r);
            if (!canHave && r.ShieldUp) DropShield(r, false);
        }

        // ------------------------------------------------------------------ brain: roll or deploy
        private void Brain(Rig r, float dt)
        {
            Agent a = r.A;
            r.CheckT -= dt;
            if (r.CheckT <= 0f)
            {
                r.CheckT = 0.5f;
                r.EnemyDist = FxNearest(a, r, FxRadius());
                r.TargetDist = 0f; r.OrderedMove = false;
                try
                {
                    Vec2 tp = Vec2.Invalid;
                    if (a.Formation != null && !a.IsDetachedFromFormation) {
                        var order = a.Formation.GetReadonlyMovementOrderReference().OrderType;
                        r.OrderedMove = order == OrderType.Move || order == OrderType.MoveToLineSegment || order == OrderType.MoveToLineSegmentWithHorizontalLayout || order == OrderType.AdvanceTenPaces || order == OrderType.FallBackTenPaces;
                        WorldPosition place = a.Formation.GetOrderPositionOfUnit(a);
                        if (place.IsValid) { tp = place.AsVec2; r.OrderedDestination = place; }
                        else if (r.OrderedMove && a.Formation.OrderPositionIsValid) { r.OrderedDestination = new WorldPosition(Mission.Scene, a.Formation.OrderGroundPosition); tp = r.OrderedDestination.AsVec2; }
                        else r.OrderedMove = false;
                    }
                    if (!tp.IsValid) tp = a.GetTargetPosition();
                    if (tp.IsValid && tp.LengthSquared > 1e-4f) r.TargetDist = tp.Distance(a.Position.AsVec2);
                }
                catch (Exception) { r.TargetDist = 0f; r.OrderedMove = false; }
                if (r.Mult && _time - r.SpeedFixT > 2f) { SpeedMode(r, true); }
            }
            bool player = a.Controller == AgentControllerType.Player;
            if (player && !r.WasPlayer) r.PlayerRollRequested = r.State == St.Folding || r.State == St.Rolling;
            if (!player) r.PlayerRollRequested = false;
            r.WasPlayer = player;
            if (player && Mission.MainAgent == a && _rolling &&
                Mission.Mode == MissionMode.Battle && Mission.InputManager != null &&
                Mission.InputManager.IsKeyPressed(TaleWorlds.InputSystem.InputKey.J))
            {
                r.PlayerRollRequested = !r.PlayerRollRequested;
                Log("player roll toggle agent " + a.Index + " -> " + (r.PlayerRollRequested ? "roll" : "deploy"));
            }
            bool retreat = false; try { retreat = a.IsRetreating(); } catch (Exception) { }
            bool enemyNear = r.EnemyDist <= _unfoldDistance;
            bool wantRoll = player ? (_rolling && r.PlayerRollRequested) : FxWantRoll(r, player, retreat, enemyNear, dt);
            if (r.ScriptedRoll && (player || !r.OrderedMove || r.TargetDist <= _arriveDistance || r.State != St.Rolling)) { a.DisableScriptedMovement(); r.ScriptedRoll = false; }
            switch (r.State)
            {
                case St.Deployed:
                    bool chargeOrder = false;
                    try { if (a.Formation != null) { var order = a.Formation.GetReadonlyMovementOrderReference().OrderType; chargeOrder = order == OrderType.Charge || order == OrderType.ChargeWithTarget; } } catch (Exception) { }
                    bool holdForFire = !player && !retreat && chargeOrder && r.FxEnemy != null && r.FxEnemy.IsActive() && r.EnemyDist <= _aimRange;
                    a.SetMaximumSpeedLimit(holdForFire ? 0.01f : _walkSpeed, false);
                    if (r.Speed > 0.07f && r.WalkSpeedLogs < 12 && _time >= r.WalkSpeedLogT) { r.WalkSpeedLogs++; r.WalkSpeedLogT = _time + 2f; Log("walk speed agent " + a.Index + " actual=" + r.Speed.ToString("0.00") + " native limit=" + a.GetCurrentSpeedLimit().ToString("0.00") + " requested=" + _walkSpeed.ToString("0.00")); }
                    if (holdForFire != r.HoldForFire) { r.HoldForFire = holdForFire; Log("agent " + a.Index + (holdForFire ? " holds firing position" : " resumes movement") + ", enemy " + r.EnemyDist.ToString("0") + " m"); }
                    if (r.Walking && !r.WalkLogged && r.WalkLogs < 3)
                    {
                        r.WalkLogged = true; r.WalkLogs++;
                        Log("agent " + a.Index + " walks deployed, shield " + (r.ShieldUp ? "up" : "down") + ": target " + r.TargetDist.ToString("0") + " m, enemy " + r.EnemyDist.ToString("0") + " m (it rolls only when the target is > " + _rollMinDistance + " m away and no enemy is within " + _unfoldDistance + " m)");
                    }
                    if (!r.Walking) r.WalkLogged = false;
                    if (wantRoll && (player ? (r.StateT > 0.35f && _time - r.LastShotT > 0.35f) : (r.StateT > (r.OrderedMove ? 0.35f : _modeMinTime) && (r.OrderedMove || (_time - r.LastShotT > _refoldAfterShot && _time >= r.NoRollUntil)))))
                    {
                        r.StallT = 0f;
                        StartBlend(r, 0.15f); SetState(r, St.Folding); r.Walking = false; if (!FxKeepShieldOnFold()) DropShield(r, false); FxFirstRoll(r);
                        Sound(_sFold, a.Position); Sound(_sFoldLegs, a.Position); _sRolls++;
                        Log("agent " + a.Index + " folds: target " + r.TargetDist.ToString("0") + " m, enemy " + r.EnemyDist.ToString("0") + " m" + (retreat ? " (retreating)" : ""));
                    }
                    r.WantFire = false;
                    break;
                case St.Folding:
                    a.SetMaximumSpeedLimit(0.4f, false);
                    break;
                case St.Rolling:
                    if (!r.Mult) SpeedMode(r, true);
                    if (r.OrderedMove && r.TargetDist > _arriveDistance && !player) {
                        if (!r.ScriptedRoll || r.CheckT >= 0.49f) { WorldPosition dest = r.OrderedDestination; a.SetScriptedPosition(ref dest, false, Agent.AIScriptedFrameFlags.GoToPosition | Agent.AIScriptedFrameFlags.NoAttack | Agent.AIScriptedFrameFlags.NeverSlowDown); r.ScriptedRoll = true; }
                    }
                    a.SetMaximumSpeedLimit(-1f, false);
                    if (_time >= r.RollSpeedLogT) { r.RollSpeedLogT = _time + 2f; Log("roll speed agent " + a.Index + " actual=" + r.Speed.ToString("0.00") + " limit=" + a.GetCurrentSpeedLimit().ToString("0.00") + " target=" + r.TargetDist.ToString("0") + " ordered=" + r.OrderedMove); }
                    // once rolled it keeps rolling until it has arrived (arrive_distance), an enemy is within unfold_distance,
                    // the AI wants to shoot with an enemy within fire_unfold_distance, or it has stood still for roll_stall_time
                    if (r.Speed < 0.5f) r.StallT += dt; else r.StallT = 0f;
                    bool stalled = !player && _rollStallTime > 0f && r.StallT > _rollStallTime;
                    bool moveOn = FxMoveOn(r, enemyNear);
                    bool keepRolling = _rolling && (player ? r.PlayerRollRequested : (moveOn || (retreat && r.EnemyDist > 8f)));
                    if ((!keepRolling || stalled) && r.StateT > (player ? 0.1f : (r.OrderedMove ? 0.1f : Math.Min(_modeMinTime, 1.5f))))
                    {
                        if (stalled && keepRolling) r.NoRollUntil = _time + _rollStallWait;
                        r.StallT = 0f;
                        if (r.ScriptedRoll) { a.DisableScriptedMovement(); r.ScriptedRoll = false; }
                        SpeedMode(r, false);
                        r.SpinFrom = r.Spin;
                        float target = _anim.V("unfold_start_spin", 0f);
                        float d = (r.Spin - target) % (float)(2 * Math.PI); if (d < 0f) d += (float)(2 * Math.PI);
                        r.SpinTo = r.Spin - d;                                   // forward roll only
                        SetState(r, St.Spindown);
                        Log("agent " + a.Index + " unfolds: target " + r.TargetDist.ToString("0") + " m, enemy " + r.EnemyDist.ToString("0") + " m" + (r.WantFire ? " (wants to fire)" : "") + (stalled ? " (stood still as a ball)" : "") + (r.TargetDist < _arriveDistance ? " (arrived)" : ""));
                    }
                    break;
                case St.Spindown:
                case St.Unfolding:
                    if (r.Mult) SpeedMode(r, false);
                    a.SetMaximumSpeedLimit(r.State == St.Spindown ? 1.5f : 0.3f, false);
                    break;
            }
        }

        private void SpeedMode(Rig r, bool roll)
        {
            try
            {
                Agent a = r.A;
                if (roll) { a.AgentDrivenProperties.SetStat(DrivenProperty.MaxSpeedMultiplier, Math.Max(a.AgentDrivenProperties.GetStat(DrivenProperty.MaxSpeedMultiplier), _rollMult)); }
                else a.UpdateAgentProperties();   // back to the stock value from the game's model
                if (roll) a.UpdateCustomDrivenProperties();
                r.Mult = roll; r.SpeedFixT = _time;
            }
            catch (Exception e) { _rollMult = 1f; _f.Log("WARN roll speed change failed (" + e.Message + "); rolling keeps the normal run speed"); r.Mult = false; }
        }

        private float NearestEnemy(Agent a, float radius)
        {
            float best = 999f;
            if (a.Team == null) return best;
            _near.Clear();
            Mission.GetNearbyEnemyAgents(a.Position.AsVec2, radius, a.Team, _near);
            for (int i = 0; i < _near.Count; i++)
            {
                Agent o = _near[i];
                if (o == null || !o.IsActive() || o.IsMount) continue;
                float d = o.Position.Distance(a.Position);
                if (d < best) best = d;
            }
            return best;
        }

        // ------------------------------------------------------------------ fire
        public override void OnAgentShootMissile(Agent shooter, EquipmentIndex weaponIndex, Vec3 position, Vec3 velocity, Mat3 orientation, bool hasRigidBody, int forcedMissileIndex)
        {
            if (_f.Off || _rigs.Count == 0) return;
            try
            {
                Rig r;
                if (shooter == null || !_byAgent.TryGetValue(shooter, out r) || (int)weaponIndex < 0) return;
                MissionWeapon w = shooter.Equipment[weaponIndex];
                if (w.IsEmpty || w.Item == null || (_gunItem != null && w.Item != _gunItem)) return;
                _sCharges++; FxEngineShot(r);
                Mission.Missile charge = null;
                MBReadOnlyList<Mission.Missile> list = Mission.MissilesList;
                for (int i = list.Count - 1; i >= 0 && i >= list.Count - 4; i--)
                {
                    Mission.Missile m = list[i];
                    if (m != null && m.ShooterAgent == shooter) { charge = m; break; }
                }
                if (charge != null) { _handled.Add(charge.Index); Vec3 down = new Vec3(0f, 0f, -_sinkSpeed, -1f); charge.SetVelocity(in down); _sChargesSunk++; }
                if (r.State != St.Deployed || r.StateT < 0.2f)
                {
                    // a ball far from every enemy rolls on (the shot is dropped); nearer than fire_unfold_distance the shot request unfolds it
                    if (r.State != St.Rolling || r.EnemyDist <= _fireUnfoldDistance) r.WantFire = true;
                    _sDropped++; return;
                }
                if (shooter.Controller != AgentControllerType.Player && r.EnemyDist > _aimRange) return;
                Vec3 dir = velocity; if (dir.LengthSquared < 1e-6f) dir = orientation.f; dir.Normalize();
                Vec3 aim = AimPoint(shooter, position, dir);
                Burst b = new Burst(); b.R = r; b.Left = _burstBolts; b.Next = _time; b.Aim = aim;
                _bursts.Add(b);
                r.LastShotT = _time;
            }
            catch (Exception e) { _f.Fail("Droideka.OnAgentShootMissile", e); HideAll(); }
        }

        private Vec3 AimPoint(Agent shooter, Vec3 from, Vec3 dir)
        {
            float best = _aimRange; Vec3 end = from + dir * _aimRange;
            try { float d; Agent hit = Mission.RayCastForClosestAgent(from + dir * 0.5f, end, shooter.Index, 0.2f, out d); if (hit != null && d + 0.5f < best) best = d + 0.5f; } catch (Exception) { }
            try { float c; Vec3 p; if (Mission.Scene.RayCastForClosestEntityOrTerrain(from, end, out c, out p, 0.01f, BodyFlags.CommonCollisionExcludeFlagsForCombat)) if (c < best) best = c; } catch (Exception) { }
            return from + dir * best;
        }

        private void Bursts()
        {
            for (int i = _bursts.Count - 1; i >= 0; i--)
            {
                Burst b = _bursts[i];
                if (_time < b.Next) continue;
                Rig r = b.R;
                if (r.State != St.Deployed || !r.A.IsActive() || (object)r.Root == null) { _bursts.RemoveAt(i); continue; }
                FireBolt(r, b.Aim);
                b.Left--; b.Next = _time + _boltGap;
                if (b.Left <= 0) { _bursts.RemoveAt(i); _echoAt = _time + 0.35f; _echoPos = r.LastPos; }
            }
        }

        private void FireBolt(Rig r, Vec3 aim)
        {
            if (_boltItem == null) return;
            bool left = (r.NextBarrel % 2) == 0;
            List<Vec3> mz = left ? _anim.MuzzleL : _anim.MuzzleR;
            if (mz.Count == 0) return;
            Vec3 local = mz[(r.NextBarrel / 2) % mz.Count];
            r.NextBarrel++;
            MatrixFrame root = r.Root.GetFrame();   // root frame of this frame (set in Tick)
            MatrixFrame hand = PartFrame(r, left ? _anim.HandL : _anim.HandR);
            Vec3 muzzle = root.origin + DkMath.Mul(root.rotation, (hand.origin + DkMath.Mul(hand.rotation, local)) * _bodyScale);
            Vec3 barrel = DkMath.Mul(root.rotation, DkMath.Mul(hand.rotation, new Vec3(0f, 1f, 0f, -1f)));
            float dist = (aim - muzzle).Length;
            float tof = dist / _boltSpeed;
            Vec3 target = aim; target.z += 0.5f * MBGlobals.Gravity * tof * tof;
            Vec3 dir = target - muzzle; if (dir.LengthSquared < 1e-4f) dir = barrel; dir.Normalize();
            if (_spread > 0f)
            {
                float a = _spread * 0.0174533f;
                Vec3 side = Vec3.CrossProduct(dir, Vec3.Up); if (side.LengthSquared < 1e-4f) side = new Vec3(1f, 0f, 0f, -1f); else side.Normalize();
                Vec3 upv = Vec3.CrossProduct(side, dir);
                dir = dir + side * (a * (MBRandom.RandomFloat * 2f - 1f)) + upv * (a * (MBRandom.RandomFloat * 2f - 1f)); dir.Normalize();
            }
            Vec3 start = muzzle + dir * 0.05f;
            Mat3 rot = Mat3.Identity; rot.f = dir; rot.u = Vec3.Up; rot.Orthonormalize();
            Banner banner = null; try { if (r.A.Origin != null) banner = r.A.Origin.Banner; } catch (Exception) { }
            MissionWeapon mw = new MissionWeapon(_boltItem, null, banner, (short)1);
            Mission.Missile mis = Mission.AddCustomMissile(r.A, mw, start, dir, rot, _boltSpeed, _boltSpeed, false, null, -1);
            if (mis == null) return;
            try { if (mis.Entity != null) { int count = mis.Entity.MultiMeshComponentCount; if (count == 0) { MetaMesh beam = MetaMesh.GetCopy("blaster_bolt_long_red", false, true); if (beam != null) mis.Entity.AddMultiMesh(beam, true); } if (r.Shots < 2) Log("custom bolt visual: item=" + _boltItem.StringId + " mesh components before=" + count + " after=" + mis.Entity.MultiMeshComponentCount); } } catch (Exception e) { if (r.Shots < 2) Log("bolt visual check: " + e.Message); }
            _own.Add(mis.Index); // Real outgoing bolts may meet opposing shields. Only proxy charges are pre-handled.
            if (left) r.RecoilL = 0.1f; else r.RecoilR = 0.1f;
            r.Shots++; _sBolts++;
            Sound(_sFire, start);
            if (_muzzlePsysId >= 0 && Near(start)) { try { MatrixFrame fr = MatrixFrame.Identity; fr.origin = start; fr.rotation.f = dir; fr.rotation.u = Vec3.Up; fr.rotation.Orthonormalize(); Mission.Scene.CreateBurstParticle(_muzzlePsysId, fr); } catch (Exception) { _muzzlePsysId = -1; } }
            if (r.Shots <= 2 && _debug) Log("agent " + r.A.Index + " bolt from " + (left ? "left" : "right") + " gun " + V(start) + " -> " + V(aim) + " missile " + mis.Index);
        }

        // ------------------------------------------------------------------ the shield (turn bolts away into the ground before they arrive)
        private void ShieldBolts(float dt)
        {
            bool any = false;
            for (int i = 0; i < _rigs.Count; i++) if (_rigs[i].ShieldUp && (_rigs[i].State == St.Deployed || FxRollShield(_rigs[i]))) { any = true; break; }
            if (!any) return;
            MBReadOnlyList<Mission.Missile> list = Mission.MissilesList;
            if (list == null || list.Count == 0) return;
            float R = _shieldRadius;
            for (int k = 0; k < list.Count; k++)
            {
                Mission.Missile m = list[k];
                if (m == null || _handled.Contains(m.Index)) continue;
                MissionWeapon mw = m.Weapon;
                if (mw.IsEmpty || mw.Item == null || !IsBolt(mw)) { _handled.Add(m.Index); continue; }
                Vec3 p = m.GetPosition(), v = m.GetVelocity();
                float speed = v.Length; if (speed < 1f) continue;
                Vec3 dv = v * (1f / speed);
                float reach = speed * dt * _lookahead + 0.3f;
                Agent shooter = m.ShooterAgent;
                Rig best = null; float bestT = float.MaxValue; Vec3 bestEntry = p;
                Vec3 oldPos = m.GetOldPosition();
                for (int i = 0; i < _rigs.Count; i++)
                {
                    Rig r = _rigs[i];
                    if (!r.ShieldUp || (r.State != St.Deployed && !FxRollShield(r)) || r.A == shooter || !r.A.IsActive()) continue;
                    if (!_friendlyBolts && shooter != null && !shooter.IsEnemyOf(r.A)) continue;
                    Vec3 c = r.LastPos; c.z += _shieldHeight;
                    Vec3 rel = p - c;
                    float t = DkShield.Entry(rel.x, rel.y, rel.z, dv.x, dv.y, dv.z, R, reach);
                    Vec3 entry = p;
                    if (t >= 0f) entry = p + dv * t;
                    else if (rel.LengthSquared <= R * R)
                    {
                        // A fast missile can cross the shell between ticks. Check its actual previous segment.
                        Vec3 segment = p - oldPos; float length = segment.Length;
                        if (length <= 0.0001f || length > Math.Max(5f, speed * dt * 4f)) continue;
                        Vec3 sd = segment * (1f / length), before = oldPos - c;
                        float oldT = DkShield.Entry(before.x, before.y, before.z, sd.x, sd.y, sd.z, R, length);
                        if (oldT < 0f) continue; // originated inside the bubble
                        entry = oldPos + sd * oldT;
                        t = oldT - length;
                    }
                    else continue;
                    if (entry.z < r.LastPos.z - 0.1f) continue;
                    // If bubbles overlap, hit the nearest actual entry, not the first registered droid.
                    if (t < bestT) { best = r; bestT = t; bestEntry = entry; }
                }
                if (best != null) Block(best, m, bestEntry, dv, speed, mw);
            }
        }

        private void Block(Rig r, Mission.Missile m, Vec3 entry, Vec3 dv, float speed, MissionWeapon mw)
        {
            _handled.Add(m.Index);
            // Redirect away from the shell, including shots arriving from overhead.
            Vec3 center = r.LastPos; center.z += _shieldHeight;
            Vec3 normal = entry - center; normal.Normalize();
            Vec3 nd = normal - dv * 0.5f; nd.Normalize();
            Vec3 nv = nd * Math.Max(4f, Math.Min(12f, speed * 0.12f));
            m.SetVelocity(in nv);
            float dmg = BoltDamage(m, mw);
            float drain = dmg * _shieldDrain;
            if (r.Regen) { r.Regen = false; Log("agent " + r.A.Index + " shield recharge interrupted at " + r.ShieldHp.ToString("0") + "/" + r.ShieldMax.ToString("0")); }
            r.ShieldHp -= drain; r.SinceShieldHit = 0f; r.Flash = 0.12f; r.Blocked++; _sHitsBlocked++;
            Sound(_sShieldHit, entry);
            if (_shieldPsysId >= 0 && Near(entry)) { try { MatrixFrame fr = MatrixFrame.Identity; fr.origin = entry; Mission.Scene.CreateBurstParticle(_shieldPsysId, fr); } catch (Exception) { _shieldPsysId = -1; } }
            if (r.Blocked <= 12) Log("agent " + r.A.Index + " shield stopped " + mw.Item.StringId + " (damage " + dmg.ToString("0") + ", drain " + drain.ToString("0.0") + ") shield now " + r.ShieldHp.ToString("0") + "/" + r.ShieldMax.ToString("0"));
            if (r.ShieldHp <= 0f) { r.ShieldHp = 0f; DropShield(r, true); }
        }

        // the hit the bolt would have done before armour: launcher thrust damage (wielded ranged weapon of the shooter) + the bolt's own
        private static float BoltDamage(Mission.Missile m, MissionWeapon ammo)
        {
            float d = 0f;
            try { WeaponComponentData u = ammo.CurrentUsageItem; if (u != null) d += u.ThrustDamage; } catch (Exception) { }
            try
            {
                Agent s = m.ShooterAgent;
                if (s != null && s.IsActive())
                {
                    MissionWeapon w = s.WieldedWeapon;
                    if (!w.IsEmpty && w.CurrentUsageItem != null && w.CurrentUsageItem.IsRangedWeapon && w.Item != ammo.Item) d += w.CurrentUsageItem.ThrustDamage;
                }
            }
            catch (Exception) { }
            return d > 0f ? d : 90f;
        }

        private void MissileRemoved(int index) { _handled.Remove(index); _own.Remove(index); }

        // ------------------------------------------------------------------ sound and effects
        private bool Near(Vec3 p)
        {
            try { return Mission.Scene.LastFinalRenderCameraPosition.DistanceSquared(p) < _fxDistance * _fxDistance; } catch (Exception) { return true; }
        }

        private void Sound(int id, Vec3 pos)
        {
            if (id < 0) return;
            try { Mission.MakeSound(id, pos, false, true, -1, -1); } catch (Exception) { }
        }

        private void Sparks(string psys, Vec3 pos, int count)
        {
            if (string.IsNullOrEmpty(psys) || psys == "-" || !Near(pos)) return;
            MatrixFrame fr = MatrixFrame.Identity; fr.origin = pos;
            for (int i = 0; i < count; i++) { try { Mission.AddParticleSystemBurstByName(psys, fr, false); } catch (Exception) { return; } }
        }

        private void Steps(Rig r, Vec3 pos)
        {
            float ph = r.Cycle * 3f;
            if (Math.Floor(ph) != Math.Floor(r.StepPhase)) Sound(_sStep, pos);
            r.StepPhase = ph;
        }

        private void RollSound(Rig r, Vec3 pos, float camD)
        {
            bool want = r.State == St.Rolling && r.Speed > 1f && _sRoll >= 0 && camD < 80f && _rollLoops < _maxRollLoops;
            if (!want) { StopLoop(r); return; }
            _rollLoops++;
            try
            {
                if (r.RollLoop == null) { r.RollLoop = SoundEvent.CreateEvent(_sRoll, Mission.Scene); r.RollLoop.SetPosition(pos); r.RollLoop.Play(); }
                else if (!r.RollLoop.IsPlaying()) { r.RollLoop.Stop(); r.RollLoop = SoundEvent.CreateEvent(_sRoll, Mission.Scene); r.RollLoop.SetPosition(pos); r.RollLoop.Play(); }
                else r.RollLoop.SetPosition(pos);
            }
            catch (Exception) { _sRoll = -1; StopLoop(r); }
        }

        private static void StopLoop(Rig r)
        {
            if (r.RollLoop == null) return;
            try { r.RollLoop.Stop(); } catch (Exception) { }
            r.RollLoop = null;
        }

        // ------------------------------------------------------------------ end / failure
        private void HideRig(Rig r)
        {
            try
            {
                if (r.P != null) for (int i = 0; i < r.P.Length; i++) if ((object)r.P[i] != null) r.P[i].SetVisibilityExcludeParents(false);
                if ((object)r.Shield != null) r.Shield.SetVisibilityExcludeParents(false);
            }
            catch (Exception) { }
            StopLoop(r);
        }

        private void HideAll()
        {
            RestorePlayerCamera();
            foreach (Rig r in _rigs) HideRig(r);
            _rigs.Clear(); _byAgent.Clear(); _bursts.Clear();
        }

        private void Summary(string when)
        {
            if (_sBolts + _sHitsBlocked + _sCharges == 0 && _rigs.Count == 0) return;
            _f.Log("summary (" + when + "): droidekas " + _rigs.Count + ", engine shots " + _sCharges + " (sunk " + _sChargesSunk + ", not deployed " + _sDropped + "), bolts fired " + _sBolts
                + ", enemy bolts stopped by shields " + _sHitsBlocked + ", shield breaks " + _sBreaks + ", shield recharges to full " + _sRecharges + ", folds " + _sRolls + ", unfolds " + _sUnfolds);
        }

        protected override void OnEndMission()
        {
            RestorePlayerCamera();
            try { Summary("mission end"); } catch (Exception) { }
            foreach (Rig r in _rigs) StopLoop(r);
            _rigs.Clear(); _byAgent.Clear(); _bursts.Clear(); _handled.Clear(); _own.Clear();
            base.OnEndMission();
        }

        public override void OnRemoveBehavior()
        {
            RestorePlayerCamera();
            try { if (_subscribed && Mission != null) Mission.OnMissileRemovedEvent -= MissileRemoved; } catch (Exception) { }
            _subscribed = false;
            foreach (Rig r in _rigs) StopLoop(r);
            _rigs.Clear(); _byAgent.Clear(); _bursts.Clear();
            base.OnRemoveBehavior();
        }

        private static string V(Vec3 v) { return v.x.ToString("0.0", CultureInfo.InvariantCulture) + "," + v.y.ToString("0.0", CultureInfo.InvariantCulture) + "," + v.z.ToString("0.0", CultureInfo.InvariantCulture); }
    }
}
