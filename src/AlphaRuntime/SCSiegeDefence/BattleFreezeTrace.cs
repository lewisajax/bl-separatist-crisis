using System;
using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;
using System.Diagnostics;
using System.Threading;
using HarmonyLib;
namespace SCSiegeDefence {
 internal static class BattleFreezeTrace {
  public sealed class ActiveCall { public string Name=""; public long Start; public bool Reported; }
  static readonly object Gate=new object();
  static readonly Dictionary<int,ActiveCall> Active=new Dictionary<int,ActiveCall>();
  static Timer? timer;
  internal static void Install(){
   var h=new Harmony("sc.v18.battlefreeze.trace");
   var type=AccessTools.TypeByName("SeparatistCrisis.GunshipTest.GunshipLogic");
   if(type==null){Hooks.Log("Battle freeze trace: gunship type unavailable");return;}
   foreach(var name in new[]{"PrepareShutdown","CleanupStep","OnEndMission"}){
    try{
     var m=AccessTools.Method(type,name);
     if(m==null){Hooks.Log("Battle freeze trace: missing "+name);continue;}
     h.Patch(m,prefix:new HarmonyMethod(typeof(BattleFreezeTrace),nameof(Enter)),finalizer:new HarmonyMethod(typeof(BattleFreezeTrace),nameof(Leave)));
     Hooks.Log("Battle freeze trace: installed "+name);
    }catch(Exception ex){Hooks.Log("Battle freeze trace patch "+name+": "+ex.Message);}
   }
   foreach(var name in new[]{"UpdateShip","MoveShip","CarryCockpit"}){
    try{
     var m=AccessTools.Method(type,name);
     if(m==null)continue;
     HarmonyMethod? transpiler=name=="UpdateShip"?new HarmonyMethod(typeof(BattleFreezeTrace),nameof(PoseRetry)):name=="MoveShip"||name=="CarryCockpit"?new HarmonyMethod(typeof(BattleFreezeTrace),nameof(SeatTolerance)):null;
     h.Patch(m,prefix:new HarmonyMethod(typeof(BattleFreezeTrace),nameof(TimedEnter)),finalizer:new HarmonyMethod(typeof(BattleFreezeTrace),nameof(TimedLeave)),transpiler:transpiler);
     Hooks.Log("Battle freeze guard installed: "+name);
    }catch(Exception ex){Hooks.Log("Battle freeze guard failed "+name+": "+ex);}
   }
   timer=new Timer(Check,null,1000,1000);
  }
  public static IEnumerable<CodeInstruction> PoseRetry(IEnumerable<CodeInstruction> source){
   var code=new List<CodeInstruction>(source);var matches=new List<int>();
   for(int i=0;i<code.Count-6;i++){
    if(code[i].opcode!=OpCodes.Ldfld||!(code[i].operand is FieldInfo f)||f.Name!="NextPoseReset")continue;
    for(int j=i+1;j<Math.Min(i+9,code.Count-2);j++){
     if(code[j].opcode==OpCodes.Ldc_R4&&code[j].operand is float v&&Math.Abs(v-0.35f)<0.00001f&&code[j+1].opcode==OpCodes.Add&&code[j+2].opcode==OpCodes.Stelem_R4)matches.Add(j);
    }
   }
   if(matches.Count==1){code[matches[0]].operand=1.0f;Hooks.Log("Gunship lower-body retry limited to once per second per crew member");}
   else Hooks.Log("Gunship pose guard pattern mismatch; original preserved");
   return code;
  }
  public static IEnumerable<CodeInstruction> SeatTolerance(IEnumerable<CodeInstruction> source){
   var code=new List<CodeInstruction>(source);var matches=new List<int>();
   for(int i=1;i<code.Count-4;i++){
    if(code[i].opcode!=OpCodes.Ldc_R4||!(code[i].operand is float v)||Math.Abs(v-0.0004f)>0.000001f)continue;
    if(!(code[i-1].operand is MethodInfo p)||p.Name!="get_LengthSquared")continue;
    for(int j=i+1;j<Math.Min(i+7,code.Count);j++)if(code[j].operand is MethodInfo m&&m.Name=="TeleportToPosition"){matches.Add(i);break;}
   }
   if(matches.Count==1){code[matches[0]].operand=0.01f;Hooks.Log("Gunship seat micro-teleport threshold now 10 cm");}
   else Hooks.Log("Gunship seat guard pattern mismatch; original preserved");
   return code;
  }
  public static void TimedEnter(MethodBase __originalMethod,out ActiveCall? __state){
   int id=Thread.CurrentThread.ManagedThreadId;
   lock(Gate){Active.TryGetValue(id,out __state);Active[id]=new ActiveCall{Name=__originalMethod.Name,Start=Stopwatch.GetTimestamp()};}
  }
  public static Exception? TimedLeave(Exception? __exception,ActiveCall? __state){
   int id=Thread.CurrentThread.ManagedThreadId;
   lock(Gate){if(__state==null)Active.Remove(id);else Active[id]=__state;}
   return __exception;
  }
  static void Check(object? unused){
   try{
    List<string> report=new List<string>();
    lock(Gate){foreach(var call in Active.Values){var sec=(Stopwatch.GetTimestamp()-call.Start)/(double)Stopwatch.Frequency;if(sec>=5&&!call.Reported){call.Reported=true;report.Add(call.Name+" active for "+sec.ToString("F1")+" seconds");}}}
    foreach(var entry in report)Hooks.Log("Battle freeze suspected stall: "+entry);
   }catch{}
  }
  public static void Enter(MethodBase __originalMethod,object[] __args,out string __state){
   string detail=__args.Length>0&&__args[0] is string s?(" "+s):"";
   __state=__originalMethod.Name+detail;
   Hooks.Log("Battle freeze trace BEGIN "+__state);
  }
  public static Exception? Leave(Exception? __exception,string __state){
   Hooks.Log("Battle freeze trace END "+__state+(__exception==null?"":" exception="+__exception));
   return __exception;
  }
 }
}