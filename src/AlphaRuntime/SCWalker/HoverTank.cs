// AGENT-WRITTEN PROPOSAL (hover_tank_tx130_v1, Claude helper, 2026-12-07). Not built on the PC, not run in the game.
// Compile-checked offline only (Mono mcs -langversion:5 against the PC's v1.5.7 DLLs, the whole live source set; package check folder).
//
// SWTC.Sound - HOVER TANKS (TX-130 first, the AAT later as a second settings block + its own models: no new code) on top of the walker rig.
// The engine keeps an invisible horse-sized mount (movement, pathing, AI, hit capsule, death); WalkerRig.cs draws the tank from static part
// meshes and a still table (sw_walker_<id>_anim.txt, tools/hover_bake.py). This file is a third part of `partial class WalkerRigBehavior`
// (with WalkerRig.cs and AtstWalk.cs). WalkerRig.cs gets 6 marked one-line hooks, AtrtGun.cs 3 marked edits, AtstGun.cs 4 (install.py).
// Every key is a per-walker key "<id>.<key>" of ModuleData/sw_walker_rig.txt, re-read at the start of every battle (no rebuild).
// A walker block WITHOUT "<id>.hover = 1" (AT-RT, AT-ST) is not touched by anything here.
//
//  HOVER     <id>.hover_height (m the drawn tank floats above the ground), <id>.bob_height / <id>.bob_period (slow up-down drift),
//            <id>.bank_per_turn (rad of roll per (rad/s of turn x m/s of speed), into the turn) up to <id>.bank_max, <id>.pitch_per_accel
//            (nose up when speeding up, down when braking) up to <id>.pitch_max. Death: the lift stays on the root, the parts drop by the
//            existing death_drop (= hover_height) - the wreck settles on the ground.
//  TURRET    <id>.turret_360 = 1: the aim_yaw group (turret + gun) turns all the way round and always the SHORT way (a wrap-aware turn,
//            max <id>.turret_rate deg/s); aim_yaw_max is not used for the drawing then. GUN elevation = the aim_pitch group:
//            <id>.gun_up / <id>.gun_down (deg), <id>.gun_rate (deg/s).
//  SIDE GUNS the parts of group <id>.side_group (default "side") turn about their own pivots after the side aim, inside <id>.side_arc
//            (deg either side of the hull's nose), <id>.side_up / <id>.side_down, <id>.side_rate. Side aim = the driver's own look
//            (player), else the turret's aim.
//  CREW      <id>.crew_mode = 1 | 2a. 1 = one crew member (the driver, hidden inside): the turret follows his aim, his trigger fires the
//            main gun (AtrtGun.cs as for the AT-ST). 2a = a DRAWN gunner in the turret hatch (a copy of the driver's own outfit - the
//            mod's own troop armour - no weapons, seated "hands on the controls" pose), the turret picks and tracks its own targets
//            (AtrtGun.cs AI turret, also while the PLAYER drives: HoverHooks.AutoTurret), and the driver's trigger fires the two side
//            guns (HoverHooks.SideGuns: bolts leave side_muzzle_l / side_muzzle_r alternately, inside the side arc). 2a misbehaves ->
//            crew_mode = 1 in the file, next battle: no rebuild. Sub-switches: <id>.gunner_drawn, <id>.turret_auto, <id>.side_guns_fire.
//            NO passengers or riders on the deck: nothing here seats anyone; the engine mount carries exactly one rider (the driver).
//  AI        <id>.ai = standoff | stock. standoff: an AI-driven tank keeps its distance: an enemy (not a mount) closer than
//            <id>.standoff_min m -> it backs away to <id>.standoff_back m (Agent.SetScriptedPosition, the BridgeCine / ForcePowers call);
//            nearest enemy between min and <id>.standoff_max -> it holds still and shells; none within max -> the formation AI drives
//            (scripted movement released). Re-thought every <id>.standoff_think s. <id>.standoff_player_side = 0 leaves AI tanks on the
//            player's side alone (they follow your orders). A retreating rider is always released.
// Log (sw_walker_rig.log): "hover_tank_v1 walker" at load, "HOVER built", "TURRET short way", "GUNNER copy", "SIDE GUN", "STANDOFF",
//            "hover stat" every 10 s per tank, "hover summary" every 30 s. Mod logs stop at 3,000 lines per session (Feature.Log).
// Hull: WalkerHullBehavior (AtstGun.cs, sw_walker_hull.txt) gets a LYING capsule (<id>.lying = 1, y_back / y_front / z, x_offsets):
//            the second half of that class is at the end of this file.
// C# 5 (build.bat csc), no ValueTuple, (object)x != null for engine objects, fail-soft through the rig's own Fail().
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
        public bool Hover, Turret360 = true, Crew2a, Gunner, AutoTurret, SideFire, Standoff, StandPlayerSide = true;
        public float HoverH = 0.6f, BobAmp = 0.04f, BobPeriod = 2.6f, BankK = 0.04f, BankMax = 0.12f, PitchK = 0.015f, PitchMax = 0.05f;
        public float TurretRate = 1.05f, GunUp = 0.436f, GunDown = 0.175f, GunRate = 0.7f;
        public int[] Side = new int[0]; public float SideArc = 0.262f, SideUp = 0.175f, SideDown = 0.175f, SideRate = 1.05f;
        public string GunnerAction = "act_sw_atrt_gun_ready_continue", GunnerPoint = "hatch"; public Vec3 GunnerOffset = Vec3.Zero; public float GunnerPelvisZ = 1.57f;
        public float StandMin = 40f, StandMax = 90f, StandBack = 60f, StandThink = 1f, StandStep = 25f;
    }

    // static entry points for AtrtGun.cs (exist in every build variant; "no" / unchanged without a hover tank)
    internal static class HoverHooks
    {
        public delegate bool MountFn(Agent mount);
        public delegate bool SideFn(Agent mount, int shot, ref Vec3 pos, ref Vec3 nose);
        public delegate bool ArcFn(Agent mount, ref float yaw, ref float up, ref float down);
        public static MountFn Auto; public static SideFn Side; public static ArcFn Arc;
        // true = this mount's turret fires on its own even for the player (crew mode 2a)
        public static bool AutoTurret(Agent mount)
        {
            try { MountFn f = Auto; if (f != null && mount != null) return f(mount); } catch (Exception) { }
            return false;
        }
        // true = a player shot of this mount leaves a side gun (pos / nose replaced)
        public static bool SideGuns(Agent mount, int shot, ref Vec3 pos, ref Vec3 nose)
        {
            try { SideFn f = Side; if (f != null && mount != null) return f(mount, shot, ref pos, ref nose); } catch (Exception) { }
            return false;
        }
        // the side guns' arc in degrees (unchanged when false)
        public static bool SideArc(Agent mount, ref float yaw, ref float up, ref float down)
        {
            try { ArcFn f = Arc; if (f != null && mount != null) return f(mount, ref yaw, ref up, ref down); } catch (Exception) { }
            return false;
        }
    }

