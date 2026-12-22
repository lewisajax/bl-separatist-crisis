// SWTC.Sound - AT-RT main gun (walkers_v3: + wreck blast when an AT-RT is killed, like the speeders; v2 header follows) (walkers_v2, AGENT-WRITTEN PROPOSAL, 2026-12-02). v1 was ride-tested 2026-12-02: AI turret fired
// (234 bolts, 93 hits); the player's gun controls showed 0 ammo and never fired; the damage total overflowed. v2 changes, all marked v2:
//   * ammo watchdog: riders holding the gun controls get their charge topped up (Agent.SetWeaponAmountInSlot / EquipWeaponWithNewEntity)
//     and ONE diagnostic line per rider lists every weapon slot (item, class, ammo class, amount) - the in-game cause of the 0 shows there;
//   * player_input_fire = auto: when the player releases the attack key while holding the gun controls on an AT-RT and the engine shot
//     does not arrive within player_input_wait s, this code fires the burst itself, aimed along the camera (crosshair) - so the player
//     can always fire, whatever the engine does with the controls;
//   * own-hit damage: only real values (0..100000) are added, as a 64-bit total; others are counted as 'no damage value';
//   * rockets: off by default (user decision 2026-12-02); the code stays but nothing loads them while rockets = 0.
// Compile-checked offline against the v1.5.7 + War Sails DLLs with C# 5 (mcs -langversion:5; v1_gun/COMPILE.txt). No Harmony.
// Registration: one Feature + one AddOptional line in BlasterSound.cs (PATCH.txt); off without ModuleData/sw_atrt_gun.txt.
// Log: sw_atrt_gun.log in the module folder. Settings re-read at the start of every battle (no rebuild for number changes).
//
// What it does
//   * AT-RTs = mount agents whose monster id, item id or item mesh starts with `prefix` (sw_atrt; the speeders' sw_speeder_ /
//     sw_spd_ never match, so Speeder.cs and the speeders are untouched).
//   * AI riders: the walker's chin gun is a small turret run by this code (the air_units_v0 gun pattern): every ai_retarget s it
//     picks the nearest enemy inside ai_range and the gun arc (arc_yaw left/right of the walker's nose, arc_up / arc_down) with a
//     clear line of fire and no friend in the way, and fires bursts of real engine missiles (Mission.AddCustomMissile, the call
//     Deflect.cs / Explosives.cs / the stock siege engines use) from the muzzle, with lead and drop. Shooter = the RIDER: kill
//     credit, morale and the friendly-fire rules are the stock ones. The rider keeps fighting with his own weapons meanwhile.
//     The formation's Hold Fire order stops the gun (respect_hold_fire).
//   * The PLAYER (or any rider) aims and pulls the trigger of an invisible crossbow-class "AT-RT gun control" item
//     (sw_atrt_gun_control, stock 'crossbow' usage = also usable mounted, crosshair and aiming are the game's own). The engine's
//     own shot is a harmless, invisible "charge" (sw_atrt_gun_charge: no damage, no mesh); in OnAgentShootMissile this code finds
//     the point the shot was aimed at (closest agent or scene hit along the shot's line), sends the charge into the ground
//     (MBMissile.SetVelocity, proven by Deflect.cs) and fires player_burst real bolts from the GUN MUZZLE at that point.
//     Out-of-arc aims are clamped to the arc edge (player_out_of_arc). original = remove would delete the charge with
//     Mission.RemoveMissileAsClient instead (an MP-client call; experimental, off by default - RISKS.txt).
//   * Alternate fire (optional): the same with sw_atrt_rocket_control -> one rocket (rocket_ammo) from the muzzle that explodes on
//     impact through ExplosiveBehavior.ExplodeLike (Explosives.cs, the B2 rocket blast).
//   * Bolts: `ammo` (blue) or per culture of the rider (ammo_by_culture, e.g. empire -> red); sound = module sound events (the mod's
//     blaster sounds), muzzle flash = particle burst + short coloured point light (the BlasterFx calls), capped and culled by
//     camera distance. Impact sparks/scorch come from BlasterFx when the bolt item is listed in sw_blaster_fx.txt (INSTALL step).
//   * Muzzle: horsespine2 bone frame (Agent.GetBoneEntitialFrame) x muzzle_local, so it follows the walker's crouch and bob; if the
//     bone frame looks wrong (more than muzzle_sanity m from the frame estimate) it falls back to the mount frame + muzzle_model
//     and logs it once. muzzle_mode = frame skips the bone.
// Fail-soft as every SWTC feature: any exception switches the feature off for the session (Feature.Fail), the battle continues.
using System;
using System.Collections.Generic;
using System.Globalization;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TaleWorlds.ObjectSystem;

namespace SWTC.Sound
{
    public partial class AtrtGunBehavior : MissionBehavior   // atst_v2: partial - gun profiles live in AtstGun.cs
    {
        private const float Deg = 0.0174532925f;

        private class Walker
        {
            public Agent Mount;
            public string Id;
            public float Next, NextShot, Retarget;
            public int Left;
            public Agent Target;
            public int Shots, Bursts;
            public bool BoneBad;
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

        private class PooledLight { public GameEntity Entity; public Light Light; public float Until; public bool On; }

        // ------------------------------------------------------------------ state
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
        private bool _loaded, _subscribed, _cleaned;
        private float _time, _nextScan, _nextSummary = 60f;

        // settings (defaults = ModuleData/sw_atrt_gun.txt)
        private int _debug = 1;
        private string[] _prefixes = { "sw_atrt" };
        private string _muzzleMode = "bone";
        private sbyte _muzzleBone = 2;
        private Vec3 _muzzleLocal = new Vec3(1.474f, -0.152f, 0f, -1f);
        private Vec3 _muzzleModel = new Vec3(0f, 1.47f, 1.35f, -1f);
        private float _muzzleForward = 0.15f, _muzzleSanity = 0.6f;
        private float _arcYaw = 60f, _arcUp = 35f, _arcDown = 40f;
        private ItemObject _ammo, _rocketAmmo, _gunControl, _rocketControl;
        private string _ammoId = "sw_atrt_gun_bolt_blue", _rocketAmmoId = "sw_b2_wrist_rocket";
        private string _gunControlId = "sw_atrt_gun_control", _rocketControlId = "sw_atrt_rocket_control";
        // v2: ammo watchdog + player input fire
        private string _chargeId = "sw_atrt_gun_charge";
        private ItemObject _charge;
        private bool _refill = true;
        private short _refillAmount = 200;
        private string _inputFire = "auto";
        private float _inputWait = 0.3f, _inputCooldown = 0.35f, _lastEngineShotT = -10f, _releaseT = -10f, _lastInputT = -10f;
        private bool _attackWasDown;
        private readonly HashSet<Agent> _diagDone = new HashSet<Agent>();
        private float _speed = 160f, _spread = 0.8f;
        private int _soundId = -1, _echoId = -1, _rocketSoundId = -1;
        private string _soundName = "swtc/blaster/dc17m_repeater", _echoName = "swtc/blaster/dc17m_repeater_echo", _rocketSoundName = "";
        private float _echoDelay = 0.35f, _lastShotT = -1f;
        private Vec3 _lastShotPos;
        private bool _echoPending;
        private string _psysName = "psys_game_sparkle_a";
        private int _psysId = -1;
        private bool _lightOn = true;
        private float _lightRadius = 3f, _lightIntensity = 80f, _lightTime = 0.07f, _fxDistance = 120f;
        private Vec3 _lightRgbBlue = new Vec3(0.25f, 0.55f, 1f, -1f), _lightRgbRed = new Vec3(1f, 0.18f, 0.1f, -1f);
        private int _lightPool = 4, _maxFxPerFrame = 6, _fxThisFrame;
        // AI
        private bool _aiFire = true, _respectHoldFire = true, _friendlyCheck = true, _playerAutofire, _turretWithControls;
        private float _aiRange = 90f, _aiMinRange = 4f, _aiGap = 0.12f, _aiCooldown = 1.8f, _aiRetarget = 0.5f;
        private int _aiBurst = 3;
        // player
        private int _playerBurst = 3;
        private float _playerGap = 0.1f, _aimRange = 220f, _sinkSpeed = 40f;
        private string _outOfArc = "clamp", _original = "sink";
        // rockets
        private bool _rocketsOn, _aiRockets;   // v2: rockets off by default
        private float _rocketSpeed = 70f, _rocketRadius = 4f, _rocketDamage = 80f, _rocketMin = 10f, _aiRocketCooldown = 9f;
        private string _rocketBlast = "sw_b2_wrist_rocket";
        private ExplosiveBehavior _expl;
        // v3: wreck blast (same settings meaning as sw_speeder.txt 'explode_*', same ExplosiveBehavior.ExplodeLike call as Speeder.cs)
        private class Wreck { public int Agent; public Vec3 Pos; public Agent Owner, Rider; public float Due; }
        private readonly List<Wreck> _wrecks = new List<Wreck>();
        private bool _wreckOn = true, _wreckFriendly = true, _wreckSelf = true, _wreckRiders = true;
        private string _wreckLike = "sw_b2_wrist_rocket";
        private float _wreckDelay = 0.6f, _wreckRadius = 3.5f, _wreckDamage = 25f, _wreckMin = 5f, _wreckKnockdown = 0f, _wreckKnockback = 2f, _wreckHeight = 0.8f;
        private int _sWrecks, _sWreckBlasts, _sWreckFailed;
        private bool _explLooked;

