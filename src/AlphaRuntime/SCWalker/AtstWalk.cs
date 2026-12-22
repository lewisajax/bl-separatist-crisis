// AGENT-WRITTEN PROPOSAL (atst_v3, 2026-12-02, Claude helper). atst_v3 ran once in game (2026-12-02 15:3x UTC); this is atst_v3_fix1.
// fix1: (1) AI pilots: the drawn head follows the AT-ST gun's own target (AtrtGun.cs reports it through AtstHooks.NoteTarget), forward
//       when there is none - never the pilot agent's LookDirection, which for an AI rider is not where its gun shoots (it turned the
//       heads sideways / toward the player); the AI gun waits until the drawn barrels point at the target (AtstHooks.HeadOn).
//       Keys <id>.aim_follow = target|look (look = old behaviour, the AT-RT keeps it), <id>.aim_settle (deg), <id>.aim_wait_max (s).
//   (2) AI pilots overwrite the mount's speed limit: HumanAIComponent.ParallelUpdateFormationMovement -> AdjustSpeedLimit sets it on
//       the rider AND its mount every update (TaleWorlds.MountAndBlade.dll v1.5.7). <id>.hold_cap = 1 re-applies the cap every frame
//       for AI-ridden walkers and counts the overwrites; the hard ceiling is the item's speed stat (sw_items.xml, fix1 data).
//   (3) one "stat" line per walker every 10 s: average / top speed, cap, the mount limit read back, overwrites, head yaw, aim source.
// fix2 (atst_v3_fix2): the table's aim_yaw_offset (-90 deg) belongs to the GUN parts only: in the baked parts the cabin (head) and neck
//       meshes already face the walker's forward (+y; the head mesh is mirror-symmetric about x = 0 like the pelvis), while the three gun
//       parts sit and point 90 deg to the side (their pivots at -x, barrels along -x). Turning the whole group by -90 put the guns right
//       and turned the cabin to the RIGHT. <id>.yaw_offset_parts lists the parts that get the offset (none listed = all, as before).
//       The stat line now reports the DRAWN cabin forward, chin-gun direction and body versus the mount's forward (world, + = left).
// Compile-checked offline: Mono mcs -langversion:5 against the real v1.5.7 DLLs with the live build.bat file list (see atst_v3/README.txt).
// fix4 (atst_v3_fix4, NOT compile-checked: no mcs on this PC): <id>.bolts_follow_gun = 1 moves the bolt start point (TryMuzzle) with
//       <id>.gun_draw_offset exactly as the drawn chin gun moves (GunDrawShift on the muzzle part's frame); <id>.twin_centre = 1 moves it
//       from the table's muzzle point (on the right barrel, local y +0.0849) to the same point on the gun's centre line (local y 0), so
//       the twin bolts (AtstGun.cs TwinShift, +/- twin/2) leave either side of the gun's middle. Default 0 / key absent = as before.
// SWTC.Sound - the AT-ST's own size, gait, armour, camera and clean death, as the second half of `partial class WalkerRigBehavior`
// (WalkerRig.cs gets 12 marked one-line hooks, tools/atst3_edits.py). Every key below is a per-walker key "<id>.<key>" in
// ModuleData/sw_walker_rig.txt, re-read at the start of every battle. A walker block WITHOUT these keys (the AT-RT) behaves exactly as
// before: size 1, no gait extras, no armour classes, no camera change, no corpse watch.
//
//  SIZE      <id>.size (1 = as baked). Scale is baked into the part meshes and the table (0.6 of BF2), so the size is applied by CODE on
//            top: the drawn root frame is scaled (parts, clip offsets, death clip all follow), the stride (walk phase per metre) is
//            stride x size (no foot sliding), the ground probes x size, the muzzle point x size (TryMuzzle), the hull capsule, the
//            twin-barrel spacing, the muzzle_forward offset and the wreck blast height x size (AtstHooks.SizeOf, used by AtrtGun.cs and
//            AtstGun.cs), the hidden pilot needs nothing (hidden), the camera height and distance x size.
//            NOT scaled: the engine's own mount (capsule 0.45 m at 1.3 m, pathing, collision, formation spacing, what AI aims at).
//  GAIT      footfalls are found in the baked walk clip (<id>.feet = the parts that touch the ground; a foot lands where its height
//            drops into the lowest 5 % of its range). On each footfall: a short body jolt (<id>.step_dip m), the cabin nods
//            (<id>.cabin_nod rad) and leans toward the planted foot (<id>.body_sway rad), the step sound (<id>.step_sound) at the foot,
//            a small camera shake (<id>.step_shake 0.26-1, only near the camera); on each lift the servo sound (<id>.lift_sound).
//            The cabin also lags behind speed changes (<id>.cabin_lag rad per m/s2). Acceleration: the mount's speed cap is ramped
//            (<id>.accel m/s2 from <id>.start_speed up to <id>.max_speed): slow starts. Top speed / body turn rate are the existing
//            max_speed / turn_rate keys.
//  ARMOUR    <id>.health = the mount's health. Damage classes on every MISSILE hit (engine hits on the legs via OnMissileHit: the part
//            above the class share is given back at once; code hull hits of AtstGun.cs: AtstHooks.ArmourMult before RegisterBlow):
//            <id>.armour_small (default class), <id>.armour_heavy (ids containing one of <id>.heavy_ids - ammo or launcher),
//            <id>.armour_rocket (ids containing one of <id>.rocket_ids). Blasts (Explosives.cs area damage, wreck blasts) and melee
//            are NOT reduced. <id>.crew_protect = 1: a missile that hits the hidden pilot (his engine capsule is between the legs) is
//            moved to the walker: the pilot gets the damage back, the walker takes it with the class share.
//  CAMERA    <id>.camera_back (m further back, x size) through MissionScreen._cameraSpecialTargetDistanceToAdd (private; the
//            v1.5.7 MissionScreen.UpdateCamera adds it to the third-person distance and only resets it on a mission-mode change /
//            conversation, i.e. never in a running battle; set every frame while the player rides such a walker, 0 when he does not);
//            <id>.camera_up (m higher, x size) + the cockpit following the size (<id>.camera_base_height x (size - 1)) through the
//            Monster's RiderCameraHeightAdder (private setter; the same formula atst_v1 used; first person does not read it).
//  DEATH     <id>.corpse_hide = 1: after the walker dies, the engine mount (the horse-clip body with the AT-RT mesh under the
//            AT-ST) is checked every frame for 5 s and every 0.5 s after that and hidden again whenever it is visible; the log counts it.
//            <id>.keep_mount_hidden = 1: the same check every 0.5 s while alive. <id>.fall_sound at the death.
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
        public float Size = 1f;
        public int[] Feet = new int[0]; public float[][] Land = new float[0][], Lift = new float[0][];
        public float StepDip, StepNod, BodySway, CabinLag, Accel, StartSpeed = 0.8f, StepShake, ShakeRange = 30f;
        public int StepSound = -1, LiftSound = -1, FallSound = -1;
        public float CamBack, CamUp, CamBaseHeight = 4.15f;
        public float Health, ArmSmall = 1f, ArmHeavy = 1f, ArmRocket = 1f;
        public string[] HeavyIds = new string[0], RocketIds = new string[0];
        public bool Armour, CrewProtect, CorpseHide, KeepHidden, Gait;
        public int CabinPivot = -1; public int[] Cabin = new int[0];
        public bool AimTarget, HoldCap; public float AimSettle = 0.14f, AimWaitMax = 1.5f;   // fix1
        public bool OffsetAll = true; public int[] OffsetParts = new int[0]; public int CabinPart = -1, GunPart = -1;   // fix2
        public bool GunDraw; public Vec3 GunDrawOffset = Vec3.Zero; public int[] GunDrawParts = new int[0];   // atst_v3_fix3: drawn chin gun offset (cabin frame, m at size)
        public bool BoltsFollow, TwinCentre;   // atst_v3_fix4: bolt start point follows the drawn gun / twin bolts centred on the gun (default off)
    }

    // static entry points for AtrtGun.cs / AtstGun.cs (exist in every build variant; 1 / no change without a rig)
    internal static class AtstHooks
    {
        public delegate float SizeFn(Agent mount);
        public delegate float ArmourFn(Agent mount, ItemObject ammo, Agent shooter);
        public static SizeFn Size;
        public static ArmourFn Armour;
        public static string LastNote = "";
        public static float SizeOf(Agent mount)
        {
            try { SizeFn f = Size; if (f != null && mount != null) { float s = f(mount); if (s > 0.05f && s < 20f) return s; } } catch (Exception) { }
            return 1f;
        }
        public static float ArmourMult(Agent mount, ItemObject ammo, Agent shooter)
        {
            LastNote = "";
            try { ArmourFn f = Armour; if (f != null && mount != null) return f(mount, ammo, shooter); } catch (Exception) { }
            return 1f;
        }
        public static string ArmourNote() { return LastNote; }
        // fix1: the AI gun's current target (null = none) and "do the drawn barrels point at this aim point yet?"
        public delegate void TargetFn(Agent mount, Agent target);
        public delegate bool HeadOnFn(Agent mount, Vec3 aimPoint);
        public static TargetFn Target;
        public static HeadOnFn Head;
        public static void NoteTarget(Agent mount, Agent target) { try { TargetFn f = Target; if (f != null && mount != null) f(mount, target); } catch (Exception) { } }
        public static bool HeadOn(Agent mount, Vec3 aimPoint)
        {
            try { HeadOnFn f = Head; if (f != null && mount != null) return f(mount, aimPoint); } catch (Exception) { }
            return true;
        }
    }