#if !WR_TABLE_ONLY
    public partial class WalkerRigBehavior
    {
        private partial class Rig
        {
            public float BobT, BobPh, Bank, HPitch, SideYaw, SidePitch, HvWinT, HvWinDist, HvLiftZ, StandT;
            public object GCopy, GVis; public Agent GOf; public Vec3 GPelvis; public bool GCal, HvLogged; public float GCalT;
            public bool Scripted; public Agent StandRider; public int StandState = -1, TurnLogs, HvTurns, HvSide; public float HvYawMin, HvYawMax;
        }

        private int _hvLog = 300, _sHvBuilt, _sGunners, _sGunnerFail, _sSide, _sAuto, _sStandBack, _sStandHold, _sStandFree, _sStandFail;
        private float _hvSummaryT = 30f;
        private bool _standBroken;
        private readonly MBList<Agent> _hvNear = new MBList<Agent>();

        private void HvLog(string t) { if (_hvLog <= 0) return; _hvLog--; _f.Log(t); }
        private static float Rad(Settings s, string key, float defDeg) { return s.F(key, defDeg) * (float)Math.PI / 180f; }
        private static string Dg(float rad) { return (rad * 180f / (float)Math.PI).ToString("0.0", CultureInfo.InvariantCulture); }

        // ------------------------------------------------------------------ hook in Load(), after GaitLoad
        private void HoverLoad(Settings s, string k, WalkerDef d)
        {
            HoverHooks.Auto = AutoOf; HoverHooks.Side = SideOf; HoverHooks.Arc = ArcOf;
            d.Hover = s.B(k + "hover", false);
            if (!d.Hover) return;
            d.HoverH = Math.Max(0f, s.F(k + "hover_height", d.HoverH));
            d.BobAmp = Math.Max(0f, s.F(k + "bob_height", d.BobAmp)); d.BobPeriod = Math.Max(0.3f, s.F(k + "bob_period", d.BobPeriod));
            d.BankK = s.F(k + "bank_per_turn", d.BankK); d.BankMax = Math.Max(0f, s.F(k + "bank_max", d.BankMax));
            d.PitchK = s.F(k + "pitch_per_accel", d.PitchK); d.PitchMax = Math.Max(0f, s.F(k + "pitch_max", d.PitchMax));
            d.Turret360 = s.B(k + "turret_360", true);
            d.TurretRate = Math.Max(0.05f, Rad(s, k + "turret_rate", 60f));
            d.GunUp = Rad(s, k + "gun_up", 25f); d.GunDown = Rad(s, k + "gun_down", 10f); d.GunRate = Math.Max(0.05f, Rad(s, k + "gun_rate", 40f));
            d.Side = d.Anim.Group(s.Str(k + "side_group", "side"));
            d.SideArc = Rad(s, k + "side_arc", 15f); d.SideUp = Rad(s, k + "side_up", 10f); d.SideDown = Rad(s, k + "side_down", 10f);
            d.SideRate = Math.Max(0.05f, Rad(s, k + "side_rate", 60f));
            string mode = s.Str(k + "crew_mode", "1").Trim().ToLowerInvariant();
            d.Crew2a = mode == "2a" || mode == "2";
            d.Gunner = d.Crew2a && s.B(k + "gunner_drawn", true);
            d.AutoTurret = d.Crew2a && s.B(k + "turret_auto", true);
            d.SideFire = d.Crew2a && s.B(k + "side_guns_fire", true);
            d.GunnerAction = s.Str(k + "gunner_action", d.GunnerAction); d.GunnerPoint = s.Str(k + "gunner_point", d.GunnerPoint);
            d.GunnerOffset = V3(s.Str(k + "gunner_offset", null), d.GunnerOffset); d.GunnerPelvisZ = s.F(k + "gunner_pelvis_z", d.GunnerPelvisZ);
            d.Standoff = s.Str(k + "ai", "stock").Trim().ToLowerInvariant() == "standoff";
            d.StandMin = s.F(k + "standoff_min", d.StandMin); d.StandMax = Math.Max(d.StandMin + 5f, s.F(k + "standoff_max", d.StandMax));
            d.StandBack = WkMath.Clamp(s.F(k + "standoff_back", d.StandBack), d.StandMin, d.StandMax); d.StandThink = Math.Max(0.25f, s.F(k + "standoff_think", d.StandThink));
            d.StandStep = Math.Max(5f, s.F(k + "standoff_step", d.StandStep)); d.StandPlayerSide = s.B(k + "standoff_player_side", true);
            // >>> hover_tank_sounds_v1 load
            EngineLoad(s, k, d);   // engine loop, turret traverse, start/stop sound keys of this tank (HoverEngine.cs)
            // <<< hover_tank_sounds_v1 load
            string warn = "";
            if (!d.Anim.Clips.ContainsKey("walk")) warn += " | WARN no walk clip";
            if (d.Anim.Group("aim_yaw").Length == 0) warn += " | WARN no aim_yaw group (turret does not turn)";
            if (d.Anim.Group("aim_pitch").Length == 0) warn += " | WARN no aim_pitch group (gun does not elevate)";
            if (d.Side.Length == 0) warn += " | no side-gun group";
            if (!d.Anim.Points.ContainsKey("muzzle")) warn += " | WARN no muzzle point";
            if (d.SideFire && (!d.Anim.Points.ContainsKey("side_muzzle_l") || !d.Anim.Points.ContainsKey("side_muzzle_r"))) { d.SideFire = false; warn += " | WARN side_muzzle_l / _r missing: side guns do not fire"; }
            if (d.Gunner && !d.Anim.Points.ContainsKey(d.GunnerPoint)) warn += " | WARN gunner point '" + d.GunnerPoint + "' not in the table (gunner on the hull origin)";
            if (d.HideMount && !d.KeepHidden) warn += " | NOTE keep_mount_hidden = 0";
            _f.Log("hover_tank_v1 walker '" + d.Id + "': hover " + F2(d.HoverH) + " m, bob " + F2(d.BobAmp) + " m / " + F1(d.BobPeriod) + " s, bank " + F2(d.BankK) + " up to " + Dg(d.BankMax) + " deg, pitch "
                + F2(d.PitchK) + " up to " + Dg(d.PitchMax) + " deg | turret " + (d.Turret360 ? "360 (short way)" : "+/-" + Dg(d.AimYawMax)) + " at " + Dg(d.TurretRate) + " deg/s, gun " + "-" + Dg(d.GunDown) + ".." + "+" + Dg(d.GunUp)
                + " deg at " + Dg(d.GunRate) + " deg/s | side guns " + d.Side.Length + " part(s), arc +/-" + Dg(d.SideArc) + " up " + Dg(d.SideUp) + " down " + Dg(d.SideDown)
                + " | crew mode " + (d.Crew2a ? "2a: gunner " + (d.Gunner ? "drawn (" + d.GunnerAction + " at '" + d.GunnerPoint + "')" : "not drawn") + ", turret " + (d.AutoTurret ? "picks its own targets" : "follows the driver") + ", driver's trigger " + (d.SideFire ? "fires the side guns" : "fires the main gun") : "1: the driver aims the turret and fires the main gun; side guns follow his aim")
                + " | passengers: none | AI " + (d.Standoff ? "standoff " + F1(d.StandMin) + "-" + F1(d.StandMax) + " m (back to " + F1(d.StandBack) + " m" + (d.StandPlayerSide ? ", also your side" : ", enemy side only") + ")" : "stock")
                + " | size " + F2(d.Size) + ", health " + (d.Health > 0f ? F1(d.Health) : "engine") + ", armour small x" + F2(d.ArmSmall) + warn);
        }

        // ------------------------------------------------------------------ hook in Tick(), after GaitRoot: lift, bob, bank, nose pitch
        private void HoverRoot(Rig r, float dt, bool alive, ref Mat3 rootM, ref Vec3 pos)
        {
            WalkerDef d = r.D; if (!d.Hover) return;
            float lift = d.HoverH;
            if (r.State == St.Alive && alive)
            {
                if (r.BobT == 0f) r.BobPh = MBRandom.RandomFloat * 6.2832f;
                r.BobT += dt;
                lift += d.BobAmp * (float)Math.Sin(6.2832f * r.BobT / d.BobPeriod + r.BobPh);
                float bankWant = WkMath.Clamp(-r.YawRate * r.Speed * d.BankK, -d.BankMax, d.BankMax);   // left turn (yaw rate > 0) = left side down
                float pitchWant = WkMath.Clamp(r.AccelS * d.PitchK, -d.PitchMax, d.PitchMax);         // speeding up = nose up a little
                float k = Math.Min(1f, dt * 3f);
                r.Bank += (bankWant - r.Bank) * k; r.HPitch += (pitchWant - r.HPitch) * k;
                rootM = WkMath.Mul(rootM, WkMath.Mul(WkMath.Axis(WkMath.Y, r.Bank), WkMath.Axis(WkMath.X, r.HPitch)));
                r.HvWinT += dt; r.HvWinDist += r.Speed * dt;
            }
            pos.z += lift;
            r.HvLiftZ = lift;
        }

        // ------------------------------------------------------------------ hook at the top of Aim(): true = handled here
        private bool HoverAim(Rig r, Mat3 rootM, float dt)
        {
            WalkerDef d = r.D; if (!d.Hover) return false;
            Agent rider = r.Mount.RiderAgent;
            bool has = rider != null && rider.IsActive();
            bool player = has && (rider.IsMainAgent || rider.Controller == AgentControllerType.Player);
            Vec3 tl = rootM.f, sl = rootM.f;
            if (has)
            {
                if (player && d.AutoTurret) { tl = TargetLook(r, rootM); sl = rider.LookDirection; }
                else if (player) { r.AimKind = 0; tl = rider.LookDirection; sl = tl; }
                else { tl = AimLook(r, rider, rootM); sl = tl; }
            }
            float wy, wp; Local(rootM, tl, out wy, out wp);
            if (!d.Turret360) wy = WkMath.Clamp(wy, -d.AimYawMax, d.AimYawMax);
            wp = WkMath.Clamp(wp, -d.GunDown, d.GunUp);
            float dd = WkMath.Wrap(wy - r.AimYaw);                                          // the SHORT way round
            if (Math.Abs(dd) > 1.6f && r.TurnLogs < 3 && _hvLog > 0)
            {
                r.TurnLogs++;
                HvLog("TURRET short way '" + d.Id + "' agent " + r.Mount.Index + (player ? " (player)" : " (AI)") + ": turret " + Dg(WkMath.Wrap(r.AimYaw)) + " deg -> wanted " + Dg(wy) + " deg, turns " + Dg(dd)
                    + " deg (" + (dd > 0f ? "left" : "right") + ", the long way would be " + Dg(dd > 0f ? dd - 6.2832f : dd + 6.2832f) + ") at " + Dg(d.TurretRate) + " deg/s");
            }
            float step = WkMath.Clamp(dd, -d.TurretRate * dt, d.TurretRate * dt);
            float before = r.AimYaw;
            r.AimYaw = WkMath.Wrap(r.AimYaw + step);
            if (Math.Abs(before) > 2.6f && Math.Abs(r.AimYaw) > 2.6f && Math.Sign(before) != Math.Sign(r.AimYaw)) r.HvTurns++;   // passed straight behind
            r.HvYawMin = Math.Min(r.HvYawMin, r.AimYaw); r.HvYawMax = Math.Max(r.HvYawMax, r.AimYaw);
            r.AimPitch += WkMath.Clamp(wp - r.AimPitch, -d.GunRate * dt, d.GunRate * dt);
            if (d.Side.Length > 0)
            {
                float sy, sp; Local(rootM, sl, out sy, out sp);
                sy = WkMath.Clamp(sy, -d.SideArc, d.SideArc); sp = WkMath.Clamp(sp, -d.SideDown, d.SideUp);
                r.SideYaw += WkMath.Clamp(sy - r.SideYaw, -d.SideRate * dt, d.SideRate * dt);
                r.SidePitch += WkMath.Clamp(sp - r.SidePitch, -d.SideRate * dt, d.SideRate * dt);
            }
            return true;
        }

        private static void Local(Mat3 rootM, Vec3 look, out float yaw, out float pitch)
        {
            Vec3 l = new Vec3(Vec3.DotProduct(look, rootM.s), Vec3.DotProduct(look, rootM.f), Vec3.DotProduct(look, rootM.u), -1f);
            float len = l.Length; if (len < 1e-5f) { yaw = 0f; pitch = 0f; return; }
            yaw = (float)Math.Atan2(-l.x, l.y);
            pitch = (float)Math.Asin(WkMath.Clamp(l.z / len, -1f, 1f));
        }

        // crew mode 2a with the player driving: the turret follows its OWN target (AtrtGun.cs reports it through AtstHooks.NoteTarget)
        private Vec3 TargetLook(Rig r, Mat3 rootM)
        {
            Agent t = r.AimAgent;
            if (t != null && t.IsActive() && _time - r.AimNoteT < 6f)
            {
                Vec3 dir = t.Position + new Vec3(0f, 0f, 1.2f, -1f) - HeadPivotWorld(r);
                if (dir.LengthSquared > 0.01f) { dir.Normalize(); r.AimKind = 2; return dir; }
            }
            r.AimKind = 3; return rootM.f;
        }

        // ------------------------------------------------------------------ hook in PartFrame(), before GaitPart: the side guns
        private MatrixFrame HoverPart(Rig r, int p, MatrixFrame f, float[] q)
        {
            WalkerDef d = r.D;
            if (!d.Hover || d.Side.Length == 0 || Array.IndexOf(d.Side, p) < 0) return f;
            if (Math.Abs(r.SideYaw) < 1e-4f && Math.Abs(r.SidePitch) < 1e-4f) return f;
            int i = p * 7; Vec3 piv = new Vec3(q[i + 4], q[i + 5], q[i + 6], -1f);
            f = WkMath.RotAbout(f, WkMath.Axis(WkMath.X, r.SidePitch), piv);
            return WkMath.RotAbout(f, WkMath.Axis(WkMath.Z, r.SideYaw), piv);
        }

        // ------------------------------------------------------------------ hook in Tick(), after RiderTick: drawn gunner, AI stand-off, stats
        private void HoverTick(Rig r, MatrixFrame root, float dt)
        {
            WalkerDef d = r.D; if (!d.Hover) return;
            bool alive = r.State == St.Alive && r.Mount.IsActive();
            // >>> hover_tank_sounds_v1 tick
            EngineTick(r, dt, alive);   // engine loop follows the tank, bands by speed; stops on death (HoverEngine.cs)
            // <<< hover_tank_sounds_v1 tick
            if (!r.HvLogged && alive && r.HasFrame)
            {
                r.HvLogged = true; _sHvBuilt++;
                HvLog("HOVER built '" + d.Id + "' agent " + r.Mount.Index + ": drawn root " + F2(r.RootFrame.origin.z - r.Mount.Position.z) + " m above the engine mount (hover " + F2(d.HoverH) + " + bob), driver "
                    + (r.Mount.RiderAgent != null ? r.Mount.RiderAgent.Name + "#" + r.Mount.RiderAgent.Index + (IsPlayers(r) ? " (player)" : " (AI)") : "none") + ", crew mode " + (d.Crew2a ? "2a" : "1"));
            }
            GunnerTick(r, root, dt, alive);
            if (d.Standoff) StandoffTick(r, dt, alive);
            if (alive && r.HvWinT >= 10f)
            {
                HvLog("hover stat '" + d.Id + "' agent " + r.Mount.Index + (IsPlayers(r) ? " (player)" : " (AI)") + " last 10 s: speed avg " + F2(r.HvWinDist / Math.Max(0.1f, r.HvWinT)) + " m/s | lift " + F2(r.HvLiftZ)
                    + " m, bank " + Dg(r.Bank) + " deg, nose " + Dg(r.HPitch) + " deg | turret " + Dg(r.AimYaw) + " deg (range " + Dg(r.HvYawMin) + ".." + Dg(r.HvYawMax) + ", passed straight behind " + r.HvTurns + "x), gun " + Dg(r.AimPitch)
                    + " deg, aim " + (r.AimKind == 0 ? "player look" : r.AimKind == 1 ? "pilot look" : r.AimKind == 2 ? "own target " + (r.AimAgent != null ? r.AimAgent.Name + "#" + r.AimAgent.Index : "?") : "forward (no target)")
                    + " | side guns " + Dg(r.SideYaw) + " / " + Dg(r.SidePitch) + " deg, side shots " + r.HvSide + " | gunner " + (r.GCopy != null ? "drawn" : "none") + " | standoff " + StandName(r.StandState)
                    + " | health " + F1(r.Mount.Health) + " / " + F1(r.Mount.HealthLimit));
                r.HvWinT = 0f; r.HvWinDist = 0f; r.HvYawMin = r.AimYaw; r.HvYawMax = r.AimYaw; r.HvTurns = 0;
            }
            _hvSummaryT -= dt;
            if (_hvSummaryT <= 0f)
            {
                _hvSummaryT = 30f;
                HvLog("hover summary: tanks drawn " + _sHvBuilt + ", gunner copies " + _sGunners + " (failed " + _sGunnerFail + "), side-gun shots " + _sSide + ", turret shots for the player " + _sAuto
                    + ", standoff: backed off " + _sStandBack + "x, held " + _sStandHold + "x, released " + _sStandFree + "x" + (_standBroken ? ", OFF after an error (" + _sStandFail + ")" : ""));
            }
        }

        private static string StandName(int s) { return s == 0 ? "free" : s == 1 ? "holding" : s == 2 ? "backing off" : "-"; }

        // ---- the drawn gunner (crew mode 2a): a weaponless copy of the driver, posed every frame in the turret hatch, turning with the turret
        private void GunnerTick(Rig r, MatrixFrame root, float dt, bool alive)
        {
            WalkerDef d = r.D;
            Agent drv = (alive && d.Gunner) ? r.Mount.RiderAgent : null;
            if (drv != null && (!drv.IsActive() || !drv.IsHuman)) drv = null;
            if (drv != r.GOf)
            {
                DropGunner(r);
                if (drv != null) MakeGunner(r, drv, root);
            }
            if (r.GCopy == null) return;
            bool cal = !r.GCal;
            if (r.GCalT < 1.6f) { float b = r.GCalT; r.GCalT += dt; if ((int)(b * 2f) != (int)(r.GCalT * 2f)) cal = true; }
            if (cal)
            {
                r.GCal = true; Vec3 pv;
                if (WkRefl.PelvisOf(r.GVis, out pv) && pv.z > 0.4f && pv.z < 2.2f && Math.Abs(pv.x) < 0.5f && Math.Abs(pv.y) < 0.8f) r.GPelvis = pv;
            }
            WkAnim an = d.Anim; int pp;
            Vec3 pt = an.Points.ContainsKey(d.GunnerPoint) ? an.Points[d.GunnerPoint] : Vec3.Zero;
            if (!an.PointPart.TryGetValue(d.GunnerPoint, out pp)) pp = -1;
            Mat3 rot = root.rotation;
            if (pp >= 0) { MatrixFrame part = PartFrame(r, pp); pt = WkMath.ToWorld(part, pt); rot = WkMath.Mul(root.rotation, part.rotation); }
            Vec3 seatW = WkMath.ToWorld(root, (pt + d.GunnerOffset) * d.Size);
            MatrixFrame cf = WkMath.MF(rot, seatW - WkMath.Mul(rot, r.GPelvis));
            WkRefl.SetVisualsFrame(r.GVis, cf);
        }

        private void MakeGunner(Rig r, Agent drv, MatrixFrame root)
        {
#if WR_NO_RIDER
            return;
#else
            object vis;
            object copy = WkRefl.MakeRiderCopy(Mission, drv, r.D.GunnerAction, r.HasFrame ? r.RootFrame : root, false, out vis);
            r.GOf = drv;
            if (copy == null || vis == null) { _sGunnerFail++; HvLog("GUNNER copy FAILED for '" + r.D.Id + "' agent " + r.Mount.Index + " (" + WkRefl.LastError + "): no drawn gunner on this tank"); return; }
            r.GCopy = copy; r.GVis = vis; r.GCal = false; r.GCalT = 0f; r.GPelvis = new Vec3(0f, 0f, r.D.GunnerPelvisZ, -1f);
            _sGunners++;
            if (_sGunners <= 3) HvLog("GUNNER copy made on '" + r.D.Id + "' agent " + r.Mount.Index + ": outfit of " + drv.Name + "#" + drv.Index + " (no weapons), pose " + r.D.GunnerAction + ", in '" + r.D.GunnerPoint + "' turning with the turret");
#endif
        }

        private void DropGunner(Rig r)
        {
            if (r.GCopy != null) { WkRefl.DropCopy(r.GVis); r.GCopy = null; r.GVis = null; }
            r.GOf = null;
        }

        // ---- AI stand-off: keep standoff_min..standoff_max metres from the nearest enemy (not a mount)
        private void StandoffTick(Rig r, float dt, bool alive)
        {
            if (_standBroken) return;
            WalkerDef d = r.D;
            r.StandT -= dt; if (r.StandT > 0f) return;
            r.StandT = d.StandThink;
            Agent rider = alive ? r.Mount.RiderAgent : null;
            try
            {
                bool ai = rider != null && rider.IsActive() && !rider.IsMainAgent && rider.Controller != AgentControllerType.Player;
                if (ai && !d.StandPlayerSide && Mission.PlayerTeam != null && rider.Team == Mission.PlayerTeam) ai = false;
                if (ai) { try { if (rider.IsRetreating()) ai = false; } catch (Exception) { } }
                if (!ai) { StandRelease(r, rider); return; }
                Vec3 pos = r.Mount.Position; Agent near = null; float best = float.MaxValue;
                _hvNear.Clear();
                Mission.GetNearbyEnemyAgents(pos.AsVec2, d.StandMax, rider.Team, _hvNear);
                for (int i = 0; i < _hvNear.Count; i++)
                {
                    Agent a = _hvNear[i];
                    if (a == null || !a.IsActive() || a.IsMount) continue;
                    float dist = a.Position.AsVec2.Distance(pos.AsVec2);
                    if (dist < best) { best = dist; near = a; }
                }
                if (near == null || best > d.StandMax) { StandRelease(r, rider); return; }
                Vec3 to;
                int state;
                if (best < d.StandMin)
                {
                    Vec3 away = pos - near.Position; away.z = 0f;
                    if (away.LengthSquared < 0.01f) away = -r.Mount.Frame.rotation.f;
                    away.Normalize();
                    to = pos + away * Math.Min(d.StandStep, d.StandBack - best);
                    state = 2; _sStandBack++;
                }
                else { to = pos; state = 1; _sStandHold++; }
                WorldPosition wp = new WorldPosition(Mission.Scene, UIntPtr.Zero, to, false);
                rider.SetScriptedPosition(ref wp, false, Agent.AIScriptedFrameFlags.None);
                r.Scripted = true; r.StandRider = rider;
                if (state != r.StandState)
                {
                    HvLog("STANDOFF '" + d.Id + "' agent " + r.Mount.Index + " driver " + rider.Name + "#" + rider.Index + ": nearest enemy " + near.Name + "#" + near.Index + " at " + F1(best) + " m -> "
                        + (state == 2 ? "backing off toward " + V(to) + " (keep " + F1(d.StandMin) + "-" + F1(d.StandMax) + " m)" : "holding and shelling"));
                    r.StandState = state;
                }
            }
            catch (Exception e)
            {
                _sStandFail++; _standBroken = true;
                try { StandRelease(r, rider); } catch (Exception) { }
                _f.Log("STANDOFF switched off for this battle after an error (" + e.GetType().Name + ": " + e.Message + ") - AI tanks drive with the stock AI");
            }
        }

        private void StandRelease(Rig r, Agent rider)
        {
            if (r.Scripted)
            {
                r.Scripted = false;
                Agent who = rider ?? r.StandRider; r.StandRider = null;
                try { if (who != null && who.IsActive()) who.DisableScriptedMovement(); } catch (Exception) { }
                _sStandFree++;
                if (r.StandState != 0) HvLog("STANDOFF '" + r.D.Id + "' agent " + r.Mount.Index + ": released (no enemy within " + F1(r.D.StandMax) + " m, a player driver or retreating) - the formation AI drives");
            }
            r.StandState = 0;
        }

        // ------------------------------------------------------------------ hook at the top of HideRig (death removal, mission end, fail-soft)
        private void HoverRelease(Rig r)
        {
            if (!r.D.Hover) return;
            // >>> hover_tank_sounds_v1 release
            EngineRelease(r);   // engine and turret loops stopped (despawn, mission end, fail-soft)
            // <<< hover_tank_sounds_v1 release
            DropGunner(r);
            if (r.Scripted) { r.Scripted = false; Agent who = r.StandRider ?? r.Mount.RiderAgent; r.StandRider = null; try { if (who != null && who.IsActive()) who.DisableScriptedMovement(); } catch (Exception) { } }
        }

        // ------------------------------------------------------------------ HoverHooks for AtrtGun.cs
        private bool AutoOf(Agent mount)
        {
            Rig r; if (mount == null || !_byMount.TryGetValue(mount, out r) || !r.D.AutoTurret || r.State != St.Alive) return false;
            Agent rd = mount.RiderAgent;
            if (rd != null && (rd.IsMainAgent || rd.Controller == AgentControllerType.Player))
            {
                _sAuto++;
                if (_sAuto == 1) HvLog("TURRET AUTO: the player's '" + r.D.Id + "' agent " + mount.Index + " - the drawn gunner's turret picks and fires at its own targets (crew mode 2a); your trigger fires the side guns");
            }
            return true;
        }

        private bool SideOf(Agent mount, int shot, ref Vec3 pos, ref Vec3 nose)
        {
            Rig r; if (mount == null || !_byMount.TryGetValue(mount, out r) || !r.D.SideFire || r.State != St.Alive || !r.HasFrame) return false;
            string name = (shot & 1) == 0 ? "side_muzzle_l" : "side_muzzle_r";
            WkAnim an = r.D.Anim; int pp; Vec3 local;
            if (!an.PointPart.TryGetValue(name, out pp) || !an.Points.TryGetValue(name, out local)) return false;
            Vec3 w = pp < 0 ? local : WkMath.ToWorld(PartFrame(r, pp), local);
            pos = WkMath.ToWorld(r.RootFrame, w * r.D.Size);
            nose = r.RootFrame.rotation.f;
            r.HvSide++; _sSide++;
            if (_sSide <= 2) HvLog("SIDE GUN shot '" + r.D.Id + "' agent " + mount.Index + " from " + name + " at " + V(pos) + " (" + F2(pos.z - r.Mount.Position.z) + " m up), side guns at " + Dg(r.SideYaw) + " deg");
            return true;
        }

        private bool ArcOf(Agent mount, ref float yaw, ref float up, ref float down)
        {
            Rig r; if (mount == null || !_byMount.TryGetValue(mount, out r) || !r.D.SideFire) return false;
            yaw = r.D.SideArc * 180f / (float)Math.PI + 2f; up = r.D.SideUp * 180f / (float)Math.PI + 2f; down = r.D.SideDown * 180f / (float)Math.PI + 2f;
            return true;
        }
    }
