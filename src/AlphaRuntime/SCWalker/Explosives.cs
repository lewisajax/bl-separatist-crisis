// SWTC.Sound - explosives: rockets / grenades that explode on impact with radial damage, knockdown, particles, sound and camera shake.
// Data: ModuleData/sw_explosives.txt (re-read at the start of every battle; no rebuild needed). Log: sw_explosives.log in the module folder.
//
// Two independent parts, both keyed by item / troop ids in that file:
//  1. "explosive <ammo item id> ..." - ANY missile whose item id is listed explodes where it first hits something (ground, wall, agent,
//     shield, water excluded). It does not matter how the missile was made: shot by an agent from a bow/crossbow/launcher, thrown
//     (thermal detonator), or fired by part 2. This is the base for thermal detonators and rocket launchers: add the item to sw_items.xml
//     and one line to the text file.
//  2. "carrier <troop id> ..." - an AI troop of that type fires a rocket (the listed ammo item) from its weapon arm every few seconds,
//     at the moment it fires its normal ranged weapon, aimed with a ballistic solution at its current target. The rocket is a real
//     engine missile made with Mission.AddCustomMissile (the call the stock siege engines use), so the troop's own AI, weapon, ammo and
//     animations stay exactly as they are; no second ranged weapon competes for the same ammo slot.
//
// Damage is applied the way the stock Mission.KillAgentsOnEntity applies it: a Blow with DamageCalculated = true and an
// AttackCollisionData from AttackCollisionData.GetAttackCollisionDataForDebugPurpose, then Agent.RegisterBlow. Kill credit goes to the
// shooter (Blow owner = shooter index). Knockdown / knockback are requested through Blow.BlowFlag (the engine plays the reaction).
// Camera shake uses the engine's own Mission.OnCameraShakeTriggered event (the stock area-damage code raises it; the mission screen
// listens) - it is private, so it is invoked by reflection and silently skipped if it is not there.
// Written against the v1.5.7 assemblies; every member was compiled against them (see API_USED.txt). C# 5, no Harmony.
// 2026-12-01 speeder v2: + ExplodeLike (lets Speeder.cs set off the same blast for a destroyed speeder; nothing else changed).
// perf_v1 (AGENT-WRITTEN PROPOSAL, 2026-12-02): log lines through SwtcLog (buffered, off the game thread; a blast with debug 1
// wrote one file line per victim in the blast frame) and settings read on the first mission tick instead of the first shot.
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
    public class ExplosiveBehavior : MissionBehavior
    {
        private class ExplosiveDef
        {
            public string Id;
            public float Radius = 4f;            // m, outer edge of the blast
            public float Damage = 120f;          // at the centre
            public float MinDamage = 10f;        // at the outer edge
            public float Falloff = 1f;           // exponent: 1 linear, 2 = drops faster near the centre
            public float KnockdownRadius = 2.5f; // inside this: knocked down (and back)
            public float KnockbackRadius = 4f;   // inside this: knocked back
            public bool Friendly = true;         // also hurts the shooter's own side
            public bool Self = true;             // also hurts the shooter
            public bool LineOfSight = true;      // walls / terrain between blast and agent block it
            public bool DirectVictim = false;    // the agent the missile hit directly already took the missile's own damage
            public List<string> Particles = new List<string>();
            public List<int> Sounds = new List<int>();
            public List<string> SoundNames = new List<string>();
            public float ShakeRadius = 25f;      // m from the camera; 0 = no shake
            public bool Water = false;           // explode when the missile goes under water
        }

        private class CarrierDef
        {
            public string TroopId;
            public string AmmoId;
            public ItemObject Ammo;
            public int Rockets = 3;
            public float Cooldown = 8f;          // s between rockets of one agent
            public float FirstDelay = 3f;        // s after spawn before the first rocket
            public float Chance = 0.35f;         // chance per own shot once the cooldown is over
            public float MinRange = 12f;
            public float MaxRange = 70f;
            public float Speed = 45f;            // m/s
            public float Spread = 1.5f;          // degrees
            public float AimHeight = 0.4f;       // m above the target's feet
            public float AllyClear = 4f;         // no rocket if an ally of the shooter stands this close to the target
            public bool Player = false;          // also for the player's own agent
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
        private System.Reflection.FieldInfo _shakeField;
        private bool _shakeLooked;

        public override MissionBehaviorType BehaviorType
        {
            get { return MissionBehaviorType.Other; }
        }

        // ---------------------------------------------------------------- settings

        private static float F(string v, float d)
        {
            float r;
            return float.TryParse(v, NumberStyles.Float, CultureInfo.InvariantCulture, out r) ? r : d;
        }

        private static bool B(string v)
        {
            return v == "1" || string.Equals(v, "true", StringComparison.OrdinalIgnoreCase) || string.Equals(v, "yes", StringComparison.OrdinalIgnoreCase);
        }

        private void Log(string text)
        {
            if (!_debug || _logLines > 600 || _module == null) return;
            _logLines++;
            try { SwtcLog.Append(System.IO.Path.Combine(_module, "sw_explosives.log"), DateTime.Now.ToString("HH:mm:ss") + " " + text + "\r\n"); }   // perf_v1: buffered
            catch (Exception) { }
        }

        private int SoundId(string name)
        {
            int id = SoundEvent.GetEventIdFromString(name);
            if (id < 0) Log("WARN sound event not found: " + name);
            return id;
        }

        private void Load()
        {
            _loaded = true;
            try
            {
                string dll = System.Reflection.Assembly.GetExecutingAssembly().Location;
                _module = System.IO.Path.GetFullPath(System.IO.Path.Combine(System.IO.Path.GetDirectoryName(dll), "..", ".."));
                string path = System.IO.Path.Combine(_module, "ModuleData", "sw_explosives.txt");
                if (!System.IO.File.Exists(path)) { Log("no ModuleData/sw_explosives.txt - explosives off"); return; }
                foreach (string raw in System.IO.File.ReadAllLines(path))
                {
                    string line = raw.Trim();
                    int hash = line.IndexOf('#');
                    if (hash >= 0) line = line.Substring(0, hash).Trim();
                    if (line.Length == 0) continue;
                    string[] tok = line.Split(new char[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
                    if (tok[0] == "debug" && tok.Length > 1) { _debug = B(tok[1]); continue; }
                    if (tok.Length < 2) continue;
                    var kv = new Dictionary<string, string>();
                    for (int i = 2; i < tok.Length; i++)
                    {
                        int eq = tok[i].IndexOf('=');
                        if (eq > 0) kv[tok[i].Substring(0, eq).ToLowerInvariant()] = tok[i].Substring(eq + 1);
                    }
                    if (tok[0] == "explosive") ParseExplosive(tok[1], kv);
                    else if (tok[0] == "carrier") ParseCarrier(tok[1], kv);
                    else Log("WARN unknown line: " + line);
                }
                Log("loaded " + _explosives.Count + " explosive(s), " + _carriers.Count + " carrier(s) from " + path);
            }
            catch (Exception e) { Log("ERROR loading settings: " + e.Message); }
        }

        private void ParseExplosive(string id, Dictionary<string, string> kv)
        {
            var d = new ExplosiveDef();
            d.Id = id;
            string v;
            if (kv.TryGetValue("radius", out v)) d.Radius = F(v, d.Radius);
            if (kv.TryGetValue("damage", out v)) d.Damage = F(v, d.Damage);
            if (kv.TryGetValue("min_damage", out v)) d.MinDamage = F(v, d.MinDamage);
            if (kv.TryGetValue("falloff", out v)) d.Falloff = F(v, d.Falloff);
            if (kv.TryGetValue("knockdown_radius", out v)) d.KnockdownRadius = F(v, d.KnockdownRadius);
            if (kv.TryGetValue("knockback_radius", out v)) d.KnockbackRadius = F(v, d.KnockbackRadius);
            if (kv.TryGetValue("friendly", out v)) d.Friendly = B(v);
            if (kv.TryGetValue("self", out v)) d.Self = B(v);
            if (kv.TryGetValue("los", out v)) d.LineOfSight = B(v);
            if (kv.TryGetValue("direct_victim", out v)) d.DirectVictim = B(v);
            if (kv.TryGetValue("shake", out v)) d.ShakeRadius = F(v, d.ShakeRadius);
            if (kv.TryGetValue("water", out v)) d.Water = B(v);
            if (kv.TryGetValue("particles", out v))
                foreach (string p in v.Split(',')) if (p.Trim().Length > 0) d.Particles.Add(p.Trim());
            if (kv.TryGetValue("sound", out v))
                foreach (string s in v.Split(','))
                {
                    if (s.Trim().Length == 0) continue;
                    int sid = SoundId(s.Trim());
                    if (sid >= 0) { d.Sounds.Add(sid); d.SoundNames.Add(s.Trim()); }
                }
            if (MBObjectManager.Instance.GetObject<ItemObject>(id) == null) Log("WARN explosive item not in the game's items: " + id);
            _explosives[id] = d;
            Log("explosive " + id + " radius=" + d.Radius + " damage=" + d.Damage + ".." + d.MinDamage + " knockdown<=" + d.KnockdownRadius
                + " particles=" + string.Join(",", d.Particles.ToArray()) + " sounds=" + string.Join(",", d.SoundNames.ToArray()));
        }

        private void ParseCarrier(string troop, Dictionary<string, string> kv)
        {
            var c = new CarrierDef();
            c.TroopId = troop;
            string v;
            if (!kv.TryGetValue("ammo", out c.AmmoId)) { Log("WARN carrier " + troop + " has no ammo="); return; }
            c.Ammo = MBObjectManager.Instance.GetObject<ItemObject>(c.AmmoId);
            if (c.Ammo == null || c.Ammo.PrimaryWeapon == null) { Log("ERROR carrier " + troop + ": ammo item " + c.AmmoId + " not found or not a weapon"); return; }
            if (!_explosives.ContainsKey(c.AmmoId)) Log("WARN carrier " + troop + ": ammo " + c.AmmoId + " has no explosive line above it (rockets will not explode)");
            if (kv.TryGetValue("rockets", out v)) c.Rockets = (int)F(v, c.Rockets);
            if (kv.TryGetValue("cooldown", out v)) c.Cooldown = F(v, c.Cooldown);
            if (kv.TryGetValue("first_delay", out v)) c.FirstDelay = F(v, c.FirstDelay);
            if (kv.TryGetValue("chance", out v)) c.Chance = F(v, c.Chance);
            if (kv.TryGetValue("min_range", out v)) c.MinRange = F(v, c.MinRange);
            if (kv.TryGetValue("max_range", out v)) c.MaxRange = F(v, c.MaxRange);
            if (kv.TryGetValue("speed", out v)) c.Speed = F(v, c.Speed);
            if (kv.TryGetValue("spread", out v)) c.Spread = F(v, c.Spread);
            if (kv.TryGetValue("aim_height", out v)) c.AimHeight = F(v, c.AimHeight);
            if (kv.TryGetValue("ally_clear", out v)) c.AllyClear = F(v, c.AllyClear);
            if (kv.TryGetValue("player", out v)) c.Player = B(v);
            if (kv.TryGetValue("launch_sound", out v)) { c.LaunchSoundName = v; c.LaunchSound = SoundId(v); }
            _carriers[troop] = c;
            Log("carrier " + troop + " ammo=" + c.AmmoId + " rockets=" + c.Rockets + " cooldown=" + c.Cooldown + " range=" + c.MinRange + ".." + c.MaxRange
                + " speed=" + c.Speed + " launch_sound=" + c.LaunchSoundName);
        }

        // ---------------------------------------------------------------- mission hooks

        public override void OnAgentShootMissile(Agent shooterAgent, EquipmentIndex weaponIndex, Vec3 position, Vec3 velocity, Mat3 orientation, bool hasRigidBody, int forcedMissileIndex)
        {
            try
            {
                if (!_loaded) Load();
                if (shooterAgent == null) return;
                // 1. a listed explosive shot or thrown the normal way: the missile was added to Mission.MissilesList just before this call
                if (_explosives.Count > 0)
                {
                    var list = Mission.MissilesList;
                    if (list != null && list.Count > 0)
                    {
                        Mission.Missile m = list[list.Count - 1];
                        if (m != null && m.ShooterAgent == shooterAgent && !m.Weapon.IsEmpty && m.Weapon.Item != null)
                        {
                            ExplosiveDef d;
                            if (_explosives.TryGetValue(m.Weapon.Item.StringId, out d) && (d.Id != "sc_b2_rocket_charge" || (shooterAgent.Character != null && shooterAgent.Character.Race == TaleWorlds.Core.FaceGen.GetRaceOrDefault("b2_droid") && !shooterAgent.Equipment[weaponIndex].IsEmpty && shooterAgent.Equipment[weaponIndex].Item.StringId == "sc_b2_wrist_rocket_launcher")))
                            {
                                Track(m.Index, d, shooterAgent);
                                Log("shot " + d.Id + " by " + shooterAgent.Name + " missile " + m.Index);
                            }
                        }
                    }
                }
                // 2. carrier troops: maybe fire a rocket together with this shot
                if (_carriers.Count > 0) TryCarrierRocket(shooterAgent, position, velocity);
            }
            catch (Exception e) { Log("ERROR OnAgentShootMissile: " + e.Message); }
        }

        public override void OnMissileHit(Agent attacker, Agent victim, bool isCanceled, AttackCollisionData collisionData)
        {
            try
            {
                // Mission.MissileHitCallback is the only caller of OnMissileHit (v1.5.7), so the index is always a missile index
                if (_tracked.Count == 0) return;
                int index = collisionData.AffectorWeaponSlotOrMissileIndex;
                Tracked t;
                if (!_tracked.TryGetValue(index, out t)) return;
                _tracked.Remove(index);   // explode once, on the first collision (bounces are ignored)
                if (isCanceled) return; // Do not apply splash from a canceled native collision.
                  if (collisionData.MissileGoneOutOfBorder) { Log("missile " + index + " left the map - no blast"); return; }
                if (collisionData.MissileGoneUnderWater && !t.Def.Water) { Log("missile " + index + " went under water - no blast"); return; }
                Vec3 dir = collisionData.MissileVelocity;
                if (dir.LengthSquared > 1e-4f) dir.Normalize(); else dir = new Vec3(0f, 0f, -1f, -1f);
                if (!collisionData.IsMissile) Log("note: missile " + index + " hit reported with IsMissile=false");
                Explode(t.Def, collisionData.CollisionGlobalPosition, dir, t.Shooter ?? attacker, victim, isCanceled);
            }
            catch (Exception e) { Log("ERROR OnMissileHit: " + e.Message); }
        }

        public override void OnMissionTick(float dt)
        {
            _time += dt;
            if (!_loaded) { try { Load(); } catch (Exception) { } }   // perf_v1: read settings on the first tick, not in the frame of the first shot
            if (_tracked.Count == 0) return;
            // forget missiles that never hit anything (left the scene, removed by the engine); a missile lives a few seconds at most
            _purge.Clear();
            foreach (KeyValuePair<int, Tracked> kv in _tracked) if (_time - kv.Value.Time > 30f) _purge.Add(kv.Key);
            for (int i = 0; i < _purge.Count; i++) _tracked.Remove(_purge[i]);
        }

        private void Track(int index, ExplosiveDef d, Agent shooter)
        {
            var t = new Tracked();
            t.Def = d; t.Shooter = shooter; t.Time = _time;
            _tracked[index] = t;
        }

        // ---------------------------------------------------------------- carrier rockets

        private void TryCarrierRocket(Agent shooter, Vec3 position, Vec3 velocity)
        {
            if (!shooter.IsActive() || shooter.Character == null) return;
            CarrierDef c;
            if (!_carriers.TryGetValue(shooter.Character.StringId, out c)) return;
            if (!c.Player && shooter.IsMainAgent) return;
            CarrierState s;
            if (!_state.TryGetValue(shooter.Index, out s))
            {
                s = new CarrierState();
                s.Left = c.Rockets;
                s.Next = _time + c.FirstDelay * MBRandom.RandomFloat;
                _state[shooter.Index] = s;
            }
            if (s.Left <= 0 || _time < s.Next) return;
            if (MBRandom.RandomFloat > c.Chance) return;

            // target: the AI's own target, else the first agent along the shot
            Vec3 aim = velocity;
            if (aim.LengthSquared < 1e-4f) return;
            aim.Normalize();
            Agent target = shooter.GetTargetAgent();
            if (target == null || !target.IsActive() || !target.IsEnemyOf(shooter))
            {
                float hitDist;
                target = Mission.RayCastForClosestAgent(position + aim * 0.5f, position + aim * c.MaxRange, shooter.Index, 0.4f, out hitDist);
                if (target == null || !target.IsActive() || !target.IsEnemyOf(shooter)) return;
            }
            Vec3 tp = target.Position;
            tp.z += c.AimHeight;
            Vec3 flat = tp - position;
            flat.z = 0f;
            float range = flat.Length;
            if (range < c.MinRange || range > c.MaxRange) return;
            // do not fire into own troops: any living ally of the shooter close to the impact point cancels this rocket
            if (c.AllyClear > 0f && shooter.Team != null)
            {
                _agents.Clear();
                Mission.GetNearbyAllyAgents(tp.AsVec2, c.AllyClear, shooter.Team, _agents);
                for (int i = 0; i < _agents.Count; i++)
                    if (_agents[i] != shooter && _agents[i].IsActive() && !_agents[i].IsMount) { return; }
            }
            Vec3 dir;
            if (!Ballistic(position, tp, c, out dir)) return;
            if (c.Spread > 0f)
            {
                float a = c.Spread * (float)Math.PI / 180f;
                Vec3 side = Vec3.CrossProduct(dir, Vec3.Up);
                if (side.LengthSquared < 1e-4f) side = Vec3.Side; else side.Normalize();
                Vec3 up = Vec3.CrossProduct(side, dir);
                dir = dir + side * (a * (MBRandom.RandomFloat * 2f - 1f)) + up * (a * (MBRandom.RandomFloat * 2f - 1f));
                dir.Normalize();
            }
            Vec3 start = position + dir * 0.3f;
            Mat3 rot = Mat3.Identity;
            rot.f = dir;
            rot.u = Vec3.Up;
            rot.Orthonormalize();
            Banner banner = null;
            if (shooter.Origin != null) banner = shooter.Origin.Banner;
            var weapon = new MissionWeapon(c.Ammo, null, banner, (short)1);
            Mission.Missile m = Mission.AddCustomMissile(shooter, weapon, start, dir, rot, c.Speed, c.Speed, false, null, -1);
            if (m == null) { Log("WARN AddCustomMissile returned null"); return; }
            s.Left--;
            s.Next = _time + c.Cooldown * (0.8f + 0.4f * MBRandom.RandomFloat);
            ExplosiveDef d;
            if (_explosives.TryGetValue(c.AmmoId, out d)) Track(m.Index, d, shooter);
            if (c.LaunchSound >= 0) Mission.MakeSound(c.LaunchSound, start, false, true, shooter.Index, -1);
            Log("rocket " + c.AmmoId + " missile " + m.Index + " from " + shooter.Name + "#" + shooter.Index + " at " + target.Name + "#" + target.Index
                + " range " + range.ToString("0.0") + " m, " + s.Left + " left");
        }

        // launch direction that reaches `to` from `from` at speed c.Speed under gravity and the engine's air friction for this ammo class
        // (friction model assumed quadratic: a = g - k |v| v). Low arc. Returns false when out of reach.
        private bool Ballistic(Vec3 from, Vec3 to, CarrierDef c, out Vec3 dir)
        {
            dir = Vec3.Zero;
            Vec3 d = to - from;
            Vec2 hv = new Vec2(d.x, d.y);
            float range = hv.Length;
            if (range < 0.5f) return false;
            hv = hv * (1f / range);
            float k = 0f;
            try { k = ItemObject.GetAirFrictionConstant(c.Ammo.PrimaryWeapon.WeaponClass, c.Ammo.PrimaryWeapon.WeaponFlags); }
            catch (Exception) { k = 0f; }
            float lo = -0.6f, hi = 0.9f;   // radians, search the low arc
            float best = float.NaN;
            for (int it = 0; it < 22; it++)
            {
                float mid = 0.5f * (lo + hi);
                float h = HeightAtRange(mid, range, c.Speed, k);
                if (float.IsNaN(h)) { hi = mid; continue; }   // never reached the range: aim lower is wrong, higher too steep - shrink
                if (h < d.z) lo = mid; else hi = mid;
                best = mid;
            }
            if (float.IsNaN(best)) return false;
            float hb = HeightAtRange(best, range, c.Speed, k);
            if (float.IsNaN(hb) || Math.Abs(hb - d.z) > 1.5f) return false;
            float cs = (float)Math.Cos(best), sn = (float)Math.Sin(best);
            dir = new Vec3(hv.x * cs, hv.y * cs, sn, -1f);
            return true;
        }

        private static float HeightAtRange(float angle, float range, float speed, float k)
        {
            float vx = speed * (float)Math.Cos(angle), vz = speed * (float)Math.Sin(angle);
            float x = 0f, z = 0f, dt = 0.01f;
            for (int i = 0; i < 1500; i++)
            {
                float v = (float)Math.Sqrt(vx * vx + vz * vz);
                vx += (-k * v * vx) * dt;
                vz += (-MBGlobals.Gravity - k * v * vz) * dt;
                float nx = x + vx * dt, nz = z + vz * dt;
                if (nx >= range)
                {
                    float f = (range - x) / Math.Max(nx - x, 1e-5f);
                    return z + (nz - z) * f;
                }
                x = nx; z = nz;
                if (vx <= 0.01f) break;
            }
            return float.NaN;
        }

        // ---------------------------------------------------------------- the blast

        private void Explode(ExplosiveDef d, Vec3 pos, Vec3 incoming, Agent shooter, Agent directVictim, bool canceled)
        {
            Mission mission = Mission;
            if (mission == null) return;
            // effects
            MatrixFrame frame = MatrixFrame.Identity;
            frame.origin = pos;
            for (int i = 0; i < d.Particles.Count; i++)
            {
                try { mission.AddParticleSystemBurstByName(d.Particles[i], frame, false); }
                catch (Exception e) { Log("ERROR particle " + d.Particles[i] + ": " + e.Message); }
            }
            for (int i = 0; i < d.Sounds.Count; i++) mission.MakeSound(d.Sounds[i], pos, false, true, -1, -1);
            if (d.ShakeRadius > 0f) Shake(pos, d.ShakeRadius);

            // damage
            Vec3 eye = pos - incoming * 0.25f;   // pulled back along the flight path so the ray does not start inside the wall it hit
            eye.z += 0.3f;
            _agents.Clear();
            mission.GetNearbyAgents(pos.AsVec2, d.Radius + 1.5f, _agents);
            int hit = 0, killed = 0, blocked = 0;
            var victims = new List<Agent>(_agents);
            for (int i = 0; i < victims.Count; i++)
            {
                Agent a = victims[i];
                if (a == null || !a.IsActive()) continue;
                if (a == shooter && !d.Self) continue;
                if (!d.Friendly && shooter != null && a != shooter && !a.IsEnemyOf(shooter)) continue;
                Vec3 feet = a.Position;
                float hgt = 1.0f;
                try { hgt = Math.Max(0.5f, a.GetEyeGlobalHeight() - feet.z); } catch (Exception) { }
                Vec3 chest = feet; chest.z += hgt * 0.6f;
                Vec3 low = feet; low.z += 0.25f;
                float dist = Math.Min(pos.Distance(chest), pos.Distance(low));
                if (dist > d.Radius) continue;
                if (d.LineOfSight && Blocked(mission, eye, chest)) { blocked++; continue; }
                float t = d.Radius > 0.01f ? Math.Min(1f, dist / d.Radius) : 0f;
                float dmg = d.Damage + (d.MinDamage - d.Damage) * (float)Math.Pow(t, Math.Max(0.1f, d.Falloff));
                if (a == directVictim && !d.DirectVictim) dmg = 0f;
                BlowFlags flags = BlowFlags.None;
                if (dist <= d.KnockdownRadius) flags = BlowFlags.KnockDown | BlowFlags.KnockBack;
                else if (dist <= d.KnockbackRadius) flags = BlowFlags.KnockBack;
                if (dmg < 1f && flags == BlowFlags.None) continue;
                float before = a.Health;
                ApplyBlow(a, shooter, (int)Math.Round(dmg), flags, pos);
                hit++;
                if (!a.IsActive() || a.Health <= 0f) killed++;
                Log("  " + a.Name + "#" + a.Index + " dist " + dist.ToString("0.0") + " dmg " + (int)Math.Round(dmg) + " hp " + before.ToString("0") + "->" + a.Health.ToString("0")
                    + " " + flags + (a == directVictim ? " (direct hit)" : ""));
            }
            Log("BLAST " + d.Id + " at " + pos.x.ToString("0.0") + "," + pos.y.ToString("0.0") + "," + pos.z.ToString("0.0")
                + " by " + (shooter != null ? shooter.Name + "#" + shooter.Index : "?") + " direct=" + (directVictim != null ? directVictim.Name : "-")
                + (canceled ? " (hit canceled)" : "") + " agents hit " + hit + ", killed " + killed + ", behind cover " + blocked);
        }

        // ---------------------------------------------------------------- for other behaviours (added 2026-12-01 for speeder wrecks, Speeder.cs)

        // Sets off the SAME blast as the listed explosive `likeId` (its particles, sounds, camera shake, line-of-sight rule and falloff,
        // through Explode above) at `pos`, with the caller's radius, damage, knock radii and friendly/self rules. `tag` is the name
        // written on the BLAST line of sw_explosives.log. `noDamage` (may be null) takes no damage, like a direct_victim=0 agent.
        // Returns false with the reason when sw_explosives.txt has no such line or the mission is gone. Never throws.
        internal bool ExplodeLike(string likeId, string tag, Vec3 pos, Agent owner, Agent noDamage, float radius, float damage, float minDamage,
            float knockdownRadius, float knockbackRadius, bool friendly, bool self, out string why)
        {
            why = null;
            try
            {
                if (!_loaded) Load();
                if (Mission == null || Mission.Scene == null) { why = "no mission or scene"; return false; }
                ExplosiveDef src;
                if (likeId == null || !_explosives.TryGetValue(likeId, out src)) { why = "no 'explosive " + likeId + "' line in ModuleData/sw_explosives.txt"; return false; }
                ExplosiveDef d = new ExplosiveDef();
                d.Id = tag;
                d.Radius = radius; d.Damage = damage; d.MinDamage = minDamage; d.Falloff = src.Falloff;
                d.KnockdownRadius = knockdownRadius; d.KnockbackRadius = knockbackRadius;
                d.Friendly = friendly; d.Self = self; d.LineOfSight = src.LineOfSight; d.DirectVictim = false;
                d.Particles = src.Particles; d.Sounds = src.Sounds; d.SoundNames = src.SoundNames; d.ShakeRadius = src.ShakeRadius; d.Water = src.Water;
                Explode(d, pos, new Vec3(0f, 0f, -1f, -1f), owner, noDamage, false);
                return true;
            }
            catch (Exception e) { why = "exception: " + e.Message; Log("ERROR ExplodeLike: " + e.Message); return false; }
        }

        private static bool Blocked(Mission mission, Vec3 from, Vec3 to)
        {
            try
            {
                float total = from.Distance(to);
                if (total < 0.3f) return false;
                float coll;
                Vec3 point;
                if (mission.Scene.RayCastForClosestEntityOrTerrain(from, to, out coll, out point, 0.01f, BodyFlags.CommonCollisionExcludeFlagsForCombat))
                    return coll < total - 0.35f;
            }
            catch (Exception) { }
            return false;
        }

        private void ApplyBlow(Agent victim, Agent shooter, int damage, BlowFlags flags, Vec3 center)
        {
            // same construction as the stock Mission.KillAgentsOnEntity (v1.5.7), with our damage and direction
            Blow b = new Blow(shooter != null ? shooter.Index : -1);
            b.DamageCalculated = true;
            b.BaseMagnitude = damage;
            b.InflictedDamage = damage;
            b.DamageType = DamageTypes.Blunt;
            b.BoneIndex = 0;
            b.VictimBodyPart = BoneBodyPartType.Chest;
            b.BlowFlag = flags;
            Vec3 away = victim.Position - center;
            away.z = 0f;
            if (away.LengthSquared < 1e-4f) away = new Vec3(0f, 1f, 0f, -1f); else away.Normalize();
            b.Direction = away;
            b.SwingDirection = away;
            b.GlobalPosition = victim.Position;
            b.WeaponRecord.FillAsMeleeBlow(null, null, -1, 0);
            sbyte attackBone = -1;
            if (shooter != null && shooter.Monster != null) attackBone = shooter.Monster.MainHandItemBoneIndex;
            AttackCollisionData acd = AttackCollisionData.GetAttackCollisionDataForDebugPurpose(
                false, false, false, true, false, false, false, false, false, false, false, false,
                (CombatCollisionResult)1, -1, 0, 2, b.BoneIndex, (BoneBodyPartType)3, attackBone, (Agent.UsageDirection)2, -1,
                (CombatHitResultFlags)0, 0.5f, 1f, 0f, 0f, 0f, 0f, 0f, 0f,
                Vec3.Up, b.Direction, b.GlobalPosition, Vec3.Zero, Vec3.Zero, victim.Velocity, Vec3.Up);
            victim.RegisterBlow(b, ref acd);
        }

        private void Shake(Vec3 pos, float radius)
        {
            try
            {
                if (!_shakeLooked)
                {
                    _shakeLooked = true;
                    _shakeField = typeof(Mission).GetField("OnCameraShakeTriggered", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
                    if (_shakeField == null) Log("camera shake: event field not found - no shake");
                }
                if (_shakeField == null) return;
                var del = _shakeField.GetValue(Mission) as Delegate;
                if (del != null) del.DynamicInvoke(new object[] { pos, radius });
            }
            catch (Exception e) { _shakeField = null; Log("camera shake failed, switched off: " + e.Message); }
        }
    }
}