#if !WR_TABLE_ONLY
    public partial class WalkerRigBehavior
    {
        private partial class Rig
        {
            public float PrevPhase, Jolt = 99f, SwayCur, SwayWant, CabPitch, CabRoll, AccelS, PrevSpeed, CapNow, CapSet = -1f;
            public float TopSpeed, WinT, AliveT, CorpseT, CorpseCheckT, HideT; public int Steps, WinSteps, CorpseSeen, ArmHits;
            public bool HealthChecked;
            public Agent AimAgent; public float AimNoteT = -99f, HeadWaitStart = -1f; public int AimKind;   // fix1: 0 player look, 1 pilot look, 2 target, 3 forward
            public float WinDist, LimitRead = -2f; public int WinFrames, WinOverwrites, HeadWaits, OffAxis;
            public int GunDrawN;   // atst_v3_fix3: frames drawn before the one check line (-1 = logged)
        }

        private static readonly Dictionary<string, float> _origAdder = new Dictionary<string, float>();
        private readonly HashSet<string> _adderSet = new HashSet<string>();
        private System.Reflection.FieldInfo _camField, _shakeField; private bool _camLooked, _shakeLooked, _camSet, _camLogged;
        private int _gaitLog = 60, _armLog = 40, _sFootfalls, _sRehidden, _sArmHits, _sCrewMoved, _sShakes;
        private float _gaitSummaryT = 15f;
        private int _statLog = 400;   // fix1

        private static string F1(float v) { return v.ToString("0.0", CultureInfo.InvariantCulture); }
        private static string[] List(string s)
        {
            List<string> r = new List<string>();
            if (s != null) foreach (string x in s.Split(',')) if (x.Trim().Length > 0) r.Add(x.Trim());
            return r.ToArray();
        }
        private static int Snd(string name)
        {
            if (string.IsNullOrEmpty(name) || name == "-") return -1;
            try { return SoundEvent.GetEventIdFromString(name); } catch (Exception) { return -1; }
        }

        // hook in Load(), before _defs.Add(d): the atst_v3 keys of this walker block
        private void GaitLoad(Settings s, string k, WalkerDef d)
        {
            AtstHooks.Size = SizeOfMount; AtstHooks.Armour = ArmourOf; AtstHooks.Target = NoteTargetOf; AtstHooks.Head = HeadOnOf;   // fix1
            d.AimTarget = s.Str(k + "aim_follow", "look").Trim().ToLowerInvariant() == "target";
            d.AimSettle = Math.Max(0.5f, s.F(k + "aim_settle", 8f)) * (float)Math.PI / 180f; d.AimWaitMax = Math.Max(0f, s.F(k + "aim_wait_max", d.AimWaitMax));
            d.HoldCap = s.B(k + "hold_cap", false);
            List<int> offp = new List<int>();   // fix2
            foreach (string pn in List(s.Str(k + "yaw_offset_parts", ""))) { int pi = d.Anim.Part(pn); if (pi >= 0) offp.Add(pi); else _f.Log("WARN walker '" + d.Id + "': yaw_offset_parts names '" + pn + "', not a part of the table"); }
            d.OffsetParts = offp.ToArray(); d.OffsetAll = d.OffsetParts.Length == 0;
            d.CabinPart = d.Anim.Part(s.Str(k + "cabin_part", "head")); d.GunPart = d.Anim.Part(s.Str(k + "gun_part", "aim_mouthpivot"));
            d.Size = WkMath.Clamp(s.F(k + "size", 1f), 0.3f, 4f);
            d.ProbeFront *= d.Size; d.ProbeSide *= d.Size;
            d.StepDip = s.F(k + "step_dip", 0f); d.StepNod = s.F(k + "cabin_nod", 0f); d.BodySway = s.F(k + "body_sway", 0f); d.CabinLag = s.F(k + "cabin_lag", 0f);
            d.Accel = s.F(k + "accel", 0f); d.StartSpeed = Math.Max(0.2f, s.F(k + "start_speed", d.StartSpeed));
            d.StepShake = s.F(k + "step_shake", 0f); d.ShakeRange = s.F(k + "shake_range", d.ShakeRange) * d.Size;
            d.StepSound = Snd(s.Str(k + "step_sound", "-")); d.LiftSound = Snd(s.Str(k + "lift_sound", "-")); d.FallSound = Snd(s.Str(k + "fall_sound", "-"));
            d.CamBack = s.F(k + "camera_back", 0f); d.CamUp = s.F(k + "camera_up", 0f); d.CamBaseHeight = s.F(k + "camera_base_height", d.CamBaseHeight);
            d.Health = s.F(k + "health", 0f);
            d.ArmSmall = WkMath.Clamp(s.F(k + "armour_small", 1f), 0f, 1f); d.ArmHeavy = WkMath.Clamp(s.F(k + "armour_heavy", 1f), 0f, 1f); d.ArmRocket = WkMath.Clamp(s.F(k + "armour_rocket", 1f), 0f, 1f);
            d.HeavyIds = List(s.Str(k + "heavy_ids", "")); d.RocketIds = List(s.Str(k + "rocket_ids", ""));
            d.Armour = d.ArmSmall < 1f || d.ArmHeavy < 1f || d.ArmRocket < 1f;
            d.CrewProtect = s.B(k + "crew_protect", false); d.CorpseHide = s.B(k + "corpse_hide", false); d.KeepHidden = s.B(k + "keep_mount_hidden", false);
            // footfalls from the baked walk clip: phase where each listed foot drops into the lowest 5 % of its height range (lands) / leaves it
            List<int> feet = new List<int>(); List<float[]> land = new List<float[]>(), lift = new List<float[]>();
            WkClip w = d.Anim.Clips["walk"]; int n = d.Anim.Parts.Length;
            foreach (string fname in List(s.Str(k + "feet", "")))
            {
                int p = d.Anim.Part(fname); if (p < 0 || w.Count < 4) { _f.Log("WARN walker '" + d.Id + "': foot part '" + fname + "' not in the table - no footfalls for it"); continue; }
                int m = w.Count - 1; float lo = float.MaxValue, hi = float.MinValue;
                for (int i = 0; i < m; i++) { float z = w.Data[(i * n + p) * 7 + 6]; lo = Math.Min(lo, z); hi = Math.Max(hi, z); }
                float th = lo + 0.05f * (hi - lo) + 0.01f; List<float> la = new List<float>(), li = new List<float>();
                for (int i = 0; i < m; i++)
                {
                    float z0 = w.Data[(((i + m - 1) % m) * n + p) * 7 + 6], z1 = w.Data[(i * n + p) * 7 + 6];
                    if (z0 > th && z1 <= th) la.Add((float)i / m); else if (z0 <= th && z1 > th) li.Add((float)i / m);
                }
                feet.Add(p); land.Add(la.ToArray()); lift.Add(li.ToArray());
            }
            d.Feet = feet.ToArray(); d.Land = land.ToArray(); d.Lift = lift.ToArray();
            d.Gait = d.Feet.Length > 0 && (d.StepDip != 0f || d.StepNod != 0f || d.BodySway != 0f || d.StepSound >= 0 || d.LiftSound >= 0 || d.StepShake > 0f);
            d.Cabin = d.Anim.Group("aim_yaw"); d.CabinPivot = d.Anim.Part(s.Str(k + "cabin_pivot", "neck"));
            GunDrawLoad(s, k, d);   // atst_v3_fix3
            BoltLoad(s, k, d);   // atst_v3_fix4
            bool any = d.GunDraw || !d.OffsetAll || d.AimTarget || d.HoldCap || d.Size != 1f || d.Gait || d.CabinLag != 0f || d.Accel > 0f || d.Armour || d.Health > 0f || d.CamBack != 0f || d.CamUp != 0f || d.CorpseHide || d.KeepHidden || d.CrewProtect;
            if (!any) return;
            string fl = "";
            for (int i = 0; i < d.Feet.Length; i++)
            {
                fl += (i > 0 ? ", " : "") + d.Anim.Parts[d.Feet[i]] + " lands";
                foreach (float u in d.Land[i]) fl += " " + u.ToString("0.00", CultureInfo.InvariantCulture);
                fl += " lifts"; foreach (float u in d.Lift[i]) fl += " " + u.ToString("0.00", CultureInfo.InvariantCulture);
            }
            _f.Log("atst_v3 walker '" + d.Id + "': size " + F2(d.Size) + " (stride " + F2(d.Anim.V("stride", 3f) * d.Size) + " m, probes " + F2(d.ProbeFront) + "/" + F2(d.ProbeSide) + ")"
                + " | gait " + (d.Gait ? "on: " + fl + " | dip " + F2(d.StepDip) + " nod " + F2(d.StepNod) + " sway " + F2(d.BodySway) : "off") + " lag " + F2(d.CabinLag)
                + " | accel " + F2(d.Accel) + " from " + F2(d.StartSpeed) + " to " + F2(d.MaxSpeed) + " m/s, turn " + F2(d.TurnRate) + " rad/s"
                + " | sounds step " + d.StepSound + " lift " + d.LiftSound + " fall " + d.FallSound + " | shake " + F2(d.StepShake) + " in " + F1(d.ShakeRange) + " m"
                + " | health " + (d.Health > 0f ? F1(d.Health) : "engine") + ", armour small x" + F2(d.ArmSmall) + " heavy x" + F2(d.ArmHeavy) + " rocket x" + F2(d.ArmRocket) + (d.CrewProtect ? ", crew protected" : "")
                + " | camera back +" + F2(d.CamBack * d.Size) + " m up +" + F2(d.CamBaseHeight * (d.Size - 1f) + d.CamUp * d.Size) + " m"
                + " | corpse hide " + (d.CorpseHide ? "on" : "off") + ", keep mount hidden " + (d.KeepHidden ? "on" : "off")
                + " | fix1: AI head follows " + (d.AimTarget ? "the gun's target (settle " + F1(d.AimSettle * 180f / (float)Math.PI) + " deg, wait max " + F1(d.AimWaitMax) + " s)" : "the pilot's look (old)") + ", hold cap " + (d.HoldCap ? "every frame for AI pilots" : "off")
                + " | fix2: aim_yaw_offset " + F1(d.Anim.V("aim_yaw_offset", 0f) * 180f / (float)Math.PI) + " deg on " + (d.OffsetAll ? "the whole aim_yaw group (old)" : d.OffsetParts.Length + " part(s) only: " + PartNames(d, d.OffsetParts)));
        }

        private float SizeOfMount(Agent mount)
        {
            Rig r; if (mount != null && _byMount.TryGetValue(mount, out r)) return r.D.Size;
            return 1f;
        }

        // hook in Build(), after the speed cap: health, accel ramp start, camera height adder
        private void GaitBuild(Rig r)
        {
            WalkerDef d = r.D; Agent m = r.Mount;
            r.PrevPhase = r.Phase;
            if (d.Health > 0f) { try { m.BaseHealthLimit = d.Health; m.HealthLimit = d.Health; m.Health = d.Health; } catch (Exception e) { Log("health not set: " + e.Message); } }
            if (d.Accel > 0f && d.MaxSpeed > 0f) { r.CapNow = Math.Min(d.MaxSpeed, d.StartSpeed); SetCap(r); }
            if (d.CamUp != 0f || d.CamBack != 0f) CameraHeight(r);
        }

        private void SetCap(Rig r)
        {
            if (Math.Abs(r.CapNow - r.CapSet) < 0.05f) return;
            try { r.Mount.SetMaximumSpeedLimit(r.CapNow, false); r.CapSet = r.CapNow; r.SpeedCapped = true; } catch (Exception) { r.CapSet = r.CapNow; }
        }

        private void CameraHeight(Rig r)
        {
            Monster mon = null; try { mon = r.Mount.Monster; } catch (Exception) { }
            if ((object)mon == null || _adderSet.Contains(mon.StringId)) return;
            System.Reflection.PropertyInfo pi = typeof(Monster).GetProperty("RiderCameraHeightAdder", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic);
            System.Reflection.MethodInfo set = pi != null ? pi.GetSetMethod(true) : null;
            if (set == null) { _f.Log("WARN camera height: Monster.RiderCameraHeightAdder has no setter - height unchanged"); _adderSet.Add(mon.StringId); return; }
            float orig;
            if (!_origAdder.TryGetValue(mon.StringId, out orig)) { orig = mon.RiderCameraHeightAdder; _origAdder[mon.StringId] = orig; }
            float sc = 1f; try { sc = Math.Max(0.1f, r.Mount.AgentScale); } catch (Exception) { }
            float up = r.D.CamBaseHeight * (r.D.Size - 1f) + r.D.CamUp * r.D.Size;
            set.Invoke(mon, new object[] { orig + up / sc });
            _adderSet.Add(mon.StringId);
            float target = (mon.RiderCameraHeightAdder + mon.BodyCapsulePoint1.z + mon.BodyCapsuleRadius) * sc + 1.1f;
            _f.Log("camera height for '" + r.D.Id + "' (Monster " + mon.StringId + "): rider_camera_height_adder " + F2(orig) + " -> " + F2(mon.RiderCameraHeightAdder) + " (+" + F2(up) + " m) | third-person target about " + F2(target) + " m above the feet (stock " + F2((orig + mon.BodyCapsulePoint1.z + mon.BodyCapsuleRadius) * sc + 1.1f) + ")");
        }

        // hook in Tick(), right before the root frame is made: gait extras, footfalls, speed ramp, corpse watch
        private void GaitRoot(Rig r, float dt, bool alive, ref Mat3 rootM, ref Vec3 pos)
        {
            WalkerDef d = r.D;
            if (r.State == St.Dead) { CorpseWatch(r, dt); return; }
            if (!alive) return;
            r.AliveT += dt;
            if (d.Health > 0f && !r.HealthChecked && r.AliveT > 0.5f)
            {
                r.HealthChecked = true;
                try { if (Math.Abs(r.Mount.HealthLimit - d.Health) > 0.5f && r.Mount.Health >= r.Mount.HealthLimit - 0.5f) { r.Mount.BaseHealthLimit = d.Health; r.Mount.HealthLimit = d.Health; r.Mount.Health = d.Health; Log("health of walker agent " + r.Mount.Index + " set again to " + F1(d.Health) + " (the engine had changed it)"); } } catch (Exception) { }
                if (_armLog > 0) { _armLog--; try { _f.Log("armour: walker '" + d.Id + "' agent " + r.Mount.Index + " health " + F1(r.Mount.Health) + " / " + F1(r.Mount.HealthLimit)); } catch (Exception) { } }
            }
            if (d.KeepHidden && d.HideMount && r.MountHidden) { r.HideT -= dt; if (r.HideT <= 0f) { r.HideT = 0.5f; if (VisibleNow(r.Mount)) { WkRefl.SetVisible(r.Mount, false); _sRehidden++; if (_gaitLog > 0) { _gaitLog--; _f.Log("walker '" + d.Id + "' agent " + r.Mount.Index + ": living mount was visible again - hidden"); } } } }
            // acceleration ramp of the mount's speed cap
            bool players = IsPlayers(r);
            if (d.Accel > 0f && d.MaxSpeed > 0f)
            {
                if (r.Speed >= r.CapNow - 0.35f) r.CapNow = Math.Min(d.MaxSpeed, r.CapNow + d.Accel * dt);
                else if (r.Speed < r.CapNow - 1f) r.CapNow = Math.Max(Math.Min(d.MaxSpeed, d.StartSpeed), r.Speed + 0.6f);
                if (!(d.HoldCap && !players)) SetCap(r);
            }
            if (d.HoldCap && !players && d.MaxSpeed > 0f)
            {   // fix1: the AI pilot's formation movement sets the mount's limit every update (HumanAIComponent.AdjustSpeedLimit): set ours again
                float want = d.Accel > 0f ? r.CapNow : d.MaxSpeed;
                try
                {
                    float lim = r.Mount.GetMaximumSpeedLimit(); r.LimitRead = lim;
                    if (r.CapSet > 0f && Math.Abs(lim - r.CapSet) > 0.05f) r.WinOverwrites++;
                    r.Mount.SetMaximumSpeedLimit(want, false); r.CapSet = want; r.SpeedCapped = true;
                }
                catch (Exception) { }
            }
            r.WinFrames++; r.WinDist += r.Speed * dt;
            // acceleration -> cabin lag
            float acc = (r.Speed - r.PrevSpeed) / Math.Max(0.001f, dt); r.PrevSpeed = r.Speed;
            r.AccelS += (acc - r.AccelS) * Math.Min(1f, dt * 4f);
            float lagPitch = d.CabinLag != 0f ? WkMath.Clamp(-d.CabinLag * r.AccelS, -0.08f, 0.08f) : 0f;
            // footfalls (walk clip only; phase may run backwards)
            if (d.Gait && r.Mode == "walk")
            {
                for (int i = 0; i < d.Feet.Length; i++)
                {
                    for (int j = 0; j < d.Land[i].Length; j++) if (Crossed(r.PrevPhase, r.Phase, d.Land[i][j])) Footfall(r, i, true);
                    for (int j = 0; j < d.Lift[i].Length; j++) if (Crossed(r.PrevPhase, r.Phase, d.Lift[i][j])) Footfall(r, i, false);
                }
            }
            r.PrevPhase = r.Phase;
            // jolt: quick drop on the footfall, slower recovery
            r.Jolt += dt;
            float pulse = r.Jolt < 0.06f ? r.Jolt / 0.06f : (float)Math.Exp(-(r.Jolt - 0.06f) / 0.18f);
            if (r.Jolt > 1.5f) pulse = 0f;
            float moving = Math.Min(1f, r.Speed / Math.Max(0.5f, d.MaxSpeed > 0f ? d.MaxSpeed : 3f));
            r.SwayCur += (r.SwayWant * moving - r.SwayCur) * Math.Min(1f, dt * 3f);
            r.CabPitch = lagPitch + d.StepNod * pulse * moving;
            r.CabRoll = r.SwayCur * 0.5f;
            if (d.StepDip != 0f) pos.z -= d.StepDip * d.Size * pulse * moving;
            if (d.BodySway != 0f) rootM = WkMath.Mul(rootM, WkMath.Axis(WkMath.Y, r.SwayCur));
            // measured speed (for the test): window of 10 s
            r.TopSpeed = Math.Max(r.TopSpeed, r.Speed); r.WinT += dt;
            if (r.WinT >= 10f)
            {
                if (_statLog > 0 && (d.Gait || d.Accel > 0f || d.AimTarget || d.HoldCap))
                {
                    _statLog--;
                    string src = r.AimKind == 0 ? "player look" : r.AimKind == 1 ? "pilot look (aim_follow = look)" : r.AimKind == 2 ? "gun target " + (r.AimAgent != null ? r.AimAgent.Name + "#" + r.AimAgent.Index : "?") : "forward (no target)";
                    _f.Log("stat '" + d.Id + "' agent " + r.Mount.Index + (players ? " (player)" : " (AI)") + " last 10 s: speed avg " + F2(r.WinDist / Math.Max(0.1f, r.WinT)) + " top " + F2(r.TopSpeed) + " m/s | cap " + F2(r.CapNow > 0f ? r.CapNow : d.MaxSpeed) + " (max " + F2(d.MaxSpeed) + ")"
                        + (d.HoldCap && !players ? ", mount limit read back " + F2(r.LimitRead) + ", overwritten by the AI in " + r.WinOverwrites + " of " + r.WinFrames + " frames" : "")
                        + " | footfalls " + r.WinSteps + " | head yaw " + F1(r.AimYaw * 180f / (float)Math.PI) + " deg vs body (max " + F1(d.AimYawMax * 180f / (float)Math.PI) + "), aim source " + src
                        + " | AI gun waited for the head " + r.HeadWaits + "x, fired off-axis " + r.OffAxis + "x"
                        + " | " + DrawnAngles(r));
                }
                r.WinT = 0f; r.TopSpeed = 0f; r.WinSteps = 0; r.WinDist = 0f; r.WinFrames = 0; r.WinOverwrites = 0; r.HeadWaits = 0; r.OffAxis = 0;
            }
        }

        private static bool Crossed(float a, float b, float u)
        {
            if (a == b) return false;
            return Math.Floor(a - u) != Math.Floor(b - u);
        }

        private bool IsPlayers(Rig r)
        {
            try { Agent me = Mission.MainAgent; return me != null && me.MountAgent == r.Mount; } catch (Exception) { return false; }
        }

        private void Footfall(Rig r, int foot, bool land)
        {
            WalkerDef d = r.D; int p = d.Feet[foot];
            Vec3 local = PartFrame(r, p).origin * d.Size;
            Vec3 at = r.HasFrame ? WkMath.ToWorld(r.RootFrame, local) : r.Mount.Position;
            if (land)
            {
                r.Jolt = 0f; r.Steps++; r.WinSteps++; _sFootfalls++;
                r.SwayWant = (local.x >= 0f ? 1f : -1f) * d.BodySway;     // lean over the planted foot
                if (d.StepSound >= 0) { try { Mission.MakeSound(d.StepSound, at, false, true, -1, -1); } catch (Exception) { } }
                if (d.StepShake > 0.25f) StepShake(r, at);
                if (_gaitLog > 0 && r.Steps <= 2) { _gaitLog--; _f.Log("FOOTFALL '" + d.Id + "' agent " + r.Mount.Index + (IsPlayers(r) ? " (player)" : "") + " " + d.Anim.Parts[p] + " at " + V(at) + " phase " + F2(r.Phase) + " speed " + F2(r.Speed) + " m/s | sound " + d.StepSound + " | shake " + (d.StepShake > 0.25f ? "asked" : "off")); }
            }
            else if (d.LiftSound >= 0) { try { Mission.MakeSound(d.LiftSound, at, false, true, -1, -1); } catch (Exception) { } }
        }

        // the engine's own camera shake (Mission.OnCameraShakeTriggered, private, as Explosives.cs): intensity = 1.25 - distance / radius,
        // only for distance < radius, so the call is placed above the camera at the distance that gives the wanted intensity (0.25-1)
        private void StepShake(Rig r, Vec3 foot)
        {
            Vec3 cam;
            try { cam = Mission.Scene.LastFinalRenderCameraPosition; } catch (Exception) { return; }
            WalkerDef d = r.D; float k = d.StepShake;
            if (!IsPlayers(r))
            {
                float dist = cam.Distance(foot); if (dist >= d.ShakeRange) return;
                k = 0.25f + (d.StepShake - 0.25f) * (1f - dist / d.ShakeRange);
            }
            k = Math.Min(1f, k); if (k <= 0.26f) return;
            const float R = 10f;
            Vec3 pos = cam + new Vec3(0f, 0f, R * (1.25f - k), -1f);
            try
            {
                if (!_shakeLooked) { _shakeLooked = true; _shakeField = typeof(Mission).GetField("OnCameraShakeTriggered", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic); if (_shakeField == null) _f.Log("step shake: Mission.OnCameraShakeTriggered not found - no shake"); }
                if (_shakeField == null) return;
                Delegate del = _shakeField.GetValue(Mission) as Delegate;
                if (del != null) { del.DynamicInvoke(new object[] { pos, R }); _sShakes++; }
            }
            catch (Exception e) { _shakeField = null; _f.Log("step shake failed, switched off: " + e.Message); }
        }

        // hook in PartFrame(), before the procedural collapse: the cabin (aim_yaw group) nods / leans about the neck pivot
        private MatrixFrame GaitPart(Rig r, int p, MatrixFrame f, float[] q)
        {
            if (r.State != St.Alive || (r.CabPitch == 0f && r.CabRoll == 0f) || r.D.CabinPivot < 0 || Array.IndexOf(r.D.Cabin, p) < 0) return f;
            int pi = r.D.CabinPivot * 7; Vec3 piv = new Vec3(q[pi + 4], q[pi + 5], q[pi + 6], -1f);
            Mat3 rot = WkMath.Mul(WkMath.Axis(WkMath.X, -r.CabPitch), WkMath.Axis(WkMath.Y, r.CabRoll));
            return WkMath.RotAbout(f, rot, piv);
        }

        private static MatrixFrame GaitScaled(MatrixFrame root, float s)
        {
            Mat3 m = root.rotation; m.s = m.s * s; m.f = m.f * s; m.u = m.u * s;
            return WkMath.MF(m, root.origin);
        }

        // ------------------------------------------------------------------ death: the engine mount must stay hidden under the wreck
        private bool VisibleNow(Agent a)
        {
            try { object vis = WkRefl.Get(a, "AgentVisuals"); if (vis == null) return false; object cur = WkRefl.I(vis, "GetVisible"); return cur is bool && (bool)cur; }
            catch (Exception) { return false; }
        }

        // hook in OnAgentRemoved, right after the "destroyed: parts collapse" log line
        private void GaitDeath(Rig r)
        {
            WalkerDef d = r.D;
            r.CorpseT = 0f; r.CorpseCheckT = 0f;
            if (d.FallSound >= 0) { try { Mission.MakeSound(d.FallSound, r.LastPos, false, true, -1, -1); } catch (Exception) { } }
            if (d.CorpseHide)
            {
                bool vis = VisibleNow(r.Mount); object av = null; try { av = WkRefl.Get(r.Mount, "AgentVisuals"); } catch (Exception) { }
                if (vis) { WkRefl.SetVisible(r.Mount, false); r.CorpseSeen++; _sRehidden++; }
                _f.Log("walker '" + d.Id + "' agent " + r.Mount.Index + " died: engine mount " + (av == null ? "has NO AgentVisuals any more (nothing to hide)" : vis ? "was VISIBLE at death - hidden" : "hidden at death") + "; watching the corpse");
            }
        }

        private void CorpseWatch(Rig r, float dt)
        {
            WalkerDef d = r.D; if (!d.CorpseHide) return;
            r.CorpseT += dt; r.CorpseCheckT -= dt;
            if (r.CorpseT > 5f && r.CorpseCheckT > 0f) return;
            r.CorpseCheckT = 0.5f;
            if (!VisibleNow(r.Mount)) return;
            WkRefl.SetVisible(r.Mount, false); r.CorpseSeen++; _sRehidden++;
            if (r.CorpseSeen <= 3 && _gaitLog > 0) { _gaitLog--; _f.Log("walker '" + d.Id + "' agent " + r.Mount.Index + ": the dead engine mount was visible again " + F2(r.CorpseT) + " s after death - hidden (" + r.CorpseSeen + ")"); }
        }

        // ------------------------------------------------------------------ fix2: what is DRAWN, in world angles versus the mount
        // ------------------------------------------------------------------ atst_v3_fix3: the DRAWN chin gun only
        // Owner: "the AT-ST gun needs to be visually lower on the face; where it shoots from is perfect". <id>.gun_draw_offset = x, y, z
        // (metres at the walker's size; x right, y forward, z up of the CABIN part, so the offset turns and nods with the cabin) moves the
        // parts listed in <id>.gun_draw_parts (default aim_mouthpivot = the chin gun: both barrels and their housing are one part) where
        // they are DRAWN (ApplyPose). PartFrame is not changed, so the muzzle point (TryMuzzle -> the bolts), the aim, the AI head-on check,
        // the stat angles, the ear guns, the cabin and the hull volumes stay exactly where they were. 0, 0, 0 or no key = as before.
        private void GunDrawLoad(Settings s, string k, WalkerDef d)
        {
            string raw = s.Str(k + "gun_draw_offset", "") ?? "";
            Vec3 bad = new Vec3(-9999f, 0f, 0f, -1f), v = V3(raw, bad);
            if (v.x == -9999f) { if (raw.Trim().Length > 0) _f.Log("WARN walker '" + d.Id + "': gun_draw_offset '" + raw + "' is not three numbers x, y, z - no offset"); v = Vec3.Zero; }
            d.GunDrawOffset = v;
            List<int> gp = new List<int>();
            foreach (string pn in List(s.Str(k + "gun_draw_parts", "aim_mouthpivot"))) { int pi = d.Anim.Part(pn); if (pi >= 0) gp.Add(pi); else _f.Log("WARN walker '" + d.Id + "': gun_draw_parts names '" + pn + "', not a part of the table"); }
            d.GunDrawParts = gp.ToArray();
            d.GunDraw = d.GunDrawParts.Length > 0 && v.LengthSquared > 1e-8f;
            if (raw.Trim().Length == 0 && !d.GunDraw) return;   // key absent (the AT-RT): nothing to report
            string rest = ""; int mp; Vec3 ml;
            if (d.Anim.PointPart.TryGetValue("muzzle", out mp) && d.Anim.Points.TryGetValue("muzzle", out ml))
            {
                // rest pose: every part's rotation is identity and the yaw offset turns about z, so heights add up directly
                float mz = ((mp >= 0 ? d.Anim.PivotRest[mp * 7 + 6] : 0f) + ml.z) * d.Size;
                rest = " | at rest: bolts leave the muzzle point " + F2(mz) + " m above the feet"
                    + (mp >= 0 && Array.IndexOf(d.GunDrawParts, mp) >= 0 ? ", drawn barrel tip " + F2(mz) + " -> " + F2(mz + (d.GunDraw ? v.z : 0f)) + " m" : ", the muzzle part is not in gun_draw_parts");
            }
            _f.Log("fix3 walker '" + d.Id + "': chin-gun DRAW offset " + V(v) + " m (cabin frame: x right, y forward, z up) on " + (gp.Count > 0 ? PartNames(d, d.GunDrawParts) : "no part")
                + (d.GunDraw ? "" : " -> off, drawn gun as before") + " | the drawing alone moves no muzzle / bolts / aim / hull (see the fix4 line) | drawn barrel tip vs table muzzle point "
                + F2(d.GunDraw ? v.Length : 0f) + " m (+ " + F2(0.015f * d.Size) + " m baked: the table's muzzle point sits just past one barrel tip)" + rest);
        }

        // hook in ApplyPose (drawing only): shift a listed part by the offset, in the cabin part's axes, in table units (the root carries the size)
        private MatrixFrame GunDrawShift(Rig r, int p, MatrixFrame f)
        {
            WalkerDef d = r.D;
            if (Array.IndexOf(d.GunDrawParts, p) < 0) return f;
            Mat3 cab = d.CabinPart >= 0 ? PartFrame(r, d.CabinPart).rotation : Mat3.Identity;
            Vec3 o = d.GunDrawOffset * (1f / d.Size);
            f.origin = f.origin + cab.s * o.x + cab.f * o.y + cab.u * o.z;
            return f;
        }

        // hook at the end of ApplyPose: once per walker, about 60 drawn frames after it appears, the DRAWN barrel tip (the gun entity's own
        // global frame applied to the table's muzzle point) against the muzzle point the bolts leave from (the TryMuzzle formula)
        private void GunDrawCheck(Rig r)
        {
#if !WR_NO_DRAW
            if (r.GunDrawN < 0 || r.State != St.Alive || !r.HasFrame) return;
            if (++r.GunDrawN < 60) return;
            r.GunDrawN = -1;
            try
            {
                WalkerDef d = r.D; WkAnim an = d.Anim; int mp; Vec3 ml;
                if (!an.PointPart.TryGetValue("muzzle", out mp) || !an.Points.TryGetValue("muzzle", out ml) || mp < 0 || r.P == null || (object)r.P[mp] == null) return;
                Vec3 muzzle = WkMath.ToWorld(r.RootFrame, ((d.BoltsFollow || d.TwinCentre) ? BoltBase(r, mp, ml) : WkMath.ToWorld(PartFrame(r, mp), ml)) * d.Size);   // atst_v3_fix4: the point TryMuzzle returns
                MatrixFrame g = r.P[mp].GetGlobalFrame();
                Vec3 tip = WkMath.ToWorld(g, d.TwinCentre ? new Vec3(ml.x, 0f, ml.z, -1f) : ml), dw = tip - muzzle;   // atst_v3_fix4: centred = the drawn gun's centre line
                Mat3 cab = WkMath.Mul(r.RootFrame.rotation, d.CabinPart >= 0 ? PartFrame(r, d.CabinPart).rotation : Mat3.Identity);
                Vec3 dl = new Vec3(Vec3.DotProduct(dw, cab.s), Vec3.DotProduct(dw, cab.f), Vec3.DotProduct(dw, cab.u), -1f);
                float feet = r.RootFrame.origin.z;
                _f.Log("fix3 check '" + d.Id + "' agent " + r.Mount.Index + (IsPlayers(r) ? " (player)" : " (AI)") + ": bolt muzzle point " + F2(muzzle.z - feet) + " m above the walker root, drawn barrel tip "
                    + F2(tip.z - feet) + " m | tip - muzzle " + V(dl) + " m (cabin x right, y forward, z up), distance " + F2(dw.Length) + " m | setting " + V(d.GunDrawOffset)
                    + " | fix4 bolts follow " + (d.BoltsFollow ? "on" : "off") + ", twin centre " + (d.TwinCentre ? "on (tip = drawn centre line)" : "off")
                    + " (expected: tip - muzzle = " + (d.BoltsFollow ? "0,0,0" : "the setting") + "; a few cm more while walking = one frame of motion)");
            }
            catch (Exception e) { r.GunDrawN = -1; _f.Log("fix3 check failed: " + e.Message); }
#endif
        }

        // ------------------------------------------------------------------ atst_v3_fix4: where the bolts leave
        // <id>.bolts_follow_gun = 1: the bolt start point moves with <id>.gun_draw_offset (same shift as the drawn chin gun, GunDrawShift on the
        // muzzle part's frame, so it turns and nods with the cabin). <id>.twin_centre = 1: the start point is the table's muzzle point moved
        // onto the chin gun's centre line (part-local y = 0; the barrels are at y +/-0.085, the muzzle point on the +y one), so AtstGun.cs's
        // twin shift (+/- twin/2 across the shot) puts the two bolts either side of the gun's middle. Both 0 / absent = as before (AT-RT).
        // Used by TryMuzzle = AtrtGun.Muzzle(): bolt spawn, muzzle flash, shot sound and echo position, AI lead / arc / pick / line of fire.
        private void BoltLoad(Settings s, string k, WalkerDef d)
        {
            d.BoltsFollow = s.B(k + "bolts_follow_gun", false);
            d.TwinCentre = s.B(k + "twin_centre", false);
            bool keyed = s.Str(k + "bolts_follow_gun", "").Trim().Length > 0 || s.Str(k + "twin_centre", "").Trim().Length > 0;
            if (!keyed && !d.GunDraw) return;   // keys absent (the AT-RT): nothing to report
            string rest = " | at rest: no muzzle point on a part in the table";
            try
            {
                int mp; Vec3 ml;
                if (d.Anim.PointPart.TryGetValue("muzzle", out mp) && d.Anim.Points.TryGetValue("muzzle", out ml) && mp >= 0)
                {
                    MatrixFrame g = RestPartFrame(d, mp);
                    Mat3 cab = d.CabinPart >= 0 ? RestPartFrame(d, d.CabinPart).rotation : Mat3.Identity;
                    bool drawn = d.GunDraw && Array.IndexOf(d.GunDrawParts, mp) >= 0;
                    Vec3 shift = drawn ? cab.s * d.GunDrawOffset.x + cab.f * d.GunDrawOffset.y + cab.u * d.GunDrawOffset.z : Vec3.Zero;   // metres
                    Vec3 cl = new Vec3(ml.x, 0f, ml.z, -1f);
                    Vec3 old = WkMath.ToWorld(g, ml) * d.Size;                                    // before fix4: the table's muzzle point
                    Vec3 ctr = WkMath.ToWorld(g, cl) * d.Size + shift;                            // the DRAWN gun's centre line at the muzzle depth
                    Vec3 bas = WkMath.ToWorld(g, d.TwinCentre ? cl : ml) * d.Size + (d.BoltsFollow ? shift : Vec3.Zero);
                    Vec3 dir = cab.f; dir.z = 0f; if (dir.LengthSquared < 1e-6f) dir = new Vec3(0f, 1f, 0f, -1f); dir.Normalize();
                    Vec3 side = Vec3.CrossProduct(dir, Vec3.Up); side.Normalize();               // AtstGun.cs TwinShift: dir x up
                    float twin = -1f;
                    try { Settings gs = Swtc.ReadSettings("sw_atrt_gun.txt"); if (gs != null) twin = gs.F(k + "twin", 0f); } catch (Exception) { }
                    float half = twin > 0f ? 0.5f * twin * d.Size : 0f;
                    float lb = Vec3.DotProduct(bas - ctr, side), lo = Vec3.DotProduct(old - ctr, side);
                    rest = " | at rest, shooting straight ahead: bolts leave " + F2(bas.z) + " m above the feet (before fix4 " + F2(old.z) + " m; drawn barrels " + F2(old.z + shift.z) + " m)"
                        + ", twin bolts " + Sg(lb + half) + " / " + Sg(lb - half) + " m from the drawn gun's centre line (+ = right; before fix4 " + Sg(lo + half) + " / " + Sg(lo - half) + " m)"
                        + " | twin " + (twin < 0f ? "n/a (sw_atrt_gun.txt not read)" : F2(twin) + " x size " + F2(d.Size) + " = " + F2(2f * half) + " m (sw_atrt_gun.txt " + k + "twin)")
                        + ", muzzle_forward adds distance along the shot only" + (d.BoltsFollow && !drawn ? " | NOTE bolts_follow_gun is on but no draw offset on the muzzle part: nothing to follow" : "");
                }
            }
            catch (Exception e) { rest = " | rest numbers failed: " + e.Message; }
            _f.Log("fix4 walker '" + d.Id + "': bolts follow gun " + (d.BoltsFollow ? "ON" : "off") + ", twin centre " + (d.TwinCentre ? "ON" : "off")
                + " | bolt start point used for spawn, flash, sound, AI lead / arc / line of fire (TryMuzzle); aim still at the target" + rest);
        }

        private static string Sg(float v) { return (v >= 0f ? "+" : "") + F2(v); }

        // walker-space (table units) point the bolts leave from, for TryMuzzle and the fix3 check: table muzzle point, onto the gun's centre
        // line (twin_centre), shifted with the drawn gun (bolts_follow_gun; GunDrawShift only moves the listed parts when the offset is set)
        private Vec3 BoltBase(Rig r, int pp, Vec3 local)
        {
            WalkerDef d = r.D;
            if (pp < 0) return local;
            if (d.TwinCentre) local = new Vec3(local.x, 0f, local.z, -1f);
            MatrixFrame f = PartFrame(r, pp);
            if (d.BoltsFollow && d.GunDraw) f = GunDrawShift(r, pp, f);
            return WkMath.ToWorld(f, local);
        }

        // PartFrame at rest for the load log: idle frame 0, aim yaw 0 + the table's aim_yaw_offset on the offset parts (fix2), pitch 0, no gait
        private static MatrixFrame RestPartFrame(WalkerDef d, int p)
        {
            WkAnim an = d.Anim; float[] q = an.PivotRest; int i = p * 7;
            MatrixFrame f = WkMath.MF(WkMath.QM(q[i], q[i + 1], q[i + 2], q[i + 3]), new Vec3(q[i + 4], q[i + 5], q[i + 6], -1f));
            int[] gy = an.Group("aim_yaw"), gp = an.Group("aim_pitch");
            bool inY = Array.IndexOf(gy, p) >= 0, inP = Array.IndexOf(gp, p) >= 0;
            float yaw = d.OffsetAll || Array.IndexOf(d.OffsetParts, p) >= 0 ? an.V("aim_yaw_offset", 0f) : 0f;
            if ((inY || inP) && gy.Length > 0 && Math.Abs(yaw) > 1e-4f) { int py = gy[0] * 7; Vec3 piv = new Vec3(q[py + 4], q[py + 5], q[py + 6], -1f); f = WkMath.RotAbout(f, WkMath.Axis(WkMath.Z, yaw), piv); }
            return f;
        }

        private static string PartNames(WalkerDef d, int[] ps)
        {
            string s = ""; for (int i = 0; i < ps.Length; i++) s += (i > 0 ? ", " : "") + d.Anim.Parts[ps[i]]; return s;
        }
        private static float Bearing(Vec3 v) { return (float)Math.Atan2(-v.x, v.y); }
        private static string Deg(float a) { return F1(WkMath.Wrap(a) * 180f / (float)Math.PI); }
        // cabin forward = the head part's +y axis (its mesh faces +y in the table's walker space); chin guns = the gun part's -x axis
        // (its barrels lie along -x in the table's walker space); body = the drawn root. All versus the engine mount's forward; + = left.
        private string DrawnAngles(Rig r)
        {
            try
            {
                if (!r.HasFrame) return "drawn angles: no frame yet";
                float mount = Bearing(r.Mount.Frame.rotation.f); Mat3 root = r.RootFrame.rotation; string s = "drawn vs mount forward:";
                if (r.D.CabinPart >= 0) s += " cabin " + Deg(Bearing(WkMath.Mul(root, PartFrame(r, r.D.CabinPart).rotation.f)) - mount);
                if (r.D.GunPart >= 0) s += ", chin guns " + Deg(Bearing(WkMath.Mul(root, WkMath.Mul(PartFrame(r, r.D.GunPart).rotation, new Vec3(-1f, 0f, 0f, -1f)))) - mount);
                s += ", body " + Deg(r.Yaw - mount) + " deg (+ = left)";
                return s;
            }
            catch (Exception) { return "drawn angles n/a"; }
        }

        // ------------------------------------------------------------------ fix1: whose aim drives the head
        private void NoteTargetOf(Agent mount, Agent target)
        {
            Rig r; if (mount == null || !_byMount.TryGetValue(mount, out r)) return;
            r.AimAgent = target; r.AimNoteT = _time;
        }

        private Vec3 HeadPivotWorld(Rig r)
        {
            int[] gy = r.D.Anim.Group("aim_yaw");
            if (gy.Length == 0 || !r.HasFrame) return r.Mount.Position + new Vec3(0f, 0f, 4f * r.D.Size, -1f);
            int i = gy[0] * 7; Vec3 piv = new Vec3(r.Pose[i + 4], r.Pose[i + 5], r.Pose[i + 6], -1f);
            return WkMath.ToWorld(r.RootFrame, piv * r.D.Size);
        }

        // hook in Aim(): the look direction that turns the head. Player = his own look; AI pilot of an aim_follow = target walker = the
        // gun's target, else straight ahead; aim_follow = look (AT-RT, default) = the rider's LookDirection exactly as before.
        private Vec3 AimLook(Rig r, Agent rider, Mat3 rootM)
        {
            bool player = rider.IsMainAgent || rider.Controller == AgentControllerType.Player;
            if (player || !r.D.AimTarget) { r.AimKind = player ? 0 : 1; return rider.LookDirection; }
            Agent t = r.AimAgent;
            if (t != null && t.IsActive() && _time - r.AimNoteT < 6f)
            {
                Vec3 dir = t.Position + new Vec3(0f, 0f, 1.2f, -1f) - HeadPivotWorld(r);
                if (dir.LengthSquared > 0.01f) { dir.Normalize(); r.AimKind = 2; return dir; }
            }
            r.AimKind = 3; return rootM.f;
        }

        // AtstHooks.Head: the AI gun asks before each shot; false = wait (the head still turns), true after aim_wait_max anyway
        private bool HeadOnOf(Agent mount, Vec3 aimPoint)
        {
            Rig r; if (mount == null || !_byMount.TryGetValue(mount, out r) || !r.D.AimTarget || r.State != St.Alive || !r.HasFrame) return true;
            Vec3 d = aimPoint - HeadPivotWorld(r); Mat3 m = r.RootFrame.rotation;
            float lx = Vec3.DotProduct(d, m.s), ly = Vec3.DotProduct(d, m.f);
            float want = WkMath.Clamp((float)Math.Atan2(-lx, ly), -r.D.AimYawMax, r.D.AimYawMax);
            if (Math.Abs(WkMath.Wrap(want - r.AimYaw)) <= r.D.AimSettle) { r.HeadWaitStart = -1f; return true; }
            if (r.HeadWaitStart < 0f) { r.HeadWaitStart = _time; r.HeadWaits++; }
            if (_time - r.HeadWaitStart >= r.D.AimWaitMax) { r.HeadWaitStart = -1f; r.OffAxis++; return true; }
            return false;
        }

        // ------------------------------------------------------------------ armour
        private float Class(WalkerDef d, ItemObject ammo, Agent shooter, out string name)
        {
            string a = (object)ammo != null ? ammo.StringId : "", w = "";
            try
            {
                if (shooter != null && shooter.IsActive())
                {
                    EquipmentIndex wi = shooter.GetPrimaryWieldedItemIndex();
                    if (wi != EquipmentIndex.None) { MissionWeapon mw = shooter.Equipment[wi]; if (!mw.IsEmpty && (object)mw.Item != null) w = mw.Item.StringId; }
                }
            }
            catch (Exception) { }
            if (Has(d.RocketIds, a, w)) { name = "rocket"; return d.ArmRocket; }
            if (Has(d.HeavyIds, a, w)) { name = "heavy"; return d.ArmHeavy; }
            name = "small"; return d.ArmSmall;
        }
        private static bool Has(string[] ids, string a, string w)
        {
            for (int i = 0; i < ids.Length; i++)
                if (a.IndexOf(ids[i], StringComparison.OrdinalIgnoreCase) >= 0 || (w.Length > 0 && w.IndexOf(ids[i], StringComparison.OrdinalIgnoreCase) >= 0)) return true;
            return false;
        }

        // AtstHooks.Armour: the code hull of AtstGun.cs asks before it registers its blow
        private float ArmourOf(Agent mount, ItemObject ammo, Agent shooter)
        {
            Rig r; if (mount == null || !_byMount.TryGetValue(mount, out r) || !r.D.Armour) return 1f;
            string c; float k = Class(r.D, ammo, shooter, out c);
            AtstHooks.LastNote = " (class " + c + " x" + F2(k) + ")";
            _sArmHits++;
            return k;
        }

        // engine missile hits on an armoured walker (legs = the engine capsule) or on its hidden pilot. Mission.MissileHitCallback has
        // already registered the blow (Deflect.cs notes); the share above the class is given back here, at once.
        public override void OnMissileHit(Agent attacker, Agent victim, bool isCanceled, AttackCollisionData collisionData)
        {
            if (_f.Off || victim == null || isCanceled || _rigs.Count == 0) return;
            try
            {
                Rig r = null; bool crew = false;
                if (!_byMount.TryGetValue(victim, out r))
                {
                    Agent mt = null; try { mt = victim.MountAgent; } catch (Exception) { }
                    if (mt == null || !_byMount.TryGetValue(mt, out r) || !r.D.CrewProtect) return;
                    crew = true;
                }
                if (r.State != St.Alive || !(r.D.Armour || crew)) return;
                int dmg = collisionData.InflictedDamage;
                if (dmg <= 0 || dmg > 100000) return;
                ItemObject ammo = null; int idx = collisionData.AffectorWeaponSlotOrMissileIndex;
                MBReadOnlyList<Mission.Missile> ml = Mission.MissilesList;
                if (ml != null) for (int i = 0; i < ml.Count; i++) if (ml[i] != null && ml[i].Index == idx) { if (!ml[i].Weapon.IsEmpty) ammo = ml[i].Weapon.Item; break; }
                string c = "none"; float k = 1f; if (r.D.Armour) k = Class(r.D, ammo, attacker, out c);
                Agent mount = r.Mount; float before = mount.Health;
                if (crew)
                {
                    if (!victim.IsActive() || !mount.IsActive()) return;
                    victim.Health = Math.Min(victim.HealthLimit, victim.Health + dmg);        // the pilot sits inside: his hit goes to the walker
                    int moved = Math.Max(0, (int)Math.Round(dmg * k));
                    if (moved > 0) Transfer(mount, attacker, moved, collisionData.CollisionGlobalPosition);
                    _sCrewMoved++;
                    if (_armLog > 0) { _armLog--; _f.Log("ARMOUR crew hit moved: pilot " + victim.Name + "#" + victim.Index + " of walker '" + r.D.Id + "' agent " + mount.Index + " hit by " + (attacker != null ? attacker.Name + "#" + attacker.Index : "?") + " (" + ((object)ammo != null ? ammo.StringId : "?") + ") class " + c + " x" + F2(k) + ": engine damage " + dmg + " -> walker " + moved + " | walker health " + F1(before) + " -> " + F1(mount.Health)); }
                    return;
                }
                if (!mount.IsActive() || k >= 1f) return;
                float back = dmg * (1f - k);
                mount.Health = Math.Min(mount.HealthLimit, mount.Health + back);
                _sArmHits++; r.ArmHits++;
                if (_armLog > 0) { _armLog--; _f.Log("ARMOUR hit on walker '" + r.D.Id + "' agent " + mount.Index + " by " + (attacker != null ? attacker.Name + "#" + attacker.Index : "?") + " (" + ((object)ammo != null ? ammo.StringId : "?") + ") class " + c + " x" + F2(k) + ": engine damage " + dmg + " -> " + (int)Math.Round(dmg * k) + " | health " + F1(before + dmg) + " -> " + F1(mount.Health)); }
            }
            catch (Exception e) { Fail("OnMissileHit", e); }
        }

        // a blow on the walker for a hit its crew took (the Explosives.cs / AtstGun.cs construction: kill credit to the shooter)
        private void Transfer(Agent mount, Agent shooter, int damage, Vec3 at)
        {
            Vec3 dir = mount.Position - at; dir.z = 0f; if (dir.LengthSquared < 1e-4f) dir = new Vec3(0f, 1f, 0f, -1f); dir.Normalize();
            Blow b = new Blow(shooter != null ? shooter.Index : -1);
            b.DamageCalculated = true; b.BaseMagnitude = damage; b.InflictedDamage = damage; b.DamageType = DamageTypes.Pierce;
            b.BoneIndex = 0; b.VictimBodyPart = BoneBodyPartType.Chest; b.BlowFlag = BlowFlags.None; b.Direction = dir; b.SwingDirection = dir; b.GlobalPosition = at;
            b.WeaponRecord.FillAsMeleeBlow(null, null, -1, 0);
            AttackCollisionData acd = AttackCollisionData.GetAttackCollisionDataForDebugPurpose(
                false, false, false, true, false, false, false, false, false, false, false, false,
                CombatCollisionResult.StrikeAgent, -1, 0, (int)DamageTypes.Pierce, b.BoneIndex, BoneBodyPartType.Chest, (sbyte)-1, Agent.UsageDirection.AttackLeft, -1,
                (CombatHitResultFlags)0, 0.5f, 0.6f, 0f, 0f, 0f, 0f, 0f, 0f,
                Vec3.Up, b.Direction, b.GlobalPosition, Vec3.Zero, Vec3.Zero, mount.Velocity, Vec3.Up);
            mount.RegisterBlow(b, ref acd);
        }

        // ------------------------------------------------------------------ once per frame (hook after the rig loop of OnMissionTick)
        private void GaitFrame(float dt)
        {
            Rig cr = null;
            try
            {
                Agent me = Mission.MainAgent;
                if (me != null && me.IsActive())
                {
                    Agent mt = me.MountAgent; Rig x;
                    if (mt != null && _byMount.TryGetValue(mt, out x) && x.State == St.Alive && x.D.CamBack != 0f) cr = x;
                }
            }
            catch (Exception) { cr = null; }
            if (cr != null || _camSet) CamDistance(cr != null ? cr.D.CamBack * cr.D.Size : 0f, cr);
            _gaitSummaryT -= dt;
            if (_gaitSummaryT <= 0f) { _gaitSummaryT = 30f; if (_sFootfalls + _sArmHits + _sRehidden + _sCrewMoved > 0) _f.Log("atst_v3 summary: footfalls " + _sFootfalls + ", step shakes " + _sShakes + ", armour hits " + _sArmHits + ", crew hits moved " + _sCrewMoved + ", engine mounts hidden again " + _sRehidden + ", camera offset " + (_camSet ? "on" : "off")); }
        }

        private void CamDistance(float want, Rig r)
        {
            try
            {
                TaleWorlds.MountAndBlade.View.Screens.MissionScreen ms = TaleWorlds.ScreenSystem.ScreenManager.TopScreen as TaleWorlds.MountAndBlade.View.Screens.MissionScreen;
                if (ms == null) return;
                if (!_camLooked)
                {
                    _camLooked = true;
                    _camField = typeof(TaleWorlds.MountAndBlade.View.Screens.MissionScreen).GetField("_cameraSpecialTargetDistanceToAdd", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
                    if (_camField == null || _camField.FieldType != typeof(float)) { _camField = null; _f.Log("WARN camera distance: MissionScreen._cameraSpecialTargetDistanceToAdd not found - distance unchanged"); }
                }
                if (_camField == null) { _camSet = false; return; }
                object cur = _camField.GetValue(ms);
                if (!(cur is float) || Math.Abs((float)cur - want) > 0.001f) _camField.SetValue(ms, want);
                _camSet = want != 0f;
                if (r != null && !_camLogged) { _camLogged = true; _f.Log("camera: player rides walker '" + r.D.Id + "' agent " + r.Mount.Index + ": third-person distance +" + F2(want) + " m (camera_back " + F2(r.D.CamBack) + " x size " + F2(r.D.Size) + "); first person unchanged"); }
            }
            catch (Exception e) { _camField = null; _camSet = false; _f.Log("camera distance failed, switched off: " + e.Message); }
        }

        // hook at the top of RestoreAll (mission end / fail-soft): camera back to stock
        private void GaitRestore()
        {
            try { if (_camSet) CamDistance(0f, null); } catch (Exception) { }
            try
            {
                for (int i = 0; i < _rigs.Count; i++)
                {
                    Monster mon = null; try { mon = _rigs[i].Mount.Monster; } catch (Exception) { }
                    float orig;
                    if ((object)mon == null || !_adderSet.Contains(mon.StringId) || !_origAdder.TryGetValue(mon.StringId, out orig)) continue;
                    System.Reflection.PropertyInfo pi = typeof(Monster).GetProperty("RiderCameraHeightAdder", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic);
                    System.Reflection.MethodInfo set = pi != null ? pi.GetSetMethod(true) : null;
                    if (set != null) set.Invoke(mon, new object[] { orig });
                    _adderSet.Remove(mon.StringId);
                }
            }
            catch (Exception) { }
        }
    }
#endif
}