#endif

    // ====================================================================== WalkerHullBehavior, second half: the LYING capsule (hover tanks)
    // Keys of sw_walker_hull.txt per hull: <id>.lying = 1 -> the capsule axis runs along the mount's forward from <id>.y_back to <id>.y_front
    // (m, + = ahead of the mount's centre) at height <id>.z (m above the mount's feet), radius <id>.radius; <id>.x_offsets = a list of
    // sideways offsets (m, + = right), one capsule each (default 0 = one capsule on the centre line). All x the walker size (AtstHooks).
    // A hull without lying = 1 is the standing capsule of atst_v2, computed exactly as before.
    public partial class WalkerHullBehavior
    {
        private void HoverHullLoad(Settings s, string k, HullDef d)
        {
            d.Lying = s.B(k + "lying", false);
            if (!d.Lying) return;
            d.YBack = s.F(k + "y_back", -2f); d.YFront = Math.Max(d.YBack, s.F(k + "y_front", 2f)); d.Z = s.F(k + "z", 1.5f);
            List<float> xs = new List<float>();
            foreach (string t in AtrtGunBehavior.Names(s.Str(k + "x_offsets", "0")))
            {
                float v; if (float.TryParse(t.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out v)) xs.Add(v);
            }
            if (xs.Count == 0) xs.Add(0f);
            d.XOff = xs.ToArray();
            string xl = ""; for (int i = 0; i < d.XOff.Length; i++) xl += (i > 0 ? ", " : "") + F2(d.XOff[i]);
            Log("hover_tank_v1 hull '" + d.Id + "': LYING capsule(s) along the mount's forward from y " + F2(d.YBack) + " to " + F2(d.YFront) + " m at height " + F2(d.Z) + " m, radius " + F2(d.Radius)
                + " m, sideways offsets " + xl + " m (covers about " + F2(d.YFront - d.YBack + 2f * d.Radius) + " m long, " + F2(2f * d.Radius + (d.XOff[d.XOff.Length - 1] - d.XOff[0])) + " m wide, "
                + F2(Math.Max(0f, d.Z - d.Radius)) + ".." + F2(d.Z + d.Radius) + " m high)");
        }

        // how far from the mount's feet the hull reaches (before size), for the cheap distance test
        private static float HullReach(HullDef d)
        {
            if (!d.Lying) return d.ZHigh + d.Radius;
            float x = 0f; for (int i = 0; i < d.XOff.Length; i++) x = Math.Max(x, Math.Abs(d.XOff[i]));
            float y = Math.Max(Math.Abs(d.YBack), Math.Abs(d.YFront));
            return (float)Math.Sqrt(x * x + y * y + d.Z * d.Z) + d.Radius;
        }

        // the missile path from-to against this hull: the standing capsule (exactly the atst_v2 formula) or the lying one(s)
        private static bool HullCross(HullDef d, Agent mount, Vec3 feet, Vec3 fwd, float hs, Vec3 from, Vec3 to, out float t, out Vec3 at)
        {
            if (!d.Lying)
            {
                Vec3 a = feet + fwd * (d.Forward * hs) + new Vec3(0f, 0f, d.ZLow * hs, -1f);
                Vec3 b = feet + fwd * (d.Forward * hs) + new Vec3(0f, 0f, d.ZHigh * hs, -1f);
                return SegCapsule(from, to, a, b, d.Radius * hs, out t, out at);
            }
            Vec3 f = fwd; if (f.LengthSquared < 1e-6f) f = new Vec3(0f, 1f, 0f, -1f);
            Vec3 side = Vec3.CrossProduct(f, Vec3.Up); if (side.LengthSquared > 1e-6f) side.Normalize();   // right of the forward (f x up)
            Vec3 up = new Vec3(0f, 0f, d.Z * hs, -1f);
            float bestT = 2f; Vec3 bestAt = Vec3.Zero; bool hit = false;
            for (int i = 0; i < d.XOff.Length; i++)
            {
                Vec3 o = feet + up + side * (d.XOff[i] * hs);
                float tt; Vec3 pt;
                if (SegCapsule(from, to, o + f * (d.YBack * hs), o + f * (d.YFront * hs), d.Radius * hs, out tt, out pt) && tt < bestT) { bestT = tt; bestAt = pt; hit = true; }
            }
            t = hit ? bestT : 0f; at = bestAt;
            return hit;
        }
    }
}