        // stats
        private long _sDamage;   // v2: 64-bit, real values only
        private int _sWalkers, _sAiShots, _sPlayerShots, _sRockets, _sCharges, _sChargesSunk, _sChargesRemoved, _sHits, _sNoDamage, _sRefills, _sInputBursts,
            _sBlasts, _sNoTarget, _sBlocked, _sFriendBlocked, _sClamped, _sOutOfArcBlocked, _sBoneFallback, _sNullMissile, _sOffWalker;

        internal AtrtGunBehavior(Feature f, Settings s)
        {
            _f = f;
            _s = s;
        }

        public override MissionBehaviorType BehaviorType
        {
            get { return MissionBehaviorType.Other; }
        }

        private void Log(string t) { _f.Log(t); }

        // ------------------------------------------------------------------ settings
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
            _arcYaw = s.F("arc_yaw", _arcYaw); _arcUp = s.F("arc_up", _arcUp); _arcDown = s.F("arc_down", _arcDown);
            _ammoId = s.Str("ammo", _ammoId);
            _speed = Math.Max(10f, s.F("speed", _speed)); _spread = s.F("spread", _spread);
            _soundName = s.Str("sound", _soundName); _echoName = s.Str("echo", _echoName); _echoDelay = s.F("echo_delay", _echoDelay);
            _psysName = s.Str("muzzle_particle", _psysName);
            _lightOn = s.B("muzzle_light", _lightOn);
            Vec3 ml = V3(s.Str("muzzle_light_values", null), new Vec3(_lightRadius, _lightIntensity, _lightTime, -1f));
            _lightRadius = ml.x; _lightIntensity = ml.y; _lightTime = ml.z;
            _lightRgbBlue = V3(s.Str("light_blue", null), _lightRgbBlue); _lightRgbRed = V3(s.Str("light_red", null), _lightRgbRed);
            _lightPool = Math.Max(0, Math.Min(16, (int)s.F("light_pool", _lightPool)));
            _maxFxPerFrame = (int)s.F("max_fx_per_frame", _maxFxPerFrame); _fxDistance = s.F("fx_distance", _fxDistance);
            _aiFire = s.B("ai_fire", _aiFire); _respectHoldFire = s.B("respect_hold_fire", _respectHoldFire);
            _friendlyCheck = s.B("ai_friendly_check", _friendlyCheck); _playerAutofire = s.B("player_autofire", _playerAutofire);
            _turretWithControls = s.B("ai_turret_with_controls", _turretWithControls);
            _aiRange = s.F("ai_range", _aiRange); _aiMinRange = s.F("ai_min_range", _aiMinRange);
            _aiBurst = Math.Max(1, (int)s.F("ai_burst", _aiBurst)); _aiGap = Math.Max(0.03f, s.F("ai_gap", _aiGap));
            _aiCooldown = Math.Max(0.1f, s.F("ai_cooldown", _aiCooldown)); _aiRetarget = Math.Max(0.1f, s.F("ai_retarget", _aiRetarget));
            _gunControlId = s.Str("gun_control", _gunControlId); _rocketControlId = s.Str("rocket_control", _rocketControlId);
            _playerBurst = Math.Max(1, (int)s.F("player_burst", _playerBurst)); _playerGap = Math.Max(0.03f, s.F("player_gap", _playerGap));
            _aimRange = s.F("aim_range", _aimRange); _sinkSpeed = s.F("sink_speed", _sinkSpeed);
            _outOfArc = s.Str("player_out_of_arc", _outOfArc).ToLowerInvariant(); _original = s.Str("original", _original).ToLowerInvariant();
            _rocketsOn = s.B("rockets", _rocketsOn); _aiRockets = _rocketsOn && s.B("ai_rockets", _aiRockets);
            _wreckOn = s.B("explode_on_death", _wreckOn); _wreckLike = s.Str("explode_like", _wreckLike); _wreckDelay = Math.Max(0f, s.F("explode_delay", _wreckDelay));
            _wreckRadius = s.F("explode_radius", _wreckRadius); _wreckDamage = s.F("explode_damage", _wreckDamage); _wreckMin = s.F("explode_min_damage", _wreckMin);
            _wreckKnockdown = s.F("explode_knockdown_radius", _wreckKnockdown); _wreckKnockback = s.F("explode_knockback_radius", _wreckKnockback);
            _wreckRiders = s.B("explode_damage_riders", _wreckRiders); _wreckFriendly = s.B("explode_friendly_fire", _wreckFriendly); _wreckSelf = s.B("explode_self_damage", _wreckSelf);
            _wreckHeight = s.F("explode_height", _wreckHeight);
            _chargeId = s.Str("charge", _chargeId); _refill = s.B("ammo_refill", _refill);
            _refillAmount = (short)Math.Max(2, Math.Min(30000, (int)s.F("ammo_refill_amount", _refillAmount)));
            _inputFire = s.Str("player_input_fire", _inputFire).ToLowerInvariant();
            _inputWait = Math.Max(0.05f, s.F("player_input_wait", _inputWait)); _inputCooldown = Math.Max(0.05f, s.F("player_input_cooldown", _inputCooldown));
            _rocketAmmoId = s.Str("rocket_ammo", _rocketAmmoId); _rocketSpeed = s.F("rocket_speed", _rocketSpeed);
            _rocketBlast = s.Str("rocket_blast", _rocketBlast); _rocketRadius = s.F("rocket_radius", _rocketRadius);
            _rocketDamage = s.F("rocket_damage", _rocketDamage); _rocketMin = s.F("rocket_min_damage", _rocketMin);
            _aiRocketCooldown = s.F("ai_rocket_cooldown", _aiRocketCooldown); _rocketSoundName = s.Str("rocket_sound", _rocketSoundName);

