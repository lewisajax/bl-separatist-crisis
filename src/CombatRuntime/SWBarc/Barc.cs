using System;
using System.Collections.Generic;
using System.IO;
using Path = System.IO.Path;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace SWBarc
{
    // This is NOT a mounting or animation controller. Native playback remains untouched.
    public class Entry : MBSubModuleBase
    {
        public override void OnMissionBehaviorInitialize(Mission mission)
        {
            base.OnMissionBehaviorInitialize(mission);
            mission.AddMissionBehavior(new BarcFormationAndGrip());
        }
    }

    public static class BarcMath
    {
        // Use the installed game's cavalry geometry, not a multiplier on the
        // current spacing (which would expand repeatedly after each order).
        public static int TargetSpacing(int stock, float diameter)
        {
            float d = Math.Max(1.0f, diameter);
            float x0 = d + Formation.GetDefaultUnitInterval(true, stock);
            float y0 = d + Formation.GetDefaultUnitDistance(true, stock);
            int best = stock;
            float bestError = float.MaxValue;
            for (int s = stock; s <= 24; s++)
            {
                float x = d + Formation.GetDefaultUnitInterval(true, s);
                float y = d + Formation.GetDefaultUnitDistance(true, s);
                if (y < 4.75f) continue; // BARC's existing mesh is ~4.74 m long.
                float a = x / x0 - 2f, b = y / y0 - 2f;
                float err = a * a + b * b;
                if (err < bestError) { bestError = err; best = s; }
            }
            return best;
        }

        // Keep the target on the animated mount's attachment bone, not the
        // rider's chest. These are the same rigid-frame operations used in the game.
        public static MatrixFrame Capture(MatrixFrame seat, MatrixFrame hand)
        {
            return seat.TransformToLocal(ref hand);
        }

        public static MatrixFrame Target(MatrixFrame seat, MatrixFrame local)
        {
            return seat.TransformToParent(ref local);
        }
    }

    public class BarcFormationAndGrip : MissionBehavior
    {
        public override MissionBehaviorType BehaviorType { get { return MissionBehaviorType.Other; } }

        private sealed class GripState
        {
            public Agent Mount;
            public bool HasGrip, Applied;
            public MatrixFrame Grip;
            public float NeutralTime, DiagnosticTime;
        }
        private sealed class SpacingState
        {
            public ArrangementOrder.ArrangementOrderEnum Order;
            public int Target;
            public bool Initialized, Refused;
        }

        private readonly Dictionary<Agent, GripState> grips = new Dictionary<Agent, GripState>();
        private readonly Dictionary<Formation, SpacingState> formations = new Dictionary<Formation, SpacingState>();
        private readonly List<Agent> stale = new List<Agent>();
        private readonly HashSet<Agent> seen = new HashSet<Agent>();
        private readonly HashSet<Formation> barcFormations = new HashSet<Formation>();

        private bool loaded, spacingEnabled = true, gripEnabled = true;
        private bool sharedValid;
        private MatrixFrame sharedGrip;
        private float sharedScale;
        private float timer;
        private int applied, refused, samples, spaced, errors, logs, gripChecks;
        private readonly Dictionary<int,string> actionNames = new Dictionary<int,string>();
        private static string ModuleRoot
        {
            get { return Path.GetFullPath(Path.Combine(Path.GetDirectoryName(typeof(Entry).Assembly.Location), "..", "..")); }
        }
        private void Load()
        {
            loaded = true;
            try
            {
                string p = Path.Combine(ModuleRoot, "ModuleData", "swsc_barc_followup.txt");
                if (!File.Exists(p)) return;
                foreach (string line in File.ReadAllLines(p))
                {
                    if (line.Trim() == "spacing=0") spacingEnabled = false;
                    if (line.Trim() == "grip=0") gripEnabled = false;
                }
            }
            catch (Exception e) { Log("config: " + e.Message); }
        }
        private void Log(string line)
        {
            if (logs++ >= 28) return;
            try
            {
                File.AppendAllText(Path.Combine(ModuleRoot, "barc_spacing_grip.log"),
                    DateTime.Now.ToString("HH:mm:ss") + " " + line + Environment.NewLine);
            }
            catch { }
        }
        private static bool IsBike(Agent a)
        {
            return a != null && a.IsActive() && a.IsMount && a.Monster != null &&
                a.Monster.StringId == "swsc_barc_speeder_monster";
        }
        private static bool IsBarcRider(Agent a)
        {
            return a != null && a.IsHuman && a.IsActive() && IsBike(a.MountAgent);
        }
        private static bool HasBarcPistol(Agent a)
        {
            EquipmentIndex wi = a.GetPrimaryWieldedItemIndex();
            if (wi == EquipmentIndex.None) return false;
            MissionWeapon w = a.Equipment[wi];
            return !w.IsEmpty && w.Item != null && w.Item.StringId == "swsc_barc_dl18_pistol";
        }
        private static bool Contains(string s, string token)
        {
            return s != null && s.IndexOf(token, StringComparison.Ordinal) >= 0;
        }
        private string ActionName(ActionIndexCache action)
        {
            if (action.Index <= 0) return "";
            string n;
            if (!actionNames.TryGetValue(action.Index, out n))
            {
                n = action.GetName() ?? "";
                actionNames[action.Index] = n;
            }
            return n;
        }
        private static bool IsCarry(string s)
        {
            return Contains(s, "barc_rider_carry") ||
                Contains(s, "camel_rider_stand_crossbow") ||
                Contains(s, "camel_rider_idle_crossbow");
        }
        private static bool IsCombat(string s)
        {
            return Contains(s, "barc_rider_aim") || Contains(s, "barc_rider_ready") ||
                Contains(s, "barc_rider_release") || Contains(s, "barc_rider_reload") ||
                Contains(s, "barc_rider_lower");
        }
        private static bool Forward(Agent rider, Agent bike)
        {
            Vec3 a = rider.LookDirection;
            Vec3 b = bike.Frame.rotation.f;
            float n = (float)Math.Sqrt((a.x*a.x+a.y*a.y)*(b.x*b.x+b.y*b.y));
            return n > .0001f && (a.x*b.x+a.y*b.y)/n > .97f;
        }
        private static bool Valid(MatrixFrame f)
        {
            return !float.IsNaN(f.origin.x) && !float.IsNaN(f.origin.y) &&
                !float.IsNaN(f.origin.z) && f.origin.LengthSquared < 9f;
        }
        private static MatrixFrame SeatFrame(Agent bike)
        {
            MatrixFrame b = bike.AgentVisuals.GetGlobalFrame();
            MatrixFrame seat = bike.GetBoneEntitialFrame(bike.Monster.RiderSitBoneIndex, true);
            return b.TransformToParent(ref seat);
        }
        private static MatrixFrame HandFrame(Agent rider)
        {
            MatrixFrame b = rider.AgentVisuals.GetGlobalFrame();
            Skeleton sk = rider.AgentVisuals.GetSkeleton();
            MatrixFrame hand = sk.GetBoneEntitialFrameWithIndex(rider.Monster.OffHandBoneIndex);
            return b.TransformToParent(ref hand);
        }
        private static void ClearGrip(Agent a, GripState st)
        {
            if (st.Applied && a != null && a.IsActive()) a.ClearHandInverseKinematics();
            st.Applied = false;
        }

        private void Grip(Agent a, float dt)
        {
            Agent bike = a.MountAgent;
            GripState st;
            if (!grips.TryGetValue(a, out st))
            {
                st = new GripState(); st.Mount = bike; grips.Add(a, st);
            }
            if (st.Mount != bike)
            {
                ClearGrip(a, st);
                st = new GripState(); st.Mount = bike; grips[a] = st;
            }
            if (!HasBarcPistol(a) || a.AgentVisuals == null || bike.AgentVisuals == null || a.Monster == null || a.Monster.OffHandBoneIndex < 0 || bike.Monster.RiderSitBoneIndex < 0)
            {
                ClearGrip(a, st); st.NeutralTime = 0; return;
            }
            Agent.ActionCodeType a0 = a.GetCurrentActionType(0), a1 = a.GetCurrentActionType(1);
            if (a0 == Agent.ActionCodeType.Mount || a0 == Agent.ActionCodeType.Dismount ||
                a1 == Agent.ActionCodeType.Mount || a1 == Agent.ActionCodeType.Dismount)
            {
                ClearGrip(a, st); st.NeutralTime = 0; return;
            }
            string n0 = ActionName(a.GetCurrentAction(0)), n1 = ActionName(a.GetCurrentAction(1));
            bool combat = a0 == Agent.ActionCodeType.ReadyRanged || a0 == Agent.ActionCodeType.ReleaseRanged ||
                a0 == Agent.ActionCodeType.Reload || a1 == Agent.ActionCodeType.ReadyRanged ||
                a1 == Agent.ActionCodeType.ReleaseRanged || a1 == Agent.ActionCodeType.Reload ||
                IsCombat(n0) || IsCombat(n1);
            bool forward = Forward(a, bike);
            bool carry = !combat && (IsCarry(n0) || IsCarry(n1)) && forward;

            // Learn only from the actual approved neutral carry playback.
            // Never learn from an aiming or already IK-modified hand.
            if (carry && !st.HasGrip)
            {
                ClearGrip(a, st);
                st.NeutralTime += Math.Min(dt, .1f);
                if (st.NeutralTime >= .25f)
                {
                    MatrixFrame seat = SeatFrame(bike);
                    MatrixFrame hand = HandFrame(a);
                    MatrixFrame local = BarcMath.Capture(seat, hand);
                    if (Valid(local))
                    {
                        st.Grip = local; st.HasGrip = true; samples++;
                        if (!sharedValid)
                        {
                            sharedGrip = local; sharedScale = bike.AgentScale; sharedValid = true;
                        }
                        if (samples <= 4) Log("grip calibrated rider=" + a.Index + " mount-local=" + local.origin);
                    }
                }
                return; // neutral approved pose remains native and unmodified.
            }
            if (!carry) st.NeutralTime = 0;

            // Lock for the entire combat/turning interval. Right hand is explicitly
            // unspecified so the native shooting arm and weapon tracking stay intact.
            if (carry)
            {
                ClearGrip(a, st); return;
            }
            if (!combat && forward)
            {
                ClearGrip(a, st); return;
            }
            if (!st.HasGrip && (!sharedValid || Math.Abs(bike.AgentScale-sharedScale) > .01f))
            {
                ClearGrip(a, st); return; // no guessed handle location.
            }
            MatrixFrame lockLocal = st.HasGrip ? st.Grip : sharedGrip;
            MatrixFrame left = BarcMath.Target(SeatFrame(bike), lockLocal);
            if (st.Applied && gripChecks < 8)
            {
                st.DiagnosticTime += Math.Min(dt,.1f);
                if (st.DiagnosticTime >= .5f)
                {
                    st.DiagnosticTime = 0;
                    gripChecks++;
                    MatrixFrame actual = HandFrame(a);
                    Log("grip contact check rider=" + a.Index + " error_m=" + (actual.origin-left.origin).Length.ToString("0.000") + " action=" + n1);
                }
            }
            MatrixFrame right = MatrixFrame.Zero;
            if (a.SetHandInverseKinematicsFrame(ref left, ref right))
            {
                if (!st.Applied && applied == 0) Log("left grip IK accepted; right hand unchanged");
                st.Applied = true; applied++;
            }
            else
            {
                refused++;
                if (refused == 1) Log("native engine refused left-hand IK; no pose override forced");
                ClearGrip(a, st);
            }
        }

        private void Space(Formation f)
        {
            if (f == null || f.CountOfUnits < 2) return;
            // Native spacing is formation-wide. Do not alter mixed or unrelated formations.
            int count = 0, bikes = 0;
            foreach (Agent a in f.GetUnitsWithoutDetachedOnes())
            {
                if (a == null || !a.IsActive()) continue;
                count++;
                if (IsBarcRider(a)) bikes++;
            }
            if (count < 2 || bikes != count) return;

            var order = f.ArrangementOrder.OrderEnum;
            int stock = ArrangementOrder.GetUnitSpacingOf(order);
            int target = BarcMath.TargetSpacing(stock, f.UnitDiameter);
            if (f.UnitSpacing >= target) return;
            SpacingState st;
            if (!formations.TryGetValue(f, out st)) { st = new SpacingState(); formations.Add(f, st); }
            bool first = !st.Initialized || st.Order != order || st.Target != target;
            if (!first && st.Refused) return;
            float width = f.Width, d = Math.Max(0f, f.UnitDiameter);
            int files = Math.Max(1, Math.Min(count, (int)Math.Round((width-d)/Math.Max(.1f,d+f.Interval))+1));
            int before = f.UnitSpacing;
            f.SetPositioning(new WorldPosition?(), new Vec2?(), new int?(target));
            // Preserve the existing number of files on the first line-style
            // change. Never repeatedly multiply an already widened formation.
            if (first && files > 1 && (order == ArrangementOrder.ArrangementOrderEnum.Line ||
                order == ArrangementOrder.ArrangementOrderEnum.Loose ||
                order == ArrangementOrder.ArrangementOrderEnum.Scatter))
            {
                float desired = d + (files - 1) * (d + f.Interval);
                if (f.MaximumWidth > .1f) desired = Math.Min(f.MaximumWidth, desired);
                if (desired > f.Width + .05f) f.SetFormOrder(FormOrder.FormOrderCustom(desired), true);
            }
            st.Initialized = true; st.Order = order; st.Target = target; st.Refused = f.UnitSpacing < target;
            spaced++;
            if (first) Log("BARC-only formation units=" + count + " spacing " + before +
                " -> " + f.UnitSpacing + " target=" + target + " interval=" + f.Interval + " distance=" + f.Distance);
        }

        public override void OnMissionTick(float dt)
        {
            if (!loaded) Load();
            if (dt <= 0f || Mission == null || (!spacingEnabled && !gripEnabled)) return;
            timer += dt;
            bool scan = spacingEnabled && timer >= .35f;
            if (scan) { timer = 0f; barcFormations.Clear(); }
            seen.Clear();
            try
            {
                foreach (Agent a in Mission.Agents)
                {
                    if (!IsBarcRider(a)) continue;
                    if (scan && a.Formation != null) barcFormations.Add(a.Formation);
                    if (gripEnabled)
                    {
                        seen.Add(a);
                        try { Grip(a, dt); }
                        catch (Exception e)
                        {
                            if (++errors <= 3) Log("grip error: " + e.Message);
                            GripState st; if (grips.TryGetValue(a, out st)) { try { ClearGrip(a, st); } catch {} }
                        }
                    }
                }
                if (scan) foreach (Formation f in barcFormations)
                {
                    try { Space(f); }
                    catch (Exception e) { if (++errors <= 3) Log("spacing error: " + e.Message); }
                }
                stale.Clear();
                foreach (var kv in grips)
                    if (!seen.Contains(kv.Key)) { ClearGrip(kv.Key, kv.Value); stale.Add(kv.Key); }
                foreach (Agent a in stale) grips.Remove(a);
            }
            catch (Exception e) { if (++errors <= 3) Log("tick error: " + e.Message); }
        }
        private void Cleanup()
        {
            foreach (var kv in grips) { try { ClearGrip(kv.Key, kv.Value); } catch {} }
            grips.Clear(); formations.Clear();
            Log("summary spacing applies=" + spaced + " grip samples=" + samples +
                " IK accepted frames=" + applied + " refused frames=" + refused + " errors=" + errors);
        }
        protected override void OnEndMission() { Cleanup(); base.OnEndMission(); }
        public override void OnRemoveBehavior() { Cleanup(); base.OnRemoveBehavior(); }
    }
}
