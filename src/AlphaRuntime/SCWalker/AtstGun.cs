// AGENT-WRITTEN PROPOSAL (atst_v2, 2026-12-02, Claude helper). NOT RUN IN GAME YET.
// Compile-checked offline: Mono mcs -langversion:5 -nostdlib against the real v1.5.7 DLLs with the live build.bat file list.
// SWTC.Sound - two things for the bigger walkers, in ONE source file (the csc line of build.bat has little room left):
//
// 1. GUN PROFILES (the second half of `partial class AtrtGunBehavior`; AtrtGun.cs gets 7 one-line hooks, see atst2_install.py).
//    A profile is a block `<id>.<key> = value` in ModuleData/sw_atrt_gun.txt, listed in `profiles = atst`. A walker whose mount item id
//    or monster id starts with `<id>.match` fires with the profile's numbers instead of the file's general (AT-RT) ones: bolt item (and
//    per rider culture), speed, spread, burst / gap / cooldown, range, arc, sound, wreck blast, twin barrels (`twin` = metres between
//    them: bolts leave alternately left and right of the table's muzzle point), rockets on/off (default OFF), player cooldown.
//    How: the general numbers are private fields of AtrtGunBehavior. Use(walker) copies the walker's profile into those fields before
//    the gun code works on that walker (AiGun, FireAt, the wreck blast) and the general ones back for an AT-RT. Nothing else changes.
//    No profile lines in the file = exactly the old behaviour.
//
// 2. HULL (class WalkerHullBehavior, own settings file ModuleData/sw_walker_hull.txt, log sw_walker_hull.log; off without the file).
//    The engine's hit volume of a walker is the hidden horse-sized mount. The drawn AT-ST cabin is 3.3-5 m up: bolts aimed at it fly
//    through. This behaviour gives listed walkers a code-made volume (a capsule: axis from z_low to z_high above the mount's feet,
//    `radius` wide) and watches the flying missiles (Mission.MissilesList, as Deflect.cs): a missile whose path crosses the capsule
//    is counted as a hit on the MOUNT: damage = (ammo damage + the shooter's ranged weapon damage when the ammo is his own) through
//    the game's armour formula with the mount's armour, as a Blow + Agent.RegisterBlow (the Explosives.cs / DualPairs.cs
//    construction: kill credit to the shooter). The missile is then hidden and slowed to a crawl (MBMissile.SetVelocity) so it does
//    no second hit. The engine capsule, the camera formula and pathing are NOT touched.
// No Harmony, C# 5, no `in` overrides. Fail-soft: an exception switches the hull feature off for the session; a profile error falls
// back to the general numbers.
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
    // ====================================================================== 1. gun profiles
    public partial class AtrtGunBehavior
    {
        private class Prof
        {
            public string Id, Name;
            public string[] Match;
            public ItemObject Ammo;
            public Dictionary<string, ItemObject> AmmoByCulture = new Dictionary<string, ItemObject>(StringComparer.OrdinalIgnoreCase);
            public float Speed, Spread, ArcYaw, ArcUp, ArcDown, AiGap, AiCooldown, AiRange, AiMinRange, PlayerGap, MuzzleForward;
            public int AiBurst, PlayerBurst, SoundId, EchoId;
            public bool Rockets;
            public float Twin, PlayerCooldown;
            public string WreckLike;
            public float WreckRadius, WreckDamage, WreckMin, WreckKnockdown, WreckKnockback, WreckHeight, WreckDelay;
            public int Walkers, Shots;
        }
        private class ProfState { public Prof P; public float BurstStart = -100f, BurstEnd = -100f; }

        private readonly List<Prof> _profs = new List<Prof>();
        private readonly Dictionary<Agent, ProfState> _profByMount = new Dictionary<Agent, ProfState>();
        private readonly Dictionary<int, Prof> _profByWreck = new Dictionary<int, Prof>();
        private Prof _base, _cur;          // _base = the file's general numbers (the AT-RT); _cur = what the fields hold now (null = base)
        private bool _aiRocketsBase, _profBroken;
        private int _sGated;

        // called at the end of Load(): remember the general numbers, read the profiles
        private void LoadProfiles(Settings s)
        {
            try
            {
                _base = Snapshot();
                _aiRocketsBase = _aiRockets;
                _cur = null;
                foreach (string raw in Names(s.Str("profiles", "")))
                {
                    string id = raw.Trim();
                    if (id.Length == 0) continue;
                    string k = id + ".";
                    Prof p = Snapshot();
                    p.Id = id;
                    p.Name = s.Str(k + "name", id);
                    p.Match = Names(s.Str(k + "match", ""));
                    if (p.Match.Length == 0) { Log("WARN profile '" + id + "': no " + k + "match line - ignored"); continue; }
                    string ammoId = s.Str(k + "ammo", null);
                    if (ammoId != null) { ItemObject it = Item(ammoId, k + "ammo"); if (it != null) p.Ammo = it; }
                    string abc = s.Str(k + "ammo_by_culture", null);
                    if (abc != null)
                    {
                        p.AmmoByCulture = new Dictionary<string, ItemObject>(StringComparer.OrdinalIgnoreCase);
                        foreach (string pair in Names(abc))
                        {
                            int c = pair.IndexOf(':');
                            if (c <= 0) continue;
                            ItemObject it = Item(pair.Substring(c + 1).Trim(), k + "ammo_by_culture");
                            if (it != null) p.AmmoByCulture[pair.Substring(0, c).Trim().Replace("Culture.", "")] = it;
                        }
                    }
                    p.Speed = Math.Max(10f, s.F(k + "speed", p.Speed)); p.Spread = s.F(k + "spread", p.Spread);
                    p.ArcYaw = s.F(k + "arc_yaw", p.ArcYaw); p.ArcUp = s.F(k + "arc_up", p.ArcUp); p.ArcDown = s.F(k + "arc_down", p.ArcDown);
                    p.AiBurst = Math.Max(1, (int)s.F(k + "ai_burst", p.AiBurst)); p.AiGap = Math.Max(0.03f, s.F(k + "ai_gap", p.AiGap));
                    p.AiCooldown = Math.Max(0.1f, s.F(k + "ai_cooldown", p.AiCooldown));
                    p.AiRange = s.F(k + "ai_range", p.AiRange); p.AiMinRange = s.F(k + "ai_min_range", p.AiMinRange);
                    p.PlayerBurst = Math.Max(1, (int)s.F(k + "player_burst", p.PlayerBurst)); p.PlayerGap = Math.Max(0.03f, s.F(k + "player_gap", p.PlayerGap));
                    p.PlayerCooldown = Math.Max(0f, s.F(k + "player_cooldown", 0f));
                    p.MuzzleForward = s.F(k + "muzzle_forward", p.MuzzleForward);
                    p.Twin = s.F(k + "twin", 0f);
                    p.Rockets = s.B(k + "rockets", false);          // a profile has NO rockets unless its block says so
                    string snd = s.Str(k + "sound", null), echo = s.Str(k + "echo", null);
                    if (snd != null) p.SoundId = Ev(snd);
                    if (echo != null) p.EchoId = Ev(echo);
                    p.WreckLike = s.Str(k + "explode_like", p.WreckLike); p.WreckDelay = Math.Max(0f, s.F(k + "explode_delay", p.WreckDelay));
                    p.WreckRadius = s.F(k + "explode_radius", p.WreckRadius); p.WreckDamage = s.F(k + "explode_damage", p.WreckDamage); p.WreckMin = s.F(k + "explode_min_damage", p.WreckMin);
                    p.WreckKnockdown = s.F(k + "explode_knockdown_radius", p.WreckKnockdown); p.WreckKnockback = s.F(k + "explode_knockback_radius", p.WreckKnockback);
                    p.WreckHeight = s.F(k + "explode_height", p.WreckHeight);
                    _profs.Add(p);
                    Log("gun profile '" + id + "' (" + p.Name + "): match " + string.Join("|", p.Match) + " | ammo " + (p.Ammo != null ? p.Ammo.StringId : "MISSING") + ", by culture " + p.AmmoByCulture.Count
                        + " | speed " + F0(p.Speed) + " spread " + F1(p.Spread) + " | twin " + (p.Twin > 0f ? p.Twin.ToString("0.00", CultureInfo.InvariantCulture) + " m" : "no")
                        + " | AI burst " + p.AiBurst + " gap " + p.AiGap.ToString("0.00", CultureInfo.InvariantCulture) + " cooldown " + F1(p.AiCooldown) + " range " + F0(p.AiMinRange) + "-" + F0(p.AiRange)
                        + " | player burst " + p.PlayerBurst + " gap " + p.PlayerGap.ToString("0.00", CultureInfo.InvariantCulture) + " cooldown " + F1(p.PlayerCooldown)
                        + " | arc yaw " + F0(p.ArcYaw) + " up " + F0(p.ArcUp) + " down " + F0(p.ArcDown) + " | sound " + p.SoundId + " echo " + p.EchoId + " | rockets " + (p.Rockets ? "as the file says" : "OFF")
                        + " | wreck r " + F1(p.WreckRadius) + " dmg " + F0(p.WreckDamage) + "/" + F0(p.WreckMin));
                }
            }
            catch (Exception e) { _profBroken = true; _profs.Clear(); Log("WARN gun profiles not read (" + e.GetType().Name + " " + e.Message + "): every walker uses the general numbers"); }
        }

        private Prof Snapshot()
        {
            Prof p = new Prof();
            p.Ammo = _ammo;
            foreach (KeyValuePair<string, ItemObject> kv in _ammoByCulture) p.AmmoByCulture[kv.Key] = kv.Value;
            p.Speed = _speed; p.Spread = _spread; p.ArcYaw = _arcYaw; p.ArcUp = _arcUp; p.ArcDown = _arcDown;
            p.AiBurst = _aiBurst; p.AiGap = _aiGap; p.AiCooldown = _aiCooldown; p.AiRange = _aiRange; p.AiMinRange = _aiMinRange;
            p.PlayerBurst = _playerBurst; p.PlayerGap = _playerGap; p.MuzzleForward = _muzzleForward;
            p.SoundId = _soundId; p.EchoId = _echoId; p.Rockets = true;
            p.WreckLike = _wreckLike; p.WreckRadius = _wreckRadius; p.WreckDamage = _wreckDamage; p.WreckMin = _wreckMin;
            p.WreckKnockdown = _wreckKnockdown; p.WreckKnockback = _wreckKnockback; p.WreckHeight = _wreckHeight; p.WreckDelay = _wreckDelay;
            return p;
        }

        private void Apply(Prof p)
        {
            Prof v = p != null ? p : _base;
            if (v == null) return;
            _ammo = v.Ammo;
            _ammoByCulture.Clear();
            foreach (KeyValuePair<string, ItemObject> kv in v.AmmoByCulture) _ammoByCulture[kv.Key] = kv.Value;
            _speed = v.Speed; _spread = v.Spread; _arcYaw = v.ArcYaw; _arcUp = v.ArcUp; _arcDown = v.ArcDown;
            _aiBurst = v.AiBurst; _aiGap = v.AiGap; _aiCooldown = v.AiCooldown; _aiRange = v.AiRange; _aiMinRange = v.AiMinRange;
            _playerBurst = v.PlayerBurst; _playerGap = v.PlayerGap; _muzzleForward = v.MuzzleForward;
            _soundId = v.SoundId; _echoId = v.EchoId;
            _aiRockets = _aiRocketsBase && v.Rockets;
            _wreckLike = v.WreckLike; _wreckRadius = v.WreckRadius; _wreckDamage = v.WreckDamage; _wreckMin = v.WreckMin;
            _wreckKnockdown = v.WreckKnockdown; _wreckKnockback = v.WreckKnockback; _wreckHeight = v.WreckHeight; _wreckDelay = v.WreckDelay;
            _cur = p;
        }

        private ProfState StateOf(Agent mount)
        {
            if (mount == null) return null;
            ProfState st;
            if (_profByMount.TryGetValue(mount, out st)) return st;
            st = new ProfState();
            string mon = null, item = null;
            try { if (mount.Monster != null) mon = mount.Monster.StringId; } catch (Exception) { }
            try
            {
                ItemObject it = null;
                if (mount.SpawnEquipment != null) it = mount.SpawnEquipment[EquipmentIndex.Horse].Item;
                if (it == null && mount.RiderAgent != null && mount.RiderAgent.SpawnEquipment != null) it = mount.RiderAgent.SpawnEquipment[EquipmentIndex.Horse].Item;
                if (it != null) item = it.StringId;
            }
            catch (Exception) { }
            for (int i = 0; i < _profs.Count && st.P == null; i++)
            {
                Prof p = _profs[i];
                for (int j = 0; j < p.Match.Length; j++)
                {
                    string m = p.Match[j];
                    if ((mon != null && mon.StartsWith(m, StringComparison.OrdinalIgnoreCase)) || (item != null && item.StartsWith(m, StringComparison.OrdinalIgnoreCase))) { st.P = p; break; }
                }
            }
            _profByMount[mount] = st;
            if (st.P != null)
            {
                st.P.Walkers++;
                if (st.P.Walkers <= 3 || _debug >= 2) Log("walker agent " + mount.Index + " (" + (item != null ? item : mon) + ") uses gun profile '" + st.P.Id + "' (" + st.P.Name + ")");
            }
            return st;
        }

        // hook: first line of AiGun and FireAt
        private void Use(Walker w)
        {
            if (_profs.Count == 0 || _profBroken) return;
            try
            {
                ProfState st = StateOf(w != null ? w.Mount : null);
                Prof p = st != null ? st.P : null;
                if (p != _cur) Apply(p);
            }
            catch (Exception e) { _profBroken = true; try { Apply(null); } catch (Exception) { } Log("WARN gun profiles switched off (" + e.GetType().Name + " " + e.Message + ")"); }
        }

        // hook in FireAt after Use: true = this shot is not fired (a rocket from a profile without rockets; a player burst inside the cooldown)
        private bool Gate(Walker w, bool rocket, bool player)
        {
            if (_profs.Count == 0 || _profBroken || _cur == null) return false;
            if (rocket && !_cur.Rockets) { _sGated++; return true; }
            if (!player || rocket || _cur.PlayerCooldown <= 0f) return false;
            ProfState st = StateOf(w.Mount);
            if (st == null) return false;
            if (_time <= st.BurstEnd) return false;                                   // a later bolt of the running burst
            if (_time - st.BurstStart < _cur.PlayerCooldown) { _sGated++; return true; }
            st.BurstStart = _time;
            st.BurstEnd = _time + (_playerBurst - 1) * (_playerGap + 0.06f) + 0.05f;   // the later bolts come a frame or two late
            return false;
        }

        // hook in FireAt: twin barrels - bolts leave alternately left / right of the muzzle point (across the line of fire)
        private Vec3 TwinShift(Walker w, Vec3 dir)
        {
            if (_cur == null || _cur.Twin <= 0f) return Vec3.Zero;
            Vec3 side = Vec3.CrossProduct(dir, Vec3.Up);
            if (side.LengthSquared < 1e-5f) return Vec3.Zero;
            side.Normalize();
            _cur.Shots++;
            return side * ((w.Shots & 1) == 0 ? -0.5f * _cur.Twin : 0.5f * _cur.Twin) * AtstHooks.SizeOf(w.Mount);   // atst_v3: size
        }

        // hooks for the wreck blast: QueueWreck (the dying mount is still readable) and the blast itself
        private void UseMount(Agent mount)
        {
            if (_profs.Count == 0 || _profBroken) return;
            try
            {
                ProfState st = StateOf(mount);
                Prof p = st != null ? st.P : null;
                if (p != _cur) Apply(p);
                if (mount != null) _profByWreck[mount.Index] = p;
            }
            catch (Exception) { }
        }

        private void UseWreck(int agentIndex)
        {
            if (_profs.Count == 0 || _profBroken) return;
            try
            {
                Prof p;
                if (!_profByWreck.TryGetValue(agentIndex, out p)) p = null;
                _profByWreck.Remove(agentIndex);
                if (p != _cur) Apply(p);
            }
            catch (Exception) { }
        }
    }

    // ====================================================================== 2. hull
    // >>> hover_tank_v1 hull_partial
    public partial class WalkerHullBehavior : MissionBehavior   // partial: the lying hull of hover tanks is in HoverTank.cs
    // <<< hover_tank_v1 hull_partial
    {
        private class HullDef
        {
            public string Id;
            public string[] Match;
            public float ZLow = 2.7f, ZHigh = 4.2f, Radius = 0.9f, Forward = 0.15f, DamageMult = 1f, Armor = -1f;
            public int Hits; public long Damage;
            // >>> hover_tank_v1 hull_fields
            public bool Lying; public float YBack, YFront, Z; public float[] XOff = new float[] { 0f };   // lying capsule(s) (HoverTank.cs)
            // <<< hover_tank_v1 hull_fields
        }
        private class Hull { public Agent Mount; public HullDef D; }

        private readonly Feature _f;
        private readonly Settings _s;
        private readonly List<HullDef> _defs = new List<HullDef>();
        private readonly List<Hull> _hulls = new List<Hull>();
        private readonly HashSet<Agent> _seen = new HashSet<Agent>();
        private readonly Dictionary<int, float> _handled = new Dictionary<int, float>();
        private readonly List<int> _purge = new List<int>();
        private bool _loaded, _friendly, _selfTest;
        private int _debug = 1, _detailLeft = 30, _psysId = -1, _soundId = -1;
        private float _time, _nextScan, _nextSummary = 60f, _sinkSpeed = 3f, _lookahead = 1f, _minSpeed = 20f, _defaultDamage = 30f;
        private string[] _ammoPrefixes = new string[0];
        private int _sHits, _sFriendlySkipped, _sChecked;
        private long _sDamage;

        internal WalkerHullBehavior(Feature f, Settings s) { _f = f; _s = s; }
        public override MissionBehaviorType BehaviorType { get { return MissionBehaviorType.Other; } }
        private void Log(string t) { _f.Log(t); }
        private static string F1(float v) { return v.ToString("0.0", CultureInfo.InvariantCulture); }
        private static string F2(float v) { return v.ToString("0.00", CultureInfo.InvariantCulture); }
        private static string V(Vec3 v) { return F1(v.x) + "," + F1(v.y) + "," + F1(v.z); }

        private void Load()
        {
            _loaded = true;
            Settings s = _s;
            _debug = (int)s.F("debug", _debug);
            _detailLeft = (int)s.F("detail_lines", _detailLeft);
            _friendly = s.B("friendly_fire", false);
            _sinkSpeed = Math.Abs(s.F("sink_speed", _sinkSpeed));
            _lookahead = Math.Max(0f, s.F("lookahead_frames", _lookahead));
            _minSpeed = s.F("min_speed", _minSpeed);
            _defaultDamage = s.F("damage_default", _defaultDamage);
            string ap = s.Str("missiles", "*").Trim();
            _ammoPrefixes = ap == "*" || ap.Length == 0 ? new string[0] : AtrtGunBehavior.Names(ap);
            for (int i = 0; i < _ammoPrefixes.Length; i++) _ammoPrefixes[i] = _ammoPrefixes[i].TrimEnd('*');
            string ps = s.Str("hit_particle", "psys_game_missile_metal_coll");
            try { if (!string.IsNullOrEmpty(ps) && ps != "-") _psysId = ParticleSystemManager.GetRuntimeIdByName(ps); } catch (Exception) { _psysId = -1; }
            string snd = s.Str("hit_sound", "-");
            try { if (!string.IsNullOrEmpty(snd) && snd != "-") _soundId = SoundEvent.GetEventIdFromString(snd); } catch (Exception) { _soundId = -1; }
            List<string> names = new List<string>();
            foreach (string raw in AtrtGunBehavior.Names(s.Str("hulls", "")))
            {
                string id = raw.Trim();
                if (id.Length == 0) continue;
                string k = id + ".";
                HullDef d = new HullDef();
                d.Id = id;
                d.Match = AtrtGunBehavior.Names(s.Str(k + "match", ""));
                if (d.Match.Length == 0) { Log("WARN hull '" + id + "': no " + k + "match line - ignored"); continue; }
                d.ZLow = s.F(k + "z_low", d.ZLow); d.ZHigh = Math.Max(d.ZLow, s.F(k + "z_high", d.ZHigh)); d.Radius = Math.Max(0.05f, s.F(k + "radius", d.Radius));
                d.Forward = s.F(k + "forward", d.Forward); d.DamageMult = s.F(k + "damage_mult", d.DamageMult);
                // >>> hover_tank_v1 hull_load
                HoverHullLoad(s, k, d);   // <id>.lying = 1: capsule(s) along the forward (hover tanks)
                // <<< hover_tank_v1 hull_load
                string ar = s.Str(k + "armor", "auto").Trim().ToLowerInvariant();
                float av;
                d.Armor = ar != "auto" && float.TryParse(ar, NumberStyles.Float, CultureInfo.InvariantCulture, out av) ? av : -1f;
                _defs.Add(d);
                names.Add(id + " (match " + string.Join("|", d.Match) + ", capsule z " + F1(d.ZLow) + "-" + F1(d.ZHigh) + " m r " + F2(d.Radius) + " m, forward " + F2(d.Forward) + ", damage x" + F2(d.DamageMult) + ", armour " + (d.Armor < 0f ? "the mount's" : F1(d.Armor)) + ")");
            }
            // geometry self-test (two known cases): a wrong answer switches the feature off instead of mis-hitting
            Vec3 pt; float tt;
            bool a1 = SegCapsule(new Vec3(-5f, 0f, 3f, -1f), new Vec3(5f, 0f, 3f, -1f), new Vec3(0f, 0f, 2f, -1f), new Vec3(0f, 0f, 4f, -1f), 1f, out tt, out pt);
            bool a2 = SegCapsule(new Vec3(-5f, 1.5f, 3f, -1f), new Vec3(5f, 1.5f, 3f, -1f), new Vec3(0f, 0f, 2f, -1f), new Vec3(0f, 0f, 4f, -1f), 1f, out tt, out pt);
            _selfTest = a1 && !a2;
            Log("walker hull loaded: " + _defs.Count + " hull type(s): " + string.Join("; ", names.ToArray()) + " | missiles " + (_ammoPrefixes.Length == 0 ? "all" : string.Join("|", _ammoPrefixes))
                + " | friendly fire " + (_friendly ? "counts" : "passes through") + " | after a hit the missile is hidden and slowed to " + F1(_sinkSpeed) + " m/s | hit particle " + _psysId + " sound " + _soundId
                + " | geometry self-test " + (_selfTest ? "ok" : "FAILED - feature off") + (s.Bad.Count > 0 ? " | UNREADABLE LINES: " + string.Join(" / ", s.Bad.ToArray()) : ""));
            if (!_selfTest) _f.SwitchOff("hull geometry self-test failed");
        }

        public override void OnMissionTick(float dt)
        {
            if (_f.Off) return;
            try
            {
                if (!_loaded) Load();
                if (_defs.Count == 0 || _f.Off) return;
                _time += dt;
                if (_time >= _nextScan) { _nextScan = _time + 0.5f; Scan(); }
                if (_hulls.Count > 0) Check(dt);
                if (_time >= _nextSummary) { _nextSummary = _time + 60f; Summary("t=" + ((int)_time) + "s"); }
            }
            catch (Exception e) { _f.Fail("WalkerHullBehavior.OnMissionTick", e); }
        }

        public override void OnEndMissionInternal()
        {
            try { if (_loaded && _defs.Count > 0) Summary("mission end"); } catch (Exception) { }
        }

        private void Summary(string when)
        {
            Log("summary (" + when + "): hulls now " + _hulls.Count + ", hull hits " + _sHits + " (damage " + _sDamage + "), friendly missiles let through " + _sFriendlySkipped + ", missile checks " + _sChecked);
        }

        private void Scan()
        {
            Mission m = Mission;
            if (m == null) return;
            for (int i = _hulls.Count - 1; i >= 0; i--) if (_hulls[i].Mount == null || !_hulls[i].Mount.IsActive()) _hulls.RemoveAt(i);
            foreach (Agent a in m.Agents)
            {
                if (a == null || !a.IsMount || !a.IsActive() || _seen.Contains(a)) continue;
                _seen.Add(a);
                string mon = null, item = null;
                try { if (a.Monster != null) mon = a.Monster.StringId; } catch (Exception) { }
                try
                {
                    ItemObject it = null;
                    if (a.SpawnEquipment != null) it = a.SpawnEquipment[EquipmentIndex.Horse].Item;
                    if (it == null && a.RiderAgent != null && a.RiderAgent.SpawnEquipment != null) it = a.RiderAgent.SpawnEquipment[EquipmentIndex.Horse].Item;
                    if (it != null) item = it.StringId;
                }
                catch (Exception) { }
                for (int d = 0; d < _defs.Count; d++)
                {
                    bool hit = false;
                    for (int j = 0; j < _defs[d].Match.Length && !hit; j++)
                    {
                        string mt = _defs[d].Match[j];
                        hit = (mon != null && mon.StartsWith(mt, StringComparison.OrdinalIgnoreCase)) || (item != null && item.StartsWith(mt, StringComparison.OrdinalIgnoreCase));
                    }
                    if (!hit) continue;
                    Hull h = new Hull(); h.Mount = a; h.D = _defs[d];
                    _hulls.Add(h);
                    if (_detailLeft > 0) { _detailLeft--; Log("hull '" + h.D.Id + "' on mount agent " + a.Index + " (" + (item != null ? item : mon) + ") at " + V(a.Position)); }
                    break;
                }
            }
            _purge.Clear();
            foreach (KeyValuePair<int, float> kv in _handled) if (_time - kv.Value > 20f) _purge.Add(kv.Key);
            for (int i = 0; i < _purge.Count; i++) _handled.Remove(_purge[i]);
        }

        private void Check(float dt)
        {
            MBReadOnlyList<Mission.Missile> list = Mission.MissilesList;
            if (list == null || list.Count == 0) return;
            for (int i = 0; i < list.Count; i++)
            {
                Mission.Missile m = list[i];
                if (m == null || _handled.ContainsKey(m.Index)) continue;
                MissionWeapon mw = m.Weapon;
                if (mw.IsEmpty || mw.Item == null) continue;
                if (_ammoPrefixes.Length > 0)
                {
                    bool ok = false;
                    string id = mw.Item.StringId;
                    for (int k = 0; k < _ammoPrefixes.Length && !ok; k++) ok = id.StartsWith(_ammoPrefixes[k], StringComparison.OrdinalIgnoreCase);
                    if (!ok) continue;
                }
                Vec3 p = m.GetPosition();
                Vec3 v = m.GetVelocity();
                float speed = v.Length;
                if (speed < _minSpeed) continue;
                Vec3 from = p, to = p + v * (dt * _lookahead);
                try { Vec3 old = m.GetOldPosition(); if (old.DistanceSquared(p) < 400f) from = old; } catch (Exception) { }
                Agent shooter = m.ShooterAgent;
                for (int h = 0; h < _hulls.Count; h++)
                {
                    Hull hu = _hulls[h];
                    Agent mount = hu.Mount;
                    if (!mount.IsActive()) continue;
                    Vec3 feet = mount.Position;
                    float hs = AtstHooks.SizeOf(mount);   // atst_v3: the hull follows the walker size
                    // >>> hover_tank_v1 hull_reach
                    float reach = HullReach(hu.D) * hs + speed * dt * (1f + _lookahead) + 2f;   // standing: (z_high + radius) as before
                    // <<< hover_tank_v1 hull_reach
                    if (feet.DistanceSquared(p) > reach * reach) continue;
                    _sChecked++;
                    if (shooter != null && (shooter == mount || shooter == mount.RiderAgent)) continue;     // the walker's own gun
                    Vec3 fwd = mount.Frame.rotation.f; fwd.z = 0f;
                    if (fwd.LengthSquared > 1e-5f) fwd.Normalize(); else fwd = Vec3.Zero;
                    // >>> hover_tank_v1 hull_cross
                    float t; Vec3 at;
                    if (!HullCross(hu.D, mount, feet, fwd, hs, from, to, out t, out at)) continue;   // standing capsule exactly as atst_v3, or the lying one(s)
                    // <<< hover_tank_v1 hull_cross
                    if (!_friendly && shooter != null && shooter.IsActive() && Friendly(shooter, mount)) { _handled[m.Index] = _time; _sFriendlySkipped++; break; }
                    _handled[m.Index] = _time;
                    HullHit(hu, m, shooter, at, v, speed);
                    break;
                }
            }
        }

        private static bool Friendly(Agent shooter, Agent mount)
        {
            try
            {
                Agent rider = mount.RiderAgent;
                Team mt = rider != null ? rider.Team : mount.Team;
                Team st = shooter.Team;
                if (mt == null || st == null) return false;
                return !st.IsEnemyOf(mt);
            }
            catch (Exception) { return false; }
        }

        private void HullHit(Hull hu, Mission.Missile m, Agent shooter, Vec3 at, Vec3 vel, float speed)
        {
            Agent mount = hu.Mount;
            // raw damage: the ammo's own + the launcher's when the ammo is the shooter's own (engine shots; code-made bolts carry it all)
            float raw = 0f, baseSpeed = 0f;
            string how = "ammo";
            WeaponComponentData awc = m.Weapon.Item.PrimaryWeapon;
            if (awc != null) { raw = Math.Max(awc.MissileDamage, awc.ThrustDamage); baseSpeed = awc.MissileSpeed; }
            try
            {
                if (shooter != null && shooter.IsActive())
                {
                    EquipmentIndex wi = shooter.GetPrimaryWieldedItemIndex();
                    if (wi != EquipmentIndex.None)
                    {
                        MissionWeapon held = shooter.Equipment[wi];
                        WeaponComponentData hw = held.IsEmpty ? null : held.CurrentUsageItem;
                        if (hw != null && hw.IsRangedWeapon && !hw.IsConsumable && Carries(shooter, m.Weapon.Item))
                        {
                            raw += held.GetModifiedThrustDamageForCurrentUsage();
                            baseSpeed = held.GetModifiedMissileSpeedForCurrentUsage();
                            how = "ammo + " + held.Item.StringId;
                        }
                    }
                }
            }
            catch (Exception) { }
            if (raw <= 0f) { raw = _defaultDamage; how = "default"; }
            float sf = baseSpeed > 1f ? Math.Max(0.3f, Math.Min(1.2f, speed / baseSpeed)) : 1f;
            float magnitude = raw * sf * sf * hu.D.DamageMult;
            float armor = hu.D.Armor;
            if (armor < 0f) { armor = 0f; try { armor = mount.GetBaseArmorEffectivenessForBodyPart(BoneBodyPartType.Chest); } catch (Exception) { } }
            float dmg = magnitude;
            try { dmg = MissionGameModels.Current.StrikeMagnitudeModel.ComputeRawDamage(DamageTypes.Pierce, magnitude, armor, 1f); } catch (Exception) { }
            int damage = Math.Max(1, (int)Math.Round(dmg * AtstHooks.ArmourMult(mount, m.Weapon.Item, shooter)));   // atst_v3: armour class

            Vec3 dir = vel; dir.Normalize();
            Blow b = new Blow(shooter != null ? shooter.Index : -1);
            b.DamageCalculated = true;
            b.BaseMagnitude = magnitude;
            b.InflictedDamage = damage;
            b.DamageType = DamageTypes.Pierce;
            b.BoneIndex = 0;
            b.VictimBodyPart = BoneBodyPartType.Chest;
            b.BlowFlag = BlowFlags.None;
            b.Direction = dir;
            b.SwingDirection = dir;
            b.GlobalPosition = at;
            b.WeaponRecord.FillAsMeleeBlow(null, null, -1, 0);   // the Explosives.cs / DualPairs.cs construction
            AttackCollisionData acd = AttackCollisionData.GetAttackCollisionDataForDebugPurpose(
                false, false, false, true, false, false, false, false, false, false, false, false,
                CombatCollisionResult.StrikeAgent, -1, 0, (int)DamageTypes.Pierce, b.BoneIndex, BoneBodyPartType.Chest, (sbyte)-1, Agent.UsageDirection.AttackLeft, -1,
                (CombatHitResultFlags)0, 0.5f, 0.6f, 0f, 0f, 0f, 0f, 0f, 0f,
                Vec3.Up, b.Direction, b.GlobalPosition, Vec3.Zero, Vec3.Zero, mount.Velocity, Vec3.Up);
            float before = mount.Health;
            mount.RegisterBlow(b, ref acd);
            _sHits++; _sDamage += damage; hu.D.Hits++; hu.D.Damage += damage;

            // the missile is spent: hide it and let it crawl (no second hit on the engine's own volume below)
            try { GameEntity e = m.Entity; if ((object)e != null) e.SetVisibilityExcludeParents(false); } catch (Exception) { }
            Vec3 slow = new Vec3(0f, 0f, -_sinkSpeed, -1f);
            m.SetVelocity(ref slow);
            if (_psysId >= 0)
            {
                try { MatrixFrame hf = MatrixFrame.Identity; hf.origin = at; hf.rotation.f = -dir; hf.rotation.u = Vec3.Up; hf.rotation.Orthonormalize(); Mission.Scene.CreateBurstParticle(_psysId, hf); }
                catch (Exception) { _psysId = -1; }
            }
            if (_soundId >= 0) Mission.MakeSound(_soundId, at, false, true, shooter != null ? shooter.Index : -1, mount.Index);
            if (_debug >= 1 && _detailLeft > 0)
            {
                _detailLeft--;
                Log("HULL HIT '" + hu.D.Id + "' mount " + mount.Index + " by " + (shooter != null ? shooter.Name + "#" + shooter.Index : "?") + " missile " + m.Index + " (" + m.Weapon.Item.StringId + ") at " + V(at)
                    + " height " + F1(at.z - mount.Position.z) + " m | raw " + F1(raw) + " (" + how + ") speed x" + F2(sf) + " armour " + F1(armor) + " -> damage " + damage + AtstHooks.ArmourNote() + " | health " + F1(before) + " -> " + F1(mount.Health));
            }
        }

        private static bool Carries(Agent a, ItemObject ammo)
        {
            for (int k = 0; k < 4; k++)
            {
                MissionWeapon x = a.Equipment[(EquipmentIndex)k];
                if (x.IsEmpty || x.Item == null) continue;
                if (x.Item == ammo) return true;
                if (!x.AmmoWeapon.IsEmpty && x.AmmoWeapon.Item == ammo) return true;
            }
            return false;
        }

        // segment p0-p1 against a capsule (axis a-b, radius r): true when they come within r; t = fraction along p0-p1 of the closest
        // approach, at = that point. Closest points of two segments (Ericson, Real-Time Collision Detection 5.1.9).
        internal static bool SegCapsule(Vec3 p0, Vec3 p1, Vec3 a, Vec3 b, float r, out float t, out Vec3 at)
        {
            Vec3 d1 = p1 - p0, d2 = b - a, rr = p0 - a;
            float aa = Vec3.DotProduct(d1, d1), e = Vec3.DotProduct(d2, d2), f = Vec3.DotProduct(d2, rr);
            float s, u;
            const float eps = 1e-8f;
            if (aa <= eps && e <= eps) { s = 0f; u = 0f; }
            else if (aa <= eps) { s = 0f; u = Clamp01(f / e); }
            else
            {
                float c = Vec3.DotProduct(d1, rr);
                if (e <= eps) { u = 0f; s = Clamp01(-c / aa); }
                else
                {
                    float bb = Vec3.DotProduct(d1, d2), den = aa * e - bb * bb;
                    s = den > eps ? Clamp01((bb * f - c * e) / den) : 0f;
                    u = (bb * s + f) / e;
                    if (u < 0f) { u = 0f; s = Clamp01(-c / aa); }
                    else if (u > 1f) { u = 1f; s = Clamp01((bb - c) / aa); }
                }
            }
            Vec3 c1 = p0 + d1 * s, c2 = a + d2 * u;
            t = s; at = c1;
            float dd = c1.DistanceSquared(c2);
            if (dd > r * r) return false;
            // step back from the closest approach to (about) where the path enters the capsule
            float len = (float)Math.Sqrt(aa);
            if (len > 1e-4f) { t = Math.Max(0f, s - (float)Math.Sqrt(r * r - dd) / len); at = p0 + d1 * t; }
            return true;
        }

        private static float Clamp01(float x) { return x < 0f ? 0f : (x > 1f ? 1f : x); }
    }
}