            _ammo = Item(_ammoId, "ammo");
            _rocketAmmo = _rocketsOn ? Item(_rocketAmmoId, "rocket_ammo") : null;
            _gunControl = Item(_gunControlId, "gun_control");
            _charge = Item(_chargeId, "charge");
            _rocketControl = _rocketsOn ? Item(_rocketControlId, "rocket_control") : null;
            foreach (string pair in Names(s.Str("ammo_by_culture", "")))
            {
                int c = pair.IndexOf(':');
                if (c <= 0) continue;
                ItemObject it = Item(pair.Substring(c + 1).Trim(), "ammo_by_culture");
                if (it != null) _ammoByCulture[pair.Substring(0, c).Trim().Replace("Culture.", "")] = it;
            }
            _soundId = Ev(_soundName); _echoId = Ev(_echoName); _rocketSoundId = Ev(_rocketSoundName); LoadProfiles(s);   // atst_v2: gun profiles (AtstGun.cs)
            try { if (!string.IsNullOrEmpty(_psysName) && _psysName != "-") _psysId = ParticleSystemManager.GetRuntimeIdByName(_psysName); } catch (Exception) { _psysId = -1; }
            Log("AT-RT gun loaded: prefix " + string.Join("|", _prefixes) + " | muzzle " + _muzzleMode + " bone " + _muzzleBone + " local " + V(_muzzleLocal)
                + " model " + V(_muzzleModel) + " | arc yaw " + F0(_arcYaw) + " up " + F0(_arcUp) + " down " + F0(_arcDown)
                + " | ammo " + _ammoId + (_ammo != null ? "" : " (MISSING)") + ", by culture " + _ammoByCulture.Count
                + " | AI " + (_aiFire ? "on: range " + F0(_aiRange) + " burst " + _aiBurst + " cooldown " + F1(_aiCooldown) : "off")
                + " | player control " + _gunControlId + (_gunControl != null ? "" : " (MISSING)") + " charge " + _chargeId + (_charge != null ? "" : " (MISSING)")
                + " burst " + _playerBurst + " original=" + _original + " out_of_arc=" + _outOfArc + " refill=" + (_refill ? "on" : "off") + " input_fire=" + _inputFire
                + " | rockets " + (_rocketsOn ? _rocketControlId + (_rocketControl != null ? "" : " (MISSING)") + " -> " + _rocketAmmoId + (_rocketAmmo != null ? "" : " (MISSING)") + " blast " + _rocketBlast : "off")
                + " | wreck blast " + (_wreckOn ? _wreckLike + " r " + F1(_wreckRadius) + " dmg " + F0(_wreckDamage) + "/" + F0(_wreckMin) + " delay " + F1(_wreckDelay) : "off")
                + " | sound " + _soundName + " (" + _soundId + ") echo " + _echoId + " | muzzle particle " + _psysName + " (" + _psysId + ") light " + (_lightOn ? "on" : "off")
                + (s.Bad.Count > 0 ? " | UNREADABLE LINES: " + string.Join(" / ", s.Bad.ToArray()) : ""));
        }

        private ItemObject Item(string id, string what)
        {
            if (string.IsNullOrEmpty(id) || id == "-") return null;
            ItemObject it = null;
            try { it = MBObjectManager.Instance.GetObject<ItemObject>(id); } catch (Exception) { }
            if (it == null) Log("WARN " + what + " item '" + id + "' not found (sw_items.xml): that part is off");
            return it;
        }

        private static int Ev(string name)
        {
            if (string.IsNullOrEmpty(name) || name == "-") return -1;
            try { return SoundEvent.GetEventIdFromString(name); } catch (Exception) { return -1; }
        }

        // ------------------------------------------------------------------ mission hooks
        public override void OnMissionTick(float dt)
        {
            if (_f.Off) return;
            try
            {
                if (!_loaded) Load();
                if (!_subscribed) { try { Mission.OnMissileRemovedEvent += MissileRemoved; } catch (Exception) { } _subscribed = true; }
                _time += dt;
                _fxThisFrame = 0;
                TickLights();
                if (_time >= _nextScan) { _nextScan = _time + 0.5f; Scan(); }
                if (_echoPending && _time - _lastShotT >= _echoDelay) { _echoPending = false; if (_echoId >= 0) Mission.MakeSound(_echoId, _lastShotPos, false, true, -1, -1); }
                for (int i = _list.Count - 1; i >= 0; i--)
                {
                    Walker w = _list[i];
                    if (w.Mount == null || !w.Mount.IsActive()) { _list.RemoveAt(i); continue; }
                    if (_aiFire) AiGun(w);
                }
                if (_wrecks.Count > 0) Wrecks();
                if (_inputFire != "off") PlayerInput();
                for (int i = _bursts.Count - 1; i >= 0; i--)
                {
                    Burst b = _bursts[i];
                    if (_time < b.NextShot) continue;
                    if (b.Shooter == null || !b.Shooter.IsActive() || b.W.Mount == null || !b.W.Mount.IsActive() || b.Shooter.MountAgent != b.W.Mount) { _bursts.RemoveAt(i); continue; }
                    FireAt(b.Shooter, b.W, b.Aim, b.Rocket, true);
                    b.Left--;
                    b.NextShot = _time + _playerGap;
                    if (b.Left <= 0) _bursts.RemoveAt(i);
                }
                if (_time >= _nextSummary) { _nextSummary = _time + 60f; Summary("t=" + F0(_time) + "s"); }
            }
            catch (Exception e) { _f.Fail("AtrtGunBehavior.OnMissionTick", e); Cleanup(); }
        }

        // Signature checked in TaleWorlds.MountAndBlade.dll v1.5.7 (no 'in' parameters, overridable from C# 5).
        public override void OnAgentShootMissile(Agent shooterAgent, EquipmentIndex weaponIndex, Vec3 position, Vec3 velocity, Mat3 orientation, bool hasRigidBody, int forcedMissileIndex)
        {
            if (_f.Off) return;
            try
            {
                if (!_loaded) Load();
                if (shooterAgent == null || (int)weaponIndex < 0 || (_gunControl == null && _rocketControl == null)) return;
                MissionWeapon wpn = shooterAgent.Equipment[weaponIndex];
                if (wpn.IsEmpty || wpn.Item == null) return;
                bool gun = _gunControl != null && wpn.Item == _gunControl;
                bool rocket = !gun && _rocketControl != null && wpn.Item == _rocketControl;
                if (!gun && !rocket) return;
                _sCharges++;
                if (shooterAgent.IsMainAgent) _lastEngineShotT = _time;   // v2: the engine shot arrived (input fallback stays quiet)
                // the engine's own shot (the invisible 'charge') is the last missile of this shooter (BlasterFx.cs, v1.5.7 IL)
                Mission.Missile charge = null;
                MBReadOnlyList<Mission.Missile> list = Mission.MissilesList;
                for (int i = list.Count - 1; i >= 0 && i >= list.Count - 4; i--)
                {
                    Mission.Missile m = list[i];
                    if (m != null && m.ShooterAgent == shooterAgent) { charge = m; break; }
                }
                Agent mount = shooterAgent.MountAgent;
                Walker w = null;
                if (mount != null) _walkers.TryGetValue(mount, out w);
                if (w == null && mount != null && !_notWalker.Contains(mount)) w = Track(mount);
                Vec3 dir = velocity;
                if (dir.LengthSquared < 1e-6f) dir = orientation.f;
                dir.Normalize();
                Vec3 aim = AimPoint(shooterAgent, mount, position, dir);
                HandleCharge(charge);
                if (shooterAgent.IsMainAgent && _inputFire == "always") return;   // v2: the release already fired from PlayerInput
                if (w == null)
                {
                    _sOffWalker++;
                    if (_sOffWalker <= 3) Log("gun control fired by " + shooterAgent.Name + "#" + shooterAgent.Index + " who is not on an AT-RT: harmless charge only");
                    return;
                }
                if (rocket && _rocketAmmo == null) return;
                if (rocket) { FireAt(shooterAgent, w, aim, true, true); return; }
                FireAt(shooterAgent, w, aim, false, true);
                if (_playerBurst > 1)
                {
                    Burst b = new Burst();
                    b.Shooter = shooterAgent; b.W = w; b.Rocket = false; b.Left = _playerBurst - 1; b.NextShot = _time + _playerGap; b.Aim = aim;
                    _bursts.Add(b);
                }
            }
            catch (Exception e) { _f.Fail("AtrtGunBehavior.OnAgentShootMissile", e); Cleanup(); }
        }

