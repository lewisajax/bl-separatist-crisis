// Jetpack.cs - jetpack flight (jetpack_v3 + gameplay_fixes_v1 part jetpack_towns, AGENT-WRITTEN PROPOSAL, Claude helper, 2026-12-07).
//
// gameplay_fixes_v1 / jetpack_towns (owner, 7 Dec: "Jetpacks don't work in towns"):
//   WHY IT DID NOT WORK (sw_jetpack.log 3-6 Dec, 89 missions): Gate() waited for Mission.Mode == Battle, so in a town / village /
//   castle walk-around (MissionMode.StartUp) the gate never ran and _allowed stayed false ("battle start" lines with NO "flight ON/OFF"
//   line: 4 Dec 21:34, 6 Dec 18:09 / 18:17 / 18:22 / 19:42 / 19:44). Ground() and IgniteTick() also refused every take-off outside
//   MissionMode.Battle. Where the mode did reach Battle, scene_block (*town*, *arena*, *hideout*, *castle*, ...) and the siege rule switched it
//   off ("flight OFF: siege battle" x16, "OFF: scene arena_khuzait_a matches scene_block *arena*"), and field_only = 1 switched off every
//   other non-field mission ("OFF: not a field battle (team AI NoTeamAI; field_only = 1)"). Last: in a town the player's agent is built
//   from the CIVILIAN set, and no jetpack item has the Civilian flag, so the player had no pack there at all (Consider() found no item).
//   WHAT CHANGED (all in sw_jetpack.txt, block "gameplay_fixes_v1"; without the new keys the old behaviour is kept EXCEPT town_flight,
//   whose default is player):
//     town_flight  = off | player | all    non-field missions that are not sieges or naval: town / village / castle walk-around (also the
//                                          peaceful StartUp phase), alley fights, arena, hideout, tavern fights. player = only the player
//                                          flies (AI pack wearers walk), all = AI too. town_scene_block replaces scene_block there.
//     siege_flight = off | player | all    sieges / sally-outs (default off = the old rule; owner decision).
//     town_pack_from_battle_set = 1        the player's own BATTLE set pack counts in a mission built from the civilian set (the pack is
//                                          not drawn then; the separate data part jetpack_civilian_flag lets you wear it in the civilian set).
//                                          Only when the agent was built from a CIVILIAN set: arena / tournament / stealth gear never gets one.
//   Field battles are unchanged (field_only / scene_block / who / AI as before). Naval missions (team AI NavalBattle) stay off.
//
// Jetpack.cs - jetpack flight (jetpack_v3, AGENT-WRITTEN PROPOSAL, Claude helper, 2026-12-02). Replaces jetpack_v2_fix2.
//
// WHAT CHANGED AGAINST jetpack_v2_fix2 (in-game log 2026-12-02 14:35, autopilot 3, and the owner's jetpack kit):
//   * WHY THE RAISE DID NOT HOLD IN FLIGHT. Ground SPEEDPROBE: the console write raises the engine's top speed linearly (4.35 -> 5.65 /
//     8.70 / 15.22 m/s at x1.3 / x2 / x3.5, read 6 frames later). In flight the SAME write (made at TAKEOFF, height 0.00, then gravity off +
//     SetTargetZ in the same frame) read back 2.454 managed but the engine's top speed stayed 4.35 at t=0.03 s and t=0.50 s; GetMaximumSpeedLimit
//     -1 (target route: no limit of ours), GetCurrentSpeedLimit 4.35 = the top speed itself. So the engine did not recompute the agent's speed
//     once it was lifted. v3 MEASURES the two ways round it:
//       - IGNITE: the leap now starts with a short ground ignition (ignite_seconds 0.15 s, at least ignite_min_frames 8 frames, the kit's
//         "ignite 0-0.3 s" phase: ignite sound, take-off clip). The raise is written at its start (or already at the 1st tap of the double
//         tap: preraise_on_tap), so the engine has >= 8 GROUNDED frames to take it before the lift. TAKEOFF logs "pre-raise: engine top speed
//         4.35 -> X RAISED ON THE GROUND", the SPEED lines at 3 frames and 0.5 s show whether it survives the lift (HELD / LOST counted).
//       - AIRPROBE (speed_probe_air = 1): once per battle, on the player's first flight >= 2.5 m up for >= 1 s, five variants are written
//         from the base with x2 and read 6 frames later in the air: console (fix2's write), +UpdateCustomDrivenProperties every frame,
//         +SetMaximumSpeedLimit(top x2, false), +gravity on for one frame, +rewrite every frame. air_speed_fix = auto keeps the first that
//         raised it in the air and applies it on every later flight. player_autopilot = 4 flies a hover programme that triggers it.
//     When neither works, the flight model's air speed is capped to what the engine REALLY does in the air (measured per flight), so
//     target stays the x/y route (no leg cycle, no input) and the mobility comes from the arc (see sw_jetpack.txt v3 values).
//   * JUMP-PACK ARC values (kit design: powered leap, short hover, air steering): quicker vertical response, harder launch, slower glide
//     descent (longer arcs), stronger air steering. Double-tap Space / hold to thrust / release to glide are unchanged.
//   * KIT ANIMATIONS (air_anim = kit, after the anim layer is installed): BF2 jet-trooper hover loops by weapon (rifle / pistol / saber),
//     fall pose when coming down fast, take-off clip during the ignition, soft / hard landing. Falls back to the stock pose if any is missing.
//   * KIT SOUNDS by phase: ignite, launch, seamless loop, cut-off when the thrust ends, landing, low-fuel beep (player), emergency when the
//     tank runs dry in the air, failed ignition, dash whoosh. Every id is optional ("-" = silent); counts in the FINAL line.
//   * NOZZLES: exhaust placed at the pack's own nozzle points (measured on the mod's pack meshes, data/nozzles_mod.json) on the drawn body's
//     frame instead of "behind the movement direction" (strafing no longer swings it sideways). FLAMES (optional layer): two emissive
//     flame cards per flyer at the nozzles, length by thrust (flame_meshes; off until the flame mesh is imported with the Modding Kit).
//
// (jetpack_v2_fix2 notes follow)
// Jetpack.cs - jetpack flight (jetpack_v2_fix2). Replaced jetpack_v2_fix1.
//
// WHAT CHANGED AGAINST jetpack_v2_fix1 (in-game log 2026-12-02 14:10, autopilot 3):
//   * The raised top speed did not take: TAKEOFF "engine top speed before 4.3 m/s, raised x3.5", AIR line 1 s later still 4.3, and
//     "raised speed re-applied 0" (the game's model never rewrote the value). IL of this game: UpdateCustomDrivenProperties and
//     UpdateAgentProperties end in the SAME native call (IMBAgent.UpdateDrivenProperties with AgentDrivenProperties._statValues); the
//     only difference is that UpdateAgentProperties first lets the stat model recompute (stock CustomBattle model: MaxSpeedMultiplier =
//     clamp(.., 0.91) x environment factor). So a Harmony postfix on the model cannot reach the engine any other way than fix1 did. v2_fix2
//     therefore MEASURES what the engine accepts: a ground SPEEDPROBE at battle start writes x1.3 / x2 / x3.5 with each method
//     (console = SetAgentDrivenPropertyValueFromConsole + UpdateCustomDrivenProperties; limit_multiplier = SetMaximumSpeedLimit(k, true))
//     and logs the value written, the managed read-back and the engine's top speed (GetMaximumForwardUnlimitedSpeed, GetCurrentSpeedLimit,
//     GetMaximumSpeedLimit) 6 frames later, restores, and keeps the first method that really raised it (air_speed_method = auto).
//     Each flight also logs SPEED lines (written / read back 3 frames and 0.5 s after take-off).
//   * When nothing raises it, target / speed routes are judged against what the engine can do (the model's air speed is capped to the
//     engine's top speed for those routes): target then still moves the body with no leg cycle and no input.
//   * teleport_n is out of auto (it lost the lift in the test); air_move_order default target, speed, native.
//   * Lift grace after an air-move switch (air_move_switch_grace) and a pinned lift_route that has held once is never switched off for
//     the battle: a later LIFT LOST sets that flyer down and keeps flight on.
//
// (jetpack_v2_fix1 notes follow)
// Jetpack.cs - jetpack flight (jetpack_v2_fix1). Replaced jetpack_v2.
//
// WHAT CHANGED AGAINST jetpack_v2 (in-game log 2026-12-02 13:37-13:42, autopilot 3):
//   * air_move = teleport: TeleportToPosition every frame put the body back on the ground (measured 0.04 m vs intended 2.35 m) and
//     v2 then blamed the LIFT route ("LIFT FAILED" for the battle). accel: AddAcceleration in x/y did nothing under targetz (MEASURED
//     0.0 m/s while the model asked 12-19). native: no key pressed by the autopilot, so nothing measured.
//   * New x/y routes, tried in air_move_order with the MEASURED-speed check (AIRMOVE ... HELD / FAILED):
//       target    the ladder's own mechanism. Native ClimbingMachine.OnTick (IL read from TaleWorlds.MountAndBlade.dll) calls
//                 Agent.SetTargetPositionAndDirection together with Agent.SetTargetZ every tick: the engine moves the climber to the
//                 target x/y while it holds the target z. v2_fix1 sets Agent.SetTargetPosition(body + velocity x lead) every frame
//                 with SetTargetZ, and raises the agent's own speed (DrivenProperty.MaxSpeedMultiplier / CombatMaxSpeedMultiplier /
//                 TopSpeedReachDuration via SetAgentDrivenPropertyValueFromConsole + UpdateCustomDrivenProperties, as BlasterGuns.cs).
//       speed     the engine's own walking, but faster: the same raised driven properties, SetMaximumSpeedLimit(model speed), the
//                 player's movement input written from the flight model's direction (so the autopilot is measured too) and for AI a
//                 scripted position far ahead (Agent.SetScriptedPosition ... NeverSlowDown, as BridgeCine.cs).
//       teleport_n TeleportToPosition at the body's own height only every N frames, gravity exclusion and SetTargetZ re-applied in
//                 the same frame (the v2 every-frame teleport is gone).
//       accel / native as v2 (native: the autopilot's keys are now written into the movement input, so it is measured).
//   * A failed air move never takes the lift route with it: while an air move is unproven, a lift probe failure or a measured lift
//     loss is blamed on the air move (AIRMOVE ... FAILED: lift lost) and the next one is tried; targetz stays.
//   * Lift probe suits the kick: frames are only judged after probe_settle_seconds (the engine follows SetTargetZ with a lag).
//   * Dash: changes the model velocity, which every route follows (target lead / speed limit / teleport step).
//
// (jetpack_v2 notes follow)
// Jetpack.cs - jetpack flight (jetpack_v2). Replaced jetpack_v1_fix1.
//
// WHAT CHANGED AGAINST jetpack_v1_fix1 (owner after flying fix1: "like they're running", "smoke dissipates after the first burst",
// "AI walked up in the air", "we want the Battlefront 2 style of jetpack", fuel bar "needs a visual upgrade"):
//   * HORIZONTAL MOVE under lift_route targetz. fix1 held z with SetTargetZ and left x/y to the engine's own walking (MovementInputVector
//     at the agent's run/walk speed: the legs ran, the speed was walking pace; AI hops of "40 m" took 10-12 s and all ended FUEL EMPTY).
//     v2 (air_move): the flight model's own velocity moves x/y - "teleport" = TeleportToPosition(x, y, z) every frame together with
//     SetTargetZ(z); "accel" = Agent.AddAcceleration in x/y only; "native" = fix1. "auto" measures the horizontal speed actually
//     reached on the first flights (AIRMOVE ... HELD/FAILED) and falls back teleport > accel > native. While flying the agent's own
//     walking is quieted: the player's movement input is read and then cleared before the agent tick, AI walk speed is capped
//     (air_native_speed_limit), so the engine has no reason to play a walk/run cycle.
//   * FLIGHT POSE: the stock act_jump_loop (fast: act_jump_forward_loop) is forced on action channel 0 while airborne and re-set
//     whenever the engine switched it; channel 1 (aim / fire) is left alone. Landing sets act_none at once (or land_action).
//     Optional forward lean of the drawn body (air_lean, MBAgentVisuals frame, applied in OnPreDisplayMissionTick).
//   * EXHAUST: fix1 burst psys_game_burning_jar_trail (all 3 emitters "emit_while_moving": a burst at a fixed frame never moves, so it
//     emits nothing) and psys_smoke (emit_at_once, 3 particles, only while thrusting) - so after the take-off burst nothing showed while
//     gliding. v2 (exhaust_mode = attached) puts continuous stock particle systems on one small entity per flyer
//     (ParticleSystem.CreateParticleSystemAttachedToEntity) that follows the pack every frame: emit_while_moving emitters now work,
//     rate x1 climbing, lighter gliding (SetRuntimeEmissionRateMultiplier), off on landing (SetEnable(false)); the loop sound follows it.
//   * FLIGHT MODEL flight_style = battlefront (default) | classic (= fix1 numbers): take-off kick up + forward, air speed well above run
//     speed, momentum that carries, air dash on a double-tap in the air, faster but soft descent, fast-draining fuel. AI boost-leaps
//     toward firing positions / melee targets / over obstacles and hops between positions.
//   * FUEL BAR: three styles (fuel_bar_style), icon, segment ticks, amber -> red when low, pulse when empty, optional fade when full.
//   * TELEMETRY: once a second per tracked flyer: measured horizontal speed, the action names playing on channels 0 and 1, exhaust alive.
//
// (fix1 notes follow)
// Jetpack.cs - jetpack flight (jetpack_v1_fix1). Replaced jetpack_v1.
// Settings: ModuleData/sw_jetpack.txt (re-read at every battle start). Log: <module>/sw_jetpack.log.
// Off without the settings file or with enabled = 0: then this class is never created and the game behaves exactly as before.
//
// WHAT CHANGED AGAINST jetpack_v1 (first battle 2026-12-02 16:27 UTC: "jetpacks do not take you off the ground")
//   * v1 accepted the "teleport" route because Agent.Position stayed within 0.25 m of the commanded height in 13 of 24 frames,
//     and every height it logged was the code's OWN intended height (j.P), never a measurement. Here every airborne frame is
//     MEASURED after the engine's agent tick (Mission.OnTick runs behaviours BEFORE TickAgentsAndTeams; the agent tick runs async
//     and is waited for in the next Mission.OnPreTick - so Agent.Position read in OnMissionTick is the engine's result of the
//     previous frame): Agent.Position, the drawn body (AgentVisuals.GetGlobalFrame) and the eye point, each against the ground
//     under the agent. A route only counts as HELD when the body is really up: >= probe_held_ratio of the frames in which the
//     flight model wanted >= 1 m had the measured AND the drawn height >= max(0.8 m, probe_ratio_of_intended x intended), and
//     the measured maximum reached probe_min_height. It is re-checked over every later flight (LIFT LOST).
//   * Several lift routes, each selectable (lift_route) and auto-tested in order (lift_order) on the first flights, or on purpose
//     in the first seconds of a battle with self_test = 1:
//       accel         stock jump to leave the ground + Agent.AddAcceleration every frame (gravity on). AddAcceleration is the
//                     engine's own agent physics input (stock use: Mission.OnTick pushes drowning agents down with (0,0,-20)).
//       accel_nograv  the same with SetExcludedFromGravity(true, true) once airborne (the jump's velocity is kept).
//       targetz       SetExcludedFromGravity + SetTargetZ every frame (the ladder / ClimbingMachine mechanism, without the
//                     climbing machine itself); horizontal = the engine's own walking.
//       teleport_fixed  TeleportToPosition from OnFixedMissionTick (engine-called fixed step, a different point in the frame).
//       teleport      TeleportToPosition from OnMissionTick (v1).
//       visual        LAST RESORT, off unless visual_fallback = 1: only the drawn body is raised (AgentVisuals.SetFrame); the agent's
//                     capsule, hit points and aim stay on the ground. Logged as VISUAL ONLY.
//   * Player activation: double-tap the Jump game key (follows the player's own key binding; stock Space) - 1st tap is the
//     normal stock jump, a 2nd tap within double_tap_window (0.3 s) on the ground or in the jump ignites the pack; HOLD Jump to
//     thrust, release to glide; landing ends it; a double-tap in the air (stock jump / falling) with fuel re-lights. The key
//     (C) keeps working as before (activate = key: only C, as in v1).
//   * Who: who = test | named | all_wearers. Per-side AI air cap that scales with the side's pack-wearers. Perf line in the log.
//   * Fuel bar: HUD bar in the stock health-bar look, mirrored to the left (GUI/Prefabs/SWTC/SWTC_JetFuel.xml, own brushes
//     GUI/Brushes/SWTC_Jetpack.xml built from the stock sprite names; no stock brush, sprite or prefab is replaced or overridden).
// C# 5 only: no $"", no ?., no ValueTuple, (object)x != null for engine objects. Fail-soft: any exception switches the feature off
// for the session and sets every flyer down.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Reflection;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Engine.GauntletUI;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TaleWorlds.ScreenSystem;

namespace SWTC.Sound
{
    // Pure flight maths (no engine calls) - also run offline under Mono by the package harness (tools/harness).
    internal sealed class JetTuning
    {
        public float Climb = 5f, VAccel = 14f, Glide = 2.5f, EmptyDescent = 5f, LandSpeed = 1.5f, MaxHeight = 12f;
        public float FlySpeed = 9f, Accel = 10f, Brake = 6f;
        public float FuelMax = 6f, ThrustRate = 1f, GlideRate = 0.2f, HoverRate = 0.6f;
        public float MinTakeoff = 1f, RechargeDelay = 1.5f, RechargeRate = 0.75f, Kick = 3f;
        // v2 (classic: GlideSpeed = FlySpeed, Drag = Brake, KickFwd = 0, DashSpeed = 0 -> exactly the fix1 model)
        public float GlideSpeed = 9f, Drag = 6f, KickFwd = 0f, DashSpeed = 0f, DashTime = 0.35f, DashFuel = 1f, DashCooldown = 1.2f;
    }

    internal struct FlyStep
    {
        public float FuelUseScale; public float Vz, Height, Fuel;   // in: current; out: new
        public Vec2 V;                   // horizontal velocity
        public bool Thrust;              // out: thrust actually applied this step (fuel left)
        public bool Empty;               // out: fuel ran out this step
        public bool Dash;                // in: an air dash is running (no steering, no drag, altitude held)
        public float Top;                // in: horizontal top speed override (AI hop speed); 0 = thrust FlySpeed / glide GlideSpeed
    }

    // Honest lift measurement (pure; harness-tested). One probe per route trial.
    internal sealed class LiftProbe
    {
        public int N, Up, Held, VisN, VisHeld;
        public float T, MaxA, MaxI, MaxV = -1f, SumA, SumI;
        public float MinIntended = 1.0f, Floor = 0.8f, Ratio = 0.6f;
        public void Reset() { N = Up = Held = VisN = VisHeld = 0; T = MaxA = MaxI = SumA = SumI = 0f; MaxV = -1f; }
        // hI intended height above ground (flight model), hA measured (Agent.Position), hV drawn body (NaN = not sampled)
        public void Add(float hI, float hA, float hV, float dt)
        {
            N++; T += dt;
            if (hA > MaxA) MaxA = hA;
            if (hI > MaxI) MaxI = hI;
            if (!float.IsNaN(hV) && hV > MaxV) MaxV = hV;
            if (hI < MinIntended) return;
            Up++; SumA += hA; SumI += hI;
            float need = Math.Max(Floor, Ratio * hI);
            bool body = float.IsNaN(hV) || hV >= need;
            if (!float.IsNaN(hV)) { VisN++; if (hV >= need) VisHeld++; }
            if (hA >= need && body) Held++;
        }
        // 0 = undecided, 1 = HELD, -1 = FAILED, 2 = inconclusive (the model never wanted to be up long enough)
        public int Verdict(int minUpFrames, float heldRatio, float minHeight, float maxSeconds, bool needVisual)
        {
            if (Up >= minUpFrames && (MaxI >= minHeight + 0.5f || T >= maxSeconds))
            {
                bool vis = !needVisual || VisN == 0 || (float)VisHeld / VisN >= heldRatio;
                return ((float)Held / Up >= heldRatio && MaxA >= minHeight && vis) ? 1 : -1;
            }
            if (T >= maxSeconds) return Up > 0 && Held == 0 && MaxA < Floor ? -1 : 2;
            return 0;
        }
    }

    internal static class JetMath
    {
        public static float Towards(float v, float target, float maxDelta)
        {
            if (v < target) return Math.Min(target, v + maxDelta);
            return Math.Max(target, v - maxDelta);
        }

        public static Vec2 Towards(Vec2 v, Vec2 target, float maxDelta)
        {
            Vec2 d = target - v;
            float l = d.Length;
            if (l <= maxDelta || l < 1e-5f) return target;
            return v + d * (maxDelta / l);
        }

        // One flight step. wantThrust: key held / AI wants lift; wantVz: the AI's own vertical goal (NaN = player rules);
        // hover: fuel is drawn at the hover rate. Height is above the floor under the agent.
        public static void Step(JetTuning t, ref FlyStep s, float dt, bool wantThrust, Vec2 wish, float wantVz, bool hover)
        {
            s.Empty = false;
            bool canThrust = s.Fuel > 0f;
            bool thrust = wantThrust && canThrust;
            float target;
            if (s.Dash) target = 0f;
            else if (!float.IsNaN(wantVz)) target = (wantVz > 0f && !canThrust) ? -t.EmptyDescent : wantVz;
            else target = thrust ? t.Climb : (canThrust ? -t.Glide : -t.EmptyDescent);
            float prev = s.Fuel; float fuelScale = s.FuelUseScale > 0f ? s.FuelUseScale : 1f;
            if (thrust) s.Fuel -= dt * (hover ? t.HoverRate : t.ThrustRate) * fuelScale;
            else if (canThrust && s.Height > 0.05f) s.Fuel -= dt * t.GlideRate * fuelScale;
            if (s.Fuel <= 0f) { s.Fuel = 0f; s.Empty = prev > 0f; }
            s.Thrust = thrust;
            s.Vz = Towards(s.Vz, target, t.VAccel * dt);
            if (s.Height >= t.MaxHeight && s.Vz > 0f) s.Vz = 0f;
            if (s.Vz < 0f && s.Height < 1f) s.Vz = Math.Max(s.Vz, -t.LandSpeed);
            s.Height += s.Vz * dt;
            if (s.Height > t.MaxHeight) s.Height = t.MaxHeight;
            if (s.Dash) return;                       // the dash keeps its velocity until it ends
            float top = s.Top > 0f ? s.Top : (thrust ? t.FlySpeed : t.GlideSpeed);
            float wl = wish.Length;
            if (wl > top && wl > 0.01f) { wish = wish * (top / wl); wl = top; }
            float vl = s.V.Length;
            if (vl > top + 0.05f)
            {
                // momentum above the top speed (kick, dash, thrust -> glide) bleeds off at Drag, steering keeps working
                float nl = Math.Max(top, vl - t.Drag * dt);
                Vec2 goal = wl > 0.1f ? wish * (nl / wl) : s.V * (nl / vl);
                s.V = Towards(s.V, goal, Math.Max(t.Accel * dt, vl - nl));
            }
            else s.V = Towards(s.V, wish, (wl > 0.1f ? t.Accel : t.Drag) * dt);
        }

        // Double-tap detector (pure): returns true when this press is the 2nd tap within the window.
        public static bool SecondTap(ref float lastTapT, float now, float window)
        {
            if (now - lastTapT <= window) { lastTapT = -100f; return true; }
            lastTapT = now; return false;
        }

        // Per-side AI air cap: at least `min`, scaled by the side's pack-wearers, at most `cap`.
        public static int SideCap(int wearers, int min, float share, int cap)
        {
            int c = Math.Max(min, (int)Math.Ceiling(share * wearers));
            return Math.Min(Math.Max(cap, min), c);
        }

        public static bool Glob(string pattern, string text)
        {
            if (pattern == null || text == null) return false;
            pattern = pattern.Trim().ToLowerInvariant(); text = text.ToLowerInvariant();
            if (pattern == "*") return true;
            string[] parts = pattern.Split('*');
            int pos = 0;
            for (int i = 0; i < parts.Length; i++)
            {
                string p = parts[i];
                if (p.Length == 0) continue;
                int at = text.IndexOf(p, pos, StringComparison.Ordinal);
                if (at < 0) return false;
                if (i == 0 && at != 0) return false;
                pos = at + p.Length;
            }
            string last = parts[parts.Length - 1];
            if (last.Length > 0 && !text.EndsWith(last, StringComparison.Ordinal)) return false;
            return true;
        }

        public static bool Any(List<string> pats, string text)
        {
            for (int i = 0; i < pats.Count; i++) if (Glob(pats[i], text)) return true;
            return false;
        }

        public static List<string> List(string v)
        {
            List<string> r = new List<string>();
            if (string.IsNullOrEmpty(v) || v.Trim() == "-") return r;
            foreach (string p in v.Split(','))
            {
                string q = p.Trim();
                if (q.Length > 0) r.Add(q);
            }
            return r;
        }
    }

    // Fuel bar view model (GUI/Prefabs/SWTC/SWTC_JetFuel.xml). v2: styles, icon, low / empty states, fade, segments, percent text.
    internal sealed class JetFuelVM : ViewModel
    {
        private bool _show, _s1, _s2, _s3, _low, _empty, _thrust, _i1, _i2, _i3, _ticks;
        private float _fuel = 6f, _max = 6f, _mark = 1f, _alpha = 1f, _pulse = 0f, _flash = 0f;
        private string _pct = "";
        private readonly float[] _seg = new float[10];
        private static bool SetB(ref bool f, bool v) { if (f == v) return false; f = v; return true; }
        private static bool SetF(ref float f, float v, float eps) { if (Math.Abs(f - v) <= eps) return false; f = v; return true; }
        [DataSourceProperty] public bool IsBarVisible { get { return _show; } set { if (SetB(ref _show, value)) OnPropertyChanged("IsBarVisible"); } }
        [DataSourceProperty] public float Fuel { get { return _fuel; } set { if (SetF(ref _fuel, value, 0.004f)) OnPropertyChanged("Fuel"); } }
        [DataSourceProperty] public float FuelMax { get { return _max; } set { if (SetF(ref _max, value, 0f)) OnPropertyChanged("FuelMax"); } }
        [DataSourceProperty] public float Mark { get { return _mark; } set { if (SetF(ref _mark, value, 0f)) OnPropertyChanged("Mark"); } }
        [DataSourceProperty] public bool ShowStyle1 { get { return _s1; } set { if (SetB(ref _s1, value)) OnPropertyChanged("ShowStyle1"); } }
        [DataSourceProperty] public bool ShowStyle2 { get { return _s2; } set { if (SetB(ref _s2, value)) OnPropertyChanged("ShowStyle2"); } }
        [DataSourceProperty] public bool ShowStyle3 { get { return _s3; } set { if (SetB(ref _s3, value)) OnPropertyChanged("ShowStyle3"); } }
        [DataSourceProperty] public bool ShowTicks { get { return _ticks; } set { if (SetB(ref _ticks, value)) OnPropertyChanged("ShowTicks"); } }
        [DataSourceProperty] public bool IsLow { get { return _low; } set { if (SetB(ref _low, value)) { OnPropertyChanged("IsLow"); OnPropertyChanged("IsNotLow"); } } }
        [DataSourceProperty] public bool IsNotLow { get { return !_low; } }
        [DataSourceProperty] public bool IsEmpty { get { return _empty; } set { if (SetB(ref _empty, value)) OnPropertyChanged("IsEmpty"); } }
        [DataSourceProperty] public bool IsThrusting { get { return _thrust; } set { if (SetB(ref _thrust, value)) OnPropertyChanged("IsThrusting"); } }
        [DataSourceProperty] public bool ShowIcon1 { get { return _i1; } set { if (SetB(ref _i1, value)) OnPropertyChanged("ShowIcon1"); } }
        [DataSourceProperty] public bool ShowIcon2 { get { return _i2; } set { if (SetB(ref _i2, value)) OnPropertyChanged("ShowIcon2"); } }
        [DataSourceProperty] public bool ShowIcon3 { get { return _i3; } set { if (SetB(ref _i3, value)) OnPropertyChanged("ShowIcon3"); } }
        [DataSourceProperty] public float BarAlpha { get { return _alpha; } set { if (SetF(ref _alpha, value, 0.01f)) OnPropertyChanged("BarAlpha"); } }
        [DataSourceProperty] public float PulseAlpha { get { return _pulse; } set { if (SetF(ref _pulse, value, 0.01f)) OnPropertyChanged("PulseAlpha"); } }
        [DataSourceProperty] public float FullFlash { get { return _flash; } set { if (SetF(ref _flash, value, 0.01f)) OnPropertyChanged("FullFlash"); } }
        [DataSourceProperty] public string PercentText { get { return _pct; } set { if (value != _pct) { _pct = value; OnPropertyChanged("PercentText"); } } }
        [DataSourceProperty] public float Seg1 { get { return _seg[0]; } set { SetSeg(0, value, "Seg1"); } }
        [DataSourceProperty] public float Seg2 { get { return _seg[1]; } set { SetSeg(1, value, "Seg2"); } }
        [DataSourceProperty] public float Seg3 { get { return _seg[2]; } set { SetSeg(2, value, "Seg3"); } }
        [DataSourceProperty] public float Seg4 { get { return _seg[3]; } set { SetSeg(3, value, "Seg4"); } }
        [DataSourceProperty] public float Seg5 { get { return _seg[4]; } set { SetSeg(4, value, "Seg5"); } }
        [DataSourceProperty] public float Seg6 { get { return _seg[5]; } set { SetSeg(5, value, "Seg6"); } }
        [DataSourceProperty] public float Seg7 { get { return _seg[6]; } set { SetSeg(6, value, "Seg7"); } }
        [DataSourceProperty] public float Seg8 { get { return _seg[7]; } set { SetSeg(7, value, "Seg8"); } }
        [DataSourceProperty] public float Seg9 { get { return _seg[8]; } set { SetSeg(8, value, "Seg9"); } }
        [DataSourceProperty] public float Seg10 { get { return _seg[9]; } set { SetSeg(9, value, "Seg10"); } }
        private void SetSeg(int i, float v, string name) { if (Math.Abs(_seg[i] - v) > 0.01f) { _seg[i] = v; OnPropertyChanged(name); } }
        // 10 cells: a full cell = 1, the partly filled cell fades in, empty cells keep a faint 0.12 so the row reads as a gauge
        public void SetSegments(float share)
        {
            float x = Math.Max(0f, Math.Min(1f, share)) * 10f;
            for (int i = 0; i < 10; i++)
            {
                float f = Math.Max(0f, Math.Min(1f, x - i));
                float a = 0.12f + 0.88f * f;
                switch (i)
                {
                    case 0: Seg1 = a; break; case 1: Seg2 = a; break; case 2: Seg3 = a; break; case 3: Seg4 = a; break; case 4: Seg5 = a; break;
                    case 5: Seg6 = a; break; case 6: Seg7 = a; break; case 7: Seg8 = a; break; case 8: Seg9 = a; break; default: Seg10 = a; break;
                }
            }
        }
    }

