// atst_v3 (AGENT-WRITTEN PROPOSAL, 2026-12-02): 12 marked hooks into AtstWalk.cs (size, gait, armour, camera, corpse watch per walker block).
// walker_fix_v2 (AGENT-WRITTEN PROPOSAL, 2026-12-02, after ride test 4): the WARN line names the missing part meshes; the rider copy carries no
// weapons (<id>.rider_copy_weapons = 1 brings them back); <id>.hide_rider = 1 hides the rider with no copy (AT-ST crew inside); table value
// aim_yaw_offset for a turret whose rest pose faces sideways; summary counts riders killed / riders who left a living walker.
// SWTC.Sound - walker_rig_v1b (AGENT-WRITTEN PROPOSAL, 2026-12-02). Never run in game yet.
// v1b: the PC's csc stalled on v1. Every engine member that none of the proven SWTC.Sound files already uses is now reached by
// REFLECTION (class WkRefl): the rider copy (AgentVisualsData / Mission.AgentVisualCreator / IAgentVisual / ActionIndexCache /
// MBGlobals / SkeletonType), MBAgentVisuals SetVisible/GetVisible/SetFrame/GetRealBoneIndex/GetBoneEntitialFrame/GetEntity/Reset,
// Skeleton.TickAnimationsAndForceUpdate, GameEntity.AddChild, new Equipment(..), Agent.IsFemale/BodyPropertiesValue/ClothingColor1/2.
// check/new_member_refs.txt lists what the built DLL references that the live DLL without this file does not.
// Bisect symbols (one #define line at the top, tools/install_code.py --variant): WR_NO_REFL (reflection half out), WR_NO_RIDER,
// WR_NO_HIDE, WR_NO_DRAW (entity/mesh/scene calls out), WR_TABLE_ONLY (only the table + math classes and a stub behaviour).
//
// A shared, code-driven walker system: the engine keeps an INVISIBLE mount (movement, pathing, AI, formations, charge, hit capsules,
// death) and this behaviour DRAWS the real walker on top of it as rigid parts (static meshes cut from the Battlefront II model by bone)
// posed every frame from the source game's own walker clips, baked into a text table (ModuleData/sw_walker_<id>_anim.txt).
//   * one settings file for every walker (ModuleData/sw_walker_rig.txt): "walkers = atrt" + one block of "<id>.<key> = value" lines per
//     walker type. A new walker (AT-ST, AT-TE, spider droid ...) = a settings block + its baked table + its part meshes. No code change.
//   * stride is synced to the ground speed actually travelled (walk phase = distance / stride: no foot sliding, walking backwards plays
//     the cycle backwards), idle stands, turning on the spot steps the feet (turn clips, phase from the yaw rate), body bob / sway / lean
//     come from the clip, the whole walker tilts to the ground under it (height probes front/back/left/right).
//   * the gun turret parts (group aim_yaw / aim_pitch) follow the rider's aim within an arc; AtrtGun.cs asks TryMuzzle() for the muzzle,
//     so bolts leave the drawn barrel.
//   * RIDER: the real rider is hidden (MBAgentVisuals.SetVisible(false), the stock MissionAgentVisualSpawnComponent/HideAgentsOfSide
//     route) and a visible copy of him (AgentVisualsData from his own equipment/body, Mission.AgentVisualCreator.Create - the stock
//     multiplayer spawn-preview route) is placed every frame so that its pelvis is on the modelled seat, playing the still "hands on the
//     controls" action (act_sw_atrt_gun_ready_continue, walkers_v3). The camera height comes from the mount monster's
//     rider_camera_height_adder (read by MissionScreen.UpdateCamera, managed code) - the data patch raises it to the seat.
//   * death: the parts collapse (the table's "death" clip if it has one, else a procedural buckle: body drops and pitches, legs splay)
//     and the wreck stays; AtrtGun.cs's wreck blast still fires.
// Off switch: enabled = 0 (or no settings file) -> nothing is hidden or drawn: the horse-clip AT-RT of today.
// Fail-soft: any exception switches the feature off for the session and RESTORES every hidden mount and rider (horse-clip fallback).
// C# 5 (build.bat csc); no System.ValueTuple anywhere. Compile-checked offline against the PC's game DLLs (Mono mcs -langversion:5).
using System;
using System.Collections.Generic;
using System.Globalization;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace SWTC.Sound
{
    // ------------------------------------------------------------------ baked table (sw_walker_<id>_anim.txt, tools/cloud/walker_bake.py)
    internal sealed class WkClip
    {
        public string Name; public int Count; public bool Loop; public float[] Data; public int Filled;
        public float Length(float fps) { return Count <= 1 ? 0f : (Count - 1) / fps; }
        // pose at phase u (0..1 of the clip) into o; loops or clamps
        public void SamplePhase(float u, int parts, float[] o)
        {
            int n = parts * 7;
            if (Count <= 1) { Array.Copy(Data, 0, o, 0, n); return; }
            float len = Count - 1, f = u * len;
            if (Loop) { f = f % len; if (f < 0f) f += len; } else f = Math.Max(0f, Math.Min(len, f));
            int i0 = (int)Math.Floor(f);
            if (i0 >= Count - 1) { Array.Copy(Data, (Count - 1) * n, o, 0, n); return; }
            WkMath.Blend(Data, i0 * n, Data, (i0 + 1) * n, f - i0, parts, o);
        }
    }

    internal sealed class WkAnim
    {
        public float Fps = 30f, Scale = 1f;
        public string[] Parts = new string[0];
        public readonly Dictionary<string, int[]> Chains = new Dictionary<string, int[]>();
        public readonly Dictionary<string, int[]> Groups = new Dictionary<string, int[]>();
        public readonly Dictionary<string, int> PointPart = new Dictionary<string, int>();      // -1 = walker space
        public readonly Dictionary<string, Vec3> Points = new Dictionary<string, Vec3>();
        public readonly Dictionary<string, float[]> Values = new Dictionary<string, float[]>();
        public readonly Dictionary<string, WkClip> Clips = new Dictionary<string, WkClip>();
        public float[] PivotRest;   // part origins of idle frame 0 (for aim pivots / death)

        public float V(string k, float def) { float[] a; return Values.TryGetValue(k, out a) && a.Length > 0 ? a[0] : def; }
        public int Part(string name) { return Array.IndexOf(Parts, name); }
        public int[] Group(string g) { int[] r; return Groups.TryGetValue(g, out r) ? r : new int[0]; }

        public static WkAnim Load(string path, out string error)
        {
            error = null;
            WkAnim d = new WkAnim(); WkClip cur = null; CultureInfo inv = CultureInfo.InvariantCulture; int lineNo = 0;
            foreach (string raw in System.IO.File.ReadAllLines(path))
            {
                lineNo++;
                int h = raw.IndexOf('#');
                string line = (h >= 0 ? raw.Substring(0, h) : raw).Trim();
                if (line.Length == 0) continue;
                string[] t = line.Split(new char[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
                switch (t[0])
                {
                    case "fps": d.Fps = float.Parse(t[1], inv); break;
                    case "scale": d.Scale = float.Parse(t[1], inv); break;
                    case "parts": d.Parts = new string[int.Parse(t[1], inv)]; for (int i = 0; i < d.Parts.Length; i++) d.Parts[i] = t[2 + i]; break;
                    case "chain": d.Chains[t[1]] = d.Idx(t, 2); break;
                    case "group": d.Groups[t[1]] = d.Idx(t, 2); break;
                    case "point":
                        d.PointPart[t[1]] = t[2] == "-" ? -1 : d.Part(t[2]);
                        d.Points[t[1]] = new Vec3(float.Parse(t[3], inv), float.Parse(t[4], inv), float.Parse(t[5], inv), -1f);
                        break;
                    case "value":
                        float[] v = new float[t.Length - 2];
                        for (int i = 0; i < v.Length; i++) v[i] = float.Parse(t[2 + i], inv);
                        d.Values[t[1]] = v; break;
                    case "clip":
                        cur = new WkClip(); cur.Name = t[1]; cur.Count = int.Parse(t[2], inv); cur.Loop = t[3] == "1";
                        cur.Data = new float[cur.Count * d.Parts.Length * 7]; d.Clips[cur.Name] = cur; break;
                    case "f":
                        int n = d.Parts.Length * 7;
                        if (cur == null || cur.Filled >= cur.Count) { error = "line " + lineNo + ": frame outside a clip"; return null; }
                        if (t.Length - 1 != n) { error = "line " + lineNo + ": " + (t.Length - 1) + " numbers, expected " + n; return null; }
                        int o = cur.Filled * n;
                        for (int i = 0; i < n; i++) cur.Data[o + i] = float.Parse(t[1 + i], inv);
                        cur.Filled++; break;
                }
            }
            foreach (WkClip c in d.Clips.Values) if (c.Filled != c.Count) { error = "clip " + c.Name + " has " + c.Filled + " of " + c.Count + " frames"; return null; }
            if (d.Parts.Length == 0) { error = "no parts line"; return null; }
            if (!d.Clips.ContainsKey("idle") || !d.Clips.ContainsKey("walk")) { error = "clips 'idle' and 'walk' are required"; return null; }
            d.PivotRest = new float[d.Parts.Length * 7];
            d.Clips["idle"].SamplePhase(0f, d.Parts.Length, d.PivotRest);
            return d;
        }

        private int[] Idx(string[] t, int from)
        {
            List<int> r = new List<int>();
            for (int i = from; i < t.Length; i++) { int k = Array.IndexOf(Parts, t[i]); if (k >= 0) r.Add(k); }
            return r.ToArray();
        }
    }

    internal static class WkMath
    {
        // per part: nlerp of the quaternion (shortest way), lerp of the origin
        public static void Blend(float[] a, int ao, float[] b, int bo, float u, int parts, float[] o)
        {
            float w = 1f - u;
            for (int p = 0; p < parts; p++)
            {
                int i = p * 7, ia = ao + i, ib = bo + i;
                float dot = a[ia] * b[ib] + a[ia + 1] * b[ib + 1] + a[ia + 2] * b[ib + 2] + a[ia + 3] * b[ib + 3];
                float s = dot < 0f ? -u : u;
                float x = a[ia] * w + b[ib] * s, y = a[ia + 1] * w + b[ib + 1] * s, z = a[ia + 2] * w + b[ib + 2] * s, q = a[ia + 3] * w + b[ib + 3] * s;
                float len = (float)Math.Sqrt(x * x + y * y + z * z + q * q);
                if (len < 1e-6f) { x = 0f; y = 0f; z = 0f; q = 1f; len = 1f; }
                o[i] = x / len; o[i + 1] = y / len; o[i + 2] = z / len; o[i + 3] = q / len;
                o[i + 4] = a[ia + 4] * w + b[ib + 4] * u; o[i + 5] = a[ia + 5] * w + b[ib + 5] * u; o[i + 6] = a[ia + 6] * w + b[ib + 6] * u;
            }
        }
        public static Mat3 QM(float x, float y, float z, float w)
        {
            Vec3 s = new Vec3(1f - 2f * (y * y + z * z), 2f * (x * y + z * w), 2f * (x * z - y * w), -1f);
            Vec3 f = new Vec3(2f * (x * y - z * w), 1f - 2f * (x * x + z * z), 2f * (y * z + x * w), -1f);
            Vec3 u = new Vec3(2f * (x * z + y * w), 2f * (y * z - x * w), 1f - 2f * (x * x + y * y), -1f);
            return new Mat3(ref s, ref f, ref u);
        }
        public static Vec3 Mul(Mat3 m, Vec3 v) { return m.s * v.x + m.f * v.y + m.u * v.z; }
        public static Mat3 Mul(Mat3 a, Mat3 b) { Vec3 s = Mul(a, b.s), f = Mul(a, b.f), u = Mul(a, b.u); return new Mat3(ref s, ref f, ref u); }
        public static Mat3 Axis(Vec3 axis, float a)
        {
            axis.Normalize();
            float c = (float)Math.Cos(a), s = (float)Math.Sin(a), t = 1f - c, x = axis.x, y = axis.y, z = axis.z;
            Vec3 cs = new Vec3(t * x * x + c, t * x * y + s * z, t * x * z - s * y, -1f);
            Vec3 cf = new Vec3(t * x * y - s * z, t * y * y + c, t * y * z + s * x, -1f);
            Vec3 cu = new Vec3(t * x * z + s * y, t * y * z - s * x, t * z * z + c, -1f);
            return new Mat3(ref cs, ref cf, ref cu);
        }
        public static readonly Vec3 X = new Vec3(1f, 0f, 0f, -1f), Y = new Vec3(0f, 1f, 0f, -1f), Z = new Vec3(0f, 0f, 1f, -1f);
        public static MatrixFrame MF(Mat3 m, Vec3 o) { return new MatrixFrame(ref m, ref o); }
        public static MatrixFrame Compose(MatrixFrame p, MatrixFrame c) { return MF(Mul(p.rotation, c.rotation), p.origin + Mul(p.rotation, c.origin)); }
        public static Vec3 ToWorld(MatrixFrame f, Vec3 local) { return f.origin + Mul(f.rotation, local); }
        public static float Wrap(float a) { while (a > Math.PI) a -= (float)(2 * Math.PI); while (a < -Math.PI) a += (float)(2 * Math.PI); return a; }
        public static float Clamp(float v, float lo, float hi) { return v < lo ? lo : (v > hi ? hi : v); }
        // rotate a part frame (walker space) about a pivot
        public static MatrixFrame RotAbout(MatrixFrame f, Mat3 r, Vec3 pivot) { return MF(Mul(r, f.rotation), pivot + Mul(r, f.origin - pivot)); }
    }


    // ------------------------------------------------------------------ reflection for every engine member the PROVEN SWTC.Sound files do not
    // already use (walker_rig_v1b): the PC's old csc stalls when it has to bind some game types/members at compile time (it did with
    // System.ValueTuple). Nothing below names AgentVisualsData, IAgentVisual, ActionIndexCache, MBActionSet, MBGlobals, SkeletonType,
    // HumanBone or an MBAgentVisuals method in code: they are found by name at run time; a missing one only switches that part off.
    internal static class WkRefl
    {
        public static string LastError = "";
#if WR_NO_REFL
        public static bool Call(object target, string name, params object[] args) { LastError = "built with WR_NO_REFL"; return false; }
        public static bool SetVisible(Agent a, bool v) { LastError = "built with WR_NO_REFL"; return false; }
        public static bool PelvisOf(object vis, out Vec3 p) { p = Vec3.Zero; return false; }
        public static void SetVisualsFrame(object vis, MatrixFrame f) { }
        public static void DropCopy(object vis) { }
        public static object MakeRiderCopy(Mission m, Agent rider, string action, MatrixFrame fr, bool weapons, out object vis) { vis = null; LastError = "built with WR_NO_REFL"; return null; }
#else
        private static readonly Dictionary<string, System.Reflection.MethodInfo> _cache = new Dictionary<string, System.Reflection.MethodInfo>();
        private static readonly System.Reflection.BindingFlags Inst = System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance;
        private static readonly System.Reflection.BindingFlags Stat = System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static;

        public static Type T(string full)
        {
            Type t = typeof(Agent).Assembly.GetType(full);
            if (t == null) t = typeof(Equipment).Assembly.GetType(full);
            if (t == null) t = typeof(GameEntity).Assembly.GetType(full);
            return t;
        }
        private static bool Fits(System.Reflection.ParameterInfo[] ps, object[] args)
        {
            if (ps.Length != args.Length) return false;
            for (int i = 0; i < ps.Length; i++)
            {
                Type pt = ps[i].ParameterType; if (pt.IsByRef) pt = pt.GetElementType();
                if (args[i] == null) { if (pt.IsValueType) return false; continue; }
                if (!pt.IsInstanceOfType(args[i])) return false;
            }
            return true;
        }
        private static System.Reflection.MethodInfo Find(Type t, string name, object[] args, bool isStatic)
        {
            string key = t.FullName + "|" + name + "|" + args.Length + "|" + (isStatic ? "s" : "i");
            for (int i = 0; i < args.Length; i++) key += "|" + (args[i] == null ? "null" : args[i].GetType().FullName);
            System.Reflection.MethodInfo mi;
            if (_cache.TryGetValue(key, out mi)) return mi;
            mi = null;
            foreach (System.Reflection.MethodInfo c in t.GetMethods(isStatic ? Stat : Inst))
                if (c.Name == name && Fits(c.GetParameters(), args)) { mi = c; break; }
            if (mi == null && !isStatic)
                foreach (Type it in t.GetInterfaces())
                    foreach (System.Reflection.MethodInfo c in it.GetMethods(Inst))
                        if (c.Name == name && Fits(c.GetParameters(), args)) { mi = c; break; }
            _cache[key] = mi;
            return mi;
        }
        // instance or static call; ok = false (LastError set) when the member is missing or throws
        public static object Invoke(object target, Type t, string name, object[] args, out bool ok)
        {
            ok = false;
            try
            {
                if (t == null) t = target != null ? target.GetType() : null;
                if (t == null) { LastError = name + ": no target"; return null; }
                System.Reflection.MethodInfo mi = Find(t, name, args, target == null);
                if (mi == null) { LastError = t.Name + "." + name + " not found"; return null; }
                object r = mi.Invoke(target, args); ok = true; return r;
            }
            catch (Exception e) { LastError = name + ": " + (e.InnerException != null ? e.InnerException.Message : e.Message); return null; }
        }
        public static object I(object target, string name, params object[] args) { bool ok; return Invoke(target, null, name, args, out ok); }
        public static bool Call(object target, string name, params object[] args) { bool ok; Invoke(target, null, name, args, out ok); return ok; }
        public static object S(string type, string name, params object[] args) { bool ok; Type t = T(type); if (t == null) { LastError = type + " not found"; return null; } return Invoke(null, t, name, args, out ok); }
        public static object Get(object target, string prop)
        {
            try
            {
                System.Reflection.PropertyInfo pi = target.GetType().GetProperty(prop, Inst);
                if (pi != null) return pi.GetValue(target, null);
                System.Reflection.FieldInfo fi = target.GetType().GetField(prop, Inst);
                if (fi != null) return fi.GetValue(target);
                LastError = target.GetType().Name + "." + prop + " not found";
            }
            catch (Exception e) { LastError = prop + ": " + e.Message; }
            return null;
        }
        private static object StaticMember(Type t, string name)
        {
            System.Reflection.PropertyInfo pi = t.GetProperty(name, Stat); if (pi != null) return pi.GetValue(null, null);
            System.Reflection.FieldInfo fi = t.GetField(name, Stat); return fi != null ? fi.GetValue(null) : null;
        }

        public static bool SetVisible(Agent a, bool v)
        {
            if (a == null) return false;
            object vis = Get(a, "AgentVisuals");
            if (vis == null) { LastError = "no AgentVisuals"; return false; }
            object cur = I(vis, "GetVisible");
            if (cur is bool && (bool)cur == v) return true;
            return Call(vis, "SetVisible", v);
        }
        public static bool PelvisOf(object vis, out Vec3 p)
        {
            p = Vec3.Zero;
            if (vis == null) return false;
            Type hb = T("TaleWorlds.Core.HumanBone"); if (hb == null) return false;
            object idx = I(vis, "GetRealBoneIndex", Enum.ToObject(hb, 0));            // HumanBone.Abdomen = 0
            if (idx == null) return false;
            object fr = I(vis, "GetBoneEntitialFrame", idx, true);
            if (!(fr is MatrixFrame)) return false;
            p = ((MatrixFrame)fr).origin; return true;
        }
        public static void SetVisualsFrame(object vis, MatrixFrame f) { if (vis != null) Call(vis, "SetFrame", (object)f); }
        public static void DropCopy(object vis)
        {
            if (vis == null) return;
#if !WR_NO_DRAW
            GameEntity e = I(vis, "GetEntity") as GameEntity;
            if ((object)e != null) { try { e.SetVisibilityExcludeParents(false); } catch (Exception) { } }
#endif
            Call(vis, "Reset");
        }
        // a visible copy of the rider (his equipment without horse/harness, body, race, colours) playing 'action'; vis = its MBAgentVisuals
        public static object MakeRiderCopy(Mission m, Agent rider, string action, MatrixFrame fr, bool weapons, out object vis)
        {
            vis = null;
            try
            {
                object creator = Get(m, "AgentVisualCreator");
                if (creator == null) { LastError = "no Mission.AgentVisualCreator"; return null; }
                object eq = Activator.CreateInstance(typeof(Equipment), new object[] { rider.SpawnEquipment });
                object invalid = StaticMember(typeof(EquipmentElement), "Invalid");
                if (invalid != null)
                {
                    Call(eq, "set_Item", EquipmentIndex.Horse, invalid);
                    try { Call(eq, "set_Item", Enum.Parse(typeof(EquipmentIndex), "HorseHarness"), invalid); } catch (Exception) { }
                    // weapons off the copy unless asked for: a seated copy shows holstered items at odd places (a sidearm by the head)
                    if (!weapons) for (int wi = 0; wi <= 4; wi++) Call(eq, "set_Item", (EquipmentIndex)wi, invalid);
                }
                object femaleO = Get(rider, "IsFemale"); bool female = femaleO is bool && (bool)femaleO;
                object act = S("TaleWorlds.MountAndBlade.ActionIndexCache", "Create", action);
                object set = S("TaleWorlds.MountAndBlade.MBGlobals", "GetActionSetWithSuffix", rider.Monster, female, "_warrior");
                Type dt = T("TaleWorlds.MountAndBlade.AgentVisualsData"), st = T("TaleWorlds.MountAndBlade.SkeletonType");
                if (dt == null || act == null || set == null) { LastError = "AgentVisualsData / action / action set: " + LastError; return null; }
                object d = Activator.CreateInstance(dt);
                d = I(d, "Equipment", eq) ?? d;
                object bp = Get(rider, "BodyPropertiesValue"); if (bp != null) d = I(d, "BodyProperties", bp) ?? d;
                d = I(d, "Race", rider.Character != null ? rider.Character.Race : 0) ?? d;
                d = I(d, "Frame", (object)fr) ?? d;
                d = I(d, "ActionSet", set) ?? d;
                d = I(d, "Scene", m.Scene) ?? d;
                d = I(d, "Monster", rider.Monster) ?? d;
                d = I(d, "PrepareImmediately", true) ?? d;
                d = I(d, "UseMorphAnims", true) ?? d;
                if (st != null) d = I(d, "SkeletonType", Enum.Parse(st, female ? "Female" : "Male")) ?? d;
                object c1 = Get(rider, "ClothingColor1"), c2 = Get(rider, "ClothingColor2");
                if (c1 is uint) d = I(d, "ClothColor1", c1) ?? d;
                if (c2 is uint) d = I(d, "ClothColor2", c2) ?? d;
                d = I(d, "ActionCode", act) ?? d;
                object copy = I(creator, "Create", d, "swtc_walker_rider_" + rider.Index, false, false);
                if (copy == null) { LastError = "Create: " + LastError; return null; }
                Call(copy, "SetAction", act, 0f, true);
                vis = I(copy, "GetVisuals");
                if (vis == null) { LastError = "GetVisuals: " + LastError; return null; }
                object sk = I(vis, "GetSkeleton");
                if (sk != null) Call(sk, "TickAnimationsAndForceUpdate", 0.05f, (object)fr, true);
                return copy;
            }
            catch (Exception e) { LastError = e.Message; vis = null; return null; }
        }
#endif
    }

    // ------------------------------------------------------------------ one walker type (settings block "<id>.<key>")
    internal sealed partial class WalkerDef   // atst_v3: + AtstWalk.cs
    {
        public string Id; public WkAnim Anim; public string Prefix;
        public readonly List<string> Items = new List<string>(), Monsters = new List<string>();
        public bool Rider = true, Aim = true, Ground = true, HideMount = true, HideRider = false, CopyWeapons = false;
        public string RiderAction = "act_sw_atrt_gun_ready_continue";
        public float RiderPelvisZ = 1.57f;              // fallback pelvis height of the rider action above its frame (horse saddle clip)
        public Vec3 SeatOffset = Vec3.Zero;             // tuning added to the table's seat point (walker space, m)
        public float TurnRate = 2.2f, MinMove = 0.15f, TurnClipYaw = 0.9f, TurnStartRate = 0.35f, Blend = 0.25f;
        public float AimYawMax = 0.6f, AimPitchUp = 0.35f, AimPitchDown = 0.45f, AimRate = 3f;
        public float TiltMax = 0.3f, ProbeFront = 1.0f, ProbeSide = 0.6f;
        public float MaxSpeed = 0f;                     // m/s cap of the invisible mount (0 = engine speed)
        public float DeathTime = 1.2f, DeathDrop = 0.9f, DeathPitch = 0.35f, DeathRoll = 0.25f, DeathSplay = 0.6f, WreckSeconds = 0f;
        public int Parts { get { return Anim.Parts.Length; } }
    }

#if WR_TABLE_ONLY
    // bisect build: only the table/math half of the file; the behaviour loads the tables and does nothing else
    public class WalkerRigBehavior : MissionBehavior
    {
        private readonly Feature _f; private readonly Settings _s; private bool _done;
        internal WalkerRigBehavior(Feature f, Settings s) { _f = f; _s = s; }
        public override MissionBehaviorType BehaviorType { get { return MissionBehaviorType.Other; } }
        internal static bool TryMuzzle(Agent mount, out Vec3 pos, out Vec3 nose) { pos = Vec3.Zero; nose = Vec3.Zero; return false; }
        public override void OnMissionTick(float dt)
        {
            if (_done) return; _done = true;
            string err = null; string file = _s.Str("atrt.anim_file", "sw_walker_atrt_anim.txt");
            WkAnim an = null; try { an = WkAnim.Load(Swtc.DataPath(file), out err); } catch (Exception e) { err = e.Message; }
            _f.Log("walker rig built with WR_TABLE_ONLY (bisect): table " + file + (an != null ? " read, " + an.Parts.Length + " parts" : " NOT read: " + err) + "; nothing drawn");
        }
    }
#else
    public partial class WalkerRigBehavior : MissionBehavior   // atst_v3: + AtstWalk.cs
    {
        private enum St { Alive, Dead, Gone }
        private partial class Rig   // atst_v3
        {
            public WalkerDef D; public Agent Mount, Rider; public GameEntity Root; public GameEntity[] P;
            public St State; public float StateT;
            public float[] Pose, Tmp, Snap; public float BlendT, BlendLen; public string Mode = "idle";
            public float Phase, IdleT, Yaw, Pitch, Roll, AimYaw, AimPitch, Speed, YawRate; public Vec3 LastPos; public bool HasPos;
            public object Copy, CopyVis; public Agent CopyOf; public Vec3 CopyPelvis; public bool CopyCal; public float CopyCalT;
            public bool MountHidden, RiderHidden; public float HideCheckT;
            public int Skip; public MatrixFrame RootFrame; public bool HasFrame;
            public bool SpeedCapped;
        }

        private static WalkerRigBehavior _current;
        private readonly Feature _f;
        private readonly Settings _s;
        private readonly List<WalkerDef> _defs = new List<WalkerDef>();
        private readonly List<Rig> _rigs = new List<Rig>();
        private readonly Dictionary<Agent, Rig> _byMount = new Dictionary<Agent, Rig>();
        private readonly HashSet<Agent> _notWalker = new HashSet<Agent>();
        private bool _loaded, _enabled = true, _hierarchy = true, _debug;
        private float _time, _scanT, _lodNear = 40f, _lodMid = 100f, _lodCull = 300f, _nextSummary = 30f;
        private int _logLeft = 400, _sBuilt, _sCopies, _sCopyFail, _sDeaths, _sCal, _sRiderKilled, _sDismounted;
        private readonly List<string> _missing = new List<string>();

        internal WalkerRigBehavior(Feature f, Settings s) { _f = f; _s = s; _current = this; }
        public override MissionBehaviorType BehaviorType { get { return MissionBehaviorType.Other; } }
        private void Log(string t) { if (!_debug || _logLeft <= 0) return; _logLeft--; _f.Log(t); }
        private static string F2(float v) { return v.ToString("0.00", CultureInfo.InvariantCulture); }
        private static string V(Vec3 v) { return F2(v.x) + "," + F2(v.y) + "," + F2(v.z); }
        private static Vec3 V3(string s, Vec3 def)
        {
            if (string.IsNullOrEmpty(s)) return def;
            string[] t = s.Split(new char[] { ',', ' ' }, StringSplitOptions.RemoveEmptyEntries); float x, y, z;
            if (t.Length == 3 && float.TryParse(t[0], NumberStyles.Float, CultureInfo.InvariantCulture, out x) && float.TryParse(t[1], NumberStyles.Float, CultureInfo.InvariantCulture, out y)
                && float.TryParse(t[2], NumberStyles.Float, CultureInfo.InvariantCulture, out z)) return new Vec3(x, y, z, -1f);
            return def;
        }

        // ------------------------------------------------------------------ settings
        private void Load()
        {
            _loaded = true;
            Settings s = _s;
            _enabled = s.B("enabled", true);
            _debug = s.F("debug", 1f) >= 0.5f;
            _hierarchy = s.B("hierarchy", true);
            _lodNear = s.F("lod_near", _lodNear); _lodMid = s.F("lod_mid", _lodMid); _lodCull = s.F("lod_cull", _lodCull);
            if (!_enabled) { _f.Log("walker rig: enabled = 0 - nothing drawn, walkers are the horse-clip mounts of today"); return; }
            foreach (string raw in s.Str("walkers", "atrt").Split(','))
            {
                string id = raw.Trim(); if (id.Length == 0) continue;
                WalkerDef d = new WalkerDef(); d.Id = id; string k = id + ".";
                string file = s.Str(k + "anim_file", "sw_walker_" + id + "_anim.txt"), err = null, path = Swtc.DataPath(file);
                try { if (System.IO.File.Exists(path)) d.Anim = WkAnim.Load(path, out err); else err = "file not found: " + path; }
                catch (Exception e) { err = e.Message; d.Anim = null; }
                if (d.Anim == null) { _f.Log("WARN walker '" + id + "': table " + file + " not read (" + err + ") - this walker type stays a horse-clip mount"); continue; }
                d.Prefix = s.Str(k + "mesh_prefix", "sw_wr_" + id + "_");
                foreach (string it in s.Str(k + "items", "").Split(',')) if (it.Trim().Length > 0) d.Items.Add(it.Trim());
                foreach (string m in s.Str(k + "monsters", "").Split(',')) if (m.Trim().Length > 0) d.Monsters.Add(m.Trim());
                d.Rider = s.B(k + "rider_on_seat", d.Rider); d.Aim = s.B(k + "aim", d.Aim); d.Ground = s.B(k + "ground_follow", d.Ground); d.HideMount = s.B(k + "hide_mount", d.HideMount);
                d.HideRider = s.B(k + "hide_rider", d.HideRider); d.CopyWeapons = s.B(k + "rider_copy_weapons", d.CopyWeapons);
                d.RiderAction = s.Str(k + "rider_action", d.RiderAction); d.RiderPelvisZ = s.F(k + "rider_pelvis_z", d.RiderPelvisZ);
                d.SeatOffset = V3(s.Str(k + "seat_offset", null), d.SeatOffset);
                d.TurnRate = s.F(k + "turn_rate", d.TurnRate); d.MinMove = s.F(k + "min_move_speed", d.MinMove); d.TurnClipYaw = s.F(k + "turn_clip_yaw", d.TurnClipYaw);
                d.TurnStartRate = s.F(k + "turn_start_rate", d.TurnStartRate); d.Blend = Math.Max(0.02f, s.F(k + "blend", d.Blend));
                d.AimYawMax = s.F(k + "aim_yaw_max", d.AimYawMax); d.AimPitchUp = s.F(k + "aim_pitch_up", d.AimPitchUp); d.AimPitchDown = s.F(k + "aim_pitch_down", d.AimPitchDown);
                d.AimRate = s.F(k + "aim_rate", d.AimRate); d.TiltMax = s.F(k + "tilt_max", d.TiltMax); d.ProbeFront = s.F(k + "probe_front", d.ProbeFront); d.ProbeSide = s.F(k + "probe_side", d.ProbeSide);
                d.MaxSpeed = s.F(k + "max_speed", d.MaxSpeed);
                d.DeathTime = Math.Max(0.1f, s.F(k + "death_time", d.DeathTime)); d.DeathDrop = s.F(k + "death_drop", d.DeathDrop); d.DeathPitch = s.F(k + "death_pitch", d.DeathPitch);
                d.DeathRoll = s.F(k + "death_roll", d.DeathRoll); d.DeathSplay = s.F(k + "death_splay", d.DeathSplay); d.WreckSeconds = s.F(k + "wreck_seconds", d.WreckSeconds);
                GaitLoad(s, k, d);   // atst_v3
                // >>> hover_tank_v1 load
                HoverLoad(s, k, d);   // hover tanks (HoverTank.cs): <id>.hover = 1 blocks only
                // <<< hover_tank_v1 load
                _defs.Add(d);
                _f.Log("walker '" + id + "': " + d.Anim.Parts.Length + " parts, clips " + string.Join(",", new List<string>(d.Anim.Clips.Keys).ToArray()) + ", stride " + F2(d.Anim.V("stride", 0f))
                    + " m | items " + string.Join(",", d.Items.ToArray()) + " | rider on seat " + (d.Rider ? "on (" + d.RiderAction + ")" : "off") + " | aim " + (d.Aim ? "on" : "off")
                    + " | ground follow " + (d.Ground ? "on" : "off") + " | max speed " + (d.MaxSpeed > 0f ? F2(d.MaxSpeed) : "engine"));
            }
            _f.Log("walker rig battle start: " + _defs.Count + " walker type(s), hierarchy " + (_hierarchy ? 1 : 0) + (s.Bad.Count > 0 ? " | UNREADABLE LINES: " + string.Join(" / ", s.Bad.ToArray()) : ""));
        }

        private WalkerDef Match(Agent a)
        {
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
            for (int i = 0; i < _defs.Count; i++)
            {
                WalkerDef d = _defs[i];
                if (item != null && d.Items.Contains(item)) return d;
                if (mon != null && d.Monsters.Contains(mon)) return d;
            }
            return null;
        }

        // ------------------------------------------------------------------ discovery
        public override void OnAgentBuild(Agent agent, Banner banner)
        {
            if (_f.Off) return;
            try
            {
                if (!_loaded) Load();
                if (!_enabled || _defs.Count == 0 || agent == null || !agent.IsMount || _byMount.ContainsKey(agent)) return;
                WalkerDef d = Match(agent);
                if (d != null) Build(agent, d); else _notWalker.Add(agent);
            }
            catch (Exception e) { Fail("OnAgentBuild", e); }
        }

        private void Scan()
        {
            foreach (Agent a in Mission.Agents)
            {
                if (a == null || !a.IsMount || !a.IsActive() || _byMount.ContainsKey(a) || _notWalker.Contains(a)) continue;
                WalkerDef d = Match(a);
                if (d != null) Build(a, d); else _notWalker.Add(a);
            }
        }

        private GameEntity Part(Scene scene, string mesh, ref int missing)
        {
#if WR_NO_DRAW
            missing++; return null;
#else
            GameEntity e = GameEntity.CreateEmpty(scene, false, false, false);
            MetaMesh mm = null;
            try { mm = MetaMesh.GetCopy(mesh, true, true); } catch (Exception) { mm = null; }
            if (mm != null) e.AddMultiMesh(mm, true); else { missing++; if (!_missing.Contains(mesh)) _missing.Add(mesh); }
            return e;
#endif
        }

        private void Build(Agent mount, WalkerDef d)
        {
            Scene scene = Mission.Scene; int n = d.Parts, missing = 0;
            Rig r = new Rig(); r.D = d; r.Mount = mount;
#if WR_NO_DRAW
            _notWalker.Add(mount); _f.Log("walker rig built with WR_NO_DRAW (bisect): nothing drawn for agent " + mount.Index); return;
#else
            r.Root = GameEntity.CreateEmpty(scene, false, false, false);
            r.P = new GameEntity[n];
            for (int i = 0; i < n; i++) { r.P[i] = Part(scene, d.Prefix + d.Anim.Parts[i], ref missing); if (_hierarchy && !WkRefl.Call(r.Root, "AddChild", r.P[i], false)) _hierarchy = false; }
            if (missing == n)
            {   // no mesh imported at all: do not hide the mount (the walker would be invisible) - this walker stays a horse-clip mount
                for (int i = 0; i < n; i++) r.P[i].SetVisibilityExcludeParents(false);
                _notWalker.Add(mount);
                _f.Log("WARN walker '" + d.Id + "' agent " + mount.Index + ": none of the " + n + " part meshes " + d.Prefix + "* exists (Kit import missing?) - left as the horse-clip mount");
                return;
            }
            r.Pose = new float[n * 7]; r.Tmp = new float[n * 7]; r.Snap = new float[n * 7];
            r.IdleT = MBRandom.RandomFloat * 2f;
            d.Anim.Clips["idle"].SamplePhase(0f, n, r.Pose);
            Vec3 f = mount.Frame.rotation.f; r.Yaw = (float)Math.Atan2(-f.x, f.y);
            _rigs.Add(r); _byMount[mount] = r; _sBuilt++;
            if (d.HideMount) HideMount(r);
            if (d.MaxSpeed > 0f) { try { mount.SetMaximumSpeedLimit(d.MaxSpeed, false); r.SpeedCapped = true; } catch (Exception e) { Log("max_speed not applied: " + e.Message); } }
            GaitBuild(r);   // atst_v3
            if (_sBuilt <= 3 || missing > 0)
                _f.Log("walker '" + d.Id + "' drawn for mount agent " + mount.Index + (missing > 0 ? " - WARN " + missing + " of " + n + " part meshes missing: " + string.Join(", ", _missing.ToArray()) + " (not imported in the Kit?)" : "") + (_sBuilt == 3 ? "; further walkers only counted" : ""));
#endif
        }

        private void HideMount(Rig r)
        {
#if !WR_NO_HIDE
            if (WkRefl.SetVisible(r.Mount, false)) r.MountHidden = true; else Log("mount hide failed: " + WkRefl.LastError);
#endif
        }

        // ------------------------------------------------------------------ rider copy on the seat
        private void RiderTick(Rig r, MatrixFrame root, float dt)
        {
            Agent rider = (r.State == St.Alive && r.Mount.IsActive()) ? r.Mount.RiderAgent : null;
            if (rider != null && (!rider.IsActive() || !rider.IsHuman)) rider = null;
            if (rider != r.Rider)
            {
                if (r.Rider != null && rider == null && r.State == St.Alive && r.Rider.IsActive()) _sDismounted++;   // rider left a living walker
                ReleaseRider(r);
                r.Rider = rider;
                if (rider != null && r.D.Rider) MakeCopy(r, rider);
                else if (rider != null && r.D.HideRider) { r.CopyOf = rider; r.HideCheckT = 0f; }   // crew inside (AT-ST): rider hidden, no copy
            }
            if (rider != null && r.Copy == null && r.D.HideRider && !r.D.Rider)
            {
                r.HideCheckT -= dt;
                if (r.HideCheckT <= 0f) { r.HideCheckT = 0.5f; if (WkRefl.SetVisible(rider, false)) r.RiderHidden = true; }
                return;
            }
            if (r.Copy == null || rider == null) return;
            r.HideCheckT -= dt;
            if (r.HideCheckT <= 0f)
            {   // re-assert every 0.5 s: hidden real rider (and mount), copy visible
                r.HideCheckT = 0.5f;
                if (WkRefl.SetVisible(rider, false)) r.RiderHidden = true;
                if (r.D.HideMount && r.MountHidden) WkRefl.SetVisible(r.Mount, false);
            }
            // pelvis calibration: where the rider action puts the pelvis relative to the copy's frame (measured 3 times in the first 1.5 s)
            bool cal = !r.CopyCal;
            if (r.CopyCalT < 1.6f) { float before = r.CopyCalT; r.CopyCalT += dt; if ((int)(before * 2f) != (int)(r.CopyCalT * 2f)) cal = true; }
            if (cal)
            {
                r.CopyCal = true;
                Vec3 pv;
                if (WkRefl.PelvisOf(r.CopyVis, out pv) && pv.z > 0.4f && pv.z < 2.2f && Math.Abs(pv.x) < 0.5f && Math.Abs(pv.y) < 0.8f) { r.CopyPelvis = pv; _sCal++; }
            }
            // the seat point rides with its body part (bob, sway, lean of the clip); the offset is in walker space
            WkAnim an = r.D.Anim; int sp = -1;
            Vec3 seat = an.Points.ContainsKey("seat") ? an.Points["seat"] : new Vec3(0f, 0f, 1.6f, -1f);
            if (!an.PointPart.TryGetValue("seat", out sp)) sp = -1;
            Mat3 rot = root.rotation;
            if (sp >= 0) { MatrixFrame body = PartFrame(r, sp); seat = WkMath.ToWorld(body, seat); rot = WkMath.Mul(root.rotation, body.rotation); }
            seat = (seat + r.D.SeatOffset) * r.D.Size;   // atst_v3: size
            Vec3 seatW = WkMath.ToWorld(root, seat);
            Vec3 pel = r.CopyPelvis;
            MatrixFrame cf = WkMath.MF(rot, seatW - WkMath.Mul(rot, pel));
            WkRefl.SetVisualsFrame(r.CopyVis, cf);
        }

        private void MakeCopy(Rig r, Agent rider)
        {
#if WR_NO_RIDER
            return;
#else
            object vis;
            object copy = WkRefl.MakeRiderCopy(Mission, rider, r.D.RiderAction, r.HasFrame ? r.RootFrame : rider.Frame, r.D.CopyWeapons, out vis);
            if (copy == null || vis == null) { _sCopyFail++; Log("rider copy failed (" + WkRefl.LastError + "): the real rider stays visible on this walker"); return; }
            r.Copy = copy; r.CopyVis = vis; r.CopyOf = rider; r.CopyCal = false; r.CopyCalT = 0f; r.HideCheckT = 0f;
            r.CopyPelvis = new Vec3(0f, 0f, r.D.RiderPelvisZ, -1f);
            _sCopies++;
            if (_sCopies <= 3) Log("rider copy made for " + rider.Name + "#" + rider.Index + " on walker agent " + r.Mount.Index + " (action " + r.D.RiderAction + ")");
#endif
        }

        private void ReleaseRider(Rig r)
        {
            if (r.Copy != null)
            {
                WkRefl.DropCopy(r.CopyVis);
                r.Copy = null; r.CopyVis = null;
            }
            if (r.CopyOf != null && r.RiderHidden)
            {
                if (r.CopyOf.IsActive()) WkRefl.SetVisible(r.CopyOf, true);
            }
            r.CopyOf = null; r.RiderHidden = false;
        }

        // ------------------------------------------------------------------ removal / death
        public override void OnAgentRemoved(Agent affected, Agent affector, AgentState state, KillingBlow blow)
        {
            if (_f.Off || affected == null) return;
            try
            {
                Rig r;
                if (_byMount.TryGetValue(affected, out r))
                {
                    if (r.State != St.Alive) return;
                    ReleaseRider(r);
                    if (state == AgentState.Killed || state == AgentState.Unconscious)
                    {
                        Array.Copy(r.Pose, r.Snap, r.Pose.Length); r.State = St.Dead; r.StateT = 0f; _sDeaths++;
                        Log("walker '" + r.D.Id + "' agent " + affected.Index + " destroyed: parts collapse" + (r.D.Anim.Clips.ContainsKey("death") ? " (death clip)" : " (procedural)"));
                        GaitDeath(r);   // atst_v3: corpse watch, fall sound
                    }
                    else { r.State = St.Gone; HideRig(r); }
                    return;
                }
                // a hidden rider that dies or leaves: the copy goes (the rider's own corpse/ragdoll is shown again by ReleaseRider)
                for (int i = 0; i < _rigs.Count; i++) if (_rigs[i].CopyOf == affected) { _sRiderKilled++; ReleaseRider(_rigs[i]); _rigs[i].Rider = null; }
            }
            catch (Exception e) { Fail("OnAgentRemoved", e); }
        }

        // ------------------------------------------------------------------ tick
        public override void OnMissionTick(float dt)
        {
            if (_f.Off) return;
            try
            {
                if (!_loaded) Load();
                if (!_enabled || _defs.Count == 0 || dt <= 0f) return;
                _time += dt;
                _scanT -= dt; if (_scanT <= 0f) { _scanT = 1f; Scan(); }
                if (_rigs.Count == 0) return;
                Vec3 cam = Vec3.Zero; bool hasCam = false;
                try { cam = Mission.Scene.LastFinalRenderCameraPosition; hasCam = true; } catch (Exception) { }
                for (int i = 0; i < _rigs.Count; i++) Tick(_rigs[i], dt, cam, hasCam);
                GaitFrame(dt);   // atst_v3: camera distance, summary
                if (_time >= _nextSummary) { _nextSummary = _time + 30f; Summary("t=" + _time.ToString("0", CultureInfo.InvariantCulture)); }
            }
            catch (Exception e) { Fail("OnMissionTick", e); }
        }

        private void StartBlend(Rig r, string mode)
        {
            if (r.Mode == mode) return;
            Array.Copy(r.Pose, r.Snap, r.Pose.Length); r.BlendT = 0f; r.BlendLen = r.D.Blend; r.Mode = mode;
        }

        private void Tick(Rig r, float dt, Vec3 cam, bool hasCam)
        {
            if (r.State == St.Gone) return;
            WalkerDef d = r.D; WkAnim an = d.Anim; int n = d.Parts;
            bool alive = r.State == St.Alive && r.Mount.IsActive();
            Vec3 pos = alive ? r.Mount.Position : r.LastPos;
            Vec3 move = r.HasPos ? pos - r.LastPos : Vec3.Zero; move.z = 0f;
            float dist = move.Length; if (dist > 3f) { dist = 0f; move = Vec3.Zero; }
            r.Speed = r.Speed * 0.8f + (dist / dt) * 0.2f;
            r.LastPos = pos; r.HasPos = true; r.StateT += dt;

            // facing: follow the invisible mount's body direction with a turn-rate cap (no snapping)
            float oldYaw = r.Yaw;
            if (alive)
            {
                Vec3 mf = r.Mount.Frame.rotation.f;
                if (mf.AsVec2.LengthSquared > 1e-4f)
                {
                    float want = (float)Math.Atan2(-mf.x, mf.y), dd = WkMath.Wrap(want - r.Yaw), rate = d.TurnRate * dt;
                    r.Yaw += dd > rate ? rate : (dd < -rate ? -rate : dd);
                }
            }
            float yawRate = WkMath.Wrap(r.Yaw - oldYaw) / dt; r.YawRate = r.YawRate * 0.8f + yawRate * 0.2f;
            Mat3 yawM = WkMath.Axis(WkMath.Z, r.Yaw);
            float fwd = Vec3.DotProduct(move, yawM.f);

            // pose
            if (r.State == St.Alive)
            {
                float stride = Math.Max(0.2f, an.V("stride", 3f) * d.Size);   // atst_v3: size
                if (r.Speed > d.MinMove)
                {
                    StartBlend(r, "walk");
                    r.Phase += fwd / stride;                              // distance travelled -> phase: no foot sliding; backwards = cycle backwards
                    an.Clips["walk"].SamplePhase(r.Phase, n, r.Tmp);
                }
                else if (Math.Abs(r.YawRate) > d.TurnStartRate && an.Clips.ContainsKey(r.YawRate > 0f ? "turn_l" : "turn_r"))
                {
                    string c = r.YawRate > 0f ? "turn_l" : "turn_r";
                    StartBlend(r, c);
                    r.Phase += Math.Abs(WkMath.Wrap(r.Yaw - oldYaw)) / Math.Max(0.1f, d.TurnClipYaw);   // one turn clip per turn_clip_yaw radians
                    an.Clips[c].SamplePhase(r.Phase, n, r.Tmp);
                }
                else
                {
                    StartBlend(r, "idle");
                    r.IdleT += dt;
                    WkClip ic = an.Clips["idle"]; float len = Math.Max(0.05f, ic.Length(an.Fps));
                    ic.SamplePhase(r.IdleT / len, n, r.Tmp);
                }
            }
            else Death(r, an, n);
            if (r.BlendT < r.BlendLen) { r.BlendT += dt; WkMath.Blend(r.Snap, 0, r.Tmp, 0, Math.Min(1f, r.BlendT / r.BlendLen), n, r.Pose); }
            else Array.Copy(r.Tmp, r.Pose, r.Pose.Length);

            // ground tilt from height probes (front/back, left/right)
            if (d.Ground && alive)
            {
                float hf = Ground(pos + yawM.f * d.ProbeFront, pos.z), hb = Ground(pos - yawM.f * d.ProbeFront, pos.z);
                float hl = Ground(pos - yawM.s * d.ProbeSide, pos.z), hr = Ground(pos + yawM.s * d.ProbeSide, pos.z);
                float wp = WkMath.Clamp((float)Math.Atan2(hf - hb, 2f * d.ProbeFront), -d.TiltMax, d.TiltMax);
                float wr = WkMath.Clamp((float)Math.Atan2(hr - hl, 2f * d.ProbeSide), -d.TiltMax, d.TiltMax) * 0.5f;
                float k = Math.Min(1f, dt * 6f); r.Pitch += (wp - r.Pitch) * k; r.Roll += (wr - r.Roll) * k;
            }
            Mat3 rootM = WkMath.Mul(yawM, WkMath.Mul(WkMath.Axis(WkMath.X, r.Pitch), WkMath.Axis(WkMath.Y, -r.Roll)));
            GaitRoot(r, dt, alive, ref rootM, ref pos);   // atst_v3
            // >>> hover_tank_v1 root
            HoverRoot(r, dt, alive, ref rootM, ref pos);   // lift, bob, bank, nose pitch
            // <<< hover_tank_v1 root
            MatrixFrame root = WkMath.MF(rootM, pos);
            r.RootFrame = root; r.HasFrame = true;

            // gun aim (turret parts) toward the rider's look direction, inside the arc
            if (d.Aim && alive) Aim(r, rootM, dt);

            // LOD
            float camD = hasCam ? cam.Distance(pos) : 0f; bool pass = true;
            if (_hierarchy && hasCam)
            {
                if (camD > _lodCull) pass = r.Skip++ % 30 == 0; else if (camD > _lodMid) pass = r.Skip++ % 4 == 0; else if (camD > _lodNear) pass = r.Skip++ % 2 == 0;
            }
#if !WR_NO_DRAW
            if ((object)r.Root != null)
            {
                MatrixFrame drawRoot = r.D.Size != 1f ? GaitScaled(root, r.D.Size) : root;   // atst_v3: size
                r.Root.SetFrame(ref drawRoot);
                if (pass || !_hierarchy) ApplyPose(r, drawRoot);
            }
#endif
            RiderTick(r, root, dt);
            // >>> hover_tank_v1 tick
            HoverTick(r, root, dt);   // drawn gunner (crew mode 2a), AI stand-off, stats
            // <<< hover_tank_v1 tick
            if (r.State == St.Dead && d.WreckSeconds > 0f && r.StateT > d.WreckSeconds) { HideRig(r); r.State = St.Gone; }
        }

        private float Ground(Vec3 p, float fallback)
        {
#if !WR_NO_DRAW
            try { float h = Mission.Scene.GetGroundHeightAtPosition(p + new Vec3(0f, 0f, 1.5f, -1f), BodyFlags.CommonCollisionExcludeFlags); if (Math.Abs(h - fallback) < 3f) return h; }
            catch (Exception) { }
#endif
            return fallback;
        }

        private void Aim(Rig r, Mat3 rootM, float dt)
        {
            WalkerDef d = r.D; float wy = 0f, wp = 0f;
            // >>> hover_tank_v1 aim
            if (HoverAim(r, rootM, dt)) return;   // 360 short-way turret, gun elevation, side guns
            // <<< hover_tank_v1 aim
            Agent rider = r.Mount.RiderAgent;
            if (rider != null && rider.IsActive())
            {
                Vec3 look = AimLook(r, rider, rootM);   // atst_v3_fix1: an AI pilot's head follows its gun's target (aim_follow = target); else as before
                Vec3 local = new Vec3(Vec3.DotProduct(look, rootM.s), Vec3.DotProduct(look, rootM.f), Vec3.DotProduct(look, rootM.u), -1f);
                wy = WkMath.Clamp((float)Math.Atan2(-local.x, local.y), -d.AimYawMax, d.AimYawMax);
                wp = WkMath.Clamp((float)Math.Asin(WkMath.Clamp(local.z, -1f, 1f)), -d.AimPitchDown, d.AimPitchUp);
            }
            float k = Math.Min(1f, dt * d.AimRate); r.AimYaw += (wy - r.AimYaw) * k; r.AimPitch += (wp - r.AimPitch) * k;
        }

        // part frame in walker space incl. the turret aim (and the procedural collapse)
        private MatrixFrame PartFrame(Rig r, int p)
        {
            float[] q = r.Pose; int i = p * 7;
            MatrixFrame f = WkMath.MF(WkMath.QM(q[i], q[i + 1], q[i + 2], q[i + 3]), new Vec3(q[i + 4], q[i + 5], q[i + 6], -1f));
            WkAnim an = r.D.Anim;
            int[] gy = an.Group("aim_yaw"), gp = an.Group("aim_pitch");
            bool inY = Array.IndexOf(gy, p) >= 0, inP = Array.IndexOf(gp, p) >= 0;
            float yawAll = r.AimYaw + (r.D.OffsetAll || Array.IndexOf(r.D.OffsetParts, p) >= 0 ? an.V("aim_yaw_offset", 0f) : 0f);   // atst_v3_fix2: the offset only on <id>.yaw_offset_parts (AT-ST: the guns; its cabin mesh already faces forward)
            if ((inY || inP) && (Math.Abs(yawAll) > 1e-4f || Math.Abs(r.AimPitch) > 1e-4f))
            {
                if (inP && gp.Length > 0) { int pp = gp[0] * 7; Vec3 piv = new Vec3(q[pp + 4], q[pp + 5], q[pp + 6], -1f); f = WkMath.RotAbout(f, WkMath.Axis(WkMath.X, r.AimPitch), piv); }
                if (gy.Length > 0) { int py = gy[0] * 7; Vec3 piv = new Vec3(q[py + 4], q[py + 5], q[py + 6], -1f); f = WkMath.RotAbout(f, WkMath.Axis(WkMath.Z, yawAll), piv); }
            }
            // >>> hover_tank_v1 part
            f = HoverPart(r, p, f, q);   // the side guns turn about their own pivots
            // <<< hover_tank_v1 part
            f = GaitPart(r, p, f, q);   // atst_v3: cabin nod / lean
            if (r.State == St.Dead && !an.Clips.ContainsKey("death")) f = Collapse(r, p, f);
            return f;
        }

        // procedural death: body drops and pitches forward, every leg chain splays outward and buckles
        private MatrixFrame Collapse(Rig r, int p, MatrixFrame f)
        {
            WalkerDef d = r.D; float u = Math.Min(1f, r.StateT / d.DeathTime); float k = u * u * (3f - 2f * u);
            int chainFirst = -1; float side = 0f;
            foreach (KeyValuePair<string, int[]> c in d.Anim.Chains)
                if (c.Value.Length > 0 && Array.IndexOf(c.Value, p) >= 0) { chainFirst = c.Value[0]; break; }
            if (chainFirst >= 0)
            {
                int ci = chainFirst * 7; Vec3 hip = new Vec3(r.Snap[ci + 4], r.Snap[ci + 5], r.Snap[ci + 6], -1f);
                side = hip.x >= 0f ? 1f : -1f;
                f = WkMath.RotAbout(f, WkMath.Axis(WkMath.Y, side * d.DeathSplay * k), hip);
                f = WkMath.RotAbout(f, WkMath.Axis(WkMath.X, -0.5f * d.DeathSplay * k), hip);
            }
            Mat3 body = WkMath.Mul(WkMath.Axis(WkMath.X, -d.DeathPitch * k), WkMath.Axis(WkMath.Y, d.DeathRoll * k));
            f = WkMath.RotAbout(f, body, new Vec3(0f, 0f, 0f, -1f));
            f.origin.z -= d.DeathDrop * k;
            return f;
        }

        private void Death(Rig r, WkAnim an, int n)
        {
            WkClip dc;
            if (an.Clips.TryGetValue("death", out dc)) { float len = Math.Max(0.05f, dc.Length(an.Fps)); dc.SamplePhase(Math.Min(1f, r.StateT / len), n, r.Tmp); }
            else Array.Copy(r.Snap, r.Tmp, r.Tmp.Length);   // last living pose; Collapse() bends it per part
            r.BlendT = r.BlendLen;
        }

        private void ApplyPose(Rig r, MatrixFrame root)
        {
#if !WR_NO_DRAW
            for (int p = 0; p < r.P.Length; p++)
            {
                MatrixFrame f = PartFrame(r, p);
                if (r.D.GunDraw) f = GunDrawShift(r, p, f);   // atst_v3_fix3: the DRAWN chin gun moved in the cabin frame; muzzle / bolts / aim / hull unchanged (TryMuzzle uses PartFrame)
                if (!_hierarchy) f = WkMath.Compose(root, f);
                r.P[p].SetFrame(ref f);
            }
            if (r.D.GunDraw) GunDrawCheck(r);   // atst_v3_fix3: one log line per walker: drawn barrel tip vs the bolt muzzle point
#endif
        }

        // ------------------------------------------------------------------ the muzzle for AtrtGun.cs
        // world muzzle position and the walker's nose direction from the drawn (code-posed) turret; false = no drawn walker for this mount
        internal static bool TryMuzzle(Agent mount, out Vec3 pos, out Vec3 nose)
        {
            pos = Vec3.Zero; nose = Vec3.Zero;
            WalkerRigBehavior b = _current; Rig r;
            if (b == null || b._f.Off || mount == null || !b._byMount.TryGetValue(mount, out r) || r.State != St.Alive || !r.HasFrame) return false;
            WkAnim an = r.D.Anim; int pp;
            if (!an.Points.ContainsKey("muzzle") || !an.PointPart.TryGetValue("muzzle", out pp)) return false;
            Vec3 local = an.Points["muzzle"];
            Vec3 w = (r.D.BoltsFollow || r.D.TwinCentre) ? b.BoltBase(r, pp, local) : (pp < 0 ? local : WkMath.ToWorld(b.PartFrame(r, pp), local));   // atst_v3_fix4: bolts follow the drawn gun / twin centre (both off = the old formula; AT-RT never sets them)
            pos = WkMath.ToWorld(r.RootFrame, w * r.D.Size);   // atst_v3: size
            nose = r.RootFrame.rotation.f;
            return true;
        }

        // ------------------------------------------------------------------ cleanup / fail-soft
        private void HideRig(Rig r)
        {
            // >>> hover_tank_v1 hide
            HoverRelease(r);   // gunner copy away, scripted movement released
            // <<< hover_tank_v1 hide
#if !WR_NO_DRAW
            try { if (r.P != null) for (int i = 0; i < r.P.Length; i++) if ((object)r.P[i] != null) r.P[i].SetVisibilityExcludeParents(false); } catch (Exception) { }
#endif
            ReleaseRider(r);
        }

        private void RestoreAll()
        {
            GaitRestore();   // atst_v3: camera back to stock
            for (int i = 0; i < _rigs.Count; i++)
            {
                Rig r = _rigs[i];
                HideRig(r);
                if (r.MountHidden && r.Mount.IsActive()) WkRefl.SetVisible(r.Mount, true);
                if (r.SpeedCapped) { try { if (r.Mount.IsActive()) r.Mount.SetMaximumSpeedLimit(-1f, false); } catch (Exception) { } }
            }
        }

        private void Fail(string where, Exception e)
        {
            try { RestoreAll(); } catch (Exception) { }
            _f.Fail("WalkerRig." + where, e);
            _f.Log("walker rig off for this session: every hidden mount and rider shown again (horse-clip walkers)");
        }

        private void Summary(string when)
        {
            int alive = 0, dead = 0, copies = 0;
            for (int i = 0; i < _rigs.Count; i++) { if (_rigs[i].State == St.Alive) alive++; else if (_rigs[i].State == St.Dead) dead++; if (_rigs[i].Copy != null) copies++; }
            _f.Log("walker rig summary " + when + ": walkers drawn " + _sBuilt + " (alive " + alive + ", wrecks " + dead + "), riders on seat now " + copies + " (copies made " + _sCopies
                + ", failed " + _sCopyFail + ", pelvis calibrations " + _sCal + "), riders killed/removed " + _sRiderKilled + ", riders who left a living walker " + _sDismounted + ", walker deaths " + _sDeaths);
        }

        protected override void OnEndMission()
        {
            try { Summary("end"); RestoreAll(); } catch (Exception) { }
            if (_current == this) _current = null;
        }

        public override void OnRemoveBehavior()
        {
            base.OnRemoveBehavior();
            if (_current == this) _current = null;
        }
    }
#endif
}