        public override void OnMissileHit(Agent attacker, Agent victim, bool isCanceled, AttackCollisionData collisionData)
        {
            if (_f.Off || _own.Count == 0) return;
            try
            {
                Own o;
                int idx = collisionData.AffectorWeaponSlotOrMissileIndex;
                if (!_own.TryGetValue(idx, out o)) return;
                if (victim != null)
                {
                    _sHits++;
                    int dmg = collisionData.InflictedDamage;   // v2: not every hit path fills it (one hit read int.MinValue in the v1 ride test)
                    if (dmg >= 0 && dmg <= 100000) _sDamage += dmg; else _sNoDamage++;
                }
                if (_debug >= 2) Log("hit by own missile " + idx + (o.Rocket ? " (rocket)" : "") + " victim " + (victim != null ? victim.Name + "#" + victim.Index : "-") + " damage " + collisionData.InflictedDamage + " at " + V(collisionData.CollisionGlobalPosition));
                if (o.Rocket && !collisionData.MissileGoneOutOfBorder) RocketBlast(o, collisionData.CollisionGlobalPosition);
                _own.Remove(idx);
            }
            catch (Exception e) { _f.Fail("AtrtGunBehavior.OnMissileHit", e); Cleanup(); }
        }

        public override void OnAgentRemoved(Agent affectedAgent, Agent affectorAgent, AgentState agentState, KillingBlow blow)
        {
            if (_f.Off) return;
            try
            {
                if (affectedAgent == null) return;
                Walker w;
                bool walker = _walkers.TryGetValue(affectedAgent, out w);
                if (!walker && affectedAgent.IsMount && !_notWalker.Contains(affectedAgent)) { if (!_loaded) Load(); walker = Match(affectedAgent) != null; }   // died before the 0.5 s scan saw it
                if (walker && (agentState == AgentState.Killed || agentState == AgentState.Unconscious)) QueueWreck(affectedAgent, affectorAgent);
                if (w != null) { _walkers.Remove(affectedAgent); _list.Remove(w); }
                _notWalker.Remove(affectedAgent);
            }
            catch (Exception e) { _f.Fail("AtrtGunBehavior.OnAgentRemoved", e); Cleanup(); }
        }

        public override void OnEndMissionInternal()
        {
            try { if (_loaded && !_cleaned) { Summary("mission end"); Cleanup(); } } catch (Exception) { }
            Unsubscribe();
        }

        public override void OnRemoveBehavior()
        {
            try { if (_loaded && !_cleaned) { Summary("behaviour removed"); Cleanup(); } } catch (Exception) { }
            Unsubscribe();
            base.OnRemoveBehavior();
        }

        private void MissileRemoved(int missileIndex) { _own.Remove(missileIndex); }

        private void Unsubscribe()
        {
            if (!_subscribed) return;
            try { if (Mission != null) Mission.OnMissileRemovedEvent -= MissileRemoved; } catch (Exception) { }
            _subscribed = false;
        }

        private void Cleanup()
        {
            if (_cleaned) return;
            _cleaned = true;
            for (int i = 0; i < _lights.Count; i++)
            {
                try { if (_lights[i].Light != null) _lights[i].Light.SetVisibility(false); } catch (Exception) { }
            }
            _bursts.Clear(); _own.Clear(); _list.Clear(); _walkers.Clear(); _notWalker.Clear();
        }

        // ------------------------------------------------------------------ walkers
        private void Scan()
        {
            Mission m = Mission;
            if (m == null) return;
            foreach (Agent a in m.Agents)
            {
                if (a == null || !a.IsMount || _walkers.ContainsKey(a) || _notWalker.Contains(a)) continue;
                Track(a);
            }
            if (_gunControl == null) return;
            for (int i = 0; i < _list.Count; i++)
            {
                Agent r = _list[i].Mount != null ? _list[i].Mount.RiderAgent : null;
                if (r != null && r.IsActive()) AmmoWatch(r);
            }
        }

        private Walker Track(Agent a)
        {
            string id = Match(a);
            if (id == null) { _notWalker.Add(a); return null; }
            Walker w = new Walker();
            w.Mount = a; w.Id = id;
            w.Next = _time + 1f + 0.5f * MBRandom.RandomFloat;   // do not open fire in the very first second
            _walkers[a] = w; _list.Add(w); _sWalkers++;
            if (_sWalkers <= 3 || _debug >= 2) Log("AT-RT found: agent " + a.Index + " (" + id + ")" + (a.RiderAgent != null ? " rider " + a.RiderAgent.Name + "#" + a.RiderAgent.Index : " no rider"));
            return w;
        }

        private string Match(Agent a)
        {
            string mon = null, item = null, mesh = null;
            try { if (a.Monster != null) mon = a.Monster.StringId; } catch (Exception) { }
            try
            {
                ItemObject it = null;
                if (a.SpawnEquipment != null) it = a.SpawnEquipment[EquipmentIndex.Horse].Item;
                if (it == null && a.RiderAgent != null && a.RiderAgent.SpawnEquipment != null) it = a.RiderAgent.SpawnEquipment[EquipmentIndex.Horse].Item;
                if (it != null) { item = it.StringId; mesh = it.MultiMeshName; }
            }
            catch (Exception) { }
            for (int i = 0; i < _prefixes.Length; i++)
            {
                string p = _prefixes[i];
                if (mon != null && mon.StartsWith(p, StringComparison.OrdinalIgnoreCase)) return "monster " + mon;
                if (item != null && item.StartsWith(p, StringComparison.OrdinalIgnoreCase)) return "item " + item;
                if (mesh != null && mesh.StartsWith(p, StringComparison.OrdinalIgnoreCase)) return "mesh " + mesh;
            }
            return null;
        }

        // ------------------------------------------------------------------ the gun
        // muzzle position in the world: bone frame (follows crouch/bob) with a sanity check against the mount-frame estimate
        private Vec3 Muzzle(Walker w, out Vec3 nose)
        {
            Agent a = w.Mount;
            MatrixFrame fr = a.Frame;
            nose = fr.rotation.f;
            { Vec3 rigMuzzle, rigNose; if (WalkerRigBehavior.TryMuzzle(a, out rigMuzzle, out rigNose)) { nose = rigNose; return rigMuzzle; } }   // walker_rig_v1: muzzle of the drawn turret
            Vec3 byFrame = ToWorld(fr, _muzzleModel);
            if (_muzzleMode != "bone" || w.BoneBad) return byFrame;
            try
            {
                MatrixFrame bone = a.GetBoneEntitialFrame(_muzzleBone, false);
                Vec3 local = bone.origin + bone.rotation.s * _muzzleLocal.x + bone.rotation.f * _muzzleLocal.y + bone.rotation.u * _muzzleLocal.z;
                Vec3 byBone = ToWorld(fr, local);
                if (byBone.Distance(byFrame) <= _muzzleSanity) return byBone;
                w.BoneBad = true; _sBoneFallback++;
                Log("WARN AT-RT " + a.Index + ": bone muzzle " + V(byBone) + " is " + F1(byBone.Distance(byFrame)) + " m from the frame estimate " + V(byFrame)
                    + " - using the mount frame + muzzle_model for this walker (report this line: muzzle_local / muzzle_bone need fixing)");
            }
            catch (Exception e) { w.BoneBad = true; _sBoneFallback++; Log("WARN AT-RT " + a.Index + ": GetBoneEntitialFrame failed (" + e.Message + "): mount frame used"); }
            return byFrame;
        }

        // gun arc test in the walker's frame: yaw from the nose (both sides), pitch up/down from the horizontal
        internal static bool InArc(Vec3 nose, Vec3 d, float arcYaw, float arcUp, float arcDown)
        {
            Vec2 f = nose.AsVec2;
            if (f.LengthSquared < 1e-6f) return true;
            f.Normalize();
            Vec2 h = d.AsVec2;
            float hl = h.Length;
            if (hl < 1e-4f) return false;
            h = h * (1f / hl);
            float yaw = (float)Math.Acos(Math.Max(-1f, Math.Min(1f, Vec2.DotProduct(f, h)))) / Deg;
            float pitch = (float)Math.Atan2(d.z, hl) / Deg;
            return yaw <= arcYaw && pitch <= arcUp && pitch >= -arcDown;
        }