    internal sealed class JetpackBehavior : MissionBehavior
    {
        private const int R_TELEPORT = 1, R_TARGETZ = 2, R_ACCEL = 3, R_ACCEL_NOGRAV = 4, R_TELEPORT_FIXED = 5, R_VISUAL = 6;

        private sealed class Jet
        {
            public Agent A; public float Aviation;
            public string Name, Act = "";
            public int Side;
            public bool Player, Air, Thrust, HasCmd, LandCheck, HasValid, SpeedCapped, ActionOn, ForceDown, Hero, NoGravOn, NeedNoGrav, Test;
            public Vec3 P, LastValid, LastMeas;
            public Vec2 V, VMeas;
            public float Vz, Fuel, GroundT, AirT, NextThink, Cooldown, CmdZ, LandHp, MaxH, NoFootT, NextFx, TakeoffZ, IntH, VzMeas, MaxA, MaxV = -1f;
            public bool HasMeas;
            public float LandedAt = -100f;
            public int Plan;            // 0 player / free, 1 AI hop, 2 AI hover, 3 AI coming down, 4 self-test climb
            public Vec2 HopTo;
            public float HopLen, HopH, HoverLeft, HoverFloor, HopStartT;
            public int Route;           // route used for this flight
            public int FuelStep;        // last fuel quarter announced
            public bool FullAnnounced = true;
            public SoundEvent Loop; public int LoopSoundId = -1;
            public int AirShots, Samples, Frames;
            // v2
            public float DashT, DashCd, TelT, HSpdMax, LeanDeg, LastAirTap = -100f;
            public int PoseSets, PoseLost, Dashes, TelLines, Resyncs;
            public string PoseWant = "";
            public bool PoseWarned, InputCleared, Tracked, HopHovered;
            // v2_fix1: air-move state
            public int MoveOn = -1;                 // the route whose engine state is applied to this agent (-1 = none)
            public bool DpSet, TargetSet, Scripted;
            public float DpMax, DpCombat, DpReach, DpAppliedMax, LimitSet = -1f, NextScript, LiftBadT, BaseLimit;
            public bool LimitMult; public int SpeedLogged; public float TopNow = -1f, WroteMax, WroteCombat;
            public float HopHoverLeft;
            public Exhaust Ex;
            // v3
            public string Item = "";
            public bool Igniting, Ignited, PreRaised, LowBeeped, AirFixOn, NozOk, NozTried, FlTried, LandHard, PreChecked;
            public float IgniteT, IgnTop0 = -1f, IgnTopLift = -1f, PreRaiseT = -100f, ThrustSince = -1f, LastCut = -100f, FlLen;
            public int IgniteFrames, AirFixFrames, Kind = -1;
            public string IgnAct = "";
            public Vec3 Noz;
            public GameEntity[] Fl;
        }

        // v2: one small entity per flyer with continuous stock particle systems attached; it follows the pack every frame.
        private sealed class Exhaust
        {
            public GameEntity E;
            public readonly List<ParticleSystem> Ps = new List<ParticleSystem>();
            public bool On;
            public float Rate = -1f;
        }

        private static JetpackBehavior _active;
        private static bool _patchTried, _patched;
        private static string _patchNote = "not tried";

        private readonly Feature _f;
        private readonly Settings _s;
        private readonly JetTuning _t = new JetTuning();
        private readonly Dictionary<int, Jet> _jets = new Dictionary<int, Jet>();
        private readonly List<string> _items, _troops, _named, _sceneBlock, _particleNames, _townBlock;
        private string _townFlight = "player", _siegeFlight = "off";   // gameplay_fixes_v1 jetpack_towns: off | player | all
        private bool _townPackBattle = true, _aiHere = true, _peacefulOk;  // _aiHere: AI may fly in this mission; _peacefulOk: StartUp (walk-around) mode counts
        private readonly List<int> _particles = new List<int>();
        private readonly List<Agent> _enemyScratch = new List<Agent>();
        private InputKey _key = InputKey.R, _key2 = InputKey.Invalid;
        private string _routeSetting, _playerSteer, _aiMode, _fallGuard, _airAction, _who, _activate;
        private bool _hud, _fieldOnly, _debug, _fxWhenGliding, _dbl, _suppressJump, _aiHeroes, _namedPlayer;
        private float _airSpeedLimit, _maxAirTime, _guardSeconds, _dtWindow;
        private float _aiThink, _aiMinFuel, _aiHopMin, _aiHopMax, _aiHopHeight, _aiHopSpeed, _aiHopCooldown, _aiHopChance;
        private float _aiHoverMin, _aiHoverRange, _aiHoverHeight, _aiHoverTime, _aiHoverCooldown, _aiHoverChance, _aiShare;
        private int _aiMaxAir, _aiCap, _thinkBudget, _maxLoops, _fxMaxPerFrame;
        private float _fxInterval, _fxRange, _logEvery, _perfEvery;
        private int _sLoop = -1, _sGlide = -1, _sStart = -1, _sStop = -1;
        // lift routes + probe
        private readonly List<int> _order = new List<int>();
        private int _orderAt;
        private int _probeMinUp; private float _probeRatio, _probeMinH, _probeMaxT, _probeRatioI, _probeFloor;
        private bool _probeVisual, _visualFallback;
        private float _gravity, _accGain, _accMax, _accMaxH, _accGainH;
        private readonly LiftProbe _probe = new LiftProbe();
        private readonly LiftProbe _watch = new LiftProbe();
        private int _probeJet = -1;
        private string _routeLog = "";
        // v2: style, air move, pose, exhaust, dash, telemetry, lean
        private string _style = "battlefront", _airMoveSetting = "auto", _exMode = "attached", _airDash = "double_tap";
        private bool _bf;
        private const int M_NATIVE = 0, M_TELEPORT = 1, M_ACCEL = 2, M_TARGET = 3, M_SPEED = 4, M_TPN = 5;
        private float _moveLead, _speedMult, _speedReach, _probeSettle, _probeLag;
        // v2_fix2: speed raise method + ground probe, lift grace, pinned route protection
        private const int RM_NONE = 0, RM_CONSOLE = 1, RM_LIMIT = 2, RM_BOTH = 3;
        private string _raiseSetting = "auto", _raiseNote = "not probed", _moveOrderNote = "";
        private int _raiseMethod = RM_CONSOLE, _speedLogFlights, _speedLogs;
        private bool _spOn, _spDone, _raiseWorks = true, _routeHeldOnce;
        private readonly List<float> _spSteps = new List<float>();
        private int _spJet = -1, _spIdx, _spPhase, _spFrames;
        private float _spBaseTop, _spBaseMax, _spBaseCombat, _spBestTop, _spStartT = -1f, _moveGrace, _liftGraceUntil = -1f;
        private string _spResults = ""; private readonly List<Vec2> _lagBuf = new List<Vec2>(); private int _tpEvery; private bool _liftCheck, _aiScripted;
        private readonly List<int> _moveOrder = new List<int>();
        private int _moveAt, _move = M_TELEPORT;
        private bool _moveDecided;
        private float _hpT, _hpModel, _hpMeas, _hpMinSpeed = 4f, _hpNeedT = 0.6f, _hpRatio = 0.5f, _resyncDist = 1.5f;
        private string _moveLog = "";
        private ActionIndexCache _actAir, _actFast, _actLand;
        private bool _actAirOk, _actFastOk, _actLandOk, _quietInput;
        private int _actChannel;
        private float _actFastSpeed;
        private string _airActionFast, _landAction;
        private float _lean, _leanSpeed;
        private int _leanSets, _leanHeld, _leanChecks;
        private readonly List<int> _exIds = new List<int>();
        private readonly List<string> _exNames = new List<string>();
        private readonly List<Exhaust> _exFree = new List<Exhaust>();
        private int _exBurstId = -1, _exMax, _exAll, _exMade, _exDenied, _exFailed;
        private float _exThrust, _exGlide, _exDash, _exBack, _exUp, _exScale;
        private InputKey _dashKey = InputKey.Invalid;
        private bool _dashKeyPressed;
        private int _dashes, _poseSets, _poseLost, _resyncs, _telAI, _telMax, _telLines;
        private bool _telemetry;
        private float _hSpdMaxAll;
        private float _aiFireMin, _aiFireMax, _aiFireRange, _aiReposition, _aiHopHover;
        private int _barStyle = 1, _barIcon = 1;
        private bool _barFade, _barTicks;
        private float _barFadeAfter, _barLow, _barFullT, _barShown = -1f, _barFlash = -1f;
        // v3: ignite (raise written on the ground), air SPEEDPROBE + air speed fix, kit animations, kit sounds, nozzles, flames
        private const int AF_NONE = 0, AF_UPDATE = 1, AF_LIMIT = 2, AF_GRAVITY = 3, AF_REWRITE = 4;
        private float _igniteSec, _lowFuelAt, _landHardSpeed, _flameLen, _flameIdle, _flameWidth, _fallSpeed;
        private int _igniteFrames, _airFixMode = -1, _airFixEvery;
        private bool _ignitePreraise, _igniteAI, _preraiseOnTap, _airProbeOn, _aqDone, _animKit, _exNozzle;
        private string _airFixSetting = "auto", _aqNote = "not run", _animNote = "", _flameNote = "off", _nozNote = "";
        private int _sIgnite = -1, _sCutoff = -1, _sLow = -1, _sFail = -1, _sEmergency = -1, _sDash = -1;
        private int _nIgnite, _nLaunch, _nLoop, _nCutoff, _nLand, _nLow, _nFail, _nEmergency, _nDash, _nIgnAbort, _nPreHeld, _nPreLost, _nPreGround, _nPreGroundNo, _ignitions;
        private readonly List<string> _nozPat = new List<string>(); private readonly List<Vec3> _nozPos = new List<Vec3>();
        private readonly List<string> _flPat = new List<string>(); private readonly List<string> _flMesh = new List<string>();
        private List<string> _pistolPat, _saberPat;
        private ActionIndexCache _kHovR, _kHovP, _kHovS, _kFall, _kTake, _kLandS, _kLandH;
        private bool _kOk, _kTakeOk, _kLandOk, _kFallOk;
        private int _kSets, _kLost, _kTakeSets, _kLandSets, _kKinds0, _kKinds1, _kKinds2;
        private int _aqJet = -1, _aqIdx, _aqPhase, _aqFr, _aqOk = -1; private float _aqBaseTop, _aqBaseMax, _aqBaseCombat, _aqT0; private string _aqRes = "";
        private int _flMade, _flFail, _flFrames;
        // self test
        private bool _selfTest; private int _selfJet = -1; private float _selfNext = -1f; private int _selfTrials; private bool _selfDone;

        // state of this battle
        private float _time, _nextLog, _nextEnemyScan, _nextPerf, _lastDt = 0.016f;
        private bool _gateDone, _allowed, _cleaned, _helloShown;
        private string _gateNote = "not checked yet (waits for the battle phase)";
        private int _route = 1;          // current route, 0 = no route works: flight off
        private bool _routeDecided;
        private string _routeNote = "";
        // input
        private float _tapT = -100f; private string _jumpKeyName = "Space";
        private bool _jumpPressed, _jumpDown;
        // per side
        private readonly int[] _airSide = new int[2], _capSide = new int[2], _wearSide = new int[2];
        private int _mountedNow, _heroesNow;

        // counters (summary lines)
        private int _takeoffP, _takeoffAI, _hops, _hovers, _landings, _landDamage, _fuelEmpty, _recharged, _rescues, _forcedDown;
        private int _diedAir, _airShotsP, _airShotsAI, _fallBlocked, _fallSeen, _hopRejected, _routeSwitches, _loopsNow, _dblTakeoffs, _jumpSuppressed;
        private float _maxHeightAll, _maxActualAll;
        private int _lastEvents;
        private int _inputSrcVec, _inputSrcFlags, _inputSrcKeys, _blockedWall, _blockedBoundary, _blockedUp;
        private bool _obstacleCheck; private float _strafeSign = 1f; private int _inputLogs;
        // perf
        private readonly Stopwatch _sw = new Stopwatch();
        private long _perfTicks, _perfMaxTicks, _perfTicksAll, _perfMaxAll; private int _perfFrames, _perfFramesAll, _thinksWin, _deferredWin, _raysWin, _floorsWin, _airMaxWin, _fixedTicksWin;
        private int _thinksThisFrame;
        // fuel bar
        private bool _fuelBar; private int _hudState; private GauntletLayer _hudLayer; private JetFuelVM _hudVM; private ScreenBase _hudScreen; private string _hudNote = "not started";

