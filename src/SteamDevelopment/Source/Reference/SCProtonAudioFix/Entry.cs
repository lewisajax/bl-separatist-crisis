using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using HarmonyLib;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;

namespace SCProtonAudioFix {
 public sealed class Entry : MBSubModuleBase {
  private const string Id = "sc.proton.audiofix";
  private static readonly HashSet<string> Done = new HashSet<string>();
  private static readonly HashSet<string> Reported = new HashSet<string>();
  private static readonly Dictionary<MethodBase, Stats> Timings = new Dictionary<MethodBase, Stats>();
  private static readonly ConditionalWeakTable<object, Clock> ShipClocks = new ConditionalWeakTable<object, Clock>();
  private static bool started;
  private static bool enabled;
  private static bool profile;
  private static string logPath;
  private static Harmony harmony;
  private sealed class Clock { public float Dt; }
  private sealed class Stats { public long Begin, Total, Max; public int Count; }
  [DllImport("kernel32.dll", CharSet=CharSet.Ansi, SetLastError=true)]
  private static extern IntPtr GetModuleHandle(string name);
  [DllImport("kernel32.dll", CharSet=CharSet.Ansi, SetLastError=true)]
  private static extern IntPtr GetProcAddress(IntPtr handle, string name);
  private static string Root { get { return Path.GetFullPath(Path.Combine(Path.GetDirectoryName(typeof(Entry).Assembly.Location), "..", "..")); } }
  private static bool IsWine() {
   try { var h = GetModuleHandle("ntdll.dll"); if (h != IntPtr.Zero && GetProcAddress(h, "wine_get_version") != IntPtr.Zero) return true; } catch {}
   foreach (string key in new[] {"WINEPREFIX","STEAM_COMPAT_DATA_PATH","PROTON_LOG","WINELOADER","WINEESYNC","WINEFSYNC"}) {
    try { if (!string.IsNullOrEmpty(Environment.GetEnvironmentVariable(key))) return true; } catch {}
   }
   return false;
  }
  private static void Note(string text) {
   try { TaleWorlds.Library.Debug.Print("[SC Proton Vehicle v5] " + text); } catch {}
   try { if (logPath != null) File.AppendAllText(logPath, DateTime.UtcNow.ToString("O")+" "+text+Environment.NewLine); } catch {}
  }
  private static void Once(string key, string text) { if (Reported.Add(key)) Note(text); }
  protected override void OnSubModuleLoad() { base.OnSubModuleLoad(); Install(false); }
  protected override void OnBeforeInitialModuleScreenSetAsRoot() { base.OnBeforeInitialModuleScreenSetAsRoot(); Install(false); }
  protected override void OnGameStart(Game game, IGameStarter starter) { base.OnGameStart(game, starter); Install(false); }
  public override void OnMissionBehaviorInitialize(Mission mission) { base.OnMissionBehaviorInitialize(mission); if (started && enabled) Timings.Clear(); Install(true); }
  private static void Install(bool final) {
   if (!started) {
    started = true;
    bool force = false;
    try { force = File.Exists(Path.Combine(Root, "sc_proton_vehicle_compat.enabled")); } catch {}
    bool wine = IsWine();
    enabled = force || wine;
    if (!enabled) return;
    try { logPath = Path.Combine(Root, "sc_proton_vehicle_fix.log"); File.WriteAllText(logPath, ""); } catch {}
    profile = true;
    try { profile = Environment.GetEnvironmentVariable("SC_PROTON_VEHICLE_PROFILE") != "0"; } catch {}
    Note("Activated; force marker="+force+" Wine/Proton="+wine+" profiling="+profile);
    try { harmony = new Harmony(Id); } catch (Exception ex) { Note("Harmony initialization failed: "+ex); }
   }
   if (!enabled || harmony == null) return;
   // Retain native blaster audio fallbacks; suppress the winmm software mixer and duplicate vehicle loops.
   Patch("SWScopedReticle","SWScopedReticle.DirectAudio","AfterStart",0,"Skip",null,final);
   Patch("SWScopedReticle","SWScopedReticle.DirectAudio","OnMissionTick",1,"Skip",null,final);
   Patch("SWScopedReticle","SWScopedReticle.DirectAudio","Route",4,"FalseResult",null,final);
   Patch("SWScopedReticle","SWScopedReticle.EngineAudio","OnMissionTick",1,"Skip",null,final);
   Patch("SeparatistCrisis.BarcAudio","SeparatistCrisis.BarcAudio.Engines","UpdateSounds",0,"Skip",null,final);
   // Keep the BARC's normal movement and formation spacing; remove only expensive left-hand IK and disk logs.
   Patch("SWBarc","SWBarc.BarcFormationAndGrip","Grip",2,"Skip",null,final);
   Patch("SWBarc","SWBarc.BarcFormationAndGrip","Log",1,"Skip",null,final);
   Patch("SeparatistCrisis.GunshipTest","SeparatistCrisis.GunshipTest.EngineAudio","Tick",6,"Skip",null,final);
   Patch("SeparatistCrisis.GunshipTest","SeparatistCrisis.GunshipTest.GunshipLogic","PlayBubbleSound",2,"Skip",null,final);
   // Aggregate movement dt per hull; never disable the entire flight/crew/weapon logic.
   Patch("SeparatistCrisis.GunshipTest","SeparatistCrisis.GunshipTest.GunshipLogic","MoveShip",2,"ShipRate",null,final);
   // AT-ST gait and aiming remain intact; mute the independent engine sound subsystem only.
   Patch("SCWalker","SWTC.Sound.WalkerRigBehavior","EngineTick",3,"Skip",null,final);
   Patch("SCWalker","SWTC.Sound.WalkerRigBehavior","OneShot",2,"Skip",null,final);
   if (profile) {
    Patch("SWBarc","SWBarc.BarcFormationAndGrip","OnMissionTick",1,"StartTiming","EndTiming",final);
    Patch("SeparatistCrisis.GunshipTest","SeparatistCrisis.GunshipTest.GunshipLogic","OnMissionTick",1,"StartTiming","EndTiming",final);
    Patch("SeparatistCrisis.GunshipTest","SeparatistCrisis.GunshipTest.GunshipLogic","OnPreMissionTick",1,"StartTiming","EndTiming",final);
    Patch("SCWalker","SWTC.Sound.WalkerRigBehavior","OnMissionTick",1,"StartTiming","EndTiming",final);
    Patch("SCWalker","SWTC.Sound.WalkerHullBehavior","OnMissionTick",1,"StartTiming","EndTiming",final);
    Patch("SCWalker","SWTC.Sound.AtrtGunBehavior","OnMissionTick",1,"StartTiming","EndTiming",final);
   }
   if (final) Once("summary","Mission reached; "+Done.Count+" hooks installed. Missing hooks, if any, are listed above.");
  }
  private static void Patch(string asm, string typeName, string name, int argc, string pre, string post, bool final) {
   string key = asm+":"+typeName+"."+name;
   if (Done.Contains(key)) return;
   try {
    Type t = null;
    foreach (Assembly a in AppDomain.CurrentDomain.GetAssemblies()) {
     if (string.Equals(a.GetName().Name,asm,StringComparison.OrdinalIgnoreCase)) { t = a.GetType(typeName,false); if (t != null) break; }
    }
    MethodInfo m = null;
    if (t != null) foreach (var cand in t.GetMethods(BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.Instance|BindingFlags.Static|BindingFlags.DeclaredOnly)) {
     if (cand.Name!=name || cand.GetParameters().Length!=argc) continue;
     if (m != null) throw new AmbiguousMatchException(key);
     m=cand;
    }
    if (m==null) { if(final) Once("missing:"+key,"MISSING "+key); return; }
    if (pre=="FalseResult" && m.ReturnType!=typeof(bool)) throw new InvalidOperationException("Unexpected return type");
    if ((pre=="Skip" || pre=="ShipRate") && m.ReturnType!=typeof(void)) throw new InvalidOperationException("Unexpected return type");
    if (pre=="ShipRate" && m.GetParameters()[1].ParameterType!=typeof(float)) throw new InvalidOperationException("Unexpected delta parameter");
    var prefix = pre==null ? null : new HarmonyMethod(typeof(Entry).GetMethod(pre,BindingFlags.Static|BindingFlags.NonPublic));
    var postfix = post==null ? null : new HarmonyMethod(typeof(Entry).GetMethod(post,BindingFlags.Static|BindingFlags.NonPublic));
    harmony.Patch(m,prefix,postfix);
    Done.Add(key); Note("OK "+key);
   } catch(Exception ex) { if(final) Once("error:"+key,"FAILED "+key+" "+ex); }
  }
  private static bool Skip() { return false; }
  private static bool FalseResult(ref bool __result) { __result=false; return false; }
  private static bool ShipRate(object __0, ref float __1) {
   if (__0 == null || float.IsNaN(__1) || float.IsInfinity(__1) || __1<=0f) return true;
   try {
    var c=ShipClocks.GetValue(__0, ignored => new Clock());
    c.Dt+=__1;
    if (c.Dt < 0.032f) return false;
    __1=c.Dt; c.Dt=0f; return true;
   } catch { return true; }
  }
  private static void StartTiming(out long __state) { __state=Stopwatch.GetTimestamp(); }
  private static void EndTiming(MethodBase __originalMethod, long __state) {
   try {
    long now=Stopwatch.GetTimestamp(), ticks=Math.Max(0,now-__state);
    Stats s;
    if (!Timings.TryGetValue(__originalMethod,out s)) { s=new Stats{Begin=now}; Timings[__originalMethod]=s; }
    s.Count++; s.Total+=ticks; if(ticks>s.Max)s.Max=ticks;
    if(now-s.Begin<8L*Stopwatch.Frequency)return;
    double ms=1000.0/Stopwatch.Frequency;
    Note("TIMING "+__originalMethod.DeclaringType.FullName+"."+__originalMethod.Name+" calls="+s.Count+" mean_ms="+(s.Total*ms/Math.Max(1,s.Count)).ToString("F2",System.Globalization.CultureInfo.InvariantCulture)+" max_ms="+(s.Max*ms).ToString("F2",System.Globalization.CultureInfo.InvariantCulture));
    s.Begin=now;s.Count=0;s.Total=0;s.Max=0;
   } catch {}
  }
 }
}