        // the nearest direction inside the arc (yaw and pitch clamped separately)
        internal static Vec3 ClampToArc(Vec3 nose, Vec3 d, float arcYaw, float arcUp, float arcDown)
        {
            Vec2 f = nose.AsVec2;
            if (f.LengthSquared < 1e-6f) return d;
            f.Normalize();
            float len = d.Length;
            if (len < 1e-5f) return new Vec3(f.x, f.y, 0f, -1f);
            Vec2 h = d.AsVec2;
            float hl = h.Length;
            float pitch = (float)Math.Atan2(d.z, Math.Max(hl, 1e-5f)) / Deg;
            float yaw = 0f;
            if (hl > 1e-4f)
            {
                h = h * (1f / hl);
                float cross = f.x * h.y - f.y * h.x;            // > 0: target to the left (counter-clockwise from the nose)
                yaw = (float)Math.Acos(Math.Max(-1f, Math.Min(1f, Vec2.DotProduct(f, h)))) / Deg;
                if (cross < 0f) yaw = -yaw;
            }
            yaw = Math.Max(-arcYaw, Math.Min(arcYaw, yaw));
            pitch = Math.Max(-arcDown, Math.Min(arcUp, pitch));
            float cy = (float)Math.Cos(yaw * Deg), sy = (float)Math.Sin(yaw * Deg);
            Vec2 hd = new Vec2(f.x * cy - f.y * sy, f.x * sy + f.y * cy);   // rotate the nose by yaw (counter-clockwise positive)
            float cp = (float)Math.Cos(pitch * Deg), sp = (float)Math.Sin(pitch * Deg);
            Vec3 r = new Vec3(hd.x * cp, hd.y * cp, sp, -1f);
            r.Normalize();
            return r;
        }

        // lead + drop for a target moving at vel, bolt speed spd (same maths as air_units_v0 Shoot)
        internal static Vec3 Lead(Vec3 muzzle, Vec3 target, Vec3 vel, float spd, float gravity)
        {
            float dist = (target - muzzle).Length;
            float tof = dist / Math.Max(1f, spd);
            Vec3 aim = target + vel * tof;
            aim.z += 0.5f * gravity * tof * tof;
            return aim;
        }

        private void AiGun(Walker w)
        {
            Agent mount = w.Mount;
            Agent rider = mount.RiderAgent; Use(w);   // atst_v2: this walker's gun profile
            if (rider == null || !rider.IsActive()) { w.Left = 0; return; }
            // >>> hover_tank_v1 auto_turret
            bool hvAuto = HoverHooks.AutoTurret(mount);   // crew mode 2a: the tank's drawn gunner fires the turret even when the player drives
            if (rider.IsMainAgent && !_playerAutofire && !hvAuto) { w.Left = 0; return; }
            if (rider.Controller == AgentControllerType.Player && !_playerAutofire && !hvAuto) { w.Left = 0; return; }
            // <<< hover_tank_v1 auto_turret
            if (_ammo == null && AmmoFor(rider) == null) return;
            if (!_turretWithControls && w.Left <= 0 && _time >= w.Next && HoldsControls(rider)) { w.Next = _time + 2f; return; }
            if (_respectHoldFire && rider.Formation != null && rider.Formation.FiringOrder.OrderEnum == FiringOrder.RangedWeaponUsageOrderEnum.HoldYourFire) { w.Left = 0; return; }
            if (w.Left <= 0)
            {
                if (_time < w.Next) return;
                if (_time >= w.Retarget || w.Target == null || !w.Target.IsActive())
                {
                    w.Retarget = _time + _aiRetarget;
                    w.Target = PickTarget(w, rider);
                }
                AtstHooks.NoteTarget(mount, w.Target);   // atst_v3_fix1: the drawn head follows the gun's target
                if (w.Target == null) { w.Next = _time + _aiRetarget; _sNoTarget++; return; }
                w.Left = _aiBurst; w.NextShot = _time; w.Bursts++;
            }
            if (_time < w.NextShot) return;
            Agent t = w.Target;
            if (t == null || !t.IsActive()) { w.Left = 0; w.Next = _time + 0.3f; return; }
            Vec3 nose;
            Vec3 muzzle = Muzzle(w, out nose);
            Vec3 aim = Lead(muzzle, Chest(t), t.Velocity, _speed, MBGlobals.Gravity);
            if (!InArc(nose, aim - muzzle, _arcYaw + 3f, _arcUp + 3f, _arcDown + 3f)) { w.Left = 0; w.Next = _time + 0.3f; w.Target = null; AtstHooks.NoteTarget(mount, null); return; }   // atst_v3_fix1
            bool rocket = _aiRockets && _rocketAmmo != null && w.Left == _aiBurst && (w.Bursts % Math.Max(1, (int)(_aiRocketCooldown / Math.Max(0.1f, _aiCooldown))) == 0);
            if (!AtstHooks.HeadOn(mount, aim)) { w.NextShot = _time + 0.1f; return; }   // atst_v3_fix1: fire once the drawn barrels point at the target
            AtstHooks.NoteTarget(mount, t);   // atst_v3_fix1
            FireAt(rider, w, aim, rocket, false);
            w.Left--;
            w.NextShot = _time + _aiGap;
            if (w.Left <= 0) w.Next = _time + _aiCooldown * (0.85f + 0.3f * MBRandom.RandomFloat);
        }

        private Agent PickTarget(Walker w, Agent rider)
        {
            Mission m = Mission;
            Vec3 nose;
            Vec3 muzzle = Muzzle(w, out nose);
            _near.Clear();
            m.GetNearbyEnemyAgents(w.Mount.Position.AsVec2, _aiRange, rider.Team, _near);
            _cand.Clear();
            for (int i = 0; i < _near.Count; i++)
            {
                Agent a = _near[i];
                if (a == null || !a.IsActive()) continue;
                if (a.IsMount) continue;                                       // aim at riders, never at mounts (riderless or not)
                Vec3 d = Chest(a) - muzzle;
                float dist = d.Length;
                if (dist > _aiRange || dist < _aiMinRange) continue;
                if (!InArc(nose, d, _arcYaw, _arcUp, _arcDown)) continue;
                _cand.Add(new KeyValuePair<float, Agent>(dist, a));
            }
            if (_cand.Count == 0) return null;
            _cand.Sort(CompareDist);
            // nearest first; at most MaxLineChecks line-of-fire tests per pick (cost cap with many walkers)
            for (int i = 0; i < _cand.Count && i < MaxLineChecks; i++)
            {
                Agent a = _cand[i].Value;
                Vec3 c = Chest(a);
                if (Blocked(m, muzzle + Dir(c - muzzle) * 0.6f, c)) { _sBlocked++; continue; }
                if (_friendlyCheck && FriendInWay(m, rider, muzzle, c, a)) { _sFriendBlocked++; continue; }
                return a;
            }
            return null;
        }

        private const int MaxLineChecks = 4;
        private readonly List<KeyValuePair<float, Agent>> _cand = new List<KeyValuePair<float, Agent>>();
        private static int CompareDist(KeyValuePair<float, Agent> a, KeyValuePair<float, Agent> b) { return a.Key.CompareTo(b.Key); }

        // true when the rider holds the gun controls (then his own trigger fires the gun and the turret stays quiet)
        private bool HoldsControls(Agent rider)
        {
            if (_gunControl == null) return false;
            try
            {
                for (int i = 0; i < 4; i++)
                {
                    MissionWeapon mw = rider.Equipment[(EquipmentIndex)i];
                    if (!mw.IsEmpty && mw.Item == _gunControl) return true;
                }
            }
            catch (Exception) { }
            return false;
        }