        public JetpackBehavior(Feature f, Settings s)
        {
            _f = f; _s = s;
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
            _dbl = _activate != "key";
            _dtWindow = Math.Max(0.1f, s.F("double_tap_window", 0.3f));
            _suppressJump = s.B("suppress_jump_in_flight", true);
            _key = Key(s.Str("key", "R"), InputKey.R);
            _key2 = Key(s.Str("key2", "-"), InputKey.Invalid);
            _who = s.Str("who", "test").ToLowerInvariant();
            if (_who != "named" && _who != "all_wearers") _who = "test";
            _namedPlayer = s.B("named_includes_player", true);
            _aiHeroes = s.B("ai_heroes", true);
            _routeSetting = s.Str("lift_route", "auto").ToLowerInvariant();
            _playerSteer = s.Str("player_steer", "code").ToLowerInvariant();
            _aiMode = s.Str("ai_mode", "mixed").ToLowerInvariant();
            _fallGuard = s.Str("fall_guard", "block").ToLowerInvariant();
            _airAction = s.Str("air_action", "act_jump_loop").Trim();
            _hud = s.B("hud", true);
            _fuelBar = s.B("fuel_bar", true);
            _fieldOnly = s.B("field_only", true);
            // gameplay_fixes_v1 jetpack_towns
            _townFlight = FlightRule(s.Str("town_flight", "player"));
            _siegeFlight = FlightRule(s.Str("siege_flight", "off"));
            _townPackBattle = s.B("town_pack_from_battle_set", true);
            _debug = s.B("debug", false);
            _fxWhenGliding = s.B("exhaust_when_gliding", true);
            _airSpeedLimit = s.F("air_native_speed_limit", 0.3f);
            _obstacleCheck = s.B("obstacle_check", true);
            _autopilot = (int)s.F("player_autopilot", 0f);
            _selfTest = s.B("self_test", false);
            _strafeSign = s.F("strafe_sign", 1f) < 0f ? -1f : 1f;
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
            _probeVisual = s.B("probe_visual", true);
            _visualFallback = s.B("visual_fallback", false);
            _gravity = s.F("gravity", 9.81f);
            _accGain = s.F("accel_gain", 6f);
            _accGainH = s.F("accel_gain_h", 3f);
            _accMax = s.F("accel_max", 30f);
            _accMaxH = s.F("accel_max_h", 12f);
            // ---- v2 ----
            _style = s.Str("flight_style", "battlefront").Trim().ToLowerInvariant();
            if (_style != "classic") _style = "battlefront";
            _bf = _style == "battlefront";
            _t.GlideSpeed = _t.FlySpeed; _t.Drag = _t.Brake; _t.KickFwd = 0f; _t.DashSpeed = 0f;   // classic = the fix1 model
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
                foreach (string r in JetMath.List(s.Str("air_move_order", "target, speed, native")))
                {
                    int id = MoveId(r);
                    if (id == M_TPN || id == M_TELEPORT) { _moveOrderNote += "teleport_n left out of auto (it lost the lift in the v2_fix1 test); "; continue; }
                    if (id >= 0 && !_moveOrder.Contains(id)) _moveOrder.Add(id);
                }
                if (_moveOrder.Count == 0) _moveOrder.Add(M_NATIVE);
            }
            else
            {
                int id = MoveId(_airMoveSetting);
                _moveOrder.Add(id >= 0 ? id : M_NATIVE);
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
            _liftCheck = s.B("air_move_lift_check", true);
            _aiScripted = s.B("air_move_ai_scripted", true);
            _probeSettle = Math.Max(0f, s.F("probe_settle_seconds", 0.4f));
            _raiseSetting = s.Str("air_speed_method", "auto").Trim().ToLowerInvariant();
            _raiseMethod = RaiseId(_raiseSetting);
            if (_raiseMethod < 0) _raiseMethod = RM_CONSOLE;
            _spOn = s.B("speed_probe", true);
            foreach (string st in JetMath.List(s.Str("speed_probe_steps", "1.3, 2, 3.5")))
            {
                float k; if (float.TryParse(st, NumberStyles.Float, CultureInfo.InvariantCulture, out k) && k > 1f) _spSteps.Add(k);
            }
            if (_spSteps.Count == 0) _spSteps.Add(2f);
            _moveGrace = Math.Max(0f, s.F("air_move_switch_grace", 2.5f));
            _speedLogFlights = (int)s.F("speed_log_flights", 6f);
            _probeLag = Math.Max(0f, s.F("probe_lag_seconds", 0.35f));
            _quietInput = s.B("air_quiet_input", true);
            _airActionFast = s.Str("air_action_fast", "act_jump_forward_loop").Trim();
            _actFastSpeed = s.F("air_action_fast_speed", 7f);
            _actChannel = (int)s.F("air_action_channel", 0f);
            _landAction = s.Str("land_action", "-").Trim();
            _lean = s.F("air_lean", 0f);
            _leanSpeed = Math.Max(1f, s.F("air_lean_speed", 12f));
            _exMode = s.Str("exhaust_mode", "attached").Trim().ToLowerInvariant();
            if (_exMode != "burst") _exMode = "attached";
            _exNames.AddRange(JetMath.List(s.Str("exhaust_attached", "psys_game_missile_flame, psys_game_burning_jar_trail, psys_game_missile_trail")));
            _exThrust = s.F("exhaust_thrust_rate", 1f);
            _exGlide = s.F("exhaust_glide_rate", 0.35f);
            _exDash = s.F("exhaust_dash_rate", 1.8f);
            _exBack = s.F("exhaust_offset_back", 0.28f);
            _exUp = s.F("exhaust_offset_up", 1.05f);
            _exScale = s.F("exhaust_scale", 1f);
            _exMax = Math.Max(0, (int)s.F("exhaust_max_emitters", 12f));
            _telemetry = s.B("telemetry", true);
            _telAI = (int)s.F("telemetry_ai", 2f);
            _telMax = (int)s.F("telemetry_max_lines", 400f);
            _barStyle = (int)s.F("fuel_bar_style", 1f);
            if (_barStyle < 1 || _barStyle > 3) _barStyle = 1;
            _barIcon = (int)s.F("fuel_bar_icon", 1f);
            _barTicks = s.B("fuel_bar_ticks", true);
            _barFade = s.B("fuel_bar_fade", false);
            _barFadeAfter = s.F("fuel_bar_fade_after", 3f);
            _barLow = s.F("fuel_bar_low", 0.3f);
            // ---- v3 ----
            _igniteSec = Math.Max(0f, s.F("ignite_seconds", 0.15f));
            _igniteFrames = Math.Max(0, (int)s.F("ignite_min_frames", 8f));
            _ignitePreraise = s.B("ignite_preraise", true);
            _igniteAI = s.B("ignite_ai", true);
            _preraiseOnTap = s.B("preraise_on_tap", true);
            _airProbeOn = s.B("speed_probe_air", true);
            _airFixSetting = s.Str("air_speed_fix", "auto").Trim().ToLowerInvariant();
            _airFixMode = AirFixId(_airFixSetting);
            _airFixEvery = Math.Max(1, (int)s.F("air_speed_fix_every", 1f));
            _animKit = s.Str("air_anim", "stock").Trim().ToLowerInvariant() == "kit";
            _pistolPat = JetMath.List(s.Str("kit_pistol_items", "*pistol*, *dl44*, *se14*, *dh17*"));
            _saberPat = JetMath.List(s.Str("kit_saber_items", "*saber*, *vibro*"));
            _fallSpeed = s.F("kit_fall_speed", 3.5f);
            _landHardSpeed = s.F("land_hard_speed", 4f);
            _lowFuelAt = s.F("low_fuel_beep_at", 0.25f);
            _exNozzle = s.B("exhaust_at_nozzles", true);
            foreach (string e in s.Str("nozzles", "sw_jet_mando 0.142 -0.249 0.996; sw_jet_clone 0.179 -0.283 1.044; sw_mcl_kervis_* 0.145 -0.249 1.134; sw_mcl_fett_* 0.145 -0.223 1.134").Split(';'))
            {
                string[] p = e.Trim().Split(new char[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
                float x, y, z;
                if (p.Length == 4 && float.TryParse(p[1], NumberStyles.Float, CultureInfo.InvariantCulture, out x) && float.TryParse(p[2], NumberStyles.Float, CultureInfo.InvariantCulture, out y) && float.TryParse(p[3], NumberStyles.Float, CultureInfo.InvariantCulture, out z))
                { _nozPat.Add(p[0]); _nozPos.Add(new Vec3(Math.Abs(x), y, z, -1f)); }
                else if (e.Trim().Length > 0 && e.Trim() != "-") _nozNote += "unreadable nozzle entry '" + e.Trim() + "'; ";
            }
            foreach (string e in s.Str("flame_meshes", "-").Split(';'))
            {
                string[] p = e.Trim().Split(new char[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
                if (p.Length == 2) { _flPat.Add(p[0]); _flMesh.Add(p[1]); }
            }
            _flameLen = s.F("flame_length", 0.45f);
            _flameIdle = s.F("flame_idle_length", 0.15f);
            _flameWidth = s.F("flame_width", 1f);
            _probe.MinIntended = 1f; _probe.Floor = _probeFloor; _probe.Ratio = _probeRatioI;
            _watch.MinIntended = 1.5f; _watch.Floor = _probeFloor; _watch.Ratio = 0.5f;
            _items = JetMath.List(s.Str("items", "sw_jet_mando, sw_jet_clone, sw_mcl_*_jetpack"));
            _troops = JetMath.List(s.Str("troops", "sw_test_jet_*"));
            _named = JetMath.List(s.Str("named_troops", "*_jet_trooper, *_jet_warrior, sw_test_jet_*, sw_test_mcl_jettrooper"));
            _townBlock = JetMath.List(s.Str("town_scene_block", "*naval*, *ship*, *_sv, *conversation*, *interior*, *tavern*, *dungeon*, *prison*, *stealth*"));   // gameplay_fixes_v1 jetpack_towns
            _sceneBlock = JetMath.List(s.Str("scene_block", "*town*, *castle*, *interior*, *arena*, *hideout*, *tavern*, *village_center*, *naval*, *ship*"));
            _particleNames = JetMath.List(s.Str("exhaust_particles", "psys_game_burning_jar_trail, psys_smoke"));
            // route order
            if (_routeSetting == "auto")
            {
                foreach (string r in JetMath.List(s.Str("lift_order", "accel, accel_nograv, targetz, teleport_fixed, teleport")))
                {
                    int id = RouteId(r);
                    if (id > 0 && id != R_VISUAL && !_order.Contains(id)) _order.Add(id);
                }
                if (_visualFallback) _order.Add(R_VISUAL);
                if (_order.Count == 0) _order.Add(R_ACCEL);
            }
            else
            {
                int id = RouteId(_routeSetting);
                _order.Add(id > 0 ? id : R_ACCEL);
            }
            _route = _order[0];
        }

        public override MissionBehaviorType BehaviorType { get { return MissionBehaviorType.Other; } }

        // gameplay_fixes_v1 jetpack_towns: off | player | all (anything else = player)
        private static string FlightRule(string v)
        {
            string t = (v ?? "").Trim().ToLowerInvariant();
            if (t == "off" || t == "0" || t == "none") return "off";
            if (t == "all" || t == "ai") return "all";
            return "player";
        }

        // The mission modes in which a take-off is allowed: Battle always; StartUp (town / village / castle walk-around) only when the
        // gate allowed peaceful flight (town_flight != off). Conversation, Stealth, Deployment, Barter, CutScene ... never.
        private bool ModeOk()
        {
            MissionMode m = Mission.Mode;
            return m == MissionMode.Battle || (_peacefulOk && m == MissionMode.StartUp);
        }

        private static int RouteId(string n)
        {
            switch ((n ?? "").Trim().ToLowerInvariant())
            {
                case "teleport": return R_TELEPORT;
                case "targetz": return R_TARGETZ;
                case "accel": return R_ACCEL;
                case "accel_nograv": return R_ACCEL_NOGRAV;
                case "teleport_fixed": return R_TELEPORT_FIXED;
                case "visual": return R_VISUAL;
            }
            return 0;
        }

        private static string RouteName(int r)
        {
            switch (r)
            {
                case R_TELEPORT: return "teleport";
                case R_TARGETZ: return "targetz";
                case R_ACCEL: return "accel";
                case R_ACCEL_NOGRAV: return "accel_nograv";
                case R_TELEPORT_FIXED: return "teleport_fixed";
                case R_VISUAL: return "visual";
            }
            return "none";
        }

        private static bool IsForce(int r) { return r == R_ACCEL || r == R_ACCEL_NOGRAV; }

        private static int MoveId(string n)
        {
            switch ((n ?? "").Trim().ToLowerInvariant())
            {
                case "native": return M_NATIVE;
                case "teleport": return M_TPN;          // v2's every-frame teleport killed the lift: the name now means teleport_n
                case "teleport_n": return M_TPN;
                case "accel": return M_ACCEL;
                case "target": return M_TARGET;
                case "speed": return M_SPEED;
            }
            return -1;
        }

        private static int RaiseId(string n)
        {
            switch ((n ?? "").Trim().ToLowerInvariant())
            {
                case "none": return RM_NONE;
                case "console": return RM_CONSOLE;
                case "limit_multiplier": return RM_LIMIT;
                case "both": return RM_BOTH;
            }
            return -1;   // auto
        }

        private static string RaiseName(int m) { return m == RM_NONE ? "none" : m == RM_LIMIT ? "limit_multiplier" : m == RM_BOTH ? "both" : "console"; }

        private static string MoveName(int m)
        {
            switch (m)
            {
                case M_TELEPORT: return "teleport";
                case M_ACCEL: return "accel";
                case M_TARGET: return "target";
                case M_SPEED: return "speed";
                case M_TPN: return "teleport_n";
            }
            return "native";
        }

        private static InputKey Key(string name, InputKey def)
        {
            if (string.IsNullOrEmpty(name) || name.Trim() == "-") return InputKey.Invalid;
            try { return (InputKey)Enum.Parse(typeof(InputKey), name.Trim(), true); } catch (Exception) { return def; }
        }

        private void Log(string t) { _f.Log(t); }
        private static string F1(float v) { return v.ToString("0.0", CultureInfo.InvariantCulture); }
        private static string F2(float v) { return v.ToString("0.00", CultureInfo.InvariantCulture); }
        private static string F3(double v) { return v.ToString("0.000", CultureInfo.InvariantCulture); }
        private static string FV(float v) { return float.IsNaN(v) ? "n/a" : F2(v); }

        // ---------------------------------------------------------------------------------------------- start / settings
        public override void AfterStart()
        {
            base.AfterStart();
            try
            {
                _active = this;
                for (int i = 0; i < _particleNames.Count; i++)
                {
                    int id = -1;
                    try { id = ParticleSystemManager.GetRuntimeIdByName(_particleNames[i]); } catch (Exception) { id = -1; }
                    if (id >= 0) _particles.Add(id);
                    else Log("WARN exhaust particle '" + _particleNames[i] + "' not found (skipped)");
                }
                for (int i = 0; i < _exNames.Count; i++)
                {
                    int id = -1;
                    try { id = ParticleSystemManager.GetRuntimeIdByName(_exNames[i]); } catch (Exception) { id = -1; }
                    if (id >= 0) _exIds.Add(id);
                    else Log("WARN exhaust_attached particle '" + _exNames[i] + "' not found (skipped)");
                }
                string bn = _s.Str("exhaust_burst", "psys_smoke").Trim();
                if (bn.Length > 0 && bn != "-")
                {
                    try { _exBurstId = ParticleSystemManager.GetRuntimeIdByName(bn); } catch (Exception) { _exBurstId = -1; }
                    if (_exBurstId < 0) Log("WARN exhaust_burst particle '" + bn + "' not found (no puff)");
                }
                _sLoop = SoundId(_s.Str("sound_loop", "swtc/jetpack/loop")); _sGlide = SoundId(_s.Str("sound_glide", "scflight/glide"));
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
                    GameKey gk = HotKeyManager.GetCategory("CombatHotKeyCategory").GetGameKey(CombatHotKeyCategory.Jump);
                    if ((object)gk != null && (object)gk.KeyboardKey != null) _jumpKeyName = gk.KeyboardKey.InputKey.ToString();
                }
                catch (Exception) { }
                string guard = "off";
                if (_fallGuard == "block" || _fallGuard == "observe") guard = _fallGuard + " (" + (TryPatch() ? "" : "NOT ACTIVE: ") + _patchNote + ")";
                PrepareAction();
                PrepareKit();
                List<string> ord = new List<string>();
                foreach (int r in _order) ord.Add(RouteName(r));
                Log("battle start (jetpack_v3): settings " + _s.Path + (_s.Bad.Count > 0 ? " | UNREADABLE line(s): " + string.Join(" / ", _s.Bad.ToArray()) : "")
                    + (_autopilot > 0 ? " | PLAYER AUTOPILOT " + _autopilot + " ON (test)" : "") + (_selfTest ? " | SELF TEST ON" : "")
                    + " | activation " + (_dbl ? "double_jump (Jump game key = " + _jumpKeyName + ", window " + F2(_dtWindow) + " s" + (_key != InputKey.Invalid ? ", also hold " + _key : "") + ")" : "key " + _key + (_key2 != InputKey.Invalid ? " + " + _key2 : ""))
                    + " | who " + _who + (_who == "test" ? " (" + string.Join(",", _troops.ToArray()) + ")" : _who == "named" ? " (" + string.Join(",", _troops.ToArray()) + "," + string.Join(",", _named.ToArray()) + ")" : "") + ", ai heroes " + (_aiHeroes ? "yes" : "no") + " | town_flight " + _townFlight + ", siege_flight " + _siegeFlight + ", town pack from battle set " + (_townPackBattle ? "yes" : "no")
                    + " | lift route " + _routeSetting + " order " + string.Join(">", ord.ToArray()) + " (strict probe: " + _probeMinUp + " up-frames, held >= " + F2(_probeRatio) + ", actual max >= " + F1(_probeMinH) + " m, body >= max(" + F1(_probeFloor) + " m, " + F2(_probeRatioI) + " x intended), visuals " + (_probeVisual ? "checked" : "not checked") + ")"
                    + " | player steer " + _playerSteer
                    + " | climb " + F1(_t.Climb) + " m/s, glide " + F1(_t.Glide) + ", empty " + F1(_t.EmptyDescent) + ", land " + F1(_t.LandSpeed) + ", max height " + F1(_t.MaxHeight) + " m, fly " + F1(_t.FlySpeed) + " m/s"
                    + " | fuel " + F1(_t.FuelMax) + " s (glide " + F2(_t.GlideRate) + "/s, hover " + F2(_t.HoverRate) + "/s), takeoff >= " + F1(_t.MinTakeoff) + ", recharge after " + F1(_t.RechargeDelay) + " s at " + F2(_t.RechargeRate) + "/s"
                    + " | ai " + _aiMode + " (hop " + F1(_aiHopMin) + "-" + F1(_aiHopMax) + " m h " + F1(_aiHopHeight) + ", hover " + F1(_aiHoverHeight) + " m " + F1(_aiHoverTime) + " s, max airborne per side " + _aiMaxAir + ".." + _aiCap + " (share " + F2(_aiShare) + "), decisions/frame " + _thinkBudget + ")"
                    + " | items " + string.Join(",", _items.ToArray())
                    + " | fall guard " + guard
                    + " | flight style " + _style + (_bf ? " (boost up " + F1(_t.Kick) + " + forward " + F1(_t.KickFwd) + " m/s, air " + F1(_t.FlySpeed) + " / glide " + F1(_t.GlideSpeed) + " m/s, drag " + F1(_t.Drag) + ", dash " + F1(_t.DashSpeed) + " m/s " + F2(_t.DashTime) + " s for " + F1(_t.DashFuel) + " fuel, " + _airDash + (_dashKey != InputKey.Invalid ? " + key " + _dashKey : "") + ")" : "")
                    + " | air move " + _airMoveSetting + " (" + MoveOrderText() + ", quiet input " + (_quietInput ? "on" : "off") + ", speed x" + F1(_speedMult) + ", reach x" + F2(_speedReach) + ", target lead " + F2(_moveLead) + " s, teleport_n every " + _tpEvery + " frames, lift check " + (_liftCheck ? "on" : "off") + ", probe settle " + F2(_probeSettle) + " s, raise method " + _raiseSetting + (_spOn ? " (ground SPEEDPROBE x" + JoinF(_spSteps) + ")" : "") + ", switch grace " + F1(_moveGrace) + " s" + (_moveOrderNote.Length > 0 ? "; " + _moveOrderNote : "") + ")"
                    + " | pose " + PoseText() + " | lean " + F1(_lean) + " deg"
                    + " | exhaust " + _exMode + (_exMode == "attached" ? " " + _exIds.Count + "/" + _exNames.Count + " systems (" + string.Join(",", _exNames.ToArray()) + "), rates " + F2(_exThrust) + "/" + F2(_exGlide) + "/" + F2(_exDash) + ", max emitters " + _exMax : "") + ", puff " + (_exBurstId >= 0 ? "ok" : "off")
                    + " | burst particles " + _particles.Count + "/" + _particleNames.Count + " | sounds loop " + (_sLoop >= 0 ? "ok" : "MISSING") + ", start " + (_sStart >= 0 ? "ok" : "MISSING") + ", stop " + (_sStop >= 0 ? "ok" : "MISSING")
                    + " | fuel bar " + (_fuelBar ? "on, style " + _barStyle + ", icon " + _barIcon + ", ticks " + (_barTicks ? "on" : "off") + ", fade " + (_barFade ? "after " + F1(_barFadeAfter) + " s" : "off") : "off")
                    + " | telemetry " + (_telemetry ? "on (player + " + _telAI + " AI, max " + _telMax + " lines)" : "off")
                    + " | v3: ignite " + (_igniteSec > 0f ? F2(_igniteSec) + " s / >= " + _igniteFrames + " frames on the ground" + (_igniteAI ? " (player + AI)" : " (player)") + ", raise written " + (_ignitePreraise ? (_preraiseOnTap ? "at the 1st tap + ignition" : "at ignition") : "at lift (fix2)") : "off (immediate lift as fix2)")
                    + ", air SPEEDPROBE " + (_airProbeOn ? "on" : "off") + ", air speed fix " + _airFixSetting + (_airFixMode > 0 ? " (" + AirFixName(_airFixMode) + " every " + _airFixEvery + " frames)" : "")
                    + " | anim " + _animNote + " | sounds ignite " + SndOk(_sIgnite) + ", launch " + SndOk(_sStart) + ", loop " + SndOk(_sLoop) + ", cut-off " + SndOk(_sCutoff) + ", land " + SndOk(_sStop) + ", low fuel " + SndOk(_sLow) + ", fail " + SndOk(_sFail) + ", emergency " + SndOk(_sEmergency) + ", dash " + SndOk(_sDash)
                    + " | exhaust at nozzles " + (_exNozzle ? "on (" + _nozPat.Count + " pack entries" + (_nozNote.Length > 0 ? "; " + _nozNote : "") + ")" : "off") + " | flames " + _flameNote);
                foreach (Agent a in Mission.Agents) Consider(a);
            }
            catch (Exception e) { _f.Fail("AfterStart", e); }
        }

        private static int SoundId(string name)
        {
            if (string.IsNullOrEmpty(name) || name == "-") return -1;
            try { return SoundEvent.GetEventIdFromString(name); } catch (Exception) { return -1; }
        }

        public override void OnAgentBuild(Agent agent, Banner banner)
        {
            if (_f.Off) return;
            try { Consider(agent); } catch (Exception e) { _f.Fail("OnAgentBuild", e); }
        }

        private static float FlightSkill(Agent a) {
            try {
                SkillObject skill = null;
                foreach (var sk in TaleWorlds.ObjectSystem.MBObjectManager.Instance.GetObjectTypeList<SkillObject>())
                    if (string.Equals(sk.StringId,"Aviation",StringComparison.OrdinalIgnoreCase) || string.Equals(sk.Name.ToString(),"Aviation",StringComparison.OrdinalIgnoreCase)) { skill=sk;break; }
                return Math.Max(0f, Math.Min(1f, a.Character.GetSkillValue(skill ?? DefaultSkills.Riding)/300f));
            } catch { return 0f; }
        }
        private static float FuelScale(Jet j) { return 1f - 0.30f*j.Aviation; }
        internal static void ApplyAirAim(Agent agent, AgentDrivenProperties props) {
            var b=Mission.Current?.GetMissionBehavior<JetpackBehavior>();
            if(b==null||agent==null||props==null||!b._jets.TryGetValue(agent.Index,out var j)||j.A!=agent||!j.Air)return;
            float scale=1f-0.30f*j.Aviation;
            props.WeaponMaxMovementAccuracyPenalty*=scale;
            props.WeaponMaxUnsteadyAccuracyPenalty*=scale;
        }
        private void Consider(Agent a)
        {
            if ((object)a == null || !a.IsHuman || _jets.ContainsKey(a.Index)) return;
            BasicCharacterObject c = a.Character;
            string troop = (object)c != null ? c.StringId : "";
            bool hero = false, playerChar = false;
            try { hero = (object)c != null && c.IsHero; playerChar = (object)c != null && c.IsPlayerCharacter; } catch (Exception) { }
            bool ok;
            if (_who == "all_wearers") ok = true;
            else
            {
                ok = JetMath.Any(_troops, troop);
                if (!ok && _who == "named") ok = JetMath.Any(_named, troop) || (_namedPlayer && (playerChar || a.IsMainAgent));
            }
            if (!ok) return;
            string item = null;
            Equipment eq = a.SpawnEquipment;
            if ((object)eq == null) return;
            for (int slot = (int)EquipmentIndex.Head; slot <= (int)EquipmentIndex.Cape && item == null; slot++)
            {
                EquipmentElement el = eq[(EquipmentIndex)slot];
                if (el.IsEmpty || (object)el.Item == null) continue;
                if (JetMath.Any(_items, el.Item.StringId)) item = el.Item.StringId;
            }
            if (item == null) item = Packs.ForAgent(a,eq);
            bool fromBattleSet = false;
            bool civSet = false; try { civSet = eq.IsCivilian; } catch (Exception) { }
            if (item == null && _townPackBattle && civSet && (playerChar || a.IsMainAgent)) {   // only a civilian-built agent (not arena / tournament / stealth gear)
                item = BattleSetPack(c); fromBattleSet = item != null; }   // gameplay_fixes_v1 jetpack_towns
            if (item == null) return;
            Jet j = new Jet();
            j.A = a; j.Aviation = FlightSkill(a); j.Fuel = _t.FuelMax; j.Name = troop + "#" + a.Index; j.FuelStep = 4; j.Hero = hero; j.Item = item;
            _jets[a.Index] = j;
            if (_jets.Count <= 40 || _debug) Log("jetpack agent " + j.Name + " (" + item + (fromBattleSet ? ", from the battle set: this mission was built from the civilian set" : "") + ")" + (a.IsMainAgent || playerChar ? " = PLAYER" : "") + (hero ? " [hero]" : ""));
            else if (_jets.Count == 41) Log("(more jetpack agents: not listed one by one; the perf line counts them)");
        }

        // gameplay_fixes_v1 jetpack_towns: in a mission built from the civilian set the player's battle set decides. Campaign only
        // (custom battles have no hero sets); "+battle set" in the agent line says where the pack came from.
        private string BattleSetPack(BasicCharacterObject c)
        {
            try
            {
                if (TaleWorlds.CampaignSystem.Campaign.Current == null) return null;
                TaleWorlds.CampaignSystem.CharacterObject co = c as TaleWorlds.CampaignSystem.CharacterObject;
                if ((object)co == null || !co.IsHero || (object)co.HeroObject == null) return null;
                Equipment eq = co.HeroObject.BattleEquipment;
                if ((object)eq == null) return null;
                for (int slot = (int)EquipmentIndex.Head; slot <= (int)EquipmentIndex.Cape; slot++)
                {
                    EquipmentElement el = eq[(EquipmentIndex)slot];
                    if (el.IsEmpty || (object)el.Item == null) continue;
                    if (JetMath.Any(_items, el.Item.StringId)) return el.Item.StringId;
                }
            }
            catch (Exception) { }
            return null;
        }

        // ------------------------------------------------------------------------------------------------------ gate
        private void Gate()
        {
            if (_gateDone) return;
            MissionMode mode = Mission.Mode;
            // gameplay_fixes_v1 jetpack_towns: the walk-around phase of a town / village / castle (StartUp) is judged too, not only Battle
            if (mode != MissionMode.Battle && !(mode == MissionMode.StartUp && _townFlight != "off")) return;
            _gateDone = true;
            string scene = "?";
            try { scene = Mission.SceneName ?? "?"; } catch (Exception) { }
            bool field = false, siege = false;
            try { field = Mission.IsFieldBattle; siege = Mission.IsSiegeBattle || Mission.IsSallyOutBattle; } catch (Exception) { }
            string blocked = null;
            for (int i = 0; i < _sceneBlock.Count; i++) if (JetMath.Glob(_sceneBlock[i], scene)) { blocked = _sceneBlock[i]; break; }
            string teamAi = SafeTeamAi();
            bool naval = teamAi == "NavalBattle";
            _aiHere = true; _peacefulOk = false;
            if (siege)
            {
                // gameplay_fixes_v1 jetpack_towns: sieges follow siege_flight (old rule: always off)
                if (_siegeFlight == "off") { _allowed = false; _gateNote = "OFF: siege battle (siege_flight = off)"; }
                else { _allowed = true; _aiHere = _siegeFlight == "all"; _gateNote = "ON: siege battle (siege_flight = " + _siegeFlight + "), scene " + scene; }
            }
            else if (!field && !naval && _townFlight != "off")
            {
                // gameplay_fixes_v1 jetpack_towns: town / village / castle walk-around, alley and tavern fights, arena, hideout
                string tb = null;
                for (int i = 0; i < _townBlock.Count; i++) if (JetMath.Glob(_townBlock[i], scene)) { tb = _townBlock[i]; break; }
                if (tb != null) { _allowed = false; _gateNote = "OFF: scene " + scene + " matches town_scene_block " + tb; }
                else
                {
                    _allowed = true; _aiHere = _townFlight == "all"; _peacefulOk = true;
                    _gateNote = "ON: non-field mission (town_flight = " + _townFlight + ", mode " + mode + ", team AI " + teamAi + "), scene " + scene;
                }
            }
            else if (blocked != null) { _allowed = false; _gateNote = "OFF: scene " + scene + " matches scene_block " + blocked; }
            else if (_fieldOnly && !field) { _allowed = false; _gateNote = "OFF: not a field battle (team AI " + teamAi + "; field_only = 1" + (naval ? ", naval" : "") + ")"; }
            else { _allowed = true; _gateNote = "ON: " + (field ? "field battle" : "battle (field_only = 0)") + ", scene " + scene; }
            CountSides();
            Log("flight " + _gateNote + " | jetpack agents " + _jets.Count + " (defender " + _wearSide[0] + ", attacker " + _wearSide[1] + ", heroes " + _heroesNow + ") | AI air cap defender " + _capSide[0] + ", attacker " + _capSide[1]);
            if (_selfTest && _allowed) { _selfNext = _time + 3f; Log("SELFTEST: starts in 3 s - each lift route in order gets one 2.5 s test climb to 3 m, measured; the first route that really holds the body up is kept"); }
        }

        private string SafeTeamAi() { try { return Mission.MissionTeamAIType.ToString(); } catch (Exception) { return "?"; } }

        private static int SideOf(Agent a)
        {
            try { if ((object)a.Team != null && a.Team.Side == BattleSideEnum.Attacker) return 1; } catch (Exception) { }
            return 0;
        }

        private void CountSides()
        {
            _wearSide[0] = _wearSide[1] = 0; _mountedNow = 0; _heroesNow = 0;
            foreach (Jet j in _jets.Values)
            {
                if ((object)j.A == null || !j.A.IsActive()) continue;
                j.Side = SideOf(j.A);
                if (!j.Player) _wearSide[j.Side]++;
                if ((object)j.A.MountAgent != null) _mountedNow++;
                if (j.Hero) _heroesNow++;
            }
            for (int k = 0; k < 2; k++) _capSide[k] = JetMath.SideCap(_wearSide[k], _aiMaxAir, _aiShare, _aiCap);
        }

        // ------------------------------------------------------------------------------------------------------ tick
        public override void OnMissionTick(float dt)
        {
            if (_f.Off || _cleaned) return;
            _sw.Reset(); _sw.Start();
            try
            {
                if (dt <= 0f) return;
                if (dt > 0.1f) dt = 0.1f;
                _time += dt; _lastDt = dt;
                Gate();
                Agent main = Mission.MainAgent;
                bool keyDown = false;
                try { keyDown = (_key != InputKey.Invalid && Input.IsKeyDown(_key)) || (_key2 != InputKey.Invalid && Input.IsKeyDown(_key2)); } catch (Exception) { }
                ReadJump();
                _dashKeyPressed = false;
                try { if (_dashKey != InputKey.Invalid && !Mission.IsOrderMenuOpen) _dashKeyPressed = Input.IsKeyPressed(_dashKey); } catch (Exception) { }
                if (_autopilot > 0) keyDown = Autopilot(keyDown, main);
                if (_time >= _nextEnemyScan) { _nextEnemyScan = _time + 1f; ScanEnemies(); CountSides(); }
                if (_selfTest && !_selfDone) SelfTestTick();
                SpeedProbeTick();
                AirProbeTick();
                int fxThisFrame = 0;
                Vec3 cam = Vec3.Zero;
                try { cam = Mission.Scene.LastFinalRenderCameraPosition; } catch (Exception) { if ((object)main != null) cam = main.Position; }
                _airSide[0] = _airSide[1] = 0;
                foreach (Jet j in _jets.Values) if (j.Air && !j.Player) _airSide[j.Side]++;
                int airNow = _airSide[0] + _airSide[1];
                if (airNow > _airMaxWin) _airMaxWin = airNow;
                _thinksThisFrame = 0;
                List<int> dead = null;
                _loopsNow = 0;
                Jet playerJet = null;
                foreach (Jet j in _jets.Values)
                {
                    Agent a = j.A;
                    if ((object)a == null || !a.IsActive()) { if (dead == null) dead = new List<int>(); dead.Add((object)j.A != null ? j.A.Index : -1); continue; }
                    j.Player = a.IsMainAgent && (object)a == (object)main && !a.IsAIControlled;
                    if (j.Player) playerJet = j;
                    if (j.Player && !_helloShown && _allowed && _route != 0) { _helloShown = true; Hud(_dbl ? "Jetpack ready: double-tap " + _jumpKeyName + " to ignite, hold " + _jumpKeyName + " to climb, let go to glide." + (_t.DashSpeed > 0f && _airDash == "double_tap" ? " Double-tap " + _jumpKeyName + " in the air to dash." : "") + (_key != InputKey.Invalid ? " (Holding " + _key + " works too.)" : "") : "Jetpack ready: hold " + _key + " to fly. Fuel " + F1(_t.FuelMax) + " s, recharges on the ground."); }
                    if (!j.Air) Ground(j, dt, keyDown);
                    else Fly(j, dt, keyDown, cam, ref fxThisFrame);
                }
                if (dead != null) foreach (int k in dead) { Jet dj; if (_jets.TryGetValue(k, out dj)) { FlamesOff(dj, true); if (dj.Igniting) { dj.Igniting = false; _nIgnAbort++; } } _jets.Remove(k); }
                FuelBarTick(playerJet);
                if (_debug && _time >= _nextLog) { _nextLog = _time + _logEvery; Summary(false); }
                if (_debug && _time >= _nextPerf) { if (_nextPerf > 0f && _jets.Count > 0) PerfLine(false); _nextPerf = _time + _perfEvery; }
            }
            catch (Exception e) { _f.Fail("OnMissionTick", e); ReleaseAll("error"); }
            finally
            {
                _sw.Stop();
                long t = _sw.ElapsedTicks;
                _perfTicks += t; _perfTicksAll += t; _perfFrames++; _perfFramesAll++;
                if (t > _perfMaxTicks) _perfMaxTicks = t;
                if (t > _perfMaxAll) _perfMaxAll = t;
            }
        }

        // teleport_fixed / visual are (also) applied here: the engine's fixed step, a different point in the frame than OnMissionTick.
        public override void OnFixedMissionTick(float fixedDt)
        {
            if (_f.Off || _cleaned) return;
            try
            {
                _fixedTicksWin++;
                foreach (Jet j in _jets.Values)
                {
                    if (!j.Air || !j.HasCmd || (object)j.A == null || !j.A.IsActive()) continue;
                    if (j.Route == R_TELEPORT_FIXED) j.A.TeleportToPosition(j.P);
                    else if (j.Route == R_VISUAL) SetVisualZ(j);
                }
            }
            catch (Exception e) { _f.Fail("OnFixedMissionTick", e); ReleaseAll("error"); }
        }

        // v2 forward lean of the drawn body (air_lean degrees at air_lean_speed m/s; 0 = off). The visuals frame is rebuilt upright from the
        // agent's facing every frame and then tilted, so nothing accumulates if the engine keeps our frame.
        public override void OnPreDisplayMissionTick(float dt)
        {
            if (_f.Off || _cleaned || Math.Abs(_lean) < 0.1f) return;
            try
            {
                foreach (Jet j in _jets.Values)
                {
                    if (!j.Air || (object)j.A == null || !j.A.IsActive()) continue;
                    Vec2 v = j.V;
                    float want = v.Length < 0.5f ? 0f : _lean * Math.Min(1f, v.Length / _leanSpeed);
                    j.LeanDeg = JetMath.Towards(j.LeanDeg, want, 45f * Math.Max(dt, 0.001f));
                    if (Math.Abs(j.LeanDeg) < 0.5f || v.Length < 0.5f) continue;
                    MBAgentVisuals vis = j.A.AgentVisuals;
                    if ((object)vis == null) continue;
                    MatrixFrame f = vis.GetGlobalFrame();
                    _leanChecks++;
                    if (f.rotation.u.z < 0.9995f) _leanHeld++;          // our tilt from the last frame was still there
                    Vec3 scale = f.rotation.GetScaleVector();
                    Vec2 face = f.rotation.f.AsVec2;
                    if (face.LengthSquared < 1e-4f) face = j.A.LookDirection.AsVec2;
                    if (face.LengthSquared < 1e-4f) continue;
                    face.Normalize();
                    Vec2 dir = v; dir.Normalize();
                    MatrixFrame g = MatrixFrame.Identity;
                    g.rotation.f = new Vec3(face.x, face.y, 0f, -1f);
                    g.rotation.u = new Vec3(0f, 0f, 1f, -1f);
                    g.rotation.s = Vec3.CrossProduct(g.rotation.f, g.rotation.u);
                    g.rotation.Orthonormalize();
                    Vec3 axis = new Vec3(dir.y, -dir.x, 0f, -1f);       // horizontal, right of the flight direction
                    float rad = -j.LeanDeg * (float)Math.PI / 180f;      // negative about "right" = top of the body forward
                    g.rotation.RotateAboutAnArbitraryVector(ref axis, rad);
                    g.rotation.ApplyScaleLocal(ref scale);
                    Vec3 hip = new Vec3(0f, 0f, 1f, -1f);
                    Vec3 pos = j.A.Position;
                    g.origin = pos + hip - g.rotation.u * (1f / Math.Max(0.01f, scale.z));   // pivot about the hips, not the feet
                    vis.SetFrame(ref g);
                    _leanSets++;
                }
            }
            catch (Exception e) { Log("WARN air_lean off for this battle (" + e.GetType().Name + " " + e.Message + ")"); _lean = 0f; }
        }

        private void ReadJump()
        {
            _jumpPressed = false; _jumpDown = false;
            if (!_dbl) return;
            try
            {
                IInputContext ic = Mission.InputManager;
                if (ic != null && !Mission.IsOrderMenuOpen)
                {
                    _jumpPressed = ic.IsGameKeyPressed(CombatHotKeyCategory.Jump);
                    _jumpDown = ic.IsGameKeyDown(CombatHotKeyCategory.Jump);
                }
            }
            catch (Exception) { }
        }

        // The stock MissionMainAgentController sets EventControlFlag.Jump in OnPreMissionTick when the Jump game key is pressed;
        // this behaviour's OnMissionTick runs after that and before the agent tick, so clearing the bit here cancels the stock jump.
        private void SuppressJump(Agent a)
        {
            try
            {
                Agent.EventControlFlag f = a.EventControlFlags;
                if ((f & Agent.EventControlFlag.Jump) != 0) { a.EventControlFlags = f & ~Agent.EventControlFlag.Jump; _jumpSuppressed++; }
            }
            catch (Exception) { }
        }

        private static void StockJump(Agent a)
        {
            try { a.EventControlFlags = a.EventControlFlags | Agent.EventControlFlag.Jump; } catch (Exception) { }
        }

        private void Ground(Jet j, float dt, bool keyDown)
        {
            Agent a = j.A;
            if (j.Igniting) { IgniteTick(j, dt); return; }
            if (j.PreRaised && _time - j.PreRaiseT > _dtWindow + 0.5f) { RestoreSpeed(j); }   // 1st tap without a 2nd: speed back
            j.GroundT += dt;
            if (j.LandCheck && _time - j.LandedAt >= 1f)
            {
                j.LandCheck = false;
                float dmg = j.LandHp - a.Health;
                if (dmg > 0.5f) _landDamage++;
                if (_debug || dmg > 0.5f) Log("landing check " + j.Name + ": health " + F1(j.LandHp) + " -> " + F1(a.Health) + (dmg > 0.5f ? " (LOST " + F1(dmg) + " within 1 s of landing - fall damage or a hit; see 'fall damage' counts)" : " (no damage)"));
            }
            if (j.GroundT >= _t.RechargeDelay && j.Fuel < _t.FuelMax)
            {
                j.Fuel = Math.Min(_t.FuelMax, j.Fuel + _t.RechargeRate * dt);
                if (j.Fuel >= _t.FuelMax && !j.FullAnnounced)
                {
                    j.FullAnnounced = true; j.FuelStep = 4; _recharged++;
                    Log("RECHARGED " + j.Name + " (fuel full " + F1(_t.FuelMax) + " s, " + F1(j.GroundT) + " s on the ground)");
                    if (j.Player && _hudState != 1) Hud("Jetpack recharged.");
                }
            }
            if (j.GroundT > 0.3f) { j.LastValid = a.Position; j.HasValid = true; }
            if (!_allowed || _route == 0 || !ModeOk()) return;   // gameplay_fixes_v1 jetpack_towns: was Mission.Mode != Battle
            if ((object)a.MountAgent != null || a.IsUsingGameObject) return;    // no flight while mounted (horses, speeders, walkers)
            if (j.Test) return;
            if (j.Player)
            {
                if (_dbl && _jumpPressed)
                {
                    float before = _tapT;
                    if (JetMath.SecondTap(ref _tapT, _time, _dtWindow))
                    {
                        if (j.Fuel >= _t.MinTakeoff)
                        {
                            float hNow = HeightNow(a);
                            j.Act = "double jump (2nd tap " + F2(_time - before) + " s after the 1st, " + (hNow > 0.15f ? "in the jump at " + F2(hNow) + " m" : "on the ground") + ")";
                            if (_suppressJump) SuppressJump(a);
                            j.Plan = 0; TakeOff(j); _takeoffP++; _dblTakeoffs++;
                        }
                        else { Hud("Jetpack fuel too low (" + Pct(j.Fuel) + ")."); PlaySnd(_sFail, a, ref _nFail); }
                        return;
                    }
                    else if (_preraiseOnTap) PreRaise(j, "1st tap");
                }
                if (keyDown && j.GroundT > 0.25f)
                {
                    if (j.Fuel >= _t.MinTakeoff) { j.Act = _autopilot == 1 ? "autopilot (key programme)" : "key " + _key; j.Plan = 0; TakeOff(j); _takeoffP++; }
                    else if (_time - j.NextThink > 3f) { j.NextThink = _time; Hud("Jetpack fuel too low (" + Pct(j.Fuel) + ")."); PlaySnd(_sFail, a, ref _nFail); }
                }
                return;
            }
            if (_aiMode == "off" || !a.IsAIControlled) return;
            if (!_aiHere) return;   // gameplay_fixes_v1 jetpack_towns: town_flight / siege_flight = player
            if (j.Hero && !_aiHeroes) return;
            if (_time < j.NextThink) return;
            if (_time < j.Cooldown || j.Fuel < _aiMinFuel || _airSide[j.Side] >= _capSide[j.Side] || j.GroundT < 1f) { j.NextThink = _time + _aiThink; return; }
            if (_thinksThisFrame >= _thinkBudget) { _deferredWin++; return; }     // spread decisions over frames
            _thinksThisFrame++; _thinksWin++;
            j.NextThink = _time + _aiThink * (0.8f + 0.4f * MBRandom.RandomFloat);
            j.Act = "AI";
            if (_bf ? ThinkBf(j) : Think(j)) _airSide[j.Side]++;
        }

        private float HeightNow(Agent a)
        {
            Vec3 p = a.Position; float g;
            Floor(p.AsVec2, p.z + 1f, out g);
            return p.z - g;
        }

        // ------------------------------------------------------------------------------------------------------ self test
        private void SelfTestTick()
        {
            if (!_allowed || _selfNext < 0f || _time < _selfNext) return;
            if (_routeDecided || _route == 0) { _selfDone = true; Log("SELFTEST RESULT: " + (_route == 0 ? "LIFT FAILED - no route held the body up" : "route " + RouteName(_route) + " kept (" + _routeNote + ")")); return; }
            Jet j = null;
            if (_selfJet >= 0) _jets.TryGetValue(_selfJet, out j);
            if (j == null || (object)j.A == null || !j.A.IsActive())
            {
                j = null;
                foreach (Jet x in _jets.Values) if ((object)x.A != null && x.A.IsActive() && x.Player) { j = x; break; }
                if (j == null) foreach (Jet x in _jets.Values) if ((object)x.A != null && x.A.IsActive() && (object)x.A.MountAgent == null) { j = x; break; }
                if (j == null) { _selfNext = _time + 2f; return; }
                _selfJet = j.A.Index;
                Log("SELFTEST agent " + j.Name + (j.Player ? " (player: keys are ignored during the test)" : ""));
            }
            if (j.Air) return;
            if ((object)j.A.MountAgent != null) return;
            if (_selfTrials > _order.Count * 2 + 2) { _selfDone = true; Log("SELFTEST stopped: too many trials without a verdict"); return; }
            _selfTrials++;
            j.Fuel = _t.FuelMax; j.Test = true; j.Plan = 4; j.Act = "self test (" + RouteName(_route) + ")";
            TakeOff(j);
            _selfNext = _time + 1.5f;   // next trial at the earliest 1.5 s after this one lands (checked when on the ground again)
        }

        // ------------------------------------------------------------------------------------------------------ AI
        private void ScanEnemies()
        {
            _enemyScratch.Clear();
            foreach (Agent a in Mission.Agents) if ((object)a != null && a.IsHuman && a.IsActive() && (object)a.Team != null) _enemyScratch.Add(a);
        }

        private Agent NearestEnemy(Agent me, float maxDist)
        {
            Agent best = null; float bd = maxDist * maxDist;
            Vec2 p = me.Position.AsVec2;
            for (int i = 0; i < _enemyScratch.Count; i++)
            {
                Agent o = _enemyScratch[i];
                if (!o.IsActive() || (object)o.Team == null || (object)me.Team == null || !me.Team.IsEnemyOf(o.Team)) continue;
                float d = (o.Position.AsVec2 - p).LengthSquared;
                if (d < bd) { bd = d; best = o; }
            }
            return best;
        }

        private bool Think(Jet j)
        {
            Agent a = j.A;
            Agent tgt = null;
            try { tgt = a.GetTargetAgent(); } catch (Exception) { }
            if ((object)tgt == null || !tgt.IsActive()) tgt = NearestEnemy(a, Math.Max(_aiHoverRange, _aiHopMax) + 10f);
            bool ranged = false;
            try { ranged = a.HasRangedWeapon(true); } catch (Exception) { }
            Vec2 me = a.Position.AsVec2;
            float tdist = (object)tgt != null ? (tgt.Position.AsVec2 - me).Length : 1e9f;
            bool wantHover = ranged && (_aiMode == "hover" || _aiMode == "mixed");
            bool wantHop = _aiMode == "hop" || (_aiMode == "mixed" && !ranged);
            if (wantHover && (object)tgt != null && tdist >= _aiHoverMin && tdist <= _aiHoverRange && MBRandom.RandomFloat < _aiHoverChance)
            {
                if (Blocked(a.Position + new Vec3(0f,0f,1.6f,-1f), a.Position + new Vec3(0f,0f,2.1f + _aiHoverHeight,-1f))) { _hopRejected++; return false; }
                j.Plan = 2; j.HopLen = 0f; j.HoverLeft = _aiHoverTime; j.HoverFloor = a.Position.z;
                TakeOff(j); _takeoffAI++; _hovers++;
                Log("AI HOVER " + j.Name + ": target " + ((object)tgt.Character != null ? tgt.Character.StringId : "?") + " at " + F1(tdist) + " m, rise to " + F1(_aiHoverHeight) + " m for " + F1(_aiHoverTime) + " s, fuel " + F1(j.Fuel));
                return true;
            }
            if (!wantHop || MBRandom.RandomFloat >= _aiHopChance) return false;
            Vec2 dest = Vec2.Zero; bool have = false; string why = "";
            if (!ranged && (object)tgt != null && tdist >= _aiHopMin && tdist <= _aiHopMax)
            {
                Vec2 dir = tgt.Position.AsVec2 - me; dir.Normalize();
                dest = tgt.Position.AsVec2 - dir * 1.5f; have = true; why = "to melee target " + ((object)tgt.Character != null ? tgt.Character.StringId : "?");
            }
            else
            {
                try
                {
                    if (!a.IsAIAtMoveDestination())
                    {
                        WorldPosition wp = a.GetAIMoveDestination();
                        Vec2 d = wp.AsVec2;
                        float dl = (d - me).Length;
                        if (dl >= _aiHopMin && dl < 1000f)
                        {
                            Vec2 dir = d - me; dir.Normalize();
                            dest = me + dir * Math.Min(dl, _aiHopMax); have = true; why = "along its move order (" + F1(dl) + " m to go)";
                        }
                    }
                }
                catch (Exception) { }
            }
            if (!have) return false;
            string bad = CheckHop(a, dest);
            if (bad != null) { _hopRejected++; if (_debug) Log("hop rejected " + j.Name + ": " + bad); return false; }
            j.Plan = 1; j.HopTo = dest; j.HopLen = (dest - me).Length; j.HopH = Math.Min(_aiHopHeight, _t.MaxHeight); j.HopStartT = _time;
            TakeOff(j); _takeoffAI++; _hops++;
            Log("AI HOP " + j.Name + " " + why + ": " + F1(j.HopLen) + " m, peak " + F1(j.HopH) + " m, fuel " + F1(j.Fuel));
            return true;
        }

        // v2 battlefront AI: boost-leaps toward firing positions (ranged) or onto melee targets, sideways hops between positions,
        // backing off when an enemy is too close, a leap whenever the straight ground path to the goal is blocked at chest height.
        private bool ThinkBf(Jet j)
        {
            Agent a = j.A;
            Agent tgt = null;
            try { tgt = a.GetTargetAgent(); } catch (Exception) { }
            if ((object)tgt == null || !tgt.IsActive()) tgt = NearestEnemy(a, Math.Max(_aiFireMax, _aiHopMax) + 15f);
            bool ranged = false;
            try { ranged = a.HasRangedWeapon(true); } catch (Exception) { }
            bool allowHover = ranged && (_aiMode == "hover" || _aiMode == "mixed");
            Vec2 me = a.Position.AsVec2;
            bool hasT = (object)tgt != null;
            Vec2 tp = hasT ? tgt.Position.AsVec2 : me;
            float tdist = hasT ? (tp - me).Length : 1e9f;
            Vec2 toT = tp - me;
            if (toT.LengthSquared > 1e-4f) toT.Normalize(); else toT = new Vec2(0f, 1f);
            string tname = hasT && (object)tgt.Character != null ? tgt.Character.StringId : "?";
            if (allowHover && hasT && tdist >= _aiHoverMin && tdist <= _aiHoverRange && MBRandom.RandomFloat < _aiHoverChance * 0.5f)
            {
                if (Blocked(a.Position + new Vec3(0f,0f,1.6f,-1f), a.Position + new Vec3(0f,0f,2.1f + _aiHoverHeight,-1f))) { _hopRejected++; return false; }
                j.Plan = 2; j.HopLen = 0f; j.HoverLeft = _aiHoverTime; j.HoverFloor = a.Position.z;
                TakeOff(j); _takeoffAI++; _hovers++;
                Log("AI HOVER " + j.Name + ": target " + tname + " at " + F1(tdist) + " m, boost to " + F1(_aiHoverHeight) + " m for " + F1(_aiHoverTime) + " s, fuel " + F1(j.Fuel));
                return true;
            }
            bool allowLeap = !ranged || _aiMode == "hop" || _aiMode == "mixed";
            if (!allowLeap) return false;
            Vec2 dest = Vec2.Zero; bool have = false; string why = "";
            if (hasT && !ranged && tdist >= _aiHopMin * 0.6f && tdist <= _aiHopMax + 10f)
            {
                dest = tp - toT * 1.5f;
                if ((dest - me).Length > _aiHopMax) dest = me + toT * _aiHopMax;
                have = true; why = "onto melee target " + tname + " (" + F1(tdist) + " m)";
            }
            else if (hasT && ranged && tdist > _aiFireMax && tdist < _aiFireMax + _aiHopMax)
            {
                float go = Math.Min(_aiHopMax, tdist - _aiFireRange);
                Vec2 side = new Vec2(toT.y, -toT.x) * ((MBRandom.RandomFloat - 0.5f) * 8f);
                dest = me + toT * go + side;
                have = true; why = "to a firing position " + F1(_aiFireRange) + " m from " + tname + " (" + F1(tdist) + " m away)";
            }
            else if (hasT && ranged && tdist < _aiFireMin)
            {
                Vec2 side = new Vec2(toT.y, -toT.x) * ((MBRandom.RandomFloat - 0.5f) * 6f);
                dest = me - toT * _aiReposition + side;
                have = true; why = "backing off from " + tname + " (" + F1(tdist) + " m)";
            }
            else if (hasT && ranged && tdist <= _aiFireMax && MBRandom.RandomFloat < 0.5f)
            {
                Vec2 side = new Vec2(toT.y, -toT.x) * (MBRandom.RandomFloat < 0.5f ? -1f : 1f);
                dest = me + side * _aiReposition + toT * (tdist > _aiFireRange ? 4f : -4f);
                have = true; why = "repositioning sideways (" + tname + " at " + F1(tdist) + " m)";
            }
            if (!have)
            {
                try
                {
                    if (!a.IsAIAtMoveDestination())
                    {
                        Vec2 d = a.GetAIMoveDestination().AsVec2;
                        float dl = (d - me).Length;
                        if (dl >= _aiHopMin && dl < 1000f)
                        {
                            Vec2 dir = d - me; dir.Normalize();
                            dest = me + dir * Math.Min(dl, _aiHopMax); have = true; why = "along its move order (" + F1(dl) + " m to go)";
                        }
                    }
                }
                catch (Exception) { }
            }
            if (!have) return false;
            float len = (dest - me).Length;
            Vec3 chest = a.Position + new Vec3(0f, 0f, 1.0f, -1f);
            Vec3 dchest = new Vec3(dest.x, dest.y, a.Position.z + 1.0f, -1f);
            bool over = len > 2f && Blocked(chest, dchest);
            if (len < _aiHopMin * 0.6f && !over) return false;
            if (!over && MBRandom.RandomFloat >= _aiHopChance) return false;
            string bad = CheckHop(a, dest);
            if (bad != null) { _hopRejected++; if (_debug) Log("leap rejected " + j.Name + ": " + bad); return false; }
            j.Plan = 1; j.HopTo = dest; j.HopLen = len; j.HopH = Math.Min(_aiHopHeight, _t.MaxHeight); j.HopStartT = _time;
            j.HopHovered = false; j.HopHoverLeft = ranged ? _aiHopHover : 0f;
            TakeOff(j); _takeoffAI++; _hops++;
            Log("AI LEAP " + j.Name + " " + why + (over ? " - over an obstacle on the ground path" : "") + ": " + F1(len) + " m at up to " + F1(_aiHopSpeed) + " m/s, peak " + F1(j.HopH) + " m" + (j.HopHoverLeft > 0f ? ", hover " + F1(j.HopHoverLeft) + " s at the top" : "") + ", fuel " + F1(j.Fuel));
            return true;
        }

        // null = the hop is safe: landing on navmesh inside the boundary, nothing solid along the arc.
        private string CheckHop(Agent a, Vec2 dest)
        {
            if (!Mission.IsPositionInsideBoundaries(dest)) return "landing outside the battle boundary";
            float gz; bool nav = Floor(dest, a.Position.z + _aiHopHeight + 2f, out gz);
            if (!nav) return "no navmesh at the landing point";
            Vec3 from = a.Position + new Vec3(0f, 0f, 1.6f, -1f);
            Vec3 top = a.Position + new Vec3(0f, 0f, _aiHopHeight + 1f, -1f);
            Vec3 land = new Vec3(dest.x, dest.y, gz + _aiHopHeight + 1f, -1f);
            if (Blocked(from, top)) return "something above";
            if (Blocked(top, land)) return "something in the way at hop height";
            if (gz - a.Position.z > _aiHopHeight - 1f) return "ledge above reachable arc";
            Vec3 feet = new Vec3(dest.x, dest.y, gz + 0.35f, -1f);
            if (Blocked(land, feet)) return "blocked descent";
            for (int i = 0; i < 4; i++) {
                Vec2 edge = dest + new Vec2(i == 0 ? .45f : i == 1 ? -.45f : 0f,
                                            i == 2 ? .45f : i == 3 ? -.45f : 0f);
                float ground;
                if (!Mission.IsPositionInsideBoundaries(edge) || !Floor(edge, gz + 1f, out ground)
                    || Math.Abs(ground - gz) > .55f) return "unsafe landing edge";
            }
            return null;
        }

        private bool Blocked(Vec3 p, Vec3 q)
        {
            _raysWin++;
            try
            {
                float dist; WeakGameEntity ent;
                return Mission.Scene.RayCastForClosestEntityOrTerrain(p, q, out dist, out ent, 0.1f, BodyFlags.CommonCollisionExcludeFlags);
            }
            catch (Exception) { return false; }
        }

        // Floor under (xy) seen from height fromZ: physics ground, raised to the navmesh where one is found. Returns true when
        // there is navmesh at that spot (a place an agent can stand and walk off).
        private bool Floor(Vec2 xy, float fromZ, out float z)
        {
            bool solid;
            return Floor(xy, fromZ, out z, out solid);
        }

        // A missing navigation polygon is not the same as missing collision ground.
        private bool Floor(Vec2 xy, float fromZ, out float z, out bool solid)
        {
            _floorsWin++;
            Scene sc = Mission.Scene;
            float g = fromZ - 50f;
            solid = false; try { g = sc.GetGroundHeightAtPosition(new Vec3(xy.x, xy.y, fromZ, -1f), BodyFlags.CommonCollisionExcludeFlags); solid = !float.IsNaN(g) && !float.IsInfinity(g) && g <= fromZ + 0.5f && g >= fromZ - 400f; } catch (Exception) { }
            if (float.IsNaN(g) || float.IsInfinity(g) || g > fromZ + 0.5f || g < fromZ - 400f) { try { g = sc.GetTerrainHeight(xy, true); solid = !float.IsNaN(g) && !float.IsInfinity(g) && g <= fromZ + 0.5f && g >= fromZ - 400f; } catch (Exception) { solid = false; } }
            z = g;
            try
            {
                WorldPosition wp = new WorldPosition(sc, new Vec3(xy.x, xy.y, g + 0.5f, -1f));
                if (wp.GetNavMesh() != UIntPtr.Zero)
                {
                    float nz = wp.GetNavMeshZ();
                    if (Math.Abs(nz - g) < 1.5f) { z = Math.Max(g, nz); return true; }
                }
            }
            catch (Exception) { }
            return false;
        }

        // ------------------------------------------------------------------------------------------------------ flight
        private void TakeOff(Jet j)
        {
            Agent a = j.A;
            if (!j.Ignited && _igniteSec > 0f && (j.Player || _igniteAI) && j.Plan != 4 && HeightNow(a) < 0.25f) { StartIgnite(j); return; }
            j.Ignited = false;
            j.AirFixFrames = 0; j.AirFixOn = false; j.LowBeeped = false; j.ThrustSince = -1f; j.PreChecked = false; j.LandHard = false;
            if (!j.NozTried) { j.NozTried = true; NozzleFor(j); }
            j.Air = true; j.Aviation = FlightSkill(a); try {a.UpdateAgentProperties();} catch {} j.AirT = 0f; j.GroundT = 0f; j.P = a.Position; j.TakeoffZ = a.Position.z; j.MaxH = 0f; j.NoFootT = 0f; j.ForceDown = false;
            j.MaxA = 0f; j.MaxV = -1f; j.Samples = 0; j.Frames = 0; j.HasMeas = false; j.VzMeas = 0f; j.VMeas = Vec2.Zero; j.NoGravOn = false; j.NeedNoGrav = false;
            j.V = Vec2.Zero;
            try { j.V = a.GetCurrentVelocity(); } catch (Exception) { }
            j.Vz = _t.Kick; j.Route = _route; j.HasCmd = false; j.FullAnnounced = false; j.AirShots = 0;
            j.DashT = 0f; j.TelT = 0f; j.HSpdMax = 0f; j.LeanDeg = 0f; j.PoseLost = 0; j.PoseSets = 0; j.InputCleared = false; j.LastAirTap = -100f;
            j.Tracked = false;
            j.Tracked = _telemetry && (j.Player || TrackedAI() < _telAI);
            if (_t.KickFwd > 0f && j.Plan != 2 && j.Plan != 4)
            {
                Vec2 kd = KickDir(j);
                if (kd.LengthSquared > 0.01f) j.V = j.V + kd * _t.KickFwd;
            }
            float hNow = HeightNow(a);
            j.IntH = Math.Max(0f, hNow);
            if (IsForce(j.Route))
            {
                if (hNow < 0.15f) StockJump(a);                  // leave the ground with the engine's own jump
                if (j.Route == R_ACCEL_NOGRAV) j.NeedNoGrav = true;  // gravity off once airborne (keeps the jump's velocity)
            }
            else if (j.Route != R_VISUAL)
            {
                a.SetExcludedFromGravity(true, false);
                bool codeMove = j.Route == R_TELEPORT || j.Route == R_TELEPORT_FIXED;
                if (_airSpeedLimit >= 0f && codeMove && (!j.Player || _playerSteer != "native"))
                {
                    try { a.SetMaximumSpeedLimit(_airSpeedLimit, false); j.SpeedCapped = true; } catch (Exception) { }
                }
                if (j.Route == R_TARGETZ) MoveStart(j);   // v2_fix1: the x/y route's engine state (raised speed, caps)
            }
            if (!_routeDecided && _probeJet < 0) { _probeJet = a.Index; _probe.Reset(); }
            Pose(j, j.V.Length);
            Puff(j);
            PlaySnd(_sStart, a, ref _nLaunch);
            Log("TAKEOFF " + (j.Player ? "PLAYER " : j.Test ? "TEST " : "AI ") + j.Name + " route " + RouteName(j.Route) + (_routeDecided ? "" : " (probing)") + ", air move " + MoveName(_move) + (_moveDecided ? "" : " (measuring)") + (j.Route == R_TARGETZ ? " (engine top speed before " + F1(j.BaseLimit) + " m/s" + (j.DpSet ? ", raised x" + F1(_speedMult) : "") + ")" : "") + " fuel " + F1(j.Fuel) + " at " + V(a.Position) + ", height " + F2(hNow) + " m, kick up " + F1(j.Vz) + " m/s, start speed " + F1(j.V.Length) + " m/s | activation: " + j.Act + (j.IgnAct.Length > 0 ? " | " + j.IgnAct : ""));
            j.IgnAct = "";
            if (j.Player && _hudState != 1) Hud("Jetpack: " + Bar(j.Fuel));
        }

        // ================================================================================================== v3
        private void PlaySnd(int id, Agent a, ref int counter)
        {
            if (id < 0 || (object)a == null) return;
            try { Mission.MakeSound(id, a.Position, false, true, a.Index, -1); counter++; } catch (Exception) { }
        }
        private static string SndOk(int id) { return id >= 0 ? "ok" : "-"; }

        // the raise written while the agent still stands: the engine recomputes the top speed only for a grounded agent (fix2 X0 log)
        private void PreRaise(Jet j, string why)
        {
            Agent a = j.A;
            if (j.PreRaised || !_ignitePreraise || _route != R_TARGETZ || (_move != M_TARGET && _move != M_SPEED) || _raiseMethod == RM_NONE) return;
            if (j.Fuel < _t.MinTakeoff || (object)a.MountAgent != null || a.IsUsingGameObject || j.Test) return;
            j.IgnTop0 = NativeTop(a);
            RaiseSpeed(j);
            j.PreRaised = j.DpSet || j.LimitMult; j.PreRaiseT = _time;
            if (j.PreRaised && _debug) Log("pre-raise " + j.Name + " (" + why + "): engine top speed " + F2(j.IgnTop0) + " m/s, written x" + F1(_speedMult));
        }

        private void StartIgnite(Jet j)
        {
            Agent a = j.A;
            j.Igniting = true; j.IgniteT = 0f; j.IgniteFrames = 0; _ignitions++;
            if (!j.PreRaised) PreRaise(j, "ignition");
            if (j.Player && _suppressJump) SuppressJump(a);
            PlaySnd(_sIgnite, a, ref _nIgnite);
            if (_animKit && _kTakeOk)
            {
                try { a.SetActionChannel(_actChannel, ref _kTake, true); j.ActionOn = true; _kTakeSets++; } catch (Exception) { }
            }
            Puff(j);
        }

        private void IgniteTick(Jet j, float dt)
        {
            Agent a = j.A;
            j.IgniteT += dt; j.IgniteFrames++;
            if (j.Player && _suppressJump) SuppressJump(a);
            if ((object)a.MountAgent != null || a.IsUsingGameObject || !_allowed || _route == 0 || !ModeOk())
            {
                j.Igniting = false; _nIgnAbort++; RestoreSpeed(j); PoseOff(j);
                Log("IGNITE aborted " + j.Name + " (mounted / using an object / flight off)");
                return;
            }
            if (j.IgniteT < _igniteSec || j.IgniteFrames < _igniteFrames) return;
            j.IgnTopLift = NativeTop(a);
            j.Igniting = false; j.Ignited = true;
            float h = HeightNow(a);
            bool up = j.PreRaised && j.IgnTop0 > 0.5f && j.IgnTopLift >= j.IgnTop0 * 1.15f;
            if (j.PreRaised) { if (up) _nPreGround++; else _nPreGroundNo++; }
            j.IgnAct = "ignite " + F2(j.IgniteT) + " s / " + j.IgniteFrames + " frames on the ground (height at lift " + F2(h) + " m)"
                + (j.PreRaised ? ", pre-raise: engine top speed " + F2(j.IgnTop0) + " -> " + F2(j.IgnTopLift) + " m/s " + (up ? "RAISED ON THE GROUND" : "NOT raised on the ground") : ", no pre-raise (air move " + MoveName(_move) + ")");
            TakeOff(j);
        }

        private static int AirFixId(string n)
        {
            switch ((n ?? "").Trim().ToLowerInvariant())
            {
                case "none": return AF_NONE;
                case "update": return AF_UPDATE;
                case "limit": return AF_LIMIT;
                case "gravity": return AF_GRAVITY;
                case "rewrite": return AF_REWRITE;
                default: return -1;     // auto: the air probe decides
            }
        }
        private static string AirFixName(int m)
        {
            return m == AF_UPDATE ? "update" : m == AF_LIMIT ? "limit" : m == AF_GRAVITY ? "gravity" : m == AF_REWRITE ? "rewrite" : m == AF_NONE ? "console" : "auto";
        }

        // applied every airborne frame on the target / speed routes while the raise is written (air_speed_fix, or what the air probe found)
        private void AirFix(Jet j)
        {
            if (_airFixMode <= 0 || !j.DpSet || (!_aqDone && _aqJet == j.A.Index)) return;
            j.AirFixFrames++;
            Agent a = j.A;
            try
            {
                if (_airFixMode == AF_UPDATE) { if (j.AirFixFrames % _airFixEvery == 0) a.UpdateCustomDrivenProperties(); }
                else if (_airFixMode == AF_REWRITE) { if (j.AirFixFrames % _airFixEvery == 0) ApplySpeed(j); }
                else if (_airFixMode == AF_LIMIT) { if (!j.AirFixOn && j.MoveOn == M_TARGET) { a.SetMaximumSpeedLimit(Math.Max(1f, j.BaseLimit) * _speedMult, false); j.AirFixOn = true; j.SpeedCapped = true; } }
                else if (_airFixMode == AF_GRAVITY) { if (j.AirFixFrames == 2) a.SetExcludedFromGravity(false, false); else if (j.AirFixFrames == 3) a.SetExcludedFromGravity(true, false); }
            }
            catch (Exception) { }
        }

        // ---- v3 AIRPROBE: which write makes the engine raise the top speed of an agent that is ALREADY lifted? x2 from the base, 6 frames
        private void AirProbeWrite(Agent a, float k)
        {
            a.SetAgentDrivenPropertyValueFromConsole(DrivenProperty.MaxSpeedMultiplier, _aqBaseMax * k);
            a.SetAgentDrivenPropertyValueFromConsole(DrivenProperty.CombatMaxSpeedMultiplier, _aqBaseCombat * k);
            a.UpdateCustomDrivenProperties();
        }
        private void AirProbeTick()
        {
            if (!_airProbeOn || _aqDone || !_allowed || _route != R_TARGETZ) return;
            Jet j = null;
            if (_aqJet >= 0)
            {
                _jets.TryGetValue(_aqJet, out j);
                if (j == null || !j.Air || (object)j.A == null || !j.A.IsActive()) { _aqJet = -1; AirProbeFinish("interrupted (the flyer landed or left after " + _aqIdx + " of 5 variants: " + _aqRes + ") - tried again on the next flight", j, false); return; }
            }
            else
            {
                foreach (Jet x in _jets.Values)
                    if (x.Air && x.Player && !x.Test && x.Route == R_TARGETZ && x.MoveOn != M_SPEED && x.AirT > 1.0f && (object)x.A != null && x.A.IsActive() && HeightNow(x.A) >= 2.5f) { j = x; break; }
                if (j == null) return;
                _aqJet = j.A.Index; _aqIdx = 0; _aqPhase = 0; _aqFr = 0; _aqRes = "";
                Agent a0 = j.A;
                try
                {
                    _aqBaseMax = j.DpSet ? j.DpMax : a0.GetAgentDrivenPropertyValue(DrivenProperty.MaxSpeedMultiplier);
                    _aqBaseCombat = j.DpSet ? j.DpCombat : a0.GetAgentDrivenPropertyValue(DrivenProperty.CombatMaxSpeedMultiplier);
                }
                catch (Exception) { }
                _aqBaseTop = j.BaseLimit > 0.5f ? j.BaseLimit : (_spBaseTop > 0.5f ? _spBaseTop : NativeTop(a0));
                Log("AIRPROBE start on " + j.Name + " (airborne " + F2(j.AirT) + " s, " + F1(HeightNow(a0)) + " m up, air move " + MoveName(j.MoveOn) + "): engine top speed now " + F2(NativeTop(a0)) + " m/s, ground base " + F2(_aqBaseTop) + " m/s, MaxSpeedMultiplier base " + F3(_aqBaseMax) + ", Combat " + F3(_aqBaseCombat)
                    + " | 5 variants, each: back to the base, 6 frames, write x2, 6 frames, read: console | console + UpdateCustomDrivenProperties every frame | console + SetMaximumSpeedLimit(base top x2, false) | console + gravity on for 1 frame | console rewritten every frame");
            }
            Agent a = j.A;
            if (_aqIdx >= 5) { AirProbeFinish(null, j, true); return; }
            try
            {
                if (_aqPhase == 0)
                {
                    AirProbeWrite(a, 1f);
                    a.SetMaximumSpeedLimit(-1f, false);
                    _aqPhase = 1; _aqFr = 0; return;
                }
                _aqFr++;
                if (_aqPhase == 1)
                {
                    if (_aqFr < 6) return;
                    _aqT0 = NativeTop(a);
                    AirProbeWrite(a, 2f);
                    if (_aqIdx == AF_LIMIT) a.SetMaximumSpeedLimit(_aqBaseTop * 2f, false);
                    if (_aqIdx == AF_GRAVITY) a.SetExcludedFromGravity(false, false);
                    _aqPhase = 2; _aqFr = 0; return;
                }
                if (_aqIdx == AF_GRAVITY && _aqFr == 1) a.SetExcludedFromGravity(true, false);
                if (_aqIdx == AF_UPDATE) a.UpdateCustomDrivenProperties();
                if (_aqIdx == AF_REWRITE) AirProbeWrite(a, 2f);
                if (_aqFr < 6) return;
                float top = NativeTop(a);
                bool ok = top >= Math.Max(_aqT0, _aqBaseTop) * 1.15f;
                Log("AIRPROBE " + AirFixName(_aqIdx) + " x2 (in the air, " + F1(HeightNow(a)) + " m): wrote MaxSpeedMultiplier " + F3(_aqBaseMax) + " -> " + F3(_aqBaseMax * 2f) + (_aqIdx == AF_LIMIT ? " + SetMaximumSpeedLimit(" + F2(_aqBaseTop * 2f) + ", false)" : _aqIdx == AF_GRAVITY ? " + gravity on for 1 frame" : _aqIdx == AF_UPDATE ? " + UpdateCustomDrivenProperties x6" : _aqIdx == AF_REWRITE ? " rewritten x6" : "")
                    + " | engine top speed before " + F2(_aqT0) + " m/s | " + SpeedReadBack(a) + " | " + (ok ? "RAISED IN THE AIR (" + F2(_aqT0) + " -> " + F2(top) + " m/s)" : "NOT raised"));
                _aqRes += (_aqRes.Length > 0 ? ", " : "") + AirFixName(_aqIdx) + " " + F2(top);
                if (ok && _aqOk < 0) _aqOk = _aqIdx;
                _aqIdx++; _aqPhase = 0; _aqFr = 0;
            }
            catch (Exception e) { AirProbeFinish("failed (" + e.GetType().Name + " " + e.Message + ")", j, true); }
        }
        private void AirProbeFinish(string interrupted, Jet j, bool final)
        {
            if (j != null && (object)j.A != null && j.A.IsActive())
            {
                try
                {
                    j.A.SetMaximumSpeedLimit(-1f, false);
                    if (j.Air && j.DpSet) ApplySpeed(j);
                    else if (j.Air || !j.DpSet) AirProbeWrite(j.A, 1f);
                    if (j.Air) j.A.SetExcludedFromGravity(true, false);
                }
                catch (Exception) { }
            }
            _aqJet = -1;
            if (interrupted != null) { Log("AIRPROBE " + interrupted); if (!final) return; }
            _aqDone = true;
            if (_airFixMode < 0)
            {
                if (_aqOk >= 0) _airFixMode = _aqOk;
                _aqNote = _aqOk >= 0 ? "air speed fix " + AirFixName(_aqOk) + " (raised the top speed of a lifted agent)" : "NO variant raised the top speed of a lifted agent (" + _aqRes + ")";
            }
            else _aqNote = "air speed fix " + AirFixName(_airFixMode) + " (set in sw_jetpack.txt); probe: " + (_aqOk >= 0 ? AirFixName(_aqOk) + " raised it" : "nothing raised it") + " (" + _aqRes + ")";
            Log("AIRPROBE RESULT: " + _aqNote + (_aqOk < 0 ? " - the ground pre-raise at ignition is then the only way (see AIR RAISE HELD / LOST); flights without it are capped to the engine's measured air speed" : ""));
        }

        // ---- v3 kit animations
        private void PrepareKit()
        {
            if (!_animKit) { _animNote = "stock pose (air_anim = stock)"; return; }
            bool r = TryAct("act_sw_jet_hover_rifle", out _kHovR), p = TryAct("act_sw_jet_hover_pistol", out _kHovP), sb = TryAct("act_sw_jet_hover_saber", out _kHovS);
            _kFallOk = TryAct("act_sw_jet_fall", out _kFall);
            _kTakeOk = TryAct("act_sw_jet_takeoff", out _kTake);
            bool ls = TryAct("act_sw_jet_land_soft", out _kLandS), lh = TryAct("act_sw_jet_land_hard", out _kLandH);
            _kLandOk = ls && lh;
            _kOk = r && p && sb;
            if (!_kOk) _animNote = "air_anim = kit but act_sw_jet_hover_rifle/pistol/saber " + (r ? "" : "rifle ") + (p ? "" : "pistol ") + (sb ? "" : "saber ") + "NOT FOUND (anim layer not installed?) - stock pose " + PoseText();
            else _animNote = "KIT clips: hover rifle / pistol / saber" + (_kFallOk ? ", fall from " + F1(_fallSpeed) + " m/s down" : ", fall MISSING") + (_kTakeOk ? ", take-off at ignition" : ", take-off MISSING") + (_kLandOk ? ", land soft / hard (hard from " + F1(_landHardSpeed) + " m/s or empty)" : ", landing MISSING") + " on channel " + _actChannel;
        }

        private int WeaponKind(Agent a)
        {
            try
            {
                EquipmentIndex i = a.GetPrimaryWieldedItemIndex();
                if (i == EquipmentIndex.None) return 0;
                MissionWeapon w = a.Equipment[i];
                if (w.IsEmpty || (object)w.Item == null) return 0;
                string id = w.Item.StringId;
                if (JetMath.Any(_saberPat, id)) return 2;
                if (JetMath.Any(_pistolPat, id)) return 1;
            }
            catch (Exception) { }
            return 0;
        }

        // ---- v3 nozzles + flames
        private void NozzleFor(Jet j)
        {
            j.NozOk = false;
            for (int i = 0; i < _nozPat.Count; i++)
                if (JetMath.Glob(_nozPat[i], j.Item)) { j.Noz = _nozPos[i]; j.NozOk = true; return; }
        }

        // a frame at the nozzles' midpoint (side = 0) or at one nozzle (side -1 / +1), upright, facing the drawn body's facing; u points DOWN
        // for the particle frame (as PackFrame), up for the flame entity (flip = true)
        private bool NozzleFrame(Jet j, float side, bool flip, out MatrixFrame fr)
        {
            fr = MatrixFrame.Identity;
            if (!j.NozOk) return false;
            try
            {
                MBAgentVisuals vis = j.A.AgentVisuals;
                if ((object)vis == null) return false;
                MatrixFrame body = vis.GetGlobalFrame();
                Vec3 o = body.origin + body.rotation.s * (side * j.Noz.x) + body.rotation.f * j.Noz.y + body.rotation.u * j.Noz.z;
                Vec3 f = body.rotation.f; f.z = 0f;
                if (f.LengthSquared < 1e-6f) return false;
                f.Normalize();
                fr.origin = o;
                fr.rotation.f = f;
                fr.rotation.u = new Vec3(0f, 0f, flip ? 1f : -1f, -1f);
                fr.rotation.s = Vec3.CrossProduct(fr.rotation.f, fr.rotation.u);
                fr.rotation.Orthonormalize();
                return true;
            }
            catch (Exception) { return false; }
        }

        private MatrixFrame PackFrameJ(Jet j)
        {
            MatrixFrame fr;
            if (_exNozzle && NozzleFrame(j, 0f, false, out fr)) return fr;
            return PackFrame(j.A);
        }

        private void CheckFlames()
        {
            if (_flMesh.Count == 0) { _flameNote = "off (flame_meshes = -)"; return; }
            List<string> st = new List<string>();
            for (int i = 0; i < _flMesh.Count; i++)
            {
                MetaMesh m = null;
                try { m = MetaMesh.GetCopy(_flMesh[i], false, true); } catch (Exception) { m = null; }
                st.Add(_flPat[i] + " -> " + _flMesh[i] + ((object)m != null ? " ok" : " MISSING (flame layer not imported?)"));
            }
            _flameNote = string.Join(", ", st.ToArray()) + ", length " + F2(_flameLen) + " m thrusting / " + F2(_flameIdle) + " m gliding";
        }

        private void FlameTick(Jet j, bool on, float camD)
        {
            if (_flMesh.Count == 0) return;
            if (!j.FlTried)
            {
                j.FlTried = true;
                if (!j.NozTried) { j.NozTried = true; NozzleFor(j); }
                string mesh = null;
                for (int i = 0; i < _flPat.Count && mesh == null; i++) if (JetMath.Glob(_flPat[i], j.Item)) mesh = _flMesh[i];
                if (mesh != null && j.NozOk) MakeFlames(j, mesh);
            }
            if (j.Fl == null) return;
            float want = (!on || camD > _fxRange) ? 0f : (j.DashT > 0f ? _flameLen * 1.3f : j.Thrust ? _flameLen : _flameIdle);
            j.FlLen = JetMath.Towards(j.FlLen, want, 3f * Math.Max(_lastDt, 0.001f));
            for (int k = 0; k < 2; k++)
            {
                GameEntity e = j.Fl[k];
                if ((object)e == null) continue;
                try
                {
                    MatrixFrame fr;
                    if (j.FlLen < 0.02f || !NozzleFrame(j, k == 0 ? -1f : 1f, true, out fr)) { e.SetVisibilityExcludeParents(false); continue; }
                    float flick = 1f + 0.08f * (float)Math.Sin(_time * 47f + k * 1.7f);
                    Vec3 sc = new Vec3(j.FlLen * _flameWidth, j.FlLen * _flameWidth, j.FlLen * flick, -1f);
                    fr.rotation.ApplyScaleLocal(ref sc);
                    e.SetGlobalFrame(ref fr, true);
                    e.SetVisibilityExcludeParents(true);
                    _flFrames++;
                }
                catch (Exception) { }
            }
        }

        private void MakeFlames(Jet j, string mesh)
        {
            try
            {
                GameEntity[] fl = new GameEntity[2];
                for (int k = 0; k < 2; k++)
                {
                    MetaMesh mm = MetaMesh.GetCopy(mesh, false, true);
                    if ((object)mm == null) throw new Exception("mesh '" + mesh + "' not found");
                    GameEntity e = GameEntity.CreateEmpty(Mission.Scene, false, false, false);
                    e.AddMultiMesh(mm, true);
                    e.SetVisibilityExcludeParents(false);
                    fl[k] = e;
                }
                j.Fl = fl; _flMade++;
                if (_flMade == 1) Log("flames: first pair made (" + mesh + " at the nozzles of " + j.Item + ", +-" + F3(j.Noz.x) + " m, back " + F3(-j.Noz.y) + " m, up " + F3(j.Noz.z) + " m)");
            }
            catch (Exception e) { _flFail++; if (_flFail <= 3) Log("WARN flames not made for " + j.Name + " (" + e.GetType().Name + " " + e.Message + ")"); j.Fl = null; }
        }

        private void FlamesOff(Jet j, bool remove)
        {
            if (j.Fl == null) return;
            for (int k = 0; k < j.Fl.Length; k++)
            {
                GameEntity e = j.Fl[k];
                if ((object)e == null) continue;
                try { if (remove) e.Remove(0); else e.SetVisibilityExcludeParents(false); } catch (Exception) { }
            }
            j.FlLen = 0f;
            if (remove) { j.Fl = null; j.FlTried = false; }
        }

        private int TrackedAI()
        {
            int n = 0;
            foreach (Jet x in _jets.Values) if (x.Air && x.Tracked && !x.Player) n++;
            return n;
        }

        private string MoveOrderText()
        {
            List<string> r = new List<string>();
            foreach (int m in _moveOrder) r.Add(MoveName(m));
            return string.Join(">", r.ToArray());
        }

        // take-off kick direction: the player's movement keys (look-relative), else the way he faces; AI hop: toward the hop goal
        private Vec2 KickDir(Jet j)
        {
            Agent a = j.A;
            Vec2 fwd = a.LookDirection.AsVec2;
            if (fwd.LengthSquared < 1e-4f) fwd = new Vec2(0f, 1f);
            fwd.Normalize();
            if (j.Player && !j.Test)
            {
                Vec2 inp = PlayerInput(a);
                if (inp.LengthSquared < 0.01f) return _s.B("bf_kick_without_keys", true) ? fwd : Vec2.Zero;
                Vec2 right = new Vec2(fwd.y, -fwd.x);
                Vec2 w = fwd * inp.y + right * inp.x;
                if (w.LengthSquared > 1e-4f) w.Normalize();
                return w;
            }
            if (j.Plan == 1)
            {
                Vec2 to = j.HopTo - a.Position.AsVec2;
                if (to.LengthSquared > 0.01f) { to.Normalize(); return to; }
            }
            return Vec2.Zero;
        }

        private MatrixFrame PackFrame(Agent a)
        {
            Vec2 back = Vec2.Zero;
            try { back = a.GetMovementDirection(); } catch (Exception) { }
            if (back.LengthSquared < 1e-4f) back = a.LookDirection.AsVec2;
            if (back.LengthSquared < 1e-4f) back = new Vec2(0f, 1f);
            back.Normalize();
            MatrixFrame fr = MatrixFrame.Identity;
            fr.origin = a.Position + new Vec3(-back.x * _exBack, -back.y * _exBack, _exUp, -1f);
            fr.rotation.u = new Vec3(0f, 0f, -1f, -1f);
            fr.rotation.f = new Vec3(back.x, back.y, 0f, -1f);
            fr.rotation.s = Vec3.CrossProduct(fr.rotation.f, fr.rotation.u);
            fr.rotation.Orthonormalize();
            return fr;
        }

        // one-shot puff at take-off and dash (exhaust_burst)
        private void Puff(Jet j)
        {
            if (_exBurstId < 0) return;
            try { MatrixFrame fr = PackFrameJ(j); Mission.Scene.CreateBurstParticle(_exBurstId, fr); } catch (Exception) { }
        }

        private float VisualZ(Agent a)
        {
            try { if ((object)a.AgentVisuals != null) return a.AgentVisuals.GetGlobalFrame().origin.z; } catch (Exception) { }
            return float.NaN;
        }

        private void SetVisualZ(Jet j)
        {
            try
            {
                if ((object)j.A.AgentVisuals == null) return;
                MatrixFrame f = j.A.AgentVisuals.GetGlobalFrame();
                f.origin.z = j.P.z;
                j.A.AgentVisuals.SetFrame(ref f);
            }
            catch (Exception) { }
        }

        private void Fly(Jet j, float dt, bool keyDown, Vec3 cam, ref int fxThisFrame)
        {
            Agent a = j.A;
            j.AirT += dt;
            // 1. MEASURE (result of the engine's last agent tick)
            Vec3 meas = a.Position;
            float gA; bool solidA; bool navA = Floor(meas.AsVec2, meas.z + 1f, out gA, out solidA);
            float hA = meas.z - gA;
            if (j.HasMeas)
            {
                float vz = (meas.z - j.LastMeas.z) / dt;
                Vec2 vxy = (meas.AsVec2 - j.LastMeas.AsVec2) * (1f / dt);
                j.VzMeas = j.VzMeas * 0.4f + vz * 0.6f;
                j.VMeas = j.VMeas * 0.4f + vxy * 0.6f;
            }
            j.LastMeas = meas; j.HasMeas = true;
            bool probing = !_routeDecided && _probeJet == a.Index;
            float hV = float.NaN;
            j.Frames++;
            if (_probeVisual && (probing || j.Route == R_VISUAL || j.Frames % 6 == 0)) { float vz2 = VisualZ(a); if (!float.IsNaN(vz2)) hV = vz2 - gA; }
            if (hA > j.MaxA) j.MaxA = hA;
            if (!float.IsNaN(hV) && hV > j.MaxV) j.MaxV = hV;
            if (hA > _maxActualAll) _maxActualAll = hA;
            bool force = IsForce(j.Route);
            if (force && j.NeedNoGrav && !j.NoGravOn && (hA > 0.2f || j.AirT > 0.25f)) { try { a.SetExcludedFromGravity(true, true); j.NoGravOn = true; } catch (Exception) { } }
            if (j.DashT > 0f) j.DashT -= dt;
            int mv = j.Route == R_TARGETZ ? _move : M_TELEPORT;
            bool nativeSteer = (j.Route == R_TARGETZ && mv == M_NATIVE) || (j.Player && _playerSteer == "native");
            if (force || nativeSteer || (j.Route == R_TARGETZ && (mv == M_ACCEL || mv == M_TARGET || mv == M_SPEED))) { j.P.x = meas.x; j.P.y = meas.y; }
            else if (j.Route == R_TARGETZ)
            {
                // teleport x/y: when the engine did not take the last step (collision, navmesh edge) continue from where the body really is
                float off = (meas.AsVec2 - j.P.AsVec2).Length;
                if (off > _resyncDist) { j.P.x = meas.x; j.P.y = meas.y; j.Resyncs++; _resyncs++; }
            }
            if (force) j.P.z = meas.z;
            // intended height above the ground
            float floorZ; bool nav, solid;
            float hI;
            if (force) { floorZ = gA; nav = navA; solid = solidA; hI = j.IntH; }
            else { nav = Floor(j.P.AsVec2, j.P.z + 1f, out floorZ, out solid); hI = j.P.z - floorZ; }
            float h = force ? hA : hI;
            // 2. honest lift check
            if (probing)
            {
                // v2_fix1: the engine follows SetTargetZ with a lag (v2 log: 0.78 m measured vs 2.02 m intended 0.33 s after a kick), so the
                // body is compared with the height the flight model asked for probe_lag_seconds earlier, from probe_settle_seconds on
                if (j.Frames <= 1 || (_lagBuf.Count > 0 && _lagBuf[_lagBuf.Count - 1].x > j.AirT)) _lagBuf.Clear();
                _lagBuf.Add(new Vec2(j.AirT, hI));
                float hLag = hI;
                if (_probeLag > 0f)
                {
                    float tw = j.AirT - _probeLag;
                    hLag = 0f;
                    while (_lagBuf.Count > 1 && _lagBuf[1].x <= tw) _lagBuf.RemoveAt(0);
                    if (_lagBuf[0].x <= tw) hLag = _lagBuf[0].y;
                }
                if (j.AirT >= _probeSettle && _time >= _liftGraceUntil) _probe.Add(hLag, j.Route == R_VISUAL ? (float.IsNaN(hV) ? 0f : hV) : hA, hV, dt);
                if (j.Samples < 16 && (_probe.N <= 3 || _probe.N % 5 == 0))
                {
                    j.Samples++;
                    float eye = float.NaN; try { eye = a.GetEyeGlobalPosition().z - gA; } catch (Exception) { }
                    Log("probe " + RouteName(j.Route) + " " + j.Name + " t=" + F2(j.AirT) + " s: intended " + F2(hI) + " m | actual (Agent.Position) " + F2(hA) + " m | drawn body (AgentVisuals) " + FV(hV) + " m | eye " + FV(eye) + " m | agent z " + F2(meas.z) + ", ground z " + F2(gA) + ", vz " + F2(j.VzMeas) + " m/s");
                }
                int v = _probe.Verdict(_probeMinUp, _probeRatio, _probeMinH, _probeMaxT, _probeVisual);
                if (v == 1) { RouteHeld(j); }
                else if (v == -1) { if (!BlameMove(j, "the lift probe failed while it was tried (" + ProbeStats(_probe) + ")")) { RouteFailed(j, "probe"); return; } }
                else if (v == 2) { Log("probe " + RouteName(j.Route) + " inconclusive (the flight model did not ask for >= 1 m long enough: " + _probe.Up + " up-frames) - measured again on the next flight"); _probeJet = -1; }
            }
            else if (_routeDecided && j.Route == _route)
            {
                if (_time >= _liftGraceUntil) _watch.Add(hI, j.Route == R_VISUAL ? (float.IsNaN(hV) ? 0f : hV) : hA, hV, dt);   // v2_fix2: grace after an air-move switch
                if (_watch.Up >= 90)
                {
                    float r = (float)_watch.Held / _watch.Up;
                    if (r < 0.5f)
                    {
                        string lost = "only " + _watch.Held + "/" + _watch.Up + " frames really up (actual max " + F2(_watch.MaxA) + " m vs intended max " + F2(_watch.MaxI) + " m)";
                        if (!BlameMove(j, "LIFT LOST while it was tried: " + lost))
                        {
                            if (_routeSetting != "auto" && _routeHeldOnce)
                            {
                                // v2_fix2: a pinned route that has held is never switched off for the battle; this flyer is set down instead
                                Log("LIFT LOST on pinned route " + RouteName(_route) + ": " + lost + " - flight stays ON (lift_route pinned and HELD before); " + j.Name + " is set down");
                                _watch.Reset();
                                float fz0; Floor(meas.AsVec2, meas.z + 1f, out fz0);
                                j.P = new Vec3(meas.x, meas.y, fz0, -1f);
                                Land(j, fz0, "lift lost, pinned route kept");
                                return;
                            }
                            Log("LIFT LOST on route " + RouteName(_route) + ": " + lost); _routeDecided = false; RouteFailed(j, "watchdog"); return;
                        }
                    }
                    _watch.Reset();
                }
            }
            // 3. what does the pilot want?
            Vec2 wish = Vec2.Zero; bool thrust = false; float wantVz = float.NaN; bool hover = false; float topOverride = 0f;
            if (j.Player && !j.Test)
            {
                if (_dbl && _jumpPressed && _suppressJump) SuppressJump(a);
                thrust = (keyDown || (_dbl && _jumpDown)) && !j.ForceDown;
                if (!nativeSteer)
                {
                    Vec2 inp = PlayerInput(a);
                    if (inp.LengthSquared > 0.01f)
                    {
                        Vec2 fwd = a.LookDirection.AsVec2;
                        if (fwd.LengthSquared < 1e-4f) fwd = new Vec2(0f, 1f);
                        fwd.Normalize();
                        Vec2 right = new Vec2(fwd.y, -fwd.x);
                        Vec2 w = fwd * inp.y + right * inp.x;
                        if (w.LengthSquared > 1f) w.Normalize();
                        wish = w * _t.FlySpeed;
                    }
                }
                if (thrust && h >= _t.MaxHeight - 0.50f) { hover = true; if (wish.LengthSquared < 0.1f && j.VMeas.LengthSquared < 0.25f && j.DashT <= 0f) { float targetZ = _t.MaxHeight - 0.16f + 0.12f * (float)Math.Sin(j.AirT * 3f); wantVz = Math.Max(-0.55f, Math.Min(0.55f, (targetZ-h)*3f)); } }
                // the engine's own walking must not move or animate the flyer: input read above, now cleared before the agent tick
                if (_quietInput && !nativeSteer) QuietInput(j);
                // air dash: double-tap Jump in the air (or dash_key)
                if (_t.DashSpeed > 0f && _airDash != "off" && !j.ForceDown)
                {
                    bool req = _dashKeyPressed;
                    if (!req && _airDash != "key" && _dbl && _jumpPressed && JetMath.SecondTap(ref j.LastAirTap, _time, _dtWindow)) req = true;
                    if (req) TryDash(j, wish);
                }
            }
            else if (j.Plan == 4)
            {
                if (j.Player && _jumpPressed) SuppressJump(a);
                float target = 3f;
                wantVz = j.AirT < 2.5f ? Math.Max(-_t.Glide, Math.Min(_t.Climb, (target - h) * 2.5f)) : -_t.Glide;
                thrust = wantVz > 0.05f; hover = j.AirT >= 1f;
            }
            else if (j.Plan == 1)
            {
                Vec2 to = j.HopTo - j.P.AsVec2;
                float left = to.Length;
                float done = Math.Max(0f, j.HopLen - left);
                float s = j.HopLen > 0.1f ? done / j.HopLen : 1f;
                bool rising = !_bf && _time - j.HopStartT < 0.35f;
                topOverride = _aiHopSpeed;
                if (left > 0.6f && !rising) { to.Normalize(); wish = to * Math.Min(_aiHopSpeed, left / Math.Max(dt, 0.02f)); }
                float hT = s < 0.92f ? Math.Max(1.2f, j.HopH * (float)Math.Sin(Math.PI * Math.Min(1f, s + 0.08f))) : 0f;
                if (left <= 0.6f) hT = 0f;
                wantVz = Math.Max(-_t.Glide * 1.6f, Math.Min(_t.Climb, (hT - h) * 3f));
                thrust = wantVz > 0.05f;
                if (!j.HopHovered && j.HopHoverLeft > 0f && s >= 0.45f) { j.HopHovered = true; }
                if (j.HopHovered && j.HopHoverLeft > 0f)
                {
                    // brief hover at the top of the leap (ranged troopers: a moment to aim and fire)
                    j.HopHoverLeft -= dt; wantVz = 0f; thrust = true; hover = true; topOverride = 3f;
                    wish = wish.LengthSquared > 9f ? wish * (3f / wish.Length) : wish;
                }
                if (j.AirT > 3f + j.HopLen / Math.Max(1f, _aiHopSpeed) * 2f) { j.Plan = 3; }
            }
            else if (j.Plan == 2)
            {
                float target = j.HoverFloor + Math.Min(_aiHoverHeight, _t.MaxHeight);
                float zNow = force ? meas.z : j.P.z;
                wantVz = Math.Max(-_t.Glide, Math.Min(_t.Climb, (target - zNow) * 2.5f));
                thrust = true; hover = true;
                if (Math.Abs(target - zNow) < 0.7f) j.HoverLeft -= dt;
                if (j.HoverLeft <= 0f || j.Fuel <= 0.5f || j.AirT > _aiHoverTime + 6f) j.Plan = 3;
            }
            if (!j.Player && j.Plan == 3) { thrust = false; wantVz = -_t.Glide; }
            if (j.ForceDown) { thrust = false; wantVz = float.NaN; if (j.Fuel > 0f) j.Fuel = 0f; }
            // 4. no footing below while coming down: steer back to the last place the agent stood
            bool playerTerrain = j.Player && !j.Test;
            bool usableFloor = nav || (playerTerrain && solid && Mission.IsPositionInsideBoundaries(j.P.AsVec2));
            // A new boost cancels the previous descent rescue. AI still requires navmesh.
            if (playerTerrain && thrust && j.Fuel > 0f) j.NoFootT = 0f;
            bool comingDown = !thrust && h < 2.5f;
            if (!usableFloor && j.HasValid && (comingDown || j.NoFootT > 0f) && !(playerTerrain && thrust && j.Fuel > 0f))
            {
                j.NoFootT += dt;
                Vec2 back = j.LastValid.AsVec2 - j.P.AsVec2;
                float bl = back.Length;
                if (bl > 0.3f) { back.Normalize(); wish = back * Math.Min(_t.FlySpeed, bl / Math.Max(dt, 0.02f)); }
                if (h < 1.5f) wantVz = Math.Max(0f, (1.5f - h) * 3f);
                if (j.NoFootT > 0f && j.NoFootT - dt <= 0f)
                {
                    Log("no footing below " + j.Name + " at " + V(j.P) + ": steering back to " + V(j.LastValid));
                    // Recovery for a truly missing floor is silent; normal hill landings never enter this path.
                }
                if (j.NoFootT > 6f) { Rescue(j, "no footing for 6 s"); return; }
            }
            else if (usableFloor) j.NoFootT = 0f;
            // 5. failsafe: nobody stays up forever
            if (j.AirT > _maxAirTime && !j.ForceDown) { j.ForceDown = true; _forcedDown++; Log("FORCED DOWN " + j.Name + " after " + F1(j.AirT) + " s in the air (max_air_time)"); }
            if (j.AirT > _maxAirTime + 20f) { Rescue(j, "still airborne " + F1(j.AirT) + " s"); return; }
            // 6. the step
            FlyStep st = new FlyStep();
            st.Vz = force ? j.Vz : j.Vz; st.Height = h; st.Fuel = j.Fuel; st.V = force ? j.VMeas : j.V;
            st.FuelUseScale = FuelScale(j); st.Dash = j.DashT > 0f; st.Top = topOverride;
            float before = j.Fuel;
            JetMath.Step(_t, ref st, dt, thrust, wish, wantVz, hover);
            j.Vz = st.Vz; j.Fuel = st.Fuel; j.V = st.V; j.Thrust = st.Thrust;
            // v3 sounds: cut-off when the thrust ends (after >= 0.3 s of thrust), low-fuel beep once per flight (player), emergency when empty
            if (j.Thrust) { if (j.ThrustSince < 0f) j.ThrustSince = _time; }
            else if (j.ThrustSince >= 0f)
            {
                if (_time - j.ThrustSince >= 0.3f && _time - j.LastCut > 0.8f && j.Fuel > 0f) { j.LastCut = _time; PlaySnd(_sCutoff, a, ref _nCutoff); }
                j.ThrustSince = -1f;
            }
            if (!j.LowBeeped && j.Player && j.Fuel > 0f && j.Fuel <= _lowFuelAt * _t.FuelMax && before > j.Fuel) { j.LowBeeped = true; PlaySnd(_sLow, a, ref _nLow); }
            if (st.Empty && before > 0f) PlaySnd(_sEmergency, a, ref _nEmergency);
            if (st.Empty && before > 0f)
            {
                _fuelEmpty++;
                Log("FUEL EMPTY " + j.Name + " at " + F1(hA) + " m measured (" + F1(hI) + " m intended) after " + F1(j.AirT) + " s - coming down at " + F1(_t.EmptyDescent) + " m/s, last metre " + F1(_t.LandSpeed) + " m/s");
                if (j.Player) Hud("Jetpack fuel EMPTY - coming down.");
            }
            if (j.Player) FuelHud(j);
            if (force)
            {
                // physics route: the controller asks the engine for the acceleration that brings the measured velocity to the model's
                j.IntH = Math.Max(0f, Math.Min(_t.MaxHeight, j.IntH + j.Vz * dt));
                if (j.IntH > j.MaxH) { j.MaxH = j.IntH; if (j.IntH > _maxHeightAll) _maxHeightAll = j.IntH; }
                if (hA > _t.MaxHeight + 4f || j.VzMeas > _t.Climb + 8f)
                {
                    Log("RUNAWAY on route " + RouteName(j.Route) + " " + j.Name + ": measured " + F2(hA) + " m, vz " + F2(j.VzMeas) + " m/s - acceleration does not behave as a per-frame input");
                    RouteFailed(j, "runaway"); return;
                }
                if (j.AirT > 0.35f && hA < 0.12f && j.VzMeas <= 0.3f && j.Vz <= 0.05f && (!thrust || j.Fuel <= 0f)) { Land(j, gA, "touchdown"); return; }
                Vec2 wantV = j.Player && !j.Test ? wish : (j.Plan == 1 ? wish : Vec2.Zero);
                if (j.Player && !j.Test && wish.LengthSquared < 0.01f) wantV = j.VMeas * 0.9f;   // no key: keep drifting, slowly braking
                float g = (j.Route == R_ACCEL || !j.NoGravOn) ? _gravity : 0f;
                float az = g + _accGain * (j.Vz - j.VzMeas);
                az = Math.Max(-_accMax, Math.Min(_accMax + g, az));
                Vec2 axy = (wantV - j.VMeas) * _accGainH;
                float al = axy.Length; if (al > _accMaxH) axy = axy * (_accMaxH / al);
                Vec3 acc = new Vec3(axy.x, axy.y, az, -1f);
                a.AddAcceleration(ref acc);
                j.HasCmd = true; j.CmdZ = meas.z;
                AfterStep(j, dt, hA, hI, thrust);
                Effects(j, dt, cam, ref fxThisFrame);
                return;
            }
            // position routes: horizontal move (code steering): stop at walls and at the battle boundary
            bool codeStep = !nativeSteer && !(j.Route == R_TARGETZ && (mv == M_ACCEL || mv == M_TARGET || mv == M_SPEED));
            if (codeStep)
            {
                Vec2 step = j.V * dt;
                if (step.LengthSquared > 1e-6f)
                {
                    Vec2 nxy = j.P.AsVec2 + step;
                    Vec3 chest = j.P + new Vec3(0f, 0f, 1.2f, -1f);
                    Vec2 sd = step; sd.Normalize();
                    Vec3 ahead = chest + new Vec3(sd.x * (step.Length + 0.5f), sd.y * (step.Length + 0.5f), 0f, -1f);
                    bool outB = !Mission.IsPositionInsideBoundaries(nxy);
                    bool wall = !outB && _obstacleCheck && Blocked(chest, ahead);
                    if (outB) _blockedBoundary++;
                    if (wall) _blockedWall++;
                    if (outB || wall) { j.V = Vec2.Zero; }
                    else { j.P.x = nxy.x; j.P.y = nxy.y; }
                }
            }
            float dz = j.Vz * dt;
            if (dz > 0f && _obstacleCheck && Blocked(j.P + new Vec3(0f, 0f, 1.95f, -1f), j.P + new Vec3(0f, 0f, 2.0f + dz + 0.2f, -1f))) { j.Vz = 0f; dz = 0f; _blockedUp++; }
            float nz = j.P.z + dz;
            float fz; bool solidHere; bool navHere = Floor(j.P.AsVec2, Math.Max(nz, j.P.z) + 1f, out fz, out solidHere);
            if (nz - fz > _t.MaxHeight) nz = fz + _t.MaxHeight;
            j.P.z = nz;
            float hh = j.P.z - fz;
            if (hh > j.MaxH) { j.MaxH = hh; if (hh > _maxHeightAll) _maxHeightAll = hh; }
            if (j.P.z <= fz + 0.03f && j.Vz <= 0f)
            {
                if (navHere || (playerTerrain && solidHere && Mission.IsPositionInsideBoundaries(j.P.AsVec2)) || !j.HasValid) { Land(j, fz, "touchdown"); return; }
                j.P.z = fz + 0.03f;
            }
            // 7. apply
            if (j.Route == R_TELEPORT) a.TeleportToPosition(j.P);
            else if (j.Route == R_TARGETZ)
            {
                if (j.MoveOn != mv) { MoveEnd(j); MoveStart(j); }
                if (mv == M_TPN)
                {
                    // v2_fix1: never every frame, and at the body's own height; gravity exclusion re-applied with the target z below
                    if (j.Frames % _tpEvery == 0) { a.TeleportToPosition(new Vec3(j.P.x, j.P.y, meas.z, -1f)); a.SetExcludedFromGravity(true, false); _tpCount++; }
                }
                else if (mv == M_TARGET) TargetDrive(j, meas);
                else if (mv == M_SPEED) SpeedDrive(j, meas);
                else if (mv == M_ACCEL)
                {
                    Vec2 axy = (j.V - j.VMeas) * _accGainH;
                    float al = axy.Length; if (al > _accMaxH) axy = axy * (_accMaxH / al);
                    Vec3 acc = new Vec3(axy.x, axy.y, 0f, -1f);
                    a.AddAcceleration(ref acc);
                }
                else if (j.Player && _apActive && !j.Test) InjectInput(a, new Vec2(_apInput.x * _strafeSign, _apInput.y));   // native: the autopilot's keys go into the engine's input
                a.SetTargetZ(j.P.z);
            }
            else if (j.Route == R_VISUAL) { a.TeleportToPosition(new Vec3(j.P.x, j.P.y, fz, -1f)); SetVisualZ(j); }
            // R_TELEPORT_FIXED: applied in OnFixedMissionTick
            j.HasCmd = true; j.CmdZ = j.P.z;
            AfterStep(j, dt, hA, hI, thrust);
            Effects(j, dt, cam, ref fxThisFrame);
        }

        // v2: pose, air-move measurement, telemetry (every airborne frame, all routes)
        private void AfterStep(Jet j, float dt, float hA, float hI, bool thrust)
        {
            // v2_fix2: what the engine can do. target / speed move the body at most at the engine's top speed; when no raise method works the
            // flight model's air speed is capped to it for those routes (momentum, hops and the measured check then agree with the body)
            if (j.Route == R_TARGETZ && (j.MoveOn == M_TARGET || j.MoveOn == M_SPEED))
            {
                j.TopNow = NativeTop(j.A);
                AirFix(j);
                // v3: cap to what the engine REALLY does in the air (fix2 capped only when the ground probe found no method)
                bool notRaisedInAir = j.AirT > 0.1f && j.BaseLimit > 0.5f && j.TopNow < j.BaseLimit * 1.15f;
                if ((!_raiseWorks || notRaisedInAir) && j.TopNow > 0.5f)
                {
                    float vl = j.V.Length, cap = j.TopNow * 1.05f;
                    if (vl > cap) j.V = j.V * (cap / vl);
                }
                if (!j.PreChecked && j.AirT >= 0.5f && (j.DpSet || j.LimitMult))
                {
                    j.PreChecked = true;
                    bool held = j.TopNow >= Math.Max(0.5f, j.BaseLimit) * 1.15f;
                    if (held) _nPreHeld++; else _nPreLost++;
                    if (_speedLogs < _speedLogFlights * 2 + 4) Log("AIR RAISE " + (held ? "HELD" : "LOST") + " " + j.Name + " at t=" + F2(j.AirT) + " s: engine top speed " + F2(j.TopNow) + " m/s (ground base " + F2(j.BaseLimit) + ", raise written " + (j.PreRaised ? "on the ground before the lift" : "at the lift") + (_airFixMode > 0 ? ", air fix " + AirFixName(_airFixMode) : "") + ")" + (held ? "" : " - air speed capped to " + F1(j.TopNow * 1.05f) + " m/s for this flight"));
                }
                if ((j.SpeedLogged == 0 && j.Frames >= 3) || (j.SpeedLogged == 1 && j.AirT >= 0.5f))
                {
                    j.SpeedLogged++;
                    if (_speedLogs < _speedLogFlights * 2)
                    {
                        _speedLogs++;
                        Log("SPEED " + j.Name + " t=" + F2(j.AirT) + " s, air move " + MoveName(j.MoveOn) + ", raise " + RaiseName(_raiseMethod) + (j.DpSet ? " wrote MaxSpeedMultiplier " + F3(j.DpMax) + " -> " + F3(j.WroteMax) + ", Combat " + F3(j.DpCombat) + " -> " + F3(j.WroteCombat) : "") + (j.LimitMult ? " SetMaximumSpeedLimit(" + F2(_speedMult) + ", true)" : "")
                            + " | " + SpeedReadBack(j.A) + " (before take-off " + F2(j.BaseLimit) + ") | MEASURED horizontal " + F1(j.VMeas.Length) + " m/s, model " + F1(j.V.Length));
                    }
                }
            }
            // v2_fix1: an unproven air move that loses the lift is the air move's fault, never the lift route's
            if (_liftCheck && !_moveDecided && j.Route == R_TARGETZ && _move != M_NATIVE && j.MoveOn == _move && !j.Test && j.AirT > _probeSettle + 0.3f && _time >= _liftGraceUntil)
            {
                if (hI >= 1.5f && hA < Math.Max(0.3f, 0.35f * hI)) j.LiftBadT += dt; else j.LiftBadT = 0f;
                if (j.LiftBadT > 0.4f) { j.LiftBadT = 0f; AirMoveFailed("lift lost under it (measured " + F2(hA) + " m vs intended " + F2(hI) + " m, agent " + j.Name + ") - the lift route targetz is kept"); }
            }
            float hs = j.VMeas.Length;
            if (hs > j.HSpdMax) j.HSpdMax = hs;
            if (hs > _hSpdMaxAll && j.AirT > 0.3f) _hSpdMaxAll = hs;
            Pose(j, Math.Max(hs, j.V.Length));
            MoveProbe(j, dt);
            Telemetry(j, dt, hA, j.DashT > 0f ? "DASH" : thrust ? "thrust" : "glide");
        }

        private void QuietInput(Jet j)
        {
            try
            {
                Agent.MovementControlFlag f = j.A.MovementFlags;
                Agent.MovementControlFlag mv = Agent.MovementControlFlag.Forward | Agent.MovementControlFlag.Backward | Agent.MovementControlFlag.StrafeLeft | Agent.MovementControlFlag.StrafeRight;
                if ((f & mv) != 0) j.A.MovementFlags = f & ~mv;
                j.A.MovementInputVector = Vec2.Zero;
                j.InputCleared = true;
            }
            catch (Exception) { }
        }

        private bool TryDash(Jet j, Vec2 wish)
        {
            if (j.DashT > 0f || _time < j.DashCd) return false;
            if (j.Fuel < _t.DashFuel * FuelScale(j)) { if (j.Player && _hudState != 1) Hud("Jetpack: not enough fuel to dash."); return false; }
            Vec2 d = wish;
            if (d.LengthSquared < 0.01f) d = j.A.LookDirection.AsVec2;
            if (d.LengthSquared < 1e-4f) return false;
            d.Normalize();
            j.V = d * Math.Max(_t.DashSpeed, j.V.Length);
            if (j.Vz < 0f) j.Vz = 0f;
            j.Fuel = Math.Max(0f, j.Fuel - _t.DashFuel * FuelScale(j));
            j.DashT = _t.DashTime; j.DashCd = _time + _t.DashCooldown; j.Dashes++; _dashes++;
            Puff(j);
            PlaySnd(_sDash >= 0 ? _sDash : _sStart, j.A, ref _nDash);
            Log("DASH " + (j.Player ? "PLAYER " : "AI ") + j.Name + " at t=" + F1(j.AirT) + " s: " + F1(_t.DashSpeed) + " m/s for " + F2(_t.DashTime) + " s, fuel left " + F1(j.Fuel));
            return true;
        }

        // air_move = auto: does the code velocity really move the body? (measured speed vs the flight model's, while it asks >= 4 m/s)
        private void MoveProbe(Jet j, float dt)
        {
            if (_moveDecided || j.Route != R_TARGETZ || j.Test || j.AirT < 0.25f || j.MoveOn != _move) return;
            float model = j.V.Length;
            if (model < _hpMinSpeed) return;
            _hpT += dt; _hpModel += model * dt; _hpMeas += j.VMeas.Length * dt;
            if (_hpT < _hpNeedT) return;
            float r = _hpModel > 0.01f ? _hpMeas / _hpModel : 0f;
            string stats = "measured mean " + F1(_hpMeas / _hpT) + " m/s vs flight model " + F1(_hpModel / _hpT) + " m/s over " + F2(_hpT) + " s (ratio " + F2(r) + ", need " + F2(_hpRatio) + "), agent " + j.Name;
            _hpT = 0f; _hpModel = 0f; _hpMeas = 0f;
            if (r >= _hpRatio)
            {
                _moveDecided = true; _moveLog += (_moveLog.Length > 0 ? "; " : "") + MoveName(_move) + " HELD";
                Log("AIRMOVE " + MoveName(_move) + " HELD: " + stats);
                return;
            }
            AirMoveFailed(stats);
        }

        // ---- v2_fix1 air-move engine state ----------------------------------------------------------------------------------
        private int _tpCount, _speedReapplied, _speedWarn, _scriptCount, _targetCount;

        private bool BlameMove(Jet j, string why)
        {
            if (_moveDecided || _move == M_NATIVE || j.Route != R_TARGETZ) return false;
            Log("ROUTE targetz NOT blamed: " + why + " - air move " + MoveName(_move) + " was being tried, so the air move is dropped and the lift route stays");
            _probeJet = -1; _probe.Reset(); _watch.Reset();
            AirMoveFailed("the lift did not hold while it was tried (" + why + ")");
            return true;
        }

        private void AirMoveFailed(string why)
        {
            _moveLog += (_moveLog.Length > 0 ? "; " : "") + MoveName(_move) + " FAILED";
            Log("AIRMOVE " + MoveName(_move) + " FAILED: " + why);
            _moveAt++;
            _move = _moveAt < _moveOrder.Count ? _moveOrder[_moveAt] : M_NATIVE;
            if (_move == M_NATIVE) _moveDecided = true;
            _hpT = 0f; _hpModel = 0f; _hpMeas = 0f;
            _liftGraceUntil = _time + _moveGrace; _watch.Reset();
            Log("AIRMOVE now " + MoveName(_move) + (_move == M_NATIVE ? " (the engine's own walking at its own speed; legs may run)" : " (measured on the next fast flight)"));
            foreach (Jet x in _jets.Values)
            {
                if (!x.Air || (object)x.A == null || !x.A.IsActive() || x.Route != R_TARGETZ) continue;
                MoveEnd(x);
                if (x.SpeedCapped) { try { x.A.SetMaximumSpeedLimit(-1f, false); } catch (Exception) { } x.SpeedCapped = false; }
                x.P.x = x.A.Position.x; x.P.y = x.A.Position.y; x.LiftBadT = 0f;
                MoveStart(x);
            }
        }

        // applied at take-off (and when the route changes in flight)
        private void MoveStart(Jet j)
        {
            Agent a = j.A;
            j.MoveOn = _move; j.LiftBadT = 0f; j.NextScript = 0f; j.LimitSet = -1f;
            try { j.BaseLimit = a.GetMaximumForwardUnlimitedSpeed(); } catch (Exception) { j.BaseLimit = -1f; }
            if (_move == M_TARGET || _move == M_SPEED)
            {
                if (j.PreRaised && (j.DpSet || j.LimitMult)) { j.BaseLimit = j.IgnTop0; j.SpeedLogged = 0; }   // v3: raised on the ground at ignition
                else RaiseSpeed(j);
            }
            if ((_move == M_TPN || _move == M_ACCEL) && _airSpeedLimit >= 0f && (!j.Player || _playerSteer != "native"))
            {
                try { a.SetMaximumSpeedLimit(_airSpeedLimit, false); j.SpeedCapped = true; } catch (Exception) { }
            }
        }

        // landing, death, route change: give the agent back exactly as it was
        private void MoveEnd(Jet j)
        {
            Agent a = j.A;
            if (j.TargetSet) { try { a.ClearTargetFrame(); } catch (Exception) { } j.TargetSet = false; }
            if (j.Scripted) { try { a.DisableScriptedMovement(); } catch (Exception) { } j.Scripted = false; }
            RestoreSpeed(j);
            j.MoveOn = -1;
        }

        private void RaiseSpeed(Jet j)
        {
            Agent a = j.A;
            j.SpeedLogged = 0;
            try
            {
                if (_raiseMethod == RM_CONSOLE || _raiseMethod == RM_BOTH)
                {
                    j.DpMax = a.GetAgentDrivenPropertyValue(DrivenProperty.MaxSpeedMultiplier);
                    j.DpCombat = a.GetAgentDrivenPropertyValue(DrivenProperty.CombatMaxSpeedMultiplier);
                    j.DpReach = a.GetAgentDrivenPropertyValue(DrivenProperty.TopSpeedReachDuration);
                    ApplySpeed(j);
                    j.DpSet = true;
                }
                if (_raiseMethod == RM_LIMIT || _raiseMethod == RM_BOTH)
                {
                    a.SetMaximumSpeedLimit(_speedMult, true);
                    j.LimitMult = true;
                }
            }
            catch (Exception e) { if (_speedWarn++ < 3) Log("WARN raised air speed not applied (" + e.GetType().Name + " " + e.Message + ")"); }
        }

        private void ApplySpeed(Jet j)
        {
            Agent a = j.A;
            j.WroteMax = j.DpMax * _speedMult; j.WroteCombat = j.DpCombat * _speedMult;
            a.SetAgentDrivenPropertyValueFromConsole(DrivenProperty.MaxSpeedMultiplier, j.WroteMax);
            a.SetAgentDrivenPropertyValueFromConsole(DrivenProperty.CombatMaxSpeedMultiplier, j.WroteCombat);
            a.SetAgentDrivenPropertyValueFromConsole(DrivenProperty.TopSpeedReachDuration, j.DpReach * _speedReach);
            a.UpdateCustomDrivenProperties();
            j.DpAppliedMax = j.WroteMax;
        }

        // the game's model can rewrite the properties (equipment change, other features): take its value as the new base and re-apply
        private void KeepSpeed(Jet j)
        {
            if (!j.DpSet) return;
            if (!_aqDone && _aqJet == j.A.Index) return;      // v3: the air probe owns this agent's speed values for a moment
            try
            {
                float cur = j.A.GetAgentDrivenPropertyValue(DrivenProperty.MaxSpeedMultiplier);
                if (Math.Abs(cur - j.DpAppliedMax) > 1e-4f)
                {
                    j.DpMax = cur;
                    j.DpCombat = j.A.GetAgentDrivenPropertyValue(DrivenProperty.CombatMaxSpeedMultiplier);
                    j.DpReach = j.A.GetAgentDrivenPropertyValue(DrivenProperty.TopSpeedReachDuration);
                    ApplySpeed(j); _speedReapplied++;
                }
            }
            catch (Exception) { }
        }

        private void RestoreSpeed(Jet j)
        {
            j.PreRaised = false;
            if (j.LimitMult)
            {
                j.LimitMult = false;
                try { j.A.SetMaximumSpeedLimit(-1f, false); } catch (Exception) { }
            }
            if (!j.DpSet) return;
            j.DpSet = false;
            try
            {
                Agent a = j.A;
                a.SetAgentDrivenPropertyValueFromConsole(DrivenProperty.MaxSpeedMultiplier, j.DpMax);
                a.SetAgentDrivenPropertyValueFromConsole(DrivenProperty.CombatMaxSpeedMultiplier, j.DpCombat);
                a.SetAgentDrivenPropertyValueFromConsole(DrivenProperty.TopSpeedReachDuration, j.DpReach);
                a.UpdateCustomDrivenProperties();
            }
            catch (Exception) { }
        }

        private static float NativeTop(Agent a) { try { return a.GetMaximumForwardUnlimitedSpeed(); } catch (Exception) { return -1f; } }

        private string SpeedReadBack(Agent a)
        {
            float mx = -1f, cb = -1f, cur = -1f, lim = -1f;
            try { mx = a.GetAgentDrivenPropertyValue(DrivenProperty.MaxSpeedMultiplier); cb = a.GetAgentDrivenPropertyValue(DrivenProperty.CombatMaxSpeedMultiplier); } catch (Exception) { }
            try { cur = a.GetCurrentSpeedLimit(); lim = a.GetMaximumSpeedLimit(); } catch (Exception) { }
            return "read back: managed MaxSpeedMultiplier " + F3(mx) + ", CombatMaxSpeedMultiplier " + F3(cb) + " | engine top speed (GetMaximumForwardUnlimitedSpeed) " + F2(NativeTop(a)) + " m/s, GetCurrentSpeedLimit " + F2(cur) + ", GetMaximumSpeedLimit " + F2(lim);
        }

        private static string JoinF(List<float> l)
        {
            List<string> r = new List<string>();
            foreach (float f in l) r.Add(f.ToString("0.0##", CultureInfo.InvariantCulture));
            return string.Join("/", r.ToArray());
        }

        // ---- v2_fix2 ground SPEEDPROBE: which raise method does the engine accept? (written value, managed + engine read-back)
        // Runs once per battle on the player's pack-wearer (else the first one) while it stands on the ground; every step is undone.
        private void SpeedProbeTick()
        {
            if (!_spOn || _spDone || !_allowed || _route == 0) return;
            if (_spStartT < 0f) { _spStartT = _time + 0.5f; return; }
            if (_time < _spStartT) return;
            Jet j = null;
            if (_spJet >= 0) _jets.TryGetValue(_spJet, out j);
            if (j == null)
            {
                foreach (Jet x in _jets.Values) if ((object)x.A != null && x.A.IsActive() && x.Player && !x.Air && (object)x.A.MountAgent == null) { j = x; break; }
                if (j == null) foreach (Jet x in _jets.Values) if ((object)x.A != null && x.A.IsActive() && !x.Air && (object)x.A.MountAgent == null) { j = x; break; }
                if (j == null) return;
                _spJet = j.A.Index; _spIdx = 0; _spPhase = 0; _spFrames = 0; _spBestTop = 0f;
                _spBaseTop = NativeTop(j.A);
                try { _spBaseMax = j.A.GetAgentDrivenPropertyValue(DrivenProperty.MaxSpeedMultiplier); _spBaseCombat = j.A.GetAgentDrivenPropertyValue(DrivenProperty.CombatMaxSpeedMultiplier); } catch (Exception) { }
                Log("SPEEDPROBE start on " + j.Name + " (on the ground): engine top speed " + F2(_spBaseTop) + " m/s, MaxSpeedMultiplier " + F3(_spBaseMax) + ", CombatMaxSpeedMultiplier " + F3(_spBaseCombat) + " | steps x" + JoinF(_spSteps) + " with console, then limit_multiplier; each read back 6 frames later, then undone");
            }
            Agent a = j.A;
            if (!a.IsActive() || j.Air) { SpeedProbeUndo(a, _spIdx); SpeedProbeFinish("interrupted (" + j.Name + " took off or left)"); return; }
            int total = _spSteps.Count * 2;
            if (_spIdx >= total) { SpeedProbeFinish(null); return; }
            int method = _spIdx < _spSteps.Count ? RM_CONSOLE : RM_LIMIT;
            float k = _spSteps[_spIdx % _spSteps.Count];
            if (_spPhase == 0)
            {
                try
                {
                    if (method == RM_CONSOLE)
                    {
                        a.SetAgentDrivenPropertyValueFromConsole(DrivenProperty.MaxSpeedMultiplier, _spBaseMax * k);
                        a.SetAgentDrivenPropertyValueFromConsole(DrivenProperty.CombatMaxSpeedMultiplier, _spBaseCombat * k);
                        a.UpdateCustomDrivenProperties();
                    }
                    else a.SetMaximumSpeedLimit(k, true);
                }
                catch (Exception e) { Log("SPEEDPROBE " + RaiseName(method) + " x" + F2(k) + ": write failed (" + e.GetType().Name + " " + e.Message + ")"); }
                _spPhase = 1; _spFrames = 0; return;
            }
            _spFrames++;
            if (_spPhase == 1 && _spFrames >= 6)
            {
                float top = NativeTop(a);
                float cur = -1f; try { cur = a.GetCurrentSpeedLimit(); } catch (Exception) { }
                bool raised = top >= _spBaseTop * 1.15f || (method == RM_LIMIT && cur >= _spBaseTop * 1.15f);
                Log("SPEEDPROBE " + RaiseName(method) + " x" + F2(k) + ": wrote " + (method == RM_CONSOLE ? "MaxSpeedMultiplier " + F3(_spBaseMax) + " -> " + F3(_spBaseMax * k) + ", CombatMaxSpeedMultiplier " + F3(_spBaseCombat) + " -> " + F3(_spBaseCombat * k) + " + UpdateCustomDrivenProperties" : "SetMaximumSpeedLimit(" + F2(k) + ", isMultiplier true)")
                    + " | " + SpeedReadBack(a) + " | " + (raised ? "RAISED (" + F2(_spBaseTop) + " -> " + F2(Math.Max(top, cur)) + " m/s)" : "NOT raised"));
                _spResults += (_spResults.Length > 0 ? ", " : "") + RaiseName(method) + " x" + F2(k) + " " + F2(Math.Max(top, method == RM_LIMIT ? cur : -1f));
                if (raised)
                {
                    if (method == RM_CONSOLE) _spOkConsole = true; else _spOkLimit = true;
                    if (top > _spBestTop) _spBestTop = top;
                }
                SpeedProbeUndo(a, _spIdx);
                _spPhase = 2; _spFrames = 0; return;
            }
            if (_spPhase == 2 && _spFrames >= 6)
            {
                float back = NativeTop(a);
                if (Math.Abs(back - _spBaseTop) > 0.05f) Log("SPEEDPROBE note: after undoing, engine top speed reads " + F2(back) + " m/s (was " + F2(_spBaseTop) + ")");
                _spIdx++; _spPhase = 0; _spFrames = 0;
            }
        }
        private bool _spOkConsole, _spOkLimit;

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
                else a.SetMaximumSpeedLimit(-1f, false);
            }
            catch (Exception) { }
        }

        private void SpeedProbeFinish(string interrupted)
        {
            _spDone = true;
            if (interrupted != null) { Log("SPEEDPROBE " + interrupted + " - raise method stays " + RaiseName(_raiseMethod) + " (results so far: " + _spResults + ")"); return; }
            if (RaiseId(_raiseSetting) < 0)
            {
                if (_spOkConsole) _raiseMethod = RM_CONSOLE;
                else if (_spOkLimit) _raiseMethod = RM_LIMIT;
                else { _raiseMethod = RM_NONE; _raiseWorks = false; }
            }
            else _raiseWorks = (_raiseMethod == RM_CONSOLE && _spOkConsole) || (_raiseMethod == RM_LIMIT && _spOkLimit) || (_raiseMethod == RM_BOTH && (_spOkConsole || _spOkLimit));
            _raiseNote = _raiseWorks ? "raise method " + RaiseName(_raiseMethod) + " (engine top speed up to " + F2(_spBestTop) + " m/s)" : "NO method raised the engine's top speed (" + _spResults + ")";
            Log("SPEEDPROBE RESULT: " + _raiseNote + (_raiseWorks ? "" : " - target / speed routes are judged against the engine's own top speed and the flight model's air speed is capped to it for them"));
        }

        // target: the ladder mechanism - the engine walks the agent to the target x/y while SetTargetZ holds the height
        private void TargetDrive(Jet j, Vec3 meas)
        {
            Agent a = j.A;
            KeepSpeed(j);
            Vec2 lead = j.V * _moveLead;
            Vec2 aim = meas.AsVec2 + lead;
            if (lead.LengthSquared > 1e-4f)
            {
                Vec3 chest = meas + new Vec3(0f, 0f, 1.2f, -1f);
                Vec2 sd = lead; float ll = sd.Normalize();
                Vec3 ahead = chest + new Vec3(sd.x * (ll + 0.5f), sd.y * (ll + 0.5f), 0f, -1f);
                bool outB = !Mission.IsPositionInsideBoundaries(aim);
                bool wall = !outB && _obstacleCheck && Blocked(chest, ahead);
                if (outB) _blockedBoundary++;
                if (wall) _blockedWall++;
                if (outB || wall) { j.V = Vec2.Zero; aim = meas.AsVec2; }
            }
            a.SetTargetPosition(aim);
            j.TargetSet = true; _targetCount++;
        }

        // speed: the engine's own walking at a raised top speed, capped to the flight model's speed, in the model's direction
        private void SpeedDrive(Jet j, Vec3 meas)
        {
            Agent a = j.A;
            KeepSpeed(j);
            float sp = j.V.Length;
            float lim = Math.Max(0.3f, sp);
            if (!j.LimitMult && Math.Abs(lim - j.LimitSet) > 0.2f) { try { a.SetMaximumSpeedLimit(lim, false); j.LimitSet = lim; j.SpeedCapped = true; } catch (Exception) { } }
            if (sp < 0.3f) { if (j.Player) InjectInput(a, Vec2.Zero); return; }
            Vec2 dir = j.V * (1f / sp);
            if (j.Player)
            {
                Vec2 fwd = a.LookDirection.AsVec2;
                if (fwd.LengthSquared < 1e-4f) fwd = new Vec2(0f, 1f);
                fwd.Normalize();
                Vec2 right = new Vec2(fwd.y, -fwd.x);
                InjectInput(a, new Vec2((dir.x * right.x + dir.y * right.y) * _strafeSign, dir.x * fwd.x + dir.y * fwd.y));
            }
            else if (_aiScripted && _time >= j.NextScript)
            {
                j.NextScript = _time + 0.25f;
                Vec2 far = meas.AsVec2 + dir * 30f;
                float gz; Floor(far, meas.z + 1f, out gz);
                try
                {
                    WorldPosition wp = new WorldPosition(Mission.Scene, new Vec3(far.x, far.y, gz, -1f));
                    a.SetScriptedPosition(ref wp, false, Agent.AIScriptedFrameFlags.NeverSlowDown);
                    j.Scripted = true; _scriptCount++;
                }
                catch (Exception) { }
            }
        }

        // the player's movement input as the stock controller writes it (vector + flags), written after it and before the agent tick
        private void InjectInput(Agent a, Vec2 local)
        {
            try
            {
                Agent.MovementControlFlag all = Agent.MovementControlFlag.Forward | Agent.MovementControlFlag.Backward | Agent.MovementControlFlag.StrafeLeft | Agent.MovementControlFlag.StrafeRight;
                Agent.MovementControlFlag f = a.MovementFlags & ~all;
                if (local.y > 0.3f) f |= Agent.MovementControlFlag.Forward;
                if (local.y < -0.3f) f |= Agent.MovementControlFlag.Backward;
                if (local.x * _strafeSign > 0.3f) f |= Agent.MovementControlFlag.StrafeRight;
                if (local.x * _strafeSign < -0.3f) f |= Agent.MovementControlFlag.StrafeLeft;
                a.MovementFlags = f;
                if (local.LengthSquared > 1f) local.Normalize();
                a.MovementInputVector = local;
            }
            catch (Exception) { }
        }

        private string MoveDetail(Jet j)
        {
            string r = "";
            if (j.MoveOn == M_TARGET || j.MoveOn == M_SPEED)
            {
                float mx = -1f, lim = -1f;
                try { mx = j.A.GetMaximumForwardUnlimitedSpeed(); lim = j.A.GetMaximumSpeedLimit(); } catch (Exception) { }
                r = ", engine top speed " + F1(mx) + " m/s (" + F1(j.BaseLimit) + " before x" + F1(_speedMult) + "), speed limit " + F1(lim);
            }
            if (j.MoveOn == M_TARGET) r += ", target lead " + F2(_moveLead) + " s";
            if (j.Scripted) r += ", AI scripted position";
            return r;
        }

        private void Telemetry(Jet j, float dt, float hA, string mode)
        {
            if (!j.Tracked || _telLines >= _telMax) return;
            j.TelT += dt;
            if (j.TelT < 1f) return;
            j.TelT -= 1f; _telLines++; j.TelLines++;
            int alive = 0, n = 0;
            if (j.Ex != null) foreach (ParticleSystem p in j.Ex.Ps) { n++; try { if (p.HasAliveParticles()) alive++; } catch (Exception) { } }
            string ex = _exMode != "attached" ? "burst mode" : j.Ex == null ? "none (" + (_exIds.Count == 0 ? "no systems found" : _exAll >= _exMax ? "emitter cap " + _exMax + " reached" : "off") + ")"
                : (j.Ex.On ? "ON rate " + F2(j.Ex.Rate) : "off") + ", systems with live particles " + alive + "/" + n;
            Log("AIR " + (j.Player ? "PLAYER " : j.Test ? "TEST " : "AI ") + j.Name + " t=" + F1(j.AirT) + " s: height " + F2(hA) + " m, horizontal speed MEASURED " + F1(j.VMeas.Length) + " m/s (model " + F1(j.V.Length) + "), vz " + F1(j.VzMeas) + " m/s | " + mode + ", fuel " + F1(j.Fuel)
                + " | ch0 " + ActName(j.A, 0) + ", ch1 " + ActName(j.A, 1) + " (pose " + (_actAirOk ? j.PoseWant + " set " + j.PoseSets + "x, engine took it back " + j.PoseLost + "x" : "off") + ")"
                + " | exhaust " + ex + " | air move " + MoveName(j.MoveOn >= 0 ? j.MoveOn : _move) + MoveDetail(j) + (j.Resyncs > 0 ? " (resynced " + j.Resyncs + "x)" : "") + (j.InputCleared ? ", input quieted" : ""));
        }

        private string ProbeStats(LiftProbe p)
        {
            return p.Held + "/" + p.Up + " frames with intended >= 1 m really up, actual max " + F2(p.MaxA) + " m vs intended max " + F2(p.MaxI) + " m, drawn body max " + (p.MaxV < 0f ? "n/a" : F2(p.MaxV)) + " m"
                + (p.Up > 0 ? ", mean actual " + F2(p.SumA / p.Up) + " m vs mean intended " + F2(p.SumI / p.Up) + " m" : "") + ", " + p.N + " frames / " + F2(p.T) + " s";
        }

        private void RouteHeld(Jet j)
        {
            _routeDecided = true; _routeHeldOnce = true; _probeJet = -1; _watch.Reset();
            _routeNote = "route " + RouteName(_route) + " HELD (" + ProbeStats(_probe) + ")" + (_route == R_VISUAL ? " - VISUAL ONLY: the body is drawn up, the agent's capsule, hit points and aim stay on the ground" : "");
            _routeLog += (_routeLog.Length > 0 ? "; " : "") + RouteName(_route) + " HELD";
            Log("ROUTE " + _routeNote);
            if (j.Test) Log("SELFTEST " + RouteName(_route) + ": HELD - actual max " + F2(_probe.MaxA) + " m, drawn body max " + (_probe.MaxV < 0f ? "n/a" : F2(_probe.MaxV)) + " m (test climb to 3.0 m)");
        }

        private void RouteFailed(Jet j, string why)
        {
            string failed = RouteName(j.Route);
            Log("ROUTE " + failed + " FAILED (" + why + ": " + ProbeStats(why == "watchdog" ? _watch : _probe) + ")");
            if (j.Test || j.Plan == 4) Log("SELFTEST " + failed + ": FAILED - actual max " + F2(_probe.MaxA) + " m, drawn body max " + (_probe.MaxV < 0f ? "n/a" : F2(_probe.MaxV)) + " m (test climb to 3.0 m)");
            _routeLog += (_routeLog.Length > 0 ? "; " : "") + failed + " FAILED";
            _routeSwitches++;
            _probeJet = -1; _probe.Reset(); _watch.Reset(); _routeDecided = false;
            // set everybody on this route down
            List<Jet> up = new List<Jet>();
            foreach (Jet x in _jets.Values) if (x.Air && x.Route == j.Route) up.Add(x);
            foreach (Jet x in up)
            {
                float fz; Vec3 m = x.A.Position; Floor(m.AsVec2, m.z + 1f, out fz);
                x.P = new Vec3(m.x, m.y, fz, -1f);
                Land(x, fz, "route " + failed + " failed");
                x.Fuel = Math.Max(x.Fuel, _t.MinTakeoff);
            }
            _orderAt++;
            if (_orderAt < _order.Count && _routeSetting == "auto")
            {
                _route = _order[_orderAt];
                Log("ROUTE switching to " + RouteName(_route) + " (next take-off is measured again)");
            }
            else
            {
                _route = 0;
                _routeNote = "LIFT FAILED: no route held the body up (" + _routeLog + "); flight off for this battle";
                Log(_routeNote);
                Hud("Jetpack: lift failed on this game version (see sw_jetpack.log).");
            }
        }

        private void Land(Jet j, float z, string why)
        {
            Agent a = j.A;
            bool force = IsForce(j.Route);
            j.P.z = z;
            if (!force && j.Route != R_VISUAL) { try { a.TeleportToPosition(j.P); } catch (Exception) { } }
            else if (why != "touchdown" && why != "mission end" && why != "behaviour removed") { try { a.TeleportToPosition(new Vec3(a.Position.x, a.Position.y, z, -1f)); } catch (Exception) { } }
            j.LandHard = Math.Max(-j.Vz, -j.VzMeas) > _landHardSpeed || j.Fuel <= 0f;
            FlamesOff(j, false);
            MoveEnd(j);
            try { if (j.Route == R_TARGETZ) a.ClearTargetZ(); } catch (Exception) { }
            try { a.SetExcludedFromGravity(false, false); } catch (Exception) { }
            if (j.SpeedCapped) { try { a.SetMaximumSpeedLimit(-1f, false); } catch (Exception) { } j.SpeedCapped = false; }
            PoseOff(j);
            ExhaustOff(j, true);
            j.DashT = 0f; j.HopHovered = false; j.HopHoverLeft = 0f;
            StopLoop(j);
            PlaySnd(_sStop, a, ref _nLand);
            j.Air = false; try {a.UpdateAgentProperties();} catch {} j.GroundT = 0f; j.NoFootT = 0f; j.LandedAt = _time; j.LandHp = a.Health; j.LandCheck = true; j.HasCmd = false; j.NoGravOn = false; j.NeedNoGrav = false;
            float vz = force ? j.VzMeas : j.Vz; j.Vz = 0f; j.V = Vec2.Zero;
            if (!j.Player && !j.Test) j.Cooldown = _time + (j.HopLen > 0f ? _aiHopCooldown : _aiHoverCooldown);
            string plan = j.Test ? "TEST" : j.Player ? "PLAYER" : j.HopLen > 0f ? "AI hop" : "AI hover";
            j.HopLen = 0f;
            _landings++;
            float dist = j.HasValid ? (a.Position.AsVec2 - j.LastValid.AsVec2).Length : 0f;
            Log("LAND " + plan + " " + j.Name + " (" + why + ") after " + F1(j.AirT) + " s, route " + RouteName(j.Route) + ", air move " + MoveName(_move) + ": MEASURED max height " + F2(j.MaxA) + " m, drawn body max " + (j.MaxV < 0f ? "n/a" : F2(j.MaxV)) + " m, intended max " + F2(j.MaxH) + " m, MEASURED top horizontal speed " + F1(j.HSpdMax) + " m/s, " + F1(dist) + " m from the take-off spot, dashes " + j.Dashes + ", pose set " + j.PoseSets + "x / taken back " + j.PoseLost + "x, touchdown " + F2(-vz) + " m/s, fuel " + F1(j.Fuel) + ", shots in the air " + j.AirShots + ", health " + F1(a.Health));
            j.Dashes = 0;
            if (_probeJet == a.Index && !_routeDecided)
            {
                int v = _probe.Verdict(_probeMinUp, _probeRatio, _probeMinH, 0f, _probeVisual);
                if (v == 1) RouteHeld(j);
                else if (v == -1) { if (!BlameMove(j, "the lift probe failed at landing (" + ProbeStats(_probe) + ")")) RouteFailedAfterLanding(j); }
                else { Log("probe " + RouteName(j.Route) + " inconclusive at landing (" + ProbeStats(_probe) + ") - measured again on the next flight"); _probeJet = -1; _probe.Reset(); }
            }
            if (j.Test) { j.Test = false; _selfNext = _time + 1.5f; }
            j.Plan = 0;
        }

        private void RouteFailedAfterLanding(Jet j)
        {
            // same as RouteFailed but the agent is already down
            string failed = RouteName(j.Route);
            Log("ROUTE " + failed + " FAILED (probe at landing: " + ProbeStats(_probe) + ")");
            if (j.Test) Log("SELFTEST " + failed + ": FAILED - actual max " + F2(_probe.MaxA) + " m, drawn body max " + (_probe.MaxV < 0f ? "n/a" : F2(_probe.MaxV)) + " m (test climb to 3.0 m)");
            _routeLog += (_routeLog.Length > 0 ? "; " : "") + failed + " FAILED";
            _routeSwitches++; _probeJet = -1; _probe.Reset(); _watch.Reset();
            _orderAt++;
            if (_orderAt < _order.Count && _routeSetting == "auto") { _route = _order[_orderAt]; Log("ROUTE switching to " + RouteName(_route) + " (next take-off is measured again)"); }
            else { _route = 0; _routeNote = "LIFT FAILED: no route held the body up (" + _routeLog + "); flight off for this battle"; Log(_routeNote); Hud("Jetpack: lift failed on this game version (see sw_jetpack.log)."); }
        }

        private void Rescue(Jet j, string why)
        {
            _rescues++;
            Vec3 to = j.HasValid ? j.LastValid : j.A.Position;
            float fz; Floor(to.AsVec2, to.z + 2f, out fz);
            j.P = new Vec3(to.x, to.y, fz, -1f);
            Log("RESCUE " + j.Name + ": " + why + " - set down at " + V(j.P));
            try { j.A.TeleportToPosition(j.P); } catch (Exception) { }
            Land(j, fz, "rescue");
        }

        // player_autopilot (TEST ONLY) flies the player's agent on a fixed programme, two cycles of 30 s from 3 s after the battle
        // phase starts. 1 = the key path (as v1). 2 = the double-tap path: a synthetic 1st tap (which also fires the REAL stock jump),
        // a 2nd tap 0.15 s later, held:  0 s tap, 0.15 s tap+hold to 6 s (3-6 s forward) | 15 s tap, 15.15 s tap+hold to 27 s
        // (18-21 s forward). Let go = glide, land, recharge.
        private bool Autopilot(bool real, Agent main)
        {
            _apActive = false; _apInput = Vec2.Zero;
            if (!_allowed || _route == 0) return real;
            if (_selfTest && !_selfDone) return real;
            if (_apStart < 0f) { _apStart = _time + 3f; Log("AUTOPILOT " + _autopilot + " (player_autopilot): player flight programme starts in 3 s, 2 cycles of 30 s" + (_autopilot == 4 ? " - v3 SELF-CHECK programme: leap, climb, hold ~5 m with W (AIRPROBE runs there), glide down; 2nd leap at 15 s strafing right, dash at 17.6 s" : _autopilot == 3 ? " - BATTLEFRONT programme: double-tap leap forward (hold 1.85 s), glide, air dash at 2.4 s; 2nd leap at 12 s strafing right, dash at 14 s" : _autopilot == 2 ? " - double-tap path (synthetic Jump key taps, the 1st one a real stock jump)" : " - key path")); }
            float t = _time - _apStart;
            if (t < 0f || t >= 60f) { if (t >= 60f && !_apDone) { _apDone = true; Log("AUTOPILOT finished"); } return real; }
            float c = t % 30f;
            _apActive = true;
            if ((c >= 3f && c < 6f) || (c >= 18f && c < 21f)) _apInput = new Vec2(0f, 1f);
            if (_autopilot == 4)
            {
                // v3 self-check programme: leap (double tap), climb 1.4 s, then hold ~5 m (thrust while below 5.3 m) with W from 1.6 s to 6.5 s
                // (the AIRPROBE runs here), release -> glide down; 2nd leap at 15 s strafing right + forward, hold 1.2 s, dash at 2.6 s
                _apInput = Vec2.Zero;
                float hP = (object)main != null && main.IsActive() ? HeightNow(main) : 0f;
                if (c >= 1.6f && c < 6.5f) _apInput = new Vec2(0f, 1f);
                if (c >= 15.15f && c < 19f) _apInput = new Vec2(0.8f, 0.6f);
                bool hold4 = (c >= 0.15f && c < 1.55f) || (c >= 1.55f && c < 6.5f && hP < 5.3f);
                bool down4 = (c < 0.08f) || hold4 || (c >= 15f && c < 15.08f) || (c >= 15.15f && c < 16.35f) || (c >= 17.6f && c < 17.68f) || (c >= 17.76f && c < 17.84f);
                bool pressed4 = down4 && !_apPrevDown;
                bool firstTap4 = pressed4 && (c < 0.1f || (c >= 15f && c < 15.1f));
                _apPrevDown = down4;
                _dbl = true;
                if (pressed4) _jumpPressed = true;
                if (down4) _jumpDown = true;
                if (firstTap4 && (object)main != null) StockJump(main);
                return real;
            }
            if (_autopilot == 3)
            {
                // battlefront programme: leap forward (hold 1.85 s), glide, air dash (double tap) at 2.4 s; 2nd leap at 12 s strafing right,
                // dash at 14 s; ground time in between (recharge)
                _apInput = Vec2.Zero;
                if (c >= 0.15f && c < 6f) _apInput = new Vec2(0f, 1f);
                if (c >= 12.15f && c < 16f) _apInput = new Vec2(1f, 0f);
                bool down3 = (c < 0.08f) || (c >= 0.15f && c < 2.0f) || (c >= 2.4f && c < 2.48f) || (c >= 2.56f && c < 2.64f)
                    || (c >= 12f && c < 12.08f) || (c >= 12.15f && c < 13.2f) || (c >= 14f && c < 14.08f) || (c >= 14.16f && c < 14.24f);
                bool pressed3 = down3 && !_apPrevDown;
                bool firstTap3 = pressed3 && (c < 0.1f || (c >= 12f && c < 12.1f));
                _apPrevDown = down3;
                _dbl = true;
                if (pressed3) _jumpPressed = true;
                if (down3) _jumpDown = true;
                if (firstTap3 && (object)main != null) StockJump(main);
                return real;
            }
            if (_autopilot == 2)
            {
                bool down = (c < 0.08f) || (c >= 0.15f && c < 6f) || (c >= 15f && c < 15.08f) || (c >= 15.15f && c < 27f);
                bool pressed = down && !_apPrevDown;
                bool firstTap = pressed && (c < 0.1f || (c >= 15f && c < 15.1f));
                _apPrevDown = down;
                _dbl = true;
                if (pressed) _jumpPressed = true;
                if (down) _jumpDown = true;
                if (firstTap && (object)main != null) StockJump(main);   // what the stock controller would do for a real 1st tap
                return real;
            }
            bool hold = c < 6f || (c >= 15f && c < 27f);
            return hold || real;
        }
        private int _autopilot; private bool _apActive, _apDone, _apPrevDown; private float _apStart = -1f; private Vec2 _apInput;

        private Vec2 PlayerInput(Agent a)
        {
            if (_apActive) return _apInput;
            Vec2 v = Vec2.Zero;
            try { v = a.MovementInputVector; } catch (Exception) { }
            if (v.LengthSquared > 0.01f)
            {
                _inputSrcVec++;
                if (_inputLogs < 3) { _inputLogs++; Agent.MovementControlFlag ff = Agent.MovementControlFlag.None; try { ff = a.MovementFlags; } catch (Exception) { } Log("player input sample: MovementInputVector (" + F2(v.x) + ", " + F2(v.y) + "), MovementFlags " + ff + " (check: D/right should give x > 0; else set strafe_sign = -1)"); }
                return new Vec2(v.x * _strafeSign, v.y);
            }
            Agent.MovementControlFlag f = Agent.MovementControlFlag.None;
            try { f = a.MovementFlags; } catch (Exception) { }
            float x = 0f, y = 0f;
            if ((f & Agent.MovementControlFlag.Forward) != 0) y += 1f;
            if ((f & Agent.MovementControlFlag.Backward) != 0) y -= 1f;
            if ((f & Agent.MovementControlFlag.StrafeRight) != 0) x += 1f;
            if ((f & Agent.MovementControlFlag.StrafeLeft) != 0) x -= 1f;
            if (x != 0f || y != 0f) { _inputSrcFlags++; return new Vec2(x, y); }
            try
            {
                if (Input.IsKeyDown(InputKey.W)) y += 1f;
                if (Input.IsKeyDown(InputKey.S)) y -= 1f;
                if (Input.IsKeyDown(InputKey.D)) x += 1f;
                if (Input.IsKeyDown(InputKey.A)) x -= 1f;
            }
            catch (Exception) { }
            if (x != 0f || y != 0f) _inputSrcKeys++;
            return new Vec2(x, y);
        }

        // ------------------------------------------------------------------------------------------------------ fx / hud
        private void Effects(Jet j, float dt, Vec3 cam, ref int fxThisFrame)
        {
            Agent a = j.A;
            Vec3 pos = a.Position;
            float camD = (pos - cam).Length;
            // the pack "burns" while thrusting, dashing, or gliding with fuel left (exhaust_when_gliding); the loop sound follows exactly this
            bool burning = j.Thrust || j.DashT > 0f || (_fxWhenGliding && j.Fuel > 0f);
            FlameTick(j, burning, camD);
            if (_exMode == "attached") ExhaustTick(j, camD, burning);
            else if (_particles.Count > 0 && (j.Thrust || _fxWhenGliding) && _time >= j.NextFx && fxThisFrame < _fxMaxPerFrame && camD <= _fxRange)
            {
                // fix1 burst mode (exhaust_mode = burst)
                j.NextFx = _time + (j.Thrust ? _fxInterval : _fxInterval * 2.5f);
                MatrixFrame fr = PackFrameJ(j);
                for (int i = 0; i < _particles.Count && (j.Thrust || i == 0); i++)
                {
                    try { Mission.Scene.CreateBurstParticle(_particles[i], fr); fxThisFrame++; } catch (Exception) { }
                }
            }
            if (_sLoop >= 0)
            {
                int loopId = !j.Thrust && j.DashT <= 0f && _sGlide >= 0 ? _sGlide : _sLoop;
                if ((object)j.Loop != null && j.LoopSoundId != loopId) StopLoop(j);
                if (!burning) { StopLoop(j); return; }
                if ((object)j.Loop == null && _loopsNow < _maxLoops && camD <= 90f)
                {
                    try { j.Loop = SoundEvent.CreateEvent(loopId, Mission.Scene); if ((object)j.Loop != null) { j.LoopSoundId = loopId; j.Loop.SetPosition(pos); j.Loop.Play(); _nLoop++; } } catch (Exception) { j.Loop = null; }
                }
                else if ((object)j.Loop != null)
                {
                    if (camD > 110f) StopLoop(j);
                    else
                    {
                        try
                        {
                            if (!j.Loop.IsPlaying()) { j.Loop.Stop(); j.Loop = SoundEvent.CreateEvent(loopId, Mission.Scene); if ((object)j.Loop != null) { j.LoopSoundId = loopId; j.Loop.SetPosition(pos); j.Loop.Play(); } }
                            if ((object)j.Loop != null) j.Loop.SetPosition(pos);
                        }
                        catch (Exception) { j.Loop = null; }
                    }
                }
                if ((object)j.Loop != null) _loopsNow++;
            }
        }

        // ---- v2 attached exhaust
        private void ExhaustTick(Jet j, float camD, bool burning)
        {
            bool want = burning && _exIds.Count > 0 && camD <= _fxRange;
            if (!want) { ExhaustOff(j, false); return; }
            if (j.Ex == null)
            {
                if (_exFree.Count > 0) { j.Ex = _exFree[_exFree.Count - 1]; _exFree.RemoveAt(_exFree.Count - 1); }
                else if (_exAll >= _exMax) { _exDenied++; return; }
                else
                {
                    j.Ex = MakeExhaust(j.A);
                    if (j.Ex == null) return;
                }
            }
            MatrixFrame fr = PackFrameJ(j);
            if (_exScale > 0f && Math.Abs(_exScale - 1f) > 0.01f) fr.rotation.ApplyScaleLocal(_exScale);
            bool first = !j.Ex.On;
            try { j.Ex.E.SetGlobalFrame(ref fr, first); } catch (Exception) { }
            float rate = j.DashT > 0f ? _exDash : j.Thrust ? _exThrust : _exGlide;
            if (first)
            {
                for (int i = 0; i < j.Ex.Ps.Count; i++) { try { j.Ex.Ps[i].SetEnable(true); } catch (Exception) { } }
                j.Ex.On = true; j.Ex.Rate = -1f;
            }
            if (Math.Abs(rate - j.Ex.Rate) > 0.01f)
            {
                for (int i = 0; i < j.Ex.Ps.Count; i++) { try { j.Ex.Ps[i].SetRuntimeEmissionRateMultiplier(rate); } catch (Exception) { } }
                j.Ex.Rate = rate;
            }
        }

        private Exhaust MakeExhaust(Agent a)
        {
            Exhaust x = new Exhaust();
            try
            {
                x.E = GameEntity.CreateEmpty(Mission.Scene, false, false, false);
                MatrixFrame fr = PackFrame(a);
                x.E.SetGlobalFrame(ref fr, true);
                                // One pooled entity, two local nozzle streams. Standard pack spacing is 0.142-0.145 m per side.
                for (int side = -1; side <= 1; side += 2)
                {
                    MatrixFrame local = MatrixFrame.Identity;
                    local.origin.x = side * 0.142f;
                    for (int i = 0; i < _exIds.Count; i++)
                    {
                        ParticleSystem p = null;
                        try { p = ParticleSystem.CreateParticleSystemAttachedToEntity(_exIds[i], x.E, ref local); } catch (Exception) { p = null; }
                        if ((object)p != null) { x.Ps.Add(p); try { p.SetEnable(false); } catch (Exception) { } }
                    }
                }
            }
            catch (Exception e)
            {
                _exFailed++;
                if (_exFailed <= 3) Log("WARN exhaust entity not made (" + e.GetType().Name + " " + e.Message + ")");
                x.Ps.Clear();
            }
            if (x.Ps.Count == 0)
            {
                _exFailed++;
                try { if ((object)x.E != null) x.E.Remove(0); } catch (Exception) { }
                if (_exMade == 0 && _exFailed >= 3)
                {
                    _exMode = "burst";
                    Log("WARN exhaust: no particle system could be attached to an entity (3 tries) - exhaust_mode burst (fix1) for this battle");
                }
                return null;
            }
            _exAll++; _exMade++;
            if (_exMade == 1) Log("exhaust: first emitter entity made, " + x.Ps.Count + "/" + _exIds.Count + " systems attached (CreateParticleSystemAttachedToEntity)");
            return x;
        }

        // off: stop emitting (particles already out fade on their own); release = give the entity back to the pool (landing / death)
        private void ExhaustOff(Jet j, bool release)
        {
            if (j.Ex == null) return;
            if (j.Ex.On)
            {
                for (int i = 0; i < j.Ex.Ps.Count; i++) { try { j.Ex.Ps[i].SetEnable(false); } catch (Exception) { } }
                j.Ex.On = false;
            }
            if (release) { _exFree.Add(j.Ex); j.Ex = null; }
        }

        private void RemoveExhausts()
        {
            List<Exhaust> all = new List<Exhaust>(_exFree);
            foreach (Jet j in _jets.Values) if (j.Ex != null) { all.Add(j.Ex); j.Ex = null; }
            _exFree.Clear();
            foreach (Exhaust x in all) { try { if ((object)x.E != null) x.E.Remove(0); } catch (Exception) { } }
            _exAll = 0;
        }

        private static void StopLoop(Jet j)
        {
            if ((object)j.Loop == null) return;
            try { j.Loop.Stop(); } catch (Exception) { }
            j.Loop = null;
        }

        // feed messages at 75/50/25 % only when the HUD bar is not running
        private void FuelHud(Jet j)
        {
            int q = (int)Math.Ceiling(j.Fuel / _t.FuelMax * 4f - 0.001f);
            if (q < j.FuelStep && q > 0) { j.FuelStep = q; if (_hudState != 1) Hud("Jetpack: " + Bar(j.Fuel)); }
            else if (q > j.FuelStep) j.FuelStep = q;
        }

        private string Bar(float fuel)
        {
            int n = (int)Math.Round(fuel / _t.FuelMax * 10f);
            if (n < 0) n = 0; if (n > 10) n = 10;
            return "fuel [" + new string('#', n) + new string('-', 10 - n) + "] " + Pct(fuel);
        }

        private string Pct(float fuel) { return ((int)Math.Round(fuel / _t.FuelMax * 100f)).ToString(CultureInfo.InvariantCulture) + "%"; }

        private void Hud(string text)
        {
            if (!_hud) return;
            try { InformationManager.DisplayMessage(new InformationMessage(text, Color.FromUint(0xFFFFB347u))); } catch (Exception) { }
        }

        // Fuel bar: our own Gauntlet layer (prefab SWTC_JetFuel) on the mission screen, visible only while the player's agent wears a pack.
        private void FuelBarTick(Jet pj)
        {
            if (!_fuelBar || _hudState < 0) return;
            try
            {
                if (_hudState == 0)
                {
                    if ((object)pj == null || !_gateDone) return;
                    ScreenBase top = ScreenManager.TopScreen;
                    if (top == null) return;
                    _hudVM = new JetFuelVM();
                    _hudLayer = new GauntletLayer("SWTC_JetFuel", 150, false);
                    object movie = _hudLayer.LoadMovie("SWTC_JetFuel", _hudVM);
                    if (movie == null) { _hudState = -1; _hudNote = "OFF: prefab SWTC_JetFuel not loaded (GUI/Prefabs/SWTC/SWTC_JetFuel.xml; restart the game after installing)"; Log("fuel bar " + _hudNote + " - feed messages are used instead"); _hudLayer = null; return; }
                    top.AddLayer(_hudLayer);
                    _hudScreen = top; _hudState = 1; _hudNote = "ON (layer on " + top.GetType().Name + ")";
                    Log("fuel bar " + _hudNote);
                }
                if (_hudState == 1 && _hudVM != null)
                {
                    bool show = (object)pj != null && _allowed && _route != 0;
                    if (show) BarTick(pj);
                    else _hudVM.IsBarVisible = false;
                }
            }
            catch (Exception e) { _hudState = -1; _hudNote = "OFF: " + e.GetType().Name + " " + e.Message; Log("fuel bar " + _hudNote + " - feed messages are used instead"); RemoveBar(); }
        }

        // v2 bar state: style, icon, low / empty, pulse, flash when full, optional fade-out while full on the ground
        private void BarTick(Jet pj)
        {
            JetFuelVM vm = _hudVM;
            float dt = Math.Max(0.001f, Math.Min(0.1f, _lastDt));
            vm.ShowStyle1 = _barStyle == 1; vm.ShowStyle2 = _barStyle == 2; vm.ShowStyle3 = _barStyle == 3;
            vm.ShowIcon1 = _barIcon == 1; vm.ShowIcon2 = _barIcon == 2; vm.ShowIcon3 = _barIcon == 3;
            vm.ShowTicks = _barTicks;
            vm.FuelMax = _t.FuelMax; vm.Mark = Math.Min(_t.FuelMax, _t.MinTakeoff);
            // smooth: the shown value follows the real one quickly (refill and drain glide instead of jumping after a dash)
            if (_barShown < 0f) _barShown = pj.Fuel;
            _barShown = JetMath.Towards(_barShown, pj.Fuel, Math.Max(_t.FuelMax * 1.5f * dt, Math.Abs(pj.Fuel - _barShown) * 10f * dt));
            vm.Fuel = _barShown;
            float share = _t.FuelMax > 0f ? pj.Fuel / _t.FuelMax : 0f;
            bool empty = pj.Fuel <= 0.01f;
            vm.IsLow = share < _barLow;
            vm.IsEmpty = empty;
            vm.IsThrusting = pj.Air && (pj.Thrust || pj.DashT > 0f);
            vm.SetSegments(_barShown / Math.Max(0.01f, _t.FuelMax));
            vm.PercentText = ((int)Math.Round(share * 100f)).ToString(CultureInfo.InvariantCulture) + "%";
            vm.PulseAlpha = empty || (vm.IsLow && pj.Air) ? 0.35f + 0.65f * (0.5f + 0.5f * (float)Math.Sin(_time * (empty ? 9f : 5f))) : 0f;
            // flash once when the tank is full again
            if (share >= 0.999f && pj.FullAnnounced && _barFlash < 0f) _barFlash = 1f;
            if (share < 0.99f) _barFlash = -1f;
            if (_barFlash > 0f) { _barFlash = Math.Max(0f, _barFlash - dt * 1.5f); }
            vm.FullFlash = Math.Max(0f, _barFlash);
            // fade (fuel_bar_fade = 1): full, on the ground, for fuel_bar_fade_after seconds -> fade out; any use -> back at once
            float alpha = 1f;
            if (_barFade)
            {
                if (share >= 0.999f && !pj.Air) _barFullT += dt; else _barFullT = 0f;
                alpha = _barFullT <= _barFadeAfter ? 1f : Math.Max(0f, 1f - (_barFullT - _barFadeAfter) * 2f);
            }
            vm.BarAlpha = alpha;
            vm.IsBarVisible = alpha > 0.02f;
        }

        private void RemoveBar()
        {
            try { if (_hudScreen != null && _hudLayer != null) _hudScreen.RemoveLayer(_hudLayer); } catch (Exception) { }
            _hudLayer = null; _hudScreen = null; _hudVM = null;
        }

        // ------------------------------------------------------------------------------------------------------ air pose (v2)
        // Stock actions (Native action_sets.xml, as_human_warrior: act_jump_loop -> jump_loop, act_jump_forward_loop -> jump_forward_loop,
        // act_jump_loop_long -> jump_loop_long). Typed calls as in BridgeCine.cs / BridgeCommands.cs: ActionIndexCache.Create(name),
        // .Index, Agent.SetActionChannel(channel, ref action, ignorePriority), Agent.GetCurrentAction(channel).GetName().
        private string _actNote = "";
        private static bool TryAct(string name, out ActionIndexCache c)
        {
            c = ActionIndexCache.act_none;
            if (string.IsNullOrEmpty(name) || name.Trim() == "-") return false;
            try { c = ActionIndexCache.Create(name.Trim()); return c.Index >= 0; } catch (Exception) { return false; }
        }

        private void PrepareAction()
        {
            _actAirOk = TryAct(_airAction, out _actAir);
            _actFastOk = _actAirOk && TryAct(_airActionFast, out _actFast);
            _actLandOk = TryAct(_landAction, out _actLand);
            if (!_actAirOk && _airAction != "-") _actNote = "air_action '" + _airAction + "' not found";
            else if (_airActionFast != "-" && _airActionFast.Length > 0 && !_actFastOk && _actAirOk) _actNote = "air_action_fast '" + _airActionFast + "' not found (air_action used at every speed)";
            if (_landAction != "-" && _landAction.Length > 0 && !_actLandOk) _actNote += (_actNote.Length > 0 ? "; " : "") + "land_action '" + _landAction + "' not found (act_none used)";
        }

        private string PoseText()
        {
            if (!_actAirOk) return _airAction == "-" ? "off (engine's own)" : "OFF (" + _actNote + ")";
            return _airAction + (_actFastOk ? " / " + _airActionFast + " from " + F1(_actFastSpeed) + " m/s" : "") + " on channel " + _actChannel + ", landing " + (_actLandOk ? _landAction : "act_none") + (_actNote.Length > 0 ? " (" + _actNote + ")" : "");
        }

        private static string ActName(Agent a, int ch)
        {
            try { return a.GetCurrentAction(ch).GetName(); } catch (Exception) { return "?"; }
        }

        // every frame while airborne: (re)set the flight pose when the engine has put something else on the channel
        private void Pose(Jet j, float hSpeed)
        {
            Agent a = j.A;
            if (_animKit && _kOk)
            {
                if (j.Kind < 0 || j.Frames % 30 == 0)
                {
                    int k = WeaponKind(a);
                    if (k != j.Kind) { if (k == 1) _kKinds1++; else if (k == 2) _kKinds2++; else _kKinds0++; }
                    j.Kind = k;
                }
                ActionIndexCache kw = (_kFallOk && !j.Thrust && j.DashT <= 0f && j.Vz < -_fallSpeed) ? _kFall : j.Kind == 1 ? _kHovP : j.Kind == 2 ? _kHovS : _kHovR;
                int kc = -2;
                try { kc = a.GetCurrentAction(_actChannel).Index; } catch (Exception) { }
                if (kc == kw.Index) return;
                if (j.ActionOn) { j.PoseLost++; _poseLost++; _kLost++; }
                try { a.SetActionChannel(_actChannel, ref kw, true); j.ActionOn = true; j.PoseSets++; _poseSets++; _kSets++; j.PoseWant = "kit"; }
                catch (Exception e) { Log("WARN kit pose not set (" + e.GetType().Name + " " + e.Message + "): stock pose for this battle"); _kOk = false; }
                return;
            }
            if (!_actAirOk) return;
            bool fast = _actFastOk && hSpeed >= _actFastSpeed;
            ActionIndexCache want = fast ? _actFast : _actAir;
            int cur = -2;
            try { cur = a.GetCurrentAction(_actChannel).Index; } catch (Exception) { }
            if (cur == want.Index) return;
            if (j.ActionOn) { j.PoseLost++; _poseLost++; }
            try
            {
                a.SetActionChannel(_actChannel, ref want, true);
                j.ActionOn = true; j.PoseSets++; _poseSets++;
                j.PoseWant = fast ? _airActionFast : _airAction;
            }
            catch (Exception e)
            {
                Log("WARN flight pose not set (" + e.GetType().Name + " " + e.Message + "): pose off for this battle");
                _actAirOk = false;
            }
        }

        // landing / release: back to the engine's own animation at once
        private void PoseOff(Jet j)
        {
            if (!j.ActionOn) return;
            j.ActionOn = false;
            try
            {
                ActionIndexCache c = _actLandOk ? _actLand : ActionIndexCache.act_none;
                if (_animKit && _kLandOk && j.Air) { c = j.LandHard ? _kLandH : _kLandS; _kLandSets++; }
                j.A.SetActionChannel(_actChannel, ref c, true);
            }
            catch (Exception) { }
        }

        // ------------------------------------------------------------------------------------------------------ fall guard (Harmony, optional)
        private static bool TryPatch()
        {
            if (_patchTried) return _patched;
            _patchTried = true;
            try
            {
                MethodInfo target = typeof(Mission).GetMethod("FallDamageCallback", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);
                if (target == null) { _patchNote = "Mission.FallDamageCallback not found"; return false; }
                bool hasVictim = false;
                foreach (ParameterInfo p in target.GetParameters()) if (p.Name == "victim" && p.ParameterType == typeof(Agent)) hasVictim = true;
                if (!hasVictim) { _patchNote = "Mission.FallDamageCallback has no 'victim' parameter on this version"; return false; }
                Assembly ha = null;
                Assembly[] all = AppDomain.CurrentDomain.GetAssemblies();
                for (int i = 0; i < all.Length; i++)
                {
                    string n = null;
                    try { n = all[i].GetName().Name; } catch (Exception) { }
                    if (n == "0Harmony") { ha = all[i]; break; }
                }
                if (ha == null) { _patchNote = "0Harmony is not loaded (Bannerlord.Harmony not in the mod list?)"; return false; }
                Type hT = ha.GetType("HarmonyLib.Harmony"), hmT = ha.GetType("HarmonyLib.HarmonyMethod");
                if (hT == null || hmT == null) { _patchNote = "HarmonyLib types not found"; return false; }
                MethodInfo prefix = typeof(JetpackBehavior).GetMethod("FallPrefix", BindingFlags.Static | BindingFlags.Public);
                ConstructorInfo hmC = hmT.GetConstructor(new Type[] { typeof(MethodInfo) });
                MethodInfo patch = null;
                foreach (MethodInfo m in hT.GetMethods(BindingFlags.Instance | BindingFlags.Public))
                {
                    if (m.Name != "Patch") continue;
                    ParameterInfo[] pp = m.GetParameters();
                    if (pp.Length >= 2 && pp[0].ParameterType == typeof(MethodBase) && pp[1].ParameterType == hmT) { patch = m; break; }
                }
                if (prefix == null || hmC == null || patch == null) { _patchNote = "Harmony.Patch / HarmonyMethod(MethodInfo) not found"; return false; }
                object h = Activator.CreateInstance(hT, new object[] { "swtc.sound.jetpack" });
                object hm = hmC.Invoke(new object[] { prefix });
                object[] args = new object[patch.GetParameters().Length];
                args[0] = target; args[1] = hm;
                patch.Invoke(h, args);
                _patched = true;
                _patchNote = "prefix on Mission.FallDamageCallback applied (0Harmony " + ha.GetName().Version + ")";
            }
            catch (Exception e)
            {
                Exception x = e.InnerException != null ? e.InnerException : e;
                _patchNote = "patch failed: " + x.GetType().Name + " " + x.Message;
            }
            return _patched;
        }

        // Harmony prefix (parameter name = the engine's). false = skip the engine's fall damage for this call.
        public static bool FallPrefix(Agent victim)
        {
            JetpackBehavior b = _active;
            if (b == null || b._f.Off || b._cleaned || (object)victim == null) return true;
            try
            {
                Jet j;
                if (!b._jets.TryGetValue(victim.Index, out j) || j.A != victim) return true;
                bool covered = j.Air || b._time - j.LandedAt <= b._guardSeconds;
                if (!covered) return true;
                b._fallSeen++;
                if (b._fallGuard != "block") { b.Log("fall damage call for " + j.Name + " (" + (j.Air ? "in the air" : "just landed") + ") - observed, not blocked"); return true; }
                b._fallBlocked++;
                if (b._fallBlocked <= 20) b.Log("fall damage BLOCKED for " + j.Name + " (" + (j.Air ? "in the air" : F1(b._time - j.LandedAt) + " s after landing") + ")");
                return false;
            }
            catch (Exception) { return true; }
        }

        // ------------------------------------------------------------------------------------------------------ events
        public override void OnAgentShootMissile(Agent shooterAgent, EquipmentIndex weaponIndex, Vec3 position, Vec3 velocity, Mat3 orientation, bool hasRigidBody, int forcedMissileIndex)
        {
            if (_f.Off || (object)shooterAgent == null) return;
            try
            {
                Jet j;
                if (!_jets.TryGetValue(shooterAgent.Index, out j) || !j.Air) return;
                j.AirShots++;
                float hNow = HeightNow(shooterAgent);
                if (j.Player) { _airShotsP++; if (_airShotsP == 1) Log("first shot IN THE AIR by the PLAYER " + j.Name + " at " + F2(hNow) + " m measured above the ground - the engine allows firing while airborne"); }
                else { _airShotsAI++; if (_airShotsAI == 1) Log("first shot IN THE AIR by an AI jet trooper " + j.Name + " at " + F2(hNow) + " m measured"); }
            }
            catch (Exception e) { _f.Fail("OnAgentShootMissile", e); }
        }

        public override void OnEarlyAgentRemoved(Agent affectedAgent, Agent affectorAgent, AgentState agentState, KillingBlow blow)
        {
            if (_f.Off || (object)affectedAgent == null) return;
            try
            {
                Jet j;
                if (!_jets.TryGetValue(affectedAgent.Index, out j)) return;
                if (j.Air)
                {
                    _diedAir++;
                    Log("DOWN IN THE AIR " + j.Name + " (" + agentState + ") at " + F2(HeightNow(affectedAgent)) + " m measured - released to the engine (ragdoll falls)");
                    MoveEnd(j);
                    try { if (j.Route == R_TARGETZ) affectedAgent.ClearTargetZ(); } catch (Exception) { }
                    try { affectedAgent.SetExcludedFromGravity(false, false); } catch (Exception) { }
                    j.Air = false;
                    j.ActionOn = false;
                    if (_probeJet == affectedAgent.Index) { _probeJet = -1; _probe.Reset(); }
                }
                StopLoop(j);
                ExhaustOff(j, true);
                _jets.Remove(affectedAgent.Index);
            }
            catch (Exception e) { _f.Fail("OnEarlyAgentRemoved", e); }
        }

        public override void OnEndMissionInternal() { base.OnEndMissionInternal(); Cleanup("mission end"); }
        public override void OnRemoveBehavior() { base.OnRemoveBehavior(); Cleanup("behaviour removed"); }

        private void Cleanup(string why)
        {
            if (_cleaned) return;
            int air = 0;
            foreach (Jet j in _jets.Values) if (j.Air) air++;
            ReleaseAll(why);
            RemoveExhausts();
            foreach (Jet fj in _jets.Values) FlamesOff(fj, true);
            RemoveBar();
            if (_debug) Summary(true);
            if (_debug) PerfLine(true);
            Log("battle end (" + why + "): airborne at end " + air + (air > 0 ? " (set down / released now)" : "") + ", stuck rescues " + _rescues + ", forced down " + _forcedDown + " | routes: " + (_routeLog.Length > 0 ? _routeLog : "none measured") + " | speed raise: " + _raiseNote + " | air probe: " + _aqNote + " | air move: " + (_moveLog.Length > 0 ? _moveLog : MoveName(_move) + (_moveDecided ? " (set)" : " (not measured)")) + " | fuel bar " + _hudNote);
            _cleaned = true;
            if (_active == this) _active = null;
            SwtcLog.FlushNow();
        }

        private void ReleaseAll(string why)
        {
            foreach (Jet j in _jets.Values)
            {
                if (!j.Air) { StopLoop(j); continue; }
                try
                {
                    if ((object)j.A != null && j.A.IsActive())
                    {
                        float fz; Vec3 m = j.A.Position; Floor(m.AsVec2, m.z + 1f, out fz);
                        j.P = new Vec3(m.x, m.y, fz, -1f);
                        Land(j, fz, why);
                    }
                }
                catch (Exception) { }
                j.Air = false;
                StopLoop(j);
            }
        }

        private void Summary(bool final)
        {
            int events = _takeoffP + _takeoffAI + _landings + _fuelEmpty + _recharged + _rescues + _diedAir + _routeSwitches;
            if (!final && events == _lastEvents) return;
            _lastEvents = events;
            int air = 0;
            foreach (Jet j in _jets.Values) if (j.Air) air++;
            Log((final ? "FINAL " : "") + "summary t=" + F1(_time) + " s: " + _gateNote + " | route " + (_route == 0 ? "NONE" : RouteName(_route)) + (_routeDecided ? " (" + _routeNote + ")" : _route == 0 ? " (" + _routeNote + ")" : " (not yet proven)")
                + " | take-offs player " + _takeoffP + " (double jump " + _dblTakeoffs + ", stock jumps suppressed " + _jumpSuppressed + "), AI " + _takeoffAI + " (hops " + _hops + ", hovers " + _hovers + ", hops rejected " + _hopRejected + ")"
                + " | landings " + _landings + " (with damage " + _landDamage + "), fall damage calls blocked " + _fallBlocked + " / seen " + _fallSeen
                + " | MEASURED max height " + F2(_maxActualAll) + " m (intended max " + F2(_maxHeightAll) + " m) | fuel empty " + _fuelEmpty + ", recharged " + _recharged
                + " | shots in the air player " + _airShotsP + ", AI " + _airShotsAI + " | died in the air " + _diedAir + " | rescues " + _rescues + ", forced down " + _forcedDown
                + " | stopped by wall " + _blockedWall + ", boundary " + _blockedBoundary + ", ceiling " + _blockedUp + " frames"
                + " | airborne now " + air + " of " + _jets.Count + " jetpack agents (mounted " + _mountedNow + ") | player input vector/flags/keys " + _inputSrcVec + "/" + _inputSrcFlags + "/" + _inputSrcKeys
                + " | v2: style " + _style + ", air move " + MoveName(_move) + (_moveDecided ? "" : " (not yet measured)") + ", MEASURED top horizontal speed " + F1(_hSpdMaxAll) + " m/s, dashes " + _dashes + ", pose set " + _poseSets + "x / taken back by the engine " + _poseLost + "x, x/y resyncs " + _resyncs
                + ", x/y route frames: target " + _targetCount + ", teleport_n " + _tpCount + ", AI scripted " + _scriptCount + ", raised speed re-applied " + _speedReapplied
                + ", exhaust emitters made " + _exMade + " (live " + _exAll + ", denied by cap " + _exDenied + ", failed " + _exFailed + "), lean frames " + _leanSets + (_leanChecks > 0 ? " (tilt still there next frame " + _leanHeld + "/" + _leanChecks + ")" : "")
                + " | v3: ignitions " + _ignitions + " (aborted " + _nIgnAbort + "), pre-raise on the ground raised " + _nPreGround + " / not " + _nPreGroundNo + ", AIR RAISE held " + _nPreHeld + " / lost " + _nPreLost + ", air probe " + (_aqDone ? _aqNote : _aqJet >= 0 ? "running" : "not run yet") + (_airFixMode > 0 ? ", air fix " + AirFixName(_airFixMode) : "")
                + " | anim " + (_animKit && _kOk ? "kit: hover set " + _kSets + "x / taken back " + _kLost + "x, take-off " + _kTakeSets + "x, landing " + _kLandSets + "x, weapon kinds rifle/pistol/saber " + _kKinds0 + "/" + _kKinds1 + "/" + _kKinds2 : "stock")
                + " | sounds played: ignite " + _nIgnite + ", launch " + _nLaunch + ", loop starts " + _nLoop + ", cut-off " + _nCutoff + ", land " + _nLand + ", low fuel " + _nLow + ", emergency " + _nEmergency + ", fail " + _nFail + ", dash " + _nDash
                + " | flames " + (_flMesh.Count == 0 ? "off" : "pairs made " + _flMade + ", failed " + _flFail + ", visible flame frames " + _flFrames));
        }

        private void PerfLine(bool final)
        {
            double tickMs = 1000.0 / Stopwatch.Frequency;
            long ticks = final ? _perfTicksAll : _perfTicks; long max = final ? _perfMaxAll : _perfMaxTicks; int frames = final ? _perfFramesAll : _perfFrames;
            if (frames == 0) return;
            Log((final ? "FINAL " : "") + "perf: jetpack tick avg " + F3(ticks * tickMs / frames) + " ms, max " + F3(max * tickMs) + " ms over " + frames + " frames"
                + " | jetpack agents " + _jets.Count + " (defender " + _wearSide[0] + ", attacker " + _wearSide[1] + ", heroes " + _heroesNow + ", mounted " + _mountedNow + ") | AI air cap defender " + _capSide[0] + ", attacker " + _capSide[1]
                + " | window: AI airborne max " + _airMaxWin + ", AI decisions " + _thinksWin + " (deferred " + _deferredWin + "), ray tests " + _raysWin + ", floor queries " + _floorsWin + ", fixed ticks " + _fixedTicksWin);
            _perfTicks = 0; _perfMaxTicks = 0; _perfFrames = 0; _thinksWin = 0; _deferredWin = 0; _raysWin = 0; _floorsWin = 0; _airMaxWin = 0; _fixedTicksWin = 0;
        }

        private static string V(Vec3 p) { return "(" + F1(p.x) + ", " + F1(p.y) + ", " + F1(p.z) + ")"; }
    }
}
