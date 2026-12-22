// AGENT-WRITTEN PROPOSAL (hover_tank_sounds_v1, Claude helper, 2026-12-08). Not built on the PC, not run in the game.
// Compile-checked offline only (Mono mcs -langversion:5 against the PC's v1.5.7 DLLs, the whole live source set + this file).
//
// SWTC.Sound - HOVER TANK ENGINE SOUNDS: the repulsor engine loop, turret traverse and start/stop sounds of every hover tank
// (walker blocks with "<id>.hover = 1" in ModuleData/sw_walker_rig.txt: tx130, aat). A fourth part of `partial class WalkerRigBehavior`
// (WalkerRig.cs, AtstWalk.cs, HoverTank.cs): NO new mission behaviour and NO new mount sound class (a new mount sound class crashes the
// engine natively). Sounds are played from code exactly as the speeder hum (Speeder.cs): SoundEvent.CreateEvent + Play, SetPosition /
// SetVelocity every frame, Stop. HoverTank.cs gets 3 marked one-line hooks (load, tick, release); nothing else changes.
//
// Speed: v1.5.7 SoundEvent has no pitch or volume call (only SetParameter of an FMOD parameter, SetEventMinMaxDistance, position, velocity),
// so pitch and loudness follow the speed through speed BANDS as the speeder does: one module sound per band (idle, slow, cruise, full),
// each file rendered at its own pitch and level; band change with hysteresis and a minimum band time, the new band starts before the old
// one stops (engine_overlap). The module sounds use the speeder's category (mission_ambient_3d_medium), which keeps a file looping; a loop
// that still ends is started again (counted as a restart).
//
// Keys (sw_walker_rig.txt; global, then per tank "<id>.<key>"; re-read at every battle start, no rebuild):
//   hover_engine = 1                 global off switch (0 = no tank engine / turret / start / stop sound at all)
//   hover_engine_max = 8             at most this many engine loops at once: the living tanks nearest to the camera
//   hover_engine_log = 60            ENGINE log lines per battle (start / stop / band warnings); the 30 s summary is extra
//   <id>.engine = 1                  this tank type's engine loop on/off
//   <id>.engine_events               module sounds idle .. full (comma list)          <id>.engine_band_speeds   m/s borders (one fewer)
//   <id>.engine_hysteresis (m/s)     <id>.engine_min_band_seconds     <id>.engine_overlap (s)     <id>.engine_height (m above the mount)
//   <id>.engine_min_distance / <id>.engine_max_distance   m; both > 0 = SoundEvent.SetEventMinMaxDistance on every loop (0 = the sound
//                                    category's own fall-off; the first loop logs the engine's own value either way)
//   <id>.engine_cull_distance        m; farther from the camera = no loop (0 = no limit)
//   <id>.engine_riderless_stop_after s a tank without a driver that stands still goes silent (stop sound)
//   <id>.engine_fmod_pitch_param / <id>.engine_fmod_volume_param + <id>.engine_pitch_min/_max, <id>.engine_volume_idle/_full,
//                                    <id>.engine_param_full_speed: OPTIONAL FMOD parameters (as sw_speeder.txt fmod_*; untested, empty = off)
//   <id>.start_event / <id>.stop_event / <id>.startstop_max_distance (m) / <id>.stop_on_death (0 = the destroyed sound covers it)
//   <id>.turret_event / <id>.turret_min_rate (deg/s the turret must turn) / <id>.turret_max_distance (m from the camera)
// Log (sw_walker_rig.log): "ENGINE '<id>'" at load, "ENGINE start", "ENGINE stop", "engine summary" every 30 s while a tank lives.
// C# 5 (build.bat csc): no $"", no ?., no out var, no nameof; (object)x != null for engine objects; fail-soft per tank (3 errors -> off).
using System;
using System.Collections.Generic;
using System.Globalization;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace SWTC.Sound
{
    internal sealed partial class WalkerDef
    {
        public bool EngOn, EngLoaded;
        public string[] EngNames = new string[0]; public int[] EngIds = new int[0]; public float[] EngSpeeds = new float[0];
        public float EngHyst = 0.4f, EngMinBand = 0.75f, EngOverlap = 0.15f, EngHeight = 1.0f, EngMinDist, EngMaxDist, EngCull = 150f, EngRiderless = 8f;
        public string EngPitchParam = "", EngVolParam = ""; public float EngPitchMin = 0.9f, EngPitchMax = 1.1f, EngVolIdle = 0.7f, EngVolFull = 1f, EngParamFull = 7.5f;
        public int StartId = -1, StopId = -1, TurretId = -1; public string StartName = "-", StopName = "-", TurretName = "-";
        public float StartStopDist = 60f, TurretMinRate = 0.26f, TurretDist = 35f; public bool StopOnDeath;
    }

#if !WR_TABLE_ONLY
    public partial class WalkerRigBehavior
    {
        private partial class Rig
        {
            public SoundEvent ESnd, EOld, TSnd; public float EOldT, EBandAge, ERiderless, EPrevYaw; public int EBand = -1, EErr; public bool ENear, EHeld, EStarted, EHasYaw, EDropped;
        }

        private bool _engOn = true, _engRead; private int _engMax = 8, _engLog = 60;
        private float _engCapT, _engSumNext = 30f, _engStartBudget = 2f, _engBudgetT;
        private int _eStarts, _eStops, _eSwitches, _eHeld, _eRestarts, _eStartSnd, _eStopSnd, _eTurret, _eErrors, _eDistLogged;

        private void ELog(string t) { if (_engLog <= 0) return; _engLog--; _f.Log(t); }
        private static int EvId(string name)
        {
            if (string.IsNullOrEmpty(name) || name.Trim() == "-") return -1;
            try { return SoundEvent.GetEventIdFromString(name.Trim()); } catch (Exception) { return -1; }
        }
        private static float[] EFloats(string s, float[] def)
        {
            if (string.IsNullOrEmpty(s)) return def;
            List<float> l = new List<float>(); float f;
            foreach (string t in s.Split(new char[] { ',', ' ' }, StringSplitOptions.RemoveEmptyEntries))
                if (float.TryParse(t, NumberStyles.Float, CultureInfo.InvariantCulture, out f)) l.Add(f); else return def;
            return l.ToArray();
        }

        // ------------------------------------------------------------------ hook at the end of HoverLoad (hover = 1 blocks only)
        private void EngineLoad(Settings s, string k, WalkerDef d)
        {
            if (!_engRead)
            {
                _engRead = true;
                _engOn = s.B("hover_engine", true);
                _engMax = (int)WkMath.Clamp(s.F("hover_engine_max", 8f), 0f, 32f);
                _engLog = (int)WkMath.Clamp(s.F("hover_engine_log", 60f), 0f, 1000f);
                _f.Log("hover_tank_sounds_v1: " + (_engOn ? "engine sounds ON, at most " + _engMax + " loops (nearest to the camera)" : "hover_engine = 0: no tank engine, turret or start/stop sound"));
            }
            d.EngLoaded = true;
            d.EngOn = _engOn && s.B(k + "engine", true);
            string def = "swtc/tank/" + d.Id + "_engine_0, swtc/tank/" + d.Id + "_engine_1, swtc/tank/" + d.Id + "_engine_2, swtc/tank/" + d.Id + "_engine_3";
            List<string> names = new List<string>();
            foreach (string t in s.Str(k + "engine_events", def).Split(',')) if (t.Trim().Length > 0) names.Add(t.Trim());
            d.EngNames = names.ToArray();
            d.EngIds = new int[d.EngNames.Length];
            List<string> missing = new List<string>();
            for (int i = 0; i < d.EngNames.Length; i++) { d.EngIds[i] = EvId(d.EngNames[i]); if (d.EngIds[i] < 0) missing.Add(d.EngNames[i]); }
            d.EngSpeeds = EFloats(s.Str(k + "engine_band_speeds", "0.5, 3, 5.5"), new float[] { 0.5f, 3f, 5.5f });
            d.EngHyst = WkMath.Clamp(s.F(k + "engine_hysteresis", d.EngHyst), 0f, 5f);
            d.EngMinBand = WkMath.Clamp(s.F(k + "engine_min_band_seconds", d.EngMinBand), 0f, 10f);
            d.EngOverlap = WkMath.Clamp(s.F(k + "engine_overlap", d.EngOverlap), 0f, 1f);
            d.EngHeight = s.F(k + "engine_height", d.EngHeight);
            d.EngMinDist = Math.Max(0f, s.F(k + "engine_min_distance", 0f)); d.EngMaxDist = Math.Max(0f, s.F(k + "engine_max_distance", 0f));
            d.EngCull = Math.Max(0f, s.F(k + "engine_cull_distance", d.EngCull));
            d.EngRiderless = s.F(k + "engine_riderless_stop_after", d.EngRiderless);
            d.EngPitchParam = s.Str(k + "engine_fmod_pitch_param", ""); d.EngVolParam = s.Str(k + "engine_fmod_volume_param", "");
            d.EngPitchMin = s.F(k + "engine_pitch_min", d.EngPitchMin); d.EngPitchMax = s.F(k + "engine_pitch_max", d.EngPitchMax);
            d.EngVolIdle = s.F(k + "engine_volume_idle", d.EngVolIdle); d.EngVolFull = s.F(k + "engine_volume_full", d.EngVolFull);
            d.EngParamFull = Math.Max(0.1f, s.F(k + "engine_param_full_speed", d.MaxSpeed > 0f ? d.MaxSpeed : d.EngParamFull));
            d.StartName = s.Str(k + "start_event", "swtc/tank/start"); d.StopName = s.Str(k + "stop_event", "swtc/tank/stop"); d.TurretName = s.Str(k + "turret_event", "swtc/tank/turret");
            d.StartId = EvId(d.StartName); d.StopId = EvId(d.StopName); d.TurretId = EvId(d.TurretName);
            d.StartStopDist = Math.Max(0f, s.F(k + "startstop_max_distance", d.StartStopDist)); d.StopOnDeath = s.B(k + "stop_on_death", false);
            d.TurretMinRate = Math.Max(0f, s.F(k + "turret_min_rate", 15f)) * (float)Math.PI / 180f; d.TurretDist = Math.Max(0f, s.F(k + "turret_max_distance", d.TurretDist));
            string warn = "";
            if (d.EngOn && d.EngNames.Length == 0) { d.EngOn = false; warn += " | WARN engine_events empty: engine loop off"; }
            if (d.EngOn && d.EngSpeeds.Length != d.EngNames.Length - 1) { d.EngOn = false; warn += " | WARN engine_band_speeds needs " + (d.EngNames.Length - 1) + " values, got " + d.EngSpeeds.Length + ": engine loop off"; }
            if (missing.Count > 0)
            {
                warn += " | WARN module sound(s) not found (module_sounds.xml / ModuleSounds file missing): " + string.Join(", ", missing.ToArray()) + (missing.Count == d.EngNames.Length ? " -> engine loop off" : " -> those bands are silent");
                if (missing.Count == d.EngNames.Length) d.EngOn = false;
            }
            _f.Log("ENGINE '" + d.Id + "': loop " + (d.EngOn ? "on, " + d.EngNames.Length + " bands [" + string.Join(", ", d.EngNames) + "] ids [" + JoinIds(d.EngIds) + "] borders " + JoinF(d.EngSpeeds) + " m/s, min band " + F2(d.EngMinBand) + " s" : "OFF")
                + " | distance " + (d.EngMinDist > 0f && d.EngMaxDist > 0f ? F1(d.EngMinDist) + ".." + F1(d.EngMaxDist) + " m" : "category default") + ", cull " + (d.EngCull > 0f ? F1(d.EngCull) + " m" : "none")
                + " | start " + d.StartName + " (" + d.StartId + "), stop " + d.StopName + " (" + d.StopId + ")" + (d.StopOnDeath ? " also on death" : "") + " within " + F1(d.StartStopDist) + " m"
                + " | turret " + d.TurretName + " (" + d.TurretId + ") over " + F1(d.TurretMinRate * 180f / (float)Math.PI) + " deg/s within " + F1(d.TurretDist) + " m"
                + " | fmod params " + (d.EngPitchParam.Length + d.EngVolParam.Length > 0 ? "'" + d.EngPitchParam + "' '" + d.EngVolParam + "'" : "none") + warn);
        }

        private static string JoinIds(int[] a) { string[] t = new string[a.Length]; for (int i = 0; i < a.Length; i++) t[i] = a[i].ToString(CultureInfo.InvariantCulture); return string.Join(", ", t); }
        private static string JoinF(float[] a) { string[] t = new string[a.Length]; for (int i = 0; i < a.Length; i++) t[i] = F1(a[i]); return string.Join(", ", t); }

        // ------------------------------------------------------------------ hook in HoverTick (every frame per hover tank, alive or wreck)
        private void EngineTick(Rig r, float dt, bool alive)
        {
            WalkerDef d = r.D;
            if (!d.EngLoaded || r.EDropped) return;
            try
            {
                if (_engCapT <= _time) { _engCapT = _time + 0.5f; EngineCap(); }
                if (_engBudgetT != _time) { _engStartBudget = Math.Min(2f, _engStartBudget + (_time - _engBudgetT) * 2f); _engBudgetT = _time; }   // about 2 start sounds per second over all tanks
                if (!alive)
                {
                    if (r.ESnd != null || r.EOld != null) EngineStop(r, r.State == St.Dead ? "destroyed" : "inactive", d.StopOnDeath && r.State == St.Dead);
                    TurretStop(r);
                    return;
                }
                Agent m = r.Mount;
                Vec3 pos = m.Position + new Vec3(0f, 0f, d.EngHeight, -1f);
                float speed = r.Speed;
                if (m.RiderAgent == null && speed < 0.5f) r.ERiderless += dt; else r.ERiderless = 0f;
                bool riderless = d.EngRiderless > 0f && r.ERiderless >= d.EngRiderless;
                bool want = d.EngOn && r.ENear && !riderless;
                if (!want)
                {
                    if (r.ESnd != null || r.EOld != null) EngineStop(r, riderless ? "no driver, standing still " + F1(r.ERiderless) + " s" : "not among the nearest " + _engMax + " to the camera / out of range", riderless);
                    if (riderless) r.EStarted = false;   // a new driver -> start sound again
                }
                else EngineLoop(r, d, pos, speed, m.Velocity, dt);
                TurretTick(r, d, dt);
            }
            catch (Exception e)
            {
                _eErrors++; r.EErr++;
                if (_engLog > 0) ELog("ENGINE WARN '" + d.Id + "' agent " + SafeIdx(r.Mount) + ": " + e.GetType().Name + " " + e.Message + (r.EErr >= 3 ? " - 3 errors: engine sound off for this tank" : ""));
                if (r.EErr >= 3) { r.EDropped = true; try { EngineStop(r, "errors", false); TurretStop(r); } catch (Exception) { } }
            }
            if (_time >= _engSumNext)
            {
                _engSumNext = _time + 30f;
                int now = 0; for (int i = 0; i < _rigs.Count; i++) if (_rigs[i].ESnd != null) now++;
                _f.Log("engine summary: loops playing now " + now + " (max " + _engMax + "), started " + _eStarts + ", stopped " + _eStops + ", band switches " + _eSwitches + " (held " + _eHeld + "), restarts " + _eRestarts
                    + ", start sounds " + _eStartSnd + ", stop sounds " + _eStopSnd + ", turret traverse sounds " + _eTurret + ", errors " + _eErrors);
            }
        }

        private void EngineLoop(Rig r, WalkerDef d, Vec3 pos, float speed, Vec3 vel, float dt)
        {
            r.EBandAge += dt;
            int b = r.EBand < 0 ? 0 : r.EBand;
            if (r.EBand < 0) while (b < d.EngSpeeds.Length && speed > d.EngSpeeds[b]) b++;
            while (b < d.EngSpeeds.Length && speed > d.EngSpeeds[b] + d.EngHyst) b++;
            while (b > 0 && speed < d.EngSpeeds[b - 1] - d.EngHyst) b--;
            if (b != r.EBand && r.ESnd != null && r.EBand >= 0 && r.EBandAge < d.EngMinBand) { if (!r.EHeld) { r.EHeld = true; _eHeld++; } b = r.EBand; }
            else if (b == r.EBand) r.EHeld = false;
            if (b != r.EBand || r.ESnd == null)
            {
                bool first = r.ESnd == null;
                if (r.ESnd != null) { if (r.EOld != null) r.EOld.Stop(); r.EOld = r.ESnd; r.EOldT = d.EngOverlap; _eSwitches++; }
                r.EBand = b; r.EBandAge = 0f; r.EHeld = false;
                r.ESnd = EStart(d, d.EngIds[b], pos);
                if (first && r.ESnd != null)
                {
                    _eStarts++;
                    float cd = CamDist(pos);
                    ELog("ENGINE start '" + d.Id + "' agent " + r.Mount.Index + (IsPlayers(r) ? " (player)" : " (AI)") + ": band " + b + " " + d.EngNames[b] + " (id " + d.EngIds[b] + "), speed " + F2(speed) + " m/s, " + F1(cd) + " m from the camera");
                    if (!r.EStarted)
                    {
                        r.EStarted = true;
                        if (d.StartId >= 0 && cd <= d.StartStopDist && _engStartBudget >= 1f) { _engStartBudget -= 1f; OneShot(d.StartId, pos); _eStartSnd++; }
                    }
                }
                else if (first && r.ESnd == null && d.EngIds[b] < 0) r.EBand = -1;
            }
            else if (!r.ESnd.IsPlaying())
            {
                r.ESnd.Stop(); r.ESnd = EStart(d, d.EngIds[b], pos); _eRestarts++;   // the module sound ended: start it again
            }
            if (r.EOld != null) { r.EOldT -= dt; if (r.EOldT <= 0f) { r.EOld.Stop(); r.EOld = null; } else r.EOld.SetPosition(pos); }
            if (r.ESnd != null)
            {
                r.ESnd.SetPosition(pos); r.ESnd.SetVelocity(vel);
                if (d.EngPitchParam.Length > 0 || d.EngVolParam.Length > 0)
                {
                    float t = Math.Min(1f, speed / d.EngParamFull);
                    if (d.EngPitchParam.Length > 0) r.ESnd.SetParameter(d.EngPitchParam, d.EngPitchMin + (d.EngPitchMax - d.EngPitchMin) * t);
                    if (d.EngVolParam.Length > 0) r.ESnd.SetParameter(d.EngVolParam, d.EngVolIdle + (d.EngVolFull - d.EngVolIdle) * t);
                }
            }
        }

        private SoundEvent EStart(WalkerDef d, int id, Vec3 pos)
        {
            if (id < 0) return null;
            SoundEvent e = SoundEvent.CreateEvent(id, Mission.Scene);
            if ((object)e == null) return null;
            if (_eDistLogged < 1) { _eDistLogged++; try { Vec3 mm = e.GetEventMinMaxDistance(); _f.Log("ENGINE sound min/max distance of the category (engine's own, before any change): " + F1(mm.x) + " / " + F1(mm.y) + " / " + F1(mm.z)); } catch (Exception) { } }
            if (d.EngMinDist > 0f && d.EngMaxDist > d.EngMinDist) e.SetEventMinMaxDistance(new Vec3(d.EngMinDist, d.EngMaxDist, 0f, -1f));
            e.SetPosition(pos);
            e.Play();
            return e;
        }

        private void OneShot(int id, Vec3 pos)
        {
            try { Mission.MakeSound(id, pos, false, true, -1, -1); } catch (Exception) { }
        }

        private void EngineStop(Rig r, string why, bool stopSound)
        {
            bool had = r.ESnd != null || r.EOld != null;
            Vec3 at = Vec3.Zero; bool hasAt = false;
            try { if (r.Mount != null) { at = (r.State == St.Alive ? r.Mount.Position : r.LastPos) + new Vec3(0f, 0f, r.D.EngHeight, -1f); hasAt = true; } } catch (Exception) { }
            if (r.ESnd != null) { try { r.ESnd.Stop(); } catch (Exception) { } r.ESnd = null; }
            if (r.EOld != null) { try { r.EOld.Stop(); } catch (Exception) { } r.EOld = null; }
            r.EBand = -1; r.EHeld = false;
            if (!had) return;
            _eStops++;
            bool snd = stopSound && r.D.StopId >= 0 && hasAt && CamDist(at) <= r.D.StartStopDist;
            if (snd) { OneShot(r.D.StopId, at); _eStopSnd++; }
            ELog("ENGINE stop '" + r.D.Id + "' agent " + SafeIdx(r.Mount) + ": " + why + (snd ? " (stop sound)" : ""));
        }

        // turret traverse: a quiet servo loop while the turret turns faster than turret_min_rate, only near the camera
        private void TurretTick(Rig r, WalkerDef d, float dt)
        {
            float rate = 0f;
            if (r.EHasYaw) rate = Math.Abs(WkMath.Wrap(r.AimYaw - r.EPrevYaw)) / Math.Max(1e-4f, dt);
            r.EPrevYaw = r.AimYaw; r.EHasYaw = true;
            if (!r.HasFrame) { TurretStop(r); return; }
            Vec3 at = r.RootFrame.origin + new Vec3(0f, 0f, 1.6f, -1f);
            bool want = d.TurretId >= 0 && r.ENear && rate > d.TurretMinRate && CamDist(at) <= d.TurretDist;
            if (want)
            {
                if (r.TSnd == null)
                {
                    r.TSnd = SoundEvent.CreateEvent(d.TurretId, Mission.Scene);
                    if ((object)r.TSnd == null) { r.TSnd = null; return; }
                    r.TSnd.SetPosition(at); r.TSnd.Play(); _eTurret++;
                }
                else if (!r.TSnd.IsPlaying()) { r.TSnd.Stop(); r.TSnd = SoundEvent.CreateEvent(d.TurretId, Mission.Scene); if ((object)r.TSnd != null) { r.TSnd.SetPosition(at); r.TSnd.Play(); } else r.TSnd = null; }
                if (r.TSnd != null) r.TSnd.SetPosition(at);
            }
            else TurretStop(r);
        }

        private void TurretStop(Rig r)
        {
            if (r.TSnd == null) return;
            try { r.TSnd.Stop(); } catch (Exception) { }
            r.TSnd = null;
        }

        // the living hover tanks nearest to the camera may play a loop (hover_engine_max), and only inside engine_cull_distance
        private void EngineCap()
        {
            List<KeyValuePair<float, Rig>> l = new List<KeyValuePair<float, Rig>>();
            for (int i = 0; i < _rigs.Count; i++)
            {
                Rig r = _rigs[i];
                if (!r.D.Hover || !r.D.EngLoaded) continue;
                bool alive = false; try { alive = r.State == St.Alive && r.Mount.IsActive(); } catch (Exception) { }
                if (!alive || !r.D.EngOn) { r.ENear = false; continue; }
                float cd = CamDist(r.Mount.Position);
                if (r.D.EngCull > 0f && cd > r.D.EngCull) { r.ENear = false; continue; }
                l.Add(new KeyValuePair<float, Rig>(cd, r));
            }
            l.Sort(delegate(KeyValuePair<float, Rig> x, KeyValuePair<float, Rig> y) { return x.Key.CompareTo(y.Key); });
            for (int i = 0; i < l.Count; i++) l[i].Value.ENear = i < _engMax;
        }

        private float CamDist(Vec3 p)
        {
            try { return Mission.Scene.LastFinalRenderCameraPosition.Distance(p); }
            catch (Exception) { try { if (Mission.MainAgent != null) return Mission.MainAgent.Position.Distance(p); } catch (Exception) { } }
            return 0f;
        }

        private static string SafeIdx(Agent a) { try { return a != null ? a.Index.ToString(CultureInfo.InvariantCulture) : "?"; } catch (Exception) { return "?"; } }

        // ------------------------------------------------------------------ hook at the top of HoverRelease (death removal, mission end, fail-soft)
        private void EngineRelease(Rig r)
        {
            try { EngineStop(r, r.State == St.Gone ? "removed (left the battle / despawned)" : "rig hidden (mission end or walker rig off)", false); } catch (Exception) { }
            try { TurretStop(r); } catch (Exception) { }
        }
    }
#endif
}