        // first agent on the line of fire (ray thickness 0.35 m): a friend, the own mount or anyone but the target -> do not shoot
        private bool FriendInWay(Mission m, Agent rider, Vec3 from, Vec3 to, Agent target)
        {
            try
            {
                float d;
                Vec3 start = from + Dir(to - from) * 0.4f;
                Agent hit = m.RayCastForClosestAgent(start, to, rider.Index, 0.35f, out d);
                if (hit == null || hit == target || (target.MountAgent != null && hit == target.MountAgent)) return false;
                if (hit.Team != null && rider.Team != null && hit.Team.IsEnemyOf(rider.Team)) return false;   // another enemy: fine
                return true;
            }
            catch (Exception) { return false; }
        }

        // where the player's shot was aimed: the closest agent or scene surface along the shot's line, else aim_range ahead
        private Vec3 AimPoint(Agent shooter, Agent mount, Vec3 from, Vec3 dir)
        {
            Vec3 end = from + dir * _aimRange;
            float best = _aimRange;
            try
            {
                float d;
                Agent hit = Mission.RayCastForClosestAgent(from + dir * 0.5f, end, shooter.Index, 0.2f, out d);
                if (hit != null && hit != mount && d + 0.5f < best) best = d + 0.5f;
            }
            catch (Exception) { }
            try
            {
                float coll;
                Vec3 point;
                if (Mission.Scene.RayCastForClosestEntityOrTerrain(from, end, out coll, out point, 0.01f, BodyFlags.CommonCollisionExcludeFlagsForCombat))
                    if (coll < best) best = coll;
            }
            catch (Exception) { }
            return from + dir * best;
        }

        // v3 ---------------------------------------------------------------- wreck blast (called inside OnAgentRemoved: the agent is still readable)
        private void QueueWreck(Agent dead, Agent killer)
        {
            _sWrecks++;
            if (!_wreckOn) return;
            UseMount(dead);   // atst_v2: the wreck blast of this walker's profile
            Wreck k = new Wreck();
            k.Agent = dead.Index;
            Vec3 p = dead.Position; p.z += _wreckHeight * AtstHooks.SizeOf(dead); k.Pos = p;   // atst_v3: size
            Agent owner = killer == dead ? null : killer;
            if (owner != null && owner.IsMount && owner.RiderAgent != null) owner = owner.RiderAgent;   // a mount's charge: credit its rider
            k.Owner = owner; k.Rider = dead.RiderAgent; k.Due = _time + _wreckDelay;
            _wrecks.Add(k);
            if (_sWrecks <= 5 || _debug >= 2) Log("AT-RT " + dead.Index + " destroyed, killer " + (killer != null ? killer.Name + "#" + killer.Index : "-") + ": wreck blast in " + F1(_wreckDelay) + " s at " + V(p));
        }

        private readonly List<Wreck> _dueW = new List<Wreck>();
        private void Wrecks()
        {
            _dueW.Clear();
            for (int i = _wrecks.Count - 1; i >= 0; i--) if (_wrecks[i].Due <= _time) { _dueW.Add(_wrecks[i]); _wrecks.RemoveAt(i); }
            for (int i = 0; i < _dueW.Count; i++)   // a blast can kill another AT-RT: OnAgentRemoved then queues into _wrecks (not into _dueW)
            {
                Wreck k = _dueW[i]; UseWreck(k.Agent);   // atst_v2
                try
                {
                    if (!_explLooked) { _explLooked = true; _expl = Mission.GetMissionBehavior<ExplosiveBehavior>(); if (_expl == null) Log("WARN ExplosiveBehavior is not in this mission: no wreck blasts"); }
                    if (_expl == null) { _sWreckFailed++; continue; }
                    Agent owner = k.Owner; bool ok = false;
                    try { ok = owner != null && owner.IsActive(); } catch (Exception) { }
                    if (!ok) owner = null;
                    Agent spare = null;
                    if (!_wreckRiders && k.Rider != null) { try { if (k.Rider.IsActive()) spare = k.Rider; } catch (Exception) { } }
                    string why;
                    if (_expl.ExplodeLike(_wreckLike, "atrt_wreck(" + _wreckLike + ")", k.Pos, owner, spare, _wreckRadius, _wreckDamage, _wreckMin, _wreckKnockdown, _wreckKnockback, _wreckFriendly, _wreckSelf, out why))
                    {
                        _sWreckBlasts++;
                        if (_sWreckBlasts <= 5 || _debug >= 2) Log("EXPLOSION AT-RT " + k.Agent + " at " + V(k.Pos) + ", owner " + (owner != null ? owner.Name + "#" + owner.Index : "-") + " (victims: BLAST atrt_wreck line in sw_explosives.log)");
                    }
                    else { _sWreckFailed++; if (_sWreckFailed <= 5) Log("wreck blast for AT-RT " + k.Agent + " NOT fired: " + why); }
                }
                catch (Exception e) { _sWreckFailed++; if (_sWreckFailed <= 5) Log("wreck blast error: " + e.Message); }
            }
            _dueW.Clear();
        }

        // v2 ---------------------------------------------------------------- ammo watchdog
        // A rider holding the gun controls must have charges for them (the v1 ride test showed 0). Once per rider: one DIAG line with every
        // weapon slot. Every scan: if the controls have no ammo (in the slots or loaded), top the charge slot up, or put a charge stack into a
        // free slot.
        private void AmmoWatch(Agent r)
        {
            int ctl = -1, chargeSlot = -1, free = -1;
            for (int i = 0; i < 4; i++)
            {
                MissionWeapon mw = r.Equipment[(EquipmentIndex)i];
                if (mw.IsEmpty) { if (free < 0) free = i; continue; }
                if (mw.Item == _gunControl) ctl = i;
                else if (_charge != null && mw.Item == _charge) chargeSlot = i;
            }
            if (ctl < 0) return;
            int total = 0;
            try { total = r.Equipment.GetAmmoAmount((EquipmentIndex)ctl) + r.Equipment[(EquipmentIndex)ctl].Ammo; } catch (Exception) { }
            if (!_diagDone.Contains(r) && (_debug >= 1))
            {
                _diagDone.Add(r);
                Log("DIAG " + (r.IsMainAgent ? "PLAYER " : "") + r.Name + "#" + r.Index + " controls in slot " + ctl + ", ammo for them " + total + " | " + Slots(r));
            }
            if (total > 0 || !_refill || _charge == null) return;
            try
            {
                if (chargeSlot >= 0) r.SetWeaponAmountInSlot((EquipmentIndex)chargeSlot, _refillAmount, false);
                else if (free >= 0)
                {
                    MissionWeapon w = new MissionWeapon(_charge, null, null, _refillAmount);
                    r.EquipWeaponWithNewEntity((EquipmentIndex)free, ref w);
                }
                else return;
                _sRefills++;
                int after = r.Equipment.GetAmmoAmount((EquipmentIndex)ctl) + r.Equipment[(EquipmentIndex)ctl].Ammo;
                if (_sRefills <= 4 || _debug >= 2) Log("ammo refill for " + r.Name + "#" + r.Index + ": charge " + (chargeSlot >= 0 ? "slot " + chargeSlot + " set to " : "added to free slot " + free + ", ") + _refillAmount + " -> ammo for the controls now " + after);
            }
            catch (Exception e) { _refill = false; Log("WARN ammo refill failed (" + e.Message + "): refill off for this battle"); }
        }

        private static string Slots(Agent r)
        {
            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            for (int i = 0; i < 5; i++)
            {
                MissionWeapon mw = r.Equipment[(EquipmentIndex)i];
                sb.Append(i).Append(':');
                if (mw.IsEmpty || mw.Item == null) { sb.Append("empty  "); continue; }
                WeaponComponentData u = mw.CurrentUsageItem;
                sb.Append(mw.Item.StringId).Append(" (").Append(u != null ? u.WeaponClass.ToString() : "?");
                if (u != null && u.IsRangedWeapon) sb.Append(" ammo class ").Append(u.AmmoClass.ToString()).Append(" loaded ").Append(mw.Ammo);
                sb.Append(" amount ").Append(mw.Amount).Append('/').Append(mw.ModifiedMaxAmount).Append(")  ");
            }
            return sb.ToString();
        }

        // v2 ---------------------------------------------------------------- player input fire
        // auto: on release of the attack key (CombatHotKeyCategory.Attack = 9) while the player rides an AT-RT and wields the gun
        // controls, wait player_input_wait s for the engine's shot; if none came, fire the burst from here along the camera's line.
        // always: every release fires from here (engine shots of the player are then only sunk). off: engine shots only (v1).
        private void PlayerInput()
        {
            Mission m = Mission;
            Agent p = m != null ? m.MainAgent : null;
            bool down = false;
            try { down = m != null && m.InputManager != null && m.InputManager.IsGameKeyDown(9); } catch (Exception) { }
            bool released = _attackWasDown && !down;
            _attackWasDown = down;
            if (p == null || !p.IsActive() || p.Controller != AgentControllerType.Player || p.MountAgent == null || _gunControl == null) { _releaseT = -10f; return; }
            Walker w;
            if (!_walkers.TryGetValue(p.MountAgent, out w)) { _releaseT = -10f; return; }
            MissionWeapon held = p.WieldedWeapon;
            if (held.IsEmpty || held.Item != _gunControl) { _releaseT = -10f; return; }
            if (released) _releaseT = _time;
            if (_releaseT < 0f) return;
            bool engineCame = _lastEngineShotT >= _releaseT - 0.05f;
            if (_inputFire == "auto" && engineCame) { _releaseT = -10f; return; }
            if (_inputFire == "auto" && _time - _releaseT < _inputWait) return;
            _releaseT = -10f;
            if (_time - _lastInputT < _inputCooldown) return;
            _lastInputT = _time;
            Vec3 from, dir;
            CameraRay(p, out from, out dir);
            Vec3 aim = AimPoint(p, p.MountAgent, from, dir);
            FireAt(p, w, aim, false, true);
            _sInputBursts++;
            if (_playerBurst > 1)
            {
                Burst b = new Burst();
                b.Shooter = p; b.W = w; b.Rocket = false; b.Left = _playerBurst - 1; b.NextShot = _time + _playerGap; b.Aim = aim;
                _bursts.Add(b);
            }
            if (_sInputBursts <= 2 || _debug >= 2) Log("player input burst (" + (_inputFire == "always" ? "always" : "no engine shot within " + F1(_inputWait) + " s") + ") from AT-RT " + w.Mount.Index + " -> " + V(aim));
        }

        // the crosshair's line: the mission camera (View dll) if there is one, else the player's eyes and look direction
        private static void CameraRay(Agent p, out Vec3 from, out Vec3 dir)
        {
            try
            {
                TaleWorlds.MountAndBlade.View.Screens.MissionScreen ms = TaleWorlds.ScreenSystem.ScreenManager.TopScreen as TaleWorlds.MountAndBlade.View.Screens.MissionScreen;
                if (ms != null && ms.CombatCamera != null)
                {
                    from = ms.CombatCamera.Position; dir = ms.CombatCamera.Direction;
                    if (dir.LengthSquared > 1e-6f) { dir.Normalize(); from = from + dir * 1.0f; return; }
                }
            }
            catch (Exception) { }
            from = p.GetEyeGlobalPosition(); dir = p.LookDirection;
            if (dir.LengthSquared < 1e-6f) dir = p.MountAgent != null ? p.MountAgent.Frame.rotation.f : new Vec3(0f, 1f, 0f, -1f);
            dir.Normalize();
        }

        private void HandleCharge(Mission.Missile charge)
        {
            if (charge == null) { _sNullMissile++; return; }
            if (_original == "keep") return;
            if (_original == "remove")
            {
                try { int idx = charge.Index; Mission.RemoveMissileAsClient(idx); _sChargesRemoved++; return; }
                catch (Exception e) { Log("WARN RemoveMissileAsClient failed (" + e.Message + "): falling back to sink for this session"); _original = "sink"; }
            }
            Vec3 v = new Vec3(0f, 0f, -Math.Abs(_sinkSpeed), -1f);   // straight down: lands under the shooter within a fraction of a second
            charge.SetVelocity(ref v);
            _sChargesSunk++;
        }

        // one bolt (or rocket) from the muzzle at a world point
        private void FireAt(Agent shooter, Walker w, Vec3 aimPoint, bool rocket, bool player)
        {
            Mission m = Mission;
            Use(w); if (Gate(w, rocket, player)) return;   // atst_v2: this walker's gun profile; no rockets / player cooldown where the profile says so
            ItemObject ammo = rocket ? _rocketAmmo : AmmoFor(shooter);
            if (ammo == null) return;
            Vec3 nose;
            Vec3 muzzle = Muzzle(w, out nose);
            float spd = rocket ? _rocketSpeed : _speed;
            // >>> hover_tank_v1 side_guns
            bool hvSide = player && !rocket && HoverHooks.SideGuns(w.Mount, w.Shots, ref muzzle, ref nose);   // crew mode 2a: the driver's trigger fires the side guns
            float hvYaw = _arcYaw, hvUp = _arcUp, hvDown = _arcDown;
            if (hvSide) HoverHooks.SideArc(w.Mount, ref hvYaw, ref hvUp, ref hvDown);
            // <<< hover_tank_v1 side_guns
            if (player) aimPoint = Lead(muzzle, aimPoint, Vec3.Zero, spd, MBGlobals.Gravity);   // the aim point is where the crosshair is: add the drop (AI aims already include lead + drop)
            Vec3 dir = aimPoint - muzzle;
            if (dir.LengthSquared < 1e-4f) dir = nose;
            dir.Normalize();
            // >>> hover_tank_v1 side_arc
            if (!InArc(nose, dir, hvYaw, hvUp, hvDown))   // the side guns' own arc when hvSide, else the profile's
            {
                if (player && _outOfArc == "block") { _sOutOfArcBlocked++; return; }
                if (!player || _outOfArc == "clamp") { dir = ClampToArc(nose, dir, hvYaw, hvUp, hvDown); _sClamped++; }
            }
            // <<< hover_tank_v1 side_arc
            if (!rocket && _spread > 0f) dir = Spread(dir, _spread);
            Vec3 start = muzzle + dir * (_muzzleForward * AtstHooks.SizeOf(w.Mount)) + TwinShift(w, dir);   // atst_v2: twin barrels; atst_v3: size
            Mat3 rot = Mat3.Identity;
            rot.f = dir;
            rot.u = Vec3.Up;
            rot.Orthonormalize();
            Banner banner = null;
            try { if (shooter.Origin != null) banner = shooter.Origin.Banner; } catch (Exception) { }
            MissionWeapon mw = new MissionWeapon(ammo, null, banner, (short)1);
            Mission.Missile mis = m.AddCustomMissile(shooter, mw, start, dir, rot, spd, spd, false, null, -1);
            if (mis == null) { Log("WARN AddCustomMissile returned null (AT-RT " + w.Mount.Index + ")"); return; }
            Own o = new Own();
            o.Shooter = shooter; o.Rocket = rocket; o.Player = player; o.Time = _time;
            _own[mis.Index] = o;
            w.Shots++;
            if (rocket) _sRockets++; else if (player) _sPlayerShots++; else _sAiShots++;
            int snd = rocket && _rocketSoundId >= 0 ? _rocketSoundId : _soundId;
            if (snd >= 0) m.MakeSound(snd, start, false, true, -1, -1);
            if (!rocket) { _lastShotT = _time; _lastShotPos = start; _echoPending = _echoId >= 0; }
            MuzzleFx(start, dir, ammo);
            if (_debug >= 2 || (w.Shots <= 2 && _debug >= 1))
                Log((player ? "player" : "AI") + " " + (rocket ? "rocket" : "bolt") + " from AT-RT " + w.Mount.Index + " by " + shooter.Name + "#" + shooter.Index
                    + " muzzle " + V(start) + " dir " + V(dir) + " -> " + V(aimPoint) + " (" + F1((aimPoint - start).Length) + " m) missile " + mis.Index
                    + (w.Shots == 2 && _debug < 2 ? "  (further shots counted in the summary)" : ""));
        }

        private ItemObject AmmoFor(Agent shooter)
        {
            if (_ammoByCulture.Count > 0)
            {
                try
                {
                    BasicCharacterObject ch = shooter.Character;
                    if (ch != null && ch.Culture != null)
                    {
                        ItemObject it;
                        if (_ammoByCulture.TryGetValue(ch.Culture.StringId, out it)) return it;
                    }
                }
                catch (Exception) { }
            }
            return _ammo;
        }

        private void RocketBlast(Own o, Vec3 pos)
        {
            if (!_explLooked) { _explLooked = true; _expl = Mission.GetMissionBehavior<ExplosiveBehavior>(); if (_expl == null) Log("WARN ExplosiveBehavior is not in this mission: rockets cannot explode"); }
            if (_expl == null || string.IsNullOrEmpty(_rocketBlast) || _rocketBlast == "-") return;
            string why;
            Agent owner = o.Shooter != null && o.Shooter.IsActive() ? o.Shooter : null;
            if (_expl.ExplodeLike(_rocketBlast, "atrt_rocket", pos, owner, null, _rocketRadius, _rocketDamage, _rocketMin, 0f, _rocketRadius * 0.6f, false, false, out why)) _sBlasts++;
            else Log("WARN rocket blast failed: " + why);
        }

        // ------------------------------------------------------------------ muzzle flash (the BlasterFx calls: particle burst + pooled point light)
        private void MuzzleFx(Vec3 pos, Vec3 dir, ItemObject ammo)
        {
            if (_fxThisFrame >= _maxFxPerFrame) return;
            Scene sc = Mission.Scene;
            if (sc == null) return;
            try { if (sc.LastFinalRenderCameraPosition.DistanceSquared(pos) > _fxDistance * _fxDistance) return; } catch (Exception) { }
            _fxThisFrame++;
            MatrixFrame fr = MatrixFrame.Identity;
            fr.origin = pos;
            fr.rotation.f = dir;
            fr.rotation.u = Vec3.Up;
            fr.rotation.Orthonormalize();
            if (_psysId >= 0) { try { sc.CreateBurstParticle(_psysId, fr); } catch (Exception) { _psysId = -1; } }
            if (!_lightOn || _lightPool <= 0) return;
            PooledLight pl;
            if (_lights.Count < _lightPool)
            {
                pl = new PooledLight();
                pl.Entity = GameEntity.CreateEmpty(sc, false, false, false);
                pl.Light = Light.CreatePointLight(_lightRadius);
                if (pl.Entity == null || pl.Light == null) { _lightPool = _lights.Count; return; }
                pl.Light.SetShadowType(Light.ShadowType.NoShadow);
                pl.Entity.AddLight(pl.Light);
                _lights.Add(pl);
            }
            else { pl = _lights[_nextLight]; _nextLight = (_nextLight + 1) % _lights.Count; }
            MatrixFrame lf = MatrixFrame.Identity;
            lf.origin = pos;
            pl.Entity.SetGlobalFrame(ref lf, true);
            pl.Light.Radius = _lightRadius;
            pl.Light.LightColor = ammo != null && ammo.StringId.IndexOf("red", StringComparison.OrdinalIgnoreCase) >= 0 ? _lightRgbRed : _lightRgbBlue;
            pl.Light.Intensity = _lightIntensity;
            pl.Light.SetVisibility(true);
            pl.Until = _time + _lightTime;
            pl.On = true;
        }

        private void TickLights()
        {
            for (int i = 0; i < _lights.Count; i++)
            {
                PooledLight pl = _lights[i];
                if (pl.On && _time >= pl.Until) { pl.On = false; try { pl.Light.SetVisibility(false); } catch (Exception) { } }
            }
        }

        // ------------------------------------------------------------------ helpers
        private void Summary(string when)
        {
            Log("summary (" + when + "): AT-RTs " + _sWalkers + " (now " + _list.Count + "), AI bolts " + _sAiShots + ", player bolts " + _sPlayerShots + ", rockets " + _sRockets
                + ", blasts " + _sBlasts + ", own hits on agents " + _sHits + " (damage " + _sDamage + ", per hit " + (_sHits - _sNoDamage > 0 ? F1((float)_sDamage / (_sHits - _sNoDamage)) : "-") + ", no damage value " + _sNoDamage
                + "), wrecks " + _sWrecks + " (blasts " + _sWreckBlasts + ", failed " + _sWreckFailed + "), player input bursts " + _sInputBursts + ", ammo refills " + _sRefills + ", gun-control charges " + _sCharges + " (sunk " + _sChargesSunk + ", removed " + _sChargesRemoved
                + ", not found " + _sNullMissile + ", not on an AT-RT " + _sOffWalker + "), no-target waits " + _sNoTarget + ", blocked lines " + _sBlocked + ", friend in the way " + _sFriendBlocked
                + ", clamped to arc " + _sClamped + ", out-of-arc blocked " + _sOutOfArcBlocked + ", bone fallbacks " + _sBoneFallback);
        }

        private static Vec3 Chest(Agent a)
        {
            try { return a.GetChestGlobalPosition(); }
            catch (Exception) { Vec3 p = a.Position; p.z += 1.2f; return p; }
        }

        private static bool Blocked(Mission m, Vec3 from, Vec3 to)
        {
            try
            {
                float total = from.Distance(to);
                if (total < 0.5f) return false;
                float coll;
                Vec3 point;
                if (m.Scene.RayCastForClosestEntityOrTerrain(from, to, out coll, out point, 0.01f, BodyFlags.CommonCollisionExcludeFlagsForCombat | BodyFlags.MissileOnly))
                    return coll < total - 1.0f;
            }
            catch (Exception) { }
            return false;
        }

        internal static Vec3 ToWorld(MatrixFrame fr, Vec3 local)
        {
            return fr.origin + fr.rotation.s * local.x + fr.rotation.f * local.y + fr.rotation.u * local.z;
        }

        private static Vec3 Dir(Vec3 d)
        {
            if (d.LengthSquared < 1e-8f) return new Vec3(0f, 1f, 0f, -1f);
            d.Normalize();
            return d;
        }

        private static Vec3 Spread(Vec3 dir, float deg)
        {
            float a = deg * Deg;
            Vec3 side = Vec3.CrossProduct(dir, Vec3.Up);
            if (side.LengthSquared < 1e-4f) side = new Vec3(1f, 0f, 0f, -1f); else side.Normalize();
            Vec3 up = Vec3.CrossProduct(side, dir);
            Vec3 r = dir + side * (a * (MBRandom.RandomFloat * 2f - 1f)) + up * (a * (MBRandom.RandomFloat * 2f - 1f));
            r.Normalize();
            return r;
        }

        internal static string[] Names(string v)
        {
            if (string.IsNullOrEmpty(v)) return new string[0];
            List<string> r = new List<string>();
            foreach (string p in v.Split(new char[] { ',', ';', '|' }, StringSplitOptions.RemoveEmptyEntries))
            {
                string t = p.Trim();
                if (t.Length > 0) r.Add(t);
            }
            return r.ToArray();
        }

        internal static Vec3 V3(string v, Vec3 d)
        {
            if (string.IsNullOrEmpty(v)) return d;
            string[] p = v.Split(',');
            if (p.Length < 3) return d;
            float x, y, z;
            if (!float.TryParse(p[0].Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out x)) return d;
            if (!float.TryParse(p[1].Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out y)) return d;
            if (!float.TryParse(p[2].Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out z)) return d;
            return new Vec3(x, y, z, -1f);
        }

        private static string F0(float v) { return v.ToString("0", CultureInfo.InvariantCulture); }
        private static string F1(float v) { return v.ToString("0.0", CultureInfo.InvariantCulture); }
        private static string V(Vec3 v) { return F1(v.x) + "," + F1(v.y) + "," + F1(v.z); }
    }
}
